using Core.Interfaces.Articulo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using Negocio.Articulo;
using Core.Auxiliares;
using System.Text.RegularExpressions;
using WindowsForms.Auxiliares;
using MySqlX.XDevAPI;

namespace WindowsForms.Articulo
{
    public partial class WFArticuloExistencia : WindowsFormMonitoreable
    {
        IAlmacenABC iAlmacen;
        IArticuloExistenciaABC iArticuloExistencia;
        int sucursal;
        List<Almacen> almacenes;
        CheckBox[] lchk;
        Core.Modelos.Articulo articulo;
        IUnidadesDeMedida iUnidad;
        IArticuloInfoGeneralABC iArticulo;
        UnidadDeMedida unidadCompra;
        UnidadDeMedida unidadVenta;
        ArticulosExistencia existencia;
        bool editar = false;
        bool shortcutGuardar = false;

        public WFArticuloExistencia(IAlmacenABC _iAlmacen, IArticuloExistenciaABC _iArticuloExistencia, IUnidadesDeMedida iUnidad, IArticuloInfoGeneralABC _iArticulo)
        {

            InitializeComponent();
            this.iAlmacen = _iAlmacen;
            this.iArticuloExistencia = _iArticuloExistencia;
            this.iArticulo = _iArticulo;
            this.iUnidad = iUnidad;
        }
        public void cargarDatos(Core.Modelos.Articulo articulo)
        {
            this.articulo = articulo;
            //cargarArticulo();
            if (articulo != null)
            {
                llenarUnidades();
                llenarAlmacenes();
            }
        }
        private void llenarAlmacenes()
        {
            sucursal = Sesion.usuario.idSucursal;
            Result<List<Almacen>> res = iAlmacen.consultarPorSucursal(sucursal);
            CheckBox chk;
            if (res.isSuccess())
            {
                grpAlmacenes.Controls.Clear();
                almacenes = res.getResult();

                if ((Sesion.usuario.idPerfil != 1 && Sesion.usuario.idPerfil != 14))
                {
                    almacenes = (from a in almacenes
                                 where a.IdAlmacen != 3
                                 select a).ToList();
                }

                lchk = new CheckBox[almacenes.Count + 1];
                int cont = 1;
                chk = new CheckBox();
                chk.Text = "Todos";
                chk.Checked = true;
                chk.Enabled = true;
                chk.Name = "Almacen_0";
                chk.Location = new System.Drawing.Point(18, 30);
                chk.MouseClick += new MouseEventHandler(this.Check_Clicked);
                bloquearCampos();
                grpAlmacenes.Controls.Add(chk);
                lchk[cont - 1] = chk;
                foreach (var almacen in almacenes)
                {
                    chk = new CheckBox();
                    chk.Enabled = true;
                    chk.Checked = false;
                    chk.Text = "" + almacen.Nombre + "";
                    chk.Name = "Almacen_" + almacen.IdAlmacen;
                    chk.Location = new System.Drawing.Point(18, 30 + (23 * cont));
                    chk.MouseClick += new MouseEventHandler(this.Check_Clicked);
                    cont++;
                    grpAlmacenes.Controls.Add(chk);
                    lchk[cont - 1] = chk;
                }
                //consultar datos 
                llenarInfo();
            }
            else
            {
                MessageBox.Show("Error al cargar Almacenes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Check_Clicked(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            if (chk.Checked)
            {
                for (int x = 0; x < lchk.Length; x++)
                {
                    if (!chk.Name.Equals(lchk[x].Name))
                    {
                        Console.WriteLine(lchk[x].Name + ": " + lchk[x].Checked);
                        lchk[x].Checked = false;
                    }
                    else
                    {
                        if (chk.Name.Equals("Almacen_0"))
                        {
                            chk.Checked = true;
                            bloquearCampos();
                        }
                        else
                        {

                            desbloquearCampos();
                        }
                        buscarElementosExistenteAlmacen();
                        chk.Checked = true;
                        consultarExistencia(chk.Name);
                    }
                }
            }
            else
            {
                lchk[0].Checked = true;
                consultarExistencia("Almacen_0");
                bloquearCampos();
            }
            //consultar datos
            //llenarInfo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prepararActualizar();
        }
        private void prepararActualizar()
        {
            if (camposValidos())
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.edicion, "Sucursal Edición");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(actualizar);
                control.verificaAutorizacion();
            }
        }

        private void actualizar(bool autorizado)
        {
            if (autorizado)
            {
                for (int x = 0; x < lchk.Length; x++)
                {
                    if (lchk[x].Checked == true)
                    {
                        buscarElementosExistenteAlmacen();
                        String[] substrings = lchk[x].Name.Split('_');
                        Result<int> result = null;
                        String message = "";
                        String exito = "";
                        if (editar)
                        {
                            if (chkPreciosCompra.Checked)
                            {
                                ArticulosExistencia artExist = new ArticulosExistencia(Convert.ToDecimal(tbExistenciaIni.Text), Convert.ToDecimal(tbStockMinimo.Text), Convert.ToDecimal(tbStockMaximo.Text), tbUbicacion.Text);
                                ArticulosExistencia artVenta = RNArticuloExistencias.convertirAVenta(artExist, articulo);
                                result = iArticuloExistencia.Actualizar(articulo.idArticulo, Convert.ToInt32(substrings[1]), artVenta.existenciaIni, artVenta.stockMinimo, artVenta.stockMaximo, artVenta.ubicacion);

                            }
                            else
                            {
                                result = iArticuloExistencia.Actualizar(articulo.idArticulo, Convert.ToInt32(substrings[1]), Convert.ToDecimal(tbExistenciaIni.Text), Convert.ToDecimal(tbStockMinimo.Text), Convert.ToDecimal(tbStockMaximo.Text), tbUbicacion.Text);
                            }
                            message = Errores.SIN_ACTUALIZAR;
                            exito = "Actualizado";
                        }
                        else
                        {
                            result = iArticuloExistencia.Guardar(articulo.idArticulo, Convert.ToInt32(substrings[1]), Convert.ToDecimal(tbExistenciaIni.Text), Convert.ToDecimal(tbStockMinimo.Text), Convert.ToDecimal(tbStockMaximo.Text), tbUbicacion.Text);
                            message = Errores.SIN_GUARDAR;
                            exito = "Guardado";
                        }
                        if (result.isSuccess())
                        {
                            MessageBox.Show(exito + " exitoso.", exito, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            Result<ArticulosExistencia> resConsulta = iArticuloExistencia.ConsultarDatos(articulo.idArticulo, Convert.ToInt32(substrings[1]), 0);
                            if (resConsulta.isSuccess())
                            {
                                existencia = resConsulta.getResult();
                                pintarExistencia(existencia);
                            }
                            else
                            {
                                if (resConsulta.getError()._message.Equals(Errores.SIN_CONSULTA))
                                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";
            bool stock_min_max = true;
            if (string.IsNullOrWhiteSpace(tbExistenciaIni.Text))
            {
                proveedorErrores.SetError(tbExistenciaIni, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Existencias Inicial");
                valido = false;
            }
            else if (!Validador.esNumerico(tbExistenciaIni.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Existencia Inicial") + "\n";
                proveedorErrores.SetError(tbExistenciaIni, Errores.NO_NUMERICO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbStockMaximo.Text))
            {
                proveedorErrores.SetError(tbStockMaximo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Stock Maximo");
                valido = false;
                stock_min_max = false;
            }
            else if (!Validador.esNumerico(tbStockMaximo.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Stock Máximo") + "\n";
                proveedorErrores.SetError(tbStockMaximo, Errores.NO_NUMERICO);
                stock_min_max = false;
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbStockMinimo.Text))
            {
                proveedorErrores.SetError(tbStockMinimo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Stock Mínimo");
                valido = false;
                stock_min_max = false;
            }
            else if (!Validador.esNumerico(tbStockMinimo.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Stock Mínimo") + "\n";
                proveedorErrores.SetError(tbStockMinimo, Errores.NO_NUMERICO);
                stock_min_max = false;
                valido = false;
            }
            if (!string.IsNullOrWhiteSpace(tbUbicacion.Text))
            {
                if (!Validador.esAlfaNumericoUbicacion(tbUbicacion.Text))
                {
                    mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Ubicacion") + "\n";
                    proveedorErrores.SetError(tbUbicacion, Errores.NO_NUMERICO);
                    stock_min_max = false;
                    valido = false;
                }
            }
            if (stock_min_max)
            {
                if (Convert.ToDecimal(tbStockMinimo.Text) > Convert.ToDecimal(tbStockMaximo.Text))
                {
                    proveedorErrores.SetError(tbStockMaximo, Errores.CAMPO_NO_MAYOR_A_CAMPO);
                    mensaje = mensaje + Errores.CAMPO_NO_MAYOR_A_CAMPO.Replace(":campo1", "Stock Máximo").Replace(":campo2", "Stock Mínimo");
                    valido = false;
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        private void llenarInfo()
        {
            if (chkPreciosCompra.Checked)
            {
                label3.Text = unidadCompra.descripcion;
                label25.Text = unidadCompra.descripcion;
                label7.Text = unidadCompra.descripcion;
                label9.Text = unidadCompra.descripcion;
                label11.Text = unidadCompra.descripcion;
                label13.Text = unidadCompra.descripcion;
                label15.Text = unidadCompra.descripcion;
                label17.Text = unidadCompra.descripcion;
            }
            else
            {
                label3.Text = unidadVenta.descripcion;
                label25.Text = unidadVenta.descripcion;
                label7.Text = unidadVenta.descripcion;
                label9.Text = unidadVenta.descripcion;
                label11.Text = unidadVenta.descripcion;
                label13.Text = unidadVenta.descripcion;
                label15.Text = unidadVenta.descripcion;
                label17.Text = unidadVenta.descripcion;
            }

            for (int x = 0; x < lchk.Length; x++)
            {
                if (lchk[x].Checked)
                {
                    consultarExistencia(lchk[x].Name);
                }
            }
        }
        private void chkPreciosCompra_CheckedChanged(object sender, EventArgs e)
        {
            llenarInfo();
        }
        private void bloquearCampos()
        {
            proveedorErrores.SetError(tbExistenciaIni, "");
            proveedorErrores.SetError(tbStockMinimo, "");
            proveedorErrores.SetError(tbStockMaximo, "");
            proveedorErrores.SetError(tbUbicacion, "");
            tbExistenciaIni.Enabled = false;
            tbExistenciaVen.Enabled = false;
            tbStockMinimo.Enabled = false;
            tbTotalEntrada.Enabled = false;
            tbUbicacion.Enabled = false;
            tbExistenciaApartado.Enabled = false;
            tbExisteciaActual.Enabled = false;
            tbStockMaximo.Enabled = false;
            tbTotalSalida.Enabled = false;
            tbValorExistencia.Enabled = false;
            tbUltimaCompra.Enabled = false;
            tbUltimaVenta.Enabled = false;
            tbUltimaCompraHora.Enabled = false;
            tbUltimaVentaHora.Enabled = false;
            tbCostoPromedio.Enabled = false;
            btnGuardar.Enabled = false;
            shortcutGuardar = false;
            btnGuardar.Text = "Guardar";
            editar = false;
        }
        private void desbloquearCampos()
        {
            shortcutGuardar = true;
            tbExistenciaIni.Enabled = true;
            tbExistenciaVen.Enabled = false;
            tbStockMinimo.Enabled = true;
            tbTotalEntrada.Enabled = false;
            tbUbicacion.Enabled = true;
            tbExistenciaApartado.Enabled = false;
            tbExisteciaActual.Enabled = false;
            tbStockMaximo.Enabled = true;
            tbTotalSalida.Enabled = false;
            tbValorExistencia.Enabled = false;
            tbUltimaCompra.Enabled = false;
            tbUltimaVenta.Enabled = false;
            tbUltimaCompraHora.Enabled = false;
            tbUltimaVentaHora.Enabled = false;
            tbCostoPromedio.Enabled = false;
            btnGuardar.Enabled = true;
        }
        private void validarCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (!tb.Name.Equals("tbUbicacion"))
                {
                    if (tb.Text.Length == 0)
                        proveedorErrores.SetError(tb, Errores.NO_VACIO);
                    else
                        proveedorErrores.SetError(tb, "");
                }
                else proveedorErrores.SetError(tb, "");
            }
        }
        private void tbExistenciaIni_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        private void tbUbicacion_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 47 || e.KeyChar == 45)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        private void tbStockMinimo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        private void tbStockMaximo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        void WFArticuloExistencia_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {

            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                if (shortcutGuardar)
                {
                    prepararActualizar();
                }
            }
        }

        private void llenarUnidades()
        {
            Result<UnidadDeMedida> res = iUnidad.consultarPorId(articulo.idUnidadCompra);
            if (res.isSuccess())
            {
                unidadCompra = res.getResult();
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA.Replace(":catalogo", "Unidad de compra"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            res = iUnidad.consultarPorId(articulo.idUnidadVenta);
            if (res.isSuccess())
            {
                unidadVenta = res.getResult();
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA.Replace(":catalogo", "Unidad de venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pintarExistencia(ArticulosExistencia existencia)
        {
            if (chkPreciosCompra.Checked)
            {
                existencia = RNArticuloExistencias.convertirACompra(existencia, articulo);
            }

            tbExistenciaIni.Text = Math.Round(existencia.existenciaIni, 2).ToString();
            tbExistenciaVen.Text = Math.Round(existencia.existenciaVenta, 2).ToString();
            tbStockMinimo.Text = Math.Round(existencia.stockMinimo, 2).ToString();
            tbTotalEntrada.Text = Math.Round(existencia.totalEntradas, 2).ToString();
            tbUbicacion.Text = existencia.ubicacion;
            tbExistenciaApartado.Text = Math.Round(existencia.existenciaApartado, 2).ToString();
            tbExisteciaActual.Text = Math.Round(existencia.existenciaActual, 2).ToString();
            tbStockMaximo.Text = Math.Round(existencia.stockMaximo, 2).ToString();
            tbTotalSalida.Text = Math.Round(existencia.totalSalidas, 2).ToString();
            tbValorExistencia.Text = Math.Round((existencia.existenciaActual * existencia.costoUltimo), 2).ToString();

            tbUltimaCompra.Text = existencia.fechaUltimaCompra == null ? "" : existencia.fechaUltimaCompra.Value.ToShortDateString();
            tbUltimaVenta.Text = existencia.fechaUltimaVenta == null ? "" : existencia.fechaUltimaVenta.Value.ToShortDateString();
            tbUltimaCompraHora.Text = existencia.fechaUltimaCompra == null ? "" : existencia.fechaUltimaCompra.Value.ToShortTimeString();
            tbUltimaVentaHora.Text = existencia.fechaUltimaVenta == null ? "" : existencia.fechaUltimaVenta.Value.ToShortTimeString();
            tbCostoPromedio.Text = existencia.costoPromedio.ToString();
            btnGuardar.Text = "Actualizar";
        }

        private void consultarExistencia(String checkName)
        {
            String[] substrings = checkName.Split('_');
            Result<ArticulosExistencia> result = iArticuloExistencia.ConsultarDatos(articulo.idArticulo, Convert.ToInt32(substrings[1]), sucursal);
            if (result.isSuccess())
            {
                existencia = result.getResult();
                pintarExistencia(existencia);
            }
            else
            {
                if (!result.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    limpiar();
                    MessageBox.Show(result.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    limpiar();
                    tbExistenciaIni.Text = "0.00";
                    tbExistenciaVen.Text = "0.00";
                    tbStockMinimo.Text = "0.00";
                    tbTotalEntrada.Text = "0.00";
                    tbUbicacion.Text = "--";
                    tbExistenciaApartado.Text = "0.00";
                    tbExisteciaActual.Text = "0.00";
                    tbStockMaximo.Text = "0.00";
                    tbTotalSalida.Text = "0.00";
                    tbValorExistencia.Text = "0.00";
                }
            }
        }

        private void limpiar()
        {
            tbExistenciaIni.Text = "";
            tbExistenciaVen.Text = "";
            tbStockMinimo.Text = "";
            tbTotalEntrada.Text = "";
            tbUbicacion.Text = "";
            tbExistenciaApartado.Text = "";
            tbExisteciaActual.Text = "";
            tbStockMaximo.Text = "";
            tbTotalSalida.Text = "";
            tbValorExistencia.Text = "";
            tbUltimaCompra.Text = "";
            tbUltimaVenta.Text = "";
            tbUltimaCompraHora.Text = "";
            tbUltimaVentaHora.Text = "";
            tbCostoPromedio.Text = "";
            btnGuardar.Text = "Guardar";
            editar = false;
        }
        private void buscarElementosExistenteAlmacen()
        {
            for (int x = 0; x < lchk.Length; x++)
            {
                if (lchk[x].Checked == true)
                {
                    String[] substrings = lchk[x].Name.Split('_');
                    Result<int> res = iArticuloExistencia.buscarElementosExistenteAlmacen(articulo.idArticulo, Convert.ToInt32(substrings[1]));
                    if (res.isSuccess())
                    {
                        if (res.getResult() != 0)
                        {
                            editar = true;
                        }
                        else
                        {
                            editar = false;
                        }
                    }
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Desea continuar?, este proceso puede tardar un poco", "Aceptar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 14)
                {
                    //string a= "EXECUTE spGuardarPreMADOpera '"+articulo.clave+"'";

                    Result<int> result = iArticulo.ActualizarExistencia(articulo.clave);

                    if (result.isSuccess())
                    {
                        MessageBox.Show("El proceso se realizo correctamente");
                    }
                    else
                    {
                        MessageBox.Show("Hubo un error al realizar el proceso");
                    }
                }
                else
                {
                    MessageBox.Show("Este proceso solo lo puede realizar Programación o el jefe de Auditoria");
                }

            }

        }
    }
}
