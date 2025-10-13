using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloNoAgregadoConteoAuditoria
    {
        public ArticuloNoAgregadoConteoAuditoria(string _clave, int _motivoNoAgregado) {
            this.clave = _clave;
            this.motivo = (MotivoNoAgregado)_motivoNoAgregado;
        }
        public string clave { get; set; }
        public MotivoNoAgregado motivo { get; set; }
    }

    public enum MotivoNoAgregado { 
        ArticuloInexistente = 1,
        ArtículoFaltanteEnAuditoria,
        CantidadNegativa,
        Duplicado
    }
}
