using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Vendors
{
    public class Vendor
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Supplies { get; set; }
        public string Phone { get; set; }
    }

    public class PurchaseRequest
    {
        public string RequestNo { get; set; }
        public string VendorCode { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
    }

    public static class VendorStore
    {
        static readonly object Gate = new object();
        static readonly List<Vendor> Vendors = SeedVendors();
        static readonly List<PurchaseRequest> Requests = SeedRequests();
        static int NextNumber = 88;

        static List<Vendor> SeedVendors()
        {
            return new List<Vendor>
            {
                new Vendor { Code = "ROPECO", Name = "North Quay Rope Co.", Supplies = "Dock line and fenders", Phone = "555-0142" },
                new Vendor { Code = "LAMP", Name = "Lantern House Supply", Supplies = "Lamp oil and wicks", Phone = "555-0190" },
                new Vendor { Code = "OAK", Name = "East Slip Mill", Supplies = "Crates and dunnage", Phone = "555-0118" }
            };
        }

        static List<PurchaseRequest> SeedRequests()
        {
            return new List<PurchaseRequest>
            {
                new PurchaseRequest { RequestNo = "PR-87", VendorCode = "LAMP", Item = "Pier lamp oil, 8 L", Quantity = 12, Status = "Open" }
            };
        }

        public static IList<Vendor> ListVendors()
        {
            lock (Gate)
            {
                return Vendors.Select(v => new Vendor { Code = v.Code, Name = v.Name, Supplies = v.Supplies, Phone = v.Phone }).ToList();
            }
        }

        public static IList<PurchaseRequest> ListRequests()
        {
            lock (Gate)
            {
                return Requests.Select(r => new PurchaseRequest
                {
                    RequestNo = r.RequestNo,
                    VendorCode = r.VendorCode,
                    Item = r.Item,
                    Quantity = r.Quantity,
                    Status = r.Status
                }).OrderByDescending(r => r.RequestNo).ToList();
            }
        }

        public static string AddRequest(string vendorCode, string item, int quantity)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                return "Item name is required.";
            }
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }

            lock (Gate)
            {
                if (!Vendors.Any(v => string.Equals(v.Code, vendorCode, StringComparison.OrdinalIgnoreCase)))
                {
                    return "Choose a vendor from the list.";
                }
                Requests.Add(new PurchaseRequest
                {
                    RequestNo = "PR-" + NextNumber,
                    VendorCode = vendorCode,
                    Item = item.Trim(),
                    Quantity = quantity,
                    Status = "Open"
                });
                NextNumber += 1;
                return null;
            }
        }
    }
}
