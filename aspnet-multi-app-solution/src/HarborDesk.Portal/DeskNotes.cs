using System.Collections.Generic;
using HarborDesk.Core;

namespace HarborDesk.Portal
{
    public static class DeskNotes
    {
        public static IList<AppCard> Apps()
        {
            return new List<AppCard>
            {
                new AppCard { Key = "inventory", Name = "Inventory", Href = SuiteNav.Inventory, Summary = "Bin counts, reorder flags, and receiving.", Status = "Open" },
                new AppCard { Key = "orders", Name = "Orders", Href = SuiteNav.Orders, Summary = "Pack tickets for chandleries and co-ops.", Status = "Open" },
                new AppCard { Key = "support", Name = "Support", Href = SuiteNav.Support, Summary = "Dock tickets for gear, spills, and delays.", Status = "Open" },
                new AppCard { Key = "shipping", Name = "Shipping", Href = SuiteNav.Shipping, Summary = "Berth board for vessels loading and sailing.", Status = "Open" },
                new AppCard { Key = "vendors", Name = "Vendors", Href = SuiteNav.Vendors, Summary = "Supplier list and purchase requests.", Status = "Open" },
                new AppCard { Key = "crew", Name = "Crew", Href = SuiteNav.Crew, Summary = "Day and night roster by station.", Status = "Open" },
                new AppCard { Key = "reports", Name = "Reports", Href = SuiteNav.Reports, Summary = "Shift snapshot across stock, orders, and tickets.", Status = "Open" }
            };
        }
    }
}
