-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Diciembre 2018
-- Description:	Creación Tabla Auditoria
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[auditoria]
(
	[id_auditoria] [int] IDENTITY(1,1) NOT NULL,
	[id_almacen] [int] NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[id_auditoria_tipo] [int] NOT NULL,
	[id_inicio] [int] NOT NULL,
	[fecha_inicio] [datetime] NOT NULL,
	[id_conto] [int] NULL,
	[fecha_conteo] [datetime] NULL,
	[id_aplico] [int] NULL,
	[fecha_aplico] [datetime] NULL,
	[id_auditoria_estatus] [int] NOT NULL
	CONSTRAINT [PK_auditoria] PRIMARY KEY CLUSTERED 
	(
		[id_auditoria] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_almacen] 
	FOREIGN KEY([id_almacen])
	REFERENCES [dbo].[almacen] ([id_almacen])
GO

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_auditoria_tipo] 
	FOREIGN KEY([id_auditoria_tipo])
	REFERENCES [dbo].[auditoria_tipo] ([id_auditoria_tipo])
GO

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_usuario_inicio] 
	FOREIGN KEY([id_inicio])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_usuario_conto] 
	FOREIGN KEY([id_conto])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD  CONSTRAINT [FK_auditoria_usuario_aplico] 
	FOREIGN KEY([id_aplico])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[auditoria]  
WITH CHECK 
	ADD CONSTRAINT [FK_auditoria_auditoria_estatus] 
	FOREIGN KEY([id_auditoria_estatus])
	REFERENCES [dbo].[auditoria_estatus] ([id_auditoria_estatus])
GO