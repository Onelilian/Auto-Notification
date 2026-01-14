using System;
using System.Linq;
using System.Web.UI;

public partial class Chat : Page
{
    // Create an instance of the database context
     autonotificationEntities db = new autonotificationEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        // Check if this is a postback from the client
        if (IsPostBack && Request["__EVENTTARGET"] == "SendMessage")
        {
            string userMessage = Request["__EVENTARGUMENT"];
            if (!string.IsNullOrWhiteSpace(userMessage))
            {
                ProcessMessage(userMessage);
            }
        }

        // Render chat messages dynamically
        RenderMessages();
    }

    private void ProcessMessage(string userMessage)
    {
        // Save the user's message to the database
        var userMessageEntry = new Message
        { 
            MessageDescription = userMessage,
            MessageTypeID = 1, // Assume 1 = Sent by user
            messageDateAdded = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            PhoneNoList = "UserPhone" // Replace with actual phone number if available
        };
        db.Messages.Add(userMessageEntry);
        db.SaveChanges();

        // Generate a server response and save it to the database
        string serverResponse = GenerateResponse(userMessage);
        var serverMessageEntry = new Message
        {
            MessageDescription = serverResponse,
            MessageTypeID = 2, // Assume 2 = Sent by server
            messageDateAdded = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            PhoneNoList = "ServerPhone" // Replace with server identifier if needed
        };
        db.Messages.Add(serverMessageEntry);
        db.SaveChanges();
    }

    private string GenerateResponse(string userMessage)
    {
        // Basic response logic
        return "Server: You said '{userMessage}'";
    }

    private void RenderMessages()
    {
        // Fetch all messages from the database
        var messages = db.Messages.OrderBy(m => m.MessageID).ToList();

        // Build the chat HTML dynamically
        var chatHtml = string.Join("", messages.Select(m =>
        {
            // Determine message class (sent or received)
            string messageClass = m.MessageTypeID == 1 ? "sent" : "received";
            return "<div class='message {messageClass}'>{m.MessageDescription}</div>";
        }));

        // Overwrite the chatWindow's InnerHtml
        chatWindow.InnerHtml = chatHtml;
    }

}
