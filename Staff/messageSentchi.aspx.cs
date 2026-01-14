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
    protected void Page_Load(object sender, EventArgs e)
    {

        var customerMessages = (from i in db.Messages
                                orderby i.MessageID descending
                                select new
                                {
                                    i.MessageDescription,
                                    DateAdded = i.messageDateAdded,
                                    TimeAdded = i.messageDateAdded,
                                    i.MessageID
                                }).AsEnumerable().Select(p => new
                                {
                                    p.MessageDescription,
                                    DateAdded = getDateAdded(p.DateAdded, "Date"),
                                    TimeAdded = getDateAdded(p.DateAdded, "Time"),
                                    p.MessageID
                                }).ToList();
        if (customerMessages.Count() > 0)
        {
            lvMessages.DataSource = customerMessages;
            lvMessages.DataBind();
        }


        var Totalmessages = customerMessages.Count();
        total_msg.InnerText = Totalmessages.ToString() + " messages";
        total_msgMain.InnerText = Totalmessages.ToString();
    }


    protected void getData()
    {

        var customerMessages = (from i in db.Messages
                                orderby i.MessageID descending
                                select new
                                {
                                    i.MessageDescription,
                                    DateAdded = i.messageDateAdded,
                                    TimeAdded = i.messageDateAdded,
                                    i.MessageID
                                }).AsEnumerable().Select(p => new
                                {
                                    p.MessageDescription,
                                    DateAdded = getDateAdded(p.DateAdded, "Date"),
                                    TimeAdded = getDateAdded(p.DateAdded, "Time"),
                                    p.MessageID
                                }).ToList();
        if (customerMessages.Count() > 0)
        {
            lvMessages.DataSource = customerMessages;
            lvMessages.DataBind();
        }


        var Totalmessages = customerMessages.Count();
        total_msg.InnerText = Totalmessages.ToString() + " messages";
        total_msgMain.InnerText = Totalmessages.ToString();

    }

    protected string getDateAdded(string datTime, string type)
    {
        string val = string.Empty;

        if (type == "Date")
        {
            if (!string.IsNullOrEmpty(datTime))
                val = Convert.ToDateTime(datTime).ToString("MMM-dd-yyyy");
        }
        else if (type == "Time")
        {
            if (!string.IsNullOrEmpty(datTime))
                val = Convert.ToDateTime(datTime).ToString("hh:mm tt");
        }

        return val;
    }

    protected async void SendSmsButton_Click(object sender, EventArgs e)
    {
        string phoneNumberstext = PhoneNumberTextBox.Text;
        string message = MessageTextBox.Text;

        // Check if the message ID is provided for updating an existing message
        if (ViewState["MessageID"] != null)
        {
            int messageId = Convert.ToInt32(ViewState["MessageID"]);

            // Update the existing message
            var existingMessage = (from i in db.Messages
                                   where i.MessageID == messageId
                                   select i).SingleOrDefault();

            if (existingMessage != null)
            {
                existingMessage.MessageDescription = message;
                existingMessage.messageDateAdded = DateTime.UtcNow.AddHours(1).ToString();
                db.SaveChanges();
                getData();
            }
        }
        else
        {
            // Save the message to the database if it's a new message
            if (!string.IsNullOrEmpty(message))
            {
                var existingMessage = (from i in db.Messages
                                       where i.MessageDescription == message
                                       select i).SingleOrDefault();

                if (existingMessage == null)
                {
                    Message mes = new Message
                    {
                        MessageDescription = message,
                        messageDateAdded = DateTime.UtcNow.AddHours(1).ToString()
                    };

                    db.Messages.Add(mes);
                    db.SaveChanges();
                    getData();
                }
            }
        }

        var phoneNumbers = phoneNumberstext.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var phoneNumber in phoneNumbers)
        {
            bool result = await SendSmsAsync(phoneNumber, message);
            Response.Write("<script language='javascript'>console.log('" + phoneNumber + "');</script>");
            if (result)
            {
                MessageLabel.Text = "Sms sent successfully";
                MessageLabel.Focus();
            }
            else
            {
                MessageLabel.Text = "Failed to send SMS.";
                MessageLabel.Focus();
            }
        }

        // Clear the message ID from the ViewState after updating or inserting
        ViewState["MessageID"] = null;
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

    protected void lvMessages_ItemCommand1(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "View":
                string MessageId = Convert.ToString(e.CommandArgument);
                //hfViewMessage is the hidden modal

                hfViewMessage.Value = MessageId;
                int MessageID = Convert.ToInt32(MessageId);

                var messageDetail = (from ms in db.Messages
                                     //join m in db.Messages on ms.MessageID equals m.MessageID
                                     //join c in db.Customers on ms.CustomerID equals c.CustomerID
                                     where ms.MessageID == MessageID
                                         select ms).SingleOrDefault();
                                     //select new
                                     //{
                                     //    c.DateAdded,
                                     //    c.LastName,
                                     //    c.FirstName,
                                     //    c.CustomerInterest,
                                     //    c.PhoneNo1,
                                     //    m.MessageID,
                                     //    m.MessageDescription
                                     //}).SingleOrDefault();
                if (messageDetail != null)
                {
                    //txtPhone.InnerText = messageDetail.PhoneNo1;
                    //txtName.InnerText = messageDetail.FirstName + messageDetail.LastName;
                    txtBody.InnerText = messageDetail.MessageDescription;
                    txtName.InnerText ="To " + messageDetail.PhoneNoList;
                    txtDate.InnerText = Convert.ToDateTime
                    (messageDetail.messageDateAdded).ToString("MMM-dd-yyyy");
                    txtTime.InnerText = Convert.ToDateTime
                    (messageDetail.messageDateAdded).ToString("hh:mm tt");
                }
                //Pop Up the Modal At this Point.
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#basicModal').modal('show');");
                //sb.Append(@"console.log(document.getElementById('#txtBody').innerText)");
                sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
                break;
                // move message crom message sent to trash
            case "DeleteAndArchive":
                string TrashId = Convert.ToString(e.CommandArgument);
                int TrashID = Convert.ToInt32(TrashId);

                // Retrieve message details
                var TrashDetail = (from ms in db.Messages
                                   where ms.MessageID == TrashID
                                   select ms).SingleOrDefault();

                if (TrashDetail != null)
                {
                    // Insert into ArchivedMessages
                    db.TrashTables.Add(new TrashTable
                    {
                        TrashId = TrashDetail.MessageID,
                        TrashDescription = TrashDetail.MessageDescription,
                        SenderPhoneNo = TrashDetail.PhoneNoList,
                        TrashDateAdded = TrashDetail.messageDateAdded
                        // Add other fields if needed
                    });

                    db.Messages.Remove(TrashDetail);
                    db.SaveChanges();
                    getData();
                    Response.Write("<script language='javascript'>alert('Messages sent to trash');</script>");

                };
                break;
            case "Edt":
                string EditId = Convert.ToString(e.CommandArgument);
                hfEditMessage.Value = EditId;
                int EditMessageID = Convert.ToInt32(EditId);

                var editMessageDetail = (from ms in db.Messages
                                         where ms.MessageID == EditMessageID
                                         select ms).SingleOrDefault();

                if (editMessageDetail != null)
                {
                      
                    MessageTextBox.Text = editMessageDetail.MessageDescription;
                    PhoneNumberTextBox.Text = editMessageDetail.PhoneNoList;

                    // Set the ViewState for updating
                    ViewState["MessageID"] = EditMessageID;
                }

                // Pop Up the Modal At this Point.
                System.Text.StringBuilder Sb = new System.Text.StringBuilder();
                Sb.Append(@"<script language='javascript'>");
                Sb.Append(@"$('#basicModal1').modal('show');");
                Sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", Sb.ToString(), false);

                break;

        }
    }
}