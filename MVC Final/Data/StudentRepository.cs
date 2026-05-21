using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using MVC_Final.Models.Entities;

using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class StudentRepository
    {
        public string CreateStudent(StudentRegistrationVm vm)
        {
            const string sql = @"
                DECLARE @NextNumber INT;
                SELECT @NextNumber = ISNULL(MAX(TRY_CONVERT(INT, StudentNumber)), 999999) + 1
                FROM Students WITH (UPDLOCK, HOLDLOCK);

                DECLARE @NewStudentNumber NVARCHAR(30) = RIGHT('0000000' + CAST(@NextNumber AS VARCHAR(7)), 7);

                INSERT INTO Students
                    (StudentNumber, FirstName, MiddleName, LastName, YearLevel, UnitsEnrolled, CourseId, AcademicYearId, IsActive, CreatedAt)
                VALUES
                    (@NewStudentNumber, @FirstName, @MiddleName, @LastName, @YearLevel, @UnitsEnrolled, @CourseId, @AcademicYearId, 1, SYSUTCDATETIME());

                SELECT @NewStudentNumber;";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@FirstName", vm.FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", (object)vm.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", vm.LastName);
                cmd.Parameters.AddWithValue("@YearLevel", vm.YearLevel);
                cmd.Parameters.AddWithValue("@UnitsEnrolled", vm.UnitsEnrolled);
                cmd.Parameters.AddWithValue("@CourseId", vm.CourseId);
                cmd.Parameters.AddWithValue("@AcademicYearId", vm.AcademicYearId);
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        public string GetNextStudentNumber()
        {
            const string sql = @"SELECT RIGHT('0000000' + CAST(ISNULL(MAX(TRY_CONVERT(INT, StudentNumber)), 999999) + 1 AS VARCHAR(7)), 7)
                                 FROM Students";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        public List<Student> GetAllStudents()
        {
            var result = new List<Student>();
            const string sql = @"SELECT StudentId, StudentNumber, FirstName, MiddleName, LastName, YearLevel, UnitsEnrolled, CourseId, AcademicYearId, IsActive, CreatedAt
                                 FROM Students WHERE IsActive = 1 ORDER BY LastName, FirstName";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Add(new Student
                        {
                            StudentId = dr.GetInt32(0),
                            StudentNumber = dr.GetString(1),
                            FirstName = dr.GetString(2),
                            MiddleName = dr.IsDBNull(3) ? null : dr.GetString(3),
                            LastName = dr.GetString(4),
                            YearLevel = dr.GetByte(5),
                            UnitsEnrolled = dr.GetDecimal(6),
                            CourseId = dr.GetInt32(7),
                            AcademicYearId = dr.GetInt32(8),
                            IsActive = dr.GetBoolean(9),
                            CreatedAt = dr.GetDateTime(10)
                        });
                    }
                }
            }

            return result;
        }

        public Student GetStudentById(int studentId)
        {
            const string sql = @"SELECT StudentId, StudentNumber, FirstName, MiddleName, LastName, YearLevel, UnitsEnrolled, CourseId, AcademicYearId, IsActive, CreatedAt
                                 FROM Students WHERE StudentId = @StudentId AND IsActive = 1";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        return null;
                    }

                    return new Student
                    {
                        StudentId = dr.GetInt32(0),
                        StudentNumber = dr.GetString(1),
                        FirstName = dr.GetString(2),
                        MiddleName = dr.IsDBNull(3) ? null : dr.GetString(3),
                        LastName = dr.GetString(4),
                        YearLevel = dr.GetByte(5),
                        UnitsEnrolled = dr.GetDecimal(6),
                        CourseId = dr.GetInt32(7),
                        AcademicYearId = dr.GetInt32(8),
                        IsActive = dr.GetBoolean(9),
                        CreatedAt = dr.GetDateTime(10)
                    };
                }
            }
        }

        public void UpdateStudent(StudentRegistrationVm vm)
        {
            const string sql = @"UPDATE Students
                                 SET FirstName = @FirstName,
                                     MiddleName = @MiddleName,
                                     LastName = @LastName,
                                     YearLevel = @YearLevel,
                                     UnitsEnrolled = @UnitsEnrolled,
                                     CourseId = @CourseId,
                                     AcademicYearId = @AcademicYearId
                                 WHERE StudentId = @StudentId AND IsActive = 1";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", vm.StudentId);
                cmd.Parameters.AddWithValue("@FirstName", vm.FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", (object)vm.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", vm.LastName);
                cmd.Parameters.AddWithValue("@YearLevel", vm.YearLevel);
                cmd.Parameters.AddWithValue("@UnitsEnrolled", vm.UnitsEnrolled);
                cmd.Parameters.AddWithValue("@CourseId", vm.CourseId);
                cmd.Parameters.AddWithValue("@AcademicYearId", vm.AcademicYearId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Removes the student row. Requires FK CASCADE from LedgerEntries, Payments, Assessments (see DatabaseInitializer).
        /// </summary>
        public void DeleteStudent(int studentId)
        {
            const string sql = @"DELETE FROM Students WHERE StudentId = @StudentId";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int CountActive()
        {
            const string sql = "SELECT COUNT(1) FROM Students WHERE IsActive = 1";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<Course> GetCourses()
        {
            var courses = new List<Course>();
            const string sql = "SELECT CourseId, CourseCode, CourseName, IsActive FROM Courses WHERE IsActive = 1 ORDER BY CourseName";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseId = dr.GetInt32(0),
                            CourseCode = dr.GetString(1),
                            CourseName = dr.GetString(2),
                            IsActive = dr.GetBoolean(3)
                        });
                    }
                }
            }

            return courses;
        }

        public List<AcademicYear> GetAcademicYears()
        {
            var years = new List<AcademicYear>();
            const string sql = "SELECT AcademicYearId, YearLabel, IsActive FROM AcademicYears WHERE IsActive = 1 ORDER BY YearLabel DESC";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        years.Add(new AcademicYear
                        {
                            AcademicYearId = dr.GetInt32(0),
                            YearLabel = dr.GetString(1),
                            IsActive = dr.GetBoolean(2)
                        });
                    }
                }
            }

            return years;
        }
        public List<Subject> GetCourseSubjects(int courseId, int yearLevel)
        {
            var subjects = new List<Subject>();
            const string sql = @"SELECT s.SubjectId, s.SubjectCode, s.Description, s.Units, s.IsActive 
                                 FROM Subjects s
                                 INNER JOIN CourseSubjects cs ON cs.SubjectId = s.SubjectId
                                 WHERE cs.CourseId = @CourseId AND cs.YearLevel = @YearLevel AND s.IsActive = 1
                                 ORDER BY s.SubjectCode";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                cmd.Parameters.AddWithValue("@YearLevel", yearLevel);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        subjects.Add(new Subject
                        {
                            SubjectId = dr.GetInt32(0),
                            SubjectCode = dr.GetString(1),
                            Description = dr.GetString(2),
                            Units = dr.GetDecimal(3),
                            IsActive = dr.GetBoolean(4)
                        });
                    }
                }
            }

            return subjects;
        }
    }
}
