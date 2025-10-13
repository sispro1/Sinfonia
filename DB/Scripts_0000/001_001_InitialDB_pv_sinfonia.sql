
/****** Object:  Table [dbo].[agrupador_articulo]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[agrupador_articulo](
	[id_agrupador_articulo] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[id_familia] [int] NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[alta] [tinyint] NOT NULL,
 CONSTRAINT [PK_agrupador_articulo] PRIMARY KEY CLUSTERED 
(
	[id_agrupador_articulo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_agrupador_articulo_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[almacen]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[almacen](
	[id_almacen] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[clave] [nvarchar](5) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[es_mayoreo] [tinyint] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_almacen] PRIMARY KEY CLUSTERED 
(
	[id_almacen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_almacen_clave] UNIQUE NONCLUSTERED 
(
	[id_almacen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo](
	[id_articulo] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[codigo_barras] [nvarchar](36) NOT NULL,
	[clave_sat] [nvarchar](8) NULL,
	[id_agrupador_articulo] [int] NULL,
	[id_linea_negocio] [int] NOT NULL,
	[id_subcategoria] [int] NOT NULL,
	[id_marca] [int] NOT NULL,
	[id_submarca] [int] NULL,
	[desc_super] [nvarchar](100) NOT NULL,
	[desc_mayoreo] [nvarchar](100) NOT NULL,
	[tipo] [nvarchar](15) NULL,
	[id_unidad_compra] [int] NOT NULL,
	[id_unidad_venta] [int] NOT NULL,
	[relacion_compra] [decimal](12, 4) NOT NULL,
	[relacion_venta] [decimal](12, 4) NOT NULL,
	[es_inventariable] [tinyint] NOT NULL,
	[id_iva_compra] [int] NOT NULL,
	[id_iva_venta] [int] NOT NULL,
	[id_ieps_compra] [int] NULL,
	[id_ieps_venta] [int] NULL,
	[costo_ultimo] [decimal](18, 4) NOT NULL,
	[costo_promedio] [decimal](18, 4) NULL,
	[fecha_alta] [datetime] NOT NULL,
	[fecha_ultima_modificacion] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
	[id_articulo_adicionales] [int] NULL,
 CONSTRAINT [PK_articulo] PRIMARY KEY CLUSTERED 
(
	[id_articulo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_articulo_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_articulo_codigo_barras] UNIQUE NONCLUSTERED 
(
	[codigo_barras] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_adicionales]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_adicionales](
	[id_articulo_adicionales] [int] IDENTITY(1,1) NOT NULL,
	[vende_sin_existencia] [tinyint] NOT NULL,
	[cm_super_ancho] [int] NOT NULL,
	[cm_super_alto] [int] NOT NULL,
	[cm_super_largo] [int] NOT NULL,
	[cm_super_peso] [int] NOT NULL,
	[cm_mayoreo_ancho] [int] NOT NULL,
	[cm_mayoreo_alto] [int] NOT NULL,
	[cm_mayoreo_largo] [int] NOT NULL,
	[cm_mayoreo_peso] [int] NOT NULL,
	[pide_receta] [tinyint] NOT NULL,
	[obsoleto] [tinyint] NOT NULL,
	[sobre_pedido] [tinyint] NOT NULL,
	[descontinuado] [tinyint] NOT NULL,
	[margen_precio_sugerido] [decimal](18, 2) NOT NULL,
 CONSTRAINT [PK_articulo_adicionales] PRIMARY KEY CLUSTERED 
(
	[id_articulo_adicionales] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_equivalente]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_equivalente](
	[id_articulo_equivalente] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[codigo_barras] [nvarchar](36) NOT NULL,
	[a_unidad_compra] [tinyint] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_articulo_equivalente] PRIMARY KEY CLUSTERED 
(
	[id_articulo_equivalente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_existencia]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_existencia](
	[id_articulo_existencia] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[total_entradas] [int] NOT NULL,
	[total_salidas] [int] NOT NULL,
	[existencia_actual] [decimal](18, 4) NULL,
	[existencia_apartado] [decimal](18, 4) NULL,
	[existencia_venta] [decimal](18, 4) NULL,
	[costo_promedio] [decimal](18, 4) NULL,
	[costo_ultimo] [decimal](18, 4) NULL,
	[ubicacion] [nvarchar](10) NULL,
	[stock_minimo] [decimal](18, 4) NOT NULL,
	[stock_maximo] [decimal](18, 4) NOT NULL,
	[fecha_ultima_compra] [datetime] NULL,
	[fecha_ultima_venta] [datetime] NULL,
 CONSTRAINT [PK_articulo_existencia_adicionales] PRIMARY KEY CLUSTERED 
(
	[id_articulo_existencia] ASC,
	[id_articulo] ASC,
	[id_almacen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_oferta]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_oferta](
	[id_articulo_oferta] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NULL,
	[no_orden] [int] NULL,
	[margen_utilidad] [decimal](18, 2) NULL,
	[precio_venta] [decimal](18, 4) NULL,
	[cantidad] [int] NULL,
	[utilidad] [decimal](18, 2) NULL,
	[fecha_inicio] [datetime] NULL,
	[fecha_termino] [datetime] NULL,
	[fecha_modificacion] [datetime] NULL,
	[fecha_alta] [datetime] NULL,
 CONSTRAINT [PK_articulo_oferta] PRIMARY KEY CLUSTERED 
(
	[id_articulo_oferta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_precio]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_precio](
	[id_articulo_precio] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[no_orden] [int] NOT NULL,
	[margen_utilidad] [decimal](18, 2) NOT NULL,
	[precio_venta] [decimal](18, 4) NOT NULL,
	[cantidad] [int] NOT NULL,
	[utilidad] [decimal](18, 2) NOT NULL,
	[fecha_modificacion] [datetime] NULL,
	[fecha_alta] [datetime] NOT NULL,
 CONSTRAINT [PK_articulo_precio] PRIMARY KEY CLUSTERED 
(
	[id_articulo_precio] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[articulo_proveedor]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[articulo_proveedor](
	[id_articulo_proveedor] [int] IDENTITY(1,1) NOT NULL,
	[id_articulo] [int] NOT NULL,
	[id_proveedor] [int] NOT NULL,
	[prioridad] [int] NOT NULL,
	[costo] [decimal](18, 2) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
 CONSTRAINT [PK_articulo_proveedor] PRIMARY KEY CLUSTERED 
(
	[id_articulo_proveedor] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[banco]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[banco](
	[id_banco] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[en_punto_venta] [tinyint] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_banco] PRIMARY KEY CLUSTERED 
(
	[id_banco] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_banco_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[caja]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[caja](
	[id_caja] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[no_caja] [int] NOT NULL,
	[nombre] [nvarchar](15) NOT NULL,
	[habilitada] [tinyint] NOT NULL,
	[en_uso_pv] [tinyint] NOT NULL,
	[folio_retiro_actual] [int] NOT NULL,
	[folio_corte_actual] [int] NOT NULL,
	[folio_ticket_actual] [int] NOT NULL,
	[folio_factura_actual] [int] NOT NULL,
	[folio_cotizacion_actual] [int] NOT NULL,
	[folio_dev_cli_actual] [int] NOT NULL,
	[folio_compra_actual] [int] NOT NULL,
	[folio_dev_prov_actual] [int] NOT NULL,
	[folio_aju_ent_actual] [int] NOT NULL,
	[folio_aju_sal_actual] [int] NOT NULL,
	[folio_trans_ent_actual] [int] NOT NULL,
	[folio_trans_sal_actual] [int] NOT NULL,
	[folio_trans_alm_ent_actual] [int] NOT NULL,
	[folio_trans_alm_sal_actual] [int] NOT NULL,
	[folio_cons_int_actual] [int] NOT NULL,
	[folio_gastos_actual] [int] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[ultimo_acceso] [datetime] NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_caja] PRIMARY KEY CLUSTERED 
(
	[id_caja] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_caja_no_caja] UNIQUE NONCLUSTERED 
(
	[no_caja] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_caja_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[categoria]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[categoria](
	[id_categoria] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_categoria] PRIMARY KEY CLUSTERED 
(
	[id_categoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_categoria_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_categoria_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[cliente]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[cliente](
	[id_cliente] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[observaciones] [nvarchar](255) NULL,
	[id_forma_pago] [int] NULL,
	[telefono1] [nvarchar](20) NULL,
	[telefono2] [nvarchar](20) NULL,
	[puntos_acumulados] [int] NULL,
	[puntos_cobrados] [int] NULL,
	[saldo_favor] [decimal](18, 2) NULL,
	[ultima_compra] [datetime] NULL,
	[fecha_alta] [datetime] NOT NULL,
	[id_datos_facturacion] [int] NULL,
 CONSTRAINT [PK_cliente] PRIMARY KEY CLUSTERED 
(
	[id_cliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[colonia]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[colonia](
	[id_colonia] [int] IDENTITY(1,1) NOT NULL,
	[id_cp] [int] NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[clave_sat] [nvarchar](5) NOT NULL,
 CONSTRAINT [PK_colonia] PRIMARY KEY CLUSTERED 
(
	[id_colonia] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_colonia_clave_sat] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[cp]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[cp](
	[id_cp] [int] IDENTITY(1,1) NOT NULL,
	[id_estado] [int] NOT NULL,
	[id_municipio] [int] NOT NULL,
	[nombre] [nchar](10) NOT NULL,
	[clave_sat] [nvarchar](5) NOT NULL,
 CONSTRAINT [PK_cp] PRIMARY KEY CLUSTERED 
(
	[id_cp] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_cp_clave_sat] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[datos_facturacion]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[datos_facturacion](
	[id_datos_facturacion] [int] IDENTITY(1,1) NOT NULL,
	[rfc] [nvarchar](13) NOT NULL,
	[razon_social] [nvarchar](100) NOT NULL,
	[id_uso_cfdi] [int] NULL,
	[calle] [nvarchar](20) NOT NULL,
	[no_exterior] [int] NOT NULL,
	[no_interior] [int] NULL,
	[id_cp] [int] NOT NULL,
	[id_estado] [int] NOT NULL,
	[id_municipio] [int] NOT NULL,
	[id_colonia] [int] NOT NULL,
	[email] [nvarchar](200) NULL,
 CONSTRAINT [PK_datos_facturacion] PRIMARY KEY CLUSTERED 
(
	[id_datos_facturacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_datos_facturacion_rfc] UNIQUE NONCLUSTERED 
(
	[rfc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[denominacion]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[denominacion](
	[id_denominacion] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[monto] [int] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_denominacion] PRIMARY KEY CLUSTERED 
(
	[id_denominacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_denominacion_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_denominacion_monto] UNIQUE NONCLUSTERED 
(
	[monto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[estado]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[estado](
	[id_estado] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[abreviacion] [nvarchar](5) NOT NULL,
	[clave_sat] [nvarchar](3) NOT NULL,
 CONSTRAINT [PK_estado] PRIMARY KEY CLUSTERED 
(
	[id_estado] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_estado_clave] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_estado_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[familia]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[familia](
	[id_familia] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_familia] PRIMARY KEY CLUSTERED 
(
	[id_familia] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_familia_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_familia_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[forma_pago]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[forma_pago](
	[id_forma_pago] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[referencia] [nvarchar](50) NOT NULL,
	[da_cambio] [tinyint] NOT NULL,
	[da_cambio_cualquier_fp] [tinyint] NOT NULL,
	[repetir_forma] [tinyint] NOT NULL,
	[usada_en_punto_venta] [tinyint] NOT NULL,
	[pide_banco] [tinyint] NOT NULL,
	[es_tarjeta] [tinyint] NOT NULL,
	[es_credito] [tinyint] NOT NULL,
	[enlace_banco] [tinyint] NOT NULL,
	[porcentaje_cargo] [decimal](2, 2) NULL,
	[clave_sat] [nvarchar](10) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_forma_pago] PRIMARY KEY CLUSTERED 
(
	[id_forma_pago] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_forma_pago_clave] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_forma_pago_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[impuesto]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[impuesto](
	[id_impuesto] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[tasa] [decimal](3, 2) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_impuesto] PRIMARY KEY CLUSTERED 
(
	[id_impuesto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[linea_negocio]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[linea_negocio](
	[id_linea_negocio] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_linea_negocio] PRIMARY KEY CLUSTERED 
(
	[id_linea_negocio] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_linea_negocio_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_linea_negocio_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[marca]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[marca](
	[id_marca] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_marca] PRIMARY KEY CLUSTERED 
(
	[id_marca] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_marca_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_marca_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[municipio]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[municipio](
	[id_municipio] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varbinary](50) NOT NULL,
	[id_estado] [int] NOT NULL,
	[clave_sat] [nvarchar](3) NOT NULL,
 CONSTRAINT [PK_municipio] PRIMARY KEY CLUSTERED 
(
	[id_municipio] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_municipio_clave] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_municipio_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[precio_agrupador]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[precio_agrupador](
	[id_precio_agrupador] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[nivel_precio] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[fecha_atla] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_precio_agrupador] PRIMARY KEY CLUSTERED 
(
	[id_precio_agrupador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_precio_agrupador_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_precio_agrupador_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[proveedor]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[proveedor](
	[id_proveedor] [int] IDENTITY(1,1) NOT NULL,
	[clave] [nvarchar](6) NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[id_datos_facturacion] [int] NULL,
	[telefono] [nvarchar](18) NULL,
	[gerente_ventas] [nvarchar](50) NULL,
	[gerente_ventas_tel] [nvarchar](15) NULL,
	[responsable_trafico] [nvarchar](50) NULL,
	[responsable_trafico_tel] [nvarchar](15) NULL,
	[representante_ventas] [nvarchar](50) NULL,
	[responsable_ventas] [nvarchar](15) NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_proveedor] PRIMARY KEY CLUSTERED 
(
	[id_proveedor] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_proveedor_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[subcategoria]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[subcategoria](
	[id_subcategoria] [int] IDENTITY(1,1) NOT NULL,
	[id_categoria] [int] NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_subcategoria] PRIMARY KEY CLUSTERED 
(
	[id_subcategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_subcategoria_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_subcategoria_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[submarca]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[submarca](
	[id_submarca] [int] IDENTITY(1,1) NOT NULL,
	[id_marca] [int] NOT NULL,
	[clave] [nvarchar](10) NOT NULL,
	[descripcion] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_submarca] PRIMARY KEY CLUSTERED 
(
	[id_submarca] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_submarca_clave] UNIQUE NONCLUSTERED 
(
	[clave] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_submarca_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[sucursal]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[sucursal](
	[id_sucursal] [int] IDENTITY(1,1) NOT NULL,
	[clave_sucursal] [nvarchar](5) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[id_zona] [int] NOT NULL,
	[direccion_ip] [nvarchar](50) NOT NULL,
	[nombre_bd] [nvarchar](50) NOT NULL,
	[usuario_bd] [nvarchar](50) NOT NULL,
	[contrasena] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_sucursal] PRIMARY KEY CLUSTERED 
(
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_sucursal_clave] UNIQUE NONCLUSTERED 
(
	[clave_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_sucursal_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[unidad_medida]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[unidad_medida](
	[id_unidad_medida] [int] IDENTITY(1,1) NOT NULL,
	[descripcion] [nvarchar](20) NOT NULL,
	[pesable] [tinyint] NOT NULL,
	[clave_sat] [nvarchar](5) NOT NULL,
	[es_unidad_compra] [tinyint] NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_unidad_medida] PRIMARY KEY CLUSTERED 
(
	[id_unidad_medida] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_unidad_medida_clave] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_unidad_medida_descripcion] UNIQUE NONCLUSTERED 
(
	[descripcion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[uso_cfdi]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[uso_cfdi](
	[id_uso_cfdi] [int] IDENTITY(1,1) NOT NULL,
	[clave_sat] [nvarchar](5) NOT NULL,
	[descripcion] [nvarchar](100) NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_uso_cfdi] PRIMARY KEY CLUSTERED 
(
	[id_uso_cfdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_uso_cfdi_clave] UNIQUE NONCLUSTERED 
(
	[clave_sat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[variable_config]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[variable_config](
	[id_variable] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[valor] [nvarchar](50) NOT NULL,
	[tipo] [nvarchar](10) NOT NULL,
 CONSTRAINT [PK_variable_config] PRIMARY KEY CLUSTERED 
(
	[id_variable] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[zona]    Script Date: 05/05/2018 09:08:15 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[zona](
	[id_zona] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](50) NOT NULL,
	[fecha_alta] [datetime] NOT NULL,
	[activo] [tinyint] NOT NULL,
 CONSTRAINT [PK_zona] PRIMARY KEY CLUSTERED 
(
	[id_zona] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNIQUE_zona_nombre] UNIQUE NONCLUSTERED 
(
	[nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_vende_sin_existencia]  DEFAULT ((0)) FOR [vende_sin_existencia]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_super_ancho]  DEFAULT ((0)) FOR [cm_super_ancho]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_super_alto]  DEFAULT ((0)) FOR [cm_super_alto]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_super_largo]  DEFAULT ((0)) FOR [cm_super_largo]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_super_peso]  DEFAULT ((0)) FOR [cm_super_peso]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_mayoreo_ancho]  DEFAULT ((0)) FOR [cm_mayoreo_ancho]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_mayoreo_alto]  DEFAULT ((0)) FOR [cm_mayoreo_alto]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_mayoreo_largo]  DEFAULT ((0)) FOR [cm_mayoreo_largo]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_cm_mayoreo_peso]  DEFAULT ((0)) FOR [cm_mayoreo_peso]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_pide_receta]  DEFAULT ((0)) FOR [pide_receta]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_obsoleto]  DEFAULT ((0)) FOR [obsoleto]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_sobre_pedido]  DEFAULT ((0)) FOR [sobre_pedido]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_descontinuado]  DEFAULT ((0)) FOR [descontinuado]
GO
ALTER TABLE [dbo].[articulo_adicionales] ADD  CONSTRAINT [DF_articulo_adicionales_margen_precio_sugerido]  DEFAULT ((20.0)) FOR [margen_precio_sugerido]
GO
ALTER TABLE [dbo].[articulo_existencia] ADD  CONSTRAINT [DF_articulo_existencia_total_entradas]  DEFAULT ((0)) FOR [total_entradas]
GO
ALTER TABLE [dbo].[articulo_existencia] ADD  CONSTRAINT [DF_articulo_existencia_total_salidas]  DEFAULT ((0)) FOR [total_salidas]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dia_retiro_actual]  DEFAULT ((0)) FOR [folio_retiro_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_corte_actual]  DEFAULT ((0)) FOR [folio_corte_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_ticket_actual]  DEFAULT ((0)) FOR [folio_ticket_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_factura_actual]  DEFAULT ((0)) FOR [folio_factura_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_cotizacion_actual]  DEFAULT ((0)) FOR [folio_cotizacion_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dev_cli_actual]  DEFAULT ((0)) FOR [folio_dev_cli_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_compra_actual]  DEFAULT ((0)) FOR [folio_compra_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dev_prov_actual]  DEFAULT ((0)) FOR [folio_dev_prov_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_aju_ent_actual]  DEFAULT ((0)) FOR [folio_aju_ent_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_aju_sal_actual]  DEFAULT ((0)) FOR [folio_aju_sal_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_ent_actual]  DEFAULT ((0)) FOR [folio_trans_ent_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_sal_actual]  DEFAULT ((0)) FOR [folio_trans_sal_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_inter_ent_actual]  DEFAULT ((0)) FOR [folio_trans_alm_ent_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_inter_sal_actual]  DEFAULT ((0)) FOR [folio_trans_alm_sal_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_cons_int_actual]  DEFAULT ((0)) FOR [folio_cons_int_actual]
GO
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_gastos_actual]  DEFAULT ((0)) FOR [folio_gastos_actual]
GO
ALTER TABLE [dbo].[forma_pago] ADD  CONSTRAINT [DF_forma_pago_da_cambio]  DEFAULT ((0)) FOR [da_cambio]
GO
ALTER TABLE [dbo].[forma_pago] ADD  CONSTRAINT [DF_forma_pago_da_cambio_cualquier_fp]  DEFAULT ((0)) FOR [da_cambio_cualquier_fp]
GO
ALTER TABLE [dbo].[forma_pago] ADD  CONSTRAINT [DF_forma_pago_usada_en_punto_venta]  DEFAULT ((0)) FOR [usada_en_punto_venta]
GO
ALTER TABLE [dbo].[forma_pago] ADD  CONSTRAINT [DF_forma_pago_pide_banco]  DEFAULT ((0)) FOR [pide_banco]
GO
ALTER TABLE [dbo].[forma_pago] ADD  CONSTRAINT [DF_forma_pago_es_credito]  DEFAULT ((0)) FOR [es_credito]
GO
ALTER TABLE [dbo].[agrupador_articulo]  WITH CHECK ADD  CONSTRAINT [FK_agrupador_articulo-familia] FOREIGN KEY([id_familia])
REFERENCES [dbo].[familia] ([id_familia])
GO
ALTER TABLE [dbo].[agrupador_articulo] CHECK CONSTRAINT [FK_agrupador_articulo-familia]
GO
ALTER TABLE [dbo].[almacen]  WITH CHECK ADD  CONSTRAINT [FK_almacen_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[almacen] CHECK CONSTRAINT [FK_almacen_sucursal]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_agrupador_articulo] FOREIGN KEY([id_agrupador_articulo])
REFERENCES [dbo].[agrupador_articulo] ([id_agrupador_articulo])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_agrupador_articulo]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_articulo_adicionales] FOREIGN KEY([id_agrupador_articulo])
REFERENCES [dbo].[articulo_adicionales] ([id_articulo_adicionales])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_articulo_adicionales]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_compra_unidad_medida] FOREIGN KEY([id_unidad_compra])
REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_compra_unidad_medida]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_ieps_compra_impuesto] FOREIGN KEY([id_ieps_compra])
REFERENCES [dbo].[impuesto] ([id_impuesto])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_ieps_compra_impuesto]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_ieps_venta_impuesto] FOREIGN KEY([id_ieps_venta])
REFERENCES [dbo].[impuesto] ([id_impuesto])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_ieps_venta_impuesto]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_iva_compra_impuesto] FOREIGN KEY([id_iva_compra])
REFERENCES [dbo].[impuesto] ([id_impuesto])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_iva_compra_impuesto]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_iva_venta_impuesto] FOREIGN KEY([id_iva_venta])
REFERENCES [dbo].[impuesto] ([id_impuesto])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_iva_venta_impuesto]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_linea_negocio] FOREIGN KEY([id_linea_negocio])
REFERENCES [dbo].[linea_negocio] ([id_linea_negocio])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_linea_negocio]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_marca] FOREIGN KEY([id_marca])
REFERENCES [dbo].[marca] ([id_marca])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_marca]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_subcategoria] FOREIGN KEY([id_subcategoria])
REFERENCES [dbo].[subcategoria] ([id_subcategoria])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_subcategoria]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_submarca] FOREIGN KEY([id_submarca])
REFERENCES [dbo].[submarca] ([id_submarca])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_submarca]
GO
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_venta_unidad_medida] FOREIGN KEY([id_unidad_venta])
REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO
ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_venta_unidad_medida]
GO
ALTER TABLE [dbo].[articulo_equivalente]  WITH CHECK ADD  CONSTRAINT [FK_articulo_equivalente_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO
ALTER TABLE [dbo].[articulo_equivalente] CHECK CONSTRAINT [FK_articulo_equivalente_articulo]
GO
ALTER TABLE [dbo].[articulo_existencia]  WITH CHECK ADD  CONSTRAINT [FK_articulo_existencia_almacen] FOREIGN KEY([id_almacen])
REFERENCES [dbo].[almacen] ([id_almacen])
GO
ALTER TABLE [dbo].[articulo_existencia] CHECK CONSTRAINT [FK_articulo_existencia_almacen]
GO
ALTER TABLE [dbo].[articulo_existencia]  WITH CHECK ADD  CONSTRAINT [FK_articulo_existencia_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO
ALTER TABLE [dbo].[articulo_existencia] CHECK CONSTRAINT [FK_articulo_existencia_articulo]
GO
ALTER TABLE [dbo].[articulo_oferta]  WITH CHECK ADD  CONSTRAINT [FK_articulo_oferta_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO
ALTER TABLE [dbo].[articulo_oferta] CHECK CONSTRAINT [FK_articulo_oferta_articulo]
GO
ALTER TABLE [dbo].[articulo_precio]  WITH CHECK ADD  CONSTRAINT [FK_articulo_precio_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO
ALTER TABLE [dbo].[articulo_precio] CHECK CONSTRAINT [FK_articulo_precio_articulo]
GO
ALTER TABLE [dbo].[articulo_proveedor]  WITH CHECK ADD  CONSTRAINT [FK_articulo_proveedor_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO
ALTER TABLE [dbo].[articulo_proveedor] CHECK CONSTRAINT [FK_articulo_proveedor_articulo]
GO
ALTER TABLE [dbo].[articulo_proveedor]  WITH CHECK ADD  CONSTRAINT [FK_articulo_proveedor_proveedor] FOREIGN KEY([id_proveedor])
REFERENCES [dbo].[proveedor] ([id_proveedor])
GO
ALTER TABLE [dbo].[articulo_proveedor] CHECK CONSTRAINT [FK_articulo_proveedor_proveedor]
GO
ALTER TABLE [dbo].[caja]  WITH CHECK ADD  CONSTRAINT [FK_caja_almacen] FOREIGN KEY([id_almacen])
REFERENCES [dbo].[almacen] ([id_almacen])
GO
ALTER TABLE [dbo].[caja] CHECK CONSTRAINT [FK_caja_almacen]
GO
ALTER TABLE [dbo].[caja]  WITH CHECK ADD  CONSTRAINT [FK_caja_sucursal] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[caja] CHECK CONSTRAINT [FK_caja_sucursal]
GO
ALTER TABLE [dbo].[cliente]  WITH CHECK ADD  CONSTRAINT [FK_cliente_datos_facturacion] FOREIGN KEY([id_datos_facturacion])
REFERENCES [dbo].[datos_facturacion] ([id_datos_facturacion])
GO
ALTER TABLE [dbo].[cliente] CHECK CONSTRAINT [FK_cliente_datos_facturacion]
GO
ALTER TABLE [dbo].[cliente]  WITH CHECK ADD  CONSTRAINT [FK_cliente_forma_pago] FOREIGN KEY([id_forma_pago])
REFERENCES [dbo].[forma_pago] ([id_forma_pago])
GO
ALTER TABLE [dbo].[cliente] CHECK CONSTRAINT [FK_cliente_forma_pago]
GO
ALTER TABLE [dbo].[colonia]  WITH CHECK ADD  CONSTRAINT [FK_colonia_cp] FOREIGN KEY([id_cp])
REFERENCES [dbo].[cp] ([id_cp])
GO
ALTER TABLE [dbo].[colonia] CHECK CONSTRAINT [FK_colonia_cp]
GO
ALTER TABLE [dbo].[cp]  WITH CHECK ADD  CONSTRAINT [FK_cp_estado] FOREIGN KEY([id_estado])
REFERENCES [dbo].[estado] ([id_estado])
GO
ALTER TABLE [dbo].[cp] CHECK CONSTRAINT [FK_cp_estado]
GO
ALTER TABLE [dbo].[cp]  WITH CHECK ADD  CONSTRAINT [FK_cp_municipio] FOREIGN KEY([id_municipio])
REFERENCES [dbo].[municipio] ([id_municipio])
GO
ALTER TABLE [dbo].[cp] CHECK CONSTRAINT [FK_cp_municipio]
GO
ALTER TABLE [dbo].[datos_facturacion]  WITH CHECK ADD  CONSTRAINT [FK_datos_facturacion_colonia] FOREIGN KEY([id_colonia])
REFERENCES [dbo].[colonia] ([id_colonia])
GO
ALTER TABLE [dbo].[datos_facturacion] CHECK CONSTRAINT [FK_datos_facturacion_colonia]
GO
ALTER TABLE [dbo].[datos_facturacion]  WITH CHECK ADD  CONSTRAINT [FK_datos_facturacion_cp] FOREIGN KEY([id_cp])
REFERENCES [dbo].[cp] ([id_cp])
GO
ALTER TABLE [dbo].[datos_facturacion] CHECK CONSTRAINT [FK_datos_facturacion_cp]
GO
ALTER TABLE [dbo].[datos_facturacion]  WITH CHECK ADD  CONSTRAINT [FK_datos_facturacion_estado] FOREIGN KEY([id_estado])
REFERENCES [dbo].[estado] ([id_estado])
GO
ALTER TABLE [dbo].[datos_facturacion] CHECK CONSTRAINT [FK_datos_facturacion_estado]
GO
ALTER TABLE [dbo].[datos_facturacion]  WITH CHECK ADD  CONSTRAINT [FK_datos_facturacion_municipio] FOREIGN KEY([id_municipio])
REFERENCES [dbo].[municipio] ([id_municipio])
GO
ALTER TABLE [dbo].[datos_facturacion] CHECK CONSTRAINT [FK_datos_facturacion_municipio]
GO
ALTER TABLE [dbo].[municipio]  WITH CHECK ADD  CONSTRAINT [FK_municipio_estado] FOREIGN KEY([id_estado])
REFERENCES [dbo].[estado] ([id_estado])
GO
ALTER TABLE [dbo].[municipio] CHECK CONSTRAINT [FK_municipio_estado]
GO
ALTER TABLE [dbo].[proveedor]  WITH CHECK ADD  CONSTRAINT [FK_proveedor_datos_facturacion] FOREIGN KEY([id_datos_facturacion])
REFERENCES [dbo].[datos_facturacion] ([id_datos_facturacion])
GO
ALTER TABLE [dbo].[proveedor] CHECK CONSTRAINT [FK_proveedor_datos_facturacion]
GO
ALTER TABLE [dbo].[subcategoria]  WITH CHECK ADD  CONSTRAINT [FK_subcategoria_categoria] FOREIGN KEY([id_categoria])
REFERENCES [dbo].[categoria] ([id_categoria])
GO
ALTER TABLE [dbo].[subcategoria] CHECK CONSTRAINT [FK_subcategoria_categoria]
GO
ALTER TABLE [dbo].[submarca]  WITH CHECK ADD  CONSTRAINT [FK_submarca_marca] FOREIGN KEY([id_marca])
REFERENCES [dbo].[marca] ([id_marca])
GO
ALTER TABLE [dbo].[submarca] CHECK CONSTRAINT [FK_submarca_marca]
GO
ALTER TABLE [dbo].[sucursal]  WITH CHECK ADD  CONSTRAINT [FK_sucursal_zona] FOREIGN KEY([id_zona])
REFERENCES [dbo].[zona] ([id_zona])
GO
ALTER TABLE [dbo].[sucursal] CHECK CONSTRAINT [FK_sucursal_zona]
GO
ALTER TABLE [dbo].[variable_config]  WITH CHECK ADD  CONSTRAINT [FK_variable_config_almacen] FOREIGN KEY([id_almacen])
REFERENCES [dbo].[almacen] ([id_almacen])
GO
ALTER TABLE [dbo].[variable_config] CHECK CONSTRAINT [FK_variable_config_almacen]
GO
ALTER TABLE [dbo].[variable_config]  WITH CHECK ADD  CONSTRAINT [FK_variable_config_caja] FOREIGN KEY([id_caja])
REFERENCES [dbo].[caja] ([id_caja])
GO
ALTER TABLE [dbo].[variable_config] CHECK CONSTRAINT [FK_variable_config_caja]
GO
ALTER TABLE [dbo].[variable_config]  WITH CHECK ADD  CONSTRAINT [FK_variable_config_variable_config] FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[variable_config] CHECK CONSTRAINT [FK_variable_config_variable_config]
GO
