--  =============================================
-- Author:		Carolina Franco
-- Create date: 02 Septiembre 2018
-- Description:	Creando inserci{on de data ofertas_tipo
-- =============================================

SET IDENTITY_INSERT [dbo].[oferta_tipo] ON 

INSERT INTO oferta_tipo (id_oferta_tipo, descripcion, activo) VALUES (1, 'BANDA', 1);
INSERT INTO oferta_tipo (id_oferta_tipo, descripcion, activo) VALUES (2, 'VOLANTE', 1);
INSERT INTO oferta_tipo (id_oferta_tipo, descripcion, activo) VALUES (3, 'ESPECIALES', 1);

SET IDENTITY_INSERT [dbo].[oferta_tipo] OFF