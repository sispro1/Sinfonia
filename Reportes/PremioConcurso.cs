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
    public partial class PremioConcurso : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);
        

        public PremioConcurso()
        {
            InitializeComponent();
        }

        private void RecargasTelefonicas_Load(object sender, EventArgs e)
        {
            dtpFi.Value = DateTime.Now;
            //dtpFf.Value = DateTime.Now;
            var bmp     = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon   = Icon.FromHandle(bmp.GetHicon());
            //this.rvReporte.RefreshReport();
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

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            if (ldc.ThreadState == ThreadState.Unstarted)
            {
                ldc.Start();
            }

            if (ldc.ThreadState == ThreadState.Stopped)
            {
                ldc              = new Thread(loader.Cerrar);
                ldc.IsBackground = true;
                ldc.Start();
            }

            dtpFi.Value = DateTime.Now;
            //dtpFf.Value = DateTime.Now;
            rvReporte.Clear();
        }

        private static List<DatosConcurso> GeneraReporte(string fi,ref string mes)
        {
            List<DatosConcurso> reporte = new List<DatosConcurso>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                //string sql = "SELECT FORMAT(rv.fecha, 'dd/MM/yyyy') AS 'Fecha',FORMAT(rv.fecha, 'HH:mm:ss') AS 'Hora', " +
                //             "ISNULL(cj.no_caja, '0') AS 'Caja',ISNULL(folio, '-----') AS 'Folio',rc.nom AS 'Compañia', " +
                //             "art.clave AS 'Clave',tel AS 'Telefono',ISNULL(ma.total_neto, 0) AS 'Importe',re.nom AS 'Estado', " +
                //             "CASE WHEN rv.op_authorization = '' THEN '-----' ELSE rv.op_authorization END AS 'Autorizacion', " +
                //             "rv.rcode_description AS 'Observaciones',rp.sku AS 'SKU' FROM recargas_ventas rv " +
                //             "INNER JOIN recargas_prods rp ON rv.id_prod = rp.id_prod INNER JOIN recargas_estado re ON rv.id_estado = re.id_estado " +
                //             "INNER JOIN recargas_comp rc ON rp.id_comp = rc.id_comp LEFT JOIN movimiento_almacen ma ON rv.id_movimiento_almacen = ma.id_movimiento_almacen " +
                //             "LEFT JOIN articulo art ON art.id_articulo = rp.id_articulo LEFT JOIN caja cj ON ma.id_caja = cj.id_caja " +
                //             "WHERE CONVERT(DATE, rv.fecha) BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY rv.fecha DESC";


                string sql2 = "select         sum(round(mad.importe, 2)) as 'Total_Vendido',		count(mad.id_movimiento_almacen_detalle) as 'No Recargas',		id_usuario_logueado as 'idUsuario',		u.nombre as 'nombre',		u.clave ,UPPER((SELECT DATENAME(MONTH, '" + fi + "') ))AS 'Mes'       from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen = ma.id_movimiento_almacen        inner join usuario u on ma.id_usuario_logueado = u.id_usuario        where id_articulo IN(select id_articulo from articulo where id_linea_negocio = 12)        and Month( fecha_registro ) = Month('" + fi + "')         group by id_usuario_logueado, nombre, clave";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql2);

                while (dr.Read())
                {
                    DatosConcurso item = new DatosConcurso
                    {
                        TotalVendido = Convert.ToDecimal(dr[0].ToString()),
                        idUsuario  = dr[2].ToString(),
                        nombre  = dr[3].ToString(),
                        clave = dr[4].ToString(),
                        ganancia   = obtenerGanancia(Convert.ToDecimal(dr[0].ToString())) ,
                        NoRecargas= Convert.ToInt32(dr[1].ToString()),
                        Mes= dr[5].ToString(),
                    };

                    reporte.Add(item);

                    mes = item.Mes;
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos de recarga");
            }

            return reporte;
        }

        private static decimal obtenerGanancia(decimal totalVendido)
        {
            decimal Ganancia = 0;

            if (totalVendido > 5000)
            {
                decimal multiplicador = Math.Truncate(totalVendido / 5000);

                Ganancia = multiplicador * 100;

                decimal resta = totalVendido - (multiplicador * 5000);

                decimal multi2 = Math.Truncate(totalVendido % 5000 / 1000);

                Ganancia = Ganancia + (multi2 * 10);
            }
            else
            {
                decimal multiplicador = Math.Truncate(totalVendido / 1000);

                Ganancia = 10 * multiplicador;
            }

            return Ganancia;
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
                    lda              = new Thread(loader.Abrir);
                    lda.IsBackground = true;
                    lda.Start();
                }

                rvReporte.Clear();

                DateTime dfi    = dtpFi.Value;
               // DateTime dff    = dtpFf.Value;
                string fi       = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
               // string ff       = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string sucursal = "ABARROTES CASA VARGAS SUCURSAL " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

               
                string mes = "";

                DatosConcursoBindingSource.DataSource = GeneraReporte(fi ,ref mes );
                param.Add(new ReportParameter("sucursal", sucursal));
                string mes2 = Convert.ToDateTime(fi).ToString("MMMM");
                string mes3 = Convert.ToDateTime(fi).ToString ("MMMM", CultureInfo.CreateSpecificCulture("es-MX"));
                param.Add(new ReportParameter("fi", mes3.ToUpper() + " GENERADO EL "+DateTime.Now));
                //  param.Add(new ReportParameter("ff", dtpFf.Text));

                rvReporte.LocalReport.SetParameters(param);

                rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
                rvReporte.ZoomMode    = ZoomMode.Percent;
                rvReporte.ZoomPercent = 100;
                rvReporte.RefreshReport();

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc              = new Thread(loader.Cerrar);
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
                    ldc              = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }

                MessageBox.Show("No se genero el reporte de recargas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}