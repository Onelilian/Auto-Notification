using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Data.Entity.SqlServer;
using System.Text;
public partial class MB_PuntReport : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName, userName;
    int userId, staffCatId;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];
    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            staffName = user.Values["FullName"];
            userName = user.Values["username"];
            if (user.Values["StaffCatID"] != null)
                staffCatId = Convert.ToInt32(user.Values["StaffCatID"]);
            if (user.Values["UserId"] != null)
                userId = Convert.ToInt32(user.Values["UserId"]);
            if (!IsPostBack)
            {
                getworkerdata();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }

    public class AttendanceStats
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int Early { get; set; }
        public int Punctual { get; set; }
        public int Late { get; set; }
        public int TotalWorkers { get; set; }
    }

    protected void getworkerdata()
    {
        string earlyThreshold = "08:00:00";
        string currentDate = DateTime.Today.ToString("yyyy-MM-dd");

        if (!string.IsNullOrEmpty(txtFromDate.Value))
        {
            currentDate = txtFromDate.Value;
        }

        // First get all departments
        var allDepartments = (from d in db.Departments
                              select new
                              {
                                  d.DepartmentId,
                                  d.DepartmentName
                              }).ToList();

        // Then get attendance data
        var rec = (from i in db.WorkerAttendances
                   join w in db.Workers on i.WorkerID equals w.WorkerID
                   join d in db.Departments on w.DepartmentId equals d.DepartmentId
                   where i.ServiceDate.Substring(0, 10) == currentDate
                   orderby d.DepartmentName ascending, i.WorkerAttendanceID descending
                   select new
                   {
                       i.WorkerID,
                       ServiceDateTime = i.ServiceDate,
                       TimeInString = i.TimeIn,
                       w.DepartmentId,
                       d.DepartmentName
                   }).ToList();

        // Create stats for all departments
        var departmentStats = allDepartments.Select(dept =>
        {
            var deptAttendance = rec.Where(r => r.DepartmentId == dept.DepartmentId)
                .Select(r =>
                {
                    TimeSpan parsedTime;
                    bool isValidTime = TimeSpan.TryParse(r.TimeInString, out parsedTime);
                    return new
                    {
                        TimeIn = isValidTime ? parsedTime : TimeSpan.Zero,
                        IsValidTime = isValidTime
                    };
                })
                .Where(r => r.IsValidTime)
                .ToList();

            return new AttendanceStats
            {
                DepartmentId = dept.DepartmentId,
                DepartmentName = dept.DepartmentName,
                Early = deptAttendance.Count(w => string.Compare(w.TimeIn.ToString(@"hh\:mm\:ss"), earlyThreshold) <= 0),
                Late = deptAttendance.Count(w => string.Compare(w.TimeIn.ToString(@"hh\:mm\:ss"), earlyThreshold) > 0),
                TotalWorkers = deptAttendance.Count
            };
        }).ToList();

        // Bind to ListView
        AttendanceListView.DataSource = departmentStats;
        AttendanceListView.DataBind();

        // Populate dropdown
        ddlDepartment.DataSource = departmentStats;
        ddlDepartment.DataTextField = "DepartmentName";
        ddlDepartment.DataValueField = "DepartmentId";
        ddlDepartment.DataBind();

        // Create JavaScript array
        var jsArray = new StringBuilder();
        jsArray.Append("var departmentData = [");

        foreach (var dept in departmentStats)
        {
            jsArray.AppendFormat(
                "{{DepartmentId:{0},DepartmentName:'{1}',Early:{2},Late:{3},TotalWorkers:{4}}},",
                dept.DepartmentId,
                dept.DepartmentName.Replace("'", "\\'"), // Escape single quotes
                dept.Early,
                dept.Late,
                dept.TotalWorkers
            );
        }

        if (departmentStats.Count > 0)
        {
            jsArray.Length--; // Remove last comma
        }
        jsArray.Append("];");

        // Register the script
        ClientScript.RegisterStartupScript(this.GetType(), "DepartmentData",
            jsArray.ToString() + " initializeChart(departmentData); initializeTotalAttendanceChart(departmentData);", true);
    }

    protected void btnLoadData_Click(object sender, EventArgs e)
    {
        string earlyThreshold = "08:00:00";
        string currentDate = DateTime.Today.ToString("yyyy-MM-dd");

        if (!string.IsNullOrEmpty(txtFromDate.Value))
        {
            currentDate = txtFromDate.Value;
        }

        // First get all departments
        var allDepartments = (from d in db.Departments
                              select new
                              {
                                  d.DepartmentId,
                                  d.DepartmentName
                              }).ToList();

        // Then get attendance data
        var rec = (from i in db.WorkerAttendances
                   join w in db.Workers on i.WorkerID equals w.WorkerID
                   join d in db.Departments on w.DepartmentId equals d.DepartmentId
                   where i.ServiceDate.Substring(0, 10) == currentDate
                   orderby d.DepartmentName ascending, i.WorkerAttendanceID descending
                   select new
                   {
                       i.WorkerID,
                       ServiceDateTime = i.ServiceDate,
                       TimeInString = i.TimeIn,
                       w.DepartmentId,
                       d.DepartmentName
                   }).ToList();

        // Create stats for all departments
        var departmentStats = allDepartments.Select(dept =>
        {
            var deptAttendance = rec.Where(r => r.DepartmentId == dept.DepartmentId)
                .Select(r =>
                {
                    TimeSpan parsedTime;
                    bool isValidTime = TimeSpan.TryParse(r.TimeInString, out parsedTime);
                    return new
                    {
                        TimeIn = isValidTime ? parsedTime : TimeSpan.Zero,
                        IsValidTime = isValidTime
                    };
                })
                .Where(r => r.IsValidTime)
                .ToList();

            return new AttendanceStats
            {
                DepartmentId = dept.DepartmentId,
                DepartmentName = dept.DepartmentName,
                Early = deptAttendance.Count(w => string.Compare(w.TimeIn.ToString(@"hh\:mm\:ss"), earlyThreshold) <= 0),
                Late = deptAttendance.Count(w => string.Compare(w.TimeIn.ToString(@"hh\:mm\:ss"), earlyThreshold) > 0),
                TotalWorkers = deptAttendance.Count
            };
        }).ToList();

        // Bind to ListView
        AttendanceListView.DataSource = departmentStats;
        AttendanceListView.DataBind();

        // Populate dropdown
        ddlDepartment.DataSource = departmentStats;
        ddlDepartment.DataTextField = "DepartmentName";
        ddlDepartment.DataValueField = "DepartmentId";
        ddlDepartment.DataBind();

        // Create JavaScript array
        var jsArray = new StringBuilder();
        jsArray.Append("var departmentData = [");

        foreach (var dept in departmentStats)
        {
            jsArray.AppendFormat(
                "{{DepartmentId:{0},DepartmentName:'{1}',Early:{2},Late:{3},TotalWorkers:{4}}},",
                dept.DepartmentId,
                dept.DepartmentName.Replace("'", "\\'"), // Escape single quotes
                dept.Early,
                dept.Late,
                dept.TotalWorkers
            );
        }

        if (departmentStats.Count > 0)
        {
            jsArray.Length--; // Remove last comma
        }
        jsArray.Append("];");

        // Include the date in the chart titles for better context
        string dateForTitle = DateTime.Parse(currentDate).ToString("MMM d, yyyy");

        // Register the script with date information
        ClientScript.RegisterStartupScript(this.GetType(), "DepartmentData",
            jsArray.ToString() +
            "document.getElementById('attendanceChart').setAttribute('data-date', '" + dateForTitle + "');" +
            "document.getElementById('totalAttendanceChart').setAttribute('data-date', '" + dateForTitle + "');" +
            "initializeChart(departmentData); initializeTotalAttendanceChart(departmentData);", true);
    }
}