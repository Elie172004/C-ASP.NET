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
    public partial class ModifyStd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Handle delete action if coming from delete link (do this on every page load)
            if (Request.QueryString["action"] == "delete")
            {
                try
                {
                    int deleteId = Convert.ToInt32(Request.QueryString["id"]);
                    int deleteCode = Convert.ToInt32(Request.QueryString["code"]);
                    DeleteStudentFromInternship(deleteId, deleteCode);
                }
                catch
                {
                    ShowMessage("Invalid delete parameters.", false);
                }
            }

            if (!IsPostBack)
            {
                ddlSelectedInternships(sender, e);

                // Restore selected internship if coming from delete
                if (!string.IsNullOrEmpty(Request.QueryString["selected"]))
                {
                    ddlInternships.SelectedValue = Request.QueryString["selected"];
                    // Automatically load students after delete
                    BtnNext_Click(sender, e);
                }
            }
        }

        //private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hakour\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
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


        protected void ddlSelectedInternships(object sender, EventArgs e)
        {
            string selectedValue = ddlInternships.SelectedValue;

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT Name, Code FROM TbInternship";

                try
                {
                    conn.Open();
                    ddlInternships.DataSource = cmd.ExecuteReader();
                    ddlInternships.DataTextField = "Name";
                    ddlInternships.DataValueField = "Code";
                    ddlInternships.DataBind();
                    ddlInternships.Items.Insert(0, new ListItem("-- Select an Internship --", ""));

                    // Restore the selected value after rebinding
                    if (!string.IsNullOrEmpty(selectedValue))
                    {
                        ddlInternships.SelectedValue = selectedValue;
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"<script>alert('Error loading internships: {ex.Message}')</script>");
                }
            }
        }
        //select students in a specific internship
        protected void BtnNext_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(ddlInternships.SelectedValue))
            {
                ShowMessage("Please select an internship first.", false);
                return;
            }

            string selectedInternshipCode = ddlInternships.SelectedValue;

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                cmd.CommandText = "SELECT s.Id, s.FName, s.LName, s.Email, s.Phone, i.Name, i.Status, i.Code, " +
                                "i.NbOfStudents, i.EndDate, " +
                                "(SELECT COUNT(*) FROM TbStdInt si2 WHERE si2.Code = i.Code) AS AssignedCount " +
                                "FROM TbStudent s " +
                                "INNER JOIN TbStdInt si ON s.Id = si.Id " +
                                "INNER JOIN TbInternship i ON i.Code = si.Code " +
                                "WHERE i.Code = @InternshipCode ";

                cmd.Parameters.AddWithValue("@InternshipCode", selectedInternshipCode);

                try
                {
                    conn.Open();

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    // Add a new column to the DataTable BEFORE binding
                    dt.Columns.Add("Action", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        int studentId = Convert.ToInt32(row["Id"]);
                        string internshipCode = row["Code"].ToString();

                        // Calculate status dynamically
                        string calculatedStatus = CalculateInternshipStatus(
                            Convert.ToInt32(row["NbOfStudents"]),
                            Convert.ToInt32(row["AssignedCount"]),
                            row["EndDate"] as DateTime?
                        );
                        row["Status"] = calculatedStatus;

                        // Build action links - only delete using LinkButton approach
                        row["Action"] = $"<a href='ModifyStd.aspx?action=delete&id={studentId}&code={internshipCode}'>Delete</a>";
                    }

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                catch (Exception ex)
                {
                    Response.Write($"Error loading students: {ex.Message}");
                }
            }
        }


        private void DeleteStudentFromInternship(int studentId, int internshipCode)
        {

            try
            {
                // First, remove the student from internship
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand deleteCmd = new SqlCommand())
                    {
                        conn.Open();
                        deleteCmd.Connection = conn;
                        deleteCmd.CommandType = CommandType.Text;
                        deleteCmd.CommandText = "DELETE FROM TbStdInt WHERE Id = @Id AND Code = @Code";
                        deleteCmd.Parameters.AddWithValue("@Id", studentId);
                        deleteCmd.Parameters.AddWithValue("@Code", internshipCode);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            using (SqlCommand updateCmd = new SqlCommand())
                            {
                                updateCmd.Connection = conn;
                                updateCmd.CommandType = CommandType.Text;
                                updateCmd.CommandText = "UPDATE TbInternship SET NbOfStudents = NbOfStudents + 1 WHERE Code = @Code";
                                updateCmd.Parameters.AddWithValue("@Code", internshipCode);
                                updateCmd.ExecuteNonQuery();

                                // Update status back to Open if it was Full
                                updateCmd.CommandText = "SELECT Status FROM TbInternship WHERE Code = @Code";
                                string currentStatus = updateCmd.ExecuteScalar().ToString();

                                if (currentStatus == "Full")
                                {
                                    updateCmd.CommandText = "UPDATE TbInternship SET Status = 'Open' WHERE Code = @Code";
                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            
                            ShowMessage("Student successfully removed from internship.", true);
                            Response.Redirect("ModifyStd.aspx?selected=" + internshipCode);
                        }
                        else
                        {
                            ShowMessage("Student was not found in this internship.", false);
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private string CalculateInternshipStatus(int nbOfStudents, int assignedCount, DateTime? endDate)
        {
            // If no students assigned, status is Open
            if (assignedCount == 0)
            {
                return "Open";
            }

            // If all spots are filled, status is Full
            if (assignedCount >= nbOfStudents)
            {
                // Also check if end date is close or passed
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

            // If end date is close or passed, status is Closed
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
