-- =============================================
-- Author:        Carolina Franco
-- Create date:     07 Agosto 2018
-- Description:    Creación tabla movimiento_caja
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[movimiento_caja]
(
    [id_movimiento_caja] [int] IDENTITY(1,1) NOT NULL,
    [id_sucursal] [int] NOT NULL,
    [id_caja] [int] NOT NULL,
    [id_forma_pago] [int] NOT NULL,
    [id_movimiento_caja_tipo] [int] NOT NULL,
    [id_movimiento_caja_concepto] [int] NOT NULL,
    [importe_total] [decimal](18,2) NOT NULL,
    [dotacion_inicial] [bit] NOT NULL,
    [folio] [nvarchar](12) NOT NULL,
    [id_tira_banco] [int] NULL, 
    [folio_venta] [nvarchar](10) NULL,
    [id_venta] [int] NULL,
    [id_cierre] [int] NULL,
    [id_consolidación] [int] NULL,
	[referencia] [nvarchar](20) NULL,
	[id_banco] [int] NULL,
    [codigo_autorizacion] [nvarchar](10) NULL,
    [observaciones] [nvarchar](50) NULL,
    [fecha_registro] [datetime] NOT NULL,
    [id_usuario_logueado] [int] NOT NULL,
    [id_usuario_autorizo] [int] NOT NULL
    CONSTRAINT [PK_movimiento_caja] PRIMARY KEY CLUSTERED 
    (
        [id_movimiento_caja] ASC
    )
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
    CONSTRAINT [UNIQUE_movimiento_caja_folio] UNIQUE NONCLUSTERED 
    (
        [folio] ASC
    )
) ON [PRIMARY]

GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_sucursal] 
    FOREIGN KEY([id_sucursal])
    REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_caja] 
    FOREIGN KEY([id_caja])
    REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_forma_pago] 
    FOREIGN KEY([id_forma_pago])
    REFERENCES [dbo].[forma_pago] ([id_forma_pago])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_mov_caja_tipo] 
    FOREIGN KEY([id_movimiento_caja_tipo])
    REFERENCES [dbo].[movimiento_caja_tipo] ([id_movimiento_caja_tipo])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_mov_caja_concepto] 
    FOREIGN KEY([id_movimiento_caja_concepto], [id_movimiento_caja_tipo])
    REFERENCES [dbo].[movimiento_caja_concepto] ([id_movimiento_caja_concepto], [id_movimiento_caja_tipo])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_venta] 
    FOREIGN KEY([id_venta])
    REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_consolidacion] 
    FOREIGN KEY([id_consolidación])
    REFERENCES [dbo].[consolidacion] ([id_consolidacion])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_banco] 
    FOREIGN KEY([id_banco])
    REFERENCES [dbo].[banco] ([id_banco])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_usr_logueado] 
    FOREIGN KEY([id_usuario_logueado])
    REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
    [dbo].[movimiento_caja]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_usr_autorizo] 
    FOREIGN KEY([id_usuario_autorizo])
    REFERENCES [dbo].[usuario] ([id_usuario])
GO