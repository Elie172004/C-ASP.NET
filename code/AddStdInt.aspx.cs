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
    public partial class AddStdInt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlSelectedInternships(sender, e);
            }
        }

        protected void BTBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("menu.aspx");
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

                }
                catch (Exception ex)
                {
                    ShowMessage($"Error loading internships: {ex.Message}", false);
                }
            }
        }
        //loads students who are not assigned to any internship
        protected void BtnNext_Click(object sender, EventArgs e)
        {
            // Clear previously loaded students
            cblStudents.Items.Clear();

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

                cmd.CommandText = "SELECT s.Id, s.FName, s.LName FROM TbStudent s " +
                                "WHERE s.Id NOT IN (SELECT DISTINCT si.Id FROM TbStdInt si) " +
                                "ORDER BY s.FName, s.LName";

                cmd.Parameters.AddWithValue("@InternshipCode", selectedInternshipCode);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int studentId = reader.GetInt32(0);
                        string fullName = $"{reader["FName"]} {reader["LName"]}";

                        ListItem item = new ListItem(fullName, studentId.ToString());
                        cblStudents.Items.Add(item);
                    }
                    reader.Close();

                    if (cblStudents.Items.Count == 0)
                    {
                        ShowMessage("No available students to assign to this internship.", false);
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"Error loading students: {ex.Message}");
                }
            }
        }

        protected void BtnAssign_Click(object sender, EventArgs e)
        {
            // Check if any students are selected
            if (cblStudents.Items.Count == 0)
            {
                ShowMessage("Please select an internship and load available students first.", false);
                return;
            }

            List<int> selectedStudents = new List<int>();
            foreach (ListItem item in cblStudents.Items)
            {
                if (item.Selected)
                {
                    selectedStudents.Add(Convert.ToInt32(item.Value));
                }
            }

            if (selectedStudents.Count == 0)
            {
                ShowMessage("Please select at least one student to assign.", false);
                return;
            }

            string selectedInternshipCode = ddlInternships.SelectedValue;

            // Get the maximum number of students allowed for this internship
            int maxStudents = 0;
            int currentlyAssigned = 0;

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT NbOfStudents FROM TbInternship WHERE Code = @Code";
                cmd.Parameters.AddWithValue("@Code", selectedInternshipCode);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();//execute a query that returns a single value
                    if (result != null)
                    {
                        maxStudents = Convert.ToInt32(result);
                    }
                    else
                    {
                        ShowMessage("Internship not found or invalid.", false);
                        return;
                    }

                    // Get count of currently assigned students
                    cmd.CommandText = "SELECT COUNT(*) FROM TbStdInt WHERE Code = @Code";
                    currentlyAssigned = Convert.ToInt32(cmd.ExecuteScalar());

                    // Check if adding selected students would exceed the limit
                    if (selectedStudents.Count + currentlyAssigned > maxStudents)
                    {
                        ShowMessage($"Cannot assign {selectedStudents.Count} student(s). This internship allows a maximum of {maxStudents} students, and {currentlyAssigned} are already assigned. You can assign {maxStudents - currentlyAssigned} more student(s).", false);
                        return;
                    }

                }
                catch (Exception ex)
                {
                    ShowMessage($"Error checking internship capacity: {ex.Message}", false);
                    return;
                }
            }

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                try
                {
                    // Update internship count and status
                    using (SqlCommand updateCmd = new SqlCommand())
                    {
                        updateCmd.Connection = conn;
                        updateCmd.CommandType = CommandType.Text;
                        updateCmd.CommandText = "UPDATE TbInternship SET NbOfStudents = NbOfStudents - @Count WHERE Code = @Code";
                        updateCmd.Parameters.AddWithValue("@Count", selectedStudents.Count);
                        updateCmd.Parameters.AddWithValue("@Code", selectedInternshipCode);
                        updateCmd.ExecuteNonQuery();

                        // Check if internship is now full and update status
                        updateCmd.CommandText = "SELECT NbOfStudents FROM TbInternship WHERE Code = @Code";
                        int remainingSpots = Convert.ToInt32(updateCmd.ExecuteScalar());

                        if (remainingSpots == 0)
                        {
                            updateCmd.CommandText = "UPDATE TbInternship SET Status = 'Full' WHERE Code = @Code";
                            updateCmd.ExecuteNonQuery();
                        }
                    }

                    //assign each student
                    foreach (int studentId in selectedStudents)
                    {
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = conn;
                            cmd.CommandType = CommandType.Text;
                            cmd.CommandText = "INSERT INTO TbStdInt (Code, Id) VALUES (@Code, @Id)";
                            cmd.Parameters.AddWithValue("@Id", studentId);
                            cmd.Parameters.AddWithValue("@Code", selectedInternshipCode);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    //clear form
                    cblStudents.Items.Clear();
                    ddlInternships.SelectedIndex = 0;

                    string successMessage = selectedStudents.Count == 1
                        ? "Student assigned to internship successfully!"
                        : $"Successfully assigned {selectedStudents.Count} students to the internship!";

                    ShowMessage(successMessage, true);

                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message, false);
                }
            }
        }
    }
}