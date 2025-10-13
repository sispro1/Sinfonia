-- =============================================
-- Author:        Carolina Franco
-- Create date:     07 Agosto 2018
-- Description:    Creación tabla movimiento_caja_concepto
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[movimiento_caja_concepto](
    [id_movimiento_caja_concepto] [int] IDENTITY(1,1) NOT NULL,
    [id_movimiento_caja_tipo] [int] NOT NULL,
    [nombre] [nvarchar](50) NOT NULL,
	[aplicar_a_banco] [bit] NOT NULL,
    [fecha_registro] [datetime] NOT NULL,
    [activo] [bit] NOT NULL
    CONSTRAINT [PK_movimiento_caja_concepto] PRIMARY KEY CLUSTERED 
    (
        [id_movimiento_caja_concepto] ASC,
        [id_movimiento_caja_tipo] ASC
    )
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
    CONSTRAINT [UNIQUE_movimiento_caja_concepto] UNIQUE NONCLUSTERED 
    (
        [nombre] ASC
    )
) ON [PRIMARY]

GO

ALTER TABLE 
    [dbo].[movimiento_caja_concepto]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_concepto_tipo] 
    FOREIGN KEY([id_movimiento_caja_tipo])
    REFERENCES [dbo].[movimiento_caja_tipo] ([id_movimiento_caja_tipo])
GO
