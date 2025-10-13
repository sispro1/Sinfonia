-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-07-01
-- Description:	Se crea tabla huella
-- =============================================

CREATE TABLE usuario_huella(
	id_usuario_huella int IDENTITY(1,1) NOT NULL,
	id_usuario int NOT NULL,
	id_sucursal int NOT NULL,
	huella nvarchar(max) NOT NULL,
	fecha_alta datetime NOT NULL,
	id_usuario_alta int NOT NULL,
	activa bit NOT NULL
 CONSTRAINT [PK_usuario_huella] PRIMARY KEY CLUSTERED 
(
	[id_usuario_huella] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[usuario_huella]  WITH CHECK ADD  CONSTRAINT [FK_usuario_huella_usuario] FOREIGN KEY([id_usuario])
REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE [dbo].[sucursal]  WITH CHECK ADD  CONSTRAINT [FK_usuario_huella_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[usuario_huella]  WITH CHECK ADD  CONSTRAINT [FK_usuario_huella_usuario_alta] FOREIGN KEY([id_usuario_alta])
REFERENCES [dbo].[usuario] ([id_usuario])
GO
