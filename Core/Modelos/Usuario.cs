using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Usuario
    {
        public Usuario(int _idUsuario, string _nombre, string _clave, string _contrasena, int _idPerfil, int _idSucursal, int _idCajaActual, DateTime _fechaAlta, DateTime _ultimaSesion, bool _activo)
        {
            this.idUsuario = _idUsuario;
            this.nombre = _nombre;
            this.clave = _clave;
            this.contrasena = _contrasena;
            this.idPerfil = _idPerfil;
            this.idSucursal = _idSucursal;
            this.idCajaActual = _idCajaActual;
            this.fechaAlta = _fechaAlta;
            this.ultimaSesion = _ultimaSesion;
            this.activo = _activo;
        }
        public Usuario(int _idUsuario, string _nombre) : this(_idUsuario, _nombre, "", "",0,0,0, DateTime.Now, DateTime.Now, false) { }
        public Usuario(int _idUsuario, string _nombre, string _clave, string _contrasena, int _idPerfil, int _idSucursal, int _idCajaActual, DateTime _fechaAlta, bool _activo)
        {
            this.idUsuario = _idUsuario;
            this.nombre = _nombre;
            this.clave = _clave;
            this.contrasena = _contrasena;
            this.idPerfil = _idPerfil;
            this.idSucursal = _idSucursal;
            this.idCajaActual = _idCajaActual;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public Usuario(int _idUsuario, string _nombre, string _clave, string _contrasena, int _idPerfil, int _idSucursal, int _idCajaActual, DateTime _fechaAlta, bool _activo, DateTime _ultimaSesion, string _nombreCajero)
        {
            this.idUsuario = _idUsuario;
            this.nombre = _nombre;
            this.clave = _clave;
            this.contrasena = _contrasena;
            this.idPerfil = _idPerfil;
            this.idSucursal = _idSucursal;
            this.idCajaActual = _idCajaActual;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
            this.ultimaSesion = _ultimaSesion;
            this.nombreCajero = _nombreCajero;
        }

        public Usuario(string _nombreCajero,string _nombre, string _clave, string _contrasena, int _idPerfil, int _idSucursal, int _idCajaActual, bool _activo)
        {
            this.nombreCajero = _nombreCajero;
            this.nombre = _nombre;
            this.clave = _clave;
            this.contrasena = _contrasena;
            this.idPerfil = _idPerfil;
            this.idSucursal = _idSucursal;
            this.idCajaActual = _idCajaActual;
            this.activo = _activo;
        }

        public Usuario(string _nombre,string _clave, string _contrasena, int _idPerfil, int _idSucursal, int _idCajaActual, bool _activo)
        {
            this.nombre = _nombre;
            this.clave = _clave;
            this.contrasena = _contrasena;
            this.idPerfil = _idPerfil;
            this.idSucursal = _idSucursal;
            this.idCajaActual = _idCajaActual;
            this.activo = _activo;
            this.nombreCajero = nombreCajero;
        }

        public void setContrasena(String contrasena)
        {
            this.contrasena = contrasena;
        }

        public int idUsuario { get; private set; }
        public string nombre { get; private set; }
        public string nombreCajero { get; set; }
        public string clave { get; private set; }
        public string contrasena { get; private set; }
        public int idPerfil { get; private set; }
        public int idSucursal { get; private set; }
        public int idCajaActual { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public DateTime? ultimaSesion { get; private set; }
        public bool activo { get; private set; }
    }
}
