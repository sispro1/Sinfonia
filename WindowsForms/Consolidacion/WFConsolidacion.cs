using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Consolidacion;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Facturas;
using Reports;
using Repositorio.Configuraciones;
using Repositorio.Facturas;
using Repositorio.Monitoreo;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Loader;

namespace WindowsForms.Consolidacion
{
    public partial class WFConsolidacion : WindowsFormMonitoreable
    {
        IConsolidacion iConsolidacion;
        IVariablesConfiguracion iVarConfig;
        int totMov;
        bool xdia = false;
        string fechaInicio="";
        string horaInicio = "";
        ControlAutorizacionesIU control;
        List<Core.Modelos.Consolidacion> listaAMostrar = new List<Core.Modelos.Consolidacion>();
        List<Core.Modelos.Consolidacion> listaAConsolidar = new List<Core.Modelos.Consolidacion>();
        List<Core.Modelos.Consolidacion> r = new List<Core.Modelos.Consolidacion>();
        BackgroundWorker hCodigo;
        int cantidad;
        ControladorFacturas controlFacturas;
        String cp;

        public WFConsolidacion(IConsolidacion _iConsolidacion, IVariablesConfiguracion _iVarConfig)
        {
            InitializeComponent();
            this.iConsolidacion = _iConsolidacion;
            this.iVarConfig = _iVarConfig;
            this.controlFacturas = new ControladorFacturas(new DAOConfiguracionFacturacion());
            cargarCodigoPostal();
        }

        private void cargarCodigoPostal()
        {
            Result<VariableConfiguracion> res = iVarConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");

            if (res.isSuccess())
            {
                cp = res.getResult().valor;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFConsolidacion_Load(object sender, EventArgs e)
        {
            if (cp != null)
            {
                if (controlFacturas.optimo)
                {
                    consultarVariable();
                    mostrarLista();
                }
                else
                {
                    MessageBox.Show(Errores.CONFIGURACION_FACTURACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }            
            
        }
        private void consultarVariable() {
            Result<VariableConfiguracion> resVC = iVarConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CONSOLIDAR_POR_DIA");
            if (resVC.isSuccess())
            {
                if (resVC.getResult().valor.ToUpper().Equals("TRUE"))
                {
                    xdia = true;
                }
                else {
                    xdia = false;
                }
                cargarTabla();
                consultarMov();
            }
            else
            {
                MessageBox.Show(resVC.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cargarTabla()
        {
            if (!xdia)
            {
                DgvConsolidacion.Columns.Add("caja", "Caja");
                DgvConsolidacion.Columns.Add("totalMov", "Tot. Mov.");
                DgvConsolidacion.Columns.Add("folioi", "Folio Inicial");
                DgvConsolidacion.Columns.Add("foliof", "Folio Final");
                DgvConsolidacion.Columns["caja"].FillWeight = 1;
                DgvConsolidacion.Columns["totalMov"].FillWeight = 1;
                DgvConsolidacion.Columns["folioi"].FillWeight = 1;
                DgvConsolidacion.Columns["foliof"].FillWeight = 1;
                DgvConsolidacion.Columns["caja"].ReadOnly = true;
                DgvConsolidacion.Columns["totalMov"].ReadOnly = true;
                DgvConsolidacion.Columns["folioi"].ReadOnly = true;
                DgvConsolidacion.Columns["foliof"].ReadOnly = true;
            }
            else {
                DgvConsolidacion.Columns.Add("fecha", "Fecha");
                DgvConsolidacion.Columns.Add("caja", "Caja");
                DgvConsolidacion.Columns.Add("totalMov", "Tot. Mov.");
                DgvConsolidacion.Columns.Add("folioi", "Folio Inicial");
                DgvConsolidacion.Columns.Add("foliof", "Folio Final");
                DgvConsolidacion.Columns["fecha"].FillWeight = 1;
                DgvConsolidacion.Columns["caja"].FillWeight = 1;
                DgvConsolidacion.Columns["totalMov"].FillWeight = 1;
                DgvConsolidacion.Columns["folioi"].FillWeight = 1;
                DgvConsolidacion.Columns["foliof"].FillWeight = 1;
                DgvConsolidacion.Columns["fecha"].ReadOnly = true;
                DgvConsolidacion.Columns["caja"].ReadOnly = true;
                DgvConsolidacion.Columns["totalMov"].ReadOnly = true;
                DgvConsolidacion.Columns["folioi"].ReadOnly = true;
                DgvConsolidacion.Columns["foliof"].ReadOnly = true;
            }
        }
        private void consultarMov() {
            Result<List<Core.Modelos.Consolidacion>> res = iConsolidacion.consultarMovimientos(Convert.ToInt32(Sesion.usuario.idSucursal));
            if (res.isSuccess())
            {
                r = res.getResult();
                if (!xdia)
                {
                    int z = 0;
                    foreach (Core.Modelos.Consolidacion c in r)
                    {
                        z++;
                        if (listaAMostrar.Count == 0)
                        {
                            listaAMostrar.Add(c);
                        }
                        else
                        {
                            for (int cont = 0; listaAMostrar.Count > cont; cont++)
                            {
                                if (c.idCaja == listaAMostrar[cont].idCaja)
                                {
                                    int tot = 0;
                                    string folioI = "";
                                    tot = listaAMostrar[cont].totMov;
                                    folioI = listaAMostrar[cont].folio;
                                    listaAMostrar.RemoveAt(cont);
                                    listaAMostrar.Insert(cont, new Core.Modelos.Consolidacion(c.idCaja, c.noCaja, tot + 1, c.folio, folioI, c.fecha_registro, c.fecha_registro_max));
                                    break;
                                }
                                if (listaAMostrar.Count == cont + 1)
                                {
                                    listaAMostrar.Add(c);
                                    break;
                                }
                            }
                        }
                    }
                }
                else {
                    int z = 0;
                    foreach (Core.Modelos.Consolidacion c in r)
                    {
                        z++;
                        if (listaAMostrar.Count == 0)
                        {
                            listaAMostrar.Add(c);
                        }
                        else
                        {
                            for (int cont = 0; listaAMostrar.Count > cont; cont++)
                            {
                                if (c.fecha_registro_movimiento.ToString("dd/MM/yyyy").Equals(listaAMostrar[cont].fecha_registro_movimiento.ToString("dd/MM/yyyy")) && c.idCaja == listaAMostrar[cont].idCaja)
                                {
                                    int tot = 0;
                                    string folioI = "";
                                    DateTime fechaMov = listaAMostrar[cont].fecha_registro_movimiento;
                                    tot = listaAMostrar[cont].totMov;
                                    folioI = listaAMostrar[cont].folio;
                                        
                                    listaAMostrar.RemoveAt(cont);
                                    listaAMostrar.Insert(cont, new Core.Modelos.Consolidacion(c.idCaja, c.noCaja, tot + 1, c.folio, folioI, c.fecha_registro, c.fecha_registro_max, fechaMov));
                                    break;
                                }
                                if (listaAMostrar.Count == cont + 1)
                                {
                                    listaAMostrar.Add(c);
                                    break;
                                }
                            }
                        }
                    }
                }
                
            }
            else {
                btnConsolidar.Enabled = false;
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void mostrarLista() {
            if (!xdia)
            {
                foreach (Core.Modelos.Consolidacion c in listaAMostrar)
                {
                    totMov = totMov + c.totMov;
                    DgvConsolidacion.Rows.Add(c.noCaja, c.totMov, c.folio, c.foliof);
                    fechaInicio = c.fecha_registro.ToString("dd-MM-yyyy");
                    horaInicio = c.fecha_registro.ToString("HH:mm:ss");
                    FechaIni.Text = c.fecha_registro.ToString("dd/MM/yyyy");
                    FechaFin.Text = c.fecha_registro_max.ToString("dd/MM/yyyy");
                    HoraIni.Text = c.fecha_registro.ToString("H:mm:ss");
                    HoraFin.Text = c.fecha_registro_max.ToString("H:mm:ss");
                }
            }
            else {
                foreach (Core.Modelos.Consolidacion c in listaAMostrar)
                {
                    totMov = totMov + c.totMov;
                    DgvConsolidacion.Rows.Add(c.fecha_registro_movimiento.ToString("dd/MM/yyyy"),c.noCaja, c.totMov, c.folio, c.foliof);
                    fechaInicio = c.fecha_registro.ToString("dd-MM-yyyy");
                    horaInicio = c.fecha_registro.ToString("HH:mm:ss");
                    FechaIni.Text = c.fecha_registro.ToString("dd/MM/yyyy");
                    FechaFin.Text = c.fecha_registro_max.ToString("dd/MM/yyyy");
                    HoraIni.Text = c.fecha_registro.ToString("H:mm:ss");
                    HoraFin.Text = c.fecha_registro_max.ToString("H:mm:ss");
                }
            }
            
            lbTotMov.Text = totMov.ToString();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConsolidar_Click(object sender, EventArgs e)
        {
            accionConsolidar();
        }
        private void accionConsolidar()
        {
            if (checarCajas())
            {
                DialogResult dRes = MessageBox.Show("¿Estás seguro de querer consolidar y facturar los " + totMov + " movimientos?", "Consolidar y Facturar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    crearListaAConsolidar();
                    control = new ControlAutorizacionesIU(EsquemaModulos.consolidacion, EsquemaPermisos.alta, "Consolidación");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(consolidar);
                    control.verificaAutorizacion();
                }
            }
            else
            {
                cerrar();
            }
        }
        private void consolidar(bool autorizado)
        {
            if (autorizado)
            {
                WFLoaderConsolidar l = new WFLoaderConsolidar(iConsolidacion, listaAConsolidar, Sesion.usuario.idSucursal, control.obtenerIdUsuarioAutorizo(), xdia, new DAOFacturacion(), controlFacturas, new DAOVariableConfiguracion(), new DAOEvMon());
                l.respuestaConsolidar += checarRespuesta;
                l.StartPosition = FormStartPosition.CenterScreen;
                l.ShowDialog();                
            }
            else
            {
                MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void checarRespuesta(List<Core.Modelos.Consolidacion> respuesta)
        {
            this.Close();
        }
        
        private void crearListaAConsolidar() {
            if (!xdia) {
                int x=0; 
                foreach (Core.Modelos.Consolidacion c in r)
                {
                    Core.Modelos.Consolidacion con = new Core.Modelos.Consolidacion(x, c.id_movimiento_almacen, c.fecha_registro_movimiento);
                    listaAConsolidar.Add(con);
                }
            } else {
                int x = 0;
                foreach (Core.Modelos.Consolidacion c in r)
                {
                    if (listaAConsolidar.Count == 0)
                    {
                        Core.Modelos.Consolidacion con = new Core.Modelos.Consolidacion(x, c.id_movimiento_almacen, c.fecha_registro_movimiento);
                        listaAConsolidar.Add(con);
                    }
                    else {
                        for (int cont = 0; listaAConsolidar.Count > cont; cont++)
                        {
                            if (c.fecha_registro_movimiento.ToString("dd/MM/yyyy").Equals(listaAConsolidar[cont].fecha_registro_movimiento.ToString("dd/MM/yyyy")))
                            {
                                Core.Modelos.Consolidacion con = new Core.Modelos.Consolidacion(x, c.id_movimiento_almacen, c.fecha_registro_movimiento);
                                listaAConsolidar.Add(con);
                                break;
                            }
                            if (listaAConsolidar.Count == cont + 1)
                            {
                                x = x + 1;
                                Core.Modelos.Consolidacion con = new Core.Modelos.Consolidacion(x, c.id_movimiento_almacen, c.fecha_registro_movimiento);
                                listaAConsolidar.Add(con);
                                break;
                            }
                        }
                    }
                }
            }
        }

        private bool checarCajas() {
            Result<List<Caja>> res = iConsolidacion.consultarPorSucursalHabilitadas(Sesion.usuario.idSucursal);
             if (res.isSuccess())
             {
                 List<Caja> lCaja = res.getResult();
                 if (lCaja.Count == 0)
                 {
                     return true;
                 }
                 else {
                     string mensaje="";
                     for (int x =0; lCaja.Count>x;x++) {
                         if (x == 0)
                         {
                             mensaje = mensaje + " " + lCaja[x].noCaja + "";
                         }
                         else
                         {
                             mensaje = mensaje + ", " + lCaja[x].noCaja + "";
                         }
                     }
                     DialogResult dRes;
                     if (lCaja.Count != 1)
                     {
                          dRes = MessageBox.Show("Las siguientes cajas aún no se han cerrado:" + mensaje + ", debes cerrarlas para poder continuar con la consolidacion", "Consolidar y Facturar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                     }
                     else {
                          dRes = MessageBox.Show("La siguiente caja aún no ha sido cerrada:" + mensaje + ", debes cerrarla para poder continuar con la consolidacion", "Consolidar y Facturar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                     }
                     return false;
                 }
             }
             else {
                 return false;
             }
        }
        void WFConsolidacion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape) //CERRAR
            {
                 cerrar();
            }
            if (e.Control && e.KeyCode == Keys.C) //CERRAR
            {
                accionConsolidar();
            }
        }
        private void cerrar() {
            this.Close();
        }

        
    }
}
