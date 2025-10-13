-- =============================================
-- Author:		Carolina Franco
-- Create date: 02 Septiembre 2018
-- Description:	Creación tabla oferta_tipo
-- =============================================

/****** Object:  Table [dbo].[oferta_tipo]    Script Date: 02/09/2018 11:11:09 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[oferta_tipo](
	[id_oferta_tipo] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[activo] [bit] NOT NULL,
 CONSTRAINT [PK_oferta_tipo] PRIMARY KEY CLUSTERED 
(
	[id_oferta_tipo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO