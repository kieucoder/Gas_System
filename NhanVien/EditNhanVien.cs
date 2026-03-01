using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BanGas;

namespace BanGas.NhanVien
{
    public partial class EditNhanVien : Form
    {
        private string strConnect = Database.ConnectionString;
        private int _maNV;

        public EditNhanVien(int maNV)
        {
            InitializeComponent();
            _maNV = maNV;
        }

        private void EditNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT * FROM NhanVien WHERE MaNV = @MaNV";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNV", _maNV);
                    
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtIdNV.Text = dr["IdNV"].ToString();
                        txtTenNV.Text = dr["TenNV"].ToString();
                        cboGioiTinh.Text = dr["GioiTinh"].ToString();
                        if (dr["NgaySinh"] != DBNull.Value)
                            dtpNgaySinh.Value = Convert.ToDateTime(dr["NgaySinh"]);
                        txtTenDangNhap.Text = dr["TenDangNhap"].ToString();
                        txtMatKhau.Text = dr["MatKhau"].ToString();
                        cboQuyen.Text = dr["Quyen"].ToString();
                        cboTrangThai.Text = dr["TrangThai"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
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
                    string sql = "UPDATE NhanVien SET " +
                                 "IdNV = @IdNV, " +
                                 "TenNV = @TenNV, " +
                                 "GioiTinh = @GioiTinh, " +
                                 "NgaySinh = @NgaySinh, " +
                                 "TenDangNhap = @TenDangNhap, " +
                                 "MatKhau = @MatKhau, " +
                                 "Quyen = @Quyen, " +
                                 "TrangThai = @TrangThai " +
                                 "WHERE MaNV = @MaNV";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@IdNV", txtIdNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                    cmd.Parameters.AddWithValue("@Quyen", cboQuyen.Text);
                    cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);
                    cmd.Parameters.AddWithValue("@MaNV", _maNV);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật nhân viên thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
