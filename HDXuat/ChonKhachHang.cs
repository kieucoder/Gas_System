using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BanGas;

namespace BanGas.HDXuat
{
    public partial class ChonKhachHang : Form
    {
        private string strConnect = Database.ConnectionString;

        public int SelectedMaKH { get; private set; }
        public string SelectedTenKH { get; private set; }
        public string SelectedSDT { get; private set; }
        public decimal SelectedNoCu { get; private set; }

        public ChonKhachHang()
        {
            InitializeComponent();
        }

        private void ChonKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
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
                        SELECT k.MaKH, k.TenKH, k.SDT, k.DiaChi, 
                        (SELECT ISNULL(SUM(ConNo), 0) FROM HoaDonXuat WHERE SDT = k.SDT) AS TongNo
                        FROM KhachHang k
                        WHERE k.TenKH LIKE @kw OR k.SDT LIKE @kw OR CAST(k.MaKH AS NVARCHAR) LIKE @kw";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKhachHang.DataSource = dt;

                    if (dgvKhachHang.Columns.Contains("TongNo")) dgvKhachHang.Columns["TongNo"].DefaultCellStyle.Format = "#,##0";
                    if (dgvKhachHang.Columns.Contains("MaKH")) dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
                    if (dgvKhachHang.Columns.Contains("TenKH")) dgvKhachHang.Columns["TenKH"].HeaderText = "Tên Khách Hàng";
                    if (dgvKhachHang.Columns.Contains("SDT")) dgvKhachHang.Columns["SDT"].HeaderText = "Số Điện Thoại";
                    if (dgvKhachHang.Columns.Contains("DiaChi")) dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    if (dgvKhachHang.Columns.Contains("TongNo")) dgvKhachHang.Columns["TongNo"].HeaderText = "Nợ Cũ";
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

        private void dgvKhachHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ConfirmSelection();
        }

        private void ConfirmSelection()
        {
            if (dgvKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            DataGridViewRow row = dgvKhachHang.CurrentRow;
            SelectedMaKH = Convert.ToInt32(row.Cells["MaKH"].Value);
            SelectedTenKH = row.Cells["TenKH"].Value.ToString();
            SelectedSDT = row.Cells["SDT"].Value.ToString();
            SelectedNoCu = Convert.ToDecimal(row.Cells["TongNo"].Value);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (BanGas.KhachHang.AddCustomer frm = new BanGas.KhachHang.AddCustomer())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }
    }
}
