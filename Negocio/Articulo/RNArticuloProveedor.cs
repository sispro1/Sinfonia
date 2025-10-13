using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Interfaces.Articulo;
using Core.Modelos;
using Core.Extensiones;

namespace Negocio.Articulo
{
    public class RNArticuloProveedor
    {
        public static List<ArticuloProveedor> organizarPrioridades(List<ArticuloProveedor> listProv){
            List<ArticuloProveedor> listaResult = new List<ArticuloProveedor>();
            ArticuloProveedor ap;
            for (int i = 0; i < listProv.Count; i++) {
                ap = new ArticuloProveedor(
                        listProv[i].idArticuloProveedor,
                        listProv[i].idArticulo,
                        listProv[i].idProveedor,
                        i + 1,
                        Herramientas.truncar(listProv[i].costo,4)
                    );
                listaResult.Add(ap);
            }
            return listaResult;
        }
    }
}
