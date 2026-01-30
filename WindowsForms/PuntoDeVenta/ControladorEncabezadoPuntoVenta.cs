using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorEncabezadoPuntoVenta
    {
        public delegate void delegadoVacio();
        public event delegadoVacio clienteCambiado;
        public delegate void delegadoInt(int idAlmacen);
        public event delegadoInt almacenCambiado;

        EsquemaTipoVenta movimiento;
        IAlmacenABC iAlmacen;
        ICliente iCliente;
        IDatosFacturacion iDatosFacturacion;
        IUsuario iU;
        ICajaRepositorio iCR;
        TextBox tbRZCliente;
        ComboBox cmbVendedor;
        int sucursal;
        int idCliente;
        int idVendedor;
        ComboBox cmbAlmacen;
        TextBox  tbRFCCliente;
        ErrorProvider errorProvider1;
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;
        Cliente clienteActual = null;
        public bool errorCargar = false;
        public string mensajeError = "";

        public ControladorEncabezadoPuntoVenta(EsquemaTipoVenta _movimiento, IAlmacenABC _almacen, ComboBox _cmbAlmacen, int _sucursal, TextBox _tbRFCCliente, ICliente _iCliente, IDatosFacturacion _iDatosFacturacion, TextBox _tbRZCliente, ErrorProvider _errorProvider1, WFBusquedaAvanzadaCatalogos _busquedaAvanzada, DAOBusquedaAvanzadaCatalogos _daoBusquedaAvanzada, IUsuario _iU, ComboBox _cmbVendedor, ICajaRepositorio _iCR)
        {
            this.iU = _iU;
            this.cmbVendedor = _cmbVendedor;
            this.busquedaAvanzada = _busquedaAvanzada;
            this.daoBusquedaAvanzada = _daoBusquedaAvanzada;
            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
            this.errorProvider1 = _errorProvider1;
            this.iCliente = _iCliente;
            this.iDatosFacturacion = _iDatosFacturacion;
            this.tbRFCCliente = _tbRFCCliente;
            this.tbRFCCliente.KeyPress += new KeyPressEventHandler(this.tbRFC_Press);
            this.tbRFCCliente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
            this.tbRFCCliente.Leave += new System.EventHandler(this.verificarCampoLeave);
            this.tbRZCliente = _tbRZCliente;
            this.tbRZCliente.KeyPress += new KeyPressEventHandler(this.tbRazonSocial_Press);
            this.tbRZCliente.KeyDown += new System.Windows.Forms.KeyEventHandler(this.abrirBusquedaAvanzada);
            this.tbRZCliente.Leave += new System.EventHandler(this.verificarCampoLeave);
            this.iAlmacen = _almacen;
            this.sucursal = _sucursal;
            this.movimiento = _movimiento;
            this.cmbAlmacen = _cmbAlmacen;
            this.iCR = _iCR;
        }
        /// <summary>
        /// Cuando se cambie el almacén se avisa al controlador principal con un delegado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void cmbAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        { almacenCambiado(((Almacen)cmbAlmacen.SelectedItem).IdAlmacen); }
        public void cargarVendedor() {
           if (movimiento.Equals(EsquemaTipoVenta.Cotizacion))
           {
                Result<List<Usuario>> res;
                res = iU.consultarPorPerfil(8);//Antes estaba el usuario 8 pero por algún motivo 
                if (res.isSuccess())
                {
                    List<Usuario> usuario = res.getResult();
                    usuario.Insert(0,new Usuario(0, "--Seleccione--"));
                    cmbVendedor.DataSource = usuario;
                    cmbVendedor.DisplayMember = "nombre";
                    cmbVendedor.ValueMember = "idUsuario";
                    cmbVendedor.Enabled = true;
                }
                else
                {
                    mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Vendedor") + "\n";
                    errorCargar = true;
                }
            }
            else
            {
                Result<Usuario> res1;
                res1 = iU.consultarPorId(Sesion.usuario.idUsuario);
                if (res1.isSuccess())
                {
                    Usuario usuario = res1.getResult();
                    List<Usuario> listaUValidos = new List<Usuario>();
                    listaUValidos.Add(new Usuario(0, "--Seleccione--"));
                    listaUValidos.Add(usuario);
                    cmbVendedor.DataSource = listaUValidos;
                    cmbVendedor.DisplayMember = "nombre";
                    cmbVendedor.ValueMember = "idUsuario";
                    int x = Sesion.usuario.idUsuario;
                    cmbVendedor.Enabled = false;
                    cmbVendedor.SelectedValue = x;
                }
                else
                {
                    mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Usuario") + "\n";
                    errorCargar = true;
                }
            }

           
        }
        public void establecerMovimiento(EsquemaTipoVenta tipoVenta) {
            this.movimiento = tipoVenta;
        }
        public int cargarAlmacen()
        {
            int idAlmacen = 0;
            if (movimiento == EsquemaTipoVenta.VentaSuper)
            {

                if (Sesion.usuario.idSucursal != 3)
                {


                    // Result<List<Almacen>> res = iAlmacen.consultarPorSucursal(sucursal);


                    Result<List<Almacen>> res = iAlmacen.consultarPorSucursalTipoCaja(sucursal, Sesion.usuario.idTipoCaja);


                    // Result<Almacen> resu = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                    if (res.isSuccess())
                    {
                        List<Almacen> almacenes = res.getResult();

                        almacenes = (from alm in almacenes
                                     where !alm.Clave.EndsWith("0") && !alm.Clave.EndsWith("7")
                                     select alm).ToList();

                        if (Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7)
                        {
                            foreach (Almacen al in almacenes)
                            {
                                if (!al.EsMayoreo && al.Clave.EndsWith("8"))
                                {
                                    cmbAlmacen.Items.Clear();
                                    cmbAlmacen.Items.Add(al);
                                    cmbAlmacen.DisplayMember = "Nombre";
                                    cmbAlmacen.ValueMember = "IdAlmacen";
                                    cmbAlmacen.SelectedIndex = 0;
                                    idAlmacen = al.IdAlmacen;
                                }
                                else if(!al.Clave.EndsWith("8"))
                                {

                                }
                            }
                        }
                        else
                        {
                            foreach (Almacen al in almacenes)
                            {
                                if (!al.EsMayoreo && !al.Clave.EndsWith("8"))
                                {
                                    cmbAlmacen.Items.Clear();
                                    cmbAlmacen.Items.Add(al);
                                    cmbAlmacen.DisplayMember = "Nombre";
                                    cmbAlmacen.ValueMember = "IdAlmacen";
                                    cmbAlmacen.SelectedIndex = 0;
                                    idAlmacen = al.IdAlmacen;
                                }
                            }

                        }
                    }
                    else
                    {
                        mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                        errorCargar = true;
                    }
                }
                else
                {
                    Result<Almacen> res = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);

                    if (res.isSuccess())
                    {


                        Result<List<Almacen>> resu = iAlmacen.consultarPorSucursalTipoCaja(sucursal, Sesion.usuario.idTipoCaja);


                        // Result<Almacen> resu = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                        
                            List<Almacen> almacenes = resu.getResult();
                        Almacen almacen = res.getResult();
                        almacenes = (from alm in almacenes
                                     where !alm.Clave.EndsWith("0") && !alm.Clave.EndsWith("7")
                                     select alm).ToList();

                        int id_alm = almacen.IdAlmacen == 2 ? 1 : almacen.IdAlmacen == 6 ? 5 : almacen.IdAlmacen == 1 ? 1 : 5;



                        foreach (Almacen al in almacenes)
                        {
                            if (al.IdAlmacen == id_alm)
                            {

                                cmbAlmacen.Items.Clear();
                                cmbAlmacen.Items.Add(al);
                                cmbAlmacen.DisplayMember = "Nombre";
                                cmbAlmacen.ValueMember = "IdAlmacen";
                                cmbAlmacen.SelectedIndex = 0;
                                idAlmacen = al.IdAlmacen;
                                break;
                            }
                        }



                                   





                       




                    }
                    else
                    {
                        mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                        errorCargar = true;
                    }
                }
            }
            else if (movimiento == EsquemaTipoVenta.VentaMayoreo)
            {

                if (Sesion.usuario.idSucursal != 3) { 
                //int caja = Sesion.usuario.idCaja;
                //Result<Caja> c = iCR.consultarPorId(caja);
                //if (c.isSuccess())
                //{
                //    Caja cj = c.getResult();
                //if (cj.idTipoCaja == 1) {
                //Modificar
                Result<List<Almacen>> res = iAlmacen.consultarPorSucursalTipoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idTipoCaja);
                if (res.isSuccess())
                {
                    List<Almacen> almacenes = res.getResult();

                    if (Sesion.usuario.idTipoCaja == 6 || Sesion.usuario.idTipoCaja == 7)
                    {

                        foreach (Almacen al in almacenes)
                        {
                            if (al.EsMayoreo && al.Clave.EndsWith("9"))
                            {
                                cmbAlmacen.Items.Clear();
                                cmbAlmacen.Items.Add(al);
                                cmbAlmacen.DisplayMember = "Nombre";
                                cmbAlmacen.ValueMember = "IdAlmacen";
                                cmbAlmacen.SelectedIndex = 0;
                                idAlmacen = al.IdAlmacen;
                                break;
                            }
                        }
                    }
                    else
                    {
                        foreach (Almacen al in almacenes)
                        {
                            if (al.EsMayoreo && !al.Clave.EndsWith("9"))
                            {
                                cmbAlmacen.Items.Clear();
                                cmbAlmacen.Items.Add(al);
                                cmbAlmacen.DisplayMember = "Nombre";
                                cmbAlmacen.ValueMember = "IdAlmacen";
                                cmbAlmacen.SelectedIndex = 0;
                                idAlmacen = al.IdAlmacen;
                                break;
                            }
                        }
                    }



                }
                else
                {
                    mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                    errorCargar = true;
                }
                //}
                //else
                //{
                //    Result<Almacen> res = iAlmacen.consultarPorCaja(caja);
                //    if (res.isSuccess())
                //    {
                //        Almacen almacenes = res.getResult();
                //        if (almacenes.EsMayoreo)
                //        {
                //            cmbAlmacen.Items.Clear();
                //            cmbAlmacen.Items.Add(almacenes);
                //            cmbAlmacen.DisplayMember = "Nombre";
                //            cmbAlmacen.ValueMember = "IdAlmacen";
                //            cmbAlmacen.SelectedIndex = 0;
                //            idAlmacen = almacenes.IdAlmacen;
                //        }
                //        else
                //        {
                //            mensajeError += Errores.CAJA_NO_ALMACEN;
                //            errorCargar = true;
                //        }
                //    }
                //    else
                //    {
                //        mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                //        errorCargar = true;
                //    }
                //}
                //}

            }
                else
                {
                    Result<List<Almacen>> res = iAlmacen.consultarPorSucursalTipoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idTipoCaja);
                    if (res.isSuccess())
                    {

                        List<Almacen> almacenes = res.getResult();

                        Result<Almacen> resu = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                       
                       
                            Almacen almacen = resu.getResult();

                        int id_alm = almacen.IdAlmacen == 1 ? 2 : almacen.IdAlmacen == 1?  6 : almacen.IdAlmacen == 2?2:6;



                            foreach (Almacen al in almacenes)
                            {
                                if (al.IdAlmacen==id_alm)
                                {
                                    cmbAlmacen.Items.Clear();
                                    cmbAlmacen.Items.Add(al);
                                    cmbAlmacen.DisplayMember = "Nombre";
                                    cmbAlmacen.ValueMember = "IdAlmacen";
                                    cmbAlmacen.SelectedIndex = 0;
                                    idAlmacen = al.IdAlmacen;
                                    break;
                                }
                            }
                        



                    }
                    else
                    {
                        mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                        errorCargar = true;
                    }

                }
            }
            else if (movimiento == EsquemaTipoVenta.Cotizacion)
            {
                Result<List<Almacen>> res = iAlmacen.consultarPorSucursal(sucursal);
                if (res.isSuccess())
                {
                    cmbAlmacen.Items.Clear();
                    cmbAlmacen.Items.Add(new Almacen(0, "-- Seleccione --"));
                    List<Almacen> almacenes = res.getResult();
                    foreach (Almacen al in almacenes)
                    {
                        if (al.EsMayoreo)
                        {
                            cmbAlmacen.Items.Add(al);
                            cmbAlmacen.DisplayMember = "Nombre";
                            cmbAlmacen.ValueMember = "IdAlmacen";
                            //idAlmacen = al.IdAlmacen;
                        }
                    }
                    Result<Almacen> resAlm = iAlmacen.consultarPorCaja(Sesion.usuario.idCaja);
                    if (resAlm.isSuccess())
                    {
                        int indice = almacenes.FindIndex(alm => alm.IdAlmacen == resAlm.getResult().IdAlmacen);
                        cmbAlmacen.SelectedValue = indice;
                        if (indice > 0)
                            idAlmacen = resAlm.getResult().IdAlmacen;
                    }
                    else
                    {
                        mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                        errorCargar = true;
                    }
                }
                else
                {
                    mensajeError += Errores.NO_EXISTE.Replace(":catalogo", "Almacén") + "\n";
                    errorCargar = true;
                }
            }
            cmbAlmacen.SelectedIndexChanged += cmbAlmacen_SelectedIndexChanged;
            return idAlmacen;
        }
        private void tbRFC_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaRFC();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void busquedaRFC()
        {
            string clave = tbRFCCliente.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(clave))
            {
                errorProvider1.SetError(tbRFCCliente, Errores.NO_VACIO);
            }
            else
            {
                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRFC(clave);
                if (resultP.isSuccess())
                {
                    DatosFacturacion datosFac = resultP.getResult();
                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        Cliente cliente = resultD.getResult();
                        cargarInformacion(cliente, datosFac);
                    }
                    else
                    {
                        Error error = resultD.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Error error = resultP.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.CLIENTE_NO_EXISTE.Replace(":cliente", tbRFCCliente.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    tbRZCliente.Text = "";
                    tbRFCCliente.Text = "";
                }
            }
        }
        private void tbRazonSocial_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaRazonSocial();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }
        private void busquedaRazonSocial()
        {
            string razonSocial = tbRZCliente.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(razonSocial))
            {
                errorProvider1.SetError(tbRZCliente, Errores.NO_VACIO);
            }
            else
            {
                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRazonSocial(razonSocial);
                if (resultP.isSuccess())
                {
                    DatosFacturacion datosFac = resultP.getResult();
                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        Cliente cliente = resultD.getResult();
                        cargarInformacion(cliente, datosFac);
                    }
                    else
                    {
                        Error error = resultD.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Error error = resultP.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else {
                        MessageBox.Show(Errores.RAZON_SOCIAL_CLIENTE_NO_EXISTE.Replace(":clienteRZ", tbRZCliente.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    tbRZCliente.Text = "";
                    tbRFCCliente.Text = "";
                }
            }
        }
        public void cargarInformacion(Cliente cliente, DatosFacturacion datosFacturacion)
        {
            tbRFCCliente.Text = datosFacturacion.rfc;
            tbRZCliente.Text = datosFacturacion.razonSocial;
            clienteActual = cliente;
            clienteCambiado();
        }
        private void abrirBusquedaAvanzada(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string texto = ((TextBox)sender).Text.Trim().ToUpper();
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Cliente, texto);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                busquedaAvanzada.ShowDialog();
            }
        }
        public void consultarPorID(string idFactIdCliente)
        {
            int idFacturacion = Convert.ToInt32((idFactIdCliente.Split(','))[0]);
            Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorId(idFacturacion);
            if (resultP.isSuccess())
            {
                DatosFacturacion datosFac = resultP.getResult();
                Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                if (resultD.isSuccess())
                {
                    Cliente cliente = resultD.getResult();
                    cargarInformacion(cliente, datosFac);
                }
            }
        }
        private void verificarCampoLeave(object sender, System.EventArgs e)
        {
            if (sender == tbRFCCliente)
            {
                string rfc = ((TextBox)sender).Text.Trim();
                if (rfc.Length >= 13)
                    busquedaRFC();
            }
            if (sender == tbRZCliente)
                busquedaRazonSocial();
        }
        public Cliente obtenerClienteActual()
        {
            return clienteActual;
        }
        public void limpiarEncabezado()
        {
            tbRZCliente.Text = "";
            tbRFCCliente.Text = "";
            clienteActual = null;
            cargarVendedor();
            cargarAlmacen();
        }
        /// <summary>
        /// Obtener id del vendedor seleccionado.
        /// Si no hay vendedor, seleccionado id es igual a 0.
        /// </summary>
        /// <returns></returns>
        public int obtenerIdVendedor()
        { return (int)cmbVendedor.SelectedValue; }
    }
}
