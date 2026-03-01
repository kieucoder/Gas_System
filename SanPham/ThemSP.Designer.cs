namespace BanGas.SanPham
{
    partial class ThemSP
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
            panelHeader = new Panel();
            labelTitle = new Label();
            btnChonAnh = new Button();
            dgvSanPham = new DataGridView();
            label10 = new Label();
            txtGiaBanLe = new TextBox();
            txtGiaSi = new TextBox();
            label9 = new Label();
            btnAdd = new Button();
            btnExit = new Button();
            cboTrangThai = new ComboBox();
            txtSoLuong = new TextBox();
            txtGiaNhap = new TextBox();
            txtDonViTinh = new TextBox();
            picProduct = new PictureBox();
            txtTenSanPham = new TextBox();
            cboChonLoaiSP = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            grpBasicInfo = new GroupBox();
            grpDetails = new GroupBox();
            txtHinhAnh = new TextBox();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            grpBasicInfo.SuspendLayout();
            grpDetails.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1150, 60);
            panelHeader.TabIndex = 48;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(230, 38);
            labelTitle.TabIndex = 29;
            labelTitle.Text = "Thêm Sản Phẩm";
            // 
            // btnChonAnh
            // 
            btnChonAnh.BackColor = Color.Firebrick;
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.Location = new Point(400, 117);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(110, 30);
            btnChonAnh.TabIndex = 47;
            btnChonAnh.Text = "Chọn Ảnh";
            btnChonAnh.UseVisualStyleBackColor = false;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvSanPham.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.BackgroundColor = Color.White;
            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSanPham.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Firebrick;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSanPham.ColumnHeadersHeight = 60;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSanPham.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.GridColor = Color.LightGray;
            dgvSanPham.Location = new Point(20, 480);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.RowTemplate.Height = 150;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.Size = new Size(1110, 340);
            dgvSanPham.TabIndex = 46;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(20, 160);
            label10.Name = "label10";
            label10.Size = new Size(95, 23);
            label10.TabIndex = 45;
            label10.Text = "Giá Bán Lẻ:";
            // 
            // txtGiaBanLe
            // 
            txtGiaBanLe.Font = new Font("Segoe UI", 10F);
            txtGiaBanLe.Location = new Point(160, 157);
            txtGiaBanLe.Name = "txtGiaBanLe";
            txtGiaBanLe.Size = new Size(350, 30);
            txtGiaBanLe.TabIndex = 44;
            txtGiaBanLe.TextChanged += txtGiaBanLe_TextChanged;
            txtGiaBanLe.KeyPress += txtGiaBanLe_KeyPress;
            // 
            // txtGiaSi
            // 
            txtGiaSi.Font = new Font("Segoe UI", 10F);
            txtGiaSi.Location = new Point(160, 117);
            txtGiaSi.Name = "txtGiaSi";
            txtGiaSi.Size = new Size(350, 30);
            txtGiaSi.TabIndex = 43;
            txtGiaSi.TextChanged += txtGiaSi_TextChanged;
            txtGiaSi.KeyPress += txtGiaSi_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(20, 120);
            label9.Name = "label9";
            label9.Size = new Size(57, 23);
            label9.TabIndex = 42;
            label9.Text = "Giá Sỉ:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Firebrick;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(580, 420);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 45);
            btnAdd.TabIndex = 41;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(400, 420);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(160, 45);
            btnExit.TabIndex = 40;
            btnExit.Text = "Hủy bỏ";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Hoạt Động", "Không Hoạt Động" });
            cboTrangThai.Location = new Point(160, 237);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(350, 31);
            cboTrangThai.TabIndex = 39;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Location = new Point(160, 197);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(350, 30);
            txtSoLuong.TabIndex = 38;
            txtSoLuong.KeyPress += txtSoLuong_KeyPress;
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Font = new Font("Segoe UI", 10F);
            txtGiaNhap.Location = new Point(160, 77);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(350, 30);
            txtGiaNhap.TabIndex = 37;
            txtGiaNhap.TextChanged += txtGiaNhap_TextChanged;
            txtGiaNhap.KeyPress += txtGiaNhap_KeyPress;
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Font = new Font("Segoe UI", 10F);
            txtDonViTinh.Location = new Point(160, 37);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(350, 30);
            txtDonViTinh.TabIndex = 36;
            // 
            // picProduct
            // 
            picProduct.BorderStyle = BorderStyle.FixedSingle;
            picProduct.Location = new Point(20, 160);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(490, 140);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 34;
            picProduct.TabStop = false;
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Font = new Font("Segoe UI", 10F);
            txtTenSanPham.Location = new Point(160, 37);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(350, 30);
            txtTenSanPham.TabIndex = 33;
            // 
            // cboChonLoaiSP
            // 
            cboChonLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChonLoaiSP.Font = new Font("Segoe UI", 10F);
            cboChonLoaiSP.FormattingEnabled = true;
            cboChonLoaiSP.Location = new Point(160, 77);
            cboChonLoaiSP.Name = "cboChonLoaiSP";
            cboChonLoaiSP.Size = new Size(350, 31);
            cboChonLoaiSP.TabIndex = 32;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(20, 240);
            label8.Name = "label8";
            label8.Size = new Size(94, 23);
            label8.TabIndex = 31;
            label8.Text = "Trạng Thái:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(20, 200);
            label7.Name = "label7";
            label7.Size = new Size(120, 23);
            label7.TabIndex = 30;
            label7.Text = "Số Lượng Tồn:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(20, 80);
            label5.Name = "label5";
            label5.Size = new Size(86, 23);
            label5.TabIndex = 28;
            label5.Text = "Giá Nhập:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(20, 40);
            label4.Name = "label4";
            label4.Size = new Size(104, 23);
            label4.TabIndex = 27;
            label4.Text = "Đơn Vị Tính:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(20, 120);
            label3.Name = "label3";
            label3.Size = new Size(86, 23);
            label3.TabIndex = 26;
            label3.Text = "Hình Ảnh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(20, 80);
            label2.Name = "label2";
            label2.Size = new Size(127, 23);
            label2.TabIndex = 25;
            label2.Text = "Loại Sản Phẩm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(20, 40);
            label1.Name = "label1";
            label1.Size = new Size(122, 23);
            label1.TabIndex = 24;
            label1.Text = "Tên Sản Phẩm:";
            // 
            // grpBasicInfo
            // 
            grpBasicInfo.Controls.Add(txtHinhAnh);
            grpBasicInfo.Controls.Add(label1);
            grpBasicInfo.Controls.Add(txtTenSanPham);
            grpBasicInfo.Controls.Add(label2);
            grpBasicInfo.Controls.Add(cboChonLoaiSP);
            grpBasicInfo.Controls.Add(label3);
            grpBasicInfo.Controls.Add(btnChonAnh);
            grpBasicInfo.Controls.Add(picProduct);
            grpBasicInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBasicInfo.Location = new Point(20, 80);
            grpBasicInfo.Name = "grpBasicInfo";
            grpBasicInfo.Size = new Size(540, 320);
            grpBasicInfo.TabIndex = 49;
            grpBasicInfo.TabStop = false;
            grpBasicInfo.Text = "Thông tin cơ bản";
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add(label4);
            grpDetails.Controls.Add(txtDonViTinh);
            grpDetails.Controls.Add(label5);
            grpDetails.Controls.Add(txtGiaNhap);
            grpDetails.Controls.Add(label9);
            grpDetails.Controls.Add(txtGiaSi);
            grpDetails.Controls.Add(label10);
            grpDetails.Controls.Add(txtGiaBanLe);
            grpDetails.Controls.Add(label7);
            grpDetails.Controls.Add(txtSoLuong);
            grpDetails.Controls.Add(label8);
            grpDetails.Controls.Add(cboTrangThai);
            grpDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDetails.Location = new Point(580, 80);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(540, 320);
            grpDetails.TabIndex = 50;
            grpDetails.TabStop = false;
            grpDetails.Text = "Thông tin chi tiết & Giá";
            // 
            // txtHinhAnh
            // 
            txtHinhAnh.Font = new Font("Segoe UI", 10F);
            txtHinhAnh.Location = new Point(160, 117);
            txtHinhAnh.Name = "txtHinhAnh";
            txtHinhAnh.ReadOnly = true;
            txtHinhAnh.Size = new Size(220, 30);
            txtHinhAnh.TabIndex = 48;
            // 
            // ThemSP
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(1150, 850);
            Controls.Add(grpDetails);
            Controls.Add(grpBasicInfo);
            Controls.Add(panelHeader);
            Controls.Add(dgvSanPham);
            Controls.Add(btnAdd);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ThemSP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm sản phẩm";
            Load += ThemSP_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            grpBasicInfo.ResumeLayout(false);
            grpBasicInfo.PerformLayout();
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Button btnChonAnh;
        private DataGridView dgvSanPham;
        private Label label10;
        private TextBox txtGiaBanLe;
        private TextBox txtGiaSi;
        private Label label9;
        private Button btnAdd;
        private Button btnExit;
        private ComboBox cboTrangThai;
        private TextBox txtSoLuong;
        private TextBox txtGiaNhap;
        private TextBox txtDonViTinh;
        private PictureBox picProduct;
        private TextBox txtTenSanPham;
        private ComboBox cboChonLoaiSP;
        private Label label8;
        private Label label7;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox grpBasicInfo;
        private GroupBox grpDetails;
        private TextBox txtHinhAnh;
    }
}