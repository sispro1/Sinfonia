-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla promocion_aplicacion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion_aplicacion]
(
	[id_promocion_aplicacion] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
	CONSTRAINT [PK_promocion_aplicacion] PRIMARY KEY CLUSTERED 
	(
		[id_promocion_aplicacion] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_promocion_aplicacion_descripcion] UNIQUE NONCLUSTERED 
	(
		[descripcion] ASC
	)
) ON [PRIMARY]
 

GO

