-- =============================================
-- Author:		Carolina Franco
-- Create date: 02 Septiembre 2018
-- Description:	Creando relación entre oferta tipo y artículo oferta
-- =============================================

ALTER TABLE articulo_oferta ADD id_oferta_tipo int NOT NULL;

ALTER TABLE articulo_oferta ADD CONSTRAINT FK_art_oferta_oferta_tipo FOREIGN KEY (id_oferta_tipo) REFERENCES oferta_tipo (id_oferta_tipo);