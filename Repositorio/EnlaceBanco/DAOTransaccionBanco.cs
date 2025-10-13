using Core.Auxiliares;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Auxiliares;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.EnlaceBanco
{
    public class DAOTransaccionBanco : ITransaccionBanco
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardar(TransaccionBanco transBanco)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.Int32, "@idSucursal", transBanco.idSucursal),
                                                             new DbParameterDefinition(DbType.Int32, "@idCaja", transBanco.idCaja),
                                                             new DbParameterDefinition(DbType.Decimal, "@importe", transBanco.importe),
                                                             new DbParameterDefinition(DbType.Decimal, "@comision", transBanco.comision),
                                                             new DbParameterDefinition(DbType.String, "@banco", transBanco.banco),
                                                             new DbParameterDefinition(DbType.String, "@referencia", transBanco.referencia),
                                                             new DbParameterDefinition(DbType.String, "@numeroOperacion", transBanco.numeroOperacion),
                                                             new DbParameterDefinition(DbType.String, "@numeroAutorizacion", transBanco.numeroAutorizacion),
                                                             new DbParameterDefinition(DbType.Int32, "@idUsuario", transBanco.idUsuario),
                                                             new DbParameterDefinition(DbType.Decimal, "@cashback", transBanco.Cashback),
                                                             new DbParameterDefinition(DbType.Decimal, "@costoServicio", transBanco.costoServicio),
                                                             new DbParameterDefinition(DbType.Int32, "@meses", transBanco.meses),
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarTransaccionBancoCashbackMeses", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "GuardarTransaccionBanco"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Transacción Banco", e);
                result = new Result<int>(0, new Error(e.Message, "GuardarTransaccionBanco"));
            }
            return result;
        }
        public Result<List<TransaccionBanco>> consultarTransaccionBanco(int idMovimientoAlmanacen)
        {
            Result<List<TransaccionBanco>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    //DbParameterDefinition[] parametros = {
                    //                                         new DbParameterDefinition(DbType.Int32, "@idSucursal", transBanco.idSucursal),
                    //                                         new DbParameterDefinition(DbType.Int32, "@idCaja", transBanco.idCaja),
                    //                                         new DbParameterDefinition(DbType.Decimal, "@importe", transBanco.importe),
                    //                                         new DbParameterDefinition(DbType.Decimal, "@comision", transBanco.comision),
                    //                                         new DbParameterDefinition(DbType.String, "@banco", transBanco.banco),
                    //                                         new DbParameterDefinition(DbType.String, "@referencia", transBanco.referencia),
                    //                                         new DbParameterDefinition(DbType.String, "@numeroOperacion", transBanco.numeroOperacion),
                    //                                         new DbParameterDefinition(DbType.String, "@numeroAutorizacion", transBanco.numeroAutorizacion),
                    //                                         new DbParameterDefinition(DbType.Int32, "@idUsuario", transBanco.idUsuario)
                    //                                     };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTransaccionBancoPorMovAlm",
                        new DbParameterDefinition(DbType.Int32, "@idMovAlm", idMovimientoAlmanacen)))
                    {
                        List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        TransaccionBanco transB;
                        while (dr.Read())
                        {
                            transB = crearTransaccionBanco(dr);
                            lstTransB.Add(transB);
                        }
                        if (lstTransB.Count > 0)
                            result = new Result<List<TransaccionBanco>>(lstTransB, null);
                        else
                            result = new Result<List<TransaccionBanco>>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTransaccionBancoPorMovAlm"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<List<TransaccionBanco>>(null, new Error(e.Message, "ConsultarTransaccionBancoPorMovAlm"));
            }
            return result;
        }
        public Result<List<TransaccionBanco>> consultarTransaccionBancoPorFechaFolio(string folio, string fechaInicio, string fechaFin)
        {
            Result<List<TransaccionBanco>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTransaccionBancoPorFechasYFolio",
                        new DbParameterDefinition(DbType.String, "@folio", folio),
                        new DbParameterDefinition(DbType.String, "@fechaInicio", fechaInicio),
                        new DbParameterDefinition(DbType.String, "@fechaFin", fechaFin)))
                    {
                        List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        TransaccionBanco transB;
                        while (dr.Read())
                        {
                            transB = crearTransaccionBanco(dr);
                            lstTransB.Add(transB);
                        }
                        if (lstTransB.Count > 0)
                            result = new Result<List<TransaccionBanco>>(lstTransB, null);
                        else
                            result = new Result<List<TransaccionBanco>>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTransaccionBancoPorMovAlm"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<List<TransaccionBanco>>(null, new Error(e.Message, "ConsultarTransaccionBancoPorMovAlm"));
            }
            return result;
        }
        public Result<List<TransaccionBanco>> consultarTransaccionBancoPorTicket(string folioTicket)
        {
            Result<List<TransaccionBanco>> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTransaccionBancoPorTicket",
                        new DbParameterDefinition(DbType.String, "@folioTicket", folioTicket)))
                    {
                        List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        TransaccionBanco transB;
                        while (dr.Read())
                        {
                            transB = crearTransaccionBanco(dr);
                            lstTransB.Add(transB);
                        }
                        if (lstTransB.Count > 0)
                            result = new Result<List<TransaccionBanco>>(lstTransB, null);
                        else
                            result = new Result<List<TransaccionBanco>>(null, new Error(Errores.SIN_CONSULTA, "ConsultarTransaccionBancoPorTicket"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Ticket", e);
                result = new Result<List<TransaccionBanco>>(null, new Error(e.Message, "ConsultarTransaccionBancoPorTicket"));
            }
            return result;
        }
        private TransaccionBanco crearTransaccionBanco(IDataReader dr)
        {
            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
            int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            int idCaja = dr.GetInt32(dr.GetOrdinal("id_caja"));
            int idTicket = dr.GetInt32(dr.GetOrdinal("id_ticket"));
            string folioTicket = dr.GetString(dr.GetOrdinal("folio_ticket"));
            int idMovimientoCaja = dr.GetInt32(dr.GetOrdinal("id_movimiento_caja"));
            string folioMovCaja = dr.GetString(dr.GetOrdinal("folio_mov_caja"));
            bool autorizado = dr.GetBoolean(dr.GetOrdinal("autorizado"));
            int idValeTransDevolucion = dr.GetInt32(dr.GetOrdinal("id_vale_trans_devolucion"));
            decimal importe = dr.GetDecimal(dr.GetOrdinal("importe"));
            decimal comision = dr.GetDecimal(dr.GetOrdinal("comision"));
            string banco = dr.GetString(dr.GetOrdinal("banco"));
            string referencia = dr.GetString(dr.GetOrdinal("referencia"));
            string numeroOperacion = dr.GetString(dr.GetOrdinal("numero_operacion"));
            string numeroAutorizacion = dr.GetString(dr.GetOrdinal("numero_autorizacion"));
            int idUsuario = dr.GetInt32(dr.GetOrdinal("id_usuario"));
            DateTime fechaRegistro = dr.GetDateTime(dr.GetOrdinal("fecha_registro"));
            return new TransaccionBanco(idTransaccion, idSucursal, idCaja, idTicket, folioTicket, idMovimientoCaja, folioMovCaja, autorizado, idValeTransDevolucion, importe, comision, banco, referencia, numeroOperacion, numeroAutorizacion, idUsuario, fechaRegistro);
        }

        public Result<int> guardarClip(Item transaccionClip, int idTrans)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.String, "@receipt_no", transaccionClip.receipt_no),
                                                             new DbParameterDefinition(DbType.DateTime, "@created_at", transaccionClip.created_at),
                                                             new DbParameterDefinition(DbType.String, "@estatus", transaccionClip.status),
                                                             new DbParameterDefinition(DbType.String, "@payment_method", transaccionClip.payment_method),
                                                             new DbParameterDefinition(DbType.String, "@sub_type", transaccionClip.sub_type),
                                                             new DbParameterDefinition(DbType.String, "@brand", transaccionClip.card.brand),
                                                             new DbParameterDefinition(DbType.String, "@issuer", transaccionClip.card.issuer),
                                                             new DbParameterDefinition(DbType.String, "@last4", transaccionClip.card.last4),
                                                             new DbParameterDefinition(DbType.String, "@amount", transaccionClip.amount),
                                                             new DbParameterDefinition(DbType.String, "@merchant_invoice", transaccionClip.merchant_invoice),
                                                             new DbParameterDefinition(DbType.Int32, "@idMovimiento_caja", idTrans)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarTransaccionClip", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "GuardarTransaccionBanco"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Transacción Banco", e);
                result = new Result<int>(0, new Error(e.Message, "GuardarTransaccionBanco"));
            }
            return result;
        }

        public Result<int> guardarAnticipo(Anticipo anticipo)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.Int32, "@idCliente", anticipo.idCliente),
                                                             new DbParameterDefinition(DbType.Int32, "@idUsuario", anticipo.idUsuario),
                                                             new DbParameterDefinition(DbType.Decimal, "@monto", anticipo.monto)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarAnticipo", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("idAnticipo"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "GuardarAnticipo"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Anticipo", e);
                result = new Result<int>(0, new Error(e.Message, "GuardarAnticipo"));
            }
            return result;
        }

        public Result<Anticipo> consultarAnticipo(int idAnticipo)
        {
            Result<Anticipo> result;
            Anticipo anti = new Anticipo();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarAnticipo",
                        new DbParameterDefinition(DbType.String, "@idAnticipo", idAnticipo)))
                    {
                        //List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        //TransaccionBanco transB;
                        
                        while (dr.Read())
                        {
                            anti = crearAnticipo(dr);
                          
                        }
                        if (anti!=null)
                            result = new Result<Anticipo>(anti, null);
                        else
                            result = new Result<Anticipo>(null, new Error(Errores.SIN_CONSULTA, "ConsultarTransaccionBancoPorTicket"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Ticket", e);
                result = new Result<Anticipo>(null, new Error(e.Message, "ConsultarTransaccionBancoPorTicket"));
            }
            return result;
        }

        private Anticipo crearAnticipo(IDataReader dr)
        {
            Anticipo anti = new Anticipo();
            int idAnticipo = dr.GetInt32(dr.GetOrdinal("id_Anticipo"));
            int idCliente = dr.GetInt32(dr.GetOrdinal("idCliente"));
            string folio = dr.GetString(dr.GetOrdinal("folio"));
            decimal monto = dr.GetDecimal(dr.GetOrdinal("monto"));
            string nombreCliente = dr.GetString(dr.GetOrdinal("razon_social"));
            string RFC = dr.GetString(dr.GetOrdinal("rfc"));


            anti.idCliente = idCliente;
            anti.Folio = folio;
            anti.NombreCliente= nombreCliente;
            anti.RFC = RFC;
            anti.monto = monto;


            return anti;
           // return new TransaccionBanco(idTransaccion, idSucursal, idCaja, idTicket, folioTicket, idMovimientoCaja, folioMovCaja, autorizado, idValeTransDevolucion, importe, comision, banco, referencia, numeroOperacion, numeroAutorizacion, idUsuario, fechaRegistro);
        }

        public Result<TerminalConfiguracion> consultaTerminalConfiguracion(string ambiente)
        {
            Result<TerminalConfiguracion> result;
            try
            {

                DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@ambiente", ambiente),
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTerminalConfig", dbParametros))
                    {
                        //List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        TerminalConfiguracion transB;
                        transB = null;
                        while (dr.Read())
                        {
                            transB = crearTerminalConfig(dr);
                            //lstTransB.Add(transB);
                        }
                        if (transB != null)
                            result = new Result<TerminalConfiguracion>(transB, null);
                        else
                            result = new Result<TerminalConfiguracion>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTerminalConfig"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<TerminalConfiguracion>(null, new Error(e.Message, "ConsultarTerminalConfig"));
            }
            return result;
        }

        public Result<TerminalConfiguracionBanamex> consultaTerminalConfiguracionBanamex(int idCaja,string ambiente)
        {
            Result<TerminalConfiguracionBanamex> result;
            try
            {

                DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@ambiente", ambiente),
                                                       new DbParameterDefinition(DbType.Int32, "@idCaja", idCaja)
                                                   };
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultaTerminalBanamexConfig", dbParametros))
                    {
                        //List<TransaccionBanco> lstTransB = new List<TransaccionBanco>();
                        TerminalConfiguracionBanamex transB;
                        transB = null;
                        while (dr.Read())
                        {
                            transB = crearTerminalConfigBanamex(dr);
                            //lstTransB.Add(transB);
                        }
                        if (transB != null)
                            result = new Result<TerminalConfiguracionBanamex>(transB, null);
                        else
                            result = new Result<TerminalConfiguracionBanamex>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTerminalConfig"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<TerminalConfiguracionBanamex>(null, new Error(e.Message, "ConsultarTerminalConfig"));
            }
            return result;
        }

        private TerminalConfiguracionBanamex crearTerminalConfigBanamex(IDataReader dr)
        {
            TerminalConfiguracionBanamex terminal= new TerminalConfiguracionBanamex();

            terminal.idterminalBanamexConfig = dr.GetInt32(dr.GetOrdinal("idterminalBanamexConfig"));
            terminal.idCaja = dr.GetInt32(dr.GetOrdinal("idCaja"));
            terminal.ambiente = dr.GetString(dr.GetOrdinal("ambiente"));
            terminal.Ip = dr.GetString(dr.GetOrdinal("Ip"));
            terminal.puerto = dr.GetInt32(dr.GetOrdinal("puerto"));
            terminal.timeoutTrans = dr.GetInt32(dr.GetOrdinal("timeoutTrans"));
            terminal.llave = dr.GetString(dr.GetOrdinal("llave"));
            terminal.NegocioPesos = dr.GetString(dr.GetOrdinal("NegocioPesos"));
            terminal.terminalPesos = dr.GetString(dr.GetOrdinal("terminalPesos"));
            terminal.NegocioDolares = dr.GetString(dr.GetOrdinal("NegocioDolares"));
            terminal.terminalDolares = dr.GetString(dr.GetOrdinal("terminalDolares"));
            terminal.socketIp = dr.GetString(dr.GetOrdinal("socketIp"));
            terminal.socketPort = dr.GetInt32(dr.GetOrdinal("socketPort"));
            terminal.HTTPAddress = dr.GetString(dr.GetOrdinal("HTTPAddress"));
            terminal.HTTPPort = dr.GetInt32(dr.GetOrdinal("HTTPPort"));
            terminal.PuertoCom = dr.GetInt32(dr.GetOrdinal("PuertoCom"));
            terminal.settingPinpad = dr.GetString(dr.GetOrdinal("settingPinpad"));
            terminal.settingPrintCopy = dr.GetInt32(dr.GetOrdinal("settingPrintCopy"));


            return terminal;
        }

        private TerminalConfiguracion crearTerminalConfig(IDataReader dr)
        {

            TerminalConfiguracion terminal = new TerminalConfiguracion();

            terminal.idTerminalConfig = dr.GetInt32(dr.GetOrdinal("idTerminalConfig"));
            terminal.ambiente = dr.GetString(dr.GetOrdinal("ambiente"));
            terminal.usuario = dr.GetString(dr.GetOrdinal("usuario"));
            terminal.contrasena = dr.GetString(dr.GetOrdinal("contrasena"));
            terminal.URL_PublicKey = dr.GetString(dr.GetOrdinal("URL_PublicKey"));
            terminal.Url = dr.GetString(dr.GetOrdinal("Url"));
            terminal.URL_CODI = dr.GetString(dr.GetOrdinal("URL_CODI"));
            terminal.URL_Ligas = dr.GetString(dr.GetOrdinal("URL_Ligas"));
            terminal.URL_PayBack = dr.GetString(dr.GetOrdinal("URL_PayBack"));


            return terminal;
        }

        public Result<int> guardarSantander(ParametrosSantander transSantander, int idTrans)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.String, "@monto", transSantander.monto),
                                                             new DbParameterDefinition(DbType.String, "@referencia", transSantander.referencia),
                                                             new DbParameterDefinition(DbType.String, "@merchant", transSantander.merchant),
                                                             new DbParameterDefinition(DbType.String, "@NumTdc", transSantander.NumTdc),
                                                             new DbParameterDefinition(DbType.String, "@NomTdc", transSantander.NomTdc),
                                                             new DbParameterDefinition(DbType.String, "@Mes", transSantander.Mes),
                                                             new DbParameterDefinition(DbType.String, "@Anio", transSantander.Anio),
                                                             new DbParameterDefinition(DbType.String, "@response", transSantander.response),
                                                             new DbParameterDefinition(DbType.String, "@NOperacion", transSantander.NOperacion),
                                                             new DbParameterDefinition(DbType.String, "@NAutorizacion", transSantander.NAutorizacion),
                                                             new DbParameterDefinition(DbType.String, "@CDResp", transSantander.CDResp),
                                                             new DbParameterDefinition(DbType.String, "@Ref", transSantander.Ref),
                                                             new DbParameterDefinition(DbType.String, "@Arqc", transSantander.Arqc),
                                                             new DbParameterDefinition(DbType.String, "@Aid", transSantander.Aid),
                                                             new DbParameterDefinition(DbType.String, "@AidLabel", transSantander.AidLabel),
                                                             new DbParameterDefinition(DbType.String, "@getRspDsOperationType", transSantander.getRspDsOperationType),
                                                             new DbParameterDefinition(DbType.Int32, "@idTransaccion", idTrans),
                                                             new DbParameterDefinition(DbType.Decimal, "@cashback", transSantander.MontoCashback),
                                                             new DbParameterDefinition(DbType.Decimal, "@costoServicio", transSantander.CostoServicio)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarTransaccionSantanderCashback", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "spGuardarTransaccionSantander"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Transacción Banco", e);
                result = new Result<int>(0, new Error(e.Message, "spGuardarTransaccionSantander"));
            }
            return result;
        }




        public Result<int> guardarBanamex(ParametrosBanamex transBanamex, int idTrans)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.String, "@monto", transBanamex.Monto),
                                                             new DbParameterDefinition(DbType.String, "@NumTdc", transBanamex.NumTdc),
                                                             new DbParameterDefinition(DbType.String, "@NomTdc", transBanamex.NomTdc),
                                                             new DbParameterDefinition(DbType.String, "@Operacion", transBanamex.IdMultipay),
                                                             new DbParameterDefinition(DbType.String, "@NAutorizacion", transBanamex.NAutorizacion),
                                                             new DbParameterDefinition(DbType.String, "@Arqc", transBanamex.arqc),
                                                             new DbParameterDefinition(DbType.String, "@Aid", transBanamex.Aid),
                                                             new DbParameterDefinition(DbType.Decimal, "@cashback", transBanamex.CashbackMonto),
                                                             new DbParameterDefinition(DbType.String, "@AidLabel", transBanamex.tipoTarjeta==1?"CREDITO/":"DEBITO/"+ transBanamex.IdTarjetaNombre),
                                                             new DbParameterDefinition(DbType.Int32, "@idTransaccion", idTrans)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarTransaccionBanamex", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "spGuardarTransaccionBanamex"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Transacción Banco", e);
                result = new Result<int>(0, new Error(e.Message, "spGuardarTransaccionSantander"));
            }
            return result;
        }

        public Result<List<TerminalConfiguracion>> consultaTerminalConfiguracionLista()
        {
            Result<List<TerminalConfiguracion>> result;
            try
            {

                DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                   };
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTerminalConfigLista", dbParametros))
                    {
                        List<TerminalConfiguracion> lstTransB = new List<TerminalConfiguracion>();
                        TerminalConfiguracion transB;
                        transB = null;
                        while (dr.Read())
                        {
                            transB = crearTerminalConfig(dr);
                            lstTransB.Add(transB);
                        }
                        if (transB != null)
                            result = new Result<List<TerminalConfiguracion>>(lstTransB, null);
                        else
                            result = new Result<List<TerminalConfiguracion>>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTerminalConfig"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<List<TerminalConfiguracion>>(null, new Error(e.Message, "ConsultarTerminalConfig"));
            }
            return result;
        }

        public Result<int> actualizarDatosTerminal(TerminalConfiguracion terminal)
        {
            Result<int> result;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    DbParameterDefinition[] parametros = {
                                                             new DbParameterDefinition(DbType.Int32, "@idTerminalConfig", terminal.idTerminalConfig),
                                                             new DbParameterDefinition(DbType.String, "@ambiente", terminal.ambiente),
                                                             new DbParameterDefinition(DbType.String, "@usuario", terminal.usuario),
                                                             new DbParameterDefinition(DbType.String, "@contrasena", terminal.contrasena),
                                                             new DbParameterDefinition(DbType.String, "@URL_PublicKey", terminal.URL_PublicKey),
                                                             new DbParameterDefinition(DbType.String, "@Url", terminal.Url),
                                                               new DbParameterDefinition(DbType.String, "@URL_CODI", terminal.URL_CODI),
                                                                 new DbParameterDefinition(DbType.String, "@URL_Ligas", terminal.URL_Ligas),
                                                                   new DbParameterDefinition(DbType.String, "@URL_PayBack", terminal.URL_PayBack),
                                                              new DbParameterDefinition(DbType.String, "@llave", RepositorioConfigs.LLAVE_CODIFICACION)
                                                         };
                    using (IDataReader dr = conn.ExecuteProcedureReader("spGuardarTerminalConfig", parametros))
                    {
                        if (dr.Read())
                        {
                            int idTransaccion = dr.GetInt32(dr.GetOrdinal("id_transaccion"));
                            result = new Result<int>(idTransaccion, null);
                        }
                        else
                            result = new Result<int>(0, new Error(Errores.SIN_GUARDAR, "GuardarTransaccionBanco"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Guardar Transacción Banco", e);
                result = new Result<int>(0, new Error(e.Message, "GuardarTransaccionBanco"));
            }
            return result;
        }

        public Result<List<ParametrosSantander>> consultarTransaccionesSantander(DateTime fechaIni, DateTime fechaFin)
        {
            Result<List<ParametrosSantander>> result;
            try
            {

                DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.DateTime, "@FechaIni", fechaIni),
                                                       new DbParameterDefinition(DbType.DateTime, "@FechaFin", fechaFin)
                                                   };
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTransaccionSantanderCashback", dbParametros))
                    {
                        List<ParametrosSantander> lstTransB = new List<ParametrosSantander>();
                        ParametrosSantander transB;
                        transB = null;
                        while (dr.Read())
                        {
                            transB = crearParametro(dr);
                            lstTransB.Add(transB);
                        }
                        if (transB != null)
                            result = new Result<List<ParametrosSantander>>(lstTransB, null);
                        else
                            result = new Result<List<ParametrosSantander>>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTerminalConfig"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<List<ParametrosSantander>>(null, new Error(e.Message, "ConsultarTerminalConfig"));
            }
            return result;
        }


        public Result<List<ParametrosBanamex>> consultarTransaccionesBanamex(DateTime fechaIni, DateTime fechaFin)
        {
            Result<List<ParametrosBanamex>> result;
            try
            {

                DbParameterDefinition[] dbParametros = {
                                                       new DbParameterDefinition(DbType.DateTime, "@FechaIni", fechaIni),
                                                       new DbParameterDefinition(DbType.DateTime, "@FechaFin", fechaFin)
                                                   };
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using (IDataReader dr = conn.ExecuteProcedureReader("spConsultarTransaccionBanamexCashback", dbParametros))
                    {
                        List<ParametrosBanamex> lstTransB = new List<ParametrosBanamex>();
                        ParametrosBanamex transB;
                        transB = null;
                        while (dr.Read())
                        {
                            transB = crearParametroBanamex(dr);
                            lstTransB.Add(transB);
                        }
                        if (transB != null)
                            result = new Result<List<ParametrosBanamex>>(lstTransB, null);
                        else
                            result = new Result<List<ParametrosBanamex>>(null, new Error(Errores.SIN_GUARDAR, "ConsultarTerminalConfig"));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Consultar Transacción Banco por Movimiento Almacén", e);
                result = new Result<List<ParametrosBanamex>>(null, new Error(e.Message, "ConsultarTerminalConfig"));
            }
            return result;
        }

        private ParametrosSantander crearParametro(IDataReader dr)
        {
            ParametrosSantander transaccion = new ParametrosSantander();

            transaccion.idtransaccionSantander = dr.GetInt32(dr.GetOrdinal("idtransaccionSantander"));
            transaccion.fecha = dr.GetDateTime(dr.GetOrdinal("fecha"));
            transaccion.monto = dr.GetDecimal(dr.GetOrdinal("monto"));
            transaccion.referencia = dr.GetString(dr.GetOrdinal("referencia"));
            transaccion.merchant = dr.GetString(dr.GetOrdinal("merchant"));
            transaccion.NumTdc = dr.GetString(dr.GetOrdinal("NumTdc"));
            transaccion.NomTdc = dr.GetString(dr.GetOrdinal("NomTdc"));
            transaccion.Mes = dr.GetString(dr.GetOrdinal("Mes"));
            transaccion.Anio = dr.GetString(dr.GetOrdinal("Anio"));
            transaccion.response = dr.GetString(dr.GetOrdinal("response"));
            transaccion.NOperacion = dr.GetString(dr.GetOrdinal("NOperacion"));
            transaccion.NAutorizacion = dr.GetString(dr.GetOrdinal("NAutorizacion"));
            transaccion.CDResp = dr.GetString(dr.GetOrdinal("CDResp"));
            transaccion.Ref = dr.GetString(dr.GetOrdinal("Ref"));
            transaccion.Arqc = dr.GetString(dr.GetOrdinal("Arqc"));
            transaccion.Aid = dr.GetString(dr.GetOrdinal("Aid"));
            transaccion.AidLabel = dr.GetString(dr.GetOrdinal("AidLabel"));
            transaccion.getRspDsOperationType = dr.GetString(dr.GetOrdinal("getRspDsOperationType"));
            transaccion.idTransaccion = dr.GetInt32(dr.GetOrdinal("idTransaccion"));
            transaccion.folioVenta= dr.GetString(dr.GetOrdinal("folio_ticket"));
            transaccion.MontoCashback= dr.GetDecimal(dr.GetOrdinal("cashback"));
            transaccion.CostoServicio= dr.GetDecimal(dr.GetOrdinal("costoservicio"));
            transaccion.Cancelada= dr.GetInt32(dr.GetOrdinal("cancelada"));



            return transaccion;
        }

        private ParametrosBanamex crearParametroBanamex(IDataReader dr)
        {
            ParametrosBanamex transaccion = new ParametrosBanamex();

            transaccion.IdMultipay = (dr.GetOrdinal("idtransaccionSantander")).ToString();
            transaccion.Fecha = dr.GetDateTime(dr.GetOrdinal("fecha")).ToString();
            transaccion.Monto = dr.GetDecimal(dr.GetOrdinal("monto"));
           // transaccion.referencia = dr.GetString(dr.GetOrdinal("referencia"));
           // transaccion. = dr.GetString(dr.GetOrdinal("merchant"));
            transaccion.NumTdc = dr.GetString(dr.GetOrdinal("NumTdc"));
            transaccion.NomTdc = dr.GetString(dr.GetOrdinal("NomTdc"));
           // transaccion.Mes = dr.GetString(dr.GetOrdinal("Mes"));
           // transaccion.Anio = dr.GetString(dr.GetOrdinal("Anio"));
           // transaccion.response = dr.GetString(dr.GetOrdinal("response"));
           // transaccion. = dr.GetString(dr.GetOrdinal("NOperacion"));
            transaccion.NAutorizacion = dr.GetString(dr.GetOrdinal("NOperacion"));
           // transaccion.CDResp = dr.GetString(dr.GetOrdinal("CDResp"));
           // transaccion.Ref = dr.GetString(dr.GetOrdinal("Ref"));
          //  transaccion.Arqc = dr.GetString(dr.GetOrdinal("Arqc"));
           // transaccion.Aid = dr.GetString(dr.GetOrdinal("Aid"));
           // transaccion.AidLabel = dr.GetString(dr.GetOrdinal("AidLabel"));
           // transaccion.getRspDsOperationType = dr.GetString(dr.GetOrdinal("getRspDsOperationType"));
           // transaccion.idTransaccion = dr.GetInt32(dr.GetOrdinal("idTransaccion"));
            transaccion.referencia = dr.GetString(dr.GetOrdinal("folio_ticket"));
            transaccion.CashbackMonto = dr.GetDecimal(dr.GetOrdinal("cashback"));
           // transaccion.CostoServicio = dr.GetDecimal(dr.GetOrdinal("costoservicio"));
           // transaccion.Cancelada = dr.GetInt32(dr.GetOrdinal("cancelada"));



            return transaccion;
        }
    }
}
