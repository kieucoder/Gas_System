using System;
using BanGas;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas.NhanVien
{
    public partial class AddNhanVien : Form
    {
        private string strConnect = Database.ConnectionString;

        public AddNhanVien()
        {
            InitializeComponent();
        }

        private void AddNhanVien_Load(object sender, EventArgs e)
        {
            if (cboGioiTinh.Items.Count > 0) cboGioiTinh.SelectedIndex = 0; // Nam
            if (cboQuyen.Items.Count > 1) cboQuyen.SelectedIndex = 1; // NhanVien
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0; // Hoạt Động
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc (Mã NV, Tên, Tên đăng nhập)!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "INSERT INTO NhanVien (IdNV, TenNV, GioiTinh, NgaySinh, TenDangNhap, MatKhau, Quyen, TrangThai) " +
                                 "VALUES (@IdNV, @TenNV, @GioiTinh, @NgaySinh, @TenDangNhap, @MatKhau, @Quyen, @TrangThai)";
                    
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@IdNV", txtIdNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim()); 
                    cmd.Parameters.AddWithValue("@Quyen", cboQuyen.Text);
                    cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm nhân viên thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
