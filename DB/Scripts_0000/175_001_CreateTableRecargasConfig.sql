
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-12-06
-- Description:	Crear tabla recargas_config
-- =============================================

/****** Object:  Table [dbo].[recargas_config]    Script Date: 06/12/2018 12:15:22 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[recargas_config](
	id_recargas_config [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[usuario] [nvarchar](50) NOT NULL,
	[contrasena] [nvarchar](50) NOT NULL,
	[url] [nvarchar](100) NOT NULL,
	[default] [tinyint] default 0,
 CONSTRAINT [PK_recargas_config] PRIMARY KEY CLUSTERED 
(
	[id_recargas_config] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[recargas_config]  WITH CHECK ADD  CONSTRAINT [FK_recargas_config_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[recargas_config] CHECK CONSTRAINT [FK_recargas_config_sucursal]
GO


