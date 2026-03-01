namespace BanGas.Product
{
    partial class ListProduct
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

        #region Component Designer generated code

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
            panelActions = new Panel();
            btnAddProduct = new Button();
            btnEditCategory = new Button();
            btnDeleteProduct = new Button();
            btnExit = new Button();
            panelFilters = new Panel();
            btnFind = new Button();
            label4 = new Label();
            cboLoaiSP = new ComboBox();
            label3 = new Label();
            cboStatus = new ComboBox();
            label2 = new Label();
            txtNameProduct = new TextBox();
            dgvSanPham = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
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
            panelHeader.Size = new Size(1415, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(342, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "DANH SÁCH SẢN PHẨM";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnAddProduct);
            panelActions.Controls.Add(btnEditCategory);
            panelActions.Controls.Add(btnDeleteProduct);
            panelActions.Controls.Add(btnExit);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 60);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1415, 70);
            panelActions.TabIndex = 1;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.FromArgb(40, 167, 69);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(20, 15);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(120, 40);
            btnAddProduct.TabIndex = 0;
            btnAddProduct.Text = "Thêm Mới";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnEditCategory
            // 
            btnEditCategory.BackColor = Color.FromArgb(243, 156, 18);
            btnEditCategory.FlatStyle = FlatStyle.Flat;
            btnEditCategory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEditCategory.ForeColor = Color.White;
            btnEditCategory.Location = new Point(150, 15);
            btnEditCategory.Name = "btnEditCategory";
            btnEditCategory.Size = new Size(120, 40);
            btnEditCategory.TabIndex = 1;
            btnEditCategory.Text = "Chỉnh Sửa";
            btnEditCategory.UseVisualStyleBackColor = false;
            btnEditCategory.Click += btnEditCategory_Click;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteProduct.FlatStyle = FlatStyle.Flat;
            btnDeleteProduct.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteProduct.ForeColor = Color.White;
            btnDeleteProduct.Location = new Point(280, 15);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(120, 40);
            btnDeleteProduct.TabIndex = 2;
            btnDeleteProduct.Text = "Xóa Bỏ";
            btnDeleteProduct.UseVisualStyleBackColor = false;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(410, 15);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(120, 40);
            btnExit.TabIndex = 3;
            btnExit.Text = "Đóng";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnFind);
            panelFilters.Controls.Add(label4);
            panelFilters.Controls.Add(cboLoaiSP);
            panelFilters.Controls.Add(label3);
            panelFilters.Controls.Add(cboStatus);
            panelFilters.Controls.Add(label2);
            panelFilters.Controls.Add(txtNameProduct);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 130);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1415, 80);
            panelFilters.TabIndex = 2;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.Firebrick;
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(1080, 20);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(120, 35);
            btnFind.TabIndex = 6;
            btnFind.Text = "Tìm Kiếm";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(730, 28);
            label4.Name = "label4";
            label4.Size = new Size(125, 23);
            label4.TabIndex = 4;
            label4.Text = "Loại sản phẩm:";
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSP.Font = new Font("Segoe UI", 10F);
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(861, 25);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(200, 31);
            cboLoaiSP.TabIndex = 5;
            cboLoaiSP.SelectedIndexChanged += cboLoaiSP_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(430, 28);
            label3.Name = "label3";
            label3.Size = new Size(91, 23);
            label3.TabIndex = 2;
            label3.Text = "Trạng thái:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Tất cả", "Hoạt Động ", "Không Hoạt Động" });
            cboStatus.Location = new Point(527, 25);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(180, 31);
            cboStatus.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(20, 28);
            label2.Name = "label2";
            label2.Size = new Size(120, 23);
            label2.TabIndex = 0;
            label2.Text = "Tên sản phẩm:";
            // 
            // txtNameProduct
            // 
            txtNameProduct.Font = new Font("Segoe UI", 10F);
            txtNameProduct.Location = new Point(146, 25);
            txtNameProduct.Name = "txtNameProduct";
            txtNameProduct.Size = new Size(250, 30);
            txtNameProduct.TabIndex = 1;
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
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.GridColor = Color.LightGray;
            dgvSanPham.Location = new Point(0, 210);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.RowTemplate.Height = 150;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.Size = new Size(1415, 585);
            dgvSanPham.TabIndex = 3;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            dgvSanPham.CellDoubleClick += dgvSanPham_CellDoubleClick;
            dgvSanPham.CellPainting += dgvSanPham_CellPainting;
            // 
            // ListProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvSanPham);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "ListProduct";
            Size = new Size(1415, 795);
            Load += ListProduct_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Panel panelFilters;
        private Label label2;
        private TextBox txtNameProduct;
        private Label label3;
        private ComboBox cboStatus;
        private Label label4;
        private ComboBox cboLoaiSP;
        private Button btnFind;
        private Button btnAddProduct;
        private Button btnEditCategory;
        private Button btnDeleteProduct;
        private Button btnExit;
        private DataGridView dgvSanPham;
    }
}
