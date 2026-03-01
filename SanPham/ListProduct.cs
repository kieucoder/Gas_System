using BanGas.SanPham;
using BanGas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BanGas.Product
{
    public partial class ListProduct : UserControl
    {
        private string strConnect = Database.ConnectionString;
        private int _maSPDangChon = -1;
        private SqlConnection sqlConn;

        public ListProduct()
        {
            InitializeComponent();
            this.sqlConn = new SqlConnection(strConnect);
            this.dgvSanPham.CellFormatting += dgvSanPham_CellFormatting;
        }

        void LoadLoaiSP()
        {
            string sql = "SELECT MaLoai, TenLoai FROM LoaiSanPham WHERE TrangThai = N'Hoạt Động'";
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DataRow r = dt.NewRow();
            r["MaLoai"] = 0;
            r["TenLoai"] = "Tất cả";
            dt.Rows.InsertAt(r, 0);

            cboLoaiSP.DataSource = dt;
            cboLoaiSP.DisplayMember = "TenLoai";
            cboLoaiSP.ValueMember = "MaLoai";
        }

        void LoadSanPham()
        {
            string sql = @"
            SELECT 
                sp.MaSP,
                sp.TenSP,
                sp.HinhAnh,
                lsp.TenLoai,
                sp.GiaNhap,
                sp.GiaSi,
                sp.GiaBanLe,
                sp.SoLuongTon,
                sp.TrangThai
            FROM SanPham sp
            INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
            WHERE 1 = 1 ";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;

            if (!string.IsNullOrWhiteSpace(txtNameProduct.Text))
            {
                sql += " AND sp.TenSP LIKE @TenSP";
                cmd.Parameters.AddWithValue("@TenSP", "%" + txtNameProduct.Text.Trim() + "%");
            }

            if (!string.IsNullOrWhiteSpace(cboStatus.Text) && cboStatus.Text != "Tất cả")
            {
                sql += " AND sp.TrangThai = @TrangThai";
                cmd.Parameters.AddWithValue("@TrangThai", cboStatus.Text);
            }

            if (cboLoaiSP.SelectedValue != null
                && int.TryParse(cboLoaiSP.SelectedValue.ToString(), out int maLoai)
                && maLoai != 0)
            {
                sql += " AND sp.MaLoai = @MaLoai";
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
            }

            sql += " ORDER BY sp.MaSP DESC";
            cmd.CommandText = sql;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (!dt.Columns.Contains("AnhHienThi"))
                dt.Columns.Add("AnhHienThi", typeof(Image));

            string imgFolder = Database.ImageFolderPath;

            foreach (DataRow r in dt.Rows)
            {
                string tenFile = r["HinhAnh"]?.ToString();
                string fullPath = Path.Combine(imgFolder, tenFile);

                if (!string.IsNullOrEmpty(tenFile) && File.Exists(fullPath))
                {
                    using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        r["AnhHienThi"] = Image.FromStream(fs);
                    }
                }
                else
                {
                    r["AnhHienThi"] = null;
                }
            }

            dgvSanPham.DataSource = dt;
            dgvSanPham.Columns["MaSP"].Visible = false;
            dgvSanPham.Columns["HinhAnh"].Visible = false;

            DataGridViewImageColumn imgCol = dgvSanPham.Columns["AnhHienThi"] as DataGridViewImageColumn;
            if (imgCol != null)
            {
                imgCol.HeaderText = "Hình ảnh";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 150;
            }

            dgvSanPham.RowTemplate.Height = 150;
            dgvSanPham.Columns["GiaNhap"].DefaultCellStyle.Format = "#,##0";
            dgvSanPham.Columns["GiaSi"].DefaultCellStyle.Format = "#,##0";
            dgvSanPham.Columns["GiaBanLe"].DefaultCellStyle.Format = "#,##0";

            var headers = new Dictionary<string, string>
            {
                { "TenSP", "Tên sản phẩm" },
                { "TenLoai", "Loại sản phẩm" },
                { "GiaNhap", "Giá nhập" },
                { "GiaSi", "Giá sỉ" },
                { "GiaBanLe", "Giá lẻ" },
                { "SoLuongTon", "Số lượng tồn" },
                { "TrangThai", "Trạng thái" }
            };

            foreach (var item in headers)
            {
                if (dgvSanPham.Columns.Contains(item.Key))
                    dgvSanPham.Columns[item.Key].HeaderText = item.Value;
            }

            if (dgvSanPham.Columns.Contains("AnhHienThi")) dgvSanPham.Columns["AnhHienThi"].DisplayIndex = 0;
            if (dgvSanPham.Columns.Contains("TenSP")) dgvSanPham.Columns["TenSP"].DisplayIndex = 1;
            if (dgvSanPham.Columns.Contains("TenLoai")) dgvSanPham.Columns["TenLoai"].DisplayIndex = 2;
            if (dgvSanPham.Columns.Contains("GiaNhap")) dgvSanPham.Columns["GiaNhap"].DisplayIndex = 3;
            if (dgvSanPham.Columns.Contains("GiaSi")) dgvSanPham.Columns["GiaSi"].DisplayIndex = 4;
            if (dgvSanPham.Columns.Contains("GiaBanLe")) dgvSanPham.Columns["GiaBanLe"].DisplayIndex = 5;
            if (dgvSanPham.Columns.Contains("SoLuongTon")) dgvSanPham.Columns["SoLuongTon"].DisplayIndex = 6;
            if (dgvSanPham.Columns.Contains("TrangThai")) dgvSanPham.Columns["TrangThai"].DisplayIndex = 7;

            CheckLowStock(dt);
        }

        bool daThongBaoTonKho = false;

        private void CheckLowStock(DataTable dt)
        {
            if (daThongBaoTonKho) return;

            var lowStockItems = dt.AsEnumerable()
                .Where(r => r.Field<int>("SoLuongTon") < 10)
                .Select(r => r.Field<string>("TenSP"))
                .ToList();

            if (lowStockItems.Any())
            {
                string message = "Các sản phẩm sau sắp hết hàng (dưới 10):\n- " + string.Join("\n- ", lowStockItems);
                MessageBox.Show(message, "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            daThongBaoTonKho = true;
        }

        private void ListProduct_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
            LoadSanPham();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            ThemSP addSP = new ThemSP(); 
            addSP.ShowDialog();
            LoadSanPham();
        }

        private void cboLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (_maSPDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EditProduct editProduct = new EditProduct(_maSPDangChon);
            if (editProduct.ShowDialog() == DialogResult.OK)
            {
                LoadSanPham(); 
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                Control parent = this.Parent;
                parent.Controls.Remove(this);
                foreach (Control c in parent.Controls)
                {
                    c.Visible = true;
                }
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (_maSPDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                string sqlCheck = "SELECT COUNT(*) FROM ChiTietHDXuat WHERE MaSP = @MaSP";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                cmdCheck.Parameters.AddWithValue("@MaSP", _maSPDangChon);

                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Không thể xóa sản phẩm vì đã tồn tại trong hóa đơn xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;

                string sqlDelete = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn);
                cmdDelete.Parameters.AddWithValue("@MaSP", _maSPDangChon);
                cmdDelete.ExecuteNonQuery();

                MessageBox.Show("Xóa sản phẩm thành công!");
                _maSPDangChon = -1;
                txtNameProduct.Clear();
                LoadSanPham();
            }
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _maSPDangChon = Convert.ToInt32(dgvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value);
                txtNameProduct.Text = dgvSanPham.Rows[e.RowIndex].Cells["TenSP"].Value.ToString();
            }
        }

        private void dgvSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditCategory_Click(null, null);
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void dgvSanPham_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvSanPham.Columns[e.ColumnIndex].Name != "TrangThai") return;
            if (e.Value == null || e.Value == DBNull.Value) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            string status = e.Value.ToString().Trim();
            bool isActive = status.Equals("Hoạt Động", StringComparison.OrdinalIgnoreCase);
            Color bgColor = isActive ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);
            Color fgColor = Color.White;
            int paddingX = 10;
            int badgeHeight = 26;

            Rectangle rect = new Rectangle(
                e.CellBounds.X + paddingX,
                e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2,
                e.CellBounds.Width - paddingX * 2,
                badgeHeight
            );

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var path = GetRoundedRectangle(rect, badgeHeight / 2))
            using (var brush = new SolidBrush(bgColor))
            using (var pen = new Pen(bgColor))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, status, dgvSanPham.Font, rect, fgColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }

        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSanPham.Columns[e.ColumnIndex].Name == "SoLuongTon")
            {
                if (e.Value != null && int.TryParse(e.Value.ToString(), out int soLuong))
                {
                    if (soLuong < 10)
                        dgvSanPham.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                    else
                        dgvSanPham.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
    }
}
