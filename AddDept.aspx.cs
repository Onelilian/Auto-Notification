using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;

public partial class Staff_Addworker : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName, userName;
    int userId, staffCatId;
    int EdiWorkId;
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
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        if (!IsPostBack)
        {
            if (this.Page.Request["passid"] != null)
            {
                EdiWorkId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Departments
                          where i.DepartmentId == EdiWorkId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    txtfirstname.Text = Convert.ToString(su.DepartmentName);                    

                    txtfirstname.Enabled = false;     
                    
                    txtfirstname.CssClass = "form-control";

                    txtfirstname.BackColor = System.Drawing.Color.White;

                    SubmitButton.Text = "Edit";
                }
            }
        }

    }
    protected void getdata()
    {

    }
    
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            try
            {
                var chk = (from i in db.Departments
                           where i.DepartmentName == txtfirstname.Text
                           select i).SingleOrDefault();
                    if (chk == null)
                    {

                        Department dept = new Department();
                        dept.DepartmentName = txtfirstname.Text;
                        db.Departments.Add(dept);
                        db.SaveChanges();
                        string Message = "Record Added successfully";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/DeptList.aspx'</script>");
                    }
                    else
                    {
                        ErrPhMes.Text = "Department already exists.";
                        ErrPhMes.Focus();
                        //string Message = "Phone number already exists";
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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
            txtfirstname.Enabled = true;

        }
        else if (SubmitButton.Text == "Save")
        {
            if (this.Page.Request["passid"] != null)
            {
                EdiWorkId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Departments
                          where i.DepartmentId == EdiWorkId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    su.DepartmentName = txtfirstname.Text;
                    db.SaveChanges();
                    string Message = "Record successfully updated.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/DeptList.aspx';</script>");
                }

            }
        }
    }
}