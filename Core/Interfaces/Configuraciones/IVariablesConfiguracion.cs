using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Configuraciones
{
    public interface IVariablesConfiguracion
    {
        Result<VariableConfiguracion> obtenerVariable(int idSucursal, int idCaja, string nombre);
        Result<VariableConfiguracion> obtenerVariableSN(int idSucursal, string nombre);
        Result<VariableConfiguracion> obtenerVariableSN(string nombre);
        Result<List<VariableConfiguracion>> obtenerVariablesPorCaja(int idSucursal, int idCaja);
        Result<int> guardar(int idVariableConfig, string valor);

        void guardarN(string nombre, string valor);

        Result<int> crearVariablesConfiguracion(int idCaja, int idSucursal);
        Result<int> crearVariablesConfiguracionGlobales(int idSucursal);
        Result<List<VariableConfiguracion>> obtenerVariablesGlobales(int idSucursal);
    }
}
