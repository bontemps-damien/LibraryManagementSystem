<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibaryManagement2.WebForms.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
        <style>
   body {
       font-family: Arial, sans-serif;
       text-align: center;
       margin-top: 280px;
       background-image: url("/Image/976013.jpg");
       background-size: cover;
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
    .textbox{
        color:blueviolet;
        background-color:rgb(3, 2, 2,0.8);
        width: 20%; 
        height:30px;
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
.error{
    color:white;
   background-color: darkred;
}
   </style>
</head>
<body>
    <form id="form1" runat="server">
          <div>
     <h2 class="title">Login</h2>
  </div>
        <div>
            <asp:Label ID="lblNotFound" runat="server" class=" error"  style =" position:relative ; left:20px" ></asp:Label>
            <br />
  
            <asp:Label ID="lblUsername" runat="server" Text="Username:" style ="color:aliceblue" />
            <asp:TextBox ID="txtUsername" runat="server" class=" textbox"/>
            <br />
            <br />
            <asp:Label ID="lblPassword" runat="server" Text="Password:" style ="color:aliceblue"/>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" class=" textbox" />
            <br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" class="button" style ="position:relative; left:110px;"  />
             
        </div>
    </form>
</body>
</html>
