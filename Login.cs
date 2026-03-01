using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas
{
    public partial class Login : Form
    {
        private string strConnect = Database.ConnectionString;

        public Login()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtName.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT Quyen FROM NhanVien WHERE TenDangNhap = @User AND MatKhau = @Pass AND TrangThai = N'Hoạt Động'";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Pass", password);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string quyen = dt.Rows[0]["Quyen"].ToString();
                        MessageBox.Show("Đăng nhập thành công");

                        if (quyen == "Admin")
                        {
                            Admin.MenuAdmin adminForm = new Admin.MenuAdmin();
                            this.Hide();
                            adminForm.Show();
                        }
                        else if (quyen == "NhanVien")
                        {
                            Menu nvForm = new Menu();
                            this.Hide();
                            nvForm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
