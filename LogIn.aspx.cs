using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

public partial class LogIn : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Register controls for event validation if needed
            ClientScript.RegisterForEventValidation(txtUsername.UniqueID);
            ClientScript.RegisterForEventValidation(txtPassword.UniqueID);
        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";

        HttpCookie cookie = new HttpCookie("logininfo");

        string username = txtUsername.Value;
        string password = txtPassword.Value;



        var chk = (from i in db.Staffs
                   where i.UserName == username
                   select i).ToList().SingleOrDefault();

        if (chk == null)
        {
            lblMessage.Text = "Incorrect username or password";
            lblMessage.Focus();
        }
        else
        {
            var chkpwd = (from i in db.Staffs
                          where i.Password == password
                          && i.UserName == username
                          select i).ToList().SingleOrDefault();
            if (chkpwd != null)
            {
                cookie.Values.Add("username", username);
                cookie.Values.Add("password", password);
                cookie.Values.Add("userID", chkpwd.StaffID.ToString());
                cookie.Values.Add("staffcatID", chkpwd.StaffCatID.ToString());
                cookie.Values.Add("FullName", chkpwd.FirstName + " " + chkpwd.LastName);
                cookie.Expires.AddDays(1);
                HttpContext.Current.Response.AppendCookie(cookie);
                if (chkpwd.StaffCatID == 1)
                {
                    Response.Redirect("/Default.aspx");
                }
                else if (chkpwd.StaffCatID == 2)
                {
                    Response.Redirect("/User/WorkerAttendance.aspx");
                }
                else if (chkpwd.StaffCatID == 3)
                {
                    Response.Redirect("/MB/PuntReport.aspx");
                }
            }
            else
            {
                lblMessage.Text = "Incorrect username or password";
                lblMessage.Focus();

            }

        }

    }
}

