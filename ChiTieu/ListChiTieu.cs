using System;
using BanGas;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BanGas.ChiTieu
{
    public partial class ListChiTieu : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ListChiTieu()
        {
            InitializeComponent();
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;
        }

        private void ListChiTieu_Load(object sender, EventArgs e)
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
                    string sql = @"SELECT c.MaChiTieu, c.NgayChi, c.LoaiChi, 
                                   ISNULL(k.TenKH, c.TenKH) as TenKH, 
                                   ISNULL(s.TenSP, c.TenSP) as TenSP, 
                                   c.SoLuong, c.DonGia, c.ThanhTien, c.Lai, c.Chi, c.GhiChu
                                   FROM ChiTieu c
                                   LEFT JOIN KhachHang k ON c.MaKH = k.MaKH
                                   LEFT JOIN SanPham s ON c.MaSP = s.MaSP
                                   ORDER BY c.NgayChi DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTieu.DataSource = dt;
                    FormatColumns();
                    CalcTotal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void LoadDataByDate(DateTime from, DateTime to)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"SELECT c.MaChiTieu, c.NgayChi, c.LoaiChi, 
                                   ISNULL(k.TenKH, c.TenKH) as TenKH, 
                                   ISNULL(s.TenSP, c.TenSP) as TenSP, 
                                   c.SoLuong, c.DonGia, c.ThanhTien, c.Lai, c.Chi, c.GhiChu
                                   FROM ChiTieu c
                                   LEFT JOIN KhachHang k ON c.MaKH = k.MaKH
                                   LEFT JOIN SanPham s ON c.MaSP = s.MaSP
                                   WHERE c.NgayChi >= @from AND c.NgayChi < @to
                                   ORDER BY c.NgayChi DESC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date.AddDays(1));
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTieu.DataSource = dt;
                    FormatColumns();
                    CalcTotal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void FormatColumns()
        {
            if (dgvChiTieu.Columns.Contains("MaChiTieu")) dgvChiTieu.Columns["MaChiTieu"].HeaderText = "Mã";
            if (dgvChiTieu.Columns.Contains("NgayChi"))
            {
                dgvChiTieu.Columns["NgayChi"].HeaderText = "Ngày Chi";
                dgvChiTieu.Columns["NgayChi"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvChiTieu.Columns.Contains("LoaiChi")) dgvChiTieu.Columns["LoaiChi"].HeaderText = "Loại Chi";
            if (dgvChiTieu.Columns.Contains("TenKH")) dgvChiTieu.Columns["TenKH"].HeaderText = "Khách Hàng";
            if (dgvChiTieu.Columns.Contains("TenSP")) dgvChiTieu.Columns["TenSP"].HeaderText = "Sản Phẩm";
            if (dgvChiTieu.Columns.Contains("SoLuong")) dgvChiTieu.Columns["SoLuong"].HeaderText = "Số Lượng";
            if (dgvChiTieu.Columns.Contains("DonGia"))
            {
                dgvChiTieu.Columns["DonGia"].HeaderText = "Đơn Giá";
                dgvChiTieu.Columns["DonGia"].DefaultCellStyle.Format = "#,##0";
            }
            if (dgvChiTieu.Columns.Contains("ThanhTien"))
            {
                dgvChiTieu.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                dgvChiTieu.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
            }
            if (dgvChiTieu.Columns.Contains("Lai"))
            {
                dgvChiTieu.Columns["Lai"].HeaderText = "Lãi";
                dgvChiTieu.Columns["Lai"].DefaultCellStyle.Format = "#,##0";
            }
            if (dgvChiTieu.Columns.Contains("Chi"))
            {
                dgvChiTieu.Columns["Chi"].HeaderText = "Chi (VNĐ)";
                dgvChiTieu.Columns["Chi"].DefaultCellStyle.Format = "#,##0";
                dgvChiTieu.Columns["Chi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTieu.Columns.Contains("GhiChu")) dgvChiTieu.Columns["GhiChu"].HeaderText = "Ghi Chú";
        }

        private void CalcTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvChiTieu.Rows)
            {
                if (row.Cells["Chi"].Value != null && row.Cells["Chi"].Value != DBNull.Value)
                    total += Convert.ToDecimal(row.Cells["Chi"].Value);
            }
            lblTotal.Text = $"💰 Tổng chi tiêu: {total:N0} VNĐ";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadDataByDate(dtpFrom.Value, dtpTo.Value);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddChiTieu frm = new AddChiTieu();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvChiTieu.CurrentRow == null) return;

            int maCT = Convert.ToInt32(dgvChiTieu.CurrentRow.Cells["MaChiTieu"].Value);
            EditChiTieu frm = new EditChiTieu(maCT);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvChiTieu.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khoản chi tiêu này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maCT = Convert.ToInt32(dgvChiTieu.CurrentRow.Cells["MaChiTieu"].Value);
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        conn.Open();
                        string sql = "DELETE FROM ChiTieu WHERE MaChiTieu = @MaChiTieu";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaChiTieu", maCT);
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
                this.Parent.Controls.Remove(this);
        }
    }
}
