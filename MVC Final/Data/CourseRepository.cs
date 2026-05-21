using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MVC_Final.Models.Entities;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class CourseRepository
    {
        public int CountActive()
        {
            const string sql = "SELECT COUNT(1) FROM Courses WHERE IsActive = 1";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<Course> GetAllForManagement()
        {
            var list = new List<Course>();
            const string sql = "SELECT CourseId, CourseCode, CourseName, IsActive FROM Courses ORDER BY CourseCode";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Course
                        {
                            CourseId = dr.GetInt32(0),
                            CourseCode = dr.GetString(1),
                            CourseName = dr.GetString(2),
                            IsActive = dr.GetBoolean(3)
                        });
                    }
                }
            }

            return list;
        }

        public Course GetById(int id)
        {
            const string sql = "SELECT CourseId, CourseCode, CourseName, IsActive FROM Courses WHERE CourseId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new Course
                    {
                        CourseId = dr.GetInt32(0),
                        CourseCode = dr.GetString(1),
                        CourseName = dr.GetString(2),
                        IsActive = dr.GetBoolean(3)
                    };
                }
            }
        }

        public void Create(CourseEditVm vm)
        {
            const string sql = @"INSERT INTO Courses (CourseCode, CourseName, IsActive) VALUES (@Code, @Name, @Active)";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Code", vm.CourseCode);
                cmd.Parameters.AddWithValue("@Name", vm.CourseName);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(CourseEditVm vm)
        {
            const string sql = @"UPDATE Courses SET CourseCode = @Code, CourseName = @Name, IsActive = @Active WHERE CourseId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", vm.CourseId);
                cmd.Parameters.AddWithValue("@Code", vm.CourseCode);
                cmd.Parameters.AddWithValue("@Name", vm.CourseName);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int courseId, bool active)
        {
            const string sql = "UPDATE Courses SET IsActive = @Active WHERE CourseId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", courseId);
                cmd.Parameters.AddWithValue("@Active", active);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
