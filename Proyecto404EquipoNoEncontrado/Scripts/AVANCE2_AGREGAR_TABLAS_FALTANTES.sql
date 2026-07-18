USE PROYECTO_404EquipoNoEncontrado;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'REPORTES_MENSUALES')
BEGIN
	CREATE TABLE REPORTES_MENSUALES
	(
		IdReporte INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		IdComercio INT NOT NULL,
		CantidadDeCajas INT NOT NULL,
		MontoTotalRecaudado DECIMAL(18,2) NOT NULL,
		CantidadDeSINPES INT NOT NULL,
		MontoTotalComision DECIMAL(18,2) NOT NULL,
		FechaDelReporte DATETIME NOT NULL,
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

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'USUARIOS')
BEGIN
	CREATE TABLE USUARIOS
	(
		IdUsuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		IdComercio INT NOT NULL,
		IdNetUser UNIQUEIDENTIFIER NULL,
		Nombres VARCHAR(100) NOT NULL,
		PrimerApellido VARCHAR(100) NOT NULL,
		SegundoApellido VARCHAR(100) NOT NULL,
		Identificacion VARCHAR(10) NOT NULL,
		CorreoElectronico VARCHAR(200) NOT NULL,
		FechaDeRegistro DATETIME NOT NULL,
		FechaDeModificacion DATETIME NULL,
		Estado BIT NOT NULL DEFAULT 1,
		CONSTRAINT FK_Usuarios_Comercio 
			FOREIGN KEY (IdComercio) REFERENCES COMERCIOS(IdComercio),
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

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bitacora_TablaEvento')
BEGIN
	CREATE INDEX IX_Bitacora_TablaEvento 
		ON BITACORA(TablaDeEvento, TipoDeEvento, FechaDeEvento DESC);
	PRINT 'Índice IX_Bitacora_TablaEvento creado.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bitacora_Fecha')
BEGIN
	CREATE INDEX IX_Bitacora_Fecha 
		ON BITACORA(FechaDeEvento DESC);
	PRINT 'Índice IX_Bitacora_Fecha creado.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ConfiguracionComercio_IdComercio')
BEGIN
	CREATE INDEX IX_ConfiguracionComercio_IdComercio 
		ON CONFIGURACION_COMERCIO(IdComercio, Estado);
	PRINT 'Índice IX_ConfiguracionComercio_IdComercio creado.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ReportesMensuales_Comercio_Fecha')
BEGIN
	CREATE INDEX IX_ReportesMensuales_Comercio_Fecha 
		ON REPORTES_MENSUALES(IdComercio, FechaDelReporte DESC);
	PRINT 'Índice IX_ReportesMensuales_Comercio_Fecha creado.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Usuarios_IdComercio')
BEGIN
	CREATE INDEX IX_Usuarios_IdComercio 
		ON USUARIOS(IdComercio, Estado);
	PRINT 'Índice IX_Usuarios_IdComercio creado.';
END
GO

PRINT '';
PRINT '========================================================';
PRINT 'Script de tablas faltantes ejecutado exitosamente.';
PRINT '========================================================';
PRINT 'Tablas creadas:';
PRINT '  - REPORTES_MENSUALES (Persona 2)';
PRINT '  - USUARIOS (Persona 3)';
PRINT '';
PRINT 'Tablas ya existentes verificadas:';
PRINT '  - COMERCIOS';
PRINT '  - CAJAS';
PRINT '  - SINPE';
PRINT '  - BITACORA (Persona 4)';
PRINT '  - CONFIGURACION_COMERCIO (Persona 1)';
PRINT '========================================================';
GO
