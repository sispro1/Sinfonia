using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Core.Modelos;
using Core.Auxiliares;
using GeneradorFormatos.MovimientosAlmacen;
using WindowsForms.Auxiliares;
using System.Linq;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFTiraBancoReimpresion : Form
    {
        public WFTiraBancoReimpresion()
        {
            InitializeComponent();
            dgvDatos.PreviewKeyDown += dgvDatos_KeyPressEnter;
        }

        private void WFTiraBancoReimpresion_Load(object sender, EventArgs e)
        {
            GetRetiros();
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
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

        private void GetRetiros()
        {
            try
            {
                DataTable retiros     = new DataTable();
                Conexion.SqlServer bd = new Conexion.SqlServer();

                retiros.Columns.Add("Fecha");
                retiros.Columns.Add("Folio");
                retiros.Columns.Add("Folio Traslado");
                retiros.Columns.Add("Observaciones");
                retiros.Columns.Add("Total Retiros");
                retiros.Columns.Add("Importe");

                string sql = "SELECT TOP 5 FORMAT(fecha_registro, 'dd/MM/yyyy hh:mm tt') AS 'fecha',id_tira_banco AS 'folio',folio_panamericano AS 'folio_traslado', " +
                             "ISNULL(REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''), '') AS 'observaciones', " +
                             "(SELECT COUNT(*) FROM movimiento_caja WHERE id_tira_banco = tb.id_tira_banco) AS 'total_retiros', " +
                             "'$ ' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST((monto_total)AS MONEY), 1)) AS 'total' FROM tira_banco tb ORDER BY fecha_registro DESC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    retiros.Rows.Add(new object[] { dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString() });
                }

                bd.Cerrar();

                dgvDatos.DataSource = retiros;

                foreach (DataGridViewColumn column in dgvDatos.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                for (int i = 0; i < dgvDatos.Columns.Count - 1; i++)
                {
                    dgvDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dgvDatos.Columns[dgvDatos.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                for (int i = 0; i < dgvDatos.Columns.Count; i++)
                {
                    int colw                         = dgvDatos.Columns[i].Width;
                    dgvDatos.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvDatos.Columns[i].Width        = colw;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDatos_KeyPressEnter(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int index        = dgvDatos.CurrentRow.Index;
                    int folio        = Convert.ToInt32(dgvDatos.Rows[index].Cells[1].Value.ToString());
                    DialogResult opt = MessageBox.Show("¿Reimprimir la tira de banco " + folio + "?", "Reimpresion De Tira De Banco", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (opt == DialogResult.Yes)
                    {
                        GenerarPDF generar         = new GenerarPDF();
                        FormatoTiraBanco formato   = crearFormatoTira(folio);
                        decimal totalReal = 0;
                        foreach (var item in formato.retiros)
                        {
                            totalReal += item.importe;
                            // p = new Paragraph(item.fecha.ToString() + " : $ " + item.importe.ToString(), font);
                            // p.Alignment = Element.ALIGN_RIGHT;
                            // cell.Border = Rectangle.NO_BORDER;
                            //    cell.AddElement(p);
                        }
                        String archivo             = generar.generarFormato(formato);
                        ControlImpresion impresion = new ControlImpresion(archivo, formato.descripcion, formato.modulo, true, true);

                        impresion.imprimirDefaultRetiroTira(1);

                        /*         List<FormatoRetiro> totales = formato.retiros.GroupBy(retiro => retiro.fecha.ToString())
                        .Select(item => {
                            FormatoRetiro fr = item.First();
                            fr.importe = item.Sum(s => s.importe);
                            return fr;
                        }).ToList();
                        */



                        if (totalReal != formato.total)
                        {
                            actualizarTotalTiraBanco(folio, totalReal);
                        }
                        
                    }
                    
                    if (dgvDatos.RowCount - 1 == index)
                    {
                        dgvDatos.Rows[index].Selected = true;
                    }
                    else
                    {
                        dgvDatos.Rows[index].Selected = true;
                        SendKeys.Send("{UP}");
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pueden obtener los datos del retiro", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actualizarTotalTiraBanco(int folio, decimal totalReal)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                //string sql = "UPDATE tira SET estado=0, comentario='" + comentario + "' WHERE id_nota=" + id_nota + ";";

                string sql= "update tira_banco set monto_total=" + totalReal + " where id_tira_banco=" + folio + ";";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);
                bd.Transaccion(sql);
                bd.Commit();
                bd.Cerrar();

            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

            }
        }

        private FormatoTiraBanco crearFormatoTira(int id_tira_banco)
        {
            Conexion.SqlServer bd    = new Conexion.SqlServer();
            SqlDataReader dr         = null;
            List<FormatoRetiro> list = new List<FormatoRetiro>();
            FormatoTiraBanco formato = new FormatoTiraBanco();
            string sql               = "";

            try
            {
                formato.descripcion  = "Retiro A Bancos";
                formato.modulo       = EsquemaModulos.bancos;
                formato.folioInicial = "0";
                formato.folioFinal   = "0";

                sql = "SELECT CONCAT('Suc. ', suc.id_sucursal, ' ', suc.nombre) AS 'sucursal',FORMAT(fecha_registro, 'dd/MM/yyyy hh:mm tt') AS 'fecha', " +
                      "cj.no_caja,(SELECT nombre FROM usuario WHERE id_usuario = tb.id_usuario_logueado) AS 'cajero',(SELECT nombre FROM usuario WHERE id_usuario = " +
                      "tb.id_usuario_autorizo) AS 'autorizo',id_tira_banco AS 'folio',folio_panamericano AS 'folio_traslado', " +
                      "ISNULL(REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''), '') AS 'observaciones', " +
                      "(SELECT COUNT(*) FROM movimiento_caja WHERE id_tira_banco = tb.id_tira_banco) AS 'total_retiros',monto_total AS 'total' FROM tira_banco tb " +
                      "INNER JOIN sucursal suc ON tb.id_sucursal = suc.id_sucursal INNER JOIN caja cj ON tb.id_caja = cj.id_caja WHERE id_tira_banco= " + id_tira_banco.ToString();

                bd.Conectar();

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    formato.sucursal          = dr[0].ToString();
                    formato.fecha             = dr[1].ToString();
                    formato.caja              = Convert.ToInt32(dr[2].ToString());
                    formato.cajero            = dr[3].ToString();
                    formato.autorizo          = dr[4].ToString();
                    formato.retiro            = Convert.ToInt32(dr[5].ToString());
                    formato.folioPanamericano = dr[6].ToString();
                    formato.observaciones     = dr[7].ToString();
                    formato.totalRetiros      = Convert.ToInt32(dr[8].ToString());
                    formato.total             = Convert.ToDecimal(dr[9].ToString());
                }

                dr.Close();

                sql = "SELECT mc.id_movimiento_caja,c.no_caja,RIGHT(mc.folio, LEN(mc.folio) - 5) AS 'folio',FORMAT(fecha_registro, 'dd/MM/yyyy') AS 'dia',FORMAT(mc.fecha_registro, 'HH:mm') AS 'hora', " +
                      "(mc.importe_total * -1) AS 'importe_total','$ ' + CONVERT(VARCHAR, CONVERT(VARCHAR, CAST((mc.importe_total * -1)  AS MONEY), 1)) AS 'importe' FROM movimiento_caja mc " +
                      "INNER JOIN caja c ON mc.id_caja = c.id_Caja WHERE id_tira_banco = " + id_tira_banco.ToString() + " ORDER BY dia ASC, mc.id_caja ASC, hora ASC";

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    FormatoRetiro retiro = new FormatoRetiro();
                    retiro.noCaja        = Convert.ToInt32(dr[1].ToString());
                    retiro.folio         = dr[2].ToString();
                    retiro.fecha         = dr[3].ToString();
                    retiro.hora          = dr[4].ToString();
                    retiro.importe       = decimal.Parse(dr[5].ToString());
                    retiro.monto         = dr[6].ToString();

                    list.Add(retiro);
                }

                dr.Close();
                bd.Cerrar();

                formato.retiros = list;
            }
            catch (Exception)
            {
                MessageBox.Show("Error En WFTiraBancoReimpresion", "No se pudo crear formato de tira de banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return formato;
        }
    }
}