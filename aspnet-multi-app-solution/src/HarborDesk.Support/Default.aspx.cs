using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Support
{
    public partial class DefaultPage : Page
    {
        protected Literal NoticeLiteral;
        protected Literal TableLiteral;
        protected TextBox SubjectBox;
        protected TextBox DetailBox;
        protected Button SaveButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            BindTable();
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This ticket was blocked because it did not come from Harbor Desk.</div>";
                BindTable();
                return;
            }

            var error = TicketStore.Open(SubjectBox.Text, DetailBox.Text);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
                BindTable();
                return;
            }

            NoticeLiteral.Text = "<div class=\"notice\">Ticket opened and added to the queue.</div>";
            SubjectBox.Text = string.Empty;
            DetailBox.Text = string.Empty;
            BindTable();
        }

        void BindTable()
        {
            var rows = TicketStore.List();
            if (rows.Count == 0)
            {
                TableLiteral.Text = "<div class=\"empty\"><strong>The queue is clear.</strong><p class=\"muted\">Open a ticket when something on the dock needs a second pair of hands.</p></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>Ticket</th><th>Subject</th><th>Detail</th><th>Status</th></tr></thead><tbody>");
            foreach (var ticket in rows)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"Ticket\">").Append(HtmlText.Encode(ticket.TicketNo)).Append("</td>");
                html.Append("<td data-label=\"Subject\">").Append(HtmlText.Encode(ticket.Subject)).Append("</td>");
                html.Append("<td data-label=\"Detail\">").Append(HtmlText.Encode(ticket.Detail)).Append("</td>");
                html.Append("<td data-label=\"Status\">").Append(HtmlText.Encode(ticket.Status)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
