namespace BanGas.Category
{
    partial class EditCategory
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
            panelHeader = new Panel();
            labelTitle = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNameCategory = new TextBox();
            cboTrangThai = new ComboBox();
            dgvLoaiSP = new DataGridView();
            btnExit = new Button();
            btnEdit = new Button();
            panelHeader.SuspendLayout();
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
            panelHeader.Size = new Size(867, 60);
            panelHeader.TabIndex = 8;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(352, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Chỉnh Sửa Loại Sản Phẩm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(50, 90);
            label2.Name = "label2";
            label2.Size = new Size(113, 28);
            label2.TabIndex = 1;
            label2.Text = "Tên Loại SP:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(480, 90);
            label3.Name = "label3";
            label3.Size = new Size(105, 28);
            label3.TabIndex = 2;
            label3.Text = "Trạng Thái:";
            // 
            // txtNameCategory
            // 
            txtNameCategory.Font = new Font("Segoe UI", 10.2F);
            txtNameCategory.Location = new Point(220, 90);
            txtNameCategory.Name = "txtNameCategory";
            txtNameCategory.Size = new Size(230, 30);
            txtNameCategory.TabIndex = 3;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10.2F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Hoạt Động ", "Không Hoạt Động" });
            cboTrangThai.Location = new Point(610, 90);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(220, 31);
            cboTrangThai.TabIndex = 4;
            // 
            // dgvLoaiSP
            // 
            dgvLoaiSP.BackgroundColor = Color.White;
            dgvLoaiSP.BorderStyle = BorderStyle.None;
            dgvLoaiSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiSP.Location = new Point(50, 150);
            dgvLoaiSP.Name = "dgvLoaiSP";
            dgvLoaiSP.RowHeadersWidth = 51;
            dgvLoaiSP.Size = new Size(767, 250);
            dgvLoaiSP.TabIndex = 5;
            dgvLoaiSP.CellClick += dgvLoaiSP_CellClick;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(480, 435);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 45);
            btnExit.TabIndex = 6;
            btnExit.Text = "Hủy";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Firebrick;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(250, 435);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 45);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // EditCategory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(867, 515);
            Controls.Add(panelHeader);
            Controls.Add(btnEdit);
            Controls.Add(btnExit);
            Controls.Add(dgvLoaiSP);
            Controls.Add(cboTrangThai);
            Controls.Add(txtNameCategory);
            Controls.Add(label3);
            Controls.Add(label2);
            ForeColor = Color.Black;
            Name = "EditCategory";
            Text = "Chỉnh sửa loại sản phẩm";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Label label2;
        private Label label3;
        private TextBox txtNameCategory;
        private ComboBox cboTrangThai;
        private DataGridView dgvLoaiSP;
        private Button btnExit;
        private Button btnEdit;
    }
}