using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;

public partial class Staff_AddStaff : System.Web.UI.Page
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

            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        if (!IsPostBack)
        {

            var intr = (from i in db.StaffCategories
                        select new
                        {
                            i.StaffCatID,
                            i.CategoryName
                        }).ToList();

            if (intr.Count() > 0)
            {
                ddlStaffCategories.DataSource = intr;
                ddlStaffCategories.DataValueField = "StaffCatID";
                ddlStaffCategories.DataTextField = "CategoryName";
                ddlStaffCategories.DataBind();
                ddlStaffCategories.Items.Insert(0, new ListItem("Select Staff Catergory", "0"));
            }
            getData();
        }
    }
    // dragging the data for the ddl
    protected void getData()
    {
        try
        {
            var rec = (from i in db.Staffs
                       orderby i.StaffID descending
                       select new
                       {
                           i.StaffID,
                           i.FirstName,
                           i.LastName,
                           i.PhoneNo,
                           i.UserName,
                           i.Gender,
                           i.Password
                       }).ToList();

            if (rec.Count() > 0)
            {
                lstRecord.DataSource = rec;
                lstRecord.DataBind();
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //MessageLabel.Text = string.Empty;
        var phoneNoPattern = new System.Text.RegularExpressions.Regex(@"^\d{11}$");

        try
        {
            // Validate phone number length
            if (!phoneNoPattern.IsMatch(txtPhoneNo.Text))
            {
                // Show error message
                ScriptManager.RegisterStartupScript(this, GetType(), "PhoneNoError", "document.getElementById('phoneNoError').style.display = 'block';", true);
                return; // Stop further execution
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "PhoneNoError", "document.getElementById('phoneNoError').style.display = 'none';", true);
            }

            // Validate customer interest selection
            if (ddlStaffCategories.SelectedValue == "0")
            {
                // Show error message
                ScriptManager.RegisterStartupScript(this, GetType(), "InterestError", "document.getElementById('interestError').style.display = 'block';", true);
                return; // Stop further execution
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "InterestError", "document.getElementById('interestError').style.display = 'none';", true);
            }

            // Proceed with inserting or updating customer data
            if (string.IsNullOrEmpty(hfStaffID.Value))
            {
                var chk = (from i in db.Staffs
                           where i.PhoneNo == txtPhoneNo.Text
                           select i).SingleOrDefault();

                if (chk == null)
                {

                    Staff staff = new Staff();
                    staff.FirstName = txtFirstName.Text;
                    staff.LastName = txtLastName.Text;
                    staff.UserName = txtUsername.Text;
                    staff.PhoneNo = txtPhoneNo.Text;
                    staff.Password = txtPassword.Text;
                    staff.Gender = ddlGender.SelectedValue;

                    staff.StaffCatID = Convert.ToInt32(ddlStaffCategories.SelectedValue);

                    db.Staffs.Add(staff);
                    db.SaveChanges();
                    string Message = "Record Add Successfully";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    getData();
                }
                else
                {
                    //MessageLabel.Text = "Phone number already exists.";
                    //MessageLabel.Focus();
                    string Message = "Phone number already exists";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");

                }
            }
            else
            {
                int staffId = Convert.ToInt32(hfStaffID.Value);

                var staff = (from i in db.Staffs
                             where i.StaffID == staffId
                             select i).SingleOrDefault();

                if (staff != null)
                {
                    staff.FirstName = txtFirstName.Text;
                    staff.LastName = txtLastName.Text;
                    staff.UserName = txtUsername.Text;
                    staff.PhoneNo = txtPhoneNo.Text;
                    staff.Password = txtPassword.Text;
                    staff.Gender = ddlGender.SelectedValue;
                    staff.StaffCatID = Convert.ToInt32(ddlStaffCategories.SelectedValue);
                    string Message = "Record Edited Successfully";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    db.SaveChanges();
                    getData();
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
    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Edt":
                string staffId = Convert.ToString(e.CommandArgument);
                //hfCustomer is a hidden modal
                hfStaffID.Value = staffId;
                //pulling the data fom the database
                int custumerID = Convert.ToInt32(staffId);
                var sf = (from i in db.Staffs
                          where i.StaffID == custumerID
                          select i).SingleOrDefault();
                if (sf != null)
                {
                    txtFirstName.Text = sf.FirstName;
                    txtLastName.Text = sf.LastName;
                    txtPhoneNo.Text = sf.PhoneNo;
                    txtUsername.Text = sf.UserName;
                    txtPassword.Text = sf.Password;
                    ddlGender.SelectedValue = sf.Gender;
                    //TextBox1.Text = ct.Request;
                    ddlStaffCategories.SelectedValue = Convert.ToString(sf.StaffCatID);
                }

                //Pop Up the Modal At this Point.
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#basicModal').modal('show');");
                sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
                break;
        }
    }


    protected void Unnamed_ServerClick(object sender, EventArgs e)
    {
        txtFirstName.Text = string.Empty;
        txtLastName.Text = string.Empty;
        txtPhoneNo.Text = string.Empty;
        //txtPassword.Text = string.Empty;
        txtUsername.Text = string.Empty;
        ddlStaffCategories.SelectedValue = "0";

        //Pop Up the Modal At this Point.
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@"<script language='javascript'>");
        sb.Append(@"$('#basicModal').modal('show');");
        sb.Append(@"</script>");
        ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
    }


}