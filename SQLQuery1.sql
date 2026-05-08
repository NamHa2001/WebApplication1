-- 1. Tạo Database SchoolDB
CREATE DATABASE SchoolDB;
GO

-- Sử dụng database vừa tạo
USE SchoolDB;
GO

-- 2. Tạo bảng Student với các yêu cầu:
-- Id là Primary Key, tự động tăng (Identity)
CREATE TABLE Student (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL,
    Birth date NOT NULL,
    Gender bit NOT NULL,
    ImgUrl varchar(MAX) NULL,
    Mssv nchar(10) NOT NULL,
    Description nvarchar(MAX) NULL
);
GO

USE SchoolDB;
GO

INSERT INTO Student (Name, Birth, Gender, ImgUrl, Mssv, Description)
VALUES 
(N'Nguyễn Văn A', '2004-01-01', 1, 'https://picsum.photos/200', '21110123', N'Sinh viên xuất sắc'),
(N'Trần Thị B', '2004-05-20', 0, 'https://picsum.photos/200', '21110456', N'Lớp trưởng lớp Web 1');
GO