-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-10-16
-- Description:	Creacion de la tabla producto recargas
-- =============================================

/****** Object:  Table [dbo].[producto_recargas]    Script Date: 16/10/2018 09:51:57 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[producto_recargas](
	[id_producto_recarga] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](50) NOT NULL,
	[info] [nvarchar](100) NOT NULL,
	[costo] [decimal](18, 4) NOT NULL,
	[monto] [int] NOT NULL,
	[opid] [int] NOT NULL,
	[regex] [nvarchar](50) NOT NULL,
	[sku] [nvarchar](50) NOT NULL,
	[stype] [int] NOT NULL,
	[fecha_registro] [datetime] NOT NULL
) ON [PRIMARY]

GO


