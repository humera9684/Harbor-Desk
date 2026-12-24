using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Portal
{
    public partial class DefaultPage : Page
    {
        protected Literal CardsLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            var html = new StringBuilder();
            html.Append("<div class=\"cards\">");
            foreach (var app in DeskNotes.Apps())
            {
                html.Append("<article class=\"card\">");
                html.Append("<h2>").Append(HtmlText.Encode(app.Name)).Append("</h2>");
                html.Append("<p>").Append(HtmlText.Encode(app.Summary)).Append("</p>");
                html.Append("<a class=\"btn\" href=\"").Append(HtmlText.Encode(app.Href)).Append("\">Open ").Append(HtmlText.Encode(app.Name)).Append("</a>");
                html.Append("</article>");
            }
            html.Append("</div>");
            CardsLiteral.Text = html.ToString();
        }
    }
}
