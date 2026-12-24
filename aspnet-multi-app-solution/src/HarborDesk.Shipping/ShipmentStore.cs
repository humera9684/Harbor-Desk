using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Shipping
{
    public class Shipment
    {
        public string ShipmentNo { get; set; }
        public string Vessel { get; set; }
        public string Berth { get; set; }
        public string Cargo { get; set; }
        public string Status { get; set; }
        public DateTime DepartsOn { get; set; }
    }

    public static class ShipmentStore
    {
        static readonly object Gate = new object();
        static readonly List<Shipment> Rows = Seed();

        static List<Shipment> Seed()
        {
            return new List<Shipment>
            {
                new Shipment { ShipmentNo = "SH-310", Vessel = "Mara Tide", Berth = "North 2", Cargo = "Dock line and crates", Status = "Loading", DepartsOn = new DateTime(2026, 12, 24, 16, 0, 0) },
                new Shipment { ShipmentNo = "SH-311", Vessel = "East Slip", Berth = "South 1", Cargo = "Lamp oil drums", Status = "Waiting", DepartsOn = new DateTime(2026, 12, 24, 18, 30, 0) },
                new Shipment { ShipmentNo = "SH-312", Vessel = "Quay Runner", Berth = "North 4", Cargo = "Deck gloves", Status = "Sailed", DepartsOn = new DateTime(2026, 12, 23, 21, 10, 0) }
            };
        }

        public static IList<Shipment> List()
        {
            lock (Gate)
            {
                return Rows.Select(Clone).OrderBy(s => s.DepartsOn).ToList();
            }
        }

        public static string MarkSailed(string shipmentNo)
        {
            lock (Gate)
            {
                var row = Rows.FirstOrDefault(s => string.Equals(s.ShipmentNo, shipmentNo, StringComparison.OrdinalIgnoreCase));
                if (row == null)
                {
                    return "That shipment is not on the board.";
                }
                if (row.Status == "Sailed")
                {
                    return "That shipment has already sailed.";
                }
                row.Status = "Sailed";
                return null;
            }
        }

        static Shipment Clone(Shipment row)
        {
            return new Shipment
            {
                ShipmentNo = row.ShipmentNo,
                Vessel = row.Vessel,
                Berth = row.Berth,
                Cargo = row.Cargo,
                Status = row.Status,
                DepartsOn = row.DepartsOn
            };
        }
    }
}
