using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Shipping
{
    public partial class DefaultPage : Page
    {
        protected Literal NoticeLiteral;
        protected Literal TableLiteral;
        protected DropDownList ShipmentList;
        protected Button SailButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindShipments();
            }
            BindTable();
        }

        protected void SailButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This update was blocked because it did not come from Harbor Desk.</div>";
                BindTable();
                return;
            }

            if (string.IsNullOrEmpty(ShipmentList.SelectedValue))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">No vessels are waiting to sail.</div>";
                BindShipments();
                BindTable();
                return;
            }

            var error = ShipmentStore.MarkSailed(ShipmentList.SelectedValue);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
            }
            else
            {
                NoticeLiteral.Text = "<div class=\"notice\">" + HtmlText.Encode(ShipmentList.SelectedValue) + " is marked sailed.</div>";
            }
            BindShipments();
            BindTable();
        }

        void BindShipments()
        {
            ShipmentList.Items.Clear();
            foreach (var row in ShipmentStore.List())
            {
                if (row.Status != "Sailed")
                {
                    ShipmentList.Items.Add(new ListItem(row.ShipmentNo + " · " + row.Vessel, row.ShipmentNo));
                }
            }
            if (ShipmentList.Items.Count == 0)
            {
                ShipmentList.Items.Add(new ListItem("No vessels waiting", ""));
                SailButton.Enabled = false;
            }
            else
            {
                SailButton.Enabled = true;
            }
        }

        void BindTable()
        {
            var rows = ShipmentStore.List();
            if (rows.Count == 0)
            {
                TableLiteral.Text = "<div class=\"empty\"><strong>No sailings on the board.</strong></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>Shipment</th><th>Vessel</th><th>Berth</th><th>Cargo</th><th>Status</th></tr></thead><tbody>");
            foreach (var row in rows)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"Shipment\">").Append(HtmlText.Encode(row.ShipmentNo)).Append("</td>");
                html.Append("<td data-label=\"Vessel\">").Append(HtmlText.Encode(row.Vessel)).Append("</td>");
                html.Append("<td data-label=\"Berth\">").Append(HtmlText.Encode(row.Berth)).Append("</td>");
                html.Append("<td data-label=\"Cargo\">").Append(HtmlText.Encode(row.Cargo)).Append("</td>");
                html.Append("<td data-label=\"Status\">").Append(HtmlText.Encode(row.Status)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
