using System;
using System.Collections;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Profact.TimbraCFDI33;
using System.IO;
using System.Xml.Serialization;

namespace Facturacion
{
    public partial class NotaGlobal : Form
    {
        private int bandera = 0;
        private int idfac = 0;
        private int idcon = 0;
        private int ta = 0;
        private decimal tu = 0;
        private decimal de = 0;
        private decimal st = 0;
        private decimal iva = 0;
        private decimal ieps = 0;
        private decimal tl = 0;
        private string tickets = "";
        private int id_sesion = Sesion.usuario.idUsuario;

        private Stack idma = new Stack();
        private DatosFacturacion.Receptor receptor = new DatosFacturacion.Receptor();
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();
        private DatosFacturacion.Comprobante comprobante = new DatosFacturacion.Comprobante();
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();
        private DatosFacturacion.Concepto[] concepto;

        public NotaGlobal()
        {
            InitializeComponent();
            GetRelacionCFDI();
            GetEmisor();
            actualizar_totales();
            txtTicket.KeyDown += new KeyEventHandler(cmdAgregarTicket_KeyDown);
        }

        private void NotaGlobal_Load(object sender, EventArgs e)
        {
            cmdQuitar.Visible = false;
            var bmp = new Bitmap(Facturacion.Properties.Resources.sinfonia);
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

        private void Limpiar_Todo()
        {
            dgwArt.Rows.Clear();
            limpiar_totales();

            cmbRel.SelectedIndex = 0;
            tickets = "";
            comprobante = new DatosFacturacion.Comprobante();
            concepto = new DatosFacturacion.Concepto[1];
        }

        private void limpiar_totales()
        {
            ta = 0;
            tu = 0;
            de = 0;
            st = 0;
            iva = 0;
            ieps = 0;
            tl = 0;

            actualizar_totales();
        }

        private void actualizar_totales()
        {
            txtTA.Text = ta.ToString();
            txtTU.Text = tu.ToString();
            txtDE.Text = string.Format("{0:C2}", de);
            txtST.Text = string.Format("{0:C2}", st);
            txtIVA.Text = string.Format("{0:C2}", iva);
            txtIEPS.Text = string.Format("{0:C2}", ieps);
            txtTL.Text = string.Format("{0:C2}", (st + iva + ieps) - de);
        }

        private void GetEmisor()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado," +
                             "password_key FROM configuracion_facturacion WHERE id_configuracion_facturacion = 1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc = dr[0].ToString();
                    emisor.Nombre = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial = dr[3].ToString();
                    emisor.Contrasena = dr[4].ToString();
                    emisor.RutaCer = dr[5].ToString();
                    emisor.RutaKey = dr[6].ToString();
                    emisor.RutaGuardado = dr[7].ToString();
                    emisor.PwdKey = dr[8].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetIdFacturacion(string id_consolidacion)
        {
            int idf = 0;

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT f.id_facturacion FROM consolidacion c INNER JOIN facturacion f ON " +
                             "c.id_facturacion = f.id_facturacion WHERE c.id_consolidacion = " + id_consolidacion;

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    idf = Convert.ToInt32(dr[0].ToString());
                }

                bd.Cerrar();

                return idf;
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo relaciones entre CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return idf;
            }
        }

        private void GetRelacionCFDI()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items = new ComboboxItem();

                items.Text = "Seleccioné una relación de CFDI";
                items.Value = "0";

                cmbRel.Items.Add(items);

                string sql = "SELECT clave_sat,descripcion FROM relacion_cfdi WHERE activo=1 ORDER BY descripcion ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text = dr[1].ToString();
                    item.Value = dr[0].ToString();

                    cmbRel.Items.Add(item);
                }

                cmbRel.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo relaciones entre CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void cmdLimpiarVenta_Click(object sender, EventArgs e)
        {
            Limpiar_Todo();
        }

        private void cmdAgregarTicket_Click(object sender, EventArgs e)
        {
            string folio = txtTicket.Text;

            if (folio.Length > 0)
            {
                agregar_ticket(folio);
            }
            else
            {
                MessageBox.Show("Escriba un ticket válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdAgregarTicket_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string folio = txtTicket.Text.Trim();

                if (folio.Length > 0)
                {
                    agregar_ticket(folio);
                }
                else
                {
                    MessageBox.Show("Escriba un ticket válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void agregar_ticket(string folio)
        {
            try
            {
                if (bandera > 3)
                {
                    MessageBox.Show("Por seguridad no se pueden agregar más de 3 tickets", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTicket.Clear();
                    txtTicket.Focus();
                }
                else
                {
                    if (BuscarTicketGrid(folio))
                    {
                        MessageBox.Show("El ticket ya fue agregado en la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtTicket.Clear();
                        txtTicket.Focus();
                    }
                    else
                    {
                        if (BuscarTicketNotaExistente(folio))
                        {
                            MessageBox.Show("El ticket ya tiene nota de crédito vigente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTicket.Clear();
                            txtTicket.Focus();
                        }
                        else
                        {
                            Conexion.SqlServer bd = new Conexion.SqlServer();

                            //Solo sirve para usar el folio de la devolucion D###### en casos especiales
                            /*string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                                         "SUM(cantidad) AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 2), costo_unitario, 2) END AS 'Costo Unitario', " +
                                         "SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.subtotal, 2) END) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA', " +
                                         "SUM(CONVERT(NUMERIC(20, 2), iva, 2)) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',SUM(CONVERT(NUMERIC(20, 2), ieps, 2)) AS 'IEPS',SUM(CONVERT(NUMERIC(20, 2), importe, 2)) AS 'Importe', " +
                                         "art.clave_sat AS 'Clave Articulo SAT',SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END) AS 'Descuento',ISNULL(id_facturacion, '0') AS 'ID Facturacion', " +
                                         "ISNULL(id_consolidacion, '0') AS 'ID Consolidacion','EFECTIVO' 'Forma Pago','01' AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion', " +
                                         "ma.id_movimiento_almacen AS 'IDMA' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida " +
                                         "INNER JOIN articulo art ON mad.id_articulo = art.id_articulo WHERE ma.folio = '" + folio + "' GROUP BY ma.fecha_registro,ma.folio,art.clave,art.desc_mayoreo,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps, " +
                                         "art.clave_sat,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen;";*/

                            //Solo sirve para usar el folio de venta en cualquier factura
                            /*string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                                         "SUM(cantidad) AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 2), costo_unitario, 2) END AS 'Costo Unitario', " +
                                         "SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.subtotal, 2) END) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA', " +
                                         "SUM(CONVERT(NUMERIC(20, 2), iva, 2)) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',SUM(CONVERT(NUMERIC(20, 2), ieps, 2)) AS 'IEPS',SUM(CONVERT(NUMERIC(20, 2), importe, 2)) AS 'Importe', " +
                                         "art.clave_sat AS 'Clave Articulo SAT',SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END) AS 'Descuento',ISNULL(id_facturacion, '0') AS 'ID Facturacion', " +
                                         "ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal,'SERIE_FACTURACION') AS 'Serie Facturacion',dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion', " +
                                         "ma.id_movimiento_almacen AS 'IDMA' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida " +
                                         "INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE fecha_devuelto IS NULL AND " +
                                         "id_movimiento_almacen_tipo = 12 AND ma.folio = '" + folio + "' AND mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC) " +
                                         "GROUP BY ma.fecha_registro,ma.folio,art.clave,art.desc_mayoreo,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,art.clave_sat,ma.id_facturacion,ma.id_consolidacion,fp.descripcion,fp.clave_sat,ma.id_sucursal,ma.id_movimiento_almacen; ";*/

                            string uuid = txtUUID.Text.Trim();
                            string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                                         "SUM(cantidad) AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 2), costo_unitario, 2) END AS 'Costo Unitario', " +
                                         "SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.subtotal, 2) END) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA', " +
                                         "SUM(CONVERT(NUMERIC(20, 2), iva, 2)) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',SUM(CONVERT(NUMERIC(20, 2), ieps, 2)) AS 'IEPS',SUM(CONVERT(NUMERIC(20, 2), importe, 2)) AS 'Importe', " +
                                         "art.clave_sat AS 'Clave Articulo SAT',SUM(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END) AS 'Descuento',ISNULL(id_facturacion, '0') AS 'ID Facturacion', " +
                                         "ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion', " +
                                         "dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',ma.id_movimiento_almacen AS 'IDMA' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                                         "INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen " +
                                         "INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE fecha_devuelto IS NULL AND id_movimiento_almacen_tipo = 12 AND ma.folio = '" + folio + "' AND ma.id_consolidacion = " +
                                         "(SELECT id_consolidacion FROM facturacion f INNER JOIN consolidacion c ON f.id_facturacion = c.id_facturacion WHERE folio_fiscal = '" + uuid + "') AND mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM " +
                                         "movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC) GROUP BY ma.fecha_registro,ma.folio,art.clave,art.desc_mayoreo,um.descripcion, " +
                                         "um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,art.clave_sat,ma.id_facturacion,ma.id_consolidacion,fp.descripcion,fp.clave_sat,ma.id_sucursal,ma.id_movimiento_almacen;";

                            bd.Conectar();

                            SqlDataReader dr = bd.consulta_sql(sql);

                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    if (BuscarTicketFPSAT(dr[20].ToString()))
                                    {
                                        bd.Cerrar();
                                        txtTicket.Clear();
                                        txtTicket.Focus();
                                        MessageBox.Show("La forma de pago del ticket es diferente al anterior", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    idfac = GetIdFacturacion(dr[18].ToString());
                                    idcon = Convert.ToInt32(dr[18].ToString());
                                    comprobante.Serie = dr[21].ToString();
                                    comprobante.FormaPago = dr[20].ToString();
                                    comprobante.FormaPagoNom = dr[19].ToString();
                                    comprobante.LugarExpedicion = dr[22].ToString();

                                    dgwArt.Rows.Add(
                                        dr[1].ToString(),
                                        dr[2].ToString(),
                                        dr[3].ToString(),
                                        dr[15].ToString(),
                                        dr[4].ToString(),
                                        dr[5].ToString(),
                                        dr[6].ToString(),
                                        dr[7].ToString(),
                                        "$" + dr[8].ToString(),
                                        "$" + dr[9].ToString(),
                                        "$" + dr[16].ToString(),
                                        dr[10].ToString(),
                                        "$" + dr[11].ToString(),
                                        dr[12].ToString(),
                                        "$" + dr[13].ToString(),
                                        "$" + dr[14].ToString(),
                                        dr[19].ToString(),
                                        dr[20].ToString(),
                                        dr[23].ToString()
                                    );

                                    ta = ta + 1;
                                    tu = tu + decimal.Parse(dr[5].ToString());
                                    de = de + decimal.Parse(dr[16].ToString());
                                    st = st + decimal.Parse(dr[9].ToString());
                                    iva = iva + decimal.Parse(dr[11].ToString());
                                    ieps = ieps + decimal.Parse(dr[13].ToString());
                                    tl = tl + decimal.Parse(dr[14].ToString());
                                }

                                bd.Cerrar();
                                actualizar_totales();
                                txtTicket.Clear();
                                txtTicket.Focus();

                                tickets = tickets + "," + folio;
                                bandera = bandera + 1;
                            }
                            else
                            {
                                MessageBox.Show("No se encontró información del ticket o no pertenece a la factura global", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al agregar el ticket", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Boolean BuscarTicketNotaExistente(string folio)
        {
            int count = 0;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT COUNT(*) FROM nota_credito nc INNER JOIN nota_credito_detalle ncd " +
                             "ON nc.id_nota = ncd.id_nota WHERE estado = 1 AND folio = '" + folio + "'; ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    count = Convert.ToInt32(dr[0].ToString());
                }

                bd.Cerrar();

                if (count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private Boolean BuscarTicketGrid(string folio)
        {
            foreach (DataGridViewRow row in dgwArt.Rows)
            {
                if (row.Cells["Ticket"].Value.ToString() == folio)
                {
                    return true;
                }
            }

            return false;
        }

        private Boolean BuscarTicketFPSAT(string fpsat)
        {
            foreach (DataGridViewRow row in dgwArt.Rows)
            {
                if (row.Cells["FPSAT"].Value.ToString() != fpsat)
                {
                    return true;
                }
            }

            return false;
        }

        private void cmdQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                string str = "¿Eliminar el artículo " + dgwArt.CurrentRow.Cells["Nombre"].Value.ToString() + " con clave " + dgwArt.CurrentRow.Cells["Clave"].Value.ToString() + " de la lista?";

                DialogResult opt = MessageBox.Show(str, "Confirmación De Eliminación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (opt == DialogResult.OK)
                {
                    if (dgwArt.CurrentRow.Index != -1)
                    {
                        ta = ta - 1;
                        tu = tu - decimal.Parse(dgwArt.CurrentRow.Cells["Cant"].Value.ToString().Replace("$", ""));
                        de = de - decimal.Parse(dgwArt.CurrentRow.Cells["Des"].Value.ToString().Replace("$", ""));
                        st = st - decimal.Parse(dgwArt.CurrentRow.Cells["Sub"].Value.ToString().Replace("$", ""));
                        iva = iva - decimal.Parse(dgwArt.CurrentRow.Cells["CIVA"].Value.ToString().Replace("$", ""));
                        ieps = ieps - decimal.Parse(dgwArt.CurrentRow.Cells["CIEPS"].Value.ToString().Replace("$", ""));

                        actualizar_totales();
                        dgwArt.Rows.RemoveAt(dgwArt.CurrentRow.Index);
                    }
                    else
                    {
                        MessageBox.Show("No se seleccionó una fila válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se seleccionó una fila válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdTimbrar_Click(object sender, EventArgs e)
        {
            if (dgwArt.Rows.Count > 0)
            {
                string cfdi = (cmbRel.SelectedItem as ComboboxItem).Value.ToString();

                if (cfdi == "0")
                {
                    MessageBox.Show("Seleccioné un tipo de relación entre CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    comprobante.Total = (st + iva + ieps) - de;
                    comprobante.SubTotal = st;
                    comprobante.Descuento = de;
                    comprobante.UsoCFDI = cfdi.Trim();
                    getIDUsoCFDI(cfdi);
                    GetDatosFacturarVenta();
                    timbrar_nota();
                }
            }
            else
            {
                MessageBox.Show("No se ha agregado un ticket", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getIDUsoCFDI(string cfdi)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT id_relacion_cfdi,descripcion FROM relacion_cfdi WHERE clave_sat='" + cfdi + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    comprobante.IDUsoCFDI = dr[0].ToString();
                    comprobante.UsoCFDINom = dr[1].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se actualizó el id de relación entre CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiar_ticket()
        {
            string ban = tickets.Substring(0, 1);

            if (ban == ",")
            {
                tickets = tickets.Remove(0, 1);
            }

            comprobante.Folio = tickets;
        }

        private string CerosDecimal(decimal val)
        {
            try
            {
                string s = "0.000000";

                if (val > 0)
                {
                    decimal x = Convert.ToDecimal(val) / 100;
                    decimal p = Convert.ToDecimal(Math.Pow(10, 6));

                    x = Math.Floor(x * p) / p;
                    s = x.ToString().PadRight(8, '0');

                    int leng = x.ToString().Length;

                    if (leng > 8)
                    {
                        s = x.ToString().Remove(8 - (leng - 8));
                    }
                }

                return s;
            }
            catch (Exception)
            {
                return "0.000000";
            }
        }

        public decimal Redondeo(decimal val)
        {
            decimal x = Math.Truncate(val * 100) / 100;
            return Convert.ToDecimal(x.ToString("F", new System.Globalization.CultureInfo("en-US", false)));
        }

        private void GetDatosFacturarVenta()
        {
            try
            {
                limpiar_ticket();
                int x = 0;

                concepto = new DatosFacturacion.Concepto[ta];

                foreach (DataGridViewRow row in dgwArt.Rows)
                {
                    //Datos del concepto
                    concepto[x] = new DatosFacturacion.Concepto();
                    concepto[x].Cantidad = decimal.Parse(row.Cells["Cant"].Value.ToString());
                    concepto[x].Unidad = row.Cells["Unid"].Value.ToString();
                    concepto[x].ClaveUnidad = row.Cells["UnidSAT"].Value.ToString();
                    concepto[x].NoIdentificacion = row.Cells["Clave"].Value.ToString();
                    concepto[x].Descripcion = row.Cells["Nombre"].Value.ToString();
                    concepto[x].ValorUnitario = decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1));
                    concepto[x].Importe = decimal.Parse(row.Cells["Sub"].Value.ToString().Remove(0, 1));
                    concepto[x].ClaveProdServ = row.Cells["ClaveSAT"].Value.ToString();
                    concepto[x].Descuento = decimal.Parse(row.Cells["des"].Value.ToString().Remove(0, 1));
                    concepto[x].BaseIVA = concepto[x].Importe * (1 + (decimal.Parse(row.Cells["TIEPS"].Value.ToString()) / 100));
                    //Impuestos del concepto
                    concepto[x].Impuestos = new DatosFacturacion.Impuestos[2];
                    concepto[x].Impuestos[0] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[1] = new DatosFacturacion.Impuestos();

                    concepto[x].Impuestos[0].Impuesto = "002";
                    concepto[x].Impuestos[0].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIVA"].Value.ToString()));
                    concepto[x].Impuestos[0].Importe = concepto[x].BaseIVA * decimal.Parse(concepto[x].Impuestos[0].TasaOCuota); 
                    concepto[x].Impuestos[1].Impuesto = "003";
                    concepto[x].Impuestos[1].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIEPS"].Value.ToString()));
                    concepto[x].Impuestos[1].Importe = concepto[x].Importe * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);

                    //Obtenermos la lista de id_movimiento_almacen para actulizar su id de facturacion
                    if (!idma.Contains(row.Cells["id_mov_alm"].Value.ToString()))
                    {
                        idma.Push(row.Cells["id_mov_alm"].Value.ToString());
                    }

                    x++;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se obtuvieron los datos de venta", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timbrar_nota()
        {
            decimal SumIVA = decimal.Parse("0.00");
            decimal SumIEPS = decimal.Parse("0.00");
            decimal ti = decimal.Parse("0.00");
            Stack iva = new Stack();
            Stack ieps = new Stack();
            Loader loader = new Loader();
            Thread lda = new Thread(loader.Abrir);
            Thread ldc = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                //Obtenemos la configuracion de la facturacion
                Configuracion config = new Configuracion();

                //Inicializamos el conector el parámetro indica el ambiente en el que se utilizará 
                //False = Ambiente de pruebas
                //True  = Ambiente de producción
                Conector conector = new Conector(config.Conector());

                //Establecemos las credenciales para el permiso de conexión
                //Ambiente de pruebas    = mvpNUXmQfK8=
                //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
                conector.EstableceCredenciales(config.Credencial());

                //Creamos un comprobante por medio de la entidad Comprobante
                Profact.TimbraCFDI33.Comprobante Comprobante = new Profact.TimbraCFDI33.Comprobante();

                //Llenamos datos del comprobante
                //TIPO DE COMPROBANTE 
                //Ingreso: Factura 1, Rec honorarios 4, rec de arrendamiento 5, Rec donativos 7, Nota de cargo 3
                //Egreso: Nota de credito 2
                //Traslado: Carta porte  6
                Comprobante.Serie = comprobante.Serie;
                Comprobante.Folio = comprobante.Folio;
                Comprobante.Version = "3.3";
                Comprobante.Fecha = DateTime.Now;
                Comprobante.FormaPago = comprobante.FormaPago;
                Comprobante.FormaPagoSpecified = true;
                Comprobante.MetodoPago = "PUE";
                Comprobante.MetodoPagoSpecified = true;
                Comprobante.TipoDeComprobante = "2";
                Comprobante.Total = Redondeo(comprobante.Total);
                Comprobante.SubTotal = Redondeo(comprobante.SubTotal);
                Comprobante.Descuento = Redondeo(comprobante.Descuento);
                Comprobante.DescuentoSpecified = true;
                Comprobante.LugarExpedicion = comprobante.LugarExpedicion;
                Comprobante.CondicionesDePago = "Condiciones de Pago";
                Comprobante.Moneda = "MXN";
                Comprobante.TipoDeComprobante = "E";
                Comprobante.TipoCambio = 1;
                Comprobante.TipoCambioSpecified = true;

                //Llenamos datos del emisor
                if (config.Conector())
                {
                    //Datos del emisor productivo
                    Comprobante.Emisor = new Profact.TimbraCFDI33.ComprobanteEmisor();
                    Comprobante.Emisor.Rfc = emisor.Rfc;
                    Comprobante.Emisor.Nombre = emisor.Nombre;
                    Comprobante.Emisor.RegimenFiscal = emisor.RegimenFiscal;
                }
                else
                {
                    //Datos del emisor de prueba
                    Comprobante.Emisor = new Profact.TimbraCFDI33.ComprobanteEmisor();
                    Comprobante.Emisor.Rfc = "AAA010101AAA";
                    Comprobante.Emisor.Nombre = "Empresa de pruebas SA de CV";
                    Comprobante.Emisor.RegimenFiscal = "601";
                }

                //Llenamos datos del receptor
                Comprobante.Receptor = new Profact.TimbraCFDI33.ComprobanteReceptor();
                Comprobante.Receptor.Rfc = txtRFC.Text;
                Comprobante.Receptor.Nombre = txtRZ.Text;
                Comprobante.Receptor.UsoCFDI = "P01";

                //Llenamos los datos de relacion de cfdi
                Comprobante.CfdiRelacionados = new Profact.TimbraCFDI33.ComprobanteCfdiRelacionados();
                Comprobante.CfdiRelacionados.TipoRelacion = comprobante.UsoCFDI;
                Comprobante.CfdiRelacionados.CfdiRelacionado = new Profact.TimbraCFDI33.ComprobanteCfdiRelacionadosCfdiRelacionado[1];
                Comprobante.CfdiRelacionados.CfdiRelacionado[0] = new Profact.TimbraCFDI33.ComprobanteCfdiRelacionadosCfdiRelacionado();
                Comprobante.CfdiRelacionados.CfdiRelacionado[0].UUID = txtUUID.Text;

                //Llenamos los conceptos
                Comprobante.Conceptos = new Profact.TimbraCFDI33.ComprobanteConcepto[concepto.Length];

                for (int i = 0; i < concepto.Length; i++)
                {
                    Comprobante.Conceptos[i] = new Profact.TimbraCFDI33.ComprobanteConcepto();
                    Comprobante.Conceptos[i].NoIdentificacion = concepto[i].NoIdentificacion;
                    Comprobante.Conceptos[i].Cantidad = concepto[i].Cantidad;
                    Comprobante.Conceptos[i].Unidad = concepto[i].Unidad;
                    Comprobante.Conceptos[i].ClaveUnidad = concepto[i].ClaveUnidad;
                    Comprobante.Conceptos[i].Descripcion = concepto[i].Descripcion;
                    Comprobante.Conceptos[i].ValorUnitario = Redondeo(concepto[i].ValorUnitario);
                    Comprobante.Conceptos[i].Importe = Redondeo(concepto[i].Importe);
                    Comprobante.Conceptos[i].ClaveProdServ = concepto[i].ClaveProdServ;
                    Comprobante.Conceptos[i].Descuento = Redondeo(concepto[i].Descuento);
                    Comprobante.Conceptos[i].DescuentoSpecified = true;

                    Comprobante.Conceptos[i].Impuestos = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestos();
                    Comprobante.Conceptos[i].Impuestos.Traslados = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado[2];
                    Comprobante.Conceptos[i].Impuestos.Traslados[0] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();
                    Comprobante.Conceptos[i].Impuestos.Traslados[1] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();

                    for (int j = 0; j < concepto[i].Impuestos.Length; j++)
                    {
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Redondeo(concepto[i].Importe);
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Impuesto = concepto[i].Impuestos[j].Impuesto;
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TipoFactor = "Tasa";
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Importe = Redondeo(concepto[i].Impuestos[j].Importe);
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].ImporteSpecified = true;
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuota = concepto[i].Impuestos[j].TasaOCuota;
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuotaSpecified = true;

                        //if (concepto[i].Impuestos[j].Impuesto == "002")
                        //{
                        //    SumIVA = SumIVA + concepto[i].Impuestos[j].Importe;

                        //    if (!iva.Contains(concepto[i].Impuestos[j].TasaOCuota))
                        //    {
                        //        iva.Push(concepto[i].Impuestos[j].TasaOCuota);
                        //    }
                        //}
                        //else
                        //{
                        //    SumIEPS = SumIEPS + concepto[i].Impuestos[j].Importe;

                        //    if (!ieps.Contains(concepto[i].Impuestos[j].TasaOCuota))
                        //    {
                        //        ieps.Push(concepto[i].Impuestos[j].TasaOCuota);
                        //    }
                        //}

                        if (concepto[i].Impuestos[j].Impuesto == "002")
                        {
                            if (concepto[i].BaseIVA != 0)
                            {
                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Math.Truncate(concepto[i].BaseIVA * 1000000) / 1000000;
                            }
                            else
                            {
                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = concepto[i].Importe;
                            }
                            SumIVA = SumIVA + concepto[i].Impuestos[j].Importe;

                            if (!iva.Contains(concepto[i].Impuestos[j].TasaOCuota))
                            {
                                iva.Push(concepto[i].Impuestos[j].TasaOCuota);
                            }
                        }
                        else
                        {
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = concepto[i].Importe;
                            SumIEPS = SumIEPS + concepto[i].Impuestos[j].Importe;

                            if (!ieps.Contains(concepto[i].Impuestos[j].TasaOCuota))
                            {
                                ieps.Push(concepto[i].Impuestos[j].TasaOCuota);
                            }
                        }
                    }
                }

                int TotIVA = iva.Count;
                int TotIEPS = ieps.Count;
                int TotImp = TotIVA + TotIEPS;
                int band = 0;

                //Llenamos el total de impuestos por tipo
                Comprobante.Impuestos = new Profact.TimbraCFDI33.ComprobanteImpuestos();
                Comprobante.Impuestos.Traslados = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado[TotImp];

                for (int x = 0; x < TotIVA; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "002";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = iva.Pop().ToString();
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");

                    band++;
                }

                for (int x = 0; x < TotIEPS; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = ieps.Pop().ToString();
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");

                    band++;
                }

                for (int i = 0; i < TotImp; i++)
                {
                    for (int j = 0; j < concepto.Length; j++)
                    {
                        for (int k = 0; k < concepto[j].Impuestos.Length; k++)
                        {
                            if (Comprobante.Impuestos.Traslados[i].Impuesto == concepto[j].Impuestos[k].Impuesto &&
                                Comprobante.Impuestos.Traslados[i].TasaOCuota == concepto[j].Impuestos[k].TasaOCuota)
                            {
                                Comprobante.Impuestos.Traslados[i].Importe = Redondeo(Comprobante.Impuestos.Traslados[i].Importe + concepto[j].Impuestos[k].Importe);
                                ti = ti + Redondeo(concepto[j].Impuestos[k].Importe);
                            }
                        }
                    }
                }

                //Llenamos la suma del total de impuestos
                Comprobante.Impuestos.TotalImpuestosTrasladados = Redondeo(ti);
                Comprobante.Impuestos.TotalImpuestosTrasladadosSpecified = true;

                Comprobante.Total = Comprobante.SubTotal + Comprobante.Impuestos.TotalImpuestosTrasladados - Comprobante.Descuento;


                //StreamWriter MyFile = new StreamWriter(@"C:\Datos\prueba.xml");

                //XmlSerializer Serializer = new XmlSerializer(typeof(Profact.TimbraCFDI33.Comprobante));
                //Serializer.Serialize(MyFile, Comprobante);

                //Timbramos el CFDI por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;
                resultadoTimbre = conector.TimbraCFDI(Comprobante);

                //Verificamos el resultado
                if (resultadoTimbre.Exitoso)
                {
                    bandera = 0;

                    //Obtenemos los datos del timbrado
                    string folioFiscal = resultadoTimbre.FolioUUID;
                    string noCertificado = resultadoTimbre.No_Certificado;
                    string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;
                    string fechaCert = resultadoTimbre.FechaCertificacion;
                    string selloCFDI = resultadoTimbre.SelloCFDI;
                    string selloSAT = resultadoTimbre.SelloSAT;
                    string cadena = resultadoTimbre.CadenaTimbre;

                    //Variables para guardado
                    string error = "";
                    string ruta = "C:\\Sinfonia\\Facturas\\";
                    string xml = ruta + resultadoTimbre.FolioUUID + ".xml";
                    string pdf = ruta + resultadoTimbre.FolioUUID + ".pdf";
                    string qr = "..\\Facturas\\" + resultadoTimbre.FolioUUID + ".jpg";
                    string cor = config.Correo(txtCor.Text.Trim());
                    int longCor = cor.Length;

                    //Guardamos xml cfdi
                    if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el xml";
                    }

                    //Guardamos el código bidimensional
                    if (!resultadoTimbre.GuardaCodigoBidimensional(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el código bidimensional";
                    }

                    //Generamos el archivo pdf
                    try
                    {
                        if (!genPDF.GenerarPDF(pdf, xml, qr, comprobante.UsoCFDINom, comprobante.FormaPagoNom, "nota", ""))
                        {
                            error = ", ocurrio un error al generar el pdf";
                            pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                        }
                    }
                    catch (Exception)
                    {
                        error = ", ocurrio un error al generar el pdf";
                        pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                    }

                    //Guardamos los datos de la nota
                    if (!guardar_nota(idfac, Convert.ToInt32(comprobante.IDUsoCFDI), folioFiscal, Comprobante.SubTotal, SumIVA, SumIEPS, Comprobante.Descuento, Comprobante.Total, dgwArt.Rows[0].Cells["FP"].Value.ToString(), dgwArt.Rows[0].Cells["FPSAT"].Value.ToString()))
                    {
                        error = ", no se guardaron los datos de la nota de crédito";
                    }

                    //Liberamos el ticket para poderlo facturar
                    if (!liberar_ticket())
                    {
                        error = ", no se libero el ticket";
                    }

                    //Enviamos el correo con los resultados
                    if (longCor > 0)
                    {
                        Correo correo = new Correo(pdf, xml, cor);
                        Thread envio = new Thread(correo.enviar);

                        envio.Start();
                        envio.Join();

                        if (correo.Error() != null)
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            MessageBox.Show("Timbrado Exitoso, " + correo.Error().Message + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            if (error == "")
                            {
                                MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                    }
                    else
                    {
                        if (ldc.ThreadState == ThreadState.Unstarted)
                        {
                            ldc.Start();
                        }

                        Limpiar_Todo();

                        MessageBox.Show("Timbrado Exitoso, el cliente no tiene un correo registrado" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show(resultadoTimbre.Descripcion, "Error De Timbrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde", "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Boolean guardar_nota(int id_facturacion, int id_relacion_cfdi, string ff, decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot, string fp, string fp_sat)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "INSERT INTO nota_credito(id_facturacion,id_relacion_cfdi,id_usuario,fecha_generado,folio_fiscal,subtotal,iva,ieps,descuento,total,forma_pago,forma_pago_sat,estado) " +
                             "VALUES(" + id_facturacion + "," + id_relacion_cfdi + "," + id_sesion + ",GETDATE(),'" + ff + "'," + sub + "," + niva + "," + nieps + "," + descu + "," + tot + ",'" + fp + "','" + fp_sat + "',1); SELECT @@IDENTITY;";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);

                int id_nota = bd.Transaccion(sql);

                foreach (DataGridViewRow row in dgwArt.Rows)
                {

                    sql = "INSERT INTO nota_credito_detalle(id_nota,id_movimiento_almacen_detalle,clave,consecutivo,folio) " +
                          "VALUES(" + id_nota + "," + row.Cells["id_mov_alm"].Value.ToString() + ", '" + row.Cells["Clave"].Value.ToString() + "'," + row.Cells["Cons"].Value.ToString() + ", '" + row.Cells["Ticket"].Value.ToString() + "'); ";

                    bd.Command(sql);
                    bd.Transaccion(sql);
                }

                bd.Commit();
                bd.Cerrar();

                return true;
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        public Boolean liberar_ticket()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                bd.Conectar();
                bd.Begin();

                foreach (DataGridViewRow row in dgwArt.Rows)
                {
                    string fol = row.Cells["Ticket"].Value.ToString();
                    string sql = "UPDATE movimiento_almacen SET id_consolidacion=NULL WHERE folio='" + fol + "'";

                    bd.Command(sql);
                    bd.Transaccion(sql);
                }

                bd.Commit();
                bd.Cerrar();

                return true;
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }
    }
}