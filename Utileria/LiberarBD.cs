using System;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace Utileria
{
    public partial class LiberarBD : Form
    {
        static Loader loader  = new Loader();
        Thread lda            = new Thread(loader.Abrir);
        Thread ldc            = new Thread(loader.Cerrar);
        private string nombd  = "";
        private string nombre = "";
        private string shrink = "";
        private string datos  = "";
        private string log    = "";

        public LiberarBD()
        {
            InitializeComponent();
        }

        private void LiberarBD_Load(object sender, EventArgs e)
        {
            GetNomBD();
            actualizarBD();
            GetMonitoreo();
            var bmp   = new Bitmap(Utileria.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }

        private void GetNomBD()
        {
            try
            {
                string file    = @"C:\Sinfonia\config_pv.snf";
                string[] lines = System.IO.File.ReadAllLines(file);
                nombd          = lines[1].Trim();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el nombre de la base de datos", "Error De Archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void actualizarBD()
        {
            GetBaseDatos();
            txtNom.Text = nombre;
            txtAS.Text  = shrink;
            txtDat.Text = datos;
            txtLog.Text = log;
        }

        private void GetBaseDatos()
        {
            try
            {
                Conexion bd = new Conexion();

                string sql = "WITH mf AS (SELECT database_id,TYPE, size * 8.0 / 1024 size FROM sys.master_files) " +
                             "SELECT name AS 'Nombre',db.is_auto_shrink_on AS 'Auto Shrink', " +
                             "(select sum(size) from mf where type = 0 and mf.database_id = db.database_id) AS 'Datos', " +
                             "(select sum(size) from mf where type = 1 and mf.database_id = db.database_id) AS 'Log' " +
                             "FROM sys.databases db WHERE name = '" + nombd + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    nombre = dr[0].ToString();
                    shrink = dr[1].ToString();
                    datos  = Redondeo(Convert.ToDecimal(dr[2]))+" MB";
                    log    = Redondeo(Convert.ToDecimal(dr[3]))+ " MB";
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("No se cargo los datos de la base de datos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetMonitoreo()
        {
            try
            {
                dgwMonitoreo.Rows.Clear();

                Conexion bd = new Conexion();

                string sql = "SELECT t.Name AS 'Tabla',p.rows AS 'Registros',CAST(ROUND((SUM(a.used_pages) / 128.00), 2) AS NUMERIC(36, 2)) AS 'MB Usados', " +
                             "CAST(ROUND((SUM(a.total_pages) - SUM(a.used_pages)) / 128.00, 2) AS NUMERIC(36, 2)) AS 'MB Sin Uso', " +
                             "CAST(ROUND((SUM(a.total_pages) / 128.00), 2) AS NUMERIC(36, 2)) AS 'Total MB' FROM sys.tables t " +
                             "INNER JOIN sys.indexes i ON t.OBJECT_ID = i.object_id INNER JOIN sys.partitions p ON i.object_id = p.OBJECT_ID AND " +
                             "i.index_id = p.index_id INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id " +
                             "INNER JOIN sys.schemas s ON t.schema_id = s.schema_id WHERE t.Name = 'evmoni' OR t.Name = 'evmoni_detalle' " +
                             "GROUP BY t.Name, s.Name, p.Rows ORDER BY s.Name, t.Name;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    dgwMonitoreo.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString(),
                        Redondeo(Convert.ToDecimal(dr[2])) + " MB",
                        Redondeo(Convert.ToDecimal(dr[3])) + " MB",
                        Redondeo(Convert.ToDecimal(dr[4])) + " MB"
                    );
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("No se cargo los datos de monitoreo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public string Redondeo(decimal val)
        {
            return val.ToString("N", CultureInfo.InvariantCulture);
        }

        private void cmdLiberarBD_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("¿Liberar la base de datos?", "Liberar Base De Datos", MessageBoxButtons.OKCancel,MessageBoxIcon.Question);

            if (dr == DialogResult.OK)
            {
                try
                {
                    if (lda.ThreadState == ThreadState.Unstarted)
                    {
                        lda.Start();
                    }

                    liberarBD();
                    actualizarBD();

                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("Se libero correctamente la base de datos", "Liberación Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception)
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("No se libero la base de datos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void liberarBD()
        {
            try
            {
                Conexion bd = new Conexion();
                string sql  = "DBCC SHRINKDATABASE (" + nombd + ", 10);" +
                              "ALTER DATABASE [" + nombd + "] " +
                              "SET RECOVERY SIMPLE;" +
                              "DBCC SHRINKFILE (" + nombd + "_Log, 50);" +
                              "ALTER DATABASE [" + nombd + "] " +
                              "SET RECOVERY FULL;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {}

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se libero la base de datos");
            }
        }

        private void liberarMonitoreo()
        {
            try
            {
                Conexion bd = new Conexion();
                string sql  = "TRUNCATE TABLE evmoni_detalle;" +
                              "DELETE FROM evmoni;" +
                              "DBCC CHECKIDENT ('evmoni', RESEED, 1);";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                { }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se libero el monitoreo");
            }
        }

        private void cmdLiberarMon_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("¿Liberar el monitoreo?", "Liberar Monitoreo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (dr == DialogResult.OK)
            {
                try
                {
                    if (lda.ThreadState == ThreadState.Unstarted)
                    {
                        lda.Start();
                    }

                    liberarMonitoreo();
                    GetMonitoreo();
                    actualizarBD();

                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("Se libero correctamente el monitoreo", "Liberación Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception)
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("No se libero el monitoreo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}