-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Junio 2018
-- Description:	Insercion de datas de sucursal
-- =============================================

DELETE FROM sucursal DBCC CHECKIDENT ('sucursal',RESEED, 0)

SET IDENTITY_INSERT [dbo].[sucursal] ON 

INSERT INTO [dbo].[sucursal]
           ([id_sucursal]
		   ,[nombre]
           ,[clave_sucursal]
           ,[id_zona]
           ,[direccion_ip]
           ,[nombre_bd]
           ,[usuario_bd]
           ,[contrasena]
           ,[fecha_alta]
           ,[activo])
     VALUES
(1, 'ECATEPEC 314', 'E314',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.', GETDATE(),1),
(3, 'TECAMAC', 'TEC',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.', GETDATE(),1),
(4, 'SANTA FE', 'SFE',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(5, 'ZUMPANGO', 'ZUM',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(6, 'VIA MORELOS', 'VIA',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(7, 'XALOSTOC', 'XAL',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(8, 'CAMPESTRE', 'CAM',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(10, 'QUERETARO', 'QUE',6,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(11, 'C. QUERETARO', 'CAQ',6,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(12, 'SAN JUAN DEL RIO', 'SJR',6,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(13, 'SAN CAYETANO', 'SCY',6,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(14, 'HUICHAPAN', 'HUC',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(16, 'MIXQUIAHUALA', 'MIX',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(17, 'PACHUCA', 'PAC',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(18, 'SAUCILLO', 'SAU',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(19, 'TEXCOCO', 'TEX',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(20, 'JUAREZ TEXCOCO', 'JTX',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(22, 'SAN JOSE', 'JOS', 3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(23, 'CUAUTLA', 'CUA',4,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(24, 'GALEANA', 'GAL',4,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(25, 'TEHUACAN', 'TEH',5,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(26, 'HUIXCOLOTLA', 'HCT',5,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(27, 'PUEBLA', 'PUE',5,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(28, 'CHOLULA', 'CHO',5,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(29, 'SAN MARTIN', 'MAR',5,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(30, 'APIZACO', 'APZ',7,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(31, 'CALPULALPAN', 'CAL',7,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(32, 'HUIXTOCO', 'HUX',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(33, 'IXTPALUCA', 'IXT',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(34, 'ZARAGOZA', 'ZAR',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(35, 'CHALCO', 'CHA',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(36, 'JARDINES ', 'JCH',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(37, 'TLAHUAC', 'TLA',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(38, 'TULYEHUALCO', 'TUL',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(39, 'NATIVITAS', 'NAT',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(40, 'TLAPACOYA', 'TLP',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(41, 'AYOTLA', 'AYO',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(42, 'NEZA', 'NEZ',1,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(43, 'CHAPINGO 2', 'CP2',3,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(45, 'ACTOPAN', 'ACT',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(46, 'TULA', 'TUA',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(47, 'TEPEJI CENTRO', 'TPC',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(48, 'CORPORATIVO', 'COR',8,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(49, 'AMEALCO', 'AME',6,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(50, 'TEPEJI SAN MATEO', 'SMA',2,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(51, 'HUAMANTLA', 'HUA',7,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1),
(52, 'TLAXCALA', 'TLX',7,'128.128.128.1','pv_sinfonia','sinfonia_user','P@ssword1.',GETDATE(),1)

SET IDENTITY_INSERT [dbo].[sucursal] OFF
GO