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
    public class DAOCatalogosEstaticos : ICatalogosEstaticos
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<List<Estado>> consultarCatalogoEstado()
        {
            Result<List<Estado>> result = null;
            List<Estado> lEstados = new List<Estado>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultaEstado"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idEstado;
                        string _nombre;
                        string _abreviacion;
                        string _claveSAT;

                        int ordIdEstado = reader.GetOrdinal("id_estado");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordAbreviacion = reader.GetOrdinal("abreviacion");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        Estado estado = null;
                        while (reader.Read())
                        {
                            _idEstado = reader.GetInt32(ordIdEstado);
                            _nombre = reader.GetString(ordNombre);
                            _abreviacion = reader.GetString(ordAbreviacion);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            estado = new Estado(_idEstado, _abreviacion, _nombre, _claveSAT);
                            error = null;
                            lEstados.Add(estado);
                        }
                        result = new Result<List<Estado>>(lEstados, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Consulta Estado", ex);
                result = new Result<List<Estado>>(null, new Error(ex.Message, "Estado"));
            }
            return result;
        }

        public Result<List<Municipio>> consultarCatalogoMunicipio(int idEstado)
        {
            Result<List<Municipio>> result = null;
            List<Municipio> lMunicipios = new List<Municipio>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultaMunicipio",
                        new DbParameterDefinition(DbType.Int32, "@id", idEstado)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idMunicipio;
                        string _nombre;
                        int _idEstado;
                        string _claveSAT;

                        int ordIdMunicipio = reader.GetOrdinal("id_municipio");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordIdEstado = reader.GetOrdinal("id_estado");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        Municipio municipio = null;
                        while (reader.Read())
                        {

                            _idMunicipio = reader.GetInt32(ordIdMunicipio);
                            _idEstado = reader.GetInt32(ordIdEstado);
                            _nombre = reader.GetString(ordNombre);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            municipio = new Municipio(_idMunicipio, _idEstado, _nombre, _claveSAT);
                            error = null;
                            lMunicipios.Add(municipio);
                        }
                        result = new Result<List<Municipio>>(lMunicipios, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Municipio", ex);
                result = new Result<List<Municipio>>(null, new Error(ex.Message, "Municipio"));
            }
            return result;
        }

        public Result<List<Colonia>> consultarCatalogoColonia(int idCP)
        {
            Result<List<Colonia>> result = null;
            List<Colonia> lColonia = new List<Colonia>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultaColonia",
                        new DbParameterDefinition(DbType.Int32, "@id", idCP)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idCP;
                        string _nombre;
                        int _idColonia;
                        string _claveSAT;

                        int ordIdCP = reader.GetOrdinal("id_cp");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordIdColonia = reader.GetOrdinal("id_colonia");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        Colonia colonia = null;
                        while (reader.Read())
                        {

                            _idCP = reader.GetInt32(ordIdCP);
                            _idColonia = reader.GetInt32(ordIdColonia);
                            _nombre = reader.GetString(ordNombre);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            colonia = new Colonia(_idColonia, _idCP, _nombre, _claveSAT);
                            error = null;
                            lColonia.Add(colonia);
                        }
                        result = new Result<List<Colonia>>(lColonia, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Colonia", ex);
                result = new Result<List<Colonia>>(null, new Error(ex.Message, "Colonia"));
            }
            return result;
        }

        public Result<List<Modulo>> consultarCatalogoModulo()
        {
            Result<List<Modulo>> result = null;
            List<Modulo> lModulos = new List<Modulo>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoModulo"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idModulo;
                        string _descripcion, _nombre;

                        int ordIdModulo = reader.GetOrdinal("id_modulo");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        Modulo modulo;
                        while (reader.Read())
                        {

                            _idModulo = reader.GetInt32(ordIdModulo);
                            _nombre = reader.GetString(ordNombre);
                            _descripcion = reader.GetString(ordDescripcion);
                            modulo = new Modulo(_idModulo, _nombre, _descripcion);
                            error = null;
                            lModulos.Add(modulo);
                        }
                        result = new Result<List<Modulo>>(lModulos, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Modulo", ex);
                result = new Result<List<Modulo>>(null, new Error(ex.Message, "Modulo"));
            }
            return result;
        }
        public Result<List<Permiso>> consultarCatalogoPermiso()
        {
            Result<List<Permiso>> result = null;
            List<Permiso> lPermisos = new List<Permiso>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoPermiso"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idPermiso;
                        string _nombre;
                        string _descripcion;

                        int ordIdPermiso = reader.GetOrdinal("id_permiso");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        Permiso permiso;
                        while (reader.Read())
                        {

                            _idPermiso = reader.GetInt32(ordIdPermiso);
                            _nombre = reader.GetString(ordNombre);
                            _descripcion = reader.GetString(ordDescripcion);
                            permiso = new Permiso(_idPermiso, _nombre, _descripcion);
                            error = null;
                            lPermisos.Add(permiso);
                        }
                        result = new Result<List<Permiso>>(lPermisos, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Permisos", ex);
                result = new Result<List<Permiso>>(null, new Error(ex.Message, "Modulo"));
            }
            return result;
        }
        public Result<CodigoPostal> consultarCodigoPostalporNombre(string nombre)
        {
            Result<CodigoPostal> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCodigoPostalporNombre",
                        new DbParameterDefinition(DbType.String, "@nombre", nombre)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        string _claveSAT, _nombre;

                        int ordIdCP = reader.GetOrdinal("id_cp");
                        int ordIdEstado = reader.GetOrdinal("id_estado");
                        int ordIdMunicipio = reader.GetOrdinal("id_municipio");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        CodigoPostal cp = null;
                        while (reader.Read())
                        {

                            _idCP = reader.GetInt32(ordIdCP);
                            _idEstado = reader.GetInt32(ordIdEstado);
                            _idMunicipio = reader.GetInt32(ordIdMunicipio);
                            _nombre = reader.GetString(ordNombre);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            cp = new CodigoPostal(_idCP, _idEstado, _idMunicipio, _nombre, _claveSAT);
                            error = null;
                        }
                        result = new Result<CodigoPostal>(cp, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("CAtalogos estaticos: Codigo postal por nombre", ex);
                result = new Result<CodigoPostal>(null, new Error(ex.Message, nombre));
            }
            return result;
        }

        public Result<List<TipoCaja>> consultarCatalogoTipodeCaja() {
            Result<List<TipoCaja>> result = null;
            List<TipoCaja> list = new List<TipoCaja>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCatalogoTipodeCaja"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idTipoCaja;
                        DateTime _fechaAlta;
                        string _nombre;

                        int ordIdTipoCaja = reader.GetOrdinal("id_tipo_caja");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");

                        while (reader.Read())
                        {

                            _idTipoCaja = reader.GetInt32(ordIdTipoCaja);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _nombre = reader.GetString(ordNombre);
                            list.Add(new TipoCaja(_idTipoCaja, _nombre, _fechaAlta));
                            error = null;
                        }
                        result = new Result<List<TipoCaja>>(list, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Tipo de caja", ex);
                result = new Result<List<TipoCaja>>(null, new Error(ex.Message, ""));
            }
            return result;
        }
        public Result<List<CFDI>> consultarCatalogoCFDI()
        {
            Result<List<CFDI>> result = null;
            List<CFDI> lCFDI = new List<CFDI>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_ConsultarCatalogoCFDI"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idUsoCFDI;
                        string _claveSAT;
                        string _descripcion;
                        bool _activo;

                        int ordIdUsoCFDI = reader.GetOrdinal("id_uso_cfdi");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");
                        int ordActivo = reader.GetOrdinal("activo");

                        CFDI cfdi = null;
                        while (reader.Read())
                        {

                            _idUsoCFDI = reader.GetInt32(ordIdUsoCFDI);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _descripcion = reader.GetString(ordDescripcion);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            cfdi = new CFDI(_idUsoCFDI, _activo, _descripcion, _claveSAT);
                            error = null;
                            lCFDI.Add(cfdi);

                        }
                        result = new Result<List<CFDI>>(lCFDI, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: CFDI", ex);
                result = new Result<List<CFDI>>(null, new Error(ex.Message, "cfdi"));
            }
            return result;
        }

        public Result<List<Regimenfiscal>> consultarCatalogoRegimenFiscal()
        {
            Result<List<Regimenfiscal>> result = null;
            List<Regimenfiscal> lCFDI = new List<Regimenfiscal>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_ConsultarCatalogoRegimenFiscal"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idRegimen;
                        string _claveSAT;
                        string _descripcion;
                        bool _activo;

                        int ordIdRegimen = reader.GetOrdinal("id_RegimenFiscal");
                        int ordDescripcion = reader.GetOrdinal("descripcion");
                        int ordClaveSAT = reader.GetOrdinal("c_RegimenFiscal");
                        int ordActivo = reader.GetOrdinal("activo");

                        Regimenfiscal regimen = null;
                        while (reader.Read())
                        {

                            _idRegimen = reader.GetInt32(ordIdRegimen);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _descripcion = reader.GetString(ordDescripcion);
                            _activo = Convert.ToBoolean(reader.GetBoolean(ordActivo));

                            regimen = new Regimenfiscal(_idRegimen, _activo, _descripcion, _claveSAT);
                            error = null;
                            lCFDI.Add(regimen);

                        }
                        result = new Result<List<Regimenfiscal>>(lCFDI, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: CFDI", ex);
                result = new Result<List<Regimenfiscal>>(null, new Error(ex.Message, "cfdi"));
            }
            return result;
        }


        public Result<CodigoPostal> consultarCodigoPostalporId(int id)
        {
            Result<CodigoPostal> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCodigoPostalporId",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        string _claveSAT, _nombre;

                        int ordIdCP = reader.GetOrdinal("id_cp");
                        int ordIdEstado = reader.GetOrdinal("id_estado");
                        int ordIdMunicipio = reader.GetOrdinal("id_municipio");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");

                        CodigoPostal cp = null;
                        while (reader.Read())
                        {
                            _idCP = reader.GetInt32(ordIdCP);
                            _idEstado = reader.GetInt32(ordIdEstado);
                            _idMunicipio = reader.GetInt32(ordIdMunicipio);
                            _nombre = reader.GetString(ordNombre);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            cp = new CodigoPostal(_idCP, _idEstado, _idMunicipio, _nombre, _claveSAT);
                            error = null;
                        }
                        result = new Result<CodigoPostal>(cp, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Codigo postal por id", ex);
                result = new Result<CodigoPostal>(null, new Error(ex.Message, id.ToString()));
            }
            return result;
        }
        public Result<CodigoPostal> consultarCodigoPostalporIdTexto(int id)
        {
            Result<CodigoPostal> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCodigoPostalporIdTexto",
                        new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idCP;
                        int _idEstado;
                        int _idMunicipio;
                        string _estado;
                        string _municipio;
                        string _claveSAT, _nombre;

                        int ordIdCP = reader.GetOrdinal("id_cp");
                        int ordIdEstado = reader.GetOrdinal("id_estado");
                        int ordIdMunicipio = reader.GetOrdinal("id_municipio");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordClaveSAT = reader.GetOrdinal("clave_sat");
                        int ordEstado = reader.GetOrdinal("estado");
                        int ordMunicipio = reader.GetOrdinal("municipio");

                        CodigoPostal cp = null;
                        while (reader.Read())
                        {
                            _idCP = reader.GetInt32(ordIdCP);
                            _idEstado = reader.GetInt32(ordIdEstado);
                            _idMunicipio = reader.GetInt32(ordIdMunicipio);
                            _nombre = reader.GetString(ordNombre);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _estado = reader.GetString(ordEstado);
                            _municipio = reader.GetString(ordMunicipio);
                            cp = new CodigoPostal(_idCP, _idEstado, _idMunicipio, _nombre, _claveSAT, _estado, _municipio);
                            error = null;
                        }
                        result = new Result<CodigoPostal>(cp, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Codigo postal por id", ex);
                result = new Result<CodigoPostal>(null, new Error(ex.Message, id.ToString()));
            }
            return result;
        }
        public Result<List<Zona>> consultarCatalogoZona()
        {
            Result<List<Zona>> result = null;
            List<Zona> lZona = new List<Zona>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("sp_consultarCatalogoZona"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idZona;
                        string _nombre;
                        DateTime _fechaAlta;
                        bool _activo;

                        int ordIdZona = reader.GetOrdinal("id_zona");
                        int ordNombre = reader.GetOrdinal("nombre");
                        int ordFechaAlta = reader.GetOrdinal("fecha_alta");
                        int ordActivo = reader.GetOrdinal("activo");

                        Zona zona = null;
                        while (reader.Read())
                        {

                            _idZona = reader.GetInt32(ordIdZona);
                            _nombre = reader.GetString(ordNombre);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));

                            zona = new Zona(_idZona, _nombre, _fechaAlta, _activo);
                            error = null;
                            lZona.Add(zona);

                        }
                        if (lZona.Count > 0)
                            result = new Result<List<Zona>>(lZona, error);
                        else
                            result = new Result<List<Zona>>(null, new Error(Errores.SIN_RESULTADOS, "consultarCatalogoZona"));
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Zona", ex);
                result = new Result<List<Zona>>(null, new Error(ex.Message, "zonas"));
            }
            return result;
        }
        public Result<List<CondicionPromocion>> consultarCatalogoCondicionPromocion()
        {
            Result<List<CondicionPromocion>> result = null;
            List<CondicionPromocion> lCondicionPromocion = new List<CondicionPromocion>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCatalogoCondicionPromocion"))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idCondicionPromocion;
                        string _descripcion;

                        int ordIdCondicionPromocion = reader.GetOrdinal("idCondicionPromocion");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        CondicionPromocion condicion = null;
                        while (reader.Read())
                        {

                            _idCondicionPromocion = reader.GetInt32(ordIdCondicionPromocion);
                            _descripcion = reader.GetString(ordDescripcion);

                            condicion = new CondicionPromocion(_idCondicionPromocion, _descripcion);
                            error = null;
                            lCondicionPromocion.Add(condicion);

                        }
                        result = new Result<List<CondicionPromocion>>(lCondicionPromocion, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Condicion promocion", ex);
                result = new Result<List<CondicionPromocion>>(null, new Error(ex.Message, "condicion promoción"));
            }
            return result;
        }
        public Result<List<AplicaPromocion>> consultarCatalogoAplicaPromocion()
        {
            Result<List<AplicaPromocion>> result = null;
            List<AplicaPromocion> lAplicaPromocion = new List<AplicaPromocion>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCatalogoAplicaPromocion"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idAplicaPromocion;
                        string _descripcion;

                        int ordIdAplicaPromocion = reader.GetOrdinal("idAplicaPromocion");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        AplicaPromocion aplica = null;
                        while (reader.Read())
                        {

                            _idAplicaPromocion = reader.GetInt32(ordIdAplicaPromocion);
                            _descripcion = reader.GetString(ordDescripcion);

                            aplica = new AplicaPromocion(_idAplicaPromocion, _descripcion);
                            error = null;
                            lAplicaPromocion.Add(aplica);

                        }
                        result = new Result<List<AplicaPromocion>>(lAplicaPromocion, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Aplica promocion", ex);
                result = new Result<List<AplicaPromocion>>(null, new Error(ex.Message, "aplica promoción"));
            }
            return result;
        }
        public Result<List<TipoPromocion>> consultarCatalogoTipoPromocion()
        {
            Result<List<TipoPromocion>> result = null;
            List<TipoPromocion> lTipoPromocion = new List<TipoPromocion>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCatalogoTipoPromocion"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idTipoPromocion;
                        string _descripcion;

                        int ordIdTipoPromocion = reader.GetOrdinal("idTipoPromocion");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        TipoPromocion tipo = null;
                        while (reader.Read())
                        {

                            _idTipoPromocion = reader.GetInt32(ordIdTipoPromocion);
                            _descripcion = reader.GetString(ordDescripcion);

                            tipo = new TipoPromocion(_idTipoPromocion, _descripcion);
                            error = null;
                            lTipoPromocion.Add(tipo);

                        }
                        result = new Result<List<TipoPromocion>>(lTipoPromocion, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Tipo promocion", ex);
                result = new Result<List<TipoPromocion>>(null, new Error(ex.Message, "tipo promoción"));
            }
            return result;
        }
        public Result<int> guardarPermiso(int modulo, int permiso, int perfil)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardarPermiso",
                        new DbParameterDefinition(DbType.String, "@idModulo", modulo),
                        new DbParameterDefinition(DbType.String, "@idPermiso", permiso),
                        new DbParameterDefinition(DbType.String, "@idPerfil", perfil)))
                    {
                        Error error = new Error("No se encontraron registros.", "");
                        int _idPermiso_perfil_modulo;

                        int ordIdPermiso_perfil_modulo = reader.GetOrdinal("id_perfil_modulo_permiso");

                        while (reader.Read())
                        {
                            _idPermiso_perfil_modulo = reader.GetInt32(ordIdPermiso_perfil_modulo);
                            result = new Result<int>(_idPermiso_perfil_modulo, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Guardar permiso", ex);
                result = new Result<int>(0, new Error(ex.Message, "Permisos"));
            }
            return result;
        }
        public Result<List<AuditoriaTipo>> consultarCatalogoTipoAuditoria()
        {
            Result<List<AuditoriaTipo>> result = null;
            List<AuditoriaTipo> lTipoAuditoria = new List<AuditoriaTipo>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarCatalogoTipoAuditoria"))
                    {
                        Error error = new Error(Errores.SIN_RESULTADOS, "");
                        int _idTipoAuditoria;
                        string _descripcion;

                        int ordIdTipoPromocion = reader.GetOrdinal("idTipoAuditoria");
                        int ordDescripcion = reader.GetOrdinal("descripcion");

                        AuditoriaTipo tipo = null;
                        while (reader.Read())
                        {

                            _idTipoAuditoria = reader.GetInt32(ordIdTipoPromocion);
                            _descripcion = reader.GetString(ordDescripcion);

                            tipo = new AuditoriaTipo(_idTipoAuditoria, _descripcion);
                            error = null;
                            lTipoAuditoria.Add(tipo);

                        }
                        result = new Result<List<AuditoriaTipo>>(lTipoAuditoria, error);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Catalogos estaticos: Tipo Auditoría", ex);
                result = new Result<List<AuditoriaTipo>>(null, new Error(ex.Message, "tipo promoción"));
            }
            return result;
        }
    }
}
