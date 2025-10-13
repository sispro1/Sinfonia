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
    public class DAODatosFacturacion: IDatosFacturacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<DatosFacturacion> buscarPorId(int id)
        {
            Result<DatosFacturacion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarDatosFacturacionPorId",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + id);
                       
                        int _idDatosFacturacion;
                        int _idCFDI;
                        string _rfc;
                        string _rSocial;
                        string _calle;
                        String _nInt;
                        String _nExt;
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        int _idColonia;
                        string _email;
                        int _idRegimen;


                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRFC = reader.GetOrdinal("rfc");
                        int ordRSocial = reader.GetOrdinal("razon_social");
                        int ordCalle = reader.GetOrdinal("calle");
                        int ordNInt = reader.GetOrdinal("no_interior");
                        int ordNExt = reader.GetOrdinal("no_exterior");
                        int ordCP = reader.GetOrdinal("id_cp");
                        int ordEstado = reader.GetOrdinal("id_estado");
                        int ordMunicipio = reader.GetOrdinal("id_municipio");
                        int ordColonia = reader.GetOrdinal("id_colonia");
                        int ordCorreo = reader.GetOrdinal("email");
                        int ordIdCFDI = reader.GetOrdinal("id_uso_cfdi");
                        int ordIdRegimen = reader.GetOrdinal("id_Regimen_Fiscal");

                        DatosFacturacion datosFactura = null;
                        while (reader.Read())
                        {
                            
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _rfc = reader.GetString(ordRFC);
                            _rSocial = reader.GetString(ordRSocial);
                            _calle = reader.GetString(ordCalle);
                            _nInt = reader.GetString(ordNInt);
                            _nExt = reader.GetString(ordNExt);
                            _idCP = reader.GetInt32(ordCP);
                            _idEstado = reader.GetInt32(ordEstado);
                            _idMunicipio = reader.GetInt32(ordMunicipio);
                            _idColonia = reader.GetInt32(ordColonia);
                            _idCFDI = reader.GetInt32(ordIdCFDI);
                            _idRegimen = reader.GetInt32(ordIdRegimen);
                            _email = reader.GetString(ordCorreo);
                            datosFactura = new DatosFacturacion(_idDatosFacturacion, _rfc, _rSocial, _nExt, _nInt, _idEstado, _idMunicipio, _idColonia, _email, _idCP, _idCFDI, _calle, _idRegimen);
                            error = null;
                        }
                        result = new Result<DatosFacturacion>(datosFactura, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Consulta por id", ex);
                result = new Result<DatosFacturacion>(null, new Error(ex.Message, "" + id));
            }
            return result;
        }

        public Result<List<DatosFacturacion>> consultarCatalogoCompleto()
        {
            Result<List<DatosFacturacion>> result = null;
            List<DatosFacturacion> lp = new List<DatosFacturacion>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoDatosFacturacion"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idDatosFacturacion;
                        int _idCFDI;
                        string _rfc;
                        string _rSocial;
                        string _calle;
                        String _nInt;
                        String _nExt;
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        int _idColonia;
                        string _email;

                        int _idRegimen;


                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRFC = reader.GetOrdinal("rfc");
                        int ordRSocial = reader.GetOrdinal("razon_social");
                        int ordCalle = reader.GetOrdinal("calle");
                        int ordNInt = reader.GetOrdinal("no_interior");
                        int ordNExt = reader.GetOrdinal("no_exterior");
                        int ordCP = reader.GetOrdinal("representante_ventas");
                        int ordEstado = reader.GetOrdinal("representante_ventas");
                        int ordMunicipio = reader.GetOrdinal("representante_ventas");
                        int ordColonia = reader.GetOrdinal("representante_ventas");
                        int ordTelefonoIF = reader.GetOrdinal("representante_ventas");
                        int ordCorreo = reader.GetOrdinal("email");
                        int ordIdCFDI = reader.GetOrdinal("id_uso_cfdi");
                        int ordIdRegimen = reader.GetOrdinal("id_Regimen_Fiscal");

                        DatosFacturacion datosFactura = null;
                        while (reader.Read())
                        {
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _rfc = reader.GetString(ordRFC);
                            _rSocial = reader.GetString(ordRSocial);
                            _calle = reader.GetString(ordCalle);
                            _nInt = reader.GetString(ordNInt);
                            _nExt = reader.GetString(ordNExt);
                            _idCP = reader.GetInt32(ordCP);
                            _idEstado = reader.GetInt32(ordEstado);
                            _idMunicipio = reader.GetInt32(ordMunicipio);
                            _idColonia = reader.GetInt32(ordColonia);
                            _idCFDI = reader.GetInt32(ordIdCFDI);
                            _idRegimen = reader.GetInt32(ordIdRegimen);
                            _email = reader.GetString(ordCorreo);
                            datosFactura = new DatosFacturacion(_idDatosFacturacion, _rfc, _rSocial, _nExt, _nInt, _idEstado, _idMunicipio, _idColonia, _email, _idCP, _idCFDI, _calle,_idRegimen);
                            error = null;
                            lp.Add(datosFactura);
                        }
                        result = new Result<List<DatosFacturacion>>(lp, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Catalogo completo", ex);
                result = new Result<List<DatosFacturacion>>(null, new Error(ex.Message, "DatosFacturacion"));
            }
            return result;
        }

        public Result<int> guardar(DatosFacturacion ln)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@RFC", ln.rfc),
                                                       new DbParameterDefinition(DbType.String, "@razon", ln.razonSocial),
                                                       new DbParameterDefinition(DbType.String, "@calle", ln.calle),
                                                       new DbParameterDefinition(DbType.String, "@numExt", ln.numExt),
                                                       new DbParameterDefinition(DbType.String, "@numInt", ln.numInt),
                                                       new DbParameterDefinition(DbType.Int32, "@idCP", ln.idCP),
                                                       new DbParameterDefinition(DbType.Int32, "@idEstado", ln.idEstado),
                                                       new DbParameterDefinition(DbType.Int32, "@idMunicipio", ln.idMunicipio),
                                                       new DbParameterDefinition(DbType.Int32, "@idColonia", ln.idColonia),
                                                       new DbParameterDefinition(DbType.String, "@email", ln.email),
                                                       new DbParameterDefinition(DbType.Int32, "@idUsoCfdi", ln.idUsoCfdi),
                                                       new DbParameterDefinition(DbType.Int32, "@idRegimen", ln.idRegimen)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_guardarDatosFacturacion", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idProveedor;
                            int ordIdProveedor = reader.GetOrdinal("id_datos_facturacion");
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            if (_idProveedor == 0)
                            {
                                var mensaje = reader.GetString(reader.GetOrdinal("mensaje"));
                                result = new Result<int>(0, new Error(mensaje, "Datos Facturación"));
                            }
                            else
                                result = new Result<int>(_idProveedor, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Datos Facturación"));
            }
            return result;
        }

        public Result<int> actualizar(DatosFacturacion ln, string clave)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@clave", clave),
                                                       new DbParameterDefinition(DbType.String, "@RFC", ln.rfc),
                                                       new DbParameterDefinition(DbType.String, "@razon", ln.razonSocial),
                                                       new DbParameterDefinition(DbType.String, "@calle", ln.calle),
                                                       new DbParameterDefinition(DbType.String, "@numExt", ln.numExt),
                                                       new DbParameterDefinition(DbType.String, "@numInt", ln.numInt),
                                                       new DbParameterDefinition(DbType.Int32, "@idCP", ln.idCP),
                                                       new DbParameterDefinition(DbType.Int32, "@idEstado", ln.idEstado),
                                                       new DbParameterDefinition(DbType.Int32, "@idMunicipio", ln.idMunicipio),
                                                       new DbParameterDefinition(DbType.Int32, "@idColonia", ln.idColonia),
                                                       new DbParameterDefinition(DbType.String, "@email", ln.email),
                                                       new DbParameterDefinition(DbType.String, "@idUsoCfdi", ln.idUsoCfdi),
                                                       new DbParameterDefinition(DbType.String, "@idDatosFacturacion", ln.idDatosFacturacion),
                                                       new DbParameterDefinition(DbType.Int32, "@idRegimenFiscal", ln.idRegimen)
                                                       
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarDatosFacturacion", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idProveedor;
                            int ordIdProveedor = reader.GetOrdinal("id_datos_facturacion");
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            result = new Result<int>(_idProveedor, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: ACtualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Datos Facturación"));
            }
            return result;
        }

        public Result<String> eliminarDatosFacturacion(int idDatosFacturacion)
        {
            String resultado = "Error";
            Result<String> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@idDatoFact", idDatosFacturacion)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spEliminarDatosFacturacion", dbParametros))
                    {
                        while (reader.Read())
                        {
                            resultado = reader.GetString(reader.GetOrdinal("respuesta"));
                            result = new Result<String>(resultado, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Guardar", ex);
                result = new Result<String>("Error", new Error(ex.Message, "Datos Facturación"));
            }
            return result;
        }


        public Result<DatosFacturacion> buscarPorRFC(string rfc)
        {
            Result<DatosFacturacion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarDatosFacturacionPorRFC",
                        new DbParameterDefinition(DbType.String, "@rfc", rfc)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + rfc);

                        int _idDatosFacturacion;
                        int _idCFDI;
                        string _rfc;
                        string _rSocial;
                        string _calle;
                        String _nInt;
                        String _nExt;
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        int _idColonia;
                        string _email;
                        int _idRegimen;


                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRFC = reader.GetOrdinal("rfc");
                        int ordRSocial = reader.GetOrdinal("razon_social");
                        int ordCalle = reader.GetOrdinal("calle");
                        int ordNInt = reader.GetOrdinal("no_interior");
                        int ordNExt = reader.GetOrdinal("no_exterior");
                        int ordCP = reader.GetOrdinal("id_cp");
                        int ordEstado = reader.GetOrdinal("id_estado");
                        int ordMunicipio = reader.GetOrdinal("id_municipio");
                        int ordColonia = reader.GetOrdinal("id_colonia");
                        int ordCorreo = reader.GetOrdinal("email");
                        int ordIdCFDI = reader.GetOrdinal("id_uso_cfdi");
                        int ordIdRegimen = reader.GetOrdinal("id_Regimen_Fiscal");


                        DatosFacturacion datosFactura = null;
                        while (reader.Read())
                        {
                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _rfc = reader.GetString(ordRFC);
                            _rSocial = reader.GetString(ordRSocial);
                            _calle = reader.GetString(ordCalle);
                            _nInt = reader.GetString(ordNInt);
                            _nExt = reader.GetString(ordNExt);
                            _idCP = reader.GetInt32(ordCP);
                            _idEstado = reader.GetInt32(ordEstado);
                            _idMunicipio = reader.GetInt32(ordMunicipio);
                            _idColonia = reader.GetInt32(ordColonia);
                            _idCFDI = reader.GetInt32(ordIdCFDI);
                            _email = reader.GetString(ordCorreo);
                            _idRegimen = reader.GetInt32(ordIdRegimen);
                            datosFactura = new DatosFacturacion(_idDatosFacturacion, _rfc, _rSocial, _nExt, _nInt, _idEstado, _idMunicipio, _idColonia, _email, _idCP, _idCFDI, _calle,_idRegimen);
                            error = null;
                        }
                        result = new Result<DatosFacturacion>(datosFactura, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Consulta por RFC", ex);
                result = new Result<DatosFacturacion>(null, new Error(ex.Message, "" + rfc));
            }
            return result;
        }
        public Result<int> actualizarPorIdDatosFacturacion(DatosFacturacion df, int idDatosFacturacion)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@idDatosFac", idDatosFacturacion),
                                                       new DbParameterDefinition(DbType.String, "@RFC", df.rfc),
                                                       new DbParameterDefinition(DbType.String, "@razon", df.razonSocial),
                                                       new DbParameterDefinition(DbType.String, "@calle", df.calle),
                                                       new DbParameterDefinition(DbType.String, "@numExt", df.numExt),
                                                       new DbParameterDefinition(DbType.String, "@numInt", df.numInt),
                                                       new DbParameterDefinition(DbType.Int32, "@idCP", df.idCP),
                                                       new DbParameterDefinition(DbType.Int32, "@idEstado", df.idEstado),
                                                       new DbParameterDefinition(DbType.Int32, "@idMunicipio", df.idMunicipio),
                                                       new DbParameterDefinition(DbType.Int32, "@idColonia", df.idColonia),
                                                       new DbParameterDefinition(DbType.String, "@email", df.email),
                                                       new DbParameterDefinition(DbType.String, "@idUsoCfdi", df.idUsoCfdi),
                                                       new DbParameterDefinition(DbType.String, "@idRegimen", df.idRegimen)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_actualizarDatosFacturacionporIdDatosFacturacion", dbParametros))
                    {
                        while (reader.Read())
                        {
                            int _idProveedor;
                            int ordIdProveedor = reader.GetOrdinal("id_datos_facturacion");
                            _idProveedor = reader.GetInt32(ordIdProveedor);
                            result = new Result<int>(_idProveedor, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Actualizar por facturacion", ex);
                result = new Result<int>(0, new Error(ex.Message, "Datos Facturación"));
            }
            return result;
        }
        public Result<DatosFacturacion> buscarPorRazonSocial(string razon)
        {
            Result<DatosFacturacion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_buscarDatosFacturacionPorRazon",
                        new DbParameterDefinition(DbType.String, "@razon", razon)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + razon);

                        int _idDatosFacturacion;
                        int _idCFDI;
                        string _rfc;
                        string _rSocial;
                        string _calle;
                        String _nInt;
                        String _nExt;
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        int _idColonia;
                        string _email;
                        int _idRegimen;


                        int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
                        int ordRFC = reader.GetOrdinal("rfc");
                        int ordRSocial = reader.GetOrdinal("razon_social");
                        int ordCalle = reader.GetOrdinal("calle");
                        int ordNInt = reader.GetOrdinal("no_interior");
                        int ordNExt = reader.GetOrdinal("no_exterior");
                        int ordCP = reader.GetOrdinal("id_cp");
                        int ordEstado = reader.GetOrdinal("id_estado");
                        int ordMunicipio = reader.GetOrdinal("id_municipio");
                        int ordColonia = reader.GetOrdinal("id_colonia");
                        int ordCorreo = reader.GetOrdinal("email");
                        int ordIdCFDI = reader.GetOrdinal("id_uso_cfdi");
                        int ordIdRegimen = reader.GetOrdinal("id_Regimen_Fiscal");

                        DatosFacturacion datosFactura = null;
                        while (reader.Read())
                        {

                            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
                            _rfc = reader.GetString(ordRFC);
                            _rSocial = reader.GetString(ordRSocial);
                            _calle = reader.GetString(ordCalle);
                            _nInt = reader.GetString(ordNInt);
                            _nExt = reader.GetString(ordNExt);
                            _idCP = reader.GetInt32(ordCP);
                            _idEstado = reader.GetInt32(ordEstado);
                            _idMunicipio = reader.GetInt32(ordMunicipio);
                            _idColonia = reader.GetInt32(ordColonia);
                            _idCFDI = reader.GetInt32(ordIdCFDI);
                            _email = reader.GetString(ordCorreo);
                            _idRegimen = reader.GetInt32(ordIdRegimen);
                            datosFactura = new DatosFacturacion(_idDatosFacturacion, _rfc, _rSocial, _nExt, _nInt, _idEstado, _idMunicipio, _idColonia, _email, _idCP, _idCFDI, _calle, _idRegimen);
                            error = null;
                        }
                        result = new Result<DatosFacturacion>(datosFactura, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Consulta por razon social", ex);
                result = new Result<DatosFacturacion>(null, new Error(ex.Message, "" + razon));
            }
            return result;
        }
        public Result<bool> existeRFC(string rfc)
        {
            Result<bool> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spExisteRFC", new DbParameterDefinition(DbType.String, "@rfc", rfc)))
                    {
                        if (reader.Read())
                        {
                            int existeInt = reader.GetInt32(reader.GetOrdinal("existe"));
                            bool existe;
                            if (existeInt == 0)
                                existe = false;
                            else
                                existe = true;
                            result = new Result<bool>(existe, null);
                        }
                        else
                        {
                            result = new Result<bool>(false, new Error(Errores.SIN_RESULTADOS, "RFC"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Existe RFC", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Artículo Código Equivalente"));
            }
            return result;
        }


        public Result<DatosFacturacion> buscarPorIdCliente(int idCliente)
        {
            Result<DatosFacturacion> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaDatosFacturacionPendiente",
                        new DbParameterDefinition(DbType.Int32, "@idCliente", idCliente)))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "" + idCliente);

                        DatosFacturacion datosFactura = null;
                        while (reader.Read())
                        {
                            datosFactura = crearDatosFacturacion(reader);
                            error = null;
                        }
                        result = new Result<DatosFacturacion>(datosFactura, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion: Consulta por id Cliente", ex);
                result = new Result<DatosFacturacion>(null, new Error(ex.Message, "" + idCliente));
            }
            return result;
        }

        private DatosFacturacion crearDatosFacturacion(IDataReader reader)
        {
            int _idDatosFacturacion = reader.GetInt32(reader.GetOrdinal("id_datos_facturacion"));
            String _rfc = reader.GetString(reader.GetOrdinal("rfc"));
            String _rSocial = reader.GetString(reader.GetOrdinal("razon_social"));
            String _calle = reader.GetString(reader.GetOrdinal("calle"));
            String _nInt = reader.GetString(reader.GetOrdinal("no_interior"));
            String _nExt = reader.GetString(reader.GetOrdinal("no_exterior"));
            int _idCP = reader.GetInt32(reader.GetOrdinal("id_cp"));
            int _idEstado = reader.GetInt32(reader.GetOrdinal("id_estado"));
            int _idMunicipio = reader.GetInt32(reader.GetOrdinal("id_municipio"));
            int _idColonia = reader.GetInt32(reader.GetOrdinal("id_colonia"));
            int _idCFDI = reader.GetInt32(reader.GetOrdinal("id_uso_cfdi"));
            String _email = reader.GetString(reader.GetOrdinal("email"));
            String usoCFDI = reader.GetString(reader.GetOrdinal("uso_cfdi"));
            int _idRegimen = reader.GetInt32(reader.GetOrdinal("id_Regimen_Fiscal"));

            return new DatosFacturacion(_idDatosFacturacion, _rfc, _rSocial, _nExt, _nInt, _idEstado, _idMunicipio, _idColonia, _email, _idCP, _idCFDI, _calle, usoCFDI, _idRegimen);
        }
    }
}
