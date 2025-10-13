-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Diciembre 2018
-- Description:	Creación tabla TipoAuditoria
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[auditoria_tipo]
(
	[id_auditoria_tipo] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL
	CONSTRAINT [PK_auditoria_tipo] PRIMARY KEY CLUSTERED 
	(
		[id_auditoria_tipo] ASC
	)
) ON [PRIMARY]
GO