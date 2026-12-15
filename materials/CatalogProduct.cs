using System;

namespace TradePractice
{
    public partial class CatalogProduct
    {
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public decimal Price { get; set; }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }
        public byte Discount { get; set; }
        public int Stock { get; set; }
        public string? Description { get; set; }
        public string? Photo { get; set; }
    }
}
