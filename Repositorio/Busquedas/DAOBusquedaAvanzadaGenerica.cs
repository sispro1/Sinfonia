using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Core.Interfaces;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using Repositorio.Auxiliares;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Catalogo
{
    public class DAOBusquedaAvanzadaCatalogos : IRealizaBusquedaAvanzadaCatalogos
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<DataTable> obtenerResultadosBusqueda(EsquemaBusquedaAvanzada catalogo, string captura)
        {
            Result<DataTable> result = null;
            ModeloBusquedaAvanzadaBD modeloCatalogo = EsquemaBD.obtenerModeloBusquedaAvanzada(catalogo);
            string consulta;
            if (catalogo == EsquemaBusquedaAvanzada.Pretransferencia)
            {
                consulta = "SELECT " +
                            modeloCatalogo.nombreID + " AS ID, " +
                            modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + " " +
                        "FROM " + modeloCatalogo.nombreTabla + " " +
                        "WHERE (" + modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') AND " +
                        "id_transferencia_entrada IS NULL " +
                        "ORDER BY " + modeloCatalogo.nombreCampoDescripcion + " ASC";  
            }
            else if(catalogo == EsquemaBusquedaAvanzada.Compras)
            {
                consulta = "SELECT " +
                                modeloCatalogo.nombreID + " AS ID, " +
                                modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + " " +
                            "FROM " + modeloCatalogo.nombreTabla + " " +
                            "WHERE (" + modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') AND " +
                                "id_movimiento_almacen_tipo = 1" +
                            "ORDER BY " + modeloCatalogo.nombreCampoDescripcion + " ASC";
            }
            else if (catalogo == EsquemaBusquedaAvanzada.FolioFiscal)
            {
                consulta = "SELECT " +
                            modeloCatalogo.nombreID + " AS ID, " +
                            modeloCatalogo.nombreCampoClave + " AS '" + modeloCatalogo.nombreColumnaClave + "', " +
                            modeloCatalogo.nombreCampoDescripcion + " AS '" + modeloCatalogo.nombreColumnaDescripcion + "', " +
                            modeloCatalogo.nombreCampoActivo + " AS Activo," +
                            "max(p.id_proveedor) as id_proveedor "+
                        "FROM " + modeloCatalogo.nombreTabla + " rf " +
                        "Left Join datos_facturacion df on df.rfc = rf.RF_RFCPRO " +
                        "Left Join proveedor p on p.id_datos_facturacion = df.id_datos_facturacion " +
                        "WHERE (p.nombre like '%" + captura + "%') " +
                        "AND RF_Registrada = 0 " +
                        "group by " + modeloCatalogo.nombreID + ", " + modeloCatalogo.nombreCampoClave + ", " + modeloCatalogo.nombreCampoDescripcion + ", " + modeloCatalogo.nombreCampoActivo + " "+
                        "ORDER BY " + modeloCatalogo.nombreCampoClave + " ASC;";
            }
            else if(catalogo == EsquemaBusquedaAvanzada.Cliente)
            {
                consulta = "SELECT " +
                        "(CONVERT(VARCHAR," + modeloCatalogo.nombreID + ") + ',' + CONVERT(VARCHAR,cliente.id_cliente)) AS ID, " +
                        modeloCatalogo.nombreCampoClave + " AS '" + modeloCatalogo.nombreColumnaClave + "', " +
                        modeloCatalogo.nombreCampoDescripcion + " AS '" + modeloCatalogo.nombreColumnaDescripcion + "', " +
                        modeloCatalogo.nombreCampoActivo + " AS Activo " +
                    "FROM " + modeloCatalogo.nombreTabla + " " +
                    "RIGHT JOIN cliente ON cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion " +
                    "WHERE (" + modeloCatalogo.nombreCampoClave + " LIKE '%" + captura + "%' OR " +
                        modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') " +
                    "ORDER BY " + modeloCatalogo.nombreCampoClave + " ASC";  
            }
            else if (catalogo == EsquemaBusquedaAvanzada.Usuarios)
            {
                consulta = "SELECT " +
                        modeloCatalogo.nombreID + " AS ID, " +
                        modeloCatalogo.nombreCampoClave + " AS " + modeloCatalogo.nombreColumnaClave + ", " +
                        modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                        modeloCatalogo.nombreCampoActivo + " AS Activo " +
                    "FROM " + modeloCatalogo.nombreTabla + " " +
                    "WHERE (" + modeloCatalogo.nombreCampoClave + " LIKE '%" + captura + "%' OR " +
                        modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') AND id_perfil != 1" +
                    "ORDER BY " + modeloCatalogo.nombreCampoClave + " ASC"; 
            }
            else if (modeloCatalogo.tieneCampoClave)
            {
                consulta = "SELECT " +
                        modeloCatalogo.nombreID + " AS ID, " +
                        modeloCatalogo.nombreCampoClave + " AS " + modeloCatalogo.nombreColumnaClave + ", " +
                        modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                        modeloCatalogo.nombreCampoActivo + " AS Activo " +
                    "FROM " + modeloCatalogo.nombreTabla + " " +
                    "WHERE (" + modeloCatalogo.nombreCampoClave + " LIKE '%" + captura + "%' OR " +
                        modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') " + // en vez de captura rfc de proveedor
                    "ORDER BY " + modeloCatalogo.nombreCampoClave + " ASC";                
            }
            else 
            {
                consulta = "SELECT " +
                            modeloCatalogo.nombreID + " AS ID, " +
                            modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                            modeloCatalogo.nombreCampoActivo + " AS Activo " +
                        "FROM " + modeloCatalogo.nombreTabla + " " +
                        "WHERE " + modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%' " +
                        "ORDER BY " + modeloCatalogo.nombreCampoDescripcion + " ASC";
            }

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteSqlTextDataTable(consulta, new DbParameterDefinition(DbType.String,"","")))
                    {
                        result = new Result<DataTable>(dt, null);
                        var a = dt.Rows.Count;
                    }
                }
            }
            catch (Exception ex) {
                iLogger.LogException("Busqueda avanzada generica: Obtener resultados", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Busqueda Avanzada"));
            }


            return result;
        }


        public Result<DataTable> obtenerResultadosBusquedaArticuloPorProveedor(EsquemaBusquedaAvanzada catalogo, string captura, int idProveedor)
        {
            Result<DataTable> result = null;
            ModeloBusquedaAvanzadaBD modeloCatalogo = EsquemaBD.obtenerModeloBusquedaAvanzada(catalogo);
            string consulta;
            consulta = "SELECT " +
                        "a." + modeloCatalogo.nombreID + " AS ID, " +
                        "a." + modeloCatalogo.nombreCampoClave + " AS " + modeloCatalogo.nombreColumnaClave + ", " +
                        "a." + modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                        "a." + modeloCatalogo.nombreCampoActivo + " AS Activo " +
                    "FROM " + modeloCatalogo.nombreTabla + " AS a " +
                    "LEFT JOIN articulo_proveedor ap ON a.id_articulo = ap.id_articulo " +
                    "WHERE (" + modeloCatalogo.nombreCampoClave + " LIKE '%" + captura + "%' OR " +
                        modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%') AND " +
                        "ap.id_proveedor = " + idProveedor + " " +
                    "ORDER BY " + modeloCatalogo.nombreCampoClave + " ASC";   
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteSqlTextDataTable(consulta, new DbParameterDefinition(DbType.String, "", "")))
                    {
                        result = new Result<DataTable>(dt, null);
                        var a = dt.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Busqueda avanzada generica: Busqueda Articulo por proveedor", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Busqueda Avanzada"));
            }


            return result;
        }
        public Result<DataTable> obtenerResultadosBusqueda(EsquemaBusquedaAvanzada catalogo, string captura, int sucursal)
        {
            Result<DataTable> result = null;
            ModeloBusquedaAvanzadaBD modeloCatalogo = EsquemaBD.obtenerModeloBusquedaAvanzada(catalogo);
            string consulta="";
            if (catalogo == EsquemaBusquedaAvanzada.Almacenes)
            {
                consulta = "SELECT " +
                            modeloCatalogo.nombreID + " AS ID, " +
                            modeloCatalogo.nombreCampoClave + " AS " + modeloCatalogo.nombreColumnaClave + ", " +
                            modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                            modeloCatalogo.nombreCampoActivo + " AS Activo " +
                        "FROM " + modeloCatalogo.nombreTabla + " " +
                        "WHERE " + modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%' " +
                        "and id_sucursal =" + sucursal +
                        "ORDER BY " + modeloCatalogo.nombreCampoDescripcion + " ASC";
            }
            else if (catalogo == EsquemaBusquedaAvanzada.Cajas) {
                consulta = "SELECT " +
                            modeloCatalogo.nombreID + " AS ID, " +
                            modeloCatalogo.nombreCampoClave + " AS " + modeloCatalogo.nombreColumnaClave + ", " +
                            modeloCatalogo.nombreCampoDescripcion + " AS " + modeloCatalogo.nombreColumnaDescripcion + ", " +
                            modeloCatalogo.nombreCampoActivo + " AS Activo " +
                        "FROM " + modeloCatalogo.nombreTabla + " " +
                        "WHERE " + modeloCatalogo.nombreCampoDescripcion + " LIKE '%" + captura + "%' " +
                        "and id_sucursal =" + sucursal +
                        "ORDER BY " + modeloCatalogo.nombreCampoDescripcion + " ASC";
            }

            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (DataTable dt = conn.ExecuteSqlTextDataTable(consulta, new DbParameterDefinition(DbType.String, "", "")))
                    {
                        result = new Result<DataTable>(dt, null);
                        var a = dt.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Busqueda avanzada generica: Obtener resultados", ex);
                result = new Result<DataTable>(null, new Error(ex.Message, "Busqueda Avanzada"));
            }


            return result;
        }

    }
}
