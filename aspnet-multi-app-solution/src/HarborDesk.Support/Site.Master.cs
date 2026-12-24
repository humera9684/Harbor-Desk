using System;
using System.Web.UI;

namespace HarborDesk.Support
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "support", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
