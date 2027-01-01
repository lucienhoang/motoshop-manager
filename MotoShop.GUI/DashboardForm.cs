using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using MotoShop.BLL;
using MotoShop.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MotoShop.GUI
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Load += (_, _) => ShowData();
        }

        private void ShowData()
        {
            try
            {
                var data = new StatisticsService().GetDashboard();

                AddLabel($"Hôm nay: {data.Today:N0} đ", 20, 15);
                AddLabel($"Tháng này: {data.ThisMonth:N0} đ", 450, 15);
                AddLabel("7 ngày gần nhất", 20, 60);
                AddChart(data.Last7Days, 90);
                AddLabel("12 tháng gần nhất", 20, 295);
                AddChart(data.Last12Months, 325);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thống kê: " + ex.Message);
            }
        }

        private void AddLabel(string text, int x, int y) =>
             Controls.Add(new Label
             {
                 Text = text,
                 Location = new Point(x, y),
                 AutoSize = true,
                 Font = new Font("Segoe UI", 14F, FontStyle.Bold)
             });

        private void AddChart(List<RevenuePoint> points, int y)
        {
            Controls.Add(new CartesianChart
            {
                Location = new Point(20, y),
                Size = new Size(860, 195),
                Series = new ISeries[]
                {
                new ColumnSeries<double>
                {
                    Name = "Doanh thu",
                    Values = points.Select(p => (double)p.Total).ToArray()
                }
                },
                XAxes = new[] { new Axis { Labels = points.Select(p => p.Label).ToArray() } },
                YAxes = new[] { new Axis { MinLimit = 0, Labeler = value => value.ToString("N0") } }
            });
        }
    }
}
