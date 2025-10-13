-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:	Creación tabla cierre
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[cierre]
(
	[id_cierre] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[id_movimiento_inicial] [int] NOT NULL,
	[id_movimiento_final] [int] NOT NULL,
	[folio_inicial] [nvarchar](12) NOT NULL,
	[folio_final] [nvarchar](12) NOT NULL,
	[monto_entrada_efectivo] [decimal](18,4) NULL,
	[monto_salida_efectivo] [decimal](18,4) NULL,
	[monto_entrada_tarjeta] [decimal](18,4) NULL,
	[monto_devuelto] [decimal](18,4) NULL,
	[monto_vales] [decimal](18,4) NULL,
	[fecha_inicio] [datetime] NOT NULL,
	[fecha_final] [datetime] NOT NULL,
	[fecha_corte] [datetime] NOT NULL,
	[id_usuario_logueado] [int]NOT NULL,
	[id_usuario_autorizo] [int] NOT NULL
	CONSTRAINT [PK_cierre] PRIMARY KEY CLUSTERED 
	(
		[id_cierre] ASC
	)
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO


ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_movimiento_inicial] 
	FOREIGN KEY([id_movimiento_inicial])
	REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO

ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_movimiento_final] 
	FOREIGN KEY([id_movimiento_final])
	REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO


ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_usuario_logueado] 
	FOREIGN KEY([id_usuario_logueado])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[cierre]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cierre_usuario_autorizo] 
	FOREIGN KEY([id_usuario_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO