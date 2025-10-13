-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-11-25
-- Description:	Cambiar claves de impuestos
-- =============================================

update impuesto set clave_sat = '002' where id_impuesto in(1,2,3)
update impuesto set clave_sat = '003' where id_impuesto in(4,5,6,7)