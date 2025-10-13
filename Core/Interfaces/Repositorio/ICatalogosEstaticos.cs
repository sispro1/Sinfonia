using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface ICatalogosEstaticos
    {
        Result<List<TipoCaja>> consultarCatalogoTipodeCaja(); 
        Result<CodigoPostal> consultarCodigoPostalporId(int id);
        Result<CodigoPostal> consultarCodigoPostalporIdTexto(int id);
        Result<List<CFDI>> consultarCatalogoCFDI();
        Result<CodigoPostal> consultarCodigoPostalporNombre(string nombre);
        Result<List<Estado>> consultarCatalogoEstado();
        Result<List<Municipio>> consultarCatalogoMunicipio(int _idEstado);
        Result<List<Colonia>> consultarCatalogoColonia(int _idCP);
        Result<List<Permiso>> consultarCatalogoPermiso();
        Result<List<Modulo>> consultarCatalogoModulo();
        Result<List<Zona>> consultarCatalogoZona();
        Result<List<CondicionPromocion>> consultarCatalogoCondicionPromocion();
        Result<List<AplicaPromocion>> consultarCatalogoAplicaPromocion(); 
        Result<List<TipoPromocion>> consultarCatalogoTipoPromocion();
        Result<List<AuditoriaTipo>> consultarCatalogoTipoAuditoria();
        Result<int> guardarPermiso(int modulo, int permiso, int perfil);

        Result<List<Regimenfiscal>> consultarCatalogoRegimenFiscal();
    }
}