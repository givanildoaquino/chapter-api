IF DB_ID('Chapter') IS NULL
    CREATE DATABASE Chapter;
GO

USE Chapter;
GO

IF OBJECT_ID('Livros', 'U') IS NULL
CREATE TABLE Livros (
    Id INT PRIMARY KEY IDENTITY,
    Titulo NVARCHAR(150) NOT NULL,
    QuantidadePaginas INT NULL,
    Disponivel BIT NULL
);
GO

IF OBJECT_ID('Usuarios', 'U') IS NULL
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Senha NVARCHAR(120) NOT NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM Livros)
    INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
    VALUES ('Titulo A', 120, 1), ('Titulo B', 220, 0);
GO

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'email@sp.br')
    INSERT INTO Usuarios (Email, Senha) VALUES ('email@sp.br', '1234');
GO
