using System;
using BanGas;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xceed.Words.NET;
using Xceed.Document.NET;

namespace BanGas.HDNhap
{
    public partial class ListHDNhap : UserControl
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        public ListHDNhap()
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
        }

        void LoadDanhSachHoaDon()
        {
            try
            {
                string sql = @"
                    SELECT h.MaHDN, h.IdHDN, h.NgayNhap, nv.TenNV, h.TongTien, h.TrangThai, h.GhiChu
                    FROM HoaDonNhap h
                    JOIN NhanVien nv ON h.MaNV = nv.MaNV
                    ORDER BY h.MaHDN DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHoaDonNhap.DataSource = dt;

                if (dgvHoaDonNhap.Columns.Contains("TongTien"))
                    dgvHoaDonNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDonNhap.Columns.Contains("MaHDN")) dgvHoaDonNhap.Columns["MaHDN"].HeaderText = "ID";
                if (dgvHoaDonNhap.Columns.Contains("IdHDN")) dgvHoaDonNhap.Columns["IdHDN"].HeaderText = "Mã Hóa Đơn";
                if (dgvHoaDonNhap.Columns.Contains("NgayNhap"))
                {
                    dgvHoaDonNhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                    dgvHoaDonNhap.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy h:mm tt";
                }
                if (dgvHoaDonNhap.Columns.Contains("TenNV")) dgvHoaDonNhap.Columns["TenNV"].HeaderText = "Nhân Viên";
                if (dgvHoaDonNhap.Columns.Contains("TongTien")) dgvHoaDonNhap.Columns["TongTien"].HeaderText = "Tổng Tiền";
                if (dgvHoaDonNhap.Columns.Contains("TrangThai")) dgvHoaDonNhap.Columns["TrangThai"].HeaderText = "Trạng Thái";
                if (dgvHoaDonNhap.Columns.Contains("GhiChu"))
                {
                    dgvHoaDonNhap.Columns["GhiChu"].HeaderText = "Ghi Chú";
                    dgvHoaDonNhap.Columns["GhiChu"].DefaultCellStyle.NullValue = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        void LoadChiTietHoaDon(int maHDN)
        {
            string sql = @"
                SELECT sp.TenSP, ct.SoLuong, ct.DonGia, ct.ThanhTien
                FROM ChiTietHDNhap ct
                JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaHDN = @MaHDN";

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaHDN", maHDN);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTietHDNhap.DataSource = dt;

                    if (dgvChiTietHDNhap.Columns.Contains("DonGia")) dgvChiTietHDNhap.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    if (dgvChiTietHDNhap.Columns.Contains("ThanhTien")) dgvChiTietHDNhap.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                    if (dgvChiTietHDNhap.Columns.Contains("DonGia")) dgvChiTietHDNhap.Columns["DonGia"].HeaderText = "Đơn Giá";
                    if (dgvChiTietHDNhap.Columns.Contains("ThanhTien")) dgvChiTietHDNhap.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                    if (dgvChiTietHDNhap.Columns.Contains("SoLuong")) dgvChiTietHDNhap.Columns["SoLuong"].HeaderText = "Số Lượng";
                    if (dgvChiTietHDNhap.Columns.Contains("TenSP")) dgvChiTietHDNhap.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }

        private void btnAddHDNhap_Click(object sender, EventArgs e)
        {
            HoaDonNhap hoadonNhap = new HoaDonNhap();
            if (hoadonNhap.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachHoaDon();
            }
        }

        void LoadDanhSachHoaDonFilter()
        {
            string keyword = txtSearch.Text.Trim();
            string sql = @"
                SELECT h.MaHDN, h.IdHDN, h.NgayNhap, nv.TenNV, h.TongTien, h.TrangThai, h.GhiChu
                FROM HoaDonNhap h
                JOIN NhanVien nv ON h.MaNV = nv.MaNV
                WHERE h.NgayNhap BETWEEN @FromDate AND @ToDate
                  AND (h.IdHDN LIKE @kw OR nv.TenNV LIKE @kw)
                ORDER BY h.MaHDN DESC";

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, strConnect);
                da.SelectCommand.Parameters.AddWithValue("@FromDate", dtFrom.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@ToDate", dtTo.Value.Date.AddDays(1).AddSeconds(-1));
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHoaDonNhap.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc dữ liệu: " + ex.Message);
            }
        }

        private void EnsureGhiChuColumnExists()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sqlCheck = "SELECT COL_LENGTH('HoaDonNhap', 'GhiChu')";
                    SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                    if (cmdCheck.ExecuteScalar() == DBNull.Value)
                    {
                        string sqlAdd = "ALTER TABLE HoaDonNhap ADD GhiChu NVARCHAR(MAX)";
                        SqlCommand cmdAdd = new SqlCommand(sqlAdd, conn);
                        cmdAdd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private void ListHDNhap_Load(object sender, EventArgs e)
        {
            EnsureGhiChuColumnExists();
            dtFrom.Format = DateTimePickerFormat.Custom;
            dtFrom.CustomFormat = "dd/MM/yyyy";
            dtTo.Format = DateTimePickerFormat.Custom;
            dtTo.CustomFormat = "dd/MM/yyyy";
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
            LoadDanhSachHoaDon();
        }

        private void dgvHoaDonNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int maHDN = Convert.ToInt32(dgvHoaDonNhap.Rows[e.RowIndex].Cells["MaHDN"].Value);
                LoadChiTietHoaDon(maHDN);
            }
        }

        private void btnFind_Click(object sender, EventArgs e) => LoadDanhSachHoaDonFilter();
        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadDanhSachHoaDonFilter();
        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
            if (dtFrom.Value > dtTo.Value) { MessageBox.Show("Từ ngày không được lớn hơn đến ngày"); dtFrom.Value = dtTo.Value; return; }
            LoadDanhSachHoaDonFilter();
        }
        private void dtTo_ValueChanged(object sender, EventArgs e)
        {
            if (dtTo.Value < dtFrom.Value) { MessageBox.Show("Đến ngày không được nhỏ hơn từ ngày"); dtTo.Value = dtFrom.Value; return; }
            LoadDanhSachHoaDonFilter();
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonNhap.CurrentRow == null || dgvHoaDonNhap.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DataGridViewRow row = dgvHoaDonNhap.CurrentRow;
                string idHDN = row.Cells["IdHDN"].Value.ToString();
                string ngayNhap = row.Cells["NgayNhap"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["NgayNhap"].Value).ToString("dd/MM/yyyy") : "";
                string tenNV = row.Cells["TenNV"].Value != DBNull.Value ? row.Cells["TenNV"].Value.ToString() : "";
                decimal tongTienVal = row.Cells["TongTien"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["TongTien"].Value) : 0;
                string bangChu = NumberToText(tongTienVal);

                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HDNhap.docx");
                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("Không tìm thấy file mẫu HDNhap.docx tại: " + templatePath);
                    return;
                }

                using (DocX doc = DocX.Load(templatePath))
                {
                    doc.ReplaceText("{{HDN}}", idHDN);
                    doc.ReplaceText("{{NgayNhap}}", ngayNhap);
                    doc.ReplaceText("{{TenNV}}", tenNV);
                    doc.ReplaceText("{{TongTien}}", tongTienVal.ToString("N0"));
                    doc.ReplaceText("{{BangChu}}", bangChu);

                    DataTable dt = new DataTable();
                    string sql = @"SELECT sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGia, ct.ThanhTien FROM ChiTietHDNhap ct JOIN SanPham sp ON ct.MaSP = sp.MaSP WHERE ct.MaHDN = @MaHDN";
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaHDN", row.Cells["MaHDN"].Value);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }

                    Xceed.Document.NET.Table table = null;
                    int templateRowIndex = -1;
                    foreach (var t in doc.Tables)
                    {
                        for (int i = 0; i < t.Rows.Count; i++)
                        {
                            if (t.Rows[i].Cells.Any(c => c.Paragraphs.Any(p => p.Text.Contains("{{TenSP}}"))))
                            {
                                table = t; templateRowIndex = i; break;
                            }
                        }
                        if (table != null) break;
                    }

                    if (table != null && templateRowIndex != -1)
                    {
                        Xceed.Document.NET.Row templateRow = table.Rows[templateRowIndex];
                        int stt = 1; int tongSoLuong = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            int sl = Convert.ToInt32(dr["SoLuong"]);
                            tongSoLuong += sl;
                            Xceed.Document.NET.Row newRow = table.InsertRow(templateRow, templateRowIndex + stt);
                            newRow.ReplaceText("{{STT}}", stt.ToString());
                            newRow.ReplaceText("{{TenSP}}", dr["TenSP"].ToString());
                            newRow.ReplaceText("{{DVT}}", dr["DonViTinh"].ToString());
                            newRow.ReplaceText("{{SoLuong}}", sl.ToString());
                            newRow.ReplaceText("{{DonGia}}", Convert.ToDecimal(dr["DonGia"]).ToString("N0"));
                            newRow.ReplaceText("{{ThanhTien}}", Convert.ToDecimal(dr["ThanhTien"]).ToString("N0"));
                            stt++;
                        }
                        templateRow.Remove();
                        doc.ReplaceText("{{TongSL}}", tongSoLuong.ToString());
                    }

                    SaveFileDialog dlg = new SaveFileDialog { Filter = "Word Files|*.docx", FileName = "HDNhap_" + idHDN + ".docx" };
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        doc.SaveAs(dlg.FileName);
                        MessageBox.Show("Xuất hóa đơn thành công!");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = dlg.FileName, UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        public string NumberToText(decimal inputNumber, bool suffix = true)
        {
            if (inputNumber == 0) return "Không đồng";
            long sNumber = (long)Math.Round(inputNumber, 0);
            string result = ReadNumber(sNumber.ToString());
            return result + (suffix ? " đồng" : "");
        }

        private string ReadNumber(string number)
        {
            long so = long.Parse(number);
            if (so == 0) return "không";
            string[] Tram = { "", "nghìn", "triệu", "tỷ" };
            string Chuoi = ""; int Hauto = 0;
            do
            {
                long Ty = so % 1000;
                if (Ty > 0) Chuoi = DocHangChuc(Ty, so >= 1000 && Hauto > 0) + " " + Tram[Hauto] + " " + Chuoi;
                Hauto++; so /= 1000;
            } while (so > 0);
            return Chuoi.Trim();
        }

        private string DocHangChuc(long so, bool daydu)
        {
            string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string chuoi = ""; long tram = so / 100; long chuc = (so % 100) / 10; long donvi = so % 10;
            if (daydu || tram > 0)
            {
                chuoi += ChuSo[tram] + " trăm";
                if (chuc == 0 && donvi == 0) return chuoi;
            }
            if (chuc == 0 && (daydu || tram > 0) && donvi > 0) chuoi += " linh";
            if (chuc == 1)
            {
                chuoi += " mười";
                if (donvi == 1) chuoi += " một"; else if (donvi > 0) chuoi += " " + ChuSo[donvi];
            }
            else if (chuc > 1)
            {
                chuoi += " " + ChuSo[chuc] + " mươi";
                if (donvi == 1) chuoi += " mốt"; else if (donvi == 5) chuoi += " lăm"; else if (donvi > 0) chuoi += " " + ChuSo[donvi];
            }
            else if (chuc == 0 && donvi > 0) chuoi += " " + ChuSo[donvi];
            return chuoi;
        }

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonNhap.CurrentRow == null || dgvHoaDonNhap.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int maHDN = Convert.ToInt32(dgvHoaDonNhap.CurrentRow.Cells["MaHDN"].Value);
            EditHoaDon frm = new EditHoaDon(maHDN);
            if (frm.ShowDialog() == DialogResult.OK) LoadDanhSachHoaDon();
        }
    }
}
