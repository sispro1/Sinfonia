-- =============================================
-- Author:		Carolina Franco
-- Create date: 02 Septiembre 2018
-- Description:	Creación tabla venta_cancelacion
-- =============================================

/****** Object:  Table [dbo].[venta_cancelacion]    Script Date: 02/09/2018 11:38:21 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[venta_cancelacion](
	[id_venta_cancelacion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[registros] [int] NOT NULL,
	[monto] [decimal](18, 4) NOT NULL,
 CONSTRAINT [PK_venta_cancelacion] PRIMARY KEY CLUSTERED 
(
	[id_venta_cancelacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


ALTER TABLE venta_cancelacion 
ADD CONSTRAINT FK_venta_can_sucursal 
FOREIGN KEY (id_sucursal) REFERENCES sucursal (id_sucursal);

ALTER TABLE venta_cancelacion 
ADD CONSTRAINT FK_venta_can_caja 
FOREIGN KEY (id_caja) REFERENCES caja (id_caja);