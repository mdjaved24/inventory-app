<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="InventoryManagement.Pages.Login" %>

<!DOCTYPE html>
<html>
<head>
    <title>Login</title>
</head>

<body style="margin:0; font-family: Arial; background: #f4f6f9;">

<form runat="server" style="display:flex; justify-content:center; align-items:center; height:100vh;">

    <div style="width:350px; padding:25px; background:white; border-radius:10px; box-shadow:0 0 10px rgba(0,0,0,0.1);">

        <h2 style="text-align:center; margin-bottom:20px;">Login</h2>

        <div style="margin-bottom:15px;">
            <label>Username</label>
            <asp:TextBox ID="txtUser" runat="server"
                style="width:100%; padding:8px; margin-top:5px;" />
        </div>

        <div style="margin-bottom:15px;">
            <label>Password</label>
            <asp:TextBox ID="txtPass" runat="server" TextMode="Password"
                style="width:100%; padding:8px; margin-top:5px;" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Login"
            OnClick="Login_Click"
            style="width:100%; padding:10px; background:#007bff; color:white; border:none; border-radius:5px;" />

        <asp:Label ID="lblMsg" runat="server"
            style="color:red; display:block; margin-top:10px; text-align:center;" />

    </div>

</form>

</body>
</html>