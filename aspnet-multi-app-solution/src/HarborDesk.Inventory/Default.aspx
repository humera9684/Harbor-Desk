<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Inventory.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Stock card</h1>
  <p class="lede">On-hand counts for the day warehouse. Lamp oil is already under its reorder point.</p>
  <div class="toolbar">
    <div>
      <label for="<%= QueryBox.ClientID %>">Find SKU, name, or bin</label>
      <asp:TextBox ID="QueryBox" runat="server" />
    </div>
    <asp:Button ID="FilterButton" runat="server" Text="Filter" OnClick="FilterButton_Click" />
    <a class="btn secondary" href="Receive.aspx">Receive stock</a>
  </div>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
