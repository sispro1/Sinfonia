using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Combo
    {

        public int idCombo { get; set; }
        public string claveCombo { get; set; }
        public string descCombo { get; set; }
        public decimal precioCombo { get; set; }

        public List<ArticulosCombo> ArtsCombo { get; set;}
    


    }



    public partial class ArticulosCombo
    {
        public string claveArticulo { get; set; }
        public string nomArticulo { get; set; }
        public decimal costoarticulo { get; set; }
        public decimal precioArticulo { get; set; }
        public decimal cantidadArticulo { get; set; }
    }
}
