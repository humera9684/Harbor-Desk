using System;
using System.Web;

namespace HarborDesk.Inventory
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var path = Request.Path ?? string.Empty;
            if (path.IndexOf("/bin/", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.EndsWith("/bin", StringComparison.OrdinalIgnoreCase))
            {
                Response.StatusCode = 404;
                Response.End();
            }
        }
    }
}
