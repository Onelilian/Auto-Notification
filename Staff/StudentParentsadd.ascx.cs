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
using System.Web.UI.HtmlControls;

public partial class Include_StudentParentsadd : System.Web.UI.UserControl
{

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

                SetInitialRow();
                BindDropDownLists();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }

    private string FormatPhoneNumber(string phoneNumber)
    {
        if (phoneNumber.StartsWith("0"))
        {
            phoneNumber = "234" + phoneNumber.Substring(1);
        }
        return phoneNumber;
    }
    private string unFormatPhoneNumber(string phoneNumber)
    {
        if (phoneNumber.StartsWith("234"))
        {
            phoneNumber = "0" + phoneNumber.Substring(3);
        }
        return phoneNumber;
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        //MessageLabel.Text = string.Empty;
        var phoneNoPattern = new System.Text.RegularExpressions.Regex(@"^0[789][01]\d{8}$");
        var emailPattern = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        try
        {
            int insertedRec = 0;

            foreach (ListViewItem lv in gvStudentSigblings.Items)
            {
                HiddenField hfCustomerId = (HiddenField)lv.FindControl("hfCustomerId");
                // DropDownList ddlCustomerInterest = (DropDownList)lv.FindControl("ddlCustomerInterest");
                DropDownList ddlmarrista = (DropDownList)lv.FindControl("ddlmarrista");
                DropDownList ddlgender = (DropDownList)lv.FindControl("ddlgender");
                TextBox custDate = (TextBox)lv.FindControl("custDate");
                TextBox txtFirstName = (TextBox)lv.FindControl("txtFirstName");
                TextBox txtLastName = (TextBox)lv.FindControl("txtLastName");
                TextBox txtPhoneNo = (TextBox)lv.FindControl("txtPhoneNo");
                TextBox txtPhoneNo2 = (TextBox)lv.FindControl("txtPhoneNo2");
                TextBox txtAddress = (TextBox)lv.FindControl("txtAddress");
                TextBox txtEmail = (TextBox)lv.FindControl("txtEmail");
                TextBox TextBox1 = (TextBox)lv.FindControl("TextBox1");

                //if (ddlCustomerInterest.SelectedItem.Text == "Select Interest")
                //{
                //    MessageLabel.Text = "Please select customer interest.";
                //    MessageLabel.Focus();
                //    return;
                //}

                if (!string.IsNullOrEmpty(txtPhoneNo.Text))
                {


                    string formattedPhone1 = FormatPhoneNumber(txtPhoneNo.Text);
                    string formattedPhone2 = FormatPhoneNumber(txtPhoneNo2.Text);

                    var chk = (from i in db.Customers
                               where i.PhoneNo1 == formattedPhone1
                               select i).SingleOrDefault();

                    if (chk == null)
                    {
                        Customer cust = new Customer();
                        cust.FirstName = txtFirstName.Text;
                        cust.LastName = txtLastName.Text;
                        cust.PhoneNo1 = formattedPhone1;
                        cust.PhoneNo2 = formattedPhone2;
                        cust.Address = txtAddress.Text;
                        cust.EmailAddress = txtEmail.Text;
                        cust.Request = TextBox1.Text;
                        cust.DateAdded = DateTime.UtcNow.AddHours(1);
                        cust.Year = DateTime.UtcNow.AddHours(1).Year;
                        cust.Month = DateTime.UtcNow.AddHours(1).Month;
                        // cust.CustomerInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
                        cust.Gender = ddlgender.SelectedValue;
                        cust.Status = "Guest";
                        cust.MaritalStatus = ddlmarrista.SelectedValue;
                        if (custDate.Text == "")
                            custDate.Text = null;
                        else
                            cust.DOB = Convert.ToDateTime(custDate.Text);

                        db.Customers.Add(cust);
                        db.SaveChanges();
                        insertedRec += 1;

                    }
                    else
                    {
                        //MessageLabel.Text = "Phone number already exists.";
                        //MessageLabel.Focus();
                        string Message = "Phone number already exists";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                }

            }



            if (insertedRec > 0)
            {
                string Message = string.Empty;

                if (insertedRec > 1)
                {
                    Message = insertedRec + " customer records were successfully created.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/Staff/Customer';</script>");
                }
                else
                {
                    Message = insertedRec + " customer record was successfully created.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/Staff/Customer';</script>");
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
        Response.Redirect("Customer.aspx");
    }

    public string GetLast(string source, int length)
    {
        if (length >= source.Length)
            return source;
        return source.Substring(source.Length - length);
    }

    protected void BindDropDownLists()
    {

        var intr = (from i in db.CustomerInterests
                    select new
                    {
                        i.CustomerInterestID,
                        i.CustomerDescription
                    }).ToList();
        foreach (ListViewItem lv in gvStudentSigblings.Items)
        {

            //DropDownList ddlCustomerInterest = (DropDownList)lv.FindControl("ddlCustomerInterest");
            //DropDownList ddlgender = (DropDownList)lv.FindControl("ddlgender");
            //if (ddlCustomerInterest != null)
            //{
            //    ddlCustomerInterest.DataSource = intr;
            //    ddlCustomerInterest.DataValueField = "CustomerInterestID";
            //    ddlCustomerInterest.DataTextField = "CustomerDescription";
            //    ddlCustomerInterest.DataBind();
            //    ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
            //}
            //ddlgender.Items.Insert(0, new ListItem("Select Gender"));
            //ddlgender.Items.Insert(1, new ListItem("Female", "F"));
            //ddlgender.Items.Insert(2, new ListItem("Male", "M"));
        }
    }



    protected void generateParUserName()
    {

    }

    protected void cancelButton2_Click1(object sender, EventArgs e)
    {
        Response.Redirect("Customer.aspx");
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
            HiddenField hfCustomerId = (HiddenField)lv.FindControl("hfCustomerId");
            // DropDownList ddlCustomerInterest = (DropDownList)lv.FindControl("ddlCustomerInterest");
            DropDownList ddlgender = (DropDownList)lv.FindControl("ddlgender");
            DropDownList ddlmarrista = (DropDownList)lv.FindControl("ddlmarri");
            TextBox custDate = (TextBox)lv.FindControl("custDate");
            TextBox txtFirstName = (TextBox)lv.FindControl("txtFirstName");
            TextBox txtLastName = (TextBox)lv.FindControl("txtLastName");
            TextBox txtPhoneNo = (TextBox)lv.FindControl("txtPhoneNo");
            TextBox txtPhoneNo2 = (TextBox)lv.FindControl("txtPhoneNo2");
            TextBox txtAddress = (TextBox)lv.FindControl("txtAddress");
            TextBox txtEmail = (TextBox)lv.FindControl("txtEmail");
            TextBox TextBox1 = (TextBox)lv.FindControl("TextBox1");

            //if (!string.IsNullOrEmpty(hfStudentId.Value))
            //{
            //    string StudentName = Request.Form[txtSearch.UniqueID];
            //    int StudentID = Convert.ToInt32(hfStudentId.Value);

            //    var cu = (from m in db.Customers
            //              //where m.StudentID == StudentID
            //              select m).ToList().SingleOrDefault();

            //    if (cu != null)
            //    {

            //        hideStudentListView.Visible = true;
            //    }
            //    else
            //    {
            //        hideStudentListView.Visible = false;

            //    }

            //    int? StId = Convert.ToInt32(hfStudentId.Value);

            //    var stu = (from u in db.Students
            //               where u.StudentID == StId
            //               select u).SingleOrDefault();
            //    if (stu != null)
            //    {
            //        if (stu.ClassdefID > 0)
            //        {
            //            var cl = (from k in db.ClassDefinitions
            //                      where k.ClassdefID == stu.ClassdefID
            //                      select k).SingleOrDefault();

            //            txtStudentClass.Text = cl.ClassdefDescription.ToUpper();
            //        }

            //        if (stu.CurrentLevelId != null)
            //        {
            //            var sl = (from u in db.StudentLevels
            //                      where u.StudentLevelId == stu.CurrentLevelId
            //                      select u).SingleOrDefault();

            //            txtStudentLevel.Text = sl.StudentLevelDesc;
            //        }

            //    }
            //}
        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        //  dt.Columns.Add(new DataColumn("ddlCustomerInterest", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlgender", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlmarrista", typeof(string)));
        dt.Columns.Add(new DataColumn("custDate", typeof(string)));
        dt.Columns.Add(new DataColumn("txtFirstName", typeof(string)));
        dt.Columns.Add(new DataColumn("txtLastName", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPhoneNo", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPhoneNo2", typeof(string)));
        dt.Columns.Add(new DataColumn("txtAddress", typeof(string)));
        dt.Columns.Add(new DataColumn("txtEmail", typeof(string)));
        dt.Columns.Add(new DataColumn("TextBox1", typeof(string)));
        dt.Columns.Add(new DataColumn("hfCustomerId", typeof(string)));
        dr = dt.NewRow();

        int id = 0;

        if (grdSiblingRecords.Items.Count > 0)
            id = grdSiblingRecords.Items.Count + 1;
        else
            id = 1;
        dr["RowNumber"] = id;

        // dr["ddlCustomerInterest"] = string.Empty;
        dr["ddlgender"] = string.Empty;
        dr["ddlmarrista"] = string.Empty;
        dr["custDate"] = string.Empty;
        dr["txtPhoneNo"] = string.Empty;
        dr["txtPhoneNo2"] = string.Empty;
        dr["txtFirstName"] = string.Empty;
        dr["txtLastName"] = string.Empty;
        dr["txtAddress"] = string.Empty;
        dr["txtEmail"] = string.Empty;
        dr["TextBox1"] = string.Empty;
        dr["hfCustomerID"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        gvStudentSigblings.DataSource = dt;
        gvStudentSigblings.DataBind();

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }

    protected void gvStudentSigblings_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            //DropDownList ddlCustomerInterest = (DropDownList)e.Item.FindControl("ddlCustomerInterest");
            //if (ddlCustomerInterest != null)
            //{
            //    var interests = (from i in db.CustomerInterests
            //                     select new
            //                     {
            //                         i.CustomerInterestID,
            //                         i.CustomerDescription
            //                     }).ToList();

            //    ddlCustomerInterest.DataSource = interests;
            //    ddlCustomerInterest.DataValueField = "CustomerInterestID";
            //    ddlCustomerInterest.DataTextField = "CustomerDescription";
            //    ddlCustomerInterest.DataBind();
            //    ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
            //}
            DropDownList ddlgender = (DropDownList)e.Item.FindControl("ddlgender");

            ddlgender.Items.Insert(0, new ListItem("Select Gender"));
            ddlgender.Items.Insert(1, new ListItem("Female", "F"));
            ddlgender.Items.Insert(2, new ListItem("Male", "M"));

            DropDownList ddlmarrista = (DropDownList)e.Item.FindControl("ddlmarrista");

            ddlmarrista.Items.Insert(0, new ListItem("Select Marrital Status"));
            ddlmarrista.Items.Insert(1, new ListItem("Single", "Single"));
            ddlmarrista.Items.Insert(2, new ListItem("Married", "Married"));
            ddlmarrista.Items.Insert(3, new ListItem("Widow", "Widow"));
        }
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
                    //DropDownList ddlCustomerInterest = (gvStudentSigblings.Items[u].FindControl("ddlCustomerInterest") as DropDownList);
                    DropDownList ddlgender = (gvStudentSigblings.Items[u].FindControl("ddlgender") as DropDownList);
                    DropDownList ddlmarrista = (gvStudentSigblings.Items[u].FindControl("ddlmarrista") as DropDownList);
                    TextBox custDate = (gvStudentSigblings.Items[u].FindControl("custDate") as TextBox);
                    TextBox txtPhoneNo = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo") as TextBox);
                    TextBox txtPhoneNo2 = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo2") as TextBox);
                    TextBox txtFirstName = (gvStudentSigblings.Items[u].FindControl("txtFirstName") as TextBox);
                    TextBox txtLastName = (gvStudentSigblings.Items[u].FindControl("txtLastName") as TextBox);
                    TextBox txtAddress = (gvStudentSigblings.Items[u].FindControl("txtAddress") as TextBox);
                    TextBox txtEmail = (gvStudentSigblings.Items[u].FindControl("txtEmail") as TextBox);
                    TextBox TextBox1 = (gvStudentSigblings.Items[u].FindControl("TextBox1") as TextBox);


                    drCurrentRow = dtCurrentTable.NewRow();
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
                    //dtCurrentTable.Rows[u]["ddlCustomerInterest"] = ddlCustomerInterest.Text;
                    dtCurrentTable.Rows[u]["ddlgender"] = ddlgender.Text;
                    dtCurrentTable.Rows[u]["ddlmarrista"] = ddlmarrista.Text;
                    dtCurrentTable.Rows[u]["custDate"] = custDate.Text;
                    dtCurrentTable.Rows[u]["txtPhoneNo"] = txtPhoneNo.Text;
                    dtCurrentTable.Rows[u]["txtPhoneNo2"] = txtPhoneNo2.Text;
                    dtCurrentTable.Rows[u]["txtFirstName"] = txtFirstName.Text;
                    dtCurrentTable.Rows[u]["txtLastName"] = txtLastName.Text;
                    dtCurrentTable.Rows[u]["txtAddress"] = txtAddress.Text;
                    dtCurrentTable.Rows[u]["txtEmail"] = txtEmail.Text;
                    dtCurrentTable.Rows[u]["TextBox1"] = TextBox1.Text;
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
        //BindDropDownLists();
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
                    HiddenField hfCustomerID = (gvStudentSigblings.Items[u].FindControl("hfCustomerID") as HiddenField);
                    //DropDownList ddlCustomerInterest = (gvStudentSigblings.Items[u].FindControl("ddlCustomerInterest") as DropDownList);
                    DropDownList ddlgender = (gvStudentSigblings.Items[u].FindControl("ddlgender") as DropDownList);
                    DropDownList ddlmarrista = (gvStudentSigblings.Items[u].FindControl("ddlmarrista") as DropDownList);
                    TextBox custDate = (gvStudentSigblings.Items[u].FindControl("custDate") as TextBox);
                    TextBox txtPhoneNo = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo") as TextBox);
                    TextBox txtPhoneNo2 = (gvStudentSigblings.Items[u].FindControl("txtPhoneNo2") as TextBox);
                    TextBox txtFirstName = (gvStudentSigblings.Items[u].FindControl("txtFirstName") as TextBox);
                    TextBox txtLastName = (gvStudentSigblings.Items[u].FindControl("txtLastName") as TextBox);
                    TextBox txtAddress = (gvStudentSigblings.Items[u].FindControl("txtAddress") as TextBox);
                    TextBox txtEmail = (gvStudentSigblings.Items[u].FindControl("txtEmail") as TextBox);
                    TextBox TextBox1 = (gvStudentSigblings.Items[u].FindControl("TextBox1") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        hfCustomerID.Value = dt.Rows[u]["hfCustomerID"].ToString();
                        // ddlCustomerInterest.Text = dt.Rows[u]["ddlCustomerInterest"].ToString();
                        ddlgender.Text = dt.Rows[u]["ddlgender"].ToString();
                        ddlmarrista.Text = dt.Rows[u]["ddlmarrista"].ToString();
                        custDate.Text = dt.Rows[u]["custDate"].ToString();
                        txtPhoneNo.Text = dt.Rows[u]["txtPhoneNo"].ToString();
                        txtPhoneNo2.Text = dt.Rows[u]["txtPhoneNo2"].ToString();
                        txtFirstName.Text = dt.Rows[u]["txtFirstName"].ToString();
                        txtLastName.Text = dt.Rows[u]["txtLastName"].ToString();
                        txtAddress.Text = dt.Rows[u]["txtAddress"].ToString();
                        txtEmail.Text = dt.Rows[u]["txtEmail"].ToString();
                        TextBox1.Text = dt.Rows[u]["TextBox1"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }




    protected void getSiblingsPrevData()
    {

    }
}