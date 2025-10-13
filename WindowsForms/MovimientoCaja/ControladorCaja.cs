using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.MovimientoCaja
{
    public class ControladorCaja
    {
        ICajaRepositorio iCR;
        int idCaja;
        public ControladorCaja(ICajaRepositorio _iCR, int _idCaja)
        {
            this.iCR = _iCR;
            this.idCaja = _idCaja;
        }
        public bool mostrarHabilitar() {
            Result<Caja> res = iCR.consultarPorId(idCaja);
            if (res.isSuccess())
            {
                Caja c = res.getResult();
                if (c.enUsoPV)
                {
                    return true;
                }
                else {
                    return false;
                }
            }
            else {
                Error error = res.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return false;
            }
        }
        public int mostrarFormHabilitar()
        {
            Result<Caja> res = iCR.consultarPorId(idCaja);
            if (res.isSuccess())
            {
                Caja c = res.getResult();
                if (c.habilitada)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                Error error = res.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return -1;
            }
        }
    }
}
