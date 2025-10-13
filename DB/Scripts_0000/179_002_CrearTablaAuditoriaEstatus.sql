SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[auditoria_estatus]
(
	[id_auditoria_estatus] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL
	CONSTRAINT [PK_auditoria_estatus] PRIMARY KEY CLUSTERED 
	(
		[id_auditoria_estatus] ASC
	)
) ON [PRIMARY]
GO