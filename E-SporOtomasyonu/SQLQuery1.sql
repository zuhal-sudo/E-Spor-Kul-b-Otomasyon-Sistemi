CREATE DATABASE ESporDB;

USE ESporDB;


CREATE TABLE Uyeler
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    UyeAdi NVARCHAR(50) NOT NULL,
    Antrenor NVARCHAR(50),
    Oyun NVARCHAR(50),
    AntrenmanSaati NVARCHAR(30),
    Turnuva NVARCHAR(100),
    Odul NVARCHAR(100),
    BasariPuani INT
);
GO