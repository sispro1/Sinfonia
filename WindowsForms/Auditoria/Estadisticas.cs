using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FunGenerales;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsForms.Auditoria
{
    public partial class Estadisticas : Form
    {
        private string IDAuditoria = "";
        private string fam = "";
        SqlDataReader TB;
        //int idAlmacen;
        string idAnaquel;
        public int totalArt = 0;
        public int anaquelTotal = 0;

        int totalArtAudi = 0;
        int totalAnaquel = 0;

        public Estadisticas(string IDAuditoria, string fam = "")
        {
            InitializeComponent();

            this.IDAuditoria = IDAuditoria;
            this.fam = fam;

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

        private void Conteos_Load(object sender, EventArgs e)
        {

            this.CenterToScreen();

            this.Top = 0;
            this.Left = 0;
            //BD.FCombo(cmbAnaquel, "SELECT clave FROM anaquel ORDER BY clave");
            BD.FCombo(cmbAuditor, "SELECT DISTINCT Usuario FROM parcialanaquel WHERE Auditoria='" + IDAuditoria + "' ORDER BY Usuario");

            chart1.Visible = false;
            chart2.Visible = false;
            chart3.Visible = false;
            chart4.Visible = false;
            chart5.Visible = false;
            chart6.Visible = false;
            chart7.Visible = false;
            dgaModif.Visible = false;
            Modificados.Visible = false;
            btnCerrar.Visible = false;
            dgaComparativo.Visible = false;

        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void Filtrar()
        {
            chart1.Series["Series1"].Points.Clear();
            chart2.Series["Series1"].Points.Clear();
            chart5.Visible = false;
            chart6.Visible = false;
            chart7.Visible = false;
            dgaComparativo.Visible = false;

            if (cmbAuditor.SelectedIndex.Equals(0))
            {
                Modificados.Visible = false;
                lblContado.Visible = false;
                contadoAuditor.Visible = false;
                lblModificado.Visible = false;
                ArtModificado.Visible = false;
                lblPorcentajeModificado.Visible = false;
                PorcentajeModificado.Visible = false;
                btnCerrar.Visible = false;
                chart4.Visible = false;
                chart5.Visible = false;
                chart6.Visible = false;

                int conteoTotal = 0;
                string nombreAuditor = "";

                string Criterio = "p.Auditoria='" + IDAuditoria + "'";

                if (!cmbAlmacen.Text.Equals("")) Criterio += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";

                TB = BD.Tabla("select count(DISTINCT p.registro) as 'total_contados', " +
                "parc.Usuario " +
                "from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                "join anaquel ana on p.Anaquel = id_anaquel " +
                "join parcialanaquel parc on p.Registro = parc.Registro " +
                "join Articulo art  on art.id_articulo = p.articulo " +
                "WHERE " + Criterio + " AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE Auditoria = '" + IDAuditoria + "' AND Usuario = parc.Usuario and usuario<>'Cauditor') " +
                "group by parc.Usuario " +
                "ORDER BY count(DISTINCT p.registro) DESC ");

                chart3.Series.Clear();

                while (TB.Read())
                {

                    conteoTotal = Convert.ToInt32(TB.GetValue(0));

                    string[] series = { TB.GetString(1) };
                    int[] puntos = { conteoTotal };


                    for (int i = 0; i < series.Length; i++)
                    {
                        //barras //
                        Series serie = chart3.Series.Add(series[i]);

                        serie.Label = puntos[i].ToString();
                        serie.Points.Add(puntos[i]);
                    }
                }

                TB.Close();
                chart3.Visible = true;
            }
            else
            {
                chart3.Visible = false;
                chart1.Visible = true;
                chart2.Visible = true;
                chart4.Visible = true;
                Modificados.Visible = true;
                btnCerrar.Visible = true;
                lblContado.Visible = true;
                contadoAuditor.Visible = true;
                lblModificado.Visible = true;
                ArtModificado.Visible = true;
                lblPorcentajeModificado.Visible = true;
                PorcentajeModificado.Visible = true;
                dgaComparativo.Visible = false;

                string Criterio = "p.Auditoria='" + IDAuditoria + "'";
                if (!cmbAlmacen.Text.Equals("")) Criterio += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";

                if (!cmbAuditor.Text.Equals("")) Criterio += " AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE p.Auditoria='" + IDAuditoria + "' AND Usuario='" + cmbAuditor.Text + "')";

                if (!cmbAuditor.Text.Equals("")) Criterio += " AND parc.Usuario='" + cmbAuditor.Text + "' ";

                int totalArt = 0;
                int anaquelTotal = 0;

                string nombreAuditor = "";

                TB = BD.Tabla("select " +
                    "count(DISTINCT p.registro) as 'total_contados', " +
                    "COUNT(DISTINCT ana.clave) as 'total_Anaquel' " +
                    "from parcial p " +
                    "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                    "join anaquel ana on p.Anaquel = id_anaquel " +
                    "join Articulo art  on art.id_articulo = p.articulo " +
                    "join parcialanaquel parc on p.Registro = parc.Registro " +
                    "WHERE  " + Criterio + " ");

                while (TB.Read())
                {
                    totalArt = Convert.ToInt32(TB.GetValue(0));
                    anaquelTotal = Convert.ToInt32(TB.GetValue(1));
                }
                TB.Close();
                lblTotalArticulos.Text = totalArt.ToString();
                labellblTotalAnaqueles.Text = anaquelTotal.ToString();
                contadoAuditor.Text = totalArt.ToString();

                string Criterio1 = "Auditoria='" + IDAuditoria + "'";

                if (!cmbAlmacen.Text.Equals("")) Criterio1 += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";

                TB = BD.Tabla("select " +
                   "count(p.registro) as 'total_contados', " +
                   "COUNT(DISTINCT ana.clave) as 'total_Anaquel' " +
                   "from parcial p " +
                   "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                   "join anaquel ana on p.Anaquel = id_anaquel " +
                   "join Articulo art  on art.id_articulo = p.articulo " +
                   "WHERE  " + Criterio1 + " and p.Cantidad > 0 ");

                while (TB.Read())
                {
                    totalArtAudi = Convert.ToInt32(TB.GetValue(0));
                    totalAnaquel = Convert.ToInt32(TB.GetValue(1));
                }
                TB.Close();
                lblArtTotal.Text = totalArtAudi.ToString();
                lbltotalAnaquel.Text = totalAnaquel.ToString();

                string[] series = { "Articulos", "Auditor" };
                int[] puntos = { totalArtAudi, totalArt };

                //chart1.Palette = ChartColorPalette.Pastel;

                for (int i = 0; i < series.Length; i++)
                {
                    // barras //
                    //Series serie = chart1.Series.Add(series[i]);
                    //serie.Label = puntos[i].ToString();
                    //serie.Points.Add(puntos[i]);

                    chart1.Series["Series1"].Points.AddXY(series[i], puntos[i]);

                }

                string anaquel = "anaqueles";

                string[] series1 = { anaquel, Convert.ToString(anaquelTotal) };
                int[] puntos1 = { totalAnaquel, anaquelTotal };

                for (int j = 0; j < series1.Length; j++)
                {
                    // barras //
                    //Series serie = chart1.Series.Add(series[i]);
                    //serie.Label = puntos[i].ToString();
                    //serie.Points.Add(puntos[i]);

                    chart2.Series["Series1"].Points.AddXY(series1[j], puntos1[j]);

                }

                Double porcentajeTotal = 0;
                Double porcentaje = 0;

                Convert.ToDecimal(totalArt);
                Convert.ToDecimal(totalArtAudi);

                porcentajeTotal = (totalArt * 100d) / totalArtAudi;

                porcentaje = Math.Truncate(porcentajeTotal * 100) / 100;

                lblPorcentaje.Text = porcentaje.ToString() + "%";

                ///////////////////////////////////////////////////////////////
                Double porcentajeAnaquelTotal = 0;
                Double porcentajeAnaquel = 0;

                Convert.ToDecimal(anaquelTotal);
                Convert.ToDecimal(totalAnaquel);

                porcentajeAnaquelTotal = (anaquelTotal * 100d) / totalAnaquel;

                porcentajeAnaquel = Math.Truncate(porcentajeAnaquelTotal * 100) / 100;

                lblAnaquel.Text = porcentajeAnaquel.ToString() + "%";


                int conta = 0;

                string Criterio2 = "p.Auditoria='" + IDAuditoria + "'";

                string Criterio3 = "";
                string Criterio4 = "";
                string Criterio5 = "";

                if (!cmbAuditor.Text.Equals("")) Criterio3 += " AND parc.Usuario='" + cmbAuditor.Text + "' ";
                if (!cmbAuditor.Text.Equals("")) Criterio4 += " AND Usuario='" + cmbAuditor.Text + "' ";
                if (!cmbAlmacen.Text.Equals("")) Criterio5 += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";


                //TB = BD.Tabla( "select alm.Almacen, id.clave, art.Nombre " +
                //"from parcial p " +
                //"join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                //"join anaquel ana on p.Anaquel = id_anaquel " +
                //"join Articulo art on art.id_articulo = p.articulo " +
                //"join parcialanaquel parc on p.Registro = parc.Registro " +
                //"WHERE " + Criterio2 + " AND p.Cantidad > 0 AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio2 + " " + Criterio4 + ") " + Criterio3 + " " + Criterio5 + " " +
                //"and p.articulo in (select p.articulo " +
                //"from parcial p " +
                //"join Almacen alm on p.Almacen = RIGHT(alm.id_articulo, 1) " +
                //"join anaquel ana on p.Anaquel = id_anaquel " +
                //"join Articulo art on art.id_articulo = p.articulo " +
                //"join parcialanaquel parc on p.Registro = parc.Registro " +
                //"WHERE " + Criterio2 + " AND p.Cantidad > 0 AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio2 + " AND Usuario = 'CAuditor') AND parc.Usuario = 'CAuditor' " +
                //"group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio ) " +
                //"group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio ");



                TB = BD.Tabla("select alm.id_almacen, p.articulo, art.desc_super " +
                        "from parcial p " +
                        "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                        "join anaquel ana on p.Anaquel = id_anaquel " +
                        "join Articulo art on art.id_articulo = p.articulo " +
                        "join parcialanaquel parc on p.Registro = parc.Registro WHERE " + Criterio2 + " " +
                        "AND p.Cantidad > 0 " +
                        "AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio2 + " " + Criterio4 + " ) " +
                        " " + Criterio3 + " " +
                        "and p.articulo in (select p.articulo " +
                        "from parcial p " +
                        "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                        "join anaquel ana on p.Anaquel = id_anaquel " +
                        "join Articulo art on art.id_articulo = p.articulo " +
                        "join parcialanaquel parc on p.Registro = parc.Registro " +
                        "WHERE " + Criterio2 + " " +
                        "AND p.Cantidad > 0 " +
                        "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio) " +
                        "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio  ");



                chart4.Series["Series1"].Points.Clear();

                while (TB.Read())
                {
                    conta++;

                }
                TB.Close();

                ArtModificado.Text = conta.ToString();

                string Criterio10 = "p.Auditoria='" + IDAuditoria + "'";

                string Criterio13 = "";
                string Criterio14 = "";
                string Criterio15 = "";

                if (!cmbAuditor.Text.Equals("")) Criterio13 += " AND parc.Usuario='" + cmbAuditor.Text + "' ";
                if (!cmbAuditor.Text.Equals("")) Criterio14 += " AND Usuario='" + cmbAuditor.Text + "' ";
                if (!cmbAlmacen.Text.Equals("")) Criterio15 += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";


                dgaModif.Rows.Clear();

                //TB = BD.Tabla("select alm.Almacen, id.clave, art.Nombre " +
                //"from parcial p " +
                //"join Almacenes alm on p.Almacen = RIGHT(alm.Almacen, 1) " +
                //"join anaquel ana on p.Anaquel = id_anaquel " +
                //"join id_articulo id on p.Articulo = id.id_articulo " +
                //"join Articulos art on art.Articulo = id.clave " +
                //"join parcialanaquel parc on p.Registro = parc.Registro " +
                //"WHERE " + Criterio10 + " AND p.Cantidad > 0 AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio10 + " " + Criterio14 + ") " + Criterio13 + " " + Criterio15 + " " +
                //"and id.clave in (select  id.clave " +
                //"from parcial p " +
                //"join Almacenes alm on p.Almacen = RIGHT(alm.Almacen, 1) " +
                //"join anaquel ana on p.Anaquel = id_anaquel " +
                //"join id_articulo id on p.Articulo = id.id_articulo " +
                //"join Articulos art on art.Articulo = id.clave " +
                //"join parcialanaquel parc on p.Registro = parc.Registro " +
                //"WHERE " + Criterio10 + " AND p.Cantidad > 0 AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio10 + " AND Usuario = 'CAuditor') AND parc.Usuario = 'CAuditor' " +
                //"group by p.Registro, alm.Almacen, ana.clave, id.clave, id.id_articulo, art.Nombre, p.Cantidad, p.FRegistro, p.NEnvio ) " +
                //"group by p.Registro, alm.Almacen, ana.clave, id.clave, id.id_articulo, art.Nombre, p.Cantidad, p.FRegistro, p.NEnvio ");




                TB = BD.Tabla("select alm.id_almacen, p.articulo, art.desc_super " +
                    "from parcial p " +
                    "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                    "join anaquel ana on p.Anaquel = id_anaquel " +
                    "join Articulo art on art.id_articulo = p.articulo " +
                    "join parcialanaquel parc on p.Registro = parc.Registro " +
                    "WHERE " + Criterio10 + " AND p.Cantidad > 0 " +
                    "AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio10 + " " + Criterio14 + ") " +
                    " " + Criterio13 + " " +
                    "and p.articulo in (select  p.articulo from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                    "join anaquel ana on p.Anaquel = id_anaquel " +
                    "join Articulo art on art.id_articulo = p.articulo " +
                    "join parcialanaquel parc on p.Registro = parc.Registro " +
                    "WHERE " + Criterio10 + " AND p.Cantidad > 0 " +
                    "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio) " +
                    "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro, p.NEnvio  ");




                chart4.Series["Series1"].Points.Clear();

                while (TB.Read()) dgaModif.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2));
                {

                }
                TB.Close();

                ///////////////////////////////GRAFICA DE MODIFICACION/////////////////////////////////////////////
                Double porcentajeModificado = 0;
                Double porcentajeMod = 0;

                Convert.ToDecimal(totalArt);
                Convert.ToDecimal(conta);

                porcentajeTotal = (conta * 100d) / totalArt;

                porcentaje = Math.Truncate(porcentajeTotal * 100) / 100;

                PorcentajeModificado.Text = porcentaje.ToString() + "%";


                string[] series2 = { "Articulos", "Modificados" };
                int[] puntos2 = { totalArt, conta };

                //chart1.Palette = ChartColorPalette.Pastel;

                for (int i = 0; i < series2.Length; i++)
                {
                    // barras //
                    //Series serie = chart1.Series.Add(series[i]);
                    //serie.Label = puntos[i].ToString();
                    //serie.Points.Add(puntos[i]);

                    chart4.Series["Series1"].Points.AddXY(series2[i], puntos2[i]);
                }
            }
        }

        private void btnSinFiltro_Click(object sender, EventArgs e)
        {
            labellblTotalAnaqueles.Text = "---";
            lblTotalArticulos.Text = "---";
            lblAnaquel.Text = "---";
            lblPorcentaje.Text = "---";
            lblArtTotal.Text = "---";
            lbltotalAnaquel.Text = "---";
            contadoAuditor.Text = "---";
            ArtModificado.Text = "---";
            PorcentajeModificado.Text = "---";
            cmbAlmacen.SelectedIndex = 0;
            cmbAuditor.Text = "";
            chart1.Series["Series1"].Points.Clear();
            chart2.Series["Series1"].Points.Clear();
            chart4.Series["Series1"].Points.Clear();
            chart7.Series["Modificado"].Points.Clear();
            chart7.Series["Contados"].Points.Clear();
            chart1.Visible = false;
            chart2.Visible = false;
            chart3.Visible = false;
            chart4.Visible = false;
            chart5.Visible = false;
            chart6.Visible = false;
            chart7.Visible = false;
            lblContado.Visible = true;
            contadoAuditor.Visible = true;
            lblModificado.Visible = true;
            ArtModificado.Visible = true;
            lblPorcentajeModificado.Visible = true;
            PorcentajeModificado.Visible = true;
            dgaModif.Visible = false;
            Modificados.Visible = false;
            btnCerrar.Visible = false;
            dgaComparativo.Visible = false;
        }

        private void Modificados_Click(object sender, EventArgs e)
        {
            dgaModif.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgaModif.Visible = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            chart6.Visible = false;
            chart7.Visible = false;
            cmbAuditor.Text = "";
            chart5.Visible = true;
            int AnaquelesTotal = 0;
            string nombreAuditor = "";
            string Criterio22 = "";
            dgaComparativo.Visible = false;

            chart5.Visible = true;

            string Criterio20 = "p.Auditoria='" + IDAuditoria + "'";

            string Criterio21 = "Auditoria='" + IDAuditoria + "'";

            if (!cmbAlmacen.Text.Equals("")) Criterio22 += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";

            TB = BD.Tabla("select count(DISTINCT p.Anaquel) as 'total_contados', parc.Usuario " +
                          "from parcial p " +
                          "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
                          "join anaquel ana on p.Anaquel = id_anaquel " +
                          "join parcialanaquel parc on p.Registro = parc.Registro " +
                          "join Articulo art on art.id_articulo = p.articulo WHERE " + Criterio20 + " AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio21 + " AND Usuario = parc.Usuario and usuario <> 'Cauditor') " + Criterio22 + " " +
                          "group by parc.Usuario " +
                          "ORDER BY count(DISTINCT p.Anaquel) DESC ");

            chart5.Series.Clear();

            while (TB.Read())
            {
                AnaquelesTotal = Convert.ToInt32(TB.GetValue(0));

                string[] series = { TB.GetString(1) };
                int[] puntos = { AnaquelesTotal };

                for (int i = 0; i < series.Length; i++)
                {
                    //barras //
                    Series serie = chart5.Series.Add(series[i]);

                    serie.Label = puntos[i].ToString();
                    serie.Points.Add(puntos[i]);
                }
            }
            TB.Close();
        }

        private void btnGraficaModificado(object sender, EventArgs e)
        {
            chart7.Visible = false;
            chart6.Visible = true;
            cmbAuditor.Text = "";
            string Criterio33 = "";
            dgaComparativo.Visible = false;

            int Articulos_Modificados = 0;

            string Criterio30 = "p.Auditoria='" + IDAuditoria + "'";

            if (!cmbAlmacen.Text.Equals("")) Criterio33 += " AND RIGHT(alm.id_almacen, 1)='" + cmbAlmacen.SelectedIndex.ToString() + "'";

            TB = BD.Tabla("select count(DISTINCT p.registro) as 'total_modificado', parc.Usuario " +
             "from parcial p " +
            "join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
            "join anaquel ana on p.Anaquel = id_anaquel " +
            "join parcialanaquel parc on p.Registro = parc.Registro " +
            "join Articulo art on art.id_articulo = p.articulo " +
            "WHERE " + Criterio30 + " AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio30 + " AND Usuario = parc.Usuario and usuario <> 'Cauditor') " + Criterio33 + " " +
            "and p.articulo in (select  p.articulo from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) " +
            "join anaquel ana on p.Anaquel = id_anaquel " +
            "join Articulo art on art.id_articulo = p.articulo " +
            "join parcialanaquel parc on p.Registro = parc.Registro " +
            "WHERE " + Criterio30 + " AND p.Cantidad > 0 " +
            "AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio30 + " AND Usuario = 'CAuditor') " +
            "AND parc.Usuario = 'CAuditor' " +
            "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro,parc.Usuario) " +
            "group by parc.Usuario " +
            "ORDER BY count(DISTINCT p.registro) DESC ");

            chart6.Series.Clear();

            while (TB.Read())
            {
                Articulos_Modificados = Convert.ToInt32(TB.GetValue(0));

                string[] series = { TB.GetString(1) };
                int[] puntos = { Articulos_Modificados };

                for (int i = 0; i < series.Length; i++)
                {
                    //barras //
                    Series serie = chart6.Series.Add(series[i]);

                    serie.Label = puntos[i].ToString();
                    serie.Points.Add(puntos[i]);
                }
            }
            TB.Close();
        }

        private void BTNComparativo(object sender, EventArgs e)
        {
            chart7.Visible = true;
            chart7.Series["Modificado"].Points.Clear();
            chart7.Series["Contados"].Points.Clear();
            cmbAuditor.Text = "";
            dgaComparativo.Visible = true;

            int contados = 0;
            int modificado = 0;
            string nombres = "";

            string Criterio41 = "p.Auditoria='" + IDAuditoria + "'";

            TB = BD.Tabla("select count(DISTINCT p.registro) as 'total_contados', parc.Usuario " +
                "from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) join anaquel ana on p.Anaquel = id_anaquel " +
                "join parcialanaquel parc on p.Registro = parc.Registro join Articulo art  on art.id_articulo = p.articulo " +
                "WHERE " + Criterio41 + " AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio41 + " AND Usuario = parc.Usuario and usuario <> 'Cauditor') " +
                "group by parc.Usuario ");

            while (TB.Read())
            {
                contados = Convert.ToInt32(TB.GetValue(0));
                nombres = Convert.ToString(TB.GetValue(1));

                //barras //
                Series serie = chart7.Series["Contados"];
                serie.Points.Add(contados);
            }

            dgaComparativo.Rows.Clear();

            TB = BD.Tabla("select count(DISTINCT p.registro) as 'total_modificado', parc.Usuario " +
                "from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) join anaquel ana on p.Anaquel = id_anaquel " +
                "join parcialanaquel parc on p.Registro = parc.Registro join Articulo art on art.id_articulo = p.articulo " +
                "WHERE " + Criterio41 + " AND p.anaquel IN(SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio41 + " AND Usuario = parc.Usuario and usuario <> 'Cauditor')  " +
                "and p.articulo in (select  p.articulo from parcial p join Almacen alm on p.Almacen = RIGHT(alm.id_almacen, 1) join anaquel ana on p.Anaquel = id_anaquel  " +
                "join Articulo art on art.id_articulo = p.articulo join parcialanaquel parc on p.Registro = parc.Registro  " +
                "WHERE " + Criterio41 + " AND p.Cantidad > 0 AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE " + Criterio41 + " AND Usuario = 'CAuditor') AND parc.Usuario = 'CAuditor'  " +
                "group by p.Registro, alm.id_almacen, ana.clave, p.articulo, art.desc_super, p.Cantidad, p.FRegistro,parc.Usuario) " +
                "group by parc.Usuario ");

            while (TB.Read())
            {
                modificado = Convert.ToInt32(TB.GetValue(0));
                nombres = Convert.ToString(TB.GetValue(1));

                dgaComparativo.Rows.Add(nombres);

                //barras //

                Series serie = chart7.Series["Modificado"];
                serie.Points.Add(modificado);
            }

            TB.Close();
            chart7.Visible = true;
            chart7.Series[0].SmartLabelStyle.Enabled = false;
            int contador = 0;

            foreach (DataPoint dp in chart7.Series[0].Points)
            {
                dp.CustomProperties = "LabelStyle=Top";
                dp.Label = "#VAL";
            }

            chart7.Series[1].SmartLabelStyle.Enabled = false;
            foreach (DataPoint dp in chart7.Series[1].Points)
            {
                dp.CustomProperties = "LabelStyle=Top";
                dp.Label = "#VAL";
            }
        }



        /////////////////////////////
        ///
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea29 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend29 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series33 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series34 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea30 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend30 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series35 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea31 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend31 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series36 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea32 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend32 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series37 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea33 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend33 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series38 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea34 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend34 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series39 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea35 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend35 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series40 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnSinFiltro = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgaComparativo = new System.Windows.Forms.DataGridView();
            this.nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chart7 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnComparativo = new System.Windows.Forms.Button();
            this.chart6 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart5 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.dgaModif = new System.Windows.Forms.DataGridView();
            this.almacen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Modificados = new System.Windows.Forms.Button();
            this.PorcentajeModificado = new System.Windows.Forms.Label();
            this.lblPorcentajeModificado = new System.Windows.Forms.Label();
            this.contadoAuditor = new System.Windows.Forms.Label();
            this.chart4 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblContado = new System.Windows.Forms.Label();
            this.ArtModificado = new System.Windows.Forms.Label();
            this.lblModificado = new System.Windows.Forms.Label();
            this.chart3 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblAnaquel = new System.Windows.Forms.Label();
            this.labelPorAna = new System.Windows.Forms.Label();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.lblPor = new System.Windows.Forms.Label();
            this.lbltotalAnaquel = new System.Windows.Forms.Label();
            this.lblArtTotal = new System.Windows.Forms.Label();
            this.chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.labelAnaquel = new System.Windows.Forms.Label();
            this.labeltotalArt = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.labellblTotalAnaqueles = new System.Windows.Forms.Label();
            this.labelAnaContado = new System.Windows.Forms.Label();
            this.cmbAuditor = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalArticulos = new System.Windows.Forms.Label();
            this.lblTotalC = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnFiltro = new System.Windows.Forms.Button();
            this.cmbAlmacen = new System.Windows.Forms.ComboBox();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgaComparativo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgaModif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSinFiltro
            // 
            this.btnSinFiltro.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSinFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSinFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSinFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSinFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSinFiltro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnSinFiltro.Location = new System.Drawing.Point(720, 46);
            this.btnSinFiltro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSinFiltro.Name = "btnSinFiltro";
            this.btnSinFiltro.Size = new System.Drawing.Size(39, 36);
            this.btnSinFiltro.TabIndex = 48;
            this.btnSinFiltro.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSinFiltro.UseVisualStyleBackColor = false;
            this.btnSinFiltro.Click += new System.EventHandler(this.btnSinFiltro_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.White;
            this.groupBox3.Controls.Add(this.dgaComparativo);
            this.groupBox3.Controls.Add(this.chart7);
            this.groupBox3.Controls.Add(this.btnComparativo);
            this.groupBox3.Controls.Add(this.chart6);
            this.groupBox3.Controls.Add(this.chart5);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.btnCerrar);
            this.groupBox3.Controls.Add(this.dgaModif);
            this.groupBox3.Controls.Add(this.Modificados);
            this.groupBox3.Controls.Add(this.PorcentajeModificado);
            this.groupBox3.Controls.Add(this.lblPorcentajeModificado);
            this.groupBox3.Controls.Add(this.contadoAuditor);
            this.groupBox3.Controls.Add(this.chart4);
            this.groupBox3.Controls.Add(this.lblContado);
            this.groupBox3.Controls.Add(this.ArtModificado);
            this.groupBox3.Controls.Add(this.lblModificado);
            this.groupBox3.Controls.Add(this.chart3);
            this.groupBox3.Controls.Add(this.lblAnaquel);
            this.groupBox3.Controls.Add(this.labelPorAna);
            this.groupBox3.Controls.Add(this.lblPorcentaje);
            this.groupBox3.Controls.Add(this.lblPor);
            this.groupBox3.Controls.Add(this.lbltotalAnaquel);
            this.groupBox3.Controls.Add(this.lblArtTotal);
            this.groupBox3.Controls.Add(this.chart2);
            this.groupBox3.Controls.Add(this.labelAnaquel);
            this.groupBox3.Controls.Add(this.labeltotalArt);
            this.groupBox3.Controls.Add(this.chart1);
            this.groupBox3.Controls.Add(this.labellblTotalAnaqueles);
            this.groupBox3.Controls.Add(this.labelAnaContado);
            this.groupBox3.Controls.Add(this.cmbAuditor);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.btnSinFiltro);
            this.groupBox3.Controls.Add(this.lblTotalArticulos);
            this.groupBox3.Controls.Add(this.lblTotalC);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.btnFiltro);
            this.groupBox3.Controls.Add(this.cmbAlmacen);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(33, 15);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(1392, 596);
            this.groupBox3.TabIndex = 47;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Filtros";
            // 
            // dgaComparativo
            // 
            this.dgaComparativo.AllowUserToAddRows = false;
            this.dgaComparativo.AllowUserToDeleteRows = false;
            this.dgaComparativo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgaComparativo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nombre});
            this.dgaComparativo.Location = new System.Drawing.Point(1065, 169);
            this.dgaComparativo.Margin = new System.Windows.Forms.Padding(4);
            this.dgaComparativo.Name = "dgaComparativo";
            this.dgaComparativo.ReadOnly = true;
            this.dgaComparativo.RowHeadersWidth = 51;
            this.dgaComparativo.Size = new System.Drawing.Size(313, 390);
            this.dgaComparativo.TabIndex = 82;
            // 
            // nombre
            // 
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
            this.nombre.DefaultCellStyle = dataGridViewCellStyle17;
            this.nombre.HeaderText = "Nombre";
            this.nombre.MinimumWidth = 6;
            this.nombre.Name = "nombre";
            this.nombre.ReadOnly = true;
            this.nombre.Width = 188;
            // 
            // chart7
            // 
            chartArea29.Name = "ChartArea1";
            this.chart7.ChartAreas.Add(chartArea29);
            legend29.Name = "Legend1";
            this.chart7.Legends.Add(legend29);
            this.chart7.Location = new System.Drawing.Point(11, 107);
            this.chart7.Margin = new System.Windows.Forms.Padding(4);
            this.chart7.Name = "chart7";
            series33.ChartArea = "ChartArea1";
            series33.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StackedColumn;
            series33.Legend = "Legend1";
            series33.Name = "Modificado";
            series33.YValuesPerPoint = 4;
            series34.ChartArea = "ChartArea1";
            series34.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StackedColumn;
            series34.Legend = "Legend1";
            series34.Name = "Contados";
            this.chart7.Series.Add(series33);
            this.chart7.Series.Add(series34);
            this.chart7.Size = new System.Drawing.Size(1267, 459);
            this.chart7.TabIndex = 81;
            this.chart7.Text = "chart7";
            // 
            // btnComparativo
            // 
            this.btnComparativo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnComparativo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComparativo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComparativo.ForeColor = System.Drawing.Color.White;
            this.btnComparativo.Location = new System.Drawing.Point(1179, 44);
            this.btnComparativo.Margin = new System.Windows.Forms.Padding(4);
            this.btnComparativo.Name = "btnComparativo";
            this.btnComparativo.Size = new System.Drawing.Size(157, 37);
            this.btnComparativo.TabIndex = 80;
            this.btnComparativo.Text = "Comparativo";
            this.btnComparativo.UseVisualStyleBackColor = false;
            this.btnComparativo.Click += new System.EventHandler(this.BTNComparativo);
            // 
            // chart6
            // 
            chartArea30.Name = "ChartArea1";
            this.chart6.ChartAreas.Add(chartArea30);
            legend30.Name = "Legend1";
            this.chart6.Legends.Add(legend30);
            this.chart6.Location = new System.Drawing.Point(0, 112);
            this.chart6.Margin = new System.Windows.Forms.Padding(4);
            this.chart6.Name = "chart6";
            series35.ChartArea = "ChartArea1";
            series35.Legend = "Legend1";
            series35.Name = "Series1";
            this.chart6.Series.Add(series35);
            this.chart6.Size = new System.Drawing.Size(1337, 431);
            this.chart6.TabIndex = 79;
            this.chart6.Text = "chart6";
            // 
            // chart5
            // 
            chartArea31.Name = "ChartArea1";
            this.chart5.ChartAreas.Add(chartArea31);
            legend31.Name = "Legend1";
            this.chart5.Legends.Add(legend31);
            this.chart5.Location = new System.Drawing.Point(8, 112);
            this.chart5.Margin = new System.Windows.Forms.Padding(4);
            this.chart5.Name = "chart5";
            series36.ChartArea = "ChartArea1";
            series36.Legend = "Legend1";
            series36.Name = "Series1";
            this.chart5.Series.Add(series36);
            this.chart5.Size = new System.Drawing.Size(1337, 431);
            this.chart5.TabIndex = 78;
            this.chart5.Text = "chart5";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(976, 44);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 37);
            this.button2.TabIndex = 77;
            this.button2.Text = "Grafica Modificacion";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.btnGraficaModificado);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Yellow;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.button1.Location = new System.Drawing.Point(785, 44);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 37);
            this.button1.TabIndex = 76;
            this.button1.Text = "Grafica Anaqueles";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnCerrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnCerrar.Location = new System.Drawing.Point(872, 134);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(35, 32);
            this.btnCerrar.TabIndex = 75;
            this.btnCerrar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgaModif
            // 
            this.dgaModif.AllowUserToAddRows = false;
            this.dgaModif.AllowUserToDeleteRows = false;
            this.dgaModif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgaModif.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.almacen,
            this.clave,
            this.descripcion});
            this.dgaModif.Location = new System.Drawing.Point(244, 176);
            this.dgaModif.Margin = new System.Windows.Forms.Padding(4);
            this.dgaModif.Name = "dgaModif";
            this.dgaModif.ReadOnly = true;
            this.dgaModif.RowHeadersWidth = 51;
            this.dgaModif.Size = new System.Drawing.Size(792, 310);
            this.dgaModif.TabIndex = 74;
            // 
            // almacen
            // 
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
            this.almacen.DefaultCellStyle = dataGridViewCellStyle18;
            this.almacen.HeaderText = "Almacen";
            this.almacen.MinimumWidth = 6;
            this.almacen.Name = "almacen";
            this.almacen.ReadOnly = true;
            this.almacen.Width = 125;
            // 
            // clave
            // 
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
            this.clave.DefaultCellStyle = dataGridViewCellStyle19;
            this.clave.HeaderText = "Clave";
            this.clave.MinimumWidth = 6;
            this.clave.Name = "clave";
            this.clave.ReadOnly = true;
            this.clave.Width = 125;
            // 
            // descripcion
            // 
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.Black;
            this.descripcion.DefaultCellStyle = dataGridViewCellStyle20;
            this.descripcion.HeaderText = "Descripcion";
            this.descripcion.MinimumWidth = 6;
            this.descripcion.Name = "descripcion";
            this.descripcion.ReadOnly = true;
            this.descripcion.Width = 330;
            // 
            // Modificados
            // 
            this.Modificados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Modificados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Modificados.ForeColor = System.Drawing.Color.White;
            this.Modificados.Location = new System.Drawing.Point(759, 133);
            this.Modificados.Margin = new System.Windows.Forms.Padding(4);
            this.Modificados.Name = "Modificados";
            this.Modificados.Size = new System.Drawing.Size(116, 36);
            this.Modificados.TabIndex = 73;
            this.Modificados.Text = "Modificado";
            this.Modificados.UseVisualStyleBackColor = false;
            this.Modificados.Click += new System.EventHandler(this.Modificados_Click);
            // 
            // PorcentajeModificado
            // 
            this.PorcentajeModificado.AutoSize = true;
            this.PorcentajeModificado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PorcentajeModificado.Location = new System.Drawing.Point(683, 162);
            this.PorcentajeModificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PorcentajeModificado.Name = "PorcentajeModificado";
            this.PorcentajeModificado.Size = new System.Drawing.Size(21, 20);
            this.PorcentajeModificado.TabIndex = 72;
            this.PorcentajeModificado.Text = "--";
            // 
            // lblPorcentajeModificado
            // 
            this.lblPorcentajeModificado.AutoSize = true;
            this.lblPorcentajeModificado.BackColor = System.Drawing.Color.Transparent;
            this.lblPorcentajeModificado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPorcentajeModificado.Location = new System.Drawing.Point(487, 162);
            this.lblPorcentajeModificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPorcentajeModificado.Name = "lblPorcentajeModificado";
            this.lblPorcentajeModificado.Size = new System.Drawing.Size(190, 20);
            this.lblPorcentajeModificado.TabIndex = 71;
            this.lblPorcentajeModificado.Text = "Porcentaje Modificado : \r\n";
            // 
            // contadoAuditor
            // 
            this.contadoAuditor.AutoSize = true;
            this.contadoAuditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contadoAuditor.Location = new System.Drawing.Point(651, 110);
            this.contadoAuditor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.contadoAuditor.Name = "contadoAuditor";
            this.contadoAuditor.Size = new System.Drawing.Size(21, 20);
            this.contadoAuditor.TabIndex = 70;
            this.contadoAuditor.Text = "--";
            // 
            // chart4
            // 
            chartArea32.Name = "ChartArea1";
            this.chart4.ChartAreas.Add(chartArea32);
            legend32.Name = "Legend1";
            this.chart4.Legends.Add(legend32);
            this.chart4.Location = new System.Drawing.Point(477, 193);
            this.chart4.Margin = new System.Windows.Forms.Padding(4);
            this.chart4.Name = "chart4";
            this.chart4.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Fire;
            series37.ChartArea = "ChartArea1";
            series37.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series37.Legend = "Legend1";
            series37.Name = "Series1";
            this.chart4.Series.Add(series37);
            this.chart4.Size = new System.Drawing.Size(420, 345);
            this.chart4.TabIndex = 69;
            this.chart4.Text = "chart4";
            // 
            // lblContado
            // 
            this.lblContado.AutoSize = true;
            this.lblContado.BackColor = System.Drawing.Color.Transparent;
            this.lblContado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblContado.Location = new System.Drawing.Point(487, 110);
            this.lblContado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContado.Name = "lblContado";
            this.lblContado.Size = new System.Drawing.Size(158, 20);
            this.lblContado.TabIndex = 68;
            this.lblContado.Text = "Articulos contados :\r\n";
            // 
            // ArtModificado
            // 
            this.ArtModificado.AutoSize = true;
            this.ArtModificado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ArtModificado.Location = new System.Drawing.Point(673, 138);
            this.ArtModificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ArtModificado.Name = "ArtModificado";
            this.ArtModificado.Size = new System.Drawing.Size(21, 20);
            this.ArtModificado.TabIndex = 67;
            this.ArtModificado.Text = "--";
            // 
            // lblModificado
            // 
            this.lblModificado.AutoSize = true;
            this.lblModificado.BackColor = System.Drawing.Color.Transparent;
            this.lblModificado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblModificado.Location = new System.Drawing.Point(488, 137);
            this.lblModificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModificado.Name = "lblModificado";
            this.lblModificado.Size = new System.Drawing.Size(185, 20);
            this.lblModificado.TabIndex = 66;
            this.lblModificado.Text = "Articulos modificados : \r\n";
            // 
            // chart3
            // 
            chartArea33.Name = "ChartArea1";
            this.chart3.ChartAreas.Add(chartArea33);
            legend33.Name = "Legend1";
            this.chart3.Legends.Add(legend33);
            this.chart3.Location = new System.Drawing.Point(0, 107);
            this.chart3.Margin = new System.Windows.Forms.Padding(4);
            this.chart3.Name = "chart3";
            series38.ChartArea = "ChartArea1";
            series38.Legend = "Legend1";
            series38.Name = "Series1";
            this.chart3.Series.Add(series38);
            this.chart3.Size = new System.Drawing.Size(1337, 431);
            this.chart3.TabIndex = 65;
            this.chart3.Text = "chart3";
            // 
            // lblAnaquel
            // 
            this.lblAnaquel.AutoSize = true;
            this.lblAnaquel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnaquel.Location = new System.Drawing.Point(1136, 164);
            this.lblAnaquel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAnaquel.Name = "lblAnaquel";
            this.lblAnaquel.Size = new System.Drawing.Size(21, 20);
            this.lblAnaquel.TabIndex = 64;
            this.lblAnaquel.Text = "--";
            // 
            // labelPorAna
            // 
            this.labelPorAna.AutoSize = true;
            this.labelPorAna.BackColor = System.Drawing.Color.Transparent;
            this.labelPorAna.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelPorAna.Location = new System.Drawing.Point(935, 164);
            this.labelPorAna.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPorAna.Name = "labelPorAna";
            this.labelPorAna.Size = new System.Drawing.Size(192, 20);
            this.labelPorAna.TabIndex = 63;
            this.labelPorAna.Text = "Porcentaje de Anaquel : \r\n";
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPorcentaje.Location = new System.Drawing.Point(203, 170);
            this.lblPorcentaje.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(21, 20);
            this.lblPorcentaje.TabIndex = 62;
            this.lblPorcentaje.Text = "--";
            // 
            // lblPor
            // 
            this.lblPor.AutoSize = true;
            this.lblPor.BackColor = System.Drawing.Color.Transparent;
            this.lblPor.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPor.Location = new System.Drawing.Point(4, 169);
            this.lblPor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPor.Name = "lblPor";
            this.lblPor.Size = new System.Drawing.Size(191, 20);
            this.lblPor.TabIndex = 61;
            this.lblPor.Text = "Porcentaje de articulos :";
            // 
            // lbltotalAnaquel
            // 
            this.lbltotalAnaquel.AutoSize = true;
            this.lbltotalAnaquel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalAnaquel.Location = new System.Drawing.Point(1112, 111);
            this.lbltotalAnaquel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltotalAnaquel.Name = "lbltotalAnaquel";
            this.lbltotalAnaquel.Size = new System.Drawing.Size(21, 20);
            this.lbltotalAnaquel.TabIndex = 60;
            this.lbltotalAnaquel.Text = "--";
            // 
            // lblArtTotal
            // 
            this.lblArtTotal.AutoSize = true;
            this.lblArtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArtTotal.Location = new System.Drawing.Point(160, 108);
            this.lblArtTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblArtTotal.Name = "lblArtTotal";
            this.lblArtTotal.Size = new System.Drawing.Size(21, 20);
            this.lblArtTotal.TabIndex = 59;
            this.lblArtTotal.Text = "--";
            // 
            // chart2
            // 
            chartArea34.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(chartArea34);
            legend34.Name = "Legend1";
            this.chart2.Legends.Add(legend34);
            this.chart2.Location = new System.Drawing.Point(925, 194);
            this.chart2.Margin = new System.Windows.Forms.Padding(4);
            this.chart2.Name = "chart2";
            series39.ChartArea = "ChartArea1";
            series39.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series39.Legend = "Legend1";
            series39.Name = "Series1";
            this.chart2.Series.Add(series39);
            this.chart2.Size = new System.Drawing.Size(420, 345);
            this.chart2.TabIndex = 58;
            this.chart2.Text = "chart2";
            // 
            // labelAnaquel
            // 
            this.labelAnaquel.AutoSize = true;
            this.labelAnaquel.BackColor = System.Drawing.Color.Transparent;
            this.labelAnaquel.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelAnaquel.Location = new System.Drawing.Point(935, 111);
            this.labelAnaquel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelAnaquel.Name = "labelAnaquel";
            this.labelAnaquel.Size = new System.Drawing.Size(167, 20);
            this.labelAnaquel.TabIndex = 57;
            this.labelAnaquel.Text = "Total de  Anaqueles :\r\n";
            // 
            // labeltotalArt
            // 
            this.labeltotalArt.AutoSize = true;
            this.labeltotalArt.BackColor = System.Drawing.Color.Transparent;
            this.labeltotalArt.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labeltotalArt.Location = new System.Drawing.Point(4, 108);
            this.labeltotalArt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeltotalArt.Name = "labeltotalArt";
            this.labeltotalArt.Size = new System.Drawing.Size(150, 20);
            this.labeltotalArt.TabIndex = 56;
            this.labeltotalArt.Text = "Total de Articulos :";
            // 
            // chart1
            // 
            chartArea35.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea35);
            legend35.Name = "Legend1";
            this.chart1.Legends.Add(legend35);
            this.chart1.Location = new System.Drawing.Point(11, 198);
            this.chart1.Margin = new System.Windows.Forms.Padding(4);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series40.ChartArea = "ChartArea1";
            series40.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series40.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series40.Legend = "Legend1";
            series40.Name = "Series1";
            this.chart1.Series.Add(series40);
            this.chart1.Size = new System.Drawing.Size(437, 345);
            this.chart1.TabIndex = 55;
            this.chart1.Text = "chart1";
            // 
            // labellblTotalAnaqueles
            // 
            this.labellblTotalAnaqueles.AutoSize = true;
            this.labellblTotalAnaqueles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labellblTotalAnaqueles.Location = new System.Drawing.Point(1116, 139);
            this.labellblTotalAnaqueles.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labellblTotalAnaqueles.Name = "labellblTotalAnaqueles";
            this.labellblTotalAnaqueles.Size = new System.Drawing.Size(21, 20);
            this.labellblTotalAnaqueles.TabIndex = 54;
            this.labellblTotalAnaqueles.Text = "--";
            // 
            // labelAnaContado
            // 
            this.labelAnaContado.AutoSize = true;
            this.labelAnaContado.BackColor = System.Drawing.Color.Transparent;
            this.labelAnaContado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelAnaContado.Location = new System.Drawing.Point(936, 138);
            this.labelAnaContado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelAnaContado.Name = "labelAnaContado";
            this.labelAnaContado.Size = new System.Drawing.Size(175, 20);
            this.labelAnaContado.TabIndex = 53;
            this.labelAnaContado.Text = "Anaqueles contados : \r\n";
            // 
            // cmbAuditor
            // 
            this.cmbAuditor.FormattingEnabled = true;
            this.cmbAuditor.Location = new System.Drawing.Point(51, 53);
            this.cmbAuditor.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAuditor.Name = "cmbAuditor";
            this.cmbAuditor.Size = new System.Drawing.Size(355, 28);
            this.cmbAuditor.TabIndex = 51;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(51, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 50;
            this.label1.Text = "Auditor:";
            // 
            // lblTotalArticulos
            // 
            this.lblTotalArticulos.AutoSize = true;
            this.lblTotalArticulos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalArticulos.Location = new System.Drawing.Point(219, 139);
            this.lblTotalArticulos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalArticulos.Name = "lblTotalArticulos";
            this.lblTotalArticulos.Size = new System.Drawing.Size(21, 20);
            this.lblTotalArticulos.TabIndex = 8;
            this.lblTotalArticulos.Text = "--";
            // 
            // lblTotalC
            // 
            this.lblTotalC.AutoSize = true;
            this.lblTotalC.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalC.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalC.Location = new System.Drawing.Point(4, 138);
            this.lblTotalC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalC.Name = "lblTotalC";
            this.lblTotalC.Size = new System.Drawing.Size(208, 20);
            this.lblTotalC.TabIndex = 27;
            this.lblTotalC.Text = "Total de Articulos Auditor :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(428, 31);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 20);
            this.label11.TabIndex = 25;
            this.label11.Text = "Almacen:";
            // 
            // btnFiltro
            // 
            this.btnFiltro.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnFiltro.Location = new System.Drawing.Point(588, 46);
            this.btnFiltro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFiltro.Name = "btnFiltro";
            this.btnFiltro.Size = new System.Drawing.Size(127, 37);
            this.btnFiltro.TabIndex = 16;
            this.btnFiltro.Text = "Filtrar";
            this.btnFiltro.UseVisualStyleBackColor = false;
            this.btnFiltro.Click += new System.EventHandler(this.btnFiltro_Click);
            // 
            // cmbAlmacen
            // 
            this.cmbAlmacen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbAlmacen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAlmacen.FormattingEnabled = true;
            this.cmbAlmacen.Items.AddRange(new object[] {
            "",
            "Super",
            "Mayoreo",
            "Merma"});
            this.cmbAlmacen.Location = new System.Drawing.Point(428, 53);
            this.cmbAlmacen.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAlmacen.Name = "cmbAlmacen";
            this.cmbAlmacen.Size = new System.Drawing.Size(125, 26);
            this.cmbAlmacen.TabIndex = 1;
            // 
            // Estadisticas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 613);
            this.Controls.Add(this.groupBox3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Estadisticas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Estadisticas_Conteo";
            this.Load += new System.EventHandler(this.Conteos_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgaComparativo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgaModif)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }


        private System.Windows.Forms.Button btnSinFiltro;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblTotalArticulos;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnFiltro;
        private System.Windows.Forms.ComboBox cmbAlmacen;
        private System.Windows.Forms.Label lblTotalC;
        private System.Windows.Forms.ComboBox cmbAuditor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labellblTotalAnaqueles;
        private System.Windows.Forms.Label labelAnaContado;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private System.Windows.Forms.Label labelAnaquel;
        private System.Windows.Forms.Label labeltotalArt;
        private System.Windows.Forms.Label lblArtTotal;
        private System.Windows.Forms.Label lbltotalAnaquel;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Label lblPor;
        private System.Windows.Forms.Label lblAnaquel;
        private System.Windows.Forms.Label labelPorAna;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart3;
        private System.Windows.Forms.Label PorcentajeModificado;
        private System.Windows.Forms.Label lblPorcentajeModificado;
        private System.Windows.Forms.Label contadoAuditor;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart4;
        private System.Windows.Forms.Label lblContado;
        private System.Windows.Forms.Label ArtModificado;
        private System.Windows.Forms.Label lblModificado;
        private System.Windows.Forms.Button Modificados;
        private System.Windows.Forms.DataGridView dgaModif;
        private System.Windows.Forms.DataGridViewTextBoxColumn almacen;
        private System.Windows.Forms.DataGridViewTextBoxColumn clave;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart6;
        private System.Windows.Forms.Button btnComparativo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart7;
        private System.Windows.Forms.DataGridView dgaComparativo;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre;
    }
}