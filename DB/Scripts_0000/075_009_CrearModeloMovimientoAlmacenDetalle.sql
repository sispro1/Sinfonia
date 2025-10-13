CREATE TYPE [dbo].[MovimientoAlmacenDetalle] AS TABLE 
(
	[idMovimientoAlmacenDetalle] INT NULL,
	[idMovimientoAlmacen] INT NULL,
    [idAlmacen] INT NULL,
    [idArticulo] INT NULL,
    [consecutivo] INT NULL,
    [cantidad] DECIMAL(18,2) NULL,
	[cantidadExistencia] DECIMAL(18,2) NULL,
    [costoUnitario] DECIMAL(18,2) NULL,
    [idUnidadMedida] INT NULL,
    [descuento] DECIMAL(18,2) NULL,
    [importe] DECIMAL(18,2) NULL,
    [entradaArticuloExistencia] INT NULL,
    [salidaArticuloExistencia] INT NULL,
    [entradaArticulo] INT NULL,
    [salidaArticulo] INT NULL,
    [afectaCostoUltimo] TINYINT NULL,
    [afectaCostoPromedio] TINYINT NULL
)
GO
