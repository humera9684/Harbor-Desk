using System;
using System.Collections.Generic;
using System.Linq;

namespace HarborDesk.Support
{
    public class Ticket
    {
        public string TicketNo { get; set; }
        public string Subject { get; set; }
        public string Detail { get; set; }
        public string Status { get; set; }
        public DateTime OpenedOn { get; set; }
    }

    public static class TicketStore
    {
        static readonly object Gate = new object();
        static readonly List<Ticket> Tickets = Seed();
        static int NextNumber = 222;

        static List<Ticket> Seed()
        {
            return new List<Ticket>
            {
                new Ticket { TicketNo = "T-220", Subject = "Lamp oil drum seepage", Detail = "Drum on pallet B-11 left a ring on the floor.", Status = "Open", OpenedOn = new DateTime(2026, 12, 22, 16, 12, 0) },
                new Ticket { TicketNo = "T-221", Subject = "Crane window stuck", Detail = "Cab window on crane 2 will not latch.", Status = "Waiting", OpenedOn = new DateTime(2026, 12, 23, 7, 48, 0) }
            };
        }

        public static IList<Ticket> List()
        {
            lock (Gate)
            {
                return Tickets.Select(Clone).OrderByDescending(t => t.OpenedOn).ToList();
            }
        }

        public static string Open(string subject, string detail)
        {
            if (string.IsNullOrWhiteSpace(subject))
            {
                return "Subject is required.";
            }
            if (string.IsNullOrWhiteSpace(detail))
            {
                return "Describe what happened on the dock.";
            }

            lock (Gate)
            {
                Tickets.Add(new Ticket
                {
                    TicketNo = "T-" + NextNumber,
                    Subject = subject.Trim(),
                    Detail = detail.Trim(),
                    Status = "Open",
                    OpenedOn = DateTime.Now
                });
                NextNumber += 1;
                return null;
            }
        }

        static Ticket Clone(Ticket ticket)
        {
            return new Ticket
            {
                TicketNo = ticket.TicketNo,
                Subject = ticket.Subject,
                Detail = ticket.Detail,
                Status = ticket.Status,
                OpenedOn = ticket.OpenedOn
            };
        }
    }
}
