<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Vendors.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Vendors</h1>
  <p class="lede">Suppliers for rope, lamp oil, and crates. Open a purchase request when a bin runs low.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <asp:Literal ID="VendorLiteral" runat="server" />
  <h2>Purchase requests</h2>
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= VendorList.ClientID %>">Vendor</label>
        <asp:DropDownList ID="VendorList" runat="server" />
      </div>
      <div>
        <label for="<%= ItemBox.ClientID %>">Item</label>
        <asp:TextBox ID="ItemBox" runat="server" />
      </div>
      <div>
        <label for="<%= QtyBox.ClientID %>">Quantity</label>
        <asp:TextBox ID="QtyBox" runat="server" TextMode="Number" CssClass="qty" />
      </div>
      <asp:Button ID="SaveButton" runat="server" Text="Open request" OnClick="SaveButton_Click" />
    </div>
  </div>
  <asp:Literal ID="RequestLiteral" runat="server" />
</asp:Content>
