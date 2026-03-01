using BanGas.HDNhap;
using BanGas.HDXuat;
using BanGas.Product;
using BanGas.SP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BanGas.KhachHang;
using BanGas.NhanVien;

namespace BanGas.Admin
{
    public partial class MenuAdmin : Form
    {
        public MenuAdmin()
        {
            InitializeComponent();
        }

        private void MenuAdmin_Load(object sender, EventArgs e)
        {
            // Load dashboard or home default
        }

        private void LoadPage(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Trang Chủ";
            panelMain.Controls.Clear();
        }

        private void btnLoaiSP_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Danh Mục Loại Sản Phẩm";
            DanhSachLSP frm = new DanhSachLSP();
            LoadPage(frm);
        }

        private void btnSP_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Danh Mục Sản Phẩm";
            ListProduct frm = new ListProduct();
            LoadPage(frm);
        }

        private void btnHDNhap_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Hóa Đơn Nhập";
            ListHDNhap frm = new ListHDNhap();
            LoadPage(frm);
        }

        private void btnHDXuat_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Hóa Đơn Xuất";
            ListHDXuat frm = new ListHDXuat();
            LoadPage(frm);
        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Thống Kê Doanh Thu";
            ThongKe frm = new ThongKe();
            LoadPage(frm);
        }

        private void btnCost_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Thống Kê Chi Phí";
            ThongKeChiPhi frm = new ThongKeChiPhi();
            LoadPage(frm);
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Danh Mục Khách Hàng";
            ListCustomer frm = new ListCustomer();
            LoadPage(frm);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Hệ Thống Quản Lý Gas - Quản Lý Nhân Viên";
            ListNhanVien frm = new ListNhanVien();
            LoadPage(frm);
        }
    }
}
