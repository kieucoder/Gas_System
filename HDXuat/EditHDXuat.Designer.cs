using System.Drawing;
using System.Windows.Forms;

namespace BanGas.HDXuat
{
    partial class EditHDXuat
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            labelTitle = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBox2 = new GroupBox();
            btnTim = new Button();
            txtSearch = new TextBox();
            label6 = new Label();
            dgvChonSP = new DataGridView();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnThem = new Button();
            groupBox3 = new GroupBox();
            lblTongTien = new Label();
            label1 = new Label();
            nudSoLuong = new NumericUpDown();
            txtDonGia = new TextBox();
            txtTenSP = new TextBox();
            chkGiaSi = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtNgayXuat = new DateTimePicker();
            cboNhanVien = new ComboBox();
            txtTenKH = new TextBox();
            groupBox1 = new GroupBox();
            txtGhiChu = new TextBox();
            label12 = new Label();
            btnChonKhach = new Button();
            txtConNo = new TextBox();
            label11 = new Label();
            txtTienKhachTra = new TextBox();
            label10 = new Label();
            txtNoCu = new TextBox();
            labelNoCu = new Label();
            txtSDT = new TextBox();
            labelSDT = new Label();
            groupBox4 = new GroupBox();
            dgvChiTietHDX = new DataGridView();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            panelHeader.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChonSP).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDX).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1389, 60);
            panelHeader.TabIndex = 8;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(383, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "CẬP NHẬT HÓA ĐƠN XUẤT";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(txtSearch);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(dgvChonSP);
            groupBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox2.Location = new Point(20, 400);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1331, 230);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chọn Sản Phẩm";
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.Firebrick;
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(447, 33);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(120, 35);
            btnTim.TabIndex = 14;
            btnTim.Text = "Tìm Kiếm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(140, 33);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(259, 30);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(15, 36);
            label6.Name = "label6";
            label6.Size = new Size(130, 25);
            label6.TabIndex = 8;
            label6.Text = "Tìm nhanh:";
            // 
            // dgvChonSP
            // 
            dgvChonSP.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvChonSP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChonSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChonSP.BackgroundColor = Color.White;
            dgvChonSP.BorderStyle = BorderStyle.None;
            dgvChonSP.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChonSP.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Firebrick;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChonSP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChonSP.ColumnHeadersHeight = 40;
            dgvChonSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChonSP.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChonSP.EnableHeadersVisualStyles = false;
            dgvChonSP.GridColor = Color.LightGray;
            dgvChonSP.Location = new Point(15, 80);
            dgvChonSP.MultiSelect = false;
            dgvChonSP.Name = "dgvChonSP";
            dgvChonSP.ReadOnly = true;
            dgvChonSP.RowHeadersVisible = false;
            dgvChonSP.RowHeadersWidth = 51;
            dgvChonSP.RowTemplate.Height = 40;
            dgvChonSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChonSP.Size = new Size(1289, 130);
            dgvChonSP.TabIndex = 0;
            dgvChonSP.CellDoubleClick += dgvChonSP_CellDoubleClick;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(15, 33);
            label7.Name = "label7";
            label7.Size = new Size(120, 25);
            label7.TabIndex = 8;
            label7.Text = "Tên Sản Phẩm:";
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(15, 73);
            label8.Name = "label8";
            label8.Size = new Size(120, 25);
            label8.TabIndex = 9;
            label8.Text = "Số Lượng:";
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(15, 113);
            label9.Name = "label9";
            label9.Size = new Size(130, 25);
            label9.TabIndex = 10;
            label9.Text = "Đơn Giá Bán:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Firebrick;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(150, 223);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 40);
            btnThem.TabIndex = 11;
            btnThem.Text = "Thêm/Cập Nhật";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblTongTien);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(nudSoLuong);
            groupBox3.Controls.Add(txtDonGia);
            groupBox3.Controls.Add(txtTenSP);
            groupBox3.Controls.Add(btnThem);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(chkGiaSi);
            groupBox3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox3.Location = new Point(894, 80);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(457, 310);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Nhập Sản Phẩm";
            // 
            // lblTongTien
            // 
            lblTongTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Firebrick;
            lblTongTien.Location = new Point(150, 153);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(280, 25);
            lblTongTien.TabIndex = 16;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(15, 153);
            label1.Name = "label1";
            label1.Size = new Size(120, 25);
            label1.TabIndex = 15;
            label1.Text = "Thành Tiền:";
            // 
            // nudSoLuong
            // 
            nudSoLuong.Font = new Font("Segoe UI", 10F);
            nudSoLuong.Location = new Point(150, 70);
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(120, 30);
            nudSoLuong.TabIndex = 14;
            // 
            // txtDonGia
            // 
            txtDonGia.Font = new Font("Segoe UI", 10F);
            txtDonGia.Location = new Point(150, 110);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(280, 30);
            txtDonGia.TabIndex = 13;
            // 
            // txtTenSP
            // 
            txtTenSP.Font = new Font("Segoe UI", 10F);
            txtTenSP.Location = new Point(150, 30);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(280, 30);
            txtTenSP.TabIndex = 8;
            // 
            // chkGiaSi
            // 
            chkGiaSi.Font = new Font("Segoe UI", 10F);
            chkGiaSi.Location = new Point(280, 70);
            chkGiaSi.Name = "chkGiaSi";
            chkGiaSi.Size = new Size(150, 30);
            chkGiaSi.TabIndex = 17;
            chkGiaSi.Text = "Áp dụng giá sỉ";
            chkGiaSi.UseVisualStyleBackColor = true;
            chkGiaSi.CheckedChanged += chkGiaSi_CheckedChanged;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(15, 33);
            label3.Name = "label3";
            label3.Size = new Size(120, 25);
            label3.TabIndex = 1;
            label3.Text = "Ngày Xuất:";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(15, 73);
            label4.Name = "label4";
            label4.Size = new Size(120, 25);
            label4.TabIndex = 2;
            label4.Text = "Nhân Viên:";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(15, 153);
            label5.Name = "label5";
            label5.Size = new Size(130, 25);
            label5.TabIndex = 3;
            label5.Text = "Tên Khách Hàng:";
            // 
            // dtNgayXuat
            // 
            dtNgayXuat.CustomFormat = "dd/mm/yyyy";
            dtNgayXuat.Font = new Font("Segoe UI", 10F);
            dtNgayXuat.Location = new Point(150, 30);
            dtNgayXuat.Name = "dtNgayXuat";
            dtNgayXuat.Size = new Size(310, 30);
            dtNgayXuat.TabIndex = 5;
            // 
            // cboNhanVien
            // 
            cboNhanVien.Font = new Font("Segoe UI", 10F);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(150, 70);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(310, 31);
            cboNhanVien.TabIndex = 6;
            // 
            // txtTenKH
            // 
            txtTenKH.Font = new Font("Segoe UI", 10F);
            txtTenKH.Location = new Point(150, 150);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(190, 30);
            txtTenKH.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(btnChonKhach);
            groupBox1.Controls.Add(txtConNo);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtTienKhachTra);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(txtNoCu);
            groupBox1.Controls.Add(labelNoCu);
            groupBox1.Controls.Add(txtTenKH);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(labelSDT);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(dtNgayXuat);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox1.Location = new Point(20, 70);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(851, 320);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Hóa Đơn ";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Segoe UI", 10F);
            txtGhiChu.Location = new Point(520, 70);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(310, 150);
            txtGhiChu.TabIndex = 18;
            // 
            // label12
            // 
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(520, 33);
            label12.Name = "label12";
            label12.Size = new Size(100, 25);
            label12.TabIndex = 17;
            label12.Text = "Ghi Chú:";
            // 
            // btnChonKhach
            // 
            btnChonKhach.BackColor = Color.Firebrick;
            btnChonKhach.FlatStyle = FlatStyle.Flat;
            btnChonKhach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonKhach.ForeColor = Color.White;
            btnChonKhach.Location = new Point(360, 150);
            btnChonKhach.Name = "btnChonKhach";
            btnChonKhach.Size = new Size(110, 30);
            btnChonKhach.TabIndex = 16;
            btnChonKhach.Text = "Chọn Khách";
            btnChonKhach.UseVisualStyleBackColor = false;
            btnChonKhach.Click += btnChonKhach_Click;
            // 
            // txtConNo
            // 
            txtConNo.Font = new Font("Segoe UI", 10F);
            txtConNo.Location = new Point(150, 270);
            txtConNo.Name = "txtConNo";
            txtConNo.ReadOnly = true;
            txtConNo.Size = new Size(310, 30);
            txtConNo.TabIndex = 11;
            // 
            // label11
            // 
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(15, 273);
            label11.Name = "label11";
            label11.Size = new Size(130, 25);
            label11.TabIndex = 10;
            label11.Text = "Còn Nợ Mới:";
            // 
            // txtTienKhachTra
            // 
            txtTienKhachTra.Font = new Font("Segoe UI", 10F);
            txtTienKhachTra.Location = new Point(150, 230);
            txtTienKhachTra.Name = "txtTienKhachTra";
            txtTienKhachTra.Size = new Size(310, 30);
            txtTienKhachTra.TabIndex = 9;
            txtTienKhachTra.TextChanged += txtTienKhachTra_TextChanged;
            txtTienKhachTra.KeyPress += txtTienKhachTra_KeyPress;
            // 
            // label10
            // 
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(15, 233);
            label10.Name = "label10";
            label10.Size = new Size(130, 25);
            label10.TabIndex = 8;
            label10.Text = "Tiền Khách Trả:";
            // 
            // txtNoCu
            // 
            txtNoCu.Font = new Font("Segoe UI", 10F);
            txtNoCu.Location = new Point(150, 190);
            txtNoCu.Name = "txtNoCu";
            txtNoCu.ReadOnly = true;
            txtNoCu.Size = new Size(310, 30);
            txtNoCu.TabIndex = 13;
            txtNoCu.Text = "0";
            // 
            // labelNoCu
            // 
            labelNoCu.Font = new Font("Segoe UI", 10F);
            labelNoCu.Location = new Point(15, 193);
            labelNoCu.Name = "labelNoCu";
            labelNoCu.Size = new Size(130, 25);
            labelNoCu.TabIndex = 12;
            labelNoCu.Text = "Nợ Cũ:";
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(150, 110);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(310, 30);
            txtSDT.TabIndex = 15;
            txtSDT.TextChanged += txtSDT_TextChanged;
            // 
            // labelSDT
            // 
            labelSDT.Font = new Font("Segoe UI", 10F);
            labelSDT.Location = new Point(15, 113);
            labelSDT.Name = "labelSDT";
            labelSDT.Size = new Size(130, 25);
            labelSDT.TabIndex = 14;
            labelSDT.Text = "Số Điện Thoại:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvChiTietHDX);
            groupBox4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBox4.Location = new Point(20, 640);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1331, 243);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Danh Sách Sản Phẩm Trong Hóa Đơn (Nhấp đúp dòng để sửa)";
            // 
            // dgvChiTietHDX
            // 
            dgvChiTietHDX.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dgvChiTietHDX.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvChiTietHDX.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHDX.BackgroundColor = Color.White;
            dgvChiTietHDX.BorderStyle = BorderStyle.None;
            dgvChiTietHDX.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTietHDX.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.Firebrick;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvChiTietHDX.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvChiTietHDX.ColumnHeadersHeight = 40;
            dgvChiTietHDX.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(252, 224, 224);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvChiTietHDX.DefaultCellStyle = dataGridViewCellStyle6;
            dgvChiTietHDX.EnableHeadersVisualStyles = false;
            dgvChiTietHDX.GridColor = Color.LightGray;
            dgvChiTietHDX.Location = new Point(15, 30);
            dgvChiTietHDX.MultiSelect = false;
            dgvChiTietHDX.Name = "dgvChiTietHDX";
            dgvChiTietHDX.ReadOnly = true;
            dgvChiTietHDX.RowHeadersVisible = false;
            dgvChiTietHDX.RowHeadersWidth = 51;
            dgvChiTietHDX.RowTemplate.Height = 40;
            dgvChiTietHDX.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietHDX.Size = new Size(1289, 198);
            dgvChiTietHDX.TabIndex = 9;
            dgvChiTietHDX.CellDoubleClick += dgvChiTietHDX_CellDoubleClick;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Gray;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(380, 905);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(150, 45);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Firebrick;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(700, 905);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(150, 45);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Cập Nhật";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.DarkGray;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(1044, 905);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 45);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // EditHDXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1389, 975);
            Controls.Add(panelHeader);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "EditHDXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cập Nhật Hóa Đơn Xuất";
            Load += EditHDXuat_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChonSP).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDX).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBox2;
        private TextBox txtSearch;
        private Label label6;
        private DataGridView dgvChonSP;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnThem;
        private GroupBox groupBox3;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtNgayXuat;
        private ComboBox cboNhanVien;
        private TextBox txtTenKH;
        private GroupBox groupBox1;
        private TextBox txtDonGia;
        private TextBox txtTenSP;
        private GroupBox groupBox4;
        private DataGridView dgvChiTietHDX;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnTim;
        private NumericUpDown nudSoLuong;
        private Label lblTongTien;
        private Label label1;
        private CheckBox chkGiaSi;
        private Button btnXoa;
        private TextBox txtTienKhachTra;
        private Label label10;
        private TextBox txtConNo;
        private Label label11;
        private TextBox txtSDT;
        private Label labelSDT;
        private TextBox txtNoCu;
        private Label labelNoCu;
        private Button btnChonKhach;
        private TextBox txtGhiChu;
        private Label label12;
    }
}
