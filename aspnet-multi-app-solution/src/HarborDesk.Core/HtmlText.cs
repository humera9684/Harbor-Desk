using System.Web;

namespace HarborDesk.Core
{
    public static class HtmlText
    {
        public static string Encode(string value)
        {
            return HttpUtility.HtmlEncode(value ?? string.Empty);
        }
    }
}
