-- =============================================
-- Author:        Carolina Franco
-- Create date:	  08-oct-2019
-- Description:   Se crea nuevamente el tipo ListaIdsCantidad
--                con el tipo corregido
-- =============================================

CREATE TYPE [dbo].[ListaIDsCantidad] AS TABLE(
	[id] [int] NULL,
	[cantidad] [decimal](18, 4) NULL
)
GO


