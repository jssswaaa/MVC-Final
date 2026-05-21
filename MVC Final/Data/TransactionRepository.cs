using System;
using System.Data.SqlClient;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Data
{
    public class TransactionRepository
    {
        /// <summary>
        /// Returns the student's AcademicYearId from the Students table.
        /// </summary>
        private int GetStudentAcademicYearId(int studentId, SqlConnection con, SqlTransaction tx)
        {
            const string sql = "SELECT AcademicYearId FROM Students WHERE StudentId = @StudentId";
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                var result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 1;
            }
        }

        public void CreatePayment(PaymentVm vm)
        {
            using (var con = SqlDb.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        // Resolve AcademicYearId from the student record
                        int academicYearId = vm.AcademicYearId > 0
                            ? vm.AcademicYearId
                            : GetStudentAcademicYearId(vm.StudentId, con, tx);

                        var paymentSql = @"INSERT INTO Payments
                            (StudentId, AcademicYearId, PaymentDate, ORNumber, Amount, PaymentMethod, ReferenceNumber, PayerName, Remarks)
                            VALUES (@StudentId, @AcademicYearId, @PaymentDate, @ORNumber, @Amount, @PaymentMethod, @ReferenceNumber, @PayerName, @Remarks);
                            SELECT SCOPE_IDENTITY();";

                        int paymentId;
                        using (var cmd = new SqlCommand(paymentSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@StudentId", vm.StudentId);
                            cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                            cmd.Parameters.AddWithValue("@PaymentDate",
                                vm.PaymentDate.HasValue ? (object)vm.PaymentDate.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@ORNumber", vm.ORNumber ?? string.Empty);
                            cmd.Parameters.Add("@Amount", System.Data.SqlDbType.Decimal).Value = vm.Amount;
                            cmd.Parameters.AddWithValue("@PaymentMethod", vm.PaymentMethod);
                            cmd.Parameters.AddWithValue("@ReferenceNumber", (object)vm.ReferenceNumber ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@PayerName", (object)vm.PayerName ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Remarks", (object)vm.Remarks ?? DBNull.Value);
                            paymentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        var ledgerSql = @"INSERT INTO LedgerEntries
                            (StudentId, AcademicYearId, EntryDate, EntryType, Description, AmountSigned)
                            VALUES (@StudentId, @AcademicYearId, SYSUTCDATETIME(), 'PAYMENT', @Description, @AmountSigned)";
                        using (var cmd = new SqlCommand(ledgerSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@StudentId", vm.StudentId);
                            cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                            cmd.Parameters.AddWithValue("@Description",
                                string.Format("Payment OR#{0} via {1} #{2}", vm.ORNumber, vm.PaymentMethod, paymentId));
                            cmd.Parameters.Add("@AmountSigned", System.Data.SqlDbType.Decimal).Value = vm.Amount * -1m;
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

        public decimal GetCurrentBalance(int studentId, int academicYearId)
        {
            const string sql = "SELECT ISNULL(SUM(AmountSigned),0) FROM LedgerEntries WHERE StudentId = @StudentId AND AcademicYearId = @AcademicYearId";
            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@AcademicYearId", academicYearId);
                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public System.Collections.Generic.List<MVC_Final.Models.Entities.LedgerEntry> GetLedgerEntries(int studentId)
        {
            var list = new System.Collections.Generic.List<MVC_Final.Models.Entities.LedgerEntry>();
            const string sql = "SELECT LedgerEntryId, StudentId, AcademicYearId, EntryDate, EntryType, Description, AmountSigned FROM LedgerEntries WHERE StudentId = @StudentId ORDER BY EntryDate ASC";

            using (var con = SqlDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new MVC_Final.Models.Entities.LedgerEntry
                        {
                            LedgerEntryId = dr.GetInt64(0),
                            StudentId = dr.GetInt32(1),
                            AcademicYearId = dr.GetInt32(2),
                            EntryDate = dr.GetDateTime(3),
                            EntryType = dr.GetString(4),
                            Description = dr.GetString(5),
                            AmountSigned = dr.GetDecimal(6)
                        });
                    }
                }
            }
            return list;
        }
    }
}
