using Camara;
using Core.Auxiliares;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WindowsForms.Monitoreo
{
    class RealizaMonitoreo
    {
        CamaraMonitoreo camara;
        BackgroundWorker bwMonitoreo;
        ModuloNivelSeguridad mod;
        ConfiguracionSeguridad config;
        IEvMon iEvMon;
        IEvMoniDetalle iEvMonDetalle;
        IModuloNivelSeguridad iModuloNivelSeguridad;
        IConfiguracionSeguridad iConfiguracionSeguridad;
        int idEvmon = -1;
        int idModulo = -1;

        public RealizaMonitoreo(IEvMon _iEvMon, IEvMoniDetalle _iEvMonDetalle, IModuloNivelSeguridad _iModuloNivelSeguridad, IConfiguracionSeguridad _iConfiguracionSeguridad)
        {
            iEvMon = _iEvMon;
            iEvMonDetalle = _iEvMonDetalle;
            iModuloNivelSeguridad = _iModuloNivelSeguridad;
            iConfiguracionSeguridad = _iConfiguracionSeguridad;
        }

        public string configurarMonitoreo(int _idModulo){
            string mensaje = "";
            idModulo = _idModulo;
            bwMonitoreo = new BackgroundWorker();
            bwMonitoreo.WorkerSupportsCancellation = true;
            camara = new CamaraMonitoreo();
            mod = obtenerModuloNivelMonitoreo();
            config = obtenerConfiguracionSeguridad();
            if (mod == null)
                mensaje += "No se han podido cargar los niveles de seguridad para el monitoreo.\n";
            if (config == null)
                mensaje += "No se han podido cargar las configuraciones para el monitoreo.\n";
            return mensaje;
        }

        /// <summary>
        /// Verifica si los modulos deben ser forzados a monitorear, si el nivel de sugirdad es distinto de nulo y que exita una camara conectada
        /// </summary>
        public bool existeError() {
            bool forzarMonitoreo = false;
            if (config != null)
                forzarMonitoreo = config.forzarModulos;
            return forzarMonitoreo && mod.segundosPorFoto > 0 && !camara.existeDispositivo();
        }

        public bool seDebeMonitorear() {
            if(mod != null && config != null)
                return mod.segundosPorFoto > 0 && config.monitoreoActivo;
            return false;
        }

        public void ejecutarMonitoreo() {
            bwMonitoreo.DoWork += new DoWorkEventHandler(bwMonitoreo_DoWork);
            bwMonitoreo.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwMonitoreo_RunWorkerCompleted);
            bwMonitoreo.ProgressChanged += new ProgressChangedEventHandler(bwMonitoreo_ProgressChanged);
            bwMonitoreo.RunWorkerAsync();
        }

        public void detenerMonitoreo()
        {
            if (bwMonitoreo != null)
                bwMonitoreo.CancelAsync();
        }
        public ModuloNivelSeguridad obtenerModuloNivelMonitoreo()
        {

            ModuloNivelSeguridad mod = null;
            if (idModulo != 0) {
                Result<ModuloNivelSeguridad> res = iModuloNivelSeguridad.obtenerModuloNivelSeguridad(idModulo);
                if (res.isSuccess())
                {
                    mod = res.getResult();
                }
            }
            return mod;
        }
        private ConfiguracionSeguridad obtenerConfiguracionSeguridad() {
            ConfiguracionSeguridad c = null;
            Result<ConfiguracionSeguridad> res = iConfiguracionSeguridad.obtenerConfiguracionSeguridad(Sesion.usuario.idSucursal);
            if (res.isSuccess()) {
                c = res.getResult();
            }
            return c;
        }

        private void bwMonitoreo_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            ModuloNivelSeguridad mod = obtenerModuloNivelMonitoreo();
            if (mod != null) {
                idEvmon = iniciarMonitoreo(mod);
                camara.iniciar();
                if (idEvmon != -1)
                {
                    if (mod.segundosPorFoto > 0)
                    {
                        do
                        {
                            if (worker.CancellationPending)
                            {
                                e.Cancel = true;
                                break;
                            }

                            byte[] foto = camara.capturar();
                            if (foto != null)
                            {
                                iEvMonDetalle.guardar(idEvmon, foto);
                            }
                            Thread.Sleep(mod.segundosPorFoto * 1000);
                        } while (true);
                    }
                }
            }
            e.Result = idEvmon;
        }
        private void bwMonitoreo_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
        }
        private void bwMonitoreo_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (idEvmon != -1) {
                camara.detener();
                finalizarMonitoreo(idEvmon);
            }
        }

        

        private int iniciarMonitoreo(ModuloNivelSeguridad mod) { 
            EvMon ev = new EvMon();
            ev.idSucursal = Sesion.usuario.idSucursal;
            ev.idCaja = Sesion.usuario.idCaja;
            ev.idUsuarioLogueado = Sesion.usuario.idUsuario;
            ev.idModulo = mod.idModulo;
            ev.idNivelSeguridad = mod.idNivelSeguridad;
            ev.intervalo = mod.segundosPorFoto;

            Result<int> result = ((IEvMon)ProveedorInterfacesEvmon.obtenerInterfaz<IEvMon>()).iniciarEvMon(ev);
            if (result.isSuccess())
            {
                return result.getResult();
            }
            else {
                return -1;
            }
        }
        
        private void finalizarMonitoreo(int idEvmon) {
            Result<bool> result = ((IEvMon)ProveedorInterfacesEvmon.obtenerInterfaz<IEvMon>()).finalizarEvMon(idEvmon);
        }
    }
}
