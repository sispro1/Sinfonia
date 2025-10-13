using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FunGenerales
{
    public partial class Calendario : Form
    {

        public Calendario(DateTime FA)
        {
            InitializeComponent();
            calMes.SetDate(FA);
        }

        private void calMes_DateSelected(object sender, DateRangeEventArgs e)
        {
            this.Close();
        }

    }
}
