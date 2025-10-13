using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Core.Modelos
{
    public class Recarga
    {
        public int idRecarga { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public String descripcionProducto { get; private set; }
        public Decimal monto { get; private set; }
        public String telefono { get; private set; }
        public int idMovimientoAlmacen { get; private set; }
        public String folio { get; private set; }
        public int idSaldoPago { get; private set; }
        public int idEstatus { get; private set; }
        public String descripcionEstatus { get; private set; }
        public String detalleEstatus { get; private set; }
        public String autorizacion { get; private set; }
        public DateTime fecha { get; private set; }
        public int idUsuario { get; private set; }
        public String idTransaccion { get; private set; }
        public ProductoRecargas productoRecargas { get; private set; }

        public Recarga(int idRecarga, int idSucursal, int idCaja, String descripcionProducto, Decimal monto, String telefono, int idMovimientoAlmacen, String folio, int idSaldoPago, int idEstatus, String descripcionEstatus, String detalleEstatus, String autorizacion, DateTime fecha, int idUsuario)
        {
            this.idRecarga = idRecarga;
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.descripcionProducto = descripcionProducto;
            this.monto = monto;
            this.telefono = telefono;
            this.idMovimientoAlmacen = idMovimientoAlmacen;
            this.folio = folio;
            this.idSaldoPago = idSaldoPago;
            this.idEstatus = idEstatus;
            this.descripcionEstatus = descripcionEstatus;
            this.detalleEstatus = detalleEstatus;
            this.autorizacion = autorizacion;
            this.fecha = fecha;
            this.idUsuario = idUsuario;
        }

        public Recarga(int idSucursal, int idCaja, String descripcionProducto, Decimal monto, String telefono, int idUsuario)
        {
            this.idSucursal = idSucursal;
            this.idCaja = idCaja;
            this.descripcionProducto = descripcionProducto;
            this.monto = monto;
            this.telefono = telefono;
            this.idUsuario = idUsuario;
        }

        public Recarga(Sesion sesion, ProductoRecargas productoRecarga, String telefono)
        {
            this.productoRecargas = productoRecarga;
            this.idSucursal = sesion.idSucursal;
            this.idCaja = sesion.idCaja;
            this.descripcionProducto = productoRecargas.name;
            this.monto = productoRecargas.monto;
            this.telefono = telefono;
            this.idUsuario = sesion.idUsuario;
        }

        public void setIdTransaccion(String idTransaccion)
        {
            this.idTransaccion = idTransaccion;
        }

        public void complete(String folio, int idSaldoPago, int idEstatus, String descripcionEstatus, String detalleEstatus, String autorizacion)
        {
            this.folio = folio;
            this.idSaldoPago = idSaldoPago;
            this.idEstatus = idEstatus;
            this.descripcionEstatus = descripcionEstatus;
            this.detalleEstatus = detalleEstatus;
            this.autorizacion = autorizacion;
        }

        public void complete(XDocument xDoc)
        {
            this.idSaldoPago = Convert.ToInt32(xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "transaction_id").Value);
            this.idEstatus = Convert.ToInt32(xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "rcode").Value);
            this.descripcionEstatus = xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "rcode_description").Value;
            this.detalleEstatus = xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "rcode_detail").Value;
            this.autorizacion = xDoc.Descendants().SingleOrDefault(p => p.Name.LocalName == "op_authorization").Value;
        }

        public void setFolio(String folio)
        {
            this.folio = folio;
        }

        public void setIdRecarga(int idRecarga)
        {
            this.idRecarga = idRecarga;
        }
    }
}
