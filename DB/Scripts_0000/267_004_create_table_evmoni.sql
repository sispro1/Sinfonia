
-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-07-01
-- Description:	Se crea tabla evidencia_monitoreo
-- =============================================

CREATE TABLE evmoni
(
	id_evmoni int IDENTITY(1,1) NOT NULL,
	id_sucursal int NOT NULL,
	id_caja int NOT NULL,
	id_modulo int NOT NULL,
	id_nivel_seguridad int NOT NULL,
	intervalo int NOT NULL,
	id_usuario_logueado int NOT NULL,
	fecha_inicio datetime NOT NULL,
	fecha_fin datetime NULL,
 CONSTRAINT [PK_evmoni] PRIMARY KEY CLUSTERED 
(
	[id_evmoni] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[evmoni]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[evmoni]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO
ALTER TABLE [dbo].[evmoni]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_modulo] FOREIGN KEY([id_modulo])
REFERENCES [dbo].[modulo] ([id_modulo])
GO
ALTER TABLE [dbo].[evmoni]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_nivel_seguridad] FOREIGN KEY([id_nivel_seguridad])
REFERENCES [dbo].[nivel_seguridad] ([id_nivel_seguridad])
GO
ALTER TABLE [dbo].[evmoni]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_usuario_logueado] FOREIGN KEY([id_usuario_logueado])
REFERENCES [dbo].[usuario] ([id_usuario])
GO


