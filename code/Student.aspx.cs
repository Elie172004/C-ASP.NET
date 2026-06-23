using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

namespace Project
{
    public partial class Student : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\USER\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security = True; Connect Timeout = 30;Encrypt=False";

        // private string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\hakour\Desktop\PROJECT-I3332\project-i32.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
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


        protected void BTSubmitStd_Click(object sender, EventArgs e)
        {
            // Clear any previous messages
            MessagePanel.Visible = false;


            if (!int.TryParse(TbxID.Text, out int id))
            {
                ShowMessage("Please enter a valid integer ID number.", false);
                TbxID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TbxFirstName.Text) || TbxFirstName.Text.Length < 3 ||
                string.IsNullOrWhiteSpace(TbxLastName.Text) || TbxLastName.Text.Length < 3)
            {
                ShowMessage("First name and last name must be at least 3 characters long.", false);

                return;
            }

            string phoneNumber = TbxPhone.Text.Trim().Replace(" ", "").Replace("-", "");
            Regex lebanesePhoneRegex = new Regex(@"^\+961[0-9]{8}$");
            if (!lebanesePhoneRegex.IsMatch(phoneNumber))
            {
                ShowMessage("Please enter a valid Lebanese phone number (e.g., +961 71 234 567)", false);
                TbxPhone.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlLocation.SelectedValue))
            {
                ShowMessage("Please select a location.", false);
                ddlLocation.Focus();
                return;
            }


            try
            {
                using (SqlConnection conn = GetConnection())
                using (SqlCommand cmd = new SqlCommand())
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO TbStudent (Id, FName, LName, Email, Phone, Location) VALUES (@Id, @FName, @LName, @Email, @Phone, @Location)";
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@FName", TbxFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LName", TbxLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", TbxEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", TbxPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Location", ddlLocation.SelectedValue);

                    cmd.ExecuteNonQuery();

                    string firstName = TbxFirstName.Text.Trim();
                    string lastName = TbxLastName.Text.Trim();

                    // Clear form
                    TbxID.Text = "";
                    TbxFirstName.Text = "";
                    TbxLastName.Text = "";
                    TbxEmail.Text = "";
                    TbxPhone.Text = "";
                    ddlLocation.SelectedIndex = 0;

                    string successMessage = $"Student {firstName} {lastName} added successfully!";
                    ShowMessage(successMessage, true);

                    TbxID.Focus();
                }
            }

            catch (Exception ex)
            {
                ShowMessage("An unexpected error occurred. Please try again.|| " + ex.Message + " ||", false);

            }
        }
    }

}
