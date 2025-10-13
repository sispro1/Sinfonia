using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFBancoPV : Form
    {
        IBancoABC iBanco;
        public delegate void delegadoEntero(int idBanco);
        public event delegadoEntero bancoSeleccionado;
        public WFBancoPV(IBancoABC _iBanco)
        {
            InitializeComponent();
            iBanco = _iBanco;
        }
        public bool inicializarDatos() {
            return llenarCombo();
        }
        private bool llenarCombo() {
            Result<List<Banco>> resBancos = iBanco.consultarCatalogoCompleto();
            if (resBancos.isSuccess()) {
                List<Banco> bancos = resBancos.getResult();
                if (bancos.Count > 0)
                {
                    bancos.Insert(0, new Banco(0, "-- Seleccione -- ", false, DateTime.Now, false));
                    cmbBancos.DataSource = bancos;
                    cmbBancos.ValueMember = "idBanco";
                    cmbBancos.DisplayMember = "descripcion";
                    cmbBancos.SelectedValue = 0;
                    return true;
                }
                else {
                    return false;
                }

            }
            else
            {
                return false;
            }
        }

        private void cmbBancosKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                int idBanco = Convert.ToInt32(cmbBancos.SelectedValue);
                if (idBanco != 0)
                {
                    bancoSeleccionado(idBanco);
                    this.Close();
                }
                else {
                    MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Banco"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
