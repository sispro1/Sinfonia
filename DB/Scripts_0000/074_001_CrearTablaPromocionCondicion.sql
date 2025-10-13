-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla promocion_condicion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion_condicion]
(
	[id_promocion_condicion] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
	CONSTRAINT [PK_promocion_condicion] PRIMARY KEY CLUSTERED 
	(
		[id_promocion_condicion] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_promocion_condicion_descripcion] UNIQUE NONCLUSTERED 
	(
		[descripcion] ASC
	)
) ON [PRIMARY]
 

GO

