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

namespace BanGas.ChiTieu
{
    public partial class ThongKeChiTieu : UserControl
    {
        private string strConnect = Database.ConnectionString;

        public ThongKeChiTieu()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("vi-VN");
            InitializeComponent();
            this.Load += ThongKeChiTieu_Load;
        }

        private void ThongKeChiTieu_Load(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
            cboType.SelectedIndex = 0; // Daily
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
                            selectClause = "CAST(NgayChi AS DATE) AS TimePeriod";
                            groupClause = "CAST(NgayChi AS DATE)";
                            orderBy = "CAST(NgayChi AS DATE)";
                            break;
                        case 1: // Monthly
                            selectClause = "FORMAT(NgayChi, 'yyyy-MM') AS TimePeriod";
                            groupClause = "FORMAT(NgayChi, 'yyyy-MM')";
                            orderBy = "FORMAT(NgayChi, 'yyyy-MM')";
                            break;
                        case 2: // Yearly
                            selectClause = "FORMAT(NgayChi, 'yyyy') AS TimePeriod";
                            groupClause = "FORMAT(NgayChi, 'yyyy')";
                            orderBy = "FORMAT(NgayChi, 'yyyy')";
                            break;
                    }

                    string sql = $@"
                        SELECT {selectClause}, SUM(ISNULL(Chi, 0)) AS TotalChi, SUM(ISNULL(Lai, 0)) AS TotalLai
                        FROM ChiTieu
                        WHERE NgayChi BETWEEN @FromDate AND @ToDate
                        GROUP BY {groupClause}
                        ORDER BY {orderBy}";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@FromDate", dtFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    UpdateCharts(dt);
                    UpdateSummary(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        private void UpdateCharts(DataTable dt)
        {
            // Update Chi Chart
            chartChi.Series[0].Points.Clear();
            chartChi.Series[0].ChartType = SeriesChartType.Column;
            chartChi.Series[0].IsValueShownAsLabel = true;
            chartChi.Series[0].LabelFormat = "{0:N0}";

            // Update Lai Chart
            chartLai.Series[0].Points.Clear();
            chartLai.Series[0].ChartType = SeriesChartType.Column;
            chartLai.Series[0].IsValueShownAsLabel = true;
            chartLai.Series[0].LabelFormat = "{0:N0}";

            foreach (DataRow row in dt.Rows)
            {
                string timePeriod = row["TimePeriod"].ToString();
                if (row["TimePeriod"] is DateTime dtVal) timePeriod = dtVal.ToString("dd/MM/yyyy");
                
                decimal chi = row["TotalChi"] != DBNull.Value ? Convert.ToDecimal(row["TotalChi"]) : 0;
                decimal lai = row["TotalLai"] != DBNull.Value ? Convert.ToDecimal(row["TotalLai"]) : 0;

                chartChi.Series[0].Points.AddXY(timePeriod, chi);
                chartLai.Series[0].Points.AddXY(timePeriod, lai);
            }

            // Styling Chi Chart
            chartChi.ChartAreas[0].AxisX.Title = "Thời gian";
            chartChi.ChartAreas[0].AxisY.Title = "VNĐ";
            chartChi.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N0}";
            chartChi.ChartAreas[0].AxisX.Interval = 1;
            chartChi.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartChi.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            // Styling Lai Chart
            chartLai.ChartAreas[0].AxisX.Title = "Thời gian";
            chartLai.ChartAreas[0].AxisY.Title = "VNĐ";
            chartLai.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N0}";
            chartLai.ChartAreas[0].AxisX.Interval = 1;
            chartLai.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartLai.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
        }

        private void UpdateSummary(DataTable dt)
        {
            decimal totalChi = 0;
            decimal totalLai = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalChi += row["TotalChi"] != DBNull.Value ? Convert.ToDecimal(row["TotalChi"]) : 0;
                totalLai += row["TotalLai"] != DBNull.Value ? Convert.ToDecimal(row["TotalLai"]) : 0;
            }
            lblTotalChi.Text = totalChi.ToString("N0") + " VNĐ";
            lblTotalLai.Text = totalLai.ToString("N0") + " VNĐ";
        }
    }
}
