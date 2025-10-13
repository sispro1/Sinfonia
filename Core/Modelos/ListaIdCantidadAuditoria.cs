using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Core.Modelos
{
    public class ListaIDsCantidadAuditoria
    {
        public ListaIDsCantidadAuditoria(int _id, decimal _cantidad, int _almacen, int _auditoriaDetalle)
        {
            this.id = _id;
            this.cantidad = _cantidad;
            this.almacen = _almacen;
            this.id_auditoriaDetalle = _auditoriaDetalle;
        }

        public int id { get; private set; }
        public decimal cantidad { get; private set; }
        public int almacen { get; private set; }

        public int id_auditoriaDetalle { get; private set; }
    }
}