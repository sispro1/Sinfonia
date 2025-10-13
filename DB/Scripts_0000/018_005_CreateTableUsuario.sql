

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		CAROLINA FRANCO
-- Create date: 17.05.2018
-- Description:	Create Table
-- =============================================
/****** Object:  Table [dbo].[usuario]    Script Date: 17/05/2018 02:51:24 p. m. ******/

CREATE TABLE [dbo].[usuario](
	[id_usuario] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NULL,
	[apellido_paterno] [nvarchar](50) NULL,
	[clave] [nvarchar](50) NOT NULL,
	[contrasena] [nvarchar](50) NOT NULL,
	[id_perfil] [int] NULL,
	[id_sucursal] [int] NULL,
	[id_caja_actual] [int] NULL,
	[fecha_alta] [datetime] NULL,
	[ultima_sesion] [datetime] NULL,
	[activo] [tinyint] NULL,
 CONSTRAINT [PK_usuario] PRIMARY KEY CLUSTERED 
(
	[id_usuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_usuario_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[usuario]  WITH CHECK ADD  CONSTRAINT [FK_usuario_caja] FOREIGN KEY([id_caja_actual])
REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE [dbo].[usuario] CHECK CONSTRAINT [FK_usuario_caja]
GO

ALTER TABLE [dbo].[usuario]  WITH CHECK ADD  CONSTRAINT [FK_usuario_perfil] FOREIGN KEY([id_perfil])
REFERENCES [dbo].[perfil] ([id_perfil])
GO

ALTER TABLE [dbo].[usuario] CHECK CONSTRAINT [FK_usuario_perfil]
GO

ALTER TABLE [dbo].[usuario]  WITH CHECK ADD  CONSTRAINT [FK_usuario_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[usuario] CHECK CONSTRAINT [FK_usuario_sucursal]
GO


