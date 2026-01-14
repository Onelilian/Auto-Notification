using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;

public partial class ReporService : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadMonthlyData();
            PopulateMonthsDropdown();
            LoadWeeklyDataForSelectedMonth();
        }
    }

    private void LoadMonthlyData()
    {
        try
        {
            var attendanceData = GetAttendanceData();

            // Group data by month and calculate totals
            var monthlyData = attendanceData
                .GroupBy(a => new { Year = a.ServiceDate.Year, Month = a.ServiceDate.Month })
                .Select(g => new
                {
                    YearMonth = new DateTime(g.Key.Year, g.Key.Month, 1),
                    Total = g.Sum(a => a.Total)
                })
                .OrderBy(x => x.YearMonth)
                .ToList();

            // Prepare chart data
            var chartData = new
            {
                labels = monthlyData.Select(m => m.YearMonth.ToString("MMM yyyy")).ToArray(),
                data = monthlyData.Select(m => m.Total).ToArray()
            };

            // Serialize to JSON and store in hidden field
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            hdnMonthlyData.Value = serializer.Serialize(chartData);
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error loading monthly data: " + ex.Message + "');</script>");
        }
    }

    private void LoadWeeklyDataForSelectedMonth()
    {
        try
        {
            if (ddlMonths.SelectedValue != null && !string.IsNullOrEmpty(ddlMonths.SelectedValue))
            {
                // Parse selected year and month
                string[] yearMonth = ddlMonths.SelectedValue.Split('-');
                int year = int.Parse(yearMonth[0]);
                int month = int.Parse(yearMonth[1]);

                var attendanceData = GetAttendanceData();

                // Filter for selected month and group by week
                var weeklyData = attendanceData
                    .Where(a => a.ServiceDate.Year == year && a.ServiceDate.Month == month)
                    .Select(a => new
                    {
                        a.ServiceDate,
                        a.Total,
                        // Calculate week of month (1-5)
                        WeekOfMonth = (a.ServiceDate.Day - 1) / 7 + 1
                    })
                    .GroupBy(a => a.WeekOfMonth)
                    .Select(g => new
                    {
                        Week = g.Key,
                        Total = g.Sum(a => a.Total)
                    })
                    .OrderBy(w => w.Week)
                    .ToList();

                // Prepare chart data
                var chartData = new
                {
                    labels = weeklyData.Select(w => "Week " + w.Week).ToArray(),
                    data = weeklyData.Select(w => w.Total).ToArray()
                };

                // Serialize to JSON and store in hidden field
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                hdnWeeklyData.Value = serializer.Serialize(chartData);
            }
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error loading weekly data: " + ex.Message + "');</script>");
        }
    }

    // Event handler for month dropdown selection change
    protected void ddlMonths_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadWeeklyDataForSelectedMonth();
    }

    // Populate months dropdown for selecting a specific month
    private void PopulateMonthsDropdown()
    {
        try
        {
            var attendanceData = GetAttendanceData();

            // Get distinct year-months
            var months = attendanceData
                .Select(a => new { a.ServiceDate.Year, a.ServiceDate.Month })
                .Distinct()
                .OrderBy(d => d.Year)
                .ThenBy(d => d.Month)
                .Select(d => new
                {
                    Text = new DateTime(d.Year, d.Month, 1).ToString("MMMM yyyy"),
                    Value = d.Year + "-" + d.Month
                })
                .ToList();

            ddlMonths.DataSource = months;
            ddlMonths.DataTextField = "Text";
            ddlMonths.DataValueField = "Value";
            ddlMonths.DataBind();

            // Add default item
            if (ddlMonths.Items.Count > 0)
            {
                // Select the most recent month by default
                ddlMonths.SelectedIndex = ddlMonths.Items.Count - 1;
            }
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error populating months dropdown: " + ex.Message + "');</script>");
        }
    }

    // Get attendance data from the database
    private List<AttendanceRecord> GetAttendanceData()
    {
        try
        {
            var data = (from i in db.ServiceAttendances
                        orderby i.ServiceAttendanceID descending
                        select new AttendanceRecord
                        {
                            ServiceAttendanceID = i.ServiceAttendanceID,
                            NoChildren = i.NoChildren.Value,
                            ServiceDate = i.ServiceDate.Value,
                            NoOfMen = i.NoOfMen.Value,
                            NoOfWomen = i.NoOfWomen.Value,
                            NoYouths = i.NoYouths.Value,
                            ServiceDay = i.ServiceDay,
                            Total = i.Total.Value
                        }).ToList();

            return data;
        }
        catch (Exception ex)
        {
            // Log error
            throw new Exception("Error retrieving attendance data: " + ex.Message);
        }
    }

    // Data class to hold attendance records
    private class AttendanceRecord
    {
        public int ServiceAttendanceID { get; set; }
        public int NoChildren { get; set; }
        public DateTime ServiceDate { get; set; }
        public int NoOfMen { get; set; }
        public int NoOfWomen { get; set; }
        public int NoYouths { get; set; }
        public string ServiceDay { get; set; }
        public int Total { get; set; }
    }
}