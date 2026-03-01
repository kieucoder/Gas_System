namespace BanGas.HDNhap
{
    public partial class HoaDonNhap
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMaHDN = new TextBox();
            label6 = new Label();
            cboNhanVien = new ComboBox();
            dtpNgayNhap = new DateTimePicker();
            label7 = new Label();
            cboTrangThai = new ComboBox();
            grpThongTinHoaDon = new GroupBox();
            label1 = new Label();
            txtGhiChu = new TextBox();
            labelGhiChu = new Label();
            grpTimSanPham = new GroupBox();
            dgvChonSP = new DataGridView();
            txtChonSP = new TextBox();
            label2 = new Label();
            grpDanhSachNhap = new GroupBox();
            btnThemSPHD = new Button();
            label11 = new Label();
            lblThanhTien = new Label();
            txtGiaNhap = new TextBox();
            label9 = new Label();
            txtSoLuong = new TextBox();
            label8 = new Label();
            label3 = new Label();
            txtTenSP = new TextBox();
            grpTongKet = new GroupBox();
            dgvChiTietHoaDon = new DataGridView();
            btnHuy = new Button();
            btnSave = new Button();
            btnXoaSP = new Button();
            panelHeader.SuspendLayout();
            grpThongTinHoaDon.SuspendLayout();
            grpTimSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChonSP).BeginInit();
            grpDanhSachNhap.SuspendLayout();
            grpTongKet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1486, 60);
            panelHeader.TabIndex = 27;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(240, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "HÓA ĐƠN NHẬP";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(16, 103);
            label4.Name = "label4";
            label4.Size = new Size(120, 25);
            label4.TabIndex = 3;
            label4.Text = "Ngày Nhập:";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(510, 43);
            label5.Name = "label5";
            label5.Size = new Size(120, 25);
            label5.TabIndex = 4;
            label5.Text = "Nhân Viên: ";
            // 
            // txtMaHDN
            // 
            txtMaHDN.Font = new Font("Segoe UI", 10F);
            txtMaHDN.Location = new Point(176, 41);
            txtMaHDN.Name = "txtMaHDN";
            txtMaHDN.ReadOnly = true;
            txtMaHDN.Size = new Size(300, 30);
            txtMaHDN.TabIndex = 8;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(16, 41);
            label6.Name = "label6";
            label6.Size = new Size(150, 25);
            label6.TabIndex = 9;
            label6.Text = "Mã Hóa Đơn:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.Font = new Font("Segoe UI", 10F);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(642, 43);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(300, 31);
            cboNhanVien.TabIndex = 10;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.CustomFormat = "dd/mm/yyyy";
            dtpNgayNhap.Enabled = false;
            dtpNgayNhap.Font = new Font("Segoe UI", 10F);
            dtpNgayNhap.Location = new Point(176, 103);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(300, 30);
            dtpNgayNhap.TabIndex = 11;
            dtpNgayNhap.Value = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(510, 101);
            label7.Name = "label7";
            label7.Size = new Size(120, 25);
            label7.TabIndex = 12;
            label7.Text = "Trạng Thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Hoạt Động ", "Ngưng Hoạt Động " });
            cboTrangThai.Location = new Point(642, 100);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(300, 31);
            cboTrangThai.TabIndex = 13;
            // 
            // grpThongTinHoaDon
            // 
            grpThongTinHoaDon.Controls.Add(label1);
            grpThongTinHoaDon.Controls.Add(txtGhiChu);
            grpThongTinHoaDon.Controls.Add(labelGhiChu);
            grpThongTinHoaDon.Controls.Add(cboTrangThai);
            grpThongTinHoaDon.Controls.Add(label7);
            grpThongTinHoaDon.Controls.Add(dtpNgayNhap);
            grpThongTinHoaDon.Controls.Add(label4);
            grpThongTinHoaDon.Controls.Add(cboNhanVien);
            grpThongTinHoaDon.Controls.Add(label5);
            grpThongTinHoaDon.Controls.Add(label6);
            grpThongTinHoaDon.Controls.Add(txtMaHDN);
            grpThongTinHoaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTinHoaDon.ForeColor = Color.Black;
            grpThongTinHoaDon.Location = new Point(24, 70);
            grpThongTinHoaDon.Name = "grpThongTinHoaDon";
            grpThongTinHoaDon.Size = new Size(1446, 160);
            grpThongTinHoaDon.TabIndex = 14;
            grpThongTinHoaDon.TabStop = false;
            grpThongTinHoaDon.Text = "Thông Tin Hóa Đơn Nhập";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(970, 43);
            label1.Name = "label1";
            label1.Size = new Size(89, 25);
            label1.TabIndex = 14;
            label1.Text = "Ghi Chú: ";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Segoe UI", 10F);
            txtGhiChu.Location = new Point(1065, 41);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(362, 92);
            txtGhiChu.TabIndex = 19;
            // 
            // labelGhiChu
            // 
            labelGhiChu.Font = new Font("Segoe UI", 10F);
            labelGhiChu.ForeColor = Color.Black;
            labelGhiChu.Location = new Point(1150, 100);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(100, 25);
            labelGhiChu.TabIndex = 15;
            labelGhiChu.Text = "Ghi Chú:";
            // 
            // grpTimSanPham
            // 
            grpTimSanPham.Controls.Add(dgvChonSP);
            grpTimSanPham.Controls.Add(txtChonSP);
            grpTimSanPham.Controls.Add(label2);
            grpTimSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpTimSanPham.ForeColor = Color.Black;
            grpTimSanPham.Location = new Point(24, 240);
            grpTimSanPham.Name = "grpTimSanPham";
            grpTimSanPham.Size = new Size(829, 340);
            grpTimSanPham.TabIndex = 15;
            grpTimSanPham.TabStop = false;
            grpTimSanPham.Text = "Chọn Sản Phẩm";
            // 
            // dgvChonSP
            // 
            dgvChonSP.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvChonSP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChonSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChonSP.BackgroundColor = Color.White;
            dgvChonSP.BorderStyle = BorderStyle.None;
            dgvChonSP.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChonSP.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Firebrick;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChonSP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChonSP.ColumnHeadersHeight = 40;
            dgvChonSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChonSP.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChonSP.EnableHeadersVisualStyles = false;
            dgvChonSP.GridColor = Color.LightGray;
            dgvChonSP.Location = new Point(19, 90);
            dgvChonSP.MultiSelect = false;
            dgvChonSP.Name = "dgvChonSP";
            dgvChonSP.ReadOnly = true;
            dgvChonSP.RowHeadersVisible = false;
            dgvChonSP.RowHeadersWidth = 51;
            dgvChonSP.RowTemplate.Height = 40;
            dgvChonSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChonSP.Size = new Size(788, 230);
            dgvChonSP.TabIndex = 15;
            dgvChonSP.CellDoubleClick += dgvChonSP_CellDoubleClick;
            dgvChonSP.CellFormatting += dgvChonSP_CellFormatting;
            // 
            // txtChonSP
            // 
            txtChonSP.Font = new Font("Segoe UI", 10F);
            txtChonSP.Location = new Point(300, 40);
            txtChonSP.Name = "txtChonSP";
            txtChonSP.Size = new Size(300, 30);
            txtChonSP.TabIndex = 14;
            txtChonSP.TextChanged += txtChonSP_TextChanged;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(141, 43);
            label2.Name = "label2";
            label2.Size = new Size(150, 25);
            label2.TabIndex = 14;
            label2.Text = "Tên/ Mã SP:";
            // 
            // grpDanhSachNhap
            // 
            grpDanhSachNhap.Controls.Add(btnThemSPHD);
            grpDanhSachNhap.Controls.Add(label11);
            grpDanhSachNhap.Controls.Add(lblThanhTien);
            grpDanhSachNhap.Controls.Add(txtGiaNhap);
            grpDanhSachNhap.Controls.Add(label9);
            grpDanhSachNhap.Controls.Add(txtSoLuong);
            grpDanhSachNhap.Controls.Add(label8);
            grpDanhSachNhap.Controls.Add(label3);
            grpDanhSachNhap.Controls.Add(txtTenSP);
            grpDanhSachNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDanhSachNhap.ForeColor = Color.Black;
            grpDanhSachNhap.Location = new Point(872, 240);
            grpDanhSachNhap.Name = "grpDanhSachNhap";
            grpDanhSachNhap.Size = new Size(598, 340);
            grpDanhSachNhap.TabIndex = 16;
            grpDanhSachNhap.TabStop = false;
            grpDanhSachNhap.Text = "Nhập Sản Phẩm";
            // 
            // btnThemSPHD
            // 
            btnThemSPHD.BackColor = Color.Firebrick;
            btnThemSPHD.FlatStyle = FlatStyle.Flat;
            btnThemSPHD.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThemSPHD.ForeColor = Color.White;
            btnThemSPHD.Location = new Point(200, 250);
            btnThemSPHD.Name = "btnThemSPHD";
            btnThemSPHD.Size = new Size(200, 45);
            btnThemSPHD.TabIndex = 23;
            btnThemSPHD.Text = "Thêm Vào Hóa Đơn";
            btnThemSPHD.UseVisualStyleBackColor = false;
            btnThemSPHD.Click += btnThemSPHD_Click;
            // 
            // label11
            // 
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(100, 190);
            label11.Name = "label11";
            label11.Size = new Size(120, 25);
            label11.TabIndex = 22;
            label11.Text = "Thành Tiền:";
            // 
            // lblThanhTien
            // 
            lblThanhTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblThanhTien.ForeColor = Color.Firebrick;
            lblThanhTien.Location = new Point(250, 190);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(261, 25);
            lblThanhTien.TabIndex = 21;
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Font = new Font("Segoe UI", 10F);
            txtGiaNhap.Location = new Point(250, 140);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(261, 30);
            txtGiaNhap.TabIndex = 20;
            txtGiaNhap.TextChanged += txtGiaNhap_TextChanged;
            txtGiaNhap.KeyPress += txtGiaNhap_KeyPress;
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(100, 140);
            label9.Name = "label9";
            label9.Size = new Size(120, 25);
            label9.TabIndex = 19;
            label9.Text = "Giá Nhập: ";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Location = new Point(250, 90);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(261, 30);
            txtSoLuong.TabIndex = 18;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(100, 90);
            label8.Name = "label8";
            label8.Size = new Size(120, 25);
            label8.TabIndex = 17;
            label8.Text = "Số Lượng: ";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(100, 40);
            label3.Name = "label3";
            label3.Size = new Size(120, 25);
            label3.TabIndex = 16;
            label3.Text = "Tên Sản Phẩm:";
            // 
            // txtTenSP
            // 
            txtTenSP.Font = new Font("Segoe UI", 10F);
            txtTenSP.Location = new Point(250, 40);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(261, 30);
            txtTenSP.TabIndex = 14;
            // 
            // grpTongKet
            // 
            grpTongKet.Controls.Add(dgvChiTietHoaDon);
            grpTongKet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpTongKet.ForeColor = Color.Black;
            grpTongKet.Location = new Point(24, 590);
            grpTongKet.Name = "grpTongKet";
            grpTongKet.Size = new Size(1446, 280);
            grpTongKet.TabIndex = 17;
            grpTongKet.TabStop = false;
            grpTongKet.Text = "Chi Tiết Hóa Đơn ";
            // 
            // dgvChiTietHoaDon
            // 
            dgvChiTietHoaDon.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dgvChiTietHoaDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHoaDon.BackgroundColor = Color.White;
            dgvChiTietHoaDon.BorderStyle = BorderStyle.None;
            dgvChiTietHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTietHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.Firebrick;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvChiTietHoaDon.ColumnHeadersHeight = 40;
            dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvChiTietHoaDon.DefaultCellStyle = dataGridViewCellStyle6;
            dgvChiTietHoaDon.EnableHeadersVisualStyles = false;
            dgvChiTietHoaDon.GridColor = Color.LightGray;
            dgvChiTietHoaDon.Location = new Point(19, 30);
            dgvChiTietHoaDon.MultiSelect = false;
            dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            dgvChiTietHoaDon.ReadOnly = true;
            dgvChiTietHoaDon.RowHeadersVisible = false;
            dgvChiTietHoaDon.RowHeadersWidth = 51;
            dgvChiTietHoaDon.RowTemplate.Height = 40;
            dgvChiTietHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietHoaDon.Size = new Size(1408, 230);
            dgvChiTietHoaDon.TabIndex = 16;
            dgvChiTietHoaDon.CellDoubleClick += dgvChiTietHoaDon_CellDoubleClick;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Gray;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(350, 890);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(150, 45);
            btnHuy.TabIndex = 24;
            btnHuy.Text = "Hủy ";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Firebrick;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(650, 890);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 45);
            btnSave.TabIndex = 25;
            btnSave.Text = "Lưu Hóa Đơn";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.BackColor = Color.DarkGray;
            btnXoaSP.FlatStyle = FlatStyle.Flat;
            btnXoaSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoaSP.ForeColor = Color.White;
            btnXoaSP.Location = new Point(950, 890);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(150, 45);
            btnXoaSP.TabIndex = 26;
            btnXoaSP.Text = "Xóa SP";
            btnXoaSP.UseVisualStyleBackColor = false;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // HoaDonNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1486, 965);
            Controls.Add(panelHeader);
            Controls.Add(btnXoaSP);
            Controls.Add(btnSave);
            Controls.Add(btnHuy);
            Controls.Add(grpTongKet);
            Controls.Add(grpDanhSachNhap);
            Controls.Add(grpTimSanPham);
            Controls.Add(grpThongTinHoaDon);
            Name = "HoaDonNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa Đơn Nhập";
            Load += AddHoaDon_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            grpThongTinHoaDon.ResumeLayout(false);
            grpThongTinHoaDon.PerformLayout();
            grpTimSanPham.ResumeLayout(false);
            grpTimSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChonSP).EndInit();
            grpDanhSachNhap.ResumeLayout(false);
            grpDanhSachNhap.PerformLayout();
            grpTongKet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        public Label label4;
        public Label label5;
        public TextBox txtMaHDN;
        public Label label6;
        public ComboBox cboNhanVien;
        public DateTimePicker dtpNgayNhap;
        public Label label7;
        public ComboBox cboTrangThai;
        public GroupBox grpThongTinHoaDon;
        public GroupBox grpTimSanPham;
        public DataGridView dgvChonSP;
        public TextBox txtChonSP;
        public Label label2;
        public GroupBox grpDanhSachNhap;
        public Label label3;
        public TextBox txtTenSP;
        public Label label9;
        public TextBox txtSoLuong;
        public Label label8;
        public Button btnThemSPHD;
        public Label label11;
        public Label lblThanhTien;
        public TextBox txtGiaNhap;
        public GroupBox grpTongKet;
        public DataGridView dgvChiTietHoaDon;
        public Button btnHuy;
        public Button btnSave;
        public Button btnXoaSP;
        public Label label1;
        private TextBox txtGhiChu;
        private Label labelGhiChu;
    }
}