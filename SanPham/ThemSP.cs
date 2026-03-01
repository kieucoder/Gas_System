using System;
using BanGas;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BanGas.SanPham
{
    public partial class ThemSP : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        public ThemSP()
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        void LoadSanPham()
        {
            string sql = @"
                SELECT MaSP, TenSP, MaLoai, HinhAnh, DonViTinh,
                       GiaNhap, GiaSi, GiaBanLe, SoLuongTon, TrangThai
                FROM SanPham
                ORDER BY MaSP DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvSanPham.DataSource = dt;
            if (dgvSanPham.Columns.Contains("MaSP"))
            {
                dgvSanPham.Columns["MaSP"].Visible = true;
                dgvSanPham.Columns["MaSP"].HeaderText = "Mã sản phẩm";
            }
            
            if (dgvSanPham.Columns.Contains("TenSP"))
            {
                dgvSanPham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvSanPham.Columns["TenSP"].MinimumWidth = 200;
            }

            if (dgvSanPham.Columns.Contains("DonViTinh")) dgvSanPham.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            if (dgvSanPham.Columns.Contains("GiaNhap")) { dgvSanPham.Columns["GiaNhap"].DefaultCellStyle.Format = "#,##0"; dgvSanPham.Columns["GiaNhap"].HeaderText = "Giá Nhập"; }
            if (dgvSanPham.Columns.Contains("GiaSi")) { dgvSanPham.Columns["GiaSi"].DefaultCellStyle.Format = "#,##0"; dgvSanPham.Columns["GiaSi"].HeaderText = "Giá Sỉ"; }
            if (dgvSanPham.Columns.Contains("GiaBanLe")) { dgvSanPham.Columns["GiaBanLe"].DefaultCellStyle.Format = "#,##0"; dgvSanPham.Columns["GiaBanLe"].HeaderText = "Giá Bán Lẻ"; }
            
            dgvSanPham.DefaultCellStyle.ForeColor = Color.Black;
            if (dgvSanPham.Columns.Contains("SoLuongTon")) dgvSanPham.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
            if (dgvSanPham.Columns.Contains("TrangThai")) dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvSanPham.Columns.Contains("MaLoai")) dgvSanPham.Columns["MaLoai"].HeaderText = "Mã Loại";
            if (dgvSanPham.Columns.Contains("HinhAnh")) dgvSanPham.Columns["HinhAnh"].HeaderText = "Hình Ảnh";

            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvSanPham.ColumnHeadersHeight = 60;
        }

        void LoadLoaiSanPham()
        {
            string sql = @"SELECT MaLoai, TenLoai FROM LoaiSanPham WHERE TrangThai = N'Hoạt Động'";
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dt.Columns.Add("LoaiHienThi", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                r["LoaiHienThi"] = $"ML{(int)r["MaLoai"]:00} - {r["TenLoai"]}";
            }

            cboChonLoaiSP.DataSource = dt;
            cboChonLoaiSP.DisplayMember = "LoaiHienThi";
            cboChonLoaiSP.ValueMember = "MaLoai";
            cboChonLoaiSP.SelectedIndex = -1;
        }

        private void ThemSP_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Hoạt Động");
            cboTrangThai.Items.Add("Ngừng Hoạt Động");
            cboTrangThai.SelectedIndex = 0;
            LoadSanPham();
        }

        void ClearForm()
        {
            txtTenSanPham.Clear();
            txtDonViTinh.Clear();
            txtGiaNhap.Clear();
            txtGiaSi.Clear();
            txtGiaBanLe.Clear();
            txtSoLuong.Clear();
            txtHinhAnh.Clear();
            cboChonLoaiSP.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = 0;
            picProduct.Image = null;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTenSanPham.Text.Trim() == "" ||
                cboChonLoaiSP.SelectedIndex == -1 ||
                txtGiaNhap.Text.Trim() == "" ||
                txtGiaSi.Text.Trim() == "" ||
                txtGiaBanLe.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(txtGiaNhap.Text.Replace(",", ""), out double giaNhap) ||
                !double.TryParse(txtGiaSi.Text.Replace(",", ""), out double giaSi) ||
                !double.TryParse(txtGiaBanLe.Text.Replace(",", ""), out double giaBanLe))
            {
                MessageBox.Show("Giá phải là số!");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Replace(",", ""), out int soLuongTon))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!");
                return;
            }

            int maLoai = (int)cboChonLoaiSP.SelectedValue;
            string tenSP = txtTenSanPham.Text.Trim();
            string donViTinh = txtDonViTinh.Text.Trim();
            string trangThai = cboTrangThai.Text;
            string hinhAnh = txtHinhAnh.Text;

            string sql = @"INSERT INTO SanPham
                (TenSP, MaLoai, HinhAnh, DonViTinh,
                 GiaNhap, GiaSi, GiaBanLe, SoLuongTon, TrangThai)
                VALUES
                (@ten, @maLoai, @img, @dvt,
                 @gn, @gs, @gbl, @sl, @tt)";

            SqlCommand cmd = new SqlCommand(sql, sqlConn);
            cmd.Parameters.AddWithValue("@ten", tenSP);
            cmd.Parameters.AddWithValue("@maLoai", maLoai);
            cmd.Parameters.AddWithValue("@img", hinhAnh);
            cmd.Parameters.AddWithValue("@dvt", donViTinh);
            cmd.Parameters.AddWithValue("@gn", giaNhap);
            cmd.Parameters.AddWithValue("@gs", giaSi);
            cmd.Parameters.AddWithValue("@gbl", giaBanLe);
            cmd.Parameters.AddWithValue("@sl", soLuongTon);
            cmd.Parameters.AddWithValue("@tt", trangThai);

            sqlConn.Open();
            cmd.ExecuteNonQuery();
            sqlConn.Close();
            LoadSanPham();
            MessageBox.Show("✅ Thêm sản phẩm thành công!");
            ClearForm();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Database.ImageFolderPath;
            ofd.Filter = "Image files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
            ofd.Title = "Chọn hình ảnh sản phẩm";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string destFolder = Database.ImageFolderPath;
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(destFolder, fileName);

                try
                {
                    if (Path.GetFullPath(ofd.FileName) != Path.GetFullPath(destPath))
                    {
                        File.Copy(ofd.FileName, destPath, true);
                    }

                    using (var fs = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                    {
                        picProduct.Image = Image.FromStream(fs);
                    }
                    picProduct.SizeMode = PictureBoxSizeMode.Zoom;
                    txtHinhAnh.Text = fileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chọn ảnh: " + ex.Message);
                }
            }
        }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGiaNhap.Text)) return;
            string text = txtGiaNhap.Text.Replace(",", "");
            if (!decimal.TryParse(text, out decimal value)) return;
            txtGiaNhap.TextChanged -= txtGiaNhap_TextChanged;
            txtGiaNhap.Text = value.ToString("#,##0");
            txtGiaNhap.SelectionStart = txtGiaNhap.Text.Length;
            txtGiaNhap.TextChanged += txtGiaNhap_TextChanged;
        }

        private void txtGiaSi_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGiaSi.Text)) return;
            string text = txtGiaSi.Text.Replace(",", "");
            if (!decimal.TryParse(text, out decimal value)) return;
            txtGiaSi.TextChanged -= txtGiaSi_TextChanged;
            txtGiaSi.Text = value.ToString("#,##0");
            txtGiaSi.SelectionStart = txtGiaSi.Text.Length;
            txtGiaSi.TextChanged += txtGiaSi_TextChanged;
        }

        private void txtGiaBanLe_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGiaBanLe.Text)) return;
            string text = txtGiaBanLe.Text.Replace(",", "");
            if (!decimal.TryParse(text, out decimal value)) return;
            txtGiaBanLe.TextChanged -= txtGiaBanLe_TextChanged;
            txtGiaBanLe.Text = value.ToString("#,##0");
            txtGiaBanLe.SelectionStart = txtGiaBanLe.Text.Length;
            txtGiaBanLe.TextChanged += txtGiaBanLe_TextChanged;
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtGiaBanLe_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtGiaSi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
