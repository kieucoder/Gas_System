namespace BanGas.SanPham
{
    partial class ChonSanPham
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
            txtSearch = new TextBox();
            btnTim = new Button();
            dgvSanPham = new DataGridView();
            btnThem = new Button();
            btnChon = new Button();
            btnHuy = new Button();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(850, 70);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(25, 15);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(268, 41);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "CHỌN SẢN PHẨM";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(25, 95);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = " 🔍 Nhập tên sản phẩm để tìm kiếm...";
            txtSearch.Size = new Size(530, 36);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.Firebrick;
            btnTim.FlatAppearance.BorderSize = 0;
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(570, 93);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(130, 40);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm Kiếm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToResizeRows = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.BackgroundColor = Color.FromArgb(245, 246, 250);
            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvSanPham.ColumnHeadersHeight = 45;
            dgvSanPham.GridColor = Color.FromArgb(230, 230, 235);
            dgvSanPham.Location = new Point(25, 150);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.RowTemplate.Height = 40;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.Size = new Size(795, 330);
            dgvSanPham.TabIndex = 3;
            dgvSanPham.CellDoubleClick += dgvSanPham_CellDoubleClick;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 123, 255);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(710, 93);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 6;
            btnThem.Text = "THÊM SP";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnChon
            // 
            btnChon.BackColor = Color.FromArgb(40, 167, 69);
            btnChon.FlatAppearance.BorderSize = 0;
            btnChon.FlatStyle = FlatStyle.Flat;
            btnChon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnChon.ForeColor = Color.White;
            btnChon.Location = new Point(530, 500);
            btnChon.Name = "btnChon";
            btnChon.Size = new Size(140, 45);
            btnChon.TabIndex = 4;
            btnChon.Text = "CHỌN";
            btnChon.UseVisualStyleBackColor = false;
            btnChon.Click += btnChon_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Firebrick;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(680, 500);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(140, 45);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "HỦY";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // ChonSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(850, 570);
            Controls.Add(btnHuy);
            Controls.Add(btnChon);
            Controls.Add(dgvSanPham);
            Controls.Add(btnThem);
            Controls.Add(btnTim);
            Controls.Add(txtSearch);
            Controls.Add(panelHeader);
            Name = "ChonSanPham";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chọn Sản Phẩm";
            Load += ChonSanPham_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label labelTitle;
        private TextBox txtSearch;
        private Button btnTim;
        private DataGridView dgvSanPham;
        private Button btnThem;
        private Button btnChon;
        private Button btnHuy;
    }
}
