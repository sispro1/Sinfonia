-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla bitacora_proveedores
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[REGFACTCOMPRAS](
	[RF_IDREGI] [int] IDENTITY(1,1) NOT NULL,
	[RF_FECREG] [smalldatetime] NULL,
	[RF_RFCPRO] [varchar](20) NULL,
	[RF_FOLFIS] [varchar](36) NULL,
	[RF_IMPORT] [real] NULL,
	[RF_Registrada] [tinyint] NULL
) ON [PRIMARY]

GO

