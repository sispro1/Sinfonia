using Core.Auxiliares;
using Core.Interfaces;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Configuraciones;
using Repositorio.MovimientosCaja;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.MovimientoCaja;
using System.Data.SqlClient;
using Repositorio.Catalogo;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFAjusteCaja : WindowsFormMonitoreable
    {
        public delegate void delegadoAjuste(String folio);
        public event delegadoAjuste folioGuardado;
        ICajaRepositorio iCaja;
        IDenominacion iDenominacion;
        EsquemaMovimientoCajaTipo tipo;
        EsquemaMovimientoCajaConcepto concepto;
        EsquemaModulos modulo;
        IGestorFoliador iFoliador;
        IGuardarMovimientoCaja iMovimiento;
        IUsuario iUsuario;
        IVariablesConfiguracion iVarConf;
        Caja caja;
        Caja cajaIncremento;
        Sucursal sucursal;
        String descripcion;
        ISucursal iSucursal;
        List<Denominacion> denominaciones;
        int idUsuarioAutorizador;
        ControlAutorizacionesIU control;
        decimal minRetiroMorralla;
        ControladorCajon ctlCajon;
        int tipoMonitoreo = 0;
        int idProveedor = 0;
        IProveedorRepositorio iProveedor;
        Proveedor prov = null;
        public WFAjusteCaja(ICajaRepositorio iCaja, IDenominacion iDenominacion, IGestorFoliador iFoliador, IGuardarMovimientoCaja iMovimiento, ISucursal iSucursal, EsquemaMovimientoCajaTipo tipo, IUsuario iUsuario, IVariablesConfiguracion iVarConf)
        {
            InitializeComponent();
            this.iCaja         = iCaja;
            this.iDenominacion = iDenominacion;            
            this.tipo          = tipo;
            this.iFoliador     = iFoliador;
            this.iMovimiento   = iMovimiento;
            this.iSucursal     = iSucursal;
            this.iUsuario      = iUsuario;
            this.iVarConf      = iVarConf;
            this.ctlCajon      = new ControladorCajon(new DAOVariableConfiguracion());

            if (tipo != EsquemaMovimientoCajaTipo.Retiro && tipo != EsquemaMovimientoCajaTipo.Incremento)
            {
                MessageBox.Show(Errores.MOVIMIENTO_CAJA_INVALIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            else if (tipo.Equals(EsquemaMovimientoCajaTipo.Retiro))
            {
                this.minRetiroMorralla = obtenerMinRetiroMorralla();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            iniciarMonitoreoPorMovCaja();
        }

        private void iniciarMonitoreoPorMovCaja()
        {
            switch (tipo)
            { 
                case EsquemaMovimientoCajaTipo.Habilitar:
                    tipoMonitoreo = (int)EsquemaModulos.habilitar;
                    break;

                case EsquemaMovimientoCajaTipo.Cerrar:
                    tipoMonitoreo = (int)EsquemaModulos.cierre;
                    break;

                case EsquemaMovimientoCajaTipo.Incremento:
                    tipoMonitoreo = (int)EsquemaModulos.incremento;
                    break;

                case EsquemaMovimientoCajaTipo.Retiro:
                    tipoMonitoreo = (int)EsquemaModulos.retiro;
                    break;

                case EsquemaMovimientoCajaTipo.Gasto:
                    tipoMonitoreo = (int)EsquemaModulos.gastos;
                    break;

                case EsquemaMovimientoCajaTipo.Arqueo:
                    tipoMonitoreo = (int)EsquemaModulos.arqueo;
                    break;
            }

            this.iniciarMonitoreo(tipoMonitoreo);
        }




        public decimal obtenerMontoEnCaja()
        {

            //////////////////////////

            ICajaRepositorio iCR = new DAOCaja();
            decimal dineroEnCaja = 0;


            Result<decimal> resConte = iCR.conteo(Sesion.usuario.idCaja, true);

            if (resConte.isSuccess())
            {
                 dineroEnCaja = resConte.getResult();

                
            }



            //////////////////////////
            return dineroEnCaja;

        }

        private Decimal obtenerMinRetiroMorralla()
        {
            Result<VariableConfiguracion> resVC = iVarConf.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MIN_RETIRO_MORRALLA");

            if (resVC.isSuccess())
            {
                return Convert.ToDecimal(resVC.getResult().valor);
            }
            else
            {
                return 500;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void WFAjusteCaja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                if(btnAceptar.Enabled)
                {
                    btnAceptar_Click(sender, e);
                }                
            }
            else if (e.Control && e.KeyCode == Keys.P)
            {
                btnReimprimir_Click(sender, e);
            }
        }

        /// <summary>
        /// Llenado de la vista
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFAjusteCaja_Load(object sender, EventArgs e)
        {
            if (validarAutorizacion())
            {
                this.Text = tipo == EsquemaMovimientoCajaTipo.Retiro ? "Retiro de Caja" : "Registro de Maniobras";
                cargarCaja();
                cargarSucursal();
                cargarDenominaciones();
                ctlCajon.abrirCajon(false);
                if (tipo== EsquemaMovimientoCajaTipo.Retiro){
                    lblProveedor.Visible = false;
                    txtProveedor.Visible=false;
                    btnBuscarProveedor.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("no autorizado");
                this.Close();
            }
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
                MessageBox.Show(res.getError()._message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Llena la informacion de la sucursal
        /// </summary>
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

        /// <summary>
        /// Llena el grid de las denominaciones
        /// </summary>
        private void cargarDenominaciones()
        {
            if (denominaciones == null)
            {
                Result<List<Denominacion>> res = iDenominacion.consultarCatalogoCompleto();

                if (res.isSuccess())
                {
                    denominaciones = res.getResult();
                }
                else
                {
                    MessageBox.Show("No se encontraron denominaciones.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }                
            }

            if (denominaciones != null)
            {
                lbTotal.Text = "$ 0.00";
                this.dgvDenominacion.CellValueChanged -= new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDenominacion_CellValueChanged);
                List<Denominacion> lista = new List<Denominacion>();

                if (chkMoralla.Checked)
                {
                    lista = denominaciones.Where(item => item.monto == 1).ToList();
                }
                else
                {
                    lista = denominaciones.Where(item => item.monto != 1).ToList();
                }

                dgvDenominacion.Columns.Clear();

                dgvDenominacion.DataSource                        = lista;
                dgvDenominacion.Columns["idDenominacion"].Visible = false;
                dgvDenominacion.Columns["monto"].Visible          = false;
                dgvDenominacion.Columns["fechaAlta"].Visible      = false;
                dgvDenominacion.Columns["activo"].Visible         = false;
                dgvDenominacion.Columns["descripcion"].HeaderText = "DENOMINACIÓN";

                dgvDenominacion.Columns.Add("cantidad", "CANTIDAD");

                dgvDenominacion.Columns["cantidad"].DefaultCellStyle.Format    = chkMoralla.Checked ? "0.00" : "0";
                dgvDenominacion.Columns["cantidad"].DefaultCellStyle.NullValue = chkMoralla.Checked ? "0.00" : "0"; ;
                dgvDenominacion.Columns["cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDenominacion.Columns["descripcion"].ReadOnly                = true;

                this.dgvDenominacion.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDenominacion_CellValueChanged);
            }   
        }

        /// <summary>
        /// Valida el texto ingresado en Observaciones
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbObservaciones_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb   = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto        = texto.Insert(position, "" + e.KeyChar);
            bool valido  = false;

            if (Validador.esAlfanumericoConEspacioySignoPesos(texto) || Char.IsControl(e.KeyChar))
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
        /// Actualiza el total
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDenominacion_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            decimal total = 0;

            foreach (DataGridViewRow item in dgvDenominacion.Rows)
            {
                if (item.Cells["cantidad"].Value != null && !item.Cells["cantidad"].Value.ToString().Equals(""))
                {
                    total += Convert.ToDecimal(item.Cells["monto"].Value) * Convert.ToDecimal(item.Cells["cantidad"].Value);
                }
                else
                {
                    item.Cells["cantidad"].Value = "0";
                }        
            }      

            lbTotal.Text = "$ " + total.ToString("N");
            habilitarBoton(btnAceptar, total > 0);
        }

        /// <summary>
        /// Cambia las denominaciones del grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkMoralla_CheckedChanged(object sender, EventArgs e)
        {
            cargarDenominaciones();
        }

        /// <summary>
        /// Realiza las validaciones previas al guardado del movimiento
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Decimal monto             = Convert.ToDecimal(lbTotal.Text.Replace("$ ", ""));
            bool valido               = true;
            //bool necesitaAutorizacion = true;
            string observaciones      = "";

            if ((int)tipo == 4)
            {
                DialogResult opt = MessageBox.Show("¿El retiro es por venta?", "Confirmación De Tipo De Retiro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (opt == DialogResult.Yes)
                {
                    if (!string.IsNullOrWhiteSpace(tbObservaciones.Text))
                    {
                        observaciones = tbObservaciones.Text;
                    }
                }
                else
                {
                    observaciones = "INCREMENTO";
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(tbObservaciones.Text))
                {
                    observaciones = tbObservaciones.Text;
                }

                if (idProveedor == 0)
                {
                    valido = false;
                    MessageBox.Show("Para ingresar una Maniobra debes Seleccionar un Proveedor", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            /* Donde se transfiere morralla a otra caja */
            /*if (chkMoralla.Checked)
            {
                if (tipo == EsquemaMovimientoCajaTipo.Retiro)
                {
                    /*if (monto < minRetiroMorralla)
                    {
                        valido = false;
                        MessageBox.Show(Errores.RETIRO_INVALIDO.Replace(":monto",minRetiroMorralla.ToString("N")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if(caja.idTipoCaja != (int)EsquemaTipoCaja.Mayoreo)*/

            /*if (caja.idTipoCaja != (int)EsquemaTipoCaja.Mayoreo)
            {
                Result<List<Caja>> res = iCaja.consultarCatalogoCompleto();
                bool permiso           = false;

                if (res.isSuccess())
                {
                    List<Caja> cajas = res.getResult();
                    cajas = cajas.Where(item => item.idSucursal == Sesion.usuario.idSucursal && item.idCaja != Sesion.usuario.idCaja && (item.idTipoCaja == 3 || item.idTipoCaja == 4)).ToList();
                    WFConfirmarRetiroMorralla confirmacion = new WFConfirmarRetiroMorralla(cajas, new DAOUsuario(), new DAOUsuarioHuella(), new DAOVariableConfiguracion());
                    confirmacion.StartPosition = FormStartPosition.CenterScreen;

                    confirmacion.respuestaPermiso += new WFConfirmarRetiroMorralla.delegadoPermiso(resultado =>
                    {
                        permiso = resultado != null;
                        cajaIncremento = resultado;
                        necesitaAutorizacion = false;
                    });

                    confirmacion.ShowDialog();

                    if (confirmacion.control != null && permiso)
                    {
                        idUsuarioAutorizador = confirmacion.control.obtenerIdUsuarioAutorizo();
                    }
                }
                else
                {
                    MessageBox.Show("Problemas con la confirmación del retiro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                valido = permiso;
            }
        }
    }*/

            if (valido)
            {
                Result<VariableConfiguracion> resVC = iVarConf.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "RETIRO_LIBRE");

                if (resVC.isSuccess())
                {
                    if (resVC.getResult().valor == "false")
                    {
                        Result<decimal> resC = iCaja.conteo(Sesion.usuario.idCaja, true);

                        if (resC.isSuccess())
                        {
                            if (monto > resC.getResult())
                            {
                                valido = false;
                                MessageBox.Show(Errores.NO_RETIRO_LIBRE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    valido = false;
                    MessageBox.Show(Errores.SIN_VARIABLE_CONFIGURACION.Replace(":variable", "RETIRO_LIBRE"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            if (valido)
            {
                /*bool autorizado = necesitaAutorizacion ? validarAutorizacion() : true;

                if (autorizado)
                {*/
                    int idMovimientoCajaTipo     = (int)tipo;
                    int idMovimientoCajaConcepto = (int)concepto;
                    Decimal importeTotal         = Convert.ToDecimal(lbTotal.Text.Replace("$ ", ""));

                    //Valida que el retiro en efectivo si lo tenga disponible en caja
                    if (idMovimientoCajaTipo == 4)
                    {




                    Result<VariableConfiguracion> resVC = iVarConf.obtenerVariableSN(Sesion.usuario.idSucursal, "MONTO_MAXIMO_SOBRANTE");
                    decimal sobranteCaja = 0;
                    if (resVC.isSuccess())
                    {
                        sobranteCaja= Convert.ToDecimal(resVC.getResult().valor);
                    }
                    else
                    {
                        sobranteCaja= 100;
                    }


                    Decimal dineroEnCaja = (obtenerMontoEnCaja() + sobranteCaja);
                    /*if (ValidarRetiroCaja(sucursal.IdSucursal, caja.idCaja, importeTotal))
                    {*/
                    /*if (caja.idTipoCaja == (int)EsquemaTipoCaja.Mayoreo)
                    {*/

                    if (importeTotal <= dineroEnCaja)
                    {
                        decimal mod = importeTotal % 1;

                        if (mod != 0)
                        {
                            MessageBox.Show("Las cantidades de retiro no deben contener decimales, de ser morralla favor de hacer un incremento que redondeé la cantidad en caso que sea necesario.", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            Core.Modelos.MovimientoCaja mov = crearMovimientoCaja(tipo, caja, observaciones);
                            List<MovimientoDesgloce> desgloce = crearDesglose();
                            Result<Tuple<int, string>> resM = guardarAjuste(mov, desgloce);

                            /*if (tipo == EsquemaMovimientoCajaTipo.Retiro && chkMoralla.Checked && caja.idTipoCaja != (int)EsquemaTipoCaja.Mayoreo)
                            {
                                Core.Modelos.MovimientoCaja movIncremento = crearMovimientoCaja(EsquemaMovimientoCajaTipo.Incremento, cajaIncremento);
                                movIncremento.setReferencia(resM != null ? resM.getResult().Item2 : "");
                                Result<Tuple<int, string>> res = guardarAjuste(movIncremento, desgloce);
                            }*/

                            if (resM != null)
                            {
                                folioGuardado(resM.getResult().Item2);
                                imprimirAjuste(resM.getResult().Item2, mov, desgloce);
                                this.Close();
                            }
                        }

                    }

                    else
                    {
                        MessageBox.Show("No puedes retirar más efectivo del que tienes en caja", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                            /*}
                            else
                            {
                                Core.Modelos.MovimientoCaja mov   = crearMovimientoCaja(tipo, caja);
                                List<MovimientoDesgloce> desgloce = crearDesglose();
                                Result<Tuple<int, string>> resM   = guardarAjuste(mov, desgloce);

                                if (tipo == EsquemaMovimientoCajaTipo.Retiro && chkMoralla.Checked && caja.idTipoCaja != (int)EsquemaTipoCaja.Mayoreo)
                                {
                                    Core.Modelos.MovimientoCaja movIncremento = crearMovimientoCaja(EsquemaMovimientoCajaTipo.Incremento, cajaIncremento);
                                    movIncremento.setReferencia(resM != null ? resM.getResult().Item2 : "");
                                    Result<Tuple<int, string>> res = guardarAjuste(movIncremento, desgloce);
                                }

                                if (resM != null)
                                {
                                    folioGuardado(resM.getResult().Item2);
                                    imprimirAjuste(resM.getResult().Item2, mov, desgloce);
                                    this.Close();
                                }
                            }*/
                        /*}
                        else
                        {
                            MessageBox.Show("No cuenta con el importe suficiente en efectivo para realizar el retiro, por favor verifiqué las cantidades.", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }*/
                    }
                    else
                    {
                        Core.Modelos.MovimientoCaja mov   = crearMovimientoCaja(tipo, caja, observaciones);
                        List<MovimientoDesgloce> desgloce = crearDesglose();
                        Result<Tuple<int, string>> resM   = guardarAjuste(mov, desgloce);

                        if (tipo == EsquemaMovimientoCajaTipo.Retiro && chkMoralla.Checked && caja.idTipoCaja != (int)EsquemaTipoCaja.Mayoreo)
                        {
                            Core.Modelos.MovimientoCaja movIncremento = crearMovimientoCaja(EsquemaMovimientoCajaTipo.Incremento, cajaIncremento, observaciones);
                            movIncremento.setReferencia(resM != null ? resM.getResult().Item2 : "");
                            Result<Tuple<int, string>> res = guardarAjuste(movIncremento, desgloce);
                        }

                        if (resM != null)
                        {
                            folioGuardado(resM.getResult().Item2);
                        try
                        {
                            Result<int> res= guardarManiobra(Convert.ToInt32(resM.getResult().Item1),idProveedor);
                        }
                        catch (Exception ex)
                        {

                        }

                            imprimirAjuste(resM.getResult().Item2, mov, desgloce);
                            this.Close();
                        }
                    }
                //}
            }
        }

        private Result<int> guardarManiobra(int idMovimientoCaja, int idProveedor)
        {
            Result<int> res = iMovimiento.guardarManiobra(idMovimientoCaja,idProveedor, null, null);

            if (res.isSuccess())
            {
                return res;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private bool ValidarRetiroCaja(int idSucursal, int idCaja, decimal importe)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                decimal total = 0;
                string sql    = "SELECT SUM(importe_total) FROM movimiento_caja WHERE id_cierre IS NULL AND id_forma_pago=1 AND id_sucursal=" + idSucursal + " AND id_caja=" + idCaja + ";";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    total = Convert.ToDecimal(dr[0].ToString());
                }

                bd.Cerrar();

                if (importe > total)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se valido el efectivo actual en caja", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Peticion de autorizacion
        /// </summary>
        /// <returns></returns>
        private bool validarAutorizacion()
        {
            obtenerConcepto((int)tipo);
            bool respuesta = false;
            control        = new ControlAutorizacionesIU(modulo, EsquemaPermisos.alta, "Autorización de " + descripcion);

            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                respuesta = autorizacion;
            });

            control.verificaAutorizacion();
            idUsuarioAutorizador = control.obtenerIdUsuarioAutorizo();

            return respuesta;
        }

        /// <summary>
        /// Guarda el movimiento de caja
        /// </summary>
        /// <param name="mov"></param>
        /// <param name="desgloce"></param>
        /// <returns></returns>
        private Result<Tuple<int, string>> guardarAjuste(Core.Modelos.MovimientoCaja mov,  List<MovimientoDesgloce> desgloce)
        {
            Result<Tuple<int, string>> res = iMovimiento.guardar(mov, desgloce,iCaja, null, null);

            if (res.isSuccess())
            {
                return res;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }  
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

        /// <summary>
        /// Valida el texto ingresado en las celdas del grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDenominacion_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvDenominacion.CurrentCell.ColumnIndex == dgvDenominacion.Columns["cantidad"].Index)
            {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= textBox_KeyPress;
                    txt.KeyPress += textBox_KeyPress;
                }
            }
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb     = (TextBox)sender;
            int position   = tb.SelectionStart;
            String texto   = tb.Text;
            texto          = texto.Insert(position, "" + e.KeyChar);
            bool valido    = false;
            bool validador = chkMoralla.Checked ? Validador.esDecimalPositivo(texto,false,0,0) : Validador.esEntero(texto);

            if (validador || Char.IsControl(e.KeyChar))
            {
                if (Char.IsControl(e.KeyChar) && e.KeyChar == 22)
                {
                    valido = false;
                }
                else
                {
                    valido = true;
                }                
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

        private void dgvDenominacion_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDenominacion.SelectedCells.Count > 0)
            {
                DataGridViewRow row = dgvDenominacion.Rows[dgvDenominacion.CurrentCell.RowIndex];

                if (dgvDenominacion.Columns.Contains("cantidad"))
                {
                    dgvDenominacion.CurrentCell = row.Cells["cantidad"];
                }
            }
        }

        /// <summary>
        /// Crea un modelo MovimientoCaja con la informacion de la vista
        /// </summary>
        /// <param name="tipoMov"></param>
        /// <param name="caja"></param>
        /// <returns></returns>
        private Core.Modelos.MovimientoCaja crearMovimientoCaja(EsquemaMovimientoCajaTipo tipoMov, Caja caja, string observaciones)
        {
            obtenerConcepto((int)tipoMov); 

            int idSucursal               = Sesion.usuario.idSucursal;
            int idCaja                   = caja.idCaja;
            int idMovimientoCajaTipo     = (int)tipoMov;
            int idMovimientoCajaConcepto = (int)concepto;
            Decimal importeTotal         = Convert.ToDecimal(lbTotal.Text.Replace("$ ",""));
            importeTotal                 = tipoMov == EsquemaMovimientoCajaTipo.Retiro ? importeTotal * -1 : importeTotal;
            String folio                 = "Folio18";//iFoliador.GetNextFolio();
            int idUsuarioLogueado        = Sesion.usuario.idUsuario;
            idUsuarioAutorizador         = idUsuarioAutorizador > 0 ? idUsuarioAutorizador : Sesion.usuario.idUsuario;
            /*String observaciones         = null;

            if (!string.IsNullOrWhiteSpace(tbObservaciones.Text))
            {
                observaciones = tbObservaciones.Text;
            }*/

            Core.Modelos.MovimientoCaja mov = new Core.Modelos.MovimientoCaja(idSucursal,idCaja,1,idMovimientoCajaTipo, idMovimientoCajaConcepto,importeTotal,false,folio,idUsuarioLogueado,idUsuarioAutorizador,observaciones);

            return mov;
        }

        /// <summary>
        /// Crea el desgloce del movimiento con la informacion dek grid
        /// </summary>
        /// <returns></returns>
        private List<MovimientoDesgloce> crearDesglose()
        {
            List<MovimientoDesgloce> lista = new List<MovimientoDesgloce>();

            foreach (DataGridViewRow item in dgvDenominacion.Rows)
            {
                if (item.Cells["cantidad"] != null)
                {
                    decimal cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value);

                    if (cantidad > 0)
                    {
                        int id_denominacion = Convert.ToInt32(item.Cells["idDenominacion"].Value);
                        lista.Add(new MovimientoDesgloce(id_denominacion, cantidad));
                    }
                }
            }        

            return lista;
        }

        /// <summary>
        /// Actualiza la configuracion del movimiento de acuerdo al tipo
        /// </summary>
        /// <param name="tipoMov"></param>
        private void obtenerConcepto(int tipoMov)
        {
            if (tipoMov == (int)EsquemaMovimientoCajaTipo.Retiro)
            {
                /* Se corrigio para que cualquier caja haga sus retiros de morralla para tira de banco */
                //Aqui es donde se arregla los retiros de morraya de la caja de mayoreo
                //Retiro de moralla para tira de banco solo si es caja de mayoreo
                /*if (caja.idTipoCaja == (int)EsquemaTipoCaja.Mayoreo)
                {*/
                    concepto    = EsquemaMovimientoCajaConcepto.RetiroDeBillete;
                    modulo      = EsquemaModulos.retiro;
                    descripcion = "Retiro en Billetes";
                /*}
                else
                {
                    concepto    = chkMoralla.Checked ? EsquemaMovimientoCajaConcepto.RetiroDeMorralla : EsquemaMovimientoCajaConcepto.RetiroDeBillete;
                    modulo      = chkMoralla.Checked ? EsquemaModulos.retiroMorralla : EsquemaModulos.retiro;
                    descripcion = chkMoralla.Checked ? "Retiro en Morralla" : "Retiro en Billetes";
                }*/
            }
            else
            {
                concepto    = chkMoralla.Checked ? EsquemaMovimientoCajaConcepto.ManiobraMorralla : EsquemaMovimientoCajaConcepto.ManiobraBilletes;
                modulo      = chkMoralla.Checked ? EsquemaModulos.incrementoMorralla : EsquemaModulos.incremento;
                descripcion = chkMoralla.Checked ? "Incremento Maniobra Morralla" : "Incremento Maniobra Billetes";
            }
        }

        /// <summary>
        /// Imprime la informacion del movimiento de caja
        /// </summary>
        /// <param name="folio"></param>
        /// <param name="movimiento"></param>
        /// <param name="desgloce"></param>
        private void imprimirAjuste(String folio,Core.Modelos.MovimientoCaja movimiento, List<MovimientoDesgloce> desgloce)
        {
            Usuario usuario = obtenerAutorizador(idUsuarioAutorizador);

            if (usuario != null)
            {
                GenerarPDF generar         = new GenerarPDF();
                FormatoAjuste formato      = crearFormatoAjuste(folio, movimiento, desgloce, usuario);
                String archivo             = generar.generarFormato(formato);
                ControlImpresion impresion = new ControlImpresion(movimiento.folio, archivo, formato.descripcion, formato.modulo, true, true);

                if (tipo == EsquemaMovimientoCajaTipo.Retiro)
                {
                    impresion.imprimirRetiro(2);
                }
                else
                {
                    impresion.imprimirDefault();
                }
            }            
        }

        /// <summary>
        /// Crea el modelo FormatoAjuste para la impresion
        /// </summary>
        /// <param name="folio"></param>
        /// <param name="movimiento"></param>
        /// <param name="denominaciones"></param>
        /// <returns></returns>
        private FormatoAjuste crearFormatoAjuste(String folio,Core.Modelos.MovimientoCaja movimiento, List<MovimientoDesgloce> denominaciones, Usuario usuario)
        {
            obtenerConcepto(movimiento.idMovimientoCajaTipo);

            List<FormatoDesgloce> list = new List<FormatoDesgloce>();
            FormatoAjuste formato      = new FormatoAjuste();
            formato.modulo             = modulo;
            formato.tipoMov            = movimiento.idMovimientoCajaTipo;
            formato.concepto           = movimiento.idMovimientoCajaConcepto;
            formato.sucursal           = sucursal.Nombre;
            formato.cajero             = Sesion.usuario.nombreUsuario;
            formato.fecha              = DateTime.Now;
            formato.caja               = caja.noCaja; ;
            formato.autorizo           = usuario.nombre;
            formato.folio              = folio;
            formato.descripcion        = descripcion;
            formato.total              = movimiento.importeTotal < 0 ? movimiento.importeTotal * -1 : movimiento.importeTotal;
            formato.observaciones      = movimiento.observaciones;
            formato.proveedor =  formato.tipoMov==3? txtProveedor.Text:"";

            foreach (DataGridViewRow item in dgvDenominacion.Rows)
            {
                if (item.Cells["cantidad"].Value != null && !item.Cells["cantidad"].Value.ToString().Equals(""))
                {
                    Decimal cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value);

                    if (cantidad > 0)
                    {
                        FormatoDesgloce desgloce = new FormatoDesgloce();
                        desgloce.denominacion    = item.Cells["descripcion"].Value.ToString();
                        desgloce.cantidad        = cantidad;
                        desgloce.total           = Convert.ToDecimal(item.Cells["monto"].Value) * cantidad;

                        list.Add(desgloce);
                    }                    
                }     
            }

            formato.desgloce = list;

            return formato;
        }

        /// <summary>
        /// Obtener modelo del usuario que autorizo
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Lanza la vista de reimpresion de movimientos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            WFReimprimir reimprimir  = new WFReimprimir(new DAOVariableConfiguracion(),new DAOMovimientoCaja(), tipo);
            reimprimir.StartPosition = FormStartPosition.CenterScreen;
            reimprimir.ShowDialog();
        }

        private void btnBuscarProveedor_Click(object sender, EventArgs e)
        {
            string prov = "";
            WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                new DAOBusquedaAvanzadaCatalogos(),
                EsquemaBusquedaAvanzada.Proveedores,
                prov);
            busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(obtenerIDProveedor);
            busquedaAvanzada.ShowDialog();//Mostar la ventana
        }

        private void obtenerIDProveedor(string id)
        {
            iProveedor = new DAOProveedor();
            idProveedor = Int32.Parse(id);
            Result<Proveedor> resultP = iProveedor.consultarPorId(Convert.ToInt32(id));

            if (resultP.isSuccess())
            {
                llenarProveedor(resultP);
            }
            else
            {
                idProveedor = 0;
                Error error = resultP.getError();

                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void llenarProveedor(Result<Proveedor> res)
        {
            //if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            //{
            //    tbFolioFiscal.Text = "";
            //}

            prov = res.getResult();
            idProveedor = prov.idProveedor;
            //idDatosFacturacion = prov.idDatosFacturacion;

            //if (tipo.Equals("nombre"))
            //{
            //    tbClave.Text = prov.clave;
            //}
            //else if (tipo.Equals("clave"))
            //{
            //    tbNombreProveedor.Text = prov.nombre;
            //}
            //else
            //{
                txtProveedor.Text = prov.clave+" - "+prov.nombre;
                //tbNombreProveedor.Text = prov.nombre;
            //}

            //proveedorErrores.SetError(tbClave, "");
            //proveedorErrores.SetError(tbNombreProveedor, "");
            //ctlDetalle.establecerIdProveedor(prov.idProveedor);
        }
    }
}