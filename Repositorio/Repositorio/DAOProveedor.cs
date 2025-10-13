using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Repositorio
{
    public class DAOProveedor : IProveedorRepositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Proveedor> consultarPorClave(string clave)
        {
            Result<Proveedor> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarProveedorPorClave2",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idProveedor;
                        string _clave;
                        string _nombre;
                        string _telefono;
                        string _gVentas;
                        string _gVentasTel;
                        string _rTrafico;
                        string _rTraficoTel;
                        string _rVentas;
                        string _rVentasTel;
                        DateTime _fechaAlta;
                        bool _activo;
                        int _idDatosFacturacion;
                        bool _recibeLibre;



                        int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordTelefono = reader.GetOrdinal("telefono");
                        int ordGVentas= reader.GetOrdinal("gerente_ventas");
                        int ordGVentasTel = reader.GetOrdinal("gerente_ventas_tel");
                        int ordRTrafico = reader.GetOrdinal("responsable_trafico");
                        int ordRTraficoTel = reader.GetOrdinal("responsable_trafico_tel");
                        int ordRVentas = reader.GetOrdinal("representante_ventas");
                        //int ordRVentasTel = reader.GetOrdinal("representante_ventas_tel");
                        int ordRVentasTel = reader.GetOrdinal("responsable_ventas");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordFAlta = reader.GetOrdinal("fecha_alta");
                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRecibeLibre = reader.GetOrdinal("recibeLibre");

                        Proveedor proveedor = null;
                        while (reader.Read())
                        {
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            _clave = reader.GetString(ordClave);
                            _nombre = reader.GetString(ordNombre);
                            _telefono = reader.GetString(ordTelefono);
                            _gVentas = reader.GetString(ordGVentas);
                            _gVentasTel = reader.GetString(ordGVentasTel);
                            _rTrafico = reader.GetString(ordRTrafico);
                            _rTraficoTel = reader.GetString(ordRTraficoTel);
                            _rVentas = reader.GetString(ordRVentas);
                            _rVentasTel = reader.GetString(ordRVentasTel);
                            _fechaAlta = reader.GetDateTime(ordFAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _recibeLibre = reader.GetBoolean(ordRecibeLibre);

                            proveedor = new Proveedor(_idProveedor, _clave, _nombre, _telefono, _gVentas, _gVentasTel, _rTrafico, _rTraficoTel, _rVentas, _rVentasTel, _fechaAlta, _activo, _idDatosFacturacion, _recibeLibre);
                            error = null;
                        }
                        result = new Result<Proveedor>(proveedor, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Consulta por clave", ex);
                result = new Result<Proveedor>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<Proveedor> consultarPorNombre(string clave)
        {
            Result<Proveedor> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarProveedorPorClave2",
                        new DbParameterDefinition(DbType.String, "@clave", clave)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, clave);
                        int _idProveedor;
                        string _clave;
                        string _nombre;
                        string _telefono;
                        string _gVentas;
                        string _gVentasTel;
                        string _rTrafico;
                        string _rTraficoTel;
                        string _rVentas;
                        string _rVentasTel;
                        DateTime _fechaAlta;
                        bool _activo;
                        int _idDatosFacturacion;
                        bool _recibeLibre;


                        int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordTelefono = reader.GetOrdinal("telefono");
                        int ordGVentas = reader.GetOrdinal("gerente_ventas");
                        int ordGVentasTel = reader.GetOrdinal("gerente_ventas_tel");
                        int ordRTrafico = reader.GetOrdinal("responsable_trafico");
                        int ordRTraficoTel = reader.GetOrdinal("responsable_trafico_tel");
                        int ordRVentas = reader.GetOrdinal("representante_ventas");
                        //int ordRVentasTel = reader.GetOrdinal("representante_ventas_tel");
                        int ordRVentasTel = reader.GetOrdinal("responsable_ventas");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordFAlta = reader.GetOrdinal("fecha_alta");
                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRecibeLibre = reader.GetOrdinal("recibeLibre");

                        Proveedor proveedor = null;
                        while (reader.Read())
                        {
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            _clave = reader.GetString(ordClave);
                            _nombre = reader.GetString(ordNombre);
                            _telefono = reader.GetString(ordTelefono);
                            _gVentas = reader.GetString(ordGVentas);
                            _gVentasTel = reader.GetString(ordGVentasTel);
                            _rTrafico = reader.GetString(ordRTrafico);
                            _rTraficoTel = reader.GetString(ordRTraficoTel);
                            _rVentas = reader.GetString(ordRVentas);
                            _rVentasTel = reader.GetString(ordRVentasTel);
                            _fechaAlta = reader.GetDateTime(ordFAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _recibeLibre = reader.GetBoolean(ordRecibeLibre);

                            proveedor = new Proveedor(_idProveedor, _clave, _nombre, _telefono, _gVentas, _gVentasTel, _rTrafico, _rTraficoTel, _rVentas, _rVentasTel, _fechaAlta, _activo, _idDatosFacturacion, _recibeLibre);
                            error = null;
                        }
                        result = new Result<Proveedor>(proveedor, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Consulta por nombre", ex);
                result = new Result<Proveedor>(null, new Error(ex.Message, clave));
            }
            return result;
        }

        public Result<Proveedor> consultarPorId(int id)
        {
            Result<Proveedor> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarProveedorPorID2",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + id);
                        int _idProveedor;
                        string _clave;
                        string _nombre;
                        string _telefono;
                        string _gVentas;
                        string _gVentasTel;
                        string _rTrafico;
                        string _rTraficoTel;
                        string _rVentas;
                        string _rVentasTel;
                        DateTime _fechaAlta;
                        bool _activo;
                        int _idDatosFacturacion;
                        bool _recibeLibre;

                        int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordTelefono = reader.GetOrdinal("telefono");
                        int ordGVentas = reader.GetOrdinal("gerente_ventas");
                        int ordGVentasTel = reader.GetOrdinal("gerente_ventas_tel");
                        int ordRTrafico = reader.GetOrdinal("responsable_trafico");
                        int ordRTraficoTel = reader.GetOrdinal("responsable_trafico_tel");
                        int ordRVentas = reader.GetOrdinal("representante_ventas");
                        //int ordRVentasTel = reader.GetOrdinal("representante_ventas_tel");
                        int ordRVentasTel = reader.GetOrdinal("responsable_ventas");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordFAlta = reader.GetOrdinal("fecha_alta");
                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRecibeLibre = reader.GetOrdinal("recibeLibre");

                        Proveedor proveedor = null;
                        while (reader.Read())
                        {
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            _clave = reader.GetString(ordClave);
                            _nombre = reader.GetString(ordNombre);
                            _telefono = reader.GetString(ordTelefono);
                            _gVentas = reader.GetString(ordGVentas);
                            _gVentasTel = reader.GetString(ordGVentasTel);
                            _rTrafico = reader.GetString(ordRTrafico);
                            _rTraficoTel = reader.GetString(ordRTraficoTel);
                            _rVentas = reader.GetString(ordRVentas);
                            _rVentasTel = reader.GetString(ordRVentasTel);
                            _fechaAlta = reader.GetDateTime(ordFAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _recibeLibre = reader.GetBoolean(ordRecibeLibre);

                            proveedor = new Proveedor(_idProveedor, _clave, _nombre, _telefono, _gVentas, _gVentasTel, _rTrafico, _rTraficoTel, _rVentas, _rVentasTel, _fechaAlta, _activo, _idDatosFacturacion,_recibeLibre);
                            error = null;
                        }
                        result = new Result<Proveedor>(proveedor, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Consulta por id", ex);
                result = new Result<Proveedor>(null, new Error(ex.Message, ""+id));
            }
            return result;
        }


        public Result<List<Proveedor>> consultarCatalogoCompleto()
        {
            Result<List<Proveedor>> result = null;
            List<Proveedor> lp = new List<Proveedor>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoProveedor"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idProveedor;
                        string _clave;
                        string _nombre;
                        string _telefono;
                        string _gVentas;
                        string _gVentasTel;
                        string _rTrafico;
                        string _rTraficoTel;
                        string _rVentas;
                        string _rVentasTel;
                        DateTime _fechaAlta;
                        bool _activo;
                        int _idDatosFacturacion;


                        int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                        int ordClave = reader.GetOrdinal("clave");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordTelefono = reader.GetOrdinal("telefono");
                        int ordGVentas = reader.GetOrdinal("gerente_ventas");
                        int ordGVentasTel = reader.GetOrdinal("gerente_ventas_tel");
                        int ordRTrafico = reader.GetOrdinal("responsable_trafico");
                        int ordRTraficoTel = reader.GetOrdinal("responsable_trafico_tel");
                        int ordRVentas = reader.GetOrdinal("representante_ventas");
                        //int ordRVentasTel = reader.GetOrdinal("representante_ventas_tel");
                        int ordRVentasTel = reader.GetOrdinal("responsable_ventas");
                        int ordActivo = reader.GetOrdinal("activo");
                        int ordFAlta = reader.GetOrdinal("fecha_alta");
                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");

                        Proveedor proveedor = null;
                        while (reader.Read())
                        {
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            _clave = reader.GetString(ordClave);
                            _nombre = reader.GetString(ordNombre);
                            _telefono = reader.GetString(ordTelefono);
                            _gVentas = reader.GetString(ordGVentas);
                            _gVentasTel = reader.GetString(ordGVentasTel);
                            _rTrafico = reader.GetString(ordRTrafico);
                            _rTraficoTel = reader.GetString(ordRTraficoTel);
                            _rVentas = reader.GetString(ordRVentas);
                            _rVentasTel = reader.GetString(ordRVentasTel);
                            _fechaAlta = reader.GetDateTime(ordFAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);

                            proveedor = new Proveedor(_idProveedor, _clave, _nombre, _telefono, _gVentas, _gVentasTel, _rTrafico, _rTraficoTel, _rVentas, _rVentasTel, _fechaAlta, _activo, _idDatosFacturacion,false);
                            error = null;
                            lp.Add(proveedor);
                        }
                        result = new Result<List<Proveedor>>(lp, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Catalogo completo", ex);
                result = new Result<List<Proveedor>>(null, new Error(ex.Message, "Proveedor"));
            }
            return result;
        }

        public Result<int> guardar(Proveedor proveedor)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave",proveedor.clave),
                                                       new DbParameterDefinition(DbType.String, "@nombre", proveedor.nombre),
                                                       new DbParameterDefinition(DbType.String, "@gerenteVentas", proveedor.gerenteVentasNombre),
                                                       new DbParameterDefinition(DbType.String, "@gerenteVentasTel", proveedor.gerenteVentasTel),
                                                       new DbParameterDefinition(DbType.String, "@responsableTrafico", proveedor.responsableTraficoNombre),
                                                       new DbParameterDefinition(DbType.String, "@responsableTraficoTel",proveedor.responsableTraficoTel),
                                                       new DbParameterDefinition(DbType.String, "@representanteVenta", proveedor.representanteVentasNombre),
                                                       new DbParameterDefinition(DbType.String, "@representanteVentaTel", proveedor.responsableTraficoTel),
                                                       new DbParameterDefinition(DbType.String, "@telefono", proveedor.telefono),
                                                       new DbParameterDefinition(DbType.Int32, "@idDatosFacturacion", proveedor.idDatosFacturacion),
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarProveedor", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idProveedor;
                            int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            result = new Result<int>(_idProveedor, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Proveedor"));
            }
            return result;
        }

        public Result<int> actualizar(Proveedor proveedor)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", proveedor.clave),
                                                       new DbParameterDefinition(DbType.String, "@nombre", proveedor.nombre),
                                                       new DbParameterDefinition(DbType.String, "@gerenteVentas", proveedor.gerenteVentasNombre),
                                                       new DbParameterDefinition(DbType.String, "@gerenteVentasTel", proveedor.gerenteVentasTel),
                                                       new DbParameterDefinition(DbType.String, "@responsableTrafico", proveedor.responsableTraficoNombre),
                                                       new DbParameterDefinition(DbType.String, "@responsableTraficoTel", proveedor.responsableTraficoTel),
                                                       new DbParameterDefinition(DbType.String, "@representanteVenta", proveedor.representanteVentasNombre),
                                                       new DbParameterDefinition(DbType.String, "@representanteVentaTel", proveedor.representanteVentasTel),
                                                       new DbParameterDefinition(DbType.String, "@telefono", proveedor.telefono),
                                                       new DbParameterDefinition(DbType.Byte,  "@activo", proveedor.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarProveedor", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idProveedor;
                            int ordIdProveedor = reader.GetOrdinal("id_proveedor");
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            result = new Result<int>(_idProveedor, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Proveedor: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Proveedor"));
            }
            return result;
        }
    }
}
