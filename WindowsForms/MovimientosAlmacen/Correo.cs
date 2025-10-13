using System;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace WindowsForms.MovimientosAlmacen
{
   public  class Correo
    {
        //private string cor  = "facturacion@abarrotescasavargas.mx";
        //private string nom  = "Facturación Casa Vargas";
        //private string pwd  = "f@ctur@s.acv.10";
        //private string smtp = "abarrotescasavargas.mx";
        //private int port    = 587;

        //private string cor = "facturacion@casavargas.com.mx";
        //private string nom = "Facturación Casa Vargas";
        //private string pwd = "A&fact_1708@";
        //private string smtpa = "secure.emailsrvr.com";
        //private int port = 587;

        private string cor = "facturacion@abarrotescasavargas.mx";
        private string nom = "Facturación Casa Vargas";
        //private string pwd = "A&fact_1708@";
        private string pwd = "*bs783=CK9c!";
        private string smtpa = "in-v3.mailjet.com";
        private int port = 587;


        private string pdf;
        private string xml;
        private string correo;
        static Exception Exception = null;

        private string origen;
        private string usuario;
        private string sucursal;
        private string mensaje;
        private string sku;
        private string folioFiscal;
        private string error;

        public Correo(string pdf, string xml, string correo)
        {
            this.pdf    = pdf;
            this.xml    = xml;
            this.correo = correo;
        }


        public Correo( string correo,string Sucursal,String UUID,string msjError)
        {

            this.correo = correo;
            this.sucursal = Sucursal;
            this.folioFiscal = UUID;
            this.error = msjError; 
        }

        public Correo()
        {
            this.pdf = pdf;
            this.xml = xml;
            this.correo = correo;
        }

        public Correo(string _usuario,string _origen,string _mensaje, int a_)
        {
            this.usuario = _usuario;
            this.origen = _origen;
            this.mensaje=_mensaje;
        }

        //public void enviar()
        //{
        //    try
        //    {
        //        MailMessage mail      = new MailMessage();
        //        Attachment addPdf     = new Attachment(pdf);
        //        Attachment addXml     = new Attachment(xml);
        //        SmtpClient smtpServer = new SmtpClient(smtp);

        //        mail.From    = new MailAddress(cor, nom);
        //        mail.Subject = "Factura";
        //        mail.Body    = "";

        //        mail.To.Add(correo);
        //        mail.Attachments.Add(addPdf);
        //        mail.Attachments.Add(addXml);

        //        smtpServer.Port        = port;
        //        smtpServer.Credentials = new System.Net.NetworkCredential(cor, pwd);
        //        smtpServer.EnableSsl   = false;  

        //        smtpServer.Send(mail);
        //    }
        //    catch (Exception)
        //    {
        //        Exception = new Exception("No se envío el correo");
        //    }
        //}

        public void enviar()
        {
            SmtpClient smtp = new SmtpClient(smtpa);
            smtp.Host = "in-v3.mailjet.com";
            smtp.Port = 587;
            smtp.EnableSsl = false;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("7ee1dd028deeadcb2f30c0f6c8762116", "5c42f020569f6e5fbddfab5c233747a7");
            try
            {

                Attachment addPdf = new Attachment(pdf);
                Attachment addXml = new Attachment(xml);
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(cor, nom);
                mail.Subject = "Factura";
                mail.Body = "";

                mail.To.Add(correo);
                mail.Attachments.Add(addPdf);
                mail.Attachments.Add(addXml);
                mail.IsBodyHtml = false;
                mail.Priority = MailPriority.Normal;
                smtp.Send(mail);
                mail.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el envio\n" + ex.ToString());
            }
        }

        public void enviarTransferencias()
        {
            SmtpClient smtp = new SmtpClient(smtpa);
            smtp.Host = "in-v3.mailjet.com";
            smtp.Port = 587;
            smtp.EnableSsl = false;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("7ee1dd028deeadcb2f30c0f6c8762116", "5c42f020569f6e5fbddfab5c233747a7");
            try
            {

                //Attachment addPdf = new Attachment(pdf);
                //Attachment addXml = new Attachment(xml);
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(cor, nom);
                mail.Subject = "Intento Transfer Corporativo";
                mail.Body = mensaje;

                mail.To.Add("gteventas@casavargas.com.mx");
                mail.CC.Add("adm.audi0@casavargas.com.mx");
                //mail.To.Add(correo);
                //mail.Attachments.Add(addPdf);
                //mail.Attachments.Add(addXml);
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.Normal;
                smtp.Send(mail);
                mail.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el envio\n" + ex.ToString());
            }
        }



        public void enviarError()
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient smtpServer = new SmtpClient(smtpa);

                mail.From = new MailAddress(cor, nom);
                mail.Subject = "Factura a Cancelar";
                mail.Body = "Error al Guardar Factura a cancelar." +
                    " Sucursal: " + sucursal + " " +
                    "FolioFiscal: " + folioFiscal +
                    " Error: "+error;

                mail.To.Add(correo);


                smtpServer.Port = port;
                smtpServer.Credentials = new System.Net.NetworkCredential(cor, pwd);
                smtpServer.EnableSsl = false;

                smtpServer.Send(mail);
            }
            catch (Exception)
            {
                Exception = new Exception("No se envío el correo");
            }
        }

        public void enviarAcuse()
        {
            try
            {
                MailMessage mail      = new MailMessage();
                Attachment addXml     = new Attachment(xml);
                SmtpClient smtpServer = new SmtpClient(smtpa);

                mail.From    = new MailAddress(cor, nom);
                mail.Subject = "Acuse De Cancelación De Factura";
                mail.Body    = "";

                mail.To.Add(correo);
                mail.Attachments.Add(addXml);

                smtpServer.Port        = port;
                smtpServer.Credentials = new System.Net.NetworkCredential(cor, pwd);
                smtpServer.EnableSsl   = false;

                smtpServer.Send(mail);
            }
            catch (Exception)
            {
                Exception = new Exception("No se envío el correo");
            }
        }

        public Exception Error()
        {
            return Exception;
        }
    }
}