CREATE TABLE Producto (
    Id INT PRIMARY KEY IDENTITY(1,1), 

    Nombre NVARCHAR(100) NOT NULL, 

    Descripcion NVARCHAR(MAX) NULL, 

    Precio DECIMAL(10, 2) NOT NULL, 

    Cantidad INT NOT NULL, 

    StockMinimo INT NOT NULL 
);