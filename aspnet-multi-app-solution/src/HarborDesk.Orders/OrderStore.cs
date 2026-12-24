using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Orders
{
    public static class OrderStore
    {
        static readonly object Gate = new object();
        static readonly List<SalesOrder> Orders = Seed();
        static int NextNumber = 1044;

        static List<SalesOrder> Seed()
        {
            return new List<SalesOrder>
            {
                new SalesOrder { OrderNo = "PO-1041", Customer = "North Quay Chandlery", Sku = "ROPE-12", Quantity = 8, Status = "Packed", CreatedOn = new DateTime(2026, 12, 21, 9, 10, 0) },
                new SalesOrder { OrderNo = "PO-1042", Customer = "Lantern House", Sku = "LAMP-08", Quantity = 4, Status = "Picking", CreatedOn = new DateTime(2026, 12, 22, 14, 40, 0) },
                new SalesOrder { OrderNo = "PO-1043", Customer = "East Slip Co-op", Sku = "CRATE-S", Quantity = 20, Status = "Open", CreatedOn = new DateTime(2026, 12, 23, 8, 5, 0) }
            };
        }

        public static IList<SalesOrder> List()
        {
            lock (Gate)
            {
                return Orders.Select(Clone).OrderByDescending(o => o.CreatedOn).ToList();
            }
        }

        public static string Add(string customer, string sku, int quantity)
        {
            if (string.IsNullOrWhiteSpace(customer))
            {
                return "Customer name is required.";
            }
            if (string.IsNullOrWhiteSpace(sku))
            {
                return "SKU is required.";
            }
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }

            lock (Gate)
            {
                Orders.Add(new SalesOrder
                {
                    OrderNo = "PO-" + NextNumber,
                    Customer = customer.Trim(),
                    Sku = sku.Trim().ToUpperInvariant(),
                    Quantity = quantity,
                    Status = "Open",
                    CreatedOn = DateTime.Now
                });
                NextNumber += 1;
                return null;
            }
        }

        static SalesOrder Clone(SalesOrder order)
        {
            return new SalesOrder
            {
                OrderNo = order.OrderNo,
                Customer = order.Customer,
                Sku = order.Sku,
                Quantity = order.Quantity,
                Status = order.Status,
                CreatedOn = order.CreatedOn
            };
        }
    }
}
