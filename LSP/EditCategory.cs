using BanGas.SP;
using BanGas;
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

namespace BanGas.Category
{
    public partial class EditCategory : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        private int maLoaiDangChon = -1; 
        public EditCategory()
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadLoaiSP();
        }

        void LoadLoaiSP()
        {
            string sql = @"SELECT MaLoai, TenLoai, TrangThai
                   FROM LoaiSanPham
                   ORDER BY MaLoai DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, sqlConn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dt.Columns.Add("MaLoaiHienThi", typeof(string));
            foreach (DataRow r in dt.Rows)
            {
                int ma = (int)r["MaLoai"];
                r["MaLoaiHienThi"] = "ML" + ma.ToString("00");
            }

            dgvLoaiSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiSP.DefaultCellStyle.ForeColor = Color.Black;
            dgvLoaiSP.DataSource = dt;
            dgvLoaiSP.Columns["MaLoai"].Visible = false;
            dgvLoaiSP.Columns["MaLoaiHienThi"].HeaderText = "Mã loại";
            dgvLoaiSP.Columns["TenLoai"].HeaderText = "Tên Loại";
            dgvLoaiSP.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dgvLoaiSP.Columns["MaLoaiHienThi"].DisplayIndex = 0;
            dgvLoaiSP.Columns["TenLoai"].DisplayIndex = 1;
            dgvLoaiSP.Columns["TrangThai"].DisplayIndex = 2;
        }

        private void dgvLoaiSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLoaiSP.Rows[e.RowIndex];

            maLoaiDangChon = (int)row.Cells["MaLoai"].Value;
            txtNameCategory.Text = row.Cells["TenLoai"].Value.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void ClearForm()
        {
            txtNameCategory.Clear();
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
            maLoaiDangChon = -1;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (maLoaiDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn loại cần sửa!");
                return;
            }

            string tenLoai = txtNameCategory.Text.Trim();
            string trangThai = cboTrangThai.Text;

            if (tenLoai == "")
            {
                MessageBox.Show("Tên loại không được để trống!");
                return;
            }

            string sql = @"UPDATE LoaiSanPham
                   SET TenLoai = @ten, TrangThai = @tt
                   WHERE MaLoai = @ma";

            SqlCommand cmd = new SqlCommand(sql, sqlConn);
            cmd.Parameters.AddWithValue("@ten", tenLoai);
            cmd.Parameters.AddWithValue("@tt", trangThai);
            cmd.Parameters.AddWithValue("@ma", maLoaiDangChon);

            sqlConn.Open();
            cmd.ExecuteNonQuery();
            sqlConn.Close();

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Ngừng hoạt động");
            cboTrangThai.SelectedIndex = 0;

            LoadLoaiSP();

            int maLoaiVuaSua = maLoaiDangChon;
            ClearForm();

            MessageBox.Show($"Cập nhật thành công!\nMã loại: ML{maLoaiVuaSua:00}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
