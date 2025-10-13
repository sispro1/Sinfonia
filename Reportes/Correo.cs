using System;
using System.Windows.Forms;
using System.Net.Mail;
using System.Threading;

namespace Reportes
{
    internal class Correo
    {
        private string pdf;
        private string xml;
        private string correo;
        static Exception Exception = null;
        static Loader loader       = new Loader();
        Thread lda                 = new Thread(loader.Abrir);
        Thread ldc                 = new Thread(loader.Cerrar);

        public Correo(string pdf, string xml, string correo)
        {
            this.pdf    = pdf;
            this.xml    = xml;
            this.correo = correo;
        }

        public void abrir_loader()
        {
            if (lda.ThreadState == ThreadState.Unstarted)
            {
                lda.Start();
            }
        }

        public void cerrar_loader()
        {
            if (ldc.ThreadState == ThreadState.Unstarted)
            {
                ldc.Start();
            }
        }

        public Exception Error()
        {
            return Exception;
        }

        public void enviar()
        {
            try
            {
                abrir_loader();

                MailMessage mail      = new MailMessage();
                Attachment addPdf     = new Attachment(pdf);
                Attachment addXml     = new Attachment(xml);
                SmtpClient smtpServer = new SmtpClient("secure.emailsrvr.com");

                mail.From    = new MailAddress("facturacion@casavargas.com.mx", "Facturación Casa Vargas");
                mail.Subject = "Factura";
                mail.Body    = "";

                mail.To.Add(correo);
                mail.Attachments.Add(addPdf);
                mail.Attachments.Add(addXml);

                smtpServer.Port        = 587;
                smtpServer.Credentials = new System.Net.NetworkCredential("facturacion@casavargas.com.mx", "A&fact_1708@");
                smtpServer.EnableSsl   = false;

                smtpServer.Send(mail);

                cerrar_loader();

                if (loader.Error() == null)
                {
                    MessageBox.Show("Se envío correctamente al correo "+correo, "Envío Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(loader.Error().Message, "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                cerrar_loader();
                Exception = new Exception("No se envío el correo");
            }
        }
    }
}