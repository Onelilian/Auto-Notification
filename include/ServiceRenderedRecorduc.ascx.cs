using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Autonotification;
using System.Web.Security;

public partial class include_ServiceRenderedRecorduc : System.Web.UI.UserControl
{
    private string EmployeeNumber, sname, RoleDesc, passid;
    private int? SystemRoleId = 0, EmployeeID = 0, BranchID = 0;
    private string recipientEmail = "", CName = string.Empty, EmployeeNo = string.Empty, Password = string.Empty;
    autonotificationEntities db = new autonotificationEntities();
    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];
    string staffName, userName;
    int userId, staffCatId;
    int servattId;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                string Message = "Your session has expired, you will be redirected to login page to re-login.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                FormsAuthentication.RedirectToLoginPage();
            }

        }
        catch (Exception ex)
        {
            string Message = "An error which was not handled by the application occured.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void getData()
    {
        try
        {
            //Pull list of Rendered Services from the ServiceRendered Table.
            var el = (from sr in db.tblServiceRendereds
                      join asst in db.tblAssets on sr.AssetID equals asst.AssetID
                      join emp in db.Staffs on sr.CreatedBy equals emp.StaffID
                      where sr.AssetID == asst.AssetID
                      && sr.CreatedBy ==emp.StaffID
                      orderby sr.ServiceRenderedId descending
                      select new
                      {
                          sr.ServiceRenderedId,
                          asst.AssetName,
                          sr.NextServiceDate,
                          sr.ServiceTime,
                          sr.ServiceDate,
                          sr.SpendMoney,
                          CreatedBy = emp.FirstName + " " + emp.LastName
                      }).AsEnumerable()
                                      .Select(p => new
                                      {
                                          p.ServiceRenderedId,
                                          p.AssetName,
                                          ServiceDate = Convert.ToDateTime(p.ServiceDate).ToString("MMM/dd/yyyy"),
                                          ServiceTime = Convert.ToDateTime(p.ServiceTime).ToString("hh:mm tt"),
                                          SpendMoney = getSpentStatus(Convert.ToBoolean(p.SpendMoney), p.ServiceRenderedId),
                                          NextServiceDate = Convert.ToDateTime(p.NextServiceDate).ToString("MMM/dd/yyyy"),
                                          p.CreatedBy
                                      }).ToList();

            if (el.Count() > 0)
            {
                gvRenderedServices.DataSource = el;
                gvRenderedServices.DataBind();
                hideRenderedServices.Visible = true;
                hideNoRecord.Visible = false;
                hidePrintButton.Visible = true;
            }
            else
            {
                hideNoRecord.Visible = true;
                hideRenderedServices.Visible = false;
                hidePrintButton.Visible = false;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void gvRenderedServices_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getData();
        hideRenderedServices.Visible = true;
    }

    protected void txtFilterByDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = string.Empty;
            DateTime selDate = Convert.ToDateTime(txtFilterByDate.Text).Date;

            //Pull list of Rendered Services from the ServiceRendered Table.
            var el = (from sr in db.tblServiceRendereds
                      join asst in db.tblAssets on sr.AssetID equals asst.AssetID
                      join emp in db.Staffs on sr.CreatedBy equals emp.StaffID
                      where sr.AssetID == asst.AssetID
                      && sr.CreatedBy == emp.StaffID
                      && sr.ServiceDate == selDate
                      orderby sr.ServiceRenderedId descending
                      select new
                      {
                          sr.ServiceRenderedId,
                          asst.AssetName,
                          sr.NextServiceDate,
                          sr.ServiceTime,
                          sr.ServiceDate,
                          sr.SpendMoney,
                          CreatedBy = emp.FirstName + " " + emp.LastName
                      }).AsEnumerable()
                                      .Select(p => new
                                      {
                                          p.ServiceRenderedId,
                                          p.AssetName,
                                          ServiceDate = Convert.ToDateTime(p.ServiceDate).ToString("MMM/dd/yyyy"),
                                          ServiceTime = Convert.ToDateTime(p.ServiceTime).ToString("hh:mm tt"),
                                          SpendMoney = getSpentStatus(Convert.ToBoolean(p.SpendMoney), p.ServiceRenderedId),
                                          NextServiceDate = Convert.ToDateTime(p.NextServiceDate).ToString("MMM/dd/yyyy"),
                                          p.CreatedBy
                                      }).ToList();

            if (el.Count() > 0)
            {
                gvRenderedServices.DataSource = el;
                gvRenderedServices.DataBind();
                hideRenderedServices.Visible = true;
                hideNoRecord.Visible = false;
                hidePrintButton.Visible = true;
            }
            else
            {
                MessageLabel.Text = "Service rendered record found for " + txtFilterByDate.Text + " not found.";
                MessageLabel.Focus();
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getSpentStatus(bool Status, int servRenID)
    {
        string stat = string.Empty;

        if(Status == true)
        {
            //Pull Amount Spent from Service Rendered Table.
            var amt = (from i in db.tblServiceRendereds
                       where i.ServiceRenderedId == servRenID
                       select i).ToList().SingleOrDefault();

            if (amt != null)
            {
                stat = string.Format("{0:N}", amt.AmountSpent);
            }
        }
        else
        {
            stat = "No Money Spent";

        }

        return stat;
    }
}