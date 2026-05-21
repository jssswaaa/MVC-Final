-- Minimal bootstrap script for initial local testing.
-- Extend with full schema from design document.

CREATE TABLE Courses (
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode NVARCHAR(20) NOT NULL UNIQUE,
    CourseName NVARCHAR(150) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE AcademicYears (
    AcademicYearId INT IDENTITY(1,1) PRIMARY KEY,
    YearLabel NVARCHAR(20) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentNumber NVARCHAR(30) NOT NULL UNIQUE,
    FirstName NVARCHAR(80) NOT NULL,
    MiddleName NVARCHAR(80) NULL,
    LastName NVARCHAR(80) NOT NULL,
    YearLevel TINYINT NOT NULL,
    UnitsEnrolled DECIMAL(6,2) NOT NULL,
    CourseId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (AcademicYearId) REFERENCES AcademicYears(AcademicYearId)
);

CREATE TABLE FeeItemDefinitions (
    FeeItemDefinitionId INT IDENTITY(1,1) PRIMARY KEY,
    FeeCode NVARCHAR(30) NOT NULL UNIQUE,
    FeeName NVARCHAR(120) NOT NULL,
    IsPerUnit BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE CourseFeeSchedules (
    CourseFeeScheduleId INT IDENTITY(1,1) PRIMARY KEY,
    CourseId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    FeeItemDefinitionId INT NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
    FOREIGN KEY (AcademicYearId) REFERENCES AcademicYears(AcademicYearId),
    FOREIGN KEY (FeeItemDefinitionId) REFERENCES FeeItemDefinitions(FeeItemDefinitionId)
);

CREATE TABLE Assessments (
    AssessmentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    TermCode NVARCHAR(20) NOT NULL,
    AssessmentDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    TotalAssessed DECIMAL(12,2) NOT NULL,
    Notes NVARCHAR(300) NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId),
    FOREIGN KEY (AcademicYearId) REFERENCES AcademicYears(AcademicYearId)
);

CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    PaymentDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ORNumber NVARCHAR(50) NOT NULL UNIQUE,
    Amount DECIMAL(12,2) NOT NULL,
    PaymentMethod NVARCHAR(30) NOT NULL,
    Remarks NVARCHAR(300) NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId),
    FOREIGN KEY (AcademicYearId) REFERENCES AcademicYears(AcademicYearId)
);

CREATE TABLE LedgerEntries (
    LedgerEntryId BIGINT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    EntryDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    EntryType NVARCHAR(20) NOT NULL,
    Description NVARCHAR(250) NOT NULL,
    AmountSigned DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId),
    FOREIGN KEY (AcademicYearId) REFERENCES AcademicYears(AcademicYearId)
);
