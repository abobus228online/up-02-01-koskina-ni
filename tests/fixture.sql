SET NOCOUNT ON;
INSERT dbo.[Role] VALUES (N'Администратор'),(N'Менеджер'),(N'Авторизированный клиент');
INSERT dbo.[User] VALUES (1,N'Admin',N'Test',NULL,'test1','sample'),(2,N'Manager',N'Test',NULL,'test2','sample'),(3,N'Customer',N'Test',NULL,'test3','sample');
INSERT dbo.Category VALUES (N'Категория');
INSERT dbo.Manufacturer VALUES (N'Производитель');
INSERT dbo.Supplier VALUES (N'Поставщик');
INSERT dbo.Unit VALUES (N'шт.');
INSERT dbo.OrderStatus VALUES (N'Новый'),(N'Завершен');
INSERT dbo.City VALUES (N'Город');
INSERT dbo.PickupPoint VALUES (1,'123456',1,N'Улица','1');
DECLARE @i int=1;
WHILE @i <= CASE WHEN DB_NAME() LIKE 'StroyMaterialy%' THEN 30 ELSE 10 END
BEGIN
 DECLARE @article nvarchar(20)=CONCAT('ART',100+@i);
 INSERT dbo.Product VALUES (@article,N'Товар',1,@i,1,1,1,@i,10,NULL,NULL);
 IF @i <= 10
 BEGIN
  INSERT dbo.[Order] VALUES (@i,'20260101','20260102',1,3,900+@i,1);
  INSERT dbo.OrderItem VALUES (@i,@article,1);
 END
 SET @i+=1;
END
