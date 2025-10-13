using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Preselector
{
    public class BusquedaPreselector
    {
        private IProveedorRepositorio iProveedor;
        private IPretransferenciaABC iPretransferencia;
        private IMovimientoAlmacenEncabezado iMovimientoAlmacen;
        private IOrdenCompraABC iOrdenCompra;
        private IFacturacionABC iFacturacion;

        public BusquedaPreselector(IProveedorRepositorio iProveedor,IPretransferenciaABC iPretransferencia,IMovimientoAlmacenEncabezado iMovimientoAlmacen,IOrdenCompraABC iOrdenCompra,IFacturacionABC iFacturacion){
            this.iProveedor = iProveedor;
            this.iPretransferencia = iPretransferencia;
            this.iMovimientoAlmacen = iMovimientoAlmacen;
            this.iOrdenCompra = iOrdenCompra;
            this.iFacturacion = iFacturacion;
        }

        public Result<Object> busquedaSimple(EsquemaMovimientosAlmacen movimiento, TextBox textBox)
        {
            Result<Object> result = null;
            switch (movimiento)
            {
                case EsquemaMovimientosAlmacen.Compra:
                    result = busquedaCompra(textBox.Name.Equals("tbBuscador1"), textBox.Text);
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    result = busquedaTransferenciaSucursalEntrada(textBox.Text);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    result = busquedaDevolucionCliente(textBox.Text);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    result = busquedaDevolucionProveedor(textBox.Text);
                    break;
            }

            return result;
        }

        public Result<Object> busquedaPorId(EsquemaMovimientosAlmacen movimiento, String id)
        {
            Result<Object> result = null;
            switch (movimiento)
            {
                case EsquemaMovimientosAlmacen.Compra:
                    result = busquedaCompra(Convert.ToInt32(id));
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    result = busquedaTransferenciaSucursalEntrada(id);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    result = busquedaDevolucionProveedor(id);
                    break;
            }

            return result;
        }

        private Result<Object> busquedaCompra(bool isBuscador1, String texto)
        {
            Result<Proveedor> res = null;

            if(isBuscador1){
                res = iProveedor.consultarPorClave(texto);
            }else{
                res = iProveedor.consultarPorNombre(texto);
            }            

            return new Result<Object>(res.getResult(),res.getError());
        }

        private Result<Object> busquedaTransferenciaSucursalEntrada(String texto)
        {
            Result<Pretransferencia> res = iPretransferencia.consultaPorFolio(texto);
            Result<Object> result = new Result<Object>(res.getResult(), res.getError());

            if (res.isSuccess())
            {
                if (res.getResult().id_estado != 1)
                {
                    result = new Result<object>(null, new Error(Errores.SIN_RESULTADOS, null));
                }
            }

            return result;
        }

        private Result<Object> busquedaDevolucionCliente(String texto)
        {
            List<MovimientoAlmacenEncabezado> list = new List<MovimientoAlmacenEncabezado>();
            Result<List<MovimientoAlmacenEncabezado>> res = null;
            Result<Core.Modelos.Facturacion> resFac = iFacturacion.consultaPorFolio(texto);

            if (resFac.isSuccess())
            {
                res = iMovimientoAlmacen.consultarInformacionPorFacturacionYTipo(resFac.getResult().id_facturacion,(int)EsquemaMovimientosAlmacen.Venta);

                return new Result<Object>(res.getResult(), res.getError());
            }
            else
            {
                Result<MovimientoAlmacenEncabezado> temp = iMovimientoAlmacen.consultarInformacionPorFolioYTipo(texto, (int)EsquemaMovimientosAlmacen.Venta);
                if (temp.isSuccess())
                {
                    list.Add(temp.getResult());
                }

                return new Result<Object>(list, temp.getError());                
            }
            
        }

        private Result<Object> busquedaDevolucionProveedor(String texto)
        {
            Result<MovimientoAlmacenEncabezado> res = iMovimientoAlmacen.consultarInformacionPorFolioYTipo(texto, (int)EsquemaMovimientosAlmacen.Compra);

            return new Result<Object>(res.getResult(), res.getError());
        }

        private Result<Object> busquedaCompra(int id)
        {
            Result<Proveedor> res = iProveedor.consultarPorId(id);            

            return new Result<Object>(res.getResult(), res.getError());
        }
        
    }
}
