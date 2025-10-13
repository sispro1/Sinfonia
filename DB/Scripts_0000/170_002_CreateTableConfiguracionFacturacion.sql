
/****** Object:  Table [dbo].[configuracion_facturacion]    Script Date: 24/11/2018 08:05:01 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[configuracion_facturacion](
	[id_configuracion_facturacion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[rfc] [nvarchar](13) NULL,
	[razon_social] [nvarchar](100) NOT NULL,
	[regimen] [nvarchar](3) NOT NULL,
	[ruta_file_cer] [nvarchar](100) NOT NULL,
	[ruta_file_key] [nvarchar](100) NOT NULL,
	[password_key] [nvarchar](50) NULL,
	[ruta_guardado] [nvarchar](100) NULL,
	[usuario] [nvarchar](50) NULL,
	[contrasena] [nvarchar](50) NULL,
 CONSTRAINT [PK_configuracion_facturacion] PRIMARY KEY CLUSTERED 
(
	[id_configuracion_facturacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[configuracion_facturacion]  WITH CHECK ADD  CONSTRAINT [FK_configuracion_facturacion_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE [dbo].[configuracion_facturacion] CHECK CONSTRAINT [FK_configuracion_facturacion_sucursal]
GO


