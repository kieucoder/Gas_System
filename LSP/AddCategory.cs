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

namespace BanGas
{
    public partial class AddCategory : Form
    {
        private string strConnect = Database.ConnectionString;
        private SqlConnection sqlConn;

        public AddCategory()
        {
            sqlConn = new SqlConnection(strConnect);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        string TaoMaLoai()
        {
            string sql = "SELECT TOP 1 MaLoai FROM LoaiSanPham ORDER BY MaLoai DESC";
            SqlCommand cmd = new SqlCommand(sql, sqlConn);

            sqlConn.Open();
            object kq = cmd.ExecuteScalar();
            sqlConn.Close();

            if (kq == null)
                return "ML01";

            // If MaLoai is an integer, handle it accordingly. 
            // In the original, it tried substring(2) meaning it expected string like 'ML01'.
            // But if it's an integer PRIMARY KEY AUTOINCREMENT in SQLite, it will just be a number.
            // Let's assume it's an integer based on the Database.cs schema.
            
            int so = 0;
            if (int.TryParse(kq.ToString(), out so))
            {
                so++;
            }
            else
            {
                // Fallback for string format if it was actually stored as string
                try {
                    so = int.Parse(kq.ToString().Substring(2)) + 1;
                } catch {
                    so = 1;
                }
            }

            return "ML" + so.ToString("00");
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtNameCategory.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên loại!");
                return;
            }

            string tenLoai = txtNameCategory.Text.Trim();
            string trangThai = cboTrangThai.Text;

            string sql = @"INSERT INTO LoaiSanPham (TenLoai, TrangThai)
                   VALUES (@ten, @tt)";

            SqlCommand cmd = new SqlCommand(sql, sqlConn);
            cmd.Parameters.AddWithValue("@ten", tenLoai);
            cmd.Parameters.AddWithValue("@tt", trangThai);

            sqlConn.Open();
            cmd.ExecuteNonQuery();
            sqlConn.Close();

            LoadLoaiSP();
            ClearForm();

            MessageBox.Show("Thêm loại sản phẩm thành công!");
        }

        void ClearForm()
        {
            txtNameCategory.Clear();
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddCategory_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
