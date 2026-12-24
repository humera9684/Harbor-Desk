using System;
using System.Web.UI;

namespace HarborDesk.Vendors
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "vendors", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
