CREATE DATABASE OnlineShopDB_LR6;
GO

USE OnlineShopDB_LR6;
GO

CREATE TABLE Customers
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20),
    City NVARCHAR(50)
);
GO

CREATE TABLE Orders
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    ProductName NVARCHAR(100) NOT NULL,
    OrderDate DATE NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    CustomerId INT,

    CONSTRAINT FK_Orders_Customers
    FOREIGN KEY (CustomerId)
    REFERENCES Customers(CustomerId)
);
GO

INSERT INTO Customers (FullName, City)
VALUES
(N'Іван Петренко', N'Київ'),
(N'Марія Коваль', N'Львів'),
(N'Олексій Шевченко', N'Одеса'),
(N'Анна Кравченко', N'Харків'),
(N'Дмитро Бондар', N'Дніпро'),
(N'Ірина Мельник', N'Київ');
GO

INSERT INTO Orders
(CustomerName, ProductName, OrderDate,
 TotalPrice, Status, CustomerId)
VALUES
(N'Іван Петренко', N'Бездротові навушники',
 '20261201', 2999.00, N'Доставлено', 1),

(N'Марія Коваль', N'Смартфон Samsung',
 '20261202', 19999.00, N'Відправлено', 2),

(N'Олексій Шевченко', N'Фітнес-браслет',
 '20261203', 2499.00, N'Відправлено', 3),

(N'Анна Кравченко', N'Ноутбук Acer',
 '20261204', 24999.00, N'Доставлено', 4),

(N'Дмитро Бондар', N'Мишка бездротова',
 '20261205', 799.00, N'Скасовано', 5),

(N'Ірина Мельник', N'Клавіатура',
 '20261205', 1299.00, N'В обробці', 6),

(N'Марія Коваль', N'Монітор Samsung',
 '20261206', 9000.00, N'Відправлено', 2);
GO

-- Виведення замовлень з містами покупців
SELECT
    o.Id,
    o.CustomerName,
    o.ProductName,
    o.OrderDate,
    o.TotalPrice,
    o.Status,
    ISNULL(c.City, N'Не вказано') AS City
FROM Orders o
LEFT JOIN Customers c
    ON o.CustomerId = c.CustomerId
ORDER BY o.Id;
GO

-- Статистика замовлень
SELECT
    COUNT(*) AS OrderCount,
    SUM(TotalPrice) AS TotalAmount
FROM Orders;
GO
