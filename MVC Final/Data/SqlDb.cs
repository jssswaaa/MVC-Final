using System.Configuration;
using System.Data.SqlClient;

namespace MVC_Final.Data
{
    public static class SqlDb
    {
        public static SqlConnection CreateConnection()
        {
            var cs = ConfigurationManager.ConnectionStrings["StudentAccountingDb"]?.ConnectionString;
            return new SqlConnection(cs);
        }

        // Simple health‑check used during development to verify the DB is reachable.
        public static bool TestConnection()
        {
            try
            {
                using (var con = CreateConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
