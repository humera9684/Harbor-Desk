<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Crew.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Crew roster</h1>
  <p class="lede">Who is on the day and night shifts, and which station they cover.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <div class="toolbar">
    <div>
      <label for="<%= ShiftList.ClientID %>">Show shift</label>
      <asp:DropDownList ID="ShiftList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ShiftList_Changed" />
    </div>
  </div>
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= NameBox.ClientID %>">Name</label>
        <asp:TextBox ID="NameBox" runat="server" />
      </div>
      <div>
        <label for="<%= RoleBox.ClientID %>">Role</label>
        <asp:TextBox ID="RoleBox" runat="server" />
      </div>
      <div>
        <label for="<%= StationBox.ClientID %>">Station</label>
        <asp:TextBox ID="StationBox" runat="server" />
      </div>
      <div>
        <label for="<%= NewShiftList.ClientID %>">Assign shift</label>
        <asp:DropDownList ID="NewShiftList" runat="server" />
      </div>
      <asp:Button ID="SaveButton" runat="server" Text="Add to roster" OnClick="SaveButton_Click" />
    </div>
  </div>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
