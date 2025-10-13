-- =============================================
-- Author:        Carolina Franco
-- Create date:	  08-oct-2019
-- Description:   Se borra el tipo ListaIDsCantidad por que el tipo estaba mal
--                para poder borrarlo se borran los stores y se agreganen siguientes scripts
-- =============================================

DROP PROCEDURE [dbo].[spActualizarExistenciasAuditoria]
GO

DROP PROCEDURE [dbo].[spValidarYAgregarExistencia]
GO

DROP PROCEDURE [dbo].[spValidarExistencias]
GO

DROP TYPE [dbo].[ListaIDsCantidad]
GO


