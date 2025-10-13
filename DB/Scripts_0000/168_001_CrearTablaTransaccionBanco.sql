SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[transaccion_banco](
	[id_transaccion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[id_ticket] [int] NULL,
	[folio_ticket] [nvarchar](12) NULL,
	[id_movimiento_caja] [int] NULL,
	[folio_mov_caja] [nvarchar](12) NULL,
	[autorizado] [bit] NOT NULL,
	[id_vale_trans_devolucion] [int] NULL,
	[importe] [decimal](18, 2) NOT NULL,
	[comision] [decimal](18, 2) NOT NULL,
	[banco] [varchar](50) NOT NULL,
	[referencia] [nvarchar](50) NULL,
	[numero_operacion] [nvarchar](50) NULL,
	[numero_autorizacion] [nvarchar](50) NULL,
	[id_usuario] [int] NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
 CONSTRAINT [PK_transaccion] PRIMARY KEY CLUSTERED 
(
	[id_transaccion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO