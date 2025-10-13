-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones tabla unidad_medida
-- =============================================

DELETE FROM unidad_medida DBCC CHECKIDENT ('unidad_medida',RESEED, 0);

	IF EXISTS
    (   SELECT  1
        FROM    sys.columns c
                INNER JOIN sys.types t
                    ON t.system_type_id = c.system_type_id
                    AND t.user_type_id = c.user_type_id
        WHERE   c.name = 'es_unidad_compra'
        AND     c.[object_id] = OBJECT_ID(N'dbo.unidad_medida', 'U')
    )
    BEGIN
        ALTER TABLE dbo.unidad_medida
        DROP COLUMN es_unidad_compra
    END;