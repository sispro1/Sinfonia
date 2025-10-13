SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 04.junio.2018
-- Description:	Se agrego campo claveSAT
-- =============================================
DELETE impuesto

ALTER TABLE impuesto ADD clave_sat nvarchar(10) NOT NULL