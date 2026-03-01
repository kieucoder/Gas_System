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

namespace BanGas.Product
{
    public partial class EditProduct : Form
    {
        string imgFolder = Database.ImageFolderPath;
        private string strConnect = Database.ConnectionString;

        private SqlConnection sqlConn;

        int maSPDangChon = -1;

        public EditProduct(int maSP)
        {
            this.maSPDangChon = maSP;
            sqlConn = new SqlConnection(strConnect);
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
        }
        void LoadProductDetails(int maSP)
        {
            string sql = @"
                SELECT sp.MaSP, sp.TenSP, sp.MaLoai, sp.HinhAnh, sp.DonViTinh,
                       sp.GiaNhap, sp.GiaSi, sp.GiaBanLe, sp.SoLuongTon, sp.TrangThai
                FROM SanPham sp
                WHERE sp.MaSP = @maSP";

            SqlCommand cmd = new SqlCommand(sql, sqlConn);
            cmd.Parameters.AddWithValue("@maSP", maSP);

            sqlConn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtTenSanPham.Text = dr["TenSP"].ToString();
                txtDonViTinh.Text = dr["DonViTinh"].ToString();
                txtGiaNhap.Text = string.Format("{0:#,##0}", dr["GiaNhap"]);
                txtGiaSi.Text = string.Format("{0:#,##0}", dr["GiaSi"]);
                txtGiaBanLe.Text = string.Format("{0:#,##0}", dr["GiaBanLe"]);
                txtSoLuong.Text = dr["SoLuongTon"].ToString();
                cboTrangThai.Text = dr["TrangThai"].ToString();
                cboChonLoaiSP.SelectedValue = dr["MaLoai"];
                
                string tenFile = dr["HinhAnh"]?.ToString();
                txtHinhAnh.Text = tenFile;

                if (!string.IsNullOrEmpty(tenFile))
                {
                    string fullPath = Path.Combine(imgFolder, tenFile);
                    if (File.Exists(fullPath))
                    {
                        using (var temp = Image.FromFile(fullPath))
                        {
                            picProduct.Image = new Bitmap(temp);
                        }
                    }
                }
            }
            sqlConn.Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (maSPDangChon == -1) return;

            if (cboChonLoaiSP.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!");
                return;
            }

            try
            {
                string sql = @"
                    UPDATE SanPham SET
                        TenSP = @ten,
                        MaLoai = @maLoai,
                        HinhAnh = @img,
                        DonViTinh = @dvt,
                        GiaNhap = @gn,
                        GiaSi = @gs,
                        GiaBanLe = @gbl,
                        SoLuongTon = @sl,
                        TrangThai = @tt
                    WHERE MaSP = @maSP";

                SqlCommand cmd = new SqlCommand(sql, sqlConn);
                cmd.Parameters.AddWithValue("@ten", txtTenSanPham.Text.Trim());
                cmd.Parameters.AddWithValue("@maLoai", cboChonLoaiSP.SelectedValue);
                cmd.Parameters.AddWithValue("@img", txtHinhAnh.Text);
                cmd.Parameters.AddWithValue("@dvt", txtDonViTinh.Text);
                
                cmd.Parameters.AddWithValue("@gn", double.Parse(txtGiaNhap.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@gs", double.Parse(txtGiaSi.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@gbl", double.Parse(txtGiaBanLe.Text.Replace(",", "")));
                cmd.Parameters.AddWithValue("@sl", int.Parse(txtSoLuong.Text.Replace(",", "")));
                
                cmd.Parameters.AddWithValue("@tt", cboTrangThai.Text);
                cmd.Parameters.AddWithValue("@maSP", maSPDangChon);

                sqlConn.Open();
                cmd.ExecuteNonQuery();
                sqlConn.Close();

                MessageBox.Show("✅ Cập nhật sản phẩm thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                if (sqlConn.State == ConnectionState.Open) sqlConn.Close();
                MessageBox.Show("Lỗi khi cập nhật sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = imgFolder;
            ofd.Filter = "Image files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (!Directory.Exists(imgFolder)) Directory.CreateDirectory(imgFolder);

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(imgFolder, fileName);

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

        void LoadLoaiSanPham()
        {
            string sql = @"SELECT MaLoai, TenLoai FROM LoaiSanPham WHERE TrangThai = N'Hoạt động'";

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
        private void EditProduct_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
            if (maSPDangChon != -1)
            {
                LoadProductDetails(maSPDangChon);
            }
        }

        private void picProduct_Click(object sender, EventArgs e)
        {
            btnChonAnh.PerformClick();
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

        private void txtGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtGiaSi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtGiaBanLe_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoLuong.Text)) return;
            string text = txtSoLuong.Text.Replace(",", "");
            if (!decimal.TryParse(text, out decimal value)) return;
            txtSoLuong.TextChanged -= txtSoLuong_TextChanged;
            txtSoLuong.Text = value.ToString("#,##0");
            txtSoLuong.SelectionStart = txtSoLuong.Text.Length;
            txtSoLuong.TextChanged += txtSoLuong_TextChanged;
        }
    }
}
