-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla articulo_sucursal_mayoreo
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[articulo_sucursal_mayoreo]
(
	[id_articulo_sucursal_mayoreo] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[id_sucursal] [int] NOT NULL,
	CONSTRAINT [PK_art_suc_may] PRIMARY KEY CLUSTERED 
	(
		[id_articulo_sucursal_mayoreo] ASC,
		[id_articulo] ASC,
		[id_sucursal] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[articulo_sucursal_mayoreo]  
WITH CHECK ADD  CONSTRAINT
	[FK_art_suc_may_articulo] FOREIGN KEY([id_articulo])
REFERENCES 
	[dbo].[articulo] ([id_articulo])
GO

ALTER TABLE
	[dbo].[articulo_sucursal_mayoreo]
WITH CHECK ADD CONSTRAINT
	[FK_art_suc_may_sucursal] FOREIGN KEY ([id_sucursal])
REFERENCES
	[dbo].[sucursal] ([id_sucursal])
GO

