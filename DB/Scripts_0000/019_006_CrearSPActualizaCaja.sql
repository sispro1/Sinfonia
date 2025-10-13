
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 17.mayo.2018
-- Description:	Actualiza caja y consulta el ID
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaCaja]
	@idAlmacen as int,
	@noCaja as int,
	@enUsoPV as tinyint,
	@activo as tinyint
AS
BEGIN
	UPDATE caja SET id_almacen=@idAlmacen, en_uso_pv=@enUsoPV, activo = @activo
	WHERE no_caja = @noCaja
	
	SELECT * FROM caja WHERE no_caja = @noCaja
END