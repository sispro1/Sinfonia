SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 01.noviembre.2018
-- Description:	Borrar secuencias
-- =============================================
DECLARE @nombreSecuencia AS sysname
DECLARE @query as nvarchar(max)
DECLARE cSecuencias CURSOR
	FOR SELECT name FROM sys.sequences
OPEN cSecuencias
FETCH NEXT FROM cSecuencias
INTO @nombreSecuencia
WHILE @@FETCH_STATUS = 0
BEGIN
	SET @query = CONCAT('DROP SEQUENCE ', @nombreSecuencia)
	EXEC sp_executesql @Query = @query
	--DROP SEQUENCE @nombreSecuencia
	FETCH NEXT FROM cSecuencias
	INTO @nombreSecuencia
END
CLOSE cSecuencias
DEALLOCATE cSecuencias