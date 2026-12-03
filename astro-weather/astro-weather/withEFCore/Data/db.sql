-- Create Database
CREATE DATABASE ContosoPizza ;
GO

USE ContosoPizza;
GO

---------------------------------------------------
-- Customer Table
---------------------------------------------------
CREATE TABLE Customer(Id INT IDENTITY(1,1) PRIMARY KEY,FirstName NVARCHAR(50) NOT NULL,LastName NVARCHAR(50) NOT NULL,Address NVARCHAR(255),Phone NVARCHAR(20),Email NVARCHAR(100));
GO

---------------------------------------------------
-- Product Table
---------------------------------------------------
CREATE TABLE Product(Id INT IDENTITY(1,1) PRIMARY KEY,Name NVARCHAR(100) NOT NULL,Price DECIMAL(10,2) NOT NULL);
GO

---------------------------------------------------
-- Orders Table
---------------------------------------------------
CREATE TABLE Orders(Id INT IDENTITY(1,1) PRIMARY KEY,OrderPlaced DATETIME NOT NULL DEFAULT GETDATE(),OrderFulfilled DATETIME NULL,CustomerId INT NOT NULL,

    CONSTRAINT FK_Orders_Customer
        FOREIGN KEY (CustomerId)
        REFERENCES Customer(Id)
);
GO

---------------------------------------------------
-- OrderDetail Table
---------------------------------------------------
CREATE TABLE OrderDetail
(Id INT IDENTITY(1,1) PRIMARY KEY,Quantity INT NOT NULL CHECK (Quantity > 0),OrderId INT NOT NULL,ProductId INT NOT NULL,

    CONSTRAINT FK_OrderDetail_Order
        FOREIGN KEY (OrderId)
        REFERENCES Orders(Id),

    CONSTRAINT FK_OrderDetail_Product
        FOREIGN KEY (ProductId)
        REFERENCES Product(Id)
);
GO