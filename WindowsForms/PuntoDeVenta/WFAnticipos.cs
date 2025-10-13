using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFAnticipos : Form,IMensajesEnPuntoVenta
    {
        public WFAnticipos()
        {
            InitializeComponent();
        }

        public WFAnticipos(bool esAgregarCliente)
        {
            InitializeComponent();


           


        }

        public IMensajesEnPuntoVenta contrato { get; set; }

        //private void WFAnticipos_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Escape)
        //    {
        //        this.Close();
        //    }
        //    else if (e.Control && e.KeyCode == Keys.G)
        //    {
        //        //Aceptar
        //    }
        //}


        public void verificar()
        {
            bool existe = false;
            bool valido = false;
            string telefono = "";

            string id_tarjeta = "";

            //telefono = txtTelefono.Text;



            if (telefono.Length != 10)
            {
                MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                //txtTelefono.Focus();
                valido = false;
            }
            else
            {
                valido = true;
            }

            if (valido)
            {
                CodigoRespuesta3 cr = null;
                if (cr != null && cr.status)
                    //VariablesGlobales.idClienteCRM = cr.id;

                    contrato.Ejecutar2(cr, telefono);
                this.Close();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

            //verificar();


            registrarCliente("");


            
            //else
            //{
            //    contrato.Ejecutar("");
            //    this.Close();
            //}

            //if (!existe && valido)
            //{
            //    CodigoRespuesta cr = enviarTicketConcurso(telefono);

            //    if (cr.success)
            //    {
            //        MessageBox.Show("Se registro correctamente al cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        this.Close();
            //    }
            //    else
            //    {
            //        MessageBox.Show("No se registro al cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        this.Close();
            //    }
            //}
        }

        private void registrarCliente(string telefono)
        {
            CodigoRespuesta3 cr = enviarRegistro();
            if (cr != null && cr.status)
            {
                //VariablesGlobales.idClienteCRM = cr.id;

                contrato.Ejecutar2(cr, telefono);
                this.Close();
            }
            else
            {
                MessageBox.Show("No pudimos registrar al cliente en este momento, aun así puede disfrutar de los beneficios, intentaremos registrarlo mas adelante", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                contrato.Ejecutar3(cr, telefono);
            }
        }

        private CodigoRespuesta3 enviarRegistro()
        {
            CodigoRespuesta3 cr = null;
            try
            {
                return cr;
            }
            catch (Exception ex)
            {


            }
            return cr;
        }



        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajeMB(string mensaje)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajeError(Error error)
        {
            throw new NotImplementedException();
        }

        public bool mostrarMensajeRespuesta(string titulo, string mensaje)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar(CodigoRespuesta3 texto,string telefono)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar2(CodigoRespuesta3 texto, string telefono)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar3(CodigoRespuesta3 texto, string telefono)
        {
            throw new NotImplementedException();
        }

        public void EjecutarCliente(ClienteJardines texto)
        {
            throw new NotImplementedException();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void WFAnticipos_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {

                DialogResult dRes = MessageBox.Show("¿Desea Cerrar el registro?, Recuerda que los clientes registrados tienen precios preferenciales en algunos artículos", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }

                
            }
            //else if (e.Control && e.KeyCode == Keys.G)
            //{
            //    //Aceptar
            ////}

            //if (e.KeyCode == Keys.Enter)
            //{
            //    string telefono = String.Empty;
            //    //telefono=txtTelefono.Text;

            //    if (telefono.Length == 10)
            //    {
            //        verificarCliente(telefono);
            //    }
            //    else
            //    {
            //        MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //    }
                
            //}
        }

        private void WFAnticipos_Load(object sender, EventArgs e)
        {
            LlenarAnticiposCliente(1);
        }

        private void LlenarAnticiposCliente(int idCliente)
        {
            List<AnticiposLista> list = new List<AnticiposLista>();

            AnticiposLista obj=new AnticiposLista();

            obj.fecha = Convert.ToDateTime("09/03/2024");

            obj.monto = 15000;

            obj.formaPago = "EFECTIVO";

            list.Add(obj);

            dataGridView1.DataSource= list;
        }

        //private void verificarCliente(string sTelefono)
        //{
        //    CodigoRespuesta3 cr = verificarClienteRegistrado(sTelefono);
        //    if (cr != null && cr.status)
        //    {
        //        //VariablesGlobales.idClienteCRM = cr.id;

        //        contrato.Ejecutar2(cr, sTelefono);
        //        this.Close();
        //    }

        //    else
        //    {
        //        MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //        desbloquearCampos();
        //    }
        //}







    }


    public partial class AnticiposLista
    {


        public DateTime fecha { get; set; }

        public decimal monto { get; set; }
        public string formaPago { get; set; }

    }


}
