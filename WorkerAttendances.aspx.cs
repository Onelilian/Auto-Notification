using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity.SqlServer;
using System.Web.Security;
public partial class WorkerAttendances : System.Web.UI.Page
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
                getddldata();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }
    protected void getddldata()
    {
        var ass = (from d in db.Departments
                   select new
                   {
                       d.DepartmentId,
                       d.DepartmentName,
                   }).Distinct().ToList();
        if (ass.Count() > 0)
        {
            ddlDepartment.DataSource = ass;
            ddlDepartment.DataTextField = "DepartmentName";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, "Select Department");
        }
    }

    protected void Unnamed_ServerClick(object sender, EventArgs e)
    {

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@"<script language='javascript'>");
        sb.Append(@"$('#basicModal').modal('show');");
        sb.Append(@"</script>");
        ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
    }

    protected void getData()
    {
        try
        {
            var rec = (from i in db.WorkerAttendances
                       join wok in db.Workers on i.WorkerID equals wok.WorkerID
                       join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
                       orderby i.WorkerAttendanceID descending
                       select new
                       {
                           i.WorkerID,
                           wok.WorkerNumber,
                           i.ServiceDate,
                           i.ServiceDay,
                           i.TimeIn,
                           wok.FirstName,
                           dept.DepartmentName,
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
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    int workernumber = Convert.ToInt32( hfSearchId.Value);


    //    // Find worker by worker number
    //    var chk = (from i in db.Workers
    //               where i.WorkerID == workernumber
    //               select new
    //               {
    //                   i.WorkerID
    //               }).SingleOrDefault();

    //    string ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
    //    var chk2 = (from i in db.WorkerAttendances
    //                join wok in db.Workers on i.WorkerID equals wok.WorkerID
    //                where i.ServiceDate == ServiceDate && wok.WorkerID == workernumber
    //                select i).SingleOrDefault();
    //    if (chk2 != null)
    //    {
    //        string Message = "Work Has Already Clocked in";
    //        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
    //    }
    //    else
    //    {
    //        if (chk != null)
    //        {

    //            // Create and populate attendance record
    //            WorkerAttendance attendance = new WorkerAttendance
    //            {
    //                WorkerID = chk.WorkerID,
    //                ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd"), // Format date-time as needed
    //                ServiceDay = DateTime.UtcNow.AddHours(1).DayOfWeek.ToString(),
    //                TimeIn = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss") // Only time in HH:mm:ss format

    //            };

    //            // Add attendance record to the database and save
    //            db.WorkerAttendances.Add(attendance);
    //            db.SaveChanges();
    //            string Message = "Record successfully updated.";
    //            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkerAttendances.aspx';</script>");
    //        }
    //        else
    //        {
    //            // Alert invalid worker number
    //            string Message = "Invalid user number";
    //            Response.Write("<script language='javascript'>alert('" + Message + "');</script>");
    //        }
    //    }

    //}

    protected void Filter_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        int deptid = 0;
        try
        {
            if (ddlDepartment.SelectedItem.Text != "Select Department")
                deptid = Convert.ToInt32(ddlDepartment.SelectedValue);

            if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value) || !string.IsNullOrEmpty(txtSearchName.Text) || deptid > 0)
            {

                // Only txtSearchName is provided
                if (string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value) && deptid < 0)
                {
                    int customerId = Convert.ToInt32(hfSearchId.Value);

                    var chk = (from i in db.WorkerAttendances
                               join wok in db.Workers on i.WorkerID equals wok.WorkerID
                               join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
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
                                   dept.DepartmentName,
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
                //dept only
                else if (string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value) && string.IsNullOrEmpty(txtSearchName.Text))
                {
                    //int customerId = Convert.ToInt32(hfSearchId.Value);

                    var chk = (from i in db.WorkerAttendances
                               join wok in db.Workers on i.WorkerID equals wok.WorkerID
                               join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
                               where wok.DepartmentId == deptid
                               orderby i.WorkerAttendanceID descending
                               select new
                               {
                                   i.WorkerID,
                                   wok.WorkerNumber,
                                   wok.FirstName,
                                   wok.LastName,
                                   wok.DepartmentId,
                                   dept.DepartmentName,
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
                else if (string.IsNullOrEmpty(txtSearchName.Text) && deptid < 0)
                {
                    if (!string.IsNullOrEmpty(txtFromDate.Value) || !string.IsNullOrEmpty(txtToDate.Value))
                    {
                        DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                        DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                        var filterDate = (from i in db.WorkerAttendances
                                          join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                          join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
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
                                              dept.DepartmentName,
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

                // deptName and either FromDate, ToDate, or both provided
                else if ((deptid < 0 || !string.IsNullOrEmpty(txtFromDate.Value) ||
                         !string.IsNullOrEmpty(txtToDate.Value)) && string.IsNullOrEmpty(txtSearchName.Text))
                {
                    int customerId = Convert.ToInt32(hfSearchId.Value);
                    DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                    DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                    var filterData = (from i in db.WorkerAttendances
                                      join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                      join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
                                      where i.WorkerID == customerId &&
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
                                          dept.DepartmentName,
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
                // txtSearchName and either FromDate, ToDate, or both provided
                else if ((!string.IsNullOrEmpty(txtSearchName.Text) || !string.IsNullOrEmpty(txtFromDate.Value) ||
                        !string.IsNullOrEmpty(txtToDate.Value)) && deptid == 0)
                {
                    int customerId = Convert.ToInt32(hfSearchId.Value);
                    DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                    DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                    var filterData = (from i in db.WorkerAttendances
                                      join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                      join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
                                      where i.WorkerID== customerId &&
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
                                          dept.DepartmentName,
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

                // txtSearchName ,dept and either FromDate, ToDate, or both provided
                else if (!string.IsNullOrEmpty(txtSearchName.Text) || !string.IsNullOrEmpty(txtFromDate.Value) ||
                         !string.IsNullOrEmpty(txtToDate.Value) || deptid > 0)
                {
                    int customerId = Convert.ToInt32(hfSearchId.Value);
                    DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtFromDate.Value);
                    DateTime? toDate = string.IsNullOrEmpty(txtToDate.Value) ? (DateTime?)null : Convert.ToDateTime(txtToDate.Value);

                    var filterData = (from i in db.WorkerAttendances
                                      join wok in db.Workers on i.WorkerID equals wok.WorkerID
                                      join dept in db.Departments on wok.DepartmentId equals dept.DepartmentId
                                      where i.WorkerID == customerId && wok.DepartmentId == deptid &&
                                            (fromDate == null || SqlFunctions.DateDiff("day", fromDate, i.ServiceDate) >= 0) &&
                                            (toDate == null || SqlFunctions.DateDiff("day", i.ServiceDate, toDate) >= 0)
                                      orderby i.WorkerAttendanceID descending
                                      select new
                                      {
                                          i.WorkerID,
                                          wok.WorkerNumber,
                                          wok.FirstName,
                                          wok.LastName,
                                          wok.DepartmentId,
                                          dept.DepartmentName,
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

