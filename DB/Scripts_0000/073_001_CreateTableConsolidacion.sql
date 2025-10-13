-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla consolidacion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[consolidacion]
(
	[id_consolidacion] [int] IDENTITY(1,1) NOT NULL,
	[fecha_registro] [datetime] NOT NULL
	CONSTRAINT [PK_consolidacion] PRIMARY KEY CLUSTERED 
	(
		[id_consolidacion] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

