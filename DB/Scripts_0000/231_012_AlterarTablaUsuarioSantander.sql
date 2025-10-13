DELETE [dbo].[usuario_santander]
GO

DROP TABLE [dbo].[usuario_santander]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[usuario_santander](
	[id_sucursal] [int] NOT NULL,
	[usuario] [varbinary](8000) NOT NULL,
	[contrasena] [varbinary](8000) NOT NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO