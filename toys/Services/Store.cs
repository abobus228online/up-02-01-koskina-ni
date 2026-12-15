using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using EntityProduct = TradePractice.CatalogProduct;
using EntityOrder = TradePractice.Order;
using EntityItem = TradePractice.PurchaseLine;

namespace TradePractice
{
    internal sealed class Store
    {
        public Session? Authenticate(string login, string password)
        {
            using var db = new TradeEntities();
            var account = db.Users.AsNoTracking()
                .Where(user => user.Login == login)
                .Select(user => new { user.RoleId, user.LastName, user.FirstName, user.Patronymic, user.Password })
                .SingleOrDefault();
            if (account is null || account.Password != password) return null;
            Role role = account.RoleId switch
            {
                1 => Role.Administrator,
                2 => Role.Manager,
                3 => Role.Customer,
                _ => throw new InvalidOperationException("Неизвестная роль пользователя.")
            };
            return new Session(role, $"{account.LastName} {account.FirstName} {account.Patronymic}".Trim());
        }

        public List<Product> Products()
        {
            using var db = new TradeEntities();
            var query =
                from product in db.Products.AsNoTracking()
                join category in db.Categories on product.CategoryId equals category.Id
                join maker in db.Manufacturers on product.ManufacturerId equals maker.Id
                join supplier in db.Suppliers on product.SupplierId equals supplier.Id
                join unit in db.Units on product.UnitId equals unit.Id
                orderby product.Article
                select new { Product = product, Category = category.Name, Maker = maker.Name, Supplier = supplier.Name, Unit = unit.Name };
            return query.AsEnumerable().Select(r => new Product(r.Product.Article, r.Product.Name,
                r.Product.CategoryId, r.Category, r.Product.Description ?? "", r.Product.ManufacturerId, r.Maker,
                r.Product.SupplierId, r.Supplier, r.Product.Price, r.Product.UnitId, r.Unit,
                r.Product.Stock, r.Product.Discount, r.Product.Photo)).ToList();
        }

        public List<Lookup> Categories() => LookupRows(db => db.Categories.Select(x => new { x.Id, x.Name })
            .AsEnumerable().Select(x => new Lookup(x.Id, x.Name)));
        public List<Lookup> Manufacturers() => LookupRows(db => db.Manufacturers.Select(x => new { x.Id, x.Name })
            .AsEnumerable().Select(x => new Lookup(x.Id, x.Name)));
        public List<Lookup> Suppliers() => LookupRows(db => db.Suppliers.Select(x => new { x.Id, x.Name })
            .AsEnumerable().Select(x => new Lookup(x.Id, x.Name)));
        public List<Lookup> Units() => LookupRows(db => db.Units.Select(x => new { x.Id, x.Name })
            .AsEnumerable().Select(x => new Lookup(x.Id, x.Name)));
        public List<Lookup> Statuses() => LookupRows(db => db.OrderStatuses.Select(x => new { x.Id, x.Name })
            .AsEnumerable().Select(x => new Lookup(x.Id, x.Name)));
        public List<Lookup> Customers(int? currentId = null) => LookupRows(db => db.Users.AsNoTracking()
            .Where(user => user.RoleId == 3 || user.Id == currentId)
            .Select(user => new { user.Id, user.LastName, user.FirstName, user.Patronymic })
            .AsEnumerable().Select(user => new Lookup(user.Id,
                $"{user.LastName} {user.FirstName} {user.Patronymic}".Trim())));

        private static IQueryable<Lookup> Addresses(TradeEntities db) =>
            from point in db.PickupPoints
            join city in db.Cities on point.CityId equals city.Id
            select new Lookup
            {
                Id = point.Id,
                Name = point.PostalCode + ", " + city.Name + ", " + point.Street +
                    (point.House == null ? "" : ", " + point.House)
            };

        public List<Lookup> PickupPoints() => LookupRows(Addresses);

        private static List<Lookup> LookupRows(Func<TradeEntities, IEnumerable<Lookup>> query)
        {
            using var db = new TradeEntities();
            return query(db).OrderBy(x => x.Name).ToList();
        }

        public List<OrderRow> Orders(Session session)
        {
            if (!session.CanBrowseOrders) throw new InvalidOperationException("Просмотр заказов недоступен для этой роли.");
            using var db = new TradeEntities();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.RepeatableRead);
            var orders =
                from order in db.Orders.AsNoTracking()
                join status in db.OrderStatuses on order.StatusId equals status.Id
                join point in Addresses(db) on order.PickupPointId equals point.Id
                orderby order.Id
                select new { Order = order, Status = status.Name, Point = point.Name };
            var byOrder = db.OrderItems.AsNoTracking().OrderBy(item => item.Article)
                .ToLookup(item => item.OrderId, item => new OrderItem(item.Article, item.Quantity));
            var result = orders.AsEnumerable().Select(r => new OrderRow(r.Order.Id, r.Order.StatusId, r.Status,
                r.Order.PickupPointId, r.Point, r.Order.CustomerId, r.Order.PickupCode,
                r.Order.OrderedOn, r.Order.DeliveryOn, byOrder[r.Order.Id].ToList())).ToList();
            transaction.Commit();
            return result;
        }

        public void SaveProduct(Session session, string? article, ProductDraft draft)
        {
            RequireAdmin(session);
            using var db = new TradeEntities();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            EntityProduct product;
            if (article is not null)
                product = db.Products.Find(article) ?? throw new InvalidOperationException("Товар уже удалён.");
            else
            {
                product = new EntityProduct { Article = draft.Article };
                db.Products.Add(product);
            }
            product.Name = draft.Name;
            product.CategoryId = draft.CategoryId;
            product.Description = draft.Description;
            product.ManufacturerId = draft.ManufacturerId;
            product.SupplierId = draft.SupplierId;
            product.Price = draft.Price;
            product.UnitId = draft.UnitId;
            product.Stock = draft.Stock;
            product.Discount = draft.Discount;
            product.Photo = draft.Photo;
            try
            {
                db.SaveChanges();
                transaction.Commit();
            }
            catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException { Number: 2601 or 2627 })
            {
                throw new InvalidOperationException("Товар с таким артикулом уже существует. Проверьте артикул.", ex);
            }
        }

        public void DeleteProduct(Session session, string article)
        {
            RequireAdmin(session);
            using var db = new TradeEntities();
            if (db.OrderItems.Any(item => item.Article == article))
                throw new InvalidOperationException("Товар входит в заказ. Удаление запрещено.");
            var product = db.Products.Find(article) ?? throw new InvalidOperationException("Товар уже удалён.");
            db.Products.Remove(product);
            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException { Number: 547 })
            {
                throw new InvalidOperationException("Товар входит в заказ. Удаление запрещено.", ex);
            }
        }

        public void SaveOrder(Session session, int? id, OrderDraft draft)
        {
            RequireAdmin(session);
            if (draft.Items.Count == 0) throw new InvalidOperationException("Добавьте хотя бы одну позицию.");
            using var db = new TradeEntities();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            EntityOrder order;
            if (id is int existing)
                order = db.Orders.Find(existing) ?? throw new InvalidOperationException("Заказ уже удалён.");
            else
            {
                order = new EntityOrder { Id = (db.Orders.Max(o => (int?)o.Id) ?? 0) + 1 };
                db.Orders.Add(order);
            }
            order.CustomerId = draft.CustomerId;
            order.PickupCode = draft.PickupCode;
            order.StatusId = draft.StatusId;
            order.PickupPointId = draft.PickupPointId;
            order.OrderedOn = draft.OrderedOn;
            order.DeliveryOn = draft.DeliveryOn;
            db.SaveChanges();
            var wanted = draft.Items.ToDictionary(item => item.Article);
            var oldItems = db.OrderItems.Where(item => item.OrderId == order.Id).ToList();
            foreach (var old in oldItems)
            {
                if (wanted.TryGetValue(old.Article, out var update))
                {
                    old.Quantity = update.Quantity;
                    wanted.Remove(old.Article);
                }
                else db.OrderItems.Remove(old);
            }
            foreach (var item in wanted.Values)
                db.OrderItems.Add(new EntityItem { OrderId = order.Id, Article = item.Article, Quantity = item.Quantity });
            db.SaveChanges();
            transaction.Commit();
        }

        public void DeleteOrder(Session session, int id)
        {
            RequireAdmin(session);
            using var db = new TradeEntities();
            var order = db.Orders.Find(id) ?? throw new InvalidOperationException("Заказ уже удалён.");
            db.OrderItems.RemoveRange(db.OrderItems.Where(item => item.OrderId == id));
            db.Orders.Remove(order);
            db.SaveChanges();
        }

        public bool IsPhotoUsed(string photo)
        {
            using var db = new TradeEntities();
            return db.Products.Any(p => p.Photo == photo);
        }

        private static void RequireAdmin(Session session)
        {
            if (!session.CanManage) throw new InvalidOperationException("Действие доступно только администратору.");
        }
    }
}
