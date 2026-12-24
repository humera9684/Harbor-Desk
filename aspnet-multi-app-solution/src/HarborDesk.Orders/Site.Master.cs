using System;
using System.Web.UI;

namespace HarborDesk.Orders
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "orders", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
