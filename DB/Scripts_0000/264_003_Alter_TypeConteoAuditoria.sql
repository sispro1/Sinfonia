/****** Object:  UserDefinedTableType [dbo].[ConteoAuditoria]    Script Date: 03/01/2020 06:21:20 p. m. ******/
--Autor: Israel Flores Cruz

DROP PROCEDURE spValidarArticulosConteoAuditoria

DROP PROCEDURE spGuardaConteoAuditoria

DROP TYPE [dbo].[ConteoAuditoria]
GO

/****** Object:  UserDefinedTableType [dbo].[ConteoAuditoria]    Script Date: 03/01/2020 06:21:20 p. m. ******/
CREATE TYPE [dbo].[ConteoAuditoria] AS TABLE(
	[claveArticulo] [nvarchar](50) NULL,
	[conteoAuditoria] [decimal](18, 2) NULL,
	[almacen] [int] NULL
)
GO


