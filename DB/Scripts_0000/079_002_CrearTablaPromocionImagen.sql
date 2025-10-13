-- =============================================
-- Author:		Carlos Negrete
-- Create date: 29 junio 2018
-- Description:	SP
-- =============================================
CREATE TABLE [dbo].[promocion_imagen](
	[id_promocion_imagen] [int] IDENTITY(1,1) NOT NULL,
	[id_promocion] [int] NOT NULL,
	[imagen] [image] NULL,
	[nombre_imagen] [nvarchar](100) NULL,
 CONSTRAINT [PK_promocion_imagen] PRIMARY KEY CLUSTERED 
(
	[id_promocion_imagen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

ALTER TABLE [dbo].[promocion_imagen]  WITH CHECK ADD  CONSTRAINT [FK_promocion_imagen_promocion] FOREIGN KEY([id_promocion])
REFERENCES [dbo].[promocion] ([id_promocion])
GO

ALTER TABLE [dbo].[promocion_imagen] CHECK CONSTRAINT [FK_promocion_imagen_promocion]
GO


