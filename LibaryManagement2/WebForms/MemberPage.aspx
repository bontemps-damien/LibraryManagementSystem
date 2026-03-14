<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MemberPage.aspx.cs" Inherits="LibaryManagement2.WebForms.MemberPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Page</title>
     <style>
               body {
            font-family: Arial, sans-serif;
          
            margin-top: 20px;
            background-image: url("/Image/ab61a16348f5e5752dc4012a3f56e846.jpg");
            background-size: cover;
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
            height: 300px; 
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
         <div>
     <h1 class ="title">Manga Store</h1>
 </div>
        <div class ="search ">
     <!-- Search Form -->
    <asp:Label ID="lblSearchTerm" runat="server" Text="Search:"  style ="color:aliceblue"></asp:Label>
    <asp:TextBox ID="txtSearchTerm" runat="server" class=" textbox"></asp:TextBox>

    <asp:Label ID="lblSearchType" runat="server" Text="Search By:"  style ="color:aliceblue"></asp:Label>
    <asp:DropDownList ID="ddlSearchType" runat="server" class=" textbox">
        <asp:ListItem Text="Title" Value="Title"></asp:ListItem>
        <asp:ListItem Text="Author" Value="Author"></asp:ListItem>
        <asp:ListItem Text="ISBN" Value="ISBN"></asp:ListItem>
    </asp:DropDownList>

    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" class="button" />
     <br />
    <asp:Label ID="lblNotFound" runat="server" ForeColor="Red"></asp:Label>

    <!-- Search Results -->
    <asp:GridView ID="gvSearchResults" runat="server" AutoGenerateColumns="False" class="table">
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
        <!-- Book list -->
     <div class="scroll-container">
          <asp:Label ID="Label3" runat="server" Text="Books list" Font-Size="28px" style ="color:aliceblue;  background-color: rgb(3, 2, 2,0.8);"></asp:Label>
        
                <asp:GridView ID="gvView" runat="server" AutoGenerateColumns="False" style ="background-color:rgb(181, 128, 255,0.7);border: 2px solid #333; width: 90%; ">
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
    </form>
</body>
</html>
