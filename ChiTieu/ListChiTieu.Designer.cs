namespace BanGas.ChiTieu
{
    partial class ListChiTieu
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
            DataGridViewCellStyle dgvHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvAltStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvDefaultStyle = new DataGridViewCellStyle();

            panelHeader = new Panel();
            labelTitle = new Label();
            panelActions = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnExit = new Button();
            panelFilters = new Panel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnFilter = new Button();
            btnShowAll = new Button();
            dgvChiTieu = new DataGridView();
            panelTotal = new Panel();
            lblTotal = new Label();

            panelHeader.SuspendLayout();
            panelActions.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTieu).BeginInit();
            panelTotal.SuspendLayout();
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
            labelTitle.Size = new Size(300, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "QUẢN LÝ CHI TIÊU";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.WhiteSmoke;
            panelActions.Controls.Add(btnAdd);
            panelActions.Controls.Add(btnEdit);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnExit);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(0, 60);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1200, 70);
            panelActions.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 15);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm Mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(243, 156, 18);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(160, 15);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Chỉnh Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(300, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa Bỏ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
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
            panelFilters.Controls.Add(lblFrom);
            panelFilters.Controls.Add(dtpFrom);
            panelFilters.Controls.Add(lblTo);
            panelFilters.Controls.Add(dtpTo);
            panelFilters.Controls.Add(btnFilter);
            panelFilters.Controls.Add(btnShowAll);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 130);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1200, 60);
            panelFilters.TabIndex = 2;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10F);
            lblFrom.Location = new Point(20, 18);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(40, 23);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(65, 15);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(150, 27);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10F);
            lblTo.Location = new Point(230, 18);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(48, 23);
            lblTo.TabIndex = 2;
            lblTo.Text = "Đến:";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(280, 15);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(150, 27);
            dtpTo.TabIndex = 3;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.Firebrick;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(450, 12);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 35);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.FromArgb(100, 100, 100);
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(560, 12);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(120, 35);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "Tất Cả";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvChiTieu
            // 
            dgvChiTieu.AllowUserToAddRows = false;
            dgvAltStyle.BackColor = Color.WhiteSmoke;
            dgvChiTieu.AlternatingRowsDefaultCellStyle = dgvAltStyle;
            dgvChiTieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTieu.BackgroundColor = Color.White;
            dgvChiTieu.BorderStyle = BorderStyle.None;
            dgvChiTieu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTieu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHeaderStyle.BackColor = Color.Firebrick;
            dgvHeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvHeaderStyle.ForeColor = Color.White;
            dgvHeaderStyle.SelectionBackColor = SystemColors.Highlight;
            dgvHeaderStyle.SelectionForeColor = SystemColors.HighlightText;
            dgvHeaderStyle.WrapMode = DataGridViewTriState.True;
            dgvChiTieu.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            dgvChiTieu.ColumnHeadersHeight = 40;
            dgvChiTieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDefaultStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDefaultStyle.BackColor = Color.White;
            dgvDefaultStyle.Font = new Font("Segoe UI", 10F);
            dgvDefaultStyle.ForeColor = Color.Black;
            dgvDefaultStyle.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dgvDefaultStyle.SelectionForeColor = Color.Black;
            dgvDefaultStyle.WrapMode = DataGridViewTriState.False;
            dgvChiTieu.DefaultCellStyle = dgvDefaultStyle;
            dgvChiTieu.Dock = DockStyle.Fill;
            dgvChiTieu.EnableHeadersVisualStyles = false;
            dgvChiTieu.GridColor = Color.LightGray;
            dgvChiTieu.Location = new Point(0, 190);
            dgvChiTieu.MultiSelect = false;
            dgvChiTieu.Name = "dgvChiTieu";
            dgvChiTieu.ReadOnly = true;
            dgvChiTieu.RowHeadersVisible = false;
            dgvChiTieu.RowHeadersWidth = 51;
            dgvChiTieu.RowTemplate.Height = 40;
            dgvChiTieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTieu.Size = new Size(1200, 400);
            dgvChiTieu.TabIndex = 3;
            // 
            // panelTotal
            // 
            panelTotal.BackColor = Color.FromArgb(45, 45, 45);
            panelTotal.Controls.Add(lblTotal);
            panelTotal.Dock = DockStyle.Bottom;
            panelTotal.Location = new Point(0, 670);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(1200, 50);
            panelTotal.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(255, 200, 50);
            lblTotal.Location = new Point(20, 10);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(200, 30);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "💰 Tổng chi tiêu: 0 VNĐ";
            // 
            // ListChiTieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dgvChiTieu);
            Controls.Add(panelTotal);
            Controls.Add(panelFilters);
            Controls.Add(panelActions);
            Controls.Add(panelHeader);
            Name = "ListChiTieu";
            Size = new Size(1200, 720);
            Load += ListChiTieu_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActions.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelTotal.ResumeLayout(false);
            panelTotal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTieu).EndInit();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelActions;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnExit;
        private Panel panelFilters;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnFilter;
        private Button btnShowAll;
        private DataGridView dgvChiTieu;
        private Panel panelTotal;
        private Label lblTotal;
    }
}
