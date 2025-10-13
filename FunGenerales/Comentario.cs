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

    public partial class Comentario : Form
    {
        public String Comenta="";

        public Comentario(String Titulo="Comentario",String Comenta="")
        {
            InitializeComponent();
            this.Text = Titulo;
            txtComenta.Text = Comenta;
        }

        private void picGuardar_Click(object sender, EventArgs e)
        {
            Comenta = txtComenta.Text;
            this.Close();
        }
    }
}
