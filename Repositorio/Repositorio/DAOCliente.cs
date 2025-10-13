using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using Core.Interfaces.Logger;

namespace Repositorio.Repositorio
{
    public class DAOCliente : ICliente
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<Cliente> consultarPorNombre(string nombre)
        {
            Result<Cliente> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaClientePorNombre", new DbParameterDefinition(DbType.String, "@nombre", nombre)))
                    {
                        if (reader.Read())
                        {
                            Cliente cliente = obtenerClienteDelReader(reader);
                            result = new Result<Cliente>(cliente, null);
                        }
                        else
                        {
                            result = new Result<Cliente>(null, new Error("No se encontraron registros.", "Cliente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Consulta por nombre", ex);
                result = new Result<Cliente>(null, new Error(ex.Message, "Cliente"));
            }
            return result;
        }

        public Result<Cliente> consultarPorId(int id)
        {
            Result<Cliente> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaClientePorId", new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            Cliente cliente = obtenerClienteDelReader(reader);
                            result = new Result<Cliente>(cliente, null);
                        }
                        else
                        {
                            result = new Result<Cliente>(null, new Error("No se encontraron registros.", "Cliente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Consulta por id", ex);
                result = new Result<Cliente>(null, new Error(ex.Message, "Cliente"));
            }
            return result;
        }

        public Result<List<Cliente>> consultarCatalogoCompleto()
        {
            Result<List<Cliente>> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaCatalogoCompletoCliente"))
                    {
                        List<Cliente> lstClientes = new List<Cliente>();
                        while (reader.Read())
                        {
                            Cliente cliente = obtenerClienteDelReader(reader);
                            result = new Result<List<Cliente>>(lstClientes, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<List<Cliente>>(null, new Error(ex.Message, "Cliente"));
            }
            return result;
        }

        public Result<int> guardar(Cliente cliente)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@nombre", cliente.nombre),
                                                       new DbParameterDefinition(DbType.String, "@observaciones", cliente.observaciones),
                                                       new DbParameterDefinition(DbType.Int32, "@idFormaPago", cliente.idFormaPago),
                                                       new DbParameterDefinition(DbType.String, "@tel1", cliente.telefono1),
                                                       new DbParameterDefinition(DbType.Int32, "@idDatosFacturacion", cliente.idDatosFacturacion),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", cliente.activo),
                                                       new DbParameterDefinition(DbType.Byte, "@sinFactura", cliente.sinFactura)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaCliente", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCliente = 0;
                            int ordIdCliente = reader.GetOrdinal("id_cliente");
                            _idCliente = reader.GetInt32(ordIdCliente);
                            result = new Result<int>(_idCliente, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Cliente"));
            }
            return result;
        }

        public Result<int> actualizar(Cliente cliente)
        {
            Result<int> result = null;
            DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.Int32, "@idCliente", cliente.idCliente),
                                                       new DbParameterDefinition(DbType.String, "@nombre", cliente.nombre),
                                                       new DbParameterDefinition(DbType.String, "@observaciones", cliente.observaciones),
                                                       new DbParameterDefinition(DbType.Int32, "@idFormaPago", cliente.idFormaPago),
                                                       new DbParameterDefinition(DbType.String, "@tel1", cliente.telefono1),
                                                       new DbParameterDefinition(DbType.Byte, "@activo", cliente.activo)
                                                   };
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spActualizaCliente", dbParametros))
                    {
                        if (reader.Read())
                        {
                            int _idCliente = 0;
                            int ordIdCliente = reader.GetOrdinal("id_datos_facturacion");
                            _idCliente = reader.GetInt32(ordIdCliente);
                            result = new Result<int>(_idCliente, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Actualizar", ex);
                result = new Result<int>(0, new Error(ex.Message, "Cliente"));
            }
            return result;
        }

        private Cliente obtenerClienteDelReader(IDataReader reader)
        {
            int _idCliente;
            string _nombre;
            string _observaciones;
            int _idFormaPago;
            string _tel1;
            string _tel2;
            int _ptosAcumulados;
            int _ptosCobrados;
            decimal _saldoFavor;
            DateTime _ultimaCompra;
            DateTime _fechaAlta;
            int _idDatosFacturacion;
            bool _activo;
            bool _sinFactura;

            int ordIdCliente = reader.GetOrdinal("id_cliente");
            int ordNombre = reader.GetOrdinal("nombre");
            int ordObservaciones = reader.GetOrdinal("observaciones");
            int ordIdFormaPago = reader.GetOrdinal("id_forma_pago");
            int ordTel1 = reader.GetOrdinal("telefono1");
            int ordTel2 = reader.GetOrdinal("telefono2");
            int ordPtosAcumulados = reader.GetOrdinal("puntos_acumulados");
            int ordPtosCobrados = reader.GetOrdinal("puntos_cobrados");
            int ordSaldoFavor = reader.GetOrdinal("saldo_favor");
            int ordUltimaCompra = reader.GetOrdinal("ultima_compra");
            int ordFechaAlta = reader.GetOrdinal("fecha_alta");
            int ordIdDatosFacturacion = reader.GetOrdinal("id_datos_facturacion");
            int ordActivo = reader.GetOrdinal("activo");
           // int ordSinFact = reader.GetOrdinal("clienteSinFactura");

            _idCliente = reader.GetInt32(ordIdCliente);
            _nombre = reader.GetString(ordNombre);
            _observaciones = reader.GetString(ordObservaciones);
            _idFormaPago = reader.GetInt32(ordIdFormaPago);
            _tel1 = reader.GetString(ordTel1);
            _tel2 = reader.GetString(ordTel2);
            _ptosAcumulados = reader.GetInt32(ordPtosAcumulados);
            _ptosCobrados = reader.GetInt32(ordPtosCobrados);
            _saldoFavor = reader.GetDecimal(ordSaldoFavor);
            _ultimaCompra = reader.GetDateTime(ordUltimaCompra);
            _fechaAlta = reader.GetDateTime(ordFechaAlta);
            _idDatosFacturacion = reader.GetInt32(ordIdDatosFacturacion);
            _activo = Convert.ToBoolean(reader.GetByte(ordActivo));
           // _sinFactura = Convert.ToBoolean(reader.GetBoolean(ordSinFact));
            _sinFactura = false;
            return new Cliente(_idCliente, _nombre, _observaciones, _idFormaPago, _tel1, _tel2, _ptosAcumulados, _ptosCobrados, _saldoFavor, _ultimaCompra, _fechaAlta, _idDatosFacturacion, _activo, _sinFactura);
        }

        public Result<Cliente> consultarPorIdFacturacion(int id)
        {
            Result<Cliente> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultaClientePorIdFacturacion", new DbParameterDefinition(DbType.Int32, "@id", id)))
                    {
                        if (reader.Read())
                        {
                            Cliente cliente = obtenerClienteDelReader(reader);
                            result = new Result<Cliente>(cliente, null);
                        }
                        else
                        {
                            result = new Result<Cliente>(null, new Error("No se encontraron registros.", "Cliente"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Consulta por facturacion", ex);
                result = new Result<Cliente>(null, new Error(ex.Message, "Cliente"));
            }
            return result;
        }
    }
}
