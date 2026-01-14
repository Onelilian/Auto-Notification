using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class searchpage : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{

	}

	[WebMethod]
	public static string[] GetCustomers(string prefix)
	{
		List<string> Workers = new List<string>();
		using (SqlConnection conn = new SqlConnection())
		{
			conn.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			using (SqlCommand cmd = new SqlCommand())
			{
				cmd.CommandText = "SELECT * FROM Worker cs WHERE cs.LastName LIKE '%' + @SearchText + '%' OR cs.FirstName LIKE '%' + @SearchText + '%' OR cs.OtherName LIKE '%' + @SearchText + '%'  OR cs.WorkerNumber LIKE '%' + @SearchText + '%' AND cs.Status = 'ACTIVE'";

				cmd.Parameters.AddWithValue("@SearchText", prefix);
				cmd.Connection = conn;
				conn.Open();
				using (SqlDataReader sdr = cmd.ExecuteReader())
				{
					while (sdr.Read())
					{
                        Workers.Add(string.Format("{0}-{1}", sdr["FirstName"] + " " + sdr["OtherName"] + " " + sdr["LastName"] + " " + sdr["WorkerNumber"], sdr["WorkerID"]));
					}
				}
				conn.Close();
			}
		}
		return Workers.ToArray();
	}
    [WebMethod]
    public static string[] GetInoviceStatus(string prefix)
    {
        List<string> statuses = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Status FROM Worker WHERE Status LIKE @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        statuses.Add(string.Format("{0}-{0}", sdr["Status"]));
                    }
                }
                conn.Close();
            }
        }
        return statuses.ToArray();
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
                cmd.CommandText = "SELECT * FROM Customer cs WHERE cs.FirstName LIKE '%' + @SearchText + '%' OR cs.LastName LIKE '%'  + @SearchText + '%' OR cs.Status = 'Member' AND cs.Status = 'Prospect' ";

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

    [WebMethod]
    public static string[] GetWorker(string prefix)
    {
        List<string> worker = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT cs.WorkerID, ISNULL(cs.FirstName, '') + ' ' + ISNULL(cs.OtherName, '') + ' ' + ISNULL(cs.LastName, '') AS [FullName], cs.WorkerNumber FROM Worker cs WHERE (cs.FirstName LIKE '%' + @SearchText + '%' OR cs.OtherName LIKE '%'  + @SearchText + '%' OR cs.LastName LIKE '%'  + @SearchText + '%' OR cs.WorkerNumber LIKE '%'  + @SearchText + '%') AND cs.Status = 'ACTIVE'";

                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        worker.Add(string.Format("{0}-{1}", sdr["FullName"] + "_" + sdr["WorkerNumber"], sdr["WorkerID"]));
                    }
                }
                conn.Close();
            }
        }
        return worker.ToArray();
    }
}