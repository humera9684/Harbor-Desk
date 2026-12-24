<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HarborDesk.Shipping.DefaultPage" MasterPageFile="~/Site.Master" %>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Berth board</h1>
  <p class="lede">Today's sailings from the Pier &amp; Ledger docks. Mark a vessel sailed once the lines are clear.</p>
  <asp:Literal ID="NoticeLiteral" runat="server" />
  <div class="panel">
    <div class="form-row">
      <div>
        <label for="<%= ShipmentList.ClientID %>">Shipment</label>
        <asp:DropDownList ID="ShipmentList" runat="server" />
      </div>
      <asp:Button ID="SailButton" runat="server" Text="Mark sailed" OnClick="SailButton_Click" />
    </div>
  </div>
  <asp:Literal ID="TableLiteral" runat="server" />
</asp:Content>
