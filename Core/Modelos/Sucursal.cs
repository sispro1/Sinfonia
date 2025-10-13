using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Sucursal
    {

        public Sucursal(String claveSucursal, String nombre, 
                        int idZona, string direccionIp, string nombreDb,
                        string usuarioBD, string password, bool activo, string afiliacionBancomer)
        {

            if (string.IsNullOrWhiteSpace(claveSucursal))
                throw new ArgumentException("El parámetro claveSucursal es obligatorio y no puede ser una cadena vacía", claveSucursal);

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El parámetro (nombre) es obligatorio y no puede ser una cadena vacía", nombre);

            if (string.IsNullOrWhiteSpace(direccionIp))
                throw new ArgumentException("El parámetro (direccionIp) es obligatorio y no puede ser una cadena vacía", direccionIp);

            if (string.IsNullOrWhiteSpace(usuarioBD))
                throw new ArgumentException("El parámetro (usuarioB)d es obligatorio y no puede ser una cadena vacía", usuarioBD);

            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("El parámetro (password) es obligatorio y no puede ser una cadena vacía", password);

            if (!Validador.esNumerico(afiliacionBancomer)) throw new ArgumentException("El parámetro (afiliacionBancomer) debe ser numérico", afiliacionBancomer);

            this.ClaveSucursal = claveSucursal;
            this.DireccionIp = direccionIp;
            this.IdZona = idZona;
            this.Nombre = nombre;
            this.NombreBD = nombreDb;
            this.Password = password;
            this.UsuarioBD = usuarioBD;
            this.Activo = activo;
            this.AfiliacionBancomer = afiliacionBancomer;

        }
        public Sucursal(String claveSucursal, String nombre,
                        int idZona, string direccionIp, string nombreDb,
                        string usuarioBD, string password, string afiliacionBancomer)
        {

            if (string.IsNullOrWhiteSpace(claveSucursal))
                throw new ArgumentException("El parámetro claveSucursal es obligatorio y no puede ser una cadena vacía", claveSucursal);

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El parámetro (nombre) es obligatorio y no puede ser una cadena vacía", nombre);

            if (string.IsNullOrWhiteSpace(direccionIp))
                throw new ArgumentException("El parámetro (direccionIp) es obligatorio y no puede ser una cadena vacía", direccionIp);

            if (string.IsNullOrWhiteSpace(usuarioBD))
                throw new ArgumentException("El parámetro (usuarioB)d es obligatorio y no puede ser una cadena vacía", usuarioBD);

            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("El parámetro (password) es obligatorio y no puede ser una cadena vacía", password);

            if (!Validador.esNumerico(afiliacionBancomer)) throw new ArgumentException("El parámetro (afiliacionBancomer) debe ser numérico", afiliacionBancomer);

            this.ClaveSucursal = claveSucursal;
            this.DireccionIp = direccionIp;
            this.IdZona = idZona;
            this.Nombre = nombre;
            this.NombreBD = nombreDb;
            this.Password = password;
            this.UsuarioBD = usuarioBD;
            this.AfiliacionBancomer = afiliacionBancomer;

        }
        public Sucursal(int idSucursal, String claveSucursal, String nombre,
                       int idZona, string direccionIp, string nombreDb,
                       string usuarioBD, string password, DateTime fechaAlta,
                       bool activo, string afiliacionBancomer)
        {

            if (string.IsNullOrWhiteSpace(claveSucursal))
                throw new ArgumentException("El parámetro claveSucursal es obligatorio y no puede ser una cadena vacía", claveSucursal);

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El parámetro (nombre) es obligatorio y no puede ser una cadena vacía", nombre);

            if (string.IsNullOrWhiteSpace(direccionIp))
                throw new ArgumentException("El parámetro (direccionIp) es obligatorio y no puede ser una cadena vacía", direccionIp);

            if (string.IsNullOrWhiteSpace(usuarioBD))
                throw new ArgumentException("El parámetro (usuarioB)d es obligatorio y no puede ser una cadena vacía", usuarioBD);

            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("El parámetro (password) es obligatorio y no puede ser una cadena vacía", password);

            if (!Validador.esNumerico(afiliacionBancomer)) throw new ArgumentException("El parámetro (afiliacionBancomer) debe ser numérico", afiliacionBancomer);


            this.IdSucursal = idSucursal;
            this.ClaveSucursal = claveSucursal;
            this.DireccionIp = direccionIp;
            this.FechaAlta = fechaAlta;
            this.IdZona = idZona;
            this.Nombre = nombre;
            this.NombreBD = nombreDb;
            this.Password = password;
            this.UsuarioBD = usuarioBD;
            this.Activo = activo;
            this.AfiliacionBancomer = afiliacionBancomer;

        }
        public Sucursal()
        {
            // TODO: Complete member initialization
        }

        public Sucursal(String claveSucursal, String nombre,
                       String direccionIp, bool activo)
        {

            if (string.IsNullOrWhiteSpace(claveSucursal))
                throw new ArgumentException("El parámetro claveSucursal es obligatorio y no puede ser una cadena vacía", claveSucursal);

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El parámetro (nombre) es obligatorio y no puede ser una cadena vacía", nombre);

            if (string.IsNullOrWhiteSpace(direccionIp))
                throw new ArgumentException("El parámetro (direccionIp) es obligatorio y no puede ser una cadena vacía", direccionIp);

            this.ClaveSucursal = claveSucursal;
            this.DireccionIp = direccionIp;
            this.Nombre = nombre;
            this.Activo = activo;

        }

        public Sucursal(int _idSucursal, string _nombre)
        {
            this.IdSucursal = _idSucursal;
            this.Nombre = _nombre;
        }

        public int IdSucursal { get; private set; }

        public String ClaveSucursal { get; private set; }

        public String Nombre { get; private set; }

        public int IdZona { get; private set; }

        public String DireccionIp { get; private set; }

        public String NombreBD { get; private set; }

        public String UsuarioBD { get; private set; }

        public String Password { get; private set; }

        public DateTime FechaAlta { get; private set; }

        public Boolean Activo { get; private set; }

        public String AfiliacionBancomer { get; private set; }

    }
}
