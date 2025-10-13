using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IDatosFacturacion
    {
        Result<DatosFacturacion> buscarPorId(int id);
        Result<List<DatosFacturacion>> consultarCatalogoCompleto();    
        Result<int> guardar(DatosFacturacion df);
        Result<int> actualizar(DatosFacturacion df, string clave);
        Result<DatosFacturacion> buscarPorRFC(string rfc);
        Result<int> actualizarPorIdDatosFacturacion(DatosFacturacion df, int idDatosFacturacion);
        Result<DatosFacturacion> buscarPorRazonSocial(string razon);
        Result<bool> existeRFC(string rfc);
        Result<DatosFacturacion> buscarPorIdCliente(int idCliente);
        Result<String> eliminarDatosFacturacion(int idDatosFacturacion);
    }
}
