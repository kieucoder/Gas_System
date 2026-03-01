namespace BanGas.SP
{
    partial class DanhSachLSP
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
            btnAddCategory = new Button();
            btnEditCategory = new Button();
            btnDeleteCategory = new Button();
            btnExit = new Button();
            panelFilters = new Panel();
            btnFind = new Button();
            cboTrangThai = new ComboBox();
            label2 = new Label();
            txtNameCategory = new TextBox();
            label1 = new Label();
            dgvLoaiSP = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSP).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1920, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(402, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "THÔNG TIN LOẠI SẢN PHẨM";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(btnAddCategory);
            panelActions.Controls.Add(btnEditCategory);
            panelActions.Controls.Add(btnDeleteCategory);
            panelActions.Controls.Add(btnExit);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 60);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1920, 80);
            panelActions.TabIndex = 1;
            // 
            // btnAddCategory
            // 
            btnAddCategory.BackColor = Color.FromArgb(40, 167, 69);
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddCategory.ForeColor = Color.White;
            btnAddCategory.Location = new Point(20, 18);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(130, 42);
            btnAddCategory.TabIndex = 0;
            btnAddCategory.Text = " Thêm Mới";
            btnAddCategory.UseVisualStyleBackColor = false;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnEditCategory
            // 
            btnEditCategory.BackColor = Color.FromArgb(243, 156, 18);
            btnEditCategory.FlatStyle = FlatStyle.Flat;
            btnEditCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditCategory.ForeColor = Color.White;
            btnEditCategory.Location = new Point(165, 18);
            btnEditCategory.Name = "btnEditCategory";
            btnEditCategory.Size = new Size(130, 42);
            btnEditCategory.TabIndex = 1;
            btnEditCategory.Text = " Chỉnh Sửa";
            btnEditCategory.UseVisualStyleBackColor = false;
            btnEditCategory.Click += btnEditCategory_Click;
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteCategory.FlatStyle = FlatStyle.Flat;
            btnDeleteCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteCategory.ForeColor = Color.White;
            btnDeleteCategory.Location = new Point(310, 18);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(130, 42);
            btnDeleteCategory.TabIndex = 2;
            btnDeleteCategory.Text = " Xóa";
            btnDeleteCategory.UseVisualStyleBackColor = false;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(127, 140, 141);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(455, 18);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 42);
            btnExit.TabIndex = 3;
            btnExit.Text = " Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnFind);
            panelFilters.Controls.Add(cboTrangThai);
            panelFilters.Controls.Add(label2);
            panelFilters.Controls.Add(txtNameCategory);
            panelFilters.Controls.Add(label1);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 140);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1920, 80);
            panelFilters.TabIndex = 2;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.Firebrick;
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(810, 18);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(130, 40);
            btnFind.TabIndex = 4;
            btnFind.Text = " Tìm Kiếm";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Hoạt Động", "Không Hoạt Động" });
            cboTrangThai.Location = new Point(550, 23);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(200, 28);
            cboTrangThai.TabIndex = 3;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(450, 26);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 2;
            label2.Text = "Trạng thái:";
            // 
            // txtNameCategory
            // 
            txtNameCategory.Location = new Point(130, 23);
            txtNameCategory.Name = "txtNameCategory";
            txtNameCategory.Size = new Size(250, 27);
            txtNameCategory.TabIndex = 1;
            txtNameCategory.TextChanged += txtNameCategory_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 26);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên Loại:";
            // 
            // dgvLoaiSP
            // 
            dgvLoaiSP.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvLoaiSP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLoaiSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiSP.BackgroundColor = Color.White;
            dgvLoaiSP.BorderStyle = BorderStyle.None;
            dgvLoaiSP.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoaiSP.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLoaiSP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLoaiSP.ColumnHeadersHeight = 45;
            dgvLoaiSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLoaiSP.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLoaiSP.Dock = DockStyle.Fill;
            dgvLoaiSP.EnableHeadersVisualStyles = false;
            dgvLoaiSP.GridColor = Color.LightGray;
            dgvLoaiSP.Location = new Point(0, 220);
            dgvLoaiSP.MultiSelect = false;
            dgvLoaiSP.Name = "dgvLoaiSP";
            dgvLoaiSP.ReadOnly = true;
            dgvLoaiSP.RowHeadersVisible = false;
            dgvLoaiSP.RowHeadersWidth = 51;
            dgvLoaiSP.RowTemplate.Height = 50;
            dgvLoaiSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiSP.Size = new Size(1920, 860);
            dgvLoaiSP.TabIndex = 3;
            dgvLoaiSP.CellPainting += dgvLoaiSP_CellPainting;
            // 
            // DanhSachLSP
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvLoaiSP);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "DanhSachLSP";
            Size = new Size(1920, 1080);
            Load += DanhSachLSP_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Button btnAddCategory;
        private Button btnEditCategory;
        private Button btnDeleteCategory;
        private Button btnExit;
        private Panel panelFilters;
        private Label label1;
        private TextBox txtNameCategory;
        private Label label2;
        private ComboBox cboTrangThai;
        private Button btnFind;
        private DataGridView dgvLoaiSP;
    }
}