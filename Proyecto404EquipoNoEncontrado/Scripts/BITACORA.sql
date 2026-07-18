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
END
GO
