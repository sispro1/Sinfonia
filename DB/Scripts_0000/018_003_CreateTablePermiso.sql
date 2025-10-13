

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		CAROLINA FRANCO
-- Create date: 17.05.2018
-- Description:	Create Table
-- =============================================
/****** Object:  Table [dbo].[permiso]    Script Date: 17/05/2018 02:09:34 p. m. ******/

CREATE TABLE [dbo].[permiso](
	[id_permiso] [int] IDENTITY(1,1) NOT NULL,
	[id_modulo] [int] NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[fecha_alta] [nchar](10) NOT NULL,
 CONSTRAINT [PK_permiso] PRIMARY KEY CLUSTERED 
(
	[id_permiso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_permiso_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[permiso]  WITH CHECK ADD  CONSTRAINT [FK_permiso_modulo] FOREIGN KEY([id_modulo])
REFERENCES [dbo].[modulo] ([id_modulo])
GO

ALTER TABLE [dbo].[permiso] CHECK CONSTRAINT [FK_permiso_modulo]
GO


