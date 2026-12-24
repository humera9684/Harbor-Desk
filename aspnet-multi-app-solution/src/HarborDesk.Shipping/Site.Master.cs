using System;
using System.Web.UI;

namespace HarborDesk.Shipping
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "shipping", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
