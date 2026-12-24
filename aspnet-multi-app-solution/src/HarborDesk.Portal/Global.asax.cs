using System;
using System.Web;

namespace HarborDesk.Portal
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            Application["SuiteName"] = "Harbor Desk";
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            BinGuard.Reject(Context);
        }
    }

    static class BinGuard
    {
        public static void Reject(HttpContext context)
        {
            var path = context.Request.Path ?? string.Empty;
            if (path.IndexOf("/bin/", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.EndsWith("/bin", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 404;
                context.Response.End();
            }
        }
    }
}
