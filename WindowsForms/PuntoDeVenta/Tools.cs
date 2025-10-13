using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Globalization;
using System.Diagnostics;

namespace WindowsForms.PuntoDeVenta
{
    public static class Tools
    {
        public static bool isAmount(KeyPressEventArgs e, string texto)
        {
            bool IsDec = false;
            int nroDec = 0;

            try
            {
                if (e.KeyChar == 8) { return false; }
                //if (e.KeyChar == 46) { return false; } // .

                for (int i = 0; i < texto.Length; i++)
                {
                    if (texto[i] == '.') { IsDec = true; }
                    if (IsDec && nroDec++ >= 2) { return true; }
                }

                if (e.KeyChar >= 48 && e.KeyChar <= 57)
                {
                    return false;
                }
                else if (e.KeyChar == 46)
                {
                    if (IsDec) { return true; }
                    else { return false; }
                }
                else { return true; }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
                throw;
            }
        }

        public static bool isNumeric(KeyPressEventArgs e, string texto)
        {
            try
            {
                if (e.KeyChar == 8)
                {
                    return false;
                }

                if (e.KeyChar >= 48 && e.KeyChar <= 57)
                {
                    return false;
                }
                else { return true; }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
                throw;
            }
        }

        public static string getDataXML(string strData, string strXMLaux)
        {
            string strStartTag = "";
            string strEndTag = "";
            string getDataXML = "";
            strStartTag = "<" + strData + ">";
            strEndTag = "</" + strData + ">";

            try
            {
                if ((strXMLaux.IndexOf(strEndTag) - ((strXMLaux.IndexOf(strStartTag)) + (strStartTag.Length)) > 0))
                {
                    getDataXML = strXMLaux.Substring((strXMLaux.IndexOf(strStartTag) + strStartTag.Length), (strXMLaux.IndexOf(strEndTag)) - ((strXMLaux.IndexOf(strStartTag)) + (strStartTag.Length)));
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            return getDataXML;
        }

        public static string TresDesEncrypt(String Text, String key)
        {
            try
            {
                byte[] bResult = new byte[] { };
                byte[] bText = new byte[] { };
                byte[] bKey = new byte[] { };
                String strResult = "";
                Text = ConvertStringToHex(Text);
                key = ConvertStringToHex(key);
                bText = StringToByteArray(Text);
                bKey = StringToByteArray(key);
                bResult = TripleDesEncryptOneBlock(bText, bKey);
                Int32 ii;

                strResult = "";
                ii = 0;
                foreach (Byte tmp in bResult)
                {
                    strResult += tmp.ToString("X2");
                    ii++;
                    if ((ii % 4) == 0)
                        strResult += "";
                }
                return strResult;
            }
            catch
            {
                return "";
            }
        }

        public static string TresDesDescrypt(String Text, String key)
        {
            try
            {
                byte[] bResult = new byte[] { };
                byte[] bText = new byte[] { };
                byte[] bKey = new byte[] { };
                String strResult = "";
                key = ConvertStringToHex(key);
                bText = StringToByteArray(Text);
                bKey = StringToByteArray(key);
                bResult = TripleDesDecryptBlock(bText, bKey);
                Int32 ii;

                strResult = "";
                ii = 0;
                foreach (Byte tmp in bResult)
                {
                    strResult += tmp.ToString("X2");
                    ii++;
                    if ((ii % 4) == 0)
                        strResult += "";
                }
                return ConvertHexToString(strResult);
            }
            catch
            {
                return "";
            }
        }

        private static byte[] TripleDesEncryptOneBlock(byte[] plainText, byte[] key)
        {
            // Create a new 3DES key.
            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();

            // Set the KeySize = 192 for 168-bit DES encryption.
            // The msb of each byte is a parity bit, so the key length is actually 168 bits.

            des.KeySize = 192;
            des.Key = key;
            des.Mode = CipherMode.ECB;
            des.Padding = PaddingMode.PKCS7;
            des.BlockSize = 64;
            des.FeedbackSize = 64;

            ICryptoTransform ic = des.CreateEncryptor();

            byte[] enc = ic.TransformFinalBlock(plainText, 0, plainText.Length);

            return enc;
        }

        private static byte[] TripleDesDecryptBlock(byte[] plainText, byte[] key)
        {
            // Create a new 3DES key.
            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();

            // Set the KeySize = 192 for 168-bit DES encryption.
            // The msb of each byte is a parity bit, so the key length is actually 168 bits.
            des.KeySize = 192;
            des.Key = key;
            des.Mode = CipherMode.ECB;
            des.Padding = PaddingMode.None;
            des.BlockSize = 64;
            des.FeedbackSize = 64;

            ICryptoTransform ic = des.CreateDecryptor();

            byte[] dec = ic.TransformFinalBlock(plainText, 0, plainText.Length);

            return dec;
        }

        private static string ConvertStringToHex(string asciiString)
        {
            string hex = "";
            foreach (char c in asciiString)
            {
                int tmp = c;
                hex += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
            }
            return hex;
        }

        private static string ConvertHexToString(string HexValue)
        {
            string StrValue = "";
            while (HexValue.Length > 0)
            {
                StrValue += System.Convert.ToChar(System.Convert.ToUInt32(HexValue.Substring(0, 2), 16)).ToString();
                HexValue = HexValue.Substring(2, HexValue.Length - 2);
            }
            return StrValue;
        }

        private static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        public static string FormatoNumero(string value)
        {
            if (value.Equals(""))
                return "0.00";

            double valor;
            double.TryParse(value, out valor);
            return String.Format(CultureInfo.InvariantCulture, "{0:0.00}", valor);
        }

        public static string acentoOnString(string value, bool mayusculas = false)
        {
            if (!mayusculas)
            {
                value = value.Replace("aaa", "á");
                value = value.Replace("eee", "é");
                value = value.Replace("iii", "í");
                value = value.Replace("ooo", "ó");
                value = value.Replace("uuu", "ú");
                value = value.Replace("nnn", "ñ");
            }
            else
            {
                value = value.Replace("AAA", "Á");
                value = value.Replace("EEE", "É");
                value = value.Replace("III", "Í");
                value = value.Replace("OOO", "Ó");
                value = value.Replace("UUU", "Ú");
                value = value.Replace("NNN", "Ñ");

            }

            return value;
        }

        public static bool ImprimeHTML(string text)
        {
            bool creado = false;


            try
            {
                string fileName;
                string ruta;
                string sourceFile;
                
                ruta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                fileName = "voucher.hta";
                sourceFile = System.IO.Path.Combine(ruta, fileName);
                System.IO.File.WriteAllText(sourceFile, text);

                if (System.IO.File.Exists(sourceFile))
                {
                    Process.Start(sourceFile);
                }
                else
                {
                    MessageBox.Show("Archivo no encontrado - " + sourceFile);
                }

                creado = true;
            }
            catch
            {
                creado = false;
            }


            return creado;

        }


        internal static string FormatoMonedaCashback(String amount)
        {
            TextBox importe = new TextBox();
            double valor = 0;

            importe.Text = amount;

            if (importe.Text.Contains('.'))
            {
                importe.Text = importe.Text.Split('.')[0];
            }

            if (double.TryParse(importe.Text, out valor))
            {
                int aux = 0;
                if (int.TryParse(importe.Text, out aux))
                {
                    if (aux > 0)
                    {
                        importe.Text = aux + ".00";
                    }
                    else
                    {
                        importe.Text = "0.00";
                    }
                }
                else
                {
                    if (valor <= 0)
                    {
                        importe.Text = "0.00";
                    }
                    else
                    {
                        string x1 = valor.ToString();
                        double valor1 = 0;
                        if (x1.Contains("."))
                        {
                            string axu1 = x1.Substring((x1.IndexOf(".") + 1));
                            string axu2 = string.Empty;
                            if (axu1.Length == 0)
                            {
                                axu2 = x1 + "00";
                            }
                            else if (axu1.Length == 1)
                            {
                                axu2 = x1 + "0";
                            }
                            else
                            {
                                axu2 = x1.Substring(0, x1.IndexOf(".")) + "." + axu1.Substring(0, 2);
                            }
                            valor1 = Convert.ToDouble(axu2);
                        }

                        else
                            valor1 = Convert.ToDouble(x1);

                        // double valor1 = Math.Round(valor, 2);
                        importe.Text = valor1.ToString();
                        if (importe.Text.Contains(".00"))
                        {
                            importe.Text = importe.Text + ".00";
                        }
                    }

                }
            }
            else
            {
                importe.Text = "0.00";
            }

            if (!importe.Text.Contains("."))
            {
                importe.Text += ".00";
            }
            else
            {
                int indice = importe.Text.IndexOf('.');
                string cadena = importe.Text.Substring(indice + 1);
                importe.Text += (cadena.Length < 2) ? "0" : "";
            }

            if (importe.Text == "0.00")
            {
                importe.Text = "";
            }

            double.TryParse(importe.Text, out valor);
            importe.Text = valor.ToString("N0");
            return importe.Text;
        }

        public static bool GuardaArchivo(string text)
        {
            bool creado = false;


            try
            {
                string fileName;
                string ruta;
                string sourceFile;
                //ruta = Environment.CurrentDirectory;
                ruta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                fileName = "voucher.hta";
                sourceFile = System.IO.Path.Combine(ruta, fileName);
                System.IO.File.WriteAllText(sourceFile, text);

                if (System.IO.File.Exists(sourceFile))
                {
                    Process.Start(sourceFile);
                }
                else
                {
                    MessageBox.Show("Archivo no encontrado - " + sourceFile);
                }

                creado = true;
            }
            catch
            {
                creado = false;
            }


            return creado;

        }


    }
}
