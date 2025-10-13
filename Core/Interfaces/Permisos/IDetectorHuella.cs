using Core.Auxiliares;
using Core.Modelos;
using DPUruNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Permisos
{
    public interface IDetectorHuella : IDisposable
    {
        EsquemaEstadoDetectorHuella obtenerEstadoDetector();
        Result<EsquemaEstadoDetectorHuella> intentarAbrir();
        void empezarEscuchar(bool _compararHuella);
        //void startListeningForIdentify();
        void detenerEscuchar();
        //void restartAndClear();
        //IResultScanner getResult();
        Fmd obtenerHuellaInscrita();
        event EventHandler<CapturaDedoArgsEvento> enCapturaInfoDedo;
    }

    public class CapturaDedoArgsEvento : EventArgs
    {
        public CapturaDedoArgsEvento() { }

        public EsquemaCapturaResultado Resultado { get; set; }

    }
}
