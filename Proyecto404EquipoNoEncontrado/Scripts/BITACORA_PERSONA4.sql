-- ============================================================================
-- Script para BITÁCORA - Persona 4
-- Módulo transversal de auditoría (10 pts)
-- ============================================================================
-- REQUISITOS DEL ENUNCIADO:
-- "Cada uno de los módulos debe de poseer un registro de bitácora de los 
--  eventos de registro o modificación ocurridos, para esto se crea la tabla 
--  BITACORA_EVENTOS que va a contener el registro de cada uno de los eventos 
--  ocurridos en el sistema (Registrar, Editar, Eliminar o Error), es decir 
--  que cada vez que se ocurre una de las acciones mencionadas, debe de existir 
--  un registro de bitácora visible en la base de datos."
-- ============================================================================

USE PROYECTO_404EquipoNoEncontrado;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BITACORA')
BEGIN
	CREATE TABLE BITACORA
	(
		IdEvento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
		TablaDeEvento VARCHAR(20) NOT NULL,
		TipoDeEvento VARCHAR(20) NOT NULL,
		FechaDeEvento DATETIME NOT NULL,
		DescripcionDeEvento VARCHAR(MAX) NOT NULL,
		StackTrace VARCHAR(MAX) NOT NULL,
		DatosAnteriores VARCHAR(MAX) NULL,
		DatosPosteriores VARCHAR(MAX) NULL
	);

	PRINT 'Tabla BITACORA creada exitosamente.';
END
ELSE
BEGIN
	PRINT 'Tabla BITACORA ya existe.';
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

PRINT '';
PRINT '========================================================';
PRINT 'Script de BITÁCORA ejecutado exitosamente.';
PRINT '========================================================';
GO
