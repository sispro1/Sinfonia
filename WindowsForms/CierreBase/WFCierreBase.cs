using Core.Auxiliares;
using Repositorio.CierreBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using System.Threading;
using Repositorio.Monitoreo;

namespace WindowsForms.CierreBase
{
    public partial class WFCierreBase : WindowsFormMonitoreable
    {
        static BackgroundWorker bw;
        ControladorCierreBase control; 

        public WFCierreBase()
        {
            InitializeComponent();
        }

        private void WFCierreBase_Load(object sender, EventArgs e)
        {
            var bmp                = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon              = Icon.FromHandle(bmp.GetHicon());
            this.pbProcess.Minimum = 0;
            this.pbProcess.Maximum = 10;
            this.control           = new ControladorCierreBase(new DAOCierreBase(), new DAOEvMon());
        }

        private void toggle(CheckBox chk1, CheckBox chk2)
        {
            if (chk1.Checked)
            {
                chk2.Checked = !chk1.Checked;
            }
        }

        private void checkBox_Click(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox) sender;
            switch(chk.Name)
            {
                case "chkOfertasSinVigencia":
                    this.chkTodasOfertas.Checked = false;
                    this.chkNingunaOferta.Checked = false;
                    break;
                case "chkTodasOfertas":
                    this.chkOfertasSinVigencia.Checked = false;
                    this.chkNingunaOferta.Checked = false;
                    break;
                case "chkNingunaOferta":
                    this.chkTodasOfertas.Checked = false;
                    this.chkOfertasSinVigencia.Checked = false;
                    break;
                case "chkPromoSinVigencia":
                    this.chkTodasPromos.Checked = false;
                    this.chkNingunaPromocion.Checked = false;
                    break;
                case "chkTodasPromos":
                    this.chkPromoSinVigencia.Checked = false;
                    this.chkNingunaPromocion.Checked = false;
                    break;
                case "chkNingunaPromocion":
                    this.chkPromoSinVigencia.Checked = false;
                    this.chkTodasPromos.Checked = false;
                    break;
                case "chkPretransferencias":
                    toggle(chk, chkPretransferenciasIngresadas);
                    break;
                case "chkPretransferenciasIngresadas":
                    toggle(chk, chkPretransferencias);
                    break;
                case "chkOrdenesCompra":
                    toggle(chk, chkOrdenesIngresadas);
                    break;
                case "chkOrdenesIngresadas":
                    toggle(chk, chkOrdenesCompra);
                    break;
                case "chkTodasCotizaciones":
                    this.chkNingunaCotizacion.Checked = false;
                    this.chkCotizacionesAntes.Checked = false;
                    this.dpCotizaciones.Enabled = false;
                    break;
                case "chkNingunaCotizacion":
                    this.chkTodasCotizaciones.Checked = false;
                    this.chkCotizacionesAntes.Checked = false;
                    this.dpCotizaciones.Enabled = false;
                    break;
                case "chkCotizacionesAntes":
                    this.chkTodasCotizaciones.Checked = false;
                    this.chkNingunaCotizacion.Checked = false;
                    this.dpCotizaciones.Enabled = true;
                    break;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (this.control.procesoTerminado)
            {
                var mensaje = this.control.mensaje;
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (this.validarFormulario())
            {   
                String mensaje = "Por favor confirme que desea hacer cierre de base";
                DialogResult dRes = MessageBox.Show(mensaje, "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (dRes == DialogResult.OK)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cierre, EsquemaPermisos.alta, "Autorización de Cierre de Base");
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
                    {
                        if (autorizacion)
                        {
                            prepararCierre();
                        }
                    });
                    control.verificaAutorizacion();
                }
            }
        }

        private void habilitarBoton(Button btn, bool habilitar)
        {
            btn.Enabled = habilitar;
            if (habilitar)
            {
                btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            }
            else
            {
                btn.BackColor = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void prepararCierre()
        {
            ControladorCierreBase control = new ControladorCierreBase(new DAOCierreBase(), new DAOEvMon());
            var resp = control.prevalidarCierre();
            if (resp == "OK")
            {
                this.prepararWorker();
            }
            else
            {
                MessageBox.Show(resp, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void prepararWorker()
        {
            bw = null;
            bw = new BackgroundWorker();
            bw.WorkerReportsProgress = true;
            bw.WorkerSupportsCancellation = false;
            bw.DoWork += realizarCierreEnBackground;
            bw.ProgressChanged += reportarProgresoEnUI;
            bw.RunWorkerCompleted += manejarTerminoCierre;
            bw.RunWorkerAsync();     
        }

        private void realizarCierreEnBackground(object sender, DoWorkEventArgs e)
        {
            var msg = "Eliminando Ofertas";

            // Eliminar Ofertas            
            bw.ReportProgress(0, msg);
            int config = 3;
            if (!chkNingunaOferta.Checked)
            { config = chkOfertasSinVigencia.Checked ? 1 : 2; }
            var resp = control.eliminarOfertas(config);

            // Eliminar Promociones
            msg = resp + "\n Eliminando Promociones";
            bw.ReportProgress(1, msg);
            config = 3;
            if (!chkNingunaPromocion.Checked)
            { config = chkPromoSinVigencia.Checked ? 1 : 2; }
            resp = control.eliminarPromociones(config);

            // Eliminar Bitacoras
            msg = resp + "\n Eliminando Bitácoras";      
            bw.ReportProgress(2, msg);
            int confAuto = this.chkBitacoraAut.Checked ? 1 : 0;
            int confImpr = this.chkBitacoraImpr.Checked ? 1 : 0;
            resp = control.eliminarBitacoras(confImpr, confAuto);


            // Eliminar Pretransferencias
            msg = resp + "\n Eliminando Pretrasnferencias";
            bw.ReportProgress(3, msg);
            int confPre = this.chkPretransferencias.Checked ? 1 : 2;
            resp = control.eliminarPretransferencias(confPre);

            // Eliminar Ordenes de Compra
            msg = resp + "\n Eliminando Ordenes de Compra";
            bw.ReportProgress(4, msg);
            int confOrd = this.chkOrdenesCompra.Checked ? 1 : 2;
            resp = control.eliminarOrdenesCompra(confOrd);

            // Eliminar Cotizaciones
            msg = resp + "\n Eliminando Cotizaciones";
            bw.ReportProgress(5, msg);
            int configCot = 3;
            DateTime date = this.dpCotizaciones.Value;
            if (!this.chkCotizacionesAntes.Checked)
            { configCot = this.chkTodasCotizaciones.Checked ? 1 : 2; }
            resp = control.eliminarCotizaciones(configCot, date);


            // Eliminar Premovimientos
            msg = resp + "\n Eliminando Premovimientos";
            bw.ReportProgress(6, msg);
            resp = control.eliminarPremovimientos();


            // Eliminar Movimientos
            msg = resp + "\n Eliminando Movimientos de Caja";
            bw.ReportProgress(7, msg);
            resp = control.eliminarMovimientos();

            // Eliminar Artículos Inactivos
            msg = resp + "\n Eliminando Artículos Inactivos";
            bw.ReportProgress(8, msg);
            int configArt = this.chkArticulos.Checked ? 1 : 2;
            resp = control.eliminarArticulosInactivos(configArt);

            msg = resp + "\n Eliminando monitoreos";
            bw.ReportProgress(9, msg);
            resp = control.eliminarMonitoreo();
            

            // Terminó
            msg = resp + "\n Proceso terminado";
            bw.ReportProgress(10, msg);
        }

        private void reportarProgresoEnUI(object sender, ProgressChangedEventArgs e)
        {
            int progress = e.ProgressPercentage;
            String message = Convert.ToString(e.UserState);

            if (progress == 0)
            {
                this.btnAceptar.Enabled = false;
                this.btnCancelar.Enabled = false;
                this.chkOfertasSinVigencia.Enabled = false;
                this.chkTodasOfertas.Enabled = false;
                this.chkNingunaOferta.Enabled = false;
                this.chkPromoSinVigencia.Enabled = false;
                this.chkTodasPromos.Enabled = false;
                this.chkNingunaPromocion.Enabled = false;
                this.chkBitacoraImpr.Enabled = false;
                this.chkBitacoraAut.Enabled = false;
                this.chkPretransferencias.Enabled = false;
                this.chkPretransferenciasIngresadas.Enabled = false;
                this.chkOrdenesCompra.Enabled = false;
                this.chkOrdenesIngresadas.Enabled = false;
                this.chkNingunaCotizacion.Enabled = false;
                this.chkTodasCotizaciones.Enabled = false;
                this.chkCotizacionesAntes.Enabled = false;
                this.dpCotizaciones.Enabled = false;
                this.chkArticulos.Enabled = false;
            }

            this.pbProcess.Value = progress;
            lbProcess.Text = message;
        }

        private void manejarTerminoCierre(object sender, RunWorkerCompletedEventArgs e)
        {
            btnCancelar.Enabled = true;
            this.pbProcess.Value = 9;

            this.btnAceptar.Enabled = true;
            this.btnCancelar.Enabled = true;

            if (this.control.exito)
            {
                this.lbProcess.Text = "Proceso termiando exitósamente";
                this.btnAceptar.Text = "Terminado";
            }
            else
            {
                this.lbProcess.Text = "Terminado con Errores";
                this.btnAceptar.Text = "Ver Reporte";
                this.btnAceptar.Enabled = true;
            }
        }        

        private void WFCierreBase_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.Q)
            {
                this.Close();
            }
        }

        bool validarFormulario()
        {
            var msg = "";
            //Seccion Ofertas
            if (!this.chkOfertasSinVigencia.Checked && !this.chkTodasOfertas.Checked && !this.chkNingunaOferta.Checked)
            { msg = msg + "\nSe debe seleccionar una opción en ofertas";  }

            //Seccion Promociones
            if (!this.chkPromoSinVigencia.Checked && !this.chkTodasPromos.Checked && !this.chkNingunaPromocion.Checked)
            { msg = msg + "\nSe debe seleccionar una opción en promociones"; }

            //Seccion Pretransferencias
            if (!this.chkPretransferencias.Checked && !this.chkPretransferenciasIngresadas.Checked)
            { msg = msg + "\nSe debe indicar una opción en Pretransferencias"; }

            //Seccion Ordenes Compra
            if (!this.chkOrdenesCompra.Checked && !this.chkOrdenesIngresadas.Checked)
            { msg = msg + "\nSe debe indicar una opción en Ordenes de Compra";  }

            //Seccion Cotizaciones
            if (!this.chkTodasCotizaciones.Checked && !this.chkNingunaCotizacion.Checked && !this.chkCotizacionesAntes.Checked)
            { msg = msg + "\nSe debe indicar una opción para Cotizaciones"; }

            //Validar que se pueda hacer el cierre

            if (msg == "")
            {
                return true;
            }
            else
            {
                MessageBox.Show(msg, "Resultados", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return false;
            }
        }

    }
}
