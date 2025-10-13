-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla movimiento_almacen_tipo
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[movimiento_almacen_tipo]
(
	[id_movimiento_almacen_tipo] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[clave] [nvarchar](2) NOT NULL,
	[es_entrada] [tinyint] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
	CONSTRAINT [PK_movimiento_almacen_tipo] PRIMARY KEY CLUSTERED 
	(
		[id_movimiento_almacen_tipo] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_movimiento_almacen_tipo_nombre] UNIQUE NONCLUSTERED 
	(
		[nombre] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_movimiento_almacen_tipo_clave] UNIQUE NONCLUSTERED 
	(
		[clave] ASC
	)
) ON [PRIMARY]
 

GO

