USE RentaVehiculosDB;
GO

-- Datos de prueba. Se puede ejecutar varias veces: borra primero los datos de prueba anteriores.
-- Vehiculos de prueba: placas que empiezan con TST-. Clientes de prueba: cedulas que empiezan con 999.
-- Las reservas tienen fechas pasadas a proposito, para poder probar devoluciones tardias.

DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);

-- 1. Borrar datos de prueba anteriores
DELETE FROM Pagos WHERE IdReserva IN (
    SELECT IdReserva FROM Reservas
    WHERE IdVehiculo IN (SELECT IdVehiculo FROM Vehiculos WHERE Placa LIKE 'TST-%')
       OR IdCliente IN (SELECT IdCliente FROM Clientes WHERE Cedula LIKE '999%'));
DELETE FROM Depositos WHERE IdReserva IN (
    SELECT IdReserva FROM Reservas
    WHERE IdVehiculo IN (SELECT IdVehiculo FROM Vehiculos WHERE Placa LIKE 'TST-%')
       OR IdCliente IN (SELECT IdCliente FROM Clientes WHERE Cedula LIKE '999%'));
DELETE FROM Reservas
    WHERE IdVehiculo IN (SELECT IdVehiculo FROM Vehiculos WHERE Placa LIKE 'TST-%')
       OR IdCliente IN (SELECT IdCliente FROM Clientes WHERE Cedula LIKE '999%');
DELETE FROM Vehiculos WHERE Placa LIKE 'TST-%';
DELETE FROM Clientes WHERE Cedula LIKE '999%';

-- 2. Vehiculos
INSERT INTO Vehiculos (Placa, Marca, Modelo, Tipo, PrecioPorDia, Estado, CaballosFuerza, Tiene4x4, Activo)
VALUES
('TST-0001', 'Porsche',   '911',      'AutoDeportivo', 2000, 'Rentado',       450,  NULL, 1),
('TST-0002', 'Toyota',    'Fortuner', 'Jeepeta',       1000, 'Rentado',       NULL, 1,    1),
('TST-0003', 'Mazda',     'MX-5',     'AutoDeportivo', 3000, 'Rentado',       181,  NULL, 1),
('TST-0004', 'Jeep',      'Wrangler', 'Jeepeta',       2500, 'Disponible',    NULL, 1,    1),
('TST-0005', 'Honda',     'CR-V',     'Jeepeta',       1800, 'Disponible',    NULL, 0,    1),
('TST-0006', 'Chevrolet', 'Camaro',   'AutoDeportivo', 3500, 'Mantenimiento', 455,  NULL, 1),
('TST-0007', 'Nissan',    'Rogue',    'Jeepeta',       1500, 'Disponible',    NULL, 0,    0),
('TST-0008', 'Ford',      'Mustang',  'AutoDeportivo', 3200, 'Disponible',    480,  NULL, 1),
('TST-0009', 'Toyota',    'RAV4',     'Jeepeta',       2200, 'Disponible',    NULL, 1,    1);

-- 3. Clientes
INSERT INTO Clientes (Nombre, Cedula, Licencia, VencimientoCedula, VencimientoLicencia, Activo)
VALUES
('Ana Perez',     '99900000001', 'T000000001', DATEADD(YEAR, 3, @Hoy),  DATEADD(YEAR, 3, @Hoy),  1),
('Luis Martinez', '99900000002', 'T000000002', DATEADD(YEAR, 3, @Hoy),  DATEADD(YEAR, 3, @Hoy),  1),
('Maria Gomez',   '99900000003', 'T000000003', DATEADD(YEAR, 3, @Hoy),  DATEADD(YEAR, 3, @Hoy),  1),
('Pedro Santana', '99900000004', 'T000000004', DATEADD(DAY, -30, @Hoy), DATEADD(YEAR, 3, @Hoy),  1),
('Carmen Reyes',  '99900000005', 'T000000005', DATEADD(YEAR, 3, @Hoy),  DATEADD(DAY, -10, @Hoy), 1),
('Jose Diaz',     '99900000006', 'T000000006', DATEADD(YEAR, 3, @Hoy),  DATEADD(YEAR, 3, @Hoy),  0),
('Rosa Almonte',  '99900000007', 'T000000007', DATEADD(YEAR, 3, @Hoy),  DATEADD(YEAR, 3, @Hoy),  1);

DECLARE @V1 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0001');
DECLARE @V2 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0002');
DECLARE @V3 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0003');
DECLARE @V4 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0004');
DECLARE @V5 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0005');
DECLARE @V9 INT = (SELECT IdVehiculo FROM Vehiculos WHERE Placa = 'TST-0009');
DECLARE @C1 INT = (SELECT IdCliente FROM Clientes WHERE Cedula = '99900000001');
DECLARE @C2 INT = (SELECT IdCliente FROM Clientes WHERE Cedula = '99900000002');
DECLARE @C3 INT = (SELECT IdCliente FROM Clientes WHERE Cedula = '99900000003');
DECLARE @C7 INT = (SELECT IdCliente FROM Clientes WHERE Cedula = '99900000007');
DECLARE @R INT;

-- 4. Caso A: activa, 5 dias de retraso. Recargo al devolver: 5 x 2000 x 1.20 = 12000. Deposito 4000.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V1, @C1, DATEADD(DAY, -10, @Hoy), DATEADD(DAY, -5, @Hoy), NULL, 5, 10000, 0, 'Activa', 0);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 4000, NULL, DATEADD(DAY, -10, @Hoy));

-- 5. Caso B: activa, 1 dia de retraso. Recargo: 1 x 1000 x 1.20 = 1200. Deposito 1600, se devuelven 400.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V2, @C2, DATEADD(DAY, -5, @Hoy), DATEADD(DAY, -1, @Hoy), NULL, 4, 4000, 0, 'Activa', 0);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 1600, NULL, DATEADD(DAY, -5, @Hoy));

-- 6. Caso C: activa, termina hoy (a tiempo). Se devuelve el deposito completo de 3600.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V3, @C3, DATEADD(DAY, -3, @Hoy), @Hoy, NULL, 3, 9000, 0, 'Activa', 0);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 3600, NULL, DATEADD(DAY, -3, @Hoy));

-- 7. Caso D: devuelta con 2 dias de retraso. Recargo 6000 supera el deposito de 5000: pago de Recargo de 1000.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V4, @C1, DATEADD(DAY, -20, @Hoy), DATEADD(DAY, -15, @Hoy), DATEADD(DAY, -13, @Hoy), 5, 12500, 6000, 'Devuelta', 2);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 5000, 0, DATEADD(DAY, -20, @Hoy));
INSERT INTO Pagos (IdReserva, Concepto, Monto, FechaPago) VALUES (@R, 'Alquiler', 12500, DATEADD(DAY, -13, @Hoy));
INSERT INTO Pagos (IdReserva, Concepto, Monto, FechaPago) VALUES (@R, 'Recargo', 1000, DATEADD(DAY, -13, @Hoy));

-- 8. Caso E: cancelada. Se devolvio el deposito completo.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V5, @C2, DATEADD(DAY, -7, @Hoy), DATEADD(DAY, -5, @Hoy), NULL, 2, 3600, 0, 'Cancelada', 0);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 1440, 1440, DATEADD(DAY, -7, @Hoy));

-- 9. Caso F: devuelta a tiempo. Se devolvio el deposito completo y se pago el alquiler por el total.
INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
VALUES (@V5, @C3, DATEADD(DAY, -4, @Hoy), DATEADD(DAY, -2, @Hoy), DATEADD(DAY, -2, @Hoy), 2, 3600, 0, 'Devuelta', 0);
SET @R = SCOPE_IDENTITY();
INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 1440, 1440, DATEADD(DAY, -4, @Hoy));
INSERT INTO Pagos (IdReserva, Concepto, Monto, FechaPago) VALUES (@R, 'Alquiler', 3600, DATEADD(DAY, -2, @Hoy));

-- 10. Caso G: 20 reservas devueltas de 1 dia, para que el reporte asincrono dure unos segundos y se pueda cancelar.
DECLARE @i INT = 1;
WHILE @i <= 20
BEGIN
    INSERT INTO Reservas (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada, FechaDevolucion, Dias, Total, Recargo, Estado, DiasRetraso)
    VALUES (@V9, @C7, DATEADD(DAY, -(30 + @i), @Hoy), DATEADD(DAY, -(29 + @i), @Hoy), DATEADD(DAY, -(29 + @i), @Hoy), 1, 2200, 0, 'Devuelta', 0);
    SET @R = SCOPE_IDENTITY();
    INSERT INTO Depositos (IdReserva, Monto, MontoDevuelto, FechaDeposito) VALUES (@R, 880, 880, DATEADD(DAY, -(30 + @i), @Hoy));
    INSERT INTO Pagos (IdReserva, Concepto, Monto, FechaPago) VALUES (@R, 'Alquiler', 2200, DATEADD(DAY, -(29 + @i), @Hoy));
    SET @i = @i + 1;
END
GO
