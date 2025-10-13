using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Auditoria;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Windows.Forms;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Reports;
using Repositorio.Repositorio;
using FunGenerales;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Web.Services.Description;
using WindowsForms.MovimientosAlmacen;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office.CustomUI;
using DocumentFormat.OpenXml.Spreadsheet;
using log4net.Util.TypeConverters;
using Microsoft.Office.Interop.Excel;
using SpreadsheetLight;
using Application = System.Windows.Forms.Application;
using Color = System.Drawing.Color;
using ComboBox = System.Windows.Forms.ComboBox;
using DataTable = System.Data.DataTable;
using Point = System.Drawing.Point;

namespace WindowsForms.Auditoria
{
    public partial class WFAutorizarAuditoria : Form
    {
        SqlDataReader TB, TD;
        string IDAuditoria = "";
        DataTable table = new DataTable();
        //double valorAnterior;
        string valorAnterior;
        private Int32 id_anaquel;
        string[] Almacenes;
        string Familias, idFamilia = "";
        private double totaldgrF;
        IAlmacenABC iAlmacen;
        IAuditoria iAuditoria;
        IMovimientoAlmacenEncabezado iMAE;
        IMovimientoAlmacenDetalle iMAD;
        IGuardarMovimientoAlmacen iGMA;
        IMovimientoAlmacenReglas iReglas;
        IArticuloInfoGeneralABC iArticulo;
        ControlAutorizacionesIU control;
        List<AuditoriaDetalle> lAuditoriaDetalle = new List<AuditoriaDetalle>();
        Int32 idAuditoria;
        int idAlmacen;
        private bool EncabezadosListos;
        private string ValAnt;
        private string valorComConteo;
        string fechaInicial = String.Empty;

        string ClaveSincronizacionRevalidacion = "";


        Decimal ent = 0;
        Decimal sal = 0;


        #region Parametros
        private System.Windows.Forms.ComboBox cmbAlmacen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbAuditoria;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgrD;
        private System.Windows.Forms.Label lbTotal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblClaveSincronizacion;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbfecha;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnFiltro;
        private System.Windows.Forms.TextBox txtStringSearch;
        private System.Windows.Forms.ComboBox cmbDiferencias;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnSinFiltro;
        private System.Windows.Forms.Label lblTotalCoincidencias;
        private System.Windows.Forms.Label lblTotalC;
        private System.Windows.Forms.Button btnReporteAuditoria;
        private System.Windows.Forms.Button btnConteo;
        private System.Windows.Forms.DataGridView dgrF;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.DataGridView dgrTotal;
        private System.Windows.Forms.Button btnOmitir;
        private System.Windows.Forms.CheckBox chkF;
        private System.Windows.Forms.CheckBox chkM;
        private System.Windows.Forms.Button btnReactivar;
        private System.Windows.Forms.CheckBox chkC;
        //private ProgressBarCustom progressBar;
        private System.Windows.Forms.Label lblProcess;
        private System.Windows.Forms.CheckBox chkgrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combConteo;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkDif;
        private System.Windows.Forms.Button btnCeros;
        private System.Windows.Forms.Button btnPconteo;
        private System.Windows.Forms.ProgressBar pbar;
        private System.Windows.Forms.Button btnEstadisticas;
        private System.Windows.Forms.Button btnRevalidar;
        private System.Windows.Forms.DataGridView dgrR;
        private System.Windows.Forms.DataGridViewTextBoxColumn total1;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clave;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripción;
        private System.Windows.Forms.DataGridViewTextBoxColumn Importe;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column13;
        private System.Windows.Forms.Button btnCerrarRevalidacion;
        private Panel ventanaRevalidar;
        private System.Windows.Forms.Button btnVerTablaRevalidacion;
        private System.Windows.Forms.Button btnAgregarTablaRev;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCerrarRevalidartt;
        private Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox4;
        private PictureBox qrRevalidacion;
        private System.Windows.Forms.Button button1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column14;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private DataGridViewCheckBoxColumn check;
        private DataGridViewTextBoxColumn estatus;
        private DataGridViewTextBoxColumn relacion_venta;
        private DataGridViewTextBoxColumn Column15;
        private DataGridViewTextBoxColumn Entradas;
        private DataGridViewTextBoxColumn Salidas;
        private DataGridViewTextBoxColumn Ext_Total;
        private ComboBox cmbRevalidacion;
        private DataGridViewTextBoxColumn id_almacen;
        private DataGridViewTextBoxColumn anaquel;
        private DataGridViewTextBoxColumn Articulo;
        private DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.Button btnEliminarAuditoria;
        private System.Windows.Forms.Button btnEstadisticaGeneral;
        private System.Windows.Forms.CheckBox chRevalida;

        #endregion

        public WFAutorizarAuditoria(IAlmacenABC _iAlmacen, IAuditoria _iAuditoria, IMovimientoAlmacenEncabezado _iMAE, IMovimientoAlmacenDetalle _iMAD, IGuardarMovimientoAlmacen _iGMA, IMovimientoAlmacenReglas _iReglas, IArticuloInfoGeneralABC _iArticulo)
        {
            InitializeComponent();
            this.iAlmacen = _iAlmacen;
            this.iAuditoria = _iAuditoria;
            this.iMAE = _iMAE;
            this.iMAD = _iMAD;
            this.iGMA = _iGMA;
            this.iReglas = _iReglas;
            this.iArticulo = _iArticulo;

        }

        private void WFAutorizarAuditoria_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            Variables.CadCon = Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion();
            BD.FCombo(cmbAuditoria, "SELECT nombre FROM auditoria ORDER BY fecha_inicio DESC");
            BD.FCombo(cmbAlmacen, "SELECT nombre FROM almacen ORDER BY id_almacen");
            chkC.Visible = false;

            combConteo.DisplayMember = "Text";
            combConteo.ValueMember = "Value";

            var items = new[]
            {
                new {Text = "", Value = 0},
                new {Text = "No Contado", Value = 1},
                new {Text = "Contado", Value = 2}

            };

            combConteo.DataSource = items;

            dgrTotal.Rows.Add("Total", "");
        }

        private void cmbAuditoria_selectIndexChanged(object sender, System.EventArgs e)
        {
            btnReporteAuditoria.Visible = false;
            btnFiltro.Visible = false;
            btnSinFiltro.Visible = false;
            btnExportar.Visible = false;
            btnOmitir.Visible = false;
            dgrTotal.Visible = false;
            groupBox5.Visible = false;
            btnConteo.Visible = false;
            btnIniciar.Visible = false;
            btnAplicar.Visible = false;
            btnReactivar.Visible = false;
            btnPconteo.Visible = false;
            btnEstadisticas.Visible = false;
            btnRevalidar.Visible = false;
            dgrR.Visible = false;
            btnCerrarRevalidacion.Visible = false;
            ventanaRevalidar.Visible = false;
            btnVerTablaRevalidacion.Visible = false;
            btnAgregarTablaRev.Visible = false;
            panel1.Visible = false;
            button1.Visible = false;
            cmbRevalidacion.Visible = false;
            btnEliminarAuditoria.Visible = false;

            btnEstadisticaGeneral.Visible = false;

            btnCeros.Visible = false;
            dgrD.Rows.Clear();
            lbNombre.Text = "--";
            lbfecha.Text = "--";
            lblClaveSincronizacion.Text = "--";
            lbTotal.Text = "--";
            idFamilia = "";
            TB = BD.Tabla("SELECT MIN (id_anaquel) FROM anaquel", true);
            id_anaquel = Convert.ToInt32(TB.GetValue(0));
            TB.Close();
            dgrF.Rows.Clear();

            picQR.Image = null;
            qrRevalidacion.Image = null;

            lblID.Text = "--";

            if (!cmbAuditoria.Text.Equals(""))
            {
                string subconsulta = "SELECT fecha_inicio from auditoria WHERE nombre='" + cmbAuditoria.Text + "' ";

                TB = BD.Tabla("SELECT fecha_inicio,clave_sincronizacion,id_auditoria,descripcion,fecha_aplico,ISNULL(almacenes,''),ISNULL(familias,'') FROM auditoria,auditoria_estatus WHERE nombre='" + cmbAuditoria.Text + "' AND auditoria.id_auditoria_estatus=auditoria_estatus.id_auditoria_estatus", true);

                fechaInicial = subconsulta;

                lbfecha.Text = TB.GetDateTime(0).ToString("dd-MMM-yyyy").ToUpper();
                lblClaveSincronizacion.Text = TB.GetString(1);

                ClaveSincronizacionRevalidacion = lblClaveSincronizacion.Text;


                IDAuditoria = TB.GetValue(2).ToString();
                idAuditoria = Convert.ToInt32(IDAuditoria);
                //lbTotal.Text = DBNull.Value.Equals(TB.GetValue(4)) ? "--" : TB.GetDateTime(4).ToString("dd-MMM-yyyy").ToUpper().Replace(".", "");
                lbTotal.Text = "AUDITORIA";
                lbNombre.Text = TB.GetString(3).Trim();
                Almacenes = TB.GetString(5).Split(',');
                Familias = TB.GetString(6);//.Replace(",", "','");
                lblID.Text = idAuditoria.ToString();

                //llenado_dgrF();
                valoresCheck();

                if (lbNombre.Text.Equals("Programada"))
                {
                    btnIniciar.Visible = true;
                    groupBox5.Visible = false;
                    btnConteo.Visible = false;
                    btnAplicar.Visible = false;
                    dgrTotal.Visible = false;
                    btnCeros.Visible = false;
                    btnReporteAuditoria.Visible = false;
                    btnPconteo.Visible = false;
                    btnEstadisticas.Visible = false;
                    btnRevalidar.Visible = false;
                    btnCerrarRevalidacion.Visible = false;
                    btnCerrarRevalidartt.Visible = false;
                    cmbRevalidacion.Visible = false;
                    btnEliminarAuditoria.Visible = false;

                }
                else
                {
                    btnReporteAuditoria.Visible = false;
                    btnOmitir.Visible = true;
                    btnExportar.Visible = true;
                    btnFiltro.Visible = true;
                    btnSinFiltro.Visible = true;
                    btnIniciar.Visible = false;
                    groupBox5.Visible = true;
                    btnConteo.Visible = true;
                    //btnAplicar.Visible = true;

                    btnEliminarAuditoria.Visible = true;

                    if (Sesion.usuario.idPerfil == 14 || Sesion.usuario.idPerfil == 1)
                    {
                        btnAplicar.Visible = true;
                    }
                    dgrTotal.Visible = true;
                    btnCeros.Visible = true;
                    btnPconteo.Visible = true;
                    btnEstadisticas.Visible = true;
                    btnRevalidar.Visible = true;
                    btnEstadisticaGeneral.Visible = true;

                    picQR.Image = gen_qr(lblClaveSincronizacion.Text, 200);

                }
                Filtrar();

            }
            if (dgrF.Rows.Count == 0)
            {
                BD.FCombo(cmbDiferencias, "SELECT clave+'   '+descripcion FROM familia ORDER BY clave");
            }
            else
            {
                cmbDiferencias.Items.Clear();
                cmbDiferencias.Items.Add("");
                foreach (DataGridViewRow Re in dgrF.Rows) cmbDiferencias.Items.Add(Re.Cells[0].Value.ToString() + "   " + Re.Cells[1].Value.ToString());
            }
            Funciones.DG(dgrTotal);

        }

        //private void llenado_dgrF()
        //{
        //	dgrF.Rows.Clear();
        //	double Impo = 0;
        //	double conteo = 0;
        //	double existencia = 0;
        //	double dif = 0;
        //	double costo = 0;

        //	TB = BD.Tabla("SELECT " +

        //					"fam.clave, " +

        //					"fam.descripcion, " +

        //					"SUM( " +
        //					"case when alm.id_almacen = '2' then " +
        //					"CONVERT(NUMERIC(12, 2), (null), 2) " +
        //					"else " +
        //					"CONVERT(NUMERIC(12, 2), (null), 2) end " +
        //					") " +
        //					"AS 'importe' " +

        //					"FROM auditoria_detalle aud " +
        //					"INNER JOIN articulo art ON aud.id_articulo = art.id_articulo " +
        //					"INNER JOIN familia fam ON art.id_familia = fam.id_familia " +
        //					"INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen " +
        //					"WHERE id_auditoria = '" + IDAuditoria + "' " +
        //					"GROUP BY fam.clave, fam.descripcion ");

        //	//while (TB.Read()) dgrF.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2), true);
        //	//	TB.Close();

        //	while (TB.Read())
        //	{
        //		if (DBNull.Value.Equals(TB.GetValue(2)))
        //		{
        //			existencia = Convert.ToDouble(dgrD.CurrentRow.Cells[5].Value);
        //			conteo = Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);
        //			costo = Convert.ToDouble(dgrD.CurrentRow.Cells[8].Value);

        //			dif = conteo - existencia;
        //			Impo = dif * costo;

        //		}
        //		else
        //		{
        //			Impo = 0;
        //		}


        //		dgrF.Rows.Add(TB.GetValue(0), TB.GetValue(1), Impo, true);
        //	}
        //	TB.Close();

        //	Funciones.DG(dgrF);
        //	Funciones.DG(dgrTotal);
        //	sumaTotalImportes();
        //}

        private void sumaTotalImportes()
        {
            double total = 0;

            for (int i = 0; i <= dgrF.RowCount - 1; i++)
            {
                total += Convert.ToDouble(dgrF.Rows[i].Cells[2].Value);
            }

            dgrTotal.Rows[0].Cells[1].Value = total;

            totaldgrF = total;

            Funciones.DG(dgrTotal);
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                //aplicar();
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                //Limpiar(true);
            }
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void Filtrar()
        {
            if (!cmbAuditoria.Text.Equals(""))
            {
                string fam = "";
                double estatus;
                chkM.Checked = true;
                Decimal Dif;
                Decimal Importe;
                dgrD.Rows.Clear();
                pbar.Value = 0;
                string Criterio = "id_auditoria='" + IDAuditoria + "'";
                if (!txtStringSearch.Text.Equals("")) Criterio += " AND (desc_super LIKE '%" + txtStringSearch.Text + "%' OR art.clave LIKE '" + txtStringSearch.Text + "%')";
                //if (cmbAlmacen.SelectedIndex != 0) Criterio += " AND alm.clave='" + Sesion.usuario.idSucursal.ToString() + cmbAlmacen.SelectedIndex.ToString() + "'";
                if (cmbAlmacen.SelectedIndex != 0) Criterio += " AND alm.id_almacen ='" + idAlmacen + "'";
                if (!idFamilia.Equals("")) Criterio += " AND art.id_familia='" + idFamilia + "'";
                Criterio += chkF.Checked ? " AND aud.Estatus='1'" : " AND aud.Estatus<>'1'";

                // if (chkF.Checked) Criterio += " AND aud.Estatus='1'";

                if (chRevalida.Checked) Criterio += " AND aud.Estatus = 4 ";

                if (combConteo.SelectedIndex == 2) Criterio += " AND diferencia <> 0 ";
                if (combConteo.SelectedIndex == 1) Criterio += " and ex_auditoria is null ";


                if (chkDif.Checked) Criterio += " AND Diferencia <> 0 ";
                //if (chkC.Checked) Criterio += " AND diferencia<>0";
                //TB = BD.Tabla("select COUNT(*) FROM Auditoria_detalle,Almacenes,id_articulo,Articulos as Art LEFT OUTER JOIN Existencias ON Art.Articulo=Existencias.Articulo AND RIGHT(Existencias.Almacen,1)='1' WHERE Auditoria_detalle.id_almacen=Almacenes.id_almacen AND Auditoria_detalle.id_articulo=id_articulo.id_articulo AND Clave=Art.Articulo AND " + Criterio, true);

                TB = BD.Tabla("select COUNT(*) FROM Auditoria_detalle aud, almacen alm, Articulo as Art LEFT OUTER JOIN articulo_existencia ON Art.id_articulo = articulo_existencia.id_articulo AND RIGHT(articulo_existencia.id_almacen, 1) = '1' WHERE aud.id_almacen = Alm.id_almacen AND aud.id_articulo = art.id_articulo AND aud.id_articulo = Art.id_articulo AND " + Criterio, true);

                //TB = BD.Tabla("select COUNT(*) FROM Auditoria_detalle,Almacenes,id_articulo,Articulos as Art LEFT OUTER JOIN Existencias ON Art.Articulo=Existencias.Articulo AND RIGHT(Existencias.Almacen,1)='1' WHERE Auditoria_detalle.id_almacen=Almacenes.id_almacen AND Auditoria_detalle.id_articulo=id_articulo.id_articulo AND Clave=Art.Articulo AND " + Criterio, true);
                //pbar.Maximum = Convert.ToInt32(TB.GetValue(0));
                string Conteo;
                Decimal Import, Difer, exisSuma, exisTotal;


                if (Sesion.usuario.sucursal.Equals("CUAUTLA"))
                {

                    TB = BD.Tabla("SELECT id_auditoria_detalle," +

                              "alm.id_almacen," +

                              "art.clave," +

                              "CASE " +
                              "when alm.id_almacen = '1' then desc_super " +
                              "when alm.id_almacen = '5' then desc_super " +
                              "ELSE " +
                              "desc_mayoreo end as descripcion, " +

                              "case when alm.id_almacen = '2' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "when alm.id_almacen = '4' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "when alm.id_almacen = '6' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "else " +
                              "ISNULL(ex_total_inicio, 0) end as 'ex_total_inicio', " +


                              "case when alm.id_almacen = '2' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +
                              "when alm.id_almacen = '4' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +
                              "when alm.id_almacen = '6' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +

                              "else " +
                              "ISNULL(ex_total_conteo, 0) end as ex_actual_conteo, " +

                              "ex_auditoria, " +

                              "null, " +
                              //"(aud.ex_auditoria - aud.ex_total_inicio) as 'diferencia' , " +



                              "case " +
                              "when alm.id_almacen = '2' then (costo_promedio * relacion_venta) " +
                              "when alm.id_almacen = '4' then (costo_promedio * relacion_venta) " +
                              "when alm.id_almacen = '6' then (costo_promedio * relacion_venta) " +
                              "else " +
                              "costo_promedio end as costo, " +
                              //                     "when alm.id_almacen = '2' then costo_ultimo " +
                              //                     "when alm.id_almacen = '3' then costo_ultimo " +
                              //                     "when alm.id_almacen = '5' then costo_ultimo " +
                              //"else " +
                              //"costo_ultimo / relacion_venta end as costo, " +

                              "null, " +

                              "art.id_articulo," +
                              "aud.id_auditoria," +
                              "alm.id_almacen," +
                              "aud.estatus," +
                              "art.relacion_venta," +
                              "art.id_articulo," +
                              "case " +
                              "when alm.id_almacen = '2' then uni.descripcion " +
                              "when alm.id_almacen = '4' then uni.descripcion " +
                              "when alm.id_almacen = '6' then uni.descripcion " +
                              "else unime.descripcion end as 'rela/venta', " +




                              "isnull((select isnull(SUM(mad.cantidad),0)as 'entrada' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> (" + fechaInicial + ") and mat.es_entrada=1 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen),0), " +
                              "isnull((select isnull(SUM(mad.cantidad),0)as 'salida' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> (" + fechaInicial + ") and mat.es_entrada=0 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen),0), " +

                              //"isnull((select isnull(SUM(mad.cantidad),0)as 'entrada' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> '09-03-2022' and mat.es_entrada=1 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen and mat.clave not in('X')),0), " +
                              //"isnull((select isnull(SUM(mad.cantidad),0)as 'salida' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> '09-03-2022' and mat.es_entrada=0 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen and mat.clave not in('Y')),0) " +

                              "art.relacion_venta " +

                              "FROM auditoria_detalle aud " +
                              "INNER JOIN articulo art ON aud.id_articulo = art.id_articulo " +
                              "INNER JOIN unidad_medida unime ON art.id_unidad_venta = unime.id_unidad_medida " +
                              "INNER JOIN unidad_medida uni ON art.id_unidad_compra = uni.id_unidad_medida " +
                              "INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen " +




                              "WHERE " + Criterio + " ORDER BY art.clave ASC, alm.clave ASC;");


                }
                else
                {


                    TB = BD.Tabla("SELECT id_auditoria_detalle," +

                              "alm.id_almacen," +

                              "art.clave," +

                              "CASE " +
                              "when alm.id_almacen = '1' then desc_super " +
                              "when alm.id_almacen = '4' then desc_super " +
                              "ELSE " +
                              "desc_mayoreo end as descripcion, " +

                              "case when alm.id_almacen = '2' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "when alm.id_almacen = '3' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "when alm.id_almacen = '5' " +
                              "then " +
                              "ISNULL(ex_total_inicio, 0) / relacion_venta " +
                              "else " +
                              "ISNULL(ex_total_inicio, 0) end as 'ex_total_inicio', " +


                              "case when alm.id_almacen = '2' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +
                              "when alm.id_almacen = '3' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +
                              "when alm.id_almacen = '5' " +
                              "then " +
                              "ISNULL(ex_total_conteo, 0) / relacion_venta " +

                              "else " +
                              "ISNULL(ex_total_conteo, 0) end as ex_actual_conteo, " +

                              "ex_auditoria, " +

                              "null, " +
                              //"(aud.ex_auditoria - aud.ex_total_inicio) as 'diferencia' , " +



                              "case " +
                              "when alm.id_almacen = '2' then (costo_promedio * relacion_venta) " +
                              "when alm.id_almacen = '3' then (costo_promedio * relacion_venta) " +
                              "when alm.id_almacen = '5' then (costo_promedio * relacion_venta) " +
                              "else " +
                              "costo_promedio end as costo, " +
                              //                     "when alm.id_almacen = '2' then costo_ultimo " +
                              //                     "when alm.id_almacen = '3' then costo_ultimo " +
                              //                     "when alm.id_almacen = '5' then costo_ultimo " +
                              //"else " +
                              //"costo_ultimo / relacion_venta end as costo, " +

                              "null, " +

                              "art.id_articulo," +
                              "aud.id_auditoria," +
                              "alm.id_almacen," +
                              "aud.estatus," +
                              "art.relacion_venta," +
                              "art.id_articulo," +
                              "case " +
                              "when alm.id_almacen = '2' then uni.descripcion " +
                              "when alm.id_almacen = '3' then uni.descripcion " +
                              "when alm.id_almacen = '5' then uni.descripcion " +
                              "else unime.descripcion end as 'rela/venta', " +




                              "isnull((select isnull(SUM(mad.cantidad),0)as 'entrada' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> (" + fechaInicial + ") and mat.es_entrada=1 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen),0), " +
                              "isnull((select isnull(SUM(mad.cantidad),0)as 'salida' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> (" + fechaInicial + ") and mat.es_entrada=0 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen),0), " +

                              //"isnull((select isnull(SUM(mad.cantidad),0)as 'entrada' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> '09-03-2022' and mat.es_entrada=1 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen and mat.clave not in('X')),0), " +
                              //"isnull((select isnull(SUM(mad.cantidad),0)as 'salida' from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join movimiento_almacen_tipo mat on ma.id_movimiento_almacen_tipo=mat.id_movimiento_almacen_tipo inner join articulo arti on mad.id_articulo=arti.id_articulo  where ma.fecha_registro> '09-03-2022' and mat.es_entrada=0 and arti.clave=art.clave and mad.id_almacen=alm.id_almacen and mat.clave not in('Y')),0) " +

                              "art.relacion_venta " +

                              "FROM auditoria_detalle aud " +
                              "INNER JOIN articulo art ON aud.id_articulo = art.id_articulo " +
                              "INNER JOIN unidad_medida unime ON art.id_unidad_venta = unime.id_unidad_medida " +
                              "INNER JOIN unidad_medida uni ON art.id_unidad_compra = uni.id_unidad_medida " +
                              "INNER JOIN almacen alm ON aud.id_almacen = alm.id_almacen " +




                              "WHERE " + Criterio + " ORDER BY art.clave ASC, alm.clave ASC;");


                }



                while (TB.Read())
                {
                    try
                    {
                        //pbar.Value += 1;
                    }
                    catch { }
                    if (DBNull.Value.Equals(TB.GetValue(6)))
                    {
                        Difer = 0;
                        Import = 0;
                        exisSuma = 0;
                        exisTotal = 0;
                        Conteo = "";

                    }
                    else
                    {
                        Decimal costo = 0;

                        Conteo = TB.GetValue(6).ToString();
                        exisSuma = Convert.ToDecimal(TB.GetValue(4)) + Convert.ToDecimal(TB.GetValue(17));
                        exisTotal = exisSuma - Convert.ToDecimal(TB.GetValue(18));
                        //Dif     = Convert.ToDouble(TB.GetValue(6)) - Convert.ToDouble(TB.GetValue(5));
                        //Dif = exisTotal - Convert.ToDouble(TB.GetValue(6)) ;

                        costo = Convert.ToDecimal(TB.GetValue(8));

                        Dif = Convert.ToDecimal(TB.GetValue(6)) - Convert.ToDecimal(TB.GetValue(4));

                        Difer = Math.Round(Dif, 3);
                        Importe = Difer * costo;
                        Import = Math.Round(Importe, 3);


                    }
                    Decimal Cantidad = 0;
                    //Decimal ent = 0;
                    //Decimal sal = 0;
                    Decimal DifTotal = 0;


                    if (Sesion.usuario.sucursal.Equals("CUAUTLA"))
                    {

                        if (Convert.ToInt32(TB.GetValue(12)) == 2 || Convert.ToInt32(TB.GetValue(12)) == 4 || Convert.ToInt32(TB.GetValue(12)) == 6)
                        {
                            ent = Convert.ToDecimal(TB.GetValue(17)) / Convert.ToDecimal(TB.GetValue(19));
                            sal = Convert.ToDecimal(TB.GetValue(18)) / Convert.ToDecimal(TB.GetValue(19));
                        }
                        else
                        {
                            ent = Convert.ToDecimal(TB.GetValue(17));
                            sal = Convert.ToDecimal(TB.GetValue(18));
                        }

                    }
                    else
                    {


                        if (Convert.ToInt32(TB.GetValue(12)) == 2 || Convert.ToInt32(TB.GetValue(12)) == 5 || Convert.ToInt32(TB.GetValue(12)) == 5)
                        {
                            ent = Convert.ToDecimal(TB.GetValue(17)) / Convert.ToDecimal(TB.GetValue(19));
                            sal = Convert.ToDecimal(TB.GetValue(18)) / Convert.ToDecimal(TB.GetValue(19));
                        }
                        else
                        {
                            ent = Convert.ToDecimal(TB.GetValue(17));
                            sal = Convert.ToDecimal(TB.GetValue(18));
                        }

                    }




                    if (TB.GetValue(6).ToString() != "")
                    {

                        // DifTotal=(Convert.ToDecimal(TB.GetValue(4)) + ent - sal) - Convert.ToDecimal(TB.GetValue(6));

                        DifTotal = Convert.ToDecimal(TB.GetValue(6)) - (Convert.ToDecimal(TB.GetValue(4)) + ent - sal);
                    }
                    else
                    {
                        DifTotal = 0;
                    }

                    Importe = DifTotal * Convert.ToDecimal(TB.GetValue(8));
                    Import = Math.Round(Importe, 3);




                    dgrD.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), Conteo, DifTotal, TB.GetValue(8), Import, TB.GetValue(10), TB.GetValue(11), TB.GetValue(12), true, TB.GetValue(13), TB.GetValue(14), TB.GetValue(16), ent, sal, Convert.ToDecimal(TB.GetValue(4)) + ent - sal);
                }

                TB.Close();
                lblTotalCoincidencias.Text = dgrD.Rows.Count.ToString();

                if (dgrD.Rows.Count > 0)
                {
                    if (!chkF.Checked)
                    {
                        btnOmitir.Visible = false;
                        dgrD.Columns[6].ReadOnly = false;
                        dgrD.Columns[13].ReadOnly = true;

                        dgrD.Columns[1].ReadOnly = true;
                        dgrD.Columns[2].ReadOnly = true;
                        dgrD.Columns[3].ReadOnly = true;
                        dgrD.Columns[4].ReadOnly = true;
                        dgrD.Columns[5].ReadOnly = true;
                        dgrD.Columns[7].ReadOnly = true;
                        dgrD.Columns[8].ReadOnly = true;
                        dgrD.Columns[9].ReadOnly = true;
                        dgrD.Columns[10].ReadOnly = true;
                        dgrD.Columns[11].ReadOnly = true;
                        dgrD.Columns[12].ReadOnly = true;
                        dgrD.Columns[14].ReadOnly = true;
                        dgrD.Columns[15].ReadOnly = true;
                        dgrD.Columns[16].ReadOnly = true;
                        dgrD.Columns[17].ReadOnly = true;
                        dgrD.Columns[18].ReadOnly = true;
                        dgrD.Columns[19].ReadOnly = true;


                        chkM.Checked = false;
                        chkM.Enabled = true;
                        btnReactivar.Visible = false;
                        if (Sesion.usuario.idPerfil == 14 || Sesion.usuario.idPerfil == 1)
                        {
                            btnAplicar.Visible = true;
                        }
                        chkC.Visible = false;
                        Color BC;
                        BC = Color.White;

                        foreach (DataGridViewRow Re in dgrD.Rows)
                        {
                            if (Re.Cells[14].Value.ToString().Trim().Equals("3"))
                            {
                                BC = Color.DeepSkyBlue;
                                for (int i = 0; i < dgrD.RowCount; i++)
                                {
                                    if (Convert.ToBoolean(dgrD.Rows[i].Cells[13].Value.ToString()).Equals(true))
                                    {
                                        btnReactivar.Visible = false;
                                    }
                                    else
                                    {
                                        btnReactivar.Visible = true;
                                    }

                                    if (!dgrD.Rows[i].Cells[7].Value.ToString().Equals("0"))
                                    {
                                        BC = Color.Yellow;

                                        dgrD.Rows[i].DefaultCellStyle.BackColor = BC;


                                    }
                                    else
                                    {
                                        BC = Color.DeepSkyBlue;
                                        dgrD.Rows[i].DefaultCellStyle.BackColor = BC;
                                    }

                                }
                            }
                            else if (Re.Cells[14].Value.ToString().Trim().Equals("2"))
                            {
                                BC = Color.LightGreen;
                                for (Int32 Co = 0; Co < dgrD.Columns.Count; Co++) Re.Cells[Co].Style.BackColor = BC;
                            }
                            else if (Re.Cells[14].Value.ToString().Trim().Equals("4"))
                            {

                                BC = Color.Pink;
                                for (Int32 Co = 0; Co < dgrD.Columns.Count; Co++) Re.Cells[Co].Style.BackColor = BC;
                            }


                            //for (Int32 Co = 0; Co < dgrD.Columns.Count; Co++) Re.Cells[Co].Style.BackColor = BC;
                            //Color BC = Re.Cells[14].Value.ToString().Trim().Equals("3") ? Color.DeepSkyBlue : Color.LightGreen;


                            //for (Int32 Co = 0; Co < dgrD.Columns.Count; Co++) Re.Cells[Co].Style.BackColor = PP;
                        }
                    }
                    else
                    {
                        if (Sesion.usuario.idPerfil == 14 || Sesion.usuario.idPerfil == 1)
                        {
                            btnAplicar.Visible = true;
                        }
                        btnOmitir.Visible = true;
                        btnReactivar.Visible = false;

                        dgrD.Columns[6].ReadOnly = false;
                        dgrD.Columns[13].ReadOnly = true;

                        dgrD.Columns[1].ReadOnly = true;
                        dgrD.Columns[2].ReadOnly = true;
                        dgrD.Columns[3].ReadOnly = true;
                        dgrD.Columns[4].ReadOnly = true;
                        dgrD.Columns[5].ReadOnly = true;
                        dgrD.Columns[7].ReadOnly = true;
                        dgrD.Columns[8].ReadOnly = true;
                        dgrD.Columns[9].ReadOnly = true;
                        dgrD.Columns[10].ReadOnly = true;
                        dgrD.Columns[11].ReadOnly = true;
                        dgrD.Columns[12].ReadOnly = true;
                        dgrD.Columns[14].ReadOnly = true;
                        dgrD.Columns[15].ReadOnly = true;
                        dgrD.Columns[16].ReadOnly = true;
                        dgrD.Columns[17].ReadOnly = true;
                        dgrD.Columns[18].ReadOnly = true;
                        dgrD.Columns[19].ReadOnly = true;

                        chkM.Enabled = true;
                        dgrD.CurrentCell.Selected = false;
                        chkC.Visible = false;
                    }
                }
                Funciones.DG(dgrD);
                valoresCheck();
            }
        }

        private void btnSinFiltro_Click(object sender, EventArgs e)
        {

            //table.DefaultView.RowFilter = "";
            txtStringSearch.Text = "";
            //lblTotalC.Visible = false;
            //lblTotalCoincidencias.Visible = false;
            cmbAlmacen.SelectedIndex = 0;
            cmbDiferencias.SelectedIndex = 0;
            combConteo.SelectedIndex = 0;
            chkC.Visible = false;
            Filtrar();
        }

        private void btnReporteAuditoria_Click(object sender, EventArgs e)
        {
            CaratulaAuditoria ca = new CaratulaAuditoria(IDAuditoria);
            ca.StartPosition = FormStartPosition.CenterScreen;
            ca.ShowDialog();
        }

        private void dgrD_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            ValAnt = dgrD.CurrentCell.Value.ToString();
            if (!ValAnt.Equals(""))
            {
                valorAnterior = ValAnt;
            }
            else
            {
                dgrD.CurrentRow.Cells[6].Value = "";
                valorAnterior = "";
            }
        }

        private void dgrD_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!ValAnt.Equals(""))
            {
                decimal impAnt = 0;

                decimal impNue = 0;
                string fam = "";
                string val = "";
                double conteo = 0;
                double dif = 0;
                string diferencia = "";

                // datos para el insert de parcial_anaquel
                double anterior = 0;

                double fecha = 0;
                int id_auddet = 0;
                int id_articulo = 0;
                int id_auditoria = 0;
                int id_almacen = 0;
                int registro;
                double factor;

                try
                {
                    val = dgrD.CurrentCell.Value.ToString();
                }
                catch (Exception)
                {
                    val = "";
                    dgrD.CurrentCell.Value = "";
                }

                if (val.Equals(""))
                {
                    Filtrar();

                    valoresCheck();
                    //crear codigo de reversa 
                }
                else
                {
                    if (Funciones.IsNumeric(val))
                    {
                        //Decimal ent = 0;
                        //Decimal sal = 0;



                        diferencia = Convert.ToString(dgrD.CurrentRow.Cells[7].Value);
                        factor = Convert.ToDouble(dgrD.CurrentRow.Cells[15].Value);
                        fam = Convert.ToString(dgrD.CurrentRow.Cells[2].Value).ToString().Substring(0, 2);
                        impAnt = decimal.Parse(Convert.ToString(dgrD.CurrentRow.Cells[9].Value));


                        if (Convert.ToString(dgrD.CurrentRow.Cells[6].Value) != "")
                        {
                            //dgrD.CurrentRow.Cells[7].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[4].Value) - Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);
                            //dgrD.CurrentRow.Cells[7].Value = (Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value) - Convert.ToDouble(dgrD.CurrentRow.Cells[5].Value));
                            //dgrD.CurrentRow.Cells[7].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[5].Value) - Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);

                            ent = Convert.ToDecimal(dgrD.CurrentRow.Cells[17].Value);
                            sal = Convert.ToDecimal(dgrD.CurrentRow.Cells[18].Value);

                            dgrD.CurrentRow.Cells[7].Value = Convert.ToDecimal(dgrD.CurrentRow.Cells[6].Value) - (Convert.ToDecimal(dgrD.CurrentRow.Cells[4].Value) + ent - sal);




                            if (dgrD.CurrentRow.Cells[12].Value.ToString().Equals("2"))
                            {
                                dgrD.CurrentRow.Cells[9].Value = (Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value) *
                                                                  Convert.ToDouble(dgrD.CurrentRow.Cells[8].Value));
                            }
                            else
                            {
                                dgrD.CurrentRow.Cells[9].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value) *
                                                                 Convert.ToDouble(dgrD.CurrentRow.Cells[8].Value);
                            }
                        }
                        else
                        {
                            dgrD.CurrentRow.Cells[7].Value = "0.00";
                            dgrD.CurrentRow.Cells[9].Value = "0.00";
                            dgrD.CurrentRow.Cells[6].Value = "0.00";
                        }

                        impNue = decimal.Parse(Convert.ToString(dgrD.CurrentRow.Cells[9].Value));

                        foreach (DataGridViewRow row in dgrF.Rows)
                        {
                            if (fam == row.Cells["Clave"].Value.ToString())
                            {
                                row.Cells["Importe"].Value = (decimal.Parse(row.Cells["Importe"].Value.ToString()) - impAnt) + impNue;

                                conteo = Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);
                                dif = Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value);
                                id_auddet = Convert.ToInt32(dgrD.CurrentRow.Cells[0].Value);
                                id_articulo = Convert.ToInt32(dgrD.CurrentRow.Cells[10].Value);
                                id_auditoria = Convert.ToInt32(dgrD.CurrentRow.Cells[11].Value);
                                id_almacen = Convert.ToInt32(dgrD.CurrentRow.Cells[12].Value);

                                if (conteo.ToString() != valorAnterior)
                                {
                                    Guardar(conteo, dif, id_articulo, id_auditoria, id_almacen, id_auddet);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Solo puedes ingresar numeros", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgrD.CurrentCell.Value = valorAnterior;
                    }
                }
            }
            else
            {
                String impAnt = "";
                string impNue = "";
                string fam = "";
                double conteo = 0;
                double dif = 0;
                string diferencia = "";

                // datos para el insert de parcial_anaquel
                double anterior = 0;

                double fecha = 0;
                int id_auddet = 0;
                int id_articulo = 0;

                // para la consulta
                int id_arti = 0;
                id_arti = Convert.ToInt32(dgrD.CurrentRow.Cells[10].Value);
                int audi = 0;
                audi = Convert.ToInt32(dgrD.CurrentRow.Cells[11].Value);
                int alma = 0;
                alma = Convert.ToInt32(dgrD.CurrentRow.Cells[12].Value);
                // para la consulta

                Int32 ex_actual_inicio = 0;
                Int32 ex_apartado_inicio = 0;
                Int32 ex_venta_inicio = 0;
                Int32 ex_total_inicio = 0;



                int id_auditoria = 0;
                int id_almacen = 0;
                int registro;
                double factor;
                string val = Convert.ToString(dgrD.CurrentRow.Cells[6].Value);

                try
                {
                    val = dgrD.CurrentCell.Value.ToString();
                }
                catch (Exception)
                {
                    val = "";
                    dgrD.CurrentCell.Value = "";
                }

                if (Funciones.IsNumeric(val))
                {
                    diferencia = Convert.ToString(dgrD.CurrentRow.Cells[7].Value);
                    factor = Convert.ToDouble(dgrD.CurrentRow.Cells[15].Value);
                    fam = Convert.ToString(dgrD.CurrentRow.Cells[2].Value).ToString().Substring(0, 2);
                    impAnt = Convert.ToString(dgrD.CurrentRow.Cells[9].Value);

                    if (Convert.ToString(dgrD.CurrentRow.Cells[6].Value) != "")
                    {

                        TB =
                            BD.Tabla(
                                "select ex_actual_inicio,ex_apartado_inicio,ex_venta_inicio,ex_total_inicio from auditoria_detalle where id_articulo = " +
                                id_arti + " and id_almacen = " + alma + " and id_auditoria = " + audi + " ");
                        TB.Read();
                        ex_actual_inicio = Convert.ToInt32(TB.GetValue(0));
                        ex_apartado_inicio = Convert.ToInt32(TB.GetValue(1));
                        ex_venta_inicio = Convert.ToInt32(TB.GetValue(2));
                        ex_total_inicio = Convert.ToInt32(TB.GetValue(3));



                        BD.Ejecuta("UPDATE auditoria_detalle " +
                                   "SET " +
                                   "ex_actual_conteo   = " + ex_actual_inicio + ", " +
                                   "ex_apartado_conteo = " + ex_apartado_inicio + ", " +
                                   "ex_venta_conteo    = " + ex_venta_inicio + ", " +
                                   "ex_total_conteo    = " + ex_total_inicio + "  " +
                                   "WHERE id_articulo  = " + id_arti + " and id_almacen = " + alma + " and id_auditoria = " + audi + " ");

                        if (dgrD.CurrentRow.Cells[12].Value.ToString().Equals("2") || dgrD.CurrentRow.Cells[12].Value.ToString().Equals("4") || dgrD.CurrentRow.Cells[12].Value.ToString().Equals("6"))
                        {
                            dgrD.CurrentRow.Cells[4].Value = ex_actual_inicio / factor;
                            dgrD.CurrentRow.Cells[5].Value = ex_total_inicio / factor;

                        }
                        else
                        {
                            dgrD.CurrentRow.Cells[4].Value = ex_actual_inicio;
                            dgrD.CurrentRow.Cells[5].Value = ex_total_inicio;
                        }


                        //dgrD.CurrentRow.Cells[7].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[4].Value) - Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);
                        //dgrD.CurrentRow.Cells[7].Value = (Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value) -
                        //    Convert.ToDouble(dgrD.CurrentRow.Cells[5].Value));
                        //dgrD.CurrentRow.Cells[7].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[5].Value) - Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);

                        ent = Convert.ToDecimal(dgrD.CurrentRow.Cells[17].Value);
                        sal = Convert.ToDecimal(dgrD.CurrentRow.Cells[18].Value);

                        dgrD.CurrentRow.Cells[7].Value = Convert.ToDecimal(dgrD.CurrentRow.Cells[6].Value) - (Convert.ToDecimal(dgrD.CurrentRow.Cells[4].Value) + ent - sal);



                        if (dgrD.CurrentRow.Cells[12].Value.ToString().Equals("2"))
                        {
                            dgrD.CurrentRow.Cells[9].Value = (Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value) * Convert.ToDouble(dgrD.CurrentRow.Cells[8].Value));
                        }
                        else
                        {
                            dgrD.CurrentRow.Cells[9].Value = Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value) *
                                                             Convert.ToDouble(dgrD.CurrentRow.Cells[8].Value);
                        }
                    }
                    else
                    {
                        dgrD.CurrentRow.Cells[7].Value = "0.00";
                        dgrD.CurrentRow.Cells[9].Value = "0.00";
                        dgrD.CurrentRow.Cells[6].Value = "0.00";
                    }

                    impNue = (Convert.ToString(dgrD.CurrentRow.Cells[9].Value));

                    //foreach (DataGridViewRow row in dgrF.Rows)
                    //{
                    //if (fam == row.Cells["Clave"].Value.ToString())
                    //{
                    //row.Cells["Importe"].Value = (decimal.Parse(row.Cells["Importe"].Value.ToString()) - Convert.ToDecimal(impAnt)) + impNue;

                    conteo = Convert.ToDouble(dgrD.CurrentRow.Cells[6].Value);
                    dif = Convert.ToDouble(dgrD.CurrentRow.Cells[7].Value);
                    id_auddet = Convert.ToInt32(dgrD.CurrentRow.Cells[0].Value);
                    id_articulo = Convert.ToInt32(dgrD.CurrentRow.Cells[10].Value);
                    id_auditoria = Convert.ToInt32(dgrD.CurrentRow.Cells[11].Value);
                    id_almacen = Convert.ToInt32(dgrD.CurrentRow.Cells[12].Value);

                    if (conteo.ToString() != valorAnterior)
                    {
                        if (valorAnterior == "") valorAnterior = "0";
                        Guardar(conteo, dif, id_articulo, id_auditoria, id_almacen, id_auddet);
                    }
                }
                else
                {
                    dgrD.CurrentCell.Value = "";
                }
                //valoresCheck();
            }

            valoresCheck();
        }

        private void Guardar(double conteo = 0, double dif = 0, int id_articulo = 0, int id_auditoria = 0, int id_almacen = 0, int id_auddet = 0)
        {
            BD.Ejecuta("UPDATE auditoria_detalle SET ex_auditoria=" + conteo + ", diferencia=" + dif +
                        " WHERE id_articulo=" +
                        id_articulo + " AND id_auditoria=" + id_auditoria + " AND id_almacen=" + id_almacen + ";");
            int num =
                BD.EjecutaR("UPDATE parcial SET Cantidad = " + conteo + " WHERE Auditoria=" + id_auditoria + " AND Almacen=" +
                            id_almacen + " AND Articulo=" + id_articulo + " AND Registro = " + id_auddet + ";");
            if (num == 0)
            {
                BD.Ejecuta("INSERT INTO parcial VALUES(" + id_auditoria + "," + id_almacen + "," + id_articulo + "," +
                           id_anaquel + "," + conteo + ",NULL," + id_auddet + ",CURRENT_TIMESTAMP,NULL);");
            }
            //BD.Ejecuta("INSERT INTO parcialanaquel VALUES(" + id_auditoria + ", " + id_auddet + " ," + conteo + " - (" +
            // valorAnterior + " * (-1))," + id_anaquel + "," + valorAnterior + "," + conteo + "," + id_almacen +
            // ",0.00,0.00,FORMAT(CURRENT_TIMESTAMP,'yyyy-MM-dd HH:mm:ss'),'" + Sesion.usuario.nombreUsuario +
            // "')");

            BD.Ejecuta("INSERT INTO parcialanaquel VALUES(" + id_auditoria + ", " + id_auddet + " ," + conteo + " - (" +
             valorAnterior + " * (-1))," + id_anaquel + "," + valorAnterior + "," + conteo + "," + id_almacen +
             ",0.00,0.00,Convert(date,GETDATE()),'" + Sesion.usuario.nombreUsuario +
            "')");



            sumaTotalImportes();
        }

        private void chkgrid_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkgrid.Checked)
            {
                //llenado_dgrF();
            }
            else
            {
                valoresCheck();
                Funciones.DG(dgrF);
                Funciones.DG(dgrTotal);
                sumaTotalImportes();
            }
        }

        public void valoresCheck()
        {
            dgrF.Rows.Clear();
            string fam = "";
            bool SinE;
            double datobase = 0;
            double suma = 0;

            for (int i = 0; i < dgrD.RowCount; i++)
            {
                if ((bool)(dgrD.Rows[i].Cells[13].Value))
                {
                    if (Convert.ToString(dgrD.Rows[i].Cells[9].Value) != "")
                    {
                        SinE = true;
                        fam = dgrD.Rows[i].Cells[2].Value.ToString().Substring(0, 2);

                        for (int j = 0; j < dgrF.RowCount; j++)
                        {
                            if (fam == dgrF.Rows[j].Cells[0].Value.ToString().Substring(0, 2))
                            {
                                //dgrF.Rows[j].Cells[2].Value = Convert.ToDouble(dgrF.Rows[j].Cells[2].Value) + Convert.ToDouble(dgrD.Rows[i].Cells[9].Value);
                                dgrF.Rows[j].Cells[2].Value = Convert.ToDouble(dgrF.Rows[j].Cells[2].Value) + Convert.ToDouble(dgrD.Rows[i].Cells[9].Value);
                                SinE = false;
                            }
                        }
                        if (SinE)
                        {
                            TB = BD.Tabla("select descripcion from familia where clave='" + fam + "'", true);

                            datobase = Convert.ToDouble(dgrD.Rows[i].Cells[9].Value);

                            suma = Math.Round(datobase, 3);

                            dgrF.Rows.Add(fam, TB.GetString(0), suma);
                            TB.Close();
                        }
                    }
                }

            }

            Funciones.DG(dgrF);
            Funciones.DG(dgrTotal);
            sumaTotalImportes();
        }

        private void btnConteo_Click(object sender, EventArgs e)
        {
            if (IDAuditoria.Equals(""))
            {
                MessageBox.Show("Debe seleccionar una Auditoria");
            }
            else
            {
                Conteos conteos = new Conteos(IDAuditoria);
                conteos.ShowDialog();
            }

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {


            this.Cursor = Cursors.WaitCursor;
            //progressBar.Visible = true;
            //progressBar.Value = 0;
            TB = BD.Tabla("SELECT COUNT(*) FROM articulo A INNER JOIN familia F ON A.id_familia=F.id_familia WHERE F.clave IN ('" + Familias + "')", true);
            String valor = Familias;


            List<string> list = valor.Split(',').ToList();


            List<Consulta> consultas = new List<Consulta>();

            foreach (string item in list)
            {

                Consulta consulta = new Consulta();
                int cont = item.IndexOf('-');
                string Linea = item.Substring(0, 1);
                string Familia = item.Substring((cont + 1), 2);



                consulta.Familia = Familia.Replace("00", "");
                consulta.Linea = Linea.Replace("0", "");
                consultas.Add(consulta);
            }



            ////////////////////////
            List<string> querys = new List<string>();
            List<int> idsAux = new List<int>();
            List<int> ids = new List<int>();
            foreach (Consulta item in consultas)
            {
                string linea = item.Linea;
                string Familia = item.Familia;
                string query = "";

                if (linea != "" && Familia == "")
                {
                    query = "SELECT a.id_articulo FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio WHERE a.activo = '1' AND line.clave IN('" + linea + "') ORDER BY line.clave,a.clave";
                }
                if (linea == "" && Familia != "")
                {

                    if (Familia.Equals("ZZ"))
                    {
                        query = "SELECT a.id_articulo FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave NOT IN ('" + Familia + "') ORDER BY f.clave,a.clave";

                    }
                    else
                    {

                        query = "SELECT a.id_articulo FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN ('" + Familia + "') ORDER BY f.clave,a.clave";
                        //query = "SELECT a.id_articulo FROM articulo a INNER JOIN familia f ON a.id_familia=f.id_familia WHERE a.activo='1' AND f.clave IN ('" + Familia + "') ORDER BY f.clave,a.clave";
                    }


                }
                if (linea != "" && Familia != "")
                {
                    query = "SELECT a.id_articulo FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia=f.id_familia WHERE a.activo = '1' AND line.clave IN('" + linea + "') and f.clave in('" + Familia + "') ORDER BY line.clave,a.clave";
                }

                TB = BD.Tabla(query);

                if (!query.Equals(""))
                {

                    while (TB.Read())
                    {

                        ids.Add(TB.GetInt32(0));

                        // MessageBox.Show("no se genero bien la auditoria VUELVE A GENERARLA");


                        //if (!ids.Contains(Convert.ToInt32(TB.GetString(0))))
                        //{

                        //}
                        //dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
                    }
                    TB.Close();
                    //lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
                    //Funciones.DG(dgvArticulos);
                }
                else
                {

                    MessageBox.Show("hay problemas GENERA NUEVAMENTE LA AUDITORIA");

                    BD.Ejecuta("delete from auditoria_detalle where id_auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from parcial where auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from parcialanaquel where auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from auditoria where id_auditoria = " + idAuditoria + "");


                    // MessageBox.Show("AUDITORIA ELIMINADA CON EXITO");

                    WFAutorizarAuditoria_Load(sender, null);


                }



            }
            idsAux = (from a in ids
                      select a).Distinct().ToList();
            string LISTID = "";

            foreach (int item in idsAux)
            {
                LISTID += item + ",";
            }

            LISTID = LISTID.Trim(',');

            //foreach (string item in querys)
            //{
            //TB = BD.Tabla("SELECT line.clave + '   ' + line.descripcion, a.clave, a.desc_super FROM articulo a INNER JOIN linea_negocio line ON a.id_linea_negocio = line.id_linea_negocio inner join familia f on a.id_familia = f.id_familia WHERE a.activo = '1' AND a.id_articulo IN(" + LISTID + ")  ORDER BY line.clave, a.clave");

            //while (TB.Read()) dgvArticulos.Rows.Add(TB.GetString(0), TB.GetString(1), TB.GetString(2));
            //TB.Close();
            //lbCantidad.Text = dgvArticulos.Rows.Count.ToString();
            //Funciones.DG(dgvArticulos);


            //////////////////////


            if (!valor.Equals("0"))
            {

                //progressBar.Maximum = Convert.ToInt32(TB.GetValue(0)) * Almacenes.Length;
                for (Int16 Ra = 0; Ra < Almacenes.Length; Ra++)
                {
                    //TB = BD.Tabla("SELECT A.id_articulo,A.clave,A.desc_super,ISNULL(E.existencia_actual,0),ISNULL(E.existencia_apartado,0),ISNULL(E.existencia_venta,0),ISNULL(E.existencia_actual,0)+ISNULL(E.existencia_apartado,0)+ISNULL(E.existencia_venta,0) FROM articulo A INNER JOIN familia F ON A.id_familia=F.id_familia LEFT OUTER JOIN articulo_existencia E ON A.id_articulo=E.id_articulo AND E.id_almacen='" + Almacenes[Ra] + "' WHERE F.clave IN ('" + Familias + "')");
                    TB = BD.Tabla("SELECT A.id_articulo,A.clave,A.desc_super,ISNULL(E.existencia_actual,0),ISNULL(E.existencia_apartado,0),ISNULL(E.existencia_venta,0),ISNULL(E.existencia_actual,0)+ISNULL(E.existencia_apartado,0)+ISNULL(E.existencia_venta,0) FROM articulo A INNER JOIN familia F ON A.id_familia=F.id_familia LEFT OUTER JOIN articulo_existencia E ON A.id_articulo=E.id_articulo AND E.id_almacen='" + Almacenes[Ra] + "' WHERE a.id_articulo IN (" + LISTID + ")");

                    while (TB.Read())
                    {
                        //progressBar.Value += 1;
                        BD.Ejecuta("INSERT INTO auditoria_detalle (id_auditoria,id_articulo,ex_actual_inicio,ex_apartado_inicio,ex_venta_inicio,ex_total_inicio,id_almacen,estatus) VALUES ('" + IDAuditoria + "','" + TB.GetValue(0).ToString() + "','" + TB.GetValue(3).ToString() + "','" + TB.GetValue(4).ToString() + "','" + TB.GetValue(5).ToString() + "','" + TB.GetValue(6).ToString() + "','" + Almacenes[Ra] + "','1')");
                        Application.DoEvents();
                    }
                    TB.Close();
                }
                BD.Ejecuta("UPDATE auditoria SET fecha_inicio=GETDATE(),id_auditoria_estatus='2' WHERE id_auditoria='" + IDAuditoria + "'");
                cmbAuditoria.SelectedIndex = 0;
                //progressBar.Visible = false;
                this.Cursor = Cursors.Default;
                MessageBox.Show("Proceso terminado" + Environment.NewLine + "Seleccione nuevamente la auditoria");

            }
            else
            {

                TB = BD.Tabla("SELECT COUNT(*) FROM articulo A INNER JOIN linea_negocio line ON A.id_linea_negocio=line.id_linea_negocio WHERE line.clave IN ('" + Familias + "')", true);

                for (Int16 Ra = 0; Ra < Almacenes.Length; Ra++)
                {
                    TB = BD.Tabla("SELECT A.id_articulo,A.clave,A.desc_super,ISNULL(E.existencia_actual,0),ISNULL(E.existencia_apartado,0),ISNULL(E.existencia_venta,0),ISNULL(E.existencia_actual,0)+ISNULL(E.existencia_apartado,0)+ISNULL(E.existencia_venta,0) FROM articulo A INNER JOIN linea_negocio line ON A.id_linea_negocio=line.id_linea_negocio LEFT OUTER JOIN articulo_existencia E ON A.id_articulo=E.id_articulo AND E.id_almacen='" + Almacenes[Ra] + "' WHERE line.clave IN ('" + Familias + "')");

                    while (TB.Read())
                    {
                        //progressBar.Value += 1;
                        BD.Ejecuta("INSERT INTO auditoria_detalle (id_auditoria,id_articulo,ex_actual_inicio,ex_apartado_inicio,ex_venta_inicio,ex_total_inicio,id_almacen,estatus) VALUES ('" + IDAuditoria + "','" + TB.GetValue(0).ToString() + "','" + TB.GetValue(3).ToString() + "','" + TB.GetValue(4).ToString() + "','" + TB.GetValue(5).ToString() + "','" + TB.GetValue(6).ToString() + "','" + Almacenes[Ra] + "','1')");
                        Application.DoEvents();
                    }
                    TB.Close();
                }
                BD.Ejecuta("UPDATE auditoria SET fecha_inicio=GETDATE(),id_auditoria_estatus='2' WHERE id_auditoria='" + IDAuditoria + "'");
                cmbAuditoria.SelectedIndex = 0;
                //progressBar.Visible = false;
                this.Cursor = Cursors.Default;
                MessageBox.Show("Proceso terminado" + Environment.NewLine + "Seleccione nuevamente la auditoria");

            }


            //while (TB.Read()) {
            //}

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Se Omitiran los Articulos Seleccionados", "OMITIR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                for (int i = 0; i < dgrD.RowCount; i++)
                {
                    if (Convert.ToBoolean(dgrD.Rows[i].Cells[13].Value.ToString()) && dgrD.Rows[i].Cells[6].Value.ToString() != "")
                    {
                        int id_articulo = 0;
                        int id_almacen = 0;

                        String Familia = dgrD.CurrentRow.Cells[2].Value.ToString();
                        //string clavFam     = Familia.Substring(0, 2);
                        //string import      = Convert.ToString(dgrD.CurrentRow.Cells[9].Value);
                        //string dgrFmporte  = Convert.ToString(dgrF.CurrentRow.Cells[2].Value);
                        string dgrFam = dgrF.CurrentRow.Cells[0].Value.ToString();
                        string clavFamDgrF = dgrFam.Substring(0, 2);
                        id_articulo = Convert.ToInt32(dgrD.CurrentRow.Cells[10].Value);
                        id_almacen = Convert.ToInt32(dgrD.CurrentRow.Cells[12].Value);
                        Boolean checks = Convert.ToBoolean(dgrD.CurrentRow.Cells[13].Value);


                        for (int j = 0; j < dgrF.RowCount; j++)
                        {
                            if (dgrD.Rows[i].Cells[2].Value.ToString().Substring(0, 2) == dgrF.Rows[j].Cells[0].Value.ToString().Substring(0, 2))
                            {
                                dgrF.Rows[j].Cells[2].Value = Convert.ToDouble(dgrF.Rows[j].Cells[2].Value.ToString()) - Convert.ToDouble(dgrD.Rows[i].Cells[9].Value.ToString());
                                BD.Ejecuta("UPDATE auditoria_detalle SET estatus='3' WHERE id_auditoria_detalle='" +
                                           dgrD.Rows[i].Cells[0].Value.ToString() + "'");
                            }
                        }
                    }
                }
            }

            Filtrar();
            Funciones.DG(dgrF);
            Funciones.DG(dgrTotal);
            sumaTotalImportes();

        }


        private void btnRevalidar_Click(object sender, EventArgs e)
        {
            ////dgrR.Rows.Clear();
            ventanaRevalidar.Visible = true;
            btnVerTablaRevalidacion.Visible = true;
            btnAgregarTablaRev.Visible = true;
            btnCerrarRevalidartt.Visible = true;

        }


        private void btnVerTablaRevalidacion_Click(object sender, EventArgs e)
        {
            dgrR.Rows.Clear();
            qrRevalidacion.Image = null;
            button1.Visible = true;
            panel1.Visible = true;
            dgrR.Visible = true;
            btnCerrarRevalidacion.Visible = true;
            ventanaRevalidar.Visible = false;
            cmbRevalidacion.Visible = true;


            string Criterio30 = "id_auditoria ='" + IDAuditoria + "'";

            BD.FCombo(cmbRevalidacion, " SELECT DISTINCT clave_sincronizacion FROM revalidacion where " + Criterio30 + " ");



            /*TB = BD.Tabla("select alm.id_almacen, ana.clave as 'anaquel', art.clave, art.desc_super,parc.Usuario " +
                         "from parcial p " +
                         "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                         "join anaquel ana on p.Anaquel = id_anaquel " +
                         "join Articulo art on art.id_articulo = p.articulo " +
                         "join parcialanaquel parc on p.Registro = parc.Registro " +
                         "WHERE " + Criterio30 + " AND p.Cantidad > 0 " +
                         //"and parc.Usuario <> 'MASTER' " +
                         //"and p.Almacen = '" + id_almacen + "' " +
                         "group by p.Registro, alm.id_almacen, ana.clave, art.clave, art.desc_super,parc.Usuario");
            */

            TB = BD.Tabla("select * from Revalidacion where " + Criterio30 + " and generado_QR = 0 ");


            while (TB.Read())
            {
                dgrR.Rows.Add(TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5));

            }

            TB.Close();

        }



        private void cmbRevalidacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgrR.Rows.Clear();
            string ClaveComboRev = cmbRevalidacion.Text;


            if (!cmbRevalidacion.Text.Equals(""))
            {

                button1.Visible = false;

                //TB = BD.Tabla("select * from Revalidacion where clave_sincronizacion = '" + ClaveComboRev + "' and generado_QR = 1 ");


                TB = BD.Tabla("select id_almacen, anaquel, articulo, descripcion from Revalidacion where clave_sincronizacion = '" + ClaveComboRev + "' and generado_QR = 1 group by id_almacen,articulo,descripcion,anaquel");



                while (TB.Read())
                {
                    dgrR.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3));

                }

                TB.Close();



                qrRevalidacion.Image = gen_qr(ClaveComboRev, 200);
            }


        }


        private void btnAgregarTablaRev_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Se agregaran los articulos seleccionados", "Agregar", MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK)
            {

                int id_revalidacion = 0;

                TB = BD.Tabla("select top(1) isnull(id_revalidacion,0 )+1 from revalidacion order by 1 desc ");

                while (TB.Read())
                {
                    id_revalidacion = Convert.ToInt32(TB.GetValue(0));
                }



                for (int i = 0; i < dgrD.RowCount; i++)
                {
                    if (Convert.ToBoolean(dgrD.Rows[i].Cells[13].Value.ToString()) && dgrD.Rows[i].Cells[6].Value.ToString() != "")
                    {
                        int id_articulo = 0;
                        int id_almacen = 0;


                        string Criterio30 = "parc.Auditoria ='" + IDAuditoria + "'";

                        id_almacen = Convert.ToInt32(dgrD.Rows[i].Cells[12].Value);




                        string claveArt = dgrD.Rows[i].Cells[2].Value.ToString();
                        string NomArt = dgrD.Rows[i].Cells[3].Value.ToString();


                        string clavFam = claveArt.Substring(0, 2);
                        string import = Convert.ToString(dgrD.CurrentRow.Cells[9].Value);
                        //string dgrFmporte  = Convert.ToString(dgrF.CurrentRow.Cells[2].Value);
                        id_articulo = Convert.ToInt32(dgrD.CurrentRow.Cells[10].Value);

                        Boolean checks = Convert.ToBoolean(dgrD.CurrentRow.Cells[13].Value);



                        BD.Ejecuta("UPDATE auditoria_detalle SET estatus='4' WHERE id_auditoria_detalle='" + dgrD.Rows[i].Cells[0].Value.ToString() + "'");


                        /*TB = BD.Tabla("select ana.clave as 'anaquel',parc.Usuario " +
                        "from parcial p " +
                        "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                        "join anaquel ana on p.Anaquel = id_anaquel " +
                        "join Articulo art on art.id_articulo = p.articulo " +
                        "join parcialanaquel parc on p.Registro = parc.Registro " +
                        "WHERE " + Criterio30 + " AND p.Cantidad > 0 and art.clave = '" + claveArt + "' and alm.id_almacen = '" + id_almacen + "' " +
                        "group by p.Registro, alm.id_almacen, ana.clave, art.clave, art.desc_super, parc.Usuario ");
                        */

                        TB = BD.Tabla("select ana.clave as 'anaquel',parc.Usuario " +
                        "from parcial p " +
                        "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                        "join anaquel ana on p.Anaquel = id_anaquel " +
                        "join Articulo art on art.id_articulo = p.articulo " +
                        "join parcialanaquel parc on p.Registro = parc.Registro " +
                        "WHERE " + Criterio30 + " and art.clave = '" + claveArt + "' and alm.id_almacen = '" + id_almacen + "' " +
                        "group by parc.Registro, alm.id_almacen, ana.clave, art.clave, art.desc_super, parc.Usuario ");



                        while (TB.Read())
                        {
                            dgrR.Rows.Add(TB.GetValue(0), TB.GetValue(1));


                            BD.Ejecuta("INSERT INTO Revalidacion VALUES( '" + IDAuditoria + "' , '" + id_almacen + "', '" + TB.GetValue(0) + "', '" + claveArt + "','" + NomArt + "','" + TB.GetValue(1) + "',4,0, '" + id_revalidacion + "',0,'','') ");

                        }

                        TB.Close();

                    }

                }

                Filtrar();
                Funciones.DG(dgrF);
                Funciones.DG(dgrTotal);
                sumaTotalImportes();

            }

        }


        private void button1_Click_2(object sender, EventArgs e)
        {

            string Criterio31 = "id_auditoria ='" + IDAuditoria + "'";


            int consecutivo = 0;

            TB = BD.Tabla("select top(1) isnull(id_revalidacion,0 )+1 from revalidacion order by 1 desc ");

            while (TB.Read())
            {
                consecutivo = Convert.ToInt32(TB.GetValue(0));
            }


            string aumentarNun = "R" + consecutivo;
            string todojunto = aumentarNun + "_" + ClaveSincronizacionRevalidacion;

            BD.Ejecuta("UPDATE revalidacion SET generado_QR ='1', clave_sincronizacion = '" + todojunto + "',consecutivo= '" + consecutivo + "' WHERE " + Criterio31 + " and generado_QR= '0' ");

            TB.Close();

            MessageBox.Show("Se genero la Revalidacion " + todojunto + " ");

            BD.FCombo(cmbRevalidacion, " SELECT DISTINCT clave_sincronizacion FROM revalidacion ");


            qrRevalidacion.Image = gen_qr(todojunto, 200);


        }


        private void btnReactivar_Click(object sender, EventArgs e)
        {
            double import = Convert.ToDouble(dgrD.CurrentRow.Cells[9].Value);
            double dgrFmporte = Convert.ToDouble(dgrF.CurrentRow.Cells[2].Value);
            String Familia = dgrD.CurrentRow.Cells[2].Value.ToString();
            string clavFam = Familia.Substring(0, 2);

            for (int i = 0; i < dgrD.RowCount; i++)
            {
                if (Convert.ToBoolean(dgrD.Rows[i].Cells[13].Value.ToString()))
                {
                    //foreach (DataGridViewRow le in dgrF.Rows)
                    for (int j = 0; j < dgrF.RowCount; j++)
                    {
                        if (dgrD.Rows[i].Cells[2].Value.ToString().Substring(0, 2) == dgrF.Rows[j].Cells[0].Value.ToString().Substring(0, 2))
                        {
                            dgrF.Rows[j].Cells[2].Value = Convert.ToDouble(dgrF.Rows[j].Cells[2].Value.ToString()) + Convert.ToDouble(dgrD.Rows[i].Cells[9].Value.ToString());
                            BD.Ejecuta("UPDATE auditoria_detalle SET estatus='1' WHERE id_auditoria_detalle='" + dgrD.Rows[i].Cells[0].Value.ToString() + "'");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un articulo");
                }

                btnReactivar.Visible = false;
            }
            Filtrar();

            Funciones.DG(dgrF);
            Funciones.DG(dgrTotal);
            sumaTotalImportes();
            valoresFiltrado();
        }

        private void dgrD_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgrD.CurrentCellAddress.X == 13)
            {
                if (!dgrD.CurrentRow.Cells[14].Value.ToString().Trim().Equals("2")) dgrD.CurrentCell.Value = !(bool)dgrD.CurrentCell.Value;
            }

        }

        private void dgrF_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgrF.CurrentCellAddress.X == 3)
            {
                dgrF.CurrentCell.Value = !(bool)dgrF.CurrentCell.Value;
            }
        }

        private void dgrF_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string fam = "";
            fam = dgrF.Rows[e.RowIndex].Cells[0].Value.ToString();

            if (fam.Length > 0)
            {
                Conteos conteos = new Conteos(IDAuditoria, fam);
                conteos.ShowDialog();
            }
            else
            {
                MessageBox.Show("Sin datos de familia", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkM_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow Re in dgrD.Rows)
            {
                Re.Cells[13].Value = chkM.Checked;
            }
        }

        public void valoresFiltrado()
        {
            dgrF.Rows.Clear();
            string fam = "";
            bool SinE;

            for (int i = 0; i < dgrD.RowCount; i++)
            {
                if (Convert.ToString(dgrD.Rows[i].Cells[9].Value) != "")
                {
                    SinE = true;
                    fam = dgrD.Rows[i].Cells[2].Value.ToString().Substring(0, 2);

                    for (int j = 0; j < dgrF.RowCount; j++)
                    {
                        if (fam == dgrF.Rows[j].Cells[0].Value.ToString().Substring(0, 2))
                        {
                            dgrF.Rows[j].Cells[2].Value = Convert.ToDouble(dgrF.Rows[j].Cells[2].Value) + Convert.ToDouble(dgrD.Rows[i].Cells[9].Value);
                            SinE = false;
                        }
                    }
                    if (SinE)
                    {
                        TB = BD.Tabla("select descripcion from familia where clave='" + fam + "'", true);
                        dgrF.Rows.Add(fam, TB.GetString(0), dgrD.Rows[i].Cells[9].Value);
                        TB.Close();
                    }
                }
            }

            Funciones.DG(dgrF);
            Funciones.DG(dgrTotal);
            sumaTotalImportes();
        }

        private void chkF_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < dgrD.RowCount; i++)
            {
                if (Convert.ToString(dgrD.Rows[i].Cells[9].Value) == "")
                {
                    btnOmitir.Visible = false;
                    btnReactivar.Visible = false;
                }
            }

            Filtrar();
            valoresFiltrado();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿ Deseas Exportar a Excel ?", "EXPORTAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int row = dgrD.Rows.Count;

                if (row > 0)
                {
                    ExportarExcel();
                }
                else
                {
                    MessageBox.Show("No hay resultados para exportar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


                //SLDocument document = new SLDocument();

                //document.SetCellValue(1, 1, "Almacen");
                //document.SetCellValue(1, 2, "Clave");
                //document.SetCellValue(1, 3, "Articulo");
                //document.SetCellValue(1, 4, "Ext.Inicial");
                //document.SetCellValue(1, 5, "Ext.conteo");
                //document.SetCellValue(1, 6, "Conteo");
                //document.SetCellValue(1, 7, "Diferencia");
                //document.SetCellValue(1, 8, "Costo");
                //document.SetCellValue(1, 9, "Importe");

                //foreach (DataGridViewRow Re in dgrD.Rows)
                //{
                //	for (int Co = 1; Co < dgrD.Columns.Count - 5; Co++)
                //	{
                //		document.SetCellValue(Re.Index + 2, Co, Re.Cells[Co].Value.ToString());
                //	}
                //}
                //string Archivo = @"C:\Users\Asus\Documents\Reportes de Excel\" + cmbAuditoria.Text + ".XLSX";
                //document.SaveAs(Archivo);
                //Process.Start(Archivo);
            }
        }

        public void ExportarExcel()

        {
            _Application app = new Microsoft.Office.Interop.Excel.Application();
            _Workbook workbook = app.Workbooks.Add(Type.Missing);
            _Worksheet worksheet = null;
            app.Visible = false;
            worksheet = workbook.Sheets["Hoja1"];
            worksheet = workbook.ActiveSheet;
            worksheet.Name = "Hoja1";

            //Cabeceras
            for (int i = 0; i < dgrD.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1] = dgrD.Columns[i].HeaderText.Trim();
            }

            //Valores
            for (int i = 0; i < dgrD.Rows.Count; i++)
            {
                for (int j = 0; j < dgrD.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = dgrD.Rows[i].Cells[j].Value.ToString().Trim();
                }
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
            saveFileDialog.Title = "Guardar archivo";
            saveFileDialog.FileName = "";
            saveFileDialog.ShowDialog();

            if (saveFileDialog.FileName != "")
            {
                workbook.SaveAs(saveFileDialog.FileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                app.Quit();
            }
        }

        private Bitmap gen_qr(string content, int image_size)

        {
            QrEncoder qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(content, out qrCode);
            GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(image_size, QuietZoneModules.Zero), Brushes.Black, Brushes.White);
            MemoryStream ms = new MemoryStream();
            renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
            var image = new Bitmap(new Bitmap(ms), new Size(new Point(image_size / 2, image_size / 2)));
            return image;
        }

        public void RefreshProgress(int value, string mensaje)
        {
            if (this == null) return;

            this.Invoke(new MethodInvoker(delegate
            {
                //progressBar.Visible = true;
                //progressBar.Maximum++;
                ////progressBar.Maximum ++;
                //progressBar.Value++;
                //progressBar.Refresh();
                lblProcess.Visible = true;
                lblProcess.Text = mensaje;
                lblProcess.Refresh();
            }));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Desea aplicar los ajuste de auditoría?", "Confirmacion De Datos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dRes == DialogResult.Yes)
            {
                aplicar();


                /////// insertar en tabla de auditoria_Estadisticas ///////



                BD.Ejecuta(" UPDATE auditoria_Estadisticas SET termino_revalidacion = GETDATE()  " +
                "WHERE nombre_Auditoria='" + cmbAuditoria.Text + "'  ");


            }
        }

        private void aplicar()
        {
            String Familia = "";


            if (dgrD.Rows.Count > 0)
            {
                control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.aplicar_auditoria, "Auditoría");
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoria);
                control.verificaAutorizacion();
            }
            else
            {
                btnAplicar.Enabled = false;

                if (!cmbAuditoria.Text.Equals(""))
                {
                    TB = BD.Tabla("SELECT fecha_inicio,clave_sincronizacion,id_auditoria,descripcion,fecha_aplico,ISNULL(almacenes,''),ISNULL(familias,'') FROM auditoria,auditoria_estatus WHERE nombre='" + cmbAuditoria.Text + "' AND auditoria.id_auditoria_estatus=auditoria_estatus.id_auditoria_estatus", true);
                    lbfecha.Text = TB.GetDateTime(0).ToString("dd-MMM-yyyy").ToUpper();
                    lblClaveSincronizacion.Text = TB.GetString(1);
                    IDAuditoria = TB.GetValue(2).ToString();
                    idAuditoria = Convert.ToInt32(IDAuditoria);
                    lbTotal.Text = DBNull.Value.Equals(TB.GetValue(4)) ? "--" : TB.GetDateTime(4).ToString("dd-MMM-yyyy").ToUpper().Replace(".", "");
                    lbTotal.Text = "AUDITORIA";
                    lbNombre.Text = TB.GetString(3);
                    Almacenes = TB.GetString(5).Split(',');
                    Familias = TB.GetString(6).Replace(",", "','");
                }

                MessageBox.Show("No cuenta con registros para aplicar los ajustes", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void auditoria(bool autorizado)
        {

            if (autorizado)
            {
                string mensaje = string.Empty;
                bool error = false;
                Tuple
                    <List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>> listas = obtenerAuditorias();

                int idSuc = Sesion.usuario.idSucursal;
                int idAlm = 0;
                int idCaja = Sesion.usuario.idCaja;
                string folio = string.Empty;
                string obs = string.Empty;
                decimal subT = 0;
                decimal des = 0;
                decimal totN = 0;
                int idUsu = Sesion.usuario.idUsuario;
                int idUA = control.obtenerIdUsuarioAutorizo();
                string idRef = string.Empty;
                string referencia = string.Empty;
                string codAut = string.Empty;
                string folioF = string.Empty;
                int idSucO = 0;
                int idSucD = 0;
                int idAlmO = 0;
                int idProv = 0;
                int idCliente = 0;
                List<MovimientoAlmacenDetalle> lstMAD;


                if (listas.Item1.Count > 0)
                {
                    MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado(
                        (int)EsquemaMovimientosAlmacen.AuditoriaEntrada, EsquemaMovimientosAlmacen.AuditoriaEntrada.ToString(),
                        idSuc, idAlm, idCaja, folio, obs, subT, des,
                        totN, idUsu, idUA, idRef, referencia, codAut, folioF, idSucO, idSucD, idAlmO, idProv, idCliente, 0, 0,
                        0);

                    Result<MovimientoAlmacenReglas> result =
                        iReglas.obtenerReglas((int)EsquemaMovimientosAlmacen.AuditoriaEntrada);
                    if (result.isSuccess())
                    {
                        var item = 1;
                        MovimientoAlmacenReglas reglas = result.getResult();
                        foreach (ListaIDsCantidadAuditoria producto in listas.Item1)
                        {
                            RefreshProgress((int)Math.Round((30 / Convert.ToDecimal(listas.Item1.Count)) * item) + 30, "");
                            lstMAD = new List<MovimientoAlmacenDetalle>();
                            MovimientoAlmacenDetalle mad = new MovimientoAlmacenDetalle(
                                0, 0, producto.almacen, producto.id, 1, producto.cantidad, 0, 0, 0, 0,
                                reglas.entradaArticulo, reglas.salidaArticulo, reglas.entradaArticuloExistencia,
                                reglas.salidaArticuloExistencia,
                                reglas.afectaCostoUltimo, reglas.afectaCostoPromedio, producto.cantidad * reglas.factor
                                );
                            lstMAD.Add(mad);
                            mae.idAlmacen = producto.almacen;
                            mae.observaciones = cmbAuditoria.Text;
                            Core.Modelos.MovimientoAlmacen ma = new MovimientoAlmacen(mae, lstMAD);
                            Result<Tuple<int, string>> resultado = iGMA.guardarAuditoria(ma, iMAE, iMAD);

                            if (resultado.isSuccess())
                            {
                                BD.Ejecuta("UPDATE auditoria_detalle SET estatus='2' WHERE id_auditoria_detalle='" + producto.id_auditoriaDetalle + "'");
                            }


                            item++;
                        }
                    }
                    else
                    {
                        error = true;
                    }
                }

                if (!error)
                {
                    //Si no hubo error trabaja con diferencias negativas
                    if (listas.Item2.Count > 0)
                    {
                        MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado(
                            (int)EsquemaMovimientosAlmacen.AuditoriaSalida, EsquemaMovimientosAlmacen.AuditoriaSalida.ToString(),
                            idSuc, idAlm,
                            idCaja, folio, obs, subT, des,
                            totN, idUsu, idUA, idRef, referencia, codAut, folioF, idSucO, idSucD, idAlmO, idProv, idCliente, 0, 0
                            , 0);
                        Result<MovimientoAlmacenReglas> result =
                            iReglas.obtenerReglas((int)EsquemaMovimientosAlmacen.AuditoriaSalida);
                        if (result.isSuccess())
                        {
                            var item = 1;
                            MovimientoAlmacenReglas reglas = result.getResult();
                            foreach (ListaIDsCantidadAuditoria producto in listas.Item2)
                            {
                                RefreshProgress((int)Math.Round((20 / Convert.ToDecimal(listas.Item2.Count)) * item) + 60, "");
                                lstMAD = new List<MovimientoAlmacenDetalle>();
                                MovimientoAlmacenDetalle mad = new MovimientoAlmacenDetalle(0, 0, producto.almacen, producto.id, 1,
                                    producto.cantidad, 0, 0, 0, 0,
                                    reglas.entradaArticulo, reglas.salidaArticulo, reglas.entradaArticuloExistencia,
                                    reglas.salidaArticuloExistencia, reglas.afectaCostoUltimo, reglas.afectaCostoPromedio,
                                    producto.cantidad);
                                lstMAD.Add(mad);
                                mae.idAlmacen = producto.almacen;
                                mae.observaciones = producto.id_auditoriaDetalle.ToString();
                                Core.Modelos.MovimientoAlmacen ma = new MovimientoAlmacen(mae, lstMAD);
                                Result<Tuple<int, string>> resultado = iGMA.guardarAuditoria(ma, iMAE, iMAD);


                                if (resultado.isSuccess())
                                {
                                    BD.Ejecuta("UPDATE auditoria_detalle SET estatus='2' WHERE id_auditoria_detalle='" + producto.id_auditoriaDetalle + "'");
                                }

                                item++;
                            }
                        }
                        else
                        {
                            error = true;
                        }
                    }
                }

                if (!error)
                {
                    if (listas.Item3.Count > 0 && listas.Item4.Count > 0)
                    {
                        Result<bool> res = iAuditoria.actualizarExistenciaAuditoria(listas.Item3, listas.Item4);
                        if (!res.isSuccess())
                        {
                            error = true;
                        }
                    }
                }

                if (error)
                {
                    MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    Result<bool> resA = iAuditoria.guardarAplicada(idAuditoria);
                    if (resA.isSuccess())
                    {

                        //progressBar.Visible = true;

                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                //progressBar.Visible = false;
                btnReporteAuditoria.Enabled = true;
                if (Sesion.usuario.idPerfil == 14 || Sesion.usuario.idPerfil == 1)
                {
                    btnAplicar.Visible = true;
                }
                btnReactivar.Visible = false;
                btnOmitir.Visible = false;
            }

            Filtrar();
        }

        private void cmbDiferencias_SelectedIndexChanged(object sender, EventArgs e)
        {
            idFamilia = "";

            if (!cmbDiferencias.Text.Equals(""))
            {
                TB = BD.Tabla("select id_familia from familia where clave = '" + cmbDiferencias.Text.Substring(0, 2) + "'", true);
                idFamilia = TB.GetValue(0).ToString();
                TB.Close();
            }
        }

        private void combConteo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int32 valor = Convert.ToInt32(combConteo.SelectedValue.ToString());
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea continuar?", "Establecer conteo en ceros", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Int32 ex_actual_inicio = 0;
                Int32 ex_apartado_inicio = 0;
                Int32 ex_venta_inicio = 0;
                Int32 ex_total_inicio = 0;
                int id_arti, alma, audi, id_auddet;
                double factor;

                foreach (DataGridViewRow Re in dgrD.Rows)
                {
                    if (Re.Cells[6].Value.ToString().Equals(""))
                    {
                        id_arti = Convert.ToInt32(Re.Cells[10].Value);
                        audi = Convert.ToInt32(Re.Cells[11].Value);
                        alma = Convert.ToInt32(Re.Cells[1].Value.ToString().Substring(Re.Cells[1].Value.ToString().Length - 1, 1));
                        factor = Convert.ToDouble(Re.Cells[15].Value);


                        TB = BD.Tabla("select ex_actual_inicio,ex_apartado_inicio,ex_venta_inicio,ex_total_inicio from auditoria_detalle where id_articulo = " + id_arti + " and id_almacen = " + alma + " and id_auditoria = " + audi + " ");
                        TB.Read();
                        ex_actual_inicio = Convert.ToInt32(TB.GetValue(0));
                        ex_apartado_inicio = Convert.ToInt32(TB.GetValue(1));
                        ex_venta_inicio = Convert.ToInt32(TB.GetValue(2));
                        ex_total_inicio = Convert.ToInt32(TB.GetValue(3));

                        ////////////// funcion cha /////////////////


                        Conexion.SqlServer bd = new Conexion.SqlServer();
                        string sql = String.Empty;
                        try
                        {

                            bd.Conectar();

                            bd.Command(sql);

                            sql = " UPDATE auditoria_detalle " +
                               "SET " +
                               "ex_actual_conteo   = " + ex_actual_inicio + ", " +
                               "ex_apartado_conteo = " + ex_apartado_inicio + ", " +
                               "ex_venta_conteo    = " + ex_venta_inicio + ", " +
                               "ex_total_conteo    = " + ex_total_inicio + "  " +
                               "WHERE id_auditoria_detalle='" + Re.Cells[0].Value.ToString() + "' ";

                            bd.Command(sql);





                            bd.Cerrar();


                            if (Re.Cells[1].Value.ToString().Substring(Re.Cells[1].Value.ToString().Length - 1, 1).Equals("2"))
                            {
                                Re.Cells[4].Value = ex_actual_inicio / factor;
                                Re.Cells[5].Value = ex_total_inicio / factor;
                            }
                            else
                            {
                                Re.Cells[4].Value = ex_actual_inicio;
                                Re.Cells[5].Value = ex_total_inicio;

                            }

                            id_auddet = Convert.ToInt32(Re.Cells[0].Value);
                            Re.Cells[7].Value = (0 - Convert.ToDouble(Re.Cells[5].Value));

                            if (Re.Cells[12].Value.ToString().Equals("2"))
                            {
                                Re.Cells[9].Value = (Convert.ToDouble(Re.Cells[7].Value) * Convert.ToDouble(Re.Cells[8].Value));
                            }
                            else
                            {
                                Re.Cells[9].Value = Convert.ToDouble(Re.Cells[7].Value) * Convert.ToDouble(Re.Cells[8].Value);
                            }
                            valorAnterior = "0";
                            Guardar(0, Convert.ToDouble(Re.Cells[7].Value), id_arti, audi, alma, id_auddet);


                        }
                        catch (Exception)
                        {

                            bd.Cerrar();


                        }


                        ///////////////// funcion cha /////////////



                        /*BD.Ejecuta("UPDATE auditoria_detalle " +
                                   "SET " +
                                   "ex_actual_conteo   = " + ex_actual_inicio + ", " +
                                   "ex_apartado_conteo = " + ex_apartado_inicio + ", " +
                                   "ex_venta_conteo    = " + ex_venta_inicio + ", " +
                                   "ex_total_conteo    = " + ex_total_inicio + "  " +
                                   "WHERE id_auditoria_detalle='" + Re.Cells[0].Value.ToString() + "'");
                        */


                    }
                }

            }
            Filtrar();
        }

        private void cmbAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAlmacen.SelectedIndex.Equals(1))
            {
                idAlmacen = 1;
            }
            else if (cmbAlmacen.SelectedIndex.Equals(2))
            {
                idAlmacen = 2;
            }
            else if (cmbAlmacen.SelectedIndex.Equals(3))
            {
                idAlmacen = 3;
            }
            else if (cmbAlmacen.SelectedIndex.Equals(4))
            {
                idAlmacen = 4;
            }
            else if (cmbAlmacen.SelectedIndex.Equals(5))
            {
                idAlmacen = 5;
            }
            else if (cmbAlmacen.SelectedIndex.Equals(6))
            {
                idAlmacen = 6;
            }
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            if (IDAuditoria.Equals(""))
            {
                MessageBox.Show("Debe seleccionar una Auditoria");
            }
            else
            {
                Estadisticas estadisticas = new Estadisticas(IDAuditoria);
                estadisticas.StartPosition = FormStartPosition.CenterScreen;
                estadisticas.ShowDialog();
            }
        }

        private void btnCerrarRevalidacion_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            dgrR.Visible = false;
            btnCerrarRevalidacion.Visible = false;
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle49 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle57 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle58 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle50 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle51 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle52 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle53 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle54 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle55 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle56 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle59 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle61 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle62 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle60 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle63 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle64 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbAlmacen = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAuditoria = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chkC = new System.Windows.Forms.CheckBox();
            this.lbTotal = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblClaveSincronizacion = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbfecha = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbNombre = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.dgrD = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.check = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.estatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.relacion_venta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Entradas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Salidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ext_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnConteo = new System.Windows.Forms.Button();
            this.btnEliminarAuditoria = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkDif = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.combConteo = new System.Windows.Forms.ComboBox();
            this.chkF = new System.Windows.Forms.CheckBox();
            this.lblTotalCoincidencias = new System.Windows.Forms.Label();
            this.lblTotalC = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnFiltro = new System.Windows.Forms.Button();
            this.txtStringSearch = new System.Windows.Forms.TextBox();
            this.cmbDiferencias = new System.Windows.Forms.ComboBox();
            this.btnSinFiltro = new System.Windows.Forms.Button();
            this.btnReporteAuditoria = new System.Windows.Forms.Button();
            this.dgrF = new System.Windows.Forms.DataGridView();
            this.Clave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripción = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Importe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.dgrTotal = new System.Windows.Forms.DataGridView();
            this.total1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOmitir = new System.Windows.Forms.Button();
            this.chkM = new System.Windows.Forms.CheckBox();
            this.btnReactivar = new System.Windows.Forms.Button();
            this.lblProcess = new System.Windows.Forms.Label();
            this.chkgrid = new System.Windows.Forms.CheckBox();
            this.btnCeros = new System.Windows.Forms.Button();
            this.btnPconteo = new System.Windows.Forms.Button();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.btnEstadisticas = new System.Windows.Forms.Button();
            this.btnRevalidar = new System.Windows.Forms.Button();
            this.dgrR = new System.Windows.Forms.DataGridView();
            this.id_almacen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.anaquel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Articulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCerrarRevalidacion = new System.Windows.Forms.Button();
            this.chRevalida = new System.Windows.Forms.CheckBox();
            this.ventanaRevalidar = new System.Windows.Forms.Panel();
            this.btnCerrarRevalidartt = new System.Windows.Forms.Button();
            this.btnVerTablaRevalidacion = new System.Windows.Forms.Button();
            this.btnAgregarTablaRev = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbRevalidacion = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.qrRevalidacion = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnEstadisticaGeneral = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrD)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrF)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrR)).BeginInit();
            this.ventanaRevalidar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.qrRevalidacion)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbAlmacen
            // 
            this.cmbAlmacen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbAlmacen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAlmacen.FormattingEnabled = true;
            this.cmbAlmacen.Location = new System.Drawing.Point(89, 59);
            this.cmbAlmacen.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAlmacen.Name = "cmbAlmacen";
            this.cmbAlmacen.Size = new System.Drawing.Size(241, 26);
            this.cmbAlmacen.TabIndex = 1;
            this.cmbAlmacen.SelectedIndexChanged += new System.EventHandler(this.cmbAlmacen_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(16, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre:";
            // 
            // cmbAuditoria
            // 
            this.cmbAuditoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbAuditoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuditoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAuditoria.FormattingEnabled = true;
            this.cmbAuditoria.Location = new System.Drawing.Point(111, 21);
            this.cmbAuditoria.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAuditoria.Name = "cmbAuditoria";
            this.cmbAuditoria.Size = new System.Drawing.Size(432, 28);
            this.cmbAuditoria.TabIndex = 3;
            this.cmbAuditoria.SelectedIndexChanged += new System.EventHandler(this.cmbAuditoria_selectIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.chkC);
            this.groupBox1.Controls.Add(this.lbTotal);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.lblClaveSincronizacion);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.lbfecha);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lbNombre);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(48, 87);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(875, 103);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Información auditoría";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(667, 63);
            this.lblID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(21, 20);
            this.lblID.TabIndex = 31;
            this.lblID.Text = "--";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(627, 62);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 20);
            this.label4.TabIndex = 30;
            this.label4.Text = "ID:";
            // 
            // chkC
            // 
            this.chkC.AutoSize = true;
            this.chkC.Location = new System.Drawing.Point(705, 22);
            this.chkC.Margin = new System.Windows.Forms.Padding(4);
            this.chkC.Name = "chkC";
            this.chkC.Size = new System.Drawing.Size(93, 24);
            this.chkC.TabIndex = 29;
            this.chkC.Text = "Conteos";
            this.chkC.UseVisualStyleBackColor = true;
            // 
            // lbTotal
            // 
            this.lbTotal.AutoSize = true;
            this.lbTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotal.Location = new System.Drawing.Point(483, 63);
            this.lbTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(21, 20);
            this.lbTotal.TabIndex = 7;
            this.lbTotal.Text = "--";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(375, 63);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 20);
            this.label9.TabIndex = 6;
            this.label9.Text = "Aplicación:";
            // 
            // lblClaveSincronizacion
            // 
            this.lblClaveSincronizacion.AutoSize = true;
            this.lblClaveSincronizacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClaveSincronizacion.Location = new System.Drawing.Point(115, 62);
            this.lblClaveSincronizacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClaveSincronizacion.Name = "lblClaveSincronizacion";
            this.lblClaveSincronizacion.Size = new System.Drawing.Size(21, 20);
            this.lblClaveSincronizacion.TabIndex = 5;
            this.lblClaveSincronizacion.Text = "--";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(17, 62);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Clave:";
            // 
            // lbfecha
            // 
            this.lbfecha.AutoSize = true;
            this.lbfecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbfecha.Location = new System.Drawing.Point(479, 28);
            this.lbfecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbfecha.Name = "lbfecha";
            this.lbfecha.Size = new System.Drawing.Size(21, 20);
            this.lbfecha.TabIndex = 3;
            this.lbfecha.Text = "--";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(376, 28);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Inicio:";
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNombre.Location = new System.Drawing.Point(113, 27);
            this.lbNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(21, 20);
            this.lbNombre.TabIndex = 1;
            this.lbNombre.Text = "--";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(20, 28);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Estado:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(349, 66);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(68, 20);
            this.label10.TabIndex = 22;
            this.label10.Text = "Buscar:";
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnExportar.Location = new System.Drawing.Point(1245, 741);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(127, 37);
            this.btnExportar.TabIndex = 14;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnAplicar
            // 
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAplicar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAplicar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAplicar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAplicar.Location = new System.Drawing.Point(1396, 740);
            this.btnAplicar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(127, 37);
            this.btnAplicar.TabIndex = 10;
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.UseVisualStyleBackColor = false;
            this.btnAplicar.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgrD
            // 
            this.dgrD.AllowUserToAddRows = false;
            this.dgrD.AllowUserToDeleteRows = false;
            dataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle49.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle49.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle49.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle49.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle49.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle49.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrD.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle49;
            this.dgrD.ColumnHeadersHeight = 29;
            this.dgrD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgrD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column14,
            this.Column9,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column10,
            this.Column11,
            this.Column12,
            this.check,
            this.estatus,
            this.relacion_venta,
            this.Column15,
            this.Entradas,
            this.Salidas,
            this.Ext_Total});
            this.dgrD.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle57.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle57.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle57.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle57.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle57.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle57.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle57.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgrD.DefaultCellStyle = dataGridViewCellStyle57;
            this.dgrD.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgrD.EnableHeadersVisualStyles = false;
            this.dgrD.Location = new System.Drawing.Point(11, 309);
            this.dgrD.Margin = new System.Windows.Forms.Padding(4);
            this.dgrD.Name = "dgrD";
            this.dgrD.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle58.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle58.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle58.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle58.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle58.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle58.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle58.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrD.RowHeadersDefaultCellStyle = dataGridViewCellStyle58;
            this.dgrD.RowHeadersVisible = false;
            this.dgrD.RowHeadersWidth = 51;
            this.dgrD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgrD.Size = new System.Drawing.Size(1513, 423);
            this.dgrD.TabIndex = 9;
            this.dgrD.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgrD_CellBeginEdit);
            this.dgrD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrD_CellClick);
            this.dgrD.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrD_CellEndEdit);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Visible = false;
            this.Column1.Width = 300;
            // 
            // Column14
            // 
            this.Column14.FillWeight = 28.6294F;
            this.Column14.HeaderText = "Almacen";
            this.Column14.MinimumWidth = 6;
            this.Column14.Name = "Column14";
            this.Column14.Width = 70;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Clave";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.Width = 70;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 456.8529F;
            this.Column2.HeaderText = "Articulo";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 270;
            // 
            // Column3
            // 
            dataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle50.Format = "N2";
            this.Column3.DefaultCellStyle = dataGridViewCellStyle50;
            this.Column3.FillWeight = 28.6294F;
            this.Column3.HeaderText = "Ext Inicial";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 80;
            // 
            // Column4
            // 
            dataGridViewCellStyle51.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle51.Format = "N2";
            this.Column4.DefaultCellStyle = dataGridViewCellStyle51;
            this.Column4.FillWeight = 28.6294F;
            this.Column4.HeaderText = "Ext Actual";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Visible = false;
            this.Column4.Width = 80;
            // 
            // Column5
            // 
            dataGridViewCellStyle52.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle52.Format = "N2";
            dataGridViewCellStyle52.NullValue = null;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle52;
            this.Column5.FillWeight = 28.6294F;
            this.Column5.HeaderText = "Conteo";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 80;
            // 
            // Column6
            // 
            dataGridViewCellStyle53.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle53.Format = "N2";
            this.Column6.DefaultCellStyle = dataGridViewCellStyle53;
            this.Column6.FillWeight = 28.6294F;
            this.Column6.HeaderText = "Diferencia";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 80;
            // 
            // Column7
            // 
            dataGridViewCellStyle54.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle54.Format = "N2";
            dataGridViewCellStyle54.NullValue = null;
            this.Column7.DefaultCellStyle = dataGridViewCellStyle54;
            this.Column7.HeaderText = "Costo";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Width = 80;
            // 
            // Column8
            // 
            dataGridViewCellStyle55.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle55.Format = "N2";
            dataGridViewCellStyle55.NullValue = null;
            this.Column8.DefaultCellStyle = dataGridViewCellStyle55;
            this.Column8.HeaderText = "Importe";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.Width = 80;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "id_articulo";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            this.Column10.Visible = false;
            this.Column10.Width = 125;
            // 
            // Column11
            // 
            this.Column11.HeaderText = "id_auditoria";
            this.Column11.MinimumWidth = 6;
            this.Column11.Name = "Column11";
            this.Column11.Visible = false;
            this.Column11.Width = 125;
            // 
            // Column12
            // 
            this.Column12.HeaderText = "id_almacen";
            this.Column12.MinimumWidth = 6;
            this.Column12.Name = "Column12";
            this.Column12.Visible = false;
            this.Column12.Width = 125;
            // 
            // check
            // 
            this.check.HeaderText = "";
            this.check.MinimumWidth = 6;
            this.check.Name = "check";
            this.check.Width = 30;
            // 
            // estatus
            // 
            this.estatus.HeaderText = "estatus";
            this.estatus.MinimumWidth = 6;
            this.estatus.Name = "estatus";
            this.estatus.Visible = false;
            this.estatus.Width = 40;
            // 
            // relacion_venta
            // 
            this.relacion_venta.HeaderText = "rela_venta";
            this.relacion_venta.MinimumWidth = 6;
            this.relacion_venta.Name = "relacion_venta";
            this.relacion_venta.Visible = false;
            this.relacion_venta.Width = 125;
            // 
            // Column15
            // 
            this.Column15.FillWeight = 60F;
            this.Column15.HeaderText = "Unidad";
            this.Column15.MinimumWidth = 6;
            this.Column15.Name = "Column15";
            this.Column15.Width = 60;
            // 
            // Entradas
            // 
            this.Entradas.HeaderText = "Entradas";
            this.Entradas.MinimumWidth = 6;
            this.Entradas.Name = "Entradas";
            this.Entradas.Width = 70;
            // 
            // Salidas
            // 
            this.Salidas.HeaderText = "Salidas";
            this.Salidas.MinimumWidth = 6;
            this.Salidas.Name = "Salidas";
            this.Salidas.Width = 70;
            // 
            // Ext_Total
            // 
            dataGridViewCellStyle56.Format = "N2";
            dataGridViewCellStyle56.NullValue = null;
            this.Ext_Total.DefaultCellStyle = dataGridViewCellStyle56;
            this.Ext_Total.HeaderText = "Ext_Actual";
            this.Ext_Total.MinimumWidth = 6;
            this.Ext_Total.Name = "Ext_Total";
            this.Ext_Total.Width = 70;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnConteo);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.cmbAuditoria);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(47, 14);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(876, 65);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Auditoría";
            // 
            // btnConteo
            // 
            this.btnConteo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnConteo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConteo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnConteo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConteo.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnConteo.Location = new System.Drawing.Point(739, 17);
            this.btnConteo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConteo.Name = "btnConteo";
            this.btnConteo.Size = new System.Drawing.Size(127, 37);
            this.btnConteo.TabIndex = 17;
            this.btnConteo.Text = "Conteo";
            this.btnConteo.UseVisualStyleBackColor = false;
            this.btnConteo.Click += new System.EventHandler(this.btnConteo_Click);
            // 
            // btnEliminarAuditoria
            // 
            this.btnEliminarAuditoria.BackColor = System.Drawing.Color.Red;
            this.btnEliminarAuditoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarAuditoria.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEliminarAuditoria.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminarAuditoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarAuditoria.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnEliminarAuditoria.Location = new System.Drawing.Point(505, 741);
            this.btnEliminarAuditoria.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminarAuditoria.Name = "btnEliminarAuditoria";
            this.btnEliminarAuditoria.Size = new System.Drawing.Size(127, 37);
            this.btnEliminarAuditoria.TabIndex = 68;
            this.btnEliminarAuditoria.Text = "ELIMINAR";
            this.btnEliminarAuditoria.UseVisualStyleBackColor = false;
            this.btnEliminarAuditoria.Click += new System.EventHandler(this.btnEliminarAuditoria_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkDif);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.combConteo);
            this.groupBox3.Controls.Add(this.chkF);
            this.groupBox3.Controls.Add(this.lblTotalCoincidencias);
            this.groupBox3.Controls.Add(this.lblTotalC);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.btnFiltro);
            this.groupBox3.Controls.Add(this.txtStringSearch);
            this.groupBox3.Controls.Add(this.cmbDiferencias);
            this.groupBox3.Controls.Add(this.cmbAlmacen);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.btnSinFiltro);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(47, 198);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(1016, 103);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Filtros";
            // 
            // chkDif
            // 
            this.chkDif.AutoSize = true;
            this.chkDif.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDif.Location = new System.Drawing.Point(597, 25);
            this.chkDif.Margin = new System.Windows.Forms.Padding(4);
            this.chkDif.Name = "chkDif";
            this.chkDif.Size = new System.Drawing.Size(123, 24);
            this.chkDif.TabIndex = 42;
            this.chkDif.Text = "Sin Dif Cero";
            this.chkDif.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(349, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 39;
            this.label1.Text = "Conteo";
            // 
            // combConteo
            // 
            this.combConteo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.combConteo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combConteo.FormattingEnabled = true;
            this.combConteo.Location = new System.Drawing.Point(425, 20);
            this.combConteo.Margin = new System.Windows.Forms.Padding(4);
            this.combConteo.Name = "combConteo";
            this.combConteo.Size = new System.Drawing.Size(160, 28);
            this.combConteo.TabIndex = 38;
            this.combConteo.SelectedIndexChanged += new System.EventHandler(this.combConteo_SelectedIndexChanged);
            // 
            // chkF
            // 
            this.chkF.AutoSize = true;
            this.chkF.Checked = true;
            this.chkF.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkF.Location = new System.Drawing.Point(599, 64);
            this.chkF.Margin = new System.Windows.Forms.Padding(4);
            this.chkF.Name = "chkF";
            this.chkF.Size = new System.Drawing.Size(114, 24);
            this.chkF.TabIndex = 28;
            this.chkF.Text = "Pendientes";
            this.chkF.UseVisualStyleBackColor = true;
            this.chkF.CheckedChanged += new System.EventHandler(this.chkF_CheckedChanged);
            // 
            // lblTotalCoincidencias
            // 
            this.lblTotalCoincidencias.AutoSize = true;
            this.lblTotalCoincidencias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCoincidencias.Location = new System.Drawing.Point(954, 23);
            this.lblTotalCoincidencias.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCoincidencias.Name = "lblTotalCoincidencias";
            this.lblTotalCoincidencias.Size = new System.Drawing.Size(21, 20);
            this.lblTotalCoincidencias.TabIndex = 8;
            this.lblTotalCoincidencias.Text = "--";
            // 
            // lblTotalC
            // 
            this.lblTotalC.AutoSize = true;
            this.lblTotalC.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalC.Location = new System.Drawing.Point(826, 23);
            this.lblTotalC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalC.Name = "lblTotalC";
            this.lblTotalC.Size = new System.Drawing.Size(119, 20);
            this.lblTotalC.TabIndex = 27;
            this.lblTotalC.Text = "Coincidencias:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label13.Location = new System.Drawing.Point(4, 23);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 20);
            this.label13.TabIndex = 26;
            this.label13.Text = "Familas :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(1, 63);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 20);
            this.label11.TabIndex = 25;
            this.label11.Text = "Almacen:";
            // 
            // btnFiltro
            // 
            this.btnFiltro.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnFiltro.Location = new System.Drawing.Point(755, 57);
            this.btnFiltro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFiltro.Name = "btnFiltro";
            this.btnFiltro.Size = new System.Drawing.Size(127, 37);
            this.btnFiltro.TabIndex = 16;
            this.btnFiltro.Text = "Filtrar";
            this.btnFiltro.UseVisualStyleBackColor = false;
            this.btnFiltro.Click += new System.EventHandler(this.btnFiltro_Click);
            // 
            // txtStringSearch
            // 
            this.txtStringSearch.Location = new System.Drawing.Point(420, 63);
            this.txtStringSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtStringSearch.Name = "txtStringSearch";
            this.txtStringSearch.Size = new System.Drawing.Size(165, 26);
            this.txtStringSearch.TabIndex = 3;
            // 
            // cmbDiferencias
            // 
            this.cmbDiferencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbDiferencias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiferencias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDiferencias.FormattingEnabled = true;
            this.cmbDiferencias.Location = new System.Drawing.Point(89, 21);
            this.cmbDiferencias.Margin = new System.Windows.Forms.Padding(4);
            this.cmbDiferencias.Name = "cmbDiferencias";
            this.cmbDiferencias.Size = new System.Drawing.Size(241, 26);
            this.cmbDiferencias.TabIndex = 2;
            this.cmbDiferencias.SelectedIndexChanged += new System.EventHandler(this.cmbDiferencias_SelectedIndexChanged);
            // 
            // btnSinFiltro
            // 
            this.btnSinFiltro.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnSinFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSinFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSinFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSinFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSinFiltro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnSinFiltro.Location = new System.Drawing.Point(888, 57);
            this.btnSinFiltro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSinFiltro.Name = "btnSinFiltro";
            this.btnSinFiltro.Size = new System.Drawing.Size(39, 36);
            this.btnSinFiltro.TabIndex = 27;
            this.btnSinFiltro.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSinFiltro.UseVisualStyleBackColor = false;
            this.btnSinFiltro.Click += new System.EventHandler(this.btnSinFiltro_Click);
            // 
            // btnReporteAuditoria
            // 
            this.btnReporteAuditoria.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnReporteAuditoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporteAuditoria.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnReporteAuditoria.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReporteAuditoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReporteAuditoria.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnReporteAuditoria.Location = new System.Drawing.Point(639, 741);
            this.btnReporteAuditoria.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReporteAuditoria.Name = "btnReporteAuditoria";
            this.btnReporteAuditoria.Size = new System.Drawing.Size(127, 37);
            this.btnReporteAuditoria.TabIndex = 16;
            this.btnReporteAuditoria.Text = "Carátula";
            this.btnReporteAuditoria.UseVisualStyleBackColor = false;
            this.btnReporteAuditoria.Visible = false;
            this.btnReporteAuditoria.Click += new System.EventHandler(this.btnReporteAuditoria_Click);
            // 
            // dgrF
            // 
            this.dgrF.AllowUserToAddRows = false;
            this.dgrF.AllowUserToDeleteRows = false;
            dataGridViewCellStyle59.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle59.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle59.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle59.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle59.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle59.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle59.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrF.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle59;
            this.dgrF.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrF.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clave,
            this.Descripción,
            this.Importe,
            this.Column13});
            this.dgrF.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle61.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle61.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle61.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle61.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle61.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle61.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle61.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgrF.DefaultCellStyle = dataGridViewCellStyle61;
            this.dgrF.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgrF.EnableHeadersVisualStyles = false;
            this.dgrF.Location = new System.Drawing.Point(1337, 13);
            this.dgrF.Margin = new System.Windows.Forms.Padding(4);
            this.dgrF.Name = "dgrF";
            this.dgrF.ReadOnly = true;
            this.dgrF.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle62.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle62.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle62.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle62.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle62.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle62.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle62.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgrF.RowHeadersDefaultCellStyle = dataGridViewCellStyle62;
            this.dgrF.RowHeadersVisible = false;
            this.dgrF.RowHeadersWidth = 51;
            this.dgrF.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgrF.Size = new System.Drawing.Size(408, 245);
            this.dgrF.TabIndex = 28;
            this.dgrF.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrF_CellClick);
            this.dgrF.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrF_CellDoubleClick);
            // 
            // Clave
            // 
            this.Clave.FillWeight = 60F;
            this.Clave.HeaderText = "Clave";
            this.Clave.MinimumWidth = 6;
            this.Clave.Name = "Clave";
            this.Clave.ReadOnly = true;
            this.Clave.Width = 60;
            // 
            // Descripción
            // 
            this.Descripción.HeaderText = "Descripción";
            this.Descripción.MinimumWidth = 6;
            this.Descripción.Name = "Descripción";
            this.Descripción.ReadOnly = true;
            this.Descripción.Width = 130;
            // 
            // Importe
            // 
            dataGridViewCellStyle60.Format = "N2";
            dataGridViewCellStyle60.NullValue = null;
            this.Importe.DefaultCellStyle = dataGridViewCellStyle60;
            this.Importe.HeaderText = "Importe";
            this.Importe.MinimumWidth = 6;
            this.Importe.Name = "Importe";
            this.Importe.ReadOnly = true;
            this.Importe.Width = 105;
            // 
            // Column13
            // 
            this.Column13.HeaderText = "";
            this.Column13.MinimumWidth = 6;
            this.Column13.Name = "Column13";
            this.Column13.ReadOnly = true;
            this.Column13.Visible = false;
            this.Column13.Width = 40;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.picQR);
            this.groupBox5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox5.Location = new System.Drawing.Point(1095, 33);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.Size = new System.Drawing.Size(223, 213);
            this.groupBox5.TabIndex = 29;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "QR Auditoria";
            // 
            // picQR
            // 
            this.picQR.Location = new System.Drawing.Point(7, 23);
            this.picQR.Margin = new System.Windows.Forms.Padding(4);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(201, 182);
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picQR.TabIndex = 0;
            this.picQR.TabStop = false;
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnIniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnIniciar.Location = new System.Drawing.Point(931, 144);
            this.btnIniciar.Margin = new System.Windows.Forms.Padding(4);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(127, 37);
            this.btnIniciar.TabIndex = 30;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Visible = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // dgrTotal
            // 
            this.dgrTotal.AllowUserToAddRows = false;
            this.dgrTotal.AllowUserToDeleteRows = false;
            this.dgrTotal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrTotal.ColumnHeadersVisible = false;
            this.dgrTotal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.total1,
            this.totalNumero});
            this.dgrTotal.EnableHeadersVisualStyles = false;
            this.dgrTotal.Location = new System.Drawing.Point(1477, 260);
            this.dgrTotal.Margin = new System.Windows.Forms.Padding(4);
            this.dgrTotal.Name = "dgrTotal";
            this.dgrTotal.ReadOnly = true;
            this.dgrTotal.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgrTotal.RowHeadersVisible = false;
            this.dgrTotal.RowHeadersWidth = 51;
            this.dgrTotal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgrTotal.Size = new System.Drawing.Size(255, 41);
            this.dgrTotal.TabIndex = 31;
            // 
            // total1
            // 
            this.total1.HeaderText = "";
            this.total1.MinimumWidth = 6;
            this.total1.Name = "total1";
            this.total1.ReadOnly = true;
            this.total1.Width = 50;
            // 
            // totalNumero
            // 
            dataGridViewCellStyle63.Format = "N2";
            dataGridViewCellStyle63.NullValue = null;
            this.totalNumero.DefaultCellStyle = dataGridViewCellStyle63;
            this.totalNumero.HeaderText = "";
            this.totalNumero.MinimumWidth = 6;
            this.totalNumero.Name = "totalNumero";
            this.totalNumero.ReadOnly = true;
            this.totalNumero.Width = 125;
            // 
            // btnOmitir
            // 
            this.btnOmitir.BackColor = System.Drawing.Color.Green;
            this.btnOmitir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOmitir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOmitir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOmitir.ForeColor = System.Drawing.Color.White;
            this.btnOmitir.Location = new System.Drawing.Point(1073, 260);
            this.btnOmitir.Margin = new System.Windows.Forms.Padding(4);
            this.btnOmitir.Name = "btnOmitir";
            this.btnOmitir.Size = new System.Drawing.Size(127, 37);
            this.btnOmitir.TabIndex = 32;
            this.btnOmitir.Text = "Omitir";
            this.btnOmitir.UseVisualStyleBackColor = false;
            this.btnOmitir.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // chkM
            // 
            this.chkM.AutoSize = true;
            this.chkM.Checked = true;
            this.chkM.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkM.Location = new System.Drawing.Point(1104, 320);
            this.chkM.Margin = new System.Windows.Forms.Padding(4);
            this.chkM.Name = "chkM";
            this.chkM.Size = new System.Drawing.Size(18, 17);
            this.chkM.TabIndex = 33;
            this.chkM.UseVisualStyleBackColor = true;
            this.chkM.CheckedChanged += new System.EventHandler(this.chkM_CheckedChanged);
            // 
            // btnReactivar
            // 
            this.btnReactivar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnReactivar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReactivar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReactivar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReactivar.ForeColor = System.Drawing.Color.White;
            this.btnReactivar.Location = new System.Drawing.Point(1216, 260);
            this.btnReactivar.Margin = new System.Windows.Forms.Padding(4);
            this.btnReactivar.Name = "btnReactivar";
            this.btnReactivar.Size = new System.Drawing.Size(127, 37);
            this.btnReactivar.TabIndex = 34;
            this.btnReactivar.Text = "Reactivar";
            this.btnReactivar.UseVisualStyleBackColor = false;
            this.btnReactivar.Click += new System.EventHandler(this.btnReactivar_Click);
            // 
            // lblProcess
            // 
            this.lblProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcess.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblProcess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProcess.Location = new System.Drawing.Point(7, 746);
            this.lblProcess.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProcess.Name = "lblProcess";
            this.lblProcess.Size = new System.Drawing.Size(147, 23);
            this.lblProcess.TabIndex = 26;
            this.lblProcess.Text = "Proceso";
            // 
            // chkgrid
            // 
            this.chkgrid.AutoSize = true;
            this.chkgrid.Checked = true;
            this.chkgrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkgrid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.chkgrid.Location = new System.Drawing.Point(1374, 267);
            this.chkgrid.Margin = new System.Windows.Forms.Padding(4);
            this.chkgrid.Name = "chkgrid";
            this.chkgrid.Size = new System.Drawing.Size(80, 20);
            this.chkgrid.TabIndex = 36;
            this.chkgrid.Text = "Articulos";
            this.chkgrid.UseVisualStyleBackColor = true;
            this.chkgrid.CheckedChanged += new System.EventHandler(this.chkgrid_CheckedChanged);
            // 
            // btnCeros
            // 
            this.btnCeros.BackColor = System.Drawing.Color.LightCoral;
            this.btnCeros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCeros.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCeros.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCeros.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnCeros.Location = new System.Drawing.Point(962, 741);
            this.btnCeros.Margin = new System.Windows.Forms.Padding(4);
            this.btnCeros.Name = "btnCeros";
            this.btnCeros.Size = new System.Drawing.Size(128, 37);
            this.btnCeros.TabIndex = 58;
            this.btnCeros.Text = "Ceros";
            this.btnCeros.UseVisualStyleBackColor = false;
            this.btnCeros.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnPconteo
            // 
            this.btnPconteo.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnPconteo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPconteo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPconteo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPconteo.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnPconteo.Location = new System.Drawing.Point(1104, 741);
            this.btnPconteo.Margin = new System.Windows.Forms.Padding(4);
            this.btnPconteo.Name = "btnPconteo";
            this.btnPconteo.Size = new System.Drawing.Size(124, 37);
            this.btnPconteo.TabIndex = 59;
            this.btnPconteo.Text = "Procesar";
            this.btnPconteo.UseVisualStyleBackColor = false;
            this.btnPconteo.Click += new System.EventHandler(this.btnPconteo_Click);
            // 
            // pbar
            // 
            this.pbar.Location = new System.Drawing.Point(107, 747);
            this.pbar.Margin = new System.Windows.Forms.Padding(4);
            this.pbar.Name = "pbar";
            this.pbar.Size = new System.Drawing.Size(388, 25);
            this.pbar.TabIndex = 60;
            this.pbar.Visible = false;
            // 
            // btnEstadisticas
            // 
            this.btnEstadisticas.BackColor = System.Drawing.Color.DarkMagenta;
            this.btnEstadisticas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEstadisticas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEstadisticas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstadisticas.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnEstadisticas.Location = new System.Drawing.Point(931, 22);
            this.btnEstadisticas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEstadisticas.Name = "btnEstadisticas";
            this.btnEstadisticas.Size = new System.Drawing.Size(127, 37);
            this.btnEstadisticas.TabIndex = 61;
            this.btnEstadisticas.Text = "Estadisticas";
            this.btnEstadisticas.UseVisualStyleBackColor = false;
            this.btnEstadisticas.Click += new System.EventHandler(this.btnEstadisticas_Click);
            // 
            // btnRevalidar
            // 
            this.btnRevalidar.BackColor = System.Drawing.Color.Teal;
            this.btnRevalidar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRevalidar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRevalidar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRevalidar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnRevalidar.Location = new System.Drawing.Point(931, 86);
            this.btnRevalidar.Margin = new System.Windows.Forms.Padding(4);
            this.btnRevalidar.Name = "btnRevalidar";
            this.btnRevalidar.Size = new System.Drawing.Size(127, 37);
            this.btnRevalidar.TabIndex = 62;
            this.btnRevalidar.Text = "Revalidar";
            this.btnRevalidar.UseVisualStyleBackColor = false;
            this.btnRevalidar.Visible = false;
            this.btnRevalidar.Click += new System.EventHandler(this.btnRevalidar_Click);
            // 
            // dgrR
            // 
            this.dgrR.AllowUserToAddRows = false;
            this.dgrR.AllowUserToDeleteRows = false;
            this.dgrR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrR.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_almacen,
            this.anaquel,
            this.Articulo,
            this.descripcion});
            this.dgrR.Location = new System.Drawing.Point(17, 7);
            this.dgrR.Margin = new System.Windows.Forms.Padding(4);
            this.dgrR.Name = "dgrR";
            this.dgrR.ReadOnly = true;
            this.dgrR.RowHeadersWidth = 51;
            this.dgrR.Size = new System.Drawing.Size(767, 545);
            this.dgrR.TabIndex = 63;
            // 
            // id_almacen
            // 
            dataGridViewCellStyle64.BackColor = System.Drawing.Color.White;
            this.id_almacen.DefaultCellStyle = dataGridViewCellStyle64;
            this.id_almacen.HeaderText = "Almacen";
            this.id_almacen.MinimumWidth = 6;
            this.id_almacen.Name = "id_almacen";
            this.id_almacen.ReadOnly = true;
            this.id_almacen.Width = 50;
            // 
            // anaquel
            // 
            this.anaquel.HeaderText = "Anaquel";
            this.anaquel.MinimumWidth = 6;
            this.anaquel.Name = "anaquel";
            this.anaquel.ReadOnly = true;
            this.anaquel.Width = 125;
            // 
            // Articulo
            // 
            this.Articulo.HeaderText = "Articulo";
            this.Articulo.MinimumWidth = 6;
            this.Articulo.Name = "Articulo";
            this.Articulo.ReadOnly = true;
            this.Articulo.Width = 125;
            // 
            // descripcion
            // 
            this.descripcion.HeaderText = "Descripcion";
            this.descripcion.MinimumWidth = 6;
            this.descripcion.Name = "descripcion";
            this.descripcion.ReadOnly = true;
            this.descripcion.Width = 230;
            // 
            // btnCerrarRevalidacion
            // 
            this.btnCerrarRevalidacion.BackColor = System.Drawing.SystemColors.Control;
            this.btnCerrarRevalidacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCerrarRevalidacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarRevalidacion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCerrarRevalidacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarRevalidacion.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnCerrarRevalidacion.Location = new System.Drawing.Point(1173, 2);
            this.btnCerrarRevalidacion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCerrarRevalidacion.Name = "btnCerrarRevalidacion";
            this.btnCerrarRevalidacion.Size = new System.Drawing.Size(46, 41);
            this.btnCerrarRevalidacion.TabIndex = 64;
            this.btnCerrarRevalidacion.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnCerrarRevalidacion.UseVisualStyleBackColor = false;
            this.btnCerrarRevalidacion.Click += new System.EventHandler(this.btnCerrarRevalidacion_Click);
            // 
            // chRevalida
            // 
            this.chRevalida.AutoSize = true;
            this.chRevalida.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chRevalida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.chRevalida.Location = new System.Drawing.Point(779, 223);
            this.chRevalida.Margin = new System.Windows.Forms.Padding(4);
            this.chRevalida.Name = "chRevalida";
            this.chRevalida.Size = new System.Drawing.Size(88, 20);
            this.chRevalida.TabIndex = 65;
            this.chRevalida.Text = "Revalidar";
            this.chRevalida.UseVisualStyleBackColor = true;
            // 
            // ventanaRevalidar
            // 
            this.ventanaRevalidar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ventanaRevalidar.Controls.Add(this.btnCerrarRevalidartt);
            this.ventanaRevalidar.Controls.Add(this.btnVerTablaRevalidacion);
            this.ventanaRevalidar.Controls.Add(this.btnAgregarTablaRev);
            this.ventanaRevalidar.Controls.Add(this.label6);
            this.ventanaRevalidar.Location = new System.Drawing.Point(668, 370);
            this.ventanaRevalidar.Name = "ventanaRevalidar";
            this.ventanaRevalidar.Size = new System.Drawing.Size(353, 212);
            this.ventanaRevalidar.TabIndex = 66;
            // 
            // btnCerrarRevalidartt
            // 
            this.btnCerrarRevalidartt.Location = new System.Drawing.Point(308, 0);
            this.btnCerrarRevalidartt.Name = "btnCerrarRevalidartt";
            this.btnCerrarRevalidartt.Size = new System.Drawing.Size(45, 38);
            this.btnCerrarRevalidartt.TabIndex = 66;
            this.btnCerrarRevalidartt.UseVisualStyleBackColor = true;
            this.btnCerrarRevalidartt.Click += new System.EventHandler(this.btnCerrarRevalidartt_Click);
            // 
            // btnVerTablaRevalidacion
            // 
            this.btnVerTablaRevalidacion.BackColor = System.Drawing.Color.Teal;
            this.btnVerTablaRevalidacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerTablaRevalidacion.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVerTablaRevalidacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerTablaRevalidacion.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnVerTablaRevalidacion.Location = new System.Drawing.Point(32, 86);
            this.btnVerTablaRevalidacion.Margin = new System.Windows.Forms.Padding(4);
            this.btnVerTablaRevalidacion.Name = "btnVerTablaRevalidacion";
            this.btnVerTablaRevalidacion.Size = new System.Drawing.Size(127, 92);
            this.btnVerTablaRevalidacion.TabIndex = 64;
            this.btnVerTablaRevalidacion.Text = "VER TABLA";
            this.btnVerTablaRevalidacion.UseVisualStyleBackColor = false;
            this.btnVerTablaRevalidacion.Visible = false;
            this.btnVerTablaRevalidacion.Click += new System.EventHandler(this.btnVerTablaRevalidacion_Click);
            // 
            // btnAgregarTablaRev
            // 
            this.btnAgregarTablaRev.BackColor = System.Drawing.Color.Teal;
            this.btnAgregarTablaRev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarTablaRev.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarTablaRev.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarTablaRev.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAgregarTablaRev.Location = new System.Drawing.Point(189, 86);
            this.btnAgregarTablaRev.Margin = new System.Windows.Forms.Padding(4);
            this.btnAgregarTablaRev.Name = "btnAgregarTablaRev";
            this.btnAgregarTablaRev.Size = new System.Drawing.Size(129, 92);
            this.btnAgregarTablaRev.TabIndex = 63;
            this.btnAgregarTablaRev.Text = "AGREGAR A TABLA";
            this.btnAgregarTablaRev.UseVisualStyleBackColor = false;
            this.btnAgregarTablaRev.Visible = false;
            this.btnAgregarTablaRev.Click += new System.EventHandler(this.btnAgregarTablaRev_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(77, 35);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(207, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "¿QUE QUIERES HACER?";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbRevalidacion);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.btnCerrarRevalidacion);
            this.panel1.Controls.Add(this.dgrR);
            this.panel1.Location = new System.Drawing.Point(21, 150);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1220, 566);
            this.panel1.TabIndex = 67;
            // 
            // cmbRevalidacion
            // 
            this.cmbRevalidacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbRevalidacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRevalidacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRevalidacion.FormattingEnabled = true;
            this.cmbRevalidacion.Location = new System.Drawing.Point(792, 122);
            this.cmbRevalidacion.Margin = new System.Windows.Forms.Padding(4);
            this.cmbRevalidacion.Name = "cmbRevalidacion";
            this.cmbRevalidacion.Size = new System.Drawing.Size(407, 28);
            this.cmbRevalidacion.TabIndex = 68;
            this.cmbRevalidacion.SelectedIndexChanged += new System.EventHandler(this.cmbRevalidacion_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Location = new System.Drawing.Point(934, 232);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(127, 37);
            this.button1.TabIndex = 67;
            this.button1.Text = "Generar QR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.qrRevalidacion);
            this.groupBox4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox4.Location = new System.Drawing.Point(890, 276);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(223, 213);
            this.groupBox4.TabIndex = 66;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "QR Revalidación";
            // 
            // qrRevalidacion
            // 
            this.qrRevalidacion.Location = new System.Drawing.Point(7, 23);
            this.qrRevalidacion.Margin = new System.Windows.Forms.Padding(4);
            this.qrRevalidacion.Name = "qrRevalidacion";
            this.qrRevalidacion.Size = new System.Drawing.Size(201, 182);
            this.qrRevalidacion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.qrRevalidacion.TabIndex = 0;
            this.qrRevalidacion.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(874, 69);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(222, 32);
            this.label8.TabIndex = 65;
            this.label8.Text = "REVALIDACION";
            // 
            // btnEstadisticaGeneral
            // 
            this.btnEstadisticaGeneral.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnEstadisticaGeneral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEstadisticaGeneral.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEstadisticaGeneral.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEstadisticaGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEstadisticaGeneral.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnEstadisticaGeneral.Location = new System.Drawing.Point(785, 741);
            this.btnEstadisticaGeneral.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEstadisticaGeneral.Name = "btnEstadisticaGeneral";
            this.btnEstadisticaGeneral.Size = new System.Drawing.Size(156, 37);
            this.btnEstadisticaGeneral.TabIndex = 69;
            this.btnEstadisticaGeneral.Text = "Estadistica Gral";
            this.btnEstadisticaGeneral.UseVisualStyleBackColor = false;
            this.btnEstadisticaGeneral.Click += new System.EventHandler(this.btnEstadisticaGeneral_Click);
            // 
            // WFAutorizarAuditoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1783, 833);
            this.ControlBox = false;
            this.Controls.Add(this.btnEstadisticaGeneral);
            this.Controls.Add(this.btnEliminarAuditoria);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ventanaRevalidar);
            this.Controls.Add(this.chRevalida);
            this.Controls.Add(this.btnRevalidar);
            this.Controls.Add(this.btnEstadisticas);
            this.Controls.Add(this.pbar);
            this.Controls.Add(this.btnPconteo);
            this.Controls.Add(this.btnCeros);
            this.Controls.Add(this.chkgrid);
            this.Controls.Add(this.btnReporteAuditoria);
            this.Controls.Add(this.btnReactivar);
            this.Controls.Add(this.chkM);
            this.Controls.Add(this.btnOmitir);
            this.Controls.Add(this.dgrTotal);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.dgrF);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgrD);
            this.Controls.Add(this.lblProcess);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnExportar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "WFAutorizarAuditoria";
            this.Text = "Autorizar Auditoria";
            this.Load += new System.EventHandler(this.WFAutorizarAuditoria_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.accionAtajos);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrD)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrF)).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrR)).EndInit();
            this.ventanaRevalidar.ResumeLayout(false);
            this.ventanaRevalidar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.qrRevalidacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnCerrarRevalidartt_Click(object sender, EventArgs e)
        {
            ventanaRevalidar.Visible = false;
        }

        private void btnEliminarAuditoria_Click(object sender, EventArgs e)
        {

            DialogResult dRes = MessageBox.Show("¿Desea ELIMINAR esta auditoría?", "Confirmacion De ELIMINAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dRes == DialogResult.Yes)
            {
                try
                {

                    BD.Ejecuta("delete from auditoria_detalle where id_auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from parcial where auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from parcialanaquel where auditoria = " + idAuditoria + "");

                    BD.Ejecuta("delete from auditoria where id_auditoria = " + idAuditoria + "");


                    MessageBox.Show("AUDITORIA ELIMINADA CON EXITO");

                    WFAutorizarAuditoria_Load(sender, null);

                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }

        }

        private void btnEstadisticaGeneral_Click(object sender, EventArgs e)
        {
            if (IDAuditoria.Equals(""))
            {
                MessageBox.Show("Debe seleccionar una Auditoria");
            }
            else
            {

                if (ClaveSincronizacionRevalidacion.StartsWith("J"))

                {
                    EstadisticasGenerales estadisticasGenerales = new EstadisticasGenerales(IDAuditoria);
                    estadisticasGenerales.Show();
                }
                else
                {
                    MessageBox.Show("No tienes permisos para esta pantalla");
                    this.Close();
                }


            }

        }

        private void btnPconteo_Click(object sender, EventArgs e)

        {
            this.Cursor = Cursors.WaitCursor;
            double Existen, Contado, Dif;
            int auditoria, almacen, articulo;
            pbar.Value = 0;
            TD = BD.Tabla("select COUNT(*) from parcial WHERE Estatus IS NULL OR Estatus='0'", true);
            //pbar.Maximum = Convert.ToInt32(TD.GetValue(0));
            TD = BD.Tabla("select Auditoria,Almacen,Articulo,SUM(Cantidad) from parcial WHERE (Estatus IS NULL OR Estatus='0') AND Auditoria IS NOT NULL GROUP BY Auditoria,Almacen,Articulo");
            while (TD.Read())
            {
                try
                {
                    //pbar.Value += 1;
                }
                catch { }
                System.Windows.Forms.Application.DoEvents();

                auditoria = Convert.ToInt32(TD.GetValue(0).ToString());
                almacen = Convert.ToInt32(TD.GetValue(1).ToString());
                articulo = Convert.ToInt32(TD.GetValue(2).ToString());
                Contado = Convert.ToDouble(TD.GetValue(3));

                if (Variables.Base.StartsWith("PV"))
                {
                    TB = BD.Tabla("SELECT ISNULL((ex.ExistenciaInicialRegular + ex.EntradaRegular) - (ex.SalidaRegular + ex.SalidaAuxiliar), 0) as 'existencia_inicial',ISNULL(ex.ApartadoAuxiliar + ex.ApartadoRegular, 0) as 'exis.apartado',ISNULL(ex.EnVentaAuxiliar + ex.EnVentaRegular, 0) as 'exis_venta',ISNULL((ex.ExistenciaInicialRegular + ex.EntradaRegular) - (ex.SalidaRegular + ex.SalidaAuxiliar), 0) + ISNULL(ex.ApartadoAuxiliar + ex.ApartadoRegular, 0) + ISNULL(ex.EnVentaAuxiliar + ex.EnVentaRegular, 0) as 'total' FROM Existencias ex join id_articulo id on id.clave = ex.Articulo WHERE RIGHT(Almacen,1)='" + almacen + "' AND id.id_articulo='" + articulo + "'", true);
                }
                else
                {
                    TB = BD.Tabla("SELECT existencia_actual,isnull(existencia_apartado,0),isnull(existencia_venta,0),isnull(existencia_actual+existencia_apartado+existencia_venta,0) FROM articulo_existencia WHERE id_almacen='" + almacen + "' AND id_articulo='" + articulo + "'", true);
                }
                if (TB.HasRows)
                {
                    BD.Ejecuta("UPDATE auditoria_detalle SET ex_actual_conteo='" + TB.GetValue(0).ToString() + "',ex_apartado_conteo='" + TB.GetValue(1).ToString() + "',ex_venta_conteo='" + TB.GetValue(2).ToString() + "',ex_total_conteo='" + TB.GetValue(3).ToString() + "' WHERE id_auditoria='" + auditoria + "' AND id_almacen='" + almacen + "' AND id_articulo='" + articulo + "' AND ex_total_conteo IS NULL");
                    Existen = Convert.ToDouble(TB.GetValue(3));
                }
                else
                {
                    BD.Ejecuta("UPDATE auditoria_detalle SET ex_actual_conteo='0',ex_apartado_conteo='0',ex_venta_conteo='0',ex_total_conteo='0' WHERE id_auditoria='" + auditoria + "' AND id_almacen='" + almacen + "' AND id_articulo='" + articulo + "' AND ex_total_conteo IS NULL");
                    Existen = 0;
                }
                if (articulo == 5867)
                {
                    Dif = (Math.Truncate(100 * Contado) / 100) - Existen;
                }
                else
                {
                    Dif = Contado - Existen;
                }

                BD.Ejecuta("UPDATE auditoria_detalle SET ex_auditoria='" + Contado + "',diferencia='" + Dif + "' WHERE id_auditoria='" + auditoria + "' AND id_almacen='" + almacen + "' AND id_articulo='" + articulo + "'");
                TB.Close();
                BD.Ejecuta("UPDATE parcial SET Estatus='1' WHERE Auditoria='" + auditoria + "' AND Almacen='" + almacen + "' AND Articulo='" + articulo + "'");
            }
            TD.Close();
            Filtrar();
            this.Cursor = Cursors.Default;
            MessageBox.Show("Proceso terminado");
        }

        private Tuple<List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>> obtenerAuditorias()
        {
            List<ListaIDsCantidadAuditoria> diferenciasPositivas = new List<ListaIDsCantidadAuditoria>();
            List<ListaIDsCantidadAuditoria> diferenciasNegativas = new List<ListaIDsCantidadAuditoria>();
            List<ListaIDsCantidadAuditoria> existenciasAuditoria = new List<ListaIDsCantidadAuditoria>();
            List<ListaIDsCantidadAuditoria> diferencias = new List<ListaIDsCantidadAuditoria>();


            foreach (DataGridViewRow item in dgrD.Rows)
            {
                if ((bool)item.Cells[13].Value && !item.Cells[7].Value.ToString().Equals("0"))
                {

                    decimal diferencia = Convert.ToDecimal(item.Cells[7].Value);
                    decimal dif = Convert.ToDecimal(item.Cells[7].Value);
                    int idAlmacen = Convert.ToInt32(item.Cells[12].Value);
                    int idArticulo = Convert.ToInt32(item.Cells[10].Value);
                    int idAuditoriaDetalle = Convert.ToInt32(item.Cells[0].Value);
                    decimal existenciaAuditoria = Convert.ToDecimal(item.Cells[6].Value);
                    //decimal existenciaAuditoria = Convert.ToDecimal(item.Cells[5].Value);
                    decimal relacionVenta = Convert.ToDecimal(item.Cells[15].Value);
                    string idUnidadMedida = Convert.ToString(item.Cells[16].Value);

                    if ((bool)item.Cells[13].Value && diferencia != 0)
                    {
                        //BD.Ejecuta("UPDATE auditoria_detalle SET estatus='2' WHERE id_auditoria_detalle='" + item.Cells[0].Value.ToString() + "'");



                        ///// funcion consulta cha //////////


                        Conexion.SqlServer bd = new Conexion.SqlServer();

                        string sql = " Select es_mayoreo from almacen where id_almacen=" + idAlmacen;

                        bd.Conectar();

                        SqlDataReader dr = bd.consulta_sql(sql);

                        bool esMayoreo = false;
                        while (dr.Read())
                        {
                            esMayoreo = Convert.ToBoolean(dr.GetValue(0));

                            if (esMayoreo)
                            {
                                //diferencia = dif * relacionVenta;

                                if (idUnidadMedida.Equals("KG"))
                                {
                                    diferencia = dif * relacionVenta;
                                }
                                else
                                {
                                    diferencia = dif * relacionVenta;
                                    diferencia = Math.Round(diferencia, 1);
                                }

                                existenciasAuditoria.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, existenciaAuditoria, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                diferencias.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));

                                if (diferencia > 0)
                                {
                                    diferenciasPositivas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                }
                                else
                                {
                                    diferenciasNegativas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                }
                            }
                            else
                            {
                                if (idUnidadMedida.Equals("PZ") || idUnidadMedida.Equals("EX"))
                                {
                                    int existenciaAuditoriaSin = 0;
                                    existenciaAuditoriaSin = Convert.ToInt32(existenciaAuditoria);
                                    existenciaAuditoria = existenciaAuditoriaSin;
                                }

                                existenciasAuditoria.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, existenciaAuditoria, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                diferencias.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));

                                if (diferencia > 0)
                                {
                                    diferenciasPositivas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                }
                                else
                                {
                                    diferenciasNegativas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                                }
                            }
                        }

                        bd.Cerrar();


                        ////// funcion consulta cha///////



                        //                  TD = BD.Tabla("Select es_mayoreo from almacen where id_almacen="+idAlmacen);

                        //                  bool esMayoreo = false;
                        //                  while (TD.Read())
                        //                  {
                        //                       esMayoreo = Convert.ToBoolean(TD.GetValue(0));



                        //                  if (esMayoreo)
                        //{
                        //                          //diferencia = dif * relacionVenta;

                        //                          if (idUnidadMedida.Equals("KG"))
                        //                          {
                        //                              diferencia = dif * relacionVenta;
                        //                          }
                        //                          else
                        //                          {
                        //                              diferencia = dif * relacionVenta;
                        //                              diferencia = Math.Round(diferencia, 1);
                        //                          }

                        //                          existenciasAuditoria.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, existenciaAuditoria, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	diferencias.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));

                        //	if (diferencia > 0)
                        //	{
                        //		diferenciasPositivas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	}
                        //	else
                        //	{
                        //		diferenciasNegativas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	}
                        //}
                        //else
                        //{
                        //                          if (idUnidadMedida.Equals("PZ") || idUnidadMedida.Equals("EX"))
                        //                          {
                        //                              int existenciaAuditoriaSin = 0;
                        //                              existenciaAuditoriaSin = Convert.ToInt32(existenciaAuditoria);
                        //                              existenciaAuditoria = existenciaAuditoriaSin;
                        //                          }

                        //                          existenciasAuditoria.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, existenciaAuditoria, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	diferencias.Add(new ListaIDsCantidadAuditoria(idAuditoriaDetalle, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));

                        //	if (diferencia > 0)
                        //	{
                        //		diferenciasPositivas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	}
                        //	else
                        //	{
                        //		diferenciasNegativas.Add(new ListaIDsCantidadAuditoria(idArticulo, diferencia, idAlmacen, Convert.ToInt32(item.Cells[0].Value)));
                        //	}
                        //}
                        //                  }
                    }
                }
            }

            return new Tuple<List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>, List<ListaIDsCantidadAuditoria>>(diferenciasPositivas, diferenciasNegativas, existenciasAuditoria, diferencias);
        }
    }


}