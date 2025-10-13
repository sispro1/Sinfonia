using Core.Auxiliares;
using Core.Modelos;
using Repositorio.Articulo;
using Repositorio.Busquedas;
using Repositorio.Catalogo;
using Repositorio.Configuraciones;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Catalogo;
using WindowsForms.MovimientosAlmacen;
using WindowsForms.PuntoDeVenta;
using Repositorio.PuntoDeVenta;
using Repositorio.MovimientosCaja;
using Repositorio.Foliador;
using Recargas.Servicios;
using Recargas.Modelos;
using System.Xml.Linq;
using System.Threading;
using WindowsForms.CierreBase;
using Core.Interfaces.Facturas;
using Facturas;
using Repositorio.Facturas;
//using AForge.Video.DirectShow;
//using AForge.Video;
using System.Drawing.Imaging;
using System.IO;
using System.Data.SqlClient;
using Camara;
//using AForge.Video.VFW;
//using AForge.Video.FFMPEG;

namespace WindowsForms
{
    public partial class Form1 : Form
    {
        private bool ExistenDispositivos = false;
        //private FilterInfoCollection DispositivosDeVideo;
        //private VideoCaptureDevice FuenteDeVideo = null;
        private static System.Timers.Timer aTimer;
        private static Bitmap imagen = null;
        //private AVIWriter AVIwriter = new AVIWriter();
        //private VideoFileWriter FileWriter = new VideoFileWriter();
        private bool record = false;
        //private VideoCaptureDeviceForm captureDevice;
        private CamaraMonitoreo c;

        public Form1()
        {
            InitializeComponent();
        }

        #region WebCam
        public void CargarDispositivos()
        {
            //for (int i = 0; i < DispositivosDeVideo.Count; i++)
            //    dispositivos.Items.Add(DispositivosDeVideo[i].Name.ToString());
            //dispositivos.Text = dispositivos.Items[0].ToString();
        }

        public void BuscarDispositivos()
        {
            //DispositivosDeVideo = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            //if (DispositivosDeVideo.Count == 0)
            //    ExistenDispositivos = false;
            //else
            //{
            //    ExistenDispositivos = true;
            //    CargarDispositivos();
            //    iniciar.Enabled = true;
            //}
        }

        public void TerminarFuenteDeVideo()
        {
            //if (!(FuenteDeVideo == null))
            //    if (FuenteDeVideo.IsRunning)
            //    {
            //        FuenteDeVideo.SignalToStop();
            //        FuenteDeVideo = null;
            //    }
        }

        //private void video_NuevoFrame(object sender, NewFrameEventArgs eventArgs)
        //{
        //    Bitmap img = (Bitmap)eventArgs.Frame.Clone();
        //    webcam.Image = img;
        //    imagen = img;

        //    if (record)
        //    {
        //        //AVIwriter.Quality = 0;
        //        //AVIwriter.AddFrame((Bitmap)eventArgs.Frame.Clone());
        //        FileWriter.WriteVideoFrame((Bitmap)eventArgs.Frame.Clone());
        //    }
        //}
        #endregion

        private void iniciar_Click(object sender, EventArgs e)
        {
            if (c.existeDispositivo())
                c.iniciar();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //BuscarDispositivos();
            //captureDevice = new VideoCaptureDeviceForm();
            c = new CamaraMonitoreo();
        }

        private void OnTimedEvent(object sender, System.Timers.ElapsedEventArgs e)
        {
            Thread t = new Thread(new ThreadStart(ThreadProc));
            t.Start();
            //ThreadProc(imagen);
        }

        public static void ThreadProc()
        {
            try
            {
                if (imagen != null)
                {
                    ////Save First
                    //Bitmap varBmp = (Bitmap)imagen.Clone();
                    //Bitmap newBitmap = new Bitmap(varBmp);
                    //varBmp.Save(@"C:\a.png", ImageFormat.Png);
                    ////Now Dispose to free the memory
                    //varBmp.Dispose();
                    //varBmp = null;

                    //webcam.Image.Save(@"C:\a.png", ImageFormat.Png);
                    string fecha = DateTime.Now.Ticks.ToString();
                    string outputFileName = string.Format(@"C:\Temp\{0}.png", fecha);
                    using (MemoryStream memory = new MemoryStream())
                    {
                        imagen.Save(memory, ImageFormat.Jpeg);
                        byte[] bytes = memory.ToArray();
                        //bool ok = false;

                        using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                        {
                            sqlConn.Open();
                            using (SqlCommand sqlCmd = new SqlCommand("spGuardarFoto", sqlConn))
                            {
                                sqlCmd.CommandType = CommandType.StoredProcedure;
                                sqlCmd.Parameters.AddWithValue("@imagen", bytes);
                                int filasAfectadas = sqlCmd.ExecuteNonQuery();
                                if (filasAfectadas > 0)
                                    Console.WriteLine(string.Format("OK - {0}", outputFileName));
                                else
                                    Console.WriteLine(string.Format("Fallo - {0}", outputFileName));
                            }
                        }

                        //using (FileStream fs = new FileStream(outputFileName, FileMode.Create, FileAccess.ReadWrite))
                        //{
                        //    webcam.Image.Save(memory, ImageFormat.Jpeg);
                        //    byte[] bytes = memory.ToArray();
                        //    fs.Write(bytes, 0, bytes.Length);
                        //}
                    }
                }
                else
                { MessageBox.Show("null exception"); }
            }
            catch (Exception) {}
        }

        private void detener_Click(object sender, EventArgs e)
        {
            c.detener();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           /* var i = c.capturar();
            if (i != null)
            {
                using (MemoryStream ms = new MemoryStream(i))
                {
                    imagenRecreada.Image = Image.FromStream(ms);
                }
            }*/
            //using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            //{
            //    sqlConn.Open();
            //    using (SqlCommand sqlCmd = new SqlCommand("spObtenerPrimerFoto", sqlConn))
            //    {
            //        sqlCmd.CommandType = CommandType.StoredProcedure;
            //        using (SqlDataReader sqlDR = sqlCmd.ExecuteReader())
            //        {
            //            if (sqlDR.Read())
            //            {
            //                byte[] foto = (byte[])sqlDR["foto"];
            //                using (MemoryStream ms = new MemoryStream(foto))
            //                {
            //                    imagenRecreada.Image = Image.FromStream(ms);
            //                }
            //            }
            //        }
            //    }
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            aTimer = new System.Timers.Timer(3000);
            // Hook up the Elapsed event for the timer. 
            aTimer.Elapsed += OnTimedEvent;
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
        }

        private void Grabar_Click(object sender, EventArgs e)
        {
            //SaveFileDialog saveAvi = new SaveFileDialog();
            //saveAvi.Filter = "Avi Files (*.avi)|*.avi";
            //if (saveAvi.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //{
            //    int h = captureDevice.VideoDevice.VideoResolution.FrameSize.Height;
            //    int w = captureDevice.VideoDevice.VideoResolution.FrameSize.Width;
            //    //AVIwriter.FrameRate = 15;
            //    //AVIwriter.Open(saveAvi.FileName, w, h);
            //    FileWriter.Open(saveAvi.FileName, w, h, 25, VideoCodec.Default, 5000000);
            //    record = true;
            //}
        }

        private void stopRecording_Click(object sender, EventArgs e)
        {
            //record = false;
            //FileWriter.Close();
        }
    }
}