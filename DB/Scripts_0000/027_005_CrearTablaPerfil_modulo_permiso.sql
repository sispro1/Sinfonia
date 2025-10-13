/**Marco Gonzalez**/



GO

/****** Object:  Table [dbo].[perfil_modulo_permiso]    Script Date: 24/05/2018 14:29:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[perfil_modulo_permiso](
	[id_perf_mod_perm] [int] IDENTITY(1,1) NOT NULL,
	[id_perfil] [int] NOT NULL,
	[id_modulo] [int] NOT NULL,
	[id_permiso] [int] NOT NULL,
	[id_modulo_permiso] [int] NOT NULL,
 CONSTRAINT [PK_perf_mod_perm] PRIMARY KEY CLUSTERED 
(
	[id_perf_mod_perm] ASC,
	[id_perfil] ASC,
	[id_modulo] ASC,
	[id_permiso] ASC,
	[id_modulo_permiso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[perfil_modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_perfil_modulo_permiso_modulo] FOREIGN KEY([id_modulo])
REFERENCES [dbo].[modulo] ([id_modulo])
GO

ALTER TABLE [dbo].[perfil_modulo_permiso] CHECK CONSTRAINT [FK_perfil_modulo_permiso_modulo]
GO

ALTER TABLE [dbo].[perfil_modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_perfil_modulo_permiso_modulo_permiso] FOREIGN KEY([id_modulo_permiso])
REFERENCES [dbo].[modulo_permiso] ([id_modulo_permiso])
GO

ALTER TABLE [dbo].[perfil_modulo_permiso] CHECK CONSTRAINT [FK_perfil_modulo_permiso_modulo_permiso]
GO

ALTER TABLE [dbo].[perfil_modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_perfil_modulo_permiso_perfil] FOREIGN KEY([id_perfil])
REFERENCES [dbo].[perfil] ([id_perfil])
GO

ALTER TABLE [dbo].[perfil_modulo_permiso] CHECK CONSTRAINT [FK_perfil_modulo_permiso_perfil]
GO

ALTER TABLE [dbo].[perfil_modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_perfil_modulo_permiso_permiso] FOREIGN KEY([id_permiso])
REFERENCES [dbo].[permiso] ([id_permiso])
GO

ALTER TABLE [dbo].[perfil_modulo_permiso] CHECK CONSTRAINT [FK_perfil_modulo_permiso_permiso]
GO


