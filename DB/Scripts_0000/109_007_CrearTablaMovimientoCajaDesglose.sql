-- =============================================
-- Author:        Carolina Franco
-- Create date:     07 Agosto 2018
-- Description:    Creación tabla movimiento_caja_desglose
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[movimiento_caja_desglose]
(
    [id_movimiento_caja_desglose] [int] IDENTITY(1,1) NOT NULL,
    [id_movimiento_caja] [int] NOT NULL,
    [id_denominacion] [int] NOT NULL,
    [cantidad] [int] NOT NULL
    CONSTRAINT [PK_movimiento_caja_desglose] PRIMARY KEY CLUSTERED 
    (
        [id_movimiento_caja_desglose] ASC,
        [id_movimiento_caja] ASC,
        [id_denominacion] ASC
    )
) ON [PRIMARY]

GO

ALTER TABLE 
    [dbo].[movimiento_caja_desglose]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_desglose_mov_caja] 
    FOREIGN KEY([id_movimiento_caja])
    REFERENCES [dbo].[movimiento_caja] ([id_movimiento_caja])
GO

ALTER TABLE 
    [dbo].[movimiento_caja_desglose]  
WITH CHECK 
    ADD  CONSTRAINT [FK_movimiento_caja_desglose_denominacion] 
    FOREIGN KEY([id_denominacion])
    REFERENCES [dbo].[denominacion] ([id_denominacion])
GO