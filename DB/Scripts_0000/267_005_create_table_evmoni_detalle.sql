
-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-07-01
-- Description:	Se crea tabla evidencia_monitoreo_detalle
-- =============================================

CREATE TABLE evmoni_detalle
(
	id_evmoni_detalle int IDENTITY(1,1) NOT NULL,
	id_evmoni int NOT NULL,
	evmoni varbinary(max) NOT NULL,
	fecha_registro datetime NOT NULL,
 CONSTRAINT [PK_evmoni_detalle] PRIMARY KEY CLUSTERED 
(
	[id_evmoni_detalle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[evmoni_detalle]  WITH CHECK ADD  CONSTRAINT [FK_evmoni_detalle_evmoni] FOREIGN KEY([id_evmoni])
REFERENCES [dbo].[evmoni] ([id_evmoni])
GO
