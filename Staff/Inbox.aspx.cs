using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Staff_Inbox : System.Web.UI.Page

{
    autonotificationEntities db = new autonotificationEntities();

    protected void Page_Load(object sender, EventArgs e)
    {
        var emailSent = (from i in db.EmailSents
                         orderby i.MessageSentID descending
                         select new
                         {
                             i.MessageSentID,
                             i.MessageSubject,
                             i.MessageBody,
                             i.SentBy,
                             i.EmailAddress,
                             dateAdded = i.DateAdded,
                             timeAdded =i.DateAdded
                             
                         }).AsEnumerable().Select(p => new
                         {
                             p.MessageSentID,
                             p.MessageSubject,
                             p.MessageBody,
                             p.SentBy,
                             p.EmailAddress,
                             dateadded = getDateAdded(p.dateAdded, "date"),
                             timeAdded = getDateAdded(p.dateAdded, "time"),
                         }).ToList();
        if(emailSent.Count() > 0)
        {
            lstEmail.DataSource = emailSent;
            lstEmail.DataBind();
        }


    }
    protected string getDateAdded(DateTime? datime,string type)
    {
        string val = string.Empty;

        if (type == "time")
        {
            if (datime != null)
                val = Convert.ToDateTime(datime).ToString("hh-mm-tt");
        }
        else if(type == "date")
        {
            val = Convert.ToDateTime(datime).ToString("MM-dd-yyyy");
        }
        return val;
    }

    protected void lstEmail_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

        switch(e.CommandName)
        {
            case "view":
                string maessageId = Convert.ToString(e.CommandArgument);
                hfmessageID.Value = maessageId;
                int meassageId = Convert.ToInt32(maessageId);

                var emailDetail = (from i in db.EmailSents
                                    join s in db.Staffs on i.SentBy equals s.StaffID
                                    where i.MessageSentID == meassageId
                                    select new
                                    {
                                        i.MessageSubject,
                                        i.MessageBody,
                                        i.EmailAddress,
                                        StaffName = s.UserName,
                                        dateAdded = i.DateAdded
                                    }).AsEnumerable().Select(p => new
                                    {
                                        p.MessageSubject,
                                        p.MessageBody,
                                        p.StaffName,
                                        p.EmailAddress,
                                        dateadded = getDateAdded(p.dateAdded, "date"),
                                        timeAdded = getDateAdded(p.dateAdded, "time"),
                                    }).SingleOrDefault();

                if (emailDetail != null)
                {

                    staffName.InnerText = emailDetail.StaffName;
                    dateSent.InnerText = emailDetail.dateadded;
                    timeSent.InnerText = emailDetail.timeAdded;
                    emailList.InnerText = emailDetail.EmailAddress;
                    subjecttxt.InnerText = emailDetail.MessageSubject;
                    bobytxt.InnerText= emailDetail.MessageBody;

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