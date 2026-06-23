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
    public partial class Internship : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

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
        protected void BTBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("menu.aspx");
        }


        protected void BtnSubmitInt_Click(object sender, EventArgs e)
        {
            //validate inputs
            if (!int.TryParse(TbxCode.Text, out int code) || !int.TryParse(TbxDuration.Text, out int duration) || !int.TryParse(TbxNbOfStd.Text, out int nbOfStd))
            {
                ShowMessage("Please enter a valid integer for code, duration, and number of students", false);
                return;
            }
            if (string.IsNullOrWhiteSpace(TbxCompany.Text) || TbxCompany.Text.Length < 3 || string.IsNullOrWhiteSpace(TbxName.Text) || TbxName.Text.Length < 3)
            {
                ShowMessage("Company name and Name must be at least 3 characters long", false);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(ddlLocation.SelectedValue))
            {
                ShowMessage("Please select a location.", false);
                return;
            }

            if (!string.IsNullOrEmpty(tbxStartDate.Text) && !string.IsNullOrEmpty(tbxEndDate.Text))
            {
                if (DateTime.Parse(tbxEndDate.Text) <= DateTime.Parse(tbxStartDate.Text))
                {
                    ShowMessage("End date must be after start date", false);
                    return;
                }
            }
            if (string.IsNullOrEmpty(tbxStartDate.Text) || string.IsNullOrEmpty(tbxEndDate.Text))
            {
                ShowMessage("Please fill in all date fields.", false); return;
            }

                string status = CalculateInternshipStatus(nbOfStd,0, DateTime.Parse(tbxEndDate.Text));

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType=CommandType.Text;
                cmd.CommandText = "INSERT INTO TbInternship (Code, Name, Company, Duration, NbOfStudents, Status, Description, StartDate, EndDate, Location) VALUES (@Code, @Name, @Company, @Duration, @NbOfStudents, @Status, @Description, @StartDate, @EndDate, @Location)";
                cmd.Parameters.AddWithValue("@Code", TbxCode.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", TbxName.Text.Trim());
                cmd.Parameters.AddWithValue("@Company", TbxCompany.Text.Trim());
                cmd.Parameters.AddWithValue("@Duration", TbxDuration.Text.Trim());
                cmd.Parameters.AddWithValue("@NbOfStudents", TbxNbOfStd.Text.Trim());
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Description", tbxDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", ddlLocation.SelectedValue);
                cmd.Parameters.AddWithValue("@StartDate", DateTime.Parse(tbxStartDate.Text));
                cmd.Parameters.AddWithValue("@EndDate", DateTime.Parse(tbxEndDate.Text));
               
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string internshipName = TbxName.Text.Trim();

                    TbxCode.Text = "";
                    TbxName.Text = "";
                    TbxCompany.Text = "";
                    TbxDuration.Text = "";
                    TbxNbOfStd.Text = "";
                    tbxDescription.Text = "";
                    tbxStartDate.Text = "";
                    tbxEndDate.Text = "";
                    ddlLocation.SelectedIndex = 0;

                    string successMessage = $"Internship '{internshipName}' added successfully!";
                    ShowMessage(successMessage, true);
                    
                }
                catch (SqlException ex)
                {
                    ShowMessage("Error: " + ex.Message, false);
                }
            }
        }
    }
}