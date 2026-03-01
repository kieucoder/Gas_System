using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;
using System.Threading;

namespace BanGas
{
    public partial class ThongKeChiPhi : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ThongKeChiPhi()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("vi-VN");
            InitializeComponent();
            this.Load += ThongKeChiPhi_Load;
        }

        private void ThongKeChiPhi_Load(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
            cboType.SelectedIndex = 0; 
            LoadStatistics();
        }

        private void btnFilter_Click(object sender, EventArgs e) => LoadStatistics();

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    string groupClause = "";
                    string selectClause = "";
                    string orderBy = "";

                    switch (cboType.SelectedIndex)
                    {
                        case 0: // Daily
                            selectClause = "CAST(NgayNhap AS DATE) AS TimePeriod";
                            groupClause = "CAST(NgayNhap AS DATE)";
                            orderBy = "CAST(NgayNhap AS DATE)";
                            break;
                        case 1: // Monthly
                            selectClause = "FORMAT(NgayNhap, 'yyyy-MM') AS TimePeriod";
                            groupClause = "FORMAT(NgayNhap, 'yyyy-MM')";
                            orderBy = "FORMAT(NgayNhap, 'yyyy-MM')";
                            break;
                        case 2: // Yearly
                            selectClause = "FORMAT(NgayNhap, 'yyyy') AS TimePeriod";
                            groupClause = "FORMAT(NgayNhap, 'yyyy')";
                            orderBy = "FORMAT(NgayNhap, 'yyyy')";
                            break;
                    }

                    string sql = $@"
                        SELECT {selectClause}, SUM(TongTien) AS Cost, COUNT(MaHDN) AS Count
                        FROM HoaDonNhap
                        WHERE NgayNhap BETWEEN @FromDate AND @ToDate
                        GROUP BY {groupClause}
                        ORDER BY {orderBy}";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@FromDate", dtFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    UpdateChart(dt);
                    UpdateSummary(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê chi phí: " + ex.Message);
            }
        }

        private void UpdateChart(DataTable dt)
        {
            chartCost.Series.Clear();
            Series series = new Series("Chi Phí");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Double;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "{0:N0}";
            series.Color = Color.Firebrick;

            foreach (DataRow row in dt.Rows)
            {
                string timePeriod = row["TimePeriod"].ToString();
                if (row["TimePeriod"] is DateTime dtVal) timePeriod = dtVal.ToString("dd/MM/yyyy");
                decimal cost = row["Cost"] != DBNull.Value ? Convert.ToDecimal(row["Cost"]) : 0;
                series.Points.AddXY(timePeriod, cost);
            }

            chartCost.Series.Add(series);
            chartCost.ChartAreas[0].AxisX.Title = "Thời gian";
            chartCost.ChartAreas[0].AxisY.Title = "VNĐ";
            chartCost.ChartAreas[0].AxisX.Interval = 1;
            chartCost.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N0}";
            chartCost.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartCost.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
        }

        private void UpdateSummary(DataTable dt)
        {
            decimal totalCost = 0;
            int totalCount = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalCost += row["Cost"] != DBNull.Value ? Convert.ToDecimal(row["Cost"]) : 0;
                totalCount += Convert.ToInt32(row["Count"]);
            }
            lblTotalCost.Text = totalCost.ToString("N0") + " VNĐ";
            lblTotalCount.Text = totalCount.ToString("N0");
        }
    }
}
