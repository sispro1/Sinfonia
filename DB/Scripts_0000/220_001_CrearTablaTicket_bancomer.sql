GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-20
-- Description:	Crear tabla ticket_bancomer
-- =============================================
CREATE TABLE [dbo].[ticket_bancomer](
	[id_ticket_bancomer] [int] IDENTITY(1,1) NOT NULL,
	[id_movimiento_almacen] [int] NULL,
	[id_movimiento_caja] [int] NULL,
	[id_vale_dev_trans] [int] NULL,
	[id_transaccion_banco] [int] NULL,
	[nombre_banco] [nvarchar](100) NULL,
	[nombre_comercio] [nvarchar](100) NULL,
	[nombre_cliente] [nvarchar](100) NULL,
	[domicilio_comercio] [nvarchar](250) NULL,
	[no_afiliacion] [nvarchar](8) NULL,
	[terminal] [nvarchar](8) NULL,
	[tipo_transaccion] [nvarchar](50) NULL,
	[vendedor] [nvarchar](100) NULL,
	[no_tarjeta] [nvarchar](50) NULL,
	[tipo_tarjeta] [nvarchar](50) NULL,
	[aprobada] [nvarchar](50) NULL,
	[ticket] [nvarchar](50) NULL,
	[fecha_vencimiento] [nvarchar](20) NULL,
	[importe] [nvarchar](50) NULL,
	[total_a_pagar] [nvarchar](20) NULL,
	[no_autorizacion] [nvarchar](50) NULL,
	[criptograma_chip] [nvarchar](100) NULL,
	[fecha_transaccion] [nvarchar](20) NULL,
	[hora_transaccion] [nvarchar](20) NULL,
	[no_secuencia_tnx] [nvarchar](30) NULL,
	[referencia_financiera] [nvarchar](30) NULL,
	[formato_transaccion] [nvarchar](5) NULL,
	[venta_con_puntos] [bit] NULL,
	[con_chip] [bit] NULL,
	[caja] [nvarchar](30) NULL,
	[aid] [nvarchar](50) NULL,
	[tipo_firma] [int] NULL,
	[fue_aprobada] [bit] NULL,
	[monto_pagado_con_puntos] [nvarchar](20) NULL,
	[saldo_anterior] [nvarchar](20) NULL,
	[saldo_anterior_en_pesos] [nvarchar](20) NULL,
	[puntos_redimidos] [nvarchar](20) NULL,
	[puntos_redimidos_en_pesos] [nvarchar](20) NULL,
	[saldo_actual] [nvarchar](20) NULL,
	[saldo_actual_en_pesos] [nvarchar](20) NULL,
 CONSTRAINT [PK_ticket_bancomer] PRIMARY KEY CLUSTERED 
(
	[id_ticket_bancomer] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[ticket_bancomer]  WITH CHECK ADD  CONSTRAINT [FK_ticket_bancomer_movimiento_almacen] FOREIGN KEY([id_movimiento_almacen])
REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE [dbo].[ticket_bancomer] CHECK CONSTRAINT [FK_ticket_bancomer_movimiento_almacen]
GO

ALTER TABLE [dbo].[ticket_bancomer]  WITH CHECK ADD  CONSTRAINT [FK_ticket_bancomer_movimiento_caja] FOREIGN KEY([id_movimiento_caja])
REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO

ALTER TABLE [dbo].[ticket_bancomer] CHECK CONSTRAINT [FK_ticket_bancomer_movimiento_caja]
GO

ALTER TABLE [dbo].[ticket_bancomer]  WITH CHECK ADD  CONSTRAINT [FK_ticket_bancomer_vale_devolucion_transaccion] FOREIGN KEY([id_vale_dev_trans])
REFERENCES [dbo].[vale_devolucion_transaccion] ([id_vale_devolucion_transaccion])
GO

ALTER TABLE [dbo].[ticket_bancomer] CHECK CONSTRAINT [FK_ticket_bancomer_vale_devolucion_transaccion]
GO

ALTER TABLE [dbo].[ticket_bancomer]  WITH CHECK ADD  CONSTRAINT [FK_ticket_bancomer_transaccion_banco] FOREIGN KEY([id_transaccion_banco])
REFERENCES [dbo].[transaccion_banco] ([id_transaccion])
GO

ALTER TABLE [dbo].[ticket_bancomer] CHECK CONSTRAINT [FK_ticket_bancomer_transaccion_banco]
GO


