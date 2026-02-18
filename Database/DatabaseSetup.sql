-- =============================================
-- SCRIPT COMPLETO DE BASE DE DATOS
-- =============================================
-- IMPORTANTE: Selecciona tu base de datos antes de ejecutar
-- Ejemplo: USE [TuBaseDeDatos]; GO
-- =============================================

PRINT '============================================='
PRINT 'INICIANDO CONFIGURACIÓN DE BASE DE DATOS'
PRINT '============================================='
PRINT 'Base de datos actual: ' + DB_NAME()
PRINT ''

-- =============================================
-- PASO 1: Crear tabla RequestStatus (Catálogo)
-- =============================================
PRINT 'PASO 1/6: Creando tabla RequestStatus...'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RequestStatus]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RequestStatus](
        [Id] [int] NOT NULL PRIMARY KEY,
        [Name] [nvarchar](50) NOT NULL,
        [Description] [nvarchar](255) NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [CreatedAt] [datetime] NOT NULL DEFAULT GETDATE()
    )
    
    PRINT '? Tabla RequestStatus creada'
END
ELSE
BEGIN
    PRINT '? Tabla RequestStatus ya existe'
END
GO

-- =============================================
-- PASO 2: Datos iniciales en RequestStatus
-- =============================================
PRINT 'PASO 2/6: Insertando datos iniciales en RequestStatus...'

IF NOT EXISTS (SELECT 1 FROM [dbo].[RequestStatus])
BEGIN
    INSERT INTO [dbo].[RequestStatus] ([Id], [Name], [Description], [IsActive])
    VALUES 
        (0, 'Pending', 'Solicitud pendiente de procesar', 1),
        (1, 'Processed', 'Solicitud procesada exitosamente', 1),
        (2, 'Failed', 'Solicitud falló en el procesamiento', 1)
    
    PRINT '? Datos iniciales insertados (3 registros)'
END
ELSE
BEGIN
    PRINT '? Datos ya existen en RequestStatus'
END
GO

-- =============================================
-- PASO 3: Crear tabla Requests 
-- =============================================
PRINT 'PASO 3/6: Verificando/Creando tabla Requests...'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Requests]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Requests](
        [Id] [uniqueidentifier] NOT NULL PRIMARY KEY,
        [Name] [nvarchar](255) NOT NULL,
        [Payload] [nvarchar](max) NOT NULL,
        [Status] [int] NOT NULL,
		[Message] [nvarchar](max) NULL,
        [CreatedAt] [datetime] NOT NULL
    )
    
    PRINT '? Tabla Requests creada'
END
ELSE
BEGIN
    PRINT '? Tabla Requests ya existe'
END
GO

-- =============================================
-- PASO 4: Crear fireign key 
-- =============================================
PRINT 'PASO 4/6: Configurando Foreign Key...'

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Requests]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Requests_RequestStatus')
    BEGIN
        ALTER TABLE [dbo].[Requests]
        ADD CONSTRAINT FK_Requests_RequestStatus 
        FOREIGN KEY ([Status]) REFERENCES [dbo].[RequestStatus]([Id])
        
        PRINT '? Foreign Key agregada'
    END
    ELSE
    BEGIN
        PRINT '? Foreign Key ya existe'
    END
END
GO

-- =============================================
-- PASO 5: Generar SP
-- =============================================
PRINT 'PASO 5/6: Creando/Actualizando SPs de Requests...'

-- SP: Insertar Request
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_InsertRequest]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_InsertRequest]
GO

CREATE PROCEDURE [dbo].[SP_InsertRequest]
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR(255),
    @Payload NVARCHAR(MAX),
    @Message NVARCHAR(MAX),
    @CreatedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Requests] ([Id], [Name], [Payload], [Status],[Message], [CreatedAt])
    VALUES (@Id, @Name, @Payload, 0,@Message, @CreatedAt)
END
GO
PRINT '? SP_InsertRequest creado'

-- SP: Verificar duplicados
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_CheckRequestExists]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_CheckRequestExists]
GO

CREATE PROCEDURE [dbo].[SP_CheckRequestExists]
    @Name NVARCHAR(255),
    @Payload NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*)
    FROM [dbo].[Requests]
    WHERE [Name] = @Name 
      AND [Payload] = @Payload
END
GO
PRINT '? SP_CheckRequestExists creado'

-- SP: Obtener Request por ID 
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetRequestById]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetRequestById]
GO

CREATE PROCEDURE [dbo].[SP_GetRequestById]
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.[Id], 
        r.[Name], 
        r.[Payload], 
        rs.[Name] AS StatusName,
        r.[Message] AS Message,
        r.[CreatedAt]
    FROM [dbo].[Requests] r
    INNER JOIN [dbo].[RequestStatus] rs ON r.[Status] = rs.[Id]
    WHERE r.[Id] = @Id
END
GO
PRINT '? SP_GetRequestById creado'

-- SP: Obtener todos los Requests
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetAllRequests]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_GetAllRequests]
GO

CREATE PROCEDURE [dbo].[SP_GetAllRequests]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.[Id], 
        r.[Name], 
        r.[Payload], 
        rs.[Name] AS StatusName,
        r.[Message] AS Message,
        r.[CreatedAt]
    FROM [dbo].[Requests] r
    INNER JOIN [dbo].[RequestStatus] rs ON r.[Status] = rs.[Id]
    ORDER BY r.[CreatedAt] DESC
END
GO
PRINT '? SP_GetAllRequests creado'

-- SP: Actualizar status
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_UpdateRequestStatus]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[SP_UpdateRequestStatus]
GO

CREATE PROCEDURE [dbo].[SP_UpdateRequestStatus]
    @Id UNIQUEIDENTIFIER,
    @StatusName [nvarchar](50),
    @Message NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Requests]
    SET [Status] = (select Id from RequestStatus where [Name] = @StatusName) , [Message] = @Message
    WHERE [Id] = @Id
END
GO
PRINT '? SP_UpdateRequestStatus creado'

-- =============================================
-- PASO 6: Verificar info creada
-- =============================================
PRINT 'PASO 7/6: Verificando configuración...'
PRINT ''

-- Verificar tablas
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RequestStatus]') AND type in (N'U'))
    PRINT '? Tabla RequestStatus'
ELSE
    PRINT '? ERROR: Tabla RequestStatus'

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Requests]') AND type in (N'U'))
    PRINT '? Tabla Requests'
ELSE
    PRINT '? ERROR: Tabla Requests'

-- Verificar datos
DECLARE @StatusCount INT
SELECT @StatusCount = COUNT(*) FROM [dbo].[RequestStatus]
PRINT '? Registros en RequestStatus: ' + CAST(@StatusCount AS NVARCHAR(10))

-- Verificar Foreign Key
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Requests_RequestStatus')
    PRINT '? Foreign Key configurada'
ELSE
    PRINT '? ERROR: Foreign Key no encontrada'

-- Verificar Stored Procedures
PRINT ''
PRINT 'Stored Procedures creados:'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_InsertRequest]') AND type in (N'P'))
    PRINT '  ? SP_InsertRequest'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_CheckRequestExists]') AND type in (N'P'))
    PRINT '  ? SP_CheckRequestExists'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetRequestById]') AND type in (N'P'))
    PRINT '  ? SP_GetRequestById'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetAllRequests]') AND type in (N'P'))
    PRINT '  ? SP_GetAllRequests'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_UpdateRequestStatus]') AND type in (N'P'))
    PRINT '  ? SP_UpdateRequestStatus'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetAllRequestStatus]') AND type in (N'P'))
    PRINT '  ? SP_GetAllRequestStatus'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_GetRequestStatusById]') AND type in (N'P'))
    PRINT '  ? SP_GetRequestStatusById'
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SP_ValidateRequestStatus]') AND type in (N'P'))
    PRINT '  ? SP_ValidateRequestStatus'

PRINT ''
PRINT '============================================='
PRINT 'CONFIGURACIÓN COMPLETADA EXITOSAMENTE ?'
PRINT '============================================='
PRINT ''
PRINT 'Catálogo de Status:'
SELECT * FROM [dbo].[RequestStatus]
PRINT ''
PRINT 'La base de datos está lista para usar.'
