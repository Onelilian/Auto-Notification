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

public partial class messageSent : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    private static readonly HttpClient client = new HttpClient();
    private static readonly string baseUrl = "https://v3.api.termii.com"; // Replace with your Termii Base URL

    static messageSent()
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

            if (!IsPostBack)
            {
                if (Request.QueryString["messageId"] != null)
                {
                    int messageId = int.Parse(Request.QueryString["messageId"]);
                    PopulateMessageData(messageId);
                }


                getData();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }

    }

    protected void getData()
    {
        var customerMessages = (from i in db.Messages
                                orderby i.MessageID descending
                                select new
                                {
                                    i.MessageID,
                                    i.MessageDescription,
                                    dateAdded = i.messageDateAdded,
                                    timeAdded = i.messageDateAdded,
                                }).AsEnumerable().Select(p => new
                                {
                                    p.MessageID,
                                    p.MessageDescription,
                                    dateAdded = getDateAdded(p.dateAdded, "date"),
                                    timeAdded = getDateAdded(p.dateAdded, "time"),
                                }).ToList();
        if (customerMessages.Count() > 0)
        {
            lstRecord.DataSource = customerMessages;
            lstRecord.DataBind();
        }
    }

    protected async void SendSmsButton_Click(object sender, EventArgs e)
    {
        LblMessage.Text = string.Empty;

        if (!string.IsNullOrEmpty(MessageText.Text))
        {
            var chk = (from i in db.Messages
                       where i.MessageDescription == MessageText.Text
                       select i).SingleOrDefault();

            if (chk == null)
            {
                Message mes = new Message();
                mes.PhoneNoList = PhoneNumberText.Text;
                mes.MessageDescription = MessageText.Text;
                mes.MessageTypeID = 1;//Message type is SMS
                mes.messageDateAdded = DateTime.UtcNow.AddHours(1).ToString();

                db.Messages.Add(mes);
                db.SaveChanges();
                getData();
            }
            else
            {
                LblMessage.Text = "Message with this description exist in the database.";
                LblMessage.Focus();
            }

        }
        string phoneNumberstext = PhoneNumberText.Text;
        string message = MessageText.Text;

        var phoneNumbers = phoneNumberstext.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var phoneNumber in phoneNumbers)
        {
            //bool result = await SendSmsAsync(phoneNumber, message);
            Response.Write("<script language='javascript'>console.log('" + phoneNumber + "');</script>");

            //if (result)
            //{
            //    lblMessage3.Text = "SMS sent successfully!";
            //    lblMessage3.Focus();


            //}
            //else
            //{
            //    lblMessage3.Text = "Failed to send SMS.";
            //    lblMessage3.Focus();

            //}
        }
    }
    private void PopulateMessageData(int messageid)
    {

    }
    protected String getDateAdded(string datime, string type)
    {
        string val = string.Empty;

        if (type == "date")
        {
            if (!string.IsNullOrEmpty(datime))
                val = Convert.ToDateTime(datime).ToString("MM-dd-yyyy");

        }
        else if (type=="time")
        {
            if (!string.IsNullOrEmpty(datime))
                val = Convert.ToDateTime(datime).ToString("hh-mm-tt");
        }
        return val;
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

    protected void lstRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "EdtMessage":
                string messageSentID = Convert.ToString(e.CommandArgument);
                hfMessageSentID.Value = messageSentID;
                int MessageSentid = Convert.ToInt32(messageSentID);

                var record = (from i in db.Messages
                              where i.MessageID == MessageSentid
                              select new
                              {
                                  i.MessageDescription,
                                  i.PhoneNoList

                              }).SingleOrDefault();
                if(record != null)
                {
                    PhoneNumberText.Text = record.PhoneNoList;
                    MessageText.Text = record.MessageDescription;
                }





                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#basicModal').modal('show');");
                sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
                break;
        }
    }
    
}
