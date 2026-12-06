CREATE DATABASE StudentManagementDBFirst;
GO

USE StudentManagementDBFirst;
GO

CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Designation NVARCHAR(20) NOT NULL
        CHECK (Designation IN ('Student', 'Teacher')),
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Department NVARCHAR(100) NOT NULL,
    YearOfStudy INT NOT NULL
        CHECK (YearOfStudy BETWEEN 1 AND 4),
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2 NULL,

    CONSTRAINT FK_Students_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES Users(UserId)
);
GO

