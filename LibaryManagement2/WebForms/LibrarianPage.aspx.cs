using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using LibaryManagement2.Models;

namespace LibaryManagement2.WebForms
{
    public partial class LibrarianPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;  // Clear the message label on page load
        }
        // Event for Add Book button
        protected void btnAddBook_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text;
            string author = txtAuthor.Text;
            string isbn = txtISBN.Text;
            int publicationYear;

            // Validation Title and Author
            if (string.IsNullOrEmpty(title))
            {
                lblMessage.Text = "Title cannot be empty.";
                return;
            }

            if (string.IsNullOrEmpty(author))
            {
                lblMessage.Text = "Author cannot be empty.";
                return;
            }

            // Validation Publication Year
            if (!int.TryParse(txtPublicationYear.Text.Trim(), out publicationYear) || publicationYear > DateTime.Now.Year)
            {
                lblMessage.Text = "Please enter a valid year not greater than the current year.";
                return;
            }

            // Validation ISBN length
            if (isbn.Length != 10 && isbn.Length != 13)
            {
                lblMessage.Text = "ISBN must be 10 or 13 characters long.";
                return;
            }


            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;

            // SQL query to insert a new book into the Books table
            string query = "INSERT INTO Books (Title, Author, ISBN, PublicationYear) VALUES (@Title, @Author, @ISBN, @PublicationYear)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Author", author);
                    cmd.Parameters.AddWithValue("@ISBN", isbn);
                    cmd.Parameters.AddWithValue("@PublicationYear", publicationYear);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }

            lblMessage.Text = "Book added successfully!";
        }
        // Event for Delete Book button
        protected void btnDeleteBook_Click(object sender, EventArgs e)
        {
            int bookID;
            if (int.TryParse(txtBookIDToDelete.Text, out bookID))
            {
                if (DeleteBook(bookID))
                {
                    lblDeleteMessage.Text = "Book deleted successfully!";
                }
                else
                {
                    lblDeleteMessage.Text = "Error: Book ID not found.";
                }
            }
            else
            {
                lblDeleteMessage.Text = "Please enter a valid Book ID.";
            }
        }

        //Method to delete a book from the Books table
        private bool DeleteBook(int bookID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;
            string query = "DELETE FROM Books WHERE BookID = @BookID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    return rowsAffected > 0; // Return true if a row was deleted
                }
            }
        }
        protected void gvAllBooks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int bookID = Convert.ToInt32(e.CommandArgument);
                DeleteBook(bookID);
            }
        }
        // Event for Borrow Book button
        protected void btnBorrowBook_Click(object sender, EventArgs e)
        {
            int userID;
            int bookID;

            // Validation UserID
            if (!int.TryParse(txtUserID.Text, out userID))
            {
                lblBorrowMessage.Text = "Please enter a valid User ID.";
                return;
            }

            // Validation BookID
            if (!int.TryParse(txtBookIDToBorrow.Text, out bookID))
            {
                lblBorrowMessage.Text = "Please enter a valid Book ID.";
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;

            // Check if the book is available
            string checkAvailabilityQuery = "SELECT IsAvailable FROM Books WHERE BookID = @BookID";
            bool isAvailable = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(checkAvailabilityQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    conn.Close();

                    if (result != null)
                    {
                        isAvailable = (bool)result;
                    }
                }
            }

            if (!isAvailable)
            {
                lblBorrowMessage.Text = "This book is not available.";
                return;
            }

            // Check if the book is already borrowed
            string checkBorrowedQuery = "SELECT COUNT(*) FROM BorrowingTransactions WHERE BookID = @BookID AND ReturnDate IS NULL";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(checkBorrowedQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        lblBorrowMessage.Text = "This book is already borrowed.";
                        return;
                    }
                }
            }

            // Insert new borrowing record and update book status
            string borrowQuery = "INSERT INTO BorrowingTransactions (BookID, UserID, BorrowDate) VALUES (@BookID, @UserID, @BorrowDate)";
            string updateBookQuery = "UPDATE Books SET IsAvailable = 0 WHERE BookID = @BookID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand(borrowQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookID);
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@BorrowDate", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(updateBookQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookID);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }

            lblBorrowMessage.Text = "Book borrowed successfully!";
        }

        // Event for Return Book button 
        protected void btnReturnBook_Click(object sender, EventArgs e)
        {
            int bookID;

            // Validation BookID
            if (!int.TryParse(txtBookIDToReturn.Text, out bookID))
            {
                lblReturnMessage.Text = "Please enter a valid Book ID.";
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;

            // Check if the book is borrowed and not yet returned
            string checkQuery = "SELECT COUNT(*) FROM BorrowingTransactions WHERE BookID = @BookID AND ReturnDate IS NULL";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    conn.Close();

                    if (count == 0)
                    {
                        lblReturnMessage.Text = "This book was not borrowed or already returned.";
                        return;
                    }
                }
            }

            // Update the borrowing record to set the return date and update book status
            string returnQuery = "UPDATE BorrowingTransactions SET ReturnDate = @ReturnDate WHERE BookID = @BookID AND ReturnDate IS NULL";
            string updateBookQuery = "UPDATE Books SET IsAvailable = 1 WHERE BookID = @BookID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand(returnQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookID);
                        cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(updateBookQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookID);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }

            lblReturnMessage.Text = "Book returned successfully!";
        }

        // Event for Search button
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchTerm.Text.Trim();
            string searchType = ddlSearchType.SelectedValue;
            List<Book> books = new List<Book>();

            string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;
            string query = "";

            // Build the query based on the selected search type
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
        // Event Delete User button 
        protected void btnDeleteUser_Click(object sender, EventArgs e)
        {
            int userID;

            // Validation UserID input
            if (int.TryParse(txtUserIdToDelete.Text.Trim(), out userID))
            {
               
                string connectionString = ConfigurationManager.ConnectionStrings["LibraryDBConnectionString"].ConnectionString;

              
                string deleteQuery = "DELETE FROM Users WHERE UserID = @UserID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            lblDeleteUserMessage.Text = "User deleted successfully.";
                        }
                        else
                        {
                            lblDeleteUserMessage.Text = "User not found.";
                        }
                    }
                }
            }
            else
            {
                lblDeleteUserMessage.Text = "Please enter a valid User ID.";
            }
        }
    }
}