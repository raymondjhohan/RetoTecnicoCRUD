-- Script para SQL Server: crear base de datos, tablas y stored procedures

IF DB_ID('WpfMedDb') IS NULL
BEGIN
    CREATE DATABASE WpfMedDb;
END
GO

USE WpfMedDb;
GO

IF OBJECT_ID('dbo.Categories') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Products') IS NOT NULL DROP TABLE dbo.Products;
GO

CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
    ExpirationDate DATE NOT NULL
);

-- Populate sample categories
INSERT INTO dbo.Categories (Name) VALUES ('Analgésicos'), ('Antibióticos'), ('Antiinflamatorios');

GO

-- Stored procedures

IF OBJECT_ID('dbo.sp_GetCategories') IS NOT NULL DROP PROCEDURE dbo.sp_GetCategories;
GO
CREATE PROCEDURE dbo.sp_GetCategories
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CategoryId, Name FROM dbo.Categories ORDER BY Name;
END
GO

IF OBJECT_ID('dbo.sp_GetProducts') IS NOT NULL DROP PROCEDURE dbo.sp_GetProducts;
GO
CREATE PROCEDURE dbo.sp_GetProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ProductId, p.Name, p.Price, p.Stock, p.CategoryId, c.Name AS CategoryName, p.ExpirationDate
    FROM dbo.Products p
    JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
    ORDER BY p.Name;
END
GO

IF OBJECT_ID('dbo.sp_InsertProduct') IS NOT NULL DROP PROCEDURE dbo.sp_InsertProduct;
GO
CREATE PROCEDURE dbo.sp_InsertProduct
    @Name NVARCHAR(200),
    @Price DECIMAL(18,2),
    @Stock INT,
    @CategoryId INT,
    @ExpirationDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Products (Name, Price, Stock, CategoryId, ExpirationDate)
    VALUES (@Name, @Price, @Stock, @CategoryId, @ExpirationDate);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

IF OBJECT_ID('dbo.sp_UpdateProduct') IS NOT NULL DROP PROCEDURE dbo.sp_UpdateProduct;
GO
CREATE PROCEDURE dbo.sp_UpdateProduct
    @ProductId INT,
    @Name NVARCHAR(200),
    @Price DECIMAL(18,2),
    @Stock INT,
    @CategoryId INT,
    @ExpirationDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Products
    SET Name = @Name, Price = @Price, Stock = @Stock, CategoryId = @CategoryId, ExpirationDate = @ExpirationDate
    WHERE ProductId = @ProductId;
END
GO

IF OBJECT_ID('dbo.sp_DeleteProduct') IS NOT NULL DROP PROCEDURE dbo.sp_DeleteProduct;
GO
CREATE PROCEDURE dbo.sp_DeleteProduct
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Products WHERE ProductId = @ProductId;
END
GO

IF OBJECT_ID('dbo.sp_SearchProducts') IS NOT NULL DROP PROCEDURE dbo.sp_SearchProducts;
GO
CREATE PROCEDURE dbo.sp_SearchProducts
    @Name NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ProductId, p.Name, p.Price, p.Stock, p.CategoryId, c.Name AS CategoryName, p.ExpirationDate
    FROM dbo.Products p
    JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
    WHERE p.Name LIKE '%' + @Name + '%'
    ORDER BY p.Name;
END
GO
