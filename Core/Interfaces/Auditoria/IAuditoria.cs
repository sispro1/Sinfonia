using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Auditoria
{
    public interface IAuditoria
    {
        Result<List<Core.Modelos.ProductoAuditoria>> consultaListaArticulos(int tipo, String clave, int almacen);
        Result<List<Core.Modelos.Auditoria>> consultaListaAuditoriPendiente(int idSucursal);
        Result<List<Core.Modelos.Auditoria>> consultarPorAlmacenAutorizar();
        Result<Core.Modelos.Auditoria> consultarPorID(int id);
        Result<List<AuditoriaDetalle>> consultarPorIDAuditoria(int id);
	    Result<bool> auditandoFamilia(string claveFamilia, int idAlmacen);
	    Result<bool> AsignarClaveSincronizacion(string claveSincronizacion, int idAuditoria);
		Result<AuditoriaRegistrada> guardarInicio(Core.Modelos.Auditoria auditoria, List<ListArticulosPorAuditar> listIdArticulos);
        Result<bool> guardarAplicada(int idAuditoria);
        Result<bool> guardarConteoAuditoria(string claveSincronizacion, int idAuditoria, int idUsuario, List<ConteoAuditoria> listaConteo);
        Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>> validarArticulosConteoAuditoria(int idAuditoria, List<ConteoAuditoria> listaConteo);
        Result<bool> actualizarExistenciaAuditoria(List<ListaIDsCantidadAuditoria> lstIDAudDetCant, List<ListaIDsCantidadAuditoria> lstIDAudDetDif);
    }
}
