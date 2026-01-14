using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
public partial class MB_WorkerList : System.Web.UI.Page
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
            var rec = (from i in db.Workers
                       join dep in db.Departments on i.DepartmentId equals dep.DepartmentId
                       orderby i.WorkerID descending
                       select new
                       {
                           i.WorkerID,
                           i.WorkerNumber,
                           i.FirstName,
                           i.LastName,
                           i.OtherName,
                           i.DepartmentId,
                           dep.DepartmentName,
                           i.MaritalStatus,
                           i.Gender,
                           i.PhoneNumber,
                           i.SpouseMobileNo,
                           i.SpouseName,
                           i.Address,
                           i.CreatedBy,
                           i.CreatedDate,
                           i.DateState,
                           i.Status
                       }
                       ).AsEnumerable().Select(p => new
                       {
                           p.WorkerID,
                           p.WorkerNumber,
                           p.FirstName,
                           p.LastName,
                           p.OtherName,
                           p.DepartmentId,
                           p.DepartmentName,
                           WorkerName = getName(p.WorkerID),
                           p.MaritalStatus,
                           p.Gender,
                           p.PhoneNumber,
                           p.SpouseMobileNo,
                           p.SpouseName,
                           p.Address,
                           p.CreatedBy,
                           p.CreatedDate,
                           p.DateState,
                           p.Status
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
    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("Staff/Addworker.aspx?passid=" + id);
                break;
        }

    }

    protected void Filter_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        try
        {
            DateTime fromDate = DateTime.UtcNow.AddHours(1).Date;
            DateTime toDate = DateTime.UtcNow.AddHours(1).Date;
            int deptid = 0;
            if (txtFromDate.Value != "")
                fromDate = Convert.ToDateTime(txtFromDate.Value);
            if (txtToDate.Value != "")
                toDate = Convert.ToDateTime(txtToDate.Value);
            if (ddlDepartment.SelectedItem.Text != "Select Department")
                deptid = Convert.ToInt32(ddlDepartment.SelectedValue);

            if (deptid > 0)//Department was used in the filter.
            {
                if (txtFromDate.Value != "" && txtToDate.Value != "")//From and To Date with Dept. was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate >= fromDate &&
                                     d.CreatedDate <= toDate
                                     && d.DepartmentId == deptid
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
                                      }).ToList();

                    if (filterDate.Count() > 0)
                    {
                        lstRecord.DataSource = filterDate;
                        lstRecord.DataBind();
                    }
                    else
                    {
                        getData();
                        lblMessage.Text = "No records found for the selected date range and department.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else if (txtFromDate.Value != "")//From Date and Dept. was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate >= fromDate
                                     && d.DepartmentId == deptid
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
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
                else if (txtToDate.Value != "")//To Date and Dept. was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate <= toDate
                                     && d.DepartmentId == deptid
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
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
                else
                {
                    //Just Department was used in the filter.
                    var chk = (from i in db.Workers
                               join dep in db.Departments on i.DepartmentId equals dep.DepartmentId
                               where i.DepartmentId == deptid
                               orderby i.DepartmentId descending
                               select new
                               {
                                   i.WorkerID,
                                   i.WorkerNumber,
                                   i.FirstName,
                                   i.LastName,
                                   i.OtherName,
                                   i.DepartmentId,
                                   dep.DepartmentName,
                                   i.MaritalStatus,
                                   i.Gender,
                                   i.PhoneNumber,
                                   i.SpouseMobileNo,
                                   i.SpouseName,
                                   i.Address,
                                   i.CreatedBy,
                                   i.CreatedDate,
                                   i.DateState,
                                   i.Status
                               }).AsEnumerable().Select(p => new
                               {
                                   p.WorkerID,
                                   p.WorkerNumber,
                                   p.FirstName,
                                   p.LastName,
                                   p.OtherName,
                                   p.DepartmentId,
                                   p.DepartmentName,
                                   WorkerName = getName(p.WorkerID),
                                   p.MaritalStatus,
                                   p.Gender,
                                   p.PhoneNumber,
                                   p.SpouseMobileNo,
                                   p.SpouseName,
                                   p.Address,
                                   p.CreatedBy,
                                   p.CreatedDate,
                                   p.DateState,
                                   p.Status
                               }).ToList();
                    if (chk.Count() > 0)
                    {
                        lstRecord.DataSource = chk;
                        lstRecord.DataBind();
                    }
                    else
                    {
                        getData();
                        lblMessage.Text = "No records found for the selected department.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
            else
            {
                //Department was not used in the filter at all.
                if (txtFromDate.Value != "" && txtToDate.Value != "")//From and To Date was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate >= fromDate &&
                                     d.CreatedDate <= toDate
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
                                      }).ToList();

                    if (filterDate.Count() > 0)
                    {
                        lstRecord.DataSource = filterDate;
                        lstRecord.DataBind();
                    }
                    else
                    {
                        getData();
                        lblMessage.Text = "No records found for the selected date range and department.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else if (txtFromDate.Value != "")//From Date ONLY was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate >= fromDate
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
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
                else if (txtToDate.Value != "")//To Date ONLY was used in the filter
                {
                    var filterDate = (from d in db.Workers
                                      join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
                                      where d.CreatedDate <= toDate
                                      orderby d.WorkerID descending
                                      select new
                                      {
                                          d.WorkerID,
                                          d.WorkerNumber,
                                          d.FirstName,
                                          d.LastName,
                                          d.OtherName,
                                          d.DepartmentId,
                                          dep.DepartmentName,
                                          d.MaritalStatus,
                                          d.Gender,
                                          d.PhoneNumber,
                                          d.SpouseMobileNo,
                                          d.SpouseName,
                                          d.Address,
                                          d.CreatedBy,
                                          d.CreatedDate,
                                          d.DateState,
                                          d.Status
                                      }).AsEnumerable().Select(p => new
                                      {
                                          p.WorkerID,
                                          p.WorkerNumber,
                                          p.FirstName,
                                          p.LastName,
                                          p.OtherName,
                                          p.DepartmentId,
                                          p.DepartmentName,
                                          WorkerName = getName(p.WorkerID),
                                          p.MaritalStatus,
                                          p.Gender,
                                          p.PhoneNumber,
                                          p.SpouseMobileNo,
                                          p.SpouseName,
                                          p.Address,
                                          p.CreatedBy,
                                          p.CreatedDate,
                                          p.DateState,
                                          p.Status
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
                else
                {
                    getData();
                    lblMessage.Text = "No filter was selected. Hence all workers record will be displayed.";
                    lblMessage.Focus();
                }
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

    protected string getName(int workerId)
    {
        string name = "";

        var nm = (from i in db.Workers
                  where i.WorkerID == workerId
                  select i).ToList().SingleOrDefault();

        if (nm != null)
        {
            if (!string.IsNullOrEmpty(nm.OtherName))
                name = nm.LastName + " " + nm.FirstName + " " + nm.OtherName;
            else
                name = nm.LastName + " " + nm.FirstName;
        }

        return name;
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
        int totalRecords = db.Workers.Count(); // Total records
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