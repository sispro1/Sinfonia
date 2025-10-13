using Core.Auxiliares;
using Core.Interfaces;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Facturas
{
    public class DAOConfiguracionFacturacion : IConfiguracionFacturacion
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        public Result<ConfiguracionFacturacion> consultarPorSucursal(int idSucursal)
        {
            ConfiguracionFacturacion cf = null;
            try
            {
                using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {
                    IDataReader dr = conn.ExecuteProcedureReader("spConsultaConfiguracionFacturacionPorSucursal", 
                        new DbParameterDefinition(DbType.Int32, "@idSucursal", idSucursal));
                    if (dr.Read())
                    {
                        cf = crearConfiguracionFacturacion(dr);
                        return new Result<ConfiguracionFacturacion>(cf, null);
                    }
                    else
                    {
                        return new Result<ConfiguracionFacturacion>(null, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString()));
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Configuracion Facturacion: Consulta por id de sucursal", e);
                return new Result<ConfiguracionFacturacion>(null, new Error(Errores.SIN_RESULTADOS, idSucursal.ToString(), new Error(e.Message, idSucursal.ToString())));
            }
        }

        private ConfiguracionFacturacion crearConfiguracionFacturacion(IDataReader dr)
        {
            int idConfiguracionFacturacion = dr.GetInt32(dr.GetOrdinal("id_configuracion_facturacion"));
            int idSucursal = dr.GetInt32(dr.GetOrdinal("id_sucursal"));
            String rfc = dr.GetString(dr.GetOrdinal("rfc"));
            String razonSocial = dr.GetString(dr.GetOrdinal("razon_social"));
            String regimen = dr.GetString(dr.GetOrdinal("regimen"));
            String rutaFileCer = dr.GetString(dr.GetOrdinal("ruta_file_cer"));
            String rutaFileKey = dr.GetString(dr.GetOrdinal("ruta_file_key"));
            String passwordKey = dr.GetString(dr.GetOrdinal("password_key"));
            String rutaGuardado = dr.GetString(dr.GetOrdinal("ruta_guardado"));
            String usuario = dr.GetString(dr.GetOrdinal("usuario"));
            String contrasena = dr.GetString(dr.GetOrdinal("contrasena"));
            int idClienteGlobal = dr.GetInt32(dr.GetOrdinal("id_cliente_global"));
            String rfcGlobal = dr.GetString(dr.GetOrdinal("rfc_global"));
            String razonGlobal = dr.GetString(dr.GetOrdinal("razon_global"));
            String usoCFDIGlobal = dr.GetString(dr.GetOrdinal("uso_CFDI_global"));
            int idUsoCFDI = dr.GetInt32(dr.GetOrdinal("id_uso_cfdi"));
            String correo = dr.GetString(dr.GetOrdinal("correo"));
            String urlCorreo = dr.GetString(dr.GetOrdinal("url_correo"));

            return new ConfiguracionFacturacion(idConfiguracionFacturacion, idSucursal, rfc, razonSocial, regimen, rutaFileCer, rutaFileKey, passwordKey, rutaGuardado, usuario, contrasena, idClienteGlobal, rfcGlobal, razonGlobal, usoCFDIGlobal, idUsoCFDI, correo, urlCorreo);
        }
    }
}
