-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones tabla forma_pago
-- =============================================

DELETE FROM forma_pago DBCC CHECKIDENT ('forma_pago',RESEED, 0);

ALTER TABLE cliente DROP CONSTRAINT FK_cliente_forma_pago;

ALTER TABLE forma_pago DROP CONSTRAINT UNIQUE_forma_pago_clave;

ALTER TABLE cliente ADD CONSTRAINT FK_cliente_forma_pago FOREIGN KEY (id_forma_pago) REFERENCES forma_pago(id_forma_pago);

ALTER TABLE forma_pago ALTER COLUMN referencia tinyint NOT NULL;
ALTER TABLE forma_pago ALTER COLUMN porcentaje_cargo decimal(4,2) NULL;