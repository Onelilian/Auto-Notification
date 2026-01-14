using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class Trash : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();

    protected void Page_Load(object sender, EventArgs e)
    {

        var customerMessages = (from i in db.TrashTables
                                orderby i.TrashId descending
                                select new
                                {
                                    i.TrashDescription,
                                    DateAdded = i.TrashDateAdded,
                                    TimeAdded = i.TrashDateAdded,
                                    i.TrashId
                                }).AsEnumerable().Select(p => new
                                {
                                    p.TrashDescription,
                                    DateAdded = getDateAdded(p.DateAdded, "Date"),
                                    TimeAdded = getDateAdded(p.DateAdded, "Time"),
                                    p.TrashId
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
        var customerMessages = (from i in db.TrashTables
                                orderby i.TrashId descending
                                select new
                                {
                                    i.TrashDescription,
                                    DateAdded = i.TrashDateAdded,
                                    TimeAdded = i.TrashDateAdded,
                                    i.TrashId
                                }).AsEnumerable().Select(p => new
                                {
                                    p.TrashDescription,
                                    DateAdded = getDateAdded(p.DateAdded, "Date"),
                                    TimeAdded = getDateAdded(p.DateAdded, "Time"),
                                    p.TrashId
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

    protected void lvMessages_ItemCommand1(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "View":
                string MessageId = Convert.ToString(e.CommandArgument);
                //hfViewMessage is the hidden modal

                hfViewMessage.Value = MessageId;
                int MessageID = Convert.ToInt32(MessageId);

                var messageDetail = (from ms in db.TrashTables
                                         
                                     where ms.TrashId == MessageID
                                     select ms).SingleOrDefault();
               
                if (messageDetail != null)
                {
                    //txtPhone.InnerText = messageDetail.PhoneNo1;
                    //txtName.InnerText = messageDetail.FirstName + messageDetail.LastName;
                    txtBody.InnerText = messageDetail.TrashDescription;
                    txtName.InnerText = "To " + messageDetail.SenderPhoneNo;
                    txtDate.InnerText = Convert.ToDateTime
                    (messageDetail.TrashDateAdded).ToString("MMM-dd-yyyy");
                    txtTime.InnerText = Convert.ToDateTime
                    (messageDetail.TrashDateAdded).ToString("hh:mm tt");
                }
                //Pop Up the Modal At this Point.
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#basicModal').modal('show');");
                //sb.Append(@"console.log(document.getElementById('#txtBody').innerText)");
                sb.Append(@"</script>");
                ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString(), false);
                break;

                // delete message from the trash
            case "Dlt":
                int TrashId = Convert.ToInt32(e.CommandArgument);

                // Retrieve message details
                var TrashDetail = db.TrashTables.FirstOrDefault(t => t.TrashId == TrashId);

                if (TrashDetail != null)
                {
                    
                    db.TrashTables.Remove(TrashDetail);
                    db.SaveChanges();
                    getData();
                };
                break;
        }
    }
}