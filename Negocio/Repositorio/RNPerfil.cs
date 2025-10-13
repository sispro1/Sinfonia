using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
namespace Negocio.Repositorio
{
    public class RNPerfil
    {
        public static DataTable convertirListaPermisosADataTable(List<PerfilModuloPermiso> lPermisos){
            DataTable datatable = new DataTable();
            DataRow fila = null; ;
            int idModuloActual = lPermisos[0].idModulo;
            bool primeraFila = true;
            int nColumna = 0;

            datatable.Columns.Add("Modulos");
            foreach (PerfilModuloPermiso p in lPermisos) {
                if (idModuloActual == p.idModulo)
                {
                    if (primeraFila)
                        datatable.Columns.Add(p.nombrePermiso);

                    if (nColumna == 0)
                    {
                        fila = datatable.NewRow();
                        fila[nColumna] = p.nombreModulo;
                        nColumna++;
                        fila[nColumna] = obtenerTextoTipoPermiso(p.tipo);
                    }
                    else
                        fila[nColumna] = obtenerTextoTipoPermiso(p.tipo);
                    nColumna++;
                }else {
                    datatable.Rows.Add(fila);
                    nColumna = 0;
                    idModuloActual = p.idModulo;
                    primeraFila = false;

                    fila = datatable.NewRow();
                    fila[nColumna] = p.nombreModulo;
                    nColumna++;
                    fila[nColumna] = obtenerTextoTipoPermiso(p.tipo);
                    nColumna++;
                }
            }
            datatable.Rows.Add(fila);

            return datatable;
        }
        private static string obtenerTextoTipoPermiso(int tipo){
            string cadenaRetorno = "";

            switch (tipo) { 
                case 0:
                    cadenaRetorno = "NO";
                    break;
                case 1:
                    cadenaRetorno = "SÍ";
                    break;
                default:
                    cadenaRetorno = "";
                    break;
            }
            return cadenaRetorno;
        }
    }
}
