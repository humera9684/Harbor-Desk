using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using HarborDesk.Core;

namespace HarborDesk.Crew
{
    public partial class DefaultPage : Page
    {
        protected Literal NoticeLiteral;
        protected Literal TableLiteral;
        protected DropDownList ShiftList;
        protected TextBox NameBox;
        protected TextBox RoleBox;
        protected TextBox StationBox;
        protected DropDownList NewShiftList;
        protected Button SaveButton;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShiftList.Items.Add("All");
                ShiftList.Items.Add("Day");
                ShiftList.Items.Add("Night");
                NewShiftList.Items.Add("Day");
                NewShiftList.Items.Add("Night");
            }
            BindTable();
        }

        protected void ShiftList_Changed(object sender, EventArgs e)
        {
            BindTable();
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!RequestGuard.AllowsWrite(Request))
            {
                NoticeLiteral.Text = "<div class=\"notice error\">This roster change was blocked because it did not come from Harbor Desk.</div>";
                BindTable();
                return;
            }

            var error = CrewStore.Add(NameBox.Text, RoleBox.Text, NewShiftList.SelectedValue, StationBox.Text);
            if (error != null)
            {
                NoticeLiteral.Text = "<div class=\"notice error\">" + HtmlText.Encode(error) + "</div>";
                BindTable();
                return;
            }

            NoticeLiteral.Text = "<div class=\"notice\">" + HtmlText.Encode(NameBox.Text.Trim()) + " is on the roster.</div>";
            NameBox.Text = string.Empty;
            RoleBox.Text = string.Empty;
            StationBox.Text = string.Empty;
            BindTable();
        }

        void BindTable()
        {
            var rows = CrewStore.List(ShiftList.SelectedValue);
            if (rows.Count == 0)
            {
                TableLiteral.Text = "<div class=\"empty\"><strong>No crew on that shift.</strong><p class=\"muted\">Add someone to the roster or switch the shift filter.</p></div>";
                return;
            }

            var html = new StringBuilder();
            html.Append("<table><thead><tr><th>Badge</th><th>Name</th><th>Role</th><th>Shift</th><th>Station</th></tr></thead><tbody>");
            foreach (var row in rows)
            {
                html.Append("<tr>");
                html.Append("<td data-label=\"Badge\">").Append(HtmlText.Encode(row.Badge)).Append("</td>");
                html.Append("<td data-label=\"Name\">").Append(HtmlText.Encode(row.Name)).Append("</td>");
                html.Append("<td data-label=\"Role\">").Append(HtmlText.Encode(row.Role)).Append("</td>");
                html.Append("<td data-label=\"Shift\">").Append(HtmlText.Encode(row.Shift)).Append("</td>");
                html.Append("<td data-label=\"Station\">").Append(HtmlText.Encode(row.Station)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table>");
            TableLiteral.Text = html.ToString();
        }
    }
}
