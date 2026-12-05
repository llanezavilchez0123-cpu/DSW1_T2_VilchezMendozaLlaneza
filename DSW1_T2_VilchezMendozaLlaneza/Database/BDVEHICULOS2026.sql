CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO

SELECT * FROM Vehiculos;

USE BDVEHICULOS2026;
GO

CREATE PROCEDURE usp_ListarVehiculos
AS
BEGIN
    SELECT * FROM Vehiculos;
END;
GO

CREATE PROCEDURE usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    INSERT INTO Vehiculos
    (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES
    (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
END;
GO

CREATE PROCEDURE usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    UPDATE Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    DELETE FROM Vehiculos
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE usp_ObtenerVehiculo
    @Id INT
AS
BEGIN
    SELECT * FROM Vehiculos
    WHERE Id = @Id;
END;
GO

EXEC usp_RegistrarVehiculo 
'ABC-123', 'Toyota', 'Corolla', 2024, 85000, 'Disponible';

EXEC usp_RegistrarVehiculo 
'BCD-456', 'Hyundai', 'Tucson', 2023, 95000, 'Disponible';

EXEC usp_RegistrarVehiculo 
'CDE-789', 'Kia', 'Sportage', 2025, 110000, 'Reservado';

EXEC usp_RegistrarVehiculo 
'DEF-321', 'Nissan', 'Sentra', 2022, 72000, 'Mantenimiento';

EXEC usp_RegistrarVehiculo 
'EFG-654', 'Mazda', 'CX-5', 2024, 120000, 'Disponible';

EXEC usp_ListarVehiculos;

USE BDVEHICULOS2026;
GO

CREATE PROCEDURE usp_BuscarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SELECT * FROM Vehiculos
    WHERE Marca LIKE '%' + @Marca + '%'
      AND Modelo LIKE '%' + @Modelo + '%';
END;
GO

CREATE PROCEDURE usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
      AND Estado = 'Disponible';
END;
GO

CREATE PROCEDURE usp_FinalizarReserva
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
      AND Estado = 'Reservado';
END;
GO

EXEC usp_BuscarVehiculos 'Toyota', 'Corolla';

EXEC usp_ReservarVehiculo 1;

EXEC usp_ObtenerVehiculo 1;

EXEC usp_FinalizarReserva 1;

EXEC usp_ObtenerVehiculo 1;

USE BDVEHICULOS2026;
GO

EXEC usp_ListarVehiculos;

SELECT Estado, COUNT(*) AS Cantidad
FROM Vehiculos
GROUP BY Estado;