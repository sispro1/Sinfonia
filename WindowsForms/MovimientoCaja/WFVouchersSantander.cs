using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.MovimientoCaja;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.EnlaceBanco;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFVouchersSantander : Form
    {
        int numFilas;
        ITransaccionBanco iTrans;
        List<ParametrosSantander> listaTransacciones;
        private string VComercio;
        private string VCliente;
        private string Voucher;
        ParametrosSantander transSantander;
        private string XML = "";

        public WFVouchersSantander()
        {
            InitializeComponent();
            iTrans = new DAOTransaccionBanco();
        }

        private void tbNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;


            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        //private void habilitarBoton(Button btn, bool habilitar)
        //{
        //    btn.Enabled = habilitar;

        //    if (habilitar)
        //    {
        //        btn.BackColor = System.Drawing.SystemColors.HotTrack;
        //        btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
        //    }
        //    else
        //    {
        //        btn.BackColor = System.Drawing.SystemColors.ControlLight;
        //        btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
        //    }
        //}

        private void tbFolio_TextChanged(object sender, EventArgs e)
        {
            //habilitarBoton(btnReimprimir, !string.IsNullOrWhiteSpace(tbFolio.Text));
        }

        /// <summary>
        /// Obtener el numero de filas guardado en la variable de configuracion
        /// </summary>
        //private void cargarNumeroFilas()
        //{
        //    String variable = tipoMovimiento == EsquemaMovimientoCajaTipo.Retiro ? "NUM_RETIROS_REIM" : "NUM_INCREMENTOS_REIM";
        //    Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, variable);

        //    if (res.isSuccess())
        //    {
        //        numFilas = Convert.ToInt32(res.getResult().valor);
        //    }
        //    else
        //    {
        //        numFilas = 0;
        //        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //private void WFVouchersSantander_Load(object sender, EventArgs e)
        //{
        //    this.Text = tipoMovimiento.Equals(EsquemaMovimientoCajaTipo.Retiro) ? "Reimpresion de Retiros" : "Reimpresion de Incrementos";
        //    cargarNumeroFilas();
        //    cargarAjustes();
        //}

        /// <summary>
        /// Llenar el grid de movimientos de caja
        /// </summary>
        private void cargarAjustes()
        {
            //Result<DataTable> res = iMovimiento.consultarAjustesConLimite(Sesion.usuario.idSucursal,numFilas,(int)tipoMovimiento);
            //if (res.isSuccess())
            //{
            //    dgvAjustes.DataSource = res.getResult();
            //    dgvAjustes.Columns["id_movimiento_caja"].Visible = false;
            //    dgvAjustes.Columns["no_caja"].HeaderText = "CAJA";
            //    dgvAjustes.Columns["folio"].HeaderText = "FOLIO";
            //    dgvAjustes.Columns["fecha_registro"].HeaderText = "FECHA";
            //    dgvAjustes.Columns["importe_total"].HeaderText = "MONTO";
            //    dgvAjustes.Columns["no_caja"].Width = 45;
            //    dgvAjustes.Columns["importe_total"].Width = 50;
            //    dgvAjustes.Columns["fecha_registro"].Width = 100;
            //    dgvAjustes.Columns["fecha_registro"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            //    dgvAjustes.Columns["importe_total"].DefaultCellStyle.Format = "N";
            //    dgvAjustes.Columns["importe_total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //}
            //else
            //{
            //    MessageBox.Show("Error al cargar los movimientos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        //private void dgvAjustes_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        DataGridViewRow row = dgvAjustes.SelectedRows[0];
        //        imprimir(row.Cells["folio"].Value.ToString());
        //    }
        //}

        //private void WFVouchersSantander_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Escape)
        //    {
        //        this.Close();
        //    }
        //}

        //private void btnReimprimir_Click(object sender, EventArgs e)
        //{
        //    imprimir(tbFolio.Text);
        //}

        /// <summary>
        /// Funcionalidad de reimpresion del movimiento seleccionado
        /// </summary>
        /// <param name="folio"></param>
        //private void imprimir(string folio)
        //{
        //    FormatoAjuste formato = obtenerFormato(folio);

        //    if (formato != null)
        //    {
        //        GenerarPDF generar = new GenerarPDF();
        //        string archivo     = generar.generarFormato(formato);

        //        ControlImpresion impresion = new ControlImpresion(formato.folio, archivo, formato.descripcion, formato.modulo, true, true);

        //        impresion.imprimirDefault();
        //    }            
        //}

        /// <summary>
        /// Obtener el modelo FormatoAjuste del movimiento seleccionado
        /// </summary>
        /// <param name="folio"></param>
        /// <returns></returns>
        //private FormatoAjuste obtenerFormato(String folio)
        //{
        //    FormatoAjuste formato = null;
        //    Result<FormatoAjuste> resAjuste = iMovimiento.consultaInfoFormatoAjuste(folio,tipoMovimiento);

        //    if (resAjuste.isSuccess())
        //    {
        //        formato = resAjuste.getResult();
        //        Result<List<FormatoDesgloce>> resDesgloce = iMovimiento.consultaInfoFormatoDesgloce(formato.idMovimientoCaja);

        //        if (resDesgloce.isSuccess())
        //        {
        //            formato.desgloce = resDesgloce.getResult();
        //        }
        //        else
        //        {
        //            formato = null;
        //            MessageBox.Show(Errores.IMPRESION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    else
        //    {
        //        formato = null;
        //        MessageBox.Show("No se ha encontrado el folio indicado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //    return formato;
        //}

        private void dgvAjustes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgvAjustes.SelectedRows[0];
            //imprimir(row.Cells["folio"].Value.ToString());
        }

        private void WFVouchersSantander_Load(object sender, EventArgs e)
        {




        }

        private void button1_Click(object sender, EventArgs e)
        {
            listaTransacciones = new List<ParametrosSantander>();
            dgvAjustes.Rows.Clear();

            Result<List<ParametrosSantander>> res = iTrans.consultarTransaccionesSantander(dateTimePicker1.Value, dateTimePicker2.Value);




            if (res.isSuccess())
            {
                //dgvAjustes.DataSource = res.getResult();
                //dgvAjustes.Columns["id_movimiento_caja"].Visible = false;
                //dgvAjustes.Columns["no_caja"].HeaderText = "CAJA";
                //dgvAjustes.Columns["folio"].HeaderText = "FOLIO";
                //dgvAjustes.Columns["fecha_registro"].HeaderText = "FECHA";
                //dgvAjustes.Columns["importe_total"].HeaderText = "MONTO";
                //dgvAjustes.Columns["no_caja"].Width = 45;
                //dgvAjustes.Columns["importe_total"].Width = 50;
                //dgvAjustes.Columns["fecha_registro"].Width = 100;
                //dgvAjustes.Columns["fecha_registro"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                //dgvAjustes.Columns["importe_total"].DefaultCellStyle.Format = "N";
                //dgvAjustes.Columns["importe_total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                listaTransacciones = res.getResult();

                //dgvAjustes.Columns.Add("folioVenta", "Venta");
                //dgvAjustes.Columns.Add("idTrans", "Transaccion");
                //dgvAjustes.Columns.Add("fecha", "Fecha");
                //dgvAjustes.Columns.Add("monto", "Monto");
                //dgvAjustes.Columns.Add("tarjeta", "Tarjeta");
                //dgvAjustes.Columns.Add("nOperacion", "NOperacion");
                //dgvAjustes.Columns.Add("nAutorizacion", "NAutorizacion");


                foreach (ParametrosSantander item in listaTransacciones)
                {
                    dgvAjustes.Rows.Add(
                        item.folioVenta,
                        item.idTransaccion.ToString(),
                        item.fecha.ToShortDateString(),
                        item.monto,
                        item.NumTdc,
                        item.NOperacion,
                        item.NAutorizacion,
                        item.MontoCashback,
                        item.CostoServicio,
                        item.Cancelada
                    );

                }

                foreach(DataGridViewRow row in dgvAjustes.Rows)
                {
                   int  canc = Convert.ToInt32(row.Cells["cancelada"].Value.ToString());

                    if (canc == 1)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }

            }
            else
            {
                MessageBox.Show("No se han encontrado transacciones en ese rango de fechas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAjustes_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void dgvAjustes_RowEnter(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (dgvAjustes.SelectedRows.Count > 0)
        //    {

        //        DataGridViewRow row = dgvAjustes.SelectedRows[0];
        //        imprimir(row.Cells["nOperacion"].Value.ToString());
        //    }
        //}

        private void imprimir(string Noperacion)
        {
            string Voucher = Terminal.cpIntegraEMV.sndReimpresion(Terminal.User, Terminal.Pass, Terminal.Company, Terminal.Branch, Terminal.Country, Noperacion);
            validaRespuesta();

        }

        private void validaRespuesta()
        {
            switch (Terminal.cpIntegraEMV.getRspDsResponse())
            {
                case "approved":  //Transacción Aprobada
                    //txtParametros.Text = Terminal.cpIntegraEMV.getRspDsResponse() +
                    //" NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
                    //" NAutorizacion = " + Terminal.cpIntegraEMV.getRspAuth() +
                    //" CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
                    //" Ref = " + Terminal.cpIntegraEMV.getTx_Reference();
                    Voucher = Terminal.cpIntegraEMV.getRspVoucher();  //Aqui Puede mandar a imprimir el voucher
                    if (Terminal.cpIntegraEMV.getRspVoucherCliente() != "")
                    {
                        VComercio = Terminal.cpIntegraEMV.getRspVoucherComercio();
                        VCliente = Terminal.cpIntegraEMV.getRspVoucherCliente() + Terminal.cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
                    }
                    //this.CmdVoucher.Enabled = true;
                    imprVoucher(Voucher);
                    //CmdXML.Enabled = true;


                    break;

                case "denied":
                    string respuesta = Terminal.cpIntegraEMV.getRspDsResponse() + " NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
                    " CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
                    " Ref = " + Terminal.cpIntegraEMV.getTx_Reference() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
                    MessageBox.Show(respuesta);
                    break;

                case "error":
                    respuesta = Terminal.cpIntegraEMV.getRspDsResponse() + " DescError = " + Terminal.cpIntegraEMV.getRspDsError() +
                   " CodError =  " + Terminal.cpIntegraEMV.getRspCdError() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
                    MessageBox.Show(respuesta);
                    break;

                default:

                    respuesta = "Ocurrio un problema de conexion" + Terminal.cpIntegraEMV.getRspDsError();

                    break;
            }


            //se limpia la transacción DCC
            Terminal.cpIntegraEMV.dbgClearDCC();
        }


        private void imprVoucher(string voucher)
        {
            if (Terminal.cpIntegraEMV.chkPp_Printer() == "1")
            {
                //string voucher = txtVoucher.Text;
                Terminal.cpIntegraEMV.dbgPrintVoucher(voucher);
            }
            else
            {
                if (VCliente != "")
                {
                    MessageBox.Show(VComercio);
                    MessageBox.Show(VCliente);
                }
                else
                {
                    MessageBox.Show(Voucher);
                }
            }
        }

        private void dgvAjustes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                // Handle event
                if (dgvAjustes.SelectedRows.Count > 0)
                {


                    DataGridViewRow row = dgvAjustes.SelectedRows[0];

                    DialogResult dRes = MessageBox.Show("¿Quieres reimprimir el Voucher con Numero:" + row.Cells["nOperacion"].Value.ToString() + "?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes == DialogResult.Yes)
                    {

                        imprimir(row.Cells["nOperacion"].Value.ToString());
                    }
                }

                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //if (dgvAjustes.SelectedRows.Count > 0)
            //{


            //    DataGridViewRow row = dgvAjustes.SelectedRows[0];

            //    int canc = Convert.ToInt32(row.Cells["cancelada"].Value.ToString());

            //    if (canc == 0)
            //    {
            //        DialogResult dRes = MessageBox.Show("¿Quieres Cancelar la transacción:" + row.Cells["nOperacion"].Value.ToString() + "?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //        if (dRes == DialogResult.Yes)
            //        {
            //            CancelarSantander(row);
            //            //imprimir(row.Cells["nOperacion"].Value.ToString());
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show("Esta transacción ya ha sido Cancelada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }

                
            //}
        }

        private void CancelarSantander(DataGridViewRow row)
        {
            string nOperacion = "";
            string nAutorizacion = "";
            string monto = "";

            decimal montoTotal = 0;

            int idTrans = 0;
            

            idTrans = Convert.ToInt32(row.Cells["idTrans"].Value.ToString());
            nOperacion = row.Cells["nOperacion"].Value.ToString();
            nAutorizacion = row.Cells["nAutorizacion"].Value.ToString();
            monto= row.Cells["monto"].Value.ToString();

            montoTotal = Convert.ToDecimal(row.Cells["monto"].Value)+Convert.ToDecimal(row.Cells["cashback"].Value) + Convert.ToDecimal(row.Cells["costoservicio"].Value);
            //dgvAjustes.Columns.Add("nOperacion", "NOperacion");
            //dgvAjustes.Columns.Add("nAutorizacion", "NAutorizacion");


            //if (tb.numeroOperacion != "" && tb.numeroAutorizacion != "")
            //{
            Terminal.cpIntegraEMV.sndCancelacion(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, Convert.ToDecimal(montoTotal).ToString(), nOperacion, nAutorizacion); ;
            validaRespuesta(idTrans);
        }

        private void CancelarSantander()
        {
           
            //}

        }


        private void validaRespuesta(int idTransaccion)
        {
            transSantander= new ParametrosSantander();
            switch (Terminal.cpIntegraEMV.getRspDsResponse())
            {

                case "approved":  //Transacción Aprobada
                    transSantander.response = Terminal.cpIntegraEMV.getRspDsResponse();
                    transSantander.NOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                    transSantander.NAutorizacion = Terminal.cpIntegraEMV.getRspAuth();
                    transSantander.CDResp = Terminal.cpIntegraEMV.getRspCdResponse();
                    transSantander.Ref = Terminal.cpIntegraEMV.getTx_Reference();
                    transSantander.Arqc = Terminal.cpIntegraEMV.getRspArqc();
                    transSantander.Aid = Terminal.cpIntegraEMV.getRspAppid();
                    transSantander.AidLabel = Terminal.cpIntegraEMV.getRspAppidlabel();
                    transSantander.getRspDsOperationType = Terminal.cpIntegraEMV.getRspDsOperationType();

                    if (Terminal.cpIntegraEMV.getRspVoucherCliente() != "")
                    {
                        VComercio = Terminal.cpIntegraEMV.getRspVoucherComercio();
                        VCliente = Terminal.cpIntegraEMV.getRspVoucherCliente() + Terminal.cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
                    }
                    //this.CmdVoucher.Enabled = true;
                    MessageBox.Show("Se Canceló Correctamente la transacción: " + transSantander.NOperacion);
                    imprVoucher();
                    Result<int> respT = iTrans.guardarSantander(transSantander, idTransaccion);
                    //CmdXML.Enabled = true;

                    //if (aplicaFirma)
                    //{

                    //    //******************************************************************************************
                    //    //Se solicita la Firma en Panel
                    //    StringBuilder textoAgua = new StringBuilder();
                    //    textoAgua.Append("Folio: " + Terminal.cpIntegraEMV.getRspOperationNumber());
                    //    textoAgua.Append("\nAuth: " + Terminal.cpIntegraEMV.getRspAuth());
                    //    textoAgua.Append("\nImporte: " + Terminal.cpIntegraEMV.getTx_Amount());
                    //    textoAgua.Append("\nFecha: " + Terminal.cpIntegraEMV.getRspDate());
                    //    textoAgua.Append("\nMerchant: " + Terminal.cpIntegraEMV.getRspDsMerchant());
                    //    textoAgua.Append("\n ");
                    //    textoAgua.Append("\n___________________");
                    //    textoAgua.Append("\nFIRMA DIGITALIZADA:");

                    //    bool IsChipAndPin = false;
                    //    bool esQPS = false;
                    //    string cadenaHexFirma = string.Empty;
                    //    string strHexFirmaPanel = string.Empty;
                    //    string ipFirmaPanel = Terminal.Url; ;

                    //    if (Terminal.cpIntegraEMV.chkCc_IsPin().Equals("01"))
                    //        IsChipAndPin = true;

                    //    if (Terminal.cpIntegraEMV.getRspVoucher().Contains("@cnn Autorizado sin Firma ") && !IsChipAndPin)
                    //        esQPS = true;


                    //    //Se detecta el dispositivo desde donde se ejecuta PcPay
                    //    if (Terminal.cpIntegraEMV.EsTouch())
                    //    {
                    //        //MessageBox.Show("El dispositivo SI es Touch");

                    //        //Se llama el Form para la firma
                    //        Terminal.cpIntegraEMV.ObtieneFirmaPanel(textoAgua.ToString());

                    //        //Se valida si hay error
                    //        //Si no hay error, se obtiene la cadena string de la firma digital
                    //        if (string.IsNullOrEmpty(Terminal.cpIntegraEMV.Error()))
                    //        {
                    //            strHexFirmaPanel = Terminal.cpIntegraEMV.TextoHEXFirmaPanel();

                    //            //Se guarda la firma en base de datos
                    //            numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                    //            if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                    //            {
                    //                //MessageBox.Show("Firma guardada correctamente");
                    //                //txtMail.Visible = true;
                    //                //lblMail.Visible = true;
                    //                //btnMail.Visible = true;
                    //            }
                    //            else
                    //                MessageBox.Show("No se pudo guardar la firma correctamente");
                    //        }
                    //        else
                    //            MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());


                    //    }
                    //    else
                    //    {
                    //        //MessageBox.Show("El dispositivo NO es Touch");

                    //        if (Terminal.cpIntegraEMV.getRspSoportaFirmaPanel())
                    //        {
                    //            //MessageBox.Show("El dispositivo SI soporta firma en panel");

                    //            //se pide la firma en la PinPad
                    //            strHexFirmaPanel = Terminal.cpIntegraEMV.sndObtieneFirmaPanel(false, textoAgua.ToString(), Terminal.cpIntegraEMV.getRspVoucher(),
                    //                                                                         IsChipAndPin, Terminal.cpIntegraEMV.chkPp_Trademark(), 1, esQPS);


                    //            //Se valida si hay error
                    //            //Si no hay error, se obtiene la cadena string de la firma digital
                    //            if (!strHexFirmaPanel.Contains("Error"))
                    //            {
                    //                //Se guarda la firma en base de datos
                    //                numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                    //                if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                    //                {
                    //                    //txtMail.Visible = true;
                    //                    //lblMail.Visible = true;
                    //                    //btnMail.Visible = true;
                    //                }
                    //                else
                    //                    MessageBox.Show("No se pudo guardar la firma correctamente");
                    //            }
                    //            else
                    //                MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());
                    //        }
                    //        else
                    //        {
                    //            // MessageBox.Show("El dispositivo NO soporta firma en panel");
                    //        }

                    //    }

                    //}

                    break;

                case "denied":
                    string a = Terminal.cpIntegraEMV.getRspDsResponse() + " NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
                    " CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
                    " Ref = " + Terminal.cpIntegraEMV.getTx_Reference() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
                    //MessageBox.Show(a);
                    MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case "error":
                    a = Terminal.cpIntegraEMV.getRspDsResponse() + " DescError = " + Terminal.cpIntegraEMV.getRspDsError() +
                    " CodError =  " + Terminal.cpIntegraEMV.getRspCdError() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();

                    //MessageBox.Show(a);
                    MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                default:

                    a = "Ocurrio un problema de conexion" + Terminal.cpIntegraEMV.getRspDsError();
                    //MessageBox.Show(a);
                    MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
            //this.CmdXML.Enabled = true;
            XML = Terminal.cpIntegraEMV.getRspXML();

            //se limpia la transacción DCC
            Terminal.cpIntegraEMV.dbgClearDCC();
        }


        private void imprVoucher()
        {
            if (Terminal.cpIntegraEMV.chkPp_Printer() == "1")
            {
                string voucher = Terminal.cpIntegraEMV.getRspVoucher();
                Terminal.cpIntegraEMV.dbgPrintVoucher(voucher);
            }
            else
            {
                if (VCliente != "")
                {
                    MessageBox.Show(VComercio);
                    MessageBox.Show(VCliente);
                }
                else
                {
                    MessageBox.Show(Terminal.cpIntegraEMV.getRspVoucher());
                }
            }
        }

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            if (dgvAjustes.SelectedRows.Count > 0)
            {


                DataGridViewRow row = dgvAjustes.SelectedRows[0];

                DialogResult dRes = MessageBox.Show("¿Quieres reimprimir el Voucher con Numero:" + row.Cells["nOperacion"].Value.ToString() + "?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {

                    imprimir(row.Cells["nOperacion"].Value.ToString());
                }
            }
        }
    }


    internal class ParametrosClip
    {

        public decimal monto { get; set; }
        public string usuario { get; set; }
        public string referencia { get; set; }

        public string mensaje { get; set; }
        public ParametrosClip(decimal _monto, string _usuario, string _referencia, string _mensaje)
        {
            this.monto = _monto;
            this.usuario = _usuario;
            this.referencia = _referencia;
            this.mensaje = _mensaje;

        }
    }
}