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

namespace BanGas.HDNhap
{
    public partial class HoaDonNhap : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        string maSPDangChon;
        decimal currentGiaNhap;
        decimal currentGiaSi;
        decimal currentGiaBanLe;
        private int currentMaHDN = 0; 

        public HoaDonNhap()
        {
            this.strConnect = Database.ConnectionString;
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            SetupDgvChiTietHoaDon();
        }

        public HoaDonNhap(int maHDN)
        {
            this.strConnect = Database.ConnectionString;
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            SetupDgvChiTietHoaDon();
            this.currentMaHDN = maHDN;
            this.Text = "CẬP NHẬT HÓA ĐƠN NHẬP";
            if (labelTitle != null) labelTitle.Text = "CẬP NHẬT HÓA ĐƠN NHẬP";
            if (btnSave != null) btnSave.Text = "Cập Nhật";
            LoadInvoiceData(maHDN);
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

        void LoadSPTimKiem(string keyword)
        {
            string sql = @"SELECT MaSP, TenSP, GiaNhap, GiaSi, GiaBanLe
                           FROM SanPham
                           WHERE TenSP LIKE @kw AND TrangThai = N'Hoạt Động'";

            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvChonSP.ForeColor = Color.Black;
            dgvChonSP.DataSource = dt;
        }

        private void AddHoaDon_Load(object sender, EventArgs e)
        {
            dtpNgayNhap.Value = DateTime.Now;
            dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            dtpNgayNhap.Enabled = false;
            LoadNhanVien();
            SetupDgvChonSP();
            SetupDgvChiTietHoaDon();

            if (currentMaHDN == 0)
            {
                txtMaHDN.Text = GenerateNextIdHDN();
            }
        }

        private string GenerateNextIdHDN()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlGetMax = "SELECT ISNULL(MAX(MaHDN), 0) + 1 FROM HoaDonNhap";
                    SqlCommand cmdMax = new SqlCommand(sqlGetMax, conn);
                    int maHDN = Convert.ToInt32(cmdMax.ExecuteScalar());
                    return "HDN" + maHDN.ToString("D2");
                }
            }
            catch
            {
                return "";
            }
        }

        void SetupDgvChonSP()
        {
            dgvChonSP.Columns.Clear();
            dgvChonSP.AutoGenerateColumns = false;

            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "MaSP",
                HeaderText = "Mã Sản Phẩm",
                DataPropertyName = "MaSP",
                Width = 100
            });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TenSP",
                HeaderText = "Tên Sản Phẩm",
                DataPropertyName = "TenSP",
                Width = 200
            });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "GiaSi",
                HeaderText = "Giá Sỉ",
                DataPropertyName = "GiaSi",
                Width = 100
            });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "GiaBanLe",
                HeaderText = "Giá Bán Lẻ",
                DataPropertyName = "GiaBanLe",
                Width = 100
            });
            dgvChonSP.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "GiaNhap",
                HeaderText = "Giá nhập",
                DataPropertyName = "GiaNhap",
                Width = 100
            });
        }

        private void txtChonSP_TextChanged(object sender, EventArgs e)
        {
            LoadSPTimKiem(txtChonSP.Text.Trim());
        }

        void LoadNhanVien()
        {
            string sql = @"SELECT MaNV, TenNV FROM NhanVien WHERE TrangThai = N'Hoạt Động'";
            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboNhanVien.DataSource = dt;
            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = -1;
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
            if (string.IsNullOrEmpty(maSPDangChon))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm từ danh sách");
                return;
            }
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ");
                return;
            }
            if (!decimal.TryParse(txtGiaNhap.Text.Replace(",", ""), out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Giá nhập không hợp lệ");
                return;
            }
            decimal newGiaSi = currentGiaSi;
            decimal newGiaBanLe = currentGiaBanLe;
            if (donGia != currentGiaNhap)
            {
                UpdatePriceForm form = new UpdatePriceForm();
                form.ProductId = maSPDangChon;
                form.ProductName = txtTenSP.Text;
                form.OldImportPrice = currentGiaNhap;
                form.NewImportPrice = donGia;
                form.OldWholesalePrice = currentGiaSi;
                form.OldRetailPrice = currentGiaBanLe;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    newGiaSi = form.NewWholesalePrice;
                    newGiaBanLe = form.NewRetailPrice;
                    currentGiaNhap = donGia;
                    currentGiaSi = newGiaSi;
                    currentGiaBanLe = newGiaBanLe;
                    if (dgvChonSP.DataSource is DataTable dt)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr["MaSP"].ToString() == maSPDangChon)
                            {
                                dr["GiaNhap"] = donGia; dr["GiaSi"] = newGiaSi; dr["GiaBanLe"] = newGiaBanLe;
                                break;
                            }
                        }
                    }
                }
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
                    TinhTongTien(); ClearNhapSP(); return;
                }
            }
            dgvChiTietHoaDon.Rows.Add(maSPDangChon, txtTenSP.Text, soLuong, donGia, soLuong * donGia, newGiaSi, newGiaBanLe);
            TinhTongTien(); ClearNhapSP();
        }

        void SetupDgvChiTietHoaDon()
        {
            dgvChiTietHoaDon.Columns.Clear();
            dgvChiTietHoaDon.AutoGenerateColumns = false;
            dgvChiTietHoaDon.AllowUserToAddRows = false;
            dgvChiTietHoaDon.ForeColor = Color.Black;
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaSP", HeaderText = "Mã SP" });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSP", HeaderText = "Tên SP", Width = 200 });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "Số lượng" });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn giá", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "Thành tiền", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaSi", HeaderText = "Giá Sỉ", Visible = false });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBanLe", HeaderText = "Giá Bán Lẻ", Visible = false });
        }

        void ClearForm()
        {
            dgvChiTietHoaDon.Rows.Clear();
            if (lblThanhTien != null) lblThanhTien.Text = "0";
            if (txtTenSP != null) txtTenSP.Clear();
            if (txtSoLuong != null) txtSoLuong.Clear();
            if (txtGiaNhap != null) txtGiaNhap.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1) { MessageBox.Show("Vui lòng chọn nhân viên"); return; }
            if (dgvChiTietHoaDon.Rows.Count == 0) { MessageBox.Show("Hóa đơn chưa có sản phẩm"); return; }
            SqlConnection conn = new SqlConnection(strConnect);
            conn.Open();
            SqlTransaction tran = conn.BeginTransaction();
            try
            {
                int maHDNIdentity = 0;
                string idHDN = txtMaHDN.Text.Trim();
                if (currentMaHDN > 0)
                {
                    maHDNIdentity = currentMaHDN;
                    string sqlReverse = @"UPDATE SanPham SET SoLuongTon = SoLuongTon - (SELECT SoLuong FROM ChiTietHDNhap WHERE MaHDN = @MaHDN AND MaSP = SanPham.MaSP) WHERE MaSP IN (SELECT MaSP FROM ChiTietHDNhap WHERE MaHDN = @MaHDN)";
                    SqlCommand cmdReverse = new SqlCommand(sqlReverse, conn, tran);
                    cmdReverse.Parameters.AddWithValue("@MaHDN", maHDNIdentity);
                    cmdReverse.ExecuteNonQuery();
                    string sqlDelDet = "DELETE FROM ChiTietHDNhap WHERE MaHDN = @MaHDN";
                    SqlCommand cmdDel = new SqlCommand(sqlDelDet, conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaHDN", maHDNIdentity);
                    cmdDel.ExecuteNonQuery();
                    string sqlUpdate = @"UPDATE HoaDonNhap SET NgayNhap = @NgayNhap, MaNV = @MaNV, TongTien = @TongTien, TrangThai = @TrangThai, GhiChu = @GhiChu WHERE MaHDN = @MaHDN";
                    SqlCommand cmdUpdateHead = new SqlCommand(sqlUpdate, conn, tran);
                    cmdUpdateHead.Parameters.AddWithValue("@MaHDN", maHDNIdentity);
                    cmdUpdateHead.Parameters.AddWithValue("@NgayNhap", dtpNgayNhap.Value);
                    cmdUpdateHead.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    cmdUpdateHead.Parameters.AddWithValue("@TongTien", TinhTongTien());
                    cmdUpdateHead.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);
                    cmdUpdateHead.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmdUpdateHead.ExecuteNonQuery();
                }
                else
                {
                    if (string.IsNullOrEmpty(idHDN)) idHDN = GenerateNextIdHDN();
                    string sqlInsertHD = @"INSERT INTO HoaDonNhap (IdHDN, NgayNhap, MaNV, TongTien, TrangThai, GhiChu) VALUES (@IdHDN, @NgayNhap, @MaNV, @TongTien, N'Đã nhập', @GhiChu); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdHD = new SqlCommand(sqlInsertHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@IdHDN", idHDN);
                    cmdHD.Parameters.AddWithValue("@NgayNhap", dtpNgayNhap.Value);
                    cmdHD.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    cmdHD.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmdHD.Parameters.AddWithValue("@TongTien", TinhTongTien());
                    maHDNIdentity = Convert.ToInt32(cmdHD.ExecuteScalar());
                }
                foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
                {
                    string maSP = row.Cells["MaSP"].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                    decimal thanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                    decimal giaSi = Convert.ToDecimal(row.Cells["GiaSi"].Value);
                    decimal giaBanLe = Convert.ToDecimal(row.Cells["GiaBanLe"].Value);
                    string sqlCT = @"INSERT INTO ChiTietHDNhap (MaHDN, MaSP, SoLuong, DonGia, ThanhTien) VALUES (@MaHDN, @MaSP, @SoLuong, @DonGia, @ThanhTien)";
                    SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran);
                    cmdCT.Parameters.AddWithValue("@MaHDN", maHDNIdentity);
                    cmdCT.Parameters.AddWithValue("@MaSP", maSP);
                    cmdCT.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdCT.Parameters.AddWithValue("@DonGia", donGia);
                    cmdCT.Parameters.AddWithValue("@ThanhTien", thanhTien);
                    cmdCT.ExecuteNonQuery();
                    string sqlUpdateSP = @"UPDATE SanPham SET SoLuongTon = ISNULL(SoLuongTon,0) + @SoLuong, GiaNhap = @DonGia, GiaSi = @GiaSi, GiaBanLe = @GiaBanLe WHERE MaSP = @MaSP";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdateSP, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@DonGia", donGia);
                    cmdUpdate.Parameters.AddWithValue("@GiaSi", giaSi);
                    cmdUpdate.Parameters.AddWithValue("@GiaBanLe", giaBanLe);
                    cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                    cmdUpdate.ExecuteNonQuery();
                }
                tran.Commit();
                MessageBox.Show("Lưu hóa đơn nhập thành công", "Thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Lỗi lưu hóa đơn:\n" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGiaNhap.Text)) return;
            int cursorPos = txtGiaNhap.SelectionStart;
            string text = txtGiaNhap.Text.Replace(",", "");
            if (!decimal.TryParse(text, out decimal value)) return;
            txtGiaNhap.Text = value.ToString("N0");
            txtGiaNhap.SelectionStart = Math.Min(cursorPos + 1, txtGiaNhap.Text.Length);
        }

        private void txtGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void dgvChonSP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvChonSP.Columns[e.ColumnIndex].Name == "GiaSi" || dgvChonSP.Columns[e.ColumnIndex].Name == "GiaBanLe" || dgvChonSP.Columns[e.ColumnIndex].Name == "GiaNhap")
            {
                if (e.Value != null && decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    e.Value = string.Format("{0:N0} ₫", value);
                    e.FormattingApplied = true;
                }
            }
        }

        decimal TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["ThanhTien"].Value == null) continue;
                if (decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out decimal thanhTien)) tong += thanhTien;
            }
            if (lblThanhTien != null) lblThanhTien.Text = tong.ToString("#,##0") + " đ";
            return tong;
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null) { MessageBox.Show("Vui lòng chọn sản phẩm cần xóa"); return; }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvChiTietHoaDon.Rows.Remove(dgvChiTietHoaDon.CurrentRow);
                TinhTongTien();
            }
        }

        private void ClearNhapSP()
        {
            txtTenSP.Clear(); txtSoLuong.Clear(); txtGiaNhap.Clear(); maSPDangChon = null;
            btnThemSPHD.Text = "Thêm Vào Hóa Đơn"; txtTenSP.Focus();
        }
    }
}
