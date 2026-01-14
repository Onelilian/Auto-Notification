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
            var rec = (from i in db.Departments
                       orderby i.DepartmentId descending
                       select new
                       {
                           i.DepartmentId,
                           i.DepartmentName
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
                Response.Redirect("/AddDept.aspx?passid=" + id);
                break;
        }

    }

    protected void UpdatePagingButtons()
    {
        int totalRecords = db.Departments.Count(); // Total records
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