SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 05.junio.2018
-- Description:	Quitar campo clave y nombre
-- =============================================
ALTER TABLE precio_agrupador DROP CONSTRAINT UNIQUE_precio_agrupador_clave
ALTER TABLE precio_agrupador DROP COLUMN clave

ALTER TABLE precio_agrupador DROP CONSTRAINT UNIQUE_precio_agrupador_nombre
ALTER TABLE precio_agrupador DROP COLUMN nombre