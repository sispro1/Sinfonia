-- =============================================
-- Author:		Carolina Franco
-- Create date: 10 Enero 2019
-- Description:	Alteración para la tabla Consolidacion
-- =============================================

-------
--  ALTERS
-------

ALTER TABLE consolidacion ADD id_sucursal INT NOT NULL;
ALTER TABLE consolidacion ADD id_facturacion INT NULL;
ALTER TABLE consolidacion ADD consecutivo INT NOT NULL;
ALTER TABLE consolidacion ADD desde DATETIME NOT NULL;
ALTER TABLE consolidacion ADD hasta DATETIME NOT NULL;
ALTER TABLE consolidacion ADD id_autorizo INT NOT NULL;

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[consolidacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_consolidacion_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[consolidacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_consolidacion_facturacion] 
	FOREIGN KEY([id_facturacion])
	REFERENCES [dbo].[facturacion] ([id_facturacion])
GO

ALTER TABLE 
	[dbo].[consolidacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_consolidacion_usuario] 
	FOREIGN KEY([id_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

