-- Core reporting queries for Student Accounting System

-- Student Ledger Report
SELECT
    le.StudentId,
    le.AcademicYearId,
    le.EntryDate,
    le.EntryType,
    le.Description,
    CASE WHEN le.AmountSigned > 0 THEN le.AmountSigned ELSE 0 END AS ChargeOrDebit,
    CASE WHEN le.AmountSigned < 0 THEN ABS(le.AmountSigned) ELSE 0 END AS Credit,
    SUM(le.AmountSigned) OVER (
        PARTITION BY le.StudentId, le.AcademicYearId
        ORDER BY le.EntryDate, le.LedgerEntryId
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS RunningBalance
FROM LedgerEntries le
WHERE le.StudentId = @StudentId
  AND le.AcademicYearId = @AcademicYearId
ORDER BY le.EntryDate, le.LedgerEntryId;

-- Assessment Report
SELECT
    s.StudentNumber,
    CONCAT(s.LastName, ', ', s.FirstName) AS StudentName,
    a.TermCode,
    a.TotalAssessed,
    a.AssessmentDate
FROM Assessments a
INNER JOIN Students s ON s.StudentId = a.StudentId
WHERE a.AcademicYearId = @AcademicYearId
ORDER BY s.StudentNumber, a.AssessmentDate;
