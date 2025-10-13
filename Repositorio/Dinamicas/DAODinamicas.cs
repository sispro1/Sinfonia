using Core.Interfaces.Dinamicas;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Dinamicas
{
    public class DAODinamicas: IDinamicas
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<bool> existeDinamica()
        {
            Result<bool> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConsultarSiExisteDinamica"))
                    {
                        while (reader.Read())
                        {
                            bool existeDinamica = reader.GetBoolean(reader.GetOrdinal("existeDinamica"));
                            result = new Result<bool>(existeDinamica, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }


        public Result<bool> concursoActivo()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoActivo"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }


        public Result<bool> precioGanaGana()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spPrecioGanaGana"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }

        public Result<bool> concursoActivoJardines()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoActivoJardines"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }


        public Result<bool> concursoNestleActivo()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoNestleActivo"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }

        public Result<string> obtenerTextoPremios(string folioVenta)
        {
            Result<string> result = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerPremiosDinamica", new DbParameterDefinition(DbType.String, "@folioVenta", folioVenta)))
                    {
                        if (reader.Read())
                        {
                            string texto = reader.GetString(reader.GetOrdinal("textoBoletos"));
                            result = new Result<string>(texto, null);
                        }
                        else {
                            iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<string>(null, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<string>(null, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }

        public Result<int> obteNerBoletosDisponibles()
        {
            Result<int> result = new Result<int>(0, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerBoletosDisponibles"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("disponibles"));
                            //if (resultado > 0)
                                result = new Result<int>(resultado, null);
                            //else
                            //    result = new Result<bool>(0, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<int>(0, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<int>(0, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }
        //public Result<int> boletosRegalados(int numeroBoletos)
        //{
        //    Result<int> result = new Result<int>(0, null);
        //    IDataReader dr = null;
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            dr = conn.ExecuteProcedureReader("spAgregarBoletos",
        //                new DbParameterDefinition(DbType.Boolean, "@numeroBoletos", numeroBoletos)
        //                );
        //            if (dr.Read())
        //            {
        //                //a = crearArticuloAdicionales(dr);
        //                return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_adicionales")), null);
        //            }
        //            else
        //            {
        //                return new Result<int>(0, new Error("No se Actualizó", "Articulo Adicionales"));
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //iLogger.LogException("Cliente: Catalogo completo", ex);
        //        result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
        //    }
        //    return result;
        //}
        public Result<int> agregarticketBoletos(string idVenta,int numeroBoletos)
        {
            //Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spAgregarTicketBoleto",
                        new DbParameterDefinition(DbType.String, "@idTicket",idVenta ),
                        new DbParameterDefinition(DbType.Int32, "@numeroBoletos", numeroBoletos));
                    if (dr.Read())
                    {
                        //a = crearArticulo(dr);
                        return new Result<int>(1, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("No se pudo guardar el ticket", ""));
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<int>(0, new Error("No se pudo guardar el ticket", ""));
            }
        }


    }

    public class DinamicasFalsas : IDinamicas
    {
        public Result<bool> concursoActivo()
        {
            Result<bool> result = new  Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoActivo"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }

        public Result<bool> precioGanaGana()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spPrecioGanaGana"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }

        public Result<bool> concursoActivoJardines()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoActivoJardines"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }


        public Result<bool> concursoNestleActivo()
        {
            Result<bool> result = new Result<bool>(false, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spConcursoNestleActivo"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("Activo"));
                            if (resultado > 0)
                                result = new Result<bool>(true, null);
                            else
                                result = new Result<bool>(false, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<bool>(false, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }


        public Result<bool> existeDinamica()
        {
            //return new Result<bool>(false, new Error("Error feo", "Dinamicas");
            return new Result<bool>(true, null);
        }

        public Result<string> obtenerTextoPremios(string folioVenta)
        {
            int nBoletos = new Random().Next(20) + 1;
            //return new Result<string>(null, new Error("Error feo", "Dinamicas"));
            return new Result<string>("Dale " + nBoletos + " boletos", null);
        }


        public Result<int> obteNerBoletosDisponibles()
        {
            Result<int> result = new Result<int>(0, null);
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    using (IDataReader reader = conn.ExecuteProcedureReader("spObtenerBoletosDisponibles"))
                    {
                        if (reader.Read())
                        {
                            int resultado = reader.GetInt32(reader.GetOrdinal("disponibles"));
                            //if (resultado > 0)
                            result = new Result<int>(resultado, null);
                            //else
                            //    result = new Result<bool>(0, null);
                        }
                        else
                        {
                            //iLogger.LogException("Cliente: Catalogo completo", null);
                            result = new Result<int>(0, new Error("No obtuvo boletos", "Dinamicas.existeDinamica"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //iLogger.LogException("Cliente: Catalogo completo", ex);
                result = new Result<int>(0, new Error(ex.Message, "Dinamicas.existeDinamica"));
            }
            return result;
        }
        //public Result<int> boletosRegalados(int numeroBoletos)
        //{
        //    Result<int> result = new Result<int>(0, null);
        //    IDataReader dr = null;
        //    try
        //    {
        //        using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
        //        {
        //            dr = conn.ExecuteProcedureReader("spAgregarBoletos",
        //                new DbParameterDefinition(DbType.Boolean, "@numeroBoletos", numeroBoletos)
        //                );
        //            if (dr.Read())
        //            {
        //                //a = crearArticuloAdicionales(dr);
        //                return new Result<int>(dr.GetInt32(dr.GetOrdinal("id_articulo_adicionales")), null);
        //            }
        //            else
        //            {
        //                return new Result<int>(0, new Error("No se Actualizó", "Articulo Adicionales"));
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //iLogger.LogException("Cliente: Catalogo completo", ex);
        //        result = new Result<bool>(false, new Error(ex.Message, "Dinamicas.existeDinamica"));
        //    }
        //    return result;
        //}
        public Result<int> agregarticketBoletos(string idVenta, int numeroBoletos)
        {
            //Core.Modelos.Articulo a = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spAgregarTicketBoleto",
                        new DbParameterDefinition(DbType.String, "@idTicket", idVenta),
                        new DbParameterDefinition(DbType.Int32, "@numeroBoletos", numeroBoletos));
                    if (dr.Read())
                    {
                        //a = crearArticulo(dr);
                        return new Result<int>(1, null);
                    }
                    else
                    {
                        return new Result<int>(0, new Error("No se pudo guardar el ticket", ""));
                    }
                }
            }
            catch (Exception e)
            {
                //iLogger.LogException("Articulo: Consulta por clave y proveedor", e);
                return new Result<int>(0, new Error("No se pudo guardar el ticket", ""));
            }
        }
    }
}
