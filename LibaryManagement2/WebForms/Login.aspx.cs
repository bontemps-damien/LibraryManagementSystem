using System;
using System.Data.SqlClient;
using System.Configuration;

namespace LibaryManagement2.WebForms
{
    public partial class Login : System.Web.UI.Page
    {
        // Event for the Login button 
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;

            string query = "SELECT Role FROM Users WHERE Username = @Username AND Password = @Password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    conn.Close();

                    if (result != null)
                    {
                        string role = result.ToString();
                        if (role == "Librarian")
                        {
                            Response.Redirect("LibrarianPage.aspx");
                        }
                        else if (role == "Member")
                        {
                            Response.Redirect("MemberPage.aspx");
                        }
                    }
                    else
                    {
                        
                        lblNotFound.Text = "Invalid username or password";

                    }
                }
            }

        }
    }
}