using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : Page
{
    autonotificationEntities db = new autonotificationEntities();
    string staffName;
    int userId, staffCatId;

    HttpCookie user = HttpContext.Current.Request.Cookies["logininfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            staffName = user.Values["FullName"];
            if (user.Values["StaffCatID"] != null)
                staffCatId = Convert.ToInt32(user.Values["StaffCatID"]);
            if (user.Values["UserId"] != null)
                userId = Convert.ToInt32(user.Values["UserId"]);

            if (!IsPostBack)
            {

                int totalCustomers = db.Customers.Count();
                if (totalCustomers > 0)
                {
                    totalCustomer.InnerText = totalCustomers.ToString();
                }

                DateTime daily = DateTime.Today;
                int totSMS = (from c in db.Messages
                              select c).ToList().Count();
                if (totSMS > 0)
                    TotalSMS.InnerText = totSMS.ToString();

                int newCustomer = db.Customers.Count(c => c.DateAdded >= daily);
                NewCustomer.InnerText = newCustomer.ToString();
                getCust();
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
    }

    public int Month1 = 0, Month2 = 0, Month3 = 0, Month4 = 0, Month5 = 0, Month6 = 0, Month7 = 0, Month8 = 0, Month9 = 0, Month10 = 0, Month11 = 0, Month12 = 0;
    protected void getCust()
    {
        int currYear = DateTime.UtcNow.AddHours(1).Year;

        //Aug. Customers
        var augCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 8
                       select i).ToList().Count();

        if (augCust > 0)
        {
            Month8 = augCust;
        }

        //Jan. Customers
        var janCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 1
                       select i).ToList().Count();

        if (janCust > 0)
        {
            Month1 = janCust;
        }

        //Feb. Customers
        var FebCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 2
                       select i).ToList().Count();

        if (FebCust > 0)
        {
            Month2 = FebCust;
        }

        //Mar. Customers
        var Marcust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 3
                       select i).ToList().Count();

        if (Marcust > 0)
        {
            Month3 = Marcust;
        }

        //April. Customers
        var AprCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 4
                       select i).ToList().Count();

        if (AprCust > 0)
        {
            Month4 = AprCust;
        }

        //May. Customers
        var MayCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 5
                       select i).ToList().Count();

        if (MayCust > 0)
        {
            Month5 = MayCust;
        }

        //Jun. Customers
        var junCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 6
                       select i).ToList().Count();

        if (junCust > 0)
        {
            Month6 = junCust;
        }

        //Jul. Customers
        var julCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 7
                       select i).ToList().Count();

        if (julCust > 0)
        {
            Month7 = julCust;
        }

        //Sep. Customers
        var SepCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 9
                       select i).ToList().Count();

        if (SepCust > 0)
        {
            Month9 = SepCust;
        }

        //Oct. Customers
        var OctCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 10
                       select i).ToList().Count();

        if (OctCust > 0)
        {
            Month10 = OctCust;
        }

        //Nov. Customers
        var NovCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 11
                       select i).ToList().Count();

        if (NovCust > 0)
        {
            Month11 = NovCust;
        }

        //Dec. Customers
        var decCust = (from i in db.Customers
                       where i.Year == currYear
                       && i.Month == 12
                       select i).ToList().Count();

        if (decCust > 0)
        {
            Month12 = decCust;
        }
    }
}