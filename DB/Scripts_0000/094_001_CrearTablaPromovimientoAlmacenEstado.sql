-- =============================================
-- Author:		Carlos Negrete
-- Create date: 17 julio 2018
-- Description:	Crear Tabla
-- =============================================
CREATE TABLE [dbo].[promovimiento_almacen_estado](
	[id_promovimiento_almacen_estado] [int] IDENTITY(1,1) NOT NULL,
	[estado] [nvarchar](20) NOT NULL,
 CONSTRAINT [PK_promovimiento_almacen_estado] PRIMARY KEY CLUSTERED 
(
	[id_promovimiento_almacen_estado] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


