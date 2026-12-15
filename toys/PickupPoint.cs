using System;

namespace TradePractice
{
    public partial class PickupPoint
    {
        public int Id { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string Street { get; set; } = string.Empty;
        public string? House { get; set; }
    }
}
