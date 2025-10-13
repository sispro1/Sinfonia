SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Saul Cruces
-- Create date: 31.agosto.2018
-- Description:	Cambios para nuevo tipo de promocion
-- =============================================

--Agregar columna cantidad a la tabla promocion para Articulo Combinacion
ALTER TABLE [dbo].[promocion] ADD [cantidad] INT NULL

--Permitir nulos en columna cantidad en la tabla promocion_compra
ALTER TABLE [dbo].[promocion_compra] ALTER COLUMN [cantidad] INT NULL

--Agregar Articulo Combinacion a la tabla promocion_tipo
INSERT INTO [dbo].[promocion_tipo]
           ([descripcion]
           ,[fecha_alta]
           ,[activo])
     VALUES
           ('Artículo Combinación'
           ,GETDATE()
           ,1)
GO