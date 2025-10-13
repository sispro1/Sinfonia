-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla facturacion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[facturacion]
(
	[id_facturacion] [int] IDENTITY(1,1) NOT NULL,
	[id_consolidacion] [int] NULL,
	[folio_fiscal] [nvarchar](40) NULL,
	[fecha_generado] [datetime] NOT NULL,
	[fecha_sellado] [datetime] NULL,
	[fecha_timbrado] [datetime] NULL,
	[fecha_cancelado] [datetime] NULL,
	[fecha_devuelto] [datetime] NULL,
	CONSTRAINT [PK_facturacion] PRIMARY KEY CLUSTERED 
	(
		[id_facturacion] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_facturacion_folio_fiscal] UNIQUE NONCLUSTERED 
	(
		[folio_fiscal] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[facturacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_facturacion_consolidacion] 
	FOREIGN KEY([id_consolidacion])
	REFERENCES [dbo].[consolidacion] ([id_consolidacion])
GO
