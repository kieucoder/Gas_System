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
using BanGas;

namespace BanGas.HDXuat
{
    public partial class EditHDXuat : Form
    {
        private string strConnect = Database.ConnectionString;
        private string currentMaHDX;
        private int? maSPDangChon = null;
        private int internalMaHDX;

        public EditHDXuat(string idHDX)
        {
            InitializeComponent();
            this.currentMaHDX = idHDX;
            dtNgayXuat.Format = DateTimePickerFormat.Custom;
            dtNgayXuat.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtNgayXuat.Enabled = false;
            txtSDT.ReadOnly = true;
            txtTenKH.ReadOnly = true;
            btnChonKhach.Enabled = false;
        }

        private void EditHDXuat_Load(object sender, EventArgs e)
        {
            SetupDgvChiTietHDX();
            LoadNhanVien();
            LoadInvoiceData(currentMaHDX);
        }

        private void SetupDgvChiTietHDX()
        {
            dgvChiTietHDX.Columns.Clear();
            dgvChiTietHDX.AutoGenerateColumns = false;
            dgvChiTietHDX.Columns.Add("MaSP", "Mã SP");
            dgvChiTietHDX.Columns.Add("TenSP", "Tên Sản Phẩm");
            dgvChiTietHDX.Columns.Add("SoLuong", "Số Lượng");
            dgvChiTietHDX.Columns.Add("DonGia", "Đơn Giá");
            dgvChiTietHDX.Columns.Add("ThanhTien", "Thành Tiền");
            dgvChiTietHDX.Columns["MaSP"].Visible = false;
            dgvChiTietHDX.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvChiTietHDX.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvChiTietHDX.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    string sql = "SELECT MaNV, TenNV FROM NhanVien WHERE TrangThai = N'Hoạt Động'";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboNhanVien.DataSource = dt;
                    cboNhanVien.DisplayMember = "TenNV";
                    cboNhanVien.ValueMember = "MaNV";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải nhân viên: " + ex.Message); }
        }

        private void LoadInvoiceData(string idHDX)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlHead = "SELECT * FROM HoaDonXuat WHERE IdHDX = @IdHDX";
                    SqlCommand cmdHead = new SqlCommand(sqlHead, conn);
                    cmdHead.Parameters.AddWithValue("@IdHDX", idHDX);
                    SqlDataReader dr = cmdHead.ExecuteReader();
                    if (dr.Read())
                    {
                        this.internalMaHDX = Convert.ToInt32(dr["MaHDX"]);
                        dtNgayXuat.Value = Convert.ToDateTime(dr["NgayXuat"]);
                        cboNhanVien.SelectedValue = dr["MaNV"];
                        txtTenKH.Text = dr["TenKH"].ToString();
                        txtSDT.Text = dr["SDT"]?.ToString();
                        txtGhiChu.Text = dr["GhiChu"]?.ToString();
                        txtTienKhachTra.Text = Convert.ToDecimal(dr["TienKhachTra"]).ToString("N0");
                    }
                    dr.Close();

                    string sqlDet = @"
                        SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, ct.ThanhTien
                        FROM ChiTietHDXuat ct
                        JOIN SanPham sp ON ct.MaSP = sp.MaSP
                        WHERE ct.MaHDX = @MaHDX";
                    SqlCommand cmdDet = new SqlCommand(sqlDet, conn);
                    cmdDet.Parameters.AddWithValue("@MaHDX", internalMaHDX);
                    SqlDataReader drDet = cmdDet.ExecuteReader();
                    dgvChiTietHDX.Rows.Clear();
                    while (drDet.Read())
                    {
                        dgvChiTietHDX.Rows.Add(drDet["MaSP"], drDet["TenSP"], drDet["SoLuong"], drDet["DonGia"], drDet["ThanhTien"]);
                    }
                    drDet.Close();
                    RecalcFinal();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " + ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    string sql = "SELECT MaSP, TenSP, GiaBanLe, GiaSi, SoLuongTon FROM SanPham WHERE TenSP LIKE @kw OR CAST(MaSP AS NVARCHAR) LIKE @kw";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChonSP.DataSource = dt;
                    if (dgvChonSP.Columns.Contains("GiaBanLe")) dgvChonSP.Columns["GiaBanLe"].DefaultCellStyle.Format = "N0";
                    if (dgvChonSP.Columns.Contains("GiaSi")) dgvChonSP.Columns["GiaSi"].DefaultCellStyle.Format = "N0";
                }
            }
            catch { }
        }

        private void btnTim_Click(object sender, EventArgs e) => txtSearch_TextChanged(sender, e);

        private void dgvChonSP_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvChonSP.Rows[e.RowIndex];
            maSPDangChon = Convert.ToInt32(row.Cells["MaSP"].Value);
            txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
            decimal gia = chkGiaSi.Checked ? Convert.ToDecimal(row.Cells["GiaSi"].Value) : Convert.ToDecimal(row.Cells["GiaBanLe"].Value);
            txtDonGia.Text = gia.ToString("N0");
            nudSoLuong.Value = 1; btnThem.Text = "Thêm/Cập Nhật"; txtTenSP.Focus();
        }

        private void dgvChiTietHDX_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvChiTietHDX.Rows[e.RowIndex];
            maSPDangChon = Convert.ToInt32(row.Cells["MaSP"].Value);
            txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
            nudSoLuong.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value);
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("N0");
            btnThem.Text = "Cập Nhật SP";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (maSPDangChon == null) { MessageBox.Show("Vui lòng chọn sản phẩm!"); return; }
            int soLuong = (int)nudSoLuong.Value;
            if (soLuong <= 0) { MessageBox.Show("Số lượng phải > 0!"); return; }
            decimal donGia = decimal.Parse(txtDonGia.Text.Replace(",", ""));
            foreach (DataGridViewRow row in dgvChiTietHDX.Rows)
            {
                if (Convert.ToInt32(row.Cells["MaSP"].Value) == maSPDangChon)
                {
                    if (btnThem.Text == "Cập Nhật SP") row.Cells["SoLuong"].Value = soLuong;
                    else row.Cells["SoLuong"].Value = Convert.ToInt32(row.Cells["SoLuong"].Value) + soLuong;
                    row.Cells["DonGia"].Value = donGia;
                    row.Cells["ThanhTien"].Value = Convert.ToDecimal(row.Cells["SoLuong"].Value) * donGia;
                    TinhTongTien(); ClearNhapSP(); return;
                }
            }
            dgvChiTietHDX.Rows.Add(maSPDangChon, txtTenSP.Text, soLuong, donGia, soLuong * donGia);
            TinhTongTien(); ClearNhapSP();
        }

        private void ClearNhapSP()
        {
            txtTenSP.Clear(); nudSoLuong.Value = 1; txtDonGia.Clear(); maSPDangChon = null; btnThem.Text = "Thêm/Cập Nhật";
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            lblTongTien.Text = tong.ToString("N0") + " đ"; RecalcFinal();
        }

        private void txtSDT_TextChanged(object sender, EventArgs e) { string sdt = txtSDT.Text.Trim(); if (sdt.Length >= 3) FetchCustomerDebt(sdt); }

        private void FetchCustomerDebt(string sdt)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlKH = "SELECT TenKH FROM KhachHang WHERE SDT = @SDT";
                    SqlCommand cmdKH = new SqlCommand(sqlKH, conn);
                    cmdKH.Parameters.AddWithValue("@SDT", sdt);
                    object res = cmdKH.ExecuteScalar();
                    if (res != null) txtTenKH.Text = res.ToString();
                    string sqlNo = "SELECT SUM(ConNo) FROM HoaDonXuat WHERE SDT = @SDT AND MaHDX <> @MaHDX";
                    SqlCommand cmdNo = new SqlCommand(sqlNo, conn);
                    cmdNo.Parameters.AddWithValue("@SDT", sdt);
                    cmdNo.Parameters.AddWithValue("@MaHDX", internalMaHDX);
                    object resNo = cmdNo.ExecuteScalar();
                    decimal noCu = (resNo != null && resNo != DBNull.Value) ? Convert.ToDecimal(resNo) : 0;
                    txtNoCu.Text = noCu.ToString("N0"); RecalcFinal();
                }
            }
            catch { }
        }

        private void RecalcFinal()
        {
            decimal tongHang = 0;
            foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tongHang += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            decimal noCu = 0; decimal.TryParse(txtNoCu.Text.Replace(",", ""), out noCu);
            decimal khachTra = 0; decimal.TryParse(txtTienKhachTra.Text.Replace(",", ""), out khachTra);
            txtConNo.Text = (tongHang + noCu - khachTra).ToString("N0");
        }

        private void txtTienKhachTra_TextChanged(object sender, EventArgs e)
        {
            if (txtTienKhachTra.Focused) { decimal val = 0; decimal.TryParse(txtTienKhachTra.Text.Replace(",", ""), out val); txtTienKhachTra.Text = val.ToString("N0"); txtTienKhachTra.SelectionStart = txtTienKhachTra.Text.Length; }
            RecalcFinal();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1) { MessageBox.Show("Chọn nhân viên!"); return; }
            if (dgvChiTietHDX.Rows.Count == 0) { MessageBox.Show("Hóa đơn trống!"); return; }
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open(); SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlRev = @"UPDATE SanPham SET SoLuongTon = SoLuongTon + (SELECT SoLuong FROM ChiTietHDXuat WHERE MaHDX = @MaHDX AND MaSP = SanPham.MaSP) WHERE MaSP IN (SELECT MaSP FROM ChiTietHDXuat WHERE MaHDX = @MaHDX)";
                    SqlCommand cmdRev = new SqlCommand(sqlRev, conn, tran); cmdRev.Parameters.AddWithValue("@MaHDX", internalMaHDX); cmdRev.ExecuteNonQuery();
                    string sqlDel = "DELETE FROM ChiTietHDXuat WHERE MaHDX = @MaHDX";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran); cmdDel.Parameters.AddWithValue("@MaHDX", internalMaHDX); cmdDel.ExecuteNonQuery();
                    decimal tongTien = 0; foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                    decimal khachTra = 0; decimal.TryParse(txtTienKhachTra.Text.Replace(",", ""), out khachTra);
                    decimal conNo = 0; decimal.TryParse(txtConNo.Text.Replace(",", ""), out conNo);
                    string sqlUpd = @"UPDATE HoaDonXuat SET NgayXuat = @Ngay, TenKH = @TenKH, SDT = @SDT, TongTien = @Tong, TienKhachTra = @Tra, ConNo = @No, MaNV = @MaNV, GhiChu = @Ghi WHERE MaHDX = @MaHDX";
                    SqlCommand cmdUpd = new SqlCommand(sqlUpd, conn, tran);
                    cmdUpd.Parameters.AddWithValue("@Ngay", dtNgayXuat.Value); cmdUpd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim()); cmdUpd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim()); cmdUpd.Parameters.AddWithValue("@Tong", tongTien); cmdUpd.Parameters.AddWithValue("@Tra", khachTra); cmdUpd.Parameters.AddWithValue("@No", conNo); cmdUpd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue); cmdUpd.Parameters.AddWithValue("@Ghi", txtGhiChu.Text.Trim()); cmdUpd.Parameters.AddWithValue("@MaHDX", internalMaHDX);
                    cmdUpd.ExecuteNonQuery();
                    foreach (DataGridViewRow row in dgvChiTietHDX.Rows)
                    {
                        int msp = Convert.ToInt32(row.Cells["MaSP"].Value); int sl = Convert.ToInt32(row.Cells["SoLuong"].Value); decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value); decimal tt = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                        string sqlIns = "INSERT INTO ChiTietHDXuat (MaHDX, MaSP, TenSP, SoLuong, DonGia, ThanhTien) VALUES (@MaHDX, @MSP, @Ten, @SL, @DG, @TT)";
                        SqlCommand cmdIns = new SqlCommand(sqlIns, conn, tran);
                        cmdIns.Parameters.AddWithValue("@MaHDX", internalMaHDX); cmdIns.Parameters.AddWithValue("@MSP", msp); cmdIns.Parameters.AddWithValue("@Ten", row.Cells["TenSP"].Value); cmdIns.Parameters.AddWithValue("@SL", sl); cmdIns.Parameters.AddWithValue("@DG", dg); cmdIns.Parameters.AddWithValue("@TT", tt);
                        cmdIns.ExecuteNonQuery();
                        string sqlSub = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SL WHERE MaSP = @MSP";
                        SqlCommand cmdSub = new SqlCommand(sqlSub, conn, tran); cmdSub.Parameters.AddWithValue("@SL", sl); cmdSub.Parameters.AddWithValue("@MSP", msp); cmdSub.ExecuteNonQuery();
                    }
                    tran.Commit(); MessageBox.Show($"Cập nhật hóa đơn {currentMaHDX} thành công!"); this.DialogResult = DialogResult.OK; this.Close();
                }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show("Lỗi cập nhật: " + ex.Message); }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e) { if (dgvChiTietHDX.CurrentRow == null) return; dgvChiTietHDX.Rows.Remove(dgvChiTietHDX.CurrentRow); TinhTongTien(); }
        private void btnHuy_Click(object sender, EventArgs e) => this.Close();

        private void chkGiaSi_CheckedChanged(object sender, EventArgs e) { if (dgvChonSP.CurrentRow != null) { int rowIndex = dgvChonSP.CurrentRow.Index; dgvChonSP_CellDoubleClick(null, new DataGridViewCellEventArgs(0, rowIndex)); } }

        private void btnChonKhach_Click(object sender, EventArgs e)
        {
            ChonKhachHang frm = new ChonKhachHang();
            if (frm.ShowDialog() == DialogResult.OK) { txtTenKH.Text = frm.SelectedTenKH; txtSDT.Text = frm.SelectedSDT; FetchCustomerDebt(frm.SelectedSDT); }
        }

        private void txtTienKhachTra_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; }
    }
}
