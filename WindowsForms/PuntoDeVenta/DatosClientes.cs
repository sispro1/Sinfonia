using Core.Modelos;
using Core.ModelosWebServices;
using Facturacion;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Recargas;

namespace WindowsForms.PuntoDeVenta
{
    public partial class DatosClientes : Form
    {
        public DatosClientes()
        {
            InitializeComponent();
            this.KeyPreview = true; // Importante para capturar teclas
            this.KeyDown += new KeyEventHandler(TuFormulario_KeyDown);
        }




        private void txtBuscarCliente_Leave(object sender, EventArgs e)
        {
            // Aquí puedes colocar la lógica que deseas ejecutar cuando el TextBox pierde el foco
            string texto = txtBuscarCliente.Text;
          //  MessageBox.Show("El TextBox perdió el foco. Texto ingresado: " + texto);

            BuscarCliente(texto);
        }

        private void TuFormulario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); // Cierra el formulario
                              // O puedes usar: this.DialogResult = DialogResult.Cancel;
            }
        }

        private void txtBuscarCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Aquí puedes colocar la lógica que deseas ejecutar cuando se presiona Enter
                string texto = txtBuscarCliente.Text;
              //  MessageBox.Show("Se presionó Enter. Texto ingresado: " + texto);

                // Opcional: Puedes evitar que se emita el sonido de "beep" al presionar Enter
                e.SuppressKeyPress = true;

                BuscarCliente( texto );

                if (VariablesGlobales.idClienteCRM != 0)
                {
                   


                        //WFPuntoDeVenta pv = Application.OpenForms.OfType<WFPuntoDeVenta>().SingleOrDefault();


                        //foreach (PromocionTiempo p in lista)
                        //{

                        //    pv.addPRomoGrid(p.Clave,Convert.ToDecimal(p.CantidadNecesaria));

                        //}

                        label3.Text= VariablesGlobales.idClienteCRM.ToString();

                        VariablesGlobales.idClienteCRM = 0;

                        //this.Close();

                    

                    //else
                    //{
                    //    VariablesGlobales.idClienteCRM = 0;

                    //    MessageBox.Show("No se encontraron Promociones Acumuladas para este Cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //}
                }

            }
        }

        private void imprimirPromociones(List<PromocionTiempo> lista)
        {

            FormatoPromociones fp=new FormatoPromociones();
            fp.NumeroCliente = VariablesGlobales.numeroCliente;
            fp.Promociones= lista;

            ControlImpresion control = new ControlImpresion(fp, new GenerarPDF());
            control.imprimirPromociones();
            //ticket.tipoCopia = "CLIENTE";
            //control = new ControlImpresion(ticket, generador);
           // control.imprimirTicketBanamex();
        }

        private List<PromocionTiempo> buscarPromocionesCliente(int idClienteCRM)
        {

            List<PromocionTiempo> listaPC = new  List<PromocionTiempo>();
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "select p.clave as promocion,art.clave as clave,art.desc_super as descripcion,mad.usadoOferta as 'cantidad',case when pc.id_unidad_medida=art.id_unidad_compra then p.cantidad*art.relacion_venta else p.cantidad end as necesaria,(case when pc.id_unidad_medida=art.id_unidad_compra then p.cantidad*art.relacion_venta else p.cantidad end)-usadoOferta as 'Resta',umc.descripcion as unidad,Convert(date,vigencia_fin) as vigencia,artrel.clave as regalo, artrel.desc_super as 'descRegalo',pr.cantidad as CantidadPromo, umrel.descripcion as unidadRegalo, case when pr.id_unidad_medida=artrel.id_unidad_compra then pr.cantidad*artrel.relacion_venta else pr.cantidad end as 'cantRegalo', case when (case when pr.id_unidad_medida=artrel.id_unidad_compra then pr.cantidad*artrel.relacion_venta else pr.cantidad end)<3 then round((select (precio_venta*(1+(ieps.tasa/100)))*(1+(iva.tasa/100)) from articulo_precio ap where ap.id_articulo=artrel.id_articulo and no_orden=1 ) ,2) else round((select (precio_venta*(1+(ieps.tasa/100)))*(1+(iva.tasa/100)) from articulo_precio ap where ap.id_articulo=artrel.id_articulo and no_orden=3 ) ,2) end as precio from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join articulo art on mad.id_articulo=art.id_articulo inner join promocion_compra pc on art.clave=pc.clave inner join promocion p on pc.id_promocion=p.id_promocion and p.id_promocion_aplicacion=1 AND vigencia_inicio <= CONVERT(date, GETDATE()) AND vigencia_fin >= CONVERT(date, GETDATE()) and ((SELECT ISNULL(SUM(aplicadas), 0) FROM promocion_venta pv WHERE pv.id_promocion = p.id_promocion) < limite_sucursal OR limite_sucursal = 0) inner join promocion_regalo pr on p.id_promocion=pr.id_promocion inner join articulo artrel on pr.id_articulo=artrel.id_articulo inner join unidad_medida umrel on pr.id_unidad_medida=umrel.id_unidad_medida inner join unidad_medida umc on art.id_unidad_venta=umc.id_unidad_medida  inner join impuesto ieps on artrel.id_ieps_venta=ieps.id_impuesto inner join impuesto iva on artrel.id_iva_venta=iva.id_impuesto WHERE  ma.id_movimiento_almacen_tipo=12 and   ma.idClienteCRM=" + idClienteCRM+" and mad.importe>0 and usadoOferta>0  and mad.fecha_devuelto is null and mad.fecha_devuelto is null";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        PromocionTiempo pc =new PromocionTiempo();

                        ////ProvedorRecargas obj = new ProvedorRecargas();
                        //pc.IdProvedorRecargas = Convert.ToDecimal(dr["idProvedorRecargas"].ToString());
                        //pc.NombreProveedor = dr["nombreProveedor"].ToString();
                        //pc.Activo = Convert.ToBoolean(dr["activo"].ToString());


                        pc.PromocionCodigo = dr["promocion"].ToString();
                        pc.Clave = dr["clave"].ToString();
                        pc.Descripcion = dr["descripcion"].ToString();
                        pc.Cantidad = (int)Convert.ToDecimal(dr["cantidad"].ToString());
                        pc.CantidadNecesaria = (int)Convert.ToDecimal(dr["necesaria"].ToString());
                        pc.Resta = (int)Convert.ToDecimal(dr["Resta"].ToString());
                        pc.unidad = dr["unidad"].ToString();
                        pc.Vigencia = Convert.ToDateTime(dr["vigencia"].ToString());
                        pc.Regalo = dr["regalo"].ToString();
                        pc.DescripcionRegalo = dr["descRegalo"].ToString();
                        pc.CantidadPromo = (int)Convert.ToDecimal(dr["CantidadPromo"].ToString());
                        pc.UnidadRegalo = dr["unidadRegalo"].ToString();
                        pc.CantidadRegalo = (int)Convert.ToDecimal(dr["cantRegalo"].ToString());
                        pc.Precio = Convert.ToDecimal(dr["precio"].ToString())*pc.CantidadRegalo;


                        listaPC.Add(pc);

                        //cr = new CodigoRespuesta3(true, 0, dr[1].ToString(), Convert.ToDecimal(dr[0].ToString()));



                    }

                    bd.Cerrar();



                }
                catch (Exception ex)
                {



                }





            }
            catch (Exception ex)
            {


            }
            return listaPC;
        
        }

        private void BuscarCliente(string texto)
        {
            if (texto.Length == 6 && char.IsDigit(texto[0]))
            {
                VariablesGlobales.idClienteCRM = 0;
                VariablesGlobales.esEmpleado = false;
                WFClienteCRM ventanaCliente = new WFClienteCRM(texto);
                ventanaCliente.verificarClientePorLlavero();
                ventanaCliente.StartPosition = FormStartPosition.CenterScreen;
                //ventanaCliente.contrato = (Core.Interfaces.EnlaceBanco.IMensajesEnPuntoVenta)this;
                // ventanaCliente.ShowDialog();
                if (VariablesGlobales.idClienteCRM == 0)
                {
                    MessageBox.Show("Este Llavero no ha sido Asignado a un Cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                    
                }
                else
                {
                    VariablesGlobales.llavero = "";
                }

                txtBuscarCliente.Text = "";


            }
            else if (texto.Length == 10)
            {
                VariablesGlobales.idClienteCRM = 0;
                VariablesGlobales.esEmpleado = false;
                WFClienteCRM ventanaCliente = new WFClienteCRM(texto);
                ventanaCliente.verificarClientePorTelefono();
                ventanaCliente.StartPosition = FormStartPosition.CenterScreen;
                //ventanaCliente.contrato = (Core.Interfaces.EnlaceBanco.IMensajesEnPuntoVenta)this;
                // ventanaCliente.ShowDialog();
                if (VariablesGlobales.idClienteCRM == 0)
                {
                    MessageBox.Show("Este número de teléfono no pertenece a ningún cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   
                }
                else
                {
                    VariablesGlobales.llavero = "";
                }

                txtBuscarCliente.Text = "";
            }
            else
            {
                MessageBox.Show("Ingresa un llavero válido o 10 digitos para número de teléfono", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        
    }
}
