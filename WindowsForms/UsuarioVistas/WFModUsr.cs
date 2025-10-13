using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Repositorio;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms.UsuarioVistas
{
    public partial class WFModUsr : Form
    {
        private int id_usr = 0;

        public WFModUsr()
        {
            InitializeComponent();
        }

        private void WFModUsr_Load(object sender, EventArgs e)
        {
            //txtClave.Leave += new EventHandler(txtClave_Leave);
            txtClave.KeyDown += new KeyEventHandler(txtClave_KeyDown);
            var bmp           = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon         = Icon.FromHandle(bmp.GetHicon());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmdBuscar_Click(object sender, EventArgs e)
        {
            BuscarUsr();
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuscarUsr();
            }
        }

        private void txtClave_Leave(object sender, EventArgs e)
        {
            BuscarUsr();
        }

        private void BuscarUsr()
        {
            try
            {
                string clave = txtClave.Text.Trim();

                limpiar();

                if (clave.Length > 0)
                {
                    PuntoDeVenta.Conexion.SqlServer bd = new PuntoDeVenta.Conexion.SqlServer();

                    string sql = "SELECT id_usuario,clave,usr.nombre,per.nombre AS 'perfil' FROM usuario usr INNER JOIN perfil per " +
                                 "ON usr.id_perfil = per.id_perfil WHERE id_usuario NOT IN (1) AND clave = '" + clave + "'; ";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    if (dr.HasRows)
                    {
                        dr.Read();

                        id_usr            = int.Parse(dr[0].ToString());
                        txtClave.Text     = dr[1].ToString();
                        txtNom.Text       = dr[2].ToString();
                        txtPerfil.Text    = dr[3].ToString();
                        txtClave.ReadOnly = true;

                        bd.Cerrar();
                    }
                    else
                    {
                        bd.Cerrar();
                        MessageBox.Show("No se encontro al usuario", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Escriba una clave válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos de usuario", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiar()
        {
            try
            {
                id_usr            = 0;
                txtClave.Text     = "";
                txtNom.Text       = "";
                txtPerfil.Text    = "";
                txtPwdA.Text      = "";
                txtPwdB.Text      = "";
                txtClave.ReadOnly = false;
                txtClave.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo limpiar el formulario", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (id_usr == 0)
                {
                    MessageBox.Show("No hay un usuario seleccionado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if ( txtPwdA.Text.Length == 0 && txtPwdB.Text.Length == 0 )
                    {
                        if (txtNom.Text.Length > 0)
                        {
                            actualizar_datos();
                        }
                        else
                        {
                            MessageBox.Show("Escriba un nombre válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        if ( txtPwdA.Text.Length == txtPwdB.Text.Length )
                        {
                            actualizar_datos();
                        }
                        else
                        {
                            MessageBox.Show("Las contraseñas no son iguales", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo actualizar los datos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actualizar_datos()
        {
            try
            {
                PuntoDeVenta.Conexion.SqlServer bd = new PuntoDeVenta.Conexion.SqlServer();

                bd.Conectar();

                SqlParameter[] param =
                {
                    new SqlParameter("@id_usr", id_usr),
                    new SqlParameter("@llave", Repositorio.Auxiliares.RepositorioConfigs.LLAVE_CODIFICACION),
                    new SqlParameter("@nom", txtNom.Text),
                    new SqlParameter("@contrasena", txtPwdA.Text)
                };

                SqlDataReader dr = bd.consulta_sp("spActualizarDatosUsuario", param);

                dr.Read();

                string res = dr[0].ToString();

                bd.Cerrar();
                limpiar();

                if (res == "1")
                {
                    MessageBox.Show("Se actualizó correctamente los datos", "Confirmación De Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se actualizo los datos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo actualizar los datos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbHuella_Click(object sender, EventArgs e)
        {
            try
            {
                if (id_usr == 0)
                {
                    MessageBox.Show("No hay un usuario seleccionado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    WFDetectarHuella detectarHuella = new WFDetectarHuella();
                    detectarHuella.huellaInscrita += guardarHuella_huellaInscrita;
                    detectarHuella.StartPosition = FormStartPosition.CenterScreen;
                    detectarHuella.ShowDialog();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo actualizar los datos de huella", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guardarHuella_huellaInscrita(string fmd)
        {
            string huella                 = fmd;
            IUsuarioHuella iUsuarioHuella = new DAOUsuarioHuella();

            UsuarioHuella uh = new UsuarioHuella(id_usr, Sesion.usuario.idSucursal, huella, Sesion.usuario.idUsuario, true);
            Result<bool> res = iUsuarioHuella.actualizarHuella(uh);

            if (!res.isSuccess())
            {
                MessageBox.Show("Error en detectar huella", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}