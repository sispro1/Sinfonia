using Core.Auxiliares;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Loader;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFGasto : WindowsFormMonitoreable
    {
        ControlAutorizacionesIU control;
        WFLoader loader;
        ICajaRepositorio iCaja;
        IGuardarMovimientoCaja iMovimiento;
        public delegate void delegadoGasto(String folio);
        public event delegadoGasto folioGuardado;
        IMovimientoCajaConcepto iConcepto;
        EsquemaMovimientoCajaTipo tipo;
        Caja caja;
        Sucursal sucursal;
        ISucursal iSucursal;
        public WFGasto(ICajaRepositorio iCaja, IGuardarMovimientoCaja iMovimiento, IMovimientoCajaConcepto iConcepto, ISucursal iSucursal)
        {
            InitializeComponent();
            this.iCaja = iCaja;
            this.iMovimiento = iMovimiento;
            this.iConcepto = iConcepto;
            this.tipo = EsquemaMovimientoCajaTipo.Gasto;
            this.iSucursal = iSucursal;
        }

        private void WFGasto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                //Aceptar
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void WFGasto_Load(object sender, EventArgs e)
        {
            cargarCaja();
            cargarSucursal();
            llenarTipoGasto();
        }

        private void cargarCaja()
        {
            Result<Caja> res = iCaja.consultarPorId(Sesion.usuario.idCaja);
            if (res.isSuccess())
            {
                caja = res.getResult();

                lbCaja.Text = caja.noCaja.ToString();
                lbNombre.Text = caja.nombre;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void llenarTipoGasto()
        {
            Result<List<MovimientoCajaConcepto>> res = iConcepto.consultaPorTipo((int)tipo);
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                foreach (var concepto in res.getResult())
                {
                    combo.Add(concepto.id_movimiento_caja_concepto, concepto.nombre);
                }

                cbTipo.DataSource = new BindingSource(combo, null);
                cbTipo.DisplayMember = "Value";
                cbTipo.ValueMember = "Key";
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            bool valido = validarFormulario();

            if (valido)
            {
                loader = new WFLoader(tbAutorizacion.Text,Convert.ToDecimal(tbMonto.Text));
                loader.codigoVerificado += checarRespuesta;
                loader.Show();             
            }
        }
        private void checarRespuesta(string s)
        {
            //if (s.Equals(Errores.SIN_INTERNET)) {
            //    loader.Close();
            //    control = new ControlAutorizacionesIU(EsquemaModulos.gastos, EsquemaPermisos.alta, "Gasto alta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            //    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardarSinInternet);
            //    control.verificaAutorizacion();
            //}
            
            /*else*/ if (s.Contains("Código Valido")) {
                loader.Close();
                    Core.Modelos.MovimientoCaja mov = crearMovimientoCaja(s);

                string[] resp = s.Split('|');

                Result<Tuple<int, string>> res = iMovimiento.guardarGasto(mov, new List<MovimientoDesgloce>(), iCaja, null, null);
                    if (res.isSuccess())
                    {
                        string st = res.getResult().Item2.ToString();
                        folioGuardado(st);
                        imprimirAjuste(st, mov, resp[3].ToString());
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                  
            }
            else 
            {
                loader.Close();
                MessageBox.Show(s, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void guardarSinInternet(bool autorizado) {
            if (autorizado)
            {
                Core.Modelos.MovimientoCaja mov = crearMovimientoCaja("");
                Result<Tuple<int, string>> res = iMovimiento.guardarGasto(mov, new List<MovimientoDesgloce>(), iCaja, null, null);
                if (res.isSuccess())
                {
                    string st = res.getResult().Item2.ToString();
                    folioGuardado(st);
                    imprimirAjuste(st, mov,"");
                    this.Close();
                }
                else
                {
                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                this.Close();
                MessageBox.Show("Accion no autorizada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }   
        }
        private void tbMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esDecimalPositivo(texto, false, 0, 0) || Char.IsControl(e.KeyChar))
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
                e.Handled = false;
            else
                e.Handled = true;
        }

        private bool validarFormulario()
        {
            bool valido = true;
            //if (cbTipo.SelectedIndex == 0)
            //{
            //    errorGastos.SetError(cbTipo, Errores.ELEGIR_OPCION);
            //    valido = false;
            //}

            if (string.IsNullOrWhiteSpace(tbAutorizacion.Text))
            {
                errorGastos.SetError(tbAutorizacion, Errores.NO_VACIO);
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(tbMonto.Text))
            {
                errorGastos.SetError(tbMonto, Errores.NO_VACIO);
                valido = false;
            }

            return valido;
        }

        private void tbObservaciones_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumericoConEspacioYComa(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTipo.SelectedIndex != 0)
            {
                errorGastos.SetError(cbTipo, "");
            }
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorGastos.SetError(tb,"");
            }
        }

        private void tbAutorizacion_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    if (!string.IsNullOrWhiteSpace(tbAutorizacion.Text))
            //    {
            //        loader = new WFLoader(tbAutorizacion.Text);
            //        loader.codigoVerificado += checarRespuestaVerificacion;
            //        loader.Show();
            //    }
            //    else
            //    {
            //        MessageBox.Show(Errores.NO_VACIO, "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    }
            //}
        }
        private void checarRespuestaVerificacion(string s)
        {
            MessageBox.Show(s, "Holis", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private Core.Modelos.MovimientoCaja crearMovimientoCaja( string res)
        {
            string[] resp = res.Split('|');

            //mov.idMovimientoCajaConcepto(resp[1]);

            int idSucursal = Sesion.usuario.idSucursal;
            int idCaja = Sesion.usuario.idCaja;
            int idMovimientoCajaTipo = (int)EsquemaMovimientoCajaTipo.Gasto;
            int idMovimientoCajaConcepto = Convert.ToInt32(resp[1]);
             
            //int idMovimientoCajaConcepto = ((KeyValuePair<int, String>)cbTipo.SelectedItem).Key;
            Decimal importeTotal = Convert.ToDecimal(tbMonto.Text) * -1;
            String folio = "Folio13";//iFoliador.GetNextFolio();
            int idUsuarioLogueado = Sesion.usuario.idUsuario;
            int idUsuarioAutorizo = Sesion.usuario.idUsuario;
            String observaciones = tbObservaciones.Text;
            String referencia = tbAutorizacion.Text;
            //if (string.IsNullOrWhiteSpace(tbObservaciones.Text))
            //{
            //    observaciones = tbObservaciones.Text;
            //}
            observaciones = resp[6];

            Core.Modelos.MovimientoCaja mov = new Core.Modelos.MovimientoCaja(idSucursal, idCaja, 1, idMovimientoCajaTipo, idMovimientoCajaConcepto, importeTotal, false, folio, idUsuarioLogueado, idUsuarioAutorizo, observaciones);

            mov.setReferencia(referencia);
            mov.setAutorizacion(resp[2]);
            mov.setCorporativo(resp[4]);
            mov.setDeducible(resp[5]);
            return mov;
        }

        private void tbAutorizacion_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void imprimirAjuste(String folio, Core.Modelos.MovimientoCaja movimiento,string nombreMov)
        {
            GenerarPDF generar = new GenerarPDF();
            FormatoAjuste formato = crearFormatoAjuste(folio, movimiento,nombreMov);
            String archivo = generar.generarFormato(formato);

            ControlImpresion impresion = new ControlImpresion(movimiento.folio, archivo, "Gasto: " + formato.descripcion, formato.modulo, true, true);
            impresion.imprimirDefault();
        }

        private FormatoAjuste crearFormatoAjuste(String folio, Core.Modelos.MovimientoCaja movimiento,string nombreMov)
        {
            FormatoAjuste formato = new FormatoAjuste();

            formato.modulo = EsquemaModulos.gastos;
            formato.tipoMov = movimiento.idMovimientoCajaTipo;
            formato.concepto = movimiento.idMovimientoCajaConcepto;
            formato.sucursal = sucursal.Nombre;
            formato.cajero = caja.nombre;
            formato.fecha = DateTime.Now;
            formato.caja = caja.noCaja;
            formato.autorizo = Sesion.usuario.nombreUsuario;//obtener supervisor
            formato.folio = folio;
            //formato.descripcion = ((KeyValuePair<int, String>)cbTipo.SelectedItem).Value;
            formato.descripcion = nombreMov;
            formato.total = movimiento.importeTotal < 0 ? movimiento.importeTotal * -1 : movimiento.importeTotal;
            formato.observaciones = movimiento.observaciones;

            return formato;
        }

        private bool validarAutorizacion()
        {
            bool respuesta = false;
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.gastos, EsquemaPermisos.alta, "Autorización de Gastos");
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                respuesta = autorizacion;
            });
            control.verificaAutorizacion();

            return respuesta;
        }


    }
}
