using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;

public partial class ReporService2 : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PopulateYearDropdowns();
            LoadMonthlyData();
            PopulateMonthsDropdown();
            LoadWeeklyDataForSelectedMonth();
        }
    }

    private void PopulateYearDropdowns()
    {
        try
        {
            var years = GetAttendanceData()
                .Select(a => a.ServiceDate.Year)
                .Distinct()
                .OrderBy(y => y)
                .ToList();

            // Populate year dropdown for monthly chart
            ddlYearMonthly.DataSource = years;
            ddlYearMonthly.DataBind();

            // Select most recent year by default
            if (ddlYearMonthly.Items.Count > 0)
            {
                ddlYearMonthly.SelectedIndex = ddlYearMonthly.Items.Count - 1;
            }

            // Populate year dropdown for weekly chart
            ddlYearWeekly.DataSource = years;
            ddlYearWeekly.DataBind();

            // Select most recent year by default
            if (ddlYearWeekly.Items.Count > 0)
            {
                ddlYearWeekly.SelectedIndex = ddlYearWeekly.Items.Count - 1;
            }
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error populating year dropdowns: " + ex.Message + "');</script>");
        }
    }

    private void LoadMonthlyData()
    {
        try
        {
            // Get selected year or use current year if none selected
            int selectedYear = int.Parse(ddlYearMonthly.SelectedValue);

            var attendanceData = GetAttendanceData();

            // Group data by month and calculate totals for the selected year
            var monthlyData = attendanceData
                .Where(a => a.ServiceDate.Year == selectedYear)
                .GroupBy(a => a.ServiceDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(a => a.Total)
                })
                .OrderBy(x => x.Month)
                .ToList();

            // Prepare labels for all months (1-12)
            var allMonths = Enumerable.Range(1, 12)
                .Select(month => new DateTime(selectedYear, month, 1).ToString("MMMM"))
                .ToList();

            // Prepare data for all months (fill with 0 for months with no data)
            var allData = Enumerable.Range(1, 12)
                .Select(month => {
                    var monthData = monthlyData.FirstOrDefault(m => m.Month == month);
                    return monthData != null ? monthData.Total : 0;
                })
                .ToList();

            // Prepare chart data
            var chartData = new
            {
                labels = allMonths.ToArray(),
                data = allData.ToArray()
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
                // Parse selected month
                int month = int.Parse(ddlMonths.SelectedValue);
                int year = int.Parse(ddlYearWeekly.SelectedValue);

                var attendanceData = GetAttendanceData();

                // Filter for selected month and year
                var filteredData = attendanceData
                    .Where(a => a.ServiceDate.Year == year && a.ServiceDate.Month == month)
                    .ToList();

                // Calculate first day of the month
                DateTime firstDay = new DateTime(year, month, 1);

                // Calculate number of weeks in the month
                int daysInMonth = DateTime.DaysInMonth(year, month);
                DateTime lastDay = new DateTime(year, month, daysInMonth);

                // Get data for each day in the month
                var dailyData = Enumerable.Range(1, daysInMonth)
                    .Select(day => {
                        DateTime date = new DateTime(year, month, day);
                        var dayRecord = filteredData.FirstOrDefault(a => a.ServiceDate.Day == day);
                        return new
                        {
                            Date = date,
                            Total = dayRecord != null ? dayRecord.Total : 0,
                            WeekOfMonth = GetWeekOfMonth(date)
                        };
                    })
                    .ToList();

                // Group by week of month
                var weeklyData = dailyData
                    .GroupBy(d => d.WeekOfMonth)
                    .Select(g => new {
                        Week = g.Key,
                        Total = g.Sum(d => d.Total),
                        // Get range of days for label
                        FirstDay = g.Min(d => d.Date.Day),
                        LastDay = g.Max(d => d.Date.Day)
                    })
                    .OrderBy(w => w.Week)
                    .ToList();

                // Prepare chart data with informative labels
                var chartData = new
                {
                    labels = weeklyData.Select(w => string.Format("Week {0} (Days {1}-{2})", w.Week, w.FirstDay, w.LastDay)).ToArray(),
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

    // Event handler for yearly dropdown selection change (monthly chart)
    protected void ddlYearMonthly_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadMonthlyData();
    }

    // Event handler for yearly dropdown selection change (weekly chart)
    protected void ddlYearWeekly_SelectedIndexChanged(object sender, EventArgs e)
    {
        PopulateMonthsDropdown();
        LoadWeeklyDataForSelectedMonth();
    }

    // Helper method to get ISO-compliant week of month (1-5)
    private int GetWeekOfMonth(DateTime date)
    {
        DateTime firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        DateTime firstMonday = firstDayOfMonth.AddDays((DayOfWeek.Monday + 7 - firstDayOfMonth.DayOfWeek) % 7);

        if (date < firstMonday)
        {
            return 1;
        }

        return (date - firstMonday).Days / 7 + 2;
    }

    // Populate months dropdown for selecting a specific month
    private void PopulateMonthsDropdown()
    {
        try
        {
            int selectedYear = int.Parse(ddlYearWeekly.SelectedValue);

            var attendanceData = GetAttendanceData();

            // Get distinct months for the selected year
            var months = attendanceData
                .Where(a => a.ServiceDate.Year == selectedYear)
                .Select(a => a.ServiceDate.Month)
                .Distinct()
                .OrderBy(m => m)
                .Select(m => new
                {
                    Text = new DateTime(selectedYear, m, 1).ToString("MMMM"),
                    Value = m.ToString()
                })
                .ToList();

            ddlMonths.DataSource = months;
            ddlMonths.DataTextField = "Text";
            ddlMonths.DataValueField = "Value";
            ddlMonths.DataBind();

            // Select the most recent month by default
            if (ddlMonths.Items.Count > 0)
            {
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