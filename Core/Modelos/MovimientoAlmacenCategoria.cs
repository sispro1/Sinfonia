

using System;
namespace Core.Modelos
{
    public class MovAlmCat
    {
        public int IdMovAlmCat { get; private set; }
        public String nombreMovCat { get; private set; }

        public MovAlmCat(int id_mov, string nombre) {
            this.IdMovAlmCat = id_mov;
            this.nombreMovCat = nombre;

        }

        //public Almacen(int IdSucursal, String Clave, String Nombre, Boolean EsMayoreo, Boolean Activo)
        //{
        //    if (string.IsNullOrWhiteSpace(Clave))
        //        throw new ArgumentException("El parámetro (Clave) es obligatorio y no puede ser una cadena vacía", Clave);
        //    if (string.IsNullOrWhiteSpace(Nombre))
        //        throw new ArgumentException("El parámetro (Nombre) es obligatorio y no puede ser una cadena vacía", Nombre);
        //    if (FechaAlta == null)
        //        throw new ArgumentNullException("FechaAlta");
            

        //    this.IdSucursal = IdSucursal;
        //    this.Nombre = Nombre;
        //    this.Clave = Clave;
        //    this.EsMayoreo = EsMayoreo;
        //    this.Activo = Activo;
        //}

        //public Almacen(int IdSucursal, String Nombre)
        //{
        //    this.IdSucursal = IdSucursal;
        //    this.Nombre = Nombre;
        //}
    }
}
