using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Data;

public partial class MB_ReporService3 : System.Web.UI.Page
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

            InitializeWorkerReport(); // Add this line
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

            // Create a table for all months with their data
            DataTable dt = new DataTable();
            dt.Columns.Add("Month", typeof(string));
            dt.Columns.Add("Total", typeof(int));

            // Prepare labels for all months (1-12)
            List<string> allMonths = new List<string>();
            List<int> allData = new List<int>();

            for (int month = 1; month <= 12; month++)
            {
                string monthName = new DateTime(selectedYear, month, 1).ToString("MMMM");
                allMonths.Add(monthName);

                // Find data for this month or default to 0
                var monthData = attendanceData
                    .Where(a => a.ServiceDate.Year == selectedYear && a.ServiceDate.Month == month)
                    .ToList();

                int total = 0;
                if (monthData.Any())
                {
                    total = monthData.Sum(a => a.Total);
                }

                allData.Add(total);

                // Add to DataTable for GridView
                DataRow row = dt.NewRow();
                row["Month"] = monthName;
                row["Total"] = total;
                dt.Rows.Add(row);
            }

            // Bind data to GridView
            gvMonthlyData.DataSource = dt;
            gvMonthlyData.DataBind();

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

    private void PopulateMonthsDropdown()
    {
        try
        {
            int selectedYear = int.Parse(ddlYearWeekly.SelectedValue);

            // Create list for all 12 months
            List<MonthItem> allMonths = new List<MonthItem>();
            for (int month = 1; month <= 12; month++)
            {
                allMonths.Add(new MonthItem
                {
                    Text = new DateTime(selectedYear, month, 1).ToString("MMMM"),
                    Value = month.ToString()
                });
            }

            ddlMonths.DataSource = allMonths;
            ddlMonths.DataTextField = "Text";
            ddlMonths.DataValueField = "Value";
            ddlMonths.DataBind();

            // Select the current month by default
            string currentMonth = DateTime.Now.Month.ToString();
            if (ddlMonths.Items.FindByValue(currentMonth) != null)
            {
                ddlMonths.SelectedValue = currentMonth;
            }
            else if (ddlMonths.Items.Count > 0)
            {
                // If current month not available, select first month
                ddlMonths.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error populating months dropdown: " + ex.Message + "');</script>");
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

                // Calculate number of weeks in the month (based on ISO weeks)
                int daysInMonth = DateTime.DaysInMonth(year, month);

                // Get data for each day in the month
                List<DailyAttendance> dailyData = new List<DailyAttendance>();

                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(year, month, day);
                    var dayRecord = filteredData.FirstOrDefault(a => a.ServiceDate.Day == day);

                    DailyAttendance dailyAttendance = new DailyAttendance();
                    dailyAttendance.Date = date;
                    dailyAttendance.Total = dayRecord != null ? dayRecord.Total : 0;
                    dailyAttendance.WeekOfMonth = GetWeekOfMonth(date);

                    dailyData.Add(dailyAttendance);
                }

                // Group by week of month
                var weeklyData = new List<WeeklyAttendance>();

                var weekGroups = dailyData
                    .GroupBy(d => d.WeekOfMonth)
                    .OrderBy(g => g.Key);

                foreach (var group in weekGroups)
                {
                    WeeklyAttendance weekAttendance = new WeeklyAttendance();
                    weekAttendance.Week = group.Key;
                    weekAttendance.Total = group.Sum(d => d.Total);
                    weekAttendance.FirstDay = group.Min(d => d.Date.Day);
                    weekAttendance.LastDay = group.Max(d => d.Date.Day);

                    weeklyData.Add(weekAttendance);
                }

                // Prepare chart data with informative labels
                List<string> labels = new List<string>();
                List<int> data = new List<int>();

                foreach (var week in weeklyData)
                {
                    labels.Add(string.Format("Week {0} (Days {1}-{2})", week.Week, week.FirstDay, week.LastDay));
                    data.Add(week.Total);
                }

                // Prepare chart data
                var chartData = new
                {
                    labels = labels.ToArray(),
                    data = data.ToArray()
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

        // Calculate the first Monday of the month
        DayOfWeek firstDayOfWeek = firstDayOfMonth.DayOfWeek;
        int daysToAdd = ((int)DayOfWeek.Monday - (int)firstDayOfWeek + 7) % 7;
        DateTime firstMonday = firstDayOfMonth.AddDays(daysToAdd);

        if (date < firstMonday)
        {
            return 1; // First partial week
        }

        TimeSpan diff = date - firstMonday;
        return (diff.Days / 7) + 2; // +2 because first partial week is 1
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

    // Helper class for month dropdown
    private class MonthItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }

    // Helper class for daily attendance
    private class DailyAttendance
    {
        public DateTime Date { get; set; }
        public int Total { get; set; }
        public int WeekOfMonth { get; set; }
    }

    // Helper class for weekly attendance
    private class WeeklyAttendance
    {
        public int Week { get; set; }
        public int Total { get; set; }
        public int FirstDay { get; set; }
        public int LastDay { get; set; }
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
    // Add this to your existing code file (ReporService3.aspx.cs)
    private void LoadWorkerWeeklyReport()
    {
        try
        {
            if (ddlMonthsWorker.SelectedValue != null && !string.IsNullOrEmpty(ddlMonthsWorker.SelectedValue))
            {
                // Parse selected month and year
                int month = int.Parse(ddlMonthsWorker.SelectedValue);
                int year = int.Parse(ddlYearWorker.SelectedValue);

                var attendanceData = GetAttendanceData();

                // Filter for selected month and year
                var filteredData = attendanceData
                    .Where(a => a.ServiceDate.Year == year && a.ServiceDate.Month == month)
                    .ToList();

                // Calculate number of weeks in the month
                int daysInMonth = DateTime.DaysInMonth(year, month);

                // Get data for each day in the month
                List<DailyDetailedAttendance> dailyData = new List<DailyDetailedAttendance>();

                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(year, month, day);
                    var dayRecord = filteredData.FirstOrDefault(a => a.ServiceDate.Day == day);

                    DailyDetailedAttendance dailyAttendance = new DailyDetailedAttendance();
                    dailyAttendance.Date = date;
                    dailyAttendance.DayOfWeek = date.DayOfWeek.ToString();
                    dailyAttendance.WeekOfMonth = GetWeekOfMonth(date);

                    // Set values from record or default to 0
                    if (dayRecord != null)
                    {
                        dailyAttendance.NoChildren = dayRecord.NoChildren;
                        dailyAttendance.NoOfMen = dayRecord.NoOfMen;
                        dailyAttendance.NoOfWomen = dayRecord.NoOfWomen;
                        dailyAttendance.NoYouths = dayRecord.NoYouths;
                        dailyAttendance.Total = dayRecord.Total;
                    }
                    else
                    {
                        dailyAttendance.NoChildren = 0;
                        dailyAttendance.NoOfMen = 0;
                        dailyAttendance.NoOfWomen = 0;
                        dailyAttendance.NoYouths = 0;
                        dailyAttendance.Total = 0;
                    }

                    dailyData.Add(dailyAttendance);
                }

                // Group by week of month
                var weeklyGroupedData = dailyData
                    .GroupBy(d => d.WeekOfMonth)
                    .OrderBy(g => g.Key)
                    .ToList();

                // Create a DataTable to hold the data
                DataTable dt = new DataTable();
                dt.Columns.Add("Week", typeof(string));
                dt.Columns.Add("DateRange", typeof(string));
                dt.Columns.Add("NoChildren", typeof(int));
                dt.Columns.Add("NoOfWomen", typeof(int));
                dt.Columns.Add("NoOfMen", typeof(int));
                dt.Columns.Add("NoYouths", typeof(int));
                dt.Columns.Add("Total", typeof(int));
                dt.Columns.Add("IsWeekTotal", typeof(bool));

                // Populate the DataTable with summary data for each week
                foreach (var weekGroup in weeklyGroupedData)
                {
                    int weekNumber = weekGroup.Key;
                    var weekDays = weekGroup.OrderBy(d => d.Date).ToList();
                    string dateRange = string.Format("{0:MMM d} - {1:MMM d}", weekDays.First().Date, weekDays.Last().Date);

                    // Add a week total row only
                    DataRow totalRow = dt.NewRow();
                    totalRow["Week"] = "Week " + weekNumber;
                    totalRow["DateRange"] = dateRange;
                    totalRow["NoChildren"] = weekDays.Sum(d => d.NoChildren);
                    totalRow["NoOfWomen"] = weekDays.Sum(d => d.NoOfWomen);
                    totalRow["NoOfMen"] = weekDays.Sum(d => d.NoOfMen);
                    totalRow["NoYouths"] = weekDays.Sum(d => d.NoYouths);
                    totalRow["Total"] = weekDays.Sum(d => d.Total);
                    totalRow["IsWeekTotal"] = true;
                    dt.Rows.Add(totalRow);
                }

                // Add grand total row
                DataRow grandTotalRow = dt.NewRow();
                grandTotalRow["Week"] = "Month Total";
                grandTotalRow["DateRange"] = new DateTime(year, month, 1).ToString("MMMM yyyy");
                grandTotalRow["NoChildren"] = dailyData.Sum(d => d.NoChildren);
                grandTotalRow["NoOfWomen"] = dailyData.Sum(d => d.NoOfWomen);
                grandTotalRow["NoOfMen"] = dailyData.Sum(d => d.NoOfMen);
                grandTotalRow["NoYouths"] = dailyData.Sum(d => d.NoYouths);
                grandTotalRow["Total"] = dailyData.Sum(d => d.Total);
                grandTotalRow["IsWeekTotal"] = true;
                dt.Rows.Add(grandTotalRow);

                // Bind the DataTable to the GridView
                gvWorkerWeeklyReport.DataSource = dt;
                gvWorkerWeeklyReport.DataBind();
            }
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error loading worker weekly report: " + ex.Message + "');</script>");
        }
    }

    // Event handlers for Worker Report dropdowns
    protected void ddlYearWorker_SelectedIndexChanged(object sender, EventArgs e)
    {
        PopulateMonthsDropdownWorker();
        LoadWorkerWeeklyReport();
    }

    protected void ddlMonthsWorker_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadWorkerWeeklyReport();
    }

    private void PopulateMonthsDropdownWorker()
    {
        try
        {
            int selectedYear = int.Parse(ddlYearWorker.SelectedValue);

            // Create list for all 12 months
            List<MonthItem> allMonths = new List<MonthItem>();
            for (int month = 1; month <= 12; month++)
            {
                allMonths.Add(new MonthItem
                {
                    Text = new DateTime(selectedYear, month, 1).ToString("MMMM"),
                    Value = month.ToString()
                });
            }

            ddlMonthsWorker.DataSource = allMonths;
            ddlMonthsWorker.DataTextField = "Text";
            ddlMonthsWorker.DataValueField = "Value";
            ddlMonthsWorker.DataBind();

            // Select the current month by default
            string currentMonth = DateTime.Now.Month.ToString();
            if (ddlMonthsWorker.Items.FindByValue(currentMonth) != null)
            {
                ddlMonthsWorker.SelectedValue = currentMonth;
            }
            else if (ddlMonthsWorker.Items.Count > 0)
            {
                // If current month not available, select first month
                ddlMonthsWorker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            // Log error or display message
            Response.Write("<script>alert('Error populating months dropdown for worker report: " + ex.Message + "');</script>");
        }
    }

    // Add this method to your Page_Load
    private void InitializeWorkerReport()
    {
        if (!IsPostBack)
        {
            // Populate year dropdown for worker report
            ddlYearWorker.DataSource = GetAttendanceData()
                .Select(a => a.ServiceDate.Year)
                .Distinct()
                .OrderBy(y => y)
                .ToList();
            ddlYearWorker.DataBind();

            // Select most recent year by default
            if (ddlYearWorker.Items.Count > 0)
            {
                ddlYearWorker.SelectedIndex = ddlYearWorker.Items.Count - 1;
            }

            PopulateMonthsDropdownWorker();
            LoadWorkerWeeklyReport();
        }
    }

    // Add this class to your existing helper classes
    private class DailyDetailedAttendance : DailyAttendance
    {
        public string DayOfWeek { get; set; }
        public int NoChildren { get; set; }
        public int NoOfMen { get; set; }
        public int NoOfWomen { get; set; }
        public int NoYouths { get; set; }
    }
    // Add this method to your code-behind file
    protected void gvWorkerWeeklyReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Add bold styling to all total rows
            e.Row.Font.Bold = true;

            // Check if this is the grand total row
            if (e.Row.Cells[0].Text == "Month Total")
            {
                // Add class without removing existing ones
                e.Row.CssClass += " grand-total-row";
                e.Row.Style.Add("border-top", "2px solid #999");
                e.Row.Style.Add("border-bottom", "2px solid #999");
            }
            else
            {
                // Regular week total - add class without removing existing ones
                e.Row.CssClass += " week-total-row";
            }

            // Format numbers with commas
            for (int i = 2; i < e.Row.Cells.Count; i++)
            {
                if (!string.IsNullOrEmpty(e.Row.Cells[i].Text))
                {
                    int value;
                    if (int.TryParse(e.Row.Cells[i].Text, out value))
                    {
                        e.Row.Cells[i].Text = value.ToString("#,##0");
                    }
                }
            }
        }
    }
}