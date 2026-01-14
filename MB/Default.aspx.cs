using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MB_Default : Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName;
    int userId, staffCatId;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];

    public int Week1 = 0, Week2 = 0, Week3 = 0, Week4 = 0, Week5 = 0, Week6 = 0;
    public string[] WeekLabels = new string[6];
    public int Month1 = 0, Month2 = 0, Month3 = 0, Month4 = 0, Month5 = 0, Month6 = 0, Month7 = 0, Month8 = 0, Month9 = 0, Month10 = 0, Month11 = 0, Month12 = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            staffName = user.Values["FullName"];
            if (user.Values["StaffCatID"] != null)
                staffCatId = Convert.ToInt32(user.Values["StaffCatID"]);
            if (user.Values["UserId"] != null)
                userId = Convert.ToInt32(user.Values["UserId"]);

            if (!IsPostBack)
            {
                // Populate Year Dropdown
                PopulateYearDropdown();

                int totalCustomers = db.Customers.Count();
                if (totalCustomers > 0)
                {
                    totalCustomer.InnerText = totalCustomers.ToString();
                }

                DateTime daily = DateTime.Today;
                int totSMS = (from c in db.Messages
                              select c).ToList().Count();
                if (totSMS > 0)
                    TotalSMS.InnerText = totSMS.ToString();

                int newCustomer = db.Customers.Count(c => c.DateAdded >= daily);
                NewCustomer.InnerText = newCustomer.ToString();

                // Get customer data for the selected year (default to current year)
                int yearValue = Convert.ToInt32(ddlYear.SelectedValue);
                getCust(yearValue);

                // Populate Weekly Year Dropdown
                ddlYearWeekly.DataSource = ddlYear.Items;
                ddlYearWeekly.DataBind();
                ddlYearWeekly.SelectedValue = DateTime.UtcNow.AddHours(1).Year.ToString();

                // Set default month to current month
                ddlMonth.SelectedValue = DateTime.UtcNow.AddHours(1).Month.ToString();

                // Get weekly data for selected year and month
                int weeklyYearValue = Convert.ToInt32(ddlYearWeekly.SelectedValue);
                int monthValue = Convert.ToInt32(ddlMonth.SelectedValue);
                GetWeeklyCustomerData(weeklyYearValue, monthValue);
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }

    protected void PopulateYearDropdown()
    {
        // Get distinct years from the database
        var years = db.Customers
                     .Select(c => c.Year)
                     .Distinct()
                     .OrderByDescending(y => y)
                     .ToList();

        // Add current year if not in database
        int currentYear = DateTime.UtcNow.AddHours(1).Year;
        if (!years.Contains(currentYear))
        {
            years.Insert(0, currentYear);
        }

        // Bind to dropdown
        ddlYear.DataSource = years;
        ddlYear.DataBind();

        // Set current year as default selected
        ddlYear.SelectedValue = currentYear.ToString();
    }

    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the selected year
        int selectedYear = Convert.ToInt32(ddlYear.SelectedValue);

        // Update the chart data for the selected year
        getCust(selectedYear);

        // Update the chart year label
        yearLabel.InnerText = selectedYear.ToString();
    }

    protected void getCust(int year)
    {
        // Reset month values
        Month1 = 0; Month2 = 0; Month3 = 0; Month4 = 0; Month5 = 0; Month6 = 0;
        Month7 = 0; Month8 = 0; Month9 = 0; Month10 = 0; Month11 = 0; Month12 = 0;

        //Jan. Customers
        var janCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 1
                       select i).ToList().Count();

        if (janCust > 0)
        {
            Month1 = janCust;
        }

        //Feb. Customers
        var FebCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 2
                       select i).ToList().Count();

        if (FebCust > 0)
        {
            Month2 = FebCust;
        }

        //Mar. Customers
        var Marcust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 3
                       select i).ToList().Count();

        if (Marcust > 0)
        {
            Month3 = Marcust;
        }

        //April. Customers
        var AprCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 4
                       select i).ToList().Count();

        if (AprCust > 0)
        {
            Month4 = AprCust;
        }

        //May. Customers
        var MayCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 5
                       select i).ToList().Count();

        if (MayCust > 0)
        {
            Month5 = MayCust;
        }

        //Jun. Customers
        var junCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 6
                       select i).ToList().Count();

        if (junCust > 0)
        {
            Month6 = junCust;
        }

        //Jul. Customers
        var julCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 7
                       select i).ToList().Count();

        if (julCust > 0)
        {
            Month7 = julCust;
        }

        //Aug. Customers
        var augCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 8
                       select i).ToList().Count();

        if (augCust > 0)
        {
            Month8 = augCust;
        }

        //Sep. Customers
        var SepCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 9
                       select i).ToList().Count();

        if (SepCust > 0)
        {
            Month9 = SepCust;
        }

        //Oct. Customers
        var OctCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 10
                       select i).ToList().Count();

        if (OctCust > 0)
        {
            Month10 = OctCust;
        }

        //Nov. Customers
        var NovCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 11
                       select i).ToList().Count();

        if (NovCust > 0)
        {
            Month11 = NovCust;
        }

        //Dec. Customers
        var decCust = (from i in db.Customers
                       where i.Year == year
                       && i.Month == 12
                       select i).ToList().Count();

        if (decCust > 0)
        {
            Month12 = decCust;
        }

        // Make sure the page updates the chart
        ScriptManager.RegisterStartupScript(this, this.GetType(), "updateChart",
            "updateChartData([" + Month1 + "," + Month2 + "," + Month3 + "," + Month4 + "," +
            Month5 + "," + Month6 + "," + Month7 + "," + Month8 + "," + Month9 + "," +
            Month10 + "," + Month11 + "," + Month12 + "]);", true);
    }

    protected void ddlYearWeekly_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the selected year and month
        int selectedYear = Convert.ToInt32(ddlYearWeekly.SelectedValue);
        int selectedMonth = Convert.ToInt32(ddlMonth.SelectedValue);

        // Update the chart data for the selected year and month
        GetWeeklyCustomerData(selectedYear, selectedMonth);
    }

    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the selected year and month
        int selectedYear = Convert.ToInt32(ddlYearWeekly.SelectedValue);
        int selectedMonth = Convert.ToInt32(ddlMonth.SelectedValue);

        // Update the chart data for the selected year and month
        GetWeeklyCustomerData(selectedYear, selectedMonth);
    }

    protected void GetWeeklyCustomerData(int year, int month)
    {
        // Reset week values
        Week1 = 0; Week2 = 0; Week3 = 0; Week4 = 0; Week5 = 0; Week6 = 0;

        // Initialize labels array
        for (int i = 0; i < WeekLabels.Length; i++)
        {
            WeekLabels[i] = string.Empty;
        }

        // Calculate dates for each week of the month
        DateTime firstDayOfMonth = new DateTime(year, month, 1);

        // Generate the week date ranges and labels
        List<Tuple<DateTime, DateTime>> weekRanges = new List<Tuple<DateTime, DateTime>>();
        GenerateWeekRanges(firstDayOfMonth, weekRanges);

        // Get data for each week
        for (int i = 0; i < weekRanges.Count; i++)
        {
            var startDate = weekRanges[i].Item1;
            var endDate = weekRanges[i].Item2;

            // Skip empty ranges
            if (startDate == DateTime.MinValue)
                continue;

            var weekCount = (from c in db.Customers
                             where c.DateAdded >= startDate && c.DateAdded <= endDate
                             select c).Count();

            // Assign count to appropriate week
            switch (i)
            {
                case 0: Week1 = weekCount; break;
                case 1: Week2 = weekCount; break;
                case 2: Week3 = weekCount; break;
                case 3: Week4 = weekCount; break;
                case 4: Week5 = weekCount; break;
                case 5: Week6 = weekCount; break;
            }

            // Create label for the week (e.g., "Jan 1-7")
            string monthAbbr = startDate.ToString("MMM");
            string label = string.Format("{0} {1}-{2}",
                monthAbbr,
                startDate.Day,
                endDate.Day);
            WeekLabels[i] = label;
        }

        // Register the script to update the weekly chart
        string weekLabelsJson = "['" + string.Join("','", WeekLabels) + "']";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "updateWeeklyChart",
            "updateWeeklyChartData(" +
            "[" + Week1 + "," + Week2 + "," + Week3 + "," + Week4 + "," + Week5 + "," + Week6 + "], " +
            weekLabelsJson + ");", true);
    }

    private void GenerateWeekRanges(DateTime firstDayOfMonth, List<Tuple<DateTime, DateTime>> weekRanges)
    {
        DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        DateTime currentDay = firstDayOfMonth;

        // Create up to 6 week ranges that cover the entire month
        while (currentDay <= lastDayOfMonth)
        {
            DateTime weekStart = currentDay;
            // Week ends 6 days later or on the last day of month, whichever comes first
            DateTime weekEnd = weekStart.AddDays(6) < lastDayOfMonth ? weekStart.AddDays(6) : lastDayOfMonth;

            weekRanges.Add(new Tuple<DateTime, DateTime>(weekStart, weekEnd));

            // Move to next week
            currentDay = weekEnd.AddDays(1);

            // Limit to 6 weeks maximum
            if (weekRanges.Count >= 6)
                break;
        }

        // If we have fewer than 6 weeks, fill the rest with empty ranges
        while (weekRanges.Count < 6)
        {
            weekRanges.Add(new Tuple<DateTime, DateTime>(DateTime.MinValue, DateTime.MinValue));
        }
    }
}