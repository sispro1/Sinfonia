using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using WindowsForms.PuntoDeVenta;
using Microsoft.Reporting.WinForms;

namespace WindowsForms.Auditoria
{
	public partial class CaratulaAuditoria : Form
	{
		private string IDAuditoria = "";

		public CaratulaAuditoria(string IDAuditoria)
		{
			InitializeComponent();
			this.IDAuditoria = IDAuditoria;
		}

		private void CaratulaAuditoria_Load(object sender, EventArgs e)
		{
			rvReporte.Clear();
			DatosCaratulaBindingSource.DataSource = GenerarCaratula(IDAuditoria);

			rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
			rvReporte.ZoomMode = ZoomMode.Percent;
			rvReporte.ZoomPercent = 100;


			rvReporte.RefreshReport();
		}

		private static List<DatosCaratula> GenerarCaratula(string IDAuditoria)
		{
			List<DatosCaratula> reporte = new List<DatosCaratula>();

			Conexion.SqlServer bd = new Conexion.SqlServer();


			//string caratula = "SELECT fam.clave, fam.descripcion, SUM( case when alm.id_almacen = '2' then (ISNULL((ex_total_conteo / relacion_venta) - ex_auditoria , 0) * relacion_venta) * (costo_ultimo / relacion_venta) else ISNULL(diferencia, 0) * (costo_ultimo / relacion_venta), 2) end ) AS 'importe' FROM auditoria_detalle aud INNER JOIN articulo art ON aud.id_articulo = art.id_articulo INNER JOIN familia fam ON art.id_familia = fam.id_familia INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen WHERE id_auditoria = 2045  GROUP BY fam.clave, fam.descripcion ";



			string caratula = "select " +
			                  "fam.clave," +
							  "fam.descripcion, " +
							  "SUM( case when alm.id_almacen = '2' " +
							  "then(ISNULL((ex_total_conteo / relacion_venta) - ex_auditoria, 0) * relacion_venta) * (costo_ultimo / relacion_venta) " +
							  "else ISNULL(ex_total_conteo - ex_auditoria, 0) * (costo_ultimo / relacion_venta) end) AS 'importe' " +
							  "FROM auditoria_detalle aud " +
							  "INNER JOIN articulo art ON aud.id_articulo = art.id_articulo " +
							  "INNER JOIN familia fam ON art.id_familia = fam.id_familia " +
							  "INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen " +
							  "WHERE id_auditoria = '" + IDAuditoria + "' " +
							  "GROUP BY fam.clave, fam.descripcion " ;
			                  



			//string caratula = "SELECT " +
			//					"fam.clave, " +
			//					"fam.descripcion, " +
			//					"SUM( " +
			//					"case when alm.id_almacen = '2' then " +
			//					"(ISNULL((ex_total_conteo / relacion_venta) - ex_auditoria , 0) * relacion_venta) * (costo_ultimo / relacion_venta) " +
			//					"else " +
			//					"ISNULL(diferencia, 0) * (costo_ultimo / relacion_venta), 2) end " +
			//					") " +
			//					"AS 'importe' " +
			//					"FROM auditoria_detalle aud " +
			//					"INNER JOIN articulo art ON aud.id_articulo = art.id_articulo " +
			//					"INNER JOIN familia fam ON art.id_familia = fam.id_familia " +
			//					"INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen " +
			//					"WHERE id_auditoria = '" + IDAuditoria + "' " +
			//					"GROUP BY fam.clave, fam.descripcion ";

			bd.Conectar();

			SqlDataReader dr = bd.consulta_sql(caratula);

			while (dr.Read())
			{
				DatosCaratula item = new DatosCaratula
				{
					clave		   = dr[0].ToString(),
					descripcion	   = dr[1].ToString(),
					importe        = Convert.ToDouble(dr[2].ToString()),
					
				};
				reporte.Add(item);
			}

			dr.Close();
			bd.Cerrar();

			return reporte;
		}
	}
}