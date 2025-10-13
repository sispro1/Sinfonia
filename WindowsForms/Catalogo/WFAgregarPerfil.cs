using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Catalogo
{
    public partial class WFAgregarPerfil : Form
    {
        public delegate void delegadoInt(int idPerfil);
        public event delegadoInt perfilGuardado;
        IPerfilRepositorio iPerfil;
        public WFAgregarPerfil(IPerfilRepositorio _iPerfil)
        {
            this.iPerfil = _iPerfil;
            InitializeComponent();
        }
        /// <summary>
        /// Validar que solo se pueda texto alfanumérico.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
                guardar();
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
                e.Handled = true;
            if (e.KeyChar == 38)
                e.Handled = false;
        }
        /// <summary>
        /// Evento clic sobre botón guardar.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGuardar_Click(object sender, EventArgs e)
        { guardar(); }
        /// <summary>
        /// Guardar perfil.
        /// </summary>
        private void guardar()
        {
            if (!string.IsNullOrEmpty(tbNombre.Text))
            {
                if (Validador.esAlfanumericoConEspacio(tbNombre.Text))
                {
                    if (!existe(tbNombre.Text))
                    {
                        Result<int> res = iPerfil.guardarPerfil(tbNombre.Text);
                        if (res.isSuccess())
                        {
                            perfilGuardado(res.getResult());
                            MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);                            
                            tbNombre.Text = "";
                            cerrar();
                        }
                        else
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                    MessageBox.Show(Errores.NO_ALFANUMERICO_CON_ESPACIO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show(Errores.NO_PERFIL, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        /// <summary>
        /// Se verifica si el nombre de perfil existe.
        /// </summary>
        /// <param name="nombre"></param>
        /// <returns>True si el nombre ya existe.</returns>
        private bool existe(string nombre)
        {
            bool existe = true;
            Result<int> res = iPerfil.consultarIDPerfil(tbNombre.Text);
            if (res.isSuccess())
            {
                if (res.getResult() > 0)
                    MessageBox.Show(Errores.ELEMENTO_EXISTENTE.Replace(":campo", "Perfil"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    existe = false;
            }
            else
            {
                if (res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    existe = false;
                else
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return existe;
        }
        /// <summary>
        /// Cerrar ventana.
        /// </summary>
        private void cerrar()
        {
            if (string.IsNullOrEmpty(tbNombre.Text))
                this.Close();
            else
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes) this.Close();
            }
        }
        /// <summary>
        /// Al dar clic en cancelar se cierra la ventana.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancelar_Click(object sender, EventArgs e)
        { cerrar(); }
        /// <summary>
        /// Escuchar atajos.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFAgregarPerfil_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                cerrar();
        }
    }
}
