/*
  База данных: StroyMaterialyDB
  Источник данных: Tovar(3).xlsx, user_import(3).xlsx,
  Заказ_import(3).xlsx, Пункты выдачи_import(3).xlsx.
  В Products включены только 10 товаров с совпадающими артикулами фотографий.
  Для каждого PhotoPath стоит заглушка N'путь к фото' — замените её на путь к файлу.
  В заказах оставлены записи 1–5: они содержат только товары из выбранных 10.
  Скрипт пересоздаёт таблицы в StroyMaterialyDB и очищает их прежние данные.
*/
IF DB_ID(N'StroyMaterialyDB') IS NULL
BEGIN
    CREATE DATABASE StroyMaterialyDB;
END
GO
USE StroyMaterialyDB;
GO
SET NOCOUNT ON;
GO
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL DROP TABLE dbo.OrderItems;
GO
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
GO
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO
IF OBJECT_ID(N'dbo.PickupPoints', N'U') IS NOT NULL DROP TABLE dbo.PickupPoints;
GO
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL DROP TABLE dbo.Units;
GO
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NOT NULL DROP TABLE dbo.Suppliers;
GO
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL DROP TABLE dbo.Manufacturers;
GO
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE dbo.Categories;
GO
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
GO
CREATE TABLE dbo.Roles (
    RoleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);
GO
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(120) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);
GO
CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
GO
CREATE TABLE dbo.Manufacturers (
    ManufacturerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE
);
GO
CREATE TABLE dbo.Suppliers (
    SupplierId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE
);
GO
CREATE TABLE dbo.Units (
    UnitId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    Name NVARCHAR(30) NOT NULL CONSTRAINT UQ_Units_Name UNIQUE
);
GO
CREATE TABLE dbo.PickupPoints (
    PickupPointId INT NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY,
    Address NVARCHAR(250) NOT NULL
);
GO
CREATE TABLE dbo.Products (
    Article NVARCHAR(20) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    ManufacturerId INT NOT NULL,
    SupplierId INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    UnitId INT NOT NULL,
    StockQuantity INT NOT NULL,
    DiscountPercent INT NOT NULL CONSTRAINT DF_Products_Discount DEFAULT(0),
    PhotoPath NVARCHAR(500) NOT NULL,
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    CONSTRAINT CK_Products_Discount CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES dbo.Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
    CONSTRAINT FK_Products_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId)
);
GO
CREATE TABLE dbo.Orders (
    OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    ClientId INT NOT NULL,
    PickupPointId INT NOT NULL,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NULL,
    ReceiveCode INT NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (ClientId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoints(PickupPointId)
);
GO
CREATE TABLE dbo.OrderItems (
    OrderId INT NOT NULL,
    Article NVARCHAR(20) NOT NULL,
    Quantity INT NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderId, Article),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (Article) REFERENCES dbo.Products(Article)
);
GO
INSERT INTO dbo.Roles (Name) VALUES (N'Администратор'), (N'Менеджер'), (N'Авторизированный клиент');
GO
INSERT INTO dbo.Categories (Name) VALUES
(N'Стеновые и фасадные материалы'),
(N'Общестроительные материалы');
GO
INSERT INTO dbo.Manufacturers (Name) VALUES
(N'Vinylon'),
(N'ЛСР'),
(N'MixMaster'),
(N'Изостронг'),
(N'Knauf'),
(N'ВОЛМА'),
(N'М500');
GO
INSERT INTO dbo.Suppliers (Name) VALUES
(N'Vinylon'),
(N'ЛСР'),
(N'MixMaster'),
(N'Изостронг'),
(N'Knauf'),
(N'ВОЛМА'),
(N'М500');
GO
INSERT INTO dbo.Units (Name) VALUES
(N'шт.');
GO
INSERT INTO dbo.Users (FullName, Login, Password, RoleId) VALUES
(N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор')),
(N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор')),
(N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Администратор')),
(N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер')),
(N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер')),
(N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Менеджер')),
(N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент')),
(N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент')),
(N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент')),
(N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr', (SELECT RoleId FROM dbo.Roles WHERE Name=N'Авторизированный клиент'));
GO
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES
(1, N'420151, г. Лесной, ул. Вишневая, 32'),
(2, N'125061, г. Лесной, ул. Подгорная, 8'),
(3, N'630370, г. Лесной, ул. Шоссейная, 24'),
(4, N'400562, г. Лесной, ул. Зеленая, 32'),
(5, N'614510, г. Лесной, ул. Маяковского, 47'),
(6, N'410542, г. Лесной, ул. Светлая, 46'),
(7, N'620839, г. Лесной, ул. Цветочная, 8'),
(8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
(9, N'603379, г. Лесной, ул. Спортивная, 46'),
(10, N'603721, г. Лесной, ул. Гоголя, 41'),
(11, N'410172, г. Лесной, ул. Северная, 13'),
(12, N'614611, г. Лесной, ул. Молодежная, 50'),
(13, N'454311, г.Лесной, ул. Новая, 19'),
(14, N'660007, г.Лесной, ул. Октябрьская, 19'),
(15, N'603036, г. Лесной, ул. Садовая, 4'),
(16, N'394060, г.Лесной, ул. Фрунзе, 43'),
(17, N'410661, г. Лесной, ул. Школьная, 50'),
(18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
(19, N'625683, г. Лесной, ул. 8 Марта'),
(20, N'450983, г.Лесной, ул. Комсомольская, 26'),
(21, N'394782, г. Лесной, ул. Чехова, 3'),
(22, N'603002, г. Лесной, ул. Дзержинского, 28'),
(23, N'450558, г. Лесной, ул. Набережная, 30'),
(24, N'344288, г. Лесной, ул. Чехова, 1'),
(25, N'614164, г.Лесной,  ул. Степная, 30'),
(26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
(27, N'660540, г. Лесной, ул. Солнечная, 25'),
(28, N'125837, г. Лесной, ул. Шоссейная, 40'),
(29, N'125703, г. Лесной, ул. Партизанская, 49'),
(30, N'625283, г. Лесной, ул. Победы, 46'),
(31, N'614753, г. Лесной, ул. Полевая, 35'),
(32, N'426030, г. Лесной, ул. Маяковского, 44'),
(33, N'450375, г. Лесной ул. Клубная, 44'),
(34, N'625560, г. Лесной, ул. Некрасова, 12'),
(35, N'630201, г. Лесной, ул. Комсомольская, 17'),
(36, N'190949, г. Лесной, ул. Мичурина, 26');
GO
INSERT INTO dbo.Products (Article, Name, CategoryId, Description, ManufacturerId, SupplierId, Price, UnitId, StockQuantity, DiscountPercent, PhotoPath) VALUES
(N'2G3280', N'Угол наружный', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Стеновые и фасадные материалы'), N'Угол наружный Vinylon 3050 мм серо-голубой', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Vinylon'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Vinylon'), 795.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 20, 9, N'путь к фото'),
(N'3L7RCZ', N'Газобетон', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Стеновые и фасадные материалы'), N'Газобетон ЛСР 100х250х625 мм D400', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'ЛСР'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'ЛСР'), 7400.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 20, 2, N'путь к фото'),
(N'3XBOTN', N'Керамзит фракция', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Общестроительные материалы'), N'Керамзит фракция 10-20 мм 0,05 куб.м', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'MixMaster'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'MixMaster'), 110.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 21, 5, N'путь к фото'),
(N'BPV4MM', N'Пленка техническая', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Общестроительные материалы'), N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Изостронг'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Изостронг'), 8.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 2, 8, N'путь к фото'),
(N'F895RB', N'Песок строительный', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Общестроительные материалы'), N'Песок строительный 50 кг', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Knauf'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Knauf'), 102.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 7, 6, N'путь к фото'),
(N'JVL42J', N'Пленка техническая', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Общестроительные материалы'), N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Изостронг'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Изостронг'), 13.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 34, 4, N'путь к фото'),
(N'MIO8YV', N'Кирпич', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Стеновые и фасадные материалы'), N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'ВОЛМА'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'ВОЛМА'), 30.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 31, 9, N'путь к фото'),
(N'PMEZMH', N'Цемент', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Общестроительные материалы'), N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'М500'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'М500'), 440.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 34, 8, N'путь к фото'),
(N'S72AM3', N'Пазогребневая плита', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Стеновые и фасадные материалы'), N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'ВОЛМА'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'ВОЛМА'), 500.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 35, 5, N'путь к фото'),
(N'UER2QD', N'Скоба для пазогребневой плиты', (SELECT CategoryId FROM dbo.Categories WHERE Name=N'Стеновые и фасадные материалы'), N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', (SELECT ManufacturerId FROM dbo.Manufacturers WHERE Name=N'Knauf'), (SELECT SupplierId FROM dbo.Suppliers WHERE Name=N'Knauf'), 25.00, (SELECT UnitId FROM dbo.Units WHERE Name=N'шт.'), 27, 8, N'путь к фото');
GO
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, ClientId, PickupPointId, OrderDate, DeliveryDate, ReceiveCode, Status) VALUES
(1, (SELECT UserId FROM dbo.Users WHERE Login=N'5d4zbu@tutanota.com'), 1, '2025-02-27', '2025-04-20', 901, N'Завершен'),
(2, (SELECT UserId FROM dbo.Users WHERE Login=N'ptec8ym@yahoo.com'), 11, '2024-09-28', '2025-04-21', 902, N'Завершен'),
(3, (SELECT UserId FROM dbo.Users WHERE Login=N'1qz4kw@mail.com'), 2, '2025-03-21', '2025-04-22', 903, N'Завершен'),
(4, (SELECT UserId FROM dbo.Users WHERE Login=N'4np6se@mail.com'), 11, '2025-02-20', '2025-04-23', 904, N'Завершен'),
(5, (SELECT UserId FROM dbo.Users WHERE Login=N'5d4zbu@tutanota.com'), 2, '2025-03-17', '2025-04-24', 905, N'Завершен');
SET IDENTITY_INSERT dbo.Orders OFF;
GO
INSERT INTO dbo.OrderItems (OrderId, Article, Quantity) VALUES
(1, N'PMEZMH', 2),
(1, N'BPV4MM', 2),
(2, N'JVL42J', 1),
(2, N'F895RB', 1),
(3, N'3XBOTN', 10),
(3, N'3L7RCZ', 10),
(4, N'S72AM3', 5),
(4, N'2G3280', 4),
(5, N'MIO8YV', 2),
(5, N'UER2QD', 2);
GO
-- Контрольные проверки после импорта
SELECT COUNT(*) AS ProductsCount FROM dbo.Products; -- должно быть 10
SELECT COUNT(*) AS UsersCount FROM dbo.Users; -- должно быть 10
SELECT COUNT(*) AS OrdersCount FROM dbo.Orders; -- должно быть 5
SELECT COUNT(*) AS PickupPointsCount FROM dbo.PickupPoints; -- должно быть 36
SELECT Article, Name, PhotoPath FROM dbo.Products ORDER BY Article;
GO
