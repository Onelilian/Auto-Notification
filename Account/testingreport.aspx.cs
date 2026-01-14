using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_testingreport : System.Web.UI.Page
{
    autonotificationEntities db = new autonotificationEntities();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    private DataTable GetStudentGender()
    {

        DataTable dt = new DataTable();
        String strConnString = ConfigurationManager.ConnectionStrings["SMSDBConnectionString"].ConnectionString;
        SqlConnection con = new SqlConnection(strConnString);
        SqlCommand cmd = new SqlCommand();

        cmd.Connection = con;
        string startDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        string endDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

        if (txtStartDate.Text != "")
            startDate = Convert.ToDateTime(txtStartDate.Text).ToString();
        if (txtEndDate.Text != "")
            endDate = Convert.ToDateTime(txtEndDate.Text).ToString();

        SqlDataAdapter adp = new SqlDataAdapter(cmd.CommandText = "SELECT SUM(ISNULL(ac.NoYouths, 0)) AS [NoOfYouths], SUM(ISNULL(ac.NoOfMen, 0)) AS [NoOfMen], SUM(ISNULL(ac.NoOfWomen, 0)) AS [NoOfWomen], SUM(ISNULL(ac.NoChildren, 0)) AS [NoOfChildren] FROM ServiceAttendance ac WHERE ac.ServiceDate >= '" + startDate + "' AND ac.ServiceDate <= '" + endDate + "'", con);

        adp.Fill(dt);
        return dt;

    }

    public void BindStudentGenderPiechart()
    {
        DataTable dt = new DataTable();
        StringBuilder sta = new StringBuilder();

        try
        {
            dt = GetStudentGender();
            if (dt.Rows.Count > 0)
            {
                var stud = (from fa in db.StudentClasses
                            join st in db.Students on fa.StudentNumber equals st.StudentNumber
                            where fa.StudentNumber == st.StudentNumber && (st.Status == "ACTIVE" || st.Status == "Active") && fa.AcademicSessionID == AcademicSessionId
                            select fa.StudentNumber).ToList().Count();

                sta.Append(@"<script type=text/javascript> google.load( visualization, 1, {packages:[corechart]});
                       google.setOnLoadCallback(drawChart);
                       function drawChart() {

        var data = new google.visualization.DataTable();
        data.addColumn('string', 'Gender');
        data.addColumn('number', 'Number of Students');
        data.addRows(" + dt.Rows.Count + ");");
                int i;
                for (i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    sta.Append("data.setValue( " + i + "," + 0 + "," + "'" + dt.Rows[i]["Gender"].ToString() + "');");
                    sta.Append("data.setValue(" + i + "," + 1 + "," + dt.Rows[i]["NoofStudents"].ToString() + ") ;");
                }
                sta.Append("var chart = new google.visualization.PieChart(document.getElementById('chartGender'));");
                sta.Append("var view = new google.visualization.DataView(data);");
                sta.Append("view.setColumns([0,1,{role: 'annotation',type: 'string',calc: 'stringify',  sourceColumn: 1},]);");
                sta.Append("chart.draw(view, {chartArea: { 'width': '98%', 'margin-left': '0%', 'margin-right': '0%','padding-right': '0%', 'height': '50%', 'top': '7%','bottom': '7%', 'text-align': 'center' },fontSize:11,legendFontSize:10,titleFontSize:12,tooltipFontSize:12,height: 300, title: 'Total Number of Students Enrolled Is: " + stud + ". See Graph below.', is3D: true, subtitle: 'Based on a scale of 0 to 20', bar: {groupWidth: '15%'},legend: { position: 'bottom'}, vAxis: { title: 'Group By School  (Scales of 0-20)', ticks: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15,16, 17, 18, 19, 20]}, ");
                sta.Append("}); ");

                // a click handler which grabs some values then redirects the page
                sta.Append("google.visualization.events.addListener(chart, 'select', function() { var selection = chart.getSelection();  var row = selection[0].row; var col = selection[0].column; var SalesPoint = data.getValue(row, 0); location.href = '/AdmDirector/Welcome.aspx?' });");

                sta.Append(" }");
                sta.Append("</script>");
                LitGender.Text = sta.ToString().TrimEnd(',').Replace('*', '"');
            }
        }
        catch (Exception x)
        {

        }
    }
}