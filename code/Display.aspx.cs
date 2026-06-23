using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project
{
    public partial class Display : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudentsWithInternships();
            }
        }
        private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\USER\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security = True; Connect Timeout = 30;Encrypt=False";

        //private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hakour\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }

        protected void BTBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("menu.aspx");
        }


        private void LoadStudentsWithInternships()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Load internships for filter dropdown
                    if (!IsPostBack)
                    {
                        using (SqlCommand cmdInternship = new SqlCommand("SELECT DISTINCT Code, Name FROM TbInternship ORDER BY Name", conn))
                        {
                            DataTable dtInternships = new DataTable();
                            using (SqlDataAdapter sda = new SqlDataAdapter(cmdInternship))
                            {
                                sda.Fill(dtInternships);
                            }

                            ddlInternshipFilter.DataSource = dtInternships;
                            ddlInternshipFilter.DataTextField = "Name";
                            ddlInternshipFilter.DataValueField = "Code";
                            ddlInternshipFilter.DataBind();
                        }
                    }
                    ddlInternshipFilter.Items.Insert(0, new ListItem("---select internship---", ""));
                    // Load students with filters
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "SELECT s.Id, s.FName, s.LName, s.Email, s.Phone, i.Name, i.Status, i.StartDate, i.EndDate, " +
                                        "(SELECT COUNT(*) FROM TbStdInt si2 WHERE si2.Code = i.Code) AS AssignedCount, " +
                                        "i.NbOfStudents " +
                                        "FROM TbStudent s " +
                                        "INNER JOIN TbStdInt si ON s.Id = si.Id " +
                                        "INNER JOIN TbInternship i ON i.Code = si.Code " +
                                        "WHERE 1=1 ";

                        if (!string.IsNullOrEmpty(ddlInternshipFilter.SelectedValue))
                        {
                            cmd.CommandText += "AND i.Code = @InternshipCode ";
                            cmd.Parameters.AddWithValue("@InternshipCode", ddlInternshipFilter.SelectedValue);
                        }

                        cmd.CommandText += "ORDER BY s.FName, s.LName";

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }

                        // Apply status filter and calculate status dynamically
                        DataTable filteredDt = dt.Clone();
                        foreach (DataRow row in dt.Rows)
                        {
                            string calculatedStatus = CalculateInternshipStatus(
                                Convert.ToInt32(row["NbOfStudents"]),
                                row["AssignedCount"] as int? ?? 0,//return 0 if null
                                row["EndDate"] as DateTime?
                            );

                            if (string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) || calculatedStatus == ddlStatusFilter.SelectedValue)
                            {
                                DataRow newRow = filteredDt.NewRow();
                                newRow.ItemArray = row.ItemArray;
                                newRow["Status"] = calculatedStatus;
                                filteredDt.Rows.Add(newRow);
                            }
                        }

                         GridView1.DataSource = filteredDt;
                         GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error loading students: {ex.Message}')</script>");
            }
        }

        private string CalculateInternshipStatus(int nbOfStudents, int assignedCount, DateTime? endDate)
        {//DateTime? can be null

            if (assignedCount == 0)
            {
                return "Open";
            }

            if (assignedCount >= nbOfStudents)
            {
                if (endDate.HasValue)
                {
                    DateTime today = DateTime.Now;
                    if (endDate.Value <= today)
                    {
                        return "Closed";
                    }
                }
                return "Full";
            }

            if (endDate.HasValue)
            {
                DateTime today = DateTime.Now;
                if (endDate.Value <= today)
                {
                    return "Closed";
                }
            }
         return "Open";
        }

        protected void ddlInternshipFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentsWithInternships();
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentsWithInternships();
        }

        protected string GetStatusClass(string status)
        {
            switch (status?.ToLower())
            {
                case "open":
                    return "status-open";
                case "full":
                    return "status-full";
                case "closed":
                    return "status-closed";
                default:
                    return "";
            }
        }
    }
}