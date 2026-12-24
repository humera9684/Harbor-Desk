using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Reports
{
    public partial class DefaultPage : Page
    {
        protected Literal ReportLiteral;

        protected void Page_Load(object sender, EventArgs e)
        {
            var rows = ReportBuilder.ShiftSnapshot();
            if (rows.Count == 0)
            {
                ReportLiteral.Text = "<div class=\"empty\"><strong>No snapshot for this shift.</strong></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<div class=\"stats\">");
            foreach (var row in rows)
            {
                html.Append("<div class=\"card stat\"><span class=\"muted\">").Append(HtmlText.Encode(row.Label)).Append("</span><strong>").Append(HtmlText.Encode(row.Value)).Append("</strong></div>");
            }
            html.Append("</div><table><thead><tr><th>Measure</th><th>Note</th></tr></thead><tbody>");
            foreach (var row in rows)
            {
                html.Append("<tr><td data-label=\"Measure\">").Append(HtmlText.Encode(row.Label)).Append("</td><td data-label=\"Note\">").Append(HtmlText.Encode(row.Note)).Append("</td></tr>");
            }
            html.Append("</tbody></table>");
            ReportLiteral.Text = html.ToString();
        }
    }
}
