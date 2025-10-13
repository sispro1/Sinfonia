
--=============================================
-- Author:		Aldo Barugola
-- Create date: 2019-01-10
-- Description:	Agregar usuario que facturo
-- =============================================

ALTER TABLE facturacion ADD id_usuario int not null

ALTER TABLE facturacion WITH CHECK ADD CONSTRAINT [FK_facturacion_usuario] FOREIGN KEY (id_usuario)
REFERENCES usuario (id_usuario)

