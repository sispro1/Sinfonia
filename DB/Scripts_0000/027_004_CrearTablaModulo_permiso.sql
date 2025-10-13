/**Marco Gonzalez**/
GO

/****** Object:  Table [dbo].[modulo_permiso]    Script Date: 24/05/2018 14:50:21 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[modulo_permiso](
	[id_modulo_permiso] [int] IDENTITY(1,1) NOT NULL,
	[id_modulo] [int] NULL,
	[id_permiso] [int] NULL,
 CONSTRAINT [PK_modulo_permiso] PRIMARY KEY CLUSTERED 
(
	[id_modulo_permiso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_modulo_permiso_modulo] FOREIGN KEY([id_modulo])
REFERENCES [dbo].[modulo] ([id_modulo])
GO

ALTER TABLE [dbo].[modulo_permiso] CHECK CONSTRAINT [FK_modulo_permiso_modulo]
GO

ALTER TABLE [dbo].[modulo_permiso]  WITH CHECK ADD  CONSTRAINT [FK_modulo_permiso_permiso] FOREIGN KEY([id_permiso])
REFERENCES [dbo].[permiso] ([id_permiso])
GO

ALTER TABLE [dbo].[modulo_permiso] CHECK CONSTRAINT [FK_modulo_permiso_permiso]
GO


