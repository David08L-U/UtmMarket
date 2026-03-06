/*
================================================================================
Arquitectura de Base de Datos: Utm Market
Script: 01_create_structure_utm_market.sql
Versión: 1.1 (Actualizado con Tabla Customers)
Motor: Microsoft SQL Server 2022 Express
Descripción: Creación de tablas base (Customers, Producto, Venta, DetalleVenta) 
             con restricciones de integridad y lógica de negocio 1:N.
================================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Asegurar el uso de la base de datos correcta
USE [Test_Utm_ldcc];
GO

-- 1. Tabla: Customers
-- Almacena la información de los clientes registrados en el sistema.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Customers] (
        [CustomerId] INT IDENTITY(1,1) NOT NULL,
        [FullName]   NVARCHAR(150) NOT NULL,
        [Email]      NVARCHAR(255) NOT NULL,
        [IsActive]   BIT NOT NULL DEFAULT (1),
        
        -- Primary Key para eficiencia en búsquedas y relaciones
        CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerId] ASC),
        
        -- Regla: Unicidad del correo electrónico (Regla esencial 1)
        CONSTRAINT [UQ_Customers_Email] UNIQUE ([Email]),
        
        -- Regla: Restricción de Dominio (CHECK) para validación de formato (Regla esencial 3)
        CONSTRAINT [CK_Customers_Email_Format] CHECK ([Email] LIKE '%@%')
    );
    PRINT 'Tabla [Customers] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Customers] ya existe.';
END
GO

-- 2. Tabla: Producto
-- Almacena el catálogo de productos disponibles para la venta.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100) NOT NULL,
        [SKU]        VARCHAR(20) NOT NULL,
        [Marca]      NVARCHAR(50) NULL,
        [Precio]     DECIMAL(19,4) NOT NULL,
        [Stock]      INT NOT NULL,
        
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        
        -- Restricciones CHECK para validar que precios y stock no sean negativos
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- 3. Tabla: Venta
-- Encabezado de la transacción comercial. Incluye relación con Customers.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20) NOT NULL,
        [CustomerId]     INT NULL, -- Implementación de Relación 1:N solicitada
        [FechaVenta]     DATETIME NOT NULL DEFAULT (GETDATE()),
        [TotalArticulos] INT NOT NULL DEFAULT (0),
        [TotalVenta]     DECIMAL(19,4) NOT NULL DEFAULT (0),
        [Estatus]        TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        
        -- Relación explícita con Customers
        CONSTRAINT [FK_Venta_Customers] FOREIGN KEY ([CustomerId]) 
            REFERENCES [dbo].[Customers] ([CustomerId]),
            
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)),
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente con relación a [Customers].';
END
ELSE
BEGIN
    -- Idempotencia: Asegurar que la relación con Customers exista si la tabla ya fue creada previamente
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND name = 'CustomerId')
    BEGIN
        ALTER TABLE [dbo].[Venta] ADD [CustomerId] INT NULL;
        ALTER TABLE [dbo].[Venta] ADD CONSTRAINT [FK_Venta_Customers] 
            FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
        PRINT 'Columna [CustomerId] y relación FK agregadas a la tabla [Venta] existente.';
    END
    ELSE
    BEGIN
        PRINT 'La tabla [Venta] ya contiene la arquitectura de relación con [Customers].';
    END
END
GO

-- 4. Tabla: DetalleVenta
-- Relación N:N entre Venta y Producto con datos históricos.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT NOT NULL,
        [ProductoID]     INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad]       INT NOT NULL,
        [TotalDetalle]   DECIMAL(19,4) NOT NULL,
        
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
