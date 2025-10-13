-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-10-29
-- Description:	Crear sequence auditoria entrada y salida
-- =============================================

GO
CREATE SEQUENCE [dbo].[seq_AuditoriaEntrada] 
 AS [bigint]
 START WITH 1
 INCREMENT BY 1
 MINVALUE -9223372036854775808
 MAXVALUE 9223372036854775807
 CACHE 
GO

GO
CREATE SEQUENCE [dbo].[seq_AuditoriaSalida] 
 AS [bigint]
 START WITH 1
 INCREMENT BY 1
 MINVALUE -9223372036854775808
 MAXVALUE 9223372036854775807
 CACHE 
GO