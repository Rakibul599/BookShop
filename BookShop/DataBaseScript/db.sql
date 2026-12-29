CREATE DATABASE BookShopDb;
GO

USE BookShopDb;
GO

CREATE TABLE Books (
                       Id INT IDENTITY(1,1) PRIMARY KEY,
                       Title NVARCHAR(100) NOT NULL,
                       Author NVARCHAR(100) NOT NULL,
                       Category NVARCHAR(50) NOT NULL,
                       Price DECIMAL(10,2) NOT NULL,
                       Stock INT NOT NULL DEFAULT 1
);

CREATE TABLE Orders (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        BookId INT NOT NULL FOREIGN KEY REFERENCES Books(Id),
                        CustomerEmail NVARCHAR(100) NOT NULL,
                        Quantity INT NOT NULL,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);