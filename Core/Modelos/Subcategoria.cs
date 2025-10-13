using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Subcategoria
    {
        public int IdSubcategoria { get; private set; }
        public int IdCategoria { get; private set; }
        public String Clave { get; private set; }
        public String Descripcion { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public Boolean Activo { get; private set; }

        public Subcategoria(int idSub, int idCat, String clave,String desc,DateTime fechaAlta,Boolean activo)
        {
            if (idCat == 0)
                throw new ArgumentNullException("idCat");
            if (string.IsNullOrWhiteSpace(clave)) 
                throw new ArgumentException("El parámetro (clave) es obligatorio y no puede ser una cadena vacía", clave);
            if (string.IsNullOrWhiteSpace(desc)) 
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);
            if (fechaAlta == null)
                throw new ArgumentNullException("fechaAlta"); 

            this.IdSubcategoria = idSub;
            this.IdCategoria = idCat;
            this.Clave = clave;
            this.Descripcion = desc;
            this.FechaAlta = fechaAlta;
            this.Activo = activo;

        }
        public Subcategoria( int idCat, String clave, String desc, Boolean activo)
        {
            if (idCat == 0)
                throw new ArgumentNullException("idCat");
            if (string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("El parámetro (clave) es obligatorio y no puede ser una cadena vacía", clave);
            if (string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);
           
            this.IdCategoria = idCat;
            this.Clave = clave;
            this.Descripcion = desc;
            this.Activo = activo;

        }
        public Subcategoria(int idCat, String clave, String desc)
        {
            if (idCat == 0)
                throw new ArgumentNullException("idCat");
            if (string.IsNullOrWhiteSpace(clave))
                throw new ArgumentException("El parámetro (clave) es obligatorio y no puede ser una cadena vacía", clave);
            if (string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);

            this.IdCategoria = idCat;
            this.Clave = clave;
            this.Descripcion = desc;
        }
    }
}
