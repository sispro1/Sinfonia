using Core.Interfaces.ServiciosSQL;
using Core.Modelos;
using Repositorio.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsForms.Auxiliares
{
    public class CreadorJobDesapartado
    {
        public static bool crearJobDesapartadoSiNoExiste(IJobDesapartado iJob) {
            if (ValidadorArchivoConf.validarArchivoConf())
            {
                string file = ValidadorArchivoConf.obtenerRutaArchivoConf();

                string[] lines = System.IO.File.ReadAllLines(file);

                string nombreBD = lines[1];
                string usuarioBD = lines[2];
                string nombreJob = "job_desapartado_" + nombreBD;

                Result<bool> res = iJob.crearJobSiNoExiste(nombreJob, usuarioBD, nombreBD);
                return res.isSuccess();
            }
            else {
                return false;
            }
        }
    }
}
