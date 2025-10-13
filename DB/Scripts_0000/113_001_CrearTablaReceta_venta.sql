-- =============================================
-- Author:        Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:    Creación tabla receta_venta
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[receta_venta]
(
    [id_receta_venta] [int] IDENTITY(1,1) NOT NULL,
    [id_sucursal] [int] NOT NULL,
    [id_movimiento_almacen_detalle] [int] NOT NULL,
    [id_venta] [int] NOT NULL,
    [id_articulo] [int] NOT NULL,
    [folio_receta] [nvarchar](20) NOT NULL,
    [cedula_profesional] [nvarchar](20) NOT NULL,
    [observaciones] [nvarchar](200) NULL,
    [fecha_registro] [datetime] NOT NULL,
    [id_usuario_logueado] [int] NOT NULL
    CONSTRAINT [PK_receta_venta] PRIMARY KEY CLUSTERED 
    (
        [id_receta_venta] ASC,
        [id_movimiento_almacen_detalle] ASC
    )
) ON [PRIMARY]

GO

ALTER TABLE 
    [dbo].[receta_venta]  
WITH CHECK 
    ADD  CONSTRAINT [FK_receta_venta_sucursal] 
    FOREIGN KEY([id_sucursal])
    REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
    [dbo].[receta_venta]  
WITH CHECK 
    ADD  CONSTRAINT [FK_receta_venta_venta] 
    FOREIGN KEY([id_venta])
    REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE 
    [dbo].[receta_venta]  
WITH CHECK 
    ADD  CONSTRAINT [FK_receta_venta_mov_detalle] 
    FOREIGN KEY([id_movimiento_almacen_detalle],[id_venta],[id_articulo])
    REFERENCES [dbo].[movimiento_almacen_detalle] ([id_movimiento_almacen_detalle],[id_movimiento_almacen],[id_articulo])
GO

ALTER TABLE 
    [dbo].[receta_venta]  
WITH CHECK 
    ADD  CONSTRAINT [FK_receta_venta_usuario] 
    FOREIGN KEY([id_usuario_logueado])
    REFERENCES [dbo].[usuario] ([id_usuario])
GO