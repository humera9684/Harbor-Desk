using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Orders
{
    public partial class NewOrderPage : Page
    {
        protected Literal NoticeLiteral;
        protected TextBox CustomerBox;
        protected TextBox SkuBox;
        protected TextBox QtyBox;
        protected Button SaveButton;

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This order was blocked because it did not come from Harbor Desk.</div>";
                return;
            }

            int qty;
            if (!int.TryParse(QtyBox.Text, out qty))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">Quantity must be a whole number.</div>";
                return;
            }

            var error = OrderStore.Add(CustomerBox.Text, SkuBox.Text, qty);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
                return;
            }

            NoticeLiteral.Text = "<div class=\"notice\">Order saved. It is now on the outbound board.</div>";
            CustomerBox.Text = string.Empty;
            SkuBox.Text = string.Empty;
            QtyBox.Text = string.Empty;
        }
    }
}
