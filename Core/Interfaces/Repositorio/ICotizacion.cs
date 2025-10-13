using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ICotizacion
    {
        Result<DataTable> consultaCotizacionPorClienteDataTable(String comodin);
        Result<int> guardarCotizacion(Cotizacion cotizacion, List<CotizacionDetalle> lstArticulosCotizacionDetalle);
        Result<List<ArticuloPuntoVenta>> consultaArticulosCotizacionParaPuntoVenta(int idCotizacion);
        Result<bool> quitarCotizacionApartada(int idCotizacion);
        Result<DataTable> consultaCotizacionPorDefualt();
    }
}
