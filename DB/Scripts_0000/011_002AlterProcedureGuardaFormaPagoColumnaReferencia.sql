

/****** Object:  StoredProcedure [dbo].[spGuardaFormaDePago]    Script Date: 12/05/2018 09:44:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.mayo.2018
-- Description:	Guarda forma de pago y consulta el ID
-- =============================================
ALTER PROCEDURE [dbo].[spGuardaFormaDePago]
	@descripcion as nvarchar(100),
	@referencia as tinyint,
	@daCambio as tinyint,
	@daCambioCualquierFp as tinyint,
	@repetirForma as tinyint,
	@usadaEnPuntoVenta as tinyint,
	@pideBanco as tinyint,
	@esTarjeta as tinyint,
	@esCredito as tinyint,
	@enlaceBanco as tinyint,
	@porcentajeCargo as decimal,
	@claveSAT as nvarchar(100)
AS
BEGIN
	INSERT INTO forma_pago VALUES (@descripcion,
									@referencia,
									@daCambio,
									@daCambioCualquierFp,
									@repetirForma,
									@usadaEnPuntoVenta,
									@pideBanco,
									@esTarjeta,
									@esCredito,
									@enlaceBanco,
									@porcentajeCargo,
									@claveSAT,
									GETDATE(),
									1)
	
	SELECT * FROM forma_pago WHERE descripcion = @descripcion
END
GO


