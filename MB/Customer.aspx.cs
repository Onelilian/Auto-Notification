using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;

public partial class MB_Customer : System.Web.UI.Page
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
                       })
                       .AsEnumerable()
              .Select(x => new
              {
                  x.CustomerID,
                  x.FirstName,
                  x.LastName,
                  x.PhoneNo1,
                  x.PhoneNo2,
                  x.Request,
                  x.EmailAddress,
                  x.Status,
                  DateAdded = getDateAdded(x.DateAdded, "date")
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

    protected string getDateAdded(DateTime? datime, string type)
    {
        string val = string.Empty;
        if (type == "time")
        {
            if (datime != null)
                val = Convert.ToDateTime(datime).ToString("hh:mm tt");
        }
        else if (type == "date")
        {
            val = Convert.ToDateTime(datime).ToString("MMM-dd-yyyy");
        }
        return val;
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
                       })
                       .AsEnumerable()
              .Select(x => new
              {
                  x.CustomerID,
                  x.FirstName,
                  x.LastName,
                  x.PhoneNo1,
                  x.PhoneNo2,
                  x.Request,
                  x.EmailAddress,                 
                  x.Status,
                  DateAdded = getDateAdded(x.DateAdded, "date")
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
                           i.CreatedDate,
                           i.Status
                       })
                       .AsEnumerable()
              .Select(x => new
              {
                  x.CustomerID,
                  x.FirstName,
                  x.LastName,
                  x.PhoneNo1,
                  x.PhoneNo2,
                  x.Request,
                  x.EmailAddress,
                  x.Status,
                  DateAdded = getDateAdded(x.DateAdded, "date")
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
                                  where d.DateAdded.Value >= fromDate &&
                                 d.DateAdded.Value <= now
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
                                  })
                       .AsEnumerable()
              .Select(x => new
              {
                  x.CustomerID,
                  x.FirstName,
                  x.LastName,
                  x.PhoneNo1,
                  x.PhoneNo2,
                  x.Request,
                  x.EmailAddress,
                  x.Status,
                  DateAdded = getDateAdded(x.DateAdded, "date")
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
                                  where d.DateAdded.Value >= fromDate &&
                                 d.DateAdded.Value <= toDate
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
                                  where d.DateAdded.Value >= fromDate &&
                                 d.DateAdded.Value <= toDate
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
                                  })
                       .AsEnumerable()
              .Select(x => new
              {
                  x.CustomerID,
                  x.FirstName,
                  x.LastName,
                  x.PhoneNo1,
                  x.PhoneNo2,
                  x.Request,
                  x.EmailAddress,
                  x.Status,
                  DateAdded = getDateAdded(x.DateAdded, "date")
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
    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
    }
}
