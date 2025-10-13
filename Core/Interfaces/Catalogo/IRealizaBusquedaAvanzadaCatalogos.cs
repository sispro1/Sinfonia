using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Auxiliares;
using System.Data;

namespace Core.Interfaces
{
    public interface IRealizaBusquedaAvanzadaCatalogos
    {
        Result<DataTable> obtenerResultadosBusqueda(EsquemaBusquedaAvanzada catalogo, string captura, int sucursal);
        Result<DataTable> obtenerResultadosBusqueda(EsquemaBusquedaAvanzada catalogo, string captura);
        Result<DataTable> obtenerResultadosBusquedaArticuloPorProveedor(EsquemaBusquedaAvanzada catalogo, string captura, int idProveedor);
    }
}
