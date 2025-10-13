using Core.Modelos;
using FabricaEnlaceBanco.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Catalogo
{
    public class CargaLlavesBancomer
    {
        IEnlaceBancomer iEnlace;
        public CargaLlavesBancomer(IEnlaceBancomer _iEnlace) {
            iEnlace = _iEnlace;
        }

        public void realizarCargaLlaves(){
            DialogResult dRes = MessageBox.Show("¿Está seguro que quiere realizar la carga de llaves?", "Cargar llaves", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                Result<string> res = iEnlace.cargarLlaves();
                if (res.isSuccess()) {
                    MessageBox.Show(res.getResult(), "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }else{
                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
