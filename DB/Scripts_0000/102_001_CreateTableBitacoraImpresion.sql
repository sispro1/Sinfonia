-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Julio 2018
-- Description:	Creación tabla bitacora_impresion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bitacora_impresion]
(
	[id_bitacora_impresion] [int] IDENTITY(1,1) NOT NULL,
	[id_usuario] [int] NOT NULL,
	[id_modulo] [int] NOT NULL,
	[referencia] [nvarchar](20) NULL,
	[contador] [int] NOT NULL DEFAULT 0,
	[fecha] [datetime] NOT NULL
	CONSTRAINT [PK_bitacora_impresion] PRIMARY KEY CLUSTERED 
	(
		[id_bitacora_impresion] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[bitacora_impresion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_bitacora_impresion_usuario] 
	FOREIGN KEY([id_usuario])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[bitacora_impresion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_bitacora_impresion_modulo] 
	FOREIGN KEY([id_modulo])
	REFERENCES [dbo].[modulo] ([id_modulo])
GO