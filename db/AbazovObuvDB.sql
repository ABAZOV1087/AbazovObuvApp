USE [master];
GO

IF DB_ID(N'AbazovObuvDB') IS NULL
BEGIN
    CREATE DATABASE [AbazovObuvDB];
END
GO

USE [AbazovObuvDB];
GO

CREATE TABLE [dbo].[Roles] (
    [RoleID] INT IDENTITY(1,1) NOT NULL,
    [RoleName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleID]),
    CONSTRAINT [UQ_Roles_RoleName] UNIQUE ([RoleName])
);

CREATE TABLE [dbo].[Users] (
    [UserID] INT IDENTITY(1,1) NOT NULL,
    [RoleID] INT NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [MiddleName] NVARCHAR(100) NULL,
    [Login] NVARCHAR(150) NOT NULL,
    [Password] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserID]),
    CONSTRAINT [UQ_Users_Login] UNIQUE ([Login]),
    CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Roles]([RoleID])
);

CREATE TABLE [dbo].[Units] (
    [UnitID] INT IDENTITY(1,1) NOT NULL,
    [UnitName] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_Units] PRIMARY KEY ([UnitID]),
    CONSTRAINT [UQ_Units_UnitName] UNIQUE ([UnitName])
);

CREATE TABLE [dbo].[Suppliers] (
    [SupplierID] INT IDENTITY(1,1) NOT NULL,
    [SupplierName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierID]),
    CONSTRAINT [UQ_Suppliers_SupplierName] UNIQUE ([SupplierName])
);

CREATE TABLE [dbo].[Manufacturers] (
    [ManufacturerID] INT IDENTITY(1,1) NOT NULL,
    [ManufacturerName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Manufacturers] PRIMARY KEY ([ManufacturerID]),
    CONSTRAINT [UQ_Manufacturers_ManufacturerName] UNIQUE ([ManufacturerName])
);

CREATE TABLE [dbo].[Categories] (
    [CategoryID] INT IDENTITY(1,1) NOT NULL,
    [CategoryName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryID]),
    CONSTRAINT [UQ_Categories_CategoryName] UNIQUE ([CategoryName])
);

CREATE TABLE [dbo].[SizeRanges] (
    [SizeRangeID] INT IDENTITY(1,1) NOT NULL,
    [RangeValue] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_SizeRanges] PRIMARY KEY ([SizeRangeID]),
    CONSTRAINT [UQ_SizeRanges_RangeValue] UNIQUE ([RangeValue])
);

CREATE TABLE [dbo].[Products] (
    [ProductID] INT IDENTITY(1,1) NOT NULL,
    [Article] NVARCHAR(20) NOT NULL,
    [ProductName] NVARCHAR(150) NOT NULL,
    [UnitID] INT NOT NULL,
    [Price] DECIMAL(10, 2) NOT NULL,
    [SupplierID] INT NOT NULL,
    [ManufacturerID] INT NOT NULL,
    [CategoryID] INT NOT NULL,
    [Discount] INT NOT NULL DEFAULT 0,
    [SizeRangeID] INT NOT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [Photo] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductID]),
    CONSTRAINT [UQ_Products_Article] UNIQUE ([Article]),
    CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_Products_Discount] CHECK ([Discount] >= 0 AND [Discount] <= 100),
    CONSTRAINT [FK_Products_Units] FOREIGN KEY ([UnitID]) REFERENCES [dbo].[Units]([UnitID]),
    CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Suppliers]([SupplierID]),
    CONSTRAINT [FK_Products_Manufacturers] FOREIGN KEY ([ManufacturerID]) REFERENCES [dbo].[Manufacturers]([ManufacturerID]),
    CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[Categories]([CategoryID]),
    CONSTRAINT [FK_Products_SizeRanges] FOREIGN KEY ([SizeRangeID]) REFERENCES [dbo].[SizeRanges]([SizeRangeID])
);

CREATE TABLE [dbo].[ProductStock] (
    [StockID] INT IDENTITY(1,1) NOT NULL,
    [ProductID] INT NOT NULL,
    [SizeValue] INT NOT NULL,
    [Quantity] INT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_ProductStock] PRIMARY KEY ([StockID]),
    CONSTRAINT [UQ_ProductStock_Product_Size] UNIQUE ([ProductID], [SizeValue]),
    CONSTRAINT [CK_ProductStock_Quantity] CHECK ([Quantity] >= 0),
    CONSTRAINT [FK_ProductStock_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products]([ProductID]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[PickupPoints] (
    [PickupPointID] INT IDENTITY(1,1) NOT NULL,
    [Address] NVARCHAR(255) NOT NULL,
    CONSTRAINT [PK_PickupPoints] PRIMARY KEY ([PickupPointID]),
    CONSTRAINT [UQ_PickupPoints_Address] UNIQUE ([Address])
);

CREATE TABLE [dbo].[OrderStatuses] (
    [StatusID] INT IDENTITY(1,1) NOT NULL,
    [StatusName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_OrderStatuses] PRIMARY KEY ([StatusID]),
    CONSTRAINT [UQ_OrderStatuses_StatusName] UNIQUE ([StatusName])
);

CREATE TABLE [dbo].[Orders] (
    [OrderID] INT IDENTITY(1,1) NOT NULL,
    [OrderDate] DATE NOT NULL,
    [DeliveryDate] DATE NOT NULL,
    [PickupPointID] INT NOT NULL,
    [UserID] INT NOT NULL,
    [PickupCode] INT NOT NULL,
    [StatusID] INT NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderID]),
    CONSTRAINT [CK_Orders_DeliveryDate] CHECK ([DeliveryDate] >= [OrderDate]),
    CONSTRAINT [FK_Orders_PickupPoints] FOREIGN KEY ([PickupPointID]) REFERENCES [dbo].[PickupPoints]([PickupPointID]),
    CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users]([UserID]),
    CONSTRAINT [FK_Orders_OrderStatuses] FOREIGN KEY ([StatusID]) REFERENCES [dbo].[OrderStatuses]([StatusID])
);

CREATE TABLE [dbo].[OrderItems] (
    [OrderItemID] INT IDENTITY(1,1) NOT NULL,
    [OrderID] INT NOT NULL,
    [ProductID] INT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([OrderItemID]),
    CONSTRAINT [UQ_OrderItems_Order_Product] UNIQUE ([OrderID], [ProductID]),
    CONSTRAINT [CK_OrderItems_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderID]) REFERENCES [dbo].[Orders]([OrderID]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products]([ProductID])
);
GO

SET IDENTITY_INSERT [dbo].[Roles] ON;
INSERT INTO [dbo].[Roles] ([RoleID], [RoleName]) VALUES (1, N'Авторизированный клиент');
INSERT INTO [dbo].[Roles] ([RoleID], [RoleName]) VALUES (2, N'Администратор');
INSERT INTO [dbo].[Roles] ([RoleID], [RoleName]) VALUES (3, N'Менеджер');
SET IDENTITY_INSERT [dbo].[Roles] OFF;
DBCC CHECKIDENT (N'dbo.Roles', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (1, 2, N'Никифорова', N'Весения', N'Николаевна', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (2, 2, N'Сазонов', N'Руслан', N'Германович', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (3, 2, N'Одинцов', N'Серафим', N'Артёмович', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (4, 3, N'Степанов', N'Михаил', N'Артёмович', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (5, 3, N'Ворсин', N'Петр', N'Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (6, 3, N'Старикова', N'Елена', N'Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (7, 1, N'Михайлюк', N'Анна', N'Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (8, 1, N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (9, 1, N'Ворсин', N'Петр', N'Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO [dbo].[Users] ([UserID], [RoleID], [LastName], [FirstName], [MiddleName], [Login], [Password]) VALUES (10, 1, N'Старикова', N'Елена', N'Павловна', N'4np6se@mail.com', N'AtnDjr');
SET IDENTITY_INSERT [dbo].[Users] OFF;
DBCC CHECKIDENT (N'dbo.Users', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Units] ON;
INSERT INTO [dbo].[Units] ([UnitID], [UnitName]) VALUES (1, N'шт.');
SET IDENTITY_INSERT [dbo].[Units] OFF;
DBCC CHECKIDENT (N'dbo.Units', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Suppliers] ON;
INSERT INTO [dbo].[Suppliers] ([SupplierID], [SupplierName]) VALUES (1, N'Kari');
INSERT INTO [dbo].[Suppliers] ([SupplierID], [SupplierName]) VALUES (2, N'Обувь для вас');
SET IDENTITY_INSERT [dbo].[Suppliers] OFF;
DBCC CHECKIDENT (N'dbo.Suppliers', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Manufacturers] ON;
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (1, N'Alessio Nesca');
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (2, N'CROSBY');
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (3, N'Kari');
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (4, N'Marco Tozzi');
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (5, N'Rieker');
INSERT INTO [dbo].[Manufacturers] ([ManufacturerID], [ManufacturerName]) VALUES (6, N'Рос');
SET IDENTITY_INSERT [dbo].[Manufacturers] OFF;
DBCC CHECKIDENT (N'dbo.Manufacturers', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Categories] ON;
INSERT INTO [dbo].[Categories] ([CategoryID], [CategoryName]) VALUES (1, N'Женская обувь');
INSERT INTO [dbo].[Categories] ([CategoryID], [CategoryName]) VALUES (2, N'Мужская обувь');
SET IDENTITY_INSERT [dbo].[Categories] OFF;
DBCC CHECKIDENT (N'dbo.Categories', RESEED);
GO

SET IDENTITY_INSERT [dbo].[SizeRanges] ON;
INSERT INTO [dbo].[SizeRanges] ([SizeRangeID], [RangeValue]) VALUES (1, N'36-41');
INSERT INTO [dbo].[SizeRanges] ([SizeRangeID], [RangeValue]) VALUES (2, N'40-45');
SET IDENTITY_INSERT [dbo].[SizeRanges] OFF;
DBCC CHECKIDENT (N'dbo.SizeRanges', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Products] ON;
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (1, N'A112T4', N'Ботинки', 1, 4990.00, 1, 3, 1, 3, 1, N'Женские Ботинки демисезонные kari', N'1.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (2, N'F635R4', N'Ботинки', 1, 3244.00, 2, 4, 1, 2, 1, N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'2.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (3, N'H782T5', N'Туфли', 1, 4499.00, 1, 3, 2, 4, 2, N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'3.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (4, N'G783F5', N'Ботинки', 1, 5900.00, 1, 6, 2, 2, 2, N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'4.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (5, N'J384T6', N'Ботинки', 1, 3800.00, 2, 5, 2, 2, 2, N'B3430/14 Полуботинки мужские Rieker', N'5.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (6, N'D572U8', N'Кроссовки', 1, 4100.00, 2, 6, 2, 3, 2, N'129615-4 Кроссовки мужские', N'6.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (7, N'F572H7', N'Туфли', 1, 2700.00, 1, 4, 1, 2, 1, N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'7.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (8, N'D329H3', N'Полуботинки', 1, 1890.00, 2, 1, 1, 4, 1, N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'8.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (9, N'B320R5', N'Туфли', 1, 4300.00, 1, 5, 1, 2, 1, N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'9.jpg');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (10, N'G432E4', N'Туфли', 1, 2800.00, 1, 3, 1, 3, 1, N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'10.jpg');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (11, N'S213E3', N'Полуботинки', 1, 2156.00, 2, 2, 2, 3, 2, N'407700/01-01 Полуботинки мужские CROSBY', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (12, N'E482R4', N'Полуботинки', 1, 1800.00, 1, 3, 1, 2, 1, N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (13, N'S634B5', N'Кеды', 1, 5500.00, 2, 2, 2, 3, 2, N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (14, N'K345R4', N'Полуботинки', 1, 2100.00, 2, 2, 2, 2, 2, N'407700/01-02 Полуботинки мужские CROSBY', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (15, N'O754F4', N'Туфли', 1, 5400.00, 2, 5, 1, 4, 1, N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (16, N'G531F4', N'Ботинки', 1, 6600.00, 1, 3, 1, 12, 1, N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (17, N'J542F5', N'Тапочки', 1, 500.00, 1, 3, 2, 13, 2, N'Тапочки мужские Арт.70701-55-67син р.41', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (18, N'B431R5', N'Ботинки', 1, 2700.00, 2, 5, 2, 2, 2, N'Мужские кожаные ботинки/мужские ботинки', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (19, N'P764G4', N'Туфли', 1, 6800.00, 1, 2, 1, 15, 1, N'Туфли женские, ARGO, размер 38', N'11.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (20, N'C436G5', N'Ботинки', 1, 10200.00, 1, 1, 1, 15, 1, N'Ботинки женские, ARGO, размер 40', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (21, N'F427R5', N'Ботинки', 1, 11800.00, 2, 5, 1, 15, 1, N'Ботинки на молнии с декоративной пряжкой FRAU', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (22, N'N457T5', N'Полуботинки', 1, 4600.00, 1, 2, 1, 3, 1, N'Полуботинки Ботинки черные зимние, мех', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (23, N'D364R4', N'Туфли', 1, 12400.00, 1, 3, 1, 16, 1, N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (24, N'S326R5', N'Тапочки', 1, 9900.00, 2, 2, 2, 17, 2, N'Мужские кожаные тапочки "Профиль С.Дали"', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (25, N'L754R4', N'Полуботинки', 1, 1700.00, 1, 3, 1, 2, 1, N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (26, N'M542T5', N'Кроссовки', 1, 2800.00, 2, 5, 2, 18, 2, N'Кроссовки мужские TOFA', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (27, N'D268G5', N'Туфли', 1, 4399.00, 2, 5, 1, 3, 1, N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (28, N'T324F5', N'Сапоги', 1, 4699.00, 1, 2, 1, 2, 1, N'Сапоги замша Цвет: синий', N'12.png');
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (29, N'K358H6', N'Тапочки', 1, 599.00, 1, 5, 2, 20, 2, N'Тапочки мужские син р.41', NULL);
INSERT INTO [dbo].[Products] ([ProductID], [Article], [ProductName], [UnitID], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRangeID], [Description], [Photo]) VALUES (30, N'H535R5', N'Ботинки', 1, 2300.00, 2, 5, 1, 2, 1, N'Женские Ботинки демисезонные', NULL);
SET IDENTITY_INSERT [dbo].[Products] OFF;
DBCC CHECKIDENT (N'dbo.Products', RESEED);
GO

SET IDENTITY_INSERT [dbo].[ProductStock] ON;
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (1, 1, 37, 2);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (2, 1, 38, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (3, 2, 38, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (4, 2, 39, 8);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (5, 3, 42, 2);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (6, 3, 43, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (7, 4, 41, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (8, 4, 42, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (9, 5, 42, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (10, 5, 43, 10);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (11, 6, 41, 2);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (12, 6, 44, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (13, 7, 38, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (14, 7, 39, 8);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (15, 8, 37, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (16, 9, 40, 2);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (17, 9, 41, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (18, 10, 37, 10);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (19, 10, 38, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (20, 11, 41, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (21, 11, 42, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (22, 12, 40, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (23, 12, 41, 8);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (24, 13, 42, 0);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (25, 14, 43, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (26, 15, 37, 9);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (27, 15, 38, 9);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (28, 16, 38, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (29, 16, 39, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (30, 17, 41, 0);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (31, 18, 42, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (32, 19, 38, 10);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (33, 19, 39, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (34, 20, 39, 4);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (35, 20, 40, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (36, 21, 37, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (37, 21, 38, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (38, 22, 38, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (39, 22, 39, 7);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (40, 23, 37, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (41, 24, 42, 7);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (42, 24, 43, 8);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (43, 25, 38, 7);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (44, 26, 42, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (45, 27, 36, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (46, 27, 37, 6);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (47, 28, 38, 5);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (48, 29, 41, 2);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (49, 30, 37, 3);
INSERT INTO [dbo].[ProductStock] ([StockID], [ProductID], [SizeValue], [Quantity]) VALUES (50, 30, 38, 4);
SET IDENTITY_INSERT [dbo].[ProductStock] OFF;
DBCC CHECKIDENT (N'dbo.ProductStock', RESEED);
GO

SET IDENTITY_INSERT [dbo].[PickupPoints] ON;
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (1, N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (2, N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (3, N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (4, N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (5, N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (6, N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (7, N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (8, N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (9, N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (10, N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (11, N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (12, N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (13, N'454311, г. Лесной, ул. Новая, 19');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (14, N'660007, г. Лесной, ул. Октябрьская, 19');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (15, N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (16, N'394060, г. Лесной, ул. Фрунзе, 43');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (17, N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (18, N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (19, N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (20, N'450983, г. Лесной, ул. Комсомольская, 26');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (21, N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (22, N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (23, N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (24, N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (25, N'614164, г. Лесной, ул. Степная, 30');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (26, N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (27, N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (28, N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (29, N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (30, N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (31, N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (32, N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (33, N'450375, г. Лесной, ул. Клубная, 44');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (34, N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (35, N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO [dbo].[PickupPoints] ([PickupPointID], [Address]) VALUES (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT [dbo].[PickupPoints] OFF;
DBCC CHECKIDENT (N'dbo.PickupPoints', RESEED);
GO

SET IDENTITY_INSERT [dbo].[OrderStatuses] ON;
INSERT INTO [dbo].[OrderStatuses] ([StatusID], [StatusName]) VALUES (1, N'Новый');
INSERT INTO [dbo].[OrderStatuses] ([StatusID], [StatusName]) VALUES (2, N'Завершен');
SET IDENTITY_INSERT [dbo].[OrderStatuses] OFF;
DBCC CHECKIDENT (N'dbo.OrderStatuses', RESEED);
GO

SET IDENTITY_INSERT [dbo].[Orders] ON;
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (1, N'2025-02-27', N'2025-04-20', 1, 4, 901, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (2, N'2022-09-28', N'2025-04-21', 11, 1, 902, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (3, N'2025-03-21', N'2025-04-22', 2, 2, 903, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (4, N'2025-02-20', N'2025-04-23', 11, 3, 904, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (5, N'2025-03-17', N'2025-04-24', 2, 4, 905, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (6, N'2025-03-01', N'2025-04-25', 15, 1, 906, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (7, N'2025-02-28', N'2025-04-26', 3, 2, 907, 2);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (8, N'2025-03-31', N'2025-04-27', 19, 3, 908, 1);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (9, N'2025-04-02', N'2025-04-28', 5, 4, 909, 1);
INSERT INTO [dbo].[Orders] ([OrderID], [OrderDate], [DeliveryDate], [PickupPointID], [UserID], [PickupCode], [StatusID]) VALUES (10, N'2025-04-03', N'2025-04-29', 19, 4, 910, 1);
SET IDENTITY_INSERT [dbo].[Orders] OFF;
DBCC CHECKIDENT (N'dbo.Orders', RESEED);
GO

SET IDENTITY_INSERT [dbo].[OrderItems] ON;
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (1, 1, 1, 2);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (2, 1, 2, 2);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (3, 2, 3, 1);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (4, 2, 4, 1);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (5, 3, 5, 10);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (6, 3, 6, 10);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (7, 4, 7, 5);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (8, 4, 8, 4);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (9, 5, 1, 2);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (10, 5, 2, 2);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (11, 6, 3, 1);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (12, 6, 4, 1);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (13, 7, 5, 10);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (14, 7, 6, 10);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (15, 8, 7, 5);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (16, 8, 8, 4);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (17, 9, 9, 5);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (18, 9, 10, 1);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (19, 10, 11, 5);
INSERT INTO [dbo].[OrderItems] ([OrderItemID], [OrderID], [ProductID], [Quantity]) VALUES (20, 10, 12, 5);
SET IDENTITY_INSERT [dbo].[OrderItems] OFF;
DBCC CHECKIDENT (N'dbo.OrderItems', RESEED);
GO
