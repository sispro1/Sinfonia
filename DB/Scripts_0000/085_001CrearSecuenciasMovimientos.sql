GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Adrián Ramírez
-- Create date: 2018-07-03
-- Description:	Crea la secuencias por tipo de 
--               movimiento
-- =============================================

GO
CREATE SEQUENCE dbo.seq_Test START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_Compra START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_TransferenciaSucursalEntrada START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_TransferenciaSucursalSalida START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_TransferenciaAlmacenEntrada START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_TransferenciaAlmacenSalida START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_TransferenciaA START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_DevolucionCliente START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_AjusteInventarioEntrada START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_AjusteInventarioSalida START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_DevolucionProveedor START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_ConsumoInterno START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_Venta START WITH 1 INCREMENT BY 1
CREATE SEQUENCE dbo.seq_Merma START WITH 1 INCREMENT BY 1
GO

