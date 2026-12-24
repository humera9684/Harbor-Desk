using System;
using System.Web.UI;

namespace HarborDesk.Inventory
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "inventory", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
