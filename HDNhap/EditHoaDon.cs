using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using BanGas;

namespace BanGas.HDNhap
{
    public partial class EditHoaDon : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        private string maSPDangChon;
        private decimal currentGiaNhap;
        private decimal currentGiaSi;
        private decimal currentGiaBanLe;
        private int currentMaHDN = 0;

        public EditHoaDon()
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
        }

        public EditHoaDon(int maHDN)
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.currentMaHDN = maHDN;
        }

        private void EditHoaDon_Load(object sender, EventArgs e)
        {
            dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            dtpNgayNhap.Format = DateTimePickerFormat.Custom;

            LoadNhanVien();
            SetupDgvChonSP();
            SetupDgvChiTietHoaDon();

            if (currentMaHDN > 0)
            {
                LoadInvoiceData(currentMaHDN);
            }
        }

        private void LoadInvoiceData(int maHDN)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlHead = "SELECT * FROM HoaDonNhap WHERE MaHDN = @MaHDN";
                    SqlCommand cmdHead = new SqlCommand(sqlHead, conn);
                    cmdHead.Parameters.AddWithValue("@MaHDN", maHDN);
                    SqlDataReader dr = cmdHead.ExecuteReader();
                    if (dr.Read())
                    {
                        txtMaHDN.Text = dr["IdHDN"].ToString();
                        dtpNgayNhap.Value = Convert.ToDateTime(dr["NgayNhap"]);
                        cboNhanVien.SelectedValue = dr["MaNV"];
                        if (dr["GhiChu"] != DBNull.Value) txtGhiChu.Text = dr["GhiChu"].ToString();
                        cboTrangThai.Text = dr["TrangThai"].ToString();
                    }
                    dr.Close();

                    string sqlDet = @"
                        SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, ct.ThanhTien, sp.GiaSi, sp.GiaBanLe
                        FROM ChiTietHDNhap ct
                        JOIN SanPham sp ON ct.MaSP = sp.MaSP
                        WHERE ct.MaHDN = @MaHDN";
                    SqlCommand cmdDet = new SqlCommand(sqlDet, conn);
                    cmdDet.Parameters.AddWithValue("@MaHDN", maHDN);
                    SqlDataReader drDet = cmdDet.ExecuteReader();
                    dgvChiTietHoaDon.Rows.Clear();
                    while (drDet.Read())
                    {
                        dgvChiTietHoaDon.Rows.Add(
                            drDet["MaSP"],
                            drDet["TenSP"],
                            drDet["SoLuong"],
                            drDet["DonGia"],
                            drDet["ThanhTien"],
                            drDet["GiaSi"],
                            drDet["GiaBanLe"]
                        );
                    }
                    drDet.Close();
                    TinhTongTien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " + ex.Message);
            }
        }

        private void LoadNhanVien()
        {
            try
            {
                string sql = "SELECT MaNV, TenNV FROM NhanVien WHERE TrangThai = N'Hoạt Động'";
                SqlDataAdapter da = new SqlDataAdapter(sql, strConnect);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboNhanVien.DataSource = dt;
                cboNhanVien.DisplayMember = "TenNV";
                cboNhanVien.ValueMember = "MaNV";
            }
            catch { }
        }

        private void SetupDgvChonSP()
        {
            dgvChonSP.Columns.Clear();
            dgvChonSP.AutoGenerateColumns = false;
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaSP", HeaderText = "Mã SP", DataPropertyName = "MaSP", Width = 80 });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSP", HeaderText = "Tên Sản Phẩm", DataPropertyName = "TenSP", Width = 150 });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap", HeaderText = "Giá Nhập", DataPropertyName = "GiaNhap", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaSi", HeaderText = "Giá Sỉ", DataPropertyName = "GiaSi", Visible = false });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBanLe", HeaderText = "Giá Bán Lẻ", DataPropertyName = "GiaBanLe", Visible = false });
        }

        private void SetupDgvChiTietHoaDon()
        {
            dgvChiTietHoaDon.Columns.Clear();
            dgvChiTietHoaDon.AutoGenerateColumns = false;
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaSP", HeaderText = "Mã SP", Width = 80 });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSP", HeaderText = "Tên SP", Width = 200 });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL" });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn Giá", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "Thành Tiền", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaSi", Visible = false });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBanLe", Visible = false });
        }

        private void txtChonSP_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtChonSP.Text.Trim();
                string sql = "SELECT MaSP, TenSP, GiaNhap, GiaSi, GiaBanLe FROM SanPham WHERE (TenSP LIKE @kw OR MaSP LIKE @kw) AND TrangThai = N'Hoạt Động'";
                SqlDataAdapter da = new SqlDataAdapter(sql, strConnect);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChonSP.DataSource = dt;
            }
            catch { }
        }

        private void dgvChonSP_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvChonSP.Rows[e.RowIndex];
                maSPDangChon = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                decimal giaVal = Convert.ToDecimal(row.Cells["GiaNhap"].Value);
                txtGiaNhap.Text = giaVal.ToString("N0");
                currentGiaNhap = giaVal;
                currentGiaSi = Convert.ToDecimal(row.Cells["GiaSi"].Value);
                currentGiaBanLe = Convert.ToDecimal(row.Cells["GiaBanLe"].Value);
                btnThemSPHD.Text = "Thêm/Cập Nhật";
                txtSoLuong.Focus();
            }
        }

        private void dgvChiTietHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvChiTietHoaDon.Rows[e.RowIndex];
                maSPDangChon = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                decimal giaVal = Convert.ToDecimal(row.Cells["DonGia"].Value);
                txtGiaNhap.Text = giaVal.ToString("N0");
                FetchProductPrices(maSPDangChon);
                btnThemSPHD.Text = "Cập Nhật SP";
                txtSoLuong.Focus();
            }
        }

        private void FetchProductPrices(string maSP)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = "SELECT GiaNhap, GiaSi, GiaBanLe FROM SanPham WHERE MaSP = @MaSP";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        currentGiaNhap = Convert.ToDecimal(dr["GiaNhap"]);
                        currentGiaSi = Convert.ToDecimal(dr["GiaSi"]);
                        currentGiaBanLe = Convert.ToDecimal(dr["GiaBanLe"]);
                    }
                }
            }
            catch { }
        }

        private void btnThemSPHD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maSPDangChon)) return;
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0) return;
            if (!decimal.TryParse(txtGiaNhap.Text.Replace(",", ""), out decimal donGia) || donGia <= 0) return;

            decimal newGiaSi = currentGiaSi;
            decimal newGiaBanLe = currentGiaBanLe;

            if (donGia != currentGiaNhap)
            {
                UpdatePriceForm form = new UpdatePriceForm();
                form.ProductId = maSPDangChon; form.ProductName = txtTenSP.Text;
                form.OldImportPrice = currentGiaNhap; form.NewImportPrice = donGia;
                form.OldWholesalePrice = currentGiaSi; form.OldRetailPrice = currentGiaBanLe;
                if (form.ShowDialog() == DialogResult.OK) { newGiaSi = form.NewWholesalePrice; newGiaBanLe = form.NewRetailPrice; }
            }

            foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
            {
                if (row.Cells["MaSP"].Value.ToString() == maSPDangChon)
                {
                    if (btnThemSPHD.Text == "Cập Nhật SP") row.Cells["SoLuong"].Value = soLuong;
                    else row.Cells["SoLuong"].Value = Convert.ToInt32(row.Cells["SoLuong"].Value) + soLuong;
                    row.Cells["DonGia"].Value = donGia;
                    row.Cells["ThanhTien"].Value = Convert.ToDecimal(row.Cells["SoLuong"].Value) * donGia;
                    row.Cells["GiaSi"].Value = newGiaSi; row.Cells["GiaBanLe"].Value = newGiaBanLe;
                    TinhTongTien(); ClearPnlSP(); return;
                }
            }
            dgvChiTietHoaDon.Rows.Add(maSPDangChon, txtTenSP.Text, soLuong, donGia, soLuong * donGia, newGiaSi, newGiaBanLe);
            TinhTongTien(); ClearPnlSP();
        }

        private void ClearPnlSP()
        {
            txtTenSP.Clear(); txtSoLuong.Clear(); txtGiaNhap.Clear(); maSPDangChon = null;
            btnThemSPHD.Text = "Thêm/Cập Nhật";
        }

        private decimal TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                    tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            }
            if (lblThanhTien != null) lblThanhTien.Text = tong.ToString("N0") + " đ";
            return tong;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1) { MessageBox.Show("Chọn nhân viên!"); return; }
            if (dgvChiTietHoaDon.Rows.Count == 0) { MessageBox.Show("Hóa đơn trống!"); return; }
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlReverse = @"UPDATE SanPham SET SoLuongTon = SoLuongTon - (SELECT SoLuong FROM ChiTietHDNhap WHERE MaHDN = @MaHDN AND MaSP = SanPham.MaSP) WHERE MaSP IN (SELECT MaSP FROM ChiTietHDNhap WHERE MaHDN = @MaHDN)";
                    SqlCommand cmdReverse = new SqlCommand(sqlReverse, conn, tran);
                    cmdReverse.Parameters.AddWithValue("@MaHDN", currentMaHDN);
                    cmdReverse.ExecuteNonQuery();
                    string sqlDel = "DELETE FROM ChiTietHDNhap WHERE MaHDN = @MaHDN";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaHDN", currentMaHDN);
                    cmdDel.ExecuteNonQuery();
                    string sqlUpdHead = @"UPDATE HoaDonNhap SET NgayNhap = @Ngay, MaNV = @NV, TongTien = @Tong, TrangThai = @TT, GhiChu = @GC WHERE MaHDN = @MaHDN";
                    SqlCommand cmdUpdHead = new SqlCommand(sqlUpdHead, conn, tran);
                    cmdUpdHead.Parameters.AddWithValue("@Ngay", dtpNgayNhap.Value);
                    cmdUpdHead.Parameters.AddWithValue("@NV", cboNhanVien.SelectedValue);
                    cmdUpdHead.Parameters.AddWithValue("@Tong", TinhTongTien());
                    cmdUpdHead.Parameters.AddWithValue("@TT", cboTrangThai.Text);
                    cmdUpdHead.Parameters.AddWithValue("@GC", txtGhiChu.Text);
                    cmdUpdHead.Parameters.AddWithValue("@MaHDN", currentMaHDN);
                    cmdUpdHead.ExecuteNonQuery();
                    foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
                    {
                        string maSP = row.Cells["MaSP"].Value.ToString();
                        int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        decimal tt = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                        decimal gs = Convert.ToDecimal(row.Cells["GiaSi"].Value);
                        decimal gl = Convert.ToDecimal(row.Cells["GiaBanLe"].Value);
                        string sqlInsDet = "INSERT INTO ChiTietHDNhap (MaHDN, MaSP, SoLuong, DonGia, ThanhTien) VALUES (@MaHDN, @MaSP, @SL, @DG, @TT)";
                        SqlCommand cmdInsDet = new SqlCommand(sqlInsDet, conn, tran);
                        cmdInsDet.Parameters.AddWithValue("@MaHDN", currentMaHDN); cmdInsDet.Parameters.AddWithValue("@MaSP", maSP); cmdInsDet.Parameters.AddWithValue("@SL", sl); cmdInsDet.Parameters.AddWithValue("@DG", dg); cmdInsDet.Parameters.AddWithValue("@TT", tt);
                        cmdInsDet.ExecuteNonQuery();
                        string sqlUpdSP = @"UPDATE SanPham SET SoLuongTon = ISNULL(SoLuongTon,0) + @SL, GiaNhap = @DG, GiaSi = @GS, GiaBanLe = @GL WHERE MaSP = @MaSP";
                        SqlCommand cmdUpdSP = new SqlCommand(sqlUpdSP, conn, tran);
                        cmdUpdSP.Parameters.AddWithValue("@SL", sl); cmdUpdSP.Parameters.AddWithValue("@DG", dg); cmdUpdSP.Parameters.AddWithValue("@GS", gs); cmdUpdSP.Parameters.AddWithValue("@GL", gl); cmdUpdSP.Parameters.AddWithValue("@MaSP", maSP);
                        cmdUpdSP.ExecuteNonQuery();
                    }
                    tran.Commit();
                    MessageBox.Show("Cập nhật hóa đơn thành công!");
                    this.DialogResult = DialogResult.OK; this.Close();
                }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow != null) { dgvChiTietHoaDon.Rows.Remove(dgvChiTietHoaDon.CurrentRow); TinhTongTien(); }
        }

        private void btnHuy_Click(object sender, EventArgs e) { this.Close(); }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtGiaNhap.Text.Replace(",", ""), out decimal val))
            {
                // Formatting if needed
            }
        }

        private void txtGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void dgvChonSP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value != null && (dgvChonSP.Columns[e.ColumnIndex].Name == "GiaNhap"))
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal d)) { e.Value = d.ToString("N0"); e.FormattingApplied = true; }
            }
        }
    }
}
