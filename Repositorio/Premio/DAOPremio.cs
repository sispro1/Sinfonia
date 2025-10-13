using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Premio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Premio
{
    public class DAOPremio: IPremio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Core.Modelos.Result<List<ArticuloPremioCantidad>> consultaPremioCantidad(int id_Concurso)
        {
            List<ArticuloPremioCantidad> list = new List<ArticuloPremioCantidad>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaPremioPorConcurso", new DbParameterDefinition(DbType.Int32, "@idConcurso", id_Concurso));
                    while (dr.Read())
                    {
                        ArticuloPremioCantidad obj = new ArticuloPremioCantidad();

                      //  int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));
                        obj.cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad")); ;
                        obj.premio = dr.GetDecimal(dr.GetOrdinal("premio"));
                        obj.noOrden= (int)dr.GetValue(dr.GetOrdinal("no_orden"));


                        list.Add(obj);
                        
                    }
                    if (list.Count != 0)
                    {
                        return new Result<List<ArticuloPremioCantidad>>(list, null);
                    }
                    else
                    {
                        return new Result<List<ArticuloPremioCantidad>>(null, new Error(Errores.SIN_RESULTADOS, id_Concurso.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Premio: Consultar por Concurso", e);
                return new Result<List<ArticuloPremioCantidad>>(null, new Error(Errores.SIN_RESULTADOS, id_Concurso.ToString(), new Error(e.Message, id_Concurso.ToString())));
            }           
        }

        public Result<decimal> consultaTotalVendidoLineaNegocio(int id_lineaNegocio, int id_Usuario)
        {
            decimal total = 0;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaArticulosVendidosLineaNegocioConcurso", new DbParameterDefinition(DbType.Int32, "@idlineaNegocio", 12), new DbParameterDefinition(DbType.Int32, "@idusuario", id_Usuario));
                    while (dr.Read())
                    {
                        ArticuloPremioCantidad obj = new ArticuloPremioCantidad();

                        //  int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));
                        //obj.cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad")); ;
                        //obj.premio = dr.GetDecimal(dr.GetOrdinal("premio"));
                        //obj.noOrden = (int)dr.GetValue(dr.GetOrdinal("no_orden"));

                        total= dr.GetDecimal(dr.GetOrdinal("Total_Vendido"));


                        //list.Add(obj);

                    }
                    //if (list.Count != 0)
                    //{
                    //    return new Result<List<ArticuloPremioCantidad>>(list, null);
                    //}
                    //else
                    //{
                    //    return new Result<List<ArticuloPremioCantidad>>(null, new Error(Errores.SIN_RESULTADOS, id_Concurso.ToString(), null));
                    //}

                    return new Result<decimal>(total, null);
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Premio: Consultar por Concurso", e);
                return new Result<decimal>(0, new Error(Errores.SIN_RESULTADOS, id_Usuario.ToString(), new Error(e.Message, id_Usuario.ToString())));
            }
        }


        public Core.Modelos.Result<ConcursoDetalle> consultaDetalleConcurso(int id_Concurso)
        {
            ConcursoDetalle objConcurso = new ConcursoDetalle();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaDetallesConcurso", new DbParameterDefinition(DbType.Int32, "@idConcurso", id_Concurso));
                    while (dr.Read())
                    {


                        //  int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));

                        objConcurso.IdConcurso= (int)dr.GetValue(dr.GetOrdinal("id_concurso"));
                        objConcurso.Nombre = dr.GetValue(dr.GetOrdinal("nombre")).ToString();
                        objConcurso.Descripcion = dr.GetValue(dr.GetOrdinal("descripcion")).ToString();
                        objConcurso.FechaInicio= dr.GetDateTime(dr.GetOrdinal("fecha_inicio"));
                        objConcurso.FechaFin = dr.GetDateTime(dr.GetOrdinal("fecha_fin"));
                        objConcurso.TieneVigencia= dr.GetBoolean(dr.GetOrdinal("tiene_vigencia"));
                        objConcurso.Activo = dr.GetBoolean(dr.GetOrdinal("activo"));
                        objConcurso.Mes= dr.GetValue(dr.GetOrdinal("Mes")).ToString();


                        //list.Add(obj);

                    }
                    if (objConcurso != null)
                    {
                        return new Result<ConcursoDetalle>(objConcurso, null);
                    }
                    else
                    {
                        return new Result<ConcursoDetalle>(null, new Error(Errores.SIN_RESULTADOS, id_Concurso.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Premio: Consultar por Concurso", e);
                return new Result<ConcursoDetalle>(null, new Error(Errores.SIN_RESULTADOS, id_Concurso.ToString(), new Error(e.Message, id_Concurso.ToString())));
            }
        }

        public Result<List<TipVenta>> consultaTipVenta()
        {
            List<TipVenta> list = new List<TipVenta>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaTipVenta");
                    while (dr.Read())
                    {
                        TipVenta obj = new TipVenta();

                        //  int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));
                        obj.Tip = dr.GetValue(dr.GetOrdinal("mensaje")).ToString(); 
                        obj.IdTip = (int)dr.GetValue(dr.GetOrdinal("id_tip"));


                        list.Add(obj);

                    }
                    if (list.Count != 0)
                    {
                        return new Result<List<TipVenta>>(list, null);
                    }
                    else
                    {
                        return new Result<List<TipVenta>>(null, new Error(Errores.SIN_RESULTADOS, 1.ToString(), null));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Premio: Consultar por Concurso", e);
                return new Result<List<TipVenta>>(null, new Error(Errores.SIN_RESULTADOS, 1.ToString(), new Error(e.Message, 1.ToString())));
            }
        }

        //public Core.Modelos.Result<int> guardar(ArticuloPrecio precio)
        //{
        //    IDataReader dr = null;
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            dr = conn.ExecuteProcedureReader("spGuardaArticuloPrecio",
        //                new DbParameterDefinition(DbType.Int16, "@idArticulo", precio.idArticulo),
        //                new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
        //                new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
        //                new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
        //                new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
        //                new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
        //            if (dr.Read())
        //            {
        //              precio = crearArticuloPrecio(dr);
        //                return new Result<int>(precio.idArticuloPrecio, null);
        //            }
        //            else
        //            {
        //                return new Result<int>(0, new Error(Errores.SIN_GUARDAR, precio.precioVenta.ToString()));
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        iLogger.LogException("Articulo Precio: Guardar", e);
        //        return new Result<int>(0, new Error(Errores.SIN_GUARDAR, precio.precioVenta.ToString(), new Error(e.Message, precio.precioVenta.ToString(), null)));
        //    }           
        //}

        //public Result<int> actualizar(ArticuloPrecio precio)
        //{
        //    IDataReader dr = null;
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            dr = conn.ExecuteProcedureReader("spActualizaArticuloPrecio",
        //                new DbParameterDefinition(DbType.Int16, "@idArticuloPrecio", precio.idArticuloPrecio),
        //                new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
        //                new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
        //                new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
        //                new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
        //                new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
        //            if (dr.Read())
        //            {
        //                precio = crearArticuloPrecio(dr);
        //                return new Result<int>(precio.idArticuloPrecio, null);
        //            }
        //            else
        //            {
        //                return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, precio.precioVenta.ToString()));
        //            }
        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        iLogger.LogException("Articulo Precio: Actualizar", e);
        //        return new Result<int>(0, new Error(Errores.SIN_ACTUALIZAR, precio.idArticuloPrecio.ToString(), new Error(e.Message, precio.idArticuloPrecio.ToString())));
        //    }          
        //}

        //public Core.Modelos.Result<bool> eliminar(int idArticuloPrecio)
        //{
        //    int res = 0;
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            res = conn.ExecuteProcedureNonQuery("spEliminarArticuloPrecio",
        //                new DbParameterDefinition(DbType.Int16, "@idArticuloPrecio", idArticuloPrecio));
        //        }

        //        return new Result<bool>(res == 1, null);
        //    }
        //    catch (Exception e)
        //    {
        //        iLogger.LogException("Articulo Precio: Eliminar", e);
        //        return new Result<bool>(false, new Error(Errores.SIN_ELIMINAR, idArticuloPrecio.ToString(), new Error(e.Message, idArticuloPrecio.ToString())));
        //    }   
        //}

        //public Result<int> validarPrecio(ArticuloPrecio precio)
        //{
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            IDataReader dr = conn.ExecuteProcedureReader("spValidarArticuloPrecio",
        //                new DbParameterDefinition(DbType.Int16, "@idArticulo", precio.idArticulo),
        //                new DbParameterDefinition(DbType.Int16, "@noOrden", precio.noOrden),
        //                new DbParameterDefinition(DbType.Decimal, "@margen", precio.margenUtilidad),
        //                new DbParameterDefinition(DbType.Decimal, "@precio", precio.precioVenta),
        //                new DbParameterDefinition(DbType.Decimal, "@cantidad", precio.cantidad),
        //                new DbParameterDefinition(DbType.Decimal, "@utilidad", precio.utilidad));
        //            dr.Read();
        //            int _res;
        //            int ordRes = dr.GetOrdinal("res");
        //            _res = dr.GetInt32(ordRes);
        //            return new Result<int>(_res, null);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return new Result<int>(0, new Error(e.Message, "Validar Precio"));
        //    }
        //}

        //private ArticuloPrecio crearArticuloPrecio(IDataReader dr)
        //{
        //    int idArticuloPrecio = (int)dr.GetValue(dr.GetOrdinal("id_articulo_precio"));
        //    int idArticulo = (int)dr.GetValue(dr.GetOrdinal("id_articulo"));
        //    int noOrden = (int)dr.GetValue(dr.GetOrdinal("no_orden"));
        //    Decimal margenUtilidad = dr.GetDecimal(dr.GetOrdinal("margen_utilidad"));
        //    Decimal precioVenta = dr.GetDecimal(dr.GetOrdinal("precio_venta"));
        //    Decimal cantidad = dr.GetDecimal(dr.GetOrdinal("cantidad"));
        //    Decimal utilidad = dr.GetDecimal(dr.GetOrdinal("utilidad"));
        //    DateTime? fechaModificacion = dr.IsDBNull(dr.GetOrdinal("fecha_modificacion")) ? (DateTime?)null : dr.GetDateTime(dr.GetOrdinal("fecha_modificacion"));
        //    DateTime fechaAlta = dr.GetDateTime(dr.GetOrdinal("fecha_alta"));

        //    return new ArticuloPrecio(idArticuloPrecio, idArticulo,noOrden,margenUtilidad,precioVenta,cantidad,utilidad, fechaModificacion,fechaAlta);
        //}
    }
}
