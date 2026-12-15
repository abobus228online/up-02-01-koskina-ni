using System;

namespace TradePractice
{
    public partial class PurchaseLine
    {
        public int OrderId { get; set; }
        public string Article { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
