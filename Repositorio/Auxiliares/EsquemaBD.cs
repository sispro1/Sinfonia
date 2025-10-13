using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Auxiliares;
using Repositorio.Auxiliares;

namespace Repositorio.Auxiliares
{
    public class EsquemaBD
    {
        internal static ModeloBusquedaAvanzadaBD obtenerModeloBusquedaAvanzada(EsquemaBusquedaAvanzada catalogo)
        {
            string nombreTabla, nombreID, nombreCampoClave, nombreCampoDescripcion, nombreCampoActivo, nombreColumnaClave, nombreColumnaDescripcion;
            bool tieneCampoClave;
            switch (catalogo)
            {
                case EsquemaBusquedaAvanzada.Familias:
                    nombreTabla = "familia";
                    nombreID = "id_familia";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Categorias:
                    nombreTabla = "categoria";
                    nombreID = "id_categoria";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Subcategorias:
                    nombreTabla = "subcategoria";
                    nombreID = "id_subcategoria";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Marcas:
                    nombreTabla = "marca";
                    nombreID = "id_marca";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Submarcas:
                    nombreTabla = "submarca";
                    nombreID = "id_submarca";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.PreciosPorAgrupador:
                    nombreTabla = "precio_agrupador";
                    nombreID = "id_precio_agrupador";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Impuestos:
                    nombreTabla = "impuesto";
                    nombreID = "id_impuesto";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = false;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Unidades:
                    nombreTabla = "unidad_medida";
                    nombreID = "id_unidad_medida";
                    nombreCampoClave = "descripcion";
                    nombreCampoDescripcion = "clave_sat";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Unidad";
                    nombreColumnaDescripcion = "SAT";
                    break;
                case EsquemaBusquedaAvanzada.Proveedores:
                    nombreTabla = "proveedor";
                    nombreID = "id_proveedor";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "nombre";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Cajas:
                    nombreTabla = "caja";
                    nombreID = "id_caja";
                    nombreCampoClave = "no_caja";
                    nombreCampoDescripcion = "nombre";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Sucursales:
                    nombreTabla = "sucursal";
                    nombreID = "id_sucursal";
                    nombreCampoClave = "clave_sucursal";
                    nombreCampoDescripcion = "nombre";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Almacenes:
                    nombreTabla = "almacen";
                    nombreID = "id_almacen";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "nombre";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.FormasPago:
                    nombreTabla = "forma_pago";
                    nombreID = "id_forma_pago";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = false;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Banco:
                    nombreTabla = "banco";
                    nombreID = "id_banco";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = false;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Denominaciones:
                    nombreTabla = "denominacion";
                    nombreID = "id_denominacion";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = false;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.AgrupadoresArticulo:
                    nombreTabla = "agrupador_articulo";
                    nombreID = "id_agrupador_articulo";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "alta";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.LineaDeNegocio:
                    nombreTabla = "linea_negocio";
                    nombreID = "id_linea_negocio";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "descripcion";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Usuarios:
                    nombreTabla = "usuario";
                    nombreID = "id_usuario";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "nombre";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Articulos:
                    nombreTabla = "articulo";
                    nombreID = "id_articulo";
                    nombreCampoClave = "clave";
                    nombreCampoDescripcion = "desc_super";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Clave";
                    nombreColumnaDescripcion = "Descripción";
                    break;
                case EsquemaBusquedaAvanzada.Compras:
                    nombreTabla = "movimiento_almacen";
                    nombreID = "id_movimiento_almacen";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "folio";
                    nombreCampoActivo = "";
                    tieneCampoClave = false;
                    nombreColumnaClave = "";
                    nombreColumnaDescripcion = "Folio";
                    break;
                case EsquemaBusquedaAvanzada.Pretransferencia:
                    nombreTabla = "pretransferencia";
                    nombreID = "id_pretransferencia";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "folio";
                    nombreCampoActivo = "";
                    tieneCampoClave = false;
                    nombreColumnaClave = "";
                    nombreColumnaDescripcion = "Folio";
                    break;
                case EsquemaBusquedaAvanzada.FolioFiscal:
                    nombreTabla = "REGFACTCOMPRAS";
                    nombreID = "RF_IDREGI";
                    nombreCampoClave = "RF_FOLFIS";
                    nombreCampoDescripcion = "RF_IMPORT";
                    nombreCampoActivo = "RF_Registrada";
                    tieneCampoClave = true;
                    nombreColumnaClave = "Folio Fiscal";
                    nombreColumnaDescripcion = "Importe";
                    break;
                case EsquemaBusquedaAvanzada.Cliente:
                    nombreTabla = "datos_facturacion";
                    nombreID = "datos_facturacion.id_datos_facturacion";
                    nombreCampoClave = "rfc";
                    nombreCampoDescripcion = "razon_social";
                    nombreCampoActivo = "activo";
                    tieneCampoClave = true;
                    nombreColumnaClave = "RFC";
                    nombreColumnaDescripcion = "Razón Social";
                    break;
                default:
                    nombreTabla = "";
                    nombreID = "";
                    nombreCampoClave = "";
                    nombreCampoDescripcion = "";
                    nombreCampoActivo = "";
                    tieneCampoClave = false;
                    nombreColumnaClave = "";
                    nombreColumnaDescripcion = "";
                    break;
            }
            return new ModeloBusquedaAvanzadaBD(nombreTabla, nombreID, nombreCampoClave, nombreCampoDescripcion, nombreCampoActivo, tieneCampoClave, nombreColumnaClave, nombreColumnaDescripcion);
        }
        public static bool catalogoTieneCampoClave(EsquemaBusquedaAvanzada catalogo) {
            return obtenerModeloBusquedaAvanzada(catalogo).tieneCampoClave;
        }
        public static string obtenerNombreColumnaClave(EsquemaBusquedaAvanzada catalogo)
        {
            return obtenerModeloBusquedaAvanzada(catalogo).nombreColumnaClave;
        }
        public static string obtenerNombreColumnaDescripcion(EsquemaBusquedaAvanzada catalogo)
        {
            return obtenerModeloBusquedaAvanzada(catalogo).nombreColumnaDescripcion;
        }
    }
}