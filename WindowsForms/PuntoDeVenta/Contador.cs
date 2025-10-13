using FunGenerales;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using FunGenerales;
using System.Diagnostics;

namespace WindowsForms.PuntoDeVenta
{
    public partial class Contador : Form
    {
        SqlDataReader TB;
        Int32 Ra = 0, P1 = 0;
        double Importe = 0, Total = 0;
        string Conteo = "", Codigo, Id;
        private delegate void DelegateAcceso(string accion);
        string Sucursal;

        public Contador( string _sucursal)
        {
            InitializeComponent();
            Sucursal = _sucursal;

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            
            if (txtTotal.Text.Equals("") | txtTotal.Text.Equals("0.00"))
            {
                MessageBox.Show("No existe conteo");
            }
            else
            {
                TB = BD.Tabla("SELECT ISNULL(MAX(Id),0)+1 FROM vale_efectivo WHERE CAST(Fecha AS DATE)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'", true);
                Id = Convert.ToInt32(TB.GetValue(0)).ToString("0#");
                Codigo = DateTime.Now.ToString("yyMMdd") + Id;
                TB.Close();
                BD.Ejecuta("INSERT INTO vale_efectivo (Id,Fecha,Codigo,Importe) VALUES ('" + Id + "',GETDATE(),'" + Codigo + "','" + txtTotal.Text.Replace(",", "") + "')", Suc: true);
                Application.DoEvents();
                //prnTicket.PrinterSettings.PrinterName = Variables.ImpresoraT;
                PrintPreviewDialog vprevia = new PrintPreviewDialog();
                vprevia.Document = prnTicket;
                vprevia.Width = 300;
                vprevia.Height = 600;
                vprevia.ShowDialog();
                Borrar();
                this.Close();
            }
        }

        private void Calcula(TextBox V, TextBox C, TextBox I)
        {
            try
            {
                Importe = Convert.ToDouble(Conteo.Substring(P1 + 4, 4));
                if (Importe == 0.1) Importe = 0.5;
                V.Text = Importe.ToString();
                C.Text = Conteo.Substring(P1 + 17, 2);
                Importe *= Convert.ToDouble(C.Text);
                I.Text = Importe.ToString("#,##0.00");
                Total += Importe;
            }
            catch { }
        }

        private void Contador_Load(object sender, EventArgs e)
        {
            try
            {
                string Puerto = "";
                TB = BD.Tabla("Select valor from variable_config where nombre='PUERTO MONEDAS'", true);
                Puerto = Convert.ToString(TB.GetValue(0));
                serialPort1 = new SerialPort(Puerto, 1200, Parity.None, 8, StopBits.One);
                serialPort1.Handshake = Handshake.None;
                serialPort1.DataReceived += new SerialDataReceivedEventHandler(sp_DataReceived);
                serialPort1.ReadTimeout = 500;
                serialPort1.WriteTimeout = 500;
                serialPort1.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Contador_FormClosed(object sender, FormClosedEventArgs e)
        {
            serialPort1.Close();
        }

        private void prnTicket_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Rectangle Rec = new Rectangle(1, 1, 50, 60);
            Font fnt = new Font("Arial", 10, FontStyle.Bold);
            Font fntC = new Font("IDAutomationHC39M Free Version", 12);
            e.Graphics.DrawImage(picLogo.Image, Rec);
            Rec.X += Rec.Width;
            Funciones.ImpRec(e, ref Rec, "ABARROTES CASA VARGAS" + Environment.NewLine + "S.A. DE C.V." + Environment.NewLine + "Vale para pago con morralla", fnt, 4, false, Ancho: 230, Inicio: 1, Alto: 10);
            Rec.Height = 20;
            Funciones.ImpRec(e, ref Rec, Sucursal, fnt, 3, false, Ancho: 135);
            Funciones.ImpRec(e, ref Rec, DateTime.Now.ToString("dd-MMM-yyyy HH:mm").Replace(".", "").ToUpper(), fnt, 5, false, Inicio: 1);
            Funciones.ImpRec(e, ref Rec, "Moneda de", fnt, 4, Ancho: 90);
            Funciones.ImpRec(e, ref Rec, "Contadas", fnt, 4);
            Funciones.ImpRec(e, ref Rec, "Importe", fnt, 4, Inicio: 1);
            if (!textBox1.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox1.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox2.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox21.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox4.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox4.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox3.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox20.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox6.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox6.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox5.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox19.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox8.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox8.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox7.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox18.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox10.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox10.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox9.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox17.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox12.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox12.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox11.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox16.Text, fnt, 4, Inicio: 1);
            }
            if (!textBox14.Text.Equals(""))
            {
                Funciones.ImpRec(e, ref Rec, textBox14.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox13.Text, fnt, 4);
                Funciones.ImpRec(e, ref Rec, textBox15.Text, fnt, 4, Inicio: 1);
            }
            Funciones.ImpRec(e, ref Rec, "", fnt, 4);
            Funciones.ImpRec(e, ref Rec, "TOTAL", fnt, 4);
            Funciones.ImpRec(e, ref Rec, txtTotal.Text, fnt, 4, Inicio: 1, Alto: 10);
            Rec.Height = 80;
            Funciones.ImpRec(e, ref Rec, "*" + Codigo + "*", fntC, 4, false, Ancho: 280);
        }

        void sp_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (this.Enabled == true)
            {
                Thread.Sleep(500);
                string data = serialPort1.ReadExisting();
                this.BeginInvoke(new DelegateAcceso(si_DataReceived), new object[] { data });
            }
        }

        private void si_DataReceived(string accion)
        {
            if (Ra == 0)
            {
                Conteo = "";
                Borrar();
            }
            Ra++;
            Conteo += accion.Replace("\r", "*").Replace("\n", "").Replace("-", "").Replace("AMOUNT", "");
            Total = 0;
            P1 = Conteo.IndexOf("*1");
            if (P1 > 0) Calcula(textBox1, textBox2, textBox21);
            P1 = Conteo.IndexOf("*2");
            if (P1 > 0) Calcula(textBox4, textBox3, textBox20);
            P1 = Conteo.IndexOf("*3");
            if (P1 > 0) Calcula(textBox6, textBox5, textBox19);
            P1 = Conteo.IndexOf("*4");
            if (P1 > 0) Calcula(textBox8, textBox7, textBox18);
            P1 = Conteo.IndexOf("*5");
            if (P1 > 0) Calcula(textBox10, textBox9, textBox17);
            P1 = Conteo.IndexOf("*6");
            if (P1 > 0) Calcula(textBox12, textBox11, textBox16);
            P1 = Conteo.IndexOf("*7");
            if (P1 > 0) Calcula(textBox14, textBox13, textBox15);
            txtTotal.Text = Total.ToString("#,##0.00");
            if (Conteo.IndexOf("END") > 0) Ra = 0;
        }

        private void Borrar()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox10.Text = "";
            textBox11.Text = "";
            textBox12.Text = "";
            textBox13.Text = "";
            textBox14.Text = "";
            textBox15.Text = "";
            textBox16.Text = "";
            textBox17.Text = "";
            textBox18.Text = "";
            textBox19.Text = "";
            textBox20.Text = "";
            textBox21.Text = "";
            txtTotal.Text = "";
            Ra = 0;
            Application.DoEvents();
        }

    }
}
