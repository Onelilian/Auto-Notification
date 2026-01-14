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
            binddata();
            if (this.Page.Request["passid"] != null)
            {
                EdiWorkId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Workers
                          where i.WorkerID == EdiWorkId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    txtfirstname.Text = Convert.ToString(su.FirstName);
                    txtSecondname.Text = Convert.ToString(su.LastName);
                    txtOtherNames.Text = Convert.ToString(su.OtherName);
                    if (su.DOB != null)
                        txtWorkerDate.Text = Convert.ToDateTime(su.DOB).ToString("yyyy-MM-dd");
                    txtNumber.Text = Convert.ToString(su.PhoneNumber);
                    txtSpouseNumber.Text = Convert.ToString(su.SpouseMobileNo);
                    txtSpouseName.Text = Convert.ToString(su.SpouseName);
                    txtAddress.Text = Convert.ToString(su.Address);
                    ddlDepartment.SelectedValue = Convert.ToString(su.DepartmentId);
                    ddlMaritalStatus.SelectedValue = su.MaritalStatus;

                    txtfirstname.Enabled = false;
                    txtSecondname.Enabled = false;
                    txtOtherNames.Enabled = false;
                    txtWorkerDate.Enabled = false;
                    txtSpouseNumber.Enabled = false;
                    txtSpouseName.Enabled = false;
                    txtAddress.Enabled = false;
                    txtNumber.Enabled = false;
                    ddlMaritalStatus.Enabled = false;
                    ddlDepartment.Enabled = false;
                    ddlGender.Enabled = false;

                    ddlMaritalStatus.CssClass = "form-control";
                    ddlDepartment.CssClass = "form-control";
                    ddlGender.CssClass = "form-control";
                    txtfirstname.CssClass = "form-control";
                    txtSecondname.CssClass = "form-control";
                    txtOtherNames.CssClass = "form-control";
                    txtWorkerDate.CssClass = "form-control";
                    txtSpouseNumber.CssClass = "form-control";
                    txtSpouseName.CssClass = "form-control";
                    txtAddress.CssClass = "form-control";
                    txtNumber.CssClass = "form-control";

                    ddlMaritalStatus.BackColor = System.Drawing.Color.White;
                    ddlGender.BackColor = System.Drawing.Color.White;
                    ddlDepartment.BackColor = System.Drawing.Color.White;
                    txtfirstname.BackColor = System.Drawing.Color.White;
                    txtSecondname.BackColor = System.Drawing.Color.White;
                    txtOtherNames.BackColor = System.Drawing.Color.White;
                    txtWorkerDate.BackColor = System.Drawing.Color.White;
                    txtSpouseNumber.BackColor = System.Drawing.Color.White;
                    txtSpouseName.BackColor = System.Drawing.Color.White;
                    txtAddress.BackColor = System.Drawing.Color.White;
                    txtNumber.BackColor = System.Drawing.Color.White;

                    SubmitButton.Text = "Edit";
                }
            }
        }

    }
    protected void getdata()
    {

    }
    protected void binddata()
    {
        var lstrec = (from i in db.Departments
                      orderby i.DepartmentId ascending
                      select new
                      {
                          i.DepartmentId,
                          i.DepartmentName
                      }).ToList();
        if (lstrec.Count() > 0)
        {
            ddlDepartment.DataSource = lstrec;
            ddlDepartment.DataTextField = "DepartmentName";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, "Select Department Category");
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        var phoneNoPattern = new System.Text.RegularExpressions.Regex(@"^0[789][01]\d{8}$");
        var NamePattern = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z'-]+$");
        var SpouseNamePattern = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z'-]+$");


        if (!NamePattern.IsMatch(txtfirstname.Text))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "txtSurnameError", "document.getElementById('txtSurnameError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "txtSurnameError", "document.getElementById('txtSurnameError').style.display = 'none';", true);
        }
        if (!NamePattern.IsMatch(txtSecondname.Text))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "txtFirstError", "document.getElementById('txtFirstError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "txtFirstError", "document.getElementById('txtFirstError').style.display = 'none';", true);
        }
        if (txtOtherNames.Text == null)
        {
            if (!NamePattern.IsMatch(txtOtherNames.Text))
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "txtLastError", "document.getElementById('txtLastError').style.display = 'block';", true);
                return;
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "txtLastError", "document.getElementById('txtLastError').style.display = 'none';", true);
            }
        }
        if (ddlMaritalStatus.SelectedValue == "Married")
        {
            if (!SpouseNamePattern.IsMatch(txtSpouseName.Text))
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "txtSpouseNameError", "document.getElementById('txtSpouseNameError').style.display = 'block';", true);
                return;
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "txtSpouseNameError", "document.getElementById('txtSpouseNameError').style.display = 'none';", true);
            }
            if (!phoneNoPattern.IsMatch(txtSpouseNumber.Text))
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "txtSpouseNumberError", "document.getElementById('txtSpouseNumberError').style.display = 'block';", true);
                return;
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "txtSpouseNumberError", "document.getElementById('txtSpouseNumberError').style.display = 'none';", true);
            }

        }

        if (!phoneNoPattern.IsMatch(txtNumber.Text))
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "PhoneNoError", "document.getElementById('phoneNoError').style.display = 'block';", true);
            return;
        }
        else
        {
            // Hide error message
            ScriptManager.RegisterStartupScript(this, GetType(), "PhoneNoError", "document.getElementById('phoneNoError').style.display = 'none';", true);
        }

        if (SubmitButton.Text == "Submit")
        {
            try
            {
                var chk = (from i in db.Workers
                           where i.PhoneNumber == txtNumber.Text
                           select i).SingleOrDefault();
                if (ddlDepartment.SelectedItem.Text == "Select Department Category")
                {
                    ErrDepMess.Text = "Please select a department";
                    ErrDepMess.Focus();
                }
                else
                {
                    if (chk == null)
                    {


                        string lastWorkerNumber = string.Empty;
                        int lastUserNo = 0;

                        var st = (from i in db.Workers
                                  orderby i.WorkerID descending
                                  select i).Take(1).SingleOrDefault();

                        if (st != null)
                        {
                            lastWorkerNumber = st.WorkerNumber;
                            lastUserNo = Convert.ToInt32(lastWorkerNumber.Replace("LFM", "")) + 1;

                        }
                        else
                        {
                            st.WorkerNumber = "LFM24000";
                        }


                        Worker worker = new Worker();
                        worker.WorkerNumber = "LFM" + lastUserNo;
                        worker.FirstName = txtfirstname.Text;
                        worker.LastName = txtSecondname.Text;
                        worker.OtherName = txtOtherNames.Text;
                        worker.PhoneNumber = txtNumber.Text;
                        worker.Gender = ddlGender.SelectedValue;
                        if (txtWorkerDate.Text != "")
                            worker.DOB = Convert.ToDateTime(txtWorkerDate.Text);
                        worker.DepartmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
                        worker.Address = txtAddress.Text;
                        worker.CreatedDate = DateTime.UtcNow.AddHours(1);
                        worker.CreatedBy = userName;
                        worker.SpouseMobileNo = txtSpouseNumber.Text;
                        worker.SpouseName = txtSpouseName.Text;
                        worker.MaritalStatus = Convert.ToString(ddlMaritalStatus.SelectedItem);
                        db.Workers.Add(worker);
                        db.SaveChanges();
                        string Message = "Record Added successfully";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/Staff/Addworker.aspx'</script>");
                    }
                    else
                    {
                        ErrPhMes.Text = "Phone number already exists.";
                        ErrPhMes.Focus();
                        //string Message = "Phone number already exists";
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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
            txtfirstname.Enabled = true;
            txtSecondname.Enabled = true;
            txtOtherNames.Enabled = true;
            txtWorkerDate.Enabled = true;
            txtSpouseNumber.Enabled = true;
            txtSpouseName.Enabled = true;
            txtAddress.Enabled = true;
            txtNumber.Enabled = true;
            ddlMaritalStatus.Enabled = true;
            ddlDepartment.Enabled = true;
            ddlGender.Enabled = true;

        }
        else if (SubmitButton.Text == "Save")
        {
            if (this.Page.Request["passid"] != null)
            {
                EdiWorkId = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Workers
                          where i.WorkerID == EdiWorkId
                          select i).SingleOrDefault();
                if (su != null)
                {
                    su.FirstName = txtfirstname.Text;
                    su.LastName = txtSecondname.Text;
                    su.OtherName = txtOtherNames.Text;
                    su.PhoneNumber = txtNumber.Text;
                    su.Gender = ddlGender.SelectedValue;
                    su.DepartmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
                    if (txtWorkerDate.Text != "")
                        su.DOB = Convert.ToDateTime(txtWorkerDate.Text);
                    su.Address = txtAddress.Text;
                    su.CreatedDate = DateTime.UtcNow.AddHours(1);
                    su.CreatedBy = userName;
                    su.SpouseMobileNo = txtSpouseNumber.Text;
                    su.SpouseName = txtSpouseName.Text;
                    su.MaritalStatus = Convert.ToString(ddlMaritalStatus.SelectedItem);
                    db.SaveChanges();
                    string Message = "Record successfully updated.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/Staff/Addworker.aspx';</script>");
                }

            }
        }
    }
}