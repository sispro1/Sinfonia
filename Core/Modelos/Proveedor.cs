using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Proveedor
    {
        public Proveedor()
        {}

        public Proveedor(int _idProveedor, string _clave, string _nombre, int _idDatosFacturacion, string _telefono, string _gerenteVentasNombre, string _gerenteVentasTel, string _responsableTraficoNombre, string _responsableTraficoTel, string _representanteVentasNombre, string _representanteVentasTel, DateTime _fechaAlta, bool _activo)
        {
            this.idProveedor = _idProveedor;
            this.clave = _clave;
            this.nombre = _nombre;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.telefono = _telefono;
            this.gerenteVentasNombre = _gerenteVentasNombre;
            this.gerenteVentasTel = _gerenteVentasTel;
            this.responsableTraficoNombre = _responsableTraficoNombre;
            this.responsableTraficoTel = _responsableTraficoTel;
            this.representanteVentasNombre = _representanteVentasNombre;
            this.representanteVentasTel = _representanteVentasTel;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public Proveedor(string _clave, string _nombre, int _idDatosFacturacion, string _telefono, string _gerenteVentasNombre, string _gerenteVentasTel, string _responsableTraficoNombre, string _responsableTraficoTel, string _representanteVentasNombre, string _representanteVentasTel, bool _activo)
        {
            this.clave = _clave;
            this.nombre = _nombre;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.telefono = _telefono;
            this.gerenteVentasNombre = _gerenteVentasNombre;
            this.gerenteVentasTel = _gerenteVentasTel;
            this.responsableTraficoNombre = _responsableTraficoNombre;
            this.responsableTraficoTel = _responsableTraficoTel;
            this.representanteVentasNombre = _representanteVentasNombre;
            this.representanteVentasTel = _representanteVentasTel;
            this.activo = _activo;
        }

        public Proveedor(string _clave, string _nombre, string _telefono, string _gerenteVentasNombre, string _gerenteVentasTel, string _responsableTraficoNombre, string _responsableTraficoTel, string _representanteVentasNombre, string _representanteVentasTel, bool _activo)
        {           
            this.clave = _clave;
            this.nombre = _nombre;
            this.telefono = _telefono;
            this.gerenteVentasNombre = _gerenteVentasNombre;
            this.gerenteVentasTel = _gerenteVentasTel;
            this.responsableTraficoNombre = _responsableTraficoNombre;
            this.responsableTraficoTel = _responsableTraficoTel;
            this.representanteVentasNombre = _representanteVentasNombre;
            this.representanteVentasTel = _representanteVentasTel;
            this.activo = _activo;
        }

        public Proveedor(int _idProveedor, string _clave, string _nombre, string _telefono, string _gVentas, string _gVentasTel, string _rTrafico, string _rTraficoTel, string _rVentas, string _rVentasTel, DateTime _fechaAlta, bool _activo, int _idDatosFacturacion, bool _recibeLibre)
        {
            this.idProveedor = _idProveedor;
            this.clave = _clave;
            this.nombre = _nombre;
            this.telefono = _telefono;
            this.gerenteVentasNombre = _gVentas;
            this.gerenteVentasTel = _gVentasTel;
            this.responsableTraficoNombre = _rTrafico;
            this.responsableTraficoTel = _rTraficoTel;
            this.representanteVentasNombre = _rVentas;
            this.representanteVentasTel = _rVentasTel;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
            this.idDatosFacturacion = _idDatosFacturacion;
            this.recibeLibre = _recibeLibre;
        }

        public int idProveedor { get; private set; }
        public string clave { get; private set; }
        public string nombre { get; private set; }
        public int idDatosFacturacion { get; private set; }
        public string telefono { get; private set; }
        public string gerenteVentasNombre { get; private set; }
        public string gerenteVentasTel { get; private set; }
        public string responsableTraficoNombre { get; private set; }
        public string responsableTraficoTel { get; private set; }
        public string representanteVentasNombre { get; private set; }
        public string representanteVentasTel { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
        public bool recibeLibre { get; private set; }
    }
}