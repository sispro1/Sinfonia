using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Negocio.MovimientosAlmacen
{
    public class RNMovimientosAlmacen
    {
        const int _Consecutivo = 4;
        public void ReordenarArticulos(DataTable dtArticulos)
        {
            int i = 1;
            dtArticulos.Columns[_Consecutivo].ReadOnly = false;
            foreach (DataRow fila in dtArticulos.Rows)
            {
                fila.BeginEdit();
                fila["#"] = i;
                i++;
                fila.EndEdit();
            }
        }
    }
}
