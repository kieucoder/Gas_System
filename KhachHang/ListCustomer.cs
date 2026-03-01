using System;
using BanGas;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BanGas.KhachHang
{
    public partial class ListCustomer : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ListCustomer()
        {
            InitializeComponent();
            dgvKhachHang.CellPainting += dgvKhachHang_CellPainting;
        }

        private void ListCustomer_Load(object sender, EventArgs e)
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
                    string sql = @"
                        SELECT k.MaKH, k.TenKH, k.SDT, k.DiaChi, k.TrangThai,
                        ISNULL((SELECT SUM(ConNo) FROM HoaDonXuat WHERE SDT = k.SDT), 0) AS TongNo
                        FROM KhachHang k
                        ORDER BY k.MaKH DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKhachHang.DataSource = dt;

                    if (dgvKhachHang.Columns.Contains("MaKH"))       dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
                    if (dgvKhachHang.Columns.Contains("TenKH"))       dgvKhachHang.Columns["TenKH"].HeaderText = "Tên Khách Hàng";
                    if (dgvKhachHang.Columns.Contains("SDT"))         dgvKhachHang.Columns["SDT"].HeaderText = "Số Điện Thoại";
                    if (dgvKhachHang.Columns.Contains("DiaChi"))      dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    if (dgvKhachHang.Columns.Contains("TrangThai"))   dgvKhachHang.Columns["TrangThai"].HeaderText = "Trạng Thái";
                    if (dgvKhachHang.Columns.Contains("TongNo"))
                    {
                        dgvKhachHang.Columns["TongNo"].HeaderText = "Tình Trạng Nợ";
                        dgvKhachHang.Columns["TongNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvKhachHang.Columns["TongNo"].FillWeight = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgvKhachHang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Chỉ xử lý cột TongNo (không phải header)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvKhachHang.Columns[e.ColumnIndex].Name != "TongNo") return;

            e.PaintBackground(e.ClipBounds, true);

            decimal no = 0;
            if (e.Value != null && e.Value != DBNull.Value)
                decimal.TryParse(e.Value.ToString(), out no);

            // Xác định màu và text của badge
            Color badgeColor, textColor;
            string badgeText;
            if (no > 0)
            {
                badgeColor = Color.FromArgb(220, 53, 69);   // đỏ
                textColor  = Color.White;
                badgeText  = $"{no:N0} VNĐ";
            }
            else
            {
                badgeColor = Color.FromArgb(40, 167, 69);   // xanh lá
                textColor  = Color.White;
                badgeText  = "Không nợ";
            }

            // Kích thước badge
            using (Font badgeFont = new Font("Segoe UI", 9F, no > 0 ? FontStyle.Bold : FontStyle.Regular))
            {
                SizeF textSize = e.Graphics.MeasureString(badgeText, badgeFont);
                int bw = (int)textSize.Width + 20;
                int bh = 26;
                int bx = e.CellBounds.X + (e.CellBounds.Width  - bw) / 2;
                int by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2;

                // Vẽ badge bo tròn
                Rectangle badgeRect = new Rectangle(bx, by, bw, bh);
                int radius = bh / 2;
                using (GraphicsPath path = RoundedRect(badgeRect, radius))
                using (SolidBrush brush = new SolidBrush(badgeColor))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }

                // Vẽ text trên badge
                using (SolidBrush textBrush = new SolidBrush(textColor))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment     = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(badgeText, badgeFont, textBrush,
                        new RectangleF(bx, by, bw, bh), sf);
                }
            }

            e.Handled = true;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X,                    bounds.Y,                    d, d, 180, 90);
            path.AddArc(bounds.X + bounds.Width - d, bounds.Y,                    d, d, 270, 90);
            path.AddArc(bounds.X + bounds.Width - d, bounds.Y + bounds.Height - d, d, d,   0, 90);
            path.AddArc(bounds.X,                    bounds.Y + bounds.Height - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ShowCustomerInfo(e.RowIndex);
        }

        private void ShowCustomerInfo(int rowIndex)
        {
            DataGridViewRow row = dgvKhachHang.Rows[rowIndex];

            string maKH      = row.Cells["MaKH"].Value?.ToString() ?? "";
            string tenKH     = row.Cells["TenKH"].Value?.ToString() ?? "";
            string sdt       = row.Cells["SDT"].Value?.ToString() ?? "";
            string diaChi    = row.Cells["DiaChi"].Value?.ToString() ?? "";
            string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
            decimal tongNo   = row.Cells["TongNo"].Value != null && row.Cells["TongNo"].Value != DBNull.Value
                                ? Convert.ToDecimal(row.Cells["TongNo"].Value) : 0;

            lblInfoMaKH.Text     = maKH;
            lblInfoTenKH.Text    = tenKH;
            lblInfoSDT.Text      = $"Số ĐT: {sdt}";
            lblInfoDiaChi.Text   = $"Địa chỉ: {diaChi}";
            lblInfoTrangThai.Text = $"Trạng thái: {trangThai}";

            if (tongNo > 0)
            {
                lblInfoNo.Text      = $"Tổng nợ: {tongNo:N0} VNĐ";
                lblInfoNo.ForeColor = Color.FromArgb(220, 38, 38);
            }
            else
            {
                lblInfoNo.Text      = "Tình trạng: Không nợ";
                lblInfoNo.ForeColor = Color.FromArgb(16, 185, 129);
            }

            panelInfo.Visible = true;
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
                    string sql = @"
                        SELECT k.MaKH, k.TenKH, k.SDT, k.DiaChi, k.TrangThai,
                        ISNULL((SELECT SUM(ConNo) FROM HoaDonXuat WHERE SDT = k.SDT), 0) AS TongNo
                        FROM KhachHang k
                        WHERE k.TenKH LIKE @kw OR k.SDT LIKE @kw
                        ORDER BY k.MaKH DESC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + kw + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKhachHang.DataSource = dt;

                    if (dgvKhachHang.Columns.Contains("TongNo"))
                    {
                        dgvKhachHang.Columns["TongNo"].HeaderText = "Tình Trạng Nợ";
                        dgvKhachHang.Columns["TongNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvKhachHang.Columns["TongNo"].FillWeight = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            AddCustomer frm = new AddCustomer();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEditCustomer_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;

            int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["MaKH"].Value);
            EditCustomer frm = new EditCustomer(maKH);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["MaKH"].Value);
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        conn.Open();
                        string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.ExecuteNonQuery();
                        panelInfo.Visible = false;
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
