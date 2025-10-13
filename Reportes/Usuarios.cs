using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Core.Modelos;
using Microsoft.Reporting.WinForms;

namespace Reportes
{
    public partial class ReporteUsuarios : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public ReporteUsuarios()
        {
            InitializeComponent();
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                if (lda.ThreadState == ThreadState.Stopped)
                {
                    lda              = new Thread(loader.Abrir);
                    lda.IsBackground = true;
                    lda.Start();
                }

                rvReporte.Clear();

                string sucursal = "Abarrotes Casa Vargas Suc. " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));

                rvReporte.LocalReport.SetParameters(param);

                DatosUsuariosBindingSource.DataSource = GenerarReporte();

                rvReporte.SetDisplayMode(DisplayMode.PrintLayout);
                rvReporte.ZoomMode    = ZoomMode.Percent;
                rvReporte.ZoomPercent = 100;
                rvReporte.RefreshReport();

                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc              = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                if (ldc.ThreadState == ThreadState.Stopped)
                {
                    ldc              = new Thread(loader.Cerrar);
                    ldc.IsBackground = true;
                    ldc.Start();
                }

                MessageBox.Show("No se genero el reporte de usuarios", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private static List<DatosUsuarios> GenerarReporte()
        {
            List<DatosUsuarios> reporte = new List<DatosUsuarios>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT CONCAT(FORMAT(usuario.fecha_alta, 'dd/MM/yyyy'),' ',FORMAT(usuario.fecha_alta, 'HH:mm:ss')) AS 'Fecha Alta'," +
                             "CASE WHEN ultima_sesion IS NULL THEN 'Sin uso' ELSE CONCAT(FORMAT(ultima_sesion, 'dd/MM/yyyy'), ' '," +
                             "FORMAT(ultima_sesion, 'HH:mm:ss')) END AS 'Ultima Sesion',perfil.nombre AS 'Perfil',usuario.nombre AS 'Nombre'," +
                             "clave AS 'Usuario',CASE WHEN activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS 'Estado' FROM usuario, perfil " +
                             "WHERE usuario.id_perfil = perfil.id_perfil ORDER BY perfil.nombre ASC, usuario.nombre ASC";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosUsuarios item = new DatosUsuarios
                    {
                        alta    = dr[0].ToString(),
                        sesion  = dr[1].ToString(),
                        perfil  = dr[2].ToString(),
                        nombre  = dr[3].ToString(),
                        usuario = dr[4].ToString(),
                        estado  = dr[5].ToString()
                    };

                    reporte.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos del rotativo");
            }
            return reporte;
        }
    }
}