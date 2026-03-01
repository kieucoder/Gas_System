using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas.ChiTieu
{
    public partial class EditChiTieu : Form
    {
        private string strConnect = Database.ConnectionString;
        private int _maCT;
        private int? maKH = null;
        private int? maSP = null;

        public EditChiTieu(int maCT)
        {
            InitializeComponent();
            _maCT = maCT;
        }

        private void EditChiTieu_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"SELECT c.*, k.TenKH as DbTenKH, s.TenSP as DbTenSP 
                                   FROM ChiTieu c 
                                   LEFT JOIN KhachHang k ON c.MaKH = k.MaKH 
                                   LEFT JOIN SanPham s ON c.MaSP = s.MaSP 
                                   WHERE c.MaChiTieu = @MaChiTieu";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaChiTieu", _maCT);

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        dtpNgayChi.Value = dr["NgayChi"] != DBNull.Value ? Convert.ToDateTime(dr["NgayChi"]) : DateTime.Now;
                        txtLoaiChi.Text = dr["LoaiChi"].ToString();
                        
                        if (dr["MaKH"] != DBNull.Value)
                        {
                            maKH = Convert.ToInt32(dr["MaKH"]);
                        }
                        // Preferred: use manual TenKH if stored, otherwise from joined table
                        string displayNameKH = dr["TenKH"] != DBNull.Value && !string.IsNullOrEmpty(dr["TenKH"].ToString()) 
                                               ? dr["TenKH"].ToString() : dr["DbTenKH"].ToString();
                        txtTenKH.Text = displayNameKH;

                        if (dr["MaSP"] != DBNull.Value)
                        {
                            maSP = Convert.ToInt32(dr["MaSP"]);
                        }
                        string displayNameSP = dr["TenSP"] != DBNull.Value && !string.IsNullOrEmpty(dr["TenSP"].ToString()) 
                                               ? dr["TenSP"].ToString() : dr["DbTenSP"].ToString();
                        txtTenSP.Text = displayNameSP;

                        txtSoLuong.Text = Convert.ToDecimal(dr["SoLuong"]).ToString("N0");
                        txtDonGia.Text = Convert.ToDecimal(dr["DonGia"]).ToString("N0");
                        txtThanhTien.Text = Convert.ToDecimal(dr["ThanhTien"]).ToString("N0");
                        txtLai.Text = Convert.ToDecimal(dr["Lai"]).ToString("N0");
                        txtChi.Text = Convert.ToDecimal(dr["Chi"]).ToString("N0");
                        txtGhiChu.Text = dr["GhiChu"].ToString();
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void Calculation_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null && (txt == txtDonGia || txt == txtLai || txt == txtChi))
            {
                FormatNumber(txt);
            }

            try
            {
                decimal sl = 0;
                decimal dg = 0;
                decimal.TryParse(txtSoLuong.Text.Replace(",", ""), out sl);
                decimal.TryParse(txtDonGia.Text.Replace(",", ""), out dg);
                
                decimal tt = sl * dg;
                txtThanhTien.Text = tt > 0 ? tt.ToString("N0") : "";
            }
            catch { }
        }

        private void FormatNumber(TextBox txt)
        {
            try
            {
                string value = txt.Text.Replace(",", "");
                if (string.IsNullOrEmpty(value)) return;
                if (decimal.TryParse(value, out decimal n))
                {
                    txt.TextChanged -= Calculation_TextChanged;
                    int selectionStart = txt.SelectionStart;
                    int oldLength = txt.Text.Length;
                    txt.Text = n.ToString("N0");
                    int newLength = txt.Text.Length;
                    txt.SelectionStart = Math.Max(0, selectionStart + (newLength - oldLength));
                    txt.TextChanged += Calculation_TextChanged;
                }
            }
            catch { }
        }

        private void btnSelectKH_Click(object sender, EventArgs e)
        {
            using (BanGas.HDXuat.ChonKhachHang frm = new BanGas.HDXuat.ChonKhachHang())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    maKH = frm.SelectedMaKH;
                    txtTenKH.Text = frm.SelectedTenKH;
                }
            }
        }

        private void btnSelectSP_Click(object sender, EventArgs e)
        {
            using (BanGas.SanPham.ChonSanPham frm = new BanGas.SanPham.ChonSanPham())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    maSP = frm.SelectedMaSP;
                    txtTenSP.Text = frm.SelectedTenSP;
                    txtDonGia.Text = frm.SelectedGiaBan.ToString("N0");
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLoaiChi.Text))
            {
                MessageBox.Show("Vui lòng nhập loại chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLoaiChi.Focus();
                return;
            }

            decimal sl, dg, tt, lai, chi;
            decimal.TryParse(txtSoLuong.Text.Replace(",", ""), out sl);
            decimal.TryParse(txtDonGia.Text.Replace(",", ""), out dg);
            decimal.TryParse(txtThanhTien.Text.Replace(",", ""), out tt);
            decimal.TryParse(txtLai.Text.Replace(",", ""), out lai);
            decimal.TryParse(txtChi.Text.Replace(",", ""), out chi);

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"UPDATE ChiTieu SET 
                                   NgayChi = @NgayChi, MaKH = @MaKH, TenKH = @TenKH, MaSP = @MaSP, TenSP = @TenSP, 
                                   SoLuong = @SoLuong, DonGia = @DonGia, ThanhTien = @ThanhTien, 
                                   LoaiChi = @LoaiChi, Lai = @Lai, Chi = @Chi, GhiChu = @GhiChu
                                   WHERE MaChiTieu = @MaChiTieu";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@NgayChi", dtpNgayChi.Value);
                    cmd.Parameters.AddWithValue("@MaKH", (object)maKH ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaSP", (object)maSP ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoLuong", sl);
                    cmd.Parameters.AddWithValue("@DonGia", dg);
                    cmd.Parameters.AddWithValue("@ThanhTien", tt);
                    cmd.Parameters.AddWithValue("@LoaiChi", txtLoaiChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lai", lai);
                    cmd.Parameters.AddWithValue("@Chi", chi);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaChiTieu", _maCT);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật chi tiêu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewKH_Click(object sender, EventArgs e)
        {
            using (BanGas.KhachHang.AddCustomer frm = new BanGas.KhachHang.AddCustomer())
            {
                frm.ShowDialog();
            }
        }

        private void btnAddNewSP_Click(object sender, EventArgs e)
        {
            using (BanGas.SanPham.ThemSP frm = new BanGas.SanPham.ThemSP())
            {
                frm.ShowDialog();
            }
        }
    }
}
