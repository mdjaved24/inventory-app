<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="InventoryManagement.Pages.Inventory" %>

<body style="margin:0; font-family:Arial; background:#f4f6f9;">

<form runat="server" style="padding:40px;">

    <div style="max-width:900px; margin:auto; background:white; padding:25px; border-radius:10px; box-shadow:0 0 10px rgba(0,0,0,0.1);">

        <h2>Inventory Management</h2>

        <!-- Add Product -->
        <div style="display:flex; gap:10px; margin-bottom:20px;">

            <asp:TextBox ID="txtName" runat="server"
                placeholder="Product Name"
                style="flex:1; padding:8px;" />

            <asp:TextBox ID="txtQty" runat="server"
                placeholder="Quantity"
                style="width:120px; padding:8px;" />

            <asp:Button ID="btnAdd" runat="server" Text="Add"
                OnClick="AddProduct_Click"
                style="padding:10px 15px; background:#28a745; color:white; border:none; border-radius:5px;" />

        </div>

        <!-- Grid -->
        <asp:GridView ID="gridProducts" runat="server"
            AutoGenerateColumns="false"
            DataKeyNames="id"
            OnRowEditing="gridProducts_RowEditing"
            OnRowUpdating="gridProducts_RowUpdating"
            OnRowCancelingEdit="gridProducts_RowCancelingEdit"
            OnRowDeleting="gridProducts_RowDeleting"
            style="width:100%; border-collapse:collapse;">

            <HeaderStyle BackColor="#007bff" ForeColor="White" />
            <RowStyle BackColor="#ffffff" />
            <AlternatingRowStyle BackColor="#f2f2f2" />

            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="name" HeaderText="Name" />
                <asp:BoundField DataField="quantity" HeaderText="Quantity" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>

        </asp:GridView>

    </div>

</form>

</body>