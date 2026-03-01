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

namespace BanGas.HDXuat
{
    public partial class HDXuat : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;
        private int currentIdHDX = 0; // 0 = New, >0 = Edit
        private int? maSPDangChon = null;

        public HDXuat()
        {
            InitializeComponent();
            InitializeForm();
        }

        public HDXuat(int idHDX)
        {
            InitializeComponent();
            InitializeForm();
            this.currentIdHDX = idHDX;
            this.Text = "CẬP NHẬT HÓA ĐƠN";
            labelTitle.Text = "CẬP NHẬT HÓA ĐƠN";
            btnLuu.Text = "Cập Nhật";
            LoadInvoiceData(idHDX);
        }

        private void InitializeForm()
        {
            sqlConn = new SqlConnection(strConnect);
            this.StartPosition = FormStartPosition.CenterScreen;
            dtNgayXuat.Format = DateTimePickerFormat.Custom;
            dtNgayXuat.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtNgayXuat.Value = DateTime.Now;
            SetupDgvChiTiet();
            LoadNhanVien();
        }

        private void SetupDgvChiTiet()
        {
            dgvChiTietHDX.Columns.Clear();
            dgvChiTietHDX.AutoGenerateColumns = false;
            dgvChiTietHDX.Columns.Add("MaSP", "Mã SP");
            dgvChiTietHDX.Columns.Add("TenSP", "Tên Sản Phẩm");
            dgvChiTietHDX.Columns.Add("SoLuong", "Số Lượng");
            dgvChiTietHDX.Columns.Add("DonGia", "Đơn Giá");
            dgvChiTietHDX.Columns.Add("ThanhTien", "Thành Tiền");
            dgvChiTietHDX.Columns["MaSP"].Visible = false;
            dgvChiTietHDX.Columns["DonGia"].DefaultCellStyle.Format = "#,##0";
            dgvChiTietHDX.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
            dgvChiTietHDX.Columns["TenSP"].Width = 200;
            foreach (DataGridViewColumn col in dgvChiTietHDX.Columns) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void dgvChiTietHDX_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvChiTietHDX.Rows[e.RowIndex];
            maSPDangChon = Convert.ToInt32(row.Cells["MaSP"].Value);
            txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
            nudSoLuong.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value);
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("#,##0");
            btnThem.Text = "Cập Nhật SP";
        }

        private void txtTenSP_TextChanged(object sender, EventArgs e) => btnTim_Click(sender, e);

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                string sql = "SELECT MaSP, TenSP, GiaBanLe, GiaSi, SoLuongTon FROM SanPham WHERE TenSP LIKE @kw ORDER BY TenSP";
                SqlDataAdapter da = new SqlDataAdapter(sql, strConnect);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChonSP.DataSource = dt;
                if (dgvChonSP.Columns.Contains("GiaBanLe")) dgvChonSP.Columns["GiaBanLe"].DefaultCellStyle.Format = "#,##0";
                if (dgvChonSP.Columns.Contains("GiaSi")) dgvChonSP.Columns["GiaSi"].DefaultCellStyle.Format = "#,##0";
                if (dgvChonSP.Columns.Contains("MaSP")) dgvChonSP.Columns["MaSP"].HeaderText = "Mã SP";
                if (dgvChonSP.Columns.Contains("TenSP")) dgvChonSP.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                if (dgvChonSP.Columns.Contains("GiaBanLe")) dgvChonSP.Columns["GiaBanLe"].HeaderText = "Giá Bán Lẻ";
                if (dgvChonSP.Columns.Contains("GiaSi")) dgvChonSP.Columns["GiaSi"].HeaderText = "Giá Sỉ";
                if (dgvChonSP.Columns.Contains("SoLuongTon")) dgvChonSP.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
            }
            catch { }
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1) return;
            if (cboNhanVien.SelectedValue == null) return;
            if (cboNhanVien.SelectedValue is DataRowView) return;
            // No direct field needed if we use SelectedValue during Save, but keeping for compatibility if designer expects it
        }

        private void LoadInvoiceData(int idHDX)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlHead = "SELECT * FROM HoaDonXuat WHERE MaHDX = @Id";
                    SqlCommand cmdHead = new SqlCommand(sqlHead, conn);
                    cmdHead.Parameters.AddWithValue("@Id", idHDX);
                    SqlDataReader dr = cmdHead.ExecuteReader();
                    if (dr.Read())
                    {
                        dtNgayXuat.Value = Convert.ToDateTime(dr["NgayXuat"]);
                        cboNhanVien.SelectedValue = dr["MaNV"];
                        txtTenKH.Text = dr["TenKH"].ToString();
                        if (dr["SDT"] != DBNull.Value) txtSDT.Text = dr["SDT"].ToString();
                        if (dr["GhiChu"] != DBNull.Value) txtGhiChu.Text = dr["GhiChu"].ToString();
                        txtTienKhachTra.Text = Convert.ToDecimal(dr["TienKhachTra"]).ToString("#,##0");
                    }
                    dr.Close();

                    string sqlDet = @"SELECT c.MaSP, s.TenSP, c.SoLuong, c.DonGia, c.ThanhTien FROM ChiTietHDXuat c JOIN SanPham s ON c.MaSP = s.MaSP WHERE c.MaHDX = @Id";
                    SqlCommand cmdDet = new SqlCommand(sqlDet, conn);
                    cmdDet.Parameters.AddWithValue("@Id", idHDX);
                    SqlDataReader drDet = cmdDet.ExecuteReader();
                    dgvChiTietHDX.Rows.Clear();
                    while (drDet.Read())
                    {
                        dgvChiTietHDX.Rows.Add(drDet["MaSP"], drDet["TenSP"], drDet["SoLuong"], drDet["DonGia"], drDet["ThanhTien"]);
                    }
                    drDet.Close();
                    CapNhatTongTien();
                    if (!string.IsNullOrEmpty(txtSDT.Text)) txtSDT_TextChanged(null, null);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " + ex.Message); }
        }

        void LoadNhanVien()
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
                cboNhanVien.SelectedIndex = -1;
            }
            catch { }
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            lblTongTien.Text = tong.ToString("#,##0") + " đ";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dgvChonSP.CurrentRow == null) { MessageBox.Show("Vui lòng chọn sản phẩm"); return; }
            if (nudSoLuong.Value <= 0) { MessageBox.Show("Số lượng phải lớn hơn 0"); return; }
            int maSP = Convert.ToInt32(dgvChonSP.CurrentRow.Cells["MaSP"].Value);
            string tenSP = txtTenSP.Text.Trim();
            int soLuongThem = (int)nudSoLuong.Value;
            decimal donGia = decimal.Parse(txtDonGia.Text.Replace(",", ""));
            int soLuongTon = Convert.ToInt32(dgvChonSP.CurrentRow.Cells["SoLuongTon"].Value);

            foreach (DataGridViewRow row in dgvChiTietHDX.Rows)
            {
                if (Convert.ToInt32(row.Cells["MaSP"].Value) == maSP)
                {
                    if (btnThem.Text == "Cập Nhật SP") { if (soLuongThem > soLuongTon) { MessageBox.Show("Số lượng vượt quá tồn kho!"); return; } row.Cells["SoLuong"].Value = soLuongThem; }
                    else { int tongSoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value) + soLuongThem; if (tongSoLuong > soLuongTon) { MessageBox.Show("Số lượng vượt quá tồn kho!"); return; } row.Cells["SoLuong"].Value = tongSoLuong; }
                    row.Cells["DonGia"].Value = donGia; row.Cells["ThanhTien"].Value = Convert.ToDecimal(row.Cells["SoLuong"].Value) * donGia;
                    CapNhatTongTien(); ClearPnlSP(); return;
                }
            }

            if (soLuongThem > soLuongTon) { MessageBox.Show("Số lượng vượt quá tồn kho!"); return; }
            dgvChiTietHDX.Rows.Add(maSP, tenSP, soLuongThem, donGia, soLuongThem * donGia);
            CapNhatTongTien(); ClearPnlSP();
        }

        private void ClearPnlSP()
        {
            txtTenSP.Clear(); nudSoLuong.Value = 1; txtDonGia.Clear(); maSPDangChon = null; btnThem.Text = "Thêm Vào HĐ"; txtSearch.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn hủy hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) this.Close();
        }

        string TaoIdHDX(SqlConnection conn, SqlTransaction tran)
        {
            string sql = "SELECT MAX(IdHDX) FROM HoaDonXuat WHERE IdHDX LIKE 'HDX%'";
            SqlCommand cmd = new SqlCommand(sql, conn, tran);
            object result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value) return "HDX01";
            int so = int.Parse(result.ToString().Substring(3)) + 1;
            return "HDX" + so.ToString("D2");
        }

        private void txtTienKhachTra_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; }

        private void HDXuat_Load(object sender, EventArgs e) => LoadNhanVien();

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (sdt.Length < 3) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlKH = "SELECT TenKH FROM KhachHang WHERE SDT = @SDT";
                    SqlCommand cmdKH = new SqlCommand(sqlKH, conn);
                    cmdKH.Parameters.AddWithValue("@SDT", sdt);
                    object resultKH = cmdKH.ExecuteScalar();
                    if (resultKH != null) txtTenKH.Text = resultKH.ToString();

                    string sqlNo = "SELECT SUM(ConNo) FROM HoaDonXuat WHERE SDT = @SDT";
                    if (currentIdHDX > 0) sqlNo += " AND MaHDX <> @CurrentId";
                    SqlCommand cmdNo = new SqlCommand(sqlNo, conn);
                    cmdNo.Parameters.AddWithValue("@SDT", sdt);
                    if (currentIdHDX > 0) cmdNo.Parameters.AddWithValue("@CurrentId", currentIdHDX);
                    object resultNo = cmdNo.ExecuteScalar();
                    decimal noCu = (resultNo != null && resultNo != DBNull.Value) ? Convert.ToDecimal(resultNo) : 0;
                    txtNoCu.Text = noCu.ToString("#,##0");
                    txtTienKhachTra_TextChanged(null, null);
                }
            }
            catch { }
        }

        private void txtTienKhachTra_TextChanged(object sender, EventArgs e)
        {
            decimal tienKhachTra = 0;
            if (!string.IsNullOrWhiteSpace(txtTienKhachTra.Text)) decimal.TryParse(txtTienKhachTra.Text.Replace(",", ""), out tienKhachTra);
            if (sender == txtTienKhachTra)
            {
                txtTienKhachTra.TextChanged -= txtTienKhachTra_TextChanged;
                txtTienKhachTra.Text = tienKhachTra.ToString("#,##0");
                txtTienKhachTra.SelectionStart = txtTienKhachTra.Text.Length;
                txtTienKhachTra.TextChanged += txtTienKhachTra_TextChanged;
            }
            decimal tongTienHang = 0;
            foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tongTienHang += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            decimal noCu = 0; decimal.TryParse(txtNoCu.Text.Replace(",", ""), out noCu);
            txtConNo.Text = (tongTienHang + noCu - tienKhachTra).ToString("#,##0");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHDX.Rows.Count == 0) { MessageBox.Show("Chưa có sản phẩm trong hóa đơn"); return; }
            if (string.IsNullOrWhiteSpace(txtTenKH.Text)) { MessageBox.Show("Vui lòng nhập tên khách hàng"); return; }
            if (cboNhanVien.SelectedValue == null) { MessageBox.Show("Vui lòng chọn nhân viên"); return; }

            decimal tongTien = 0; foreach (DataGridViewRow row in dgvChiTietHDX.Rows) tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            decimal khachTra = 0; if (!string.IsNullOrWhiteSpace(txtTienKhachTra.Text)) decimal.TryParse(txtTienKhachTra.Text.Replace(",", ""), out khachTra);
            decimal noCu = 0; decimal.TryParse(txtNoCu.Text.Replace(",", ""), out noCu);
            decimal conNoMoi = (tongTien + noCu) - khachTra;

            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open(); SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    int maHDX = 0; string displayId = "";
                    if (currentIdHDX > 0)
                    {
                        maHDX = currentIdHDX;
                        SqlCommand cmdDisp = new SqlCommand("SELECT IdHDX FROM HoaDonXuat WHERE MaHDX = @Ma", conn, tran);
                        cmdDisp.Parameters.AddWithValue("@Ma", maHDX);
                        displayId = cmdDisp.ExecuteScalar()?.ToString();

                        string sqlReverse = @"UPDATE SanPham SET SoLuongTon = SoLuongTon + (SELECT SoLuong FROM ChiTietHDXuat WHERE MaHDX = @MaHDX AND MaSP = SanPham.MaSP) WHERE MaSP IN (SELECT MaSP FROM ChiTietHDXuat WHERE MaHDX = @MaHDX)";
                        SqlCommand cmdRev = new SqlCommand(sqlReverse, conn, tran); cmdRev.Parameters.AddWithValue("@MaHDX", maHDX); cmdRev.ExecuteNonQuery();
                        
                        SqlCommand cmdDel = new SqlCommand("DELETE FROM ChiTietHDXuat WHERE MaHDX = @MaHDX", conn, tran);
                        cmdDel.Parameters.AddWithValue("@MaHDX", maHDX); cmdDel.ExecuteNonQuery();

                        string sqlUpd = @"UPDATE HoaDonXuat SET NgayXuat = @Ngay, TenKH = @Ten, SDT = @SDT, TongTien = @Tong, TienKhachTra = @Tra, ConNo = @No, MaNV = @NV, GhiChu = @Ghi WHERE MaHDX = @Ma";
                        SqlCommand cmdUpd = new SqlCommand(sqlUpd, conn, tran);
                        cmdUpd.Parameters.AddWithValue("@Ngay", dtNgayXuat.Value); cmdUpd.Parameters.AddWithValue("@Ten", txtTenKH.Text.Trim()); cmdUpd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim()); cmdUpd.Parameters.AddWithValue("@Tong", tongTien); cmdUpd.Parameters.AddWithValue("@Tra", khachTra); cmdUpd.Parameters.AddWithValue("@No", conNoMoi); cmdUpd.Parameters.AddWithValue("@NV", cboNhanVien.SelectedValue); cmdUpd.Parameters.AddWithValue("@Ghi", txtGhiChu.Text.Trim()); cmdUpd.Parameters.AddWithValue("@Ma", maHDX);
                        cmdUpd.ExecuteNonQuery();
                    }
                    else
                    {
                        displayId = TaoIdHDX(conn, tran);
                        if (noCu > 0 && !string.IsNullOrWhiteSpace(txtSDT.Text))
                        {
                            SqlCommand cmdClear = new SqlCommand("UPDATE HoaDonXuat SET ConNo = 0 WHERE SDT = @SDT", conn, tran);
                            cmdClear.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim()); cmdClear.ExecuteNonQuery();
                        }
                        string sqlInsHead = @"INSERT INTO HoaDonXuat (IdHDX, NgayXuat, TenKH, SDT, TongTien, TienKhachTra, ConNo, TrangThai, MaNV, GhiChu) VALUES (@Id, GETDATE(), @Ten, @SDT, @Tong, @Tra, @No, N'Hoàn thành', @NV, @Ghi); SELECT SCOPE_IDENTITY();";
                        SqlCommand cmdIns = new SqlCommand(sqlInsHead, conn, tran);
                        cmdIns.Parameters.AddWithValue("@Id", displayId); cmdIns.Parameters.AddWithValue("@Ten", txtTenKH.Text.Trim()); cmdIns.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim()); cmdIns.Parameters.AddWithValue("@Tong", tongTien); cmdIns.Parameters.AddWithValue("@Tra", khachTra); cmdIns.Parameters.AddWithValue("@No", conNoMoi); cmdIns.Parameters.AddWithValue("@NV", cboNhanVien.SelectedValue); cmdIns.Parameters.AddWithValue("@Ghi", txtGhiChu.Text.Trim());
                        maHDX = Convert.ToInt32(cmdIns.ExecuteScalar());
                    }

                    foreach (DataGridViewRow row in dgvChiTietHDX.Rows)
                    {
                        int msp = Convert.ToInt32(row.Cells["MaSP"].Value);
                        int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        decimal tt = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                        string sqlCT = "INSERT INTO ChiTietHDXuat (MaHDX, MaSP, TenSP, SoLuong, DonGia, ThanhTien) VALUES (@MaHDX, @MSP, @Ten, @SL, @DG, @TT)";
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran);
                        cmdCT.Parameters.AddWithValue("@MaHDX", maHDX); cmdCT.Parameters.AddWithValue("@MSP", msp); cmdCT.Parameters.AddWithValue("@Ten", row.Cells["TenSP"].Value); cmdCT.Parameters.AddWithValue("@SL", sl); cmdCT.Parameters.AddWithValue("@DG", dg); cmdCT.Parameters.AddWithValue("@TT", tt);
                        cmdCT.ExecuteNonQuery();
                        SqlCommand cmdSub = new SqlCommand("UPDATE SanPham SET SoLuongTon = SoLuongTon - @SL WHERE MaSP = @MSP", conn, tran);
                        cmdSub.Parameters.AddWithValue("@SL", sl); cmdSub.Parameters.AddWithValue("@MSP", msp); cmdSub.ExecuteNonQuery();
                    }
                    tran.Commit(); MessageBox.Show($"Lưu hóa đơn {displayId} thành công!"); this.DialogResult = DialogResult.OK; this.Close();
                }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show("Lỗi lưu hóa đơn: " + ex.Message); }
            }
        }

        private void dgvChonSP_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvChonSP.Rows[e.RowIndex];
            DataRowView drv = row.DataBoundItem as DataRowView;
            if (drv == null) return;
            maSPDangChon = Convert.ToInt32(drv["MaSP"]);
            txtSearch.Text = drv["TenSP"].ToString();
            decimal gia = chkGiaSi.Checked ? Convert.ToDecimal(drv["GiaSi"]) : Convert.ToDecimal(drv["GiaBanLe"]);
            txtTenSP.Text = drv["TenSP"].ToString(); txtDonGia.Text = gia.ToString("#,##0");
            int ton = Convert.ToInt32(drv["SoLuongTon"]);
            if (ton <= 0) { MessageBox.Show("Sản phẩm đã hết hàng!"); return; }
            if (ton < 10) MessageBox.Show("Sản phẩm sắp hết hàng!");
            nudSoLuong.Value = 1; nudSoLuong.Maximum = ton;
        }

        private void chkGiaSi_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvChonSP.CurrentRow == null) return;
            DataRowView drv = dgvChonSP.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null || txtTenSP.Text != drv["TenSP"].ToString()) return;
            decimal gia = chkGiaSi.Checked ? Convert.ToDecimal(drv["GiaSi"]) : Convert.ToDecimal(drv["GiaBanLe"]);
            txtDonGia.Text = gia.ToString("#,##0");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHDX.CurrentRow == null) return;
            if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) { dgvChiTietHDX.Rows.Remove(dgvChiTietHDX.CurrentRow); CapNhatTongTien(); }
        }

        private void btnChonKhach_Click(object sender, EventArgs e)
        {
            ChonKhachHang frm = new ChonKhachHang();
            if (frm.ShowDialog() == DialogResult.OK) { txtTenKH.Text = frm.SelectedTenKH; txtSDT.Text = frm.SelectedSDT; txtNoCu.Text = frm.SelectedNoCu.ToString("#,##0"); txtTienKhachTra_TextChanged(null, null); }
        }
    }
}
