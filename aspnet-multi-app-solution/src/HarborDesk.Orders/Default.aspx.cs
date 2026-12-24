using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Orders
{
    public partial class DefaultPage : Page
    {
        protected Literal TableLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            var rows = OrderStore.List();
            if (rows.Count == 0)
            {
                TableLiteral.Text = "<div class=\"empty\"><strong>No orders on the board.</strong><p class=\"muted\">Create a pack ticket when a customer calls the desk.</p></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>Order</th><th>Customer</th><th>SKU</th><th>Qty</th><th>Status</th></tr></thead><tbody>");
            foreach (var order in rows)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"Order\">").Append(HtmlText.Encode(order.OrderNo)).Append("</td>");
                html.Append("<td data-label=\"Customer\">").Append(HtmlText.Encode(order.Customer)).Append("</td>");
                html.Append("<td data-label=\"SKU\">").Append(HtmlText.Encode(order.Sku)).Append("</td>");
                html.Append("<td data-label=\"Qty\">").Append(order.Quantity).Append("</td>");
                html.Append("<td data-label=\"Status\">").Append(HtmlText.Encode(order.Status)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
