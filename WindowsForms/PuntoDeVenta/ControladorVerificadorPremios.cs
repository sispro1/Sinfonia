using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorVerificadorPremios
    {
        ControladorPrecios ctlPrecios;
        ControladorPremios ctlPremios;
        ControladorEscaner ctlEscaner;
        ControladorArticulosPuntoVenta ctlAPV;
        IArticuloInfoGeneralABC iArticulo;
        IVariablesConfiguracion iVariables;
        IUnidadesDeMedida iUnidad;
        IArticuloAdicionalesABC iAA;
        public ControladorVerificadorPremios(ControladorPrecios _ctlPrecios, ControladorEscaner _ctlEscaner, ControladorArticulosPuntoVenta _ctlAPV, IArticuloInfoGeneralABC _iArticulo, IVariablesConfiguracion _iVariables, IUnidadesDeMedida _iUnidad, IArticuloAdicionalesABC _iAA)
        {
            //ctlPrecios = _ctlPrecios;
            //ctlEscaner = _ctlEscaner;
            //ctlAPV = _ctlAPV;
            //this.iArticulo = _iArticulo;
            //this.iVariables = _iVariables;
            //this.iUnidad = _iUnidad;
            //this.iAA = _iAA;
        }

        public ControladorVerificadorPremios(ControladorPremios _ctlPremios)
        {
            ctlPremios = _ctlPremios;
            //ctlEscaner = _ctlEscaner;
            //ctlAPV = _ctlAPV;
            //this.iArticulo = _iArticulo;
            //this.iVariables = _iVariables;
            //this.iUnidad = _iUnidad;
            //this.iAA = _iAA;
        }
        public void cargarForm() {
            WFVerificadorPremios verificadorPremios = new WFVerificadorPremios(ctlPremios);
            verificadorPremios.StartPosition = FormStartPosition.CenterScreen;
            verificadorPremios.ShowDialog();
        }

    }
}
