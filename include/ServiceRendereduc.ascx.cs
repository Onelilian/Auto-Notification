using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Autonotification;
using System.Web.Security;

public partial class include_ServiceRendereduc : System.Web.UI.UserControl
{
    autonotificationEntities db = new autonotificationEntities();
    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];
    string staffName, userName;
    int userId, staffCatId;
    int servattId;

    private string EmployeeNumber, sname, RoleDesc, passid;
    private string recipientEmail = "", CName = string.Empty, EmployeeNo = string.Empty, Password = string.Empty;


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
                    //getData();

                    //Pull all Service Type from the Service Type
                    var rc = (from i in db.tblServiceTypes
                              where i.ServiceTypeId == 1
                              select new
                              {
                                  i.ServiceTypeId,
                                  i.ServiceName
                              }).ToList();

                    if (rc.Count() > 0)
                    {
                        ddlServiceType.DataSource = rc;
                        ddlServiceType.DataTextField = "ServiceName";
                        ddlServiceType.DataValueField = "ServiceTypeId";
                        ddlServiceType.DataBind();
                        //ddlServiceType.Items.Insert(0, "Select Service Type");
                    }

                    var ast = (from i in db.tblAssets
                               orderby i.AssetName ascending
                               select new
                               {
                                   i.AssetID,
                                   i.AssetName
                               }).ToList();

                    if (ast.Count() > 0)
                    {
                        ddlAssetName.DataSource = ast;
                        ddlAssetName.DataTextField = "AssetName";
                        ddlAssetName.DataValueField = "AssetID";
                        ddlAssetName.DataBind();
                        ddlAssetName.Items.Insert(0, "Select Asset Name");
                    }
                }
            }
            else
            {
                string Message = "Your session has expired, you will be redirected to the login page to re-login.";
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

    protected void SubmitButton_ServerClick(object sender, EventArgs e)
    {
        if (SubmitButton.InnerText == "Submit")
        {
            try
            {
                if (this.Page.IsValid)
                {
                    if (ddlAnyObservation.SelectedItem.Text != "Select")
                    {
                        tblServiceRendered sr = new tblServiceRendered();
                        sr.ServiceTypeId = Convert.ToInt32(ddlServiceType.SelectedValue);
                        sr.AssetID = Convert.ToInt32(ddlAssetName.SelectedValue);
                        sr.StaffID = userId;
                        sr.ServiceDate = Convert.ToDateTime(txtServiceDate.Text).Date;
                        sr.ServiceTime = txtServiceTime.Text;
                        sr.SpendMoney = false;
                        sr.AnyObservation = ddlAnyObservation.SelectedValue;
                        if (ddlAnyObservation.SelectedValue == "Yes")
                            sr.Observation = txtObservation.Text;
                        sr.NextServiceDate = Convert.ToDateTime(txtNextServiceDate.Text).Date;
                        sr.CreatedBy = userId;
                        sr.CreatedDate = DateTime.Now.Date;

                        db.tblServiceRendereds.Add(sr);
                        db.SaveChanges();

                        //Verify that Service Rendered was inserted into the ServiceRendered table.
                        if (sr.ServiceRenderedId > 0)
                        {
                            string Message = "Service rendered was successfully recorded.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ServiceRenderedRecord'</script>");
                        }
                        else
                        {
                            //Room failed to insert.
                            string Message = "Unable to record service rendered.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                        }
                    }
                    else
                    {
                        string Message = "Please select a value for observation.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                }
                else
                {
                    string Message = "Please fill all required fields and verify that all data supplied are valid.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            catch (Exception ex)
            {
                string Message = "An error which was not handled by the application occured, hence, rendered service was NOT recorded.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
    }

    protected void CancelButton_ServerClick(object sender, EventArgs e)
    {
        Response.Redirect("ServiceRendered");
    }

    protected void ddlAnyObservation_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlAnyObservation.SelectedValue == "Yes")
        {
            hideObservationTextBox.Visible = true;
        }
        else
        {
            hideObservationTextBox.Visible = false;
        }
    }
}