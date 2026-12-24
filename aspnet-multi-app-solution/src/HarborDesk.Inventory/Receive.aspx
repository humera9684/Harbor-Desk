<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Receive.aspx.cs" Inherits="HarborDesk.Inventory.ReceivePage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Receive stock</h1>
  <p class="lede">Add units to an existing SKU after a delivery hits the dock.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= SkuList.ClientID %>">SKU</label>
        <asp:DropDownList ID="SkuList" runat="server" />
      </div>
      <div>
        <label for="<%= QtyBox.ClientID %>">Quantity</label>
        <asp:TextBox ID="QtyBox" runat="server" TextMode="Number" CssClass="qty" />
      </div>
      <asp:Button ID="SaveButton" runat="server" Text="Post receipt" OnClick="SaveButton_Click" />
    </div>
  </div>
  <p><a href="Default.aspx">Back to the stock card</a></p>
</asp:Content>
