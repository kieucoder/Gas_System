namespace BanGas.KhachHang
{
    partial class EditCustomer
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNameKH = new TextBox();
            txtSDT = new TextBox();
            txtDiaChi = new TextBox();
            cboTrangThai = new ComboBox();
            btnEdit = new Button();
            btnExit = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(500, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(331, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "CHỈNH SỬA KHÁCH HÀNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(40, 100);
            label2.Name = "label2";
            label2.Size = new Size(135, 23);
            label2.TabIndex = 1;
            label2.Text = "Tên khách hàng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(40, 150);
            label3.Name = "label3";
            label3.Size = new Size(115, 23);
            label3.TabIndex = 2;
            label3.Text = "Số điện thoại:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(40, 200);
            label4.Name = "label4";
            label4.Size = new Size(66, 23);
            label4.TabIndex = 3;
            label4.Text = "Địa chỉ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(40, 250);
            label5.Name = "label5";
            label5.Size = new Size(91, 23);
            label5.TabIndex = 4;
            label5.Text = "Trạng thái:";
            // 
            // txtNameKH
            // 
            txtNameKH.Font = new Font("Segoe UI", 10F);
            txtNameKH.Location = new Point(180, 97);
            txtNameKH.Name = "txtNameKH";
            txtNameKH.Size = new Size(280, 30);
            txtNameKH.TabIndex = 5;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(180, 147);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(280, 30);
            txtSDT.TabIndex = 6;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(180, 197);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(280, 30);
            txtDiaChi.TabIndex = 7;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Hoạt Động", "Không Hoạt Động" });
            cboTrangThai.Location = new Point(180, 247);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(280, 31);
            cboTrangThai.TabIndex = 8;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Firebrick;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(180, 310);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 40);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Cập nhật";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Gray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(330, 310);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 40);
            btnExit.TabIndex = 10;
            btnExit.Text = "Hủy";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // EditCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(500, 400);
            Controls.Add(btnExit);
            Controls.Add(btnEdit);
            Controls.Add(cboTrangThai);
            Controls.Add(txtDiaChi);
            Controls.Add(txtSDT);
            Controls.Add(txtNameKH);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chỉnh Sửa Khách Hàng";
            Load += EditCustomer_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNameKH;
        private TextBox txtSDT;
        private TextBox txtDiaChi;
        private ComboBox cboTrangThai;
        private Button btnEdit;
        private Button btnExit;
    }
}
