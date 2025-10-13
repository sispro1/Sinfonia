using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorCajaPuntoVenta
    {
        IVariablesConfiguracion iConfig;

        bool cajaBloqueada = false;
        decimal dineroEnCaja = 2000, montoAviso, montoBloqueo;
        public ControladorCajaPuntoVenta(IVariablesConfiguracion _iConfig)
        {
            iConfig = _iConfig;
            montoAviso = 2000; //Convert.ToDecimal(iConfig.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MONTO_AVISO_BLOQUEO_CAJA"));
            montoBloqueo = 3000; // Convert.ToDecimal(iConfig.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MONTO_BLOQUEO_CAJA"));
        }

        public void actualizarDineroEnCaja(decimal importe) {
            dineroEnCaja += importe;

            if(dineroEnCaja >= montoBloqueo){
                cajaBloqueada = true;
                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }else{
                if (dineroEnCaja >= montoAviso) {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                cajaBloqueada = false;
            }
        }
        /// <summary>
        /// Regresa true si la caja está bloqueada, false si no lo está
        /// </summary>
        /// <returns></returns>
        public bool cajaEstaBloqueada() {
            return cajaBloqueada;
        }


    }
}
