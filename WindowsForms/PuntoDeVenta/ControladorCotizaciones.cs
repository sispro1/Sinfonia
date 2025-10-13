using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorCotizaciones
    {
        ICotizacion iContizacion;
        List<ArticuloPuntoVenta> listaArticulosCotizacion;
        int idCotizacion = 0;
        public ControladorCotizaciones(ICotizacion _iCotizacion) {
            iContizacion = _iCotizacion;
        }
        /// <summary>
        /// Abre venta para busqueda de cotizacion, regresa lista de articulos de la cotizacion seleccionada, en caso de no seleccionar cotizacion se regresará una lista vacía
        /// </summary>
        /// <returns></returns>
        public List<ArticuloPuntoVenta> abrirBusquedaCotizacion() {
            listaArticulosCotizacion = new List<ArticuloPuntoVenta>();
            WFBusquedaCotizacion wf = new WFBusquedaCotizacion(iContizacion);
            wf.elementoSeleccionado += recibeIDCotizacion;
            wf.StartPosition = FormStartPosition.CenterScreen;
            wf.ShowDialog();
            return listaArticulosCotizacion;
        }
        public void recibeIDCotizacion(string id) {
            Result<List<ArticuloPuntoVenta>> res = iContizacion.consultaArticulosCotizacionParaPuntoVenta(Convert.ToInt32(id));
            if (res.isSuccess())
            {
                listaArticulosCotizacion = res.getResult();
                idCotizacion = Convert.ToInt32(id);
            }
        }
        public int obtenerIdCotizacion()
        { return idCotizacion; }
        public void establecerIdContizacion(int _idCotizacion)
        { idCotizacion = _idCotizacion; }
    }
}
