using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using FabricaEnlaceBanco.Conexiones;
using FabricaEnlaceBanco.Interfaces;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FabricaEnlaceBanco.Controladores.Bancomer
{
    public class ControladorBancomer: IEnlaceBancomer
    {
        IMensajesEnPuntoVenta iConexion;
        ConexionBancomer bancomer;
        public ControladorBancomer(IMensajesEnPuntoVenta _iConexion) {
            iConexion = _iConexion;
            bancomer = new ConexionBancomer(iConexion, new DAOSucursal());
        }
        public Result<bool> realizaConexionInicial() {
            return bancomer.establerConexion();
        }
        public Result<ResultBancos> realizaTransaccion(FormaDePago formaPago, decimal monto, decimal comision)
        {
            return bancomer.realizaTransaccion(TipoTransaccionBancomer.venta, formaPago, monto, comision);
        }
        public Result<string> cargarLlaves() {
            return bancomer.cargaLLavesManual();
        }
    }
}
