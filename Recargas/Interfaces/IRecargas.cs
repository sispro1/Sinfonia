using Core.Modelos;
using Recargas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Recargas.Interfaces
{
    public interface IRecargas
    {
        String pedirIDTransaction();
        XDocument realizarTransaction(String idRequest, String skuCode, String opAccount, decimal monto);
        XDocument consultarTransaction(String requestID);
        ProductList obtenerProductos();
        EsquemaCodigoRespuesta completarRecarga(ProductoRecargas prod, String celular);
    }
}
