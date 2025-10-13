

using System;
namespace Core.Modelos
{
    public class Bascula
    {
        public decimal PesoArt { get; private set; }
        public String ClaveArt { get; private set; }

        public Bascula(String Clave,decimal Peso)
        {
            this.PesoArt = Peso;
            this.ClaveArt = Clave;
        }
    }
}
