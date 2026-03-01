namespace BanGas
{
    partial class ThongKeChiPhi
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelFilters = new Panel();
            btnFilter = new Button();
            cboType = new ComboBox();
            label3 = new Label();
            dtTo = new DateTimePicker();
            label2 = new Label();
            dtFrom = new DateTimePicker();
            label1 = new Label();
            panelSummary = new Panel();
            lblTotalCount = new Label();
            label5 = new Label();
            lblTotalCost = new Label();
            label4 = new Label();
            chartCost = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelHeader.SuspendLayout();
            panelFilters.SuspendLayout();
            panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartCost).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(242, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Thống Kê Chi Phí";
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnFilter);
            panelFilters.Controls.Add(cboType);
            panelFilters.Controls.Add(label3);
            panelFilters.Controls.Add(dtTo);
            panelFilters.Controls.Add(label2);
            panelFilters.Controls.Add(dtFrom);
            panelFilters.Controls.Add(label1);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 60);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1100, 80);
            panelFilters.TabIndex = 1;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.Firebrick;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(850, 20);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(120, 35);
            btnFilter.TabIndex = 6;
            btnFilter.Text = "Thống Kê";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Items.AddRange(new object[] { "Theo Ngày", "Theo Tháng", "Theo Năm" });
            cboType.Location = new Point(650, 25);
            cboType.Name = "cboType";
            cboType.Size = new Size(150, 28);
            cboType.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(570, 30);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 4;
            label3.Text = "Xem theo:";
            // 
            // dtTo
            // 
            dtTo.CustomFormat = "dd/MM/yyyy";
            dtTo.Format = DateTimePickerFormat.Custom;
            dtTo.Location = new Point(380, 25);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(150, 27);
            dtTo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(300, 30);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày:";
            // 
            // dtFrom
            // 
            dtFrom.CustomFormat = "dd/MM/yyyy";
            dtFrom.Format = DateTimePickerFormat.Custom;
            dtFrom.Location = new Point(120, 25);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(150, 27);
            dtFrom.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 30);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // panelSummary
            // 
            panelSummary.BackColor = Color.WhiteSmoke;
            panelSummary.Controls.Add(lblTotalCount);
            panelSummary.Controls.Add(label5);
            panelSummary.Controls.Add(lblTotalCost);
            panelSummary.Controls.Add(label4);
            panelSummary.Dock = DockStyle.Top;
            panelSummary.Location = new Point(0, 140);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(1100, 100);
            panelSummary.TabIndex = 2;
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCount.ForeColor = Color.DarkBlue;
            lblTotalCount.Location = new Point(700, 45);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(27, 31);
            lblTotalCount.TabIndex = 3;
            lblTotalCount.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(700, 20);
            label5.Name = "label5";
            label5.Size = new Size(140, 23);
            label5.TabIndex = 2;
            label5.Text = "Tổng số hóa đơn";
            // 
            // lblTotalCost
            // 
            lblTotalCost.AutoSize = true;
            lblTotalCost.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCost.ForeColor = Color.Firebrick;
            lblTotalCost.Location = new Point(100, 40);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(109, 41);
            lblTotalCost.TabIndex = 1;
            lblTotalCost.Text = "0 VNĐ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(100, 15);
            label4.Name = "label4";
            label4.Size = new Size(105, 23);
            label4.TabIndex = 0;
            label4.Text = "Tổng chi phí";
            // 
            // chartCost
            // 
            chartArea1.Name = "ChartArea1";
            chartCost.ChartAreas.Add(chartArea1);
            chartCost.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartCost.Legends.Add(legend1);
            chartCost.Location = new Point(0, 240);
            chartCost.Name = "chartCost";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Chi Phí";
            chartCost.Series.Add(series1);
            chartCost.Size = new Size(1100, 560);
            chartCost.TabIndex = 3;
            chartCost.Text = "Biểu đồ chi phí";
            // 
            // ThongKeChiPhi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(chartCost);
            Controls.Add(panelSummary);
            Controls.Add(panelFilters);
            Controls.Add(panelHeader);
            Name = "ThongKeChiPhi";
            Size = new Size(1100, 800);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartCost).EndInit();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelFilters;
        private Label label1;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Label label2;
        private ComboBox cboType;
        private Label label3;
        private Button btnFilter;
        private Panel panelSummary;
        private Label lblTotalCost;
        private Label label4;
        private Label lblTotalCount;
        private Label label5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCost;
    }
}
