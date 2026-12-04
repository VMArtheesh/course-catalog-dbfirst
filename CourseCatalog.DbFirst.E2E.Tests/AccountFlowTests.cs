using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace CourseCatalog.DbFirst.E2E.Tests;

public sealed class AccountFlowTests
{
    private const string AppUrl = "http://localhost:5174/";
    private const string DemoName = "Selenium Demo User";
    private const string DemoPassword = "SeleniumDemo123!";

    [Theory]
    [InlineData("Student")]
    [InlineData("Teacher")]
    public void UserCanRegisterAndSignIn(string role)
    {
        using var driver = StartChrome();
        var wait = CreateWait(driver);

        RegisterAndSignIn(driver, wait, role);
    }

    [Fact]
    public void TeacherCanCreateReadUpdateAndDeleteCourse()
    {
        using var driver = StartChrome();
        var wait = CreateWait(driver);

        RegisterAndSignIn(driver, wait, "Teacher");

        var title = $"Selenium course {Guid.NewGuid():N}";
        var updatedTitle = $"{title} updated";
        const string description = "Created through the browser.";

        AddCourse(wait, title, description);

        var card = FindVisible(wait, CourseCard(title));
        Assert.Contains(description, card.Text);

        card.FindElement(Button("Edit")).Click();

        var titleInput = FindVisible(
            wait, By.CssSelector("#courses-heading ~ form input"));
        titleInput.Clear();
        titleInput.SendKeys(updatedTitle);

        FindVisible(wait, Button("Save course")).Click();

        FindVisible(wait, CourseCard(updatedTitle));
        Assert.Empty(driver.FindElements(CourseCard(title)));

        DeleteCourse(wait, updatedTitle);
    }

    [Fact]
    public void StudentCanReadButDoesNotSeeWriteControls()
    {
        using var driver = StartChrome();
        var wait = CreateWait(driver);

        var teacherEmail = RegisterAndSignIn(driver, wait, "Teacher");
        var title = $"Selenium read-only course {Guid.NewGuid():N}";
        const string description = "This course should be visible to Students.";

        AddCourse(wait, title, description);
        FindVisible(wait, CourseCard(title));

        SignOut(wait);
        RegisterAndSignIn(driver, wait, "Student");

        var catalog = FindVisible(
            wait, By.CssSelector("section[aria-labelledby='courses-heading']"));
        var card = FindVisible(wait, CourseCard(title));

        Assert.Contains(description, card.Text);
        Assert.Empty(catalog.FindElements(Button("Add course")));
        Assert.Empty(catalog.FindElements(Button("Edit")));
        Assert.Empty(catalog.FindElements(Button("Delete")));

        // Clean up the test course using the same Teacher account.
        SignOut(wait);
        SignIn(wait, teacherEmail, "Teacher");
        DeleteCourse(wait, title);
    }

    [Fact]
    public void SessionSurvivesRefreshAndSignOutClearsIt()
    {
        using var driver = StartChrome();
        var wait = CreateWait(driver);

        RegisterAndSignIn(driver, wait, "Student");

        driver.Navigate().Refresh();

        Assert.Equal("Courses", FindVisible(wait, By.Id("courses-heading")).Text);

        SignOut(wait);
        driver.Navigate().Refresh();

        Assert.True(FindVisible(wait, Button("Sign in")).Displayed);
        Assert.Empty(driver.FindElements(By.Id("courses-heading")));
    }

    private static ChromeDriver StartChrome()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1280,900");

        return new ChromeDriver(options);
    }

    private static WebDriverWait CreateWait(IWebDriver driver)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

        wait.IgnoreExceptionTypes(
            typeof(StaleElementReferenceException),
            typeof(NoAlertPresentException));

        return wait;
    }

    private static string RegisterAndSignIn(
        IWebDriver driver,
        WebDriverWait wait,
        string role)
    {
        var email = $"e2e-{role.ToLowerInvariant()}-{Guid.NewGuid():N}@example.test";

        driver.Navigate().GoToUrl(AppUrl);
        FindVisible(wait, Button("Create an account")).Click();

        FindVisible(wait, By.Name("name")).SendKeys(DemoName);

        var birthDate = FindVisible(wait, By.Name("dateOfBirth"));

        // Set an ISO date consistently across Chrome locale settings.
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].value = '2000-05-15';", birthDate);

        var designation = FindVisible(wait, By.Name("designation"));
        designation.FindElement(By.CssSelector($"option[value='{role}']")).Click();

        FindVisible(wait, By.Name("email")).SendKeys(email);
        FindVisible(wait, By.Name("password")).SendKeys(DemoPassword);
        FindVisible(wait, Button("Register")).Click();

        var loginEmail = FindVisible(
            wait, By.CssSelector("input[autocomplete='username']"));

        Assert.Equal(email, loginEmail.GetDomProperty("value"));

        SignIn(wait, email, role);

        return email;
    }

    private static void SignIn(WebDriverWait wait, string email, string role)
    {
        var emailInput = FindVisible(
            wait, By.CssSelector("input[autocomplete='username']"));
        emailInput.Clear();
        emailInput.SendKeys(email);

        FindVisible(wait, By.CssSelector("input[autocomplete='current-password']"))
            .SendKeys(DemoPassword);
        FindVisible(wait, Button("Sign in")).Click();

        var signedIn = FindVisible(
            wait, By.XPath("//p[starts-with(normalize-space(), 'Signed in as')]"));

        Assert.Contains($"({role})", signedIn.Text);
        Assert.Equal("Courses", FindVisible(wait, By.Id("courses-heading")).Text);
    }

    private static void SignOut(WebDriverWait wait)
    {
        FindVisible(wait, Button("Sign out")).Click();
        FindVisible(wait, Button("Sign in"));
    }

    private static void AddCourse(
        WebDriverWait wait,
        string title,
        string description)
    {
        FindVisible(wait, Button("Add course")).Click();

        FindVisible(wait, By.CssSelector("#courses-heading ~ form input"))
            .SendKeys(title);
        FindVisible(wait, By.CssSelector("#courses-heading ~ form textarea"))
            .SendKeys(description);

        FindVisible(wait, Button("Save course")).Click();
    }

    private static void DeleteCourse(WebDriverWait wait, string title)
    {
        var card = FindVisible(wait, CourseCard(title));
        card.FindElement(Button("Delete")).Click();

        wait.Until(driver => driver.SwitchTo().Alert()).Accept();
        wait.Until(driver => driver.FindElements(CourseCard(title)).Count == 0);
    }

    private static IWebElement FindVisible(WebDriverWait wait, By locator)
    {
        return wait.Until(driver => driver.FindElements(locator)
            .FirstOrDefault(element => element.Displayed))!;
    }

    private static By Button(string text)
    {
        return By.XPath($".//button[normalize-space()='{text}']");
    }

    private static By CourseCard(string title)
    {
        return By.XPath($"//li[strong[normalize-space()='{title}']]");
    }
}