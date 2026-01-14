using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

public partial class ServiceAttd : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName, userName;
    int userId, staffCatId;
    int servattId;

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


            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
            lblMessage3.Text = "";
            lblMessage3.Focus();
        }
        if (!IsPostBack)
        {
            if (this.Page.Request["passid"] != null)
            {
                servattId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.ServiceAttendances
                          where i.ServiceAttendanceID == servattId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    txtNofChildren.Value = Convert.ToString(su.NoChildren);
                    txtNofMen.Value = Convert.ToString(su.NoOfMen);
                    txtNofWomen.Value = Convert.ToString(su.NoOfWomen);
                    txtServiceDate.Text = Convert.ToDateTime(su.ServiceDate).ToString("yyyy-MM-dd");
                    txtNofYouths.Value = Convert.ToString(su.NoYouths);

                    txtNofMen.Attributes.Remove("readonly");
                    txtNofWomen.Attributes.Remove("readonly");
                    txtNofYouths.Attributes.Remove("readonly");
                    txtNofChildren.Attributes.Remove("readonly");

                    txtServiceDate.Enabled = false;
                    txtNofYouths.Disabled = true;
                    txtNofChildren.Disabled = true;
                    txtNofWomen.Disabled = true;
                    txtNofMen.Disabled = true;

                    SubmitButton.Text = "Edit";
                }
            }
        }
    }
    protected void getData()
    {
    }
    protected void btn_SubmitClick(object sender, EventArgs e)
    {
        var NumberPattern = new System.Text.RegularExpressions.Regex(@"^\d+$");
        if (!NumberPattern.IsMatch(txtNofMen.Value))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "NofMenError", "document.getElementById('NofMenError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "NofMenError", "document.getElementById('NofMenError').style.display = 'none';", true);
        }
        if (!NumberPattern.IsMatch(txtNofChildren.Value))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "NofChildrenError", "document.getElementById('NofChildrenError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "NofChildrenError", "document.getElementById('NofChildrenError').style.display = 'none';", true);
        }
        if (!NumberPattern.IsMatch(txtNofWomen.Value))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "NofWomenError", "document.getElementById('NofWomenError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "NofWomenError", "document.getElementById('NofWomenError').style.display = 'none';", true);
        }
        if (!NumberPattern.IsMatch(txtNofYouths.Value))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "NofYouthsError", "document.getElementById('NofYouthsError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "NofYouthsError", "document.getElementById('NofYouthsError').style.display = 'none';", true);
        }
        //lblMessage3.Text = "";
        //lblMessage3.Focus();
        if (SubmitButton.Text == "Submit")
        {
            try
            {
                if (txtServiceDate.Text == "")
                {
                    ErrServiceDate.Text = "*select a service date";
                    ErrServiceDate.Focus();
                }
                else
                {
                    if (string.IsNullOrEmpty(serviceId.Value))
                    {
                        ServiceAttendance serv = new ServiceAttendance();
                        serv.ServiceDate = Convert.ToDateTime(txtServiceDate.Text);
                        serv.ServiceDay = Convert.ToDateTime(txtServiceDate.Text).DayOfWeek.ToString();
                        if (!string.IsNullOrEmpty(txtNofMen.Value))
                            serv.NoOfMen = Convert.ToInt32(txtNofMen.Value);
                        if (!string.IsNullOrEmpty(txtNofWomen.Value))
                            serv.NoOfWomen = Convert.ToInt32(txtNofWomen.Value);
                        if (!string.IsNullOrEmpty(txtNofYouths.Value))
                            serv.NoYouths = Convert.ToInt32(txtNofYouths.Value);
                        if (!string.IsNullOrEmpty(txtNofChildren.Value))
                            serv.NoChildren = Convert.ToInt32(txtNofChildren.Value);
                        serv.Total = Convert.ToInt32(serv.NoChildren + serv.NoOfMen + serv.NoOfWomen + serv.NoYouths);
                        serv.CountedBy = userName;
                        serv.CreatedDate = DateTime.UtcNow.AddHours(1);
                        serv.CreatedBy = userName;
                        DateTime servicedate = Convert.ToDateTime(txtServiceDate.Text);

                        var chk = (from i in db.ServiceAttendances
                                   where i.ServiceDate == servicedate
                                   select i).SingleOrDefault();
                        if (chk != null)
                        {
                            string Messages = "Record with this date already exist";
                            Response.Write("<script language='javascript'>window.alert('" + Messages + "');</script>");
                        }
                        else
                        {
                            if (serv.Total > 0)
                            {
                                db.ServiceAttendances.Add(serv);
                                db.SaveChanges();
                                string Message = "Service Information successfully added";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>;window.location='ServiceAttd'");
                            }
                            else
                            {
                                string Messages = "Number of People not Recorded";
                                Response.Write("<script language='javascript'>window.alert('" + Messages + "')</script>");
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("Object reference"))
                {
                    string Message = "Please fill all required fields";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('" + ex.Message + "');</script>");
                }
            }
        }

        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtServiceDate.Enabled = false;
            txtNofYouths.Disabled = false;
            txtNofChildren.Disabled = false;
            txtNofWomen.Disabled = false;
            txtNofMen.Disabled = false;
        }
        else if (SubmitButton.Text == "Save")
        {
            if (this.Page.Request["passid"] != null)
            {
                servattId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.ServiceAttendances
                          where i.ServiceAttendanceID == servattId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    su.ServiceDate = Convert.ToDateTime(txtServiceDate.Text);
                    su.ServiceDay = Convert.ToDateTime(txtServiceDate.Text).DayOfWeek.ToString();
                    if (!string.IsNullOrEmpty(txtNofMen.Value))
                        su.NoOfMen = Convert.ToInt32(txtNofMen.Value);
                    if (!string.IsNullOrEmpty(txtNofWomen.Value))
                        su.NoOfWomen = Convert.ToInt32(txtNofWomen.Value);
                    if (!string.IsNullOrEmpty(txtNofYouths.Value))
                        su.NoYouths = Convert.ToInt32(txtNofYouths.Value);
                    if (!string.IsNullOrEmpty(txtNofChildren.Value))
                        su.NoChildren = Convert.ToInt32(txtNofChildren.Value);
                    su.Total = Convert.ToInt32(su.NoChildren + su.NoOfMen + su.NoOfWomen + su.NoYouths);

                    if (su.Total > 0)
                    {
                        db.SaveChanges();
                        string Message = "Record successfully updated.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ServiceAttdlist.aspx';</script>");
                    }
                    else
                    {
                        string Messages = "Number of People not Recorded";
                        Response.Write("<script language='javascript'>window.alert('" + Messages + "')</script>");
                    }

                }
            }
        }
    }

    protected void txt_TextChanged(object sender, EventArgs e)
    {
        int noChildren = 0, noMen = 0, noWomen = 0, noYouth = 0;
        if (!string.IsNullOrEmpty(txtNofChildren.Value))
            noChildren = Convert.ToInt32(txtNofChildren.Value);
        if (!string.IsNullOrEmpty(txtNofMen.Value))
            noMen = Convert.ToInt32(txtNofMen.Value);
        if (!string.IsNullOrEmpty(txtNofWomen.Value))
            noWomen = Convert.ToInt32(txtNofWomen.Value);
        if (!string.IsNullOrEmpty(txtNofYouths.Value))
            noYouth = Convert.ToInt32(txtNofYouths.Value);

        int sumTotal = 0;

        sumTotal = noChildren + noMen + noWomen + noYouth;

        txtTotal.Text = Convert.ToString(sumTotal);
    }
}