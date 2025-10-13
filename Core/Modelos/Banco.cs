using System;

namespace Core.Modelos
{
    public class Banco
    {
        public int idBanco { get; private set; }
        public String descripcion { get; private set; }
        public Boolean enPuntoVenta { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public Boolean activo { get; private set; }

        public Banco(int idBanco,String desc,Boolean enPuntoVenta, DateTime fechaAlta,Boolean activo)
        {
            if (string.IsNullOrWhiteSpace(desc)) 
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);
            if (fechaAlta == null)
                throw new ArgumentNullException("fechaAlta"); 

            this.idBanco = idBanco;
            this.descripcion = desc;
            this.enPuntoVenta = enPuntoVenta;
            this.fechaAlta = fechaAlta;
            this.activo = activo;

        }

        public Banco(String desc, Boolean activo, Boolean enPuntoVenta)
        {
            if (string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);
            
            this.descripcion = desc;
            this.enPuntoVenta = enPuntoVenta;
            this.activo = activo;
        }

        public Banco(String desc)
        {
            if (string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("El parámetro (desc) es obligatorio y no puede ser una cadena vacía", desc);

            this.descripcion = desc;
        }


    }
}
