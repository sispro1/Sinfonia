
-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-07-01
-- Description:	Se crea tabla nivel_seguridad
-- =============================================

CREATE TABLE nivel_seguridad
(
	id_nivel_seguridad int IDENTITY(1,1) NOT NULL,
	id_sucursal int NOT NULL,
	nombre nvarchar(50) NOT NULL,
	intervalo_toma int NOT NULL,
	fecha_alta datetime NOT NULL,
	fecha_modificacion datetime NOT NULL,
 CONSTRAINT [PK_nivel_seguridad] PRIMARY KEY CLUSTERED 
(
	[id_nivel_seguridad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[nivel_seguridad]  WITH CHECK ADD  CONSTRAINT [FK_nivel_seguridad_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
