-- ============================================================================
-- Script completo para crear todas las tablas del Avance 2
-- Proyecto: SINPE Empresarial - Banco Los Patitos
-- Equipo: 404 Equipo No Encontrado
-- ============================================================================

USE PROYECTO_404EquipoNoEncontrado;
GO

-- ============================================================================
-- 1. TABLA BITACORA (10 pts - Servicio Transversal - Persona 4)
-- ============================================================================
-- Registro de eventos de Registrar, Editar, Eliminar o Error
-- Debe registrarse cada vez que ocurra una de estas acciones en cualquier módulo
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BITACORA')
BEGIN
	CREATE TABLE BITACORA
	(
		IdEvento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		TablaDeEvento VARCHAR(20) NOT NULL,           -- Tabla donde ocurrió el evento
		TipoDeEvento VARCHAR(20) NOT NULL,            -- Registrar, Editar, Eliminar, Error
		FechaDeEvento DATETIME NOT NULL,
		DescripcionDeEvento VARCHAR(MAX) NOT NULL,
		StackTrace VARCHAR(MAX) NOT NULL,
		DatosAnteriores VARCHAR(MAX) NULL,            -- JSON con estado anterior (en Editar)
		DatosPosteriores VARCHAR(MAX) NULL            -- JSON con estado posterior
	);
	PRINT 'Tabla BITACORA creada exitosamente.';
END
ELSE
BEGIN
	PRINT 'Tabla BITACORA ya existe.';
END
GO

-- ============================================================================
-- 2. TABLA CONFIGURACION_COMERCIO (30 pts - Persona 1)
-- ============================================================================
-- Configuración de sincronización por comercio
-- SOLAMENTE UNA CONFIGURACIÓN POR COMERCIO (validar en código)
-- TipoConfiguracion: 1-Plataforma, 2-Externa, 3-Ambas
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CONFIGURACION_COMERCIO')
BEGIN
	CREATE TABLE CONFIGURACION_COMERCIO
	(
		IdConfiguracion INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		IdComercio INT NOT NULL,
		TipoConfiguracion INT NOT NULL,               -- 1: Plataforma, 2: Externa, 3: Ambas
		Comision INT NOT NULL,                        -- Porcentaje de comisión (ej: 20 = 20%)
		FechaDeRegistro DATETIME NOT NULL,
		FechaDeModificacion DATETIME NULL,
		Estado BIT NOT NULL DEFAULT 1,                -- 1: Activo, 0: Inactivo

		-- Llave foránea
		CONSTRAINT FK_ConfiguracionComercio_Comercio 
			FOREIGN KEY (IdComercio) REFERENCES COMERCIOS(IdComercio),

		-- Constraint: solo una configuración activa por comercio
		CONSTRAINT UQ_ConfiguracionComercio_IdComercio 
			UNIQUE (IdComercio)
	);
	PRINT 'Tabla CONFIGURACION_COMERCIO creada exitosamente.';
END
ELSE
BEGIN
	PRINT 'Tabla CONFIGURACION_COMERCIO ya existe.';
END
GO

-- ============================================================================
-- 3. TABLA REPORTES_MENSUALES (30 pts - Persona 2)
-- ============================================================================
-- Reporte contable mensual generado por comercio
-- Si ya existe reporte del mes actual para un comercio, se ACTUALIZA (no se crea nuevo)
-- MontoTotalComision = MontoTotalRecaudado * (Comision / 100.0)
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'REPORTES_MENSUALES')
BEGIN
	CREATE TABLE REPORTES_MENSUALES
	(
		IdReporte INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		IdComercio INT NOT NULL,
		CantidadDeCajas INT NOT NULL,                 -- Sumatoria de cajas del comercio
		MontoTotalRecaudado DECIMAL(18,2) NOT NULL,   -- Suma de montos de SINPES sincronizados del mes
		CantidadDeSINPES INT NOT NULL,                -- Suma de SINPES sincronizados del mes
		MontoTotalComision DECIMAL(18,2) NOT NULL,    -- MontoTotalRecaudado * (Comision/100)
		FechaDelReporte DATETIME NOT NULL,            -- Fecha de generación del reporte

		-- Llave foránea
		CONSTRAINT FK_ReportesMensuales_Comercio 
			FOREIGN KEY (IdComercio) REFERENCES COMERCIOS(IdComercio)
	);
	PRINT 'Tabla REPORTES_MENSUALES creada exitosamente.';
END
ELSE
BEGIN
	PRINT 'Tabla REPORTES_MENSUALES ya existe.';
END
GO

-- ============================================================================
-- 4. TABLA USUARIOS (20 pts - Persona 3)
-- ============================================================================
-- Usuarios que administran cajas y sincronización en cada comercio
-- No puede haber dos usuarios con la misma Identificación (validar en código)
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'USUARIOS')
BEGIN
	CREATE TABLE USUARIOS
	(
		IdUsuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		IdComercio INT NOT NULL,
		IdNetUser UNIQUEIDENTIFIER NULL,              -- GUID para integración con .NET Identity
		Nombres VARCHAR(100) NOT NULL,
		PrimerApellido VARCHAR(100) NOT NULL,
		SegundoApellido VARCHAR(100) NOT NULL,
		Identificacion VARCHAR(10) NOT NULL,
		CorreoElectronico VARCHAR(200) NOT NULL,
		FechaDeRegistro DATETIME NOT NULL,
		FechaDeModificacion DATETIME NULL,
		Estado BIT NOT NULL DEFAULT 1,                -- 1: Activo, 0: Inactivo

		-- Llave foránea
		CONSTRAINT FK_Usuarios_Comercio 
			FOREIGN KEY (IdComercio) REFERENCES COMERCIOS(IdComercio),

		-- Constraint: no duplicar identificación
		CONSTRAINT UQ_Usuarios_Identificacion 
			UNIQUE (Identificacion)
	);
	PRINT 'Tabla USUARIOS creada exitosamente.';
END
ELSE
BEGIN
	PRINT 'Tabla USUARIOS ya existe.';
END
GO

-- ============================================================================
-- ÍNDICES ADICIONALES PARA OPTIMIZACIÓN
-- ============================================================================

-- Índice en Bitácora para consultas por tabla y tipo de evento
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bitacora_TablaEvento')
BEGIN
	CREATE INDEX IX_Bitacora_TablaEvento 
		ON BITACORA(TablaDeEvento, TipoDeEvento, FechaDeEvento DESC);
	PRINT 'Índice IX_Bitacora_TablaEvento creado.';
END
GO

-- Índice en Configuración para búsquedas por comercio
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ConfiguracionComercio_IdComercio')
BEGIN
	CREATE INDEX IX_ConfiguracionComercio_IdComercio 
		ON CONFIGURACION_COMERCIO(IdComercio, Estado);
	PRINT 'Índice IX_ConfiguracionComercio_IdComercio creado.';
END
GO

-- Índice en Reportes para búsquedas por comercio y fecha
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ReportesMensuales_Comercio_Fecha')
BEGIN
	CREATE INDEX IX_ReportesMensuales_Comercio_Fecha 
		ON REPORTES_MENSUALES(IdComercio, FechaDelReporte DESC);
	PRINT 'Índice IX_ReportesMensuales_Comercio_Fecha creado.';
END
GO

-- Índice en Usuarios para búsquedas por comercio
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Usuarios_IdComercio')
BEGIN
	CREATE INDEX IX_Usuarios_IdComercio 
		ON USUARIOS(IdComercio, Estado);
	PRINT 'Índice IX_Usuarios_IdComercio creado.';
END
GO

-- ============================================================================
-- VALIDACIONES Y DATOS DE PRUEBA (OPCIONAL)
-- ============================================================================

PRINT '';
PRINT '========================================================';
PRINT 'Script de Avance 2 ejecutado exitosamente.';
PRINT '========================================================';
PRINT 'Tablas creadas:';
PRINT '  1. BITACORA (Persona 4 - Servicio transversal)';
PRINT '  2. CONFIGURACION_COMERCIO (Persona 1)';
PRINT '  3. REPORTES_MENSUALES (Persona 2)';
PRINT '  4. USUARIOS (Persona 3)';
PRINT '';
PRINT 'RECORDATORIOS IMPORTANTES:';
PRINT '  - CONFIGURACION_COMERCIO: Solo 1 configuración por comercio';
PRINT '  - USUARIOS: No duplicar Identificacion';
PRINT '  - REPORTES_MENSUALES: Si existe reporte del mes, ACTUALIZAR (no crear)';
PRINT '  - BITACORA: Registrar eventos en TODOS los módulos';
PRINT '========================================================';
GO
