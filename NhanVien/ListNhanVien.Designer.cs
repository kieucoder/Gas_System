using System.Drawing;
using System.Windows.Forms;

namespace BanGas.NhanVien
{
    partial class ListNhanVien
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
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelActions = new Panel();
            btnAddNhanVien = new Button();
            btnEditNhanVien = new Button();
            btnDeleteNhanVien = new Button();
            btnExit = new Button();
            panelFilters = new Panel();
            btnFind = new Button();
            labelSearch = new Label();
            txtSearch = new TextBox();
            dgvNhanVien = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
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
            labelTitle.Size = new Size(304, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnAddNhanVien);
            panelActions.Controls.Add(btnEditNhanVien);
            panelActions.Controls.Add(btnDeleteNhanVien);
            panelActions.Controls.Add(btnExit);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 60);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1200, 70);
            panelActions.TabIndex = 1;
            // 
            // btnAddNhanVien
            // 
            btnAddNhanVien.BackColor = Color.FromArgb(40, 167, 69);
            btnAddNhanVien.FlatStyle = FlatStyle.Flat;
            btnAddNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAddNhanVien.ForeColor = Color.White;
            btnAddNhanVien.Location = new Point(20, 15);
            btnAddNhanVien.Name = "btnAddNhanVien";
            btnAddNhanVien.Size = new Size(130, 40);
            btnAddNhanVien.TabIndex = 0;
            btnAddNhanVien.Text = "Thêm Mới";
            btnAddNhanVien.UseVisualStyleBackColor = false;
            btnAddNhanVien.Click += btnAddNhanVien_Click;
            // 
            // btnEditNhanVien
            // 
            btnEditNhanVien.BackColor = Color.FromArgb(243, 156, 18);
            btnEditNhanVien.FlatStyle = FlatStyle.Flat;
            btnEditNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEditNhanVien.ForeColor = Color.White;
            btnEditNhanVien.Location = new Point(160, 15);
            btnEditNhanVien.Name = "btnEditNhanVien";
            btnEditNhanVien.Size = new Size(130, 40);
            btnEditNhanVien.TabIndex = 1;
            btnEditNhanVien.Text = "Chỉnh Sửa";
            btnEditNhanVien.UseVisualStyleBackColor = false;
            btnEditNhanVien.Click += btnEditNhanVien_Click;
            // 
            // btnDeleteNhanVien
            // 
            btnDeleteNhanVien.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteNhanVien.FlatStyle = FlatStyle.Flat;
            btnDeleteNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteNhanVien.ForeColor = Color.White;
            btnDeleteNhanVien.Location = new Point(300, 15);
            btnDeleteNhanVien.Name = "btnDeleteNhanVien";
            btnDeleteNhanVien.Size = new Size(130, 40);
            btnDeleteNhanVien.TabIndex = 2;
            btnDeleteNhanVien.Text = "Xóa Bỏ";
            btnDeleteNhanVien.UseVisualStyleBackColor = false;
            btnDeleteNhanVien.Click += btnDeleteNhanVien_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(127, 140, 141);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(440, 15);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 40);
            btnExit.TabIndex = 3;
            btnExit.Text = "Đóng";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnFind);
            panelFilters.Controls.Add(labelSearch);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 130);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1200, 80);
            panelFilters.TabIndex = 2;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.Firebrick;
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(440, 20);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(120, 35);
            btnFind.TabIndex = 2;
            btnFind.Text = "Tìm Kiếm";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(20, 28);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(131, 20);
            labelSearch.TabIndex = 0;
            labelSearch.Text = "Tìm kiếm (Tên/ID):";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(160, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dataGridViewCellStyle10.BackColor = Color.WhiteSmoke;
            dgvNhanVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.BorderStyle = BorderStyle.None;
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.Firebrick;
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvNhanVien.ColumnHeadersHeight = 40;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle12.ForeColor = Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle12.SelectionForeColor = Color.Black;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvNhanVien.DefaultCellStyle = dataGridViewCellStyle12;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.GridColor = Color.LightGray;
            dgvNhanVien.Location = new Point(0, 210);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.RowTemplate.Height = 40;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(1200, 500);
            dgvNhanVien.TabIndex = 3;
            // 
            // ListNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvNhanVien);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "ListNhanVien";
            Size = new Size(1200, 710);
            Load += ListNhanVien_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Button btnAddNhanVien;
        private Button btnEditNhanVien;
        private Button btnDeleteNhanVien;
        private Button btnExit;
        private Panel panelFilters;
        private Label labelSearch;
        private TextBox txtSearch;
        private Button btnFind;
        private DataGridView dgvNhanVien;
    }
}
