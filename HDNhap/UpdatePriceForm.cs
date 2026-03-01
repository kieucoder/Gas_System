using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using BanGas;

namespace BanGas.HDNhap
{
    public partial class UpdatePriceForm : Form
    {
        public decimal OldImportPrice { get; set; }
        public decimal NewImportPrice { get; set; }
        public decimal OldWholesalePrice { get; set; }
        public decimal OldRetailPrice { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }

        public decimal NewWholesalePrice { get; private set; }
        public decimal NewRetailPrice { get; private set; }

        private string strConnect = Database.ConnectionString;

        public UpdatePriceForm()
        {
            InitializeComponent();
        }

        private void UpdatePriceForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"CẬP NHẬT GIÁ: {ProductName} ({ProductId})";
            txtOldImport.Text = OldImportPrice.ToString("N0");
            txtNewImport.Text = NewImportPrice.ToString("N0");
            txtNewWholesale.Text = OldWholesalePrice.ToString("N0");
            txtNewRetail.Text = OldRetailPrice.ToString("N0");
            txtNewWholesale.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                NewWholesalePrice = decimal.Parse(txtNewWholesale.Text.Replace(",", ""));
                NewRetailPrice = decimal.Parse(txtNewRetail.Text.Replace(",", ""));
                UpdateGiaSanPham(ProductId, NewImportPrice, NewWholesalePrice, NewRetailPrice);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void UpdateGiaSanPham(string maSP, decimal giaNhap, decimal giaSi, decimal giaBanLe)
        {
            string sql = @"UPDATE SanPham SET GiaNhap = @GiaNhap, GiaSi = @GiaSi, GiaBanLe = @GiaBanLe WHERE MaSP = @MaSP";
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                    cmd.Parameters.AddWithValue("@GiaSi", giaSi);
                    cmd.Parameters.AddWithValue("@GiaBanLe", giaBanLe);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật giá sản phẩm: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            if (!decimal.TryParse(txtNewWholesale.Text.Replace(",", ""), out decimal wsPrice))
            {
                MessageBox.Show("Giá bán sỉ không hợp lệ"); txtNewWholesale.Focus(); return false;
            }
            if (!decimal.TryParse(txtNewRetail.Text.Replace(",", ""), out decimal rtPrice))
            {
                MessageBox.Show("Giá bán lẻ không hợp lệ"); txtNewRetail.Focus(); return false;
            }
            if (wsPrice < NewImportPrice)
            {
                MessageBox.Show("Giá bán sỉ không được nhỏ hơn giá nhập!", "Ràng buộc giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewWholesale.Focus(); return false;
            }
            if (wsPrice >= rtPrice)
            {
                MessageBox.Show("Giá bán sỉ phải nhỏ hơn giá bán lẻ!", "Ràng buộc giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewWholesale.Focus(); return false;
            }
            if (rtPrice < NewImportPrice || rtPrice <= wsPrice)
            {
                MessageBox.Show("Giá bán lẻ phải lớn giá bán sỉ và không được nhỏ hơn giá nhập!", "Ràng buộc giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewRetail.Focus(); return false;
            }
            return true;
        }

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void txtNewWholesale_TextChanged(object sender, EventArgs e) => FormatCurrency(txtNewWholesale);
        private void txtNewRetail_TextChanged(object sender, EventArgs e) => FormatCurrency(txtNewRetail);

        private void FormatCurrency(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text)) return;
            int cursorPosition = txt.SelectionStart;
            string originalText = txt.Text.Replace(",", "");
            if (decimal.TryParse(originalText, out decimal value))
            {
                txt.TextChanged -= txtNewWholesale_TextChanged;
                txt.TextChanged -= txtNewRetail_TextChanged;
                txt.Text = value.ToString("N0");
                txt.SelectionStart = Math.Max(0, Math.Min(txt.TextLength, cursorPosition + (txt.Text.Length - originalText.Length)));
                if (txt.SelectionStart == 0 && txt.TextLength > 0) txt.SelectionStart = txt.TextLength;
                if (txt == txtNewWholesale) txt.TextChanged += txtNewWholesale_TextChanged;
                else txt.TextChanged += txtNewRetail_TextChanged;
            }
        }
    }
}
