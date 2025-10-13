using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.PagoServicios
{
    public partial class WfServiciosDisponibles : Form
    {

        public int Resultado { get; private set; }
        public WfServiciosDisponibles()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;

            // Habilitar que la tecla Esc cierre el formulario
            this.KeyPreview = true; // Permite que el formulario capture teclas
            this.KeyDown += WfServiciosDisponibles_KeyDown;
        }

        private void btnRecargas_Click(object sender, EventArgs e)
        {
            Resultado = 1;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            Resultado = 2;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnTelepeajes_Click(object sender, EventArgs e)
        {
            Resultado = 3;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void WfServiciosDisponibles_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Resultado = 0;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void WfServiciosDisponibles_Load(object sender, EventArgs e)
        {

        }

        private void btnRecargas_MouseEnter(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                    btn.BackColor = SystemColors.Control;
            }

            // Ahora colorea el que tiene el mouse encima
            Button hovered = (Button)sender;
            hovered.BackColor = Color.LightBlue;
        }

        private void btnRecargas_Enter(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                    btn.BackColor = SystemColors.Control;
            }

            // Ahora colorea el que tiene el mouse encima
            Button hovered = (Button)sender;
            hovered.BackColor = Color.LightBlue;
        }
    }
}
