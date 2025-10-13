using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FunGenerales;

namespace WindowsForms.Auditoria
{
    //   public partial class Conteos : Form
    //   {
    //	private string IDAuditoria = "";
    //    private string fam         = "";
    //       SqlDataReader TB;

    //       public Conteos(string IDAuditoria)
    //       {
    //           InitializeComponent();
    //           this.IDAuditoria = IDAuditoria;
    //       }

    //	public Conteos(string IDAuditoria, string fam)
    //	{
    //		InitializeComponent();
    //		this.IDAuditoria = IDAuditoria;
    //		this.fam         = fam;
    //	}

    //	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    //	{
    //		if (keyData == Keys.Escape)
    //		{
    //			this.Close();
    //			return true;
    //		}

    //		return base.ProcessCmdKey(ref msg, keyData);
    //	}

    //	private void Conteos_Load(object sender, EventArgs e)
    //       {
    //		var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
    //		this.Icon = Icon.FromHandle(bmp.GetHicon());

    //		try
    //		{
    //			if (fam.Length > 0)
    //			{
    //				TB =
    //					BD.Tabla(
    //						"select p.registro,alm.clave,ana.clave,a.clave,articulo,a.desc_mayoreo,p.Cantidad,p.FRegistro from parcial p " +
    //						"join almacen alm on p.Almacen = id_almacen " +
    //						"join anaquel ana on p.Anaquel = id_anaquel " +
    //						"join articulo a on p.Articulo = id_articulo " +
    //						"join familia fam on a.id_familia = fam.id_familia " +
    //						"WHERE Auditoria=" + IDAuditoria + " AND fam.clave= '" + fam + "' ORDER BY Articulo, Almacen");
    //			}
    //			else
    //			{
    //				TB = BD.Tabla("select p.registro, alm.clave, ana.clave,a.clave,Articulo,a.desc_mayoreo, p.Cantidad, p.FRegistro from parcial p " +
    //								"join almacen alm on p.Almacen = id_almacen " +
    //								"join anaquel ana on p.Anaquel = id_anaquel " +
    //								"join articulo a on p.Articulo = id_articulo " +
    //								"WHERE Auditoria=" + IDAuditoria + "  ORDER BY Articulo, Almacen ");

    //			}

    //			while (TB.Read()) dgrA.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), TB.GetValue(6), TB.GetValue(7));
    //			TB.Close();
    //			Funciones.DG(dgrA);
    //		}
    //		catch (Exception)
    //		{
    //			MessageBox.Show("No se pudo generar la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //		}
    //       }

    //	private void dgrA_CellClick(object sender, DataGridViewCellEventArgs e)
    //	{
    //		try
    //		{
    //			string reg = dgrA.CurrentRow.Cells[0].Value.ToString();
    //			string alm = dgrA.CurrentRow.Cells[1].Value.ToString();

    //			dgrC.Rows.Clear();
    //			TB = BD.Tabla("SELECT FRegistro,Tipo,ana.clave,Anterior,Actual, Actual - (Anterior),Latitud, " +
    //						  "Longitud,Usuario FROM parcialanaquel pa INNER JOIN anaquel ana ON pa.anaquel = ana.id_anaquel " +
    //						  "WHERE Registro = " + reg + " ORDER BY Id");
    //			while (TB.Read()) dgrC.Rows.Add(Convert.ToDateTime(TB.GetValue(0)), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), TB.GetValue(6), TB.GetValue(7), TB.GetValue(8));
    //			TB.Close();
    //			Funciones.DG(dgrC);
    //		}
    //		catch (Exception)
    //		{
    //			MessageBox.Show("No se pudo generar la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //		}
    //	}
    //}


    public partial class Conteos : Form
    {
        private string IDAuditoria = "";
        private string fam = "";
        SqlDataReader TB;
        //int idAlmacen;
        string idAnaquel;

        public Conteos(string IDAuditoria, string fam = "")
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
            this.Top = 0;
            this.Left = 0;
            BD.FCombo(cmbAnaquel, "SELECT clave FROM anaquel ORDER BY clave");
            BD.FCombo(cmbAuditor, "SELECT DISTINCT Usuario FROM parcialanaquel WHERE Auditoria='" + IDAuditoria + "' ORDER BY Usuario");
            Filtrar();
        }

        private void dgrA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string reg = dgrA.CurrentRow.Cells[0].Value.ToString();
                string alm = dgrA.CurrentRow.Cells[1].Value.ToString();

                string anaquel = dgrA.CurrentRow.Cells[2].Value.ToString();

                string auditor = cmbAuditor.Text;
                string criterio = "";


                criterio = auditor.Equals("") ? "" : "AND Usuario = '" + auditor + "'";
                //criterio += anaquel.Equals("") ? "" : "AND ana.clave = '" + anaquel + "'";


                if (criterio.Equals(""))
                {
                    dgrC.Rows.Clear();
                    TB = BD.Tabla("SELECT FRegistro,Tipo,ana.clave,Anterior,Actual, Actual - (Anterior),  LEFT (Latitud,7), " +
                                  "LEFT (Longitud,7),Usuario FROM parcialanaquel pa INNER JOIN anaquel ana ON pa.anaquel = ana.id_anaquel " +
                                  "WHERE Registro = " + reg + " AND ana.clave = '" + anaquel + "' ORDER BY Id");
                    while (TB.Read()) dgrC.Rows.Add(Convert.ToDateTime(TB.GetValue(0)), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), TB.GetValue(6), TB.GetValue(7), TB.GetValue(8));
                    TB.Close();
                    Funciones.DG(dgrC);
                }
                else
                {
                    dgrC.Rows.Clear();
                    TB = BD.Tabla("SELECT FRegistro,Tipo,ana.clave,Anterior,Actual, Actual - (Anterior),  LEFT (Latitud,7), " +
                                  "LEFT (Longitud,7),Usuario FROM parcialanaquel pa INNER JOIN anaquel ana ON pa.anaquel = ana.id_anaquel " +
                                  "WHERE Registro = " + reg + " " + criterio + " ORDER BY Id");
                    while (TB.Read()) dgrC.Rows.Add(Convert.ToDateTime(TB.GetValue(0)), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), TB.GetValue(6), TB.GetValue(7), TB.GetValue(8));
                    TB.Close();
                    Funciones.DG(dgrC);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void Filtrar()
        {
            dgrA.Rows.Clear();
            dgrC.Rows.Clear();

            string Criterio = "p.Auditoria='" + IDAuditoria + "'";
            if (!cmbAlmacen.Text.Equals("")) Criterio += " AND alma.id_almacen ='" + cmbAlmacen.SelectedIndex.ToString() + "'";
            if (!cmbAnaquel.Text.Equals("")) Criterio += " AND ana.clave ='" + idAnaquel + "'";
            if (!txtClave.Text.Equals("")) Criterio += " AND art.clave LIKE '" + txtClave.Text + "%'";
            if (chkC0.Checked) Criterio += " AND p.Cantidad > 0";
            if (!cmbAuditor.Text.Equals("")) Criterio += " AND p.anaquel IN (SELECT DISTINCT anaquel FROM parcialanaquel WHERE p.Auditoria='" + IDAuditoria + "' AND Usuario='" + cmbAuditor.Text + "') and p.Registro IN (SELECT DISTINCT Registro FROM parcialanaquel WHERE Auditoria='" + IDAuditoria + "' AND Usuario='" + cmbAuditor.Text + "') ";
            if (!cmbEnvio.Text.Equals("")) Criterio += " AND p.NEnvio='" + cmbEnvio.Text + "'";

            TB = BD.Tabla("select p.Registro,alma.id_almacen,ana.clave,art.clave,art.id_articulo,art.desc_super,p.Cantidad, p.FRegistro, p.NEnvio " +
                    "from parcial p " +
                    "join almacen alma on alma.id_almacen = p.Almacen " +
                    "join anaquel ana on ana.id_anaquel = p.Anaquel " +
                    "join articulo art on art.id_articulo = p.Articulo " +
                    "WHERE " + Criterio + " ORDER BY art.clave, alma.id_almacen ");
            
            while (TB.Read()) dgrA.Rows.Add(TB.GetValue(0), TB.GetValue(1), TB.GetValue(2), TB.GetValue(3), TB.GetValue(4), TB.GetValue(5), TB.GetValue(6), TB.GetValue(7), TB.GetValue(8));
            TB.Close();
            lblTotalCoincidencias.Text = dgrA.Rows.Count.ToString();
            Funciones.DG(dgrA);

        }

        private void cmbAnaquel_SelectedIndexChanged(object sender, EventArgs e)
        {
            idAnaquel = "";
            if (!cmbAnaquel.Text.Equals(""))
            {
                TB = BD.Tabla("SELECT clave FROM anaquel WHERE clave='" + cmbAnaquel.Text + "'", true, true);
                idAnaquel = TB.GetValue(0).ToString();
                TB.Close();
            }
        }

        private void btnSinFiltro_Click(object sender, EventArgs e)
        {
            cmbAnaquel.SelectedIndex = 0;
            cmbAlmacen.SelectedIndex = 0;
            txtClave.Text = "";
            chkC0.Checked = false;
            cmbAuditor.Text = "";
            cmbEnvio.Text = "";
        }

        private void cmbAuditor_SelectedIndexChanged(object sender, EventArgs e)
        {
            BD.FCombo(cmbEnvio, "SELECT DISTINCT NEnvio FROM parcial WHERE Registro IN (SELECT DISTINCT Registro FROM parcialanaquel WHERE auditoria='" + IDAuditoria + "' and Usuario='" + cmbAuditor.Text + "')");
        }
    }

}