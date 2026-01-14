using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MB_Customerx : System.Web.UI.Page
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
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        if (!IsPostBack)
        {
            //var intr = (from i in db.CustomerInterests
            //            select new
            //            {
            //                i.CustomerInterestID,
            //                i.CustomerDescription
            //            }).ToList();

            //if (intr.Count() > 0)
            //{
            //    ddlCustomerInterest.DataSource = intr;
            //    ddlCustomerInterest.DataValueField = "CustomerInterestID";
            //    ddlCustomerInterest.DataTextField = "CustomerDescription";
            //    ddlCustomerInterest.DataBind();
            //    ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
            //}

            getData();
        }
    }

    // dragging the data for the ddl
    protected void getData()
    {
        try
        {
            var rec = (from i in db.Customers
                       orderby i.CustomerID descending
                       select new
                       {
                           i.CustomerID,
                           i.FirstName,
                           i.LastName,
                           i.PhoneNo1,
                           i.PhoneNo2,
                           i.Request,
                           i.EmailAddress,
                           i.DateAdded,
                           i.Status
                       }).ToList();

            if (rec.Count() > 0)
            {
                lstRecord.DataSource = rec;
                lstRecord.DataBind();

                foreach (ListViewItem lv in lstRecord.Items)
                {

                    LinkButton lnkDeactivate = (LinkButton)lv.FindControl("lnkDeactivate");
                    HiddenField hfStatus = (HiddenField)lv.FindControl("hfStatus");

                    if (hfStatus.Value == "Guest" || hfStatus.Value == null)
                    {
                        lnkDeactivate.Text = "Become member";
                    }
                    else if (hfStatus.Value == "Member")
                    {
                        lnkDeactivate.Text = "Non-Member";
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

    protected void getStatusData()
    {
        try
        {
            var rec = (from i in db.Customers
                       orderby i.CustomerID descending
                       select new
                       {
                           i.CustomerID,
                           i.FirstName,
                           i.LastName,
                           i.PhoneNo1,
                           i.PhoneNo2,
                           i.Request,
                           i.EmailAddress,
                           i.DateAdded,
                           i.Status
                       }).ToList();

            if (rec.Count() > 0)
            {

                foreach (ListViewItem lv in lstRecord.Items)
                {

                    LinkButton lnkDeactivate = (LinkButton)lv.FindControl("lnkDeactivate");
                    HiddenField hfStatus = (HiddenField)lv.FindControl("hfStatus");

                    if (hfStatus.Value == "Non-Member" || hfStatus.Value == null)
                    {
                        lnkDeactivate.Text = "Become a member";
                    }
                    else if (hfStatus.Value == "Become a member")
                    {
                        lnkDeactivate.Text = "Non-Member";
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
    private string FormatPhoneNumber(string phoneNumber)
    {
        if (phoneNumber.StartsWith("0"))
        {
            phoneNumber = "234" + phoneNumber.Substring(1);
        }
        return phoneNumber;
    }
    private string unFormatPhoneNumber(string phoneNumber)
    {
        if (phoneNumber.StartsWith("234"))
        {
            phoneNumber = "0" + phoneNumber.Substring(3);
        }
        return phoneNumber;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //MessageLabel.Text = string.Empty;
        var phoneNoPattern = new System.Text.RegularExpressions.Regex(@"^0[789][01]\d{8}$");
        var emailPattern = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        try
        {
            // Validate phone number length
            if (!phoneNoPattern.IsMatch(txtPhoneNo.Text))
            {
                // Show error message
                ScriptManager.RegisterStartupScript(this, GetType(), "phoneNoError", "document.getElementById('phoneNoError').style.display = 'block';", true);
                return; // Stop further execution
            }
            else
            {
                // Hide error message
                ScriptManager.RegisterStartupScript(this, GetType(), "phoneNoError", "document.getElementById('phoneNoError').style.display = 'none';", true);
            }
            //validate email
            if (!string.IsNullOrEmpty(txtEmail.Text))
            {
                if (!emailPattern.IsMatch(txtEmail.Text))
                {
                    // Show error message
                    ScriptManager.RegisterStartupScript(this, GetType(), "emailError", "document.getElementById('emailError').style.display = 'block';", true);
                    return; // Stop further execution
                }
                else
                {
                    // Hide error message
                    ScriptManager.RegisterStartupScript(this, GetType(), "emailError", "document.getElementById('emailError').style.display = 'none';", true);
                }
            }

            // Validate customer interest selection
            //if (ddlCustomerInterest.SelectedValue == "0")
            //{
            //    // Show error message
            //    ScriptManager.RegisterStartupScript(this, GetType(), "interestError", "document.getElementById('interestError').style.display = 'block';", true);
            //    return; // Stop further execution
            //}
            //else
            //{
            //    // Hide error message
            //    ScriptManager.RegisterStartupScript(this, GetType(), "interestError", "document.getElementById('interestError').style.display = 'none';", true);
            //}
            //if (ddlMaritalStatus.SelectedValue == "Select Marital Status")
            //{
            //    // Show error message
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MaritalError", "document.getElementById('MaritalError').style.display = 'block';", true);
            //    return; // Stop further execution
            //}
            //else
            //{
            //    // Hide error message
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MaritalError", "document.getElementById('MaritalError').style.display = 'none';", true);
            //}
            string formattedPhone1 = FormatPhoneNumber(txtPhoneNo.Text);
            string formattedPhone2 = FormatPhoneNumber(txtPhoneNo2.Text);


            // Proceed with inserting or updating customer data
            if (string.IsNullOrEmpty(hfCustomerID.Value))
            {
                var chk = (from i in db.Customers
                           where i.PhoneNo1 == formattedPhone1
                           select i).SingleOrDefault();

                if (chk == null)
                {
                    //var chk2 = (from i in db.Customers
                    //            where i.EmailAddress == txtEmail.Text
                    //            select i).SingleOrDefault();

                    //if (chk2 == null)
                    //{
                    Customer cust = new Customer();
                    cust.FirstName = txtFirstName.Text;
                    cust.LastName = txtLastName.Text;
                    cust.PhoneNo1 = formattedPhone1;
                    cust.PhoneNo2 = formattedPhone2;
                    cust.Address = txtAddress.Text;
                    if (!string.IsNullOrEmpty(txtEmail.Text))
                        txtEmail.Text = null;
                    else
                        cust.EmailAddress = txtEmail.Text;
                    cust.Request = TextBox1.Text;
                    cust.DateAdded = DateTime.UtcNow.AddHours(1);
                    cust.Year = DateTime.UtcNow.AddHours(1).Year;
                    cust.Month = DateTime.UtcNow.AddHours(1).Month;
                    // cust.CustomerInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
                    cust.NextOfKing = txtKin.Text;
                    cust.Gender = ddlGender.SelectedValue;
                    cust.MaritalStatus = ddlMaritalStatus.SelectedValue;
                    cust.HowYouKnowUS = ddlKnowusList.SelectedValue;
                    cust.HowYouUSComment = txtKnowUsComment.Text;
                    cust.FeelWelcome = ddlFeelReason.SelectedValue;
                    cust.Reason = txtReason.Text;
                    cust.AreYouBlessed = ddlBlessed.SelectedValue;
                    cust.BornAgain = ddlBornAgain.SelectedValue;
                    cust.BaptizedByImmersion = ddlBapImmer.SelectedValue;
                    cust.BecomeMember = ddlMember.Text;
                    cust.BecomeMemberComment = txtMemReason.Text;
                    cust.PrayerRequest = txtPrayRequest.Text;
                    if (custDate.Value == "")
                        custDate.Value = null;
                    else
                        cust.DOB = Convert.ToDateTime(custDate.Value);
                    cust.CreatedBy = userName;
                    cust.CreatedDate = DateTime.UtcNow.AddHours(1);
                    cust.Status = "Guest";
                    cust.StatusChangeDate = DateTime.UtcNow.AddHours(1);
                    db.Customers.Add(cust);
                    string Message = "Record Add Successfully";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    db.SaveChanges();

                    getData();
                    //}
                    //else
                    //{
                    //    //MessageLabel.Text = "Phone number already exists.";
                    //    //MessageLabel.Focus();
                    //    string Message = "Email Address already exists";
                    //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");

                    //}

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
                int customerId = Convert.ToInt32(hfCustomerID.Value);

                var cust = (from i in db.Customers
                            where i.CustomerID == customerId
                            select i).SingleOrDefault();

                if (cust != null)
                {
                    cust.FirstName = txtFirstName.Text;
                    cust.LastName = txtLastName.Text;
                    cust.PhoneNo1 = formattedPhone1;
                    cust.PhoneNo2 = formattedPhone2;
                    cust.Address = txtAddress.Text;
                    if (!string.IsNullOrEmpty(txtEmail.Text))
                        txtEmail.Text = null;
                    else
                        cust.EmailAddress = txtEmail.Text;
                    cust.Request = TextBox1.Text;
                    cust.DateAdded = DateTime.UtcNow.AddHours(1);
                    cust.Year = DateTime.UtcNow.AddHours(1).Year;
                    cust.Month = DateTime.UtcNow.AddHours(1).Month;
                    //cust.CustomerInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
                    cust.NextOfKing = txtKin.Text;
                    cust.Gender = ddlGender.SelectedValue;
                    cust.MaritalStatus = ddlMaritalStatus.SelectedValue;
                    cust.HowYouKnowUS = ddlKnowusList.SelectedValue;
                    cust.HowYouUSComment = txtKnowUsComment.Text;
                    cust.FeelWelcome = ddlFeelReason.SelectedValue;
                    cust.Reason = txtReason.Text;
                    cust.AreYouBlessed = ddlBlessed.SelectedValue;
                    cust.BornAgain = ddlBornAgain.SelectedValue;
                    cust.BaptizedByImmersion = ddlBapImmer.SelectedValue;
                    cust.BecomeMember = ddlMember.Text;
                    cust.BecomeMemberComment = txtMemReason.Text;
                    cust.PrayerRequest = txtPrayRequest.Text;
                    if (custDate.Value == "")
                        custDate.Value = "NULL";
                    else
                        cust.DOB = Convert.ToDateTime(custDate.Value);
                    // cust.Status = ddlCustStatus.SelectedValue;
                    cust.StatusChangeDate = DateTime.UtcNow.AddHours(1);

                    string Message = "Record Edited Successfully!";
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

    void deactivateRecord(string id)
    {
        try
        {
            int UId = Convert.ToInt32(id);

            var ct = (from i in db.Customers
                      where i.CustomerID == UId
                      select i).SingleOrDefault();

            if (ct.Status == "Guest")
            {
                string Status = "Member";
                var CustrecDetails =
               from stus in db.Customers
               where stus.CustomerID == (UId)
               select stus;
                foreach (var detail in CustrecDetails)
                {
                    detail.Status = Status;
                }

                db.SaveChanges();
                string Message = "Guest is now a Member";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                getData();
            }
            else if (ct.Status == "Member" || ct.Status == null)
            {
                string Status = "Guest";
                var CustrecDetails =
               from stus in db.Customers
               where stus.CustomerID == (UId)
               select stus;
                foreach (var detail in CustrecDetails)
                {
                    detail.Status = Status;
                }

                db.SaveChanges();
                string Message = "Member is now a Guest";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            string Message = "Record Edited Successfully!";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlKnowusList.SelectedValue == "Others")
        {
            othersId.Style["display"] = "block";
        }
        else
        {
            othersId.Style["display"] = "none";
        }
    }

    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Edt":
                string customerId = Convert.ToString(e.CommandArgument);
                //hfCustomer is a hidden modal
                hfCustomerID.Value = customerId;
                //pulling the data fom the database
                int custumerID = Convert.ToInt32(customerId);
                var ct = (from i in db.Customers
                          where i.CustomerID == custumerID
                          select i).SingleOrDefault();


                if (ct != null)
                {
                    txtFirstName.Text = ct.FirstName;
                    txtLastName.Text = ct.LastName;
                    txtPhoneNo.Text = unFormatPhoneNumber(ct.PhoneNo1);
                    txtPhoneNo2.Text = unFormatPhoneNumber(ct.PhoneNo2);
                    txtAddress.Text = ct.Address;
                    if (!string.IsNullOrEmpty(txtEmail.Text))
                        txtEmail.Text = null;
                    else
                        txtEmail.Text = ct.EmailAddress;
                    // statusddl.Style["display"] = "block";
                    ddlGender.SelectedValue = ct.Gender;
                    //if (ct.Status == null)
                    //{
                    //    ddlCustStatus.SelectedValue = "Prospect";
                    //}
                    //else
                    //{
                    //    ddlCustStatus.SelectedValue = ct.Status;
                    //}
                    TextBox1.Text = ct.Request;
                    //ddlCustomerInterest.SelectedValue = Convert.ToString(ct.CustomerInterestID);

                    txtKin.Text = ct.NextOfKing;
                    ddlGender.SelectedValue = ct.Gender;
                    ddlMaritalStatus.SelectedValue = ct.MaritalStatus;
                    ddlKnowusList.SelectedValue = ct.HowYouKnowUS;
                    txtKnowUsComment.Text = ct.HowYouUSComment;
                    ddlFeelReason.SelectedValue = ct.FeelWelcome;
                    txtReason.Text = ct.Reason;
                    ddlBlessed.SelectedValue = ct.AreYouBlessed;
                    ddlBornAgain.SelectedValue = ct.BornAgain;
                    ddlBapImmer.SelectedValue = ct.BaptizedByImmersion;
                    ddlMember.Text = ct.BecomeMember;
                    txtMemReason.Text = ct.BecomeMemberComment;
                    txtPrayRequest.Text = ct.PrayerRequest;
                    // ct.DOB = Convert.ToDateTime(custDate.Value);
                    if (custDate.Value == "")
                        custDate.Value = "NULL";
                    else
                        custDate.Value = Convert.ToDateTime(ct.DOB).ToString("yyyy-MM-dd");
                }

                //Pop Up the Modal At this Point.
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#basicModal').modal('show');");
                sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
                break;
            case ("Deact"):
                deactivateRecord(Convert.ToString(e.CommandArgument));
                break;
        }
    }

    //to clear the cache when the edit button has pull out the data
    protected void Unnamed_ServerClick(object sender, EventArgs e)
    {
        txtFirstName.Text = string.Empty;
        txtLastName.Text = string.Empty;
        txtPhoneNo.Text = string.Empty;
        txtPhoneNo2.Text = string.Empty;
        txtAddress.Text = string.Empty;
        txtEmail.Text = string.Empty;
        TextBox1.Text = string.Empty;
        //ddlCustomerInterest.SelectedValue = "0";
        hfCustomerID.Value = string.Empty;

        txtKin.Text = string.Empty;
        ddlGender.SelectedValue = string.Empty;
        ddlMaritalStatus.SelectedValue = string.Empty;
        ddlKnowusList.SelectedValue = string.Empty;
        txtKnowUsComment.Text = string.Empty;
        ddlFeelReason.SelectedValue = string.Empty;
        txtReason.Text = string.Empty;
        ddlBlessed.SelectedValue = string.Empty;
        ddlBornAgain.SelectedValue = string.Empty;
        ddlBapImmer.SelectedValue = string.Empty;
        ddlMember.Text = string.Empty;
        txtMemReason.Text = string.Empty;
        txtPrayRequest.Text = string.Empty;
        custDate.Value = string.Empty;

        //Pop Up the Modal At this Point.
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@"<script language='javascript'>");
        sb.Append(@"$('#basicModal').modal('show');");
        sb.Append(@"</script>");
        ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
    }

    protected void txtSearchName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int customer = Convert.ToInt32(hfSearchId.Value);
            var rec = (from i in db.Customers
                       where i.CustomerID == customer
                       orderby i.CustomerID descending
                       select new
                       {
                           i.CustomerID,
                           i.FirstName,
                           i.LastName,
                           i.PhoneNo1,
                           i.PhoneNo2,
                           i.Request,
                           i.EmailAddress,
                           i.DateAdded,
                           i.Status
                       }).ToList();

            if (rec.Count() > 0)
            {
                lstRecord.DataSource = rec;
                lstRecord.DataBind();

                foreach (ListViewItem lv in lstRecord.Items)
                {

                    LinkButton lnkDeactivate = (LinkButton)lv.FindControl("lnkDeactivate");
                    HiddenField hfStatus = (HiddenField)lv.FindControl("hfStatus");

                    if (hfStatus.Value == "Prospect" || hfStatus.Value == null)
                    {
                        lnkDeactivate.Text = "Activate";
                    }
                    else if (hfStatus.Value == "Member")
                    {
                        lnkDeactivate.Text = "Deactivate";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Input string was not in a correct format."))
            {
                string Message = "Please select Customer form the Search list";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('" + ex.Message + "');</script>");
            }
        }
    }
    protected void Filters_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value))
        {
            if (string.IsNullOrEmpty(txtToDate.Value))
            {
                DateTime fromDate = Convert.ToDateTime(txtFromDate.Value);
                DateTime now = DateTime.UtcNow.AddHours(1).Date;
                // date filter
                var filterDate = (from d in db.Customers
                                  where d.CreatedDate.Value >= fromDate &&
                                 d.CreatedDate.Value <= now
                                  orderby d.CustomerID descending
                                  select new
                                  {
                                      d.CustomerID,
                                      d.FirstName,
                                      d.LastName,
                                      d.PhoneNo1,
                                      d.PhoneNo2,
                                      d.Request,
                                      d.EmailAddress,
                                      d.DateAdded,
                                      d.Status,
                                      d.CreatedDate,
                                      d.CreatedBy
                                  }).ToList();

                if (filterDate.Count() > 0)
                {
                    lstRecord.DataSource = filterDate;
                    lstRecord.DataBind();
                }
                else
                {
                    getData();
                    lblMessage.Text = "No records found for the selected date range.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            if (string.IsNullOrEmpty(txtFromDate.Value))
            {
                var fromDate = (from d in db.Customers
                                orderby d.CreatedDate ascending
                                select d.CreatedDate.Value).FirstOrDefault();
                DateTime toDate = Convert.ToDateTime(txtToDate.Value);
                // date filter
                var filterDate = (from d in db.Customers
                                  where d.CreatedDate.Value >= fromDate &&
                                 d.CreatedDate.Value <= toDate
                                  orderby d.CustomerID descending
                                  select new
                                  {
                                      d.CustomerID,
                                      d.FirstName,
                                      d.LastName,
                                      d.PhoneNo1,
                                      d.PhoneNo2,
                                      d.Request,
                                      d.EmailAddress,
                                      d.DateAdded,
                                      d.Status,
                                      d.CreatedDate,
                                      d.CreatedBy
                                  }).ToList();

                if (filterDate.Count() > 0)
                {
                    lstRecord.DataSource = filterDate;
                    lstRecord.DataBind();
                }
                else
                {
                    getData();
                    lblMessage.Text = "No records found for the selected date range.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            if (!(string.IsNullOrEmpty(txtToDate.Value)) && !(string.IsNullOrEmpty(txtFromDate.Value)))
            {
                DateTime fromDate = Convert.ToDateTime(txtFromDate.Value);
                DateTime toDate = Convert.ToDateTime(txtToDate.Value);
                // date filter
                var filterDate = (from d in db.Customers
                                  where d.CreatedDate.Value >= fromDate &&
                                 d.CreatedDate.Value <= toDate
                                  orderby d.CustomerID descending
                                  select new
                                  {
                                      d.CustomerID,
                                      d.FirstName,
                                      d.LastName,
                                      d.PhoneNo1,
                                      d.PhoneNo2,
                                      d.Request,
                                      d.EmailAddress,
                                      d.DateAdded,
                                      d.Status,
                                      d.CreatedDate,
                                      d.CreatedBy
                                  }).ToList();

                if (filterDate.Count() > 0)
                {
                    lstRecord.DataSource = filterDate;
                    lstRecord.DataBind();
                }
                else
                {
                    getData();
                    lblMessage.Text = "No records found for the selected date range.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        else
        {
            getData();
            lblMessage.Text = "Selected date range .";
            lblMessage.ForeColor = System.Drawing.Color.Blue;
        }
    }
}
