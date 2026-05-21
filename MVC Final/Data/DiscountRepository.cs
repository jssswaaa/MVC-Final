using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class DiscountRepository
    {
        public List<DiscountListVm> GetAll()
        {
            var list = new List<DiscountListVm>();
            const string sql = @"SELECT DiscountId, DiscountName, DeductionType, Value, IsActive
                                 FROM Discounts ORDER BY DiscountName";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new DiscountListVm
                        {
                            DiscountId = dr.GetInt32(0),
                            DiscountName = dr.GetString(1),
                            DeductionType = dr.GetString(2),
                            Value = dr.GetDecimal(3),
                            IsActive = dr.GetBoolean(4)
                        });
                    }
                }
            }

            return list;
        }

        public DiscountEditVm GetEditVm(int id)
        {
            const string sql = @"SELECT DiscountId, DiscountName, DeductionType, Value, IsActive
                                 FROM Discounts WHERE DiscountId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new DiscountEditVm
                    {
                        DiscountId = dr.GetInt32(0),
                        DiscountName = dr.GetString(1),
                        DeductionType = dr.GetString(2),
                        Value = dr.GetDecimal(3),
                        IsActive = dr.GetBoolean(4)
                    };
                }
            }
        }

        public void Create(DiscountEditVm vm)
        {
            const string sql = @"INSERT INTO Discounts (DiscountName, DeductionType, Value, IsActive)
                                 VALUES (@Name, @Type, @Value, @Active)";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", vm.DiscountName);
                cmd.Parameters.AddWithValue("@Type", vm.DeductionType);
                cmd.Parameters.AddWithValue("@Value", vm.Value);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(DiscountEditVm vm)
        {
            const string sql = @"UPDATE Discounts SET DiscountName = @Name, DeductionType = @Type,
                                 Value = @Value, IsActive = @Active WHERE DiscountId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", vm.DiscountId);
                cmd.Parameters.AddWithValue("@Name", vm.DiscountName);
                cmd.Parameters.AddWithValue("@Type", vm.DeductionType);
                cmd.Parameters.AddWithValue("@Value", vm.Value);
                cmd.Parameters.AddWithValue("@Active", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int id, bool active)
        {
            const string sql = "UPDATE Discounts SET IsActive = @Active WHERE DiscountId = @Id";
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
