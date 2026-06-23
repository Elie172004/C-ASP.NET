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
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadStatistics();
                    LoadInternshipStats();
                }
                catch (Exception ex)
                {
                    ShowError($"An error occurred while loading the dashboard: {ex.Message}");
                }
            }
        }

        // private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hakour\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\USER\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security = True; Connect Timeout = 30;Encrypt=False";

        private SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }

        protected void BTBack_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("menu.aspx");
            }
            catch (Exception ex)
            {
                ShowError($"Error navigating back to menu: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            pnlError.Visible = true;
            pnlSuccess.Visible = false;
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

        protected void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Total Students
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TbStudent", conn))
                        {
                            object result = cmd.ExecuteScalar();
                            int totalStudents = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                            statTotalStudents.InnerText = totalStudents.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        statTotalStudents.InnerText = "N/A";
                        ShowError($"Error loading total students: {ex.Message}");
                    }

                    // Total Internships
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TbInternship", conn))
                        {
                            object result = cmd.ExecuteScalar();
                            int totalInternships = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                            statTotalInternships.InnerText = totalInternships.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        statTotalInternships.InnerText = "N/A";
                        ShowError($"Error loading total internships: {ex.Message}");
                    }

                    // Assigned Students
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(DISTINCT Id) FROM TbStdInt", conn))
                        {
                            object result = cmd.ExecuteScalar();
                            int assignedStudents = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                            statAssignedStudents.InnerText = assignedStudents.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        statAssignedStudents.InnerText = "N/A";
                        ShowError($"Error loading assigned students: {ex.Message}");
                    }

                    // Available Spots
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT SUM(NbOfStudents) FROM TbInternship WHERE Status != 'Closed'", conn))
                        {
                            object result = cmd.ExecuteScalar();
                            int availableSpots = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                            statAvailableSpots.InnerText = availableSpots.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        statAvailableSpots.InnerText = "N/A";
                        ShowError($"Error loading available spots: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // If connection fails, set all to N/A
                statTotalStudents.InnerText = "N/A";
                statTotalInternships.InnerText = "N/A";
                statAssignedStudents.InnerText = "N/A";
                statAvailableSpots.InnerText = "N/A";
                throw new Exception($"Database connection failed: {ex.Message}", ex);
            }
        }

        protected void LoadInternshipStats()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"
                        SELECT i.Name, i.Company, i.Status, i.NbOfStudents AS TotalCapacity,
                               ISNULL(assigned.AssignedCount, 0) AS AssignedStudents,
                               i.NbOfStudents - ISNULL(assigned.AssignedCount, 0) AS AvailableSpots,
                               i.StartDate, i.EndDate,
                               CASE WHEN i.NbOfStudents > 0
                                    THEN (CAST(ISNULL(assigned.AssignedCount, 0) AS FLOAT) / i.NbOfStudents) * 100
                                    ELSE 0
                               END AS FillPercentage
                        FROM TbInternship i
                        LEFT JOIN (
                            SELECT Code, COUNT(*) AS AssignedCount
                            FROM TbStdInt
                            GROUP BY Code
                        ) assigned ON i.Code = assigned.Code
                        ORDER BY i.Name";

                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    // Calculate status dynamically
                    foreach (DataRow row in dt.Rows)
                    {
                        string calculatedStatus = CalculateInternshipStatus(
                            Convert.ToInt32(row["TotalCapacity"]),
                            Convert.ToInt32(row["AssignedStudents"]),
                            row["EndDate"] as DateTime?
                        );
                        row["Status"] = calculatedStatus;
                    }

                    GridViewInternshipStats.DataSource = dt;
                    GridViewInternshipStats.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading internship statistics: {ex.Message}");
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
    }

}