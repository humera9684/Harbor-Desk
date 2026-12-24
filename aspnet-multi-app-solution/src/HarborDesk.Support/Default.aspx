<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Support.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Dock tickets</h1>
  <p class="lede">Log gear problems, spills, and delays before the next tide change.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= SubjectBox.ClientID %>">Subject</label>
        <asp:TextBox ID="SubjectBox" runat="server" />
      </div>
    </div>
    <div class="form-row">
      <div>
        <label for="<%= DetailBox.ClientID %>">Detail</label>
        <asp:TextBox ID="DetailBox" runat="server" TextMode="MultiLine" />
      </div>
      <asp:Button ID="SaveButton" runat="server" Text="Open ticket" OnClick="SaveButton_Click" />
    </div>
  </div>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
