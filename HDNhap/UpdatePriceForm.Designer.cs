
namespace BanGas.HDNhap
{
    partial class UpdatePriceForm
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
            lblTitle = new Label();
            lblOldImport = new Label();
            txtOldImport = new TextBox();
            lblNewImport = new Label();
            txtNewImport = new TextBox();
            lblNewWholesale = new Label();
            txtNewWholesale = new TextBox();
            lblNewRetail = new Label();
            txtNewRetail = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Firebrick;
            lblTitle.Location = new Point(69, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(266, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CẬP NHẬT GIÁ SẢN PHẨM";
            // 
            // lblOldImport
            // 
            lblOldImport.AutoSize = true;
            lblOldImport.Font = new Font("Segoe UI", 10F);
            lblOldImport.Location = new Point(30, 70);
            lblOldImport.Name = "lblOldImport";
            lblOldImport.Size = new Size(106, 23);
            lblOldImport.TabIndex = 1;
            lblOldImport.Text = "Giá nhập cũ:";
            // 
            // txtOldImport
            // 
            txtOldImport.Enabled = false;
            txtOldImport.Font = new Font("Segoe UI", 10F);
            txtOldImport.Location = new Point(160, 67);
            txtOldImport.Name = "txtOldImport";
            txtOldImport.Size = new Size(200, 30);
            txtOldImport.TabIndex = 2;
            txtOldImport.TextAlign = HorizontalAlignment.Right;
            // 
            // lblNewImport
            // 
            lblNewImport.AutoSize = true;
            lblNewImport.Font = new Font("Segoe UI", 10F);
            lblNewImport.Location = new Point(30, 110);
            lblNewImport.Name = "lblNewImport";
            lblNewImport.Size = new Size(117, 23);
            lblNewImport.TabIndex = 3;
            lblNewImport.Text = "Giá nhập mới:";
            // 
            // txtNewImport
            // 
            txtNewImport.Enabled = false;
            txtNewImport.Font = new Font("Segoe UI", 10F);
            txtNewImport.Location = new Point(160, 107);
            txtNewImport.Name = "txtNewImport";
            txtNewImport.Size = new Size(200, 30);
            txtNewImport.TabIndex = 4;
            txtNewImport.TextAlign = HorizontalAlignment.Right;
            // 
            // lblNewWholesale
            // 
            lblNewWholesale.AutoSize = true;
            lblNewWholesale.Font = new Font("Segoe UI", 10F);
            lblNewWholesale.Location = new Point(30, 160);
            lblNewWholesale.Name = "lblNewWholesale";
            lblNewWholesale.Size = new Size(89, 23);
            lblNewWholesale.TabIndex = 5;
            lblNewWholesale.Text = "Giá sỉ mới:";
            // 
            // txtNewWholesale
            // 
            txtNewWholesale.Font = new Font("Segoe UI", 10F);
            txtNewWholesale.Location = new Point(160, 157);
            txtNewWholesale.Name = "txtNewWholesale";
            txtNewWholesale.Size = new Size(200, 30);
            txtNewWholesale.TabIndex = 6;
            txtNewWholesale.TextAlign = HorizontalAlignment.Right;
            txtNewWholesale.TextChanged += txtNewWholesale_TextChanged;
            txtNewWholesale.KeyPress += txtInput_KeyPress;
            // 
            // lblNewRetail
            // 
            lblNewRetail.AutoSize = true;
            lblNewRetail.Font = new Font("Segoe UI", 10F);
            lblNewRetail.Location = new Point(30, 200);
            lblNewRetail.Name = "lblNewRetail";
            lblNewRetail.Size = new Size(125, 23);
            lblNewRetail.TabIndex = 7;
            lblNewRetail.Text = "Giá bán lẻ mới:";
            // 
            // txtNewRetail
            // 
            txtNewRetail.Font = new Font("Segoe UI", 10F);
            txtNewRetail.Location = new Point(160, 197);
            txtNewRetail.Name = "txtNewRetail";
            txtNewRetail.Size = new Size(200, 30);
            txtNewRetail.TabIndex = 8;
            txtNewRetail.TextAlign = HorizontalAlignment.Right;
            txtNewRetail.TextChanged += txtNewRetail_TextChanged;
            txtNewRetail.KeyPress += txtInput_KeyPress;
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.Firebrick;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOK.ForeColor = Color.White;
            btnOK.Location = new Point(100, 260);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(120, 40);
            btnOK.TabIndex = 9;
            btnOK.Text = "Cập nhật";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(240, 260);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Bỏ qua";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // UpdatePriceForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(400, 330);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(txtNewRetail);
            Controls.Add(lblNewRetail);
            Controls.Add(txtNewWholesale);
            Controls.Add(lblNewWholesale);
            Controls.Add(txtNewImport);
            Controls.Add(lblNewImport);
            Controls.Add(txtOldImport);
            Controls.Add(lblOldImport);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UpdatePriceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cập Nhật Giá";
            Load += UpdatePriceForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOldImport;
        private System.Windows.Forms.TextBox txtOldImport;
        private System.Windows.Forms.Label lblNewImport;
        private System.Windows.Forms.TextBox txtNewImport;
        private System.Windows.Forms.Label lblNewWholesale;
        private System.Windows.Forms.TextBox txtNewWholesale;
        private System.Windows.Forms.Label lblNewRetail;
        private System.Windows.Forms.TextBox txtNewRetail;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
