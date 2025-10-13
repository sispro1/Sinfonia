/****** Object:  Table [dbo].[recarga]    Script Date: 27/11/2018 10:22:12 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[recarga](
	[id_recarga] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[descripcion_producto] [nvarchar](100) NOT NULL,
	[monto] [decimal](18, 2) NOT NULL,
	[telefono] [nvarchar](50) NOT NULL,
	[id_movimiento_almacen] [int] NULL,
	[folio_ticket] [nvarchar](12) NULL,
	[id_saldo_pago] [int] NULL,
	[id_estatus] [int] NULL,
	[descripcion_estatus] [nvarchar](50) NULL,
	[detalle_estatus] [nvarchar](100) NULL,
	[autorizacion] [nvarchar](50) NULL,
	[fecha] [datetime] NOT NULL,
	[id_usuario] [int] NOT NULL,
 CONSTRAINT [PK_recarga] PRIMARY KEY CLUSTERED 
(
	[id_recarga] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[recarga]  WITH CHECK ADD  CONSTRAINT [FK_recarga_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO
ALTER TABLE [dbo].[recarga] CHECK CONSTRAINT [FK_recarga_caja]
GO
ALTER TABLE [dbo].[recarga]  WITH CHECK ADD  CONSTRAINT [FK_recarga_movimiento_almacen] FOREIGN KEY([id_movimiento_almacen])
REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO
ALTER TABLE [dbo].[recarga] CHECK CONSTRAINT [FK_recarga_movimiento_almacen]
GO
ALTER TABLE [dbo].[recarga]  WITH CHECK ADD  CONSTRAINT [FK_recarga_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[recarga] CHECK CONSTRAINT [FK_recarga_sucursal]
GO
ALTER TABLE [dbo].[recarga]  WITH CHECK ADD  CONSTRAINT [FK_recarga_usuario] FOREIGN KEY([id_usuario])
REFERENCES [dbo].[usuario] ([id_usuario])
GO
ALTER TABLE [dbo].[recarga] CHECK CONSTRAINT [FK_recarga_usuario]
GO