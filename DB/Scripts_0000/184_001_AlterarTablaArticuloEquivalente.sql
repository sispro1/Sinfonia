ALTER TABLE [dbo].[articulo_equivalente] DROP CONSTRAINT [FK_articulo_equivalente_articulo]
GO

DROP TABLE [dbo].[articulo_equivalente]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[articulo_equivalente](
	[id_articulo_equivalente] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[codigo_barras] [nvarchar](36) NOT NULL,
	[cantidad_venta] [decimal](18,2) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_articulo_equivalente] PRIMARY KEY CLUSTERED 
(
	[id_articulo_equivalente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[articulo_equivalente]  WITH CHECK ADD  CONSTRAINT [FK_articulo_equivalente_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE [dbo].[articulo_equivalente] CHECK CONSTRAINT [FK_articulo_equivalente_articulo]
GO
