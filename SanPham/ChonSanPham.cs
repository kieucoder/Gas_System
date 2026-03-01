using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BanGas;

namespace BanGas.SanPham
{
    public partial class ChonSanPham : Form
    {
        private string strConnect = Database.ConnectionString;

        public int SelectedMaSP { get; private set; }
        public string SelectedTenSP { get; private set; }
        public decimal SelectedGiaBan { get; private set; }

        public ChonSanPham()
        {
            InitializeComponent();
        }

        private void ChonSanPham_Load(object sender, EventArgs e)
        {
            FormatGrid();
            LoadData();
        }

        private void FormatGrid()
        {
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 45, 49);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSanPham.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 232);
            dgvSanPham.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSanPham.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            dgvSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 252);
        }

        private void LoadData()
        {
            Search("");
        }

        private void Search(string keyword)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string sql = @"
                        SELECT sp.MaSP, sp.TenSP, lsp.TenLoai, sp.GiaBanLe, sp.SoLuongTon
                        FROM SanPham sp
                        INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
                        WHERE sp.TenSP LIKE @kw OR CAST(sp.MaSP AS NVARCHAR) LIKE @kw";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSanPham.DataSource = dt;

                    if (dgvSanPham.Columns.Contains("MaSP")) dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
                    if (dgvSanPham.Columns.Contains("TenSP")) dgvSanPham.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                    if (dgvSanPham.Columns.Contains("TenLoai")) dgvSanPham.Columns["TenLoai"].HeaderText = "Loại";
                    if (dgvSanPham.Columns.Contains("GiaBanLe"))
                    {
                        dgvSanPham.Columns["GiaBanLe"].HeaderText = "Giá Bán Lẻ";
                        dgvSanPham.Columns["GiaBanLe"].DefaultCellStyle.Format = "#,##0";
                    }
                    if (dgvSanPham.Columns.Contains("SoLuongTon")) dgvSanPham.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            Search(txtSearch.Text.Trim());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search(txtSearch.Text.Trim());
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void dgvSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ConfirmSelection();
        }

        private void ConfirmSelection()
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            DataGridViewRow row = dgvSanPham.CurrentRow;
            SelectedMaSP = Convert.ToInt32(row.Cells["MaSP"].Value);
            SelectedTenSP = row.Cells["TenSP"].Value.ToString();
            SelectedGiaBan = Convert.ToDecimal(row.Cells["GiaBanLe"].Value);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (ThemSP frm = new ThemSP())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }
    }
}
