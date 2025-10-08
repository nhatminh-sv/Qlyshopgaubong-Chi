CREATE DATABASE QuanLyGauBong;
GO
USE QuanLyGauBong;

-- Bảng tài khoản
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(50) NOT NULL
);

-- Bảng loại gấu
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL
);

-- Bảng sản phẩm gấu
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    Price DECIMAL(18,2) NOT NULL
);

-- Dữ liệu mẫu
INSERT INTO Categories (CategoryName) VALUES
(N'Gau Teddy'), (N'Gau Bong Hoat Hinh'), (N'Gau lotso');

INSERT INTO Products (ProductName, CategoryID, Price) VALUES
(N'Gau Teddy Trang', 1, 250000),
(N'Gau Doraemon', 2, 180000),
(N'Gau om Brown', 3, 150000);
