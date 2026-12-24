using System.Web;

namespace HarborDesk.Core
{
    public static class RequestGuard
    {
        public static bool AllowsWrite(HttpRequest request)
        {
            if (request == null)
            {
                return false;
            }

            var site = request.Headers["Sec-Fetch-Site"];
            if (string.IsNullOrEmpty(site))
            {
                return true;
            }

            return site == "same-origin" || site == "none";
        }
    }
}
