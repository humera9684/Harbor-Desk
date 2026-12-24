using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Crew
{
    public class CrewMember
    {
        public string Badge { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Shift { get; set; }
        public string Station { get; set; }
    }

    public static class CrewStore
    {
        static readonly object Gate = new object();
        static readonly List<CrewMember> Rows = Seed();
        static int NextBadge = 118;

        static List<CrewMember> Seed()
        {
            return new List<CrewMember>
            {
                new CrewMember { Badge = "C-114", Name = "Rhea Calder", Role = "Warehouse lead", Shift = "Day", Station = "Stock card" },
                new CrewMember { Badge = "C-115", Name = "Owen Pike", Role = "Crane operator", Shift = "Day", Station = "North 2" },
                new CrewMember { Badge = "C-116", Name = "Mina Shore", Role = "Picker", Shift = "Day", Station = "Aisle C" },
                new CrewMember { Badge = "C-117", Name = "Jules Hart", Role = "Night watch", Shift = "Night", Station = "Gate" }
            };
        }

        public static IList<CrewMember> List(string shift)
        {
            lock (Gate)
            {
                IEnumerable<CrewMember> rows = Rows;
                if (!string.IsNullOrWhiteSpace(shift) && shift != "All")
                {
                    rows = rows.Where(r => string.Equals(r.Shift, shift, StringComparison.OrdinalIgnoreCase));
                }
                return rows.Select(Clone).OrderBy(r => r.Badge).ToList();
            }
        }

        public static string Add(string name, string role, string shift, string station)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Name is required.";
            }
            if (string.IsNullOrWhiteSpace(role))
            {
                return "Role is required.";
            }
            if (string.IsNullOrWhiteSpace(station))
            {
                return "Station is required.";
            }

            lock (Gate)
            {
                Rows.Add(new CrewMember
                {
                    Badge = "C-" + NextBadge,
                    Name = name.Trim(),
                    Role = role.Trim(),
                    Shift = string.IsNullOrWhiteSpace(shift) ? "Day" : shift.Trim(),
                    Station = station.Trim()
                });
                NextBadge += 1;
                return null;
            }
        }

        static CrewMember Clone(CrewMember row)
        {
            return new CrewMember
            {
                Badge = row.Badge,
                Name = row.Name,
                Role = row.Role,
                Shift = row.Shift,
                Station = row.Station
            };
        }
    }
}
