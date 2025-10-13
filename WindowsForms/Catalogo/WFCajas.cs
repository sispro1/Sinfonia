using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFCajas : WindowsFormMonitoreable
    {
        bool editar;
        ICajaRepositorio iCaja;
        IAlmacenABC iAlmacen;
        ISucursal iSucursal;
        ICatalogosEstaticos iCatalogo;
        IVariablesConfiguracion iVariables;
        Sucursal s;
        List<Almacen> almacenes;
        List<TipoCaja> tipos;
        private Dictionary<int, String> comboAlmacen;
        private Almacen[] almacenesArray;
        public bool errorCargar = false;
        private string mensajeErrorCatalogos;

        public WFCajas(ICajaRepositorio iCaja,ISucursal iSucursal,IAlmacenABC iAlmacen, ICatalogosEstaticos iCatalogo, IVariablesConfiguracion iVariables)
        {
            InitializeComponent();
            editar = false;
            this.iCaja = iCaja;
            this.iAlmacen = iAlmacen;
            this.iSucursal = iSucursal;
            this.iCatalogo = iCatalogo;
            this.iVariables = iVariables;
            obtenerSucursal();
            if (errorCargar)
                MessageBox.Show(mensajeErrorCatalogos, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public Caja crearCaja()
        {
            int idSuc = s.IdSucursal;
            int idTipo = ((KeyValuePair<int,String>)cbTipo.SelectedItem).Key;
            //int idAlmacen = ((KeyValuePair<int, String>)cbAlmacen.SelectedItem).Key;
            int idAlmacen = Convert.ToInt32(cbAlmacen.SelectedValue);
            int noCaja = Convert.ToInt16(tbNoCaja.Text);
            String nombreCaja = tbNombreCaja.Text.Trim();
            bool puntoVenta = chkPuntoVenta.Checked;
            bool activo = chkActivo.Checked;
            String errorMessage = "";

            if (idSuc == 0)
                errorMessage += "Elija Sucursal\n";
            if (idAlmacen == 0)
                errorMessage += "Elija Almacen\n";
            if (idTipo == 0)
                errorMessage += "Elija Tipo\n";
            if (noCaja == 0)
                errorMessage += "Ingrese numero de caja\n";
            if (string.IsNullOrWhiteSpace(nombreCaja)) 
                errorMessage += "Ingrese nombre de caja";

            Caja c = new Caja(idSuc,idTipo,idAlmacen,noCaja,nombreCaja,puntoVenta,activo);

            return c;
        }

        private void obtenerSucursal()
        {
            Result<Sucursal> res = iSucursal.consultarPorId(Sesion.usuario.idSucursal);
            if (res.isSuccess())
            {
                s = res.getResult();
                if (s != null)
                {
                    lblSucursal.Text = s.Nombre;
                    llenarAlmacenes();
                    llenarTipoCaja();
                }
                else
                {
                    MessageBox.Show(Errores.NO_EXISTE.Replace(":catalogo", "Sucursal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            else
            {
                mensajeErrorCatalogos = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Sucursal") + "\n";
                errorCargar = true;
            }
        }

        private void llenarTipoCaja()
        {
            Result<List<TipoCaja>> res = iCatalogo.consultarCatalogoTipodeCaja();
            if (res.isSuccess())
            {
                tipos = res.getResult();
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- Seleccione --");
                foreach (var tipo in tipos)
                {
                    combo.Add(tipo.idTipoCaja, tipo.nombre);
                }
                cbTipo.DataSource = new BindingSource(combo, null);
                cbTipo.DisplayMember = "Value";
                cbTipo.ValueMember = "Key";
                this.cbTipo.SelectedIndexChanged += cbTipo_SelectedIndexChanged;
            }
            else
            {
                mensajeErrorCatalogos += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Tipos de Caja") + "\n";
                errorCargar = true;
            }
          
        }

        private void llenarAlmacenes()
        {
            Result<List<Almacen>> res = iAlmacen.consultarPorSucursal(s.IdSucursal);
            if (res.isSuccess())
            {
                almacenes = res.getResult();
                almacenes.Insert(0, new Almacen(0, "-- Seleccione --"));
                almacenesArray = new Almacen[almacenes.Count];
                almacenes.CopyTo(almacenesArray);
                cbAlmacen.DataSource = almacenes;
                cbAlmacen.DisplayMember = "Nombre";
                cbAlmacen.ValueMember = "IdAlmacen";
                this.cbAlmacen.SelectedIndexChanged += cbAlmacen_SelectedIndexChanged;
            }
            else
            {
                mensajeErrorCatalogos += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Almacén") + "\n";
                errorCargar = true;
            }
        }

        public void pintarCaja(Caja c)
        {
            cbTipo.SelectedItem = c.idTipoCaja;
            cbAlmacen.SelectedItem = c.idAlmacen;
            chkActivo.Checked = c.activo;
            chkPuntoVenta.Checked = c.enUsoPV;
            tbNoCaja.Text = c.noCaja.ToString();
            tbNoCaja.Enabled = false;
            tbNombreCaja.Text = c.nombre;
            lblUltimoAcceso.Text = c.ultimoAcceso == null ? "00/00/0000 00:00" : c.ultimoAcceso.ToString();
            lblTicket.Text = c.folioTicketActual;
            lblFactura.Text = c.folioFacturaActual;
            lblCorte.Text = c.folioCorteActual;
            lblRetiro.Text = c.folioRetiroActual;
            lblGastos.Text = c.folioGastosActual;
            lblCompras.Text = c.folioCompraActual;
            lblCotizaciones.Text = c.folioCotizacionActual;
            lblConsumo.Text = c.folioConsumoInternoActual;
            lblDevCliente.Text = c.folioDevolucionClienteActual;
            lblDevProveedor.Text = c.folioDevolucionProveedorActual;
            lblTransAlmEntrada.Text = c.folioTransfAlmacenEntradaActual;
            lblTransAlmSalida.Text = c.folioTransfAlmacenSalidaActual;
            lblTransSucEntrada.Text = c.folioTransfSucEntradaActual;
            lblTransSucSalida.Text = c.folioTransfSucSalidaActual;
            lblAjusteEntrada.Text = c.folioAjusteEntradaActual;
            lblAjusteSalida.Text = c.folioAjusteSalidaActual;
            editar = true;
            btnGuardar.Text = "Actualizar";
            chkActivo.Enabled = true;
            cbTipo.SelectedValue = c.idTipoCaja;
            cbTipo.Enabled = false;
            cbAlmacen.SelectedValue = c.idAlmacen;
            cbAlmacen.Enabled = !(cbTipo.SelectedIndex == 3);
        }

        public void mostrarID(string ID)//ID es el id del elemento que el usuario seleccione, en esta funcion realizarían la busqueda por ID de sus interfaces
        {
            Result<Caja> res = iCaja.consultarPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                pintarCaja(res.getResult());
            }
            else
            {
                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guardar(bool autorizado)
        {
            if (autorizado)
            {
                Caja c = crearCaja();
                Result<int> res = null;
                if (editar)
                {
                    res = iCaja.actualizar(c);
                    if (res.isSuccess())
                    {
                        //pintarCaja(c);
                        limpiar();
                        MessageBox.Show("Actualización exitosa.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    res = iCaja.guardar(c);
                    if (res.isSuccess())
                    {
                        //pintarCaja(c);
                        crearConfiguracion(res.getResult(),c.idSucursal);
                        limpiar();
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Crear las variables de configuracion correspondientes a la caja creada
        /// </summary>
        /// <param name="idCaja"></param>
        /// <param name="idSucursal"></param>
        private void crearConfiguracion(int idCaja, int idSucursal)
        {
            Result<int> res = iVariables.crearVariablesConfiguracion(idCaja, idSucursal);
            if (!res.isSuccess())
            {
                MessageBox.Show(Errores.VARIABLES_CONFIGURACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiar()
        {            
            editar = false;
            cbTipo.SelectedIndex = 0;
            cbTipo.Enabled = true;
            cbAlmacen.SelectedIndex = 0;
            cbAlmacen.Enabled = true;
            tbNoCaja.Text = "";
            tbNoCaja.Enabled = true;
            tbNombreCaja.Text = "";
            tbNombreCaja.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            cbTipo.Focus();
            errorCaja.SetError(cbTipo, "");
            errorCaja.SetError(cbAlmacen, "");
            errorCaja.SetError(tbNoCaja, "");
            errorCaja.SetError(tbNombreCaja, "");
            lblUltimoAcceso.Text = "00/00/00 00:00";
            chkPuntoVenta.Checked = false;
            lblTicket.Text = "0";
            lblFactura.Text = "0";
            lblCorte.Text = "0";
            lblRetiro.Text = "0";
            lblCotizaciones.Text = "0";
            lblCompras.Text = "0";
            lblGastos.Text = "0";
            lblDevCliente.Text = "0";
            lblDevProveedor.Text = "0";
            lblAjusteEntrada.Text = "0";
            lblAjusteSalida.Text = "0";
            lblTransSucEntrada.Text = "0";
            lblTransSucSalida.Text = "0";
            lblTransAlmEntrada.Text = "0";
            lblTransAlmSalida.Text = "0";
            lblConsumo.Text = "0";
            btnGuardar.Text = "Guardar";
        }

        private void busquedaPorNoCaja(){
            int noCaja;
            if (int.TryParse(tbNoCaja.Text, out noCaja))
            {
                Result<Caja> res = iCaja.consultarPorNoCaja(noCaja, Sesion.usuario.idSucursal);
                if (res.isSuccess())
                {
                    Caja c = res.getResult();
                    pintarCaja(c);
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void busquedaPorNombreCaja() {
            Result<Caja> res = iCaja.consultarPorNombre(tbNombreCaja.Text, Sesion.usuario.idSucursal);
            if (res.isSuccess())
            {
                Caja c = res.getResult();
                pintarCaja(c);
            }
            else
            {
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        /************************EVENTOS************************/

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.caja, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.caja, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (cbTipo.SelectedIndex == 0)
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Tipo") + "\n";
                errorCaja.SetError(cbTipo, Errores.ELEGIR_OPCION);
            }
            if (cbAlmacen.SelectedIndex == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Almacén") + "\n";
                errorCaja.SetError(cbAlmacen, Errores.ELEGIR_OPCION);
            }
            if (string.IsNullOrWhiteSpace(tbNoCaja.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Número Caja") + "\n";
                errorCaja.SetError(tbNoCaja, Errores.NO_VACIO);
            }
            else
            {
                int noCaja;
                if (int.TryParse(tbNoCaja.Text, out noCaja))
                {
                    if (noCaja < 1)
                    {
                        alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Número Caja") + "\n";
                        errorCaja.SetError(tbNoCaja, Errores.SOLO_ENTERO_POSITIVO);
                    }
                }
                else
                {
                    alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Número Caja") + "\n";
                    errorCaja.SetError(tbNoCaja, Errores.SOLO_ENTERO_POSITIVO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbNombreCaja.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Caja") + "\n";
                errorCaja.SetError(tbNombreCaja, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbNombreCaja.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Caja") + "\n";
                    errorCaja.SetError(tbNombreCaja, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                return true;
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void fldNoCaja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                busquedaPorNoCaja();
            }
            else if(e.Control && e.KeyCode == Keys.B)
            {                
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                        new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                        EsquemaBusquedaAvanzada.Cajas, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                        tbNoCaja.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
        
            }
        }

        private void fldNombreCaja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                busquedaPorNombreCaja();
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                        new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                        EsquemaBusquedaAvanzada.Cajas, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                        tbNombreCaja.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana

            }
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cbTipo.SelectedIndex;
            if (index == 0)
            {
                errorCaja.SetError(cbTipo, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorCaja.SetError(cbTipo, "");

                if (index == 2 || index == 3)
                {
                    List<Almacen> lstAlmacenesCompra = almacenesArray.ToList<Almacen>();
                    foreach (Almacen almacen in almacenesArray)
                    {
                        if (!almacen.EsMayoreo)
                        {
                            if (almacen.IdAlmacen != 0)
                            {
                                lstAlmacenesCompra.Remove(almacen);
                            }
                        }
                    }
                    cbAlmacen.DataSource = new BindingSource(lstAlmacenesCompra, null);
                }
                else if (index == 4)
                {
                    List<Almacen> lstAlmacenesVenta = almacenesArray.ToList<Almacen>();
                    foreach (Almacen almacen in almacenesArray)
                    {
                        if (almacen.EsMayoreo)
                        {
                            lstAlmacenesVenta.Remove(almacen);
                        }
                    }
                    cbAlmacen.DataSource = new BindingSource(lstAlmacenesVenta, null);
                }
                else
                {
                    cbAlmacen.DataSource = new BindingSource(almacenes, null);
                }
            }
        }

        private void filtrarDigitos(object sender, KeyPressEventArgs e) { 
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }

        private void validarCampo(object sender, System.EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (String.IsNullOrWhiteSpace(tb.Text))
                    errorCaja.SetError(tb, Errores.NO_VACIO);
                else{
                    errorCaja.SetError(tb, "");
                    if (sender == tbNoCaja)
                        busquedaPorNoCaja();
                    if (sender == tbNombreCaja)
                        busquedaPorNombreCaja();
                }
                    
            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if (cb.SelectedIndex == 0)
                    errorCaja.SetError(cb, Errores.NO_VACIO);
                else
                    errorCaja.SetError(cb, "");
            }
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
                cerrar();
            if (e.Control && e.KeyCode == Keys.G)
                btnGuardar_Click(sender, e);
            if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void cbAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbAlmacen.SelectedIndex == 0)
            {
                errorCaja.SetError(cbAlmacen, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorCaja.SetError(cbAlmacen, "");
            }
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorCaja.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorCaja.SetError(tb, "");
            }
        }

        private void tbNombreCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }
    }

}
