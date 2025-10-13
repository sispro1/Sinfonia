-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-03
-- Description:	Volver unico el campo folio panamericano
-- =============================================

alter table tira_banco add constraint [UNIQUE_tira_banco_folio_panamericano] UNIQUE(folio_panamericano)