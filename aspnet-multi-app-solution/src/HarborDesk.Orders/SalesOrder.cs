using System;

namespace HarborDesk.Orders
{
    public class SalesOrder
    {
        public string OrderNo { get; set; }
        public string Customer { get; set; }
        public string Sku { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
