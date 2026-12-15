using System;

namespace TradePractice
{
    public partial class Order
    {
        public int Id { get; set; }
        public DateTime OrderedOn { get; set; }
        public DateTime DeliveryOn { get; set; }
        public int PickupPointId { get; set; }
        public int CustomerId { get; set; }
        public int PickupCode { get; set; }
        public int StatusId { get; set; }
    }
}
