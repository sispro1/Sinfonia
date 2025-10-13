exec sp_RENAME 'articulo.codigo_barras' , 'codigo_barras1', 'COLUMN'

ALTER TABLE articulo 
ADD codigo_barras2 nvarchar(36);

ALTER TABLE articulo 
ADD CONSTRAINT [UNIQUE_codigo_barras2] UNIQUE NONCLUSTERED 
(
	[codigo_barras2] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];