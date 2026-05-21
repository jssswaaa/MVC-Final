using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MVC_Final.Data
{
    public static class DatabaseInitializer
    {
        public static void EnsureDatabase()
        {
            var cs = ConfigurationManager.ConnectionStrings["StudentAccountingDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
            {
                throw new InvalidOperationException("Connection string 'StudentAccountingDb' is missing.");
            }

            var builder = new SqlConnectionStringBuilder(cs);
            var hasAttachedDbFile = !string.IsNullOrWhiteSpace(builder.AttachDBFilename);

            if (!hasAttachedDbFile)
            {
                var dbName = builder.InitialCatalog;
                if (string.IsNullOrWhiteSpace(dbName))
                {
                    throw new InvalidOperationException("Use either Initial Catalog or AttachDbFilename in 'StudentAccountingDb' connection string.");
                }

                var masterBuilder = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
                using (var masterCon = new SqlConnection(masterBuilder.ConnectionString))
                using (var createDbCmd = new SqlCommand(
                    "IF DB_ID(@DbName) IS NULL EXEC('CREATE DATABASE [' + @DbName + ']');",
                    masterCon))
                {
                    createDbCmd.Parameters.AddWithValue("@DbName", dbName);
                    masterCon.Open();
                    createDbCmd.ExecuteNonQuery();
                }
            }

            const string schemaAndSeedSql = @"
IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses (
        CourseId INT IDENTITY(1,1) PRIMARY KEY,
        CourseCode NVARCHAR(20) NOT NULL UNIQUE,
        CourseName NVARCHAR(150) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.AcademicYears', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AcademicYears (
        AcademicYearId INT IDENTITY(1,1) PRIMARY KEY,
        YearLabel NVARCHAR(20) NOT NULL UNIQUE,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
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
        FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId),
        FOREIGN KEY (AcademicYearId) REFERENCES dbo.AcademicYears(AcademicYearId)
    );
END;

IF OBJECT_ID('dbo.Subjects', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Subjects (
        SubjectId INT IDENTITY(1,1) PRIMARY KEY,
        SubjectCode NVARCHAR(30) NOT NULL UNIQUE,
        Description NVARCHAR(150) NOT NULL,
        Units DECIMAL(4,2) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.CourseSubjects', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CourseSubjects (
        CourseSubjectId INT IDENTITY(1,1) PRIMARY KEY,
        CourseId INT NOT NULL,
        SubjectId INT NOT NULL,
        YearLevel TINYINT NOT NULL,
        Semester NVARCHAR(20) NOT NULL,
        FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId),
        FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId)
    );
END;

IF OBJECT_ID('dbo.FeeItemDefinitions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FeeItemDefinitions (
        FeeItemDefinitionId INT IDENTITY(1,1) PRIMARY KEY,
        FeeCode NVARCHAR(30) NOT NULL UNIQUE,
        FeeName NVARCHAR(120) NOT NULL,
        IsPerUnit BIT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.CourseFeeSchedules', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CourseFeeSchedules (
        CourseFeeScheduleId INT IDENTITY(1,1) PRIMARY KEY,
        CourseId INT NOT NULL,
        AcademicYearId INT NOT NULL,
        FeeItemDefinitionId INT NOT NULL,
        Amount DECIMAL(12,2) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId),
        FOREIGN KEY (AcademicYearId) REFERENCES dbo.AcademicYears(AcademicYearId),
        FOREIGN KEY (FeeItemDefinitionId) REFERENCES dbo.FeeItemDefinitions(FeeItemDefinitionId)
    );
END;

IF OBJECT_ID('dbo.Assessments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assessments (
        AssessmentId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        AcademicYearId INT NOT NULL,
        TermCode NVARCHAR(20) NOT NULL,
        AssessmentDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        TotalAssessed DECIMAL(12,2) NOT NULL,
        Notes NVARCHAR(300) NULL,
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId),
        FOREIGN KEY (AcademicYearId) REFERENCES dbo.AcademicYears(AcademicYearId)
    );
END;

IF OBJECT_ID('dbo.Payments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        AcademicYearId INT NOT NULL,
        PaymentDate DATETIME2 NULL,
        ORNumber NVARCHAR(50) NOT NULL UNIQUE,
        Amount DECIMAL(12,2) NOT NULL,
        PaymentMethod NVARCHAR(30) NOT NULL,
        ReferenceNumber NVARCHAR(100) NULL,
        PayerName NVARCHAR(150) NULL,
        Remarks NVARCHAR(300) NULL,
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId),
        FOREIGN KEY (AcademicYearId) REFERENCES dbo.AcademicYears(AcademicYearId)
    );
END;

-- Add ReferenceNumber column if it does not exist (for existing databases)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Payments' AND COLUMN_NAME='ReferenceNumber')
    ALTER TABLE dbo.Payments ADD ReferenceNumber NVARCHAR(100) NULL;

-- Add PayerName column if it does not exist (for existing databases)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Payments' AND COLUMN_NAME='PayerName')
    ALTER TABLE dbo.Payments ADD PayerName NVARCHAR(150) NULL;

-- Make PaymentDate nullable if it isn't already (safe re-run)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Payments' AND COLUMN_NAME='PaymentDate' AND IS_NULLABLE='NO')
BEGIN
    ALTER TABLE dbo.Payments ALTER COLUMN PaymentDate DATETIME2 NULL;
END;

IF OBJECT_ID('dbo.LedgerEntries', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LedgerEntries (
        LedgerEntryId BIGINT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        AcademicYearId INT NOT NULL,
        EntryDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        EntryType NVARCHAR(20) NOT NULL,
        Description NVARCHAR(250) NOT NULL,
        AmountSigned DECIMAL(12,2) NOT NULL,
        FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId),
        FOREIGN KEY (AcademicYearId) REFERENCES dbo.AcademicYears(AcademicYearId)
    );
END;

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordPlain NVARCHAR(120) NOT NULL,
        DisplayName NVARCHAR(120) NOT NULL,
        RoleName NVARCHAR(30) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;

IF OBJECT_ID('dbo.Scholarships', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Scholarships (
        ScholarshipId INT IDENTITY(1,1) PRIMARY KEY,
        ScholarshipName NVARCHAR(120) NOT NULL UNIQUE,
        DeductionType NVARCHAR(20) NOT NULL,
        Value DECIMAL(12,2) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.Discounts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Discounts (
        DiscountId INT IDENTITY(1,1) PRIMARY KEY,
        DiscountName NVARCHAR(120) NOT NULL UNIQUE,
        DeductionType NVARCHAR(20) NOT NULL,
        Value DECIMAL(12,2) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE CourseCode = 'BSIT')
    INSERT INTO dbo.Courses (CourseCode, CourseName, IsActive) VALUES ('BSIT', 'BS Information Technology', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE CourseCode = 'BSBA')
    INSERT INTO dbo.Courses (CourseCode, CourseName, IsActive) VALUES ('BSBA', 'BS Business Administration', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.AcademicYears WHERE YearLabel = '2026-2027')
    INSERT INTO dbo.AcademicYears (YearLabel, IsActive) VALUES ('2026-2027', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'TUITION_PER_UNIT')
    INSERT INTO dbo.FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive) VALUES ('TUITION_PER_UNIT', 'Tuition Per Unit', 1, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'REGISTRATION')
    INSERT INTO dbo.FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive) VALUES ('REGISTRATION', 'Registration Fee', 0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'MISC')
    INSERT INTO dbo.FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive) VALUES ('MISC', 'Miscellaneous Fee', 0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'LAB')
    INSERT INTO dbo.FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive) VALUES ('LAB', 'Laboratory Fee', 0, 1);

DECLARE @ayId INT = (SELECT TOP 1 AcademicYearId FROM dbo.AcademicYears WHERE YearLabel = '2026-2027');
DECLARE @bsitId INT = (SELECT TOP 1 CourseId FROM dbo.Courses WHERE CourseCode = 'BSIT');
DECLARE @bsbaId INT = (SELECT TOP 1 CourseId FROM dbo.Courses WHERE CourseCode = 'BSBA');

IF @ayId IS NOT NULL AND @bsitId IS NOT NULL
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'TUITION_PER_UNIT'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 1500.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'TUITION_PER_UNIT';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'REGISTRATION'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 2500.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'REGISTRATION';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'MISC'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 3500.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'MISC';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'LAB'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 2000.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'LAB';
END;

IF @ayId IS NOT NULL AND @bsbaId IS NOT NULL
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'TUITION_PER_UNIT'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 1300.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'TUITION_PER_UNIT';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'REGISTRATION'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 2200.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'REGISTRATION';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'MISC'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 3000.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'MISC';

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CourseFeeSchedules cfs
        INNER JOIN dbo.FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
        WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'LAB'
    )
    INSERT INTO dbo.CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 1200.00, 1 FROM dbo.FeeItemDefinitions WHERE FeeCode = 'LAB';
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
    INSERT INTO dbo.Users (Username, PasswordPlain, DisplayName, RoleName, IsActive)
    VALUES ('admin', 'admin123', 'System Administrator', 'Admin', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Scholarships WHERE ScholarshipName = 'Academic Excellence 25%')
    INSERT INTO dbo.Scholarships (ScholarshipName, DeductionType, Value, IsActive)
    VALUES ('Academic Excellence 25%', 'PERCENT', 25.00, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Scholarships WHERE ScholarshipName = 'Financial Aid 5000')
    INSERT INTO dbo.Scholarships (ScholarshipName, DeductionType, Value, IsActive)
    VALUES ('Financial Aid 5000', 'FIXED', 5000.00, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Discounts WHERE DiscountName = 'Early Enrollment 5%')
    INSERT INTO dbo.Discounts (DiscountName, DeductionType, Value, IsActive)
    VALUES ('Early Enrollment 5%', 'PERCENT', 5.00, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Discounts WHERE DiscountName = 'Cash Payment 1000')
    INSERT INTO dbo.Discounts (DiscountName, DeductionType, Value, IsActive)
    VALUES ('Cash Payment 1000', 'FIXED', 1000.00, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT101')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT101', 'Introduction to Computing', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT102')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT102', 'Computer Programming 1', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT201')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT201', 'Data Structures and Algorithms', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT202')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT202', 'Object Oriented Programming', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT301')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT301', 'Database Management Systems', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT302')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT302', 'Web Systems and Technologies', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT401')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT401', 'Capstone Project 1', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'IT402')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('IT402', 'Capstone Project 2', 3.0, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'BA101')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('BA101', 'Principles of Management', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'BA102')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('BA102', 'Basic Microeconomics', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'BA201')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('BA201', 'Human Resource Management', 3.0, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = 'BA202')
    INSERT INTO dbo.Subjects (SubjectCode, Description, Units, IsActive) VALUES ('BA202', 'Financial Accounting', 3.0, 1);

DECLARE @it101 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT101');
DECLARE @it102 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT102');
DECLARE @it201 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT201');
DECLARE @it202 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT202');
DECLARE @it301 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT301');
DECLARE @it302 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT302');
DECLARE @it401 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT401');
DECLARE @it402 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'IT402');

DECLARE @ba101 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'BA101');
DECLARE @ba102 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'BA102');
DECLARE @ba201 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'BA201');
DECLARE @ba202 INT = (SELECT TOP 1 SubjectId FROM dbo.Subjects WHERE SubjectCode = 'BA202');

IF @bsitId IS NOT NULL
BEGIN
    IF @it101 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it101)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it101, 1, 'FirstSemester');
    IF @it102 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it102)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it102, 1, 'SecondSemester');
    IF @it201 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it201)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it201, 2, 'FirstSemester');
    IF @it202 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it202)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it202, 2, 'SecondSemester');
    IF @it301 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it301)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it301, 3, 'FirstSemester');
    IF @it302 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it302)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it302, 3, 'SecondSemester');
    IF @it401 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it401)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it401, 4, 'FirstSemester');
    IF @it402 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsitId AND SubjectId=@it402)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsitId, @it402, 4, 'SecondSemester');
END

IF @bsbaId IS NOT NULL
BEGIN
    IF @ba101 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsbaId AND SubjectId=@ba101)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsbaId, @ba101, 1, 'FirstSemester');
    IF @ba102 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsbaId AND SubjectId=@ba102)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsbaId, @ba102, 1, 'SecondSemester');
    IF @ba201 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsbaId AND SubjectId=@ba201)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsbaId, @ba201, 2, 'FirstSemester');
    IF @ba202 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CourseSubjects WHERE CourseId=@bsbaId AND SubjectId=@ba202)
        INSERT INTO dbo.CourseSubjects (CourseId, SubjectId, YearLevel, Semester) VALUES (@bsbaId, @ba202, 2, 'SecondSemester');
END
";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(schemaAndSeedSql, con))
            {
                con.Open();
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }

            const string cascadeStudentChildrenSql = @"
DECLARE @name sysname;
DECLARE @sql NVARCHAR(400);

WHILE EXISTS (
  SELECT 1 FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.LedgerEntries')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students'))
BEGIN
  SELECT TOP 1 @name = fk.name FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.LedgerEntries')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students');
  SET @sql = N'ALTER TABLE dbo.LedgerEntries DROP CONSTRAINT ' + QUOTENAME(@name);
  EXEC sp_executesql @sql;
END;
ALTER TABLE dbo.LedgerEntries WITH CHECK ADD CONSTRAINT FK_LedgerEntries_Students_CascadeDel
  FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE;

WHILE EXISTS (
  SELECT 1 FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Payments')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students'))
BEGIN
  SELECT TOP 1 @name = fk.name FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Payments')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students');
  SET @sql = N'ALTER TABLE dbo.Payments DROP CONSTRAINT ' + QUOTENAME(@name);
  EXEC sp_executesql @sql;
END;
ALTER TABLE dbo.Payments WITH CHECK ADD CONSTRAINT FK_Payments_Students_CascadeDel
  FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE;

WHILE EXISTS (
  SELECT 1 FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Assessments')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students'))
BEGIN
  SELECT TOP 1 @name = fk.name FROM sys.foreign_keys fk
  WHERE fk.parent_object_id = OBJECT_ID(N'dbo.Assessments')
    AND fk.referenced_object_id = OBJECT_ID(N'dbo.Students');
  SET @sql = N'ALTER TABLE dbo.Assessments DROP CONSTRAINT ' + QUOTENAME(@name);
  EXEC sp_executesql @sql;
END;
ALTER TABLE dbo.Assessments WITH CHECK ADD CONSTRAINT FK_Assessments_Students_CascadeDel
  FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId) ON DELETE CASCADE;
";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(cascadeStudentChildrenSql, con))
            {
                con.Open();
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
