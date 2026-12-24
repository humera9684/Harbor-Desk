<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Portal.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Harbor Desk</h1>
  <p class="lede">Eight ASP.NET Web Forms apps for the Pier &amp; Ledger warehouse: portal, inventory, orders, support, shipping, vendors, crew, and reports.</p>
  <div class="stats">
    <div class="card stat"><span class="muted">Shift</span><strong>Day</strong></div>
    <div class="card stat"><span class="muted">Apps</span><strong>8</strong></div>
    <div class="card stat"><span class="muted">Framework</span><strong>.NET 4.7.2</strong></div>
  </div>
  <asp:Literal ID="CardsLiteral" runat="server" />
  <p><a class="btn secondary" href="Directory.aspx">Open the app directory</a></p>
</asp:Content>
