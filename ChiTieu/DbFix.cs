using System;
using System.Data;
using System.Data.SqlClient;
using BanGas;

namespace BanGas.ChiTieu
{
    public class DbFix
    {
        public static void FixSchema()
        {
            string strConnect = Database.ConnectionString;
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    
                    // Add TenKH if not exists
                    string sqlAddTenKH = @"IF NOT EXISTS (SELECT * FROM sys.columns 
                                            WHERE object_id = OBJECT_ID(N'[dbo].[ChiTieu]') 
                                            AND name = 'TenKH')
                                            ALTER TABLE ChiTieu ADD TenKH NVARCHAR(MAX);";
                    
                    // Add TenSP if not exists
                    string sqlAddTenSP = @"IF NOT EXISTS (SELECT * FROM sys.columns 
                                            WHERE object_id = OBJECT_ID(N'[dbo].[ChiTieu]') 
                                            AND name = 'TenSP')
                                            ALTER TABLE ChiTieu ADD TenSP NVARCHAR(MAX);";
                    
                    SqlCommand cmd = new SqlCommand(sqlAddTenKH, conn);
                    cmd.ExecuteNonQuery();
                    
                    cmd.CommandText = sqlAddTenSP;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fixing schema: " + ex.Message);
            }
        }
    }
}
