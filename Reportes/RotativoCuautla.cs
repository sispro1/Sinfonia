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
    public partial class RotativoCuautla : Form
    {
        static Loader loader = new Loader();
        Thread lda           = new Thread(loader.Abrir);
        Thread ldc           = new Thread(loader.Cerrar);

        public RotativoCuautla()
        {
            InitializeComponent();
            GetFamilias();
            GetLineas();
            GetProveedores();
            GetClaves();
        }

        private void Rotativo_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(Reportes.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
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

        private static List<DatosRotativo> GenerarRotativo(string str, string tbl)
        {
            List<DatosRotativo> rotativo = new List<DatosRotativo>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT ln.clave AS 'Categoría',fam.clave AS 'Familia',art.clave AS 'Artículo',art.desc_mayoreo AS 'Descripción',CASE WHEN codigo_barras2 IS NULL OR codigo_barras2 = '' " +
                             "THEN codigo_barras1 ELSE CONCAT(codigo_barras1,' - ', codigo_barras2)END AS 'Código Barras', "+
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](1, art.id_articulo)),'N/A') AS 'Almacen 1', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](1, art.id_articulo)),'N/A') AS 'Existencia UnC 1', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](1, art.id_articulo)),'N/A') AS 'Existencia UnV 1', " +                         
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](2, art.id_articulo)),'N/A') AS 'Almacen 2', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](2, art.id_articulo)),'N/A') AS 'Existencia UnC 2', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](2, art.id_articulo)),'N/A') AS 'Existencia UnV 2', " +
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](3, art.id_articulo)),'N/A') AS 'Almacen 3', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](3, art.id_articulo)),'N/A') AS 'Existencia UnC 3', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](3, art.id_articulo)),'N/A') AS 'Existencia UnV 3', " +
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](4, art.id_articulo)),'N/A') AS 'Almacen 4', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](4, art.id_articulo)),'N/A') AS 'Existencia UnC 4', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](4, art.id_articulo)),'N/A') AS 'Existencia UnV 4', " +
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](5, art.id_articulo)),'N/A') AS 'Almacen 5', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](5, art.id_articulo)),'N/A') AS 'Existencia UnC 5', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](5, art.id_articulo)),'N/A') AS 'Existencia UnV 5', " +
                             "ISNULL((SELECT Clave FROM[dbo].[fnExistencia](6, art.id_articulo)),'N/A') AS 'Almacen 6', ISNULL((SELECT Existencia_UnC FROM[dbo].[fnExistencia](6, art.id_articulo)),'N/A') AS 'Existencia UnC 6', ISNULL((SELECT Existencia_UnV FROM[dbo].[fnExistencia](6, art.id_articulo)),'N/A') AS 'Existencia UnV 6' " +
                             "FROM articulo art INNER JOIN linea_negocio ln ON art.id_linea_negocio = ln.id_linea_negocio INNER JOIN familia fam ON art.id_familia = fam.id_familia " + tbl + str + " ORDER BY ln.clave ASC, fam.clave ASC, art.clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    DatosRotativo item = new DatosRotativo
                    {
                        cat  = dr[0].ToString(),
                        fam  = dr[1].ToString(),
                        art  = dr[2].ToString(),
                        desc = dr[3].ToString(),
                        cod  = dr[4].ToString(),
                        alm1 = dr[5].ToString(),
                        exc1 = dr[6].ToString(),
                        exv1 = dr[7].ToString(),
                        alm2 = dr[8].ToString(),
                        exc2 = dr[9].ToString(),
                        exv2 = dr[10].ToString(),
                        alm3 = dr[11].ToString(),
                        exc3 = dr[12].ToString(),
                        exv3 = dr[13].ToString(),
                        alm4 = dr[14].ToString(),
                        exc4 = dr[15].ToString(),
                        exv4 = dr[16].ToString(),
                        alm5 = dr[17].ToString(),
                        exc5 = dr[18].ToString(),
                        exv5 = dr[19].ToString(),
                        alm6 = dr[20].ToString(),
                        exc6 = dr[21].ToString(),
                        exv6 = dr[22].ToString()


                    };

                    rotativo.Add(item);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargo los datos del rotativo");
            }
            return rotativo;
        }

        private void cmdGenerar_Click(object sender, EventArgs e)
        {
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

                string clvs = "";
                string tbl  = "";
                string str  = " WHERE ";
                string art  = txtArticulo.Text;
                string fam  = (cbFamilia.SelectedItem as ComboboxItem).Value.ToString();
                string lin  = (cbLinea.SelectedItem as ComboboxItem).Value.ToString();
                string pro  = (cbProveedor.SelectedItem as ComboboxItem).Value.ToString();
                string ci   = (cbCI.SelectedItem as ComboboxItem).Value.ToString();
                string cf   = (cbCF.SelectedItem as ComboboxItem).Value.ToString();

                if (art != "")
                {
                    /*Varias claves separadas por comas*/
                    string[] ids = art.Split(',');

                    foreach (string id in ids)
                    {
                        clvs = clvs + "'" + id + "',";
                    }

                    //Quitamos la ultima coma adicional
                    clvs = clvs.Remove(clvs.Length - 1).Trim().Replace(" ","");
                    str  = str + " art.clave IN (" + clvs + ") AND ";
                }

                if (fam != "0")
                {
                    str = str + " fam.id_familia=" + fam + " AND ";
                }

                if (lin != "0")
                {
                    str = str + " ln.id_linea_negocio=" + lin + " AND ";
                }

                if (pro != "0")
                {
                    tbl = " INNER JOIN articulo_proveedor ap ON art.id_articulo=ap.id_articulo INNER JOIN proveedor prov ON ap.id_proveedor = prov.id_proveedor ";
                    str = str + " prov.id_proveedor=" + pro + " AND ";
                }

                if (ci != "0" && cf != "0")
                {
                    str = str + " art.clave >='" + ci + "' AND art.clave <='" + cf + "' AND ";
                }
                else
                {
                    if (ci != "0" || cf != "0")
                    {
                        Thread.Sleep(2000);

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

                        MessageBox.Show("Error en seleccion de rango de claves","Error De Datos",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return;
                    }
                }
                
                if (str.Trim() == "WHERE")
                {
                    str = "";
                }
                else
                {
                    str = str.Remove(str.Length - 4).Trim();
                }

                string sucursal = "ABARROTES CASA VARGAS SUCURSAL " + Sesion.usuario.sucursal;

                List<ReportParameter> param = new List<ReportParameter>();

                param.Add(new ReportParameter("sucursal", sucursal));

                rvReporte.LocalReport.SetParameters(param);

                DatosRotativoBindingSource.DataSource = GenerarRotativo(str, tbl);
            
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

                MessageBox.Show("No se genero el reporte rotativo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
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

            cbFamilia.SelectedIndex   = 0;
            cbLinea.SelectedIndex     = 0;
            cbProveedor.SelectedIndex = 0;
            cbCI.SelectedIndex        = 0;
            cbCF.SelectedIndex        = 0;
            txtArticulo.Clear();
            rvReporte.Clear();
        }

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void GetClaves()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem itemsCI  = new ComboboxItem();
                ComboboxItem itemsCF  = new ComboboxItem();

                itemsCI.Text  = "Seleccioné una clave inicial";
                itemsCI.Value = "0";
                itemsCF.Text  = "Seleccioné una clave final";
                itemsCF.Value = "0";

                cbCI.Items.Add(itemsCI);
                cbCF.Items.Add(itemsCF);

                string sql = "SELECT clave FROM articulo ORDER BY clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem itemCI = new ComboboxItem();
                    ComboboxItem itemCF = new ComboboxItem();
                    itemCI.Text         = dr[0].ToString();
                    itemCI.Value        = dr[0].ToString();
                    itemCF.Text         = dr[0].ToString();
                    itemCF.Value        = dr[0].ToString();

                    cbCI.Items.Add(itemCI);
                    cbCF.Items.Add(itemCF);
                }

                cbCI.SelectedIndex = 0;
                cbCF.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de claves de artículos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetFamilias()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();

                items.Text  = "Seleccioné una familia";
                items.Value = "0";

                cbFamilia.Items.Add(items);

                string sql = "SELECT id_familia,CONCAT(clave,' - ',descripcion) FROM familia ORDER BY clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbFamilia.Items.Add(item);
                }

                cbFamilia.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de familias", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetLineas()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();

                items.Text  = "Seleccioné una línea de negocio";
                items.Value = "0";

                cbLinea.Items.Add(items);

                string sql = "SELECT id_linea_negocio,CONCAT(clave,' - ',descripcion) FROM linea_negocio ORDER BY clave ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbLinea.Items.Add(item);
                }

                cbLinea.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de lineas de negocio", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetProveedores()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();

                items.Text  = "Seleccioné un proveedor";
                items.Value = "0";

                cbProveedor.Items.Add(items);

                string sql = "SELECT id_proveedor,CONCAT(nombre,' (',clave,')') FROM proveedor ORDER BY nombre ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cbProveedor.Items.Add(item);
                }

                cbProveedor.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de proveedores", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}