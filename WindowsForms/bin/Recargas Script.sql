--select * from articulosRecargas

--select Servicio, count(*)  from articulosRecargas group by Servicio


--select distinct(Servicio) from articulosRecargas


Create table provedorRecargas(
idProvedorRecargas int identity primary key,
nombreProveedor varchar(100),
activo bit
)

go


-- Habilitar la inserción manual de valores en la columna identity
SET IDENTITY_INSERT provedorRecargas ON;

-- Insertar registros
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (1, 'ABIB', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (2, 'AT&T', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (3, 'AXIOS', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (4, 'BAIT RECARGAS', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (5, 'BENELEIT', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (6, 'BIENESTAR', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (7, 'BIGCEL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (8, 'CFE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (9, 'COMPARTFON', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (10, 'DALEFON', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (11, 'DIRI', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (12, 'FLASH MOBILE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (13, 'FRC', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (14, 'FREEDOMPOP', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (15, 'GUGACOM', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (16, 'INTERNET PARA EL BIENESTAR', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (17, 'JRMOVIL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (18, 'MEGACABLE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (19, 'MIMOVIL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (20, 'MOVISTAR RECARGAS', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (21, 'NETWEY', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (22, 'NEWWW', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (23, 'OUI', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (24, 'PILLOFON', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (25, 'RECARGA UNIVERSAL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (26, 'RINCEL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (27, 'SORIANA MOVIL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (28, 'TELCEL AMIGO SIN LÍMITE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (29, 'TELCEL INTERNET', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (30, 'TELCEL TAE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (31, 'TELECOM', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (32, 'TELMOVIL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (33, 'TURBOCEL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (34, 'ULTRACEL', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (35, 'UNEFON', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (36, 'VASANTA', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (37, 'VIRGIN MOBILE', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (38, 'WEEX', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (39, 'WIMO TELECOM', 1);
INSERT INTO provedorRecargas (idProvedorRecargas, nombreProveedor, activo) VALUES (40, 'YOBI', 1);

-- Deshabilitar la inserción manual de valores en la columna identity
SET IDENTITY_INSERT provedorRecargas OFF;


go
-------------------------------------------------------------------------------------------------------------


CREATE TABLE dbo.articuloRecargas(
idArticuloRecarga int identity primary key,
idProvedorRecargas int foreign key references provedorRecargas(idProvedorRecargas),
Servicio varchar(200) NULL,
ClaveProducto varchar(200) NULL,
Producto varchar(200) NULL,
importe decimal(9, 2) NULL,
MaxImporte decimal(9, 2) NULL,
Costo decimal(9, 2) NULL,
TipoReferencia varchar(200) NULL,
Regex varchar(200) NULL,
LongitudMaxima int NULL
)

go
------------------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.articuloRecargas ON


INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 1 , 1 ,'1809903092','$100 ABIB',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 2 , 1 ,'1809903094A','$115 ABIB',  115.00  , 115.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 3 , 1 ,'1809903093','$120 ABIB',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 4 , 1 ,'1879901445','$125 ABIB',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 5 , 1 ,'00283','$200 ABIB',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 6 , 1 ,'1879901620','$220 ABIB',  220.00  , 220.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 7 , 1 ,'00284','$297 ABIB',  297.00  , 297.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 8 , 1 ,'1879901059','$45 ABIB',  45.00 , 45.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 9 , 1 ,'00285','$499 ABIB',  499.00  , 499.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 10  , 1 ,'00276','$55 ABIB',  55.00 , 55.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 11  , 1 ,'1809903091','$65 ABIB',  65.00 , 65.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 12  , 1 ,'1879901319','$85 ABIB',  85.00 , 85.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 13  , 2 ,'00110','$10.00 AT&T',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 14  , 2 ,'00070','$100.00 AT&T',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 15  , 2 ,'00126','$120.00 AT&T',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 16  , 2 ,'00164','$15.00 AT&T',  15.00 , 15.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 17  , 2 ,'00071','$150.00 AT&T',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 18  , 2 ,'00096','$20.00 AT&T',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 19  , 2 ,'00072','$200.00 AT&T',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 20  , 2 ,'00095','$30.00 AT&T',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 21  , 2 ,'00073','$300.00 AT&T',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 22  , 2 ,'00069','$50.00 AT&T',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 23  , 2 ,'00074','$500.00 AT&T',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 24  , 2 ,'00111','$70.00 AT&T',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 25  , 3 ,'0206000000100A','$100 AXIOS MOBILE',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 26  , 3 ,'1809903231','$1000 AXIOS MOBILE',  1000.00 , 1000.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 27  , 3 ,'1879901419','$1050 AXIOS MOBILE',  1050.00 , 1050.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 28  , 3 ,'1809902745','$12 AXIOS MOBILE',  12.00 , 12.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 29  , 3 ,'1809903072','$120 AXIOS MOBILE',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 30  , 3 ,'0206000000200A','$200 AXIOS MOBILE',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 31  , 3 ,'1879901420','$2000 AXIOS MOBILE',  2000.00 , 2000.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 32  , 3 ,'1879901609','$230 AXIOS MOBILE',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 33  , 3 ,'1809902746','$25 AXIOS MOBILE',  25.00 , 25.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 34  , 3 ,'1809903225','$300 AXIOS MOBILE',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 35  , 3 ,'1879901321','$35 AXIOS MOBILE',  35.00 , 35.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 36  , 3 ,'0206000000050A','$50 AXIOS MOBILE',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 37  , 3 ,'1809901097','$500 AXIOS MOBILE',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 38  , 3 ,'1879901418','$550 AXIOS MOBILE',  550.00  , 550.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 39  , 3 ,'1879901607','$60 AXIOS MOBILE',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 40  , 4 ,'0185000000100A','$100 BAIT',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 41  , 4 ,'0185000001050A','$1050 PAQUETE BAIT',  1050.00 , 1050.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 42  , 4 ,'1509933000','$110 BAIT INTERNET MÓVIL',  110.00  , 110.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 43  , 4 ,'1879933032','$120 BAIT',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 44  , 4 ,'0185000000125A','$125 BAIT',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 45  , 4 ,'0185000001500A','$1500 PAQUETE BAIT',  1500.00 , 1500.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 46  , 4 ,'0185000000200A','$200 BAIT',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 47  , 4 ,'0185000002000A','$2000 PAQUETE BAIT',  2000.00 , 2000.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 48  , 4 ,'1509933001','$210 BAIT INTERNET MÓVIL',  210.00  , 210.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 49  , 4 ,'1879933033','$230 BAIT',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 50  , 4 ,'1879933006','$2500 PAQUETE BAIT',  2500.00 , 2500.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 51  , 4 ,'0185000002900A','$2900 PAQUETE BAIT',  2900.00 , 2900.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 52  , 4 ,'0185000000030A','$30 BAIT',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 53  , 4 ,'0185000000300A','$300 BAIT',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 54  , 4 ,'1200533008B','$349 BAIT EN CASA',  349.00  , 349.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 55  , 4 ,'1509933002','$410 BAIT INTERNET MÓVIL',  410.00  , 410.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 56  , 4 ,'0185000000050A','$50 BAIT',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 57  , 4 ,'0185000000550A','$550 PAQUETE BAIT',  550.00  , 550.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 58  , 4 ,'1879933031','$60 BAIT',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 59  , 4 ,'0185000000800A','$800 PAQUETE BAIT',  800.00  , 800.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 60  , 4 ,'1200533007B','$99 BAIT EN CASA',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 61  , 5 ,'1879901624','$105 BENELEIT MBB',  105.00  , 105.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 62  , 5 ,'1809903104','$125 BENELEIT MBB',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 63  , 5 ,'1879901625','$165 BENELEIT MBB',  165.00  , 165.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 64  , 5 ,'1809903106','$170 BENELEIT MBB',  170.00  , 170.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 65  , 5 ,'1809903105','$240 BENELEIT MBB',  240.00  , 240.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 66  , 5 ,'1809903107','$290  BENELEIT MBB',  290.00  , 290.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 67  , 5 ,'1809902142B','$35 BENELEIT MBB',  35.00 , 35.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 68  , 5 ,'1879901626','$350  BENELEIT MBB',  350.00  , 350.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 69  , 5 ,'1809901191','$400 BENELEIT MBB',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 70  , 5 ,'1809901192','$700 BENELEIT MBB',  700.00  , 700.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 71  , 5 ,'1809903103','$80 BENELEIT MBB',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 72  , 6 ,'1879999003','$100 INTERNET PARA EL BIENESTAR',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 73  , 6 ,'1879999016','$119 INTERNET PARA EL BIENESTAR',  119.00  , 119.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 74  , 6 ,'1809999002','$120 INTERNET PARA EL BIENESTAR',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 75  , 6 ,'1809999045','$140 INTERNET PARA EL BIENESTAR',  140.00  , 140.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 76  , 6 ,'1879999005','$200 INTERNET PARA EL BIENESTAR',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 77  , 6 ,'1879999015','$230 INTERNET PARA EL BIENESTAR',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 78  , 6 ,'1879999001','$50 INTERNET PARA EL BIENESTAR',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 79  , 6 ,'1879999013','$60 INTERNET PARA EL BIENESTAR',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 80  , 6 ,'1879999012','$99 INTERNET PARA EL BIENESTAR',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 81  , 7 ,'1809903155','$130 BIGCEL MBB',  130.00  , 130.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 82  , 7 ,'1809903156','$180 BIGCEL MBB',  180.00  , 180.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 83  , 7 ,'1809903158','$260 BIGCEL MBB',  260.00  , 260.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 84  , 7 ,'1879901658','$300 BIGCEL MBB',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 85  , 7 ,'1879901170B','$40 BIGCEL MBB',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 86  , 7 ,'1879901656','$70 BIGCEL MBB',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 87  , 8 ,'1879934002','$100 CFE TEIT',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 88  , 8 ,'1879934008','$120 CFE TEIT',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 89  , 8 ,'1809934010B','$1390 CFE TEIT',  1390.00 , 1390.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 90  , 8 ,'1879934005B','$1495 CFE TEIT',  1495.00 , 1495.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 91  , 8 ,'1879934003','$200 CFE TEIT',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 92  , 8 ,'1879934009','$230 CFE TEIT',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 93  , 8 ,'1809934011B','$2450 CFE TEIT',  2450.00 , 2450.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 94  , 8 ,'1809934006B','$295 CFE TEIT',  295.00  , 295.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 95  , 8 ,'1879934006B','$33 CFE TEIT',  33.00 , 33.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 96  , 8 ,'1809934008B','$490 CFE TEIT',  490.00  , 490.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 97  , 8 ,'1809934012','$50 CFE TEIT',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 98  , 8 ,'1879934007','$60 CFE TEIT',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 99  , 8 ,'1879934004B','$895 CFE TEIT',  895.00  , 895.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 100 , 8 ,'1809934009B','$900 CFE TEIT',  900.00  , 900.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 101 , 8 ,'1809934015','$99 CFE TEIT',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 102 , 9 ,'00187','$10 COMPARTFON',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 103 , 9 ,'00195','$100 COMPARTFON',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 104 , 9 ,'00196','$120 COMPARTFON',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 105 , 9 ,'00197','$150 COMPARTFON',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 106 , 9 ,'00188','$20 COMPARTFON',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 107 , 9 ,'00198','$200 COMPARTFON',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 108 , 9 ,'00199','$250 COMPARTFON',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 109 , 9 ,'00189','$30 COMPARTFON',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 110 , 9 ,'00190','$40 COMPARTFON',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 111 , 9 ,'00191','$50 COMPARTFON',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 112 , 9 ,'00192','$60 COMPARTFON',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 113 , 9 ,'00193','$70 COMPARTFON',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 114 , 9 ,'00194','$80 COMPARTFON',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 115 , 10  ,'DALE0012MC01','DALE 12M CLÁSICO',  2599.00 , 2599.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 116 , 10  ,'DALE0012ML01','DALE 12M LITE',  2399.00 , 2399.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 117 , 10  ,'DALE0012MP01','DALE 12M PLUS',  2999.00 , 2999.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 118 , 10  ,'DALE00000139','DALE 139',  139.00  , 139.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 119 , 10  ,'DALE0000149P','DALE 149 PLUS',  149.00  , 149.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 120 , 10  ,'DALE0000159P','DALE 159 PLUS',  159.00  , 159.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 121 , 10  ,'DALE0000239P','DALE 239 PLUS',  239.00  , 239.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 122 , 10  ,'DALE00000259','DALE 259',  259.00  , 259.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 123 , 10  ,'DALE0000349P','DALE 349 PLUS',  349.00  , 349.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 124 , 10  ,'DALE0003MC01','DALE 3M CLÁSICO',  699.00  , 699.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 125 , 10  ,'DALE0003ML01','DALE 3M LITE',  649.00  , 649.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 126 , 10  ,'DALE0003MP01','DALE 3M PLUS',  899.00  , 899.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 127 , 10  ,'DALE0000499P','DALE 499 PLUS',  499.00  , 499.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 128 , 10  ,'DALE00000069','DALE 69',  69.00 , 69.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 129 , 10  ,'DALE0006MC01','DALE 6M CLÁSICO',  1349.00 , 1349.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 130 , 10  ,'DALE0006ML01','DALE 6M LITE',  1249.00 , 1249.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 131 , 10  ,'DALE0006MP01','DALE 6M PLUS',  1699.00 , 1699.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 132 , 11  ,'1879944026B','$120 DIRI',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 133 , 11  ,'1809944008','$150 DIRI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 134 , 11  ,'1809944009','$200 DIRI',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 135 , 11  ,'1879944001','$300 DIRI',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 136 , 11  ,'1809944034','$400 DIRI',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 137 , 11  ,'1809944029','$500 DIRI',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 138 , 11  ,'1879944003','$80 DIRI',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 139 , 12  ,'005000000010A','$10 FLASHMOBILE',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 140 , 12  ,'005000000100A','$100 FLASHMOBILE',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 141 , 12  ,'005000000120A','$120 FLASHMOBILE',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 142 , 12  ,'005000000150A','$150 FLASHMOBILE',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 143 , 12  ,'005000000020A','$20 FLASHMOBILE',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 144 , 12  ,'005000000200A','$200 FLASHMOBILE',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 145 , 12  ,'005000000250A','$250 FLASHMOBILE',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 146 , 12  ,'005000000030A','$30 FLASHMOBILE',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 147 , 12  ,'005000000300A','$300 FLASHMOBILE',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 148 , 12  ,'005000000040A','$40 FLASHMOBILE',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 149 , 12  ,'005000000050A','$50 FLASHMOBILE',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 150 , 12  ,'005000000500A','$500 FLASHMOBILE',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 151 , 12  ,'005000000060A','$60 FLASHMOBILE',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 152 , 12  ,'005000000070A','$70 FLASHMOBILE',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 153 , 12  ,'005000000080A','$80 FLASHMOBILE',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 154 , 13  ,'1879901132','$100 FRC MOVIL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 155 , 13  ,'1809902215','$1000 FRC MOVIL',  1000.00 , 1000.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 156 , 13  ,'1879901358','$1050 FRC MOVIL',  1050.00 , 1050.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 157 , 13  ,'1809902082A','$12 FRC MOVIL',  12.00 , 12.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 158 , 13  ,'1879901666','$120 FRC MOVIL',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 159 , 13  ,'1879901798','$1200 FRC MOVIL',  1200.00 , 1200.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 160 , 13  ,'1200501421A','$179 FRC HBB',  179.00  , 179.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 161 , 13  ,'1879901133','$200 FRC MOVIL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 162 , 13  ,'1879901359','$2000 FRC MOVIL',  2000.00 , 2000.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 163 , 13  ,'1879901799','$2200 FRC MOVIL',  2200.00 , 2200.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 164 , 13  ,'1879901667','$230 FRC MOVIL',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 165 , 13  ,'1809901254','$300 FRC MOVIL',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 166 , 13  ,'1200501422A','$349 FRC HBB',  349.00  , 349.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 167 , 13  ,'1879901310A','$35 FRC MOVIL',  35.00 , 35.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 168 , 13  ,'1200501481','$359 FRC HBB',  359.00  , 359.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 169 , 13  ,'1201001366A','$449 FRC HBB',  449.00  , 449.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 170 , 13  ,'1879901131','$50 FRC MOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 171 , 13  ,'1879901665','$60 FRC MOVIL',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 172 , 13  ,'1809902214','$600 FRC MOVIL',  600.00  , 600.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 173 , 13  ,'1201001230','$99 FRC HBB',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 174 , 14  ,'0153000000100A','$100 FREEDOMPOP',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 175 , 14  ,'0153000000150A','$150 FREEDOMPOP',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 176 , 14  ,'0153000000200A','$200 FREEDOMPOP',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 177 , 14  ,'0153000000030A','$30 FREEDOMPOP',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 178 , 14  ,'0153000000050A','$50 FREEDOMPOP',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 179 , 14  ,'0153000000080A','$80 FREEDOMPOP',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 180 , 15  ,'0152000000120A','$120 GUGACOM',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 181 , 15  ,'0152000000129A','$129 GUGACOM',  129.00  , 129.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 182 , 15  ,'0152000000130A','$130 GUGACOM',  130.00  , 130.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 183 , 15  ,'0152000000195A','$195 GUGACOM',  195.00  , 195.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 184 , 15  ,'0152000000250A','$250 GUGACOM',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 185 , 15  ,'0152000000380A','$380 GUGACOM',  380.00  , 380.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 186 , 15  ,'0152000000389A','$389 GUGACOM',  389.00  , 389.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 187 , 15  ,'0152000000040A','$40 GUGACOM',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 188 , 15  ,'0152000000489A','$489 GUGACOM',  489.00  , 489.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 189 , 15  ,'0152000000599A','$599 GUGACOM',  599.00  , 599.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 190 , 15  ,'0152000000600A','$600 GUGACOM',  600.00  , 600.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 191 , 15  ,'0152000000065A','$65 GUGACOM',  65.00 , 65.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 192 , 16  ,'IPB00000100','$100.00 IPB',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 193 , 16  ,'IPB00000119','$119.00 IPB',  119.00  , 119.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 194 , 16  ,'IPB00000120','$120.00 IPB',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 195 , 16  ,'IPB00000140','$140.00 IPB',  140.00  , 140.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 196 , 16  ,'IPB00000200','$200.00 IPB',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 197 , 16  ,'IPB00000230','$230.00 IPB',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 198 , 16  ,'IPB00000099','$99.00 IPB',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 199 , 17  ,'1809903100','$120 JRMOVIL',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 200 , 17  ,'1879901436','$130 JRMOVIL',  130.00  , 130.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 201 , 17  ,'1809903102A','$200 JRMOVIL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 202 , 17  ,'1879901437','$230 JRMOVIL',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 203 , 17  ,'1809903098A','$50 JRMOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 204 , 17  ,'1879901435','$60 JRMOVIL',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 205 , 17  ,'1809903101A','$99 JRMOVIL',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 206 , 18  ,'00310','$30 MEGACABLE',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 207 , 18  ,'00311','$50 MEGACABLE',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 208 , 19  ,'1809955010','$100 MIMOVIL MOVIL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 209 , 19  ,'1809955044','$1350 MIMOVIL MOVIL',  1350.00 , 1350.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 210 , 19  ,'1879955010','$1400 MIMOVIL MOVIL',  1400.00 , 1400.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 211 , 19  ,'1200555000B','$150 MIMOVIL HBB',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 212 , 19  ,'1509955006B','$150 MIMOVIL MIFI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 213 , 19  ,'1809955063','$150 MIMOVIL MOVIL',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 214 , 19  ,'1879955002','$200 MIMOVIL MOVIL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 215 , 19  ,'1879955011','$2500 MIMOVIL MOVIL',  2500.00 , 2500.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 216 , 19  ,'1809955064','$280 MIMOVIL MOVIL',  280.00  , 280.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 217 , 19  ,'1200555001B','$400 MIMOVIL HBB',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 218 , 19  ,'1509955007B','$400 MIMOVIL MIFI',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 219 , 19  ,'1879955000','$50 MIMOVIL MOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 220 , 19  ,'1200555002B','$500 MIMOVIL HBB',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 221 , 19  ,'1809955043','$750 MIMOVIL MOVIL',  750.00  , 750.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 222 , 19  ,'1879955022','$80 MIMOVIL MOVIL',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 223 , 20  ,'00013','10.00 MOVISTAR',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 224 , 20  ,'00018','100.00 MOVISTAR',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 225 , 20  ,'00019','120.00 MOVISTAR',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 226 , 20  ,'00020','150.00 MOVISTAR',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 227 , 20  ,'00014','20.00 MOVISTAR',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 228 , 20  ,'00021','200.00 MOVISTAR',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 229 , 20  ,'00015','30.00 MOVISTAR',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 230 , 20  ,'00023','300.00 MOVISTAR',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 231 , 20  ,'00016','50.00 MOVISTAR',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 232 , 20  ,'00024','500.00 MOVISTAR',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 233 , 20  ,'00017','60.00 MOVISTAR',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 234 , 20  ,'00085','80.00 MOVISTAR',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 235 , 21  ,'00185','$125 NETWEY MOVIL',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 236 , 21  ,'00186','$250 NETWEY MOVIL',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 237 , 21  ,'00183','$40 NETWEY MOVIL',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 238 , 21  ,'00184','$65 NETWEY MOVIL',  65.00 , 65.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 239 , 22  ,'00201','$100 NEWWW',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 240 , 22  ,'0223000000120A','$120 NEWWW',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 241 , 22  ,'0223000000135A','$135 NEWWW',  135.00  , 135.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 242 , 22  ,'00203','$200 NEWWW',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 243 , 22  ,'0223000000230A','$230 NEWWW',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 244 , 22  ,'0223000000330A','$330 NEWWW',  330.00  , 330.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 245 , 23  ,'489','$10 OUI',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 246 , 23  ,'482','$100 OUI',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 247 , 23  ,'497','$120 OUI',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 248 , 23  ,'490','$15 OUI',  15.00 , 15.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 249 , 23  ,'484','$150 OUI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 250 , 23  ,'491','$20 OUI',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 251 , 23  ,'485','$200 OUI',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 252 , 23  ,'498','$240 OUI',  240.00  , 240.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 253 , 23  ,'492','$25 OUI',  25.00 , 25.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 254 , 23  ,'478','$30 OUI',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 255 , 23  ,'487','$300 OUI',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 256 , 23  ,'493','$35 OUI',  35.00 , 35.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 257 , 23  ,'488','$350 OUI',  350.00  , 350.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 258 , 23  ,'494','$40 OUI',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 259 , 23  ,'495','$45 OUI',  45.00 , 45.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 260 , 23  ,'479','$50 OUI',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 261 , 23  ,'480','$60 OUI',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 262 , 23  ,'496','$80 OUI',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 263 , 24  ,'1809944116','$150 PILLOFON',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 264 , 24  ,'1809944020','$200 PILLOFON',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 265 , 24  ,'1809944118','$300 PILLOFON',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 266 , 24  ,'1879944011','$350 PILLOFON',  350.00  , 350.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 267 , 24  ,'1809944021','$420 PILLOFON',  420.00  , 420.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 268 , 24  ,'1809944031','$600 PILLOFON',  600.00  , 600.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 269 , 24  ,'1879944005','$90 PILLOFON',  90.00 , 90.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 270 , 25  ,'universal-100','$100 RECARGA UNIVERSAL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 271 , 25  ,'universal-200','$200 RECARGA UNIVERSAL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 272 , 25  ,'universal-50','$50 RECARGA UNIVERSAL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 273 , 26  ,'1809901057','$110 RINCEL MOVIL',  110.00  , 110.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 274 , 26  ,'1879901613','$135 RINCEL MOVIL',  135.00  , 135.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 275 , 26  ,'1809903083','$150 RINCEL MOVIL',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 276 , 26  ,'1879901031','$200 RINCEL MOVIL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 277 , 26  ,'1809903085','$250 RINCEL MOVIL',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 278 , 26  ,'1809901305','$299 RINCEL MOVIL',  299.00  , 299.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 279 , 26  ,'1809901895B','$40 RINCEL MOVIL',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 280 , 26  ,'1879901030B','$50 RINCEL MOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 281 , 26  ,'1879901612','$80 RINCEL MOVIL',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 282 , 27  ,'0179000000100A','$100 SORIANAMOVIL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 283 , 27  ,'00209','$130 SORIANAMOVIL',  130.00  , 130.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 284 , 27  ,'0179000000150A','$150 SORIANAMOVIL',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 285 , 27  ,'00210','$250 SORIANAMOVIL',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 286 , 27  ,'0179000000030A','$30 SORIANAMOVIL',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 287 , 27  ,'0179000000050A','$50 SORIANAMOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 288 , 28  ,'PAA270','AMIGO SIN LIMITE + AMAZON  270',  270.00  , 270.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 289 , 28  ,'PAA400','AMIGO SIN LIMITE + AMAZON  400',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 290 , 28  ,'PA10','AMIGO SIN LIMITE 10',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 291 , 28  ,'SL100','AMIGO SIN LIMITE 100',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 292 , 28  ,'SL150','AMIGO SIN LIMITE 150',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 293 , 28  ,'PA20','AMIGO SIN LIMITE 20',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 294 , 28  ,'SL200','AMIGO SIN LIMITE 200',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 295 , 28  ,'PA30','AMIGO SIN LIMITE 30',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 296 , 28  ,'SL300','AMIGO SIN LIMITE 300',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 297 , 28  ,'PA50','AMIGO SIN LIMITE 50',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 298 , 28  ,'SL500','AMIGO SIN LIMITE 500',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 299 , 28  ,'PA80','AMIGO SIN LIMITE 80',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 300 , 29  ,'INT100','INTERNET 100',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 301 , 29  ,'INT150','INTERNET 150',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 302 , 29  ,'INT20','INTERNET 20',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 303 , 29  ,'INT200','INTERNET 200',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 304 , 29  ,'INT30','INTERNET 30',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 305 , 29  ,'INT300','INTERNET 300',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 306 , 29  ,'INT50','INTERNET 50',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 307 , 29  ,'INT500','INTERNET 500',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 308 , 29  ,'ILIM10','PAQUETE ILIMITADO 10',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 309 , 29  ,'ILIM30','PAQUETE ILIMITADO 30',  15.00 , 15.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 310 , 30  ,'00114','$10.00 TELCEL',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 311 , 30  ,'00004','$100.00 TELCEL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 312 , 30  ,'00005','$150.00 TELCEL',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 313 , 30  ,'00001','$20.00 TELCEL',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 314 , 30  ,'00006','$200.00 TELCEL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 315 , 30  ,'00002','$30.00 TELCEL',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 316 , 30  ,'00007','$300.00 TELCEL',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 317 , 30  ,'00003','$50.00 TELCEL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 318 , 30  ,'00008','$500.00 TELCEL',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 319 , 30  ,'00137','$80.00 TELCEL',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 320 , 31  ,'1509945005','$100 TELECOM MIFI',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 321 , 31  ,'1879945006','$100 TELECOM MOVIL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 322 , 31  ,'1201045004','$110 TELECOM HBB',  110.00  , 110.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 323 , 31  ,'1809945024','$120 TELECOM MOVIL',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 324 , 31  ,'1809945036','$140 TELECOM MBB',  140.00  , 140.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 325 , 31  ,'1509945000B','$150 TELECOM MIFI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 326 , 31  ,'1879945012','$230 TELECOM MBB',  230.00  , 230.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 327 , 31  ,'1509945001B','$239 TELECOM MIFI',  239.00  , 239.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 328 , 31  ,'1809945001B','$300 TELECOM MBB',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 329 , 31  ,'1200545005','$349 TELECOM HBB',  349.00  , 349.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 330 , 31  ,'1509945002B','$350 TELECOM MIFI',  350.00  , 350.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 331 , 31  ,'1201045005','$399 TELECOM HBB',  399.00  , 399.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 332 , 31  ,'1201045006','$439 TELECOM HBB',  439.00  , 439.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 333 , 31  ,'1509945003B','$450 TELECOM MIFI',  450.00  , 450.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 334 , 31  ,'1809945002','$499 TELECOM MBB',  499.00  , 499.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 335 , 31  ,'1809945034','$50 TELECOM MBB',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 336 , 31  ,'1509945004B','$590 TELECOM MIFI',  590.00  , 590.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 337 , 31  ,'1879945010','$60 TELECOM MBB',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 338 , 31  ,'1200545004','$99 TELECOM HBB',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 339 , 32  ,'0228000000100A','$100 TELMOVIL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 340 , 32  ,'0228000000200A','$200 TELMOVIL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 341 , 32  ,'0228000000030A','$30 TELMOVIL',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 342 , 32  ,'0228000000300A','$300 TELMOVIL',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 343 , 32  ,'0228000000050A','$50 TELMOVIL',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 344 , 33  ,'1879944058','$100 TURBOCEL',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 345 , 33  ,'1809944126','$200 TURBOCEL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 346 , 33  ,'1809944127','$250 TURBOCEL',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 347 , 33  ,'1809944128','$300 TURBOCEL',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 348 , 33  ,'1879944060','$350 TURBOCEL',  350.00  , 350.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 349 , 33  ,'1809944051','$400 TURBOCEL',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 350 , 34  ,'1809931026','$105 ULTRACEL MBB',  105.00  , 105.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 351 , 34  ,'1809931028','$110 ULTRACEL MBB',  110.00  , 110.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 352 , 34  ,'1509931006','$125 ULTRACEL MIFI',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 353 , 34  ,'1809931012','$125 ULTRACEL MOVIL',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 354 , 34  ,'1809931027','$135 ULTRACEL MBB',  135.00  , 135.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 355 , 34  ,'1509931007','$150 ULTRACEL MIFI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 356 , 34  ,'1809931029','$210 ULTRACEL MBB',  210.00  , 210.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 357 , 34  ,'1879931015','$240 ULTRACEL MBB',  240.00  , 240.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 358 , 34  ,'1509931008','$250 ULTRACEL MIFI',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 359 , 34  ,'1200531039','$299 ULTRACEL INTERNET HOGAR',  299.00  , 299.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 360 , 34  ,'1809931000B','$330 ULTRACEL MBB',  330.00  , 330.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 361 , 34  ,'1200531040','$359 ULTRACEL HBB',  359.00  , 359.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 362 , 34  ,'1200531078B','$399 ULTRACEL HBB',  399.00  , 399.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 363 , 34  ,'1509931003B','$399 ULTRACEL MIFI',  399.00  , 399.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 364 , 34  ,'1200531079B','$429 ULTRACEL HBB',  429.00  , 429.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 365 , 34  ,'1509931004B','$475 ULTRACEL MIFI',  475.00  , 475.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 366 , 34  ,'1809931003B','$510 ULTRACEL MBB',  510.00  , 510.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 367 , 34  ,'1809931025','$55 ULTRACEL MBB',  55.00 , 55.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 368 , 34  ,'1509931005B','$625 ULTRACEL MIFI',  625.00  , 625.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 369 , 34  ,'1879931009','$65 ULTRACEL MOVIL',  65.00 , 65.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 370 , 34  ,'1200531090','$99 ULTRACEL INTERNET HOGAR',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 371 , 35  ,'00112','$10.00 UNEFON',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 372 , 35  ,'00077','$100.00 UNEFON',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 373 , 35  ,'00127','$120.00 UNEFON',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 374 , 35  ,'00165','$15.00 UNEFON',  15.00 , 15.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 375 , 35  ,'00078','$150.00 UNEFON',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 376 , 35  ,'00093','$20.00 UNEFON',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 377 , 35  ,'00079','$200.00 UNEFON',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 378 , 35  ,'00094','$30.00 UNEFON',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 379 , 35  ,'00080','$300.00 UNEFON',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 380 , 35  ,'00076','$50.00 UNEFON',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 381 , 35  ,'00081','$500.00 UNEFON',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 382 , 35  ,'00113','$70.00 UNEFON',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 383 , 36  ,'0224000000100A','$100 VASANTA MEXICO',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 384 , 36  ,'0224000000125P','$125 VASANTA MIFI 5 NACIONAL',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 385 , 36  ,'0224000000150A','$150 VASANTA 8 MIL',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 386 , 36  ,'0224000000150C','$150 VASANTA MEXICO COMPARTE',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 387 , 36  ,'0224000000200A','$200 VASANTA MEXICO',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 388 , 36  ,'0224000000200P','$200 VASANTA MIFI 10 NACIONAL',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 389 , 36  ,'0224000000249H','$249 VASANTA OLMECA',  249.00  , 249.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 390 , 36  ,'0224000000290H','$290 VASANTA OLMECA PLUS',  290.00  , 290.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 391 , 36  ,'0224000000030A','$30 VASANTA MEXICO',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 392 , 36  ,'0224000000300A','$300 VASANTA MEXICO',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 393 , 36  ,'0224000000325P','$325 VASANTA MIFI 20 NACIONAL',  325.00  , 325.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 394 , 36  ,'0224000000399H','$399 VASANTA MEXICA',  399.00  , 399.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 395 , 36  ,'0224000000425P','$425 VASANTA MIFI 30 NACIONAL',  425.00  , 425.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 396 , 36  ,'0224000000449A','$449 VASANTA SUPER SIM',  449.00  , 449.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 397 , 36  ,'0224000000045A','$45 VASANTA MEXICO COMPARTE',  45.00 , 45.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 398 , 36  ,'0224000000050A','$50 VASANTA MEXICO',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 399 , 36  ,'0224000000525P','$525 VASANTA MIFI 50 NACIONAL',  525.00  , 525.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 400 , 36  ,'0224000000600H','$600 VASANTA MEXICA PLUS',  600.00  , 600.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 401 , 36  ,'0224000000075A','$75 VASANTA MEXICO COMPARTE',  75.00 , 75.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 402 , 36  ,'0224000000799H','$799 VASANTA MAYA',  799.00  , 799.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 403 , 36  ,'0224000000099A','$99 VASANTA TARIFA SOCIAL',  99.00 , 99.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 404 , 37  ,'00323','$10.00 VIRGIN',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 405 , 37  ,'00064','$100.00 VIRGIN',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 406 , 37  ,'00065','$150.00 VIRGIN',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 407 , 37  ,'00060','$20.00 VIRGIN',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 408 , 37  ,'00066','$200.00 VIRGIN',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 409 , 37  ,'00320','$250.00 VIRGIN',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 410 , 37  ,'00061','$30.00 VIRGIN',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 411 , 37  ,'00067','$300.00 VIRGIN',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 412 , 37  ,'00062','$40.00 VIRGIN',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 413 , 37  ,'00321','$400.00 VIRGIN',  400.00  , 400.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 414 , 37  ,'00063','$50.00 VIRGIN',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 415 , 37  ,'00068','$500.00 VIRGIN',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 416 , 37  ,'00322','$700.00 VIRGIN',  700.00  , 700.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 417 , 38  ,'033000000010A','$10 WEEX',  10.00 , 10.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 418 , 38  ,'033000000100A','$100 WEEX',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 419 , 38  ,'033000000120A','$120 WEEX',  120.00  , 120.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 420 , 38  ,'033000000150A','$150 WEEX',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 421 , 38  ,'033000000020A','$20 WEEX',  20.00 , 20.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 422 , 38  ,'033000000200A','$200 WEEX',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 423 , 38  ,'033000000250A','$250 WEEX',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 424 , 38  ,'033000000030A','$30 WEEX',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 425 , 38  ,'033000000300A','$300 WEEX',  300.00  , 300.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 426 , 38  ,'033000000040A','$40 WEEX',  40.00 , 40.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 427 , 38  ,'033000000050A','$50 WEEX',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 428 , 38  ,'033000000500A','$500 WEEX',  500.00  , 500.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 429 , 38  ,'033000000060A','$60 WEEX',  60.00 , 60.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 430 , 38  ,'033000000070A','$70 WEEX',  70.00 , 70.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 431 , 38  ,'033000000080A','$80 WEEX',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 432 , 39  ,'1809946019','$125 WIMOTELECOM',  125.00  , 125.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 433 , 39  ,'0151000000100A','$130 WIMOTELECOM',  130.00  , 130.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 434 , 39  ,'1879946008','$145 WIMOTELECOM',  145.00  , 145.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 435 , 39  ,'1809946020','$150 WIMOTELECOM',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 436 , 39  ,'0151000000200A','$250 WIMOTELECOM',  250.00  , 250.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 437 , 39  ,'1879946009','$280 WIMOTELECOM',  280.00  , 280.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 438 , 39  ,'0151000000050A','$65 WIMOTELECOM',  65.00 , 65.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 439 , 39  ,'0151000000080A','$80 WIMOTELECOM',  80.00 , 80.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 440 , 40  ,'00293','$100 YOBI',  100.00  , 100.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 441 , 40  ,'00294','$150 YOBI',  150.00  , 150.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 442 , 40  ,'00295','$200 YOBI',  200.00  , 200.00  , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 443 , 40  ,'00291','$30 YOBI',  30.00 , 30.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 444 , 40  ,'00292','$50 YOBI',  50.00 , 50.00 , 0.00  ,'','',  0.00  );
INSERT INTO dbo.articuloRecargas (idArticuloRecarga, idProvedorRecargas, ClaveProducto, Producto, importe, MaxImporte, Costo, TipoReferencia, Regex, LongitudMaxima) VALUES ( 445 , 40  ,'00296','$500 YOBI',  500.00  , 500.00  , 0.00  ,'','',  0.00  ); 


SET IDENTITY_INSERT dbo.articuloRecargas OFF;


go
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

--select * from provedorRecargas

--select ar.idArticuloRecarga ,pr.nombreProveedor,ar.Producto,ar.importe from articuloRecargas ar inner join provedorRecargas pr on ar.idProvedorRecargas=pr.idProvedorRecargas order by ar.idProvedorRecargas,idArticuloRecarga



--select rc.nom,art.clave,art.desc_super,monto from recargas_prods rp inner join articulo art on rp.id_articulo=art.id_articulo inner join recargas_comp rc on rp.id_comp=rc.id_comp order by rc.nom,monto



create table relacionProductoRecargaArticulo
(
idProductoRecargaArticulo int identity,
idArticuloRecarga int foreign key references articuloRecargas(idArticuloRecarga),
idArticulo int foreign key references articulo(id_articulo)
)


go
------------------------------------------------------------------------------------------------

insert into relacionProductoRecargaArticulo values(	1	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	5	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	13	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	36	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	25	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	30	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	34	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	37	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	52	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	56	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	40	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	46	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	53	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	78	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	72	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	76	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	84	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	97	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	87	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	91	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	102	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	106	,(select id_articulo from articulo where clave='TEL020'));
insert into relacionProductoRecargaArticulo values(	109	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	111	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	103	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	105	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	107	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	133	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	134	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	135	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	137	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	139	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	143	,(select id_articulo from articulo where clave='TEL020'));
insert into relacionProductoRecargaArticulo values(	146	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	149	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	140	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	142	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	144	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	147	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	150	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	170	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	154	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	161	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	165	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	177	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	178	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	174	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	175	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	176	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	192	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	196	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	203	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	201	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	206	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	207	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	219	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	208	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	211	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	212	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	213	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	214	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	220	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	223	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	239	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	242	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	245	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	250	,(select id_articulo from articulo where clave='TEL020'));
insert into relacionProductoRecargaArticulo values(	254	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	260	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	246	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	249	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	251	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	255	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	263	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	264	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	265	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	272	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	270	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	271	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	280	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	275	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	276	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	286	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	287	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	282	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	284	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	290	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	308	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	302	,(select id_articulo from articulo where clave='TEL020'));
insert into relacionProductoRecargaArticulo values(	304	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	306	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	300	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	301	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	303	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	305	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	307	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	335	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	320	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	321	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	325	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	328	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	341	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	343	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	339	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	340	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	342	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	344	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	345	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	347	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	355	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	371	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	372	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	391	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	398	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	383	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	385	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	386	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	387	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	388	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	392	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	404	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	414	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	406	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	408	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	411	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	415	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	417	,(select id_articulo from articulo where clave='TEL010'));
insert into relacionProductoRecargaArticulo values(	421	,(select id_articulo from articulo where clave='TEL020'));
insert into relacionProductoRecargaArticulo values(	424	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	427	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	418	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	420	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	422	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	425	,(select id_articulo from articulo where clave='TEL300'));
insert into relacionProductoRecargaArticulo values(	428	,(select id_articulo from articulo where clave='TEL500'));
insert into relacionProductoRecargaArticulo values(	435	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	443	,(select id_articulo from articulo where clave='TEL030'));
insert into relacionProductoRecargaArticulo values(	444	,(select id_articulo from articulo where clave='TEL050'));
insert into relacionProductoRecargaArticulo values(	440	,(select id_articulo from articulo where clave='TEL100'));
insert into relacionProductoRecargaArticulo values(	441	,(select id_articulo from articulo where clave='TEL150'));
insert into relacionProductoRecargaArticulo values(	442	,(select id_articulo from articulo where clave='TEL200'));
insert into relacionProductoRecargaArticulo values(	445	,(select id_articulo from articulo where clave='TEL500'));


go

----------------------------------------------------------------------------------------------------------------------------------
CREATE TABLE usuarioRecargas(
idUsuarioRecargas int identity primary key,
cadena INT,
establecimiento INT,
terminal INT,
cajero INT,
clave VARCHAR(255)
);


go
insert into usuarioRecargas values(5024,216259,34,29,'ya7vWTuZ2T')
go
--------------------------------------------------------------------------------------------------------------------------

CREATE TABLE tokenRecarga (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    token VARCHAR(MAX) NOT NULL
);


go
-----------------------------------------------------------------------------------------------
 


 CREATE TABLE Respuesta
(
    id INT IDENTITY(1,1) PRIMARY KEY,
    telefono VARCHAR(15),
    valor DECIMAL(18,2),
    no_transaccion INT,
    fecha_hora DATETIME,
    codigo_respuesta INT,
    descripcion_respuesta VARCHAR(255),
    no_autorizacion INT,
    fecha_hora_solicitud DATETIME,
    fecha_hora_respuesta DATETIME,
    sku VARCHAR(50),
    cve_estado VARCHAR(10),
    instruccion1 VARCHAR(255),
    instruccion2 VARCHAR(255),
    country_code VARCHAR(10),
    mobile_country_code VARCHAR(10)
);

go

--------------------------------------------------------------------------------------------------------------



