SET XACT_ABORT ON;

CREATE TABLE dbo.[Role] (
    [RoleId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.[User] (
    [UserId] int IDENTITY NOT NULL PRIMARY KEY,
    [RoleId] int NOT NULL REFERENCES dbo.[Role]([RoleId]),
    [LastName] nvarchar(50) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [Patronymic] nvarchar(50) NULL,
    [Login] nvarchar(100) NOT NULL UNIQUE,
    [Password] nvarchar(100) NOT NULL
);

CREATE TABLE dbo.[Category] (
    [CategoryId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Manufacturer] (
    [ManufacturerId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Supplier] (
    [SupplierId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Unit] (
    [UnitId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(20) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Product] (
    [Article] nvarchar(20) NOT NULL PRIMARY KEY,
    [Name] nvarchar(255) NOT NULL,
    [UnitId] int NOT NULL REFERENCES dbo.[Unit]([UnitId]),
    [Price] decimal(10,2) NOT NULL CHECK ([Price] >= 0),
    [SupplierId] int NOT NULL REFERENCES dbo.[Supplier]([SupplierId]),
    [ManufacturerId] int NOT NULL REFERENCES dbo.[Manufacturer]([ManufacturerId]),
    [CategoryId] int NOT NULL REFERENCES dbo.[Category]([CategoryId]),
    [Discount] tinyint NOT NULL DEFAULT 0 CHECK ([Discount] BETWEEN 0 AND 100),
    [StockQuantity] int NOT NULL DEFAULT 0 CHECK ([StockQuantity] >= 0),
    [Description] nvarchar(Max) NULL,
    [Photo] nvarchar(100) NULL
);

CREATE TABLE dbo.[City] (
    [CityId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.[PickupPoint] (
    [PickupPointId] int NOT NULL PRIMARY KEY,
    [PostalCode] nvarchar(6) NOT NULL,
    [CityId] int NOT NULL REFERENCES dbo.[City]([CityId]),
    [Street] nvarchar(100) NOT NULL,
    [House] nvarchar(10) NULL
);

CREATE TABLE dbo.[OrderStatus] (
    [StatusId] int IDENTITY NOT NULL PRIMARY KEY,
    [Name] nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Order] (
    [OrderId] int NOT NULL PRIMARY KEY,
    [OrderDate] date NOT NULL,
    [DeliveryDate] date NOT NULL,
    [PickupPointId] int NOT NULL REFERENCES dbo.[PickupPoint]([PickupPointId]),
    [UserId] int NOT NULL REFERENCES dbo.[User]([UserId]),
    [PickupCode] int NOT NULL,
    [StatusId] int NOT NULL REFERENCES dbo.[OrderStatus]([StatusId])
);

CREATE TABLE dbo.[OrderItem] (
    [OrderId] int NOT NULL REFERENCES dbo.[Order]([OrderId]),
    [Article] nvarchar(20) NOT NULL REFERENCES dbo.[Product]([Article]),
    [Quantity] int NOT NULL CHECK ([Quantity] > 0),
    PRIMARY KEY (OrderId, Article)
);
