SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.abril.2019
-- Description:	Cambiar cantidad de int a decimal
-- =============================================
ALTER TABLE promocion_regalo
  ALTER COLUMN cantidad decimal(18,4)