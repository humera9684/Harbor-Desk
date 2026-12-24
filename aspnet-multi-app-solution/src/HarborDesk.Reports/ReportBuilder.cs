using System.Collections.Generic;

namespace HarborDesk.Reports
{
    public class ReportRow
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public string Note { get; set; }
    }

    public static class ReportBuilder
    {
        public static IList<ReportRow> ShiftSnapshot()
        {
            return new List<ReportRow>
            {
                new ReportRow { Label = "SKUs on the card", Value = "4", Note = "Matches the inventory seed list." },
                new ReportRow { Label = "Below reorder", Value = "1", Note = "Pier lamp oil, 8 L is at 9 against a reorder of 12." },
                new ReportRow { Label = "Open orders", Value = "2", Note = "Picking and open tickets still on the board." },
                new ReportRow { Label = "Open dock tickets", Value = "2", Note = "Seepage and the crane window still need a closer." }
            };
        }
    }
}
