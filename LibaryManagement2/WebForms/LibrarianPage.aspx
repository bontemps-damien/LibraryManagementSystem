<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LibrarianPage.aspx.cs" Inherits="LibaryManagement2.WebForms.LibrarianPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Librarian Page</title>
         <style>
               body {
            font-family: Arial, sans-serif;
          
            margin-top: 230px;
            background-color:darkgray;
            background-size: cover;
             overflow-x: hidden; 
        }
        .button {
            display: inline-block;
            padding: 10px 20px;
            margin: 10px;
            font-size: 16px;
            color: #fff;
            background-color:rebeccapurple;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }
        .button:hover {
            background-color: #0056b3;
        }
        .scroll-container {
            height: 200px; 
            overflow-y: auto; 
            position:relative;
            left:30px;
            top: 390px;
        }
        .title{
            font-family: 'Georgia', serif;
            color:blueviolet;
            position:absolute;
            left:30px;
            top: 0px;
           font-size: 60px; 
          text-shadow: 
        4px 1px  #000, 
        -1px -1px 0 #000,
         1px -1px 0 #000,
        -1px 1px 0 #000; 
        }
        .table{
           background-color:rgb(181, 128, 255,0.7);
           border: 2px solid #333; 
           width: 100%;
        }
        .search{
            position:absolute;
            right:50px;
            top:55px;
        }
         .textbox {
             color: blueviolet;
             background-color: rgb(3, 2, 2,0.8);
             width: 20%;
             height: 30px;
             border: none;
             border-radius: 5px;
         }
              .button {
    display: inline-block;
    padding: 10px 20px;
    margin: 10px;
    font-size: 16px;
    color: #fff;
    background-color:rebeccapurple;
    border: none;
    border-radius: 5px;
    cursor: pointer;
}
.button:hover {
    background-color: #0056b3;
}
.subTitle {
    border-bottom: 2px solid black; 
    width: 100%; 
    padding-bottom: 10px; 
    border-bottom-color:darkmagenta;
    font-family: "Trebuchet MS", sans-serif;

}
</style>
</head>
<body>
    <form id="form1" runat="server">
     <div>
      <h1 class ="title">Manga Store</h1>
     </div>

<div style="position:relative; top:50px">
    <h2 class="subTitle">Manage Books</h2>
   
        <div >
            <!-- Add book -->
            <h3>Add New Book</h3>
             <asp:Label ID="lblTitle" runat="server" Text="Title:" />
             <asp:TextBox ID="txtTitle" runat="server" class=" textbox" style="position:absolute; left:125px"/>
             <br />
             <br />
             <asp:Label ID="lblAuthor" runat="server" Text="Author:" />
             <asp:TextBox ID="txtAuthor" runat="server" class=" textbox" style="position:absolute; left:125px" />
             <br />
             <br />
             <asp:Label ID="lblISBN" runat="server" Text="ISBN:" />
             <asp:TextBox ID="txtISBN" runat="server" class=" textbox" style="position:absolute; left:125px" />
             <br />
             <br />
             <asp:Label ID="lblPublicationYear" runat="server" Text="Publication Year:" />
             <asp:TextBox ID="txtPublicationYear" runat="server" class=" textbox" />
             <br />
             <asp:Button ID="btnAddBook" runat="server" Text="Add Book" OnClick="btnAddBook_Click" class="button" style="position:absolute; left:265px" />
             <br />
            <br />
            <br />

             <asp:Label ID="lblMessage" runat="server" Text="" />       
        </div>

        <div style="position:relative; left:700px; top:-260px">
             <!-- Delete Book -->
            <h3>Delete a Book</h3>
            <asp:Label ID="lblBookID" runat="server" Text="Enter Book ID to Delete:" />
            <asp:TextBox ID="txtBookIDToDelete" runat="server"  class=" textbox" />
            <br />
            <asp:Button ID="btnDeleteBook" runat="server" Text="Delete Book" OnClick="btnDeleteBook_Click"  class="button"  style="position:absolute; left:300px"/>
            <asp:Label ID="lblDeleteMessage" runat="server" ForeColor="Red" />
        </div>
</div>
        <div>
             <h2 class="subTitle">Borrow and Return Transactions</h2>
          <div>
              <!-- Borrow Book -->
            <h3>Borrow Book</h3>
            <asp:Label ID="lblUserID" runat="server" Text="User ID:" />
            <asp:TextBox ID="txtUserID" runat="server" class=" textbox" style="position:absolute; left:125px" />
            <br />
              <br />
            <asp:Label ID="lblBookIDToBorrow" runat="server" Text="Book ID:" />
            <asp:TextBox ID="txtBookIDToBorrow" runat="server" class=" textbox" style="position:absolute; left:125px" />
            <br />
              <br />
            <asp:Button ID="btnBorrowBook" runat="server" Text="Borrow Book" OnClick="btnBorrowBook_Click"  class="button" style="position:absolute; left:245px"/>
            <br />
            <br />
            <br />
            <asp:Label ID="lblBorrowMessage" runat="server" Text="" />
           </div>
            <!-- Return Book -->
          <div style="position:relative; left:700px; top:-185px">
            <h3>Return Book</h3> 
            <asp:Label ID="lblBookIDToReturn" runat="server" Text="Book ID:" />
            <asp:TextBox ID="txtBookIDToReturn" runat="server" class=" textbox"  style="position:relative; left:115px" />
            <br />
            <asp:Button ID="btnReturnBook" runat="server" Text="Return Book" OnClick="btnReturnBook_Click"  class="button" style="position:absolute; left:300px" />
              <br />
              <br />
              <br />
               <asp:Label ID="lblReturnMessage" runat="server" Text="" />
          </div>
       </div>

       <div  class ="search ">
            <!-- Search Form -->
            <asp:Label ID="lblSearchTerm" runat="server" Text="Search:"></asp:Label>
            <asp:TextBox ID="txtSearchTerm" runat="server" class=" textbox"></asp:TextBox>

            <asp:Label ID="lblSearchType" runat="server" Text="Search By:"></asp:Label>
            <asp:DropDownList ID="ddlSearchType" runat="server" class=" textbox">
                <asp:ListItem Text="Title" Value="Title"></asp:ListItem>
                <asp:ListItem Text="Author" Value="Author"></asp:ListItem>
                <asp:ListItem Text="ISBN" Value="ISBN"></asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="btnSearch" runat="server" Text="Search/List" OnClick="btnSearch_Click" class="button" />
            <br />
            <asp:Label ID="lblNotFound" runat="server" ForeColor="Red"></asp:Label>

            <!-- Search Results -->
            <div  style =" height: 200px; overflow-y: auto;  " >
            <asp:GridView ID="gvSearchResults" runat="server" AutoGenerateColumns="False" style ="background-color:rgb(181, 128, 255,0.7);border: 2px solid #333;">
                <Columns>
                    <asp:BoundField DataField="BookID" HeaderText="Book ID" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="Author" HeaderText="Author" />
                    <asp:BoundField DataField="ISBN" HeaderText="ISBN" />
                    <asp:BoundField DataField="PublicationYear" HeaderText="Publication Year" />
                    <asp:BoundField DataField="Available" HeaderText="Available" />
                </Columns>
            </asp:GridView>
            </div>
       </div>
     <div>
         <!-- Delete User -->
          <h2 class="subTitle">User Management</h2>
            <h2>Delete User</h2>
            <asp:Label ID="Label1" runat="server" Text="Enter User ID: "></asp:Label>
            <asp:TextBox ID="txtUserIdToDelete" runat="server" class=" textbox"></asp:TextBox>  

            <asp:Button ID="btnDeleteUser" runat="server" Text="Delete User" OnClick="btnDeleteUser_Click" class="button" />
            <asp:Label ID="lblDeleteUserMessage" runat="server" Text="" />
        </div> 
    </form>
</body>
</html>
