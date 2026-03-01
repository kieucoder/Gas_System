using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Check connection before starting
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
                {
                    conn.Open();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "LỖI KẾT NỐI CƠ SỞ DỮ LIỆU SQL SERVER!\n\n" +
                    "Nguyên nhân: Không thể kết nối tới SQL Server. Vui lòng kiểm tra lại Connection String trong App.config.\n\n" +
                    "Chi tiết lỗi: " + ex.Message,
                    "Cảnh báo hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return; // Stop application
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Start with Login form
            Application.Run(new Menu());
        }
    }
}