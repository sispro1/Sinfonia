-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:	Creación vale_devolucion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[vale_devolucion]
(
	[id_vale_devolucion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[id_devolucion] [int] NOT NULL,
	[folio] [nvarchar](12) NOT NULL, 
	[monto] [decimal](18,4) NOT NULL,
	[aplicado] [bit] NOT NULL,
	[id_cliente] [int] NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario_logueado] [int]NOT NULL,
	[id_usuario_autorizo] [int] NOT NULL
	CONSTRAINT [PK_vale_devolucion] PRIMARY KEY CLUSTERED 
	(
		[id_vale_devolucion] ASC
	)
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_devolucion] 
	FOREIGN KEY([id_devolucion])
	REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_cliente] 
	FOREIGN KEY([id_cliente])
	REFERENCES [dbo].[cliente] ([id_cliente])
GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_usr_logueado] 
	FOREIGN KEY([id_usuario_logueado])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[vale_devolucion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_vale_devolucion_usr_autorizo] 
	FOREIGN KEY([id_usuario_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO