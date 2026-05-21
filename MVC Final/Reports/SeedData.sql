-- Idempotent seed data for local development.

IF NOT EXISTS (SELECT 1 FROM Courses WHERE CourseCode = 'BSIT')
BEGIN
    INSERT INTO Courses (CourseCode, CourseName, IsActive)
    VALUES ('BSIT', 'BS Information Technology', 1);
END;

IF NOT EXISTS (SELECT 1 FROM Courses WHERE CourseCode = 'BSBA')
BEGIN
    INSERT INTO Courses (CourseCode, CourseName, IsActive)
    VALUES ('BSBA', 'BS Business Administration', 1);
END;

IF NOT EXISTS (SELECT 1 FROM AcademicYears WHERE YearLabel = '2026-2027')
BEGIN
    INSERT INTO AcademicYears (YearLabel, IsActive)
    VALUES ('2026-2027', 1);
END;

IF NOT EXISTS (SELECT 1 FROM FeeItemDefinitions WHERE FeeCode = 'TUITION_PER_UNIT')
BEGIN
    INSERT INTO FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive)
    VALUES ('TUITION_PER_UNIT', 'Tuition Per Unit', 1, 1);
END;

IF NOT EXISTS (SELECT 1 FROM FeeItemDefinitions WHERE FeeCode = 'REGISTRATION')
BEGIN
    INSERT INTO FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive)
    VALUES ('REGISTRATION', 'Registration Fee', 0, 1);
END;

IF NOT EXISTS (SELECT 1 FROM FeeItemDefinitions WHERE FeeCode = 'MISC')
BEGIN
    INSERT INTO FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive)
    VALUES ('MISC', 'Miscellaneous Fee', 0, 1);
END;

IF NOT EXISTS (SELECT 1 FROM FeeItemDefinitions WHERE FeeCode = 'LAB')
BEGIN
    INSERT INTO FeeItemDefinitions (FeeCode, FeeName, IsPerUnit, IsActive)
    VALUES ('LAB', 'Laboratory Fee', 0, 1);
END;

DECLARE @ayId INT = (SELECT TOP 1 AcademicYearId FROM AcademicYears WHERE YearLabel = '2026-2027');
DECLARE @bsitId INT = (SELECT TOP 1 CourseId FROM Courses WHERE CourseCode = 'BSIT');
DECLARE @bsbaId INT = (SELECT TOP 1 CourseId FROM Courses WHERE CourseCode = 'BSBA');

-- BSIT fee schedule
IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'TUITION_PER_UNIT'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 1500.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'TUITION_PER_UNIT';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'REGISTRATION'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 2500.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'REGISTRATION';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'MISC'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 3500.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'MISC';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsitId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'LAB'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsitId, @ayId, FeeItemDefinitionId, 2000.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'LAB';
END;

-- BSBA fee schedule
IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'TUITION_PER_UNIT'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 1300.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'TUITION_PER_UNIT';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'REGISTRATION'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 2200.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'REGISTRATION';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'MISC'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 3000.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'MISC';
END;

IF NOT EXISTS (
    SELECT 1
    FROM CourseFeeSchedules cfs
    INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
    WHERE cfs.CourseId = @bsbaId AND cfs.AcademicYearId = @ayId AND f.FeeCode = 'LAB'
)
BEGIN
    INSERT INTO CourseFeeSchedules (CourseId, AcademicYearId, FeeItemDefinitionId, Amount, IsActive)
    SELECT @bsbaId, @ayId, FeeItemDefinitionId, 1200.00, 1
    FROM FeeItemDefinitions
    WHERE FeeCode = 'LAB';
END;
