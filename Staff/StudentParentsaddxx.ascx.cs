using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Include_StudentParentsadd : System.Web.UI.UserControl
{
    private string photourl, DocUrl1, DocUrl2, ext, ext1, ext2;
    private string uname, upass, passid, role;
    private string fname, lname, mobile, email, status, username, comname, passportno, appvname, appvemail, appvmobile;
    private string subacct, subacctpwd, ownermail, sendto, msgtype, message, senderid, apicommand;
    private int maxid, sno, count = 0;
    HttpCookie user = HttpContext.Current.Request.Cookies["LoginInfo"];
    private string UserName, sname, RoleDesc, staffPosition, ICNO;
    private int RoleId, StaffID, TeacherLevelId, SchoolId;
    SqlConnection Conn = new SqlConnection(ConfigurationManager.AppSettings["ConnectionString"]);

    autonotificationEntities db = new autonotificationEntities();

    private string id, stnum;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            RoleId = Convert.ToInt32(user.Values["RoleId"]);
            sname = user.Values["sname"];
            UserName = user.Values["UserName"];
            ICNO = user.Values["ICNO"];
            RoleDesc = user.Values["RoleDesc"];
            staffPosition = user.Values["staffPosition"];
            StaffID = Convert.ToInt32(user.Values["StaffID"]);
            SchoolId = Convert.ToInt32(user.Values["SchoolId"]);

            if (!IsPostBack)
            {
                
                getData();
                SetInitialRow();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
       

    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

    }

    public string GetLast(string source, int length)
    {
        if (length >= source.Length)
            return source;
        return source.Substring(source.Length - length);
    }

    protected void getData()
    {
        try
        {
            var rec = (from i in db.Customers
                       orderby i.CustomerID descending
                       select new
                       {
                           i.CustomerID,
                           i.FirstName,
                           i.LastName,
                           i.PhoneNo1,
                           i.PhoneNo2,
                           i.Request,
                           i.EmailAddress,
                           i.DateAdded
                       }).ToList();

            if (rec.Count() > 0)
            {
                grdSiblingRecords.DataSource = rec;
                grdSiblingRecords.DataBind();
            }

            foreach (ListViewItem lv in grdSiblingRecords.Items)
            {
                DropDownList ddlCustomerInterest = (DropDownList)lv.FindControl("ddlCustomerInterest");
                //TextBox txtStudentClass = (TextBox)lv.FindControl("txtStudentClass");
                //TextBox txtStudentLevel = (TextBox)lv.FindControl("txtStudentLevel");


                var intr = (from i in db.CustomerInterests
                            select new
                            {
                                i.CustomerInterestID,
                                i.CustomerDescription
                            }).ToList();

                if (intr.Count() > 0)
                {
                    ddlCustomerInterest.DataSource = intr;
                    ddlCustomerInterest.DataValueField = "CustomerInterestID";
                    ddlCustomerInterest.DataTextField = "CustomerDescription";
                    ddlCustomerInterest.DataBind();
                    ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
                }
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

    protected void cancelButton2_Click1(object sender, EventArgs e)
    {
        Response.Redirect("StudentParentView.aspx");
    }

    protected void ddldetails_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void Submit(object sender, EventArgs e)
    {
        //try
        //{
        foreach (ListViewItem lv in gvStudentSigblings.Items)
        {
            TextBox txtSearch = (TextBox)lv.FindControl("txtSearch");
            TextBox txtStudentClass = (TextBox)lv.FindControl("txtStudentClass");
            TextBox txtStudentLevel = (TextBox)lv.FindControl("txtStudentLevel");

        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlCustomerInterest", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPhoneNo", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPhoneNo2", typeof(string)));
        dt.Columns.Add(new DataColumn("txtFirstName", typeof(string)));
        dt.Columns.Add(new DataColumn("txtLastName", typeof(string)));
        dt.Columns.Add(new DataColumn("txtAddress", typeof(string)));
        dt.Columns.Add(new DataColumn("txtEmail", typeof(string)));
        dt.Columns.Add(new DataColumn("txtRequest", typeof(string)));
        dt.Columns.Add(new DataColumn("hfCustomerID", typeof(string)));
        dr = dt.NewRow();

        int id = 0;

        if (grdSiblingRecords.Items.Count > 0)
            id = grdSiblingRecords.Items.Count + 1;
        else
            id = 1;
        dr["RowNumber"] = id;

        dr["ddlCustomerInterest"] = string.Empty;
        dr["txtPhoneNo"] = string.Empty;
        dr["txtPhoneNo2"] = string.Empty;
        dr["txtFirstName"] = string.Empty;
        dr["txtLastName"] = string.Empty;
        dr["txtAddress"] = string.Empty;
        dr["txtEmail"] = string.Empty;
        dr["txtRequest"] = string.Empty;
        dr["hfCustomerID"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        gvStudentSigblings.DataSource = dt;
        gvStudentSigblings.DataBind();

        foreach (ListViewItem lv in grdSiblingRecords.Items)
        {
            DropDownList ddlCustomerInterest = (DropDownList)lv.FindControl("ddlCustomerInterest");
            //TextBox txtStudentClass = (TextBox)lv.FindControl("txtStudentClass");
            //TextBox txtStudentLevel = (TextBox)lv.FindControl("txtStudentLevel");


            var intr = (from i in db.CustomerInterests
                        select new
                        {
                            i.CustomerInterestID,
                            i.CustomerDescription
                        }).ToList();

            if (intr.Count() > 0)
            {
                ddlCustomerInterest.DataSource = intr;
                ddlCustomerInterest.DataValueField = "CustomerInterestID";
                ddlCustomerInterest.DataTextField = "CustomerDescription";
                ddlCustomerInterest.DataBind();
                ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
            }
        }

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }

    protected void gvStudentSigblings_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
            
        
    }
    protected void gvStudentSigblings_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //
    }

    private void AddNewRowToGrid()
    {
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                int newrow = 0;
                for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                {
                    HiddenField hfCustomerID = (gvStudentSigblings.Items[u].FindControl("hfCustomerID") as HiddenField);
                    TextBox ddlCustomerInterest = (gvStudentSigblings.Items[u].FindControl("ddlCustomerInterest") as TextBox);
                    TextBox txtPhoneNo = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo") as TextBox);
                    TextBox txtPhoneNo2 = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo2") as TextBox);
                    TextBox txtFirstName = (gvStudentSigblings.Items[u].FindControl("txtFirstName") as TextBox);
                    TextBox txtLastName = (gvStudentSigblings.Items[u].FindControl("txtLastName") as TextBox);
                    TextBox txtAddress = (gvStudentSigblings.Items[u].FindControl("txtAddress") as TextBox);
                    TextBox txtEmail = (gvStudentSigblings.Items[u].FindControl("txtEmail") as TextBox);
                    TextBox txtRequest = (gvStudentSigblings.Items[u].FindControl("txtRequest") as TextBox);
                    drCurrentRow = dtCurrentTable.NewRow();

                    int id = 0;

                    if (grdSiblingRecords.Items.Count > 0)
                        id = grdSiblingRecords.Items.Count;

                    if (gvStudentSigblings.Items.Count > 0)
                    {
                        newrow = gvStudentSigblings.Items.Count;
                        drCurrentRow["RowNumber"] = newrow + id + 1;
                    }
                    else
                    {
                        drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + id + 1;
                        newrow = gvStudentSigblings.Items.Count;
                    }

                    dtCurrentTable.Rows[u]["hfCustomerID"] = hfCustomerID.Value;
                    dtCurrentTable.Rows[u]["ddlCustomerInterest"] = ddlCustomerInterest.Text;
                    dtCurrentTable.Rows[u]["txtPhoneNo"] = txtPhoneNo.Text;
                    dtCurrentTable.Rows[u]["txtPhoneNo2"] = txtPhoneNo2.Text;
                    dtCurrentTable.Rows[u]["txtFirstName"] = txtFirstName.Text;
                    dtCurrentTable.Rows[u]["txtLastName"] = txtLastName.Text;
                    dtCurrentTable.Rows[u]["txtAddress"] = txtAddress.Text;
                    dtCurrentTable.Rows[u]["txtEmail"] = txtEmail.Text;
                    dtCurrentTable.Rows[u]["txtRequest"] = txtRequest.Text;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                gvStudentSigblings.DataSource = dtCurrentTable;
                gvStudentSigblings.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int u = 0; u <= dt.Rows.Count - 1; u++)
                {
                    //HiddenField hfStudentId = (gvStudentSigblings.Items[u].FindControl("hfStudentId") as HiddenField);
                    //TextBox txtSearch = (gvStudentSigblings.Items[u].FindControl("txtSearch") as TextBox);
                    //TextBox txtStudentClass = (gvStudentSigblings.Items[u].FindControl("txtStudentClass") as TextBox);
                    //TextBox txtStudentLevel = (gvStudentSigblings.Items[u].FindControl("txtStudentLevel") as TextBox);


                    HiddenField hfCustomerID = (gvStudentSigblings.Items[u].FindControl("hfCustomerID") as HiddenField);
                    TextBox ddlCustomerInterest = (gvStudentSigblings.Items[u].FindControl("ddlCustomerInterest") as TextBox);
                    TextBox txtPhoneNo = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo") as TextBox);
                    TextBox txtPhoneNo2 = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo2") as TextBox);
                    TextBox txtFirstName = (gvStudentSigblings.Items[u].FindControl("txtFirstName") as TextBox);
                    TextBox txtLastName = (gvStudentSigblings.Items[u].FindControl("txtLastName") as TextBox);
                    TextBox txtAddress = (gvStudentSigblings.Items[u].FindControl("txtAddress") as TextBox);
                    TextBox txtEmail = (gvStudentSigblings.Items[u].FindControl("txtEmail") as TextBox);
                    TextBox txtRequest = (gvStudentSigblings.Items[u].FindControl("txtRequest") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        hfCustomerID.Value = dt.Rows[u]["hfCustomerID"].ToString();
                        ddlCustomerInterest.Text = dt.Rows[u]["ddlCustomerInterest"].ToString();
                        txtPhoneNo.Text = dt.Rows[u]["txtPhoneNo"].ToString();
                        txtPhoneNo2.Text = dt.Rows[u]["txtPhoneNo2"].ToString();
                        txtFirstName.Text = dt.Rows[u]["txtFirstName"].ToString();
                        txtLastName.Text = dt.Rows[u]["txtLastName"].ToString();
                        txtAddress.Text = dt.Rows[u]["txtAddress"].ToString();
                        txtEmail.Text = dt.Rows[u]["txtEmail"].ToString();
                        txtRequest.Text = dt.Rows[u]["txtRequest"].ToString();

                        
                    }

                    rowIndex++;
                }
            }
        }
    }


    protected void AddSibling(int StudParentId)
    {
        //try
        //{
        //    foreach (ListViewItem lv in gvStudentSigblings.Items)
        //    {
        //        HiddenField hfStudentId = (HiddenField)lv.FindControl("hfStudentId");
        //        TextBox txtSearch = (TextBox)lv.FindControl("txtSearch");
        //        TextBox txtStudentClass = (TextBox)lv.FindControl("txtStudentClass");
        //        TextBox txtStudentLevel = (TextBox)lv.FindControl("txtStudentLevel");

        //        if (!string.IsNullOrEmpty(hfStudentId.Value) && !string.IsNullOrEmpty(txtSearch.Text))
        //        {

        //        }
        //    }

        //    if (count > 0)
        //    {
        //        string newstud = count + " siblings were successfully saved. You will be redirected to view parents information.";
        //        Response.Write("<script language='javascript'>window.alert('" + newstud + "');window.location='/Aadm/StudentParentview.aspx';</script>");
        //    }
        //    else
        //    {

        //    }
        //}
        //catch (Exception ex)
        //{


        //}
    }

    protected void chkHideSubj_CheckedChanged(object sender, EventArgs e)
    {
            SetInitialRow();
       
    }

    protected string getSName(string id)
    {
    //    string sname = string.Empty;

        return sname;
    }

    protected void getSiblingsPrevData()
    {
        if (this.Page.Request["PID"] != null)
        {
            passid = (string)this.Page.Request["PID"];//Coming From StudentParentView Page to Edit Record.

            int pid = Convert.ToInt32(passid);
        }
    }
}