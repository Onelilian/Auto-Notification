using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity.SqlServer;

public partial class User_WorkerAttendanceRecord : System.Web.UI.Page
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
                getData();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }
    
    protected string getName(int? workerID)
    {
        string name = "";

        var wrker = (from i in db.Workers
                     where i.WorkerID == workerID
                     select i).ToList().SingleOrDefault();

        if (wrker != null)
        {
            if (!string.IsNullOrEmpty(wrker.FirstName) && !string.IsNullOrEmpty(wrker.OtherName) && !string.IsNullOrEmpty(wrker.LastName))
                name = wrker.FirstName + " " + wrker.OtherName + " " + wrker.LastName;
            else if (!string.IsNullOrEmpty(wrker.FirstName) && !string.IsNullOrEmpty(wrker.OtherName) && string.IsNullOrEmpty(wrker.LastName))
                name = wrker.FirstName + " " + wrker.OtherName;
            else if (!string.IsNullOrEmpty(wrker.FirstName) && string.IsNullOrEmpty(wrker.OtherName) && !string.IsNullOrEmpty(wrker.LastName))
                name = wrker.FirstName + " " + wrker.LastName;
            else if (string.IsNullOrEmpty(wrker.FirstName) && !string.IsNullOrEmpty(wrker.OtherName) && !string.IsNullOrEmpty(wrker.LastName))
                name = wrker.OtherName + " " + wrker.LastName;
            else
                name = wrker.LastName;
            name = name.ToUpper();
        }

        return name;
    }

    protected void getData()
    {
        try
        {
            var rec = (from i in db.WorkerAttendances
                       join wok in db.Workers on i.WorkerID equals wok.WorkerID
                       orderby i.WorkerAttendanceID descending
                       select new
                       {
                           i.WorkerID,
                           wok.WorkerNumber,
                           i.ServiceDate,
                           i.ServiceDay,
                           i.TimeIn,
                           wok.FirstName,
                           wok.LastName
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
    protected void Filter_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        try
        {
            if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value) || !string.IsNullOrEmpty(txtSearchName.Text))
            {

                // Only txtSearchName is provided
                if (string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value))
                {
                    int customerId = Convert.ToInt32(hfSearchId.Value);

                    var chk = (from i in db.WorkerAttendances
                               join wok in db.Workers on i.WorkerID equals wok.WorkerID
                               where i.WorkerID == customerId
                               orderby i.WorkerAttendanceID descending
                               select new
                               {
                                   i.WorkerID,
                                   wok.WorkerNumber,
                                   wok.FirstName,
                                   wok.LastName,
                                   i.ServiceDate,
                                   i.ServiceDay,
                                   i.TimeIn
                               }).ToList();

                    if (chk.Count > 0)
                    {
                        lstRecord.DataSource = chk;
                        lstRecord.DataBind();
                    }
                    else
                    {
                        getData();
                        lblMessage.Text = "No records found for the selected worker.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                // Handles cases where either FromDate, ToDate, or both are provided
                else if (string.IsNullOrEmpty(txtSearchName.Text))
                {
                    if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value))
                    {
                        DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                        DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                        var filterDate = (from i in db.WorkerAttendances
                                          join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                          where (fromDate == null || SqlFunctions.DateDiff("day", fromDate, i.ServiceDate) >= 0) &&
                                                (toDate == null || SqlFunctions.DateDiff("day", i.ServiceDate, toDate) >= 0)
                                          orderby i.WorkerID descending
                                          select new
                                          {
                                              i.WorkerID,
                                              wok.WorkerNumber,
                                              wok.FirstName,
                                              wok.LastName,
                                              i.ServiceDate,
                                              i.ServiceDay,
                                              i.TimeIn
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

                // txtSearchName and either FromDate, ToDate, or both provided
                else if (!string.IsNullOrEmpty(txtSearchName.Text) || !string.IsNullOrEmpty(txtFromDate.Value) ||
                         !string.IsNullOrEmpty(txtToDate.Value))
                {
                    DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                    DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                    var filterData = (from i in db.WorkerAttendances
                                      join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                      where (string.IsNullOrEmpty(txtSearchName.Text) ||
                                             wok.FirstName.Contains(txtSearchName.Text)) &&
                                            (fromDate == null || SqlFunctions.DateDiff("day", fromDate, i.ServiceDate) >= 0) &&
                                            (toDate == null || SqlFunctions.DateDiff("day", i.ServiceDate, toDate) >= 0)
                                      orderby i.WorkerAttendanceID descending
                                      select new
                                      {
                                          i.WorkerID,
                                          wok.WorkerNumber,
                                          wok.FirstName,
                                          wok.LastName,
                                          i.ServiceDate,
                                          i.ServiceDay,
                                          i.TimeIn
                                      }).ToList();

                    if (filterData.Count > 0)
                    {
                        lstRecord.DataSource = filterData;
                        lstRecord.DataBind();
                    }
                    else
                    {
                        getData();
                        lblMessage.Text = "No records found for the selected worker and date range.";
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