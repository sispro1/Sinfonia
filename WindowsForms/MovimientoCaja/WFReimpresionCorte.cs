using Core.Auxiliares;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFReimpresionCorte : Form
    {
        List<ResumenCorte> lstResumenesCorte = new List<ResumenCorte>();
        String FechaCorte                    = "";

        public WFReimpresionCorte()
        {
            InitializeComponent();
            getCajas();
        }

        private void WFReimpresionCorte_Load(object sender, EventArgs e)
        {
            var bmp        = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon      = Icon.FromHandle(bmp.GetHicon());
            dtpFecha.Value = DateTime.Now;

            dgvResumenCorte.ColumnCount                           = 2;
            dgvResumenCorte.Columns[0].Name                       = "Concepto";
            dgvResumenCorte.Columns[0].SortMode                   = DataGridViewColumnSortMode.NotSortable;
            dgvResumenCorte.Columns[1].Name                       = "Importe";
            dgvResumenCorte.Columns[1].SortMode                   = DataGridViewColumnSortMode.NotSortable;
            dgvResumenCorte.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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

        private void getCajas()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();
                ComboboxItem item0    = new ComboboxItem();

                item0.Text  = "SELECCIONE UNA CAJA";
                item0.Value = "0";

                cbCaja.Items.Add(item0);

                string sql = "SELECT id_caja,no_caja FROM caja ORDER BY no_caja ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbCaja.Items.Add(item);
                }

                cbCaja.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de cajas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpFecha.Value       = DateTime.Now;
            cbCaja.SelectedIndex = 0;
            dgvResumenCorte.Rows.Clear();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            DateTime date = dtpFecha.Value;
            string fecha  = date.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
            string caja   = (cbCaja.SelectedItem as ComboboxItem).Value.ToString();

            if (caja == "0")
            {
                MessageBox.Show("Debe seleccionar una caja.","Error De Datos",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                FechaCorte = date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dgvResumenCorte.Rows.Clear();
                getCorte(caja,fecha);
                llenarGrid();
            }
        }

        private void getCorte(string caja, string fecha)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();
            lstResumenesCorte     = new List<ResumenCorte>();

            try
            {
                bd.Conectar();

                SqlParameter[] param =
                {
                    new SqlParameter("@idCaja", caja),
                    new SqlParameter("@fecha", fecha)
                };

                SqlDataReader dr = bd.consulta_sp("spConsultarCorteCajaCashback", param);

                while (dr.Read())
                {
                    int idFormaPago        = dr.GetInt32(dr.GetOrdinal("id_forma_pago"));
                    string nombreFormaPago = dr.GetString(dr.GetOrdinal("nombre_forma_pago"));
                    decimal DIEfectivo     = dr.GetDecimal(dr.GetOrdinal("dotacion_inicial"));
                    decimal RCEfectivo     = dr.GetDecimal(dr.GetOrdinal("recibido"));
                    decimal IEfectivo      = dr.GetDecimal(dr.GetOrdinal("incrementos"));
                    decimal RIEfectivo     = dr.GetDecimal(dr.GetOrdinal("retInc"));
                    decimal RVEfectivo     = dr.GetDecimal(dr.GetOrdinal("retVen"));
                    decimal CEfectivo      = dr.GetDecimal(dr.GetOrdinal("cambio"));
                    decimal GEfectivo      = dr.GetDecimal(dr.GetOrdinal("gastos"));
                    decimal SEfectivo      = dr.GetDecimal(dr.GetOrdinal("subtotal"));
                    decimal TEfectivo      = dr.GetDecimal(dr.GetOrdinal("total"));
                    decimal CCashback = dr.GetDecimal(dr.GetOrdinal("cashback"));
                    string descRes         = dr.GetString(dr.GetOrdinal("descripcion"));

                    ResumenCorte resumenCorte = new ResumenCorte(idFormaPago, nombreFormaPago, DIEfectivo, RCEfectivo, IEfectivo, RIEfectivo, RVEfectivo, CEfectivo, GEfectivo, SEfectivo, TEfectivo,CCashback ,descRes,0);//cambiar

                    lstResumenesCorte.Add(resumenCorte);
                }

                dr.Close();
                bd.Cerrar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llenarGrid()
        {
            try
            {
                dgvResumenCorte.Rows.Clear();

                int numFilas = 0;

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Formas de Pago")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;

                        if (rC.idFormaPago == 1)
                        {
                            decimal subInc = rC.dotacionInicial + rC.incrementos + rC.retInc;

                            dgvResumenCorte.Rows.Add("+Dotación Inicial", moneda(rC.dotacionInicial.ToString()));
                            dgvResumenCorte.Rows.Add("+Incrementos", moneda(rC.incrementos.ToString()));
                            dgvResumenCorte.Rows.Add("-Retiros Incremento", moneda((rC.retInc * -1).ToString()));
                            dgvResumenCorte.Rows.Add("=Subtotal Incrementos", moneda(subInc.ToString()));
                            dgvResumenCorte.Rows.Add("+Recibido", moneda(rC.recibido.ToString()));
                            dgvResumenCorte.Rows.Add("-Cambio", moneda((rC.cambio * -1).ToString()));
                            dgvResumenCorte.Rows.Add("=Subtotal Ventas", moneda(rC.subtotal.ToString()));
                            dgvResumenCorte.Rows.Add("-Retiros Venta", moneda((rC.retVen * -1).ToString()));
                            dgvResumenCorte.Rows.Add("-Gastos", moneda((rC.gastos * -1).ToString()));
                            dgvResumenCorte.Rows.Add("-Cashback", moneda((rC.cashback * -1).ToString()));
                        }
                        else
                        {
                            dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));
                        }
                    }
                }

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Impuestos")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                        dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));
                    }
                }

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Ventas Eliminadas")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                        dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                FormatoCorteCaja formatoCC = new FormatoCorteCaja(Sesion.usuario.sucursal, Sesion.usuario.noCaja.ToString(), Sesion.usuario.nombreUsuario, FechaCorte, lstResumenesCorte, true);
                GenerarPDF generar         = new GenerarPDF();
                String archivo             = generar.generarFormato(formatoCC);
                ControlImpresion impresion = new ControlImpresion(archivo, false, true, EsquemaModulos.corte, "el corte de caja");

                impresion.imprimirDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string moneda(string numero)
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            return String.Format(culture, "{0:C}", Decimal.Parse(numero));
        }
    }
}