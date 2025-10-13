GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-17
-- Description:	Crea RecetaVentaType
-- =============================================

CREATE TYPE [dbo].[RecetaVentaType] AS TABLE(
	[id_sucursal] [int] NULL,
	[id_movimiento_almacen_detalle] [int] NULL,
	[id_venta] [int] NULL,
	[id_articulo] [int] NULL,
	[folio_receta] [nvarchar](20) NULL,
	[cedula_profesional] [nvarchar](20) NULL,
	[observaciones] [nvarchar](200) NULL,
	[id_usuario_logueado] [int] NULL
)
GO


