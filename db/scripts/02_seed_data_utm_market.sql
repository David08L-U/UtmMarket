/*
================================================================================
Script: 02_seed_data_utm_market.sql
Versión: 1.0
Descripción: Poblamiento de datos semilla para la tabla Customers.
Contexto: Mercado Minorista Mexicano 2025 (Alta Rotación).
================================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE [Test_Utm_ldcc];
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- 1. Fase de Limpieza (Uso de DELETE por posibles relaciones FK con Venta)
    -- Se reinicia el contador de identidad a 0.
    DELETE FROM [dbo].[Customers];
    DBCC CHECKIDENT ('[dbo].[Customers]', RESEED, 0);
    PRINT 'Limpieza de la tabla [Customers] completada.';

    -- 2. Gestión de Identidad para inserción manual
    SET IDENTITY_INSERT [dbo].[Customers] ON;

    INSERT INTO [dbo].[Customers] ([CustomerId], [FullName], [Email], [IsActive]) VALUES
    (1, 'Juan Carlos Pérez Hernández', 'j.perez.hndz@gmail.com', 1),
    (2, 'María Elena García López', 'm.garcia.lopez2025@outlook.com', 1),
    (3, 'Ricardo Montaner Ruíz', 'ricardo.tiendita@yahoo.com.mx', 1),
    (4, 'Leticia Ramírez Sánchez', 'lety.ramirez.mx@gmail.com', 1),
    (5, 'José Luis Martínez Cruz', 'jl.mtz.cruz@hotmail.com', 1),
    (6, 'Ana Sofía Rodríguez Meza', 'ana.sofi.rm@gmail.com', 1),
    (7, 'Miguel Ángel Torres', 'm.angel.torres@live.com.mx', 1),
    (8, 'Guadalupe Jiménez Flores', 'lupita.jimenez@outlook.com', 1),
    (9, 'Francisco Javier Ortiz', 'f.javier.ortiz@prodigy.net.mx', 1),
    (10, 'Gabriela Espinoza Vega', 'gaby.vega.2025@gmail.com', 1),
    (11, 'Roberto Carlos Medina', 'roberto.medina@tienda.mx', 1),
    (12, 'Rosa María Valenzuela', 'rosa.m.valenzuela@gmail.com', 1),
    (13, 'Ignacio Tovar Guerrero', 'i.tovar.g@inactivo.com.mx', 0), -- Cliente Inactivo
    (14, 'Claudia Patricia Luna', 'claudia.luna.mx@gmail.com', 1),
    (15, 'Fernando Herrera Soto', 'f.herrera.soto@outlook.com', 1),
    (16, 'Beatriz Adriana Morales', 'b.adriana.m@gmail.com', 1),
    (17, 'Héctor Manuel Rojas', 'hector.rojas.tienda@yahoo.com', 1),
    (18, 'Martha Alicia Castillo', 'martha.castillo@prodigy.net.mx', 1),
    (19, 'Alejandro Ruiz Díaz', 'a.ruiz.diaz@outlook.com', 1),
    (20, 'Silvia Noemí Aguilar', 'silvia.aguilar.mx@gmail.com', 1),
    (21, 'Daniel Alejandro Silva', 'd.silva.mx@gmail.com', 1),
    (22, 'Verónica Isabel Mendoza', 'vero.mendoza.2025@outlook.com', 1),
    (23, 'Jorge Alberto Santos', 'jorge.santos@tienda.com.mx', 1),
    (24, 'Yolanda Beatriz Chávez', 'yola.chavez@gmail.com', 1),
    (25, 'Raúl Antonio Salazar', 'raul.salazar@live.com', 1),
    (26, 'Carmen Julia Ortega', 'carmen.ortega.mx@gmail.com', 1),
    (27, 'Oscar Eduardo Vargas', 'oscar.vargas@outlook.com', 1),
    (28, 'Patricia Elena Castro', 'paty.castro.2025@gmail.com', 1),
    (29, 'Andrés Manuel López', 'am.lopez.tienda@prodigy.net.mx', 1),
    (30, 'Adriana Lucía Romero', 'adri.romero@gmail.com', 1),
    (31, 'Sergio Iván Miranda', 'sergio.miranda@live.com.mx', 1),
    (32, 'Isabel Cristina Reyes', 'isabel.reyes.mx@outlook.com', 1),
    (33, 'Gustavo Adolfo Ríos', 'gustavo.rios@gmail.com', 1),
    (34, 'Diana Laura Navarro', 'diana.navarro@prodigy.net.mx', 1),
    (35, 'Luis Enrique Cordero', 'luis.cordero@tiendita.mx', 1),
    (36, 'Sandra Luz Montes', 'sandra.montes@gmail.com', 1),
    (37, 'Eduardo René Fuentes', 'eduardo.fuentes@outlook.com', 1),
    (38, 'Mónica Alejandra Solís', 'monica.solis.mx@gmail.com', 1),
    (39, 'Pablo César Delgado', 'pablo.delgado@live.com', 1),
    (40, 'Juana Inés de la Cruz', 'juana.ines@prodigy.net.mx', 1),
    (41, 'Salvador Gabino Peña', 'salvador.pena@gmail.com', 1),
    (42, 'Karla Paola Guerrero', 'karla.guerrero.mx@outlook.com', 1),
    (43, 'Hugo Armando Benítez', 'hugo.benitez@tienda.com.mx', 1),
    (44, 'Lorena Elizabeth Parra', 'lore.parra@gmail.com', 1),
    (45, 'Felipe de Jesús Calderón', 'felipe.calderon@live.com.mx', 1),
    (46, 'Blanca Estela Márquez', 'blanca.marquez@gmail.com', 1),
    (47, 'Mauricio Antonio Lara', 'mauricio.lara@outlook.com', 1),
    (48, 'Teresa de Jesús Méndez', 'tere.mendez.mx@gmail.com', 1),
    (49, 'Rafael Ángel Trejo', 'rafael.trejo@prodigy.net.mx', 1),
    (50, 'Estela Maris Domínguez', 'estela.dominguez@gmail.com', 1);

    SET IDENTITY_INSERT [dbo].[Customers] OFF;

    -- 3. Reseeding final para sincronizar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Customers]', RESEED, 50);

    COMMIT TRANSACTION;
    PRINT 'Poblamiento de 50 clientes completado exitosamente.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;
GO

