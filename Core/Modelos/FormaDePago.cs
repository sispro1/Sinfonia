using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class FormaDePago
    {
        public FormaDePago(int _id, string _descripcion, bool _referencia, bool _daCambio, bool _daCambioCualquierFp, bool _repetirForma, bool _usadaEnPuntoVenta, bool _pideBanco, bool _esTarjeta, bool _esCredito, bool _enlaceBanco, decimal _porcentajeCargo, string _claveSAT, DateTime _fechaAlta, bool _activo, bool _abreCajon)
        {
            this.id = _id;
            this.descripcion = _descripcion;
            this.referencia = _referencia;
            this.daCambio = _daCambio;
            this.daCambioCualquierFp = _daCambioCualquierFp;
            this.repetirForma = _repetirForma;
            this.usadaEnPuntoVenta = _usadaEnPuntoVenta;
            this.pideBanco = _pideBanco;
            this.esTarjeta = _esTarjeta;
            this.esCredito = _esCredito;
            this.enlaceBanco = _enlaceBanco;
            this.porcentajeCargo = _porcentajeCargo;
            this.claveSAT = _claveSAT;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
            this.abreCajon = _abreCajon;
        }

        public int id { get; private set; }
        public string descripcion { get; private set; }
        public bool referencia { get; private set; }
        public bool daCambio { get; private set; }
        public bool daCambioCualquierFp { get; private set; }
        public bool repetirForma { get; private set; }
        public bool usadaEnPuntoVenta { get; private set; }
        public bool pideBanco { get; private set; }
        public bool esTarjeta { get; private set; }
        public bool esCredito { get; private set; }
        public bool enlaceBanco { get; private set; }
        public decimal porcentajeCargo { get; private set; }
        public string claveSAT { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
        public bool abreCajon { get; private set; }
    }
}
