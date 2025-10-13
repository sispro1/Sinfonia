using Core.Auxiliares;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFTiraBanco : Form
    {
        ICajaRepositorio iCaja;
        IGuardarMovimientoCaja iMovimiento;
        ITiraBanco iTira;
        ISucursal iSucursal;
        IUsuario iUsuario;
        Caja caja;
        ControlAutorizacionesIU control;
        Sucursal sucursal;
        decimal total;
        int idFolioInicial;
        int idFolioFinal;
        String folioInicial;
        String folioFinal;

        public WFTiraBanco(ICajaRepositorio iCaja, IGuardarMovimientoCaja iMovimiento, ITiraBanco iTira, ISucursal iSucursal, IUsuario iUsuario)
        {
            InitializeComponent();
            total            = 0;
            this.iCaja       = iCaja;
            this.iMovimiento = iMovimiento;
            this.iTira       = iTira;
            this.iSucursal   = iSucursal;
            this.iUsuario    = iUsuario;
        }

        /// <summary>
        /// Llena la informacion de la caja
        /// </summary>
        private void cargarCaja()
        {
            Result<Caja> res = iCaja.consultarPorId(Sesion.usuario.idCaja);

            if (res.isSuccess())
            {
                caja          = res.getResult();
                lbCaja.Text   = caja.noCaja.ToString();
                lbNombre.Text = caja.nombre;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// LLena el grid de retiros
        /// </summary>
        private void cargarRetiros()
        {
            Result<DataTable> res = iMovimiento.consultarRetirosPendientes(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                dgvRetiros.DataSource                                          = res.getResult();
                dgvRetiros.Columns["id_movimiento_caja"].Visible               = false;
                dgvRetiros.Columns["no_caja"].HeaderText                       = "CAJA";
                dgvRetiros.Columns["folio"].HeaderText                         = "FOLIO";
                dgvRetiros.Columns["dia"].HeaderText                           = "FECHA";
                dgvRetiros.Columns["hora"].HeaderText                          = "HORA";
                dgvRetiros.Columns["importe_total"].HeaderText                 = "MONTO";
                dgvRetiros.Columns["importe"].HeaderText                       = "MONTO";
                dgvRetiros.Columns["no_caja"].Width                            = 45;
                dgvRetiros.Columns["importe_total"].Width                      = 70;
                dgvRetiros.Columns["importe_total"].DefaultCellStyle.Format    = "N";
                dgvRetiros.Columns["importe_total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvRetiros.Columns["importe_total"].Visible                    = false;

                foreach (DataGridViewRow item in dgvRetiros.Rows)
                {
                    total += Convert.ToDecimal(item.Cells["importe_total"].Value);

                    if (folioInicial == null)
                    {
                        idFolioInicial = Convert.ToInt32(item.Cells["id_movimiento_caja"].Value);
                        folioInicial   = item.Cells["folio"].Value.ToString();
                    }

                    idFolioFinal = Convert.ToInt32(item.Cells["id_movimiento_caja"].Value);
                    folioFinal   = item.Cells["folio"].Value.ToString();
                }

                lbTotal.Text = total.ToString("N");
            }
            else
            {
                MessageBox.Show("Error al cargar Retiros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cargarSucursal()
        {
            Result<Sucursal> res = iSucursal.consultarPorId(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                sucursal = res.getResult();
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFTiraBanco_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            cargarCaja();
            cargarRetiros();
            cargarSucursal();
        }

        private void WFTiraBanco_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                btnAceptar_Click(sender,e);
            }
        }

        private void validarAlfanumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb   = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto        = texto.Insert(position, "" + e.KeyChar);
            bool valido  = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            DialogResult opt = MessageBox.Show("¿Generar la tira de banco?", "Confirmación De Proceso", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (opt == DialogResult.OK)
            {
                string folio = tbFolio.Text;

                if (folio.Length == 0 || folio.Trim() == "")
                {
                    MessageBox.Show("El folio de traslado no puede estar vacío.", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (validarSupervisor())
                    {
                        if (!existeFolio())
                        {
                            TiraBanco tira = crearTiraBanco();
                            Result<int> res = iTira.guardar(tira, iMovimiento, null, null);

                            if (res.isSuccess())
                            {
                                int id_tira_banco = res.getResult();
                                MessageBox.Show("La tira de banco " + id_tira_banco.ToString() + " fue generada exitosamente.", "Confirmación De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                imprimirTira(id_tira_banco);
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("El folio de traslado ya fue registrado anteriormente.", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Crea modelo TiraBanco
        /// </summary>
        /// <returns></returns>
        private TiraBanco crearTiraBanco()
        {
            int idSucursal           = Sesion.usuario.idSucursal;
            int idCaja               = caja.idCaja;
            decimal montoTotal       = Convert.ToDecimal(lbTotal.Text);
            String folioPanamericano = tbFolio.Text;
            String observaciones     = tbObservaciones.Text;
            int idUsuarioLogueado    = Sesion.usuario.idUsuario;
            int idUsuarioAutorizo    = control.obtenerIdUsuarioAutorizo();
            TiraBanco tira           = new TiraBanco(idSucursal, idCaja, idFolioInicial, folioInicial, idFolioFinal, folioFinal, montoTotal, folioPanamericano, observaciones, idUsuarioLogueado, idUsuarioAutorizo);

            return tira;
        }

        private void habilitarBoton(Button btn, bool habilitar)
        {
            btn.Enabled = habilitar;

            if (habilitar)
            {
                btn.BackColor                  = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            }
            else
            {
                btn.BackColor                  = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void tbFolio_TextChanged(object sender, EventArgs e)
        {
            /*if (string.IsNullOrWhiteSpace(tbFolio.Text) || total == 0)
            {
                habilitarBoton(btnAceptar, false);
            }
            else
            {
                habilitarBoton(btnAceptar, true);
            }*/
        }

        private void tbObservaciones_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb   = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto        = texto.Insert(position, "" + e.KeyChar);
            bool valido  = false;

            if (Validador.esAlfanumericoConEspacioYComa(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Lanza el control de autorizacion
        /// </summary>
        /// <returns></returns>
        private bool validarSupervisor()
        {
            bool permiso = false;
            control      = new ControlAutorizacionesIU(EsquemaModulos.bancos, EsquemaPermisos.alta, "Autorización de Tira de Banco");

            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                permiso = autorizacion;
            });

            control.verificaAutorizacion();

            return permiso;
        }

        private void imprimirTira(int id_tira_banco)
        {
            GenerarPDF generar         = new GenerarPDF();
            FormatoTiraBanco formato   = crearFormatoTira(id_tira_banco);
            String archivo             = generar.generarFormato(formato);
            ControlImpresion impresion = new ControlImpresion(archivo, formato.descripcion, formato.modulo, true, true);

            impresion.imprimirDefaultRetiroTira(3);
        }

        private FormatoTiraBanco crearFormatoTira(int id_tira_banco)
        {
            /*
            Usuario usuario           = obtenerAutorizador(control.obtenerIdUsuarioAutorizo());
            formato.folioInicial      = folioInicial;
            formato.folioFinal        =  folioFinal;
            formato.sucursal          = "Suc. " + Sesion.usuario.idSucursal.ToString() + " " + sucursal.Nombre;
            formato.cajero            = Sesion.usuario.nombreUsuario.ToString();
            formato.caja              = caja.noCaja;
            formato.autorizo          = usuario.nombre;
            formato.retiro            = id_tira_banco;
            formato.fecha             = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            formato.folioPanamericano = tbFolio.Text;
            formato.observaciones     = tbObservaciones.Text;
            formato.total             = Convert.ToDecimal(lbTotal.Text);
            formato.totalRetiros      = dgvRetiros.Rows.Count;

            foreach (DataGridViewRow item in dgvRetiros.Rows)
            {
                FormatoRetiro retiro = new FormatoRetiro();
                retiro.noCaja        = Convert.ToInt32(item.Cells["no_caja"].Value);
                retiro.folio         = item.Cells["folio"].Value.ToString();
                retiro.fecha         = item.Cells["dia"].Value.ToString();
                retiro.hora          = item.Cells["hora"].Value.ToString();
                retiro.monto         = item.Cells["importe"].Value.ToString();
                retiro.importe       = decimal.Parse(item.Cells["importe_total"].Value.ToString());

                list.Add(retiro);
            }
            */

            Conexion.SqlServer bd     = new Conexion.SqlServer();
            SqlDataReader dr          = null;
            List <FormatoRetiro> list = new List<FormatoRetiro>();
            FormatoTiraBanco formato  = new FormatoTiraBanco();
            string sql                = "";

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
                MessageBox.Show("Error En WFTiraBanco", "No se pudo crear formato de tira de banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return formato;
        }

        private Usuario obtenerAutorizador(int idUsuario)
        {
            Result<Usuario> res = iUsuario.consultarPorId(idUsuario);

            if (res.isSuccess())
            {
                return res.getResult();
            }
            else
            {
                return null;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool existeFolio()
        {
            Result<TiraBanco> res = iTira.consultaPorFolioPanamericano(tbFolio.Text);
            return res.isSuccess();
        }

        private void cmdReimprimir_Click(object sender, EventArgs e)
        {
            WFTiraBancoReimpresion tbr = new WFTiraBancoReimpresion();
            tbr.StartPosition          = FormStartPosition.CenterScreen;
            tbr.ShowDialog();
        }
    }
}