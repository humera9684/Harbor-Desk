using System;
using System.Web.UI;

namespace HarborDesk.Portal
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "portal", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
