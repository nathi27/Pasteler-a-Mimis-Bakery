USE PROYECTO_404EquipoNoEncontrado;
GO

PRINT '========================================================';
PRINT 'VERIFICACIÓN DE BASE DE DATOS - AVANCE 2';
PRINT '========================================================';
PRINT '';

PRINT '1. Verificando tabla COMERCIOS...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'COMERCIOS')
BEGIN
	SELECT COUNT(*) AS TotalComercios FROM COMERCIOS;
	PRINT '   ✓ Tabla COMERCIOS existe';
END
ELSE
	PRINT '   ✗ FALTA tabla COMERCIOS';

PRINT '';
PRINT '2. Verificando tabla CAJAS...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'CAJAS')
BEGIN
	SELECT COUNT(*) AS TotalCajas FROM CAJAS;
	PRINT '   ✓ Tabla CAJAS existe';
END
ELSE
	PRINT '   ✗ FALTA tabla CAJAS';

PRINT '';
PRINT '3. Verificando tabla SINPE...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SINPE')
BEGIN
	SELECT COUNT(*) AS TotalSINPES FROM SINPE;
	PRINT '   ✓ Tabla SINPE existe';
END
ELSE
	PRINT '   ✗ FALTA tabla SINPE';

PRINT '';
PRINT '4. Verificando tabla BITACORA (Persona 4)...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'BITACORA')
BEGIN
	SELECT COUNT(*) AS TotalEventos FROM BITACORA;
	SELECT TipoDeEvento, COUNT(*) AS Cantidad 
	FROM BITACORA 
	GROUP BY TipoDeEvento;
	PRINT '   ✓ Tabla BITACORA existe';
END
ELSE
	PRINT '   ✗ FALTA tabla BITACORA';

PRINT '';
PRINT '5. Verificando tabla CONFIGURACION_COMERCIO (Persona 1)...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'CONFIGURACION_COMERCIO')
BEGIN
	SELECT COUNT(*) AS TotalConfiguraciones FROM CONFIGURACION_COMERCIO;
	PRINT '   ✓ Tabla CONFIGURACION_COMERCIO existe';
END
ELSE
	PRINT '   ✗ FALTA tabla CONFIGURACION_COMERCIO';

PRINT '';
PRINT '6. Verificando tabla REPORTES_MENSUALES (Persona 2)...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'REPORTES_MENSUALES')
BEGIN
	SELECT COUNT(*) AS TotalReportes FROM REPORTES_MENSUALES;
	PRINT '   ✓ Tabla REPORTES_MENSUALES existe';
END
ELSE
	PRINT '   ✗ FALTA tabla REPORTES_MENSUALES';

PRINT '';
PRINT '7. Verificando tabla USUARIOS (Persona 3)...';
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'USUARIOS')
BEGIN
	SELECT COUNT(*) AS TotalUsuarios FROM USUARIOS;
	PRINT '   ✓ Tabla USUARIOS existe';
END
ELSE
	PRINT '   ✗ FALTA tabla USUARIOS';

PRINT '';
PRINT '========================================================';
PRINT 'RESUMEN DE VERIFICACIÓN';
PRINT '========================================================';

DECLARE @TablasFaltantes INT = 0;

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'COMERCIOS') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CAJAS') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SINPE') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BITACORA') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CONFIGURACION_COMERCIO') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'REPORTES_MENSUALES') SET @TablasFaltantes = @TablasFaltantes + 1;
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'USUARIOS') SET @TablasFaltantes = @TablasFaltantes + 1;

IF @TablasFaltantes = 0
	PRINT 'Estado: ✓ BASE DE DATOS COMPLETA';
ELSE
	PRINT 'Estado: ✗ Faltan ' + CAST(@TablasFaltantes AS VARCHAR) + ' tabla(s)';

PRINT '========================================================';
GO
