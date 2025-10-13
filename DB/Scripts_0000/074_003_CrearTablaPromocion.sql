-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla promocion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion]
(
	[id_promocion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[id_promocion_tipo] [int] NOT NULL,
	[id_promocion_condicion] [int] NOT NULL,
	[id_promocion_aplicacion] [int] NOT NULL,
	[vigencia_inicio] [datetime] NOT NULL,
	[vigencia_fin] [datetime] NOT NULL,
	[promos_por_venta] [int] NOT NULL,
	[visible_en_pv]	 [tinyint] NOT NULL,
	[acumulable] [tinyint] NOT NULL,
	[limite_sucursal] [int] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[fecha_modificacion] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
	CONSTRAINT [PK_promocion] PRIMARY KEY CLUSTERED
	(
		[id_promocion] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_promocion_clave] UNIQUE NONCLUSTERED 
	(
		[clave] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[promocion]  WITH CHECK ADD  CONSTRAINT [FK_promocion_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[promocion]  WITH CHECK ADD  CONSTRAINT [FK_promocion_promocion_tipo] FOREIGN KEY([id_promocion_tipo])
REFERENCES [dbo].[promocion_tipo] ([id_promocion_tipo])
GO

ALTER TABLE [dbo].[promocion]  WITH CHECK ADD  CONSTRAINT [FK_promocion_promocion_condicion] FOREIGN KEY([id_promocion_condicion])
REFERENCES [dbo].[promocion_condicion] ([id_promocion_condicion])
GO

ALTER TABLE [dbo].[promocion]  WITH CHECK ADD  CONSTRAINT [FK_promocion_promocion_aplicacion] FOREIGN KEY([id_promocion_aplicacion])
REFERENCES [dbo].[promocion_aplicacion] ([id_promocion_aplicacion])
GO

