using LibaryManagement2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;


namespace LibaryManagement2.WebForms
{
    public partial class MemberPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Load all books when the page first loads
            if (!IsPostBack)
            {
                LoadAllBooks();
            }


        }
        // Event the Search button click 
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchTerm.Text.Trim();
            string searchType = ddlSearchType.SelectedValue;
            List<Book> books = new List<Book>();

            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;
            string query = "";

            if (searchType == "Title")
            {
                query = "SELECT * FROM Books WHERE Title LIKE @searchTerm";
            }
            else if (searchType == "Author")
            {
                query = "SELECT * FROM Books WHERE Author LIKE @searchTerm";
            }
            else if (searchType == "ISBN")
            {
                query = "SELECT * FROM Books WHERE ISBN LIKE @searchTerm";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookID = Convert.ToInt32(reader["BookID"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            PublicationYear = Convert.ToInt32(reader["PublicationYear"]),
                            Available = Convert.ToBoolean(reader["IsAvailable"])
                        });
                    }

                    reader.Close();
                }
            }
            if (books.Count > 0)
            {
                gvSearchResults.DataSource = books;
                gvSearchResults.DataBind();
                lblNotFound.Text = "";  // Clear any previous message
            }
            else
            {
                gvSearchResults.DataSource = null;
                gvSearchResults.DataBind();
                lblNotFound.Text = "No results found for your search criteria.";
            }

        }
        // Method to load all books from the database when the page first loads
        private void LoadAllBooks()
        {
            List<Book> books = new List<Book>();
            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;
            string query = "SELECT * FROM Books";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookID = Convert.ToInt32(reader["BookID"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            PublicationYear = Convert.ToInt32(reader["PublicationYear"]),
                            Available = Convert.ToBoolean(reader["IsAvailable"])
                        });
                    }

                    reader.Close();
                }
            }

            gvView.DataSource = books;
            gvView.DataBind();
        }

    }
}