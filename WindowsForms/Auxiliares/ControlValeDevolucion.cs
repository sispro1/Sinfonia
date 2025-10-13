using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Auxiliares
{
    public class ControlValeDevolucion
    {
        static IValeDevolucion iVale = new DAOValeDevolucion();
        public static void guardar(int idMovimiento, String folio, decimal monto, int idCliente, int idUsuarioAutorizo)
        {
            int idSucursal = Sesion.usuario.idSucursal;
            int idCaja = Sesion.usuario.idCaja;
            int idDevolucion = idMovimiento;
            int idClient = idCliente;
            int idUsuarioLogueado = Sesion.usuario.idUsuario;

            ValeDevolucion vale = new ValeDevolucion(idSucursal, idCaja, idDevolucion, folio, monto, idClient, idUsuarioLogueado, idUsuarioAutorizo);
            Result<int> res = iVale.guardar(vale);
            if (!res.isSuccess())
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int aplicar(String folio, decimal monto)
        {
            Result<int> res = iVale.aplicarVale(folio, monto);
            if (res.isSuccess())
            {
                int id = res.getResult();
                return id == 0 ? -1 : id;
            }
            else
            {
                return -1;
            }
        }

    }
}
