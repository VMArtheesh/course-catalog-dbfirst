# Course Catalog — Day 3

A course catalog built with ASP.NET Core Web API, EF Core Database First, SQL Server, React, and Axios. Students can view courses. Teachers can view, add, edit, and delete courses. The API uses JWT authentication and role-based authorization.

## Prerequisites

- Visual Studio 2022 with ASP.NET and web development tools
- .NET 9 SDK
- SQL Server and SQL Server Management Studio (SSMS)
- Node.js and npm
- Google Chrome for Selenium tests

## Database setup

1. Connect to your local SQL Server instance in SSMS.
2. Open `database/setup.sql` and execute the full script.
3. In Object Explorer, verify that `CourseCatalogDbFirst` contains `dbo.Users` and `dbo.Courses`.

The SQL script defines the database schema. EF Core reverse-engineers the C# entities and context from the existing tables.

## API configuration

1. Open `CourseCatalog.DbFirst.sln` in Visual Studio and set `CourseCatalog.DbFirst.Api` as the startup project.
2. In the API project's `appsettings.json`, set `ConnectionStrings:CourseCatalog` to match the server you use in SSMS. For a local default instance with Windows Authentication, use:

   ```text
   Server=localhost;Database=CourseCatalogDbFirst;Integrated Security=True;Encrypt=True;TrustServerCertificate=True
   ```

3. Right-click the API project and choose **Manage User Secrets**. Generate a Base64 signing key in PowerShell:

   ```powershell
   $jwtBytes = New-Object byte[] 32
   $jwtRandom = [System.Security.Cryptography.RandomNumberGenerator]::Create()
   $jwtRandom.GetBytes($jwtBytes)
   $jwtRandom.Dispose()
   [Convert]::ToBase64String($jwtBytes)
   ```

   Save the generated value in User Secrets:

   ```json
   {
     "Jwt": {
       "SigningKey": "REPLACE_WITH_YOUR_GENERATED_BASE64_KEY"
     }
   }
   ```

## Scaffold the EF Core models

Open **Tools → NuGet Package Manager → Package Manager Console**. Set **Default project** to `CourseCatalog.DbFirst.Api` and run:

```powershell
Scaffold-DbContext "Name=ConnectionStrings:CourseCatalog" Microsoft.EntityFrameworkCore.SqlServer -Tables dbo.Users,dbo.Courses -OutputDir Data/Generated -Context CourseCatalogDbContext -Namespace CourseCatalog.DbFirst.Api.Data.Generated -ContextNamespace CourseCatalog.DbFirst.Api.Data.Generated -NoOnConfiguring -Force
```

The command writes `User.cs`, `Course.cs`, and `CourseCatalogDbContext.cs` to `Data/Generated`. The `-Force` option overwrites existing scaffolded files. Build the solution after scaffolding.

## Run locally

Select **IIS Express** in Visual Studio and press **F5**. Open the root of the localhost address that Visual Studio launches. Register a Teacher and a Student account to verify both roles.

After changing the React source, rebuild it and copy the output into the API project's `wwwroot`. Run these commands from the solution folder:

```powershell
Set-Location client
npm.cmd ci
npm.cmd run build
New-Item -ItemType Directory -Force ..\CourseCatalog.DbFirst.Api\wwwroot
Copy-Item .\dist\* ..\CourseCatalog.DbFirst.Api\wwwroot\ -Recurse -Force
```

## API routes

| Method | Route | Access |
| --- | --- | --- |
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/courses` | Student or Teacher |
| POST | `/api/courses` | Teacher |
| PUT | `/api/courses/{id}` | Teacher |
| DELETE | `/api/courses/{id}` | Teacher |

For protected requests in Postman, sign in and use the returned JWT under **Authorization → Bearer Token**. With the `http` launch profile, the API runs at `http://localhost:5165`.

## Run the tests

- **Backend (xUnit)** — In Visual Studio, open **Test → Test Explorer** and run the API test project.
- **Frontend (Jest)** — From `client`, run `npm.cmd ci` followed by `npm.cmd test`.
- **Browser (Selenium)** — Start the API using the `http` profile on port `5165`. From `client`, run `npm.cmd run dev` and confirm Vite is listening on port `5174`. Leave both running, then run the E2E test project from **Test Explorer**.