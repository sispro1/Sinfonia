using Core.Auxiliares;
using Core.Interfaces.Permisos;
using Core.Modelos;
using DPUruNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.Auxiliares
{
    public class DetectorHuella : IDetectorHuella
    {
        private const int SINGLE_DEVICE = 0;
        private EsquemaEstadoDetectorHuella estadoDetector = EsquemaEstadoDetectorHuella.SIN_DETECTOR;
        private Reader cr;
        private object objectLock = new Object();
        private int cuentaDedos = 1;

        //private Dictionary<int, Fmd> _EnrollmentFingers;

        private List<Fmd> preenrollmentFmds;
        private bool compararHuella;
        private Fmd inscripcionDedo;
        private DataResult<Fmd> soloHuellaFMD;

        //private int DEDO_INDICE = 0;

        public DetectorHuella()
        {
            estadoDetector = EsquemaEstadoDetectorHuella.SIN_DETECTOR;
            cr = null;
            //_ImageWriter = imageWriter;
            //_EnrollmentFingers = new Dictionary<int, Fmd>();
        }

        public EsquemaEstadoDetectorHuella obtenerEstadoDetector()
        {
            return estadoDetector;
        }

        public Result<EsquemaEstadoDetectorHuella> intentarAbrir()
        {
            try
            {
                if (this.cr == null)
                    obtenerLector();

                if (this.cr != null)
                {
                    Constants.ResultCode result = Constants.ResultCode.DP_DEVICE_FAILURE;

                    // Open reader
                    result = this.cr.Open(Constants.CapturePriority.DP_PRIORITY_COOPERATIVE);

                    if (result == Constants.ResultCode.DP_SUCCESS)
                        return new Result<EsquemaEstadoDetectorHuella>(EsquemaEstadoDetectorHuella.CONECTADO, null);

                    this.Dispose();
                    return new Result<EsquemaEstadoDetectorHuella>(EsquemaEstadoDetectorHuella.ERROR, new Error(Errores.DETECTOR_ERROR, "intentarAbrir"));

                }
            }
            catch (Exception)
            {
                return new Result<EsquemaEstadoDetectorHuella>(EsquemaEstadoDetectorHuella.ERROR, new Error(Errores.DETECTOR_ERROR, "intentarAbrir"));
            }

            return new Result<EsquemaEstadoDetectorHuella>(EsquemaEstadoDetectorHuella.SIN_DETECTOR, new Error(Errores.SIN_DETECTOR, "intentarAbrir"));
        }

        private void obtenerLector()
        {
            ReaderCollection _readers = ReaderCollection.GetReaders();

            if (_readers.FirstOrDefault() != null && _readers.Count > 0)
            {
                this.cr = _readers[SINGLE_DEVICE];
                this.estadoDetector = EsquemaEstadoDetectorHuella.CONECTADO;
            }
        }

        public void empezarEscuchar(bool _compararHuella)
        {
            if (this.cr == null)
                throw new Exception("Error el dispositivo debe estar conectado y se debe ejecutar 'tryOpen'");

            try
            {
                obtenerEstadoDetectorActual();
            }
            catch (Exception ex)
            {
                var message = String.Format("El dispositivo no se encuentra en un estado óptimo para capturar huellas su current status es {0} ", this.cr.GetStatus());
                this.Dispose();
                this.estadoDetector = EsquemaEstadoDetectorHuella.ERROR;
                throw new Exception(message, ex);
            }

            this.compararHuella = _compararHuella;

            this.cr.On_Captured += new Reader.CaptureCallback(huellaCapturada);
            this.cr.CaptureAsync(Constants.Formats.Fid.ANSI, Constants.CaptureProcessing.DP_IMG_PROC_DEFAULT, this.cr.Capabilities.Resolutions[0]);

            preenrollmentFmds = new List<Fmd>();
        }

        private void huellaCapturada(CaptureResult infoCapturada)
        {
            if (!revisarCaptura(infoCapturada))
            {
                EventHandler<CapturaDedoArgsEvento> handler = CapturaDedo;
                CapturaDedoArgsEvento eventArgs = new CapturaDedoArgsEvento();
                eventArgs.Resultado = EsquemaCapturaResultado.ERROR;

                if (handler != null)
                {
                    handler(this, eventArgs);
                    return;
                }
            }

            if (this.compararHuella)
                capturaParaComparar(infoCapturada);
            else
                inscribirCaptura(infoCapturada);
            
            this.cuentaDedos++;
        }

        private void capturaParaComparar(CaptureResult infoCapturada)
        {
            soloHuellaFMD = FeatureExtraction.CreateFmdFromFid(infoCapturada.Data, Constants.Formats.Fmd.ANSI);

            EventHandler<CapturaDedoArgsEvento> handler = CapturaDedo;
            CapturaDedoArgsEvento eventArgs = new CapturaDedoArgsEvento();
            eventArgs.Resultado = EsquemaCapturaResultado.SUCCESS;

            if (handler != null)
            {
                handler(this, eventArgs);
                return;
            }
        }

        private void inscribirCaptura(CaptureResult infoCapturada)
        {
            DataResult<Fmd> resultConversion = FeatureExtraction.CreateFmdFromFid(infoCapturada.Data, Constants.Formats.Fmd.ANSI);

            if (resultConversion.ResultCode != Constants.ResultCode.DP_SUCCESS)
            {
                EventHandler<CapturaDedoArgsEvento> handler = CapturaDedo;
                CapturaDedoArgsEvento eventArgs = new CapturaDedoArgsEvento();
                eventArgs.Resultado = EsquemaCapturaResultado.ERROR;

                if (handler != null)
                {
                    handler(this, eventArgs);
                    return;
                }
            }

            if (resultConversion.ResultCode == Constants.ResultCode.DP_SUCCESS)
            {
                preenrollmentFmds.Add(resultConversion.Data);

                EventHandler<CapturaDedoArgsEvento> handler = CapturaDedo;
                CapturaDedoArgsEvento eventArgs = new CapturaDedoArgsEvento();
                eventArgs.Resultado = EsquemaCapturaResultado.SUCCESS;

                if (this.cuentaDedos == 4)
                {
                    var error = string.Empty;

                    DataResult<Fmd> resultEnrollment = DPUruNet.Enrollment.CreateEnrollmentFmd(Constants.Formats.Fmd.ANSI, preenrollmentFmds);

                    if (resultEnrollment.ResultCode == Constants.ResultCode.DP_SUCCESS)
                        inscripcionDedo = resultEnrollment.Data;
                    else if (resultEnrollment.ResultCode == Constants.ResultCode.DP_ENROLLMENT_INVALID_SET)
                        eventArgs.Resultado = EsquemaCapturaResultado.ERROR;

                    preenrollmentFmds.Clear();
                }

                if (handler != null)
                {
                    handler(this, eventArgs);
                    return;
                }
            }
        }

        private bool revisarCaptura(CaptureResult infoCapturada)
        {
            if (infoCapturada.Data == null)
            {
                //if (infoCapturada.ResultCode != Constants.ResultCode.DP_SUCCESS)
                //    throw new Exception(infoCapturada.ResultCode.ToString());

                //// Send message if quality shows fake finger
                //if ((infoCapturada.Quality != Constants.CaptureQuality.DP_QUALITY_CANCELED))
                //    throw new Exception("Quality - " + infoCapturada.Quality);

                return false;
            }

            return true;
        }

        private void obtenerEstadoDetectorActual()
        {
            Constants.ResultCode result = this.cr.GetStatus();

            if ((result != Constants.ResultCode.DP_SUCCESS))
                throw new Exception("" + result);

            if ((this.cr.Status.Status == Constants.ReaderStatuses.DP_STATUS_BUSY))
                System.Threading.Thread.Sleep(50);
            else if ((this.cr.Status.Status == Constants.ReaderStatuses.DP_STATUS_NEED_CALIBRATION))
                this.cr.Calibrate();
            else if ((this.cr.Status.Status != Constants.ReaderStatuses.DP_STATUS_READY))
                throw new Exception("Reader Status - " + this.cr.Status.Status);
        }

        public void detenerEscuchar()
        {
            if (this.cr == null)
                return;

            this.cr.On_Captured -= huellaCapturada;
            this.cr.CancelCapture();
        }

        public void Dispose()
        {
            if (this.cr != null)
                this.cr.Dispose();
        }

        private event EventHandler<CapturaDedoArgsEvento> CapturaDedo;

        event EventHandler<CapturaDedoArgsEvento> IDetectorHuella.enCapturaInfoDedo
        {
            add
            {
                lock (objectLock)
                {
                    CapturaDedo += value;
                }
            }

            remove
            {
                lock (objectLock)
                {
                    CapturaDedo -= value;
                }
            }
        }

        public Fmd obtenerHuellaInscrita()
        {
            if(compararHuella)
                return soloHuellaFMD.Data;
            else
                return inscripcionDedo;
        }
    }
}
