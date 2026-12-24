using System;
using System.Web.UI;

namespace HarborDesk.Reports
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "reports", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
