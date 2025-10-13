

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		CAROLINA FRANCO
-- Create date: 17.05.2018
-- Description:	Create Table
-- =============================================
/****** Object:  Table [dbo].[autorizacion]    Script Date: 17/05/2018 02:53:22 p. m. ******/

CREATE TABLE [dbo].[autorizacion](
	[id_autorizacion] [int] NOT NULL,
	[id_usuario] [int] NOT NULL,
	[id_perfil_autorizo] [int] NULL,
	[id_perf_mod_perm] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[fecha_autorizacion] [datetime] NOT NULL,
 CONSTRAINT [PK_autorizacion] PRIMARY KEY CLUSTERED 
(
	[id_autorizacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[autorizacion]  WITH CHECK ADD  CONSTRAINT [FK_autorizacion_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE [dbo].[autorizacion] CHECK CONSTRAINT [FK_autorizacion_caja]
GO

ALTER TABLE [dbo].[autorizacion]  WITH CHECK ADD  CONSTRAINT [FK_autorizacion_perfil] FOREIGN KEY([id_perfil_autorizo])
REFERENCES [dbo].[perfil] ([id_perfil])
GO

ALTER TABLE [dbo].[autorizacion] CHECK CONSTRAINT [FK_autorizacion_perfil]
GO

ALTER TABLE [dbo].[autorizacion]  WITH CHECK ADD  CONSTRAINT [FK_autorizacion_usuario] FOREIGN KEY([id_usuario])
REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE [dbo].[autorizacion] CHECK CONSTRAINT [FK_autorizacion_usuario]
GO


