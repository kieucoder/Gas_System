using System;
using BanGas;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BanGas.NhanVien
{
    public partial class ListNhanVien : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ListNhanVien()
        {
            InitializeComponent();
        }

        private void ListNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT MaNV, IdNV, TenNV, GioiTinh, NgaySinh, TenDangNhap, Quyen, TrangThai FROM NhanVien";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvNhanVien.DataSource = dt;

                    if (dgvNhanVien.Columns.Contains("MaNV")) dgvNhanVien.Columns["MaNV"].HeaderText = "ID";
                    if (dgvNhanVien.Columns.Contains("IdNV")) dgvNhanVien.Columns["IdNV"].HeaderText = "Mã NV";
                    if (dgvNhanVien.Columns.Contains("TenNV")) dgvNhanVien.Columns["TenNV"].HeaderText = "Họ Tên";
                    if (dgvNhanVien.Columns.Contains("GioiTinh")) dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
                    if (dgvNhanVien.Columns.Contains("NgaySinh")) 
                    {
                        dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                        dgvNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvNhanVien.Columns.Contains("TenDangNhap")) dgvNhanVien.Columns["TenDangNhap"].HeaderText = "Tài Khoản";
                    if (dgvNhanVien.Columns.Contains("Quyen")) dgvNhanVien.Columns["Quyen"].HeaderText = "Quyền";
                    if (dgvNhanVien.Columns.Contains("TrangThai")) dgvNhanVien.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void Search()
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT MaNV, IdNV, TenNV, GioiTinh, NgaySinh, TenDangNhap, Quyen, TrangThai FROM NhanVien " +
                                 "WHERE TenNV LIKE @kw OR IdNV LIKE @kw OR TenDangNhap LIKE @kw";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvNhanVien.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnAddNhanVien_Click(object sender, EventArgs e)
        {
            AddNhanVien frm = new AddNhanVien();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEditNhanVien_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            if (dgvNhanVien.CurrentRow.Cells["MaNV"].Value != DBNull.Value)
            {
                int maNV = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["MaNV"].Value);
                EditNhanVien frm = new EditNhanVien(maNV);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnDeleteNhanVien_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maNV = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["MaNV"].Value);
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        conn.Open();
                        string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaNV", maNV);
                        cmd.ExecuteNonQuery();
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
            }
        }
    }
}
