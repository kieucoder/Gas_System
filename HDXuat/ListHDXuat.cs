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

namespace BanGas.HDXuat
{
    public partial class ListHDXuat : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ListHDXuat()
        {
            InitializeComponent();
            this.Load += ListHDXuat_Load;
        }

        private void ListHDXuat_Load(object sender, EventArgs e)
        {
            dtFrom.Format = DateTimePickerFormat.Custom;
            dtFrom.CustomFormat = "dd/MM/yyyy";
            dtTo.Format = DateTimePickerFormat.Custom;
            dtTo.CustomFormat = "dd/MM/yyyy";
            dtFrom.Value = DateTime.Now.AddDays(-30);
            dtTo.Value = DateTime.Now;
            LoadDS_HDXuatFilter();
        }

        private void dgvListHDXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvListHDXuat.Rows[e.RowIndex];
                if (row.Cells["MaHDX"].Value != null)
                {
                    int maHDX = Convert.ToInt32(row.Cells["MaHDX"].Value);
                    LoadChiTietHDXuat(maHDX);
                }
            }
        }

        private void LoadChiTietHDXuat(int maHDX)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    string sql = @"
                        SELECT ct.MaSP AS [Mã SP], ct.TenSP AS [Tên Sản Phẩm], ct.SoLuong AS [Số Lượng], 
                        ct.DonGia AS [Đơn Giá], ct.ThanhTien AS [Thành Tiền]
                        FROM ChiTietHDXuat ct
                        WHERE ct.MaHDX = @MaHDX";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaHDX", maHDX);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTiet.DataSource = dt;
                    if (dgvChiTiet.Columns.Contains("Đơn Giá")) dgvChiTiet.Columns["Đơn Giá"].DefaultCellStyle.Format = "#,##0";
                    if (dgvChiTiet.Columns.Contains("Thành Tiền")) dgvChiTiet.Columns["Thành Tiền"].DefaultCellStyle.Format = "#,##0";
                    dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải chi tiết: " + ex.Message); }
        }

        private void btnAddHDXuat_Click(object sender, EventArgs e)
        {
            HDXuat hdx = new HDXuat();
            if (hdx.ShowDialog() == DialogResult.OK) LoadDS_HDXuatFilter();
        }

        private void btnFind_Click(object sender, EventArgs e) => LoadDS_HDXuatFilter();

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dgvListHDXuat.CurrentRow == null) { MessageBox.Show("Chọn hóa đơn!"); return; }
            try
            {
                DataGridViewRow row = dgvListHDXuat.CurrentRow;
                string maHDX = row.Cells["MaHDX"].Value.ToString();
                string idHDX = row.Cells["Mã Hóa Đơn"].Value.ToString();
                string ngayXuat = row.Cells["Ngày Xuất"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["Ngày Xuất"].Value).ToString("dd/MM/yyyy h:mm tt") : "";
                string tenKH = row.Cells["Khách Hàng"].Value != DBNull.Value ? row.Cells["Khách Hàng"].Value.ToString() : "";
                decimal tongTienVal = row.Cells["Tổng Tiền"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["Tổng Tiền"].Value) : 0;
                string bangChu = NumberToText(tongTienVal);

                DataTable dt = new DataTable();
                string sql = "SELECT sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGia, ct.ThanhTien FROM ChiTietHDXuat ct JOIN SanPham sp ON ct.MaSP = sp.MaSP WHERE ct.MaHDX = @MaHDX";
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaHDX", maHDX);
                    da.Fill(dt);
                }

                SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "HoaDon_Excel_" + idHDX + ".csv" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("HÓA ĐƠN XUẤT,,,");
                    sb.AppendLine("Mã HD:," + idHDX + ",,");
                    sb.AppendLine("Ngày xuất:," + ngayXuat + ",,");
                    sb.AppendLine("Khách hàng:," + tenKH + ",,");
                    sb.AppendLine("--------------------------------------------------");
                    sb.AppendLine("STT,Tên SP,ĐVT,Số Lượng,Đơn Giá,Thành Tiền");
                    int stt = 1;
                    foreach (DataRow dr in dt.Rows)
                    {
                        string tenSP = dr["TenSP"].ToString().Replace("\"", "\"\"");
                        sb.AppendLine($"{stt},\"{tenSP}\",{dr["DonViTinh"]},{dr["SoLuong"]},{Convert.ToDecimal(dr["DonGia"]):N0},{Convert.ToDecimal(dr["ThanhTien"]):N0}");
                        stt++;
                    }
                    sb.AppendLine("");
                    sb.AppendLine("Tổng cộng:," + tongTienVal.ToString("N0") + " VNĐ,,");
                    sb.AppendLine("Bằng chữ:," + "\"" + bangChu + "\"" + ",,");
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất Excel thành công!");
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true });
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (dgvListHDXuat.CurrentRow == null) { MessageBox.Show("Chọn hóa đơn!"); return; }
            try
            {
                DataGridViewRow row = dgvListHDXuat.CurrentRow;
                string maHDX = row.Cells["MaHDX"].Value.ToString();
                string idHDX = row.Cells["Mã Hóa Đơn"].Value.ToString();
                string ngayXuat = row.Cells["Ngày Xuất"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["Ngày Xuất"].Value).ToString("dd/MM/yyyy h:mm tt") : "";
                string tenNV = row.Cells["Nhân Viên"].Value != DBNull.Value ? row.Cells["Nhân Viên"].Value.ToString() : "";
                string tenKH = row.Cells["Khách Hàng"].Value != DBNull.Value ? row.Cells["Khách Hàng"].Value.ToString() : "";
                decimal tongTienVal = row.Cells["Tổng Tiền"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["Tổng Tiền"].Value) : 0;
                string bangChu = NumberToText(tongTienVal);

                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HDXuat.docx");
                if (!File.Exists(templatePath)) { MessageBox.Show("Thiếu file mẫu: " + templatePath); return; }

                using (DocX doc = DocX.Load(templatePath))
                {
                    doc.ReplaceText("{{HDX}}", idHDX);
                    doc.ReplaceText("{{NgayXuat}}", ngayXuat);
                    doc.ReplaceText("{{TenNV}}", tenNV);
                    doc.ReplaceText("{{TenKH}}", tenKH);
                    doc.ReplaceText("{{TongTien}}", tongTienVal.ToString("N0"));
                    doc.ReplaceText("{{BangChu}}", bangChu);

                    DataTable dt = new DataTable();
                    string sql = @"SELECT sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGia, ct.ThanhTien FROM ChiTietHDXuat ct JOIN SanPham sp ON ct.MaSP = sp.MaSP WHERE ct.MaHDX = @MaHDX";
                    using (SqlConnection conn = new SqlConnection(strConnect))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                        da.SelectCommand.Parameters.AddWithValue("@MaHDX", maHDX);
                        da.Fill(dt);
                    }

                    Xceed.Document.NET.Table table = null; int templateRowIndex = -1;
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

                    SaveFileDialog dlg = new SaveFileDialog { Filter = "Word Files|*.docx", FileName = "HDXuat_" + idHDX + ".docx" };
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        doc.SaveAs(dlg.FileName); MessageBox.Show("Xuất Word thành công!");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = dlg.FileName, UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        public string NumberToText(decimal inputNumber)
        {
            if (inputNumber == 0) return "Không đồng";
            if (inputNumber < 0) return "Số tiền âm";
            string result = ""; long sNumber = (long)Math.Round(inputNumber, 0); string[] Tram = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ" };
            int unitIndex = 0;
            while (sNumber > 0)
            {
                long group = sNumber % 1000;
                if (group > 0) result = DocSo3ChuSo(group, sNumber >= 1000) + " " + Tram[unitIndex] + " " + result;
                sNumber /= 1000; unitIndex++;
            }
            result = result.Trim();
            if (string.IsNullOrEmpty(result)) return "Không đồng";
            return char.ToUpper(result[0]) + result.Substring(1) + " đồng";
        }

        private string DocSo3ChuSo(long so, bool daydu)
        {
            string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string chuoi = ""; long tram = so / 100; long chuc = (so % 100) / 10; long donvi = so % 10;
            if (tram > 0 || daydu)
            {
                chuoi += ChuSo[tram] + " trăm";
                if (chuc == 0 && donvi == 0) return chuoi;
            }
            if (chuc == 0 && donvi > 0) chuoi += " lẻ " + ChuSo[donvi];
            else if (chuc == 1)
            {
                chuoi += " mười";
                if (donvi == 1) chuoi += " một"; else if (donvi == 5) chuoi += " lăm"; else if (donvi > 0) chuoi += " " + ChuSo[donvi];
            }
            else if (chuc > 1)
            {
                chuoi += " " + ChuSo[chuc] + " mươi";
                if (donvi == 1) chuoi += " mốt"; else if (donvi == 5) chuoi += " lăm"; else if (donvi > 0) chuoi += " " + ChuSo[donvi];
            }
            return chuoi;
        }

        private void LoadDS_HDXuatFilter()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    string sql = @"
                        SELECT h.IdHDX AS [Mã Hóa Đơn], h.NgayXuat AS [Ngày Xuất], h.TenKH AS [Khách Hàng],
                        nv.TenNV AS [Nhân Viên], h.TongTien AS [Tổng Tiền], h.TienKhachTra AS [Khách Trả],
                        h.ConNo AS [Còn Nợ], h.TrangThai AS [Trạng Thái], h.GhiChu AS [Ghi Chú], h.MaHDX, h.IdHDX
                        FROM HoaDonXuat h
                        LEFT JOIN NhanVien nv ON h.MaNV = nv.MaNV
                        WHERE h.NgayXuat BETWEEN @FromDate AND @ToDate
                          AND (h.IdHDX LIKE @kw OR h.TenKH LIKE @kw OR nv.TenNV LIKE @kw)
                        ORDER BY h.NgayXuat DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@FromDate", dtFrom.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@ToDate", dtTo.Value.Date.AddDays(1).AddSeconds(-1));
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvListHDXuat.DataSource = dt;
                    if (dgvListHDXuat.Columns.Contains("Ngày Xuất")) dgvListHDXuat.Columns["Ngày Xuất"].DefaultCellStyle.Format = "dd/MM/yyyy h:mm tt";
                    if (dgvListHDXuat.Columns.Contains("Tổng Tiền")) dgvListHDXuat.Columns["Tổng Tiền"].DefaultCellStyle.Format = "#,##0";
                    if (dgvListHDXuat.Columns.Contains("Khách Trả")) dgvListHDXuat.Columns["Khách Trả"].DefaultCellStyle.Format = "#,##0";
                    if (dgvListHDXuat.Columns.Contains("Còn Nợ")) dgvListHDXuat.Columns["Còn Nợ"].DefaultCellStyle.Format = "#,##0";
                    if (dgvListHDXuat.Columns.Contains("MaHDX")) dgvListHDXuat.Columns["MaHDX"].Visible = false;
                    if (dgvListHDXuat.Columns.Contains("IdHDX")) dgvListHDXuat.Columns["IdHDX"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách: " + ex.Message); }
        }

        private void dtFrom_ValueChanged(object sender, EventArgs e) => LoadDS_HDXuatFilter();
        private void dtTo_ValueChanged(object sender, EventArgs e) => LoadDS_HDXuatFilter();
        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadDS_HDXuatFilter();

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (dgvListHDXuat.CurrentRow == null) { MessageBox.Show("Chọn hóa đơn!"); return; }
            string idHDX = dgvListHDXuat.CurrentRow.Cells["IdHDX"].Value.ToString();
            EditHDXuat hdx = new EditHDXuat(idHDX);
            if (hdx.ShowDialog() == DialogResult.OK) LoadDS_HDXuatFilter();
        }
    }
}
