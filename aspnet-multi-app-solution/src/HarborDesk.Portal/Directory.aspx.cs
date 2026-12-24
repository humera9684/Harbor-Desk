using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Portal
{
    public partial class DirectoryPage : Page
    {
        protected Literal TableLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>App</th><th>What it does</th><th>Status</th></tr></thead><tbody>");
            html.Append("<tr><td data-label=\"App\"><a href=\"/Default.aspx\">Portal</a></td><td data-label=\"What it does\">Suite home and directory.</td><td data-label=\"Status\">Open</td></tr>");
            foreach (var app in DeskNotes.Apps())
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"App\"><a href=\"").Append(HtmlText.Encode(app.Href)).Append("\">").Append(HtmlText.Encode(app.Name)).Append("</a></td>");
                html.Append("<td data-label=\"What it does\">").Append(HtmlText.Encode(app.Summary)).Append("</td>");
                html.Append("<td data-label=\"Status\">").Append(HtmlText.Encode(app.Status)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
