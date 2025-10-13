using Core.Interfaces.CierreBase;
using Core.Interfaces.Monitoreo;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Auxiliares
{
    public class ControladorCierreBase
    {
        public String mensaje = "";
        public bool exito = true;
        public bool procesoTerminado = false;
        ICierreBase iCierre;
        IEvMon iEvMon;

        public ControladorCierreBase(ICierreBase iCierre, IEvMon _iEvMon){
            this.iCierre = iCierre;
            this.iEvMon = _iEvMon;
        }

        public string prevalidarCierre()
        {
            string msg = "";
            Result<string> res = iCierre.prevalidarCierre();
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }
            else
            { msg = res.getResult();  }

            return msg;
        }

        public string eliminarOfertas(int config)
        {
            string msg = "Ofertas eliminadas correctamente";
            Result<string> res = iCierre.eliminarOfertas(config);
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "Ofertas:\n" + msg;

            return msg;
        }

        public string eliminarPromociones(int todas)
        {
            string msg = "Promociones eliminadas correctamente";
            Result<string> res = iCierre.eliminarPromociones(todas);
            if (!res.isSuccess())
            {
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nPromociones:\n" + msg;

            return msg;
        }

        public string eliminarBitacoras(int confImpresion, int confAutorizacion)
        {
            string msg = "Bitácoras eliminadas correctamente";
            Result<string> res = iCierre.eliminarBitacoras(confImpresion, confAutorizacion);
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nBitacoras:\n" + msg;

            return msg;
        }


        public string eliminarOrdenesCompra(int config)
        {
            string msg = "Ordenes de Compra eliminadas correctamente";
            Result<string> res = iCierre.eliminarOrdenesCompra(config);
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nOrdenes de Compra:\n" + msg;

            return msg;
        }

        public string eliminarPretransferencias(int config)
        {
            string msg = "Pretransferencias eliminadas correctamente";
            Result<string> res = iCierre.eliminarPretransferencias(config);
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nPretransferencias:\n" + msg;

            return msg;
        }

        
        public string eliminarCotizaciones(int config, DateTime fecha)
        {
            string msg = "Cotizaciones eliminadas correctamente";
            Result<string> res = iCierre.eliminarCotizaciones(config, fecha);
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nCotizaciones:\n" + msg;

            return msg;
        }

        public string eliminarPremovimientos()
        {
            string msg = "Premovimientos eliminados correctamente";
            Result<string> res = iCierre.eliminarPremovimientos();
            if (!res.isSuccess())
            { 
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nPremovimientos:\n" + msg;

            return msg;
        }

        public string eliminarMovimientos()
        {
            string msg = "Movimientos eliminados correctamente";
            Result<string> res = iCierre.eliminarMovimientos();
            if (!res.isSuccess())
            {
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nMovimientos:\n" + msg;

            return msg; 
        }

        public string eliminarArticulosInactivos(int config)
        {
            string msg = "Artículos Inactivos eliminados correctamente";
            Result<string> res = iCierre.eliminarArticulosInactivos(config);
            if (!res.isSuccess())
            {
                msg = res.getError()._message;
                this.exito = false;
            }

            mensaje = mensaje + "\n\nArticulos Inactivos:\n" + msg;
            this.procesoTerminado = true;

            return msg;
        }

        public string eliminarMonitoreo() {
            string msg = "Monitoreo eliminados correctamente.";
            Result<bool> res = iEvMon.eliminarMonitoreosPorMaxDias(Sesion.usuario.idSucursal, "cierre_base");
            if (!res.isSuccess()) {
                msg = res.getError()._message;
                this.exito = false;
            }
            mensaje = mensaje + "\n\nMonitoreio:\n" + msg;
            this.procesoTerminado = true;

            return msg;
        }
    }
}
