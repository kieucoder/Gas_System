namespace BanGas.ChiTieu
{
    partial class AddChiTieu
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
            lblNgayChi = new Label();
            dtpNgayChi = new DateTimePicker();
            lblLoaiChi = new Label();
            txtLoaiChi = new TextBox();
            lblKH = new Label();
            txtTenKH = new TextBox();
            lblSP = new Label();
            txtTenSP = new TextBox();
            btnSelectSP = new Button();
            btnAddNewSP = new Button();
            btnSelectKH = new Button();
            btnAddNewKH = new Button();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            lblThanhTien = new Label();
            txtThanhTien = new TextBox();
            lblLai = new Label();
            txtLai = new TextBox();
            lblChi = new Label();
            txtChi = new TextBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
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
            labelTitle.Size = new Size(219, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "THÊM CHI TIÊU";
            // 
            // lblNgayChi
            // 
            lblNgayChi.AutoSize = true;
            lblNgayChi.Font = new Font("Segoe UI", 10F);
            lblNgayChi.Location = new Point(30, 80);
            lblNgayChi.Name = "lblNgayChi";
            lblNgayChi.Size = new Size(81, 23);
            lblNgayChi.TabIndex = 1;
            lblNgayChi.Text = "Ngày chi:";
            // 
            // dtpNgayChi
            // 
            dtpNgayChi.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayChi.Font = new Font("Segoe UI", 10F);
            dtpNgayChi.Format = DateTimePickerFormat.Custom;
            dtpNgayChi.Location = new Point(180, 77);
            dtpNgayChi.Name = "dtpNgayChi";
            dtpNgayChi.Size = new Size(200, 30);
            dtpNgayChi.TabIndex = 2;
            // 
            // lblLoaiChi
            // 
            lblLoaiChi.AutoSize = true;
            lblLoaiChi.Font = new Font("Segoe UI", 10F);
            lblLoaiChi.Location = new Point(410, 80);
            lblLoaiChi.Name = "lblLoaiChi";
            lblLoaiChi.Size = new Size(72, 23);
            lblLoaiChi.TabIndex = 3;
            lblLoaiChi.Text = "Loại chi:";
            // 
            // txtLoaiChi
            // 
            txtLoaiChi.Font = new Font("Segoe UI", 10F);
            txtLoaiChi.Location = new Point(530, 77);
            txtLoaiChi.Name = "txtLoaiChi";
            txtLoaiChi.PlaceholderText = "Điện, Nước, Lương...";
            txtLoaiChi.Size = new Size(210, 30);
            txtLoaiChi.TabIndex = 4;
            // 
            // lblKH
            // 
            lblKH.AutoSize = true;
            lblKH.Font = new Font("Segoe UI", 10F);
            lblKH.Location = new Point(30, 130);
            lblKH.Name = "lblKH";
            lblKH.Size = new Size(105, 23);
            lblKH.TabIndex = 5;
            lblKH.Text = "Khách hàng:";
            // 
            // txtTenKH
            // 
            txtTenKH.Font = new Font("Segoe UI", 10F);
            txtTenKH.Location = new Point(180, 127);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.PlaceholderText = "Nhập hoặc chọn KH";
            txtTenKH.Size = new Size(360, 30);
            txtTenKH.TabIndex = 6;
            // 
            // btnSelectKH
            // 
            btnSelectKH.BackColor = Color.LightGray;
            btnSelectKH.FlatStyle = FlatStyle.Flat;
            btnSelectKH.Location = new Point(550, 127);
            btnSelectKH.Name = "btnSelectKH";
            btnSelectKH.Size = new Size(90, 30);
            btnSelectKH.TabIndex = 7;
            btnSelectKH.Text = "Chọn KH";
            btnSelectKH.UseVisualStyleBackColor = false;
            btnSelectKH.Click += btnSelectKH_Click;
            // 
            // btnAddNewKH
            // 
            btnAddNewKH.BackColor = Color.FromArgb(0, 123, 255);
            btnAddNewKH.FlatStyle = FlatStyle.Flat;
            btnAddNewKH.ForeColor = Color.White;
            btnAddNewKH.Location = new Point(650, 127);
            btnAddNewKH.Name = "btnAddNewKH";
            btnAddNewKH.Size = new Size(90, 30);
            btnAddNewKH.TabIndex = 25;
            btnAddNewKH.Text = "Thêm";
            btnAddNewKH.UseVisualStyleBackColor = false;
            btnAddNewKH.Click += btnAddNewKH_Click;
            // 
            // lblSP
            // 
            lblSP.AutoSize = true;
            lblSP.Font = new Font("Segoe UI", 10F);
            lblSP.Location = new Point(30, 180);
            lblSP.Name = "lblSP";
            lblSP.Size = new Size(91, 23);
            lblSP.TabIndex = 8;
            lblSP.Text = "Sản phẩm:";
            // 
            // txtTenSP
            // 
            txtTenSP.Font = new Font("Segoe UI", 10F);
            txtTenSP.Location = new Point(180, 177);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.PlaceholderText = "Nhập hoặc tìm SP";
            txtTenSP.Size = new Size(360, 30);
            txtTenSP.TabIndex = 9;
            // 
            // btnSelectSP
            // 
            btnSelectSP.BackColor = Color.LightGray;
            btnSelectSP.FlatStyle = FlatStyle.Flat;
            btnSelectSP.Location = new Point(550, 177);
            btnSelectSP.Name = "btnSelectSP";
            btnSelectSP.Size = new Size(90, 30);
            btnSelectSP.TabIndex = 10;
            btnSelectSP.Text = "Tìm SP";
            btnSelectSP.UseVisualStyleBackColor = false;
            btnSelectSP.Click += btnSelectSP_Click;
            // 
            // btnAddNewSP
            // 
            btnAddNewSP.BackColor = Color.FromArgb(0, 123, 255);
            btnAddNewSP.FlatStyle = FlatStyle.Flat;
            btnAddNewSP.ForeColor = Color.White;
            btnAddNewSP.Location = new Point(650, 177);
            btnAddNewSP.Name = "btnAddNewSP";
            btnAddNewSP.Size = new Size(90, 30);
            btnAddNewSP.TabIndex = 26;
            btnAddNewSP.Text = "Thêm";
            btnAddNewSP.UseVisualStyleBackColor = false;
            btnAddNewSP.Click += btnAddNewSP_Click;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(30, 230);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(82, 23);
            lblSoLuong.TabIndex = 11;
            lblSoLuong.Text = "Số lượng:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Location = new Point(180, 227);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(150, 30);
            txtSoLuong.TabIndex = 12;
            txtSoLuong.TextAlign = HorizontalAlignment.Right;
            txtSoLuong.TextChanged += Calculation_TextChanged;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F);
            lblDonGia.Location = new Point(410, 230);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(74, 23);
            lblDonGia.TabIndex = 13;
            lblDonGia.Text = "Đơn giá:";
            // 
            // txtDonGia
            // 
            txtDonGia.Font = new Font("Segoe UI", 10F);
            txtDonGia.Location = new Point(530, 227);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(210, 30);
            txtDonGia.TabIndex = 14;
            txtDonGia.TextAlign = HorizontalAlignment.Right;
            txtDonGia.TextChanged += Calculation_TextChanged;
            // 
            // lblThanhTien
            // 
            lblThanhTien.AutoSize = true;
            lblThanhTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblThanhTien.Location = new Point(30, 280);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(100, 23);
            lblThanhTien.TabIndex = 15;
            lblThanhTien.Text = "Thành tiền:";
            // 
            // txtThanhTien
            // 
            txtThanhTien.BackColor = Color.FromArgb(255, 255, 192);
            txtThanhTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtThanhTien.Location = new Point(180, 277);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.ReadOnly = true;
            txtThanhTien.Size = new Size(200, 30);
            txtThanhTien.TabIndex = 16;
            txtThanhTien.TextAlign = HorizontalAlignment.Right;
            // 
            // lblLai
            // 
            lblLai.AutoSize = true;
            lblLai.Font = new Font("Segoe UI", 10F);
            lblLai.Location = new Point(410, 280);
            lblLai.Name = "lblLai";
            lblLai.Size = new Size(35, 23);
            lblLai.TabIndex = 17;
            lblLai.Text = "Lãi:";
            // 
            // txtLai
            // 
            txtLai.Font = new Font("Segoe UI", 10F);
            txtLai.Location = new Point(530, 277);
            txtLai.Name = "txtLai";
            txtLai.Size = new Size(210, 30);
            txtLai.TabIndex = 18;
            txtLai.TextAlign = HorizontalAlignment.Right;
            txtLai.TextChanged += Calculation_TextChanged;
            // 
            // lblChi
            // 
            lblChi.AutoSize = true;
            lblChi.Font = new Font("Segoe UI", 10F);
            lblChi.Location = new Point(30, 330);
            lblChi.Name = "lblChi";
            lblChi.Size = new Size(39, 23);
            lblChi.TabIndex = 19;
            lblChi.Text = "Chi:";
            // 
            // txtChi
            // 
            txtChi.Font = new Font("Segoe UI", 10F);
            txtChi.Location = new Point(180, 327);
            txtChi.Name = "txtChi";
            txtChi.Size = new Size(200, 30);
            txtChi.TabIndex = 20;
            txtChi.TextAlign = HorizontalAlignment.Right;
            txtChi.TextChanged += Calculation_TextChanged;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 10F);
            lblGhiChu.Location = new Point(30, 380);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(73, 23);
            lblGhiChu.TabIndex = 21;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Segoe UI", 10F);
            txtGhiChu.Location = new Point(180, 377);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(560, 60);
            txtGhiChu.TabIndex = 22;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Firebrick;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(240, 480);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 45);
            btnSave.TabIndex = 23;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(400, 480);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 45);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddChiTieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 580);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtGhiChu);
            Controls.Add(lblGhiChu);
            Controls.Add(txtChi);
            Controls.Add(lblChi);
            Controls.Add(txtLai);
            Controls.Add(lblLai);
            Controls.Add(txtThanhTien);
            Controls.Add(lblThanhTien);
            Controls.Add(txtDonGia);
            Controls.Add(lblDonGia);
            Controls.Add(txtSoLuong);
            lblSoLuong.Name = "lblSoLuong";
            Controls.Add(lblSoLuong);
            Controls.Add(btnSelectSP);
            Controls.Add(txtTenSP);
            Controls.Add(lblSP);
            Controls.Add(btnAddNewKH);
            Controls.Add(btnAddNewSP);
            Controls.Add(btnSelectKH);
            Controls.Add(txtTenKH);
            Controls.Add(lblKH);
            Controls.Add(txtLoaiChi);
            Controls.Add(lblLoaiChi);
            Controls.Add(dtpNgayChi);
            Controls.Add(lblNgayChi);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddChiTieu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm Chi Tiêu";
            Load += AddChiTieu_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Label lblNgayChi;
        private DateTimePicker dtpNgayChi;
        private Label lblLoaiChi;
        private TextBox txtLoaiChi;
        private Label lblKH;
        private TextBox txtTenKH;
        private Button btnSelectKH;
        private Button btnAddNewKH;
        private Label lblSP;
        private TextBox txtTenSP;
        private Button btnSelectSP;
        private Button btnAddNewSP;
        private Label lblSoLuong;
        private TextBox txtSoLuong;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblThanhTien;
        private TextBox txtThanhTien;
        private Label lblLai;
        private TextBox txtLai;
        private Label lblChi;
        private TextBox txtChi;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnSave;
        private Button btnCancel;
    }
}
