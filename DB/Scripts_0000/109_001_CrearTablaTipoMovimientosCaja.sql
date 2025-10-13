-- =============================================
-- Author:        Carolina Franco
-- Create date:     07 Agosto 2018
-- Description:    Creación tabla 
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[movimiento_caja_tipo](
    [id_movimiento_caja_tipo] [int] IDENTITY(1,1) NOT NULL,
    [nombre] [nvarchar](20) NOT NULL,
    [es_entrada] [bit] NOT NULL,
    [fecha_registro] [datetime] NOT NULL,
    [activo] [bit] NOT NULL
    CONSTRAINT [PK_movimiento_caja_tipo] PRIMARY KEY CLUSTERED 
    (
        [id_movimiento_caja_tipo] ASC
    )
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
    CONSTRAINT [UNIQUE_movimiento_caja_tipo] UNIQUE NONCLUSTERED 
    (
        [nombre] ASC
    )
) ON [PRIMARY]

GO