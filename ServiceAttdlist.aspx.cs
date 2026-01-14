using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity.SqlServer;
using System.Web.Security;
public partial class ServiceAttdlist : System.Web.UI.Page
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
                getData();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }
    protected void getData()
    {
        try
        {
            var rec = (from i in db.ServiceAttendances
                       orderby i.ServiceAttendanceID descending
                       select new
                       {
                           i.ServiceAttendanceID,
                           i.NoChildren,
                           i.ServiceDate,
                           i.NoOfMen,
                           i.NoOfWomen,
                           i.NoYouths,
                           i.ServiceDay,
                           i.Total
                       }
                       ).AsEnumerable().Select(x => new
                       {
                           x.ServiceAttendanceID,
                           x.NoChildren,
                           x.NoOfMen,
                           x.NoOfWomen,
                           x.NoYouths,
                           GenetatedDate = getDateAdded(x.ServiceDate, "date"),
                           x.ServiceDay,
                           x.Total
                       }).ToList();

            if (rec.Count() > 0)
            {
                lstRecord.DataSource = rec;
                lstRecord.DataBind();
                UpdatePagingButtons();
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
    protected String getDateAdded(DateTime? datime, string type)
    {
        string val = string.Empty;

        if (type == "date")
        {
            if (datime != null)
                val = Convert.ToDateTime(datime).ToString("MMM-dd-yyyy");

        }
        else if (type == "time")
        {
            if (datime != null)
                val = Convert.ToDateTime(datime).ToString("hh-mm-tt");
        }
        return val;
    }

    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("ServiceAttd.aspx?passid=" + id);
                break;
        }

    }
    protected void UpdatePagingButtons()
    {
        int totalRecords = db.ServiceAttendances.Count(); // Total records
        int currentPage = lvDataPager1.StartRowIndex / lvDataPager1.PageSize;
        int totalPages = (totalRecords + lvDataPager1.PageSize - 1) / lvDataPager1.PageSize; // Calculate total pages

        btnPrevious.Enabled = currentPage > 0; // Disable if on first page
        btnNext.Enabled = currentPage < totalPages - 1; // Disable if on last page
    }

    protected void lvDataPager1_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        // Handle the page changing event
        lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getData();
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (lvDataPager1.StartRowIndex > 0)
        {
            lvDataPager1.SetPageProperties(lvDataPager1.StartRowIndex - lvDataPager1.PageSize, lvDataPager1.PageSize, false);
            getData();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        lvDataPager1.SetPageProperties(lvDataPager1.StartRowIndex + lvDataPager1.PageSize, lvDataPager1.PageSize, false);
        getData();
    }
    protected void Filter_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        try
        {
            if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value))
            {
                    if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value))
                    {
                        DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                        DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                        var filterDate = (from i in db.ServiceAttendances
                                          where (fromDate == null || SqlFunctions.DateDiff("day", fromDate, i.ServiceDate) >= 0) &&
                                                (toDate == null || SqlFunctions.DateDiff("day", i.ServiceDate, toDate) >= 0)
                                          orderby i.ServiceAttendanceID descending
                                          select new
                                          {
                                              i.ServiceAttendanceID,
                                              i.NoChildren,
                                              i.ServiceDate,
                                              i.NoOfMen,
                                              i.NoOfWomen,
                                              i.NoYouths,
                                              i.ServiceDay,
                                              i.Total
                                          }
                       ).AsEnumerable().Select(x => new
                       {
                           x.ServiceAttendanceID,
                           x.NoChildren,
                           x.NoOfMen,
                           x.NoOfWomen,
                           x.NoYouths,
                           GenetatedDate = getDateAdded(x.ServiceDate, "date"),
                           x.ServiceDay,
                           x.Total
                       }).ToList();

                    if (filterDate.Count > 0)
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
                lblMessage.Text = "Please select a filter option.";
                lblMessage.ForeColor = System.Drawing.Color.Blue;
            }

        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Input string was not in a correct format."))
            {
                string Message = "Please select Worker form the Search list";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('" + ex.Message + "');</script>");
            }
        }
    }
}