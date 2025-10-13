using Core.Interfaces.Configuraciones;
using Core.Interfaces.Promocion;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorGaleriaPromociones
    {
        IPromocion iPromocion;
        PictureBox pbGaleriaPromociones;
        IVariablesConfiguracion iVarConfig;
        List<Image> lstImagenPromocion = new List<Image>();
        List<int> lstIDsGaleriaPromociones = new List<int>();
        public ControladorGaleriaPromociones(IPromocion _iPromocion, PictureBox _pbGaleriaPromociones, IVariablesConfiguracion _iVarConfig)
        {
            this.iPromocion = _iPromocion;
            this.pbGaleriaPromociones = _pbGaleriaPromociones;
            this.iVarConfig = _iVarConfig;
        }
        /// <summary>
        /// Iniciar carrusel de imágenes de promociones.
        /// Si no hay promociones que mostrar, se carga imagen default.
        /// </summary>
        public void comenzarGaleriaPromocion()
        {
            //Se obtiene lista de IDs
            Result<List<int>> res = iPromocion.consultarIDsGaleriaPromocion();
            //Se verifica que no haya error
            if (res.isSuccess())
            {
                lstIDsGaleriaPromociones = res.getResult();
                //Cargar imágenes asincronamente
                Thread hiloCargarImagenes = new Thread(new ThreadStart(cargarImagenesGaleriaPromocion));
                hiloCargarImagenes.Start();
                //Mostrar galería de imágenes 
                iniciarGaleria();
            }
            else
            {
                Result<VariableConfiguracion> resVC = iVarConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "URL_PROMO_DEFAULT");
                if (resVC.isSuccess())
                {

                    string urlImagen = resVC.getResult().valor;
                    if (File.Exists(urlImagen))
                    {
                        string extension = Path.GetExtension(urlImagen).ToUpper();
                        if (extension.Equals(".JPEG") || extension.Equals(".JPG") || extension.Equals(".GIF") || extension.Equals(".PNG") || extension.Equals(".BMP"))
                            try
                            {
                                pbGaleriaPromociones.Image = Image.FromFile(urlImagen); 
                            }
                                
                            catch (Exception) {}
                     }
                }
                else
                {
                    MessageBox.Show(resVC.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// Cargar imágenes que se mostrarán en el carrusel.
        /// </summary>
        private void cargarImagenesGaleriaPromocion()
        {
            //Variables para obtener imágenes
            Result<DataTable> resImagen;
            DataTable dtImagen;
            MemoryStream msImagen;
            //Reccorer lista de IDs para obtener cada imagen
            foreach (int id in lstIDsGaleriaPromociones)
            {
                //Llamada al método para obtener imagen por ID
                resImagen = iPromocion.imagenPromocion(id);
                //Se verifica que no haya error
                if (resImagen.isSuccess())
                {
                    //Se obtiene el resultado del método
                    dtImagen = resImagen.getResult();
                    //Se verifica que haya imagen
                    if (dtImagen.Rows.Count > 0)
                    {
                        // Se crea un MemoryStream para posteriormente crear la imagen
                        msImagen = new MemoryStream((byte[])dtImagen.Rows[0]["imagen"]);
                        // Se utiliza ms para extraer la imagen y guardarla en la lista de imagenés
                        lstImagenPromocion.Add(Image.FromStream(msImagen));
                    }
                }
                else
                    MessageBox.Show("Error al cargar Galería de Promociones.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Comenzar a mostrar las imágenes en el carrusel.
        /// </summary>
        private void iniciarGaleria()
        {
            //Índice para recorrer imágenes
            int indice = 0;
            //Intervalo de tiempo que se mostrara cada imagen
            int intervalo = obtenerIntervalo();
            while (true)
            {
                if (lstImagenPromocion.Count > 0)
                {
                    //Se muestra la imagen
                    pbGaleriaPromociones.Image = lstImagenPromocion[indice];
                    //Se detiene el hilo para que se muestre la imagen varios segundos
                    Thread.Sleep(TimeSpan.FromSeconds(intervalo));
                    //Verificamos si ya se recorrió toda la lista para regresar a la primer imagen
                    if (indice == lstIDsGaleriaPromociones.Count - 1)
                        indice = 0;
                    else
                        indice++;
                }
            }
        }
        /// <summary>
        /// Se obtienen los segundos que se mostrará cada imagen.
        /// </summary>
        /// <returns>Valor en segundos.</returns>
        private int obtenerIntervalo()
        {
            int intervalo = 5;
            Result<VariableConfiguracion> res = iVarConfig.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "SEG_PROMOCION");
            if (res.isSuccess())
            {
                VariableConfiguracion varConfig = res.getResult();
                intervalo = Convert.ToInt32(varConfig.valor);
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return intervalo;
        }
    }
}
