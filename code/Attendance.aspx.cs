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
    public partial class Attendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadInternships();
                tbxAttendanceDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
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

        protected void LoadInternships()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT Name, Code FROM TbInternship ";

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

        protected void BtnLoadStudents_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlInternships.SelectedValue))
            {
                ShowMessage("Please select an internship first.", false);
                return;
            }

            string internshipCode = ddlInternships.SelectedValue;

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT s.Id, s.FName, s.LName FROM TbStudent s " +
                                "INNER JOIN TbStdInt si ON s.Id = si.Id " +
                                "WHERE si.Code = @InternshipCode " +
                                "ORDER BY s.FName, s.LName";
                cmd.Parameters.AddWithValue("@InternshipCode", internshipCode);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    GridViewStudents.DataSource = dt;
                    GridViewStudents.DataBind();

                }
                catch (Exception ex)
                {
                    ShowMessage($"Error loading students: {ex.Message}", false);
                }
            }
        }

        protected void BtnSaveAttendance_Click(object sender, EventArgs e)
        {
            if (GridViewStudents.Rows.Count == 0)
            {
                ShowMessage("Please load students first.", false);
                return;
            }

            if (string.IsNullOrEmpty(tbxAttendanceDate.Text))
            {
                ShowMessage("Please select an attendance date.", false);
                return;
            }

            string internshipCode = ddlInternships.SelectedValue;
            DateTime attendanceDate = DateTime.Parse(tbxAttendanceDate.Text);

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                foreach (GridViewRow row in GridViewStudents.Rows)
                {
                    int studentId = Convert.ToInt32(row.Cells[0].Text);
                    DropDownList ddlAttendance = (DropDownList)row.FindControl("ddlAttendance");
                    string status = ddlAttendance.SelectedValue;
                    if (status == "0")
                    {
                        ShowMessage("Please select an attendance status for all students.", false);
                        return;
                    }
                    else
                    {

                        using (SqlCommand checkCmd = new SqlCommand())
                        {
                            checkCmd.Connection = conn;
                            checkCmd.CommandType = CommandType.Text;
                            checkCmd.CommandText = "SELECT COUNT(*) FROM TbAttendance " +
                                                "WHERE StudentId = @StudentId AND InternshipCode = @InternshipCode AND AttendanceDate = @AttendanceDate";
                            checkCmd.Parameters.AddWithValue("@StudentId", studentId);
                            checkCmd.Parameters.AddWithValue("@InternshipCode", internshipCode);
                            checkCmd.Parameters.AddWithValue("@AttendanceDate", attendanceDate);

                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                            using (SqlCommand cmd = new SqlCommand())
                            {
                                cmd.Connection = conn;
                                cmd.CommandType = CommandType.Text;

                                if (exists > 0)
                                {
                                    // Update existing record
                                    cmd.CommandText = "UPDATE TbAttendance SET Status = @Status " +
                                                    "WHERE StudentId = @StudentId AND InternshipCode = @InternshipCode AND AttendanceDate = @AttendanceDate";
                                }
                                else
                                {
                                    // Insert new record
                                    cmd.CommandText = "INSERT INTO TbAttendance (StudentId, InternshipCode, AttendanceDate, Status) " +
                                                    "VALUES (@StudentId, @InternshipCode, @AttendanceDate, @Status)";
                                }

                                cmd.Parameters.AddWithValue("@StudentId", studentId);
                                cmd.Parameters.AddWithValue("@InternshipCode", internshipCode);
                                cmd.Parameters.AddWithValue("@AttendanceDate", attendanceDate);
                                cmd.Parameters.AddWithValue("@Status", status);

                                try
                                {
                                    cmd.ExecuteNonQuery();
                                }
                                catch (Exception ex)
                                {
                                    ShowMessage("Error: " + ex.Message, false);
                                    return;
                                }
                            }
                        }
                    }
                }

                ShowMessage("Attendance recorded successfully!", true);
            }
        }

        protected void BtnViewHistory_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT CONCAT(s.FName, ' ', s.LName) AS StudentName, a.AttendanceDate, a.Status, i.Name AS InternshipName " +
                                "FROM TbAttendance a " +
                                "INNER JOIN TbStudent s ON a.StudentId = s.Id " +
                                "INNER JOIN TbInternship i ON a.InternshipCode = i.Code " +
                                "ORDER BY a.AttendanceDate DESC, i.Name, s.FName";

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    GridViewHistory.DataSource = dt;
                    GridViewHistory.DataBind();
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error loading attendance history: {ex.Message}", false);
                }
            }
        }
    }
}