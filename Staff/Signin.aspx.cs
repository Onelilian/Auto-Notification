using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Staff_Signin : System.Web.UI.Page
{
    //autonotificationEntities db = new autonotificationEntities();
    protected void Page_Load(object sender, EventArgs e)
    {
    //    if (!IsPostBack)
    //    {
    //        var intr = (from i in db.StaffCategories
    //                    select new
    //                    {
    //                        i.StaffCatID,
    //                        i.CategoryName
    //                    }).ToList();

    //        if (intr.Count() > 0)
    //        {
    //            ddlStaffCategory.DataSource = intr;
    //            ddlStaffCategory.DataValueField = "StaffCatID";
    //            ddlStaffCategory.DataTextField = "CategoryName";
    //            ddlStaffCategory.DataBind();
    //            ddlStaffCategory.Items.Insert(0, "Select Interest");
    //        }

    //        getData();
    //    }
    //}

    //protected void getData()
    //{
    //    try
    //    {
    //        //var rec = (from i in db.Staffs
    //        //           orderby i.StaffID descending
    //        //           select new
    //        //           {
    //        //               i.StaffID,
    //        //               i.FirstName,
    //        //               i.LastName,
    //        //               i.PhoneNumber,
    //        //               i.StaffPassword
    //        //           }).ToList();

    //        //if (rec.Count() > 0)
    //        //{
    //        //    lstRecord.DataSource = rec;
    //        //    lstRecord.DataBind();
    //        //}
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //}
    ////submitbtn=signin
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    MessageLabel.Text = string.Empty;

    //    //Check if record already exist
    //    var chk = (from i in db.Staffs
    //               where i.StaffPassword == txtPassword.Text
    //               select i).ToList().SingleOrDefault();

    //    if (chk == null)
    //    {
    //        if (ddlStaffCategory.SelectedItem.Text != "Select Staff Category")
    //        {
    //            Staff sff = new Staff();
    //            sff.FirstName = txtFirstName.Text;
    //            sff.LastName = txtLastName.Text;
    //            sff.UserName = txtUserName.Text;
    //            sff.PhoneNumber = txtPhoneNo.Text;

    //            sff.StaffCatID = Convert.ToInt32(ddlStaffCategory.SelectedValue);

    //            db.Staffs.Add(sff);
    //            db.SaveChanges();

    //            getData();
    //        }
    //        else
    //        {
    //            MessageLabel.Text = "Please select customer interest.";
    //            MessageLabel.Focus();
    //        }
    //    }
    //}
    //protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    //{

   }
}