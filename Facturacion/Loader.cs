using System;
using System.Drawing;
using System.Windows.Forms;

namespace Facturacion
{
    internal class Loader
    {
        static Exception Exception = null;
        private Form frmLoader     = new Form();
        private ProgressBar pb     = new ProgressBar();

        public void Abrir()
        {
            try
            {
                frmLoader                 = new Form();
                pb                        = new ProgressBar();
                pb.MarqueeAnimationSpeed  = 30;
                pb.Style                  = ProgressBarStyle.Marquee;
                pb.Dock                   = DockStyle.Fill;
                frmLoader.ClientSize      = new Size(400, 20);
                frmLoader.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmLoader.StartPosition   = FormStartPosition.CenterScreen;
                frmLoader.ControlBox      = false;
                frmLoader.TopMost         = true;

                frmLoader.Controls.Add(pb);
                frmLoader.ShowDialog();
            }
            catch (Exception)
            {
                Exception = new Exception("Error al abrir Loader");
            }
        }

        public void Cerrar()
        {
            try
            {
                frmLoader.BeginInvoke(new Action(() => frmLoader.Close()));
            }
            catch (Exception)
            {
                Exception = new Exception("Error al cerrar Loader");
            }
        }

        public Exception Error()
        {
            return Exception;
        }
    }
}