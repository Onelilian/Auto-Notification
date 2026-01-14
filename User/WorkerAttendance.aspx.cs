using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User_WorkerAttendance : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffname;
    int userID, staffCatID;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            staffname = user.Values["FullName"];
            if (user.Values["StaffCatID"] != null)
                staffCatID = Convert.ToInt32(user.Values["StaffCatID"]);
            if (user.Values["UserId"] != null)
                userID = Convert.ToInt32(user.Values["UserId"]);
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
        string name = "";
        string date = "";
        string workerNo = txtWorkerNumber.Text;
        // Find worker by worker number
        //var chk1 = (from i in db.WorkerAttendances
        //            from k in db.Workers
        //          // join wok in db.WorkerAttendances on i.WorkerID equals wok.WorkerID
        //           where k.WorkerNumber == workerNo &&
        //           i.WorkerID == k.WorkerID && 
        //           i.ServiceDate == DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd")
        //            select new
        //           {
        //               i.WorkerID,
        //               k.WorkerNumber,
        //               i.TimeIn
        //           }).SingleOrDefault();
        var chk = (from i in db.Workers
                   where i.WorkerNumber == workerNo
                   select new
                   {
                       i.WorkerID,
                       i.FirstName,
                       i.LastName
                   }).SingleOrDefault();

        string ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        var chk2 = (from i in db.WorkerAttendances
                   // join wok in db.Workers on i.WorkerID equals wok.WorkerID
                    where i.ServiceDate == ServiceDate && 
                    i.WorkerID == chk.WorkerID
                    select i).SingleOrDefault();
        if (chk2 != null)
        {
            
            //string date = "";

            name = chk.FirstName+" "+chk.LastName;
            date = chk2.TimeIn.ToString(); 

            string Message = "Worker Has Already Clocked in";
            Response.Write("<script language='javascript'>window.alert('"+name +" " + Message +" "+ date+ "');</script>");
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
                 //string name = "";


                name = chk.FirstName + " " + chk.LastName;
                

                // Add attendance record to the database and save
                db.WorkerAttendances.Add(attendance);
                db.SaveChanges();
                date = attendance.TimeIn.ToString();// chk2.TimeIn.ToString();
                string Message = "Worker has successfully clocked in.";
                Response.Write("<script language='javascript'>window.alert('" + name + " " + Message + " " + date + "');window.location='/User/WorkerAttendance.aspx';</script>");
            }
            else
            {
                // Alert invalid worker number
                string Message = "Invalid Woker number";
                Response.Write("<script language='javascript'>alert('" + Message + "');</script>");
            }
        }

    }
}