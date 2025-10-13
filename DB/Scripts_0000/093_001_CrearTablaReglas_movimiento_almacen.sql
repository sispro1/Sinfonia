-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla reglas_movimiento_almacen
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[reglas_movimiento_almacen]
(
	[id_reglas_movimiento_almacen] [int] IDENTITY(1,1) NOT NULL,
	[id_movimiento_almacen_tipo] [int] NOT NULL,
	[entrada_articulo] [int] NOT NULL,
	[salida_articulo] [int] NOT NULL,
	[entrada_articulo_existencia] [int] NOT NULL,
	[salida_articulo_existencia] [int] NOT NULL,
	[afecta_costo_ultimo] [bit] NOT NULL,
	[afecta_costo_promedio] [bit] NOT NULL,
	[factor] [smallint] NOT NULL,
	[fecha_registro] [datetime] NOT NULL
	CONSTRAINT [PK_reglas_movimiento_almacen] PRIMARY KEY CLUSTERED 
	(
		[id_reglas_movimiento_almacen] ASC,
		[id_movimiento_almacen_tipo] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[reglas_movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_reglas_movimiento_almacen_movimiento_alamcen_tipo] 
	FOREIGN KEY([id_movimiento_almacen_tipo])
	REFERENCES [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo])
GO
