GO

/****** Object:  Table [dbo].[dinamica]    Script Date: 26/06/2019 08:28:26 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-06-26
-- Description:	Agrega tabla dinamica
-- =============================================
CREATE TABLE [dbo].[dinamica](
	[id_dinamica] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[inicio_vigencia] [datetime] NULL,
	[fin_vigencia] [datetime] NULL,
	[nombre_premio] [nvarchar](100) NULL,
	[activo] [bit] NULL,
 CONSTRAINT [PK_dinamica] PRIMARY KEY CLUSTERED 
(
	[id_dinamica] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


