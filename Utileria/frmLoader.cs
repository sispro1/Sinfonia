using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace Utileria
{
    public partial class frmLoader : Form
    {
        Stopwatch oSW = new Stopwatch();

        public frmLoader()
        {
            InitializeComponent();
            timer1.Tick += new System.EventHandler(timer1_Tick);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan ts = new TimeSpan(0, 0, 0, 0, (int)oSW.ElapsedMilliseconds);

            string hor     = ts.Hours.ToString().Length < 2 ? "0" + ts.Hours.ToString() : ts.Hours.ToString();
            string min     = ts.Minutes.ToString().Length < 2 ? "0" + ts.Minutes.ToString() : ts.Minutes.ToString();
            string seg     = ts.Seconds.ToString().Length < 2 ? "0" + ts.Seconds.ToString() : ts.Seconds.ToString();
            string mil     = ts.Milliseconds.ToString();
            lblTiempo.Text = hor + ":" + min + ":" + seg;
        }

        public void Abrir()
        {
            oSW.Start();
            timer1.Enabled = true;
            this.ShowDialog();
        }

        public void Cerrar()
        {
            oSW.Stop();
            this.Close();
        }
    }
}