using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class UserRepository
    {
        public List<UserListVm> GetUsers()
        {
            var result = new List<UserListVm>();
            const string sql = @"SELECT UserId, Username, DisplayName, RoleName, IsActive, CreatedAt
                                 FROM Users
                                 ORDER BY CreatedAt DESC";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Add(new UserListVm
                        {
                            UserId = dr.GetInt32(0),
                            Username = dr.GetString(1),
                            DisplayName = dr.GetString(2),
                            RoleName = dr.GetString(3),
                            IsActive = dr.GetBoolean(4),
                            CreatedAt = dr.GetDateTime(5)
                        });
                    }
                }
            }

            return result;
        }

        public UserAdminVm GetUserForEdit(int userId)
        {
            const string sql = @"SELECT UserId, Username, DisplayName, RoleName, IsActive
                                 FROM Users WHERE UserId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", userId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new UserAdminVm
                    {
                        UserId = dr.GetInt32(0),
                        Username = dr.GetString(1),
                        DisplayName = dr.GetString(2),
                        RoleName = dr.GetString(3),
                        IsActive = dr.GetBoolean(4)
                    };
                }
            }
        }

        public void CreateUser(UserAdminVm vm)
        {
            const string sql = @"INSERT INTO Users (Username, PasswordPlain, DisplayName, RoleName, IsActive)
                                 VALUES (@Username, @Password, @DisplayName, @RoleName, @IsActive)";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Username", vm.Username);
                cmd.Parameters.AddWithValue("@Password", vm.Password ?? string.Empty);
                cmd.Parameters.AddWithValue("@DisplayName", vm.DisplayName);
                cmd.Parameters.AddWithValue("@RoleName", vm.RoleName);
                cmd.Parameters.AddWithValue("@IsActive", vm.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUser(UserAdminVm vm)
        {
            if (!string.IsNullOrWhiteSpace(vm.Password))
            {
                const string sql = @"UPDATE Users SET DisplayName = @DisplayName, RoleName = @RoleName,
                                     IsActive = @IsActive, PasswordPlain = @Password WHERE UserId = @Id";
                using (var con = SqlDb.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", vm.UserId);
                    cmd.Parameters.AddWithValue("@DisplayName", vm.DisplayName);
                    cmd.Parameters.AddWithValue("@RoleName", vm.RoleName);
                    cmd.Parameters.AddWithValue("@IsActive", vm.IsActive);
                    cmd.Parameters.AddWithValue("@Password", vm.Password);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                const string sql = @"UPDATE Users SET DisplayName = @DisplayName, RoleName = @RoleName,
                                     IsActive = @IsActive WHERE UserId = @Id";
                using (var con = SqlDb.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", vm.UserId);
                    cmd.Parameters.AddWithValue("@DisplayName", vm.DisplayName);
                    cmd.Parameters.AddWithValue("@RoleName", vm.RoleName);
                    cmd.Parameters.AddWithValue("@IsActive", vm.IsActive);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetUserActive(int userId, bool active)
        {
            const string sql = "UPDATE Users SET IsActive = @Active WHERE UserId = @Id";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@Active", active);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int CountActiveAdmins()
        {
            const string sql = @"SELECT COUNT(1) FROM Users WHERE IsActive = 1 AND RoleName = 'Admin'";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool IsValidLogin(string username, string password)
        {
            const string sql = @"SELECT COUNT(1)
                                 FROM Users
                                 WHERE Username = @Username
                                   AND PasswordPlain = @PasswordPlain
                                   AND IsActive = 1";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordPlain", password);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
