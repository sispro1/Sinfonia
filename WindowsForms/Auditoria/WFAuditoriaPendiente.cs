using Core.Auxiliares;
using Core.Interfaces.Auditoria;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Properties;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using Newtonsoft.Json;

namespace WindowsForms.Auditoria
{
	public partial class WFAuditoriaPendiente : Form
	{
		IAuditoria iAuditoria;
		IUsuario iUsuario;
		IVariablesConfiguracion iVariables;
		List<Core.Modelos.Auditoria> lArt = new List<Core.Modelos.Auditoria>();
		List<ConteoAuditoria> listaConteo = null;
		FileStream FS;

		int idAuditoria = 0;
		int CLAVE_ARTICULO = 0;
		int CONTEO_AUDITORIA = 1;
		int ID_ALMACEN = 2;
		int index = 1;

		string NOM_VARIABLE_CLAVE = "COLUMNA_CLAVE_AUDITORIA";
		string NOM_VARIABLE_CANTIDAD = "COLUMNA_CANTIDAD_AUDITORIA";
		string NO_VARIABLE_ARCHIVO_CON_HEADER = "ARCHIVO_AUD_PEN_CON_HEADER";
		string uri = "https://8tkkp48hna.execute-api.us-east-1.amazonaws.com/Productive/";
		string claveSincronizacion = "";
		string nombreArchivo;

		bool archivoTieneHeader = true;

		public WFAuditoriaPendiente(IAuditoria _iAuditoria, IUsuario _iUsuario, IVariablesConfiguracion _iVariables)
		{
			InitializeComponent();
			this.iAuditoria = _iAuditoria;
			this.iUsuario = _iUsuario;
			this.iVariables = _iVariables;
		}

		private void WFAuditoriaPendiente_Load(object sender, EventArgs e)
		{
			inicializarVentana();
		}

		private void inicializarVentana()
		{
			if (variablesConfiguracionValidas())
			{
				crearEncabezadoTabla();
				llenarTabla();
				bloquearBoton();
				progressBar.Visible = false;
				lblProgressBar.Visible = false;
			}
			else
			{
				this.Close();
			}
		}

		private bool variablesConfiguracionValidas()
		{
			Result<VariableConfiguracion> resClave = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, NOM_VARIABLE_CLAVE);
			Result<VariableConfiguracion> resCantidad = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, NOM_VARIABLE_CANTIDAD);
			Result<VariableConfiguracion> resHeader = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, NO_VARIABLE_ARCHIVO_CON_HEADER);
			bool error = false;
			string variablesFaltantes = "";
			if (resClave.isSuccess() && resCantidad.isSuccess())
			{
				string errorValor = "";
				if (!Int32.TryParse(resClave.getResult().valor, out CLAVE_ARTICULO))
				{
					errorValor += "\r\n" + NOM_VARIABLE_CLAVE;
				}
				else
				{
					if (CLAVE_ARTICULO <= 0)
					{
						errorValor += "\r\n" + NOM_VARIABLE_CLAVE;
					}
					else
					{
						CLAVE_ARTICULO -= 1;
					}
				}
				if (!Int32.TryParse(resCantidad.getResult().valor, out CONTEO_AUDITORIA))
				{
					errorValor += "\r\n" + NOM_VARIABLE_CANTIDAD;
				}
				else
				{
					if (CONTEO_AUDITORIA <= 0)
					{
						errorValor += "\r\n" + NOM_VARIABLE_CANTIDAD;
					}
					else
					{
						CONTEO_AUDITORIA -= 1;
					}
				}
				if (errorValor != "")
				{
					error = true;
					MessageBox.Show(Errores.ERROR_VALOR_VARIABLES_CONFIGURACION.Replace(":variables", errorValor), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				error = true;
				if (!resClave.isSuccess())
				{
					variablesFaltantes += "\r\n" + NOM_VARIABLE_CLAVE;
				}
				if (!resCantidad.isSuccess())
				{
					variablesFaltantes += "\r\n" + NOM_VARIABLE_CANTIDAD;
				}
				MessageBox.Show(Errores.SIN_VARIABLES_CONFIGURACION.Replace(":variables", variablesFaltantes), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			if (resHeader.isSuccess())
			{
				if (!bool.TryParse(resHeader.getResult().valor, out archivoTieneHeader))
				{
					archivoTieneHeader = true;
				}
			}
			else
			{
				archivoTieneHeader = true;
			}
			return !error;
		}

		private void bloquearBoton()
		{
			btnDescargar.BackColor = System.Drawing.SystemColors.ControlLight;
			btnDescargar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
			btnSeleccionar.BackColor = System.Drawing.SystemColors.ControlLight;
			btnSeleccionar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
			btnDescargar.Enabled = false;
			btnSeleccionar.Enabled = false;

			ptbQr.Image = Resources.qrcode_512;
			ptbQr.Visible = true;
			ptbQr.Refresh();
		}

		private void crearEncabezadoTabla()
		{
			dgvAuditorias.Columns.Add("no", "No");//0
			dgvAuditorias.Columns.Add("auditoria", "Auditoría");
			dgvAuditorias.Columns.Add("idAuditoria", "idArticulo");
			dgvAuditorias.Columns.Add("fecheInicio", "Fecha Inicio");
			dgvAuditorias.Columns.Add("totalArticulos", "Total Artículos");
			dgvAuditorias.Columns.Add("claveSincronizacion", "Clave Sincronización");
			dgvAuditorias.Columns.Add("familias", "familias");
			dgvAuditorias.Columns.Add("opciones", "opciones");//7

			dgvAuditorias.Columns["idAuditoria"].Visible = false;
			dgvAuditorias.Columns["no"].FillWeight = 1;
			dgvAuditorias.Columns["auditoria"].FillWeight = 2;
			dgvAuditorias.Columns["fecheInicio"].FillWeight = 2;
			dgvAuditorias.Columns["totalArticulos"].FillWeight = 2;
			dgvAuditorias.Columns["claveSincronizacion"].FillWeight = 2;
			dgvAuditorias.Columns["familias"].Visible = false;
			dgvAuditorias.Columns["opciones"].Visible = false;
		}

		private void llenarTabla()
		{
			desbloquearSeccion();

			Result<List<Core.Modelos.Auditoria>> res = iAuditoria.consultaListaAuditoriPendiente(Sesion.usuario.idSucursal);
			if (res.isSuccess())
			{
				List<Core.Modelos.Auditoria> lPAudi = res.getResult();
				foreach (Core.Modelos.Auditoria p in lPAudi)
				{
					dgvAuditorias.Rows.Add(index, p.nombre, p.idAuditoria, p.fechaInicio, p.totalArticulos, p.claveSincronizacion);
					lArt.Add(p);
					index++;
				}
			}
			else if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
			{
				MessageBox.Show(Errores.CARGAR_LISTA_AUDITORIA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
			{
				MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void fldClave_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyValue == '\r')
			{
				if (validaClave((sender as TextBox).Text))
				{
					desbloquearSeccion();
				}
				else
				{
					MessageBox.Show("Clave de sincronizacion no valida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private bool validaClave(String clave)
		{
			foreach (var auditoria in lArt)
			{
				if (auditoria.claveSincronizacion.Equals(clave.Trim()))
				{
					idAuditoria = auditoria.idAuditoria;
					return true;
				}
			}
			return false;

		}

		private void btnSeleccionar_Click(object sender, EventArgs e)
		{
			cargarArchivo();
		}

		private void cargarArchivo()
		{
			if (idAuditoria != 0)
			{

				string imgLoc;
				OpenFileDialog dlg = new OpenFileDialog();
				dlg.Filter = "CSV files (*.csv)|*.csv";
				dlg.Title = "Seleccione un archivo";

				if (dlg.ShowDialog() == DialogResult.OK)
				{
					try
					{
						RefreshProgress(20, "Validando archivo CSV");
						imgLoc = dlg.FileName.ToString();
						listaConteo = obtenerListaDesdeCSV(imgLoc);
						System.IO.FileInfo f2 = new System.IO.FileInfo(imgLoc);
						nombreArchivo = dlg.SafeFileName;
						txtArchivo.Text = imgLoc;
						FS = new FileStream(@imgLoc, FileMode.Open, FileAccess.Read);
						errorProvider1.SetError(txtArchivo, "");

						ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.conteo_auditoria, "Auditoría");
						control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoriaPendiente);
						control.verificaAutorizacion();
						
						btnDescargar.Enabled = true;
						btnSeleccionar.Enabled = true;
					}
					catch (IOException e)
					{
						RefreshProgress(100, "");
						progressBar.Visible = false;
						lblProgressBar.Visible = false;
						btnDescargar.Enabled = true;
						btnSeleccionar.Enabled = true;
						MessageBox.Show(Errores.ERROR_LECTURA_ARCHIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				RefreshProgress(100, "");
				btnDescargar.Enabled = true;
				btnSeleccionar.Enabled = true;
				progressBar.Visible = false;
				lblProgressBar.Visible = false;
			}
			else
			{
				MessageBox.Show(Errores.SELECCIONAR_AUDITORIA_PENDIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		public static string Dencrypt(string data)
		{
			string password = "8UHjPgXZzX1sr4xV2QCnooyJexUzvJrO";
			AesEncryption aes = new AesEncryption("cbc");
			byte[] strDecrypt = aes.Decrypt(data, password);

			return Encoding.ASCII.GetString(strDecrypt);
		}

		private List<ConteoAuditoria> obtenerListaDesdeCSV(String direccion)
		{
			List<ConteoAuditoria> lista = new List<ConteoAuditoria>();
			string[] lineasArchivo;
			bool errorSoloEnPrimerLinea = false;
			int contadorLineas = 0;
			lineasArchivo = File.ReadAllLines(direccion);
			if (archivoTieneHeader)
			{
				lineasArchivo = lineasArchivo.Skip(1).ToArray();
			}

			foreach (string line in lineasArchivo)
			{
				RefreshProgress((int)Math.Round((80 / Convert.ToDecimal(lineasArchivo.Count())) * contadorLineas) + 20, "Producto " + contadorLineas + "/" + lineasArchivo.Count());
				String[] columns = line.Split(',');
				if (columns.Count() > CONTEO_AUDITORIA && columns.Count() > CLAVE_ARTICULO && columns.Count() > ID_ALMACEN)
				{
					decimal cantidad = 0;
					//string c = Dencrypt(columns[CONTEO_AUDITORIA]);
					string c = columns[CONTEO_AUDITORIA];

					if (decimal.TryParse(c, out cantidad))
					{
						//lista.Add(new ConteoAuditoria(Dencrypt(columns[CLAVE_ARTICULO]), cantidad, int.Parse(Dencrypt(columns[ID_ALMACEN]))));
						lista.Add(new ConteoAuditoria((columns[CLAVE_ARTICULO]), cantidad, int.Parse((columns[ID_ALMACEN]))));
					}
					else
					{
						if (contadorLineas == 0)
						{
							errorSoloEnPrimerLinea = true;
						}
						else
						{
							errorSoloEnPrimerLinea = false;
						}
					}
					contadorLineas++;
				}
				else
				{
					MessageBox.Show(Errores.COLUMNAS_NO_ENCONTRADAS_AUDITORIA.Replace(":variables", NOM_VARIABLE_CLAVE + " y " + NOM_VARIABLE_CANTIDAD), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					RefreshProgress(100, "");
					progressBar.Visible = false;
					break;
				}
			}
			if (!archivoTieneHeader && errorSoloEnPrimerLinea)
			{
				MessageBox.Show(Errores.ERROR_HEADER_ARCHIVO_AUDITORIA_PENDIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				RefreshProgress(100, "");
				progressBar.Visible = false;
			}
			return lista.ToList<ConteoAuditoria>();
		}

		private void dgvAuditorias_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
		{
			if (dgvAuditorias.Rows.Count > 0 && e.RowIndex >= 0 && !string.IsNullOrWhiteSpace(dgvAuditorias.Rows[e.RowIndex].Cells[1].Value.ToString()))
			{
				idAuditoria = Convert.ToInt32(dgvAuditorias.Rows[e.RowIndex].Cells[2].Value);
				claveSincronizacion = (String)dgvAuditorias.Rows[e.RowIndex].Cells[5].Value;
				txtClaveSincronizacion.Text = claveSincronizacion;

				if (claveSincronizacion.Equals(""))
				{
					ptbQr.Image = Resources.qrcode_512;
					ptbQr.Visible = true;
					ptbQr.Refresh();
				}
				else
				{
					var qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
					var qrCode = qrEncoder.Encode(claveSincronizacion);
					if (!System.IO.File.Exists($"{claveSincronizacion}.jpg"))
					{
						var renderer = new GraphicsRenderer(new FixedModuleSize(5, QuietZoneModules.Two), Brushes.Navy, Brushes.White);
						using (var stream = new FileStream($"{claveSincronizacion}.jpg", FileMode.Create))
						{
							renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, stream);
							stream.Dispose();
						}
					}

					ptbQr.Image = new Bitmap($"{claveSincronizacion}.jpg");
					ptbQr.Visible = true;
					ptbQr.Refresh();
				}

				groupBox1.Text = dgvAuditorias.Rows[e.RowIndex].Cells[1].Value.ToString() + " - " + dgvAuditorias.Rows[e.RowIndex].Cells[3].Value.ToString();
				desbloquearSeccion();

			}
		}

		private void desbloquearSeccion()
		{
			btnDescargar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			btnDescargar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
			btnSeleccionar.BackColor = System.Drawing.SystemColors.HotTrack;
			btnSeleccionar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
			btnDescargar.Enabled = true;
			txtClaveSincronizacion.Enabled = true;
			btnSeleccionar.Enabled = true;
		}

		private bool camposValidos()
		{
			if (idAuditoria != 0)
			{
				bool valido = true;
				string mensaje = "";
				if (string.IsNullOrWhiteSpace(txtArchivo.Text) && string.IsNullOrWhiteSpace(txtClaveSincronizacion.Text))
				{
					errorProvider1.SetError(txtArchivo, Errores.NO_VACIO);
					errorProvider1.SetError(txtClaveSincronizacion, Errores.NO_VACIO);
					mensaje = mensaje + Errores.SELECCIONAR_ARCHIVO + "\n";
					valido = false;
				}
				if (!valido)
				{
					MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}

				return valido;
			}

			MessageBox.Show(Errores.SELECCIONAR_AUDITORIA_PENDIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return false;

		}

		private void auditoriaPendiente(bool autorizado)
		{
			if (autorizado)
			{
				if (listaConteo != null && listaConteo.Count > 0)
				{
					RefreshProgress(80, "Validando productos");
					Result<Tuple<List<ArticuloNoAgregadoConteoAuditoria>, int>> resValidar = iAuditoria.validarArticulosConteoAuditoria(idAuditoria, listaConteo);
					if (resValidar.isSuccess())
					{
						RefreshProgress(85, "");
						List<ArticuloNoAgregadoConteoAuditoria> lista = resValidar.getResult().Item1;
						int totalArticulosAuditoria = resValidar.getResult().Item2;
						int totalArticulosIncorrectos = 0;
						foreach (ArticuloNoAgregadoConteoAuditoria a in lista)
						{
							if (a.motivo == MotivoNoAgregado.ArtículoFaltanteEnAuditoria)
							{
								totalArticulosIncorrectos++;
							}
						}
						if (totalArticulosIncorrectos > 0)
						{
							string mensaje = $"{listaConteo.Count} productos en el conteo. Se encontraron algunas observaciones.\n¿Desea guardar el conteo de la auditoría?";
							var dialogTypeName = "System.Windows.Forms.PropertyGridInternal.GridErrorDlg";
								var dialogType = typeof(Form).Assembly.GetType(dialogTypeName);

								var dialog = (Form)Activator.CreateInstance(dialogType, new PropertyGrid());

								dialog.Text = "Guardar conteo auditoría";
								dialogType.GetProperty("Details").SetValue(dialog, obtenerCadenaDetalleArticulosNoAgregados(totalArticulosAuditoria, lista), null);
								dialogType.GetProperty("Message").SetValue(dialog, mensaje, null);

								DialogResult dRes = dialog.ShowDialog();
								if (dRes == DialogResult.OK)
								{
									guardarConteoAuditoria();
								}
								else
								{
									RefreshProgress(100, "");
									progressBar.Visible = false;
									lblProgressBar.Visible = false;
								}

								btnDescargar.Enabled = true;
								btnSeleccionar.Enabled = true;
						}
						else
						{
							DialogResult dRes = MessageBox.Show("Para guardar el conteo presion SI", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
							if (dRes == DialogResult.Yes)
							{
								guardarConteoAuditoria();
							}
							else
							{
								RefreshProgress(100, "");
								progressBar.Visible = false;
								lblProgressBar.Visible = false;
							}
						}
					}
				}
				else
				{
					progressBar.Visible = false;
					lblProgressBar.Visible = false;
					if (string.IsNullOrWhiteSpace(txtClaveSincronizacion.Text))
					{
						MessageBox.Show(Errores.ARCHIVO_CONTEO_SIN_ARTICULOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					else
					{
						MessageBox.Show(Errores.CLAVE_SIN_ARTICULOS_EN_AWS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
			else
			{
				MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void guardarConteoAuditoria()
		{
			RefreshProgress(90, "Guardando conteo de auditoría");
			Result<bool> resGuardarConteo = iAuditoria.guardarConteoAuditoria(txtClaveSincronizacion.Text.ToUpper(), idAuditoria, Sesion.usuario.idUsuario, listaConteo);
			if (resGuardarConteo.isSuccess())
			{
				RefreshProgress(100, "");
				progressBar.Visible = false;
				lblProgressBar.Visible = false;
				btnDescargar.Enabled = true;
				btnSeleccionar.Enabled = true;
				MessageBox.Show("Se guardó correctamente el conteo de auditoría", "Guardado exitoso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				limpiarVentana();
			}
			else
			{
				RefreshProgress(100, "");
				progressBar.Visible = false;
				lblProgressBar.Visible = false;
				if (resGuardarConteo.getError()._message.Contains("666"))
				{
					MessageBox.Show("No hay productos en el conteo que esten en la auditoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				else
				{
					MessageBox.Show(Errores.CONTEO_AUDITORIA_NO_GUARDADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void accionAtajos(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				cerrar();
			}
			else if (e.Control && e.KeyCode == Keys.Q)
			{
				cerrar();
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				cargarArchivo();
			}
		}

		private void cerrar()
		{
			DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dRes == DialogResult.Yes)
			{
				this.Close();
			}

		}

		private string obtenerCadenaDetalleArticulosNoAgregados(int totalAuditoria, List<ArticuloNoAgregadoConteoAuditoria> lista)
		{
			string detallesFaltantesAuditoria = "";
			string detallesNoExiste = "";
			string detallesNegativa = "";

			bool primeroFaltante = true, primeroInexistente = true, primeroNegativa = true, primeroDuplicado = true;

			foreach (ArticuloNoAgregadoConteoAuditoria a in lista)
			{
				switch (a.motivo)
				{
					case MotivoNoAgregado.ArtículoFaltanteEnAuditoria:
						if (primeroFaltante)
						{
							detallesFaltantesAuditoria += "De los " + totalAuditoria + " artículos de la auditoría faltaron los siguientes:\r\n";
							primeroFaltante = false;
						}
						detallesFaltantesAuditoria += a.clave + "\r\n";
						break;
					case MotivoNoAgregado.ArticuloInexistente:
						if (primeroInexistente)
						{
							detallesNoExiste += "\r\n\r\nArtículos inexistentes:\r\n";
							primeroInexistente = false;
						}
						detallesNoExiste += a.clave + "\r\n";
						break;
					case MotivoNoAgregado.CantidadNegativa:
						if (primeroNegativa)
						{
							detallesNegativa += "\r\n\r\nArtículos con cantidad negativa:\r\n";
							primeroNegativa = false;
						}
						detallesNegativa += a.clave + "\r\n";
						break;
					case MotivoNoAgregado.Duplicado:
						if (primeroDuplicado)
						{
							detallesNegativa += "\r\n\r\nArtículos que no se encuentran en auditoría:\r\n";
							primeroDuplicado = false;
						}
						detallesNegativa += a.clave + "\r\n";
						break;
				}
			}
			return detallesFaltantesAuditoria + "\r\n" + "\r\n" + "\r\n" + detallesNoExiste + "\r\n" + "\r\n" + "\r\n" + detallesNegativa;
		}

		private void limpiarVentana()
		{
			index = 1;
			txtArchivo.Text = "";
			txtClaveSincronizacion.Enabled = false;
			txtClaveSincronizacion.Text = "";
			nombreArchivo = "";
			listaConteo.Clear();
			dgvAuditorias.Columns.Clear();
			dgvAuditorias.Rows.Clear();
			inicializarVentana();
			progressBar.Visible = false;
			lblProgressBar.Visible = false;
		}

		private void btnDescargar_Click(object sender, EventArgs e)
		{
			if (ConexionInternetActiva())
			{
				if (idAuditoria != 0)
				{
					claveSincronizacion = txtClaveSincronizacion.Text.Trim();
					if (camposValidos())
					{
						try
						{
							if (!claveSincronizacion.Equals(""))
							{
								using (var client = new HttpClient())
								{
									RefreshProgress(10, "Iniciando descarga");
									btnDescargar.Enabled = false;

									client.DefaultRequestHeaders.Add("x-api-key", "ijh898sRCd3C9y5oPR6pI7msT1oNgupClAILMjha");
									var response = client.GetAsync(uri + $"auditoria?ClaveSincronizacion={claveSincronizacion}&Almacen=0").Result;
									var contents = response.Content.ReadAsStringAsync().Result;

									if (response.IsSuccessStatusCode)
									{
										RefreshProgress(20, "Descaga existosa");
										contents = response.Content.ReadAsStringAsync().Result;

										Core.Modelos.AWS.Articulo[] auditados = JsonConvert.DeserializeObject<Core.Modelos.AWS.Articulo[]>(contents);
										HomologacionAws(auditados);

										ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.conteo_auditoria, "Auditoría");
										control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoriaPendiente);
										control.verificaAutorizacion();
									}
									else
									{
										progressBar.Visible = false;
										lblProgressBar.Visible = false;
										MessageBox.Show($"Error al descargar la auditoria con clave {claveSincronizacion}.\n{response.Content.ReadAsStringAsync().Result}", "Descarga fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
									}

								}
							}
						}
						catch (Exception ex)
						{
							progressBar.Visible = false;
							lblProgressBar.Visible = false;
							MessageBox.Show($"Error al descargar la auditoria con clave {claveSincronizacion}.\n{ex.Message}", "Descarga fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				else if (claveSincronizacion != txtClaveSincronizacion.Text.Trim())
				{
					MessageBox.Show($"La clave {txtClaveSincronizacion.Text} no coincide con la asignada", "Descarga fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				else
				{
					MessageBox.Show(Errores.SELECCIONAR_AUDITORIA_PENDIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				RefreshProgress(100, "");
				progressBar.Visible = false;
				lblProgressBar.Visible = false;
				btnDescargar.Enabled = true;
				btnSeleccionar.Enabled = true;
			}
			else
			{
				MessageBox.Show(Errores.NO_CONEXION_INTERNET, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

		}

		private void HomologacionAws(Core.Modelos.AWS.Articulo[] articulos)
		{
			listaConteo = new List<ConteoAuditoria>();
			var item = 1;
			foreach (var articulo in articulos)
			{
				RefreshProgress((int)Math.Round((50 / Convert.ToDecimal(articulos.Count())) * item) + 20, "Producto " + item + "/" + articulos.Count());
				listaConteo.Add(new ConteoAuditoria(articulo.Codigo, articulo.Cantidad, articulo.Almacen));
				item++;
			}
			if (articulos.Any())
			{
				MessageBox.Show($"Se realizo la descarga de {articulos.Count()} en total.", "Descarga exitosa", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}

		}

		public bool ConexionInternetActiva()
		{
			Ping Pings = new Ping();
			int timeout = 10;
			try
			{
				return (Pings.Send("8.8.8.8", timeout).Status == IPStatus.Success);
			}
			catch (Exception)
			{
				return false;
			}
		}

		public void RefreshProgress(decimal value, string mensaje)
		{
			btnSeleccionar.Enabled = false;
			btnDescargar.Enabled = false;
			if (this == null) return;

			this.Invoke(new MethodInvoker(delegate
			{
				progressBar.Visible = true;
				progressBar.Value = (int)value;
				progressBar.Refresh();
				lblProgressBar.Visible = true;
				lblProgressBar.Text = mensaje;
				lblProgressBar.Update();
			}));
		}
	}
}
