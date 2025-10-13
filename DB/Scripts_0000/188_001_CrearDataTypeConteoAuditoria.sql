
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-01-28
-- Description: Crea el tipo de tabla ConteoAuditoria
-- =============================================

CREATE TYPE [dbo].[ConteoAuditoria] AS TABLE(
	[claveArticulo] [nvarchar](50) NULL,
	[conteoAuditoria] [decimal](18, 2) NULL
)
GO


