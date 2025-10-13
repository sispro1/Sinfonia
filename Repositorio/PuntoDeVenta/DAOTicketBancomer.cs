using Core.Interfaces.Logger;
using Core.Interfaces.PuntoDeVenta;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Repositorio.PuntoDeVenta
{
    public class DAOTicketBancomer: ITicketBancomer
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<int> guardarTicketBancomer(int idMovimientoAlmacen, int idMovimientoCaja, int idValeDevolucionTransaccion, int idTransaccionBanco, FormatoTicketBancomer ticket)
        {
            Result<int> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spGuardaTicketBanco",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", idMovimientoAlmacen),
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoCaja", idMovimientoCaja),
                        new DbParameterDefinition(DbType.Int32, "@idValeDevTrans", idValeDevolucionTransaccion),
                        new DbParameterDefinition(DbType.Int32, "@idTransaccionBanco", idTransaccionBanco),
                        new DbParameterDefinition(DbType.String, "@nombreBanco", ticket.nombreBanco),
                        new DbParameterDefinition(DbType.String, "@nombreComercio", ticket.nombreComercio),
                        new DbParameterDefinition(DbType.String, "@nombreCliente", ticket.nombreCliente),
                        new DbParameterDefinition(DbType.String, "@domicilioComercio", ticket.domicilioComercio),
                        new DbParameterDefinition(DbType.String, "@noAfiliacion", ticket.noAfiliacion),
                        new DbParameterDefinition(DbType.String, "@terminal", ticket.terminal),
                        new DbParameterDefinition(DbType.String, "@tipoTransaccion", ticket.tipoTransaccion),
                        new DbParameterDefinition(DbType.String, "@vendedor", ticket.vendedor),
                        new DbParameterDefinition(DbType.String, "@noTarjeta", ticket.noTarjeta),
                        new DbParameterDefinition(DbType.String, "@tipoTarjeta", ticket.tipoTarjeta),
                        new DbParameterDefinition(DbType.String, "@aprobada", ticket.aprobada),
                        new DbParameterDefinition(DbType.String, "@ticket", ticket.ticket),
                        new DbParameterDefinition(DbType.String, "@fechaVencimiento", ticket.fechaVencimiento),
                        new DbParameterDefinition(DbType.String, "@importe", ticket.importe),
                        new DbParameterDefinition(DbType.String, "@totalAPagar", ticket.totalAPagar),
                        new DbParameterDefinition(DbType.String, "@noAutorizacion", ticket.noAutorizacion),
                        new DbParameterDefinition(DbType.String, "@criptogramaChip", ticket.criptogramaChip),
                        new DbParameterDefinition(DbType.String, "@fechaTransaccion", ticket.fechaTransaccion),
                        new DbParameterDefinition(DbType.String, "@horaTransaccion", ticket.horaTransaccion),
                        new DbParameterDefinition(DbType.String, "@noSecuenciaTNX", ticket.noSecuenciaTNX),
                        new DbParameterDefinition(DbType.String, "@referenciaFinanciera", ticket.referenciaFinanciera),
                        new DbParameterDefinition(DbType.String, "@formatoTransaccion", ticket.formatoTransaccion),
                        new DbParameterDefinition(DbType.Boolean, "@ventaConPuntos", ticket.ventaConPuntos),
                        new DbParameterDefinition(DbType.Boolean, "@conChip", ticket.conChip),
                        new DbParameterDefinition(DbType.String, "@caja", ticket.caja),
                        new DbParameterDefinition(DbType.String, "@AID", ticket.AID),
                        new DbParameterDefinition(DbType.Int32, "@tipoFirma", ticket.tipoFirma),
                        new DbParameterDefinition(DbType.Boolean, "@fueAprobada", ticket.fueAprobada),
                        new DbParameterDefinition(DbType.String, "@montoPagadoConPuntos", ""),
                        new DbParameterDefinition(DbType.String, "@saldoAnterior", ""),
                        new DbParameterDefinition(DbType.String, "@saldoAnteriorEnPesos", ""),
                        new DbParameterDefinition(DbType.String, "@puntosRedimidos", ""),
                        new DbParameterDefinition(DbType.String, "@puntosRedimidosEnPuntos", ""),
                        new DbParameterDefinition(DbType.String, "@saldoActual", ""),
                        new DbParameterDefinition(DbType.String, "@saldoActualEnPesos", "")))
                    {
                        while (reader.Read())
                        {
                            int idTicket = reader.GetInt32(reader.GetOrdinal("id_ticket_bancomer"));
                            result = new Result<int>(idTicket, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("TicketBancomer: Guardar", ex);
                result = new Result<int>(0, new Error(ex.Message, "TicketBancomer"));
            }
            return result;
        }

        public Result<FormatoTicketBancomer> consultarPorIdMovimientoCaja(int idMovimientoCaja) {
            return new Result<FormatoTicketBancomer>(null, null);
        }

        public Result<List<FormatoTicketBancomer>> consultarPorIdMovimientoAlmacen(int idMovimientoAlmacen) {
            Result<List<FormatoTicketBancomer>> result = null;
            List<FormatoTicketBancomer> lista = new List<FormatoTicketBancomer>();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarTicketsBancoPorMovAlmacen",
                        new DbParameterDefinition(DbType.Int32, "@idMovimientoAlmacen", idMovimientoAlmacen)))
                    {
                        while (reader.Read())
                        {
                            int idTicketBancomer = reader.GetInt32(reader.GetOrdinal("id_ticket_bancomer"));
                            int idMovimientAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
                            int idMovimientoCaja = reader.GetInt32(reader.GetOrdinal("id_movimiento_caja"));
                            int idValeDevTrans = reader.GetInt32(reader.GetOrdinal("id_vale_dev_trans"));
                            int idTransaccionBanco = reader.GetInt32(reader.GetOrdinal("id_transaccion_banco"));
                            string nombreBanco = reader.GetString(reader.GetOrdinal("nombre_banco"));
                            string nombreComercio = reader.GetString(reader.GetOrdinal("nombre_comercio"));
                            string nombreCliente = reader.GetString(reader.GetOrdinal("nombre_cliente"));
                            string domicilioComercio = reader.GetString(reader.GetOrdinal("domicilio_comercio"));
                            string noAfiliacio = reader.GetString(reader.GetOrdinal("no_afiliacion"));
                            string terminal = reader.GetString(reader.GetOrdinal("terminal"));
                            string tipoTransaccion = reader.GetString(reader.GetOrdinal("tipo_transaccion"));
                            string vendedor = reader.GetString(reader.GetOrdinal("vendedor"));
                            string noTarjeta = reader.GetString(reader.GetOrdinal("no_tarjeta"));
                            string tipoTarjeta = reader.GetString(reader.GetOrdinal("tipo_tarjeta"));
                            string aprobada = reader.GetString(reader.GetOrdinal("aprobada"));
                            string ticket = reader.GetString(reader.GetOrdinal("ticket"));
                            string fechaVencimiento = reader.GetString(reader.GetOrdinal("fecha_vencimiento"));
                            string importe = reader.GetString(reader.GetOrdinal("importe"));
                            string totalAPagar = reader.GetString(reader.GetOrdinal("total_a_pagar"));
                            string noAutorizacion = reader.GetString(reader.GetOrdinal("no_autorizacion"));
                            string criptogramaChip = reader.GetString(reader.GetOrdinal("criptograma_chip"));
                            string fechaTransaccion = reader.GetString(reader.GetOrdinal("fecha_transaccion"));
                            string horaTransaccion = reader.GetString(reader.GetOrdinal("hora_transaccion"));
                            string noSecuenciaTNX = reader.GetString(reader.GetOrdinal("no_secuencia_tnx"));
                            string referenciaFinanciera = reader.GetString(reader.GetOrdinal("referencia_financiera"));
                            string formatoTransaccion = reader.GetString(reader.GetOrdinal("formato_transaccion"));
                            bool ventaConPuntos = reader.GetBoolean(reader.GetOrdinal("venta_con_puntos"));
                            bool conChip = reader.GetBoolean(reader.GetOrdinal("con_chip"));
                            string caja = reader.GetString(reader.GetOrdinal("caja"));
                            string aid = reader.GetString(reader.GetOrdinal("aid"));
                            int tipoFirma = reader.GetInt32(reader.GetOrdinal("tipo_firma"));
                            bool fueAprobada = reader.GetBoolean(reader.GetOrdinal("fue_aprobada"));
                            string montoAprobadoConPuntos = reader.GetString(reader.GetOrdinal("monto_pagado_con_puntos"));
                            string saldoAnterior = reader.GetString(reader.GetOrdinal("saldo_anterior"));
                            string saldoAnteriorEnPesos = reader.GetString(reader.GetOrdinal("saldo_anterior_en_pesos"));
                            string puntosRedimidos = reader.GetString(reader.GetOrdinal("puntos_redimidos"));
                            string puntosRedimidosEnPesos = reader.GetString(reader.GetOrdinal("puntos_redimidos_en_pesos"));
                            string saldoActual = reader.GetString(reader.GetOrdinal("saldo_actual"));
                            string saldoActualEnPesos = reader.GetString(reader.GetOrdinal("saldo_actual_en_pesos"));
                            FormatoTicketBancomer ftb = new FormatoTicketBancomer();
                            ftb.nombreBanco = nombreBanco;
                            ftb.nombreComercio = nombreComercio;
                            ftb.nombreCliente = nombreCliente;
                            ftb.domicilioComercio = domicilioComercio;
                            ftb.noAfiliacion = noAfiliacio;
                            ftb.terminal = terminal;
                            ftb.tipoTransaccion = tipoTransaccion;
                            ftb.vendedor = vendedor;
                            ftb.noTarjeta = noTarjeta;
                            ftb.tipoTarjeta = tipoTarjeta;
                            ftb.aprobada = aprobada;
                            ftb.ticket = ticket;
                            ftb.fechaVencimiento = fechaVencimiento;
                            ftb.importe = importe;
                            ftb.totalAPagar = totalAPagar;
                            ftb.noAutorizacion = noAutorizacion;
                            ftb.criptogramaChip = criptogramaChip;
                            ftb.fechaTransaccion = fechaTransaccion;
                            ftb.horaTransaccion = horaTransaccion;
                            ftb.noSecuenciaTNX = noSecuenciaTNX;
                            ftb.referenciaFinanciera = referenciaFinanciera;
                            ftb.formatoTransaccion = formatoTransaccion;
                            ftb.ventaConPuntos = false;
                            ftb.conChip = conChip;
                            ftb.caja = caja;
                            ftb.AID = aid;
                            ftb.tipoFirma = tipoFirma;
                            ftb.fueAprobada = fueAprobada;
                            lista.Add(ftb);
                        }
                        result = new Result<List<FormatoTicketBancomer>>(lista, null);
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("TicketBancomer: Guardar", ex);
                result = new Result<List<FormatoTicketBancomer>>(null, new Error(ex.Message, "TicketBancomer"));
            }
            return result;
        }

        public Result<FormatoTicketBancomer> consultarPorIdTransaccion(int idTransaccion)
        {
            Result<FormatoTicketBancomer> result = null;
            result = new Result<FormatoTicketBancomer>(null, new Error("Sin resultados", "TicketBancomer"));
            FormatoTicketBancomer formato = new FormatoTicketBancomer();
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarTicketsBancoPorTransaccionBanco",
                        new DbParameterDefinition(DbType.Int32, "@idTransaccionBanco", idTransaccion)))
                    {
                        while (reader.Read())
                        {
                            int idTicketBancomer = reader.GetInt32(reader.GetOrdinal("id_ticket_bancomer"));
                            int idMovimientAlmacen = reader.GetInt32(reader.GetOrdinal("id_movimiento_almacen"));
                            int idMovimientoCaja = reader.GetInt32(reader.GetOrdinal("id_movimiento_caja"));
                            int idValeDevTrans = reader.GetInt32(reader.GetOrdinal("id_vale_dev_trans"));
                            int idTransaccionBanco = reader.GetInt32(reader.GetOrdinal("id_transaccion_banco"));
                            string nombreBanco = reader.GetString(reader.GetOrdinal("nombre_banco"));
                            string nombreComercio = reader.GetString(reader.GetOrdinal("nombre_comercio"));
                            string nombreCliente = reader.GetString(reader.GetOrdinal("nombre_cliente"));
                            string domicilioComercio = reader.GetString(reader.GetOrdinal("domicilio_comercio"));
                            string noAfiliacio = reader.GetString(reader.GetOrdinal("no_afiliacion"));
                            string terminal = reader.GetString(reader.GetOrdinal("terminal"));
                            string tipoTransaccion = reader.GetString(reader.GetOrdinal("tipo_transaccion"));
                            string vendedor = reader.GetString(reader.GetOrdinal("vendedor"));
                            string noTarjeta = reader.GetString(reader.GetOrdinal("no_tarjeta"));
                            string tipoTarjeta = reader.GetString(reader.GetOrdinal("tipo_tarjeta"));
                            string aprobada = reader.GetString(reader.GetOrdinal("aprobada"));
                            string ticket = reader.GetString(reader.GetOrdinal("ticket"));
                            string fechaVencimiento = reader.GetString(reader.GetOrdinal("fecha_vencimiento"));
                            string importe = reader.GetString(reader.GetOrdinal("importe"));
                            string totalAPagar = reader.GetString(reader.GetOrdinal("total_a_pagar"));
                            string noAutorizacion = reader.GetString(reader.GetOrdinal("no_autorizacion"));
                            string criptogramaChip = reader.GetString(reader.GetOrdinal("criptograma_chip"));
                            string fechaTransaccion = reader.GetString(reader.GetOrdinal("fecha_transaccion"));
                            string horaTransaccion = reader.GetString(reader.GetOrdinal("hora_transaccion"));
                            string noSecuenciaTNX = reader.GetString(reader.GetOrdinal("no_secuencia_tnx"));
                            string referenciaFinanciera = reader.GetString(reader.GetOrdinal("referencia_financiera"));
                            string formatoTransaccion = reader.GetString(reader.GetOrdinal("formato_transaccion"));
                            bool ventaConPuntos = reader.GetBoolean(reader.GetOrdinal("venta_con_puntos"));
                            bool conChip = reader.GetBoolean(reader.GetOrdinal("con_chip"));
                            string caja = reader.GetString(reader.GetOrdinal("caja"));
                            string aid = reader.GetString(reader.GetOrdinal("aid"));
                            int tipoFirma = reader.GetInt32(reader.GetOrdinal("tipo_firma"));
                            bool fueAprobada = reader.GetBoolean(reader.GetOrdinal("fue_aprobada"));
                            string montoAprobadoConPuntos = reader.GetString(reader.GetOrdinal("monto_pagado_con_puntos"));
                            string saldoAnterior = reader.GetString(reader.GetOrdinal("saldo_anterior"));
                            string saldoAnteriorEnPesos = reader.GetString(reader.GetOrdinal("saldo_anterior_en_pesos"));
                            string puntosRedimidos = reader.GetString(reader.GetOrdinal("puntos_redimidos"));
                            string puntosRedimidosEnPesos = reader.GetString(reader.GetOrdinal("puntos_redimidos_en_pesos"));
                            string saldoActual = reader.GetString(reader.GetOrdinal("saldo_actual"));
                            string saldoActualEnPesos = reader.GetString(reader.GetOrdinal("saldo_actual_en_pesos"));
                            FormatoTicketBancomer ftb = new FormatoTicketBancomer();
                            ftb.nombreBanco = nombreBanco;
                            ftb.nombreComercio = nombreComercio;
                            ftb.nombreCliente = nombreCliente;
                            ftb.domicilioComercio = domicilioComercio;
                            ftb.noAfiliacion = noAfiliacio;
                            ftb.terminal = terminal;
                            ftb.tipoTransaccion = tipoTransaccion;
                            ftb.vendedor = vendedor;
                            ftb.noTarjeta = noTarjeta;
                            ftb.tipoTarjeta = tipoTarjeta;
                            ftb.aprobada = aprobada;
                            ftb.ticket = ticket;
                            ftb.fechaVencimiento = fechaVencimiento;
                            ftb.importe = importe;
                            ftb.totalAPagar = totalAPagar;
                            ftb.noAutorizacion = noAutorizacion;
                            ftb.criptogramaChip = criptogramaChip;
                            ftb.fechaTransaccion = fechaTransaccion;
                            ftb.horaTransaccion = horaTransaccion;
                            ftb.noSecuenciaTNX = noSecuenciaTNX;
                            ftb.referenciaFinanciera = referenciaFinanciera;
                            ftb.formatoTransaccion = formatoTransaccion;
                            ftb.ventaConPuntos = false;
                            ftb.conChip = conChip;
                            ftb.caja = caja;
                            ftb.AID = aid;
                            ftb.tipoFirma = tipoFirma;
                            ftb.fueAprobada = fueAprobada;
                            result = new Result<FormatoTicketBancomer>(ftb, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("TicketBancomer: Guardar", ex);
                result = new Result<FormatoTicketBancomer>(null, new Error(ex.Message, "TicketBancomer"));
            }
            return result;
        }
    }
}
