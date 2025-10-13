using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public class ModulosUtils
    {
        public static int obtenerModuloDesdeNombreWF(string nombre){
            switch(nombre){
                case "WFSucursales":
                    return (int)EsquemaModulos.sucursal;
                case "WFAlmacenes":
                    return (int)EsquemaModulos.almacen;
                case "WFMarcas":
                    return (int)EsquemaModulos.marca;
                case "WFSubmarcas":
                    return (int)EsquemaModulos.submarca;
                case "WFLineaDeNegocio":
                    return (int)EsquemaModulos.lineaNegocio;
                case "WFFamilias":
                    return (int)EsquemaModulos.familia;
                case "WFAgrupadorArticulo":
                    return (int)EsquemaModulos.agrupadorArticulo;
                case "WFCategorias":
                    return (int)EsquemaModulos.categoria;
                case "WFSubcategorias":
                    return (int)EsquemaModulos.subcategoria;
                case "WFFormasPago":
                    return (int)EsquemaModulos.formaPago;
                case "WFBanco":
                    return (int)EsquemaModulos.banco;
                case "WFDenominacion":
                    return (int)EsquemaModulos.denominacion;
                case "WFProveedor":
                    return (int)EsquemaModulos.proveedor;
                case "WFCliente":
                    return (int)EsquemaModulos.cliente;
                case "WFUsuario":
                    return (int)EsquemaModulos.usuario;
                case "WFPerfil":
                    return (int)EsquemaModulos.permiso;
                case "WFCajas":
                    return (int)EsquemaModulos.caja;
                case "WFPreciosAgrupador":
                    return (int)EsquemaModulos.precioAgrupador;
                case "WFCatalogoImpuestos":
                    return (int)EsquemaModulos.impuesto;
                case "WFUnidadDeMedida":
                    return (int)EsquemaModulos.unidadMedida;
                case "WFArticulos":
                    return (int)EsquemaModulos.articulo;
                case "WFArticuloOferta":
                    return (int)EsquemaModulos.articuloOferta;
                case "WFArticuloProveedor":
                    return (int)EsquemaModulos.articuloProveedor;
                case "WFArticuloExistencia":
                    return (int)EsquemaModulos.articuloExistencia;
                case "WFCodigoEquivalente":
                    return (int)EsquemaModulos.articuloEquivalentes;
                case "WFArticuloAdicionales":
                    return (int)EsquemaModulos.articuloAdicionales;
                case "WFMovimientoAlmacen":
                    return (int)EsquemaModulos.compras;
                case "WFHabilitarCaja":
                    return (int)EsquemaModulos.habilitar;
                case "WFAjusteCaja":
                    return (int)EsquemaModulos.retiro;
                case "WFReimprimir":
                    return (int)EsquemaModulos.impresionRetiro;
                case "WFCorteCaja":
                    return (int)EsquemaModulos.corte;
                case "WFGasto":
                    return (int)EsquemaModulos.gastos;
                case "WFPuntoDeVenta":
                    return (int)EsquemaModulos.pvSuper;
                case "Promoción":
                    return (int)EsquemaModulos.promociones;
                case "WFCierreBase":
                    return (int)EsquemaModulos.cierre;
                case "WFConsolidacion":
                    return (int)EsquemaModulos.consolidacion;
                case "WFFacturacion":
                    return (int)EsquemaModulos.facturacion;
                case "WFArqueoCaja":
                    return (int)EsquemaModulos.arqueo;
                case "WFVariablesConfiguracion":
                    return (int)EsquemaModulos.variableConfiguracion;
                case "WFAuditoria":
                    return (int)EsquemaModulos.auditoria;
                case "WFAuditoriaPendiente":
                    return (int)EsquemaModulos.auditoria;
                case "WFAutorizarAuditoria":
                    return (int)EsquemaModulos.auditoria;
            }
            return 0;
        }
    }
}
