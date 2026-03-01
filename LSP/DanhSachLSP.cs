using BanGas.Category;
using BanGas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanGas.SP
{
    public partial class DanhSachLSP : UserControl
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        public DanhSachLSP()
        {
            InitializeComponent();
            sqlConn = new SqlConnection(strConnect);
        }

        void LoadLoaiSP()
        {
            string sql = @"SELECT MaLoai, TenLoai, TrangThai
                   FROM LoaiSanPham
                   ORDER BY MaLoai DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dt.Columns.Add("MaLoaiHienThi", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                int ma = (int)r["MaLoai"];
                r["MaLoaiHienThi"] = "ML" + ma.ToString("00");
            }

            dgvLoaiSP.DataSource = dt;
            dgvLoaiSP.Columns["MaLoai"].Visible = false;
            dgvLoaiSP.Columns["MaLoaiHienThi"].HeaderText = "Mã loại";
            dgvLoaiSP.Columns["TenLoai"].HeaderText = "Tên Loại";
            dgvLoaiSP.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dgvLoaiSP.Columns["MaLoaiHienThi"].DisplayIndex = 0;
            dgvLoaiSP.Columns["TenLoai"].DisplayIndex = 1;
            dgvLoaiSP.Columns["TrangThai"].DisplayIndex = 2;
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            AddCategory addCategory = new AddCategory();
            addCategory.ShowDialog();
            LoadLoaiSP();
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            EditCategory addCategory = new EditCategory();
            addCategory.ShowDialog();
            LoadLoaiSP();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string tenLoai = txtNameCategory.Text.Trim();
            string trangThai = cboTrangThai.SelectedItem?.ToString();

            string sql = @"SELECT MaLoai, TenLoai, TrangThai
                   FROM LoaiSanPham
                   WHERE 1 = 1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;

            if (!string.IsNullOrEmpty(tenLoai))
            {
                sql += " AND TenLoai LIKE @ten";
                cmd.Parameters.AddWithValue("@ten", "%" + tenLoai + "%");
            }

            if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
            {
                sql += " AND TrangThai = @tt";
                cmd.Parameters.AddWithValue("@tt", trangThai);
            }

            cmd.CommandText = sql;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dt.Columns.Add("MaLoaiHienThi", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                int ma = (int)r["MaLoai"];
                r["MaLoaiHienThi"] = $"ML{ma:00}";
            }

            dgvLoaiSP.DataSource = dt;
            dgvLoaiSP.Columns["MaLoai"].Visible = false;
            dgvLoaiSP.Columns["MaLoaiHienThi"].HeaderText = "Mã loại";
            dgvLoaiSP.Columns["TenLoai"].HeaderText = "Tên Loại";
            dgvLoaiSP.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dgvLoaiSP.Columns["MaLoaiHienThi"].DisplayIndex = 0;
            dgvLoaiSP.Columns["TenLoai"].DisplayIndex = 1;
            dgvLoaiSP.Columns["TrangThai"].DisplayIndex = 2;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvLoaiSP.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maLoai = Convert.ToInt32(dgvLoaiSP.CurrentRow.Cells["MaLoai"].Value);
            string tenLoai = dgvLoaiSP.CurrentRow.Cells["TenLoai"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa loại sản phẩm '{tenLoai}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        conn.Open();
                        string checkSql = "SELECT COUNT(*) FROM SanPham WHERE MaLoai = @ma";
                        SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                        checkCmd.Parameters.AddWithValue("@ma", maLoai);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Không thể xóa loại sản phẩm này vì đang có sản phẩm thuộc loại này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string deleteSql = "DELETE FROM LoaiSanPham WHERE MaLoai = @ma";
                        SqlCommand deleteCmd = new SqlCommand(deleteSql, conn);
                        deleteCmd.Parameters.AddWithValue("@ma", maLoai);
                        deleteCmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadLoaiSP();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TimKiemLoaiSP()
        {
            string tenLoai = txtNameCategory.Text.Trim();
            string trangThai = cboTrangThai.SelectedItem?.ToString();

            string sql = @"SELECT MaLoai, TenLoai, TrangThai
                   FROM LoaiSanPham
                   WHERE 1 = 1";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;

            if (!string.IsNullOrEmpty(tenLoai))
            {
                sql += " AND TenLoai LIKE @ten";
                cmd.Parameters.AddWithValue("@ten", "%" + tenLoai + "%");
            }

            if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
            {
                sql += " AND TrangThai = @tt";
                cmd.Parameters.AddWithValue("@tt", trangThai);
            }

            cmd.CommandText = sql;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (!dt.Columns.Contains("MaLoaiHienThi"))
                dt.Columns.Add("MaLoaiHienThi", typeof(string));

            foreach (DataRow r in dt.Rows)
            {
                int ma = (int)r["MaLoai"];
                r["MaLoaiHienThi"] = $"ML{ma:00}";
            }

            dgvLoaiSP.DataSource = dt;
            dgvLoaiSP.Columns["MaLoai"].Visible = false;
            dgvLoaiSP.Columns["MaLoaiHienThi"].HeaderText = "Mã loại";
            dgvLoaiSP.Columns["TenLoai"].HeaderText = "Tên Loại";
            dgvLoaiSP.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dgvLoaiSP.Columns["MaLoaiHienThi"].DisplayIndex = 0;
            dgvLoaiSP.Columns["TenLoai"].DisplayIndex = 1;
            dgvLoaiSP.Columns["TrangThai"].DisplayIndex = 2;
        }

        private void DanhSachLSP_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
        }

        private void txtNameCategory_TextChanged(object sender, EventArgs e)
        {
            TimKiemLoaiSP();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimKiemLoaiSP();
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

        private void dgvLoaiSP_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvLoaiSP.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                if (e.Value != null)
                {
                    e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                    string status = e.Value.ToString().Trim();
                    bool isActive = status == "Hoạt Động";
                    Color bgColor = isActive ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);
                    Color fgColor = Color.White;

                    using (Brush b = new SolidBrush(bgColor))
                    {
                        int padding = 15;
                        int badgeHeight = 28;
                        int badgeWidth = e.CellBounds.Width - (padding * 2);
                        int x = e.CellBounds.X + padding;
                        int y = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;

                        Rectangle rect = new Rectangle(x, y, badgeWidth, badgeHeight);

                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        using (System.Drawing.Drawing2D.GraphicsPath path = GetRoundedRect(rect, badgeHeight / 2))
                        {
                            e.Graphics.FillPath(b, path);
                        }

                        TextRenderer.DrawText(e.Graphics, status, new Font("Segoe UI", 10F, FontStyle.Bold), rect, fgColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                    }
                    e.Handled = true;
                }
            }
        }

        private System.Drawing.Drawing2D.GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
