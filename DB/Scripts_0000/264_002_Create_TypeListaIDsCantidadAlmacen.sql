/****** Object:  UserDefinedTableType [dbo].[ListaIDsCantidadAlmacen]    Script Date: 03/01/2020 06:20:11 p. m. ******/
--Autor: Israel Flores C.

CREATE TYPE [dbo].[ListaIDsCantidadAlmacen] AS TABLE(
	[id] [int] NULL,
	[cantidad] [decimal](18, 4) NULL,
	[almacen] [int] NULL
)
GO


