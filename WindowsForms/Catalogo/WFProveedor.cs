using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFProveedor : WindowsFormMonitoreable
    {
        public IProveedorRepositorio iProveedor;
        public IDatosFacturacion iDatosFacturacion;
        public ICatalogosEstaticos iCatalogosEstaticos;
        private int idCP;
        private bool editar;
        Regex Val;
        private string busquedaCPAnterior = "";
        string rfcEditar = "";
        public bool errorCargar = false;
        private string mensajeErrorCatalogos;

        public WFProveedor(IProveedorRepositorio iProveedor, IDatosFacturacion iDatosFacturacion, ICatalogosEstaticos iCatalogosEstaticos)
        {
            InitializeComponent();
            this.iProveedor = iProveedor;
            this.iDatosFacturacion = iDatosFacturacion;
            this.iCatalogosEstaticos = iCatalogosEstaticos;
            cargarCatalogos();
            if (errorCargar)
                MessageBox.Show(mensajeErrorCatalogos, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void cargarCatalogos()
        {
            cargarEstados();

            Result<List<CFDI>> resultC = iCatalogosEstaticos.consultarCatalogoCFDI();
            if (resultC.isSuccess())
            {
                List<CFDI> lstCFDIs = resultC.getResult();
                if (lstCFDIs.Count > 0)
                {
                    cmbCFDI.DataSource = lstCFDIs;
                    lstCFDIs.Insert(0, new CFDI(0, "-- Seleccione --"));
                    cmbCFDI.ValueMember = "idCFDI";
                    cmbCFDI.DisplayMember = "descripcion";
                    cmbCFDI.SelectedIndexChanged += cmb_SelectedIndexChanged;
                }
                else
                {
                    mensajeErrorCatalogos += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "CFDI") + "\n";
                    errorCargar = true;
                }
            }
            else
            {
                mensajeErrorCatalogos += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "CFDI") + "\n";
                errorCargar = true;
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
        }
        private void controlLeave(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    errorProvider1.SetError(tb, Errores.NO_VACIO);
                }
                else
                {
                    errorProvider1.SetError(tb, "");
                }
            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cmb = (ComboBox)sender;
                if (cmb.SelectedIndex == -1)
                {
                    errorProvider1.SetError(cmb, Errores.ELEGIR_OPCION);
                }
                else
                {
                    errorProvider1.SetError(cmb, "");
                }
            }
        }
        private void soloNumeros(object sender, KeyPressEventArgs e)
        {

        }
        private void soloAlfanumericos(object sender, KeyPressEventArgs e)
        {
            /*if (char.IsSymbol(e.KeyChar) || (char.IsPunctuation(e.KeyChar) && e.KeyChar != 46) )
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }*/
        }
        void WFProveedor_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q && !e.Alt) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                limpiar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }
        private void guardar()
        {
            if (verificarCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.proveedor, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.proveedor, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }
        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                //Datos Proveedor
                string clave = tbClaveProveedor.Text.TrimStart().TrimEnd().ToUpper();
                string nombre = tbNombreProveedor.Text.TrimStart().TrimEnd().ToUpper();
                string nombreGerenteVentas = tbNombreGerenteVentas.Text.TrimStart().TrimEnd().ToUpper();
                string telGerenteVentas = tbTelefonoGerenteVentas.Text.TrimStart().TrimEnd().ToUpper();
                string nombreResponsableTrafico = tbNombreResponsableTrafico.Text.TrimStart().TrimEnd().ToUpper();
                string telResponsableTrafico = tbTelefonoResponsableTrafico.Text.TrimStart().TrimEnd().ToUpper();
                string nombreRepresentanteVentas = tbNombreRepresentanteVentas.Text.TrimStart().TrimEnd().ToUpper();
                string telRepresentanteVentas = tbTelefonoRepresentanteVentas.Text.TrimStart().TrimEnd().ToUpper();
                string telefono = tbTelefono.Text.TrimStart().TrimEnd().ToUpper();
                //Datos Facturación
                string rfc = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
                string razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
                string calle = tbCalle.Text.TrimStart().TrimEnd().ToUpper();
                String noExt = tbNoExt.Text;
                String noInt = (string.IsNullOrWhiteSpace(tbNoInt.Text)) ? "0" : tbNoInt.Text;
                int cp = Convert.ToInt32(tbCodigoPostal.Text.Trim());
                int estado = (int)cmbEstado.SelectedValue;
                int municipio = (int)cmbMunicipio.SelectedValue;
                int colonia = (int)cmbColonia.SelectedValue;
                int usoCFDI = (int)cmbCFDI.SelectedValue;
                int idRelacion = (int)cmbRegimenFiscal.SelectedValue;
                bool activo = chkActivo.Checked;
                string email = tbCorreoElectonico.Text;
                if (editar)
                {
                    Proveedor proveedor = new Proveedor(clave, nombre, telefono, nombreGerenteVentas, telGerenteVentas, nombreResponsableTrafico, telResponsableTrafico, nombreRepresentanteVentas, telRepresentanteVentas, activo);
                    Result<int> result = iProveedor.actualizar(proveedor);
                    if (result.isSuccess())
                    {
                        DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle, idRelacion);
                        result = iDatosFacturacion.actualizar(datosFacturacion, clave);
                        if (result.isSuccess())
                        {
                            cargarInformacion(proveedor, datosFacturacion);
                            limpiarCampos();
                            MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
                    DatosFacturacion datosFacturacion = new DatosFacturacion(rfc, razonSocial, noExt, noInt, estado, municipio, colonia, email, idCP, usoCFDI, calle,1);
                    //Result<int> result = iDatosFacturacion.guardar(datosFacturacion);
                    //if (result.isSuccess())
                    //{
                    //    int idDatosFacturacion = result.getResult();
                    //    Proveedor proveedor = new Proveedor(clave, nombre, idDatosFacturacion, telefono, nombreGerenteVentas, telGerenteVentas, nombreResponsableTrafico, telResponsableTrafico, nombreRepresentanteVentas, telRepresentanteVentas, true);
                    //    result = iProveedor.guardar(proveedor);
                    //    if (result.isSuccess())
                    //    {
                    //        cargarInformacion(proveedor, datosFacturacion);
                    //        chkActivo.Enabled = true;
                    //        limpiarCampos();
                    //        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    //    }
                    //    else
                    //    {
                    //        Error error = result.getError();
                    //        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    }
                    //}
                    //else
                    //{
                    //    Error error = result.getError();
                    //    MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //}
                }
            }
        }
        private void limpiarCampos() {
            tbClaveProveedor.Text = "";
            tbClaveProveedor.Enabled = true;
            tbNombreProveedor.Text = "";
            tbNombreProveedor.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            tbNombreGerenteVentas.Text = "";
            tbTelefonoGerenteVentas.Text = "";
            tbNombreResponsableTrafico.Text = "";
            tbTelefonoResponsableTrafico.Text = "";
            tbNombreRepresentanteVentas.Text = "";
            tbTelefonoRepresentanteVentas.Text = "";
            tbTelefono.Text = "";

            tbRFC.Text = "";
            tbRazonSocial.Text = "";
            tbCalle.Text = "";
            tbNoExt.Text = "";
            tbNoInt.Text = "";
            tbCodigoPostal.Text = "";
            tbCorreoElectonico.Text = "";
            cmbEstado.SelectedIndex = -1;
            cmbMunicipio.SelectedIndex = -1;
            cmbColonia.SelectedIndex = -1;
            cmbCFDI.SelectedIndex = 0;
            cmbRegimenFiscal.SelectedIndex = 0;

            errorProvider1.SetError(tbClaveProveedor, "");
            errorProvider1.SetError(tbNombreProveedor, "");
            errorProvider1.SetError(tbNombreGerenteVentas, "");
            errorProvider1.SetError(tbTelefonoGerenteVentas, "");
            errorProvider1.SetError(tbNombreResponsableTrafico, "");
            errorProvider1.SetError(tbTelefonoResponsableTrafico, "");
            errorProvider1.SetError(tbNombreRepresentanteVentas, "");
            errorProvider1.SetError(tbTelefonoRepresentanteVentas, "");
            errorProvider1.SetError(tbTelefono, "");
            errorProvider1.SetError(tbRFC, "");
            errorProvider1.SetError(tbRazonSocial, "");
            errorProvider1.SetError(tbCalle, "");
            errorProvider1.SetError(tbNoExt, "");
            errorProvider1.SetError(tbNoInt, "");
            errorProvider1.SetError(tbCodigoPostal, "");
            errorProvider1.SetError(tbCorreoElectonico, "");
            errorProvider1.SetError(cmbEstado, "");
            errorProvider1.SetError(cmbMunicipio, "");
            errorProvider1.SetError(cmbColonia, "");
            errorProvider1.SetError(cmbCFDI, "");
            errorProvider1.SetError(tbClaveProveedor, "");

            editar = false;
            rfcEditar = "";
            busquedaCPAnterior = "";
            btnGuardar.Text = "Guardar";
            tbClaveProveedor.Focus();

            limpiarErrores();
        }
        private void limpiar()
        {
            if (!camposVacios())
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    limpiarCampos();
                }
            }
            else {
                limpiarCampos();
            }
        }
        private void limpiarErrores()
        {
            errorProvider1.SetError(tbClaveProveedor, "");
            errorProvider1.SetError(tbNombreProveedor, "");
            errorProvider1.SetError(tbRFC, "");
            errorProvider1.SetError(tbRazonSocial, "");
            errorProvider1.SetError(tbCalle, "");
            errorProvider1.SetError(tbNoExt, "");
            errorProvider1.SetError(tbCodigoPostal, "");
            errorProvider1.SetError(cmbEstado, "");
            errorProvider1.SetError(cmbMunicipio, "");
            errorProvider1.SetError(cmbColonia, "");
            errorProvider1.SetError(cmbCFDI, "");
            errorProvider1.SetError(tbCorreoElectonico, "");
        }
        private void cerrar()
        {
            if (!camposVacios())
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else {
                this.Close();
            }
        }
        void cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            if (Convert.ToInt32(cmb.SelectedValue) == 0)
            {
                errorProvider1.SetError(cmb, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorProvider1.SetError(cmb, "");
            }
        }
        void tbClaveProveedor_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorClave();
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
        private void consultarPorClave()
        {
            string clave = tbClaveProveedor.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(clave))
            {
                errorProvider1.SetError(tbClaveProveedor, "");
                Result<Proveedor> resultP = iProveedor.consultarPorClave(clave);
                if (resultP.isSuccess())
                {
                    Proveedor proveedor = resultP.getResult();
                    Result<DatosFacturacion> resultD = iDatosFacturacion.buscarPorId(proveedor.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        DatosFacturacion datosFacturacion = resultD.getResult();
                        cargarInformacion(proveedor, datosFacturacion);
                        chkActivo.Enabled = true;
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
            else
            {
                errorProvider1.SetError(tbClaveProveedor, Errores.NO_VACIO);
            }
        }
        private bool camposVacios()
        {
            if (!string.IsNullOrWhiteSpace(tbClaveProveedor.Text))
                return false;
            /*if (!string.IsNullOrWhiteSpace(tbNombreProveedor.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbNombreGerenteVentas.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbTelefonoGerenteVentas.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbNombreResponsableTrafico.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbTelefonoResponsableTrafico.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbNombreRepresentanteVentas.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbTelefonoRepresentanteVentas.Text))
                return false;*/
            if (!string.IsNullOrWhiteSpace(tbRFC.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbRazonSocial.Text))
                return false;
            /*if (!string.IsNullOrWhiteSpace(tbCalle.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbNoExt.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbNoInt.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbCodigoPostal.Text))
                return false;
            if (!string.IsNullOrWhiteSpace(tbTelefono.Text))
                return false;*/
            if (!string.IsNullOrWhiteSpace(tbCorreoElectonico.Text))
                return false;
            if (cmbCFDI.SelectedIndex != 0)
                return false;
            return true;
        }
        private bool verificarCampos()
        {
            string alerta = "";
            bool valido = true;
            Regex regTel = new Regex(@"^[0-9()-]{1,20}?$");

            ////////CLAVE
            if (string.IsNullOrWhiteSpace(tbClaveProveedor.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Proveedor") + "\n";
                valido = false;
                errorProvider1.SetError(tbClaveProveedor, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveProveedor.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Proveedor") + "\n";
                    errorProvider1.SetError(tbClaveProveedor, Errores.NO_ALFANUMERICO);
                    valido = false;
                }
            }
            ////////NOMBRE
            /*if (string.IsNullOrWhiteSpace(tbNombreProveedor.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Proveedor") + "\n";
                valido = false;
                errorProvider1.SetError(tbNombreProveedor, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoProveedor(tbNombreProveedor.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Proveedor") + "\n";
                    errorProvider1.SetError(tbNombreProveedor, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }*/
            ////////////NOMBRE GERENTE
            if (!string.IsNullOrWhiteSpace(tbNombreGerenteVentas.Text))
            {
                if (!Validador.esAlfanumericoProveedor(tbNombreGerenteVentas.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Gerente Ventas") + "\n";
                    errorProvider1.SetError(tbNombreGerenteVentas, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }
            /////////TELEFONO GERENTE
            if (!string.IsNullOrWhiteSpace(tbTelefonoGerenteVentas.Text))
            {
                if (tbTelefonoGerenteVentas.Text.Trim().Length < 8)
                {
                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
                    errorProvider1.SetError(tbTelefonoGerenteVentas, Errores.TELEFONO_NO_VALIDO_LONGITUD);
                    valido = false;
                }
                else
                {
                    if (!regTel.IsMatch(tbTelefonoGerenteVentas.Text))
                    {
                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
                        errorProvider1.SetError(tbTelefonoGerenteVentas, Errores.TELEFONO_NO_VALIDO);
                        valido = false;
                    }
                }
            }
            /////////NOMBRE RESPONSABLE
            if (!string.IsNullOrWhiteSpace(tbNombreResponsableTrafico.Text))
            {
                if (!Validador.esAlfanumericoProveedor(tbNombreResponsableTrafico.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Responsable Tráfico") + "\n";
                    errorProvider1.SetError(tbNombreResponsableTrafico, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }
            /////////TELEFONO RESPONSABLE
            if (!string.IsNullOrWhiteSpace(tbTelefonoResponsableTrafico.Text))
            {
                if (tbTelefonoResponsableTrafico.Text.Trim().Length < 8)
                {
                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
                    errorProvider1.SetError(tbTelefonoResponsableTrafico, Errores.TELEFONO_NO_VALIDO_LONGITUD);
                    valido = false;
                }
                else
                {
                    if (!regTel.IsMatch(tbTelefonoResponsableTrafico.Text))
                    {
                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
                        errorProvider1.SetError(tbTelefonoResponsableTrafico, Errores.TELEFONO_NO_VALIDO);
                        valido = false;
                    }
                }
            }
            /////////////NOMBRE REPRESENTANTE
            if (!string.IsNullOrWhiteSpace(tbNombreRepresentanteVentas.Text))
            {
                if (!Validador.esAlfanumericoProveedor(tbNombreRepresentanteVentas.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Representante Ventas") + "\n";
                    errorProvider1.SetError(tbNombreRepresentanteVentas, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }
            /////////TELEFONO REPRESENTANTE
            if (!string.IsNullOrWhiteSpace(tbTelefonoRepresentanteVentas.Text))
            {
                if (tbTelefonoRepresentanteVentas.Text.Trim().Length < 8) {
                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
                    errorProvider1.SetError(tbTelefonoRepresentanteVentas, Errores.TELEFONO_NO_VALIDO_LONGITUD);
                    valido = false;
                }
                else
                {
                    if (!regTel.IsMatch(tbTelefonoRepresentanteVentas.Text))
                    {
                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
                        errorProvider1.SetError(tbTelefonoRepresentanteVentas, Errores.TELEFONO_NO_VALIDO);
                        valido = false;
                    }
                }
            }
            ///////////RFC
            if (string.IsNullOrWhiteSpace(tbRFC.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "RFC") + "\n";
                valido = false;
                errorProvider1.SetError(tbRFC, Errores.NO_VACIO);
            }
            else
            {
                if(tbRFC.Text.Trim().Length < 12){
                    alerta += Errores.RFC_LONGITUD_NO_VALIDA + "\n";
                    errorProvider1.SetError(tbRFC, Errores.RFC_LONGITUD_NO_VALIDA);
                    valido = false;
                }
                else if (!Validador.esAlfanumerico(tbRFC.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "RFC") + "\n";
                    errorProvider1.SetError(tbRFC, Errores.NO_ALFANUMERICO);
                    valido = false;
                }
                else {
                    if (!rfcEditar.Equals(tbRFC.Text.Trim())) {
                        Result<bool> res = iDatosFacturacion.existeRFC(tbRFC.Text);
                        if (res.isSuccess())
                        {
                            bool existe = res.getResult();
                            if (existe)
                            {
                                alerta += Errores.RFC_NO_DUPLICADO + "\n";
                                errorProvider1.SetError(tbRFC, Errores.RFC_NO_DUPLICADO);
                                valido = false;
                            }
                        }
                    }
                }
            }
            ////////////////RAZON SOCIAL
            /*if (string.IsNullOrWhiteSpace(tbRazonSocial.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
                valido = false;
                errorProvider1.SetError(tbRazonSocial, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacioPunto(tbRazonSocial.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Razón Social") + "\n";
                    errorProvider1.SetError(tbRazonSocial, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }*/
            ///////////CALLE
            /*if (string.IsNullOrWhiteSpace(tbCalle.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Calle") + "\n";
                valido = false;
                errorProvider1.SetError(tbCalle, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbCalle.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Calle") + "\n";
                    errorProvider1.SetError(tbCalle, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }*/
            /////////NO EXT
            if (string.IsNullOrWhiteSpace(tbNoExt.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Número Exterior") + "\n";
                valido = false;
                errorProvider1.SetError(tbNoExt, Errores.NO_VACIO);
            }
            //////////////CODIGO POSTAL
            if (string.IsNullOrWhiteSpace(tbCodigoPostal.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Postal") + "\n";
                valido = false;
                errorProvider1.SetError(tbCodigoPostal, Errores.NO_VACIO);
            }
            else
            {
                int cp;
                if (int.TryParse(tbCodigoPostal.Text, out cp))
                {
                    if (cp < 1)
                    {
                        alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Código Postal") + "\n";
                        errorProvider1.SetError(tbCodigoPostal, Errores.SOLO_ENTERO_POSITIVO);
                        valido = false;
                    }
                }
                else
                {
                    alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Código Postal") + "\n";
                    errorProvider1.SetError(tbCodigoPostal, Errores.SOLO_ENTERO_POSITIVO);
                    valido = false;
                }
            }
            ////////////COLONIA
            if (Convert.ToInt32(cmbColonia.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Colonia") + "\n";
                valido = false;
                errorProvider1.SetError(cmbColonia, Errores.NO_VACIO);
            }
            //////////CFDI
            if (Convert.ToInt32(cmbCFDI.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "CFDI") + "\n";
                valido = false;
                errorProvider1.SetError(cmbCFDI, Errores.NO_VACIO);
            }
            //////////REgimen
            if (Convert.ToInt32(cmbRegimenFiscal.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Regimen Fiscal") + "\n";
                valido = false;
                errorProvider1.SetError(cmbRegimenFiscal, Errores.NO_VACIO);
            }
            /////////////TELEFONO
            if (!string.IsNullOrWhiteSpace(tbTelefono.Text))
            {
                if (tbTelefono.Text.Trim().Length < 8)
                {
                    alerta += Errores.TELEFONO_NO_VALIDO_LONGITUD + "\n";
                    errorProvider1.SetError(tbTelefono, Errores.TELEFONO_NO_VALIDO_LONGITUD);
                    valido = false;
                }
                else
                {
                    if (!regTel.IsMatch(tbTelefono.Text))
                    {
                        alerta += Errores.TELEFONO_NO_VALIDO + "\n";
                        errorProvider1.SetError(tbTelefono, Errores.TELEFONO_NO_VALIDO);
                        valido = false;
                    }
                }
            }
            ////////////////CORREO ELECTRONICO
            if (!string.IsNullOrWhiteSpace(tbCorreoElectonico.Text))
            {
                Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                        @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
                if (Val.IsMatch(tbCorreoElectonico.Text.ToLower()))
                {
                    errorProvider1.SetError(tbCorreoElectonico, "");
                }
                else
                {
                    alerta += Errores.CORREO_NO_VALIDO + "\n";
                    valido = false;
                    errorProvider1.SetError(tbCorreoElectonico, Errores.CORREO_NO_VALIDO);
                }
            }


            if (!valido)
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return valido;
        }
        void tbClaveProveedor_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave= tbClaveProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Proveedores, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }
        void tbNombreProveedor_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorNombre();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = false;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }*/
        }
        private void consultarPorNombre()
        {
            string nombre = tbNombreProveedor.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                errorProvider1.SetError(tbNombreProveedor, "");
                Result<Proveedor> resultP = iProveedor.consultarPorNombre(nombre);
                if (resultP.isSuccess())
                {
                    Proveedor proveedor = resultP.getResult();
                    Result<DatosFacturacion> resultD = iDatosFacturacion.buscarPorId(proveedor.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        DatosFacturacion datosFacturacion = resultD.getResult();
                        cargarInformacion(proveedor, datosFacturacion);
                        chkActivo.Enabled = true;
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
            else
            {
                errorProvider1.SetError(tbNombreProveedor, Errores.NO_VACIO);
            }
        }
        void tbNombreProveedor_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string nombre = tbNombreProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Proveedores, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    nombre); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }
        public void consultarPorID(string id)//ID es el id del elemento que el usuario seleccione, en esta funcion realizarían la busqueda por ID de sus interfaces
        {
            Result<Proveedor> resultP = iProveedor.consultarPorId(Convert.ToInt32(id));
            if (resultP.isSuccess())
            {
                Proveedor proveedor = resultP.getResult();
                Result<DatosFacturacion> resultD = iDatosFacturacion.buscarPorId(proveedor.idDatosFacturacion);
                if (resultD.isSuccess())
                {
                    DatosFacturacion datosFacturacion = resultD.getResult();
                    cargarInformacion(proveedor, datosFacturacion);
                    chkActivo.Enabled = true;
                    limpiarErrores();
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
        public void cargarInformacion(Proveedor proveedor, DatosFacturacion datosFacturacion)
        {
            tbClaveProveedor.Text = proveedor.clave;
            tbClaveProveedor.Enabled = false;
            tbNombreProveedor.Text = proveedor.nombre;
            tbNombreProveedor.Enabled = false;
            chkActivo.Checked = proveedor.activo;
            tbNombreGerenteVentas.Text = proveedor.gerenteVentasNombre;
            tbTelefonoGerenteVentas.Text = proveedor.gerenteVentasTel;
            tbNombreResponsableTrafico.Text = proveedor.responsableTraficoNombre;
            tbTelefonoResponsableTrafico.Text = proveedor.responsableTraficoTel;
            tbNombreRepresentanteVentas.Text = proveedor.representanteVentasNombre;
            tbTelefonoRepresentanteVentas.Text = proveedor.representanteVentasTel;
            tbTelefono.Text = proveedor.telefono;
            //Datos Facturación
            tbRFC.Text = datosFacturacion.rfc;
            tbRazonSocial.Text = datosFacturacion.razonSocial;
            tbCalle.Text = datosFacturacion.calle;
            tbNoExt.Text = datosFacturacion.numExt.ToString();
            if(!datosFacturacion.numInt.Equals("0"))
                tbNoInt.Text = datosFacturacion.numInt;
            Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporId(datosFacturacion.idCP);
            if (resultCP.isSuccess())
            {
                CodigoPostal cp = resultCP.getResult();
                tbCodigoPostal.Text = cp.nombre.Trim();
                busquedaCPAnterior = cp.nombre.Trim();
                idCP = cp.idCP;
                cargarCombos(cp);
                cmbColonia.SelectedValue = datosFacturacion.idColonia;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Código Postal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            tbCorreoElectonico.Text = datosFacturacion.email;

            tbNombreGerenteVentas.ForeColor = Color.Black;
            tbTelefonoGerenteVentas.ForeColor = Color.Black;
            tbNombreResponsableTrafico.ForeColor = Color.Black;
            tbTelefonoResponsableTrafico.ForeColor = Color.Black;
            tbNombreRepresentanteVentas.ForeColor = Color.Black;
            tbTelefonoRepresentanteVentas.ForeColor = Color.Black;

            chkActivo.Enabled = true;
            editar = true;
            rfcEditar = datosFacturacion.rfc;
            btnGuardar.Text = "Actualizar";
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }
        void tbCodigoPostal_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                consultarCP();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }
        private void consultarCP()
        {
            string codigoPostal = tbCodigoPostal.Text.TrimStart().TrimEnd();
            if(codigoPostal.Length > 4)
                if (busquedaCPAnterior.Equals("") || !(busquedaCPAnterior.Equals(tbCodigoPostal.Text.Trim()))) {
                
                    busquedaCPAnterior = codigoPostal;
                    if (!string.IsNullOrWhiteSpace(codigoPostal))
                    {
                        errorProvider1.SetError(tbCodigoPostal, "");
                        Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporNombre(codigoPostal);
                        if (resultCP.isSuccess())
                        {
                            CodigoPostal cp = resultCP.getResult();
                            idCP = cp.idCP;
                            cargarCombos(cp);
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Código Postal"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        errorProvider1.SetError(tbCodigoPostal, Errores.NO_VACIO);
                    }
                }
            
        }
        private void cargarEstados() {
            //Cargar estados
            Result<List<Estado>> resultEstado = iCatalogosEstaticos.consultarCatalogoEstado();
            if (resultEstado.isSuccess())
            {
                List<Estado> lstEstados = resultEstado.getResult();
                cmbEstado.DataSource = lstEstados;
                cmbEstado.ValueMember = "idEstado";
                cmbEstado.DisplayMember = "nombre";
                cmbEstado.SelectedIndex = -1;

            }
            else
            {
                mensajeErrorCatalogos = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Estados") + "\n";
                errorCargar = true;
            }
        }
        private void cargarCombos(CodigoPostal cp)
        {
            

            cmbEstado.SelectedValue = cp.idEstado;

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
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Municipios"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Cargar colonias
            Result<List<Colonia>> resultColonia = iCatalogosEstaticos.consultarCatalogoColonia(cp.idCP);
            if (resultColonia.isSuccess())
            {
                List<Colonia> lstColonias = resultColonia.getResult();
                lstColonias.Insert(0, new Colonia(0, "-- Seleccione --"));
                cmbColonia.DataSource = lstColonias;
                cmbColonia.ValueMember = "idColonia";
                cmbColonia.DisplayMember = "nombre";
                cmbColonia.SelectedIndexChanged += cmb_SelectedIndexChanged;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Colonias"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
        void tbCorreoElectonico_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbCorreoElectonico.Text.Trim()))
            {
                Regex Val = new Regex(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                                        @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$");
                if (Val.IsMatch(tbCorreoElectonico.Text.ToLower()))
                {
                    errorProvider1.SetError(tbCorreoElectonico, "");
                }
                else
                {
                    errorProvider1.SetError(tbCorreoElectonico, Errores.CORREO_NO_VALIDO);
                }
            }
            else
            {
                errorProvider1.SetError(tbCorreoElectonico, "");
            }
        }
        void tbCodigoPostal_Leave(object sender, System.EventArgs e)
        {
            consultarCP();
        }
        private void tbClaveProveedor_Leave(object sender, EventArgs e)
        {
            consultarPorClave();
        }
        private void tbNombreProveedor_Leave(object sender, EventArgs e)
        {
            consultarPorNombre();
        }
        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(tb, "");
            }
        }
        private void tbRFC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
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
        private void validaCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (tb == tbRFC)
                {
                    string rfc = tb.Text.Trim();
                    if (rfc.Length < 13)
                    {
                        errorProvider1.SetError(tb, Errores.CORREO_NO_VALIDO);
                    }
                    else
                    {
                        errorProvider1.SetError(tb, "");
                    }
                }
                else if (tb == tbTelefono || tb == tbTelefonoGerenteVentas || tb == tbTelefonoRepresentanteVentas || tb == tbTelefonoResponsableTrafico) {
                    if (!string.IsNullOrWhiteSpace(tb.Text.Trim())) {
                        Val = new Regex(@"^[0-9()-]{1,20}?$");
                        if (!Val.IsMatch(tb.Text.Trim()))
                        {
                            errorProvider1.SetError(tb, Errores.TELEFONO_NO_VALIDO);
                        }
                        else
                        {
                            errorProvider1.SetError(tb, "");
                        }
                    }
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(tb.Text))
                        errorProvider1.SetError(tb, Errores.NO_VACIO);
                    else
                        errorProvider1.SetError(tb, "");
                }
            }
        }
        private void label21_Click(object sender, EventArgs e)
        {
            Process.Start("https://portalsat.plataforma.sat.gob.mx/ConsultaRFC/captcha.faces");
        }
    }
}