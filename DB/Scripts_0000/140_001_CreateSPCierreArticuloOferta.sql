/****** Object:  StoredProcedure [dbo].[spCierreArticuloOferta]    Script Date: 19/09/2018 11:58:34 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de articulo oferta
-- =============================================
CREATE PROCEDURE [dbo].[spCierreArticuloOferta]
	@todas as tinyint
AS
BEGIN
	IF @todas = 1
		delete from articulo_oferta
	ELSE 
		delete from articulo_oferta where fecha_termino < getDate()
END
GO


