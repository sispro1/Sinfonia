-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:	Creación tabla arqueo
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[arqueo]
(
	[id_arqueo] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[monto_sistema] [decimal](18,4) NOT NULL,
	[monto_real] [decimal](18,4) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario_logueado] [int]NOT NULL,
	[id_usuario_autorizo] [int] NOT NULL
	CONSTRAINT [PK_arqueo] PRIMARY KEY CLUSTERED 
	(
		[id_arqueo] ASC
	)
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[arqueo]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[arqueo]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO


ALTER TABLE 
	[dbo].[arqueo]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_usuario_logueado] 
	FOREIGN KEY([id_usuario_logueado])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[arqueo]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_usuario_autorizo] 
	FOREIGN KEY([id_usuario_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO