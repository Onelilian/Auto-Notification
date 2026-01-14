using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Autonotification;
using System.Web.Security;

public partial class include_ProductRecorduc : System.Web.UI.UserControl
{
    autonotificationEntities db = new autonotificationEntities();
    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];
    private string EmployeeNumber, sname, RoleDesc, passid;
    private int? SystemRoleId = 0, EmployeeID = 0, BranchID = 0;
    private string recipientEmail = "", CName = string.Empty, EmployeeNo = string.Empty, Password = string.Empty;

    string staffName, userName;
    int userId, staffCatId;
    int servattId;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if(user != null)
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
        catch(Exception ex)
        {
            string Message = "An error which was not handled by the application occured.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void getData()
    {
        try
        {
            //Pull list of Assets from the Asset Table.
            var prod = (from pc in db.tblAssets
                      join emp in db.Staffs on pc.CreatedBy equals emp.StaffID
                      where pc.CreatedBy == emp.StaffID
                        orderby pc.AssetID descending
                      select new
                      {
                          pc.AssetID,
                          pc.AssetName,
                          pc.AssetImage,
                          pc.AmountPurchased,
                          CreatedBy = emp.FirstName + " " + emp.LastName,
                          pc.CreatedDate
                      }).AsEnumerable()
                                      .Select(p => new
                                      {
                                          p.AssetID,
                                          p.AssetName,
                                          p.AssetImage,
                                          p.AmountPurchased,
                                          p.CreatedBy,
                                          CreatedDate = Convert.ToDateTime(p.CreatedDate).ToString("MMM/dd/yyyy"),
                                      }).ToList();

            if (prod.Count() > 0)
            {
                AssetRecordListView.DataSource = prod;
                AssetRecordListView.DataBind();
                hideAssetRecord.Visible = true;
                hideNoRecord.Visible = false;
                hidePrintButton.Visible = true;
            }
            else
            {
                hideNoRecord.Visible = true;
                hideAssetRecord.Visible = false;
                hidePrintButton.Visible = false;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void AssetRecordListView_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("Asset?passid=" + id);
                break;

            case ("Del"):
                id = Convert.ToInt32(e.CommandArgument);
                deleteRecord(id);
                break;
        }
    }

    protected void deleteRecord(int tid)
    {
        using (autonotificationEntities Context = new autonotificationEntities())
        {
            //Pull old value from the Product table before updating.
            var pc = (from i in db.tblAssets
                      where i.AssetID == tid
                      select i).ToList().SingleOrDefault();
            if (pc != null)
            {
                tblAsset assetDelete = Context.tblAssets.Find(tid);
                Context.tblAssets.Remove(assetDelete);
                Context.SaveChanges();

                //Confirm that the asset was successfully deleted.
                var chk = (from i in db.tblAssets
                           where i.AssetID == tid
                           select i).ToList();
                if (chk.Count() == 0)
                {
                    string message = "Asset was successfully deleted.";
                    Response.Write("<script language='javascript'>window.alert('" + message + "');window.location='AssetRecord'</script>");
                }
                else
                {
                    string message = "Asset could not be deleted.";
                    Response.Write("<script language='javascript'>window.alert('" + message + "');window.location='AssetRecord'</script>");
                }
            }
        }
    }

    protected void AssetRecordListView_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getData();
        hideAssetRecord.Visible = true;
    }
}