<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Orders.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Outbound orders</h1>
  <p class="lede">Pack tickets for chandleries waiting on the pier.</p>
  <p><a class="btn" href="NewOrder.aspx">New order</a></p>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
