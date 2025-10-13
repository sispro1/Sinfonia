GO

/****** Object:  Table [dbo].[premio]    Script Date: 26/06/2019 08:29:53 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-06-26
-- Description:	Agrega tabla premio
-- =============================================
CREATE TABLE [dbo].[premio](
	[id_premio] [int] IDENTITY(1,1) NOT NULL,
	[id_dinamica] [int] NOT NULL,
	[id_venta] [int] NOT NULL,
	[cantidad] [decimal](5, 2) NULL,
	[fecha_registro] [datetime] NULL,
 CONSTRAINT [PK_premio] PRIMARY KEY CLUSTERED 
(
	[id_premio] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[premio]  WITH CHECK ADD  CONSTRAINT [FK_premio_dinamica] FOREIGN KEY([id_dinamica])
REFERENCES [dbo].[dinamica] ([id_dinamica])
GO

ALTER TABLE [dbo].[premio] CHECK CONSTRAINT [FK_premio_dinamica]
GO

ALTER TABLE [dbo].[premio]  WITH CHECK ADD  CONSTRAINT [FK_premio_movimiento_almacen] FOREIGN KEY([id_venta])
REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE [dbo].[premio] CHECK CONSTRAINT [FK_premio_movimiento_almacen]
GO


