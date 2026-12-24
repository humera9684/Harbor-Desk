namespace HarborDesk.Inventory
{
    public class StockItem
    {
        public string Sku { get; set; }
        public string Name { get; set; }
        public string Bin { get; set; }
        public int OnHand { get; set; }
        public int ReorderAt { get; set; }

        public bool IsLow
        {
            get { return OnHand <= ReorderAt; }
        }
    }
}
