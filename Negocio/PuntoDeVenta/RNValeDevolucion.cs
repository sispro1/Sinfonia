using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.PuntoDeVenta
{
    public class RNValeDevolucion
    {
        public enum respuestaValidarValeDev{
            VALIDO,
            MONTO_INSUFICIENTE,
            NO_SUCURSAL,
            YA_USADO,
            YA_AGREGADO,
            ERROR
        }
        public static respuestaValidarValeDev validarValeDevolcion(decimal importe, ValeDevolucion vale = null, ValeDevolucionTransaccion valeTrans = null) {
            int idSucursal = 0;
            bool aplicado = true;
            decimal monto = 0;

            if (vale != null) {
                idSucursal = vale.idSucursal;
                aplicado = vale.aplicado;
                monto = vale.monto;
            }else if(valeTrans != null){
                idSucursal = valeTrans.idSucursal;
                aplicado = valeTrans.aplicado;
                monto = valeTrans.importe;
            }
            
            if(Sesion.usuario.idSucursal != idSucursal){
                return respuestaValidarValeDev.NO_SUCURSAL;
            }

            if (aplicado) {
                return respuestaValidarValeDev.YA_USADO;
            }

            if(importe > monto){
                return respuestaValidarValeDev.MONTO_INSUFICIENTE;
            }

            return respuestaValidarValeDev.VALIDO;
        }
    }
}
