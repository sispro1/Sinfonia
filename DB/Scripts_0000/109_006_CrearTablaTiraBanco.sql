-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:	Creación tabla tira_banco
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[tira_banco]
(
	[id_tira_banco] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[id_folio_inicial] [int] NOT NULL,
	[folio_inicial] [nvarchar](12) NOT NULL,
	[id_folio_final] [int] NOT NULL,
	[folio_final] [nvarchar](12) NOT NULL,
	[monto_total] [decimal](18,4) NOT NULL,
	[folio_panamericano] [nvarchar](20) NOT NULL,
	[observaciones] [nvarchar](100) NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario_logueado] [int]NOT NULL,
	[id_usuario_autorizo] [int] NOT NULL
	CONSTRAINT [PK_tira_banco] PRIMARY KEY CLUSTERED 
	(
		[id_tira_banco] ASC
	)
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_mov_caja_inicial] 
	FOREIGN KEY([id_folio_inicial])
	REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_mov_caja_final] 
	FOREIGN KEY([id_folio_final])
	REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_usuario_logueado] 
	FOREIGN KEY([id_usuario_logueado])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[tira_banco]  
WITH CHECK 
	ADD  CONSTRAINT [FK_tira_banco_usuario_autorizo] 
	FOREIGN KEY([id_usuario_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO