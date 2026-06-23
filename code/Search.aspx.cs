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
    public partial class Search : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridViewResults.Visible = false;
                GridViewInternships.Visible = false;
                pnlStudentResults.Visible = false;
                pnlInternshipResults.Visible = false;
            }
        }

        // private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hakour\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\USER\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security = True; Connect Timeout = 30;Encrypt=False";

        private SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            MessagePanel.Visible = true;
            if (isSuccess)
            {
                MessagePanel.CssClass = "message-container alert-success";
                MessageLabel.Text = "✅ " + message;
            }
            else
            {
                MessagePanel.CssClass = "message-container alert-danger";
                MessageLabel.Text = "❌ " + message;
            }

            // Add fade-out effect after 4 seconds
            ScriptManager.RegisterStartupScript(this, GetType(), "fadeOutMessage",
                "setTimeout(function() { document.getElementById('" + MessagePanel.ClientID + "').style.display = 'none'; }, 4000);", true);
        }

        protected void BTBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("menu.aspx");
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxSearch.Text))
            {
                ShowMessage("Please enter a search term.", false);
                return;
            }

            string searchTerm = tbxSearch.Text.Trim(); 
            string searchType = GetSelectedSearchType();

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                conn.Open();

                if (searchType == "student")
                {
                    // Search by student name
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT s.Id, s.FName, s.LName, s.Email, s.Phone, ISNULL(i.Name, 'Not Assigned') AS InternshipName " +
                                    "FROM TbStudent s " +
                                    "LEFT JOIN TbStdInt si ON s.Id = si.Id " +
                                    "LEFT JOIN TbInternship i ON si.Code = i.Code " +
                                    "WHERE s.FName LIKE @SearchTerm OR s.LName LIKE @SearchTerm " +
                                    "ORDER BY s.FName, s.LName";
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    GridViewResults.DataSource = dt;
                    GridViewResults.DataBind();
                    GridViewResults.Visible = true;
                    pnlStudentResults.Visible = true;
                    pnlInternshipResults.Visible = false;
                }
                else if (searchType == "internship")
                {
                    // Search by internship name
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT i.Code, i.Name, i.Company, i.Status, i.Duration, i.NbOfStudents, i.StartDate, i.EndDate, i.Description, " +
                                    "ISNULL(AssignedCount, 0) AS AssignedCount " +
                                    "FROM TbInternship i " +
                                    "LEFT JOIN (SELECT Code, COUNT(*) AS AssignedCount FROM TbStdInt GROUP BY Code) si ON i.Code = si.Code " +
                                    "WHERE i.Name LIKE @SearchTerm " +
                                    "ORDER BY i.Name";
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    // Calculate status dynamically
                    foreach (DataRow row in dt.Rows)
                    {
                        string calculatedStatus = CalculateInternshipStatus(
                            Convert.ToInt32(row["NbOfStudents"]),
                            Convert.ToInt32(row["AssignedCount"]),
                            row["EndDate"] as DateTime?
                        );
                        row["Status"] = calculatedStatus;
                    }

                    GridViewInternships.DataSource = dt;
                    GridViewInternships.DataBind();
                    GridViewInternships.Visible = true;
                    pnlInternshipResults.Visible = true;
                    pnlStudentResults.Visible = false;
                }
                else if (searchType == "company")
                {
                    // Search by company name
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT i.Code, i.Name, i.Company, i.Status, i.Duration, i.NbOfStudents, i.StartDate, i.EndDate, i.Description, " +
                                    "ISNULL(AssignedCount, 0) AS AssignedCount " +
                                    "FROM TbInternship i " +
                                    "LEFT JOIN (SELECT Code, COUNT(*) AS AssignedCount FROM TbStdInt GROUP BY Code) si ON i.Code = si.Code " +
                                    "WHERE i.Company LIKE @SearchTerm " +
                                    "ORDER BY i.Company";
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    // Calculate status dynamically
                    foreach (DataRow row in dt.Rows)
                    {
                        string calculatedStatus = CalculateInternshipStatus(
                            Convert.ToInt32(row["NbOfStudents"]),
                            Convert.ToInt32(row["AssignedCount"]),
                            row["EndDate"] as DateTime?
                        );
                        row["Status"] = calculatedStatus;
                    }

                    GridViewInternships.DataSource = dt;
                    GridViewInternships.DataBind();
                    GridViewInternships.Visible = true;
                    pnlInternshipResults.Visible = true;
                    pnlStudentResults.Visible = false;
                }
            }
        }

        private string GetSelectedSearchType()
        {
            if (rbStudent.Checked) return "student";
            if (rbInternship.Checked) return "internship";
            if (rbCompany.Checked) return "company";
            return "student"; // default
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