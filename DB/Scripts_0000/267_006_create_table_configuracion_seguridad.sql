-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2019-07-27
-- Description:	Se crea tabla configuracion_seguridad
-- =============================================
CREATE TABLE [dbo].[configuracion_seguridad](
	[id_configuracion_seguridad] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NULL,
	[monitoreo_activo] [bit] NULL,
	[forzar_modulos] [bit] NULL,
	[formato_monitoreo] [nvarchar](50) NULL,
	[max_dias_almacenados] [int] NULL,
	[ultima_modificacion] [datetime] NULL,
	[modificado_por] [int] NULL,
 CONSTRAINT [PK_configuracion_seguridad] PRIMARY KEY CLUSTERED 
(
	[id_configuracion_seguridad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[configuracion_seguridad]  WITH CHECK ADD  CONSTRAINT [FK_configuracion_seguridad_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[configuracion_seguridad] CHECK CONSTRAINT [FK_configuracion_seguridad_sucursal]
GO

ALTER TABLE [dbo].[configuracion_seguridad]  WITH CHECK ADD  CONSTRAINT [FK_configuracion_seguridad_usuario] FOREIGN KEY([modificado_por])
REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE [dbo].[configuracion_seguridad] CHECK CONSTRAINT [FK_configuracion_seguridad_usuario]
GO


