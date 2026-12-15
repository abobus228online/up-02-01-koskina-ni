using System;
using System.Collections.Generic;
using System.Linq;
namespace TradePractice
{
    internal sealed class Lookup
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Lookup(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public Lookup() : this(0, "") { }
    }

    internal sealed class Product
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public string Manufacturer { get; set; }
        public int SupplierId { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public string Unit { get; set; }
        public int Stock { get; set; }
        public decimal Discount { get; set; }
        public string? Photo { get; set; }

        public Product(string article, string name, int categoryId, string category, string description, int
            manufacturerId, string manufacturer, int supplierId, string supplier, decimal price, int unitId,
            string unit, int stock, decimal discount, string? photo)
        {
            Article = article;
            Name = name;
            CategoryId = categoryId;
            Category = category;
            Description = description;
            ManufacturerId = manufacturerId;
            Manufacturer = manufacturer;
            SupplierId = supplierId;
            Supplier = supplier;
            Price = price;
            UnitId = unitId;
            Unit = unit;
            Stock = stock;
            Discount = discount;
            Photo = photo;
        }

        public string Caption => $"{Category} | {Name}";
        public bool HasDiscount => Discount > 0;
        public decimal SalePrice => decimal.Round(Price * (100 - Discount) / 100, 2, MidpointRounding.AwayFromZero);
        public string Background => Stock == 0 ? Variant.OutOfStock :
            Discount > Variant.Threshold ? Variant.DiscountColor : "#FFFFFF";
        public System.Windows.Media.Imaging.BitmapSource Picture => Ui.Photo(Photo);
    }


    internal sealed class OrderItem
    {
        public string Article { get; set; }
        public int Quantity { get; set; }
        public string Text => $"{Article} × {Quantity}";

        public OrderItem(string article, int quantity)
        {
            Article = article;
            Quantity = quantity;
        }
    }

    internal sealed class OrderRow
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int PickupPointId { get; set; }
        public string PickupPoint { get; set; }
        public int CustomerId { get; set; }
        public int PickupCode { get; set; }
        public DateTime OrderedOn { get; set; }
        public DateTime DeliveryOn { get; set; }
        public List<OrderItem> Items { get; set; }

        public OrderRow(int id, int statusId, string status, int pickupPointId, string pickupPoint, int
            customerId, int pickupCode, DateTime orderedOn, DateTime deliveryOn, List<OrderItem> items)
        {
            Id = id;
            StatusId = statusId;
            Status = status;
            PickupPointId = pickupPointId;
            PickupPoint = pickupPoint;
            CustomerId = customerId;
            PickupCode = pickupCode;
            OrderedOn = orderedOn;
            DeliveryOn = deliveryOn;
            Items = items;
        }

        public string Caption => $"Заказ № {Id} | {string.Join(", ", Items.Select(i => $"{i.Article} × {i.Quantity}"))}";
        public string OrderDate => OrderedOn.ToString("dd.MM.yyyy");
    }


    internal sealed class ProductDraft
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public int Stock { get; set; }
        public byte Discount { get; set; }
        public string? Photo { get; set; }

        public ProductDraft(string article, string name, int categoryId, string description, int manufacturerId,
            int supplierId, decimal price, int unitId, int stock, byte discount, string? photo)
        {
            Article = article;
            Name = name;
            CategoryId = categoryId;
            Description = description;
            ManufacturerId = manufacturerId;
            SupplierId = supplierId;
            Price = price;
            UnitId = unitId;
            Stock = stock;
            Discount = discount;
            Photo = photo;
        }
    }

    internal sealed class OrderDraft
    {
        public int StatusId { get; set; }
        public int PickupPointId { get; set; }
        public int CustomerId { get; set; }
        public int PickupCode { get; set; }
        public DateTime OrderedOn { get; set; }
        public DateTime DeliveryOn { get; set; }
        public IReadOnlyList<OrderItem> Items { get; set; }

        public OrderDraft(int statusId, int pickupPointId, int customerId, int pickupCode, DateTime orderedOn,
            DateTime deliveryOn, IReadOnlyList<OrderItem> items)
        {
            StatusId = statusId;
            PickupPointId = pickupPointId;
            CustomerId = customerId;
            PickupCode = pickupCode;
            OrderedOn = orderedOn;
            DeliveryOn = deliveryOn;
            Items = items;
        }
    }
}
