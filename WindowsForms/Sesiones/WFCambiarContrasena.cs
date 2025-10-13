using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Sesiones
{
    public partial class WFCambiarContrasena : Form
    {
        IUsuario iUsuario;
        IPerfilRepositorio iPerfil;
        Usuario usuario;
        int idUsuario = 0;
        public WFCambiarContrasena(IUsuario iUsuario,int _idUsuario)
        {
            InitializeComponent();
            this.iUsuario = iUsuario;
            this.idUsuario = _idUsuario;

            obtenerUsuario(_idUsuario.ToString());

            MessageBox.Show("La contraseña debe contener Minimo 12 Caracteres, un caracter especial(.*-), letras y numeros, y no debe contener consecutivos, EJEMPLO(123,ABC), o mas de 2 caracterer repetidos consecutivos EJEMPLO(111,AAA)", "Instrucciones", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                if (autorizacion())
                {
                    usuario.setContrasena(tbPass2.Text);
                    Result<int> res = iUsuario.actualizar(usuario, null, 0, null);
                    if (res.isSuccess())
                    {
                        bool resultado = iUsuario.actualizarCambioContrasena(usuario.idUsuario);
                        if (resultado)
                        {
                            MessageBox.Show("Cambio de contraseña del Usuario " + usuario.nombre + " exitoso.", "Cambio de contraseña", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            MessageBox.Show("Se cambió la contraseña pero no se actualizo el status, Favor de avisar a programación", "Cambio de contraseña", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(Errores.CAMBIO_CONTRASEÑA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

               
            }
            
        }

        private bool autorizacion()
        {
            bool autorizado = false;
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.usuario, EsquemaPermisos.edicion, "Autorización de Retiro de morralla");
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                autorizado = autorizacion;
            });
            control.verificaAutorizacion();

            return autorizado;
        }

        private bool validarCampos()
        {
            bool passLlenas = true;
            bool valido = true;
            if (string.IsNullOrWhiteSpace(tbClave.Text))
            {
                errorCambiar.SetError(tbClave, Errores.NO_VACIO);
                valido = false;
            }
            else
            {
                if (usuario == null)
                {
                    errorCambiar.SetError(tbClave, Errores.USUARIO_NO_SELECCIONADO);
                    valido = false;
                }
                else
                {
                    errorCambiar.SetError(tbClave, "");
                }                
            }

            if (string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                errorCambiar.SetError(tbNombre, Errores.NO_VACIO);
                valido = false;
            }
            else
            {
                if (usuario == null)
                {
                    errorCambiar.SetError(tbNombre, Errores.USUARIO_NO_SELECCIONADO);
                    valido = false;
                }
                else
                {
                    errorCambiar.SetError(tbNombre, "");
                } 
            }

            

            if (string.IsNullOrWhiteSpace(tbPass.Text))
            {
                errorCambiar.SetError(tbPass, Errores.NO_VACIO);
                valido = false;
                passLlenas = false;
            }
            else
            {
                errorCambiar.SetError(tbPass, "");
            }

            if (string.IsNullOrWhiteSpace(tbPass2.Text))
            {
                errorCambiar.SetError(tbPass2, Errores.NO_VACIO);
                valido = false;
                passLlenas = false;
            }
            else
            {
                errorCambiar.SetError(tbPass2, "");
            }

            if (passLlenas)
            {
                if(!tbPass2.Text.Equals(tbPass.Text)){
                    errorCambiar.SetError(tbPass, Errores.VERIFICACION_CONTRASEÑA);
                    errorCambiar.SetError(tbPass2, Errores.VERIFICACION_CONTRASEÑA);
                    valido = false;
                }
            }


            Regex pattern = new Regex(@"^(?!.*(.)\1\1)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])[0-9a-zA-Z]{8,20}$");
            Regex validateGuidRegex = new Regex("^(?=.*?[0-9])(?=.*?[#?!*@$%+^&_.*-]).{12,}$");
            Regex validateGuidRegex2 = new Regex("^(([a-zA-Z0-9#?*!@$%^&_.*-])\\2?(?!\\2))+$");
            Regex validateGuidRegex3 = new Regex(@"^(?!.*(.)\1)[a-zA-Z0-9#?!@$%^&_.*-][a-zA-Z0-9#?!@$%^&_.*\d._-]*$");
            if (!validateGuidRegex.IsMatch(tbPass.Text))
            {
                errorCambiar.SetError(tbPass, Errores.CONTRA_NO_VALIDA);
                valido = false;
                MessageBox.Show(Errores.CONTRA_NO_VALIDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            else if (!validateGuidRegex2.IsMatch(tbPass.Text))
            {
                errorCambiar.SetError(tbPass, Errores.CONTRA_NO_VALIDA);
                valido = false;
                MessageBox.Show("No se permiten mas de 3 caracteres repetidos seguidos, EJEMPLO:111-AAA", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (!ValidarConsecutivos(tbPass.Text))
            {
                errorCambiar.SetError(tbPass, Errores.CONTRA_NO_VALIDA);
                valido = false;
                MessageBox.Show("No se permiten mas de 3 caracteres consecutivos EJEMPLO:123-ABC", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!ValidarConsecutivosReversa(tbPass.Text))
            {
                errorCambiar.SetError(tbPass, Errores.CONTRA_NO_VALIDA);
                valido = false;
                MessageBox.Show("No se permiten mas de 3 caracteres consecutivos EJEMPLO:321-CBA", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            return valido;
        }

        private bool ValidarConsecutivos(string password)
        {
            bool valido = true;

            int cantidad=password.Length;

           List<char> list = new List<char>();

            char[] listaChar=new char[cantidad];

            int cont = 0;
            foreach (Char s in password)
            {
                listaChar[cont] = s;

                cont++;
            }


            for (int i = 0; i < cantidad; i++)
            {
                bool haymas=false;

                haymas = (i + 2) < cantidad;

                if (haymas)
                {
                    int caracter1 = listaChar[i];
                    int caracter2 = listaChar[i + 1];
                    int caracter3 = listaChar[i + 2];

                    if((caracter1+1) == caracter2 && (caracter1 + 2) == caracter3)
                    {
                        valido = false;
                        break;
                    }

                }

            }
            



            return valido;
        }


        private bool ValidarConsecutivosReversa(string password)
        {
            bool valido = true;

            int cantidad = password.Length;

            List<char> list = new List<char>();

            char[] listaChar = new char[cantidad];

            int cont = 0;
            foreach (Char s in password)
            {
                listaChar[cont] = s;

                cont++;
            }


            for (int i = cantidad; i == 0; i++)
            {

            }


            for (int i = 0; i < cantidad; i++)
            {
                bool haymas = false;

                haymas = (i + 2) < cantidad;

                if (haymas)
                {
                    int caracter1 = listaChar[i];
                    int caracter2 = listaChar[i + 1];
                    int caracter3 = listaChar[i + 2];

                    if ((caracter1 - 1) == caracter2 && (caracter1 -2) == caracter3)
                    {
                        valido = false;
                        break;
                    }

                }

            }




            return valido;
        }

        private void WFCambiarContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || (e.Control && e.KeyCode == Keys.Q))
            {
                this.cerrar();
            }
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                errorCambiar.SetError(textBox, "");
            }
        }

        private void validarAlfanumericoConEspacios_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumericoConEspacio(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void validarAlfanumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void busquedaAvanzada_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                TextBox textBox = (TextBox) sender;
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                        new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                        EsquemaBusquedaAvanzada.Usuarios, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                        textBox.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(obtenerUsuario); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
                if (usuario != null)
                {
                    tbPass.Focus();
                }               
            }
        }

        private void obtenerUsuario(String idUsuario)
        {
            Result<Usuario> res = iUsuario.consultarPorId(Convert.ToInt32(idUsuario));
            if (res.isSuccess())
            {                
                
                   
                        pintarUsuario2(res.getResult());
                      
                
                          
            }
            else
            {
                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pintarUsuario(Usuario resultado, Perfil perfil)
        {
            DateTime date = new DateTime(1900,1,1);
            lbAcceso.Text = DateTime.Compare(usuario.ultimaSesion.Value.Date,date.Date) == 0 ? "SIN DATO" : usuario.ultimaSesion.ToString();
            lbPerfil.Text = perfil.nombre;
            tbClave.Text = usuario.clave;
            tbNombre.Text = usuario.nombre;

            tbClave.Enabled = false;
            tbNombre.Enabled = false;
            errorCambiar.SetError(tbClave, "");
            errorCambiar.SetError(tbNombre, "");
            
        }

        private void pintarUsuario2(Usuario user)
        {
            this.usuario = user;

            DateTime date = new DateTime(1900, 1, 1);
            lbAcceso.Text = DateTime.Compare(user.ultimaSesion.Value.Date, date.Date) == 0 ? "SIN DATO" : user.ultimaSesion.ToString();           
            tbClave.Text = user.clave;
            tbNombre.Text = user.nombre;

            tbClave.Enabled = false;
            tbNombre.Enabled = false;
            errorCambiar.SetError(tbClave, "");
            errorCambiar.SetError(tbNombre, "");

        }
        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lbPerfil.Text = "--";
            lbAcceso.Text = "00/00/0000 00:00:00 --";
            tbNombre.Text = "";
            tbClave.Text = "";
            tbPass.Text = "";
            tbPass2.Text = "";

            tbNombre.Enabled = true;
            tbClave.Enabled = true;
            usuario = null;

            errorCambiar.SetError(tbClave, "");
            errorCambiar.SetError(tbNombre, "");
            errorCambiar.SetError(tbPass, "");
            errorCambiar.SetError(tbPass2, "");
        }
    }
}
