using System;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web.Security;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


public partial class SendSMS : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    private static readonly HttpClient client = new HttpClient();
    private static readonly string baseUrl = "https://v3.api.termii.com"; // Replace with your Termii Base URL

    static SendSMS()
    {
        HttpClientHandler handler = new HttpClientHandler
        {
            // Customize handler settings if needed
        };
        client = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(30) // Set appropriate timeout
        };

        // Set up the client to avoid connection closure issues
        client.DefaultRequestHeaders.ConnectionClose = true;
    }
    string staffname;
    int userID, staffCatID;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            staffname = user.Values["FullName"];
            if (user.Values["StaffCatID"] != null)
                staffCatID = Convert.ToInt32(user.Values["StaffCatID"]);
            if (user.Values["UserId"] != null)
                userID = Convert.ToInt32(user.Values["UserId"]);

        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["messageId"] != null)
            {
                int messageId = int.Parse(Request.QueryString["messageId"]);
                PopulateMessageData(messageId);
            }
            //var intr = (from i in db.CustomerInterests
            //            select new
            //            {
            //                i.CustomerInterestID,
            //                i.CustomerDescription
            //            }).ToList();

            //if (intr.Count() > 0)
            //{
            //    ddlCustomerInterest.DataSource = intr;
            //    //ddlCustomerInterest.DataValueField = "CustomerInterestID";
            //    //ddlCustomerInterest.DataTextField = "CustomerDescription";
            //    ddlCustomerInterest.DataBind();
            //    ddlCustomerInterest.Items.Insert(0, new ListItem("Select Customer Interest", "0"));
            //    ddlCustomerInterest.Items.Insert(1, new ListItem("All customer", "1"));
            //    //ddlCustomerInterest.Items.Insert(2, new ListItem("All customer Interest", "2"));
            //}

            var intr2 = (from i in db.Customers
                         select new
                         {
                             i.CustomerInterestID,
                             i.DateAdded
                         }).ToList();

            if (intr2.Count() > 0)
            {
                ddlCustomer.DataSource = intr2;
                ddlCustomer.Items.Insert(0, new ListItem("Select by date", "0"));
                ddlCustomer.Items.Insert(1, new ListItem("Month", "1"));
                ddlCustomer.Items.Insert(2, new ListItem("Week", "2"));
                ddlCustomer.Items.Insert(3, new ListItem("Daily", "3"));

            }
        }

    }
    protected void ddlCustomerInterest_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblMessage.Text = string.Empty;
        PhoneNumberTextBox.Text = string.Empty;
        lblMessage3.Text = string.Empty;
        lblMessage2.Text = string.Empty;
        int selectedInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
        if (selectedInterestID != 1 && selectedInterestID != 0 && selectedInterestID != 2)
        {
            ddlCustomer.Style["display"] = "block";

        }
        else if (selectedInterestID == 2)
        {
            ddlCustomer.Style["display"] = "block";



        }
        else if (selectedInterestID == 1)
        {
            var customerContacts = (from c in db.Customers
                                    select c.PhoneNo1).ToList();
            if (customerContacts.Count > 0)
            {
                PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
            }
            else
            {
                PhoneNumberTextBox.Text = string.Empty;
            }


        }
        else
        {
            lblMessage3.Text = "No record found!!!";
            PhoneNumberTextBox.Text = string.Empty;
            ddlCustomer.Style["display"] = "none";
        }
    }
    protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblMessage2.Text = string.Empty;
        PhoneNumberTextBox.Text = string.Empty;
        lblMessage3.Text = string.Empty;
        lblMessage2.Text = string.Empty;

        int selectedDateID = Convert.ToInt32(ddlCustomer.SelectedValue);
        int selectedInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);
        DateTime now = DateTime.Now;

        // filter by month
        if (selectedInterestID != 1 && selectedInterestID != 0 && selectedInterestID != 2)
        {
            if (selectedDateID == 1)
            {
                DateTime onemonth = now.AddMonths(-1);
                var customerContacts = (from c in db.Customers
                                        where c.CustomerInterestID == selectedInterestID
                                        && c.DateAdded >= onemonth
                                        select c.PhoneNo1).ToList();


                if (customerContacts.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
            //filter by week
            else if (selectedDateID == 2)
            {
                DateTime oneWeekAgo = now.AddDays(-7);
                var customerContacts = (from c in db.Customers
                                        where c.CustomerInterestID == selectedInterestID
                                        && c.DateAdded >= oneWeekAgo
                                        select c.PhoneNo1).ToList();
                if (customerContacts.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
            // filter by day
            else if (selectedDateID == 3)
            {
                DateTime daily = now.Date;
                var customerContacts = (from c in db.Customers
                                        where c.CustomerInterestID == selectedInterestID
                                        && c.DateAdded >= daily
                                        select c.PhoneNo1).ToList();
                if (customerContacts.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
        }


        else if (selectedInterestID == 2)
        {
            if (selectedDateID == 1)
            {
                DateTime onemonth = now.AddMonths(-1);
                var customerContacts2 = (from c in db.Customers
                                         where c.DateAdded >= onemonth
                                         select c.PhoneNo1).ToList();


                if (customerContacts2.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts2);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
            //filter by week
            else if (selectedDateID == 2)
            {
                DateTime oneWeekAgo = now.AddDays(-7);
                var customerContacts = (from c in db.Customers
                                        where c.DateAdded >= oneWeekAgo
                                        select c.PhoneNo1).ToList();
                if (customerContacts.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
            // filter by day
            else if (selectedDateID == 3)
            {
                DateTime daily = now.Date;
                var customerContacts = (from c in db.Customers
                                        where c.DateAdded >= daily
                                        select c.PhoneNo1).ToList();
                if (customerContacts.Count > 0)
                {
                    PhoneNumberTextBox.Text = string.Join(", ", customerContacts);
                }
                else
                {
                    lblMessage3.Text = "No record found!!!";
                    lblMessage3.Focus();
                    PhoneNumberTextBox.Text = string.Empty;
                }
            }
            else
            {
                PhoneNumberTextBox.Text = string.Empty;
            }
        }
        else
        {
            PhoneNumberTextBox.Text = string.Empty;


        }
    }

    private void PopulateMessageData(int messageid)
    {

    }

    protected async void SendSmsButton_Click(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;
        if (!string.IsNullOrEmpty(MessageTextBox.Text))
        {
            var chk = (from i in db.Messages
                       where i.MessageDescription == MessageTextBox.Text
                       select i).SingleOrDefault();

            if (chk == null)
            {
                Message mes = new Message();
                mes.PhoneNoList = PhoneNumberTextBox.Text;
                mes.MessageDescription = MessageTextBox.Text;
                mes.MessageTypeID = 1;//Message type is SMS
                mes.messageDateAdded = DateTime.UtcNow.AddHours(1).ToString();

                db.Messages.Add(mes);
                db.SaveChanges();
            }
            else
            {
                MessageLabel.Text = "Message with this description exist in the database.";
                MessageLabel.Focus();
            }

        }

        int selectedDateID = Convert.ToInt32(ddlCustomer.SelectedValue);
        int selectedInterestID = Convert.ToInt32(ddlCustomerInterest.SelectedValue);

        try
        {

            if (string.IsNullOrEmpty(PhoneNumberTextBox.Text))
            {
                PhoneNumberTextBox.Enabled = false;
                lblMessage3.Text = "No record found!!!";
                lblMessage3.Focus();
            }
            else if (selectedInterestID == 1)
            {
                lblMessage3.Text = string.Empty;
            }
            else if (selectedInterestID == 0)
            {
                lblMessage.Text = "* Please select customer interest";
                lblMessage.Focus();
            }
            else if (selectedDateID == 0)
            {
                lblMessage2.Text = "* Please select a Date";
                lblMessage2.Focus();
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Object reference"))
            {
                lblMessage.Text = "Please select a customer interest";
                lblMessage.Focus();
            }
            else
            {

            }
        }


        string phoneNumberstext = PhoneNumberTextBox.Text;
        string message = MessageTextBox.Text;

        var phoneNumbers = phoneNumberstext.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var phoneNumber in phoneNumbers)
        {
            bool result = await SendSmsAsync(phoneNumber, message);
            Response.Write("<script language='javascript'>console.log('" + phoneNumber + "');</script>");

            if (result)
            {
                MessageLabel.Text = "SMS sent successfully!";
                MessageLabel.Focus();


            }
            else
            {
                MessageLabel.Text = "Failed to send SMS.";
                MessageLabel.Focus();

            }
        }




    }

    private async Task<bool> SendSmsAsync(string phoneNumber, string message)
    {
        string apiKey = "TLsUnkwJxSfORlrcmlsaXpirInevmxUHfqZtVYzckQEpuoRtWvYlbvfRmvbeJJ"; // Replace with your Termii API key
        string senderId = "Femish"; // Replace with your Termii sender ID

        var payload = new
        {
            to = phoneNumber,
            from = senderId,
            sms = message,
            type = "plain", // or "flash", "unicode"
            api_key = apiKey,
            channel = "generic"
        };

        string jsonPayload = JsonConvert.SerializeObject(payload);

        HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync("https://v3.api.termii.com/api/sms/send", content);

        string responseContent = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            // Log the response content for further inspection
            System.Diagnostics.Debug.WriteLine("Success Response: " + responseContent);
            return true;
        }
        else
        {
            // Log the response content for error details
            System.Diagnostics.Debug.WriteLine("Error Response: " + responseContent);
            return false;
        }
    }
}