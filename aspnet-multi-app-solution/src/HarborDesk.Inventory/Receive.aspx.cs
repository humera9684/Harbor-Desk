using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Inventory
{
    public partial class ReceivePage : Page
    {
        protected Literal NoticeLiteral;
        protected DropDownList SkuList;
        protected TextBox QtyBox;
        protected Button SaveButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                foreach (var item in InventoryStore.List(null))
                {
                    SkuList.Items.Add(new ListItem(item.Sku + " · " + item.Name, item.Sku));
                }
            }
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This receipt was blocked because it did not come from Harbor Desk.</div>";
                return;
            }

            int qty;
            if (!int.TryParse(QtyBox.Text, out qty))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">Quantity must be a whole number.</div>";
                return;
            }

            var error = InventoryStore.Receive(SkuList.SelectedValue, qty);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
                return;
            }

            NoticeLiteral.Text = "<div class=\"notice\">Posted " + qty + " units to " + HtmlText.Encode(SkuList.SelectedValue) + ".</div>";
            QtyBox.Text = string.Empty;
        }
    }
}
