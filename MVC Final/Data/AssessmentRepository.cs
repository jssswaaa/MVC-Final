using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class AssessmentRepository
    {
        public class FeeComponentBreakdown
        {
            public decimal UnitsEnrolled { get; set; }
            public decimal TuitionPerUnit { get; set; }
            public decimal RegistrationFee { get; set; }
            public decimal MiscFee { get; set; }
            public decimal LabFee { get; set; }
        }

        public void CreateAssessment(AssessmentVm vm)
        {
            using (var con = SqlDb.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        var assessmentSql = @"INSERT INTO Assessments (StudentId, AcademicYearId, TermCode, AssessmentDate, TotalAssessed, Notes)
                                              VALUES (@StudentId, @AcademicYearId, @TermCode, SYSUTCDATETIME(), @TotalAssessed, @Notes);
                                              SELECT SCOPE_IDENTITY();";

                        int assessmentId;
                        using (var cmd = new SqlCommand(assessmentSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@StudentId", vm.StudentId);
                            cmd.Parameters.AddWithValue("@AcademicYearId", vm.AcademicYearId);
                            cmd.Parameters.AddWithValue("@TermCode", vm.TermCode);
                            cmd.Parameters.AddWithValue("@TotalAssessed", vm.ComputedAmount);
                            cmd.Parameters.AddWithValue("@Notes", (object)vm.Notes ?? DBNull.Value);
                            assessmentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        var ledgerSql = @"INSERT INTO LedgerEntries
                            (StudentId, AcademicYearId, EntryDate, EntryType, Description, AmountSigned)
                            VALUES (@StudentId, @AcademicYearId, SYSUTCDATETIME(), 'CHARGE', @Description, @AmountSigned)";
                        using (var cmd = new SqlCommand(ledgerSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@StudentId", vm.StudentId);
                            cmd.Parameters.AddWithValue("@AcademicYearId", vm.AcademicYearId);
                            cmd.Parameters.AddWithValue("@Description", vm.TermCode + " assessment #" + assessmentId);
                            cmd.Parameters.AddWithValue("@AmountSigned", vm.ComputedAmount);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public decimal GetBaseTotalFees(int studentId, int academicYearId)
        {
            const string sql = @"SELECT ISNULL((
                SELECT (s.UnitsEnrolled * ISNULL(MAX(CASE WHEN f.FeeCode = 'TUITION_PER_UNIT' THEN cfs.Amount END),0))
                     + ISNULL(MAX(CASE WHEN f.FeeCode = 'REGISTRATION' THEN cfs.Amount END),0)
                     + ISNULL(MAX(CASE WHEN f.FeeCode = 'MISC' THEN cfs.Amount END),0)
                     + ISNULL(MAX(CASE WHEN f.FeeCode = 'LAB' THEN cfs.Amount END),0)
                FROM Students s
                INNER JOIN CourseFeeSchedules cfs ON cfs.CourseId = s.CourseId AND cfs.AcademicYearId = @AcademicYearId AND cfs.IsActive = 1
                INNER JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
                WHERE s.StudentId = @StudentId
                GROUP BY s.UnitsEnrolled
            ), 0)";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public FeeComponentBreakdown GetFeeComponents(int studentId, int academicYearId)
        {
            const string sql = @"SELECT TOP 1
                                    s.UnitsEnrolled,
                                    ISNULL(MAX(CASE WHEN f.FeeCode = 'TUITION_PER_UNIT' THEN cfs.Amount END),0) AS TuitionPerUnit,
                                    ISNULL(MAX(CASE WHEN f.FeeCode = 'REGISTRATION' THEN cfs.Amount END),0) AS RegistrationFee,
                                    ISNULL(MAX(CASE WHEN f.FeeCode = 'MISC' THEN cfs.Amount END),0) AS MiscFee,
                                    ISNULL(MAX(CASE WHEN f.FeeCode = 'LAB' THEN cfs.Amount END),0) AS LabFee
                                 FROM Students s
                                 LEFT JOIN CourseFeeSchedules cfs ON cfs.CourseId = s.CourseId
                                     AND cfs.AcademicYearId = @AcademicYearId AND cfs.IsActive = 1
                                 LEFT JOIN FeeItemDefinitions f ON f.FeeItemDefinitionId = cfs.FeeItemDefinitionId
                                 WHERE s.StudentId = @StudentId
                                 GROUP BY s.UnitsEnrolled";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        return new FeeComponentBreakdown();
                    }

                    return new FeeComponentBreakdown
                    {
                        UnitsEnrolled = dr.GetDecimal(0),
                        TuitionPerUnit = dr.GetDecimal(1),
                        RegistrationFee = dr.GetDecimal(2),
                        MiscFee = dr.GetDecimal(3),
                        LabFee = dr.GetDecimal(4)
                    };
                }
            }
        }

        public List<AdjustmentOptionVm> GetScholarships()
        {
            const string sql = @"SELECT ScholarshipId, ScholarshipName, DeductionType, Value
                                 FROM Scholarships WHERE IsActive = 1 ORDER BY ScholarshipName";
            return GetAdjustmentOptions(sql);
        }

        public List<AdjustmentOptionVm> GetDiscounts()
        {
            const string sql = @"SELECT DiscountId, DiscountName, DeductionType, Value
                                 FROM Discounts WHERE IsActive = 1 ORDER BY DiscountName";
            return GetAdjustmentOptions(sql);
        }

        public AdjustmentOptionVm GetScholarshipById(int? scholarshipId)
        {
            if (!scholarshipId.HasValue) return null;
            return GetAdjustmentById("Scholarships", "ScholarshipId", "ScholarshipName", scholarshipId.Value);
        }

        public AdjustmentOptionVm GetDiscountById(int? discountId)
        {
            if (!discountId.HasValue) return null;
            return GetAdjustmentById("Discounts", "DiscountId", "DiscountName", discountId.Value);
        }

        private List<AdjustmentOptionVm> GetAdjustmentOptions(string sql)
        {
            var result = new List<AdjustmentOptionVm>();
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Add(new AdjustmentOptionVm
                        {
                            Id = dr.GetInt32(0),
                            Name = dr.GetString(1),
                            DeductionType = dr.GetString(2),
                            Value = dr.GetDecimal(3)
                        });
                    }
                }
            }

            return result;
        }

        private AdjustmentOptionVm GetAdjustmentById(string tableName, string idField, string nameField, int id)
        {
            var sql = $"SELECT {idField}, {nameField}, DeductionType, Value FROM {tableName} WHERE {idField} = @Id AND IsActive = 1";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        return null;
                    }

                    return new AdjustmentOptionVm
                    {
                        Id = dr.GetInt32(0),
                        Name = dr.GetString(1),
                        DeductionType = dr.GetString(2),
                        Value = dr.GetDecimal(3)
                    };
                }
            }
        }

        public decimal GetAssessedSoFar(int studentId, int academicYearId)
        {
            const string sql = @"SELECT ISNULL(SUM(TotalAssessed),0) FROM Assessments WHERE StudentId = @StudentId AND AcademicYearId = @AcademicYearId";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public List<AssessmentReportVm> GetAllAssessmentsReport()
        {
            var list = new List<AssessmentReportVm>();
            const string sql = @"
                SELECT a.AssessmentId, s.StudentNumber, s.LastName, s.FirstName, c.CourseCode, ay.YearLabel, a.TermCode, a.TotalAssessed, a.AssessmentDate
                FROM Assessments a
                INNER JOIN Students s ON s.StudentId = a.StudentId
                INNER JOIN Courses c ON c.CourseId = s.CourseId
                INNER JOIN AcademicYears ay ON ay.AcademicYearId = a.AcademicYearId
                ORDER BY a.AssessmentDate DESC";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new AssessmentReportVm
                        {
                            AssessmentId = dr.GetInt32(0),
                            StudentNumber = dr.GetString(1),
                            StudentName = dr.GetString(2) + ", " + dr.GetString(3),
                            CourseCode = dr.GetString(4),
                            YearLabel = dr.GetString(5),
                            TermCode = dr.GetString(6),
                            TotalAssessed = dr.GetDecimal(7),
                            AssessmentDate = dr.GetDateTime(8)
                        });
                    }
                }
            }
            return list;
        }
    }
}
