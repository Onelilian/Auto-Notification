using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Autonotification;
using System.Web.Security;
using System.Data;

public partial class include_ProductCategoryuc : System.Web.UI.UserControl
{
    private string passid;
    private string recipientEmail = "", CName = string.Empty, EmployeeNo = string.Empty, Password = string.Empty;
    private int ix = 0, failedRec = 0;
    private string ext;
    private string photourl = null, filetype = string.Empty, Mesage = string.Empty;
    autonotificationEntities db = new autonotificationEntities();
    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];
    string staffName, userName;
    int userId, staffCatId;
    int servattId, countInserted = 0;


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
                string Message = "Your session has expired. You will be redirected to the login page to re-login.";
                Response.Write("<script language='javascript'>window.alert(' " + Message + "');</script>");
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
        if (this.Page.Request["passid"] != null)
        {
            passid = Convert.ToString(this.Page.Request["passid"]);

            if (!string.IsNullOrEmpty(passid))
            {
                int assetID = Convert.ToInt32(passid);

                ////Pull details of the selected asset from the asset table.
                var ast = (from i in db.tblAssets
                           where i.AssetID == assetID
                           select i).ToList().SingleOrDefault();

                if (ast != null)
                {
                    txtAssetDesc.Text = ast.AssetName;
                    txtAmountpurchased.Text = Convert.ToString(ast.AmountPurchased);
                    if (ast.PurchasedDate != null)
                        txtPurchasedDate.Text =Convert.ToDateTime(ast.PurchasedDate).ToString("yyyy-MM-dd");
                    if (ast.NextServiceDate != null)
                        txtNextDate.Text = Convert.ToDateTime(ast.NextServiceDate).ToString("yyyy-MM-dd");
                    if(ast.LastServiceDate!=null)
                    txtServiceDate.Text = Convert.ToDateTime(ast.LastServiceDate).ToString("yyyy-MM-dd");

                    hideNoAssets.Visible = false;
                    hideAssetListView.Visible = false;
                    hideEditAsset.Visible = true;
                    buttonHide.Visible = true;
                    AddEdit.InnerText = "EDIT ASSET";
                    SubmitButton.InnerText = "Edit";
                    txtAssetDesc.Enabled = false;
                    txtAmountpurchased.Enabled = false;
                    txtPurchasedDate.Enabled = false;
                    txtNextDate.Enabled = false;
                    txtServiceDate.Enabled = false;
                    txtAssetDesc.CssClass = "form-control";
                    txtAmountpurchased.CssClass = "form-control";
                    txtPurchasedDate.CssClass = "form-control";
                    txtNextDate.CssClass = "form-control";
                    txtServiceDate.CssClass = "form-control";
                    FileUpload.Enabled = false;
                    FileUpload.CssClass = "form-control";
                    FileUpload.BackColor = System.Drawing.Color.White;
                    txtAmountpurchased.BackColor = System.Drawing.Color.White;
                    txtPurchasedDate.BackColor = System.Drawing.Color.White;
                    txtNextDate.BackColor = System.Drawing.Color.White;
                    txtServiceDate.BackColor = System.Drawing.Color.White;
                    txtAssetDesc.BackColor = System.Drawing.Color.White;
                }
            }
        }
    }

    protected void ddlNoAssets_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = string.Empty;

            if (ddlNoAssets.SelectedItem.Text != "Select")
            {
                GenerateRows(Convert.ToInt32(ddlNoAssets.SelectedValue));
                hideAssetListView.Visible = true;
                hideRequiredMsg.Visible = true;
                MessageLabel.Text = "";
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }

    void GenerateRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();
            workTable.Columns.Add("txtAssetDescription", typeof(System.String));
            workTable.Columns.Add("PurchasedDate", typeof(System.String));
            workTable.Columns.Add("ServiceDate", typeof(System.String));
            workTable.Columns.Add("NextDate", typeof(System.String));
            workTable.Columns.Add("Amountpurchased", typeof(System.String));
            workTable.Columns.Add("AssetImage", typeof(System.String));

            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["txtAssetDescription"] = string.Empty;
                workRow["PurchasedDate"] = string.Empty;
                workRow["ServiceDate"] = string.Empty;
                workRow["NextDate"] = string.Empty;
                workRow["Amountpurchased"] = string.Empty;
                workRow["AssetImage"] = string.Empty;
                workTable.Rows.Add(workRow);
            }

            if (workTable.Rows.Count > 0)
            {
                AssetListView.DataSource = workTable;
                AssetListView.DataBind();
                buttonHide.Visible = true;
            }
        }
        catch (Exception a)
        {
            string Message = "An error occured while attempting to generate rows for asset(s).";
            Response.Write("<script language='javascript'>window.alert(' " + Message + "');</script>");
        }
    }

    protected string GetNumber()
    {
        string id = "";
        Random pr = new Random();
        int pass;

        pass = pr.Next(10000);
        id = pass.ToString() + DateTime.Today.Day.ToString();
        return id;

    }

    protected void SubmitButton_ServerClick(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        if (SubmitButton.InnerText == "Submit")
        {
            try
            {
                //if (this.Page.IsValid)
                //{
                foreach (ListViewItem g in AssetListView.Items)
                {
                    TextBox txtAssetDescription = (TextBox)g.FindControl("txtAssetDescription");
                    TextBox Amountpurchased = (TextBox)g.FindControl("Amountpurchased");
                    TextBox NextDate = (TextBox)g.FindControl("NextDate");
                    TextBox ServiceDate = (TextBox)g.FindControl("ServiceDate");
                    TextBox PurchasedDate = (TextBox)g.FindControl("PurchasedDate"); ;
                    FileUpload AssetImage = (FileUpload)g.FindControl("AssetImage");

                    string assetDesc = txtAssetDescription.Text;
                    string Amountpurchase = Amountpurchased.Text;
                    string NextDat = NextDate.Text;
                    string ServiceDat = ServiceDate.Text;
                    string PurchasedDat = PurchasedDate.Text;
                    if (AssetImage.HasFile == true)
                    {
                        string Mesage = string.Empty;
                        HttpPostedFile postfiles = AssetImage.PostedFile;
                        filetype = System.IO.Path.GetExtension(AssetImage.PostedFile.FileName);
                        if (filetype.ToLower() == ".png" || filetype.ToLower() == ".jpg" || filetype.ToLower() == ".jpeg" || filetype.ToLower() == ".gif")
                        {
                            //Get The File Size In Bite  
                            double filesize = postfiles.ContentLength;
                            if (filesize < (1048576))
                            {
                                ext = ".png";
                                string serverfolder = string.Empty;
                                string serverpath = string.Empty;
                                photourl = Request.ApplicationPath + "AssetImg/" + txtAssetDescription.Text + ext;
                                // Adding File Into Scecific Folder Depend On his Extension  
                                switch (filetype)
                                {
                                    case ".png":
                                    case ".gif":
                                    case ".jpg":
                                    case ".jpeg":
                                        break;
                                }

                                object strFileName = AssetImage.PostedFile.FileName;
                                AssetImage.PostedFile.SaveAs(Server.MapPath(photourl));
                            } // End of filesize
                            else
                            {
                                Mesage += "[" + postfiles.FileName + "]- file not uploded size is greater then(1)MB.<br/>Your File Size is(" + (filesize / (1024 * 1034)) + ") MB </br>";
                                Response.Write("<script language='javascript'>window.alert('" + Mesage + "');</script>");
                            }
                        } // End of Filetype
                        else
                        {
                            Mesage += "[" + postfiles.FileName + "]- file type must be image file<br/>";
                            Response.Write("<script language='javascript'>window.alert('" + Mesage + "');</script>");
                        }
                    }

                    if (!string.IsNullOrEmpty(assetDesc))
                        insertData(assetDesc, photourl, Amountpurchase, PurchasedDat, ServiceDat, NextDat);
                }

                //The number of rows in the ListView.
                int noRecords = AssetListView.Items.Count;

                if (countInserted > 0)
                {
                    if (noRecords == ix)
                    {
                        if (noRecords == 1)//Singular form message
                        {
                            string Message = noRecords + " asset was successfully added.";
                            Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                        }
                        else if (noRecords > 1)//Plural form message
                        {
                            string Message = noRecords + " assets were successfully added.";
                            Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                        }
                    }
                    else if (noRecords > 0 && noRecords > ix && ix > 0)//Some categories/a category was inserted but not ALL.
                    {
                        if (ix == 1)//Only one record.
                        {
                            string Message = ix + " asset was successfully added out of the " + noRecords + " assets.";
                            Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                        }
                        else if (ix > 1)//More than one record.
                        {
                            string Message = ix + " assets were successfully added out of the " + noRecords + " assets.";
                            Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                        }
                    }
                    else
                    {
                        //No category was inserted.
                        string Message = "Unable to add asset(s). Possible Reason: Asset(s) description already exist.";
                        Response.Write("<script language='javascript'>window.alert(' " + Message + "');</script>");
                    }
                }
                else
                {
                    MessageLabel.Text = "No asset record was inserted into the database. Reason: No description was supplied.";
                    MessageLabel.Focus();
                }
                //}
                //else
                //{
                //    string Message = "Please ensure that all required fields are filled and has valid data.";
                //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                //}
            }
            catch (Exception ex)
            {
                string Message = "An error which was not handled by the application occured, hence, asset(s) was/were not created.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        else if (SubmitButton.InnerText == "Edit")
        {
            SubmitButton.InnerText = "Save";
            txtAssetDesc.Enabled = true;
            txtAmountpurchased.Enabled = true;
            txtPurchasedDate.Enabled = true;
            txtNextDate.Enabled = true;
            txtServiceDate.Enabled = true;
            FileUpload.Enabled = true;
        }
        else if (SubmitButton.InnerText == "Save")
        {
            //try
            //{
            if (this.Page.IsValid)
            {
                if (this.Page.Request["passid"] != null)
                {
                    if (FileUpload.HasFile == true)
                    {
                        string Mesage = string.Empty;
                        HttpPostedFile postfiles = FileUpload.PostedFile;
                        filetype = System.IO.Path.GetExtension(FileUpload.PostedFile.FileName);
                        if (filetype.ToLower() == ".png" || filetype.ToLower() == ".jpg" || filetype.ToLower() == ".jpeg" || filetype.ToLower() == ".gif")
                        {
                            //Get The File Size In Bite  
                            double filesize = postfiles.ContentLength;
                            if (filesize < (1048576))
                            {
                                ext = ".png";
                                string serverfolder = string.Empty;
                                string serverpath = string.Empty;
                                photourl = Request.ApplicationPath + "AssetImg/" + txtAssetDesc.Text + ext;
                                // Adding File Into Scecific Folder Depend On his Extension  
                                switch (filetype)
                                {
                                    case ".png":
                                    case ".gif":
                                    case ".jpg":
                                    case ".jpeg":
                                        break;
                                }

                                object strFileName = FileUpload.PostedFile.FileName;
                                FileUpload.PostedFile.SaveAs(Server.MapPath(photourl));
                            } // End of filesize
                            else
                            {
                                Mesage += "[" + postfiles.FileName + "]- file not uploded size is greater then(1)MB.<br/>Your File Size is(" + (filesize / (1024 * 1034)) + ") MB </br>";
                                Response.Write("<script language='javascript'>window.alert('" + Mesage + "');</script>");
                            }
                        } // End of Filetype
                        else
                        {
                            Mesage += "[" + postfiles.FileName + "]- file type must be image file<br/>";
                            Response.Write("<script language='javascript'>window.alert('" + Mesage + "');</script>");
                        }
                    }

                    passid = Convert.ToString(this.Page.Request["passid"]);
                    int assetID = 0;

                    if (!string.IsNullOrEmpty(passid))
                    {
                        assetID = Convert.ToInt32(passid);
                        string assetName = txtAssetDesc.Text;

                        //Check if Asset Name Exists.
                        var chk = (from i in db.tblAssets
                                   where i.AssetName == assetName
                                   select i).ToList().SingleOrDefault();
                        if (chk == null)
                        {
                            var ast = (from i in db.tblAssets
                                       where i.AssetID == assetID
                                       select i).ToList().SingleOrDefault();

                            if (ast != null)
                            {
                                ast.AssetName = txtAssetDesc.Text;
                                ast.AmountPurchased = Convert.ToDecimal(txtAmountpurchased.Text);
                                if (txtPurchasedDate.Text != "")
                                    ast.PurchasedDate = Convert.ToDateTime(txtPurchasedDate.Text);
                                if (txtServiceDate.Text != "")
                                    ast.LastServiceDate = Convert.ToDateTime(txtServiceDate.Text);
                                if (txtNextDate.Text != "")
                                    ast.NextServiceDate = Convert.ToDateTime(txtNextDate.Text);
                                if (FileUpload.HasFile == true)
                                {
                                    this.FileUpload.PostedFile.SaveAs(Server.MapPath(photourl));
                                    //local system
                                    ast.AssetImage = photourl;
                                }
                                ast.ModifiedBy = userId;
                                ast.ModifiedDate = DateTime.Now.Date;

                                db.SaveChanges();

                                if (ast.AssetID > 0)
                                {


                                    string Message = "Asset was successfully updated.";
                                    Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                                }
                                else
                                {
                                    string Message = "Ubable to update asset.";
                                    Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                                }
                            }
                        }
                        else
                        {
                            //Image was attached, Update Image Only but not Asset Name.
                            if (FileUpload.HasFile == true)
                            {
                                var ast = (from i in db.tblAssets
                                           where i.AssetID == assetID
                                           select i).ToList().SingleOrDefault();

                                if (ast != null)
                                {
                                    this.FileUpload.PostedFile.SaveAs(Server.MapPath(photourl));
                                    //local system
                                    ast.AssetImage = photourl;
                                    ast.ModifiedBy = userId;
                                    ast.ModifiedDate = DateTime.Now.Date;

                                    db.SaveChanges();

                                    if (ast.AssetID > 0)
                                    {
                                        string Message = "Asset image was successfully updated.";
                                        Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                                    }
                                    else
                                    {
                                        string Message = "Unable to update asset image.";
                                        Response.Write("<script language='javascript'>window.alert(' " + Message + "');window.location='AssetRecord';</script>");
                                    }
                                }
                            }
                            else
                            {
                                string Message = "Asset with name " + txtAssetDesc.Text + " already exist";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                            }
                        }
                    }
                }
            }
            else
            {
                string Message = "Please ensure that all required fields are filled and has valid data.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            //}
            //catch (Exception ex)
            //{
            //    string Message = "An error which was not handled by the application occured, hence, item category was not updated.";
            //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            //}
        }
    }

    protected void insertData(string AssetDesc, string AssetImage, string Amtpurchased, string PurchDate, string ServDate, string NtDate)
    {
        tblAsset pc = new tblAsset();
        pc.AssetName = AssetDesc;
        pc.AmountPurchased = Convert.ToDecimal(Amtpurchased);
        if (PurchDate != "")
            pc.PurchasedDate = Convert.ToDateTime(PurchDate);
        if (ServDate != "")
            pc.LastServiceDate = Convert.ToDateTime(ServDate);
        if (NtDate != "")
            pc.NextServiceDate = Convert.ToDateTime(NtDate);
        pc.CreatedBy = userId;
        pc.StaffID = userId;
        pc.CreatedDate = DateTime.Now.Date;
        if (!string.IsNullOrEmpty(AssetImage))
            pc.AssetImage = AssetImage;

        //Check if Asset Name does not exist
        var chk = (from i in db.tblAssets
                   where i.AssetName == AssetDesc
                   select i).ToList();

        if (chk.Count() == 0)//Asset Name is Unique. Insert
        {
            db.tblAssets.Add(pc);
            db.SaveChanges();

            //Increment insertedRow Count
            ix = ix + 1;
            countInserted += 1;
        }
        else
        {
            //do not insert.
        }
    }

    protected void btnCancel_ServerClick(object sender, EventArgs e)
    {
        if (this.Page.Request["passid"] != null)
            Response.Redirect("AssetRecord");
        else
            Response.Redirect("Asset");
    }
}