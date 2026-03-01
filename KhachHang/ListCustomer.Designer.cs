namespace BanGas.KhachHang
{
    partial class ListCustomer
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelTop = new Panel();
            labelSearch = new Label();
            txtSearch = new TextBox();
            btnAddCustomer = new Button();
            btnEditCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnExit = new Button();
            dgvKhachHang = new DataGridView();
            panelInfo = new Panel();
            lblInfoTitle = new Label();
            lblInfoMaKH = new Label();
            lblInfoTenKH = new Label();
            lblInfoSDT = new Label();
            lblInfoDiaChi = new Label();
            lblInfoTrangThai = new Label();
            lblInfoNo = new Label();
            panelHeader.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            panelInfo.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1200, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(334, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(labelSearch);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnAddCustomer);
            panelTop.Controls.Add(btnEditCustomer);
            panelTop.Controls.Add(btnDeleteCustomer);
            panelTop.Controls.Add(btnExit);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 60);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1200, 100);
            panelTop.TabIndex = 1;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSearch.ForeColor = Color.DimGray;
            labelSearch.Location = new Point(20, 20);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(157, 20);
            labelSearch.TabIndex = 0;
            labelSearch.Text = "TÌM KIẾM THEO TÊN";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.8F);
            txtSearch.Location = new Point(20, 45);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            txtSearch.Size = new Size(350, 31);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.BackColor = Color.FromArgb(16, 185, 129);
            btnAddCustomer.FlatAppearance.BorderSize = 0;
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.Location = new Point(400, 40);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(140, 40);
            btnAddCustomer.TabIndex = 2;
            btnAddCustomer.Text = "➕ Thêm Mới";
            btnAddCustomer.UseVisualStyleBackColor = false;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // btnEditCustomer
            // 
            btnEditCustomer.BackColor = Color.FromArgb(245, 158, 11);
            btnEditCustomer.FlatAppearance.BorderSize = 0;
            btnEditCustomer.FlatStyle = FlatStyle.Flat;
            btnEditCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditCustomer.ForeColor = Color.White;
            btnEditCustomer.Location = new Point(550, 40);
            btnEditCustomer.Name = "btnEditCustomer";
            btnEditCustomer.Size = new Size(140, 40);
            btnEditCustomer.TabIndex = 3;
            btnEditCustomer.Text = "✏️ Chỉnh Sửa";
            btnEditCustomer.UseVisualStyleBackColor = false;
            btnEditCustomer.Click += btnEditCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.BackColor = Color.FromArgb(239, 68, 68);
            btnDeleteCustomer.FlatAppearance.BorderSize = 0;
            btnDeleteCustomer.FlatStyle = FlatStyle.Flat;
            btnDeleteCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteCustomer.ForeColor = Color.White;
            btnDeleteCustomer.Location = new Point(700, 40);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(140, 40);
            btnDeleteCustomer.TabIndex = 4;
            btnDeleteCustomer.Text = "🗑️ Xóa Bỏ";
            btnDeleteCustomer.UseVisualStyleBackColor = false;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(107, 114, 128);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(850, 40);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(120, 40);
            btnExit.TabIndex = 5;
            btnExit.Text = "✖ Đóng";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dataGridViewCellStyle7.BackColor = Color.WhiteSmoke;
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = Color.Firebrick;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvKhachHang.ColumnHeadersHeight = 40;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle9.ForeColor = Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle9.SelectionForeColor = Color.Black;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle9;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.GridColor = Color.FromArgb(239, 243, 246);
            dgvKhachHang.Location = new Point(0, 160);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.RowTemplate.Height = 45;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(1200, 460);
            dgvKhachHang.TabIndex = 2;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // panelInfo
            // 
            panelInfo.BackColor = Color.White;
            panelInfo.BorderStyle = BorderStyle.FixedSingle;
            panelInfo.Controls.Add(lblInfoTitle);
            panelInfo.Controls.Add(lblInfoMaKH);
            panelInfo.Controls.Add(lblInfoTenKH);
            panelInfo.Controls.Add(lblInfoSDT);
            panelInfo.Controls.Add(lblInfoDiaChi);
            panelInfo.Controls.Add(lblInfoTrangThai);
            panelInfo.Controls.Add(lblInfoNo);
            panelInfo.Dock = DockStyle.Bottom;
            panelInfo.Location = new Point(0, 620);
            panelInfo.Name = "panelInfo";
            panelInfo.Size = new Size(1200, 160);
            panelInfo.TabIndex = 3;
            panelInfo.Visible = false;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = false;
            lblInfoTitle.BackColor = Color.FromArgb(249, 250, 251);
            lblInfoTitle.Dock = DockStyle.Top;
            lblInfoTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblInfoTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblInfoTitle.Location = new Point(0, 0);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Padding = new Padding(20, 0, 0, 0);
            lblInfoTitle.Size = new Size(1198, 40);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "👤 CHI TIẾT KHÁCH HÀNG";
            lblInfoTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoMaKH
            // 
            lblInfoMaKH.AutoSize = true;
            lblInfoMaKH.Font = new Font("Segoe UI Semibold", 10F);
            lblInfoMaKH.ForeColor = Color.Gray;
            lblInfoMaKH.Location = new Point(30, 55);
            lblInfoMaKH.Name = "lblInfoMaKH";
            lblInfoMaKH.Size = new Size(68, 23);
            lblInfoMaKH.TabIndex = 1;
            lblInfoMaKH.Text = "Mã KH:";
            // 
            // lblInfoTenKH
            // 
            lblInfoTenKH.AutoSize = true;
            lblInfoTenKH.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInfoTenKH.ForeColor = Color.FromArgb(17, 24, 39);
            lblInfoTenKH.Location = new Point(30, 85);
            lblInfoTenKH.Name = "lblInfoTenKH";
            lblInfoTenKH.Size = new Size(157, 28);
            lblInfoTenKH.TabIndex = 2;
            lblInfoTenKH.Text = "Tên khách hàng";
            // 
            // lblInfoSDT
            // 
            lblInfoSDT.AutoSize = true;
            lblInfoSDT.Font = new Font("Segoe UI", 10.5F);
            lblInfoSDT.Location = new Point(450, 55);
            lblInfoSDT.Name = "lblInfoSDT";
            lblInfoSDT.Size = new Size(125, 25);
            lblInfoSDT.TabIndex = 3;
            lblInfoSDT.Text = "Số điện thoại:";
            // 
            // lblInfoDiaChi
            // 
            lblInfoDiaChi.AutoSize = true;
            lblInfoDiaChi.Font = new Font("Segoe UI", 10.5F);
            lblInfoDiaChi.Location = new Point(450, 85);
            lblInfoDiaChi.Name = "lblInfoDiaChi";
            lblInfoDiaChi.Size = new Size(69, 25);
            lblInfoDiaChi.TabIndex = 4;
            lblInfoDiaChi.Text = "Địa chỉ:";
            // 
            // lblInfoTrangThai
            // 
            lblInfoTrangThai.AutoSize = true;
            lblInfoTrangThai.Font = new Font("Segoe UI", 10.5F);
            lblInfoTrangThai.Location = new Point(850, 55);
            lblInfoTrangThai.Name = "lblInfoTrangThai";
            lblInfoTrangThai.Size = new Size(93, 25);
            lblInfoTrangThai.TabIndex = 5;
            lblInfoTrangThai.Text = "Trạng thái:";
            // 
            // lblInfoNo
            // 
            lblInfoNo.AutoSize = true;
            lblInfoNo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfoNo.ForeColor = Color.FromArgb(220, 38, 38);
            lblInfoNo.Location = new Point(850, 85);
            lblInfoNo.Name = "lblInfoNo";
            lblInfoNo.Size = new Size(100, 25);
            lblInfoNo.TabIndex = 6;
            lblInfoNo.Text = "Tổng nợ:";
            // 
            // ListCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvKhachHang);
            Controls.Add(panelInfo);
            Controls.Add(panelTop);
            Controls.Add(panelHeader);
            Name = "ListCustomer";
            Size = new Size(1200, 780);
            Load += ListCustomer_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelTop;
        private Button btnAddCustomer;
        private Button btnEditCustomer;
        private Button btnDeleteCustomer;
        private Button btnExit;
        private Label labelSearch;
        private TextBox txtSearch;
        private DataGridView dgvKhachHang;
        private Panel panelInfo;
        private Label lblInfoTitle;
        private Label lblInfoMaKH;
        private Label lblInfoTenKH;
        private Label lblInfoSDT;
        private Label lblInfoDiaChi;
        private Label lblInfoTrangThai;
        private Label lblInfoNo;
    }
}
