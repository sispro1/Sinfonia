

/****** Object:  StoredProcedure [dbo].[spCierreReiniciarConsecutivos]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Reiniciar los sequence
-- =============================================
CREATE PROCEDURE [dbo].[spCierreReiniciarConsecutivos]

AS
BEGIN
	alter sequence seq_MCHabilitar restart with 1;
	alter sequence seq_MCCerrar restart with 1;
	alter sequence seq_MCIncremento restart with 1;
	alter sequence seq_MCRetiro restart with 1;
	alter sequence seq_MCGasto restart with 1;
	alter sequence seq_Compra restart with 1;
	alter sequence seq_TransferenciaSucursalEntrada restart with 1;
	alter sequence seq_TransferenciaSucursalSalida restart with 1;
	alter sequence seq_TransferenciaAlmacenEntrada restart with 1;
	alter sequence seq_TransferenciaAlmacenSalida restart with 1;
	alter sequence seq_TransferenciaA restart with 1;
	alter sequence seq_DevolucionCliente restart with 1;
	alter sequence seq_AjusteInventarioEntrada restart with 1;
	alter sequence seq_AjusteInventarioSalida restart with 1;
	alter sequence seq_DevolucionProveedor restart with 1;
	alter sequence seq_ConsumoInterno restart with 1;
	alter sequence seq_Venta restart with 1;
	alter sequence seq_Merma restart with 1;
	alter sequence seq_TransferenciaAutomaticaEnSuperSal restart with 1;
	alter sequence seq_TransferenciaAutomaticaEnSuperEnt restart with 1;
	
END
GO


