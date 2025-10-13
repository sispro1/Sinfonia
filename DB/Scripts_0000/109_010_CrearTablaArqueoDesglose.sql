-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Agosto 2018
-- Description:	Creación tabla arqueo_desglose
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[arqueo_desglose]
(
	[id_arqueo_desglose] [int] IDENTITY(1,1) NOT NULL,	
	[id_arqueo] [int] NOT NULL,
	[id_denominacion] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	CONSTRAINT [PK_arqueo_desglose] PRIMARY KEY CLUSTERED 
	(
		[id_arqueo_desglose] ASC
	)
) ON [PRIMARY]

GO

ALTER TABLE 
	[dbo].[arqueo_desglose]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_desglose_arqueo] 
	FOREIGN KEY([id_arqueo])
	REFERENCES [dbo].[arqueo] ([id_arqueo])
GO

ALTER TABLE 
	[dbo].[arqueo_desglose]  
WITH CHECK 
	ADD  CONSTRAINT [FK_arqueo_desglose_denominacion] 
	FOREIGN KEY([id_denominacion])
	REFERENCES [dbo].[denominacion] ([id_denominacion])
GO