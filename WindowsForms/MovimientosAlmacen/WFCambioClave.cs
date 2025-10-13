using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using Core.Modelos;
using Repositorio.MovimientosAlmacen;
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

namespace WindowsForms.MovimientosAlmacen
{
    public partial class WFCambioClave : Form
    {

        public decimal CantNecesaria = 0;
        public decimal CantConvert = 0;
        public int idAlmacen = 0;
        public decimal existenciaAlmacen = 0;


        public decimal cantSalida = 0;

        public decimal relacionConversion = 0;
        string unidadSuperOrigen = "";

        public List<ArticuloConvertir> lstArticulos;
        public List<ArticuloConvertir> lstArticulosAux;

        public ArticuloConvertir articuloBuscado;

        public ArticuloOrigen articuloOrigen;
        public List<AlmacenExistencia> lstAlmacen;
        private int dgvArticulosDobleClic;

        public WFCambioClave()
        {
            InitializeComponent();
            lstArticulos = new List<ArticuloConvertir>();
            lstArticulosAux = new List<ArticuloConvertir>();
            //dgArticulos.CellDoubleClick += dgvArticulosDobleClic;

            txtClaveConvertir.Focus();


        }


        private void txtClaveConvertir_TextChanged(object sender, EventArgs e)
        {
            //limpiarCampos();

            articuloOrigen = new ArticuloOrigen();

            articuloOrigen = ObtenerArticuloOrigen(txtClaveConvertir.Text);

            if (articuloOrigen.Clave != null)
            {
                relacionConversion = articuloOrigen.relacionConversion;
                unidadSuperOrigen = articuloOrigen.unSuper;
                txtDescripción.Text = articuloOrigen.Descripcion;
                txtRelacion.Text = relacionConversion.ToString();

                lstAlmacen = ObtenerAlmacenesExistencia(articuloOrigen.id_articulo);

                if (lstAlmacen.Count > 0)
                {
                    cbAlmacen.DataSource = lstAlmacen;
                    cbAlmacen.ValueMember = "id_almacen";
                    cbAlmacen.DisplayMember = "nombreAlmacen";

                    cbAlmacen.SelectedIndexChanged += cbAlmacen_SelectedIndexChanged;
                    setValorExistencia(Convert.ToInt32(cbAlmacen.SelectedValue));
                }

                txtClaveConvertir.Enabled = false;


            }


        }

        private void setValorExistencia(int _id_almacen)
        {

            decimal relacionConver = 0;
            string unidad = articuloOrigen.unSuper;

            idAlmacen = _id_almacen;
            existenciaAlmacen = (from AlmacenExistencia obj in lstAlmacen
                                 where obj.id_almacen == _id_almacen
                                 select obj.Existencia).FirstOrDefault();

            lblExistencia.Text = existenciaAlmacen + " " + unidadSuperOrigen;



        }

        private List<AlmacenExistencia> ObtenerAlmacenesExistencia(int id_articulo)
        {
            List<AlmacenExistencia> lista = new List<AlmacenExistencia>();



            Conexion.SqlServer bd = new Conexion.SqlServer();

            string sql = "select ae.id_almacen,alm.nombre,ae.existencia_actual from articulo_existencia ae inner join almacen alm on ae.id_almacen=alm.id_almacen where id_articulo=" + id_articulo + " and existencia_actual>0 and ae.id_almacen in(1,2,4,5)";

            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    AlmacenExistencia obj = new AlmacenExistencia();

                    obj.id_almacen = Convert.ToInt32(dr[0].ToString());
                    obj.nombreAlmacen = dr[1].ToString();
                    obj.Existencia = Convert.ToDecimal(dr[2].ToString());

                    lista.Add(obj);
                }

                bd.Cerrar();
            }




            else
            {
                MessageBox.Show("No se encontró existencia de este articulo en ningún almacen", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




            return lista;
        }

        private ArticuloOrigen ObtenerArticuloOrigen(string ClaveArticulo)
        {

            ArticuloOrigen obj = new ArticuloOrigen();



            Conexion.SqlServer bd = new Conexion.SqlServer();

            string sql = "SELECT id_articulo,clave,desc_super,umv.descripcion,ISNULL(art.relacionConversion,1) FROM articulo art inner join unidad_medida umv on art.id_unidad_venta=umv.id_unidad_medida inner join unidad_medida umc on art.id_unidad_compra=umc.id_unidad_medida   where art.clave='" + ClaveArticulo + "'";

            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);

            if (dr.HasRows)
            {
                while (dr.Read())
                {


                    obj.id_articulo = Convert.ToInt32(dr[0].ToString());
                    obj.Clave = dr[1].ToString();
                    obj.Descripcion = dr[2].ToString();
                    obj.unSuper = dr[3].ToString();
                    obj.relacionConversion = Convert.ToDecimal(dr[4].ToString());


                }

                bd.Cerrar();
            }




            else
            {
                MessageBox.Show("No se encontró información del articulo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




            return obj;
        }


        private ArticuloConvertir ObtenerArticuloDestino(string ClaveArticulo)
        {

            ArticuloConvertir obj = new ArticuloConvertir();



            Conexion.SqlServer bd = new Conexion.SqlServer();

            string sql = "SELECT id_articulo,clave,desc_super,0,umc.descripcion,0,umv.descripcion,art.relacion_venta FROM articulo art inner join unidad_medida umv on art.id_unidad_venta=umv.id_unidad_medida inner join unidad_medida umc on art.id_unidad_compra=umc.id_unidad_medida   where art.clave='" + ClaveArticulo + "'";

            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);

            if (dr.HasRows)
            {
                while (dr.Read())
                {


                    obj.id_articulo = Convert.ToInt32(dr[0].ToString());
                    obj.Clave = dr[1].ToString();
                    obj.Descripcion = dr[2].ToString();
                    obj.Mayoreo = 0;
                    obj.unMayoreo = dr[4].ToString();
                    obj.Super = 0;
                    obj.unSuper = dr[6].ToString();
                    obj.relacionVenta = Convert.ToDecimal(dr[7].ToString());


                }

                bd.Cerrar();
            }




            else
            {
                MessageBox.Show("No se encontró información del articulo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




            return obj;
        }

        private void limpiarCampos()
        {
            dgArticulos.Rows.Clear();
            dgArticulos.DataSource = null;

            txtClaveConvertir.Text = "";
            txtDescripción.Text = "";
            txtRelacion.Text = "";
            txtCantidadConvert.Text = "";
            tbCantidad.Text = "";
            tbNombreArticulo.Text = "";
            tbClaveArticulo.Text = "";
            tbTotalAConvertir.Text = "";
            tbTotalConvertida.Text = "";

            cbAlmacen.DataSource = null;
            txtUnidadMedida.Text = "";
            CantNecesaria = 0;
            CantConvert = 0;
            idAlmacen = 0;
            existenciaAlmacen = 0;

            lstArticulos = new List<ArticuloConvertir>();
            lstArticulosAux = new List<ArticuloConvertir>();
            lstAlmacen = new List<AlmacenExistencia>();
            articuloOrigen = null;

            btnGuardar.Enabled = true;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            decimal cant = Convert.ToDecimal(txtCantidadConvert.Text);

            if (cant > 0)
            {
                if (cant <= existenciaAlmacen)
                {
                    CantNecesaria = cant * relacionConversion;

                    tbTotalAConvertir.Text = CantNecesaria.ToString();
                    cantSalida = cant;
                }
                else
                {
                    MessageBox.Show("La cantidad ingresada supera la existencia en ese almacen", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

        private void tbClaveArticulo_TextChanged(object sender, EventArgs e)
        {
            articuloBuscado = ObtenerArticuloBuscado(tbClaveArticulo.Text);

            if (articuloBuscado != null)
            {
                tbNombreArticulo.Text = articuloBuscado.Descripcion;
                txtUnidadMedida.Text = articuloBuscado.unSuper;
            }
        }

        private ArticuloConvertir ObtenerArticuloBuscado(string ClaveArticulo)
        {
            ArticuloConvertir obj = new ArticuloConvertir();



            Conexion.SqlServer bd = new Conexion.SqlServer();

            string sql = "SELECT id_articulo,clave,desc_super,umc.descripcion,umv.descripcion,art.relacion_venta FROM articulo art inner join unidad_medida umv on art.id_unidad_venta=umv.id_unidad_medida inner join unidad_medida umc on art.id_unidad_compra=umc.id_unidad_medida   where art.clave='" + ClaveArticulo + "'";

            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);

            if (dr.HasRows)
            {
                while (dr.Read())
                {

                    obj.id_articulo = Convert.ToInt32(dr[0].ToString());
                    obj.Clave = dr[1].ToString();
                    obj.Descripcion = dr[2].ToString();
                    obj.unMayoreo = dr[3].ToString();
                    obj.unSuper = dr[4].ToString();
                    obj.relacionVenta = Convert.ToDecimal(dr[5].ToString());



                }

                bd.Cerrar();
            }




            else
            {
                MessageBox.Show("No se encontró información del articulo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




            return obj;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarAgregar())
            {
                if (articuloBuscado != null)
                {


                    ArticuloConvertir obj = articuloBuscado;



                    decimal cantidad = Convert.ToDecimal(tbCantidad.Text);
                    decimal cantidadMayoreo = 0;
                    decimal sobrante = 0;

                    decimal Mayoreo = 0;
                    decimal super = 0;
                    if (cantidad > 0)
                    {
                        cantidadMayoreo = cantidad / obj.relacionVenta;

                        long MayoreoEntero = (long)cantidadMayoreo;

                        sobrante = cantidad - (Convert.ToInt32(MayoreoEntero) * obj.relacionVenta);

                        obj.Mayoreo = MayoreoEntero;
                        obj.Super = sobrante;
                    }

                    //obj.Mayoreo = Convert.ToDecimal(tbCantidad.Text) * obj.relacionVenta;
                    //obj.Super=

                    //lstArticulos.Add(obj);

                    int contador = 0;

                    contador = (from ArticuloConvertir art in lstArticulos
                                where art.id_articulo == obj.id_articulo
                                select obj).Count();

                    if (contador > 0)
                    {
                        lstArticulosAux = (from ArticuloConvertir art in lstArticulos
                                           where art.id_articulo != obj.id_articulo
                                           select obj).ToList();
                    }

                    lstArticulosAux.Add(obj);

                    lstArticulos = lstArticulosAux;


                    ActualizarGrid();

                    tbCantidad.Text = "";
                    tbNombreArticulo.Text = "";
                    tbClaveArticulo.Text = "";
                    txtUnidadMedida.Text = "";



                    //calcularTotalesPiezas();

                }

            }
        }

        private void ActualizarGrid()
        {
            CantConvert = 0;
            dgArticulos.Rows.Clear();
            foreach (ArticuloConvertir obj in lstArticulos)
            {
                dgArticulos.Rows.Add(
                    obj.Clave,
                    obj.Descripcion,
                    obj.Mayoreo,
                    obj.unMayoreo,
                    obj.Super,
                    obj.unSuper);
                CantConvert += RevertirCantidad(obj);
            }
            tbTotalConvertida.Text = CantConvert.ToString();

        }

        private void calcularTotalesPiezas()
        {
            throw new NotImplementedException();
        }

        private ArticuloConvertir ObtenerArticuloConvertir()
        {
            ArticuloConvertir obj = new ArticuloConvertir();


            string Clave = "";
            string Descripcion = "";
            decimal Mayoreo = 1;
            decimal Super = 1;
            string unMayoreo = "";
            string unSuper = "";






            return obj;
        }

        private bool ValidarAgregar()
        {
            bool resultado = true;


            if (tbNombreArticulo.Text == "")
            {
                resultado = false;
                MessageBox.Show("Selecciona un artículo válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (tbCantidad.Text == "")
            {
                resultado = false;
                MessageBox.Show("Ingresa una cantidad", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            return resultado;
        }

        private void cbAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            setValorExistencia(Convert.ToInt32(cbAlmacen.SelectedValue));

        }

        private void dgArticulos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = (e.RowIndex);
            string clave = dgArticulos.Rows[index].Cells[0].Value.ToString();
            //articuloBuscado = ObtenerArticuloBuscado(clave);



            ArticuloConvertir articulo = (from ArticuloConvertir art in lstArticulos
                                          where art.Clave == clave
                                          select art).FirstOrDefault();

            //if (contador > 0)
            //{
            lstArticulosAux = (from ArticuloConvertir art in lstArticulos
                               where art.Clave != clave
                               select art).ToList();
            //}
            //lstArticulosAux.Add(obj);

            llenarCamposEditar(articulo);
            lstArticulos = lstArticulosAux;
            ActualizarGrid();

        }

        private void llenarCamposEditar(ArticuloConvertir articuloConvertir)
        {
            tbClaveArticulo.Text = articuloConvertir.Clave;

            articuloBuscado = ObtenerArticuloBuscado(tbClaveArticulo.Text);

            if (articuloBuscado != null)
            {
                tbNombreArticulo.Text = articuloBuscado.Descripcion;
                txtUnidadMedida.Text = articuloBuscado.unSuper;
                decimal cantidad = RevertirCantidad(articuloConvertir);
                tbCantidad.Text = cantidad.ToString();
            }


        }

        private decimal RevertirCantidad(ArticuloConvertir articuloConvertir)
        {
            decimal cantidad = 0;

            decimal Mayoreo = articuloConvertir.Mayoreo * articuloConvertir.relacionVenta;


            cantidad = Mayoreo + articuloConvertir.Super;
            return cantidad;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (dgArticulos.SelectedRows.Count > 0)
            {

                foreach (DataGridViewRow row in dgArticulos.SelectedRows)
                {
                    int index = row.Index;

                    string clave = row.Cells[0].Value.ToString();

                    lstArticulosAux = (from ArticuloConvertir art in lstArticulos
                                       where art.Clave != clave
                                       select art).ToList();

                    lstArticulos = lstArticulosAux;


                    ActualizarGrid();

                    tbCantidad.Text = "";
                    tbNombreArticulo.Text = "";
                    tbClaveArticulo.Text = "";
                    txtUnidadMedida.Text = "";

                    MessageBox.Show("Articulo eliminado correctamente de la lista");

                }
            }
            else
            {
                MessageBox.Show("Primero seleccione el articulo a eliminar");
            }
        }

        private void btnLimpiarDetalle_Click(object sender, EventArgs e)
        {
            tbCantidad.Text = "";
            tbNombreArticulo.Text = "";
            tbClaveArticulo.Text = "";
            txtUnidadMedida.Text = "";
        }

        private void WFCambioClave_Load(object sender, EventArgs e)
        {
            txtClaveConvertir.Focus();
            //txtClaveConvertir.Enter += txtClaveConvertir_TextChanged;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            btnGuardar.Enabled = false;

            if (ValidarGuardar())
            {

                IMovimientoAlmacenEncabezado iMAE = new DAOMovimientosAlmacenEncabezado();

                //Result<Tuple<int, string>> a = IMAE.guardar()


                int idMovimientoAlmacen = 0;
                String folio = "";
                MovimientoAlmacenEncabezado ma = ObtenerMovimientoAlmacenSalida();
                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                    try
                    {



                      

                        Result<Tuple<int, string>> resE = iMAE.guardar(ma, ma.idMovimientoAlmacenTipo, ma.idReferencia, sqlConn, sqlTrans);

                        //Result<Tuple<int, string>> resE = IMAE.guardar();
                        //Result<bool> residCompraOrdenes;
                        if (resE.isSuccess())
                        {
                            Tuple<int, string> tupla = resE.getResult();
                            idMovimientoAlmacen = tupla.Item1;
                            folio = tupla.Item2;
                        }

                        else
                        {
                            MessageBox.Show("Error al guardar el movimiento Almacen Encabezado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            sqlTrans.Rollback();
                        }
                        sqlTrans.Commit();

                        


                    }
                    catch (Exception ex)
                    {
                        sqlTrans.Rollback();
                    }
                }
                if (idMovimientoAlmacen > 0)
                {
                    guardarSalida(idMovimientoAlmacen, ma.idAlmacen, cantSalida, articuloOrigen);
                }


                if (idMovimientoAlmacen > 0)
                {
                    try
                    {


                        guardarEntradasMayoreo(idMovimientoAlmacen, folio);
                        guardarEntradasSuper(idMovimientoAlmacen, folio);

                        MessageBox.Show("Se guardo correctamente el movimiento");
                        limpiarCampos();
                    }
                    catch(Exception exe) {
                        MessageBox.Show("Ocurrio un error al guardar" + exe.Message);
                    }
                }
            }
        }

        private void guardarSalida(int idMovimientoAlmacen, int idAlmacen1, decimal cantSalida, ArticuloOrigen articuloOrigen)
        {
            IMovimientoAlmacenDetalle IMAD = new DAOMovimientoAlmacenDetalle();

            using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
            {
                sqlConn.Open();
                SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                try
                {
                    Result<bool> resE = IMAD.guardarPorClave(idMovimientoAlmacen, idAlmacen, cantSalida, articuloOrigen.Clave, articuloOrigen.unSuper, sqlConn, sqlTrans);

                    if (resE.isSuccess())
                    {
                        sqlTrans.Commit();
                    }
                }

                catch (Exception ex)
                {
                    sqlTrans.Rollback(); 
                }
            }
        }

        private void guardarEntradasSuper(int idMovAlm, string _folio)
        {
            lstArticulosAux = (from ArticuloConvertir art in lstArticulos
                               where art.Super > 0
                               select art).ToList();

            //lstArticulosAux = (from ArticuloConvertir art in lstArticulos
            //                   where art.Mayoreo > 0
            //                   select art).ToList();

            idAlmacen = 1;

            if (lstArticulosAux.Count > 0)
            {
                IMovimientoAlmacenEncabezado iMAE = new DAOMovimientosAlmacenEncabezado();

                //Result<Tuple<int, string>> a = IMAE.guardar()

                int idMovimientoAlmacen = 0;
                String folio = "";

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                    try
                    {




                        MovimientoAlmacenEncabezado ma = ObtenerMovimientoAlmacenEntrada(idAlmacen,idMovAlm,_folio);

                        Result<Tuple<int, string>> resE = iMAE.guardar(ma, ma.idMovimientoAlmacenTipo, ma.idReferencia, sqlConn, sqlTrans);

                        //Result<bool> residCompraOrdenes;
                        if (resE.isSuccess())
                        {
                            Tuple<int, string> tupla = resE.getResult();
                            idMovimientoAlmacen = tupla.Item1;
                            folio = tupla.Item2;

                        }

                        sqlTrans.Commit();

                    }
                    catch (Exception ex)
                    {
                        sqlTrans.Rollback();
                    }


                }

                if (idMovimientoAlmacen > 0)
                {

                    foreach (ArticuloConvertir art in lstArticulosAux)
                    {
                        IMovimientoAlmacenDetalle IMAD = new DAOMovimientoAlmacenDetalle();

                        using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                        {
                            sqlConn.Open();
                            SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                            try
                            {
                                Result<bool> resE = IMAD.guardarPorClave(idMovimientoAlmacen, idAlmacen, art.Super, art.Clave, art.unSuper, sqlConn, sqlTrans);
                            }

                            catch (Exception ex)
                            {
                                sqlTrans.Rollback();
                            }
                            sqlTrans.Commit();
                        }
                    }

                }
            }
        }

        private void guardarEntradasMayoreo(int idMovAlm,string _folio)
        {
            lstArticulosAux = (from ArticuloConvertir art in lstArticulos
                               where art.Mayoreo > 0
                               select art).ToList();

            idAlmacen = 2;

            if (lstArticulosAux.Count > 0)
            {
                IMovimientoAlmacenEncabezado iMAE = new DAOMovimientosAlmacenEncabezado();

                //Result<Tuple<int, string>> a = IMAE.guardar()

                int idMovimientoAlmacen = 0;
                String folio = "";

                using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                {
                    sqlConn.Open();
                    SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                    try
                    {
                     



                        MovimientoAlmacenEncabezado ma = ObtenerMovimientoAlmacenEntrada(idAlmacen,idMovAlm,_folio);

                        Result<Tuple<int, string>> resE = iMAE.guardar(ma, ma.idMovimientoAlmacenTipo, ma.idReferencia, sqlConn, sqlTrans);

                        //Result<bool> residCompraOrdenes;
                        if (resE.isSuccess())
                        {
                            Tuple<int, string> tupla = resE.getResult();
                            idMovimientoAlmacen = tupla.Item1;
                            folio = tupla.Item2;

                        }

                        sqlTrans.Commit();

                    }
                    catch (Exception ex)
                    {
                        sqlTrans.Rollback();
                    }


                }

                if (idMovimientoAlmacen > 0)
                {

                    foreach (ArticuloConvertir art in lstArticulosAux)
                    {
                        IMovimientoAlmacenDetalle IMAD = new DAOMovimientoAlmacenDetalle();

                        using (SqlConnection sqlConn = new SqlConnection(CadenaConexionBD.obtenerCadenaConexion()))
                        {
                            sqlConn.Open();
                            SqlTransaction sqlTrans = sqlConn.BeginTransaction();
                            try
                            {
                                Result<bool> resE = IMAD.guardarPorClave(idMovimientoAlmacen, idAlmacen, art.Mayoreo, art.Clave, art.unMayoreo, sqlConn, sqlTrans);
                            }

                            catch (Exception ex)
                            {
                                sqlTrans.Rollback();
                            }
                            sqlTrans.Commit();
                        }
                    }

                }
            }

        }

        private MovimientoAlmacenEncabezado ObtenerMovimientoAlmacenEntrada(int idAlmacen,int idRef,string referencia)
        {
            MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado(
               21,
               "",
               Sesion.usuario.idSucursal,
               idAlmacen,
               Sesion.usuario.idCaja,
               "",
               txtObservaciones.Text,
               0,
               0,
               0,
               Sesion.usuario.idUsuario,
               Sesion.usuario.idUsuario,
               //int _idReferencia,
              idRef.ToString(),
               referencia,
               "",
               "",
               0,
               0,
               1,
               0,
               0,
               0,
               0,
               0
           );





            return mae;
        }

        private MovimientoAlmacenEncabezado ObtenerMovimientoAlmacenSalida()
        {
            MovimientoAlmacenEncabezado mae = new MovimientoAlmacenEncabezado(
                20,
                "",
                Sesion.usuario.idSucursal,
                Convert.ToInt32(cbAlmacen.SelectedValue.ToString()),
                Sesion.usuario.idCaja,
                "",
                txtObservaciones.Text,
                0,
                0,
                0,
                Sesion.usuario.idUsuario,
                Sesion.usuario.idUsuario,
            //int _idReferencia,
                "",
                "",
                "",
                "",
                0,
                0,
                1,
                0,
                0,
                0,
                0,
                0
            );





            return mae;
        }

        private bool ValidarGuardar()
        {
            bool resultado = true;

            if (CantNecesaria != CantConvert)
            {
                MessageBox.Show("La cantidad a convertir es diferente a la suma de las cantidades de  los articulos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                resultado = false;
            }

            if (lstArticulos.Count == 0)
            {
                MessageBox.Show("No ha agregado ningún articulo", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                resultado = false;
            }


            return resultado;
        }
    }


    public partial class ArticuloConvertir
    {

        public int id_articulo { get; set; }
        public string Clave { get; set; }
        public string Descripcion { get; set; }

        public decimal Mayoreo { get; set; }
        public decimal Super { get; set; }

        public string unMayoreo { get; set; }
        public string unSuper { get; set; }

        public decimal relacionVenta { get; set; }


    }

    public partial class ArticuloOrigen
    {

        public int id_articulo { get; set; }
        public string Clave { get; set; }
        public string Descripcion { get; set; }
        public decimal relacionConversion { get; set; }
        public string unSuper { get; set; }

    }


    public partial class AlmacenExistencia
    {

        public int id_almacen { get; set; }
        public string nombreAlmacen { get; set; }
        public decimal Existencia { get; set; }

    }

}
