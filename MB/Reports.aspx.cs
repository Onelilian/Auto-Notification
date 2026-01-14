using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

public partial class MB_Reports : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName, userName;
    int userId, staffCatId;
    int EditReport;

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
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        if (!IsPostBack)
        {
            binddata();
            if (this.Page.Request["passid"] != null)
            {
                EditReport = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Reports
                          where i.ReportID == EditReport
                          select i).SingleOrDefault();
                if (su != null)
                {
                    txtChallengeDetail.Text = Convert.ToString(su.ChanllengeDetail);
                    txtObservationDetail.Text = Convert.ToString(su.ObservationDetail);
                    txtRemarks.Text = Convert.ToString(su.Remarks);
                    txtReportDate.Text = Convert.ToDateTime(su.ReportDate).ToString("yyyy-MM-dd");
                    ddlReportType.Text = Convert.ToString(su.ReportType);
                    ddlObservation.Text = Convert.ToString(su.AnyObservation);
                    ddlChallenge.Text = Convert.ToString(su.AnyChallenge);
                    ddlDepartment.SelectedValue= Convert.ToString(su.DepartmentID);
                    ddlstatus.Text = Convert.ToString(su.Status);

                    txtChallengeDetail.Enabled = false;
                    txtObservationDetail.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtReportDate.Enabled = false;
                    ddlDepartment.Enabled = false;
                    ddlChallenge.Enabled = false;
                    ddlObservation.Enabled = false;
                    ddlReportType.Enabled = false;
                    ddlstatus.Enabled = false;

                    txtChallengeDetail.CssClass = "form-control";
                    txtObservationDetail.CssClass = "form-control";
                    txtRemarks.CssClass = "form-control";
                    txtReportDate.CssClass = "form-control";
                    ddlDepartment.CssClass = "form-control";
                    ddlChallenge.CssClass = "form-control";
                    ddlObservation.CssClass = "form-control";
                    ddlReportType.CssClass = "form-control";
                    ddlstatus.CssClass = "form-control";

                    txtChallengeDetail.BackColor = System.Drawing.Color.White;
                    txtObservationDetail.BackColor = System.Drawing.Color.White;
                    txtRemarks.BackColor = System.Drawing.Color.White;
                    txtReportDate.BackColor = System.Drawing.Color.White;
                    ddlDepartment.BackColor = System.Drawing.Color.White;
                    ddlChallenge.BackColor = System.Drawing.Color.White;
                    ddlObservation.BackColor = System.Drawing.Color.White;
                    ddlReportType.BackColor = System.Drawing.Color.White;
                    ddlstatus.BackColor = System.Drawing.Color.White;

                    SubmitButton.Text = "Edit";
                    if (su.Status == "Closed")
                    {
                        SubmitButton.Text = "Back";
                        lblMessage3.Text = "Record has been closed.";
                        lblMessage3.Focus();
                    }
                }
            }
        }
    }
    protected void binddata()
    {
        var lstrec = (from i in db.Departments
                      orderby i.DepartmentId ascending
                      select new
                      {
                          i.DepartmentId,
                          i.DepartmentName
                      }).ToList();
        if (lstrec.Count > 0)
        {
            ddlDepartment.DataSource = lstrec;
            ddlDepartment.DataTextField = "DepartmentName";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, "Select Department Category");
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            try
            {
                Report report = new Report();
                report.ReportDate = DateTime.UtcNow.AddHours(1);
                report.ReportType = ddlReportType.SelectedValue;
                report.DepartmentID = Convert.ToInt32(ddlDepartment.SelectedValue);
                report.DepartmentID = Convert.ToInt32(ddlDepartment.SelectedValue);
                report.AnyChallenge = ddlChallenge.SelectedValue;
                report.ChanllengeDetail = txtChallengeDetail.Text;
                report.AnyObservation = ddlObservation.SelectedValue;
                report.ObservationDetail = txtObservationDetail.Text;
                report.Remarks = txtRemarks.Text;
                report.CreatedBy = userName;
                report.Status = ddlstatus.SelectedValue;
                if (ddlDepartment.SelectedValue== "Select Department Category")
                {
                    ErrDepMess.Text = "Please select a department";
                    ErrDepMess.Focus();
                }
                else
                {
                    ErrDepMess.Text = "";
                    ErrDepMess.Focus();
                    if (ddlChallenge.SelectedValue == "Yes" || ddlObservation.SelectedValue == "Yes" || txtReportDate.Text == "")
                    {
                        if (ddlChallenge.SelectedValue == "Yes" && txtChallengeDetail.Text == "")
                        {
                            ChalMess.Text = "*Write the Challenges.";
                            ChalMess.Focus();
                        }
                        else
                        {
                            ChalMess.Text = "";
                            ChalMess.Focus();
                        }
                        if (ddlObservation.SelectedValue == "Yes" && txtObservationDetail.Text == "")
                        {
                            ObsMess.Text = "*Write the Observations.";
                            ObsMess.Focus();
                        }
                        else
                        {
                            ObsMess.Text = "";
                            ObsMess.Focus();
                        }
                        if (txtReportDate.Text == "")
                        {
                            DateMess.Text = "*Select A Report Date.";
                            DateMess.Focus();
                        }
                        else
                        {
                            DateMess.Text = "";
                            DateMess.Focus();
                        }
                    }
                    else
                    {
                        db.Reports.Add(report);
                        db.SaveChanges();
                        string Message = "Report Added successfully";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>;window.location='/MB/ReportList.aspx'");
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
                if (ex.Message.Contains("Validation failed for one or more entities. See 'EntityValidationErrors' property for more details."))
                {
                    string Message = "MaxLength for report type Exceeded";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }

                else
                {
                    Response.Write("<script language='javascript'>window.alert('" + ex.Message + "');</script>");
                }
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtChallengeDetail.Enabled = true;
            txtObservationDetail.Enabled = true;
            txtRemarks.Enabled = true;
            txtReportDate.Enabled = false;
            ddlDepartment.Enabled = true;
            ddlChallenge.Enabled = true;
            ddlObservation.Enabled = true;
            ddlReportType.Enabled = true;
            ddlstatus.Enabled = true;

            if (ddlstatus.Text == "Reported")
            {
                ddlstatus.SelectedValue = "Reviewed";
            }
        }
        else if (SubmitButton.Text == "Back")
        {
            txtChallengeDetail.Enabled = false;
            txtObservationDetail.Enabled = false;
            txtRemarks.Enabled = false;
            txtReportDate.Enabled = false;
            ddlDepartment.Enabled = false;
            ddlChallenge.Enabled = false;
            ddlObservation.Enabled = false;
            ddlReportType.Enabled = false;
            ddlstatus.Enabled = false;

            txtChallengeDetail.CssClass = "form-control";
            txtObservationDetail.CssClass = "form-control";
            txtRemarks.CssClass = "form-control";
            txtReportDate.CssClass = "form-control";
            ddlDepartment.CssClass = "form-control";
            ddlChallenge.CssClass = "form-control";
            ddlObservation.CssClass = "form-control";
            ddlReportType.CssClass = "form-control";
            ddlstatus.CssClass = "form-control";

            txtChallengeDetail.BackColor = System.Drawing.Color.White;
            txtObservationDetail.BackColor = System.Drawing.Color.White;
            txtRemarks.BackColor = System.Drawing.Color.White;
            txtReportDate.BackColor = System.Drawing.Color.White;
            ddlDepartment.BackColor = System.Drawing.Color.White;
            ddlChallenge.BackColor = System.Drawing.Color.White;
            ddlObservation.BackColor = System.Drawing.Color.White;
            ddlReportType.BackColor = System.Drawing.Color.White;
            ddlstatus.BackColor = System.Drawing.Color.White;
            lblMessage3.Text = "Record has been closed.";
            lblMessage3.Focus();
            string Message = "Redirecting Back to ReportList";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/MB/ReportList';</script>");
        }
        else if (SubmitButton.Text == "Save")
        {
            if (this.Page.Request["passid"] != null)
            {
                EditReport = Convert.ToInt32(this.Page.Request["passid"]);
                var su = (from i in db.Reports
                          where i.ReportID == EditReport
                          select i).SingleOrDefault();
                if (su != null)
                {
                    su.ReportDate = DateTime.UtcNow.AddHours(1);
                    su.ReportType = ddlReportType.SelectedValue;
                    su.Status = ddlstatus.SelectedValue;
                    su.DepartmentID = Convert.ToInt32(ddlDepartment.SelectedValue);
                    su.AnyChallenge = ddlChallenge.SelectedValue;
                    su.ChanllengeDetail = txtChallengeDetail.Text;
                    su.AnyObservation = ddlObservation.SelectedValue;
                    su.ObservationDetail = txtObservationDetail.Text;
                    su.Remarks = txtRemarks.Text;
                    su.CreatedBy = userName;
                    if (ddlDepartment.SelectedValue == "Select Department Category")
                    {
                        ErrDepMess.Text = "Please select a department";
                        ErrDepMess.Focus();
                    }
                    else
                    {
                        ErrDepMess.Text = "";
                        ErrDepMess.Focus();
                        if (ddlChallenge.SelectedValue == "Yes" || ddlObservation.SelectedValue == "Yes" || txtReportDate.Text == "")
                        {
                            if (ddlChallenge.SelectedValue == "Yes" && txtChallengeDetail.Text == "")
                            {
                                ChalMess.Text = "*Write the Challenges.";
                                ChalMess.Focus();
                            }
                            else
                            {
                                ChalMess.Text = "";
                                ChalMess.Focus();
                            }
                            if (ddlObservation.SelectedValue == "Yes" && txtObservationDetail.Text == "")
                            {
                                ObsMess.Text = "*Write the Observations.";
                                ObsMess.Focus();
                            }
                            else
                            {
                                ObsMess.Text = "";
                                ObsMess.Focus();
                            }
                            if (txtReportDate.Text == "")
                            {
                                DateMess.Text = "*Select A Report Date.";
                                DateMess.Focus();
                            }
                            else
                            {
                                DateMess.Text = "";
                                DateMess.Focus();
                            }
                        }
                        else
                        {
                            db.SaveChanges();
                            string Message = "Report Edited successfully";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/MB/ReportList';</script>");
                        }

                    }
                }

            }
        }
    }

}