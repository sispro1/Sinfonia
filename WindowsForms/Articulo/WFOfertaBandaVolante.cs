using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Modelos;
using Negocio.Articulo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Articulo
{
    public partial class WFOfertaBandaVolante : Form
    {
        IArticuloPrecioABC iArticuloPrecio;
        IArticuloOfertaABC iArticuloOferta;
        List<ArticuloPrecio> precios;
        List<String[]> tbPrecios = new List<String[]>();
        String[] arreglo;
        TextBox[] ltb;
        CheckBox[] lchk;
        TextBox[] ltbEliminados;
        TextBox[] ltbAVerificar;
        int idArticulo;
        int tipo;
        int size;
        string relacion;
        Core.Modelos.Articulo articulo;
        RNArticuloOferta rn;
        public delegate void delegadoVacio();
        public event delegadoVacio actualizarGrid;
        public WFOfertaBandaVolante(IArticuloPrecioABC _iArticuloPrecio, int _tipo, int _idArticulo, IArticuloOfertaABC _iArticuloOferta,  Core.Modelos.Articulo  _articulo, RNArticuloOferta _rn, string _relacion)
        {
            InitializeComponent();
            
            rn = _rn;
            articulo =_articulo;
            iArticuloOferta = _iArticuloOferta;
            idArticulo= _idArticulo;
            tipo = _tipo;
            iArticuloPrecio = _iArticuloPrecio;
            lblRelacion.Text = _relacion;
        }

        private void OfertaBandaVolante_Load(object sender, EventArgs e)
        {
            cargarConfiguracion();
            cargarPrecios();
        }
        private void cargarConfiguracion() { 
            if(tipo == 1){
                this.Text = "Alta Ofertas Banda";
            }
            else if(tipo==2){
                this.Text = "Alta Ofertas Volante";
            }
        }
        private void cargarPrecios() {
            Result<List<ArticuloPrecio>> res = iArticuloPrecio.consultaPrecioPorArticulo(idArticulo);
            TextBox tb;
            Label lb;
            CheckBox chk;
            if (res.isSuccess())
            {
                int cont = 1;
                precios = res.getResult();
                if (precios.Count > 3)
                {
                    ltb = new TextBox[9];
                    lchk = new CheckBox[9];
                }
                else {
                    ltb = new TextBox[precios.Count * 3];
                    lchk = new CheckBox[precios.Count * 3];
                }
                for (int index = 0, x=0; index < precios.Count && index <= 2; index++ )
                {
                    arreglo = new String[5];
                    arreglo[0] = precios[index].noOrden.ToString();
                    arreglo[1] = precios[index].precioVenta.ToString();
                    arreglo[2] = precios[index].cantidad.ToString();

                    lb = new Label();
                    lb.Text = "" + precios[index].noOrden + "";
                    lb.Name = "Label" + precios[index].noOrden;
                    lb.Location = new System.Drawing.Point(5, 30 + (23 * cont));
                    lb.Size = new System.Drawing.Size(20, 20);
                    this.Controls.Add(lb);
                    tb = new TextBox();
                    tb.Text = "" +  precios[index].precioVenta.ToString("N2") + "";
                    tb.Name = "PrecioOrden_" + precios[index].noOrden;
                    tb.Location = new System.Drawing.Point(25, 30 + (23 * cont));
                    this.Controls.Add(tb);
                    ltb[x] = tb;
                    x = x + 1;
                    tb = new TextBox();
                    tb.Text = "" + Convert.ToDecimal(precios[index].cantidad).ToString("0.##") + "";
                    tb.Name = "CantidadMin_" + precios[index].noOrden;
                    tb.Location = new System.Drawing.Point(174, 30 + (23 * cont));
                    tb.TextChanged += new System.EventHandler(this.validarCampo);
                    tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNumerico_KeyPress);
                    tb.Leave += new System.EventHandler(this.validarCampoLeave);
                    this.Controls.Add(tb);
                    ltb[x] = tb;
                    x = x + 1;
                    if (index+1 < precios.Count)
                    {
                        if (precios[index + 1].cantidad == 1)
                        {
                            tb = new TextBox();
                            tb.Text = "" + Convert.ToDecimal(precios[index].cantidad).ToString("0.##") + "";
                            tb.Name = "CantidadMax_" + precios[index].noOrden;
                            tb.Location = new System.Drawing.Point(321, 30 + (23 * cont));
                            tb.TextChanged += new System.EventHandler(this.validarCampo);
                            tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNumerico_KeyPress);
                            tb.Leave += new System.EventHandler(this.validarCampoLeave);
                            this.Controls.Add(tb);
                            chk = new CheckBox();
                            chk.Name = "CHK_" + precios[index].noOrden;
                            chk.Checked = true;
                            chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
                            chk.Location = new System.Drawing.Point(371, 30 + (23 * cont));
                            lchk [x] = chk;
                            this.Controls.Add(chk);
                            arreglo[4] = "0";
                            tbPrecios.Add(arreglo);
                            ltb[x] = tb;
                            x = x + 1;
                        }
                        else
                        {
                            tb = new TextBox();
                            arreglo[3] = (precios[index + 1].cantidad - 1).ToString();
                            tb.Text = "" + Convert.ToDecimal(precios[index + 1].cantidad - 1).ToString("0.##") + "";
                            tb.Name = "CantidadMax_" + precios[index].noOrden;
                            tb.Location = new System.Drawing.Point(321, 30 + (23 * cont));
                            tb.TextChanged += new System.EventHandler(this.validarCampo);
                            tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNumerico_KeyPress);
                            tb.Leave += new System.EventHandler(this.validarCampoLeave);
                            this.Controls.Add(tb);
                            chk = new CheckBox();
                            chk.Name = "CHK_" + precios[index].noOrden;
                            chk.Checked = true;
                            chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
                            chk.Location = new System.Drawing.Point(440, 30 + (23 * cont));
                            lchk [x] = chk;
                            this.Controls.Add(chk);
                            arreglo[4] = "0";
                            tbPrecios.Add(arreglo);
                            ltb[x] = tb;
                            x = x + 1;
                        }
                    }
                    else
                    {
                        tb = new TextBox();
                        arreglo[3] = "0";
                        tb.Text = "0";
                        tb.Name = "CantidadMax_" + precios[index].noOrden;
                        tb.Location = new System.Drawing.Point(321, 30 + (23 * cont));
                        tb.TextChanged += new System.EventHandler(this.validarCampo);
                        tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNumerico_KeyPress);
                        tb.Leave += new System.EventHandler(this.validarCampoLeave);
                        this.Controls.Add(tb);
                        chk = new CheckBox();
                        chk.Name = "CHK_" + precios[index].noOrden;
                        chk.Checked = true;
                        chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
                        chk.Location = new System.Drawing.Point(440, 30 + (23 * cont));
                        lchk [x] = chk;
                        this.Controls.Add(chk);
                        arreglo[4] = "0";
                        tbPrecios.Add(arreglo);
                        ltb[x] = tb;
                        x = x + 1;
                    }
                    cont++;
                }
                size = 23 * cont;
                tbFechaInicio.Location = new System.Drawing.Point(tbFechaInicio.Location.X, tbFechaInicio.Location.Y + size);
                label6.Location = new System.Drawing.Point(label6.Location.X, label6.Location.Y + size);
                label5.Location = new System.Drawing.Point(label5.Location.X, label5.Location.Y + size);
                tbHoraInicio.Location = new System.Drawing.Point(tbHoraInicio.Location.X, tbHoraInicio.Location.Y + size);
                label7.Location = new System.Drawing.Point(label7.Location.X, label7.Location.Y + size);
                tbFechaFin.Location = new System.Drawing.Point(tbFechaFin.Location.X, tbFechaFin.Location.Y + size);
                label8.Location = new System.Drawing.Point(label8.Location.X, label8.Location.Y + size);
                tbHoraFin.Location = new System.Drawing.Point(tbHoraFin.Location.X, tbHoraFin.Location.Y + size);
                chkCantidadUnidadCompra.Location = new System.Drawing.Point(chkCantidadUnidadCompra.Location.X, chkCantidadUnidadCompra.Location.Y + size);
                btnCerrar.Location = new System.Drawing.Point(btnCerrar.Location.X, btnCerrar.Location.Y + size);
                btnGuardar.Location = new System.Drawing.Point(btnGuardar.Location.X, btnGuardar.Location.Y + size);
                lblRelacion.Location = new System.Drawing.Point(lblRelacion.Location.X, lblRelacion.Location.Y + size);
            }
        }
        private void validarCampoLeave(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                    errorProvider1.SetError(tb, Errores.NO_VACIO);
                else
                {
                    errorProvider1.SetError(tb, "");
                    Decimal dec = 0;
                    if (!Decimal.TryParse(tb.Text, out dec))
                    {
                        errorProvider1.SetError(tb, Errores.NO_NUMERICO);
                        return;
                    }
                    if (chkCantidadUnidadCompra.Checked)
                        dec *= articulo.relacionVenta;
                    if (!articulo.unidadVentaPesable)
                    {
                        if (dec % 1 != 0)
                            MessageBox.Show(Errores.UNIDAD_VENTA_NO_PESABLE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        /// <summary>
        /// segun el campo acepta los simbolos y caracteres 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbNumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8 || e.KeyChar == 46)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        /// <summary>
        /// establece el valor aceptados por los campo  
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void validarCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                    errorProvider1.SetError(tb, Errores.NO_VACIO);
                else
                {
                    errorProvider1.SetError(tb, "");
                    if (!Validador.esNumerico(tb.Text))
                    {
                        errorProvider1.SetError(tb, Errores.NO_NUMERICO);
                        return;
                    }
                }
            }
        }
        private bool CamposValidos()
        {
            bool valido = true;
            string mensaje = "";
            Tuple<bool, string> res= verificarTB(mensaje,valido);
            valido = res.Item1;
            mensaje = res.Item2;
            // Validando Fecha Inico
            if (String.IsNullOrEmpty(tbFechaInicio.Text.Trim()))
            {
                errorProvider1.SetError(tbFechaInicio, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Fecha Inicio") + "\n";
                valido = false;
            }

            // Validando Fecha Fin
            if (String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                errorProvider1.SetError(tbFechaFin, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Fecha Fin") + "\n";
                valido = false;
            }

            // Validando Fecha actual
            if (!String.IsNullOrEmpty(tbFechaInicio.Text.Trim()) && !String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                String sIni = tbFechaInicio.Text + " " + tbHoraInicio.Text;
                String sFin = tbFechaFin.Text + " " + tbHoraFin.Text;
                DateTime fIni = DateTime.ParseExact(sIni, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fFin = DateTime.ParseExact(sFin, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                Int32 dif = DateTime.Compare(fIni, fFin);
                if (dif >= 0)
                {
                    mensaje = mensaje + "Fecha fin debe ser mayor a la fecha inicial" + "\n";
                    valido = false;
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        private Tuple<bool, string> verificarTB(string mensaje, bool valido)
        {
            for(int index=0;index<ltb.Length && index <=2 ;index++){
                int z = (index + 1) * 3 - 1;
                if(lchk[z].Checked){
                    if (String.IsNullOrEmpty(ltb[index*3].Text.Trim()))
                    {
                        errorProvider1.SetError(ltb[index*3], Errores.NO_VACIO);
                        mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Campo" + ltb[index*3].Name) + "\n";
                        valido = false;
                    }
                }
            }
            return Tuple.Create(valido, mensaje); 
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (CamposValidos())
            {
                crearListas();
                if(verificarEscalaPrecios()){
                    if (guardar() && eliminar())
                    {
                        actualizarGrid();
                        this.Close();
                    }
                    else {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else{
                    MessageBox.Show(Errores.OFERTA_NO_VALIDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else {
                MessageBox.Show(Errores.OFERTA_NO_VALIDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void crearListas() {
            int cprecios = ltb.Length / 3;
            crearTamañoListaVerificar();

            //for (int x = 0, y=0, z=0; x < cprecios; x=x+1) {
            //    if (Convert.ToDecimal(ltb[x * 3].Text) != 0)
            //    {
            //        ltbAVerificar[y] = ltb[x*3];
            //        ltbAVerificar[y+1] = ltb[(x*3) + 1];
            //        ltbAVerificar[y+2] = ltb[(x*3) + 2];
            //        y = y + 3;
            //    }
            //    else { 
            //        ltbEliminados[z] = ltb[x*3];
            //        z = z + 1;
            //    }
            //}
            for (int x = 0, y = 0, z = 0; x < cprecios; x = x + 1) {
                if (lchk[(x+1)*3-1].Checked == true)
                {
                    ltbAVerificar[y] = ltb[x * 3];
                    ltbAVerificar[y + 1] = ltb[(x * 3) + 1];
                    ltbAVerificar[y + 2] = ltb[(x * 3) + 2];
                    y = y + 3;
                }
                else {
                    ltbEliminados[z] = ltb[x * 3];
                    z = z + 1;
                }
            }
         }

        private void crearTamañoListaVerificar(){
            int y = 0;
            for (int x = 0; x < (ltb.Length / 3); x++)
            {
                if (lchk[(x+1)*3-1].Checked == true)
                {
                    y = y + 1;
                }
            }
            ltbAVerificar = new TextBox[(y) * 3];
            if (y * 3 != ltb.Length)
            {
               ltbEliminados = new TextBox[(ltb.Length-(y*3))];
            }
        }
        private bool verificarEscalaPrecios() {
            bool valido= true;
            for (int x = 0, y = 0; x < ltbAVerificar.Length / 3; x = x + 1)
            {
                int z = (x + 1) * 3 - 1;
                if (lchk[z].Checked)
                {
                    if (x + 1 < ltbAVerificar.Length / 3)
                    {
                        if (Convert.ToDecimal(ltbAVerificar[y].Text) < Convert.ToDecimal(ltbAVerificar[y + 3].Text))
                        {
                            return false;
                        }
                        if (Convert.ToDecimal(ltbAVerificar[y + 1].Text) > Convert.ToDecimal(ltbAVerificar[y + 2].Text))
                        {
                            return false;
                        }
                        if (Convert.ToDecimal(ltbAVerificar[y + 2].Text) >= Convert.ToDecimal(ltbAVerificar[y + 4].Text))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (Convert.ToDecimal(ltbAVerificar[y + 2].Text) != 0)
                        {
                            if (Convert.ToDecimal(ltbAVerificar[y + 1].Text) > Convert.ToDecimal(ltbAVerificar[y + 2].Text))
                            {
                                return false;
                            }
                        }
                    }
                }
                y = y + 3;
            }
            return valido;
        }
        private bool guardar() {
            bool exito=true;
            for (int x = 0; x < ltbAVerificar.Length / 3; x = x + 1)
            {
                string[] orden = ltbAVerificar[x*3].Name.Split('_');
                DateTime fechaIni = DateTime.ParseExact(tbFechaInicio.Text + " " + tbHoraInicio.Text, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text + " " + tbHoraFin.Text, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                Decimal precioVenta = Convert.ToDecimal(ltbAVerificar[x * 3].Text);
                Decimal cantMin = Convert.ToDecimal(ltbAVerificar[(x * 3) + 1].Text);
                Decimal cantMax = Convert.ToDecimal(ltbAVerificar[(x * 3) + 2].Text);
                if (chkCantidadUnidadCompra.Checked)
                {
                    precioVenta /= articulo.relacionVenta;
                    cantMin /= articulo.relacionVenta;
                    cantMax /= articulo.relacionVenta;
                }
                precioVenta = RNArticuloOferta.quitarImpuestoAPrecio(precioVenta, articulo);
                ArticuloOferta artOferta = new ArticuloOferta(Convert.ToInt32(orden[1]), RNArticuloOferta.calculaMargenUtilidad(precioVenta, articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta), precioVenta, cantMin, cantMax, RNArticuloOferta.calculaMontoUtilidad(precioVenta, articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta), fechaIni, fechaFin, tipo);
                Result<int> result = iArticuloOferta.guardarOfertaVolanteBanda(artOferta, idArticulo);
                if (!result.isSuccess())
                {
                     exito = false;
                }
            }
            return exito;
        }
        private bool eliminar()
        {
            bool exito = true;
            if (ltbEliminados != null)
            {
                for (int x = 0; x < ltbEliminados.Length / 3; x = x + 1)
                {
                    string[] orden = ltbEliminados[x].Name.Split('_');
                    ArticuloOferta artOferta = new ArticuloOferta(Convert.ToInt32(orden[1]), tipo);
                    Result<int> result = iArticuloOferta.eliminarOfertaVolanteBanda(artOferta, idArticulo);
                    if (!result.isSuccess())
                    {
                        exito = false;
                    }
                }
            }
            return exito;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            actualizarGrid();
            this.Close();
        }
        private void accionAtajos(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        public void cambioEstadoCheck(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            if (chk.Checked)
            {
                string[] s = chk.Name.Split('_');
                int x = Convert.ToInt32(s[1])-1;
                tbPrecios[x][4] = "1";

            }
            else {
                string[] s = chk.Name.Split('_');
                int x = Convert.ToInt32(s[1])-1;
                tbPrecios[x][4] = "0";
            }
        }
        private void chkCantidadUnidadCompra_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCantidadUnidadCompra.Checked)
            {
                for (int i = 0; i < ltb.Count(); i += 3)
                {
                    ltb[i].Text = (Convert.ToDecimal(ltb[i].Text) * articulo.relacionVenta).ToString("0.##");
                    ltb[i + 1].Text = (Convert.ToDecimal(ltb[i + 1].Text) * articulo.relacionVenta).ToString("0.##");
                    ltb[i + 2].Text = (Convert.ToDecimal(ltb[i + 2].Text) * articulo.relacionVenta).ToString("0.##");
                }
            }
            else
            {
                for (int i = 0; i < ltb.Count(); i += 3)
                {
                    ltb[i].Text = (Convert.ToDecimal(ltb[i].Text) / articulo.relacionVenta).ToString("0.##");
                    ltb[i + 1].Text = (Convert.ToDecimal(ltb[i + 1].Text) / articulo.relacionVenta).ToString("0.##");
                    ltb[i + 2].Text = (Convert.ToDecimal(ltb[i + 2].Text) / articulo.relacionVenta).ToString("0.##");
                }
            }
        }
    }
}
