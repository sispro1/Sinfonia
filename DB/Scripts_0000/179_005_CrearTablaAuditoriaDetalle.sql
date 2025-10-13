-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Diciembre 2018
-- Description:	Creación Tabla Auditoria Detalle
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[auditoria_detalle]
(
	[id_auditoria_detalle] [int] IDENTITY(1,1) NOT NULL,
	[id_auditoria] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[ex_actual_inicio] [decimal](18,4) NOT NULL,
	[ex_apartado_inicio] [decimal](18,4) NOT NULL,
	[ex_venta_inicio] [decimal](18,4) NOT NULL,
	[ex_total_inicio] [decimal](18,4) NOT NULL,
	[ex_actual_conteo] [decimal](18,4) NULL,
	[ex_apartado_conteo] [decimal](18,4) NULL,
	[ex_venta_conteo] [decimal](18,4) NULL,
	[ex_total_conteo] [decimal](18,4) NULL,
	[ex_auditoria][decimal](18,4) NULL,
	[diferencia] [decimal](18,4) NULL
	CONSTRAINT [PK_auditoria_detalle] PRIMARY KEY CLUSTERED 
	(
		[id_auditoria_detalle] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[auditoria_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_detalle_auditoria] 
	FOREIGN KEY([id_auditoria])
	REFERENCES [dbo].[auditoria] ([id_auditoria])
GO

ALTER TABLE 
	[dbo].[auditoria_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_detalle_articulo] 
	FOREIGN KEY([id_articulo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO