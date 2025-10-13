

using System;
namespace Core.Modelos
{
    public class Almacen
    {
        public int IdSucursal { get; private set; }

        public int IdAlmacen { get; private set; }

        public String Clave { get; private set; }

        public String Nombre { get; private set; }

        public Boolean EsMayoreo { get; private set; }

        public DateTime FechaAlta { get; private set; }

        public Boolean Activo { get; private set; }

        public Almacen(int IdSucursal,int IdAlmacen,String Clave,String Nombre,Boolean EsMayoreo,DateTime FechaAlta,Boolean Activo){
           if (string.IsNullOrWhiteSpace(Clave)) 
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
            if (string.IsNullOrWhiteSpace(Nombre)) 
                throw new ArgumentException("El parámetro (Nombre) es obligatorio y no puede ser una cadena vacía", Nombre);
            if (FechaAlta == null)
                throw new ArgumentNullException("FechaAlta");
            
            this.IdAlmacen = IdAlmacen;
            this.IdSucursal = IdSucursal;
            this.Nombre = Nombre;
            this.Clave = Clave;
            this.FechaAlta = FechaAlta;
            this.EsMayoreo = EsMayoreo;
            this.Activo = Activo;

        }

        public Almacen(int IdSucursal, String Clave, String Nombre, Boolean EsMayoreo, Boolean Activo)
        {
            if (string.IsNullOrWhiteSpace(Clave))
                throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new ArgumentException("El parámetro (Nombre) es obligatorio y no puede ser una cadena vacía", Nombre);
            if (FechaAlta == null)
                throw new ArgumentNullException("FechaAlta");
            

            this.IdSucursal = IdSucursal;
            this.Nombre = Nombre;
            this.Clave = Clave;
            this.EsMayoreo = EsMayoreo;
            this.Activo = Activo;
        }

        public Almacen(int IdSucursal, String Nombre)
        {
            this.IdSucursal = IdSucursal;
            this.Nombre = Nombre;
        }
    }
}
