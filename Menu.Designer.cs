namespace BanGas
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            btnKhachHang = new Button();
            btnNhanVien = new Button();
            btnChiTieu = new Button();
            btnThongKeChiTieu = new Button();
            btnCost = new Button();
            btnRevenue = new Button();
            btnHDXuat = new Button();
            btnHDNhap = new Button();
            btnSP = new Button();
            btnLoaiSP = new Button();
            btnHome = new Button();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelMain = new Panel();

            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Firebrick;
            panelSidebar.Controls.Add(btnNhanVien);
            panelSidebar.Controls.Add(btnKhachHang);
            panelSidebar.Controls.Add(btnThongKeChiTieu);
            panelSidebar.Controls.Add(btnChiTieu);
            panelSidebar.Controls.Add(btnCost);
            panelSidebar.Controls.Add(btnRevenue);
            panelSidebar.Controls.Add(btnHDXuat);
            panelSidebar.Controls.Add(btnHDNhap);
            panelSidebar.Controls.Add(btnSP);
            panelSidebar.Controls.Add(btnLoaiSP);
            panelSidebar.Controls.Add(btnHome);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(250, 1033);
            panelSidebar.TabIndex = 0;
            // 
            // btnKhachHang
            // 
            btnKhachHang.Dock = DockStyle.Top;
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(0, 480);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(20, 0, 0, 0);
            btnKhachHang.Size = new Size(250, 60);
            btnKhachHang.TabIndex = 8;
            btnKhachHang.Text = "👤 Khách Hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnCost
            // 
            btnCost.Dock = DockStyle.Top;
            btnCost.FlatAppearance.BorderSize = 0;
            btnCost.FlatStyle = FlatStyle.Flat;
            btnCost.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnCost.ForeColor = Color.White;
            btnCost.Location = new Point(0, 360);
            btnCost.Name = "btnCost";
            btnCost.Padding = new Padding(20, 0, 0, 0);
            btnCost.Size = new Size(250, 60);
            btnCost.TabIndex = 6;
            btnCost.Text = "📉 Chi Phí";
            btnCost.TextAlign = ContentAlignment.MiddleLeft;
            btnCost.UseVisualStyleBackColor = true;
            btnCost.Click += btnCost_Click;
            // 
            // btnRevenue
            // 
            btnRevenue.Dock = DockStyle.Top;
            btnRevenue.FlatAppearance.BorderSize = 0;
            btnRevenue.FlatStyle = FlatStyle.Flat;
            btnRevenue.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnRevenue.ForeColor = Color.White;
            btnRevenue.Location = new Point(0, 300);
            btnRevenue.Name = "btnRevenue";
            btnRevenue.Padding = new Padding(20, 0, 0, 0);
            btnRevenue.Size = new Size(250, 60);
            btnRevenue.TabIndex = 5;
            btnRevenue.Text = "📊 Doanh Thu";
            btnRevenue.TextAlign = ContentAlignment.MiddleLeft;
            btnRevenue.UseVisualStyleBackColor = true;
            btnRevenue.Click += btnRevenue_Click;
            // 
            // btnHDXuat
            // 
            btnHDXuat.Dock = DockStyle.Top;
            btnHDXuat.FlatAppearance.BorderSize = 0;
            btnHDXuat.FlatStyle = FlatStyle.Flat;
            btnHDXuat.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnHDXuat.ForeColor = Color.White;
            btnHDXuat.Location = new Point(0, 240);
            btnHDXuat.Name = "btnHDXuat";
            btnHDXuat.Padding = new Padding(20, 0, 0, 0);
            btnHDXuat.Size = new Size(250, 60);
            btnHDXuat.TabIndex = 4;
            btnHDXuat.Text = "📤 Hóa Đơn Xuất";
            btnHDXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnHDXuat.UseVisualStyleBackColor = true;
            btnHDXuat.Click += btnHDXuat_Click;
            // 
            // btnHDNhap
            // 
            btnHDNhap.Dock = DockStyle.Top;
            btnHDNhap.FlatAppearance.BorderSize = 0;
            btnHDNhap.FlatStyle = FlatStyle.Flat;
            btnHDNhap.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnHDNhap.ForeColor = Color.White;
            btnHDNhap.Location = new Point(0, 180);
            btnHDNhap.Name = "btnHDNhap";
            btnHDNhap.Padding = new Padding(20, 0, 0, 0);
            btnHDNhap.Size = new Size(250, 60);
            btnHDNhap.TabIndex = 3;
            btnHDNhap.Text = "📥 Hóa Đơn Nhập";
            btnHDNhap.TextAlign = ContentAlignment.MiddleLeft;
            btnHDNhap.UseVisualStyleBackColor = true;
            btnHDNhap.Click += btnHDNhap_Click;
            // 
            // btnSP
            // 
            btnSP.Dock = DockStyle.Top;
            btnSP.FlatAppearance.BorderSize = 0;
            btnSP.FlatStyle = FlatStyle.Flat;
            btnSP.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSP.ForeColor = Color.White;
            btnSP.Location = new Point(0, 120);
            btnSP.Name = "btnSP";
            btnSP.Padding = new Padding(20, 0, 0, 0);
            btnSP.Size = new Size(250, 60);
            btnSP.TabIndex = 2;
            btnSP.Text = "📦 Sản Phẩm";
            btnSP.TextAlign = ContentAlignment.MiddleLeft;
            btnSP.UseVisualStyleBackColor = true;
            btnSP.Click += btnSP_Click;
            // 
            // btnLoaiSP
            // 
            btnLoaiSP.Dock = DockStyle.Top;
            btnLoaiSP.FlatAppearance.BorderSize = 0;
            btnLoaiSP.FlatStyle = FlatStyle.Flat;
            btnLoaiSP.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnLoaiSP.ForeColor = Color.White;
            btnLoaiSP.Location = new Point(0, 60);
            btnLoaiSP.Name = "btnLoaiSP";
            btnLoaiSP.Padding = new Padding(20, 0, 0, 0);
            btnLoaiSP.Size = new Size(250, 60);
            btnLoaiSP.TabIndex = 1;
            btnLoaiSP.Text = "📁 Loại Sản Phẩm";
            btnLoaiSP.TextAlign = ContentAlignment.MiddleLeft;
            btnLoaiSP.UseVisualStyleBackColor = true;
            btnLoaiSP.Click += btnLoaiSP_Click;
            // 
            // btnHome
            // 
            btnHome.Dock = DockStyle.Top;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(0, 0);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(20, 0, 0, 0);
            btnHome.Size = new Size(250, 60);
            btnHome.TabIndex = 0;
            btnHome.Text = "🏠 Trang Chủ";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(250, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1652, 60);
            panelHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(641, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(304, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Hệ Thống Quản Lý Gas";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(250, 60);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1652, 973);
            panelMain.TabIndex = 2;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Dock = DockStyle.Top;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(0, 540);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(20, 0, 0, 0);
            btnNhanVien.Size = new Size(250, 60);
            btnNhanVien.TabIndex = 9;
            btnNhanVien.Text = "👷 Nhân Viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnChiTieu
            // 
            btnChiTieu.Dock = DockStyle.Top;
            btnChiTieu.FlatAppearance.BorderSize = 0;
            btnChiTieu.FlatStyle = FlatStyle.Flat;
            btnChiTieu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnChiTieu.ForeColor = Color.White;
            btnChiTieu.Location = new Point(0, 420);
            btnChiTieu.Name = "btnChiTieu";
            btnChiTieu.Padding = new Padding(20, 0, 0, 0);
            btnChiTieu.Size = new Size(250, 60);
            btnChiTieu.TabIndex = 7;
            btnChiTieu.Text = "💰 Chi Tiêu";
            btnChiTieu.TextAlign = ContentAlignment.MiddleLeft;
            btnChiTieu.UseVisualStyleBackColor = true;
            btnChiTieu.Click += btnChiTieu_Click;
            // 
            // btnThongKeChiTieu
            // 
            btnThongKeChiTieu.Dock = DockStyle.Top;
            btnThongKeChiTieu.FlatAppearance.BorderSize = 0;
            btnThongKeChiTieu.FlatStyle = FlatStyle.Flat;
            btnThongKeChiTieu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnThongKeChiTieu.ForeColor = Color.White;
            btnThongKeChiTieu.Location = new Point(0, 480);
            btnThongKeChiTieu.Name = "btnThongKeChiTieu";
            btnThongKeChiTieu.Padding = new Padding(20, 0, 0, 0);
            btnThongKeChiTieu.Size = new Size(250, 60);
            btnThongKeChiTieu.TabIndex = 10;
            btnThongKeChiTieu.Text = "📈 TK Chi Tiêu";
            btnThongKeChiTieu.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKeChiTieu.UseVisualStyleBackColor = true;
            btnThongKeChiTieu.Click += btnThongKeChiTieu_Click;

            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1902, 1033);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "Menu";
            Text = "Phần Mềm Quản Lý Bán Gas";
            WindowState = FormWindowState.Maximized;
            Load += Menu_Load;
            panelSidebar.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelMain;
        private Button btnHome;
        private Button btnLoaiSP;
        private Button btnSP;
        private Button btnHDNhap;
        private Button btnHDXuat;
        private Button btnRevenue;
        private Button btnCost;
        private Button btnKhachHang;
        private Button btnNhanVien;
        private Button btnChiTieu;
        private Button btnThongKeChiTieu;
    }
}