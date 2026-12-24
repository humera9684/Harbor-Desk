using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Inventory
{
    public static class InventoryStore
    {
        static readonly object Gate = new object();
        static readonly List<StockItem> Items = Seed();

        static List<StockItem> Seed()
        {
            return new List<StockItem>
            {
                new StockItem { Sku = "ROPE-12", Name = "12 mm dock line", Bin = "A-04", OnHand = 46, ReorderAt = 20 },
                new StockItem { Sku = "LAMP-08", Name = "Pier lamp oil, 8 L", Bin = "B-11", OnHand = 9, ReorderAt = 12 },
                new StockItem { Sku = "CRATE-S", Name = "Small oak crate", Bin = "C-02", OnHand = 120, ReorderAt = 40 },
                new StockItem { Sku = "GLOVE-L", Name = "Deck gloves, large", Bin = "A-19", OnHand = 18, ReorderAt = 15 }
            };
        }

        public static IList<StockItem> List(string query)
        {
            lock (Gate)
            {
                IEnumerable<StockItem> rows = Items;
                if (!string.IsNullOrWhiteSpace(query))
                {
                    var q = query.Trim();
                    rows = rows.Where(i =>
                        i.Sku.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        i.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        i.Bin.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                return rows.Select(Clone).ToList();
            }
        }

        public static StockItem Find(string sku)
        {
            lock (Gate)
            {
                var item = Items.FirstOrDefault(i => string.Equals(i.Sku, sku, StringComparison.OrdinalIgnoreCase));
                return item == null ? null : Clone(item);
            }
        }

        public static string Receive(string sku, int quantity)
        {
            if (quantity <= 0)
            {
                return "Enter a quantity greater than zero.";
            }

            lock (Gate)
            {
                var item = Items.FirstOrDefault(i => string.Equals(i.Sku, sku, StringComparison.OrdinalIgnoreCase));
                if (item == null)
                {
                    return "That SKU is not on the stock card.";
                }
                item.OnHand += quantity;
                return null;
            }
        }

        static StockItem Clone(StockItem item)
        {
            return new StockItem
            {
                Sku = item.Sku,
                Name = item.Name,
                Bin = item.Bin,
                OnHand = item.OnHand,
                ReorderAt = item.ReorderAt
            };
        }
    }
}
