using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Extensiones;

namespace WindowsForms.MovimientosAlmacen
{
    public class ValidadorEncabezado
    {
        private List<Control> controles;
        private ErrorProvider proveedorErrores;
        private EsquemaSelectorOrigen origen;
        public ValidadorEncabezado(List<Control> _controles, ErrorProvider _proveedorErrores, EsquemaSelectorOrigen _origen) {
            controles = _controles;
            proveedorErrores = _proveedorErrores;
            origen = _origen;
        }
        public string camposValidos(bool soloProveedor, int idCliente, int premovimiento)
        {
            string mensaje = "";
            string vacio = "";
            bool transferenciaAlmacenes = false;
            int almacenOrigen = 0;
            int almacenDestino = 0;
            foreach (Control c in controles)
            {
                switch(c.Name){
                    case "tbTipoMov":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Tipo Movimiento");
                        break;
                    case "tbFolio":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Folio");
                        break;
                    //case "tbFecha":
                    //    mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Fecha");
                    //    break;
                    case "tbUsuario":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Usuario");
                        break;
                    case "tbReferencia":
                        if(origen != EsquemaSelectorOrigen.Libre)
                            mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Referencia");
                        break;
                    case "tbFolioFiscal":
                        vacio = c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Folio Fiscal");
                        if (string.IsNullOrWhiteSpace(vacio))
                            mensaje += c.ValidaAlfanumerico(proveedorErrores).Replace(":campo", "Folio Fiscal");
                        else
                            mensaje += vacio;
                        break;
                    case "cmbAlmacen":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Almacen");
                        break;
                    case "tbCaja":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Caja");
                        break;
                    //case "tbObservaciones":
                    //    //vacio = c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Observaciones");
                    //    if (!string.IsNullOrWhiteSpace(c.Text))
                    //        mensaje += c.ValidaAlfanumericoConEspacio(proveedorErrores).Replace(":campo", "Observaciones");
                    //    break;
                    case "tbClave":
                        if (soloProveedor)
                        {
                            mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Clave");
                        }
                        break;
                    case "tbNombreProveedor":
                        if (soloProveedor)
                        {
                            mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Nombre Proveedor");
                        }
                        break;
                    case "tbCodigoAutorizacion":
                        vacio = c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Número De Factura");
                        if (string.IsNullOrWhiteSpace(vacio))
                            mensaje += c.ValidaAlfanumerico(proveedorErrores).Replace(":campo", "Número De Factura");
                        else
                            mensaje += vacio;
                        break;
                    case "chkSoloProveedor":
                        
                        break;
                   
                    case "cmbAlmacenOrigen":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Almacen Origen");
                        almacenOrigen = Convert.ToInt32(((ComboBox)c).SelectedValue);
                        transferenciaAlmacenes = true;
                        break;
                    case "cmbAlmacenDestino":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Almacen Destino");
                        almacenDestino = Convert.ToInt32(((ComboBox)c).SelectedValue);
                        transferenciaAlmacenes = true;
                        break;
                    case "tbCliente":
                        if (c.Visible == true)
                        {
                            vacio = c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Cliente");
                            mensaje += vacio;
                            if (string.IsNullOrWhiteSpace(vacio))
                            {
                                string m = c.ValidaAlfanumericoConEspacio(proveedorErrores).Replace(":campo", "Cliente");
                                mensaje += m;
                                if (m.Equals(""))
                                {
                                    if (idCliente == 0)
                                    {
                                        mensaje += Errores.CLIENTE_NO_EXISTE.Replace(":cliente", ((TextBox)c).Text);
                                        proveedorErrores.SetError(c, Errores.CLIENTE_NO_EXISTE.Replace(":cliente", ((TextBox)c).Text));
                                    }

                                }
                            }
                        }
                        break;
                    case "cmbTipo":
                        if (c.Visible == true)
                        {
                            vacio = c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Tipo");
                            mensaje += vacio;
                        }
                        break;
                    case "cmbSucursalDestino":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Sucursal Destino");
                        break;
                    case "cmbSucursalOrigen":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Sucursal Origen");
                        break;
                    case "tbAlmacenes":
                        mensaje += c.ValidaCampoVacio(proveedorErrores).Replace(":campo", "Almacenes");
                        break;
                }
            }
            if (transferenciaAlmacenes)
            {
                if (almacenOrigen == almacenDestino)
                {
                    mensaje += Errores.ALMACENES_NO_IGUALES;
                }
            }
            return mensaje.Replace(".",".\n");
        }
        public void establecerSelectorOrigen(EsquemaSelectorOrigen _origen) {
            this.origen = _origen;
        }
    }
}
