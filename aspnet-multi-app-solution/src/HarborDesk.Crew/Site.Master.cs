using System;
using System.Web.UI;

namespace HarborDesk.Crew
{
    public partial class SiteMaster : MasterPage
    {
        protected string NavClass(string app)
        {
            return string.Equals(app, "crew", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }
    }
}
