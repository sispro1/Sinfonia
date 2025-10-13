using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Microsoft.Reporting.WinForms;

namespace Reportes
{
    public partial class Sello : Form
    {
        static Loader loader = new Loader();
        Thread lda = new Thread(loader.Abrir);
        Thread ldc = new Thread(loader.Cerrar);

        public Sello()
        {
            InitializeComponent();
        }

        private void RepDevCliente_Load(object sender, EventArgs e)
        {
            // getTipos();

            //dtpFi.Value = DateTime.Now;
            ////dtpFf.Value = DateTime.Now;
            //var bmp = new Bitmap(Reportes.Properties.Resources.sinfonia);
            //this.Icon = Icon.FromHandle(bmp.GetHicon());

            //List<ReportParameter> param = new List<ReportParameter>();

            //        param.Add(new ReportParameter("sucursal", ""));
            //        param.Add(new ReportParameter("fi", ""));
            //        param.Add(new ReportParameter("ff", ""));

            //        rvReporte.LocalReport.SetParameters(param);

            //rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
            //rvReporte.ZoomMode = ZoomMode.Percent;
            //rvReporte.ZoomPercent = 100;
            //rvReporte.RefreshReport();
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

        //private void getTipos()
        //{
        //    ComboboxItem item1 = new ComboboxItem();

        //    item1.Text  = "Devoluciones Registradas";
        //    item1.Value = "0";

        //    cbTipo.Items.Add(item1);

        //    ComboboxItem item2 = new ComboboxItem();

        //    item2.Text  = "Devoluciones Parciales";
        //    item2.Value = "1";

        //    cbTipo.Items.Add(item2);

        //    cbTipo.SelectedIndex = 0;
        //}

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        //private void cmdLimpiar_Click(object sender, EventArgs e)
        //{
        //    if (ldc.ThreadState == ThreadState.Unstarted)
        //    {
        //        ldc.Start();
        //    }

        //    if (ldc.ThreadState == ThreadState.Stopped)
        //    {
        //        ldc              = new Thread(loader.Cerrar);
        //        ldc.IsBackground = true;
        //        ldc.Start();
        //    }

        //    cbTipo.SelectedIndex = 0;
        //    dtpFi.Value          = DateTime.Now;
        //    dtpFf.Value          = DateTime.Now;
        //    rvReporte.Clear();
        //}

        //private void cmdGenerar_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (lda.ThreadState == ThreadState.Unstarted)
        //        {
        //            lda.Start();
        //        }

        //        if (lda.ThreadState == ThreadState.Stopped)
        //        {
        //            lda              = new Thread(loader.Abrir);
        //            lda.IsBackground = true;
        //            lda.Start();
        //        }

        //        rvReporte.Clear();

        //        DateTime dfi    = dtpFi.Value;
        //        DateTime dff    = dtpFf.Value;
        //        string fi       = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
        //        string ff       = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
        //        string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;
        //        string tipo     = (cbTipo.SelectedItem as ComboboxItem).Value.ToString();
        //        string str      = "";

        //        if (tipo == "1")
        //        {
        //            str = " Estado='Venta' AND ";
        //        }

        //        List<ReportParameter> param = new List<ReportParameter>();

        //        param.Add(new ReportParameter("sucursal", sucursal));
        //        param.Add(new ReportParameter("fi", dtpFi.Text));
        //        param.Add(new ReportParameter("ff", dtpFf.Text));

        //        rvReporte.LocalReport.SetParameters(param);

        //        DatosDevClienteBindingSource.DataSource = GeneraReporte(fi, ff, str);

        //        rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
        //        rvReporte.ZoomMode    = ZoomMode.Percent;
        //        rvReporte.ZoomPercent = 100;
        //        rvReporte.RefreshReport();

        //        if (ldc.ThreadState == ThreadState.Unstarted)
        //        {
        //            ldc.Start();
        //        }

        //        if (ldc.ThreadState == ThreadState.Stopped)
        //        {
        //            ldc              = new Thread(loader.Cerrar);
        //            ldc.IsBackground = true;
        //            ldc.Start();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        if (ldc.ThreadState == ThreadState.Unstarted)
        //        {
        //            ldc.Start();
        //        }

        //        if (ldc.ThreadState == ThreadState.Stopped)
        //        {
        //            ldc              = new Thread(loader.Cerrar);
        //            ldc.IsBackground = true;
        //            ldc.Start();
        //        }

        //        MessageBox.Show("No se genero el reporte de devoluciones de cliente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //private static List<DatosDevCliente> GeneraReporte(string fi, string ff,string param)
        //{
        //    List<DatosDevCliente> reporte = new List<DatosDevCliente>();

        //    try
        //    {
        //        Conexion.SqlServer bd = new Conexion.SqlServer();

        //        string sql = "SELECT * FROM (SELECT fecha_registro, FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'Fecha', " +
        //                     "FORMAT(fecha_registro, 'HH:mm:ss') AS 'Hora',folio AS 'Folio',referencia AS 'Referencia', " +
        //                     "art.clave AS 'Clave',CASE WHEN mad.id_almacen=1 THEN art.desc_super ELSE art.desc_mayoreo END " +
        //                     "AS 'Descripcion',mad.cantidad AS 'Cantidad', um.descripcion AS 'Unidad',mad.subtotal AS 'Subtotal', " +
        //                     "mad.iva AS 'IVA',mad.ieps AS 'IEPS',mad.importe AS 'Importe',dbo.fnEstadoDevolucion(art.id_articulo, referencia) " +
        //                     "AS 'Estado' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON " +
        //                     "ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo " +
        //                     "INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida WHERE id_movimiento_almacen_tipo = 7) tabla " +
        //                     "WHERE " + param + " CONVERT(DATE, fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' ORDER BY fecha_registro DESC;";

        //        bd.Conectar();

        //        SqlDataReader dr = bd.consulta_sql(sql);

        //        while (dr.Read())
        //        {
        //            DatosDevCliente item = new DatosDevCliente
        //            {
        //                fecha       = dr[1].ToString(),
        //                hora        = dr[2].ToString(),
        //                folio       = dr[3].ToString(),
        //                referencia  = dr[4].ToString(),
        //                clave       = dr[5].ToString(),
        //                descripcion = dr[6].ToString(),
        //                cantidad    = Convert.ToDecimal(dr[7].ToString()),
        //                unidad      = dr[8].ToString(),
        //                subtotal    = Convert.ToDecimal(dr[9].ToString()),
        //                iva         = Convert.ToDecimal(dr[10].ToString()),
        //                ieps        = Convert.ToDecimal(dr[11].ToString()),
        //                Importe     = Convert.ToDecimal(dr[12].ToString()),
        //                estado      = dr[13].ToString()
        //            };

        //            reporte.Add(item);
        //        }

        //        bd.Cerrar();
        //    }
        //    catch (Exception)
        //    {
        //        throw new Exception("No se cargo los datos de devoluciones");
        //    }

        //    return reporte;
        //}
    }
}