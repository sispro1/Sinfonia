using System;

namespace Core.Modelos
{
    public class Articulo
    {
        public int idArticulo { get; private set; }
        public String clave { get; private set; }
        public String claveSAT { get; private set; }
        public String codigoBarras1 { get; private set; }
        public String codigoBarras2 { get; private set; }
        public int idAgrupadorArticulo { get; private set; }
        public int idLineaNegocio { get; private set; }
        public int idSubcategoria { get; private set; }
        public int idMarca { get; private set; }
        public int idSubmarca { get; private set; }
        public String descSuper { get; private set; }
        public String descMayoreo { get; private set; }
        public String tipo { get; private set; }
        public int idUnidadCompra { get; private set; }
        public int idUnidadVenta { get; private set; }
        public Decimal relacionCompra { get; private set; }
        public Decimal relacionVenta { get; private set; }
        public bool esInventariable { get; private set; }
        public int idIVACompra { get; private set; }
        public int idIVAVenta { get; private set; }
        public int idIEPSCompra { get; private set; }
        public int idIEPSVenta { get; private set; }
        public Decimal costoUltimo { get;  set; }
        public Decimal costoPromedio { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public DateTime? fechaUltimaModificacion { get; private set; }
        public bool activo { get; private set; }
        public int idArticuloAdicionales { get; private set; }
        public decimal tasaIVAVenta { get; set; }
        public decimal tasaIVACompra { get; set; }
        public decimal tasaIEPSVenta { get; set;  }
        public decimal tasaIEPSCompra { get; set; }
        public bool unidadVentaPesable { get; private set; }
        public bool unidadCompraPesable { get; private set; }
        public int idFamilia { get; private set; }
        public string claveFamilia { get; private set; }
        public string claveAgrupador { get; private set; }
        public string claveLineaNegocio { get; private set; }
        public decimal cantidadVenta { get; private set; }
        public decimal porcentaje { get; private set; }
        public decimal contenido { get; private set; }
        public bool cuota { get; private set; }

        public Articulo(String clave , String claveSAT, String codigoBarras1 , String codigoBarras2 , int idAgrupadorArticulo , int idLineaNegocio , int idSubcategoria , int idMarca , int idSubmarca , String descSuper , String descMayoreo , String tipo , int idUnidadCompra , int idUnidadVenta , Decimal relacioCompra , Decimal relacionVenta , bool esInventariable , int idIVACompra , int idIVAVenta , int idIEPSCompra , int idIEPSVenta , bool activo , Decimal costoUltimo, int idFamilia):this(0, clave,  claveSAT,  codigoBarras1,  codigoBarras2,  idAgrupadorArticulo, idLineaNegocio, idSubcategoria, idMarca, idSubmarca, descSuper, descMayoreo, tipo, idUnidadCompra, idUnidadVenta, relacioCompra, relacionVenta, esInventariable, idIVACompra, idIVAVenta, idIEPSCompra, idIEPSVenta, activo, costoUltimo, 0, 0, 0, 0, 0,false, false,idFamilia, "", "", "",0,0,0,false){}
        public Articulo(int idArticulo,String clave, String claveSAT, String codigoBarras1, String codigoBarras2, int idAgrupadorArticulo, int idLineaNegocio, int idSubcategoria, int idMarca, int idSubmarca, String descSuper, String descMayoreo, String tipo, int idUnidadCompra, int idUnidadVenta, Decimal relacioCompra, Decimal relacionVenta, bool esInventariable, int idIVACompra, int idIVAVenta, int idIEPSCompra, int idIEPSVenta, bool activo, Decimal costoUltimo, Decimal costoPromedio, decimal tasaIVAVenta, decimal tasaIVACompra, decimal tasaIEPSVenta, decimal tasaIEPSCompra, bool unidadVentaPesable, bool unidadCompraPesable, int idFamilia, string claveFamilia, string claveAgrupador, string claveLineaNegocio, decimal cantidadVenta, decimal porcentaje,decimal contenido,bool cuota)
        {
            this.idArticulo = idArticulo;
            this.clave = clave;
            this.claveSAT = claveSAT;
            this.codigoBarras1 = codigoBarras1;
            this.codigoBarras2 = codigoBarras2;
            this.idAgrupadorArticulo = idAgrupadorArticulo;
            this.idLineaNegocio = idLineaNegocio;
            this.idSubcategoria = idSubcategoria;
            this.idMarca = idMarca;
            this.idSubmarca = idSubmarca;
            this.descSuper = descSuper;
            this.descMayoreo = descMayoreo;
            this.tipo = tipo;
            this.idUnidadCompra = idUnidadCompra;
            this.idUnidadVenta = idUnidadVenta;
            this.relacionCompra = relacioCompra;
            this.relacionVenta = relacionVenta;
            this.esInventariable = esInventariable;
            this.idIVACompra = idIVACompra;
            this.idIVAVenta = idIVAVenta;
            this.idIEPSCompra = idIEPSCompra;
            this.idIEPSVenta = idIEPSVenta;
            this.activo = activo;
            this.costoUltimo = costoUltimo;
            this.costoPromedio = costoPromedio;
            this.tasaIVAVenta = tasaIVAVenta;
            this.tasaIVACompra = tasaIVACompra;
            this.tasaIEPSVenta = tasaIEPSVenta;
            this.tasaIEPSCompra = tasaIEPSCompra;
            this.unidadVentaPesable = unidadVentaPesable;
            this.unidadCompraPesable = unidadCompraPesable;
            this.idFamilia = idFamilia;
            this.claveFamilia = claveFamilia;
            this.claveAgrupador = claveAgrupador;
            this.claveLineaNegocio = claveLineaNegocio;
            this.cantidadVenta = cantidadVenta;
            this.porcentaje = porcentaje;
            this.contenido = contenido;
            this.cuota = cuota;
        }

        public Articulo(int idArticulo, Articulo art)
            :this(idArticulo,art.clave, art.claveSAT, art.codigoBarras1, art.codigoBarras2, art.idAgrupadorArticulo, art.idLineaNegocio, art.idSubcategoria, art.idMarca, art.idSubmarca, art.descSuper, art.descMayoreo, art.tipo, art.idUnidadCompra, art.idUnidadVenta, art.relacionCompra, art.relacionVenta, art.esInventariable, art.idIVACompra, art.idIVAVenta, art.idIEPSCompra, art.idIEPSVenta, art.activo, art.costoUltimo, art.costoPromedio, art.tasaIVAVenta, art.tasaIVACompra, art.tasaIEPSVenta, art.tasaIEPSCompra, art.unidadVentaPesable, art.unidadCompraPesable, art.idFamilia, art.claveFamilia, art.claveAgrupador, art.claveLineaNegocio, art.cantidadVenta,art.porcentaje,art.contenido,art.cuota)
        {
            
        }
    }
}
