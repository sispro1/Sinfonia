using Core.Interfaces.Articulo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Repositorio.Auxiliares
{
	public class ValidadorBD
	{
		ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
		public bool existeConexion()
		{
			//try
			//{
			using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
			{
				conn.Open();
				return true;
			}
			//}
			//catch (Exception ex)
			//{
			//    iLogger.LogException("Validador BD: Existe Conexion", ex);
			//    return false;
			//}
		}
	}
}
