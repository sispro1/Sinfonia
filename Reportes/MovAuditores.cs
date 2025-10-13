using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Microsoft.Reporting.WinForms;
using System.Globalization;

namespace Reportes
{
    public partial class MovAuditores : Form
    {
        static Loader loader = new Loader();
        Thread lda = new Thread(loader.Abrir);
        Thread ldc = new Thread(loader.Cerrar);
        bool esConsumoInterno = false;

        public MovAuditores()
        {
            InitializeComponent();
            GetAuditores();
        }
        public MovAuditores(bool bConsumoInterno)
        {
            InitializeComponent();
            GetAuditores();
            esConsumoInterno = true;
            this.Text = "Reporte de Consumo Interno";
        }

        private void MovAuditores_Load(object sender, EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            var bmp = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void GetAuditores()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items = new ComboboxItem();
                ComboboxItem item0 = new ComboboxItem();
                ComboboxItem item1 = new ComboboxItem();

                item0.Text = "TODOS LOS AUDITORES";
                item0.Value = "1";
                item1.Text = "TODOS LOS USUARIOS";
                item1.Value = "0";

                cbAuditores.Items.Add(item0);
                cbAuditores.Items.Add(item1);

                string sql = "SELECT id_usuario,CONCAT(nombre,' (',clave,')') AS 'Usuario' FROM usuario WHERE id_perfil IN (2,3,10,14,15) ORDER BY clave,nombre ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text = dr[1].ToString();
                    item.Value = dr[0].ToString();

                    cbAuditores.Items.Add(item);
                }

                cbAuditores.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de familias", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            if (ldc.ThreadState == ThreadState.Unstarted)
            {
                ldc.Start();
            }

            if (ldc.ThreadState == ThreadState.Stopped)
            {
                ldc = new Thread(loader.Cerrar);
                ldc.IsBackground = true;
                ldc.Start();
            }

            dtpFi.Value = DateTime.Now;
            dtpFf.Value = DateTime.Now;
            cbAuditores.SelectedIndex = 0;
            rvReporte.Clear();
        }

        private static List<DatosMovAuditores> GenerarReporte(string param, string fi, string ff, bool esConSumoInterno)
        {
            List<DatosMovAuditores> reporte = new List<DatosMovAuditores>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = String.Empty;
                if (!esConSumoInterno)
                {
                    sql = "SELECT FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha',FORMAT(fecha_registro, 'HH:mm') AS 'Hora',usr.nombre AS 'Nombre De Usuario', mat.clave AS 'Tipo', folio AS 'Folio', CASE WHEN observaciones = NULL THEN '' ELSE REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), '') END AS 'Observaciones', alm.clave AS 'Almacen', fam.clave AS 'Familia',ln.clave as 'Linea',art.clave AS 'Clave',cantidad AS 'Cantidad',um.descripcion AS 'Unidad',round (Convert(decimal(18,4),mad.costo/cantidad),4) AS 'Costo Unitario', case when mat.clave IN ('s','H') then mad.costo * -1 else mad.costo END AS ValorCosto, art.desc_mayoreo FROM movimiento_almacen ma LEFT JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen LEFT JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo LEFT JOIN articulo art ON mad.id_articulo = art.id_articulo LEFT JOIN usuario usr ON usr.id_usuario = ma.id_usuario_logueado LEFT JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida LEFT JOIN almacen alm ON mad.id_almacen = alm.id_almacen LEFT JOIN familia fam ON art.id_familia = fam.id_familia LEFT JOIN perfil per ON per.id_perfil = usr.id_perfil inner join linea_negocio ln on art.id_linea_negocio=ln.id_linea_negocio " +
                                "WHERE " + param + " mat.clave IN ('E', 'S', 'J', 'H') and cantidad>0 AND CONVERT(DATE, fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "'  ORDER BY fecha_registro ASC";

                }
                else
                {
                    sql = "SELECT FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha',FORMAT(fecha_registro, 'HH:mm') AS 'Hora',usr.nombre AS 'Nombre De Usuario', mat.clave AS 'Tipo', folio AS 'Folio', " +
                                "CASE WHEN observaciones = NULL THEN '' ELSE REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), '') END AS 'Observaciones', alm.clave AS 'Almacen', " +
                                "fam.clave AS 'Familia',ln.clave as 'Linea',art.clave AS 'Clave',cantidad AS 'Cantidad',um.descripcion AS 'Unidad',CONVERT(NUMERIC(10, 2), ROUND((art.costo_ultimo/art.relacion_venta), 2)) AS 'Costo Unitario', " +
                                "case when mat.clave IN ('s','H') then (cantidad*(CONVERT(NUMERIC(10, 2), ROUND((art.costo_ultimo/art.relacion_venta), 2)))) * -1 else (cantidad*(CONVERT(NUMERIC(10, 2), ROUND((art.costo_ultimo/art.relacion_venta), 2)))) END AS ValorCosto " +
                                "art.desc_mayoreo FROM movimiento_almacen ma LEFT JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen LEFT JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo " +
                                "LEFT JOIN articulo art ON mad.id_articulo = art.id_articulo LEFT JOIN usuario usr ON usr.id_usuario = ma.id_usuario_logueado LEFT JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida " +
                                "LEFT JOIN almacen alm ON mad.id_almacen = alm.id_almacen LEFT JOIN familia fam ON art.id_familia = fam.id_familia LEFT JOIN perfil per ON per.id_perfil = usr.id_perfil inner join linea_negocio ln on art.id_linea_negocio=ln.id_linea_negocio " +
                                "WHERE " + param + " mat.clave IN ('I') AND CONVERT(DATE, fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY fecha_registro ASC";


                }

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosMovAuditores item = new DatosMovAuditores
                    {
                        fecha = dr[0].ToString(),
                        hora = dr[1].ToString(),
                        auditor = dr[2].ToString(),
                        movimiento = dr[3].ToString(),
                        folio = dr[4].ToString(),
                        observaciones = dr[5].ToString(),
                        almacen = dr[6].ToString(),
                        familia = dr[7].ToString(),
                        linea = dr[8].ToString(),
                        articulo = dr[9].ToString(),
                        cantidad = Convert.ToDecimal(dr[10].ToString()),
                        unidad = dr[11].ToString(),
                        costo = Convert.ToDecimal(dr[12].ToString()),
                        total = Convert.ToDecimal(dr[13].ToString()),
                        descr = dr[14].ToString()
                    };

                    reporte.Add(item);
                }

                dr.Close();
                bd.Cerrar();
            }
            catch (Exception ex)
            {
                throw new Exception("No se cargo los datos del reporte");
            }

            return reporte;
        }

        private void GenerarTotales(string param, string fi, string ff, bool esConsumoInterno)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                dgvTotales.Rows.Clear();
                dgvTotales.Columns.Clear();
                dgvTotales.Columns.Add("familia", "Familia");
                dgvTotales.Columns.Add("costo", "Costo Total Por Familia");

                string sql = String.Empty;
                if (!esConsumoInterno)
                {
                    sql = "SELECT fam.clave AS 'Familia',SUM(CONVERT(NUMERIC(10, 2),ROUND(CASE WHEN mat.clave  IN ('s','H') THEN mad.costo * -1 ELSE mad.costo END, 2))) AS 'Costo Total' " +
                                 "FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                                 "INNER JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo INNER JOIN articulo art ON mad.id_articulo = art.id_articulo " +
                                 "INNER JOIN usuario usr ON usr.id_usuario = ma.id_usuario_logueado INNER JOIN familia fam ON art.id_familia = fam.id_familia " +
                                 "INNER JOIN perfil per ON per.id_perfil = usr.id_perfil WHERE " + param + " mat.clave IN ('E', 'S', 'J', 'H') and cantidad>0 AND CONVERT(DATE, fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' " +
                                 "GROUP BY fam.clave ORDER BY fam.clave ASC;";
                }
                else
                {

                    sql = "SELECT fam.clave AS 'Familia',SUM(CONVERT(NUMERIC(10, 2),ROUND(CASE WHEN mat.clave  IN ('s','H') THEN( mad.costo * -1) ELSE (mad.costo) END, 2))) AS 'Costo Total' " +
                                 "FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                                 "INNER JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo INNER JOIN articulo art ON mad.id_articulo = art.id_articulo " +
                                 "INNER JOIN usuario usr ON usr.id_usuario = ma.id_usuario_logueado INNER JOIN familia fam ON art.id_familia = fam.id_familia " +
                                 "INNER JOIN perfil per ON per.id_perfil = usr.id_perfil WHERE " + param + " mat.clave IN ('I') AND CONVERT(DATE, fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' " +
                                 "GROUP BY fam.clave ORDER BY fam.clave ASC;";
                }

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    dgvTotales.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString()
                    );
                }

                decimal total = 0;

                foreach (DataGridViewRow row in dgvTotales.Rows)
                {
                    total = total + Convert.ToDecimal(row.Cells["costo"].Value.ToString());
                }

                if (total != 0)
                {
                    dgvTotales.Rows.Add(
                        "",
                        total.ToString()
                    );
                }

                foreach (DataGridViewColumn dgvt in dgvTotales.Columns)
                {
                    dgvt.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                foreach (DataGridViewRow row in dgvTotales.Rows)
                {
                    row.Cells["costo"].Value = string.Format(CultureInfo.InvariantCulture, "{0:0,0.00}", Convert.ToDecimal(row.Cells["costo"].Value.ToString()));
                }

                dr.Close();
                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los totales del reporte");
            }
        }

        private void cmdGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                if (lda.ThreadState == ThreadState.Stopped)
                {
                    lda = new Thread(loader.Abrir);
                    lda.IsBackground = true;
                    lda.Start();
                }

                rvReporte.Clear();

                DateTime dfi = dtpFi.Value;
                DateTime dff = dtpFf.Value;
                string fi = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string idAud = (cbAuditores.SelectedItem as ComboboxItem).Value.ToString();
                string nom = cbAuditores.Text;
                string str = "";
                string sucursal = "ABARROTES CASA VARGAS SUCURSAL " + Sesion.usuario.sucursal;

                switch (idAud)
                {
                    case "0":
                        str = "";
                        break;

                    case "1":
                        str = " per.id_perfil IN (10,14,15) AND ";
                        break;

                    default:
                        str = " usr.id_usuario=" + idAud + " AND ";
                        break;
                }

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));
                param.Add(new ReportParameter("fecha", dtpFi.Text));
                param.Add(new ReportParameter("nom", nom.ToUpper()));

                rvReporte.LocalReport.SetParameters(param);

                DatosMovAuditoresBindingSource.DataSource = GenerarReporte(str, fi, ff, esConsumoInterno);

                rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
                rvReporte.ZoomMode = ZoomMode.Percent;
                rvReporte.ZoomPercent = 100;

                rvReporte.RefreshReport();

                GenerarTotales(str, fi, ff, esConsumoInterno);

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }

                MessageBox.Show("No se genero el reporte del kardex", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
