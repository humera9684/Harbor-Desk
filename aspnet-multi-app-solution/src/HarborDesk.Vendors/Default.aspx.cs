using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Vendors
{
    public partial class DefaultPage : Page
    {
        protected Literal NoticeLiteral;
        protected Literal VendorLiteral;
        protected Literal RequestLiteral;
        protected DropDownList VendorList;
        protected TextBox ItemBox;
        protected TextBox QtyBox;
        protected Button SaveButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                foreach (var vendor in VendorStore.ListVendors())
                {
                    VendorList.Items.Add(new ListItem(vendor.Name, vendor.Code));
                }
            }
            Bind();
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This request was blocked because it did not come from Harbor Desk.</div>";
                Bind();
                return;
            }

            int qty;
            if (!int.TryParse(QtyBox.Text, out qty))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">Quantity must be a whole number.</div>";
                Bind();
                return;
            }

            var error = VendorStore.AddRequest(VendorList.SelectedValue, ItemBox.Text, qty);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
                Bind();
                return;
            }

            NoticeLiteral.Text = "<div class=\"notice\">Purchase request opened.</div>";
            ItemBox.Text = string.Empty;
            QtyBox.Text = string.Empty;
            Bind();
        }

        void Bind()
        {
            var vendors = VendorStore.ListVendors();
            var vendorHtml = new StringBuilder();
            vendorHtml.Append("<table><thead><tr><th>Code</th><th>Vendor</th><th>Supplies</th><th>Phone</th></tr></thead><tbody>");
            foreach (var vendor in vendors)
            {
                vendorHtml.Append("<tr>");
                vendorHtml.Append("<td data-label=\"Code\">").Append(HtmlText.Encode(vendor.Code)).Append("</td>");
                vendorHtml.Append("<td data-label=\"Vendor\">").Append(HtmlText.Encode(vendor.Name)).Append("</td>");
                vendorHtml.Append("<td data-label=\"Supplies\">").Append(HtmlText.Encode(vendor.Supplies)).Append("</td>");
                vendorHtml.Append("<td data-label=\"Phone\">").Append(HtmlText.Encode(vendor.Phone)).Append("</td>");
                vendorHtml.Append("</tr>");
            }
            vendorHtml.Append("</tbody></table>");
            VendorLiteral.Text = vendorHtml.ToString();

            var requests = VendorStore.ListRequests();
            if (requests.Count == 0)
            {
                RequestLiteral.Text = "<div class=\"empty\"><strong>No purchase requests are open.</strong></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>Request</th><th>Vendor</th><th>Item</th><th>Qty</th><th>Status</th></tr></thead><tbody>");
            foreach (var row in requests)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"Request\">").Append(HtmlText.Encode(row.RequestNo)).Append("</td>");
                html.Append("<td data-label=\"Vendor\">").Append(HtmlText.Encode(row.VendorCode)).Append("</td>");
                html.Append("<td data-label=\"Item\">").Append(HtmlText.Encode(row.Item)).Append("</td>");
                html.Append("<td data-label=\"Qty\">").Append(row.Quantity).Append("</td>");
                html.Append("<td data-label=\"Status\">").Append(HtmlText.Encode(row.Status)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            RequestLiteral.Text = html.ToString();
        }
    }
}
