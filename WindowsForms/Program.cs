using Core;
using Core.Interfaces.Autorizaciones;
using Repositorio.Repositorio;
using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Core.Modelos;
using WindowsForms.Sesiones;
using Core.Interfaces.Repositorio;
using WindowsForms.Catalogo;
using Repositorio.Articulo;
using System.Threading;
using WindowsForms.Articulo;
using Repositorio.Auxiliares;
using Core.Interfaces.Logger;
using WindowsForms.MovimientosAlmacen;
using WindowsForms.Modelos;
using Repositorio.MovimientosAlmacen;
using WindowsForms.PuntoDeVenta;
using System.Diagnostics;
using Licencia;
using WindowsForms.Auxiliares;
using Repositorio.ServiciosSQL;
using Repositorio.Configuraciones;

namespace WindowsForms
{
	static class Program
	{
		/// <summary>
		/// Punto de entrada principal para la aplicación.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
			Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en-US");

			//try
			//{
			//Result<bool> res = VerificarLicencia.validarLicencia();
			Result<bool> res = new Result<bool>(true, null);
			if (res.getResult())
			{
				if (res.getError() != null)
					MessageBox.Show(res.getError()._message);
				ILoggerSinfonia _Logger = ServiceLocator.ServiceLocator.GetLoggerInstance();
				ValidadorBD validadorBD = new ValidadorBD();
				int x = Process.GetProcessesByName("WindowsForms").Length;

				if (Process.GetProcessesByName("WindowsForms").Length == 0 || Process.GetProcessesByName("WindowsForms").Length == 1)
				{
					if (ValidadorArchivoConf.validarArchivoConf())
					{
						if (validadorBD.existeConexion())
						{
							CreadorJobDesapartado.crearJobDesapartadoSiNoExiste(new DAOJobDesapartado());

							WFInicioSesion wfInicio =
								new WFInicioSesion(
									new DAOUsuario(),
									new DAOSucursal(),
									new DAOPerfil(),
									new DAOCaja(),
									new DAOUsuarioHuella(),
									new DAOVariableConfiguracion());
							if (wfInicio.obtenerNoCaja() >= 0)
								Application.Run(wfInicio);
							//if (wfInicio.checarCaja())
							//{
							//Application.Run(wfInicio);
							//Application.Run(new Form1());
							//}
						}
						else
						{
							MessageBox.Show(Errores.SIN_CONEXON_BD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
					else
					{
						MessageBox.Show(Errores.ARCHIVO_CONF_INVALIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
				{
					MessageBox.Show(Errores.EXISTE_PROCESO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			//}
			//catch(Exception e)
			//{
			//    MessageBox.Show(e.Message);
			//}
		}
	}
}