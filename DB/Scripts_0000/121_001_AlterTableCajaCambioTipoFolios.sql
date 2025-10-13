alter table caja drop constraint DF_caja_folio_dia_retiro_actual
alter table caja alter column folio_retiro_actual nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dia_retiro_actual]  DEFAULT (('0')) FOR [folio_retiro_actual]

alter table caja drop constraint [DF_caja_folio_corte_actual]
alter table caja alter column [folio_corte_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_corte_actual]  DEFAULT (('0')) FOR [folio_corte_actual]

alter table caja drop constraint [DF_caja_folio_ticket_actual]
alter table caja alter column [folio_ticket_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_ticket_actual]  DEFAULT (('0')) FOR [folio_ticket_actual]

alter table caja drop constraint [DF_caja_folio_factura_actual]
alter table caja alter column [folio_factura_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_factura_actual]  DEFAULT (('0')) FOR [folio_factura_actual]

alter table caja drop constraint [DF_caja_folio_cotizacion_actual]
alter table caja alter column [folio_cotizacion_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_cotizacion_actual]  DEFAULT (('0')) FOR [folio_cotizacion_actual]

alter table caja drop constraint [DF_caja_folio_dev_cli_actual]
alter table caja alter column [folio_dev_cli_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dev_cli_actual]  DEFAULT (('0')) FOR [folio_dev_cli_actual]

alter table caja drop constraint [DF_caja_folio_compra_actual]
alter table caja alter column [folio_compra_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_compra_actual]  DEFAULT (('0')) FOR [folio_compra_actual]

alter table caja drop constraint [DF_caja_folio_dev_prov_actual]
alter table caja alter column [folio_dev_prov_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_dev_prov_actual]  DEFAULT (('0')) FOR [folio_dev_prov_actual]

alter table caja drop constraint [DF_caja_folio_aju_ent_actual]
alter table caja alter column [folio_aju_ent_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_aju_ent_actual]  DEFAULT (('0')) FOR [folio_aju_ent_actual]

alter table caja drop constraint [DF_caja_folio_aju_sal_actual]
alter table caja alter column [folio_aju_sal_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_aju_sal_actual]  DEFAULT (('0')) FOR [folio_aju_sal_actual]

alter table caja drop constraint [DF_caja_folio_trans_ent_actual]
alter table caja alter column [folio_trans_ent_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_ent_actual]  DEFAULT (('0')) FOR [folio_trans_ent_actual]

alter table caja drop constraint [DF_caja_folio_trans_sal_actual]
alter table caja alter column [folio_trans_sal_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_sal_actual]  DEFAULT (('0')) FOR [folio_trans_sal_actual]

alter table caja drop constraint [DF_caja_folio_trans_inter_ent_actual]
alter table caja alter column [folio_trans_alm_ent_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_inter_ent_actual]  DEFAULT (('0')) FOR [folio_trans_alm_ent_actual]

alter table caja drop constraint [DF_caja_folio_trans_inter_sal_actual]
alter table caja alter column [folio_trans_alm_sal_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_trans_inter_sal_actual]  DEFAULT (('0')) FOR [folio_trans_alm_sal_actual]

alter table caja drop constraint [DF_caja_folio_cons_int_actual]
alter table caja alter column [folio_cons_int_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_cons_int_actual]  DEFAULT (('0')) FOR [folio_cons_int_actual]

alter table caja drop constraint [DF_caja_folio_gastos_actual]
alter table caja alter column [folio_gastos_actual] nvarchar(12) not null
ALTER TABLE [dbo].[caja] ADD  CONSTRAINT [DF_caja_folio_gastos_actual]  DEFAULT (('0')) FOR [folio_gastos_actual]


