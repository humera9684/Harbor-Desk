using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Inventory
{
    public partial class DefaultPage : Page
    {
        protected TextBox QueryBox;
        protected Button FilterButton;
        protected Literal TableLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                QueryBox.Text = Request.QueryString["q"] ?? string.Empty;
                BindTable(QueryBox.Text);
            }
        }

        protected void FilterButton_Click(object sender, EventArgs e)
        {
            BindTable(QueryBox.Text);
        }

        void BindTable(string query)
        {
            var rows = InventoryStore.List(query);
            if (rows.Count == 0)
            {
                TableLiteral.Text = "<div class=\"empty\"><strong>No stock matches that filter.</strong><p class=\"muted\">Clear the search or receive a new count from the stock card.</p></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>SKU</th><th>Item</th><th>Bin</th><th>On hand</th><th>Reorder at</th></tr></thead><tbody>");
            foreach (var item in rows)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"SKU\">").Append(HtmlText.Encode(item.Sku)).Append("</td>");
                html.Append("<td data-label=\"Item\">").Append(HtmlText.Encode(item.Name)).Append("</td>");
                html.Append("<td data-label=\"Bin\">").Append(HtmlText.Encode(item.Bin)).Append("</td>");
                html.Append("<td data-label=\"On hand\"").Append(item.IsLow ? " class=\"low\"" : "").Append(">").Append(item.OnHand).Append("</td>");
                html.Append("<td data-label=\"Reorder at\">").Append(item.ReorderAt).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
