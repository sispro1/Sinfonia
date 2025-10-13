
-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-07-01
-- Description:	Se crea tabla modulo_nivel_seguridad
-- =============================================

CREATE TABLE modulo_nivel_seguridad
(
  id_nivel_seguridad INT NOT NULL,
  id_modulo INT NOT NULL

  CONSTRAINT PK_modulo_nivel_seguridad PRIMARY KEY NONCLUSTERED (id_nivel_seguridad, id_modulo)
)
GO

ALTER TABLE [dbo].[modulo_nivel_seguridad]  WITH CHECK ADD  CONSTRAINT [FK_modulo_niv_seg_nivel_seguridad] FOREIGN KEY([id_nivel_seguridad])
REFERENCES [dbo].[nivel_seguridad] ([id_nivel_seguridad])
GO

ALTER TABLE [dbo].[modulo_nivel_seguridad]  WITH CHECK ADD  CONSTRAINT [FK_modulo_niv_seg_modulo] FOREIGN KEY([id_modulo])
REFERENCES [dbo].[modulo] ([id_modulo])
GO