SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 27.julio.2019
-- Description:	SP obtener lista de mons con filtros
-- =============================================
CREATE PROCEDURE [dbo].[spObtenerListaEvMonsFiltros]
	@idModulo AS int,
	@idCaja AS int,
	@fInicio AS datetime,
	@fFin AS datetime
AS
BEGIN
	SELECT [id_evmoni]
		  ,em.[id_sucursal]
		  ,[id_caja]
		  ,em.[id_modulo]
		  ,em.[id_nivel_seguridad]
		  ,[intervalo]
		  ,[id_usuario_logueado]
		  ,[fecha_inicio]
		  ,[fecha_fin]
		  ,m.[descripcion]
		  ,ns.[nombre] AS nom_ns
		  ,u.[nombre] AS nom_usu
		  ,(SELECT COUNT(*) FROM evmoni_detalle WHERE id_evmoni = em.id_evmoni) AS num_mons
	  FROM [dbo].[evmoni] em
	  LEFT JOIN [dbo].[modulo] m ON m.[id_modulo] = em.[id_modulo]
	  LEFT JOIN [dbo].[nivel_seguridad] ns ON ns.[id_nivel_seguridad] = em.[id_nivel_seguridad]
	  LEFT JOIN [dbo].[usuario] u ON u.[id_usuario] = em.[id_usuario_logueado]
	  WHERE (em.[id_modulo] = @idModulo OR @idModulo = 0) AND
			(em.[id_caja] = @idCaja OR @idCaja = 0) AND
			em.[fecha_inicio] >= @fInicio AND em.[fecha_fin] <= @fFin
END
