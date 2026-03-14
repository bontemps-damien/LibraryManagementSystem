using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LibaryManagement2.Models;
using System.Configuration;
using System.Data.SqlClient;
namespace LibaryManagement2.Controllers
{
    public class BookController : Controller
    {
        // Search action
        public ActionResult Search(string searchTerm, string searchType)
        {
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
                            Available = Convert.ToBoolean(reader["Available"])
                        });
                    }

                    reader.Close();
                }
            }

            return View(books);
        }
    }
}