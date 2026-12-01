IF DB_ID(N'ChapterDb') IS NULL
BEGIN
    CREATE DATABASE ChapterDb;
END;
GO

USE ChapterDb;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Email         NVARCHAR(254) NOT NULL,
        PasswordHash  NVARCHAR(500) NOT NULL,
        IsAdmin       BIT NOT NULL CONSTRAINT DF_Users_IsAdmin DEFAULT (0),
        CreatedAtUtc  DATETIMEOFFSET(7) NOT NULL
    );
    CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users (Email);
END;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        Title          NVARCHAR(200) NOT NULL,
        Author         NVARCHAR(160) NOT NULL,
        Isbn           NVARCHAR(20) NULL,
        Genre          NVARCHAR(100) NULL,
        Description    NVARCHAR(4000) NULL,
        PublishedYear  INT NULL,
        CreatedAtUtc   DATETIMEOFFSET(7) NOT NULL,
        UpdatedAtUtc   DATETIMEOFFSET(7) NOT NULL
    );
    CREATE UNIQUE INDEX UX_Books_Isbn
        ON dbo.Books (Isbn)
        WHERE Isbn IS NOT NULL;
END;
GO
