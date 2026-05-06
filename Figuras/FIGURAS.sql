CREATE DATABASE SportsPlay
GO

USE SportsPlay
GO
--Tabla
CREATE TABLE Category
(
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    Category VARCHAR(100) NOT NULL
);
GO

--registro
INSERT INTO Category (Category)
VALUES
('Women Shoes'),
('Rackets'),
('Men Clothing'),
('Sports Equipment');
GO

--tabla
CREATE TABLE Product
(
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    Product VARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,

    FOREIGN KEY (CategoryID)
    REFERENCES Category(CategoryID)
);
GO

--registro
INSERT INTO Product (Product, CategoryID)
VALUES
('Nike Women Shoes', 1),
('Adidas Women Shoes', 1),
('Puma Women Shoes', 1),

('Prince Racket', 2),
('Wilson Racket', 2),
('Yonex Racket', 2),

('Men T-Shirt', 3),
('Men Shorts', 3),

('Football', 4),
('Basketball', 4);
GO

Select * from Product

--ejecutar figura 19 y 20
INSERT INTO Product (Product, CategoryID)
VALUES
('Nike Flare Women Shoes', 1),
('Nike Women Summer Power Premier Romper', 1),
('Nike Zoom Vapor 9.5 Tour Women', 1),
('Wilson Racket', 2),
('Football', 4);
GO