using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class ScholarshipRepository
    {
        public List<ScholarshipListVm> GetAll()
        {
            var list = new List<ScholarshipListVm>();
            const string sql = @"SELECT ScholarshipId, ScholarshipName, DeductionType, Value, IsActive
                                 FROM Scholarships ORDER BY ScholarshipName";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new ScholarshipListVm
                        {
                            ScholarshipId = dr.GetInt32(0),
                            ScholarshipName = dr.GetString(1),
                            DeductionType = dr.GetString(2),
                            Value = dr.GetDecimal(3),
                            IsActive = dr.GetBoolean(4)
                        });
                    }
                }
            }

            return list;
        }

        public ScholarshipEditVm GetEditVm(int id)
        {
            const string sql = @"SELECT ScholarshipId, ScholarshipName, DeductionType, Value, IsActive
                                 FROM Scholarships WHERE ScholarshipId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new ScholarshipEditVm
                    {
                        ScholarshipId = dr.GetInt32(0),
                        ScholarshipName = dr.GetString(1),
                        DeductionType = dr.GetString(2),
                        Value = dr.GetDecimal(3),
                        IsActive = dr.GetBoolean(4)
                    };
                }
            }
        }

        public void Create(ScholarshipEditVm vm)
        {
            const string sql = @"INSERT INTO Scholarships (ScholarshipName, DeductionType, Value, IsActive)
                                 VALUES (@Name, @Type, @Value, @Active)";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", vm.ScholarshipName);
                cmd.Parameters.AddWithValue("@Type", vm.DeductionType);
                cmd.Parameters.AddWithValue("@Value", vm.Value);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(ScholarshipEditVm vm)
        {
            const string sql = @"UPDATE Scholarships SET ScholarshipName = @Name, DeductionType = @Type,
                                 Value = @Value, IsActive = @Active WHERE ScholarshipId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", vm.ScholarshipId);
                cmd.Parameters.AddWithValue("@Name", vm.ScholarshipName);
                cmd.Parameters.AddWithValue("@Type", vm.DeductionType);
                cmd.Parameters.AddWithValue("@Value", vm.Value);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int id, bool active)
        {
            const string sql = "UPDATE Scholarships SET IsActive = @Active WHERE ScholarshipId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Active", active);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
