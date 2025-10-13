using Core;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;
using Facturacion;
using System.Data.SqlClient;

namespace WindowsForms.Catalogo
{
    public partial class WFRecepcionProveedor :Form
    {
        public IBancoABC iBanco;
        public bool editar;

        public WFRecepcionProveedor() 
        {
            
        }

        void WFRecepcionProveedor_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void limpiar()
        {            
            tbDescripcion.Text = "";
            tbDescripcion.Enabled = true;
            tbDescripcion.Focus();
            errorProvider1.SetError(tbDescripcion, "");
            //chkActivo.Checked = true;
            //chkPuntoVenta.Checked = false;
            //chkActivo.Enabled = false;
            editar = false;
            btnGuardar.Text = "Guardar";
        }

        private void guardar()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbDescripcion.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcion, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.banco, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.banco, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void realizarAccionGuardar(bool tienePermiso)
        {
            //if (tienePermiso)
            //{
            //    String _descripcionBanco = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
            //    bool _activo = chkActivo.Checked;
            //    bool _enPuntoVenta = chkPuntoVenta.Checked;
            //    if (editar)
            //    {
            //        Banco submarca = new Banco(_descripcionBanco, _activo, _enPuntoVenta);
            //        Result<int> result = iBanco.actualizar(submarca);
            //        if (result.isSuccess())
            //        {
            //            limpiar();
            //            MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        }
            //        else
            //        {
            //            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //    else
            //    {
            //        Banco banco = new Banco(_descripcionBanco, true, _enPuntoVenta);
            //        Result<int> result = iBanco.guardar(banco);
            //        if (result.isSuccess())
            //        {
            //            limpiar();
            //            MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        }
            //        else
            //        {
            //            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //}
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void tbDescripcion_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorDescripcion();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private void consultarPorDescripcion()
        {
            //string descripcion = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
            //if (!string.IsNullOrWhiteSpace(descripcion))
            //{
            //    errorProvider1.SetError(tbDescripcion, "");
            //    Result<Banco> result = iBanco.consultarPorDescripcion(tbDescripcion.Text.TrimStart().TrimEnd().ToUpper());
            //    if (result.isSuccess())
            //    {
            //        Banco ban = result.getResult();
            //        tbDescripcion.Text = ban.descripcion;
            //        tbDescripcion.Enabled = false;
            //        chkActivo.Checked = ban.activo;
            //        chkPuntoVenta.Checked = ban.enPuntoVenta;
            //        chkActivo.Enabled = true;
            //        editar = true;
            //        btnGuardar.Text = "Actualizar";
            //    }
            //    else
            //    {
            //        Error error = result.getError();
            //        if (error._message != Errores.SIN_RESULTADOS)
            //        {
            //            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //}
            //else
            //{
            //    errorProvider1.SetError(tbDescripcion, Errores.NO_VACIO);
            //}
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }
        
        private void tbDescripcion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Banco, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            //Result<Banco> result = iBanco.buscarPorId(Convert.ToInt32(ID));
            //if (result.isSuccess())
            //{
            //    Banco ban = result.getResult();
            //    tbDescripcion.Text = ban.descripcion;
            //    tbDescripcion.Enabled = false;
            //    chkActivo.Checked = ban.activo;
            //    chkActivo.Enabled = true;
            //    chkPuntoVenta.Checked = ban.enPuntoVenta;
            //    editar = true;
            //    errorProvider1.SetError(tbDescripcion, "");
            //    btnGuardar.Text = "Actualizar";
            //}
            //else
            //{
            //    Error error = result.getError();
            //    if (error._message != Errores.SIN_RESULTADOS)
            //    {
            //        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
        }

        private void tbDescripcion_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDescripcion.Text))
            {
                errorProvider1.SetError(tbDescripcion, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(tbDescripcion, "");
            }
        }

        private void tbDescripcion_Leave(object sender, EventArgs e)
        {
            consultarPorDescripcion();
        }

        private void WFRecepcionProveedor_Load(object sender, EventArgs e)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select  CONVERT(VARCHAR(30), pr.fecha, 103),pro.clave,pro.nombre from proveedorRecepcion pr inner join proveedor pro on pr.idProveedor=pro.id_proveedor order by fecha";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                List< consultaRecepcion > lista=new List<consultaRecepcion>();

                while (dr.Read())
                {
                    consultaRecepcion obj = new consultaRecepcion();
                   obj.Fecha = dr[0].ToString();
                    obj.Clave = dr[1].ToString();
                    obj.Nombre = dr[2].ToString();

                    lista.Add(obj);
                }


                dataGridView1.DataSource=lista;

                //usuario = "qa00cv01-02";
                //pass = "rojo2012";

                //generador = new GenerarPDF();

                //////bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }


    internal class consultaRecepcion
    {
        public string Fecha { get; set; }
        public string Clave { get; set; }
        public string Nombre { get; set; }
    }
}
