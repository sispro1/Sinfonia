using System;
using System.Drawing;
using System.Windows.Forms;
using Profact.TimbraCFDI33;
using System.Data.SqlClient;
using System.Threading;

namespace Facturacion
{
    public partial class FrmRegistrarEmisor : Form
    {
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();

        public FrmRegistrarEmisor()
        {
            InitializeComponent();
            GetEmisor();
            Fill_Datos();
        }

        private void FrmRegistrarEmisor_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void cmdRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarEmisor();
            //RegistrarEmisorPrueba();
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

        private void Fill_Datos()
        {
            txtRfc.Text  = emisor.Rfc;
            txtNom.Text  = emisor.Nombre;
            txtRF.Text   = emisor.RegimenFiscal;
            txtCred.Text = emisor.Credencial;
            txtPwd.Text  = emisor.Contrasena;
            txtRC.Text   = emisor.RutaCer;
            txtRK.Text   = emisor.RutaKey;
            txtRG.Text   = emisor.RutaGuardado;
        }

        private void GetEmisor()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado," +
                             "password_key FROM configuracion_facturacion WHERE id_configuracion_facturacion = 1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc           = dr[0].ToString();
                    emisor.Nombre        = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial    = dr[3].ToString();
                    emisor.Contrasena    = dr[4].ToString();
                    emisor.RutaCer       = dr[5].ToString();
                    emisor.RutaKey       = dr[6].ToString();
                    emisor.RutaGuardado  = dr[7].ToString();
                    emisor.PwdKey        = dr[8].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarEmisor()
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                //Obtenemos la configuracion de la facturacion
                Configuracion config = new Configuracion();

                //Inicializamos el conector el parámetro indica el ambiente en el que se utilizará 
                //False = Ambiente de pruebas
                //True  = Ambiente de producción
                Conector conector = new Conector(config.Conector());

                //Establecemos las credenciales para el permiso de conexión
                //Ambiente de pruebas    = mvpNUXmQfK8=
                //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
                conector.EstableceCredenciales(config.Credencial());

                //Rfc Emisor
                string rfcEmisor = emisor.Rfc;

                //Ruta del archivo .cer
                string rutaCer = emisor.RutaCer;

                //Ruta del archivo .key
                string rutaKey = emisor.RutaKey;

                //Contraseña de la llave privada
                string contrasena = emisor.PwdKey;

                //Registramos al Emisor por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoRegistro resultadoRegistro;
                resultadoRegistro = conector.RegistraEmisor(rfcEmisor, rutaCer, rutaKey, contrasena);

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                //Verificamos el resultado
                if (resultadoRegistro.Exitoso)
                {
                    //El Emisor fue registrado/actualizado correctamente
                    MessageBox.Show("El Emisor fue registrado/actualizado correctamente", "Registro Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //Ocurrió un error al registrar al Emisor
                    MessageBox.Show(resultadoRegistro.Descripcion, "Error De Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde", "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Este metodo solo es para pruebas, no se esta usando
        private void RegistrarEmisorPrueba()
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                //Este ejemplo utilizaremos los archivos que se encuentran en la carpeta ArchivosPrueba
                //En el ambiente productivo deberemos utilizar los archivos y contraseña originales de nuestro Emisor

                //Inicializamos el conector el parámetro indica el ambiente en el que se utilizará 
                //Fasle = Ambiente de pruebas
                //True = Ambiente de producción
                Conector conector = new Conector(false);

                //Establecemos las credenciales para el permiso de conexión
                //Ambiente de pruebas = mvpNUXmQfK8=
                //Ambiente de producción = Esta será asignado por el proveedor al salir a productivo
                conector.EstableceCredenciales("mvpNUXmQfK8=");

                //Rfc Emisor
                string rfcEmisor = "AAA010101AAA";

                //Ruta del archivo .cer
                string rutaCer = Application.StartupPath + "\\ArchivosPrueba\\aaa010101aaa__csd_01.cer";

                //Ruta del archivo .key
                string rutaKey = Application.StartupPath + "\\ArchivosPrueba\\aaa010101aaa__csd_01.key";

                //Contraseña de la llave privada
                string contrasena = "12345678a";

                //Registramos al Emisor por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoRegistro resultadoRegistro;
                resultadoRegistro = conector.RegistraEmisor(rfcEmisor, rutaCer, rutaKey, contrasena);

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                //Verificamos el resultado
                if (resultadoRegistro.Exitoso)
                {
                    //El Emisor fue registrado/actualizado correctamente
                    MessageBox.Show("El Emisor fue registrado/actualizado correctamente", "Registro Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //Ocurrió un error al registrar al Emisor
                    MessageBox.Show(resultadoRegistro.Descripcion, "Error De Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde", "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}