using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SiteMaster : MasterPage
{
    autonotificationEntities db = new autonotificationEntities();
    private const string AntiXsrfTokenKey = "__AntiXsrfToken";
    private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    private string _antiXsrfTokenValue;

    protected void Page_Init(object sender, EventArgs e)
    {
        // The code below helps to protect against XSRF attacks
        var requestCookie = Request.Cookies[AntiXsrfTokenKey];
        Guid requestCookieGuidValue;
        if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
        {
            // Use the Anti-XSRF token from the cookie
            _antiXsrfTokenValue = requestCookie.Value;
            Page.ViewStateUserKey = _antiXsrfTokenValue;
        }
        else
        {
            // Generate a new Anti-XSRF token and save to the cookie
            _antiXsrfTokenValue = Guid.NewGuid().ToString("N");
            Page.ViewStateUserKey = _antiXsrfTokenValue;

            var responseCookie = new HttpCookie(AntiXsrfTokenKey)
            {
                HttpOnly = true,
                Value = _antiXsrfTokenValue
            };
            if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
            {
                responseCookie.Secure = true;
            }
            Response.Cookies.Set(responseCookie);
        }

        Page.PreLoad += master_Page_PreLoad;
    }

    protected void master_Page_PreLoad(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Set Anti-XSRF token
            ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
            ViewState[AntiXsrfUserNameKey] = Context.User.Identity.Name ?? String.Empty;

        }
        else
        {
            // Validate the Anti-XSRF token
            if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
                || (string)ViewState[AntiXsrfUserNameKey] != (Context.User.Identity.Name ?? String.Empty))
            {
                throw new InvalidOperationException("Validation of Anti-XSRF token failed.");
            }
        }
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

            if (staffCatID == 1)
            {
                if (!IsPostBack)
                {
                    SetAddStaffVisibility();
                    //SetHeaderMessage();
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }
    private void SetAddStaffVisibility()
    {
        //var cookie = Request.Cookies["logininfo"];
        //if (cookie != null && cookie["username"] != null && cookie["password"] != null)
        //{
        //    // Check if username and password match the desired values
        //    if (cookie["username"] == "Fma" && cookie["password"] == "password")
        //    {
        //        lnkAddStaff.Style["display"] = "block";
        //    }
        //    else
        //    {
        //        lnkAddStaff.Style["display"] = "none";
        //    }
        //}
        //else
        //{
        //    lnkAddStaff.Style["display"] = "none";
        //}
    }
    private void SetHeaderMessage()
    {
        using (var context = new autonotificationEntities())
        {
            // Fetch the first message description
            var message = context.Titles.Find(1);
            if (message != null)
            {
                subjectTitle.InnerText = message.projectTitlleDescription;
            }
        }
    }

    protected void Unnamed_LoggingOut(object sender, LoginCancelEventArgs e)
    {
        Context.GetOwinContext().Authentication.SignOut();
    }
    protected void Unnamed_ServerClick(object sender, EventArgs e)
    {
        //logOut and direct to login
        HttpCookie user = Request.Cookies["logininfo"];
        user.Expires = DateTime.UtcNow.AddMinutes(-1);
        Response.Cookies.Add(user);

        FormsAuthentication.RedirectToLoginPage();
    }
}