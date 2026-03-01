namespace BanGas.HDNhap
{
    partial class ListHDNhap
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
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelActions = new Panel();
            btnChinhSua = new Button();
            btnAddHDNhap = new Button();
            btnReport = new Button();
            panelFilters = new Panel();
            btnFind = new Button();
            label4 = new Label();
            label3 = new Label();
            dtTo = new DateTimePicker();
            dtFrom = new DateTimePicker();
            txtSearch = new TextBox();
            label2 = new Label();
            dgvHoaDonNhap = new DataGridView();
            label1 = new Label();
            dgvChiTietHDNhap = new DataGridView();
            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDNhap).BeginInit();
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
            labelTitle.Size = new Size(240, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "HÓA ĐƠN NHẬP";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnChinhSua);
            panelActions.Controls.Add(btnAddHDNhap);
            panelActions.Controls.Add(btnReport);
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
            btnChinhSua.Location = new Point(330, 15);
            btnChinhSua.Name = "btnChinhSua";
            btnChinhSua.Size = new Size(120, 40);
            btnChinhSua.TabIndex = 2;
            btnChinhSua.Text = "Chỉnh Sửa";
            btnChinhSua.UseVisualStyleBackColor = false;
            btnChinhSua.Click += btnChinhSua_Click;
            // 
            // btnAddHDNhap
            // 
            btnAddHDNhap.BackColor = Color.FromArgb(40, 167, 69);
            btnAddHDNhap.FlatStyle = FlatStyle.Flat;
            btnAddHDNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAddHDNhap.ForeColor = Color.White;
            btnAddHDNhap.Location = new Point(20, 15);
            btnAddHDNhap.Name = "btnAddHDNhap";
            btnAddHDNhap.Size = new Size(150, 40);
            btnAddHDNhap.TabIndex = 0;
            btnAddHDNhap.Text = "Thêm Mới";
            btnAddHDNhap.UseVisualStyleBackColor = false;
            btnAddHDNhap.Click += btnAddHDNhap_Click;
            // 
            // btnReport
            // 
            btnReport.BackColor = Color.FromArgb(220, 53, 69);
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnReport.ForeColor = Color.White;
            btnReport.Location = new Point(190, 15);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(120, 40);
            btnReport.TabIndex = 1;
            btnReport.Text = "Xuất HĐ";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnFile_Click;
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
            // dgvHoaDonNhap
            // 
            dgvHoaDonNhap.AllowUserToAddRows = false;
            dataGridViewCellStyle19.BackColor = Color.WhiteSmoke;
            dgvHoaDonNhap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
            dgvHoaDonNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonNhap.BackgroundColor = Color.White;
            dgvHoaDonNhap.BorderStyle = BorderStyle.None;
            dgvHoaDonNhap.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoaDonNhap.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle20.BackColor = Color.Firebrick;
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle20.ForeColor = Color.White;
            dataGridViewCellStyle20.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.True;
            dgvHoaDonNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
            dgvHoaDonNhap.ColumnHeadersHeight = 40;
            dgvHoaDonNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.BackColor = Color.White;
            dataGridViewCellStyle21.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle21.ForeColor = Color.Black;
            dataGridViewCellStyle21.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle21.SelectionForeColor = Color.Black;
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.False;
            dgvHoaDonNhap.DefaultCellStyle = dataGridViewCellStyle21;
            dgvHoaDonNhap.Dock = DockStyle.Top;
            dgvHoaDonNhap.EnableHeadersVisualStyles = false;
            dgvHoaDonNhap.GridColor = Color.LightGray;
            dgvHoaDonNhap.Location = new Point(0, 210);
            dgvHoaDonNhap.MultiSelect = false;
            dgvHoaDonNhap.Name = "dgvHoaDonNhap";
            dgvHoaDonNhap.ReadOnly = true;
            dgvHoaDonNhap.RowHeadersVisible = false;
            dgvHoaDonNhap.RowHeadersWidth = 51;
            dgvHoaDonNhap.RowTemplate.Height = 40;
            dgvHoaDonNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonNhap.Size = new Size(1878, 400);
            dgvHoaDonNhap.TabIndex = 3;
            dgvHoaDonNhap.CellClick += dgvHoaDonNhap_CellClick;
            // 
            // label1
            // 
            label1.BackColor = Color.WhiteSmoke;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Firebrick;
            label1.Location = new Point(0, 610);
            label1.Name = "label1";
            label1.Padding = new Padding(10, 0, 0, 0);
            label1.Size = new Size(1878, 40);
            label1.TabIndex = 4;
            label1.Text = "CHI TIẾT HÓA ĐƠN NHẬP";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvChiTietHDNhap
            // 
            dgvChiTietHDNhap.AllowUserToAddRows = false;
            dataGridViewCellStyle22.BackColor = Color.WhiteSmoke;
            dgvChiTietHDNhap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle22;
            dgvChiTietHDNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHDNhap.BackgroundColor = Color.White;
            dgvChiTietHDNhap.BorderStyle = BorderStyle.None;
            dgvChiTietHDNhap.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTietHDNhap.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.BackColor = Color.Firebrick;
            dataGridViewCellStyle23.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle23.ForeColor = Color.White;
            dataGridViewCellStyle23.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = DataGridViewTriState.True;
            dgvChiTietHDNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
            dgvChiTietHDNhap.ColumnHeadersHeight = 40;
            dgvChiTietHDNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle24.BackColor = Color.White;
            dataGridViewCellStyle24.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle24.ForeColor = Color.Black;
            dataGridViewCellStyle24.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle24.SelectionForeColor = Color.Black;
            dataGridViewCellStyle24.WrapMode = DataGridViewTriState.False;
            dgvChiTietHDNhap.DefaultCellStyle = dataGridViewCellStyle24;
            dgvChiTietHDNhap.Dock = DockStyle.Fill;
            dgvChiTietHDNhap.EnableHeadersVisualStyles = false;
            dgvChiTietHDNhap.GridColor = Color.LightGray;
            dgvChiTietHDNhap.Location = new Point(0, 650);
            dgvChiTietHDNhap.MultiSelect = false;
            dgvChiTietHDNhap.Name = "dgvChiTietHDNhap";
            dgvChiTietHDNhap.ReadOnly = true;
            dgvChiTietHDNhap.RowHeadersVisible = false;
            dgvChiTietHDNhap.RowHeadersWidth = 51;
            dgvChiTietHDNhap.RowTemplate.Height = 40;
            dgvChiTietHDNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietHDNhap.Size = new Size(1878, 378);
            dgvChiTietHDNhap.TabIndex = 5;
            // 
            // ListHDNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvChiTietHDNhap);
            Controls.Add(label1);
            Controls.Add(dgvHoaDonNhap);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "ListHDNhap";
            Size = new Size(1878, 1028);
            Load += ListHDNhap_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDNhap).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Button btnAddHDNhap;
        private Button btnReport;
        private Panel panelFilters;
        private Label label2;
        private TextBox txtSearch;
        private Label label3;
        private DateTimePicker dtFrom;
        private Label label4;
        private DateTimePicker dtTo;
        private Button btnFind;
        private DataGridView dgvHoaDonNhap;
        private Label label1;
        private DataGridView dgvChiTietHDNhap;
        private Button btnChinhSua;
    }
}
