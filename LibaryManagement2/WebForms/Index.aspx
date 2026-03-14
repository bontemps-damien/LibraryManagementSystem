<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="LibaryManagement2.WebForms.Index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Index Page</title>
     <style>
        body {
            font-family: Arial, sans-serif;
       
            margin-top: 20px;
            background-image: url("/Image/IMG_83412.jpeg");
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
            top: 100px;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1 class ="title">Manga Store</h1>
        </div>
        <div style="position:absolute; top: 60px; right:50px;">
            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="button" OnClick="btnRegister_Click" />
            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="button" OnClick="btnLogin_Click" />
        </div>
        
 <!-- A scrollable container for the list of books. -->
  <div class="scroll-container" >
      <asp:Label ID="Label3" runat="server" Text="Books list" Font-Size="28px" style ="color:aliceblue;  background-color: rgb(3, 2, 2,0.8);"></asp:Label>
             <asp:GridView ID="gvView" runat="server" AutoGenerateColumns="False" style ="background-color:rgb(181, 128, 255,0.7);border: 2px solid #333; width: 90%; " >
                 <Columns>
                     <asp:BoundField DataField="BookID" HeaderText="Book ID" />
                     <asp:BoundField DataField="Title" HeaderText="Title" />
                     <asp:BoundField DataField="Author" HeaderText="Author" />
                     <asp:BoundField DataField="ISBN" HeaderText="ISBN" />
                     <asp:BoundField DataField="PublicationYear" HeaderText="Publication Year" />
                     
                 </Columns>
             </asp:GridView>
         </div>
    </form>
</body>
</html>
