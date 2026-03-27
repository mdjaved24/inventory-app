<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="InventoryManagement.Pages.Dashboard" %>

<body style="margin:0; font-family:Arial; background:#f4f6f9;">

<form runat="server" style="padding:40px;">

    <div style="max-width:600px; margin:auto; background:white; padding:25px; border-radius:10px; box-shadow:0 0 10px rgba(0,0,0,0.1);">

        <h2>Dashboard</h2>

        <asp:Label ID="lblUser" runat="server"
            style="font-weight:bold; color:green;" />

        <hr style="margin:20px 0;" />

        <div style="display:flex; gap:10px;">

            <asp:Button ID="btnInventory" runat="server" Text="Go to Inventory"
                OnClick="GoInventory"
                style="padding:10px; background:#007bff; color:white; border:none; border-radius:5px;" />

            <asp:Button ID="btnLogout" runat="server" Text="Logout"
                OnClick="Logout_Click"
                style="padding:10px; background:#dc3545; color:white; border:none; border-radius:5px;" />

        </div>

    </div>

</form>

</body>