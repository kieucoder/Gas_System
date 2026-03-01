using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas.KhachHang
{
    public partial class EditCustomer : Form
    {
        private string strConnect = Database.ConnectionString;
        private int _maKH;

        public EditCustomer(int maKH)
        {
            InitializeComponent();
            _maKH = maKH;
        }

        private void EditCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomerInfo();
        }

        private void LoadCustomerInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT TenKH, SDT, DiaChi, TrangThai FROM KhachHang WHERE MaKH = @MaKH";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaKH", _maKH);
                    
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtNameKH.Text = reader["TenKH"].ToString();
                        txtSDT.Text = reader["SDT"].ToString();
                        txtDiaChi.Text = reader["DiaChi"].ToString();
                        cboTrangThai.Text = reader["TrangThai"].ToString();
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNameKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin Tên và SĐT!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "UPDATE KhachHang SET TenKH=@TenKH, SDT=@SDT, DiaChi=@DiaChi, TrangThai=@TrangThai WHERE MaKH=@MaKH";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TenKH", txtNameKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);
                    cmd.Parameters.AddWithValue("@MaKH", _maKH);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thông tin khách hàng thành công!");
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
