using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.Auxiliares
{
    class ModeloBusquedaAvanzadaBD
    {
        public ModeloBusquedaAvanzadaBD(string _nombreTabla, string _nombreID, string _nombreCampoClave, string _nombreCampoDescripcion, string _nombreCampoActivo, bool _tieneCampoClave, string _nombreColumnaClave, string _nombreColumnaDescripcion) {
            nombreTabla = _nombreTabla;
            nombreID = _nombreID;
            nombreCampoClave = _nombreCampoClave;
            nombreCampoDescripcion = _nombreCampoDescripcion;
            nombreCampoActivo = _nombreCampoActivo;
            tieneCampoClave = _tieneCampoClave;
            nombreColumnaClave = _nombreColumnaClave;
            nombreColumnaDescripcion = _nombreColumnaDescripcion;
        }
        public string nombreTabla { get; private set; }
        public string nombreID { get; private set; }
        public string nombreCampoClave { get; private set; }
        public string nombreCampoDescripcion { get; private set; }
        public string nombreCampoActivo { get; private set; }
        public bool tieneCampoClave { get; private set; }
        public string nombreColumnaClave { get; private set; }
        public string nombreColumnaDescripcion { get; private set; }
    }
}
