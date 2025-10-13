using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using FabricaEnlaceBanco.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Auxiliares;
using FabricaEnlaceBanco.Controladores.Bancomer;
using FabricaEnlaceBanco.Controladores.Santander;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.PuntoDeVenta;
using Repositorio.PuntoDeVenta;

namespace FabricaEnlaceBanco.Controladores
{
    public class ControladorEnlaces : IEnlaceBanco
    {
        IMensajesEnPuntoVenta iConexion;
        ITransaccionBanco iTransBanco;
        IUsuarioSantander iUSantander;
        IVariablesConfiguracion iVarConf;
        BancosEnlace banco;
        ControladorBancomer controladorBancomer;
        ControladorSantander controladorSantander;
        List<ListaIDs> lstIDstransacciones = new List<ListaIDs>();
        public ControladorEnlaces(IMensajesEnPuntoVenta _iConexion, ITransaccionBanco _iTransBanco, IUsuarioSantander _iUSantander, IVariablesConfiguracion _iVarConf, BancosEnlace _banco)
        {
            iConexion = _iConexion;
            iTransBanco = _iTransBanco;
            iUSantander = _iUSantander;
            iVarConf=_iVarConf;
            banco = _banco;
            if (_banco == BancosEnlace.Bancomer)
                controladorBancomer = new ControladorBancomer(iConexion);
            else if (_banco == BancosEnlace.Santander)
                controladorSantander = new ControladorSantander(iConexion, iUSantander, iVarConf);
        }

        public Result<bool> realizaEnlanceBanco()
        {
            Result<bool> res = new Result<bool>(false, null);
            switch (banco)
            {
                case BancosEnlace.Bancomer:
                    res = controladorBancomer.realizaConexionInicial();
                    if (!res.isSuccess())
                    {
                        iConexion.mostrarMensajeError(res.getError());
                    }
                    break;
                case BancosEnlace.Santander:
                    res = controladorSantander.conexionInicial();
                    if (!res.isSuccess())
                    {
                        iConexion.mostrarMensajeError(res.getError());
                    }
                    break;
                default:
                    res = new Result<bool>(false, new Error(Errores.BANCO_NO_EXISTENTE, "realizaEnlaceBanco"));
                    break;
            }
            return res;
        }
        public Result<ResultBancos> realizaTransaccion(Core.Modelos.FormaDePago formaPago, decimal monto, decimal comision)
        {
            Result<ResultBancos> res = new Result<ResultBancos>(null, null);
            switch (banco)
            {
                case BancosEnlace.Bancomer:
                    res = controladorBancomer.realizaTransaccion(formaPago, monto, comision);
                    break;
                case BancosEnlace.Santander:
                    res = controladorSantander.realizaTransaccion(formaPago, monto, comision);
                    break;
                default:
                    res = new Result<ResultBancos>(null, new Error(Errores.BANCO_NO_EXISTENTE, "realizaEnlaceBanco"));
                    break;
            }
            if (res.isSuccess())
            {
                TransaccionBanco transBanco = res.getResult().transaccionBanco;
                Result<int> resTB = iTransBanco.guardar(transBanco);
                if (resTB.isSuccess())
                {
                    res.getResult().transaccionBanco.idTransaccion = resTB.getResult();
                    lstIDstransacciones.Add(new ListaIDs(resTB.getResult()));
                }
                else
                    res = new Result<ResultBancos>(null, resTB.getError());
            }
            else
                res = new Result<ResultBancos>(res.getResult(), res.getError());
            return res;
        }
        public Result<ResultBancos> reimprimirVoucher(string numeroOperacion)
        {
            Result<ResultBancos> res = new Result<ResultBancos>(null, null);
            switch (banco)
            {
                case BancosEnlace.Bancomer:
                    break;
                case BancosEnlace.Santander:
                    res = controladorSantander.reimprimirVoucher(numeroOperacion);
                    if (!res.isSuccess())
                        iConexion.mostrarMensajeError(res.getError());
                    break;
                default:
                    res = new Result<ResultBancos>(null, new Error(Errores.BANCO_NO_EXISTENTE, "realizaEnlaceBanco"));
                    break;
            }
            return res;
        }
        public List<ListaIDs> obtenerIDsTransacciones()
        { return lstIDstransacciones; }
        public void limpiarIDsTransacciones()
        { lstIDstransacciones.Clear(); }
    }
}
