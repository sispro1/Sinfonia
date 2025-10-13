using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ICajaRepositorio
    {
        Result<Caja> consultarPorNoCaja(int noCaja, int idSucursal);
        Result<Caja> consultarPorNombre(string nombre, int idSucursal);
        Result<Caja> consultarPorId(int id);
        /// <summary>
        /// Obtener lista de cajas que perteneces a una sucursal.
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <returns>Lista de cajas</returns>
        Result<List<Caja>> consultarPorSucursal(int idSucursal);
        Result<List<Caja>> consultarCatalogoCompleto();
        Result<List<Caja>> consultarCatalogoCompletoPorSucursal(int idSucursal);
        Result<int> guardar(Caja caja);
        Result<int> actualizar(Caja caja);

        void actualizarVersion(int idCaja, String Version);
        /// <summary>
        /// Funcion que actualiza los folios modificados en base de datos
        /// </summary>
        /// <param name="caja">Modelo de caja</param>
        /// <param name="sqlConn"></param>
        /// <param name="sqlTrans"></param>
        /// <returns></returns>
        Result<int> actualizarFolio(Caja caja, SqlConnection sqlConn, SqlTransaction sqlTrans);
        /// <summary>
        /// Contar el efectivo que tiene la caja, si la caja es de mayoreo y no es un arqueo no se tomará en cuenta la morralla.
        /// </summary>
        /// <param name="idCaja"></param>
        /// <param name="esArqueo"></param>
        /// <returns>Efectivo que tiene la caja.</returns>
        Result<decimal> conteo(int idCaja, bool esArqueo);
        Result<bool> estaHabilitada(int idCaja);
        Result<bool> inhabilitarCaja(int idCaja);
       
    }
}
