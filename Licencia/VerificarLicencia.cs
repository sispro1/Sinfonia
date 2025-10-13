using Core.Auxiliares;
using Core.Modelos;
using Licencia.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace Licencia
{
    public class VerificarLicencia
    {
        public static Result<bool> validarLicencia()
        {
            //crearLicencia();
            Result<bool> result;
            try
            {
                result = leerLicencia();
                if (!result.isSuccess())
                {
                    if (result.getError()._message.Equals(Errores.LICENCIA_INVALIDA))
                    {
                        result = descargarLicencia();
                        if (result.isSuccess())
                            result = leerLicencia();
                    }
                }
            }
            catch (Exception)
            {
                result = new Result<bool>(false, new Error(Errores.LICENCIA_INVALIDA, "ValidarLicencia"));
            }
            return result;
        }
        private static Result<bool> descargarLicencia()
        {
            Result<bool> result = new Result<bool>(true, null);

            ServicePointManager.MaxServicePointIdleTime = 1000;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string mac = obtenerMacAddress();

            string body = "mac=" + "54BF64317AFB";
            byte[] postBytes = Encoding.ASCII.GetBytes(body);
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/sinfonia/api/ValidateLicence.php");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;

            Stream requestStream = webRequest.GetRequestStream();
            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta));
            CodigoRespuesta cr = (CodigoRespuesta)js.ReadObject(responseDataStream);
            readerResponseDataStream.Close();
            webResponse.Close();

            if (cr.success)
            {
                if (!Directory.Exists(LicenciaConfig.DIRECTORIO_LICENCIA))
                    Directory.CreateDirectory(LicenciaConfig.DIRECTORIO_LICENCIA);

                File.WriteAllText(LicenciaConfig.DIRECTORIO_LICENCIA + LicenciaConfig.NOMBRE_LICENCIA, cr.message);
            }
            else
            {
                result = new Result<bool>(false, new Error(Errores.LICENCIA_INVALIDA, "ValidarLicencia"));
            }
            return result;
        }
        private static Result<bool> leerLicencia()
        {
            Result<bool> result = new Result<bool>(true, null);
            string rutaLicencia = LicenciaConfig.DIRECTORIO_LICENCIA + LicenciaConfig.NOMBRE_LICENCIA;

            if (System.IO.File.Exists(rutaLicencia))
            {
                string licencia = System.IO.File.ReadAllText(rutaLicencia);

                byte[] llave = Encoding.ASCII.GetBytes(LicenciaConfig.LLAVE_CODIFICACION);
                byte[] vector = Encoding.ASCII.GetBytes(LicenciaConfig.VECTOR_CODIFICACION);
                uint validityDays = LicenciaConfig.DIAS_VALIDOS;

                Security.MachineKeyGenerator keyGenerator = new Security.MachineKeyGenerator(validityDays, vector, llave);
                MachineSignature machineInfo = keyGenerator.Decriptar(licencia);

                string mac = obtenerMacAddress();
                if (!mac.Equals(string.Empty))
                {
                    if (mac.Equals(machineInfo.MachineInfo.ToString()))
                    {
                        if (machineInfo.ExpirationDate < DateTime.Now)
                        {
                            if (machineInfo.ExpirationDate < DateTime.Now.AddDays(15))
                            {
                                DateTime s = machineInfo.ExpirationDate.Date.AddDays(15);
                                int diasRestantes = machineInfo.ExpirationDate.AddDays(15).Subtract(DateTime.Now.Date).Days;
                                result = new Result<bool>(true, new Error(Errores.LICENCIA_DIAS_RESTANTES.Replace(":dias", diasRestantes.ToString()), "ValidarLicencia"));
                            }
                        }
                    }
                    else
                    {
                        result = new Result<bool>(false, new Error(Errores.LICENCIA_INVALIDA, "ValidarLicencia"));
                    }
                }
                else
                {
                    result = new Result<bool>(false, new Error(Errores.LICENCIA_INVALIDA, "ValidarLicencia"));
                }
            }
            else
            {
                result = new Result<bool>(false, new Error(Errores.LICENCIA_INVALIDA, "ValidarLicencia"));
            }
            return result;
        }

        private static void crearLicencia()
        {
            Security.MachineInfo m = new Security.MachineInfo("54BF64317AFB");

            byte[] llave = Encoding.ASCII.GetBytes(LicenciaConfig.LLAVE_CODIFICACION);
            byte[] vector = Encoding.ASCII.GetBytes(LicenciaConfig.VECTOR_CODIFICACION);
            uint validityDays = LicenciaConfig.DIAS_VALIDOS;

            Security.MachineKeyGenerator keyGenerator = new Security.MachineKeyGenerator(validityDays, vector, llave);

            string result = keyGenerator.GeneraFirmaDeMachineSignature(m);

            //System.IO.File.WriteAllText(LicenciaConfig.RUTA_LICENCIA, result);
        }
        public static string obtenerMacAddress()
        {
            string mac = string.Empty;
            string pathFile = @"C:\Sinfonia\config_pv.snf";
            int filaDispositivoMAC = 5;

            if (System.IO.File.Exists(pathFile))
            {
                string[] lineas = System.IO.File.ReadAllLines(pathFile);
                string dispositivoMAC = lineas[filaDispositivoMAC];

                if (dispositivoMAC.ToUpper().Equals("ETHERNET"))
                {
                    foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                    {
                        if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)// && nic.OperationalStatus == OperationalStatus.Up)
                            mac = nic.GetPhysicalAddress().ToString();
                    }
                }
                else if (dispositivoMAC.ToUpper().Equals("WIFI"))
                {
                    foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                    {
                        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && nic.OperationalStatus == OperationalStatus.Up)
                            mac = nic.GetPhysicalAddress().ToString();
                    }
                }
            }
            return mac;
        }
    }
}
