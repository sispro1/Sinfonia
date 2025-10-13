using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.GeneradorFormatos;
using Core.Interfaces.MovimientoCaja;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.EnlaceBanco;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFVouchersBanamex : Form
    {
        int numFilas;
        ITransaccionBanco iTrans;
        List<ParametrosBanamex> listaTransacciones;
        private string VComercio;
        private string VCliente;
        private string Voucher;
        ParametrosSantander transSantander;
        private string XML = "";

        private string usuario, pass;
        ParametrosBanamex transBanamex;
        IGeneradorFormatos generador;

        public WFVouchersBanamex()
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

        //private void WFVouchersBanamex_Load(object sender, EventArgs e)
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

        //private void WFVouchersBanamex_KeyDown(object sender, KeyEventArgs e)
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

        private void WFVouchersBanamex_Load(object sender, EventArgs e)
        {

            try
            {

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select usuario,contrasenia,timeoutPOS from banamexConfig";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    usuario = dr[0].ToString();
                    pass = dr[1].ToString();
                    //Banamex.Timeout = Convert.ToInt32(dr[2].ToString());

                    //emisor.Rfc = dr[0].ToString();
                    //emisor.Nombre = dr[1].ToString();
                    //emisor.RegimenFiscal = dr[2].ToString();
                    //emisor.Credencial = dr[3].ToString();
                    //emisor.Contrasena = dr[4].ToString();
                    //emisor.RutaCer = dr[5].ToString();
                    //emisor.RutaKey = dr[6].ToString();
                    //emisor.RutaGuardado = dr[7].ToString();
                    //emisor.PwdKey = dr[8].ToString();
                }
                generador = new GenerarPDF();
                bd.Cerrar();
            }
            catch (Exception)
            {

                //        throw;
                //    }



                //    usuario = "CVARGAS39-01";
                //    pass = "rojo2012";

                //    generador =  new GenerarPDF();

                //    //////bd.Cerrar();
                //}
                //catch (Exception)
                //{
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            listaTransacciones = new List<ParametrosBanamex>();
            dgvAjustes.Rows.Clear();

            Result<List<ParametrosBanamex>> res = iTrans.consultarTransaccionesBanamex(dateTimePicker1.Value, dateTimePicker2.Value);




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


                foreach (ParametrosBanamex item in listaTransacciones)
                {
                    dgvAjustes.Rows.Add(
                        item.referencia,
                        item.IdMultipay.ToString(),
                        Convert.ToDateTime(item.Fecha).ToShortDateString(),
                        item.Monto,
                        item.NumTdc,
                        item.NAutorizacion,
                        //item.NAutorizacion,
                        item.CashbackMonto
                        //item.CostoServicio,
                        //item.Cancelada
                    );

                }

                //foreach(DataGridViewRow row in dgvAjustes.Rows)
                //{
                //   int  canc = Convert.ToInt32(row.Cells["cancelada"].Value.ToString());

                //    if (canc == 1)
                //    {
                //        row.DefaultCellStyle.BackColor = Color.Red;
                //        row.DefaultCellStyle.ForeColor = Color.White;
                //    }
                //}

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
            //string Voucher = Terminal.cpIntegraEMV.sndReimpresion(Terminal.User, Terminal.Pass, Terminal.Company, Terminal.Branch, Terminal.Country, Noperacion);
            //validaRespuesta();

            string trama = "|dcs_form=PRINT|trn_cur_id1=484|trn_orig_id=@seguimiento|trn_usr_id=@usu|trn_password=@pass";




            trama = trama.Replace("@usu", usuario).Replace("@pass", pass).Replace("@seguimiento", Noperacion);



            string response = StartClient(trama, "127.0.0.1", 11000);

            //textBox2.Text = response;

            //DialogResult eliminadosRes = MessageBox.Show("¿Quieres reimprimir el Voucher?", "Reimprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //if (eliminadosRes == DialogResult.Yes)
            //{

                reimprimirvoucher(response);
            //}

        }

        public static string StartClient(string data, string ipHost, int portHost)
        {
            byte[] bytes = new byte[1024];
            string response = string.Empty;
            data = (data.Length + 4).ToString("0000") + data;
            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(ipHost), portHost);
                Socket sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    sender.Connect(remoteEP);
                    byte[] msg = Encoding.ASCII.GetBytes(data);
                    int bytesSent = sender.Send(msg);
                    int bytesRec = sender.Receive(bytes);
                    response = Encoding.ASCII.GetString(bytes, 0, bytesRec);
                    sender.Shutdown(SocketShutdown.Both);
                    sender.Close();
                    return response;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Unexpected exception : {0}", e.ToString());
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return string.Empty;
            }
        }


        private void reimprimirvoucher(string response)
        {
            response = response.Replace("|Respuesta=", "").Replace("|dcs_form=T060S000|", "");

            string[] lstRespuesta = response.Split('&');

            if (lstRespuesta.Length > 0)
            {
                if (lstRespuesta[0].Contains("trn_internal_respcode"))
                {
                    string[] res = lstRespuesta[0].Split('=');

                    if (res[1] == "-1")
                    {

                        transBanamex = ObtenerDatosBanamexResponse(lstRespuesta);


                        try
                        {
                            ParametrosBanamex ticket = transBanamex;
                            String domicilio = "";

                            //Result<VariableConfiguracion> res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                            //if (res1.isSuccess())
                            //{
                            //    domicilio = res1.getResult().valor;
                            //}
                            //else
                            //{
                            //    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                            //if (res1.isSuccess())
                            //{
                            //    domicilio = domicilio + " CP " + res1.getResult().valor;
                            //}
                            //else
                            //{
                            //    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //ticket.domicilioComercio = domicilio;
                            //ticket.tipoCopia = "COMERCIO";
                            //ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                            ControlImpresion control = new ControlImpresion(ticket, generador);
                            control.ReimprimirTicketBanamex();
                            //ticket.tipoCopia = "CLIENTE";
                            control = new ControlImpresion(ticket, generador);
                            control.ReimprimirTicketBanamex();
                            //List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                            //int idTransaccion = 0;
                            //foreach (ListaIDs id in lst)
                            //{
                            //    idTransaccion = id.id;
                            //}
                            //ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                            //ticket.fechaVencimiento = "";
                            //ticket.ticket = "";
                            //ticket.tienda = "";
                            //iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                        }
                        catch (Exception)
                        {

                            throw;
                        }


                    }

                    else
                    {
                        MessageBox.Show("No se pudo cargar la información de ese Voucher, revise el Numero de seguimiento", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }



                }

            }
        }


        private ParametrosBanamex ObtenerDatosBanamexResponse(string[] lstRespuesta)
        {
            ParametrosBanamex banamex = new ParametrosBanamex();
            try
            {

                foreach (string item in lstRespuesta)
                {
                    string[] res = item.Split('=');
                    switch (res[0])
                    {
                        case "trn_id":
                            banamex.IdMultipay = res[1];
                            break;
                        case "trn_internal_ter_id":
                            banamex.idTermInter = res[1];
                            break;
                        case "trn_external_mer_id":
                            banamex.numAfiliacion = res[1];
                            break;
                        case "trn_external_ter_id":
                            banamex.idTerminal = res[1];
                            break;
                        case "trn_amount":
                            banamex.Monto = Convert.ToDecimal(res[1]);
                            break;
                        case "trn_qty_pay":
                            banamex.meses = Convert.ToInt32(res[1]);
                            break;
                        case "trn_cashback_amount":
                            banamex.CashbackMonto = res[1] == "" ? 0 : Convert.ToDecimal(res[1]);
                            break;
                        case "trn_auth_code":
                            banamex.NAutorizacion = res[1];
                            break;
                        case "trn_aco_id":
                            banamex.NumTdc = res[1];
                            break;
                        case "trn_pro_name":
                            banamex.IdTarjetaNombre = res[1];
                            break;
                        case "trn_cardholder_name":
                            banamex.NomTdc = res[1];
                            break;
                        case "trn_host_date":
                            banamex.Fecha = res[1];
                            break;
                        case "trn_host_hour":
                            banamex.Hora = res[1];
                            break;
                        case "trn_fechaTrans":
                            banamex.FechaHora = res[1];
                            break;
                        case "trn_input_mode":
                            banamex.modoCobro = Convert.ToInt32(res[1]);
                            break;
                        case "trn_pre_type":
                            banamex.tipoTarjeta = Convert.ToInt32(res[1]);
                            break;
                        case "trn_label":
                            banamex.nombreTipoTarjeta = res[1];
                            break;
                        case "trn_emv_cryptogram":
                            banamex.arqc = res[1];
                            break;
                        case "trn_aprnam":
                            banamex.NombreChipTarjeta = res[1];
                            break;
                        case "trn_fe":
                            banamex.UsoNip = res[1] == "1" ? true : false;
                            break;
                        case "trn_AID":
                            banamex.Aid = res[1];
                            break;
                        case "trn_fii":
                            string a = "";
                            banamex.FII = res[1];
                            break;
                        case "mer_legend1":
                            //string a = "";
                            banamex.dir1 = res[1];
                            break;
                        case "mer_legend2":
                            //string a = "";
                            banamex.dir2 = res[1];
                            break;
                        case "mer_legend3":
                            //string a = "";
                            banamex.dir3 = res[1];
                            break;

                    }

                }
            }
            catch (Exception ex)
            {
                string error = "";

                error = ex.Message;
            }

            return banamex;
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
            //string nOperacion = "";
            //string nAutorizacion = "";
            //string monto = "";

            //decimal montoTotal = 0;

            //int idTrans = 0;
            

            //idTrans = Convert.ToInt32(row.Cells["idTrans"].Value.ToString());
            //nOperacion = row.Cells["nOperacion"].Value.ToString();
            //nAutorizacion = row.Cells["nAutorizacion"].Value.ToString();
            //monto= row.Cells["monto"].Value.ToString();

            //montoTotal = Convert.ToDecimal(row.Cells["monto"].Value)+Convert.ToDecimal(row.Cells["cashback"].Value) + Convert.ToDecimal(row.Cells["costoservicio"].Value);
            ////dgvAjustes.Columns.Add("nOperacion", "NOperacion");
            ////dgvAjustes.Columns.Add("nAutorizacion", "NAutorizacion");


            ////if (tb.numeroOperacion != "" && tb.numeroAutorizacion != "")
            ////{
            //Terminal.cpIntegraEMV.sndCancelacion(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, Convert.ToDecimal(montoTotal).ToString(), nOperacion, nAutorizacion); ;
            //validaRespuesta(idTrans);
        }



        private void validaRespuesta(int idTransaccion)
        {
            //transSantander= new ParametrosSantander();
            //switch (Terminal.cpIntegraEMV.getRspDsResponse())
            //{

            //    case "approved":  //Transacción Aprobada
            //        transSantander.response = Terminal.cpIntegraEMV.getRspDsResponse();
            //        transSantander.NOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
            //        transSantander.NAutorizacion = Terminal.cpIntegraEMV.getRspAuth();
            //        transSantander.CDResp = Terminal.cpIntegraEMV.getRspCdResponse();
            //        transSantander.Ref = Terminal.cpIntegraEMV.getTx_Reference();
            //        transSantander.Arqc = Terminal.cpIntegraEMV.getRspArqc();
            //        transSantander.Aid = Terminal.cpIntegraEMV.getRspAppid();
            //        transSantander.AidLabel = Terminal.cpIntegraEMV.getRspAppidlabel();
            //        transSantander.getRspDsOperationType = Terminal.cpIntegraEMV.getRspDsOperationType();

            //        if (Terminal.cpIntegraEMV.getRspVoucherCliente() != "")
            //        {
            //            VComercio = Terminal.cpIntegraEMV.getRspVoucherComercio();
            //            VCliente = Terminal.cpIntegraEMV.getRspVoucherCliente() + Terminal.cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
            //        }
            //        //this.CmdVoucher.Enabled = true;
            //        MessageBox.Show("Se Canceló Correctamente la transacción: " + transSantander.NOperacion);
            //        imprVoucher();
            //        Result<int> respT = iTrans.guardarSantander(transSantander, idTransaccion);
            //        //CmdXML.Enabled = true;

                    

            //        break;

            //    case "denied":
            //        string a = Terminal.cpIntegraEMV.getRspDsResponse() + " NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
            //        " CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
            //        " Ref = " + Terminal.cpIntegraEMV.getTx_Reference() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
            //        //MessageBox.Show(a);
            //        MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        break;

            //    case "error":
            //        a = Terminal.cpIntegraEMV.getRspDsResponse() + " DescError = " + Terminal.cpIntegraEMV.getRspDsError() +
            //        " CodError =  " + Terminal.cpIntegraEMV.getRspCdError() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();

            //        //MessageBox.Show(a);
            //        MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        break;

            //    default:

            //        a = "Ocurrio un problema de conexion" + Terminal.cpIntegraEMV.getRspDsError();
            //        //MessageBox.Show(a);
            //        MessageBox.Show(a, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        break;
            //}
            ////this.CmdXML.Enabled = true;
            //XML = Terminal.cpIntegraEMV.getRspXML();

            ////se limpia la transacción DCC
            //Terminal.cpIntegraEMV.dbgClearDCC();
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

    }


   
}