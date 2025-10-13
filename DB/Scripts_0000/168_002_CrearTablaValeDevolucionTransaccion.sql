SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[vale_devolucion_transaccion](
	[id_vale_devolucion_transaccion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[folio] [nvarchar](12) NOT NULL,
	[importe] [decimal](18, 2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario] [int] NOT NULL,
	[aplicado] [bit] NOT NULL,
 CONSTRAINT [PK_vale_devolucion_transaccion] PRIMARY KEY CLUSTERED 
(
	[id_vale_devolucion_transaccion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_caja]
GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_movimiento_almacen] FOREIGN KEY([id_ticket])
REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_movimiento_almacen]
GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_movimiento_caja] FOREIGN KEY([id_movimiento_caja])
REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_movimiento_caja]
GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_sucursal]
GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_usuario] FOREIGN KEY([id_usuario])
REFERENCES [dbo].[usuario] ([id_usuario])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_usuario]
GO
ALTER TABLE [dbo].[transaccion_banco]  WITH CHECK ADD  CONSTRAINT [FK_transaccion_banco_vale_devolucion_transaccion] FOREIGN KEY([id_vale_trans_devolucion])
REFERENCES [dbo].[vale_devolucion_transaccion] ([id_vale_devolucion_transaccion])
GO
ALTER TABLE [dbo].[transaccion_banco] CHECK CONSTRAINT [FK_transaccion_banco_vale_devolucion_transaccion]
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion]  WITH CHECK ADD  CONSTRAINT [FK_vale_devolucion_transaccion_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion] CHECK CONSTRAINT [FK_vale_devolucion_transaccion_caja]
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion]  WITH CHECK ADD  CONSTRAINT [FK_vale_devolucion_transaccion_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion] CHECK CONSTRAINT [FK_vale_devolucion_transaccion_sucursal]
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion]  WITH CHECK ADD  CONSTRAINT [FK_vale_devolucion_transaccion_usuario] FOREIGN KEY([id_usuario])
REFERENCES [dbo].[usuario] ([id_usuario])
GO
ALTER TABLE [dbo].[vale_devolucion_transaccion] CHECK CONSTRAINT [FK_vale_devolucion_transaccion_usuario]
GO