using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BanGas.ChiTieu
{
    public partial class AddChiTieu : Form
    {
        private string strConnect = Database.ConnectionString;
        private int? maKH = null;
        private int? maSP = null;

        public AddChiTieu()
        {
            InitializeComponent();
        }

        private void AddChiTieu_Load(object sender, EventArgs e)
        {
            dtpNgayChi.Value = DateTime.Now;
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
                    string sql = @"INSERT INTO ChiTieu (NgayChi, MaKH, TenKH, MaSP, TenSP, SoLuong, DonGia, ThanhTien, LoaiChi, Lai, Chi, GhiChu)
                                   VALUES (@NgayChi, @MaKH, @TenKH, @MaSP, @TenSP, @SoLuong, @DonGia, @ThanhTien, @LoaiChi, @Lai, @Chi, @GhiChu)";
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

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm chi tiêu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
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
