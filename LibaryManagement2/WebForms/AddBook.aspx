<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddBook.aspx.cs" Inherits="LibraryManagement2.AddBook" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Book</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Add New Book</h2>
            <asp:Label ID="lblTitle" runat="server" Text="Title:" />
            <asp:TextBox ID="txtTitle" runat="server" />
            <br />
            <asp:Label ID="lblAuthor" runat="server" Text="Author:" />
            <asp:TextBox ID="txtAuthor" runat="server" />
            <br />
            <asp:Label ID="lblISBN" runat="server" Text="ISBN:" />
            <asp:TextBox ID="txtISBN" runat="server" />
            <br />
            <asp:Label ID="lblPublicationYear" runat="server" Text="Publication Year:" />
            <asp:TextBox ID="txtPublicationYear" runat="server" />
            <br />
            <asp:Button ID="btnAddBook" runat="server" Text="Add Book" OnClick="btnAddBook_Click" />
        </div>
    </form>
</body>
</html>
