using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using System.Configuration;

namespace BanGas
{
    internal class Database
    {
        public static string ConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        public static string ImageFolderPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img");

        public static string BaseDirectory => AppDomain.CurrentDomain.BaseDirectory;

        private SqlConnection sqlConn;

        public Database()
        {
            sqlConn = new SqlConnection(ConnectionString);
        }

        public DataTable ReadData(string sqlSelect)
        {
            DataTable dt = new DataTable();
            try
            {
                if (sqlConn.State == ConnectionState.Closed)
                    sqlConn.Open();

                SqlDataAdapter da = new SqlDataAdapter(sqlSelect, sqlConn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc dữ liệu: " + ex.Message);
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                    sqlConn.Close();
            }
            return dt;
        }

        public void ChangeData(string sql)
        {
            try
            {
                if (sqlConn.State == ConnectionState.Closed)
                    sqlConn.Open();

                SqlCommand cmd = new SqlCommand(sql, sqlConn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi SQL: " + ex.Message);
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                    sqlConn.Close();
            }
        }
    }
}
