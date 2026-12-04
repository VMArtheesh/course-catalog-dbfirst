USE master;
GO

IF DB_ID(N'CourseCatalogDbFirst') IS NULL
    CREATE DATABASE CourseCatalogDbFirst;
GO

USE CourseCatalogDbFirst;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        DateOfBirth date NOT NULL,
        Designation nvarchar(10) NOT NULL,
        Email nvarchar(254) NOT NULL,
        PasswordHash nvarchar(512) NOT NULL,
        CONSTRAINT CK_Users_Designation
            CHECK (Designation IN (N'Student', N'Teacher'))
    );

    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users (Email);
END;
GO

IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Courses PRIMARY KEY,
        Title nvarchar(150) NOT NULL,
        Description nvarchar(1000) NOT NULL,
        CreatedByUserId int NOT NULL,
        CONSTRAINT FK_Courses_Users_CreatedByUserId
            FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (Id)
    );

    CREATE INDEX IX_Courses_CreatedByUserId ON dbo.Courses (CreatedByUserId);
END;
GO

SELECT DB_NAME() AS DatabaseName, name AS TableName
FROM sys.tables
WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN (N'Users', N'Courses')
ORDER BY name;
