<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Directory.aspx.cs" Inherits="HarborDesk.Portal.DirectoryPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>App directory</h1>
  <p class="lede">Each row is a separate ASP.NET Web Forms application in this solution.</p>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
