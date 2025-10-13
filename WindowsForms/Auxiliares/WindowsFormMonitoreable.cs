using Core.Auxiliares;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using Repositorio.Monitoreo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Monitoreo;

namespace WindowsForms.Auxiliares
{
    public class WindowsFormMonitoreable: Form 
    {
        RealizaMonitoreo realizaMonitoreo;
        public WindowsFormMonitoreable() { 
        
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            realizaMonitoreo = new RealizaMonitoreo(
                    ((IEvMon)ProveedorInterfacesEvmon.obtenerInterfaz<IEvMon>()),
                    ((IEvMoniDetalle)ProveedorInterfacesEvmon.obtenerInterfaz<IEvMoniDetalle>()),
                    ((IModuloNivelSeguridad)ProveedorInterfacesEvmon.obtenerInterfaz<IModuloNivelSeguridad>()),
                    ((IConfiguracionSeguridad)ProveedorInterfacesEvmon.obtenerInterfaz<IConfiguracionSeguridad>()));
            if (FormsMonitoreablesIndependientes.monitorearDesdeInicio(this.Name))
            {
                iniciarMonitoreo(ModulosUtils.obtenerModuloDesdeNombreWF(this.Name));
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            terminarMonitoreo();
            base.OnFormClosing(e);
        }

        public void iniciarMonitoreo(int idModulo)
        {
            string mensaje = realizaMonitoreo.configurarMonitoreo(idModulo);
            if (mensaje.Equals(""))
            {
                if (realizaMonitoreo.seDebeMonitorear())
                {
                    if (realizaMonitoreo.existeError())
                    {
                        MessageBox.Show("No se ha podido detectar una camara, por favor conectala para continuar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                    else
                    {
                        realizaMonitoreo.ejecutarMonitoreo();
                    }
                }
            }
            else {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        public void terminarMonitoreo()
        {
            if (realizaMonitoreo != null)
            {
                realizaMonitoreo.detenerMonitoreo();
            }
        }
    }
}
