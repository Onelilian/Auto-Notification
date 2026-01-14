using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

public partial class AddWorkerAttendance : System.Web.UI.Page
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
                ddlday.Enabled = false;
                txtServtime.Enabled = false;

                ddlday.CssClass = "form-control";
                txtServtime.CssClass = "form-control";

                ddlday.BackColor = System.Drawing.Color.White;
                txtServtime.BackColor = System.Drawing.Color.White;

                ddlday.Text = DateTime.UtcNow.AddHours(1).DayOfWeek.ToString();
                txtServtime.Text = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss"); // Only time in HH:mm:ss format
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }
    protected string getName(int? id)
    {
        string name = "";
        var re = (from i in db.Workers
                  where i.WorkerID == id
                  select i).SingleOrDefault();
        if (re != null)
        {
            if (!string.IsNullOrEmpty(re.FirstName) && !string.IsNullOrEmpty(re.OtherName) && !string.IsNullOrEmpty(re.LastName))
            {
                name = re.FirstName + " " + re.OtherName + " " + re.LastName;
            }
            else if (!string.IsNullOrEmpty(re.FirstName) && string.IsNullOrEmpty(re.OtherName) && !string.IsNullOrEmpty(re.LastName))
            {
                name = re.FirstName + " " + re.LastName;
            }
            else if (!string.IsNullOrEmpty(re.FirstName) && !string.IsNullOrEmpty(re.OtherName) && string.IsNullOrEmpty(re.LastName))
            {
                name = re.FirstName + " " + re.OtherName;
            }
            else if (string.IsNullOrEmpty(re.FirstName) && !string.IsNullOrEmpty(re.OtherName) && !string.IsNullOrEmpty(re.LastName))
            {
                name = re.LastName + " " + re.OtherName;
            }
        }
        return name;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int workernumber = Convert.ToInt32(hfSearchId.Value);
            // Find worker by worker number
            var chk = (from i in db.Workers
                   where i.WorkerID == workernumber
                   select new
                   {
                       i.WorkerID
                   }).SingleOrDefault();

        string ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        var chk2 = (from i in db.WorkerAttendances
                    join wok in db.Workers on i.WorkerID equals wok.WorkerID
                    where i.ServiceDate == ServiceDate && wok.WorkerID == workernumber
                    select i).SingleOrDefault();
        if (chk2 != null)
        {
            string Message = "Work Has Already Clocked in";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
        else
        {
            if (chk != null)
            {

                // Create and populate attendance record
                WorkerAttendance attendance = new WorkerAttendance
                {
                    WorkerID = chk.WorkerID,
                    ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd"), // Format date-time as needed
                    ServiceDay = DateTime.UtcNow.AddHours(1).DayOfWeek.ToString(),
                    TimeIn = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss") // Only time in HH:mm:ss format

                };

                // Add attendance record to the database and save
                db.WorkerAttendances.Add(attendance);
                db.SaveChanges();
                string Message = "Work has successfully clocked in..";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkerAttendances.aspx';</script>");
            }
            else
            {
                // Alert invalid worker number
                string Message = "Invalid user number";
                Response.Write("<script language='javascript'>alert('" + Message + "');</script>");
            }
        }

    }
}