using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.MovimientosAlmacen
{
    /// <summary>
    /// Clase encargada de la gestion de los campos del encabezado
    /// </summary>
    class ConfiguradorCampos
    {
        List<Control> controles;
        EsquemaMovimientosAlmacen movimiento;
        EsquemaSelectorOrigen origen;
        public ConfiguradorCampos(List<Control> _controles, EsquemaMovimientosAlmacen _movimiento, EsquemaSelectorOrigen _origen) {
            controles = _controles;
            movimiento = _movimiento;
            origen = _origen;
        }
        /// <summary>
        /// Habilita o dehabilita los campos dependiendo del tipo de movimiento y del origen del selector
        /// </summary>
        public void configurarCampos(){
            habilitarCampos();
            switch (origen)
            {
                case EsquemaSelectorOrigen.Archivo:
                    modoArchivo();
                    break;
                case EsquemaSelectorOrigen.Consulta:
                    modoConsulta();
                    break;
                case EsquemaSelectorOrigen.Libre:
                    modoLibre();
                    break;
                case EsquemaSelectorOrigen.Origenes:
                    modoListaOrigenes();
                    break;
            }
        }
        /// <summary>
        /// Habilita campos que no sean readonly
        /// </summary>
        private void habilitarCampos()
        {
            foreach (Control c in controles)
            {
                if (c.GetType() == typeof(TextBox))
                {
                    if (!(((TextBox)c).ReadOnly || ((TextBox)c).Name.Equals("tbClave") || ((TextBox)c).Name.Equals("tbNombreProveedor")))
                    {
                        c.Enabled = true;
                    }
                }
                else {
                    c.Enabled = true;
                }
            }
        }
        /// <summary>
        /// Deshabilita controles para el modo consulta
        /// </summary>
        private void modoConsulta()
        {
            foreach (Control c in controles)
            {
                c.Enabled = false;
            }
        }
        /// <summary>
        /// Habilita o deshabilita controles del tipo de movimiento que permiten modo libre
        /// </summary>
        private void modoLibre()
        {
            foreach (Control c in controles)
            {
                switch (movimiento) { 
                    case EsquemaMovimientosAlmacen.Compra:
                        switch (c.Name)
                        {
                            case "tbCodigoAutorizacion":
                                c.Enabled = true;
                                break;
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "tbClave":
                                c.Enabled = true;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = true;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "tbClave":
                                c.Enabled = true;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = true;
                                break;
                        }
                        break;
                }
            }
        }
        /// <summary>
        /// Habilita o deshabilita controles del tipo de movimiento que permiten modo archivo
        /// </summary>
        private void modoArchivo()
        {
            foreach (Control c in controles)
            {
                switch (movimiento)
                {
                    case EsquemaMovimientosAlmacen.Compra:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "tbCodigoAutorizacion":
                                c.Enabled = true;
                                break;
                            case "tbClave":
                                c.Enabled = false;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = false;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "cmbSucursalOrigen":
                                c.Enabled = false;
                                break;
                            case "chkSoloProveedor":
                                c.Enabled = false;
                                break;
                            case "tbClave":
                                c.Enabled = false;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = false;
                                break;
                        }
                        break;
                }
            }
        }
        /// <summary>
        /// Habilita o deshabilita controles del tipo de movimiento que permiten modo origenes
        /// </summary>
        private void modoListaOrigenes()
        {
            foreach (Control c in controles)
            {
                switch (movimiento)
                {
                    case EsquemaMovimientosAlmacen.Compra:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "tbCodigoAutorizacion":
                                c.Enabled = true;
                                break;
                            case "tbClave":
                                c.Enabled = false;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = false;
                                break;
                            case "cmbAlmacen":
                                c.Enabled = true;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "cmbSucursalOrigen":
                                c.Enabled = false;
                                break;
                            case "chkSoloProveedor":
                                c.Enabled = false;
                                break;
                            case "tbClave":
                                c.Enabled = false;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = false;
                                break;
                            case "cmbAlmacen":
                                c.Enabled = true;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.DevolucionCliente:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "cmbAlmacen":
                                c.Enabled = true;
                                break;
                        }
                        break;
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        switch (c.Name)
                        {
                            case "tbReferencia":
                                c.Enabled = false;
                                break;
                            case "tbClave":
                                c.Enabled = false;
                                break;
                            case "tbNombreProveedor":
                                c.Enabled = false;
                                break;
                            case "cmbAlmacen":
                                c.Enabled = true;
                                break;
                        }
                        break;
                }
            }
        }
    }
}
