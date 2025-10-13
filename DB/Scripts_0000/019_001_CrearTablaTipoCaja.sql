
-- =============================================
-- Author:        Carolina Franco
-- Create date: 20.mayo.2018
-- Description:    Se crea tabla tipo caja
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tipo_caja](
    [id_tipo_caja] [int] IDENTITY(1,1) NOT NULL,
    [nombre] [nvarchar](50) NOT NULL,
    [fecha_alta] [datetime] NOT NULL,
 CONSTRAINT [PK_tipo_caja] PRIMARY KEY CLUSTERED 
(
    [id_tipo_caja] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_tipo_caja_nombre] UNIQUE NONCLUSTERED 
(
    [id_tipo_caja] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO