<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NewOrder.aspx.cs" Inherits="HarborDesk.Orders.NewOrderPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>New order</h1>
  <p class="lede">Open a pack ticket. Stock is confirmed later on the warehouse floor.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= CustomerBox.ClientID %>">Customer</label>
        <asp:TextBox ID="CustomerBox" runat="server" />
      </div>
      <div>
        <label for="<%= SkuBox.ClientID %>">SKU</label>
        <asp:TextBox ID="SkuBox" runat="server" />
      </div>
      <div>
        <label for="<%= QtyBox.ClientID %>">Quantity</label>
        <asp:TextBox ID="QtyBox" runat="server" TextMode="Number" CssClass="qty" />
      </div>
      <asp:Button ID="SaveButton" runat="server" Text="Save order" OnClick="SaveButton_Click" />
    </div>
  </div>
  <p><a href="Default.aspx">Back to orders</a></p>
</asp:Content>
