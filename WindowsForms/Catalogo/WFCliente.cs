//using Core.Auxiliares;
//using Core.Interfaces.Repositorio;
//using Core.Modelos;
//using Repositorio.Catalogo;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Diagnostics;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Text.RegularExpressions;
//using System.Windows.Forms;
//using WindowsForms.Auxiliares;

//namespace WindowsForms.Catalogo
//{
//    public partial class WFCliente : WindowsFormMonitoreable
//    {
//        public ICliente iCliente;
//        public IDatosFacturacion iDatosFacturacion;
//        public ICatalogosEstaticos iCatalogosEstaticos;
//        public IFormaDePagoRepositorio iFormaDePago;
//        private bool cpValido;
//        private int idCP;
//        private bool editar;
//        private int idCliente;
//        private bool combosCargados = false;
//        private bool vieneFacturacion = false;
//        Regex Val;
//        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
//        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;
//        public delegate void delegadoClienteGuardado(string idFactCliente);
//        public event delegadoClienteGuardado clienteGuardado;
//        public WFCliente(ICliente iCliente, IDatosFacturacion iDatosFacturacion, ICatalogosEstaticos iCatalogosEstaticos, IFormaDePagoRepositorio iFormaDePago)
//        {
//            InitializeComponent();
//            this.iFormaDePago = iFormaDePago;
//            this.iCliente = iCliente;
//            this.iDatosFacturacion = iDatosFacturacion;
//            this.iCatalogosEstaticos = iCatalogosEstaticos;
//            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
//        }

//        public WFCliente()
//        {
//            InitializeComponent();
//            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
//        }

//        private void cargarCombos(CodigoPostal cp)
//        {
//            //Cargar estados
//            Result<List<Estado>> resultEstado = iCatalogosEstaticos.consultarCatalogoEstado();
//            if (resultEstado.isSuccess())
//            {
//                List<Estado> lstEstados = resultEstado.getResult();
//                cmbEstado.DataSource = lstEstados;
//                cmbEstado.ValueMember = "idEstado";
//                cmbEstado.DisplayMember = "nombre";
//                cmbEstado.SelectedValue = cp.idEstado;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Estados"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            //Cargar localidades
//            int idEstado = (int)cmbEstado.SelectedValue;

//            //Cargar municipios
//            Result<List<Municipio>> resultMunicipio = iCatalogosEstaticos.consultarCatalogoMunicipio(idEstado);
//            if (resultMunicipio.isSuccess())
//            {
//                List<Municipio> lstMunicipios = resultMunicipio.getResult();
//                cmbMunicipio.DataSource = lstMunicipios;
//                cmbMunicipio.ValueMember = "idMunicipio";
//                cmbMunicipio.DisplayMember = "nombre";
//                cmbMunicipio.SelectedValue = cp.idMunicipio;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Localidades"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            //Cargar colonias
//            Result<List<Colonia>> resultColonia = iCatalogosEstaticos.consultarCatalogoColonia(cp.idCP);
//            if (resultColonia.isSuccess())
//            {
//                List<Colonia> lstColonias = resultColonia.getResult();
//                //Nuevo elemento para mostrar -- Seleccione --
//                //lstColonias.Add(new Colonia(0, 0,"-- Selecciones --", ""));
//                lstColonias.Insert(0, new Colonia(0, 0, "-- Seleccione --", ""));
//                cmbColonia.DataSource = lstColonias;
//                cmbColonia.ValueMember = "idColonia";
//                cmbColonia.DisplayMember = "nombre";
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Colonias"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        public void cargarInformacion(Cliente cliente, DatosFacturacion datosFacturacion)
//        {
//            chkActivo.Enabled = true;
//            tbRFC.Text = datosFacturacion.rfc;
//            tbRazonSocial.Text = datosFacturacion.razonSocial;
//            tbNombre.Text = cliente.nombre;

//            tbCalle.Text = datosFacturacion.calle;
//            tbNoExt.Text = datosFacturacion.numExt.ToString();
//            tbNoInt.Text = datosFacturacion.numInt.Equals("0") ? "" : datosFacturacion.numInt;
//            tbCorreoElectronico.Text = datosFacturacion.email;
//            tbDescripcion.Text = cliente.observaciones;
//            chkActivo.Checked = cliente.activo;
//            tbTelefono.Text = cliente.telefono1;
//            idCliente = cliente.idCliente;

//            Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporId(datosFacturacion.idCP);
//            if (resultCP.isSuccess())
//            {
//                CodigoPostal cp = resultCP.getResult();
//                tbCodigoPostal.Text = cp.nombre.Trim();
//                idCP = cp.idCP;
//                cargarCombos(cp);
//                cmbColonia.SelectedValue = datosFacturacion.idColonia;
//                cpValido = true;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }


//            Result<List<Regimenfiscal>> regimenFiscal = iCatalogosEstaticos.consultarCatalogoRegimenFiscal();
//            if (regimenFiscal.isSuccess())
//            {
//                List<Regimenfiscal> lstCFDIs = regimenFiscal.getResult();
//                // Elemento Seleccione
//                lstCFDIs.Insert(0, new Regimenfiscal(0, false, "-- Seleccione --", ""));
//                cmbRegimenFiscal.DataSource = lstCFDIs;
//                cmbRegimenFiscal.ValueMember = "idRegimen";
//                cmbRegimenFiscal.DisplayMember = "descripcion";
//                cmbRegimenFiscal.SelectedValue = datosFacturacion.idRegimen;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Regimen's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            cmbCFDI.SelectedValue = datosFacturacion.idUsoCfdi;
//            cmbFormasdePago.SelectedValue = cliente.idFormaPago;
//            editar = true;
//            btnGuardar.Text = "Actualizar";
//        }
//        private void limpiar(bool confirmacion)
//        {
//            if (confirmacion)
//            {
//                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
//                confirmacion = dRes == DialogResult.Yes;
//            }
//            else
//            {
//                confirmacion = true;
//            }

//            if (confirmacion)
//            {
//                chkActivo.Enabled = false;
//                chkActivo.Checked = true;
//                tbTelefono.Text = "";
//                tbNombre.Text = "";
//                tbRFC.Text = "";
//                tbRazonSocial.Text = "";
//                tbCalle.Text = "";
//                tbNoExt.Text = "";
//                tbNoInt.Text = "";
//                tbCodigoPostal.Text = "";
//                tbDescripcion.Text = "";
//                tbCorreoElectronico.Text = "";
//                cmbEstado.SelectedIndex = -1;
//                cmbMunicipio.SelectedIndex = -1;
//                cmbColonia.SelectedIndex = -1;
//                cmbCFDI.SelectedValue = 0;
//                cmbFormasdePago.SelectedValue = 0;
//                editar = false;
//                btnGuardar.Text = "Guardar";
//                tbRFC.Focus();
//                limpiarErrores();
//            }
//        }
//        private void limpiarErrores()
//        {
//            errorCliente.SetError(tbRFC, "");
//            errorCliente.SetError(tbRazonSocial, "");
//            errorCliente.SetError(tbNombre, "");
//            errorCliente.SetError(cmbFormasdePago, "");
//            errorCliente.SetError(cmbCFDI, "");
//            errorCliente.SetError(tbCalle, "");
//            errorCliente.SetError(tbNoExt, "");
//            errorCliente.SetError(tbNoInt, "");
//            errorCliente.SetError(tbCodigoPostal, "");
//            errorCliente.SetError(cmbColonia, "");
//            errorCliente.SetError(tbCorreoElectronico, "");
//            errorCliente.SetError(tbDescripcion, "");
//        }
//        private void guardar()
//        {
//            if (camposValidos())
//            {
//                if (editar)
//                {
//                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cliente, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
//                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
//                    control.verificaAutorizacion();
//                }
//                else
//                {
//                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cliente, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
//                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
//                    control.verificaAutorizacion();
//                }
//            }
//        }
//        private void realizarAccionGuardar(bool tienePermiso)
//        {
//            if (tienePermiso)
//            {
//                //Datos Cliente
//                string nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
//                string telefono = tbTelefono.Text.TrimStart().TrimEnd().ToUpper();
//                string observaciones = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
//                int idFormadePago = (int)cmbFormasdePago.SelectedValue;
//                //Datos Facturación
//                string rfc = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
//                string razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
//                string calle = tbCalle.Text.TrimStart().TrimEnd().ToUpper();
//                String noExt = tbNoExt.Text;
//                String noInt = (string.IsNullOrWhiteSpace(tbNoInt.Text)) ? "0" : tbNoInt.Text;
//                int cp = Convert.ToInt32(tbCodigoPostal.Text);
//                int estado = (int)cmbEstado.SelectedValue;
//                int municipio = (int)cmbMunicipio.SelectedValue;
//                int colonia = (int)cmbColonia.SelectedValue;
//                int usoCFDI = (int)cmbCFDI.SelectedValue;
//                bool activo = chkActivo.Checked;
//                string email = tbCorreoElectronico.Text;
//                int idRegimen= (int)cmbRegimenFiscal.SelectedValue;

//                if (editar)
//                {
//                    Cliente cliente = new Cliente(idCliente, nombre, observaciones, idFormadePago, telefono, activo);
//                    Result<int> result = iCliente.actualizar(cliente);
//                    if (result.isSuccess())
//                    {
//                        int idDatosFacturacion = result.getResult();
//                        DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle, idRegimen);
//                        result = iDatosFacturacion.actualizarPorIdDatosFacturacion(datosFacturacion, idDatosFacturacion);
//                        if (result.isSuccess())
//                        {

//                            cargarInformacion(cliente, datosFacturacion);
//                            MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
//                            enviarIdFactCliente(idDatosFacturacion);
//                            limpiar(false);

//                            //if (vieneFacturacion)
//                            //{
//                            //    SendKeys.Send("^(f)");

//                            //    this.Close();
//                            //}
//                        }
//                        else
//                        {
//                            Error error = result.getError();
//                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                        }
//                    }
//                    else
//                    {
//                        Error error = result.getError();
//                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//                else
//                {
//                    DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle,idRegimen);
//                    Result<int> result = iDatosFacturacion.guardar(datosFacturacion);
//                    if (result.isSuccess())
//                    {
//                        int idDatosFacturacion = result.getResult();
//                        Cliente cliente = new Cliente(nombre, observaciones, idFormadePago, telefono, idDatosFacturacion, true);
//                        result = iCliente.guardar(cliente);
//                        if (result.isSuccess())
//                        {
//                            cargarInformacion(cliente, datosFacturacion);
//                            idCliente = result.getResult();
//                            MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
//                            enviarIdFactCliente(idDatosFacturacion);
//                            limpiar(false);

//                            //if (vieneFacturacion)
//                            //{
//                            //    SendKeys.Send("^(f)");

//                            //    this.Close();
//                            //}
//                        }
//                        else
//                        {
//                            Result<String> resultDelete = iDatosFacturacion.eliminarDatosFacturacion(idDatosFacturacion);
//                            if (resultDelete.isSuccess())
//                            {
//                                String resp = resultDelete.getResult();
//                                if (resp == "OK")
//                                { MessageBox.Show("Ha ocurrido un error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
//                                else
//                                { MessageBox.Show("Los datos de facturación ya se tienen dados de alta en otro "+resp, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);  }
//                            }
//                            else
//                            {
//                                Error error = result.getError();
//                                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            }
//                        }
//                    }
//                    else
//                    {
//                        Error error = result.getError();
//                        MessageBox.Show(error._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//            }
//        }
//        private bool camposValidos() {
//            String alerta = "";
//            bool validos = true;
//            //////////////RFC
//            if (tbRFC.Text.Length < 12)
//            {
//                alerta = Errores.RFC_LONGITUD_NO_VALIDA + "\n";
//                errorCliente.SetError(tbRFC, Errores.RFC_LONGITUD_NO_VALIDA);
//                validos = false;
//            }
//            else {
//                if (!Validador.esAlfanumerico(tbRFC.Text))
//                {
//                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "RFC") + "\n";
//                    errorCliente.SetError(tbRFC, Errores.NO_ALFANUMERICO);
//                    validos = false;
//                }
//            }
//            //////////////Razon Social
//            /*if (string.IsNullOrWhiteSpace(tbRazonSocial.Text))
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
//                errorCliente.SetError(tbRazonSocial, Errores.NO_VACIO);
//                validos = false;
//            }
//            else {
//                if (!Validador.esAlfanumericoConEspacioPunto(tbRazonSocial.Text))
//                {
//                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
//                    errorCliente.SetError(tbRazonSocial, Errores.NO_ALFANUMERICO_CON_ESPACIO);
//                    validos = false;
//                }
//            }*/
//            //////////Nombre
//            /*if (string.IsNullOrWhiteSpace(tbNombre.Text))
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre") + "\n";
//                errorCliente.SetError(tbNombre, Errores.NO_VACIO);
//                validos = false;
//            }
//            else {
//                if (!Validador.esAlfanumericoConEspacio(tbNombre.Text))
//                {
//                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre") + "\n";
//                    errorCliente.SetError(tbNombre, Errores.NO_ALFANUMERICO_CON_ESPACIO);
//                    validos = false;
//                }
//            }*/
//            ////////////Forma de pago
//            if (Convert.ToInt32(cmbFormasdePago.SelectedValue) == 0)
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Forma de Pago") + "\n";
//                errorCliente.SetError(cmbFormasdePago, Errores.NO_VACIO);
//                validos = false;
//            }
//            /////////////CFDI
//            if (Convert.ToInt32(cmbCFDI.SelectedValue) == 0)
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Uso CFDI") + "\n";
//                errorCliente.SetError(cmbCFDI, Errores.NO_VACIO);
//                validos = false;
//            }

//            if (Convert.ToInt32(cmbRegimenFiscal.SelectedValue) == 0)
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Regimen Fiscal") + "\n";
//                errorCliente.SetError(cmbRegimenFiscal, Errores.NO_VACIO);
//                validos = false;
//            }
//            ///////////Calle
//            /*if (string.IsNullOrWhiteSpace(tbCalle.Text))
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Calle") + "\n";
//                errorCliente.SetError(tbCalle, Errores.NO_VACIO);
//                validos = false;
//            }
//            else {
//                if (!Validador.esAlfanumericoConEspacio(tbCalle.Text))
//                {
//                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Calle") + "\n";
//                    errorCliente.SetError(tbCalle, Errores.NO_ALFANUMERICO_CON_ESPACIO);
//                    validos = false;
//                }
//            }*/
//            ////////////No Exterior
//            if (string.IsNullOrWhiteSpace(tbNoExt.Text))
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Número Exterior") + "\n";
//                errorCliente.SetError(tbNoExt, Errores.NO_VACIO);
//                validos = false;
//            }
//            ///////////Codigo Postal
//            if (string.IsNullOrWhiteSpace(tbCodigoPostal.Text))
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Postal") + "\n";
//                errorCliente.SetError(tbCodigoPostal, Errores.NO_VACIO);
//                validos = false;
//            }
//            if (cpValido == false)
//            {
//                alerta += "El Código Postal no es válido \n";
//                errorCliente.SetError(tbCodigoPostal, "Código Postal no válido");
//                validos = false;
//            }
//            ///////////Colonia
//            if (cmbColonia.SelectedIndex == 0)
//            {
//                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Colonia") + "\n";
//                errorCliente.SetError(cmbColonia, Errores.ELEGIR_OPCION);
//                validos = false;
//            }
//            ///////////Telefono
//            if (!string.IsNullOrWhiteSpace(tbTelefono.Text)) {
//                if (tbTelefono.Text.Trim().Length < 8)
//                {
//                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
//                    errorCliente.SetError(tbTelefono, Errores.TELEFONO_NO_VALIDO_LONGITUD);
//                }
//                else { 
//                    Val = new Regex(@"^[0-9()-]{1,20}?$");
//                    if (!Val.IsMatch(tbTelefono.Text)) {
//                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
//                        errorCliente.SetError(tbTelefono,Errores.TELEFONO_NO_VALIDO);
//                    }

//                }
//            }

//            /////////Correo Electrónico
//            if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
//            {
//                Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
//                                            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
//                if (!Val.IsMatch(tbCorreoElectronico.Text))
//                {
//                    errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
//                    alerta += Errores.CORREO_NO_VALIDO + "\n";
//                    validos = false;
//                }
//            }

//            if (!validos)
//            {
//                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            return validos;
//        }
//        private void busquedaRFC() {
//            string clave = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
//            if (string.IsNullOrWhiteSpace(clave))
//            {
//                errorCliente.SetError(tbRFC, Errores.NO_VACIO);
//            }
//            else
//            {
//                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRFC(clave);
//                if (resultP.isSuccess())
//                {
//                    DatosFacturacion datosFac = resultP.getResult();
//                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
//                    if (resultD.isSuccess())
//                    {
//                        Cliente cliente = resultD.getResult();
//                        cargarInformacion(cliente, datosFac);
//                    }
//                    else
//                    {
//                        Error error = resultD.getError();
//                        if (error._message != Errores.SIN_RESULTADOS)
//                        {
//                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                        }
//                    }
//                }
//                else
//                {
//                    Error error = resultP.getError();
//                    if (error._message != Errores.SIN_RESULTADOS)
//                    {
//                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//            }
//        }
//        private void busquedaRazonSocial() {
//            string razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
//            if (string.IsNullOrWhiteSpace(razonSocial))
//            {
//                errorCliente.SetError(tbRazonSocial, Errores.NO_VACIO);
//            }
//            else
//            {
//                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRazonSocial(razonSocial);
//                if (resultP.isSuccess())
//                {
//                    DatosFacturacion datosFac = resultP.getResult();
//                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
//                    if (resultD.isSuccess())
//                    {
//                        Cliente cliente = resultD.getResult();
//                        cargarInformacion(cliente, datosFac);
//                    }
//                    else
//                    {
//                        Error error = resultD.getError();
//                        if (error._message != Errores.SIN_RESULTADOS)
//                        {
//                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                        }
//                    }
//                }
//                else
//                {
//                    Error error = resultP.getError();
//                    if (error._message != Errores.SIN_RESULTADOS)
//                    {
//                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//            }
//        }
//        private void busquedaCodigoPostal() {
//            string codigoPostal = tbCodigoPostal.Text.TrimStart().TrimEnd();
//            if (string.IsNullOrWhiteSpace(codigoPostal))
//            {
//                errorCliente.SetError(tbCodigoPostal, Errores.NO_VACIO);
//            }
//            else
//            {
//                Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporNombre(codigoPostal);
//                if (resultCP.isSuccess())
//                {
//                    CodigoPostal cp = resultCP.getResult();
//                    idCP = cp.idCP;
//                    cargarCombos(cp);
//                    errorCliente.SetError(cmbColonia, "");
//                    cpValido = true;
//                }
//                else
//                {
//                    cpValido = false;
//                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Código Postal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//            }
//        }
//        /********************EVENTOS***********************/
//        private void filtrarDigitos(object sender, KeyPressEventArgs e)
//        {
//            if (Char.IsNumber(e.KeyChar) || Char.IsControl(e.KeyChar))
//            {
//                e.Handled = false;
//            }
//            else
//            {
//                e.Handled = true;
//            }
//        }
//        private void WFCliente_Load(object sender, EventArgs e)
//        {
//            Result<List<CFDI>> resultC = iCatalogosEstaticos.consultarCatalogoCFDI();
//            if (resultC.isSuccess())
//            {
//                List<CFDI> lstCFDIs = resultC.getResult();
//                // Elemento Seleccione
//                lstCFDIs.Insert(0,new CFDI(0, false, "-- Seleccione --", ""));
//                cmbCFDI.DataSource = lstCFDIs;
//                cmbCFDI.ValueMember = "idCFDI";
//                cmbCFDI.DisplayMember = "descripcion";
//                cmbCFDI.SelectedValue = 0;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","CFDI's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            Result<List<FormaDePago>> formaDePago = iFormaDePago.consultarCatalogoCompleto();
//            if (formaDePago.isSuccess())
//            {
//                List<FormaDePago> lstFormadePago = formaDePago.getResult();
//                lstFormadePago.Insert(0,new FormaDePago(0,"-- Seleccione --", false, false, false, false, false, false, false, false, false, 0, "", DateTime.Now, false, false));
//                cmbFormasdePago.DataSource = lstFormadePago;
//                cmbFormasdePago.ValueMember = "id";
//                cmbFormasdePago.DisplayMember = "descripcion";
//                cmbFormasdePago.SelectedValue = 0;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Formas de pago"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            Result<List<Regimenfiscal>> regimenFiscal = iCatalogosEstaticos.consultarCatalogoRegimenFiscal();
//            if (regimenFiscal.isSuccess())
//            {
//                List<Regimenfiscal> lstCFDIs = regimenFiscal.getResult();
//                // Elemento Seleccione
//                lstCFDIs.Insert(0, new Regimenfiscal(0, false, "-- Seleccione --", ""));
//                cmbRegimenFiscal.DataSource = lstCFDIs;
//                cmbRegimenFiscal.ValueMember = "idRegimen";
//                cmbRegimenFiscal.DisplayMember = "descripcion";
//                cmbRegimenFiscal.SelectedValue = 0;
//            }
//            else
//            {
//                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Regimen's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }

//            combosCargados = true;

//            //if(Sesion.usuario.RFC!=null || Sesion.usuario.RFC!="0")
//            //{
//            //    tbRFC.Text=Sesion.usuario.RFC;
//            //    busquedaRFC();
//            //    vieneFacturacion = true;
//            //}
//            //else
//            //{
//            //    vieneFacturacion = false;
//            //}
//        }
//        private void tbCodigoPostal_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
//        {
//            if (e.KeyChar == '\r')
//            {
//                busquedaCodigoPostal();
//            }
//            filtrarDigitos(sender, e);
//        }
//        private void tbRFC_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
//        {
//            if (e.KeyChar == '\r')
//            {
//                busquedaRFC();
//            }
//            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
//            {
//                e.Handled = true;
//            }
//            if (e.KeyChar == 38)
//            {
//                e.Handled = false;
//            }
//        }
//        private void btnLimpiar_Click_1(object sender, EventArgs e)
//        {
//            limpiar(true);
//        }
//        private void btnCerrar_Click(object sender, EventArgs e)
//        {
//            cerrar();
//        }
//        private void cerrar()
//        {
//            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
//            if (dRes == DialogResult.Yes)
//            {
//                this.Close();
//            }
//        }
//        private void btnGuardar_Click(object sender, EventArgs e)
//        {
//            if(camposValidos())
//                guardar();


//        }
//        private void tbRazonSocial_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
//        {
//            /*if (e.KeyChar == '\r')
//            {
//                busquedaRazonSocial();
//            }
//            if (char.IsSymbol(e.KeyChar) || (char.IsPunctuation(e.KeyChar) && e.KeyChar != 46))
//            {
//                e.Handled = true;
//            }
//            if (e.KeyChar == 38)
//            {
//                e.Handled = false;
//            }*/
//        }
//        private void verificarCampoLeave(object sender, System.EventArgs e){
//            if (sender.GetType()  == typeof(TextBox)) {
//                TextBox tb = (TextBox)sender;
//                if (String.IsNullOrWhiteSpace(tb.Text))
//                    errorCliente.SetError(tb, Errores.NO_VACIO);
//                else
//                    errorCliente.SetError(tb, "");
//            }
//            if (sender.GetType() == typeof(ComboBox)) {
//                ComboBox cb = (ComboBox)sender;
//                if((int)(cb).SelectedValue == 0)
//                    errorCliente.SetError(cb, Errores.NO_VACIO);
//                else
//                    errorCliente.SetError(cb, "");
//            }
//            if (sender == tbRFC) {
//                string rfc = ((TextBox)sender).Text.Trim();
//                if(rfc.Length >= 12)
//                    busquedaRFC();
//            }

//            if (sender == tbRazonSocial)
//                 busquedaRazonSocial();
//            if (sender == tbCorreoElectronico)
//            {
//                if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
//                {
//                    Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
//                                            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
//                    if (!Val.IsMatch(tbCorreoElectronico.Text))
//                        errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
//                    else
//                        errorCliente.SetError(tbCorreoElectronico, "");
//                }
//                else
//                {
//                    errorCliente.SetError(tbCorreoElectronico, "");
//                }
//            }
//        }
//        private void validaCampo(object sender, EventArgs e) {
//            if (sender.GetType() == typeof(TextBox))
//            {
//                TextBox tb = (TextBox)sender;
//                if (tb == tbRFC)
//                {
//                    string rfc = tb.Text.Trim();
//                    if (rfc.Length < 12)
//                    {
//                        errorCliente.SetError(tb, Errores.RFC_LONGITUD_NO_VALIDA);
//                    }
//                    else {
//                        errorCliente.SetError(tb,"");
//                    }
//                } 
//                else if (tb == tbCorreoElectronico)
//                {
//                    if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
//                    {
//                        Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
//                                                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
//                        if (!Val.IsMatch(tbCorreoElectronico.Text))
//                            errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
//                        else
//                            errorCliente.SetError(tbCorreoElectronico, "");
//                    }
//                    else
//                    {
//                        errorCliente.SetError(tbCorreoElectronico, "");
//                    }
//                }
//                else{
//                    if (String.IsNullOrWhiteSpace(tb.Text))
//                        errorCliente.SetError(tb, Errores.NO_VACIO);
//                    else
//                        errorCliente.SetError(tb, "");
//                }

//            }
//            if (sender.GetType() == typeof(ComboBox))
//            {
//                ComboBox cb = (ComboBox)sender;
//                if(combosCargados)
//                    if ((int)(cb).SelectedValue == 0)
//                        errorCliente.SetError(cb, Errores.NO_VACIO);
//                    else
//                        errorCliente.SetError(cb, "");
//            }
//        }
//        private void tbTelefonoKeyPress(object sender, KeyPressEventArgs e) {
//            TextBox tb = (TextBox)sender;
//            int position = tb.SelectionStart;
//            String texto = tb.Text;
//            texto = texto.Insert(position, "" + e.KeyChar);
//            Val = new Regex(@"^[0-9()-]{1,20}?$");
//            if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
//            {
//                e.Handled = false;
//            }
//            else
//            {
//                e.Handled = true;
//            }
//        }
//        //ATAJOS
//        private void accionAtajos(object sender, KeyEventArgs e) {
//            if (e.Control && e.KeyCode == Keys.Q && !e.Alt)
//            {
//                cerrar();
//            }
//            if (e.Control && e.KeyCode == Keys.N) {
//                limpiar(true);
//            }
//            if (e.Control && e.KeyCode == Keys.G)
//            {
//                if (tbRFC.Focused)
//                {
//                    busquedaRFC();
//                }
//                else if (tbRazonSocial.Focused)
//                {
//                    busquedaRazonSocial();
//                }
//                else if (tbCodigoPostal.Focused)
//                {
//                    busquedaCodigoPostal();
//                }
//                guardar();
//            }
//            if (e.KeyCode == Keys.Escape)
//            {
//                cerrar();
//            }
//        }
//        private void tbCodigoPostal_Leave(object sender, EventArgs e)
//        {
//            busquedaCodigoPostal();
//        }
//        private void lblAyuda_Click(object sender, EventArgs e)
//        {
//            Process.Start("https://portalsat.plataforma.sat.gob.mx/ConsultaRFC/captcha.faces");
//        }

//        private void tb_KeyPress(object sender, KeyPressEventArgs e)
//        {
//            /*if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
//            {
//                e.Handled = true;
//            }
//            if (e.KeyChar == 38)
//            {
//                e.Handled = false;
//            }*/
//        }
//        private void abrirBusquedaAvanzada(object sender, KeyEventArgs e)
//        {
//            if (e.Control && e.KeyCode == Keys.B)
//            {
//                string texto = ((TextBox)sender).Text.Trim().ToUpper();
//                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Cliente, texto);
//                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
//                busquedaAvanzada.ShowDialog();
//            }
//        }
//        private void consultarPorID(string idFactIdCliente)
//        {
//            int idFacturacion = Convert.ToInt32((idFactIdCliente.Split(','))[0]);
//            Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorId(idFacturacion);
//            if (resultP.isSuccess())
//            {
//                DatosFacturacion datosFac = resultP.getResult();
//                Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
//                if (resultD.isSuccess())
//                {
//                    Cliente cliente = resultD.getResult();
//                    cargarInformacion(cliente, datosFac);
//                }
//            }
//        }
//        /// <summary>
//        /// Delegado para regresar ID cuaando se abre desde PV
//        /// </summary>
//        /// <param name="idFactCliente"></param>
//        private void enviarIdFactCliente(int idFactCliente)
//        {
//            if (clienteGuardado != null)
//            {
//                clienteGuardado(idFactCliente.ToString());
//                this.Close();
//            }
//        }
//    }
//}




using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Facturacion;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFCliente : WindowsFormMonitoreable
    {
        public ICliente iCliente;
        public IDatosFacturacion iDatosFacturacion;
        public ICatalogosEstaticos iCatalogosEstaticos;
        public IFormaDePagoRepositorio iFormaDePago;
        private bool cpValido;
        private int idCP;
        private bool editar;
        private int idCliente;
        private bool combosCargados = false;
        private bool vieneFacturacion = false;
        private bool clienteSinFactura = false;
        Regex Val;
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;
        public delegate void delegadoClienteGuardado(string idFactCliente);
        public event delegadoClienteGuardado clienteGuardado;
        public WFCliente(ICliente iCliente, IDatosFacturacion iDatosFacturacion, ICatalogosEstaticos iCatalogosEstaticos, IFormaDePagoRepositorio iFormaDePago)
        {
            InitializeComponent();
            this.iFormaDePago = iFormaDePago;
            this.iCliente = iCliente;
            this.iDatosFacturacion = iDatosFacturacion;
            this.iCatalogosEstaticos = iCatalogosEstaticos;
            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
        }

        public WFCliente()
        {
            InitializeComponent();
            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
        }

        private void cargarCombos(CodigoPostal cp)
        {
            //Cargar estados
            Result<List<Estado>> resultEstado = iCatalogosEstaticos.consultarCatalogoEstado();
            if (resultEstado.isSuccess())
            {
                List<Estado> lstEstados = resultEstado.getResult();
                cmbEstado.DataSource = lstEstados;
                cmbEstado.ValueMember = "idEstado";
                cmbEstado.DisplayMember = "nombre";
                cmbEstado.SelectedValue = cp.idEstado;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Estados"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Cargar localidades
            int idEstado = (int)cmbEstado.SelectedValue;

            //Cargar municipios
            Result<List<Municipio>> resultMunicipio = iCatalogosEstaticos.consultarCatalogoMunicipio(idEstado);
            if (resultMunicipio.isSuccess())
            {
                List<Municipio> lstMunicipios = resultMunicipio.getResult();
                cmbMunicipio.DataSource = lstMunicipios;
                cmbMunicipio.ValueMember = "idMunicipio";
                cmbMunicipio.DisplayMember = "nombre";
                cmbMunicipio.SelectedValue = cp.idMunicipio;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Localidades"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Cargar colonias
            Result<List<Colonia>> resultColonia = iCatalogosEstaticos.consultarCatalogoColonia(cp.idCP);
            if (resultColonia.isSuccess())
            {
                List<Colonia> lstColonias = resultColonia.getResult();
                //Nuevo elemento para mostrar -- Seleccione --
                //lstColonias.Add(new Colonia(0, 0,"-- Selecciones --", ""));
                lstColonias.Insert(0, new Colonia(0, 0, "-- Seleccione --", ""));
                cmbColonia.DataSource = lstColonias;
                cmbColonia.ValueMember = "idColonia";
                cmbColonia.DisplayMember = "nombre";
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Colonias"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void cargarInformacion(Cliente cliente, DatosFacturacion datosFacturacion)
        {
            chkActivo.Enabled = true;
            tbRFC.Text = datosFacturacion.rfc;
            tbRazonSocial.Text = datosFacturacion.razonSocial;
            tbNombre.Text = cliente.nombre;

            tbCalle.Text = datosFacturacion.calle;
            tbNoExt.Text = datosFacturacion.numExt.ToString();
            tbNoInt.Text = datosFacturacion.numInt.Equals("0") ? "" : datosFacturacion.numInt;
            tbCorreoElectronico.Text = datosFacturacion.email;
            tbDescripcion.Text = cliente.observaciones;
            chkActivo.Checked = cliente.activo;
            tbTelefono.Text = cliente.telefono1;
            idCliente = cliente.idCliente;
            chkSinFactura.Checked = cliente.sinFactura;

            Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporId(datosFacturacion.idCP);
            if (resultCP.isSuccess())
            {
                CodigoPostal cp = resultCP.getResult();
                tbCodigoPostal.Text = cp.nombre.Trim();
                idCP = cp.idCP;
                cargarCombos(cp);
                cmbColonia.SelectedValue = datosFacturacion.idColonia;
                cpValido = true;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            Result<List<Regimenfiscal>> regimenFiscal = iCatalogosEstaticos.consultarCatalogoRegimenFiscal();
            if (regimenFiscal.isSuccess())
            {
                List<Regimenfiscal> lstCFDIs = regimenFiscal.getResult();
                // Elemento Seleccione
                lstCFDIs.Insert(0, new Regimenfiscal(0, false, "-- Seleccione --", ""));
                cmbRegimenFiscal.DataSource = lstCFDIs;
                cmbRegimenFiscal.ValueMember = "idRegimen";
                cmbRegimenFiscal.DisplayMember = "descripcion";
                cmbRegimenFiscal.SelectedValue = datosFacturacion.idRegimen;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Regimen's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbCFDI.SelectedValue = datosFacturacion.idUsoCfdi;
            cmbFormasdePago.SelectedValue = cliente.idFormaPago;
            editar = true;
            btnGuardar.Text = "Actualizar";
        }
        private void limpiar(bool confirmacion)
        {
            if (confirmacion)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                confirmacion = dRes == DialogResult.Yes;
            }
            else
            {
                confirmacion = true;
            }

            if (confirmacion)
            {
                chkActivo.Enabled = false;
                chkActivo.Checked = true;
                tbTelefono.Text = "";
                tbNombre.Text = "";
                tbRFC.Text = "";
                tbRazonSocial.Text = "";
                tbCalle.Text = "";
                tbNoExt.Text = "";
                tbNoInt.Text = "";
                tbCodigoPostal.Text = "";
                tbDescripcion.Text = "";
                tbCorreoElectronico.Text = "";
                cmbEstado.SelectedIndex = -1;
                cmbMunicipio.SelectedIndex = -1;
                cmbColonia.SelectedIndex = -1;
                cmbCFDI.SelectedValue = 0;
                cmbFormasdePago.SelectedValue = 0;
                editar = false;
                btnGuardar.Text = "Guardar";
                tbRFC.Focus();
                limpiarErrores();
            }
        }
        private void limpiarErrores()
        {
            errorCliente.SetError(tbRFC, "");
            errorCliente.SetError(tbRazonSocial, "");
            errorCliente.SetError(tbNombre, "");
            errorCliente.SetError(cmbFormasdePago, "");
            errorCliente.SetError(cmbCFDI, "");
            errorCliente.SetError(tbCalle, "");
            errorCliente.SetError(tbNoExt, "");
            errorCliente.SetError(tbNoInt, "");
            errorCliente.SetError(tbCodigoPostal, "");
            errorCliente.SetError(cmbColonia, "");
            errorCliente.SetError(tbCorreoElectronico, "");
            errorCliente.SetError(tbDescripcion, "");
        }
        private void guardar()
        {
            if (camposValidos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cliente, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cliente, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }
        private void realizarAccionGuardar(bool tienePermiso)
        {
            if (tienePermiso)
            {




                string nombre = "";
                string telefono = "";
                string observaciones = "";
                int idFormadePago = 0;
                //Datos Facturación
                string rfc = "";
                string razonSocial = "";
                string calle = "";
                String noExt = "";
                String noInt = "";
                int cp = 0;
                int estado = 0;
                int municipio = 0;
                int colonia = 0;
                int usoCFDI = 0;
                bool activo = true;
                bool sinFactura = false;
                string email = "";
                int idRegimen = 0;


                nombre = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
                telefono = tbTelefono.Text.TrimStart().TrimEnd().ToUpper();
                observaciones = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
                calle = tbCalle.Text.TrimStart().TrimEnd().ToUpper();
                noExt = tbNoExt.Text;
                noInt = (string.IsNullOrWhiteSpace(tbNoInt.Text)) ? "0" : tbNoInt.Text;
                cp = Convert.ToInt32(tbCodigoPostal.Text);
                estado = (int)cmbEstado.SelectedValue;
                municipio = (int)cmbMunicipio.SelectedValue;
                colonia = (int)cmbColonia.SelectedValue;
                activo = chkActivo.Checked;
                email = tbCorreoElectronico.Text;

                if (!clienteSinFactura)
                {

                    //Datos Cliente
                    idFormadePago = (int)cmbFormasdePago.SelectedValue;
                    //Datos Facturación
                    rfc = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
                    razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
                    usoCFDI = (int)cmbCFDI.SelectedValue;
                    idRegimen = (int)cmbRegimenFiscal.SelectedValue;

                }
                else
                {
                    idFormadePago = (int)1;
                    //Datos Facturación
                    sinFactura = true;
                    if (editar)
                    {
                        rfc = tbRFC.Text;
                    }
                    else
                    {
                        rfc = obtenerRfcClienteSinFactura();
                    }

                    razonSocial = tbNombre.Text.TrimStart().TrimEnd().ToUpper();
                    usoCFDI = (int)1;
                    idRegimen = (int)1;

                }

                if (editar)
                {
                    Cliente cliente = new Cliente(idCliente, nombre, observaciones, idFormadePago, telefono, activo);
                    Result<int> result = iCliente.actualizar(cliente);
                    if (result.isSuccess())
                    {
                        int idDatosFacturacion = result.getResult();
                        DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle, idRegimen);
                        result = iDatosFacturacion.actualizarPorIdDatosFacturacion(datosFacturacion, idDatosFacturacion);
                        if (result.isSuccess())
                        {

                            cargarInformacion(cliente, datosFacturacion);
                            MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            enviarIdFactCliente(idDatosFacturacion);
                            limpiar(false);

                            //if (vieneFacturacion)
                            //{
                            //    SendKeys.Send("^(f)");

                            //    this.Close();
                            //}
                        }
                        else
                        {
                            Error error = result.getError();
                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        Error error = result.getError();
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle, idRegimen);
                    Result<int> result = iDatosFacturacion.guardar(datosFacturacion);
                    if (result.isSuccess())
                    {
                        int idDatosFacturacion = result.getResult();
                        Cliente cliente = new Cliente(nombre, observaciones, idFormadePago, telefono, idDatosFacturacion, true, sinFactura);
                        result = iCliente.guardar(cliente);
                        if (result.isSuccess())
                        {
                            cargarInformacion(cliente, datosFacturacion);
                            idCliente = result.getResult();
                            MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            enviarIdFactCliente(idDatosFacturacion);
                            limpiar(false);

                            //if (vieneFacturacion)
                            //{
                            //    SendKeys.Send("^(f)");

                            //    this.Close();
                            //}
                        }
                        else
                        {
                            Result<String> resultDelete = iDatosFacturacion.eliminarDatosFacturacion(idDatosFacturacion);
                            if (resultDelete.isSuccess())
                            {
                                String resp = resultDelete.getResult();
                                if (resp == "OK")
                                { MessageBox.Show("Ha ocurrido un error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                                else
                                { MessageBox.Show("Los datos de facturación ya se tienen dados de alta en otro " + resp, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                            }
                            else
                            {
                                Error error = result.getError();
                                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        Error error = result.getError();
                        MessageBox.Show(error._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string obtenerRfcClienteSinFactura()
        {
            try
            {

                string RFC = "";
                Conexion.SqlServer bd = new Conexion.SqlServer();





                // string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 6),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END),6) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), mad.iva, 2) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 2), mad.importe, 2) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";
                string sql = "  exec spObtenerRFCClientsSinFactura";

                // solo lel ticket deseado  //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4), mad.cantidad * (CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'TRANSFERENCIAS ELECTRONICA DE FONDOS' AS 'Forma Pago',  '03' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen   WHERE ma.folio = 'v23200010858' group by ma.fecha_registro,ma.folio,mad.consecutivo,art.clave,art.desc_mayoreo,mad.cantidad,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,mad.iva,mad.ieps,mad.id_movimiento_almacen_detalle,mad.importe,art.clave_sat,mad.descuento,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen ORDER BY ma.folio ASC;";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);



                if (dr.HasRows)
                {



                    while (dr.Read())
                    {



                        RFC = dr[0].ToString();


                    }

                    bd.Cerrar();


                }
                else
                {


                    MessageBox.Show("No se encontró ventas para consolidar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return RFC;
            }
            catch (Exception ex)
            {
                return "";

                MessageBox.Show("Error al consolidar ventas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool camposValidos()
        {
            String alerta = "";
            bool validos = true;
            //////////////RFC
            if (tbRFC.Text.Length < 12 && !clienteSinFactura)
            {
                alerta = Errores.RFC_LONGITUD_NO_VALIDA + "\n";
                errorCliente.SetError(tbRFC, Errores.RFC_LONGITUD_NO_VALIDA);
                validos = false;
            }
            else
            {
                if (!Validador.esAlfanumerico(tbRFC.Text) && !clienteSinFactura)
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "RFC") + "\n";
                    errorCliente.SetError(tbRFC, Errores.NO_ALFANUMERICO);
                    validos = false;
                }
            }
            //////////////Razon Social
            /*if (string.IsNullOrWhiteSpace(tbRazonSocial.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
                errorCliente.SetError(tbRazonSocial, Errores.NO_VACIO);
                validos = false;
            }
            else {
                if (!Validador.esAlfanumericoConEspacioPunto(tbRazonSocial.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
                    errorCliente.SetError(tbRazonSocial, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    validos = false;
                }
            }*/
            //////////Nombre
            /*if (string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre") + "\n";
                errorCliente.SetError(tbNombre, Errores.NO_VACIO);
                validos = false;
            }
            else {
                if (!Validador.esAlfanumericoConEspacio(tbNombre.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre") + "\n";
                    errorCliente.SetError(tbNombre, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    validos = false;
                }
            }*/
            ////////////Forma de pago
            if (Convert.ToInt32(cmbFormasdePago.SelectedValue) == 0 && !clienteSinFactura)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Forma de Pago") + "\n";
                errorCliente.SetError(cmbFormasdePago, Errores.NO_VACIO);
                validos = false;
            }
            /////////////CFDI
            if (Convert.ToInt32(cmbCFDI.SelectedValue) == 0 && !clienteSinFactura)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Uso CFDI") + "\n";
                errorCliente.SetError(cmbCFDI, Errores.NO_VACIO);
                validos = false;
            }

            if (Convert.ToInt32(cmbRegimenFiscal.SelectedValue) == 0 && !clienteSinFactura)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Regimen Fiscal") + "\n";
                errorCliente.SetError(cmbRegimenFiscal, Errores.NO_VACIO);
                validos = false;
            }
            ///////////Calle
            /*if (string.IsNullOrWhiteSpace(tbCalle.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Calle") + "\n";
                errorCliente.SetError(tbCalle, Errores.NO_VACIO);
                validos = false;
            }
            else {
                if (!Validador.esAlfanumericoConEspacio(tbCalle.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Calle") + "\n";
                    errorCliente.SetError(tbCalle, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    validos = false;
                }
            }*/
            ////////////No Exterior
            if (string.IsNullOrWhiteSpace(tbNoExt.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Número Exterior") + "\n";
                errorCliente.SetError(tbNoExt, Errores.NO_VACIO);
                validos = false;
            }
            ///////////Codigo Postal
            if (string.IsNullOrWhiteSpace(tbCodigoPostal.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Postal") + "\n";
                errorCliente.SetError(tbCodigoPostal, Errores.NO_VACIO);
                validos = false;
            }
            if (cpValido == false)
            {
                alerta += "El Código Postal no es válido \n";
                errorCliente.SetError(tbCodigoPostal, "Código Postal no válido");
                validos = false;
            }
            ///////////Colonia
            if (cmbColonia.SelectedIndex == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Colonia") + "\n";
                errorCliente.SetError(cmbColonia, Errores.ELEGIR_OPCION);
                validos = false;
            }
            ///////////Telefono
            if (!string.IsNullOrWhiteSpace(tbTelefono.Text))
            {
                if (tbTelefono.Text.Trim().Length < 8)
                {
                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
                    errorCliente.SetError(tbTelefono, Errores.TELEFONO_NO_VALIDO_LONGITUD);
                }
                else
                {
                    Val = new Regex(@"^[0-9()-]{1,20}?$");
                    if (!Val.IsMatch(tbTelefono.Text))
                    {
                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
                        errorCliente.SetError(tbTelefono, Errores.TELEFONO_NO_VALIDO);
                    }

                }
            }

            /////////Correo Electrónico
            if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
            {
                Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
                if (!Val.IsMatch(tbCorreoElectronico.Text))
                {
                    errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
                    alerta += Errores.CORREO_NO_VALIDO + "\n";
                    validos = false;
                }
            }

            if (!validos)
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return validos;
        }
        private void busquedaRFC()
        {
            string clave = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(clave))
            {
                errorCliente.SetError(tbRFC, Errores.NO_VACIO);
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
                }
            }
        }
        private void busquedaRazonSocial()
        {
            string razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(razonSocial))
            {
                errorCliente.SetError(tbRazonSocial, Errores.NO_VACIO);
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
                }
            }
        }
        private void busquedaCodigoPostal()
        {
            string codigoPostal = tbCodigoPostal.Text.TrimStart().TrimEnd();
            if (string.IsNullOrWhiteSpace(codigoPostal))
            {
                errorCliente.SetError(tbCodigoPostal, Errores.NO_VACIO);
            }
            else
            {
                Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporNombre(codigoPostal);
                if (resultCP.isSuccess())
                {
                    CodigoPostal cp = resultCP.getResult();
                    idCP = cp.idCP;
                    cargarCombos(cp);
                    errorCliente.SetError(cmbColonia, "");
                    cpValido = true;
                }
                else
                {
                    cpValido = false;
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Código Postal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /********************EVENTOS***********************/
        private void filtrarDigitos(object sender, KeyPressEventArgs e)
        {
            if (Char.IsNumber(e.KeyChar) || Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        private void WFCliente_Load(object sender, EventArgs e)
        {

            Result<List<CFDI>> resultC = iCatalogosEstaticos.consultarCatalogoCFDI();
            if (resultC.isSuccess())
            {
                List<CFDI> lstCFDIs = resultC.getResult();
                // Elemento Seleccione
                lstCFDIs.Insert(0, new CFDI(0, false, "-- Seleccione --", ""));
                cmbCFDI.DataSource = lstCFDIs;
                cmbCFDI.ValueMember = "idCFDI";
                cmbCFDI.DisplayMember = "descripcion";
                cmbCFDI.SelectedValue = 0;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "CFDI's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Result<List<FormaDePago>> formaDePago = iFormaDePago.consultarCatalogoCompleto();
            if (formaDePago.isSuccess())
            {
                List<FormaDePago> lstFormadePago = formaDePago.getResult();
                lstFormadePago.Insert(0, new FormaDePago(0, "-- Seleccione --", false, false, false, false, false, false, false, false, false, 0, "", DateTime.Now, false, false));
                cmbFormasdePago.DataSource = lstFormadePago;
                cmbFormasdePago.ValueMember = "id";
                cmbFormasdePago.DisplayMember = "descripcion";
                cmbFormasdePago.SelectedValue = 0;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Formas de pago"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Result<List<Regimenfiscal>> regimenFiscal = iCatalogosEstaticos.consultarCatalogoRegimenFiscal();
            if (regimenFiscal.isSuccess())
            {
                List<Regimenfiscal> lstCFDIs = regimenFiscal.getResult();
                // Elemento Seleccione
                lstCFDIs.Insert(0, new Regimenfiscal(0, false, "-- Seleccione --", ""));
                cmbRegimenFiscal.DataSource = lstCFDIs;
                cmbRegimenFiscal.ValueMember = "idRegimen";
                cmbRegimenFiscal.DisplayMember = "descripcion";
                cmbRegimenFiscal.SelectedValue = 0;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Regimen's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            combosCargados = true;

            //if(Sesion.usuario.RFC!=null || Sesion.usuario.RFC!="0")
            //{
            //    tbRFC.Text=Sesion.usuario.RFC;
            //    busquedaRFC();
            //    vieneFacturacion = true;
            //}
            //else
            //{
            //    vieneFacturacion = false;
            //}
        }
        private void tbCodigoPostal_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaCodigoPostal();
            }
            filtrarDigitos(sender, e);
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
        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            limpiar(true);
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
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (camposValidos())
                guardar();


        }
        private void tbRazonSocial_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r')
            {
                busquedaRazonSocial();
            }
            if (char.IsSymbol(e.KeyChar) || (char.IsPunctuation(e.KeyChar) && e.KeyChar != 46))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }*/
        }
        private void verificarCampoLeave(object sender, System.EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (String.IsNullOrWhiteSpace(tb.Text))
                    errorCliente.SetError(tb, Errores.NO_VACIO);
                else
                    errorCliente.SetError(tb, "");
            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if ((int)(cb).SelectedValue == 0)
                    errorCliente.SetError(cb, Errores.NO_VACIO);
                else
                    errorCliente.SetError(cb, "");
            }
            if (sender == tbRFC)
            {
                string rfc = ((TextBox)sender).Text.Trim();
                if (rfc.Length >= 12)
                    busquedaRFC();
            }

            if (sender == tbRazonSocial)
                busquedaRazonSocial();
            if (sender == tbCorreoElectronico)
            {
                if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
                {
                    Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
                    if (!Val.IsMatch(tbCorreoElectronico.Text))
                        errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
                    else
                        errorCliente.SetError(tbCorreoElectronico, "");
                }
                else
                {
                    errorCliente.SetError(tbCorreoElectronico, "");
                }
            }
        }
        private void validaCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (tb == tbRFC)
                {
                    string rfc = tb.Text.Trim();
                    if (rfc.Length < 12)
                    {
                        errorCliente.SetError(tb, Errores.RFC_LONGITUD_NO_VALIDA);
                    }
                    else
                    {
                        errorCliente.SetError(tb, "");
                    }
                }
                else if (tb == tbCorreoElectronico)
                {
                    if (!string.IsNullOrWhiteSpace(tbCorreoElectronico.Text))
                    {
                        Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
                        if (!Val.IsMatch(tbCorreoElectronico.Text))
                            errorCliente.SetError(tbCorreoElectronico, Errores.CORREO_NO_VALIDO);
                        else
                            errorCliente.SetError(tbCorreoElectronico, "");
                    }
                    else
                    {
                        errorCliente.SetError(tbCorreoElectronico, "");
                    }
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(tb.Text))
                        errorCliente.SetError(tb, Errores.NO_VACIO);
                    else
                        errorCliente.SetError(tb, "");
                }

            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if (combosCargados)
                    if ((int)(cb).SelectedValue == 0)
                        errorCliente.SetError(cb, Errores.NO_VACIO);
                    else
                        errorCliente.SetError(cb, "");
            }
        }
        private void tbTelefonoKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            Val = new Regex(@"^[0-9()-]{1,20}?$");
            if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        //ATAJOS
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q && !e.Alt)
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                limpiar(true);
            }
            if (e.Control && e.KeyCode == Keys.G)
            {
                if (tbRFC.Focused)
                {
                    busquedaRFC();
                }
                else if (tbRazonSocial.Focused)
                {
                    busquedaRazonSocial();
                }
                else if (tbCodigoPostal.Focused)
                {
                    busquedaCodigoPostal();
                }
                guardar();
            }
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }
        private void tbCodigoPostal_Leave(object sender, EventArgs e)
        {
            busquedaCodigoPostal();
        }
        private void lblAyuda_Click(object sender, EventArgs e)
        {
            Process.Start("https://portalsat.plataforma.sat.gob.mx/ConsultaRFC/captcha.faces");
        }

        private void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            /*if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }*/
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
        private void consultarPorID(string idFactIdCliente)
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
        /// <summary>
        /// Delegado para regresar ID cuaando se abre desde PV
        /// </summary>
        /// <param name="idFactCliente"></param>
        private void enviarIdFactCliente(int idFactCliente)
        {
            if (clienteGuardado != null)
            {
                clienteGuardado(idFactCliente.ToString());
                this.Close();
            }
        }

        private void chkSinFactura_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSinFactura.Checked)
            {
                clienteSinFactura = true;

                prepararCamposCliente(false);
            }
            else
            {
                clienteSinFactura = false;
                prepararCamposCliente(true);
            }
        }

        private void prepararCamposCliente(bool bVisible)
        {
            tbRFC.Enabled = bVisible;
            tbRazonSocial.Enabled = bVisible;
            cmbCFDI.Enabled = bVisible;
            cmbRegimenFiscal.Enabled = bVisible;
            cmbFormasdePago.Enabled = bVisible;
        }
    }
}