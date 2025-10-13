SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 10.febrero.2019
-- Description:	Agregar indicador a vale_devolucion_transaccion para saber que ya se reporto en el corte_caja
-- =============================================
ALTER TABLE vale_devolucion_transaccion
ADD id_cierre int

ALTER TABLE vale_devolucion_transaccion
ADD FOREIGN KEY (id_cierre) REFERENCES cierre(id_cierre)