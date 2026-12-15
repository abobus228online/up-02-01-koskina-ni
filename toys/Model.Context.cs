using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace TradePractice
{
    public partial class TradeEntities : DbContext
    {
        public TradeEntities() : base("name=TradeEntities")
        {
            ConfigureConnection();
        }

        partial void ConfigureConnection();

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<UserRole> Roles { get; set; } = null!;
        public virtual DbSet<Account> Users { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<Manufacturer> Manufacturers { get; set; } = null!;
        public virtual DbSet<Supplier> Suppliers { get; set; } = null!;
        public virtual DbSet<Unit> Units { get; set; } = null!;
        public virtual DbSet<CatalogProduct> Products { get; set; } = null!;
        public virtual DbSet<City> Cities { get; set; } = null!;
        public virtual DbSet<PickupPoint> PickupPoints { get; set; } = null!;
        public virtual DbSet<OrderStatus> OrderStatuses { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<PurchaseLine> OrderItems { get; set; } = null!;
    }
}
