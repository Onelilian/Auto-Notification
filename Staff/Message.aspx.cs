using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
using System.Web.Security;
using System.IO;

public partial class Staff_Message : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffname;
    int userID, staffCatID, count = 0;
    private string recipientEmail = "", CName = string.Empty, CustomerNo = string.Empty, sencopass = string.Empty;
    private string body = string.Empty, operation = string.Empty, tableAction, orgPhoneNo = string.Empty;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        user = HttpContext.Current.Request.Cookies["logininfo"];

        if (user == null)
        {
            FormsAuthentication.RedirectToLoginPage();
            return;
        }

        staffname = user.Values["FullName"];
        staffCatID = GetIntValueFromCookie("StaffCatID");
        userID = GetIntValueFromCookie("UserId");

        PopulateCustomerInterestDropDown();
        PopulateCustomerDropDown();
    }

    private int GetIntValueFromCookie(string key)
    {
        return user.Values[key] != null ? Convert.ToInt32(user.Values[key]) : 0;
    }

    private void PopulateCustomerInterestDropDown()
    {
        var interests = db.CustomerInterests
                          .Select(i => new
                          {
                              i.CustomerInterestID,
                              i.CustomerDescription
                          }).ToList();

        if (interests.Any())
        {
            ddlCustomerInterest.DataSource = interests;
            ddlCustomerInterest.DataValueField = "CustomerInterestID";
            ddlCustomerInterest.DataTextField = "CustomerDescription";
            ddlCustomerInterest.DataBind();
            ddlCustomerInterest.Items.Insert(0, new ListItem("Select Interest", "0"));
            ddlCustomerInterest.Items.Insert(1, new ListItem("All customer", "1"));
            ddlCustomerInterest.Items.Insert(2, new ListItem("All customer Interest", "2"));
        }
    }

    private void PopulateCustomerDropDown()
    {
        var dateOptions = new List<ListItem>
        {
            new ListItem("Select by date", "0"),
            new ListItem("Month", "1"),
            new ListItem("Week", "2"),
            new ListItem("Daily", "3")
        };

        ddlCustomer.Items.AddRange(dateOptions.ToArray());
    }

    protected void ddlCustomerInterest_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblMessage.Text = string.Empty;
        EmailTextBox.Text = string.Empty;
        lblMessage3.Text = string.Empty;
        lblMessage2.Text = string.Empty;

        int selectedInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);

        if (selectedInterestID == 1)
        {
            DisplayAllCustomerEmails();
        }
        else if (selectedInterestID == 2)
        {
            ddlCustomer.Style["display"] = "block";
        }
        else if (selectedInterestID != 0)
        {
            ddlCustomer.Style["display"] = "block";
        }
        else
        {
            lblMessage3.Text = "No record found!!!";
            EmailTextBox.Text = string.Empty;
            ddlCustomer.Style["display"] = "none";
        }
    }

    private void DisplayAllCustomerEmails()
    {
        var customerEmails = db.Customers.Select(c => c.EmailAddress).ToList();

        if (customerEmails.Any())
        {
            EmailTextBox.Text = string.Join(",", customerEmails);
        }
        else
        {
            EmailTextBox.Text = string.Empty;
        }
    }

    protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblMessage2.Text = string.Empty;
        EmailTextBox.Text = string.Empty;
        lblMessage3.Text = string.Empty;

        int selectedDateID = Convert.ToInt32(ddlCustomer.SelectedValue);
        int selectedInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
        DateTime now = DateTime.Now;

        IEnumerable<string> customerEmails = GetFilteredCustomerEmails(selectedDateID, selectedInterestID, now);

        if (customerEmails.Any())
        {
            EmailTextBox.Text = string.Join(",", customerEmails);
        }
        else
        {
            lblMessage3.Text = "No record found!!!";
            lblMessage3.Focus();
            EmailTextBox.Text = string.Empty;
        }
    }

    private IEnumerable<string> GetFilteredCustomerEmails(int selectedDateID, int selectedInterestID, DateTime now)
    {
        switch (selectedDateID)
        {
            case 1: // Month
                DateTime oneMonthAgo = now.AddMonths(-1);
                return db.Customers.Where(c => c.CustomerInterestID == selectedInterestID && c.DateAdded >= oneMonthAgo)
                                   .Select(c => c.EmailAddress).ToList();

            case 2: // Week
                DateTime oneWeekAgo = now.AddDays(-7);
                return db.Customers.Where(c => c.CustomerInterestID == selectedInterestID && c.DateAdded >= oneWeekAgo)
                                   .Select(c => c.EmailAddress).ToList();

            case 3: // Day
                DateTime today = now.Date;
                return db.Customers.Where(c => c.CustomerInterestID == selectedInterestID && c.DateAdded >= today)
                                   .Select(c => c.EmailAddress).ToList();

            default:
                return Enumerable.Empty<string>();
        }
    }

    protected void btnSend_email(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtSubject.Text))
        {
            lblMessage4.Text = "Subject cannot be empty.";
            return;
        }

        if (string.IsNullOrEmpty(txtBody.Text))
        {
            lblMesage5.Text = "Body cannot be empty.";
            return;
        }

        try
        {
            SendEmails();
            DisplaySuccessMessage();
        }
        catch (Exception ex)
        {
            lblMessage3.Text = "Error sending email: " + ex.Message;
            System.Diagnostics.Debug.WriteLine("Detailed error: " + ex.ToString());
        }
    }

    private void SendEmails()
    {
        string fromEmail = "message@annieschools.com";
        string[] recipientEmails = EmailTextBox.Text.Split(',').Select(e => e.Trim()).ToArray();
        string customerName = "Not Registered";

        foreach (string email in recipientEmails)
        {
            var customer = (from i in db.Customers
                            where i.EmailAddress == email
                            select i).SingleOrDefault();

            if (customer != null)
            {
                customerName = (customer.FirstName + " " + customer.LastName).ToUpper();
            }

            body = PopulateUserBody("FEMISH AUTONOTIFICATION APP", customerName, email, txtSubject.Text.Trim(), txtBody.Text, "annieschools.com");

            sendMsgContentToUser("FEMISH AUTONOTIFICATION APP", customerName, email, txtSubject.Text.Trim(), txtBody.Text, "annieschools.com");
            count++;
        }
    }

    private void DisplaySuccessMessage()
    {
        string message = count > 0 ? "Email sent successfully!" : "Email failed to send!";
        Response.Write("<script language='javascript'>window.alert('" + message + "');window.location='/Staff/Message';</script>");
    }

    private string PopulateUserBody(string org, string inquirer, string email, string subj, string msgBody, string WebsiteURL)
    {
        string body;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailUser.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{CustomerName}", inquirer)
                   .Replace("{Subject}", !string.IsNullOrEmpty(subj) ? subj.ToUpper() : string.Empty)
                   .Replace("{EmailAddress}", email)
                   .Replace("{MessageBody}", msgBody)
                   .Replace("{OrgName}", org)
                   .Replace("{WebsiteURL}", WebsiteURL);

        return body;
    }

    private void sendMsgContentToUser(string orgName, string rcpname, string rcpEmail, string subject, string msgBody, string WebsiteURL)
    {
        string body = PopulateUserBody(orgName, rcpname, rcpEmail, subject, msgBody, WebsiteURL);
        SendHtmlFormattedUserEmail(orgName, rcpname, rcpEmail, subject, body);
    }

    private void SendHtmlFormattedUserEmail(string orgName, string recipient, string recepientEmail, string subject, string body)
    {
        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress("message@annieschools.com");
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            mailMessage.To.Add(new MailAddress(recepientEmail));

            using (SmtpClient smtp = new SmtpClient("smtp.annieschools.com", 25))
            {
                smtp.EnableSsl = false;
                smtp.Credentials = new System.Net.NetworkCredential("message@annieschools.com", "P@%%w0rd@@");
                smtp.Send(mailMessage);
            }
        }
    }

}