using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core;
using Core.Modelos;
using System.Data;
using System.Data.SqlClient;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Repositorio;
using Core.Auxiliares;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOFormaDePago : IFormaDePagoRepositorio
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<FormaDePago> consultarPorDescripcion(string descripcion)
        {
            Result<FormaDePago> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaFormaDePagoPorDescripcion", new DbParameterDefinition(DbType.String, "@descripcion", descripcion)))
                    {
                        if (reader.Read())
                        {
                            FormaDePago formaPago;
                            int _idFormaPago;
                            string _descripcion;
                            bool _referencia;
                            bool _daCambio;
                            bool _daCambioCualquierFp;
                            bool _repetirForma;
                            bool _usadaEnPuntoVenta;
                            bool _pideBanco;
                            bool _esTarjeta;
                            bool _esCredito;
                            bool _enlaceBanco;
                            decimal _porcentajeCargo;
                            string _claveSAT;
                            DateTime _fechaAlta;
                            bool _activo;
                            bool _abreCajon;

                            int ordIdFormaPago = reader.GetOrdinal("id_forma_pago");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordReferencia = reader.GetOrdinal("referencia");
                            int ordDaCambio = reader.GetOrdinal("da_cambio");
                            int ordDaCambioCualquierFp = reader.GetOrdinal("da_cambio_cualquier_fp");
                            int ordRepetirForma = reader.GetOrdinal("repetir_forma");
                            int ordUsadaEnPuntoVenta = reader.GetOrdinal("usada_en_punto_venta");
                            int ordPideBanco = reader.GetOrdinal("pide_banco");
                            int ordEsTarjeta = reader.GetOrdinal("es_tarjeta");
                            int ordEsCredito = reader.GetOrdinal("es_credito");
                            int ordEnlaceBanco = reader.GetOrdinal("enlace_banco");
                            int ordPorcentajeCargo = reader.GetOrdinal("porcentaje_cargo");
                            int ordClaveSAT = reader.GetOrdinal("clave_sat");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");
                            int ordAbreCajon = reader.GetOrdinal("abre_cajon");

                            _idFormaPago = reader.GetInt32(ordIdFormaPago);
                            _descripcion = reader.GetString(ordDescripcion);
                            _referencia = reader.GetByte(ordReferencia) == 1;
                            _daCambio = Convert.ToBoolean(reader.GetByte(ordDaCambio));
                            _daCambioCualquierFp = Convert.ToBoolean(reader.GetByte(ordDaCambioCualquierFp));
                            _repetirForma = Convert.ToBoolean(reader.GetByte(ordRepetirForma));
                            _usadaEnPuntoVenta = Convert.ToBoolean(reader.GetByte(ordUsadaEnPuntoVenta));
                            _pideBanco = Convert.ToBoolean(reader.GetByte(ordPideBanco));
                            _esTarjeta = Convert.ToBoolean(reader.GetByte(ordEsTarjeta));
                            _esCredito = Convert.ToBoolean(reader.GetByte(ordEsCredito));
                            _enlaceBanco = Convert.ToBoolean(reader.GetByte(ordEnlaceBanco));
                            _porcentajeCargo = reader.GetDecimal(ordPorcentajeCargo);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _abreCajon = reader.GetBoolean(ordAbreCajon);

                            formaPago = new FormaDePago(_idFormaPago, _descripcion, _referencia, _daCambio, _daCambioCualquierFp, _repetirForma, _usadaEnPuntoVenta, _pideBanco, _esTarjeta, _esCredito, _enlaceBanco, _porcentajeCargo, _claveSAT, _fechaAlta, _activo, _abreCajon);
                            result = new Result<FormaDePago>(formaPago, null);
                        }
                        else
                        {
                            result = new Result<FormaDePago>(null, new Error(Errores.SIN_RESULTADOS, "Forma de pago"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Forma de pago: Consulta por descripcion", ex);
                mensaje = ex.Message;
                result = new Result<FormaDePago>(null, new Error(mensaje, "Forma de pago"));
            }
            return result;
        }

        public Result<FormaDePago> consultarPorId(int id)
        {
            Result<FormaDePago> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaFormaDePagoPorId", new DbParameterDefinition(DbType.String, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            FormaDePago formaPago;
                            int _idFormaPago;
                            string _descripcion;
                            bool _referencia;
                            bool _daCambio;
                            bool _daCambioCualquierFp;
                            bool _repetirForma;
                            bool _usadaEnPuntoVenta;
                            bool _pideBanco;
                            bool _esTarjeta;
                            bool _esCredito;
                            bool _enlaceBanco;
                            decimal _porcentajeCargo;
                            string _claveSAT;
                            DateTime _fechaAlta;
                            bool _activo;
                            bool _abreCajon;

                            int ordIdFormaPago = reader.GetOrdinal("id_forma_pago");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordReferencia = reader.GetOrdinal("referencia");
                            int ordDaCambio = reader.GetOrdinal("da_cambio");
                            int ordDaCambioCualquierFp = reader.GetOrdinal("da_cambio_cualquier_fp");
                            int ordRepetirForma = reader.GetOrdinal("repetir_forma");
                            int ordUsadaEnPuntoVenta = reader.GetOrdinal("usada_en_punto_venta");
                            int ordPideBanco = reader.GetOrdinal("pide_banco");
                            int ordEsTarjeta = reader.GetOrdinal("es_tarjeta");
                            int ordEsCredito = reader.GetOrdinal("es_credito");
                            int ordEnlaceBanco = reader.GetOrdinal("enlace_banco");
                            int ordPorcentajeCargo = reader.GetOrdinal("porcentaje_cargo");
                            int ordClaveSAT = reader.GetOrdinal("clave_sat");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");
                            int ordAbreCajon = reader.GetOrdinal("abre_cajon");

                            _idFormaPago = reader.GetInt32(ordIdFormaPago);
                            _descripcion = reader.GetString(ordDescripcion);
                            _referencia = reader.GetByte(ordReferencia) == 1;
                            _daCambio = Convert.ToBoolean(reader.GetByte(ordDaCambio));
                            _daCambioCualquierFp = Convert.ToBoolean(reader.GetByte(ordDaCambioCualquierFp));
                            _repetirForma = Convert.ToBoolean(reader.GetByte(ordRepetirForma));
                            _usadaEnPuntoVenta = Convert.ToBoolean(reader.GetByte(ordUsadaEnPuntoVenta));
                            _pideBanco = Convert.ToBoolean(reader.GetByte(ordPideBanco));
                            _esTarjeta = Convert.ToBoolean(reader.GetByte(ordEsTarjeta));
                            _esCredito = Convert.ToBoolean(reader.GetByte(ordEsCredito));
                            _enlaceBanco = Convert.ToBoolean(reader.GetByte(ordEnlaceBanco));
                            _porcentajeCargo = Convert.ToDecimal(reader.GetDecimal(ordPorcentajeCargo));
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _abreCajon = reader.GetBoolean(ordAbreCajon);

                            formaPago = new FormaDePago(_idFormaPago, _descripcion, _referencia, _daCambio, _daCambioCualquierFp, _repetirForma, _usadaEnPuntoVenta, _pideBanco, _esTarjeta, _esCredito, _enlaceBanco, _porcentajeCargo, _claveSAT, _fechaAlta, _activo, _abreCajon);
                            result = new Result<FormaDePago>(formaPago, null);
                        }
                        else
                        {
                            result = new Result<FormaDePago>(null, new Error(Errores.SIN_RESULTADOS, "Forma de pago"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Forma de pago: Consulta por id", ex);
                mensaje = ex.Message;
                result = new Result<FormaDePago>(null, new Error(mensaje, "Forma de pago"));
            }
            return result;
        }

        public Result<List<FormaDePago>> consultarCatalogoCompleto()
        {
            Result<List<FormaDePago>> result;
            string mensaje;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoFromaDePago"))
                    {
                        List<FormaDePago> lstFormasPago = new List<FormaDePago>();
                        FormaDePago formaPago;
                        int _idFormaPago;
                        string _descripcion;
                        bool _referencia;
                        bool _daCambio;
                        bool _daCambioCualquierFp;
                        bool _repetirForma;
                        bool _usadaEnPuntoVenta;
                        bool _pideBanco;
                        bool _esTarjeta;
                        bool _esCredito;
                        bool _enlaceBanco;
                        decimal _porcentajeCargo;
                        string _claveSAT;
                        DateTime _fechaAlta;
                        bool _activo;
                        bool _abreCajon;

                        while (reader.Read())
                        {
                            int ordIdFormaPago = reader.GetOrdinal("id_forma_pago");
                            int ordDescripcion = reader.GetOrdinal("descripcion");
                            int ordReferencia = reader.GetOrdinal("referencia");
                            int ordDaCambio = reader.GetOrdinal("da_cambio");
                            int ordDaCambioCualquierFp = reader.GetOrdinal("da_cambio_cualquier_fp");
                            int ordRepetirForma = reader.GetOrdinal("repetir_forma");
                            int ordUsadaEnPuntoVenta = reader.GetOrdinal("usada_en_punto_venta");
                            int ordPideBanco = reader.GetOrdinal("pide_banco");
                            int ordEsTarjeta = reader.GetOrdinal("es_tarjeta");
                            int ordEsCredito = reader.GetOrdinal("es_credito");
                            int ordEnlaceBanco = reader.GetOrdinal("enlace_banco");
                            int ordPorcentajeCargo = reader.GetOrdinal("porcentaje_cargo");
                            int ordClaveSAT = reader.GetOrdinal("clave_sat");
                            int ordFechaAlta = reader.GetOrdinal("fecha_Alta");
                            int ordActivo = reader.GetOrdinal("activo");
                            int ordAbreCajon = reader.GetOrdinal("abre_cajon");

                            _idFormaPago = reader.GetInt32(ordIdFormaPago);
                            _descripcion = reader.GetString(ordDescripcion);
                            _referencia = reader.GetByte(ordReferencia) == 1;
                            _daCambio = Convert.ToBoolean(reader.GetByte(ordDaCambio));
                            _daCambioCualquierFp = Convert.ToBoolean(reader.GetByte(ordDaCambioCualquierFp));
                            _repetirForma = Convert.ToBoolean(reader.GetByte(ordRepetirForma));
                            _usadaEnPuntoVenta = Convert.ToBoolean(reader.GetByte(ordUsadaEnPuntoVenta));
                            _pideBanco = Convert.ToBoolean(reader.GetByte(ordPideBanco));
                            _esTarjeta = Convert.ToBoolean(reader.GetByte(ordEsTarjeta));
                            _esCredito = Convert.ToBoolean(reader.GetByte(ordEsCredito));
                            _enlaceBanco = Convert.ToBoolean(reader.GetByte(ordEnlaceBanco));
                            _porcentajeCargo = reader.GetDecimal(ordPorcentajeCargo);
                            _claveSAT = reader.GetString(ordClaveSAT);
                            _fechaAlta = reader.GetDateTime(ordFechaAlta);
                            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
                            _abreCajon = reader.GetBoolean(ordAbreCajon);

                            formaPago = new FormaDePago(_idFormaPago, _descripcion, _referencia, _daCambio, _daCambioCualquierFp, _repetirForma, _usadaEnPuntoVenta, _pideBanco, _esTarjeta, _esCredito, _enlaceBanco, _porcentajeCargo, _claveSAT, _fechaAlta, _activo, _abreCajon);
                            lstFormasPago.Add(formaPago);
                        }
                        if (lstFormasPago.Count == 0)
                        {
                            result = new Result<List<FormaDePago>>(null, new Error(Errores.SIN_RESULTADOS, "Forma de pago"));
                        }
                        else
                        {
                            result = new Result<List<FormaDePago>>(lstFormasPago, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Forma de pago: Catalogo completo", ex);
                mensaje = ex.Message;
                result = new Result<List<FormaDePago>>(null, new Error(mensaje, "Forma de pago"));
            }
            return result;
        }

        public Result<int> guardar(FormaDePago formaPago)
        {
            Result<int> result = null;
            string mensaje;
            int idFormaPago;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", formaPago.descripcion),
                                                       new DbParameterDefinition(DbType.Byte, "@referencia", formaPago.referencia),
                                                       new DbParameterDefinition(DbType.Byte, "@daCambio", formaPago.daCambio),
                                                       new DbParameterDefinition(DbType.Byte, "@daCambioCualquierFp", formaPago.daCambioCualquierFp),
                                                       new DbParameterDefinition(DbType.Byte, "@repetirForma", formaPago.repetirForma),
                                                       new DbParameterDefinition(DbType.Byte, "@usadaEnPuntoVenta", formaPago.usadaEnPuntoVenta),
                                                       new DbParameterDefinition(DbType.Byte, "@pideBanco", formaPago.pideBanco),
                                                       new DbParameterDefinition(DbType.Byte, "@esTarjeta", formaPago.esTarjeta),
                                                       new DbParameterDefinition(DbType.Byte, "@esCredito", formaPago.esCredito),
                                                       new DbParameterDefinition(DbType.Byte, "@enlaceBanco", formaPago.enlaceBanco),
                                                       new DbParameterDefinition(DbType.Double, "@porcentajeCargo", formaPago.porcentajeCargo),
                                                       new DbParameterDefinition(DbType.String, "@claveSAT", formaPago.claveSAT),
                                                       new DbParameterDefinition(DbType.Byte, "@abreCajon", formaPago.abreCajon)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaFormaDePago", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idFormaPago = obtenerIdFormaDePagoDelReader(reader);
                            result = new Result<int>(idFormaPago, null);
                        }
                        else
                        {
                            mensaje = "No se encontraron registros.";
                            result = new Result<int>(0, new Error(mensaje, "Forma de pago"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Forma de pago: Guardar", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Forma de pago"));
            }
            return result;
        }

        public Result<int> actualizar(FormaDePago formaPago)
        {
            Result<int> result = null;
            string mensaje;
            int idFormaPago;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@descripcion", formaPago.descripcion),
                                                       new DbParameterDefinition(DbType.Byte, "@referencia", formaPago.referencia),
                                                       new DbParameterDefinition(DbType.Byte, "@daCambio", formaPago.daCambio),
                                                       new DbParameterDefinition(DbType.Byte, "@daCambioCualquierFp", formaPago.daCambioCualquierFp),
                                                       new DbParameterDefinition(DbType.Byte, "@repetirForma", formaPago.repetirForma),
                                                       new DbParameterDefinition(DbType.Byte, "@usadaEnPuntoVenta", formaPago.usadaEnPuntoVenta),
                                                       new DbParameterDefinition(DbType.Byte, "@pideBanco", formaPago.pideBanco),
                                                       new DbParameterDefinition(DbType.Byte, "@esTarjeta", formaPago.esTarjeta),
                                                       new DbParameterDefinition(DbType.Byte, "@esCredito", formaPago.esCredito),
                                                       new DbParameterDefinition(DbType.Byte, "@enlaceBanco", formaPago.enlaceBanco),
                                                       new DbParameterDefinition(DbType.Double, "@porcentajeCargo", formaPago.porcentajeCargo),
                                                       new DbParameterDefinition(DbType.String, "@claveSAT", formaPago.claveSAT),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", formaPago.activo),
                                                       new DbParameterDefinition(DbType.Byte, "@abreCajon", formaPago.abreCajon)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaFormaDePago", dbParametros))
                    {
                        if (reader.Read())
                        {
                            idFormaPago = obtenerIdFormaDePagoDelReader(reader);
                            result = new Result<int>(idFormaPago, null);
                        }
                        else
                        {
                            mensaje = "No se encontraron registros.";
                            result = new Result<int>(0, new Error(mensaje, "Forma de pago"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Forma de pago: Actualizar", ex);
                mensaje = ex.Message;
                result = new Result<int>(0, new Error(mensaje, "Forma de pago"));
            }
            return result;
        }

        private int obtenerIdFormaDePagoDelReader(IDataReader reader)
        {
            int _idFormaPago = 0;
            while (reader.Read())
            {
                int ordIdFormaPago = reader.GetOrdinal("id_forma_pago");
                _idFormaPago = reader.GetInt32(ordIdFormaPago);
            }
            return _idFormaPago;
        }

    }
}
