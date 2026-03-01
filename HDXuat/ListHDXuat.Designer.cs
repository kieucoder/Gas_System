using System.Drawing;
using System.Windows.Forms;

namespace BanGas.HDXuat
{
    partial class ListHDXuat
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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelActions = new Panel();
            btnChinhSua = new Button();
            btnAddHDXuat = new Button();
            btnFile = new Button();
            btnExcel = new Button();
            panelFilters = new Panel();
            btnFind = new Button();
            label4 = new Label();
            label3 = new Label();
            dtTo = new DateTimePicker();
            dtFrom = new DateTimePicker();
            txtSearch = new TextBox();
            label2 = new Label();
            dgvListHDXuat = new DataGridView();
            label1 = new Label();
            dgvChiTiet = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListHDXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1878, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(234, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "HÓA ĐƠN XUẤT";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnChinhSua);
            panelActions.Controls.Add(btnAddHDXuat);
            panelActions.Controls.Add(btnFile);
            panelActions.Controls.Add(btnExcel);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 60);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1878, 70);
            panelActions.TabIndex = 1;
            // 
            // btnChinhSua
            // 
            btnChinhSua.BackColor = Color.FromArgb(243, 156, 18);
            btnChinhSua.FlatStyle = FlatStyle.Flat;
            btnChinhSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnChinhSua.ForeColor = Color.White;
            btnChinhSua.Location = new Point(406, 15);
            btnChinhSua.Name = "btnChinhSua";
            btnChinhSua.Size = new Size(120, 40);
            btnChinhSua.TabIndex = 3;
            btnChinhSua.Text = "Chỉnh Sửa ";
            btnChinhSua.UseVisualStyleBackColor = false;
            btnChinhSua.Click += btnChinhSua_Click;
            // 
            // btnAddHDXuat
            // 
            btnAddHDXuat.BackColor = Color.FromArgb(40, 167, 69);
            btnAddHDXuat.FlatStyle = FlatStyle.Flat;
            btnAddHDXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAddHDXuat.ForeColor = Color.White;
            btnAddHDXuat.Location = new Point(20, 15);
            btnAddHDXuat.Name = "btnAddHDXuat";
            btnAddHDXuat.Size = new Size(120, 40);
            btnAddHDXuat.TabIndex = 0;
            btnAddHDXuat.Text = "Thêm HD";
            btnAddHDXuat.UseVisualStyleBackColor = false;
            btnAddHDXuat.Click += btnAddHDXuat_Click;
            // 
            // btnFile
            // 
            btnFile.BackColor = Color.Firebrick;
            btnFile.FlatStyle = FlatStyle.Flat;
            btnFile.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnFile.ForeColor = Color.White;
            btnFile.Location = new Point(150, 15);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(120, 40);
            btnFile.TabIndex = 1;
            btnFile.Text = "Xuất";
            btnFile.UseVisualStyleBackColor = false;
            btnFile.Click += btnReport_Click;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = Color.Firebrick;
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExcel.ForeColor = Color.White;
            btnExcel.Location = new Point(280, 15);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 40);
            btnExcel.TabIndex = 2;
            btnExcel.Text = "Xuất Excel";
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.Click += btnExcel_Click;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnFind);
            panelFilters.Controls.Add(label4);
            panelFilters.Controls.Add(label3);
            panelFilters.Controls.Add(dtTo);
            panelFilters.Controls.Add(dtFrom);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Controls.Add(label2);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 130);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1878, 80);
            panelFilters.TabIndex = 2;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.Firebrick;
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(1100, 20);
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
            label4.Location = new Point(780, 28);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 4;
            label4.Text = "Đến Ngày:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(480, 28);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 2;
            label3.Text = "Từ Ngày:";
            // 
            // dtTo
            // 
            dtTo.CustomFormat = "dd/mm/yyyy";
            dtTo.Location = new Point(870, 25);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(200, 27);
            dtTo.TabIndex = 5;
            dtTo.Value = new DateTime(2026, 1, 21, 8, 31, 0, 0);
            dtTo.ValueChanged += dtTo_ValueChanged;
            // 
            // dtFrom
            // 
            dtFrom.CustomFormat = "dd/mm/yyyy";
            dtFrom.Location = new Point(560, 25);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(200, 27);
            dtFrom.TabIndex = 3;
            dtFrom.ValueChanged += dtFrom_ValueChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(150, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 28);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 0;
            label2.Text = "TênSP/Mã HD:";
            // 
            // dgvListHDXuat
            // 
            dgvListHDXuat.AllowUserToAddRows = false;
            dataGridViewCellStyle13.BackColor = Color.WhiteSmoke;
            dgvListHDXuat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            dgvListHDXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListHDXuat.BackgroundColor = Color.White;
            dgvListHDXuat.BorderStyle = BorderStyle.None;
            dgvListHDXuat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvListHDXuat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.BackColor = Color.Firebrick;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle14.ForeColor = Color.White;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dgvListHDXuat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dgvListHDXuat.ColumnHeadersHeight = 40;
            dgvListHDXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle15.SelectionForeColor = Color.Black;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            dgvListHDXuat.DefaultCellStyle = dataGridViewCellStyle15;
            dgvListHDXuat.Dock = DockStyle.Top;
            dgvListHDXuat.EnableHeadersVisualStyles = false;
            dgvListHDXuat.GridColor = Color.LightGray;
            dgvListHDXuat.Location = new Point(0, 210);
            dgvListHDXuat.MultiSelect = false;
            dgvListHDXuat.Name = "dgvListHDXuat";
            dgvListHDXuat.ReadOnly = true;
            dgvListHDXuat.RowHeadersVisible = false;
            dgvListHDXuat.RowHeadersWidth = 51;
            dgvListHDXuat.RowTemplate.Height = 40;
            dgvListHDXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListHDXuat.Size = new Size(1878, 350);
            dgvListHDXuat.TabIndex = 3;
            dgvListHDXuat.CellClick += dgvListHDXuat_CellClick;
            // 
            // label1
            // 
            label1.BackColor = Color.WhiteSmoke;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Firebrick;
            label1.Location = new Point(0, 560);
            label1.Name = "label1";
            label1.Padding = new Padding(10, 0, 0, 0);
            label1.Size = new Size(1878, 40);
            label1.TabIndex = 4;
            label1.Text = "Chi Tiết Hóa Đơn Xuất";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dataGridViewCellStyle16.BackColor = Color.WhiteSmoke;
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = Color.Firebrick;
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvChiTiet.ColumnHeadersHeight = 40;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle18.BackColor = Color.White;
            dataGridViewCellStyle18.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle18.ForeColor = Color.Black;
            dataGridViewCellStyle18.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle18.SelectionForeColor = Color.Black;
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle18;
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.GridColor = Color.LightGray;
            dgvChiTiet.Location = new Point(0, 600);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.RowTemplate.Height = 40;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(1878, 428);
            dgvChiTiet.TabIndex = 5;
            // 
            // ListHDXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvChiTiet);
            Controls.Add(label1);
            Controls.Add(dgvListHDXuat);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "ListHDXuat";
            Size = new Size(1878, 1028);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListHDXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Button btnAddHDXuat;
        private Button btnEdit;
        private Button btnFile;
        private Button btnExcel;
        private Panel panelFilters;
        private Label label2;
        private TextBox txtSearch;
        private Label label3;
        private DateTimePicker dtFrom;
        private Label label4;
        private DateTimePicker dtTo;
        private Button btnFind;
        private DataGridView dgvListHDXuat;
        private Label label1;
        private DataGridView dgvChiTiet;
        private Button btnChinhSua;
    }
}
