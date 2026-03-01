namespace BanGas.ChiTieu
{
    partial class ThongKeChiTieu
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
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
            lblTotalLai = new Label();
            label5 = new Label();
            lblTotalChi = new Label();
            label4 = new Label();
            chartChi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartLai = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelCharts = new TableLayoutPanel();
            panelHeader.SuspendLayout();
            panelFilters.SuspendLayout();
            panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartChi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartLai).BeginInit();
            panelCharts.SuspendLayout();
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
            labelTitle.Size = new Size(295, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "THỐNG KÊ CHI TIÊU";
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
            panelFilters.Size = new Size(1200, 80);
            panelFilters.TabIndex = 1;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.Firebrick;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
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
            dtTo.Format = DateTimePickerFormat.Short;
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
            dtFrom.Format = DateTimePickerFormat.Short;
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
            panelSummary.Controls.Add(lblTotalLai);
            panelSummary.Controls.Add(label5);
            panelSummary.Controls.Add(lblTotalChi);
            panelSummary.Controls.Add(label4);
            panelSummary.Dock = DockStyle.Top;
            panelSummary.Location = new Point(0, 140);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(1200, 100);
            panelSummary.TabIndex = 2;
            // 
            // lblTotalLai
            // 
            lblTotalLai.AutoSize = true;
            lblTotalLai.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalLai.ForeColor = Color.Green;
            lblTotalLai.Location = new Point(600, 40);
            lblTotalLai.Name = "lblTotalLai";
            lblTotalLai.Size = new Size(109, 41);
            lblTotalLai.TabIndex = 3;
            lblTotalLai.Text = "0 VNĐ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.Location = new Point(600, 15);
            label5.Name = "label5";
            label5.Size = new Size(81, 23);
            label5.TabIndex = 2;
            label5.Text = "Tổng Lãi";
            // 
            // lblTotalChi
            // 
            lblTotalChi.AutoSize = true;
            lblTotalChi.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalChi.ForeColor = Color.Firebrick;
            lblTotalChi.Location = new Point(100, 40);
            lblTotalChi.Name = "lblTotalChi";
            lblTotalChi.Size = new Size(109, 41);
            lblTotalChi.TabIndex = 1;
            lblTotalChi.Text = "0 VNĐ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.Location = new Point(100, 15);
            label4.Name = "label4";
            label4.Size = new Size(85, 23);
            label4.TabIndex = 0;
            label4.Text = "Tổng Chi";
            // 
            // panelCharts
            // 
            panelCharts.ColumnCount = 1;
            panelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelCharts.Controls.Add(chartChi, 0, 0);
            panelCharts.Controls.Add(chartLai, 0, 1);
            panelCharts.Dock = DockStyle.Fill;
            panelCharts.Location = new Point(0, 240);
            panelCharts.Name = "panelCharts";
            panelCharts.RowCount = 2;
            panelCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelCharts.Size = new Size(1200, 480);
            panelCharts.TabIndex = 3;
            // 
            // chartChi
            // 
            chartArea1.Name = "ChartArea1";
            chartChi.ChartAreas.Add(chartArea1);
            chartChi.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartChi.Legends.Add(legend1);
            chartChi.Location = new Point(3, 3);
            chartChi.Name = "chartChi";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Tổng Chi";
            chartChi.Series.Add(series1);
            chartChi.Size = new Size(1194, 234);
            chartChi.TabIndex = 0;
            chartChi.Text = "Biểu đồ tổng chi";
            // 
            // chartLai
            // 
            chartArea2.Name = "ChartArea2";
            chartLai.ChartAreas.Add(chartArea2);
            chartLai.Dock = DockStyle.Fill;
            legend2.Name = "Legend2";
            chartLai.Legends.Add(legend2);
            chartLai.Location = new Point(3, 243);
            chartLai.Name = "chartLai";
            series2.ChartArea = "ChartArea2";
            series2.Legend = "Legend2";
            series2.Name = "Tổng Lãi";
            series2.Color = Color.Green;
            chartLai.Series.Add(series2);
            chartLai.Size = new Size(1194, 234);
            chartLai.TabIndex = 1;
            chartLai.Text = "Biểu đồ tổng lãi";
            // 
            // ThongKeChiTieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelCharts);
            Controls.Add(panelSummary);
            Controls.Add(panelFilters);
            Controls.Add(panelHeader);
            Name = "ThongKeChiTieu";
            Size = new Size(1200, 720);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartChi).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartLai).EndInit();
            panelCharts.ResumeLayout(false);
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
        private Label lblTotalChi;
        private Label label4;
        private Label lblTotalLai;
        private Label label5;
        private TableLayoutPanel panelCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartChi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLai;
    }
}
