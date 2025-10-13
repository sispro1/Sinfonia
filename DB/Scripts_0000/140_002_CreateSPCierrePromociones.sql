/****** Object:  StoredProcedure [dbo].[spCierrePromociones]    Script Date: 19/09/2018 11:58:34 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de promociones
-- =============================================
CREATE PROCEDURE [dbo].[spCierrePromociones]
	@todas as tinyint
AS
BEGIN
	IF @todas = 1 
	BEGIN
		delete from promocion_regalo
		delete from promocion_compra
		delete from promocion
		END
	ELSE 
	BEGIN
		delete from promocion_regalo where id_promocion in (select id_promocion from promocion where vigencia_fin < getdate());
		delete from promocion_compra where id_promocion in (select id_promocion from promocion where vigencia_fin < getdate());
		delete from promocion where vigencia_fin < getDate();
		END
END
GO


