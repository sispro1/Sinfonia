using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camara
{
    public class CamaraMonitoreo
    {
        private FilterInfoCollection DispositivosDeVideo;
        private VideoCaptureDevice FuenteDeVideo = null;
        private static Bitmap imagen = null;

        public CamaraMonitoreo()
        {
        }

        public Boolean existeDispositivo()
        {
            DispositivosDeVideo = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (DispositivosDeVideo.Count == 0)
                return false;
            else
                return true;
        }

        public bool iniciar()
        {
            if (existeDispositivo())
            {
                FuenteDeVideo = new VideoCaptureDevice(DispositivosDeVideo[0].MonikerString);
                FuenteDeVideo.NewFrame += new NewFrameEventHandler(video_NuevoFrame);
                FuenteDeVideo.Start();
                return true;
            }

            return false;
        }

        private void video_NuevoFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap img = (Bitmap)eventArgs.Frame.Clone();
            imagen = img;
        }

        public byte[] capturar()
        {
            byte[] bytesImagen = null;
            try {
                if (imagen != null)
                {
                    using (MemoryStream memory = new MemoryStream())
                    {
                        imagen.Save(memory, ImageFormat.Jpeg);
                        bytesImagen = memory.ToArray();
                    }
                }
            }catch(Exception){
            }

            return bytesImagen;
        }

        public void detener()
        {
            if (!(FuenteDeVideo == null))
            {
                if (FuenteDeVideo.IsRunning)
                {
                    FuenteDeVideo.SignalToStop();
                    FuenteDeVideo = null;
                }
            }
        }
    }
}
