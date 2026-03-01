namespace BanGas.NhanVien
{
    partial class EditNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            labelTitle = new Label();
            labelIdNV = new Label();
            labelTenNV = new Label();
            labelGioiTinh = new Label();
            labelNgaySinh = new Label();
            labelTenDangNhap = new Label();
            labelMatKhau = new Label();
            labelQuyen = new Label();
            labelTrangThai = new Label();
            txtIdNV = new TextBox();
            txtTenNV = new TextBox();
            cboGioiTinh = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            cboQuyen = new ComboBox();
            cboTrangThai = new ComboBox();
            btnSave = new Button();
            btnExit = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(800, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(310, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "CẬP NHẬT NHÂN VIÊN";
            // 
            // labelIdNV
            // 
            labelIdNV.AutoSize = true;
            labelIdNV.Location = new Point(30, 90);
            labelIdNV.Name = "labelIdNV";
            labelIdNV.Size = new Size(57, 20);
            labelIdNV.TabIndex = 1;
            labelIdNV.Text = "Mã NV:";
            // 
            // txtIdNV
            // 
            txtIdNV.Location = new Point(140, 87);
            txtIdNV.Name = "txtIdNV";
            txtIdNV.Size = new Size(230, 27);
            txtIdNV.TabIndex = 1;
            // 
            // labelTenNV
            // 
            labelTenNV.AutoSize = true;
            labelTenNV.Location = new Point(30, 140);
            labelTenNV.Name = "labelTenNV";
            labelTenNV.Size = new Size(76, 20);
            labelTenNV.TabIndex = 3;
            labelTenNV.Text = "Họ và Tên:";
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(140, 137);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(230, 27);
            txtTenNV.TabIndex = 2;
            // 
            // labelGioiTinh
            // 
            labelGioiTinh.AutoSize = true;
            labelGioiTinh.Location = new Point(30, 190);
            labelGioiTinh.Name = "labelGioiTinh";
            labelGioiTinh.Size = new Size(68, 20);
            labelGioiTinh.TabIndex = 5;
            labelGioiTinh.Text = "Giới tính:";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGioiTinh.Location = new Point(140, 187);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(230, 28);
            cboGioiTinh.TabIndex = 3;
            // 
            // labelNgaySinh
            // 
            labelNgaySinh.AutoSize = true;
            labelNgaySinh.Location = new Point(30, 240);
            labelNgaySinh.Name = "labelNgaySinh";
            labelNgaySinh.Size = new Size(77, 20);
            labelNgaySinh.TabIndex = 7;
            labelNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(140, 237);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(230, 27);
            dtpNgaySinh.TabIndex = 4;
            // 
            // labelTenDangNhap
            // 
            labelTenDangNhap.AutoSize = true;
            labelTenDangNhap.Location = new Point(410, 90);
            labelTenDangNhap.Name = "labelTenDangNhap";
            labelTenDangNhap.Size = new Size(110, 20);
            labelTenDangNhap.TabIndex = 9;
            labelTenDangNhap.Text = "Tên đăng nhập:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(530, 87);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(230, 27);
            txtTenDangNhap.TabIndex = 5;
            // 
            // labelMatKhau
            // 
            labelMatKhau.AutoSize = true;
            labelMatKhau.Location = new Point(410, 140);
            labelMatKhau.Name = "labelMatKhau";
            labelMatKhau.Size = new Size(73, 20);
            labelMatKhau.TabIndex = 11;
            labelMatKhau.Text = "Mật khẩu:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(530, 137);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(230, 27);
            txtMatKhau.TabIndex = 6;
            txtMatKhau.UseSystemPasswordChar = false;
            // 
            // labelQuyen
            // 
            labelQuyen.AutoSize = true;
            labelQuyen.Location = new Point(410, 190);
            labelQuyen.Name = "labelQuyen";
            labelQuyen.Size = new Size(54, 20);
            labelQuyen.TabIndex = 13;
            labelQuyen.Text = "Quyền:";
            // 
            // cboQuyen
            // 
            cboQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuyen.FormattingEnabled = true;
            cboQuyen.Items.AddRange(new object[] { "Admin", "NhanVien" });
            cboQuyen.Location = new Point(530, 187);
            cboQuyen.Name = "cboQuyen";
            cboQuyen.Size = new Size(230, 28);
            cboQuyen.TabIndex = 7;
            // 
            // labelTrangThai
            // 
            labelTrangThai.AutoSize = true;
            labelTrangThai.Location = new Point(410, 240);
            labelTrangThai.Name = "labelTrangThai";
            labelTrangThai.Size = new Size(78, 20);
            labelTrangThai.TabIndex = 15;
            labelTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Hoạt Động", "Không Hoạt Động" });
            cboTrangThai.Location = new Point(530, 237);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(230, 28);
            cboTrangThai.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Firebrick;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(250, 310);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 45);
            btnSave.TabIndex = 9;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(420, 310);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 45);
            btnExit.TabIndex = 10;
            btnExit.Text = "Hủy";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // EditNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 400);
            Controls.Add(btnExit);
            Controls.Add(btnSave);
            Controls.Add(cboTrangThai);
            Controls.Add(cboQuyen);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(dtpNgaySinh);
            Controls.Add(cboGioiTinh);
            Controls.Add(txtTenNV);
            Controls.Add(txtIdNV);
            Controls.Add(labelTrangThai);
            Controls.Add(labelQuyen);
            Controls.Add(labelMatKhau);
            Controls.Add(labelTenDangNhap);
            Controls.Add(labelNgaySinh);
            Controls.Add(labelGioiTinh);
            Controls.Add(labelTenNV);
            Controls.Add(labelIdNV);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cập Nhật Nhân Viên";
            Load += EditNhanVien_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Label labelIdNV;
        private TextBox txtIdNV;
        private Label labelTenNV;
        private TextBox txtTenNV;
        private Label labelGioiTinh;
        private ComboBox cboGioiTinh;
        private Label labelNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label labelTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label labelMatKhau;
        private TextBox txtMatKhau;
        private Label labelQuyen;
        private ComboBox cboQuyen;
        private Label labelTrangThai;
        private ComboBox cboTrangThai;
        private Button btnSave;
        private Button btnExit;
    }
}
