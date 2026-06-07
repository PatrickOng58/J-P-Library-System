using DevExpress.XtraCharts;
using JnP_Library_Management_System.BooksManagement.Model;
using JnP_Library_Management_System.MembersManagement.Model;
using JnP_Library_Management_System.LoginHandler.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.CodeParser.VB;
using DevExpress.CodeParser;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.Cms;
using JnP_Library_Management_System.General.ThemeHelper;

namespace JnP_Library_Management_System.BooksManagement.UI
{
    public partial class ChartDashboard : DevExpress.XtraEditors.XtraForm
    {
        public ChartDashboard()
        {
            InitializeComponent();
        }

        private void ChartDashboard_Load(object sender, EventArgs e)
        {
            ShowGenderChart();
            themeHelperController.ApplyFormThemeBackground(this);
        }

        private void ShowGenderChart()
        {
            using (var context = new MembersCreateEntities())
            {
                // Get gender statistics
                var genderList = context._MemberData
                    .GroupBy(m => m.Gender)
                    .Select(g => new GenderStats
                    {
                        Gender = g.Key == "M" ? "Male" : "Female",
                        Total = g.Count()
                    })
                    .ToList();

                chartControl1.Series.Clear();

                DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series("Gender Distribution", DevExpress.XtraCharts.ViewType.Pie);

                // Bind data to the series
                series.DataSource = genderList;
                series.ArgumentDataMember = "Gender"; 
                series.ValueDataMembers.AddRange("Total"); 

                var pieSeriesView = (DevExpress.XtraCharts.PieSeriesView)series.View;
                pieSeriesView.RuntimeExploding = true;

                var label = (DevExpress.XtraCharts.PieSeriesLabel)series.Label;
                label.TextPattern = "{A}: {V}"; 

                
                chartControl1.Series.Add(series);

                foreach (SeriesPoint point in series.Points)
                {
                    if (point.Argument == "Male")
                        point.Color = Color.Blue;
                    else if (point.Argument == "Female")
                        point.Color = Color.Pink;
                }
                chartControl1.Titles.Clear(); 
                DevExpress.XtraCharts.ChartTitle chartTitle = new DevExpress.XtraCharts.ChartTitle();
                chartTitle.Text = "Registered Members";
                chartTitle.Font = new Font("Segoe UI", 19, FontStyle.Bold);
                chartTitle.TextColor = Color.Khaki; 
                chartControl1.Titles.Add(chartTitle);
            }
        }

        private void btnShowHome_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
