<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Reports.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Shift snapshot</h1>
  <p class="lede">A morning rollup for the warehouse lead. Figures follow the sample seed in database/seed.sql.</p>
  <asp:Literal ID="ReportLiteral" runat="server" />
</asp:Content>
