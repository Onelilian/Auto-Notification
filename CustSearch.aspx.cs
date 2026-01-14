using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CustSearch : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static string[] Getstaff(string prefix)
    {
        List<string> Customer = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT * FROM Customer cs WHERE cs.FirstName LIKE '%' + @SearchText + '%' OR cs.LastName LIKE '%'  + @SearchText  + @SearchText + '%' OR cs.Status = 'Member' AND cs.Status = 'Prospect' ";

                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Customer.Add(string.Format("{0}-{1}", sdr["FirstName"] + " " + sdr["LastName"], sdr["CustomerID"]));
                    }
                }
                conn.Close();
            }
        }
        return Customer.ToArray();
    }
    [WebMethod]
    public static string[] GetActDeaStaff(string prefix)
    {
        List<string> custatuses = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Status FROM Customer WHERE Status LIKE @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        custatuses.Add(string.Format("{0}-{0}", sdr["Status"]));
                    }
                }
                conn.Close();
            }
        }
        return custatuses.ToArray();
    }
}