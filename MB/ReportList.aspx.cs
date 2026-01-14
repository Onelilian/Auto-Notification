using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
public partial class MB_ReportList : System.Web.UI.Page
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

    protected void getData()
    {
        try
        {
            var rec = (from i in db.Reports
                       join dep in db.Departments on i.DepartmentID equals dep.DepartmentId
                       orderby i.ReportID descending
                       select new
                       {
                           i.ReportID,
                           i.ReportDate,
                           i.ReportType,
                           i.ReportedBy,
                           i.DepartmentID,
                           i.AnyObservation,
                           dep.DepartmentName,
                           i.ChanllengeDetail,
                           i.AnyChallenge,
                           i.ObservationDetail,
                           i.Remarks,
                           i.CreatedBy
                       }
                       ).ToList();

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
    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("/MB/Reports.aspx?passid=" + id);
                break;
        }

    }

    protected void Filter_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        //if any is selected
        if ((!(string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value)) || (ddlDepartment.SelectedIndex !=0)))
        {
            //dept filter only
            if ((string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value)))
            {
                int deptid = 0;
                deptid = Convert.ToInt32(ddlDepartment.SelectedIndex);

                var chk = (from i in db.Reports
                           join dep in db.Departments on i.DepartmentID equals dep.DepartmentId
                           where i.DepartmentID == deptid
                           orderby i.DepartmentID descending
                           select new
                           {
                               i.ReportID,
                               i.ReportDate,
                               i.ReportType,
                               i.ReportedBy,
                               i.DepartmentID,
                               i.AnyObservation,
                               dep.DepartmentName,
                               i.ChanllengeDetail,
                               i.AnyChallenge,
                               i.ObservationDetail,
                               i.Remarks,
                               i.CreatedBy
                           }).ToList();
                if (chk.Count() > 0)
                {
                    lstRecord.DataSource = chk;
                    lstRecord.DataBind();
                }
                else
                {
                    getData();
                    lblMessage.Text = "No records found for the selected date range.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            //date filter only
            else if ((ddlDepartment.SelectedIndex <= 0))
            {
                if (string.IsNullOrEmpty(txtToDate.Value))
                {
                    DateTime fromDate = Convert.ToDateTime(txtFromDate.Value);
                    DateTime now = DateTime.UtcNow.AddHours(1).Date;
                    // date filter
                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= now
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
                    var fromDate = (from d in db.Reports
                                    join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                    orderby d.ReportDate ascending
                                    select d.ReportDate.Value).FirstOrDefault();
                    DateTime toDate = Convert.ToDateTime(txtToDate.Value);
                    // date filter
                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= toDate
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= toDate
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
            // select all
            else if (!(string.IsNullOrEmpty(txtFromDate.Value) && string.IsNullOrEmpty(txtToDate.Value)) && (ddlDepartment.SelectedIndex >= 0))
            {
                if (string.IsNullOrEmpty(txtToDate.Value))
                {
                    DateTime fromDate = Convert.ToDateTime(txtFromDate.Value);
                    DateTime now = DateTime.UtcNow.AddHours(1).Date;
                    int deptid = 0;
                    deptid = Convert.ToInt32(ddlDepartment.SelectedValue);

                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where (d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= now
                                     ) && (d.DepartmentID == deptid)
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
                    var fromDate = (from d in db.Workers
                                    join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                    orderby d.CreatedDate ascending
                                    select d.CreatedDate.Value).FirstOrDefault();
                    DateTime toDate = Convert.ToDateTime(txtToDate.Value);
                    int deptid = 0;
                    deptid = Convert.ToInt32(ddlDepartment.SelectedValue);

                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where (d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= toDate
                                     ) && (d.DepartmentID == deptid)
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
                    int deptid =0;
                    deptid = Convert.ToInt32(ddlDepartment.SelectedValue);

                    var filterDate = (from d in db.Reports
                                      join dep in db.Departments on d.DepartmentID equals dep.DepartmentId
                                      where (d.ReportDate.Value >= fromDate &&
                                     d.ReportDate.Value <= toDate
                                     ) && (d.DepartmentID == deptid)
                                      orderby d.ReportID descending
                                      select new
                                      {
                                          d.ReportID,
                                          d.ReportDate,
                                          d.ReportType,
                                          d.ReportedBy,
                                          d.DepartmentID,
                                          d.AnyObservation,
                                          dep.DepartmentName,
                                          d.ChanllengeDetail,
                                          d.AnyChallenge,
                                          d.ObservationDetail,
                                          d.Remarks,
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
        }
        else
        {
            getData();
            lblMessage.Text = "Selected date range or department.";
            lblMessage.ForeColor = System.Drawing.Color.Blue;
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
    protected void UpdatePagingButtons()
    {
        int totalRecords = db.Reports.Count(); // Total records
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
}