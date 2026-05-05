using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.MovimientosAlmacen;
using Repositorio.Articulo;
using Repositorio.Catalogo;
using Repositorio.MovimientosAlmacen;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Modelos;
using Core.Extensiones;
using WindowsForms.Catalogo;
using Repositorio.Busquedas;
using Repositorio.Configuraciones;
using WindowsForms.PuntoDeVenta;
using System.Drawing;

namespace WindowsForms.MovimientosAlmacen
{
    public class ControladorDetalle
    {
        public delegate void delegadoGrid(int idArticulo);
        public event delegadoGrid cambioFila;
        public delegate void delegadoInt(int idArticulo);
        public event delegadoInt articuloBuscado;
        public delegate void delegadoCambioGrid();
        public event delegadoCambioGrid gridRepintado;
        public event delegadoCambioGrid ultimaFilaEliminada;
        public delegate void delegadoVacio();
        public event delegadoVacio articuloAgregado;
        IMovimientoAlmacenEncabezado iMAE;
        IMovimientoAlmacenDetalle iMAD;
        IOrdenCompraABC iOC;
        IOrdenCompraDetalle iOCD;
        IPretransferenciaABC iPretrans;
        IArticuloInfoGeneralABC iAIG;
        IArticuloExistenciaABC iAE;
        IUnidadesDeMedida iUM;
        IArticuloProveedorABC iAP;
        IArticuloAdicionalesABC iAA;
        EsquemaMovimientosAlmacen ema;
        EsquemaSelectorOrigen origen;
        RNMovimientosAlmacen rnMA = new RNMovimientosAlmacen();
        List<int> lstOrigenes = new List<int>();
        List<int> lstArticulos = new List<int>();
        List<MovimientoAlmacenArticuloCantidad> lstArticulosCantidadesIniciales;
        List<Control> lstControles = new List<Control>();
        int idArticulo = 0;
        DataGridView dgvArticulos;
        DataTable dtArticulos = new DataTable();
        TextBox tbClave;
        TextBox tbNombre;
        TextBox tbCantidad;
        TextBox tbCosto;
        TextBox tbDescuento;
        TextBox tbImporte;
        TextBox tbIVA;
        TextBox tbIEPS;
        TextBox tbClaveP;
        ComboBox cmbUnidad;
        Label lblIVA;
        Label lblIEPS;
        Button btnAgregar;
        Button btnEliminar;
        Button btnLimpiarDetalle;
        bool editar = false;
        bool agregar = false;
        bool espremovimiento = false;
        int indexArticulo = 0;
        decimal valorIVA = 0;
        decimal valorIEPS = 0;
        decimal contiene = 0;
        bool cuota = false;
        List<UnidadDeMedida> lstUnidades;
        ControlAutorizacionesMovimientoAlmacen controlAutorizaciones;
        decimal cantidadAEditar = 0;
        int idAlmacenOrigenActual = 0;
        int idUnidadCompraActual = 0;
        decimal relacionVentaActual = 0;
        int unidadActualEsUnidadCompra = 0;
        decimal cantidadDevolucionMax = 0;
        bool positivo;
        int idProveedor = 0;
        bool soloProveedor;
        MovimientoAlmacenReglas reglas = null;
        public bool errorCarga = false;
        public string mensajeError = "";
        decimal costoUnitarioActual = -1;
        decimal iepsActual = -1;
        bool PermiteAgregar = false;
        string Proveedor = "";

        int PremovimientoAlmacen = 0;

        //CONSTANTES PARA TABLA ARTICULOS
        int _ivaTasa = 0;
        int _iepsTasa = 1;
        const int _IdArticulo = 2;
        const int _IdUnidadMedida = 3;
        const int _Consecutivo = 4;
        const int _Clave = 5;
        const int _Nombre = 6;
        const int _Cantidad = 7;
        const int _Unidad = 8;
        const int _Costo = 9;
        const int _Subtotal = 10;
        const int _IVA_CALCULADO = 11;
        const int _IEPS_CALCULADO = 12;
        const int _Importe = 13;
        const int _IdMovimientoAlmacenDetalle = 14;
        const int _esUnidadCompra = 15;
        const int _relacionVenta = 16;
        const int _idProveedor = 17;
        const int _claveFamilia = 17;
        const int _claveAgrupador = 18;
        const int _claveLinea = 19;
        public ControladorDetalle(IMovimientoAlmacenEncabezado _iMAE, IMovimientoAlmacenDetalle _iMAD, IOrdenCompraABC _iOC, IOrdenCompraDetalle _iOCD, IPretransferenciaABC _iPretrans, IArticuloInfoGeneralABC _iAIG, OrigenMovimiento _orgMov, List<Control> _lstControles, DataGridView _dgvArticulos, TextBox _tbClave, TextBox _tbNombre, TextBox _tbCantidad, TextBox _tbCosto, TextBox _tbDescuento, TextBox _tbImporte, Label _lblIVA, TextBox _tbIVA, Label _lblIEPS, TextBox _tbIEPS, ComboBox _cmbUnidad, Button _btnAgregar, Button _btnEliminar, Button _btnLimpiarDetalle, IArticuloExistenciaABC _iAE, IUnidadesDeMedida _iUM, IArticuloProveedorABC _iAP, IArticuloAdicionalesABC _iAA, int _Premovimiento,bool _permiteAgregar,TextBox _Proveedor)
        {
            this.PermiteAgregar = _permiteAgregar;
            this.iMAE = _iMAE;
            this.iMAD = _iMAD;
            this.iOC = _iOC;
            this.iOCD = _iOCD;
            this.iPretrans = _iPretrans;
            this.iAIG = _iAIG;
            this.iAE = _iAE;
            this.iUM = _iUM;
            this.iAP = _iAP;
            this.iAA = _iAA;
            this.ema = _orgMov.movimiento;
            this.origen = _orgMov.selectorOrigen;
            this.lstOrigenes = _orgMov.listaOrigenes;
            this.lstArticulos = _orgMov.listaArticulos;
            this.lstControles = _lstControles;
            this.dgvArticulos = _dgvArticulos;
            this.tbClave = _tbClave;
            this.tbNombre = _tbNombre;
            this.tbCantidad = _tbCantidad;
            this.tbCosto = _tbCosto;
            this.tbDescuento = _tbDescuento;
            this.tbImporte = _tbImporte;
            this.tbIVA = _tbIVA;
            this.tbIEPS = _tbIEPS;
            this.lblIVA = _lblIVA;
            this.lblIEPS = _lblIEPS;
            this.cmbUnidad = _cmbUnidad;
            this.btnAgregar = _btnAgregar;
            this.btnEliminar = _btnEliminar;
            this.btnLimpiarDetalle = _btnLimpiarDetalle;
            this.PremovimientoAlmacen = _Premovimiento;
            this.tbClaveP = _Proveedor;
            //EVENTOS
            dgvArticulos.CellDoubleClick += dgvArticulosDobleClic;
            dgvArticulos.SelectionChanged += dgvArticulosSelectionChanged;
            dgvArticulos.RowPostPaint += dgvArticulosRowPostPaint;
            dgvArticulos.KeyDown += dgvArticulosKeyDown;
            tbClave.Leave += tbClaveLeave;
            tbClave.KeyDown += tbClaveKeyDown;
            tbClave.KeyPress += validaTextBoxEnKeyPress;
            tbNombre.Leave += tbNombreArticuloLeave;
            tbNombre.KeyDown += tbNombreKeyDown;
            tbNombre.KeyPress += validaTextBoxEnKeyPress;
            tbCantidad.TextChanged += calcularImporte;
            tbCantidad.KeyPress += validaTextBoxEnKeyPress;
            tbCosto.TextChanged += calcularImporte;
            tbCosto.KeyPress += validaTextBoxEnKeyPress;
            tbDescuento.TextChanged += calcularImporte;
            tbDescuento.KeyPress += validaTextBoxEnKeyPress;
            btnAgregar.Click += btnAgregarClic;
            btnEliminar.Click += btnEliminarClic;
            btnLimpiarDetalle.Click += btnLimpiarDetalleClic;
            cmbUnidad.SelectedIndexChanged += unidadMedidaSelectedIndexChange;

            controlAutorizaciones = new ControlAutorizacionesMovimientoAlmacen(ema, origen);
            consultarUnidadesDeMedida();
            if (origen.Equals(EsquemaSelectorOrigen.Consulta) && PremovimientoAlmacen != 0)
            {
                soloLectura(true);
            }
        }
        private void habilitarControles(bool habilitar)
        {
            foreach (Control c in lstControles)
            {
                if (!c.Name.Equals("dgvArticulos"))
                    c.Enabled = habilitar;
            }
        }
        /// <summary>
        /// Llena los combos específicos para cada artículo
        /// </summary>
        /// <param name="idUnidadVenta"></param>
        /// <param name="idUnidadCompra"></param>
        private void llenarComboUnidadesDeMedida(int idUnidadVenta, int idUnidadCompra)
        {
            List<UnidadDeMedida> lstUnidadAux = new List<UnidadDeMedida>();
            lstUnidadAux.Insert(0, new UnidadDeMedida(0, "--"));

            foreach (UnidadDeMedida u in lstUnidades)
            {
                if (u.idUnidadDeMedida == idUnidadVenta || u.idUnidadDeMedida == idUnidadCompra)
                    lstUnidadAux.Add(u);
            }
            cmbUnidad.DataSource = lstUnidadAux;
            cmbUnidad.DisplayMember = "descripcion";
            cmbUnidad.ValueMember = "idUnidadDeMedida";
        }
        /// <summary>
        /// Configura columnas del DataGridView
        /// </summary>
        private void inicializarDtArticulos()
        {
            if (dtArticulos.Columns.Count == 0)
            {
                DataColumn columna;


                //id_articulo
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "tasaIVA";
                dtArticulos.Columns.Add(columna);
                //id_articulo
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "tasaIEPS";
                dtArticulos.Columns.Add(columna);
                //id_articulo
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "id_articulo";
                dtArticulos.Columns.Add(columna);
                //id_unidad_medida
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "id_unidad_medida";
                dtArticulos.Columns.Add(columna);
                //consecutivo '#'
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "#";
                dtArticulos.Columns.Add(columna);
                //CLAVE
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.String");
                columna.ColumnName = "CLAVE";
                dtArticulos.Columns.Add(columna);
                //NOMBRE
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.String");
                columna.ColumnName = "NOMBRE";
                dtArticulos.Columns.Add(columna);
                //CANT
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "CANT";
                dtArticulos.Columns.Add(columna);
                //UNID
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.String");
                columna.ColumnName = "UNID";
                dtArticulos.Columns.Add(columna);
                //COSTO
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "C. UNITARIO";
                dtArticulos.Columns.Add(columna);
                //SUBTOTAL
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "SUBTOTAL";
                dtArticulos.Columns.Add(columna);
                //IVA
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "IVA";
                dtArticulos.Columns.Add(columna);
                //IEPS
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "IEPS";
                dtArticulos.Columns.Add(columna);
                //IMPORTE
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "IMPORTE";
                dtArticulos.Columns.Add(columna);
                //ID_MOVIMIKENTO_ALMACEN_DETALLE
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "ID_MOVIMIENTO_ALMACEN_DETALLE";
                dtArticulos.Columns.Add(columna);
                //ES UNIDAD DE COMPRA
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Boolean");
                columna.ColumnName = "esUnidadCompra";
                dtArticulos.Columns.Add(columna);
                //RELACION VENTA
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "relacion_venta";
                dtArticulos.Columns.Add(columna);
                //ID_PROVEEDOR
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Int32");
                columna.ColumnName = "ID_PROVEEDOR";
                dtArticulos.Columns.Add(columna);
                //DESCUENTO
                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "DESCUENTO";
                dtArticulos.Columns.Add(columna);

                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Decimal");
                columna.ColumnName = "CONTIENE";
                dtArticulos.Columns.Add(columna);

                columna = new DataColumn();
                columna.DataType = Type.GetType("System.Boolean");
                columna.ColumnName = "CUOTA";
                dtArticulos.Columns.Add(columna);

                dgvArticulos.DataSource = dtArticulos;
                dgvArticulos.Columns[_ivaTasa].Visible = false;
                dgvArticulos.Columns[_iepsTasa].Visible = false;
                dgvArticulos.Columns[_IdArticulo].Visible = false;
                dgvArticulos.Columns[_IdUnidadMedida].Visible = false;
                dgvArticulos.Columns[_IdMovimientoAlmacenDetalle].Visible = false;
                dgvArticulos.Columns[_esUnidadCompra].Visible = false;
                dgvArticulos.Columns[_relacionVenta].Visible = false;
                dgvArticulos.Columns[_idProveedor].Visible = false;
                dgvArticulos.Columns["DESCUENTO"].Visible = false;
                dgvArticulos.Columns["CONTIENE"].Visible = false;
                dgvArticulos.Columns["CUOTA"].Visible = false;

                dgvArticulos.Columns[_Consecutivo].FillWeight = 1;
                dgvArticulos.Columns[_Clave].FillWeight = 2;
                dgvArticulos.Columns[_Nombre].FillWeight = 10;
                dgvArticulos.Columns[_Cantidad].FillWeight = 2;
                dgvArticulos.Columns[_Unidad].FillWeight = 2;
                dgvArticulos.Columns[_Costo].FillWeight = 2;
                dgvArticulos.Columns[_Subtotal].FillWeight = 3;
                dgvArticulos.Columns[_IVA_CALCULADO].FillWeight = 2;
                dgvArticulos.Columns[_IEPS_CALCULADO].FillWeight = 2;
                dgvArticulos.Columns[_Importe].FillWeight = 3;
            }
        }
        /// <summary>
        /// Busca si la unidad de medida seleccionada es pesable o no
        /// </summary>
        /// <returns>Boleano que indica si la unidad es pesable</returns>
        private bool obtenerPesableUnidadMedidaSeleccionada()
        {
            foreach (UnidadDeMedida u in lstUnidades)
            {
                if (u.idUnidadDeMedida == Convert.ToInt32(cmbUnidad.SelectedValue))
                    return u.pesable;
            }
            return false;
        }
        /// <summary>
        /// Forma el query encargado de la busqueda de artículos que se mostrarán en le DataGridView
        /// </summary>
        /// <param name="lstArticulos">Lista de artículos que envía el preselector</param>
        /// <returns></returns>
        private string crearQuery(List<int> lstArticulos, bool esMovAlmacen)
        {
            string campoTipoIVA = "id_iva_compra";
            string campoTipoIEPS = "id_ieps_compra";

            if (ema.Equals(EsquemaMovimientosAlmacen.Venta) || ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
            {
                campoTipoIVA = "id_iva_venta";
                campoTipoIEPS = "id_ieps_venta";
            }
            string query = "SELECT ";
            query += "IVAT.tasa AS TASA_IVA,IEPST.tasa AS TASA_IEPS,";
            query += ":tabla.id_articulo,";
            query += "(CASE :tabla.es_mayoreo WHEN 1 THEN umc.id_unidad_medida ELSE umv.id_unidad_medida END) AS id_unidad_medida,";
            query += ":tabla.consecutivo AS #,articulo.clave AS CLAVE,";
            query += "desc_super AS NOMBRE,";
            query += "(CASE :tabla.es_mayoreo WHEN 1 THEN ";
            query += "cantidad / articulo.relacion_venta ELSE cantidad END) AS CANT,";
            query += "(CASE :tabla.es_mayoreo WHEN 1 THEN ";
            query += "umc.descripcion ELSE umv.descripcion END) AS UNID,";
            query += "(CASE es_mayoreo WHEN 1 THEN ROUND((costo_unitario * relacion_venta),3) ELSE costo_unitario END) AS 'C. UNITARIO',";
            //query += "((cantidad * costo_unitario) / (1 + ((IVAT.tasa + IEPST.tasa) / 100))) AS SUBTOTAL,";
            query += "((cantidad * costo_unitario) - :tabla.descuento) AS SUBTOTAL,";
            if (esMovAlmacen)
            {
                query += "iva AS IVA,";
                query += "ieps AS IEPS,";
            }
            else
            {
                query += "Convert(Decimal(18,6), 0) AS IVA,";
                query += "Convert(Decimal(18,6), 0) AS IEPS,";
            }
            query += "importe AS IMPORTE, id_:tabla, ";
            query += ":tabla.es_mayoreo AS esUnidadCompra,";
            query += "articulo.relacion_venta :articuloPromocion, ";
            query += ":tabla.descuento AS DESCUENTO, ";
            query += "ISNULL(contiene,0) AS CONTIENE, ";
            query += "IEPST.cuota AS CUOTA ";
            query += "FROM :tabla ";
            query += "LEFT OUTER JOIN articulo ON articulo.id_articulo = :tabla.id_articulo ";
            query += "LEFT OUTER JOIN unidad_medida umc ON umc.id_unidad_medida = articulo.id_unidad_compra ";
            query += "LEFT OUTER JOIN unidad_medida umv ON umv.id_unidad_medida = articulo.id_unidad_venta ";
            query += "LEFT OUTER JOIN impuesto AS IVAT ON IVAT.id_impuesto = articulo." + campoTipoIVA + " ";
            query += "LEFT OUTER JOIN impuesto AS IEPST ON IEPST.id_impuesto = articulo." + campoTipoIEPS + " ";
            query += ":join ";
            string articulos = "";
            bool primero = true;
            foreach (int articulo in lstArticulos)
            {
                if (primero)
                {
                    articulos += articulo;
                    primero = false;
                }
                else
                {
                    articulos += "," + articulo;
                }
            }
            query += "WHERE id_:tabla IN (" + articulos + ") :condicionExtra";
            return query;
        }
        private void calcularIEPS()
        {
            foreach (DataRow fila in dtArticulos.Rows)
            {


                decimal subtotal = Convert.ToDecimal(fila[_Subtotal]);
                decimal iepsTasa = Convert.ToDecimal(fila[_iepsTasa]);
                decimal ieps = 0;

                decimal can = 0;

                if (Convert.ToInt32(fila[_esUnidadCompra]) == 1)
                    can = Convert.ToDecimal(fila[_Cantidad]) * Convert.ToDecimal(fila[_relacionVenta]);

                if (!Convert.ToBoolean(fila[19]))
                {
                    ieps = Math.Truncate(subtotal * iepsTasa) / 100;
                }
                else
                {
                    ieps = Math.Truncate((can * (Convert.ToDecimal(fila[18])) * (iepsTasa)));
                }


                fila[_IEPS_CALCULADO] = ieps;
            }
        }
        private void calcularIVA()
        {
            foreach (DataRow fila in dtArticulos.Rows)
            {
                decimal subtotal = Convert.ToDecimal(fila[_Subtotal]);
                subtotal = subtotal + Convert.ToDecimal(fila[_IEPS_CALCULADO]);
                decimal ivaTasa = Convert.ToDecimal(fila[_ivaTasa]);
                decimal iva = Math.Truncate(subtotal * ivaTasa) / 100;
                fila[_IVA_CALCULADO] = iva;
            }
        }
        private void recalcularImporte()
        {
            foreach (DataRow fila in dtArticulos.Rows)
            {
                decimal subtotal = Convert.ToDecimal(fila[_Subtotal]);
                decimal iva = Convert.ToDecimal(fila[_IVA_CALCULADO]);
                decimal ieps = Convert.ToDecimal(fila[_IEPS_CALCULADO]);
                fila[_Importe] = subtotal + iva + ieps;
            }
        }
        /// <summary>
        /// Crea un DataRow con los datos ingresados en los campos del artículo
        /// </summary>
        /// <returns>DataRow</returns>
        private DataRow obtenerDataRow()
        {
            int numArts = dgvArticulos.Rows.Count;
            DataRow dr = dtArticulos.NewRow();
            foreach (Control control in lstControles)
            {
                switch (control.Name)
                {
                    case "tbClaveArticulo":
                        dr[_Clave] = control.Text.Trim();
                        break;
                    case "tbNombreArticulo":
                        dr[_Nombre] = control.Text.Trim();
                        break;
                    case "tbCantidad":
                        dr[_Cantidad] = Decimal.Parse(control.Text);
                        break;
                    case "cmbUnidad":
                        int idUn = Convert.ToInt32(((ComboBox)control).SelectedValue);
                        dr[_IdUnidadMedida] = idUn;
                        dr[_Unidad] = control.Text;
                        if (idUn == idUnidadCompraActual)
                            dr[_esUnidadCompra] = 1;
                        else
                            dr[_esUnidadCompra] = 0;
                        break;
                    case "tbCosto":
                        dr[_Costo] = control.Text;
                        break;
                    //case "tbDescuento":
                    //    dr[_Descuento] = control.Text;
                    //    break;
                    case "tbIVA":
                        dr[_IVA_CALCULADO] = control.Text;
                        break;
                    case "tbIEPS":
                        dr[_IEPS_CALCULADO] = control.Text;
                        break;
                    case "tbImporte":
                        dr[_Importe] = control.Text;
                        break;
                    default:
                        break;
                }
            }
            dr[_IdArticulo] = idArticulo;
            dr[_Consecutivo] = numArts + 1;
            dr[_relacionVenta] = relacionVentaActual;
            dr["CONTIENE"] = contiene;
            dr["CUOTA"] = cuota;
            dr["DESCUENTO"] = 0;
            dr[_Subtotal] = Math.Abs(Convert.ToDecimal(dr[_Costo]) * Convert.ToDecimal(dr[_Cantidad])) - Convert.ToDecimal(dr["DESCUENTO"]);
            return dr;
        }
        /// <summary>
        /// Llena los campos del artículo con los datos de una fila del DataGridView
        /// </summary>
        /// <param name="index">Indice de la fila de la cual se obtendrán los datos para llenar los campos</param>
        private void llenarControlesDetalle(int index)
        {
            if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
                cmbUnidad.Enabled = false;
            else
                cmbUnidad.Enabled = true;

            idArticulo = Convert.ToInt32(dgvArticulos.Rows[index].Cells[_IdArticulo].Value);
            Result<Core.Modelos.Articulo> resArt = iAIG.consultaPorId(idArticulo);
            int idUnidadVenta = 0, idUnidadCompra = 0;
            Core.Modelos.Articulo a = null;
            if (resArt.isSuccess())
            {
                a = resArt.getResult();
                idUnidadVenta = a.idUnidadVenta;
                idUnidadCompra = a.idUnidadCompra;
                idUnidadCompraActual = idUnidadCompra;
                relacionVentaActual = a.relacionVenta;
                contiene = a.contenido;
                cuota = a.cuota;

            }
            llenarComboUnidadesDeMedida(idUnidadVenta, idUnidadCompra);

            if (editar)
            {
                int idUnidadSeleccionada = cmbUnidad.SelectedIndex;
                int idUnidad = (int)dgvArticulos.Rows[index].Cells[_IdUnidadMedida].Value;
                decimal costoU = (decimal)dgvArticulos.Rows[index].Cells[_Costo].Value;
                if (idUnidadSeleccionada == idUnidad)
                {
                    costoUnitarioActual = costoU;
                }
                else
                {
                    if (idUnidad != idUnidadCompraActual)
                    {
                        costoUnitarioActual = costoU * a.relacionVenta;
                    }
                    else
                    {
                        costoUnitarioActual = costoU;
                    }
                }
            }
            else

                if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
            {
                if (idUnidadCompra != Convert.ToInt32(dgvArticulos.Rows[index].Cells[_IdUnidadMedida].Value))
                    costoUnitarioActual = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_Costo].Value) * relacionVentaActual;
                else
                    costoUnitarioActual = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_Costo].Value);
            }
            else
            {
                costoUnitarioActual = a.costoUltimo;
            }
                

            decimal costo = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_Costo].Value);
            decimal cant = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_Cantidad].Value);
            decimal iva = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_IVA_CALCULADO].Value);
            decimal ieps = Convert.ToDecimal(dgvArticulos.Rows[index].Cells[_IEPS_CALCULADO].Value);
            //No entiendo muy bien la necesidad de la condición. Si normalmente la relación de venta siempre es 1 entonces estaría poniendo el máximo el mismo por la cantidad.
            if (idUnidadCompra == Convert.ToInt32(dgvArticulos.Rows[index].Cells[_IdUnidadMedida].Value))
                cantidadAEditar = (cant * relacionVentaActual);
            else
                cantidadAEditar = cant;

            if (a != null)
            {
                if (costo != 0)
                {
                    valorIVA = a.tasaIVACompra;
                    valorIEPS = a.tasaIEPSCompra;
                    lblIVA.Text = "IVA " + valorIVA.ToString("0.##") + "%";
                    lblIEPS.Text = "IEPS " + valorIEPS.ToString("0.##") + "%";
                    tbCosto.Enabled = true;
                    contiene = a.contenido;
                    cuota = a.cuota;
                }
            }
            editar = true;
            tbCantidad.Text = cant.ToString("0.##");
            foreach (Control control in lstControles)
            {
                switch (control.Name)
                {
                    case "tbConsecutivo":
                        control.Text = dgvArticulos.Rows[index].Cells[_Consecutivo].Value.ToString();
                        break;
                    case "tbClaveArticulo":
                        control.Text = dgvArticulos.Rows[index].Cells[_Clave].Value.ToString();
                        control.Enabled = false;
                        break;
                    case "tbNombreArticulo":
                        control.Text = dgvArticulos.Rows[index].Cells[_Nombre].Value.ToString();
                        control.Enabled = false;
                        break;
                    case "tbCantidad":
                        control.Text = dgvArticulos.Rows[index].Cells[_Cantidad].Value.ToString();
                        break;
                    case "cmbUnidad":
                        int idUn = Convert.ToInt32(dgvArticulos.Rows[index].Cells[_IdUnidadMedida].Value);
                        ((ComboBox)control).SelectedValue = idUn;
                        if (idUn == idUnidadCompra)
                            unidadActualEsUnidadCompra = 1;
                        else
                            unidadActualEsUnidadCompra = 0;
                        break;
                    case "tbCosto":
                        control.Text = dgvArticulos.Rows[index].Cells[_Costo].Value.ToString();
                        if (reglas.esEntrada)
                        {
                            if (control.Text.Equals("0") || string.IsNullOrEmpty(control.Text))
                                control.Enabled = false;
                            else
                                control.Enabled = true;
                        }
                        else
                            control.Enabled = false;
                        break;
                    //case "tbDescuento":
                    //    control.Text = dgvArticulos.Rows[index].Cells[_Descuento].Value.ToString();
                    //    break;
                    case "tbIVA":
                        control.Text = dgvArticulos.Rows[index].Cells[_IVA_CALCULADO].Value.ToString();
                        break;
                    case "tbIEPS":
                        control.Text = dgvArticulos.Rows[index].Cells[_IEPS_CALCULADO].Value.ToString();
                        break;
                    case "tbImporte":
                        control.Text = dgvArticulos.Rows[index].Cells[_Importe].Value.ToString();
                        break;
                    default:
                        break;
                }
            }
        }
        /// <summary>
        /// LLena los campos del artículo con los datos que se envían por parametro
        /// </summary>
        /// <param name="res">Datos que serán colocados en los campos del artículo</param>
        private void llenarArticulo(Result<Core.Modelos.Articulo> res)
        {
            Core.Modelos.Articulo a = res.getResult();

            idUnidadCompraActual = a.idUnidadCompra;
            relacionVentaActual = a.relacionVenta;
            llenarComboUnidadesDeMedida(a.idUnidadVenta, a.idUnidadCompra);

            idArticulo = a.idArticulo;
            tbClave.Text = a.clave;
            tbClave.Enabled = false;
            tbNombre.Text = a.descSuper;
            tbNombre.Enabled = false;

            if (reglas.esEntrada)
                tbCosto.Enabled = true;
            else
                tbCosto.Enabled = false;

            costoUnitarioActual = a.costoPromedio * a.relacionVenta; //Herramientas.truncar((a.costoUltimo == 0 ? new Decimal(0.1) : a.costoUltimo), 4);
            if (!reglas.afectaCostoPromedio && !reglas.afectaCostoUltimo)
                tbCosto.Enabled = false;

            tbCosto.TextChanged -= calcularImporte;
            tbCosto.Text = costoUnitarioActual.ToString("0.00##");
            tbCosto.TextChanged += calcularImporte;

            valorIVA = a.tasaIVACompra;
            valorIEPS = a.tasaIEPSCompra;
            contiene = a.contenido;
            cuota = a.cuota;
            lblIVA.Text = "IVA " + a.tasaIVACompra.ToString("0.##") + "%";
            lblIEPS.Text = "IEPS " + a.tasaIEPSCompra.ToString("0.##") + "%";
            DataRow[] filas = dtArticulos.Select("CLAVE = ':clave'".Replace(":clave", a.clave));
            if (filas.Length > 0)
            {
                indexArticulo = dtArticulos.Rows.IndexOf(filas[0]);
                llenarControlesDetalle(indexArticulo);
                editar = true;
            }
            articuloBuscado(a.idArticulo);
            cambioFila(a.idArticulo);
            tbCantidad.Select();
        }
        public void limpiar()
        {
            if (!camposVacios())
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar datos del artículo?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    limpiarSP();
                }
            }
        }
        public void limpiarSP()
        {
            foreach (Control control in lstControles)
            {
                if (control.GetType().Equals(typeof(TextBox)))
                {
                    switch (control.Name)
                    {
                        case "tbConsecutivo":
                        case "tbIVA":
                        case "tbIEPS":
                        case "tbImporte":
                            control.Text = "";
                            break;
                        case "tbRelacionCompraVenta":
                        case "tbExistenciaActual":
                        case "tbPrecioVentaCompra":
                            if (dgvArticulos.Rows.Count == 0)
                                control.Text = "";
                            break;
                        case "tbCosto":
                            control.Text = "";
                            if (reglas.esEntrada)
                                control.Enabled = true;
                            else
                                control.Enabled = false;
                            break;
                        default:
                            control.Text = "";
                            control.Enabled = true;
                            break;
                    }
                }
                if (control.GetType().Equals(typeof(ComboBox)))
                {
                    //((ComboBox)control).SelectedValue = 0;
                    ((ComboBox)control).DataSource = null;
                }
                if (control.GetType().Equals(typeof(CheckBox)))
                {
                    ((CheckBox)control).Checked = false;
                }
                idArticulo = 0;
            }
            if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor) || ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                cmbUnidad.Enabled = true;
            lblIVA.Text = "IVA";
            lblIEPS.Text = "IEPS";
            editar = false;
            indexArticulo = 0;
            tbClave.Focus();
        }
        public void limpiarGdvArticulos()
        {
            dtArticulos.Clear();
        }
        private bool camposVacios()
        {
            bool vacios = true;
            foreach (Control control in lstControles)
            {
                switch (control.Name)
                {
                    case "tbClaveArticulo":
                    case "tbNombreArticulo":
                    case "tbCantidad":
                    case "tbCosto":
                    case "tbIVA":
                    case "tbIEPS":
                    case "tbImporte":
                        if (!string.IsNullOrWhiteSpace(control.Text))
                            vacios = false;
                        break;
                    case "cmbUnidad":
                        if (!(((ComboBox)control).SelectedIndex == -1 || ((ComboBox)control).SelectedIndex == 0))
                            vacios = false;
                        break;
                    default:
                        break;
                }
            }
            return vacios;
        }
        private string validarCampos()
        {
            string mensaje = "";

            if (string.IsNullOrWhiteSpace(tbClave.Text.Trim()))
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Artículo") + "\n";
            else
                if (!Validador.esAlfanumerico(tbClave.Text.Trim()))
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Artículo") + "\n";

            if (string.IsNullOrWhiteSpace(tbNombre.Text.Trim()))
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Artículo") + "\n";
            else
                if (!Validador.esAlfanumericoConCaracteresEspeciales(tbNombre.Text.Trim()))
                mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Nombre Artículo") + "\n";

            if (string.IsNullOrWhiteSpace(tbCantidad.Text.Trim()))
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad") + "\n";
            else
            {
                if (obtenerPesableUnidadMedidaSeleccionada())
                {
                    if (ema == EsquemaMovimientosAlmacen.AjusteInventario)
                    {
                        if (!Validador.esDecimal(tbCantidad.Text.Trim(), true, -99999999, 99999999))
                            mensaje += Errores.NO_NUMERICO_CAMPO_NO_CERO.Replace(":campo", "Cantidad") + "\n";
                    }
                    else
                    {
                        if (!Validador.esDecimal(tbCantidad.Text.Trim(), true, 0, 99999999))
                            mensaje += Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                    }
                }
                else
                {
                    if (ema == EsquemaMovimientosAlmacen.AjusteInventario || ema == EsquemaMovimientosAlmacen.AuditoriaEntrada || ema == EsquemaMovimientosAlmacen.ReversaConsumoMerma)
                    {
                        if (!Validador.esEntero(tbCantidad.Text.Trim(), true, -99999999, 99999999))
                            mensaje += Errores.NO_ENTERO_NO_CERO.Replace(":campo", "Cantidad") + "\n";
                    }
                    else
                    {
                        if (!Validador.esEntero(tbCantidad.Text.Trim(), true, 0, 99999999))
                            mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                    }

                }
            }

            if (tbCosto.Enabled)
            {
                if (string.IsNullOrWhiteSpace(tbCosto.Text.Trim()))
                    mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Costo") + "\n";
                else
                    if (!Validador.esDecimal(tbCosto.Text.Trim(), true, 0, 99999999))
                    mensaje += Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Costo") + "\n";
            }

            foreach (Control control in lstControles)
            {
                if (control.GetType().Equals(typeof(ComboBox)))
                {
                    if (((ComboBox)control).Name == "cmbUnidad" && (((ComboBox)control).SelectedIndex == 0 || ((ComboBox)control).SelectedIndex == -1))
                        mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Unidad") + "\n";
                }
            }

            return mensaje;
        }
        public List<MovimientoAlmacenDetalle> obtenerListaDetalles(int idMovimientoAlmacen)
        { return RNMovimientoAlmacenDetalle.obtenerListaConConfiguracion(dtArticulos, ema, idMovimientoAlmacen, idAlmacenOrigenActual, reglas, iAA); }
        public List<ListaIDs> obtenerListaArtsGrid()
        {
            List<ListaIDs> lstIDsArtsGrid = new List<ListaIDs>();
            foreach (DataRow dr in dtArticulos.Rows)
            {
                lstIDsArtsGrid.Add(new ListaIDs(Convert.ToInt32(dr[_IdArticulo])));
            }
            return lstIDsArtsGrid;
        }

        /// <summary>
        /// Busca en los registros del grid y regresa una lista con idArticulo y idMovimientoAlmacenDetalle
        /// </summary>
        /// <returns></returns>
        public List<ArticuloPorMovimiento> obtenerListaIDArticulosConIdMAD()
        {
            List<ArticuloPorMovimiento> ids = new List<ArticuloPorMovimiento>();
            ArticuloPorMovimiento id;
            foreach (DataRow r in dtArticulos.Rows)
            {
                id = new ArticuloPorMovimiento(Convert.ToInt32(r[_IdMovimientoAlmacenDetalle]), Convert.ToInt32(r[_IdArticulo]));
                ids.Add(id);
            }
            return ids;
        }
        public List<Tuple<string, int, int>> obtenerIDsArticulosConFamiliaCompra()
        {
            List<Tuple<string, int, int>> lstIAF = new List<Tuple<string, int, int>>();
            int id, cantidad;
            string clave;
            foreach (DataRow r in dtArticulos.Rows)
            {
                if (Convert.ToInt32(r[_Costo]) != 0)
                {
                    id = Convert.ToInt32(r[_IdArticulo]);
                    clave = r[_claveFamilia].ToString();
                    cantidad = Convert.ToInt32(r[_Cantidad]);
                    lstIAF.Add(new Tuple<string, int, int>(clave, id, cantidad));
                }
            }
            return lstIAF;
        }
        public List<Tuple<string, int, int>> obtenerIDsArticulosConAgrupadorCompra()
        {
            List<Tuple<string, int, int>> lstIAA = new List<Tuple<string, int, int>>();
            int id, cantidad;
            string clave;
            foreach (DataRow r in dtArticulos.Rows)
            {
                if (Convert.ToInt32(r[_Costo]) != 0)
                {
                    id = Convert.ToInt32(r[_IdArticulo]);
                    clave = r[_claveAgrupador].ToString();
                    cantidad = Convert.ToInt32(r[_Cantidad]);
                    lstIAA.Add(new Tuple<string, int, int>(clave, id, cantidad));
                }
            }
            return lstIAA;
        }
        public List<Tuple<string, int, int>> obtenerIDsArticulosConLineaCompra()
        {
            List<Tuple<string, int, int>> lstIAL = new List<Tuple<string, int, int>>();
            int id, cantidad;
            string clave;
            foreach (DataRow r in dtArticulos.Rows)
            {
                if (Convert.ToInt32(r[_Costo]) != 0)
                {
                    id = Convert.ToInt32(r[_IdArticulo]);
                    clave = r[_claveLinea].ToString();
                    cantidad = Convert.ToInt32(r[_Cantidad]);
                    lstIAL.Add(new Tuple<string, int, int>(clave, id, cantidad));
                }
            }
            return lstIAL;
        }
        public List<Tuple<string, int, int>> obtenerIDsArticulosRegalo()
        {
            List<Tuple<string, int, int>> lstIAF = new List<Tuple<string, int, int>>();
            int id, cantidad;
            string clave;
            foreach (DataRow r in dtArticulos.Rows)
            {
                if (Convert.ToInt32(r[_Costo]) == 0)
                {
                    id = Convert.ToInt32(r[_IdArticulo]);
                    clave = r[_claveFamilia].ToString();
                    cantidad = Convert.ToInt32(r[_Cantidad]);
                    lstIAF.Add(new Tuple<string, int, int>(clave, id, cantidad));
                }
            }
            return lstIAF;
        }
        public List<string> obtenerListaClaves()
        {
            List<string> claves = new List<string>();
            foreach (DataRow r in dtArticulos.Rows)
                claves.Add(r[_Clave].ToString());
            return claves;
        }

        public List<Tuple<string, int, double, double, int>> obtenerListaArticulos()
        {
            List<Tuple<string, int, double, double, int>> lista = new List<Tuple<string, int, double, double, int>>();

            foreach (DataRow r in dtArticulos.Rows)
            {
                string nom = Convert.ToString(r[_Nombre]);
                int idArt = Convert.ToInt32(r[_IdArticulo]);
                double cant = Convert.ToDouble(r[_Cantidad]);
                double cost = Convert.ToDouble(r[_Costo]);
                int unid = Convert.ToInt32(r[_IdUnidadMedida]);

                lista.Add(new Tuple<string, int, double, double, int>(nom, idArt, cant, cost, unid));
            }

            return lista;
        }

        public void establecerAlmacenOrigenActual(int idAlmacen)
        { idAlmacenOrigenActual = idAlmacen; }
        /// <summary>
        /// Genera la lista de FormatoMovimientoAlmacenDetalle con los datos del DataGridView
        /// </summary>
        /// <returns></returns>
        public List<FormatoMovimientoAlmacenDetalle> obtenerFMAD()
        {
            List<FormatoMovimientoAlmacenDetalle> lstFMAD = new List<FormatoMovimientoAlmacenDetalle>();
            ControladorPrecios ctrlPrecio = new ControladorPrecios(iAIG, new DAOArticuloPrecio(), new DAOArticuloOferta(), new DAOPrecioAgrupador(), new List<int>(), new List<ArticulosGanaGana>(), new List<int>());
            // bool clave= false;
            //bool imprimir = false;
            foreach (DataRow dr in dtArticulos.Rows)
            {
                //if (dr[_Clave].ToString() == "SE138" && !imprimir)
                //{
                //    clave = true;
                //}
                //if (imprimir)
                //{
                FormatoMovimientoAlmacenDetalle fma = new FormatoMovimientoAlmacenDetalle();
                fma.claveArticulo = dr[_Clave].ToString();
                fma.descripcionArticulo = dr[_Nombre].ToString();
                fma.cantidad = Convert.ToDecimal(dr[_Cantidad]);
                fma.descripcionUnidad = dr[_Unidad].ToString();
                fma.precio = Convert.ToDecimal(dr[_Costo]);
                fma.subTotal = Convert.ToDecimal(dr[_Subtotal]);
                fma.importe = Convert.ToDecimal(dr[_Importe]);
                fma.descuento = 0;
                fma.ieps = Convert.ToDecimal(dr[_IEPS_CALCULADO]);
                fma.iva = Convert.ToDecimal(dr[_IVA_CALCULADO]);
                fma.utilidadMayoreo = 0;
                fma.utilidadSuper = 0;
                fma.relacionVenta = Convert.ToDecimal(dr[_relacionVenta]);
                if (ema.Equals(EsquemaMovimientosAlmacen.Compra))
                {
                    Result<Core.Modelos.Articulo> resArt = iAIG.consultaPorId(Convert.ToInt32(dr[_IdArticulo]));

                    if (resArt.isSuccess())
                    {
                        Core.Modelos.Articulo art = resArt.getResult();
                        fma.tasaIVA = art.tasaIVACompra;
                        fma.tasaIeps = art.tasaIEPSCompra;
                        fma.precioSuper = ctrlPrecio.obtenerPrecioArticuloNuevo(Convert.ToInt32(dr[_IdArticulo]), 1, art.idUnidadVenta, new List<ArticuloAgrupadorCantidad>(),false) * (1 + fma.tasaIeps / 100 + fma.tasaIVA / 100);
                        fma.precioMayoreo = ctrlPrecio.obtenerPrecioArticuloNuevo(Convert.ToInt32(dr[_IdArticulo]), 1, art.idUnidadCompra, new List<ArticuloAgrupadorCantidad>(),false) * (1 + fma.tasaIeps / 100 + fma.tasaIVA / 100) * fma.relacionVenta;
                    }
                    else
                    {
                        fma.tasaIVA = 0;
                        fma.tasaIeps = 0;
                    }

                }

                lstFMAD.Add(fma);
                //}
                //if (clave)
                //{
                //    imprimir = true;
                //}
            }
            return lstFMAD;
        }

        public List<ArchivoArticulo> obtenerDetallaPartitura()
        {
            List<ArchivoArticulo> lista = new List<ArchivoArticulo>();
            int i = 1;
            foreach (DataRow dr in dtArticulos.Rows)
            {
                ArchivoArticulo detallePartitura = new ArchivoArticulo();
                detallePartitura.Cantidad = Convert.ToDecimal(dr[_Cantidad]);
                detallePartitura.ClaveArticulo = dr[_Clave].ToString();
                detallePartitura.Consecutivo = Convert.ToUInt16(dr[_Consecutivo]);
                detallePartitura.CostoUnitario = Convert.ToDecimal(dr[_Costo]);
                detallePartitura.DescripcionUnidadMedida = dr[_Unidad].ToString();
                detallePartitura.Descuento = 0;
                detallePartitura.Ieps = Convert.ToDecimal(dr[_IEPS_CALCULADO]);
                detallePartitura.Importe = Convert.ToDecimal(dr[_Importe]);
                detallePartitura.Iva = Convert.ToDecimal(dr[_IVA_CALCULADO]);

                i++;

                lista.Add(detallePartitura);
            }
            return lista;
        }
        /// <summary>
        /// Verifica si existen artículos en el DataGridView
        /// </summary>
        /// <returns></returns>
        public bool hayArticulos()
        {
            if (dtArticulos.Rows.Count > 0)
                return true;
            else
                return false;
        }
        public bool esEntrada()
        { return positivo; }
        public void establecerIdProveedor(int _idProv)
        { idProveedor = _idProv; }
        public void establecerSoloProveedor(bool _soloProveedor)
        {
            soloProveedor = _soloProveedor;
        }

        #region acciones grid
        private void cargarGrid(Result<DataTable> res, bool esMovAlmacen)
        {
            MovimientoAlmacenArticuloCantidad artCan;
            decimal can = 0;
            decimal costo, subtotal, iva, ieps, importe, descuento;
            lstArticulosCantidadesIniciales = new List<MovimientoAlmacenArticuloCantidad>();
            dgvArticulos.DataSource = null;
            if (res.isSuccess())
            {
                dtArticulos = res.getResult();
                foreach (DataColumn c in dtArticulos.Columns)
                {
                    c.ReadOnly = false;
                }
                dgvArticulos.DataSource = dtArticulos;
                if (!esMovAlmacen)
                {
                    
                    calcularIEPS();
                    calcularIVA();
                    recalcularImporte();
                }
                foreach (DataGridViewRow row in dgvArticulos.Rows)
                {
                    can = Convert.ToDecimal(row.Cells[_Cantidad].Value);
                    if (Convert.ToInt32(row.Cells[_esUnidadCompra].Value) == 1)
                        can = can * Convert.ToDecimal(row.Cells[_relacionVenta].Value);
                    artCan = new MovimientoAlmacenArticuloCantidad(Convert.ToInt32(row.Cells[_IdArticulo].Value), can);
                    lstArticulosCantidadesIniciales.Add(artCan);

                    costo = Herramientas.truncar(Convert.ToDecimal(row.Cells[_Costo].Value.ToString()), 4);
                    subtotal = Herramientas.truncar(Convert.ToDecimal(row.Cells[_Subtotal].Value.ToString()), 4);
                    iva = Herramientas.truncar(Convert.ToDecimal(row.Cells[_IVA_CALCULADO].Value.ToString()), 4);
                    ieps = Herramientas.truncar(Convert.ToDecimal(row.Cells[_IEPS_CALCULADO].Value.ToString()), 4);
                    importe = Herramientas.truncar(Convert.ToDecimal(row.Cells[_Importe].Value.ToString()), 4);
                    descuento = Herramientas.truncar(Convert.ToDecimal(row.Cells["DESCUENTO"].Value.ToString()), 4);

                    row.Cells[_Cantidad].Value = Convert.ToDecimal(row.Cells[_Cantidad].Value.ToString()).ToString("0.##");
                    row.Cells[_Costo].Value = costo.ToString("0.00##");
                    row.Cells[_Subtotal].Value = subtotal.ToString("0.00##");
                    row.Cells[_IVA_CALCULADO].Value = iva.ToString("0.00##");
                    row.Cells[_IEPS_CALCULADO].Value = ieps.ToString("0.00##");
                    row.Cells[_Importe].Value = importe.ToString("0.00##");
                    row.Cells["DESCUENTO"].Value = descuento.ToString("0.00##");
                }
                dgvArticulos.Columns[_IdArticulo].Visible = false;
                dgvArticulos.Columns[_IdUnidadMedida].Visible = false;
                dgvArticulos.Columns[_IdMovimientoAlmacenDetalle].Visible = false;
                dgvArticulos.Columns[_esUnidadCompra].Visible = false;
                dgvArticulos.Columns[_relacionVenta].Visible = false;
                dgvArticulos.Columns[_ivaTasa].Visible = false;
                dgvArticulos.Columns[_iepsTasa].Visible = false;
                dgvArticulos.Columns["DESCUENTO"].Visible = false;
                dgvArticulos.Columns["CONTIENE"].Visible = false;
                dgvArticulos.Columns["CUOTA"].Visible = false;

                if ((ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor)) && !origen.Equals(EsquemaSelectorOrigen.Consulta))
                {
                    dgvArticulos.Columns[_claveFamilia].Visible = false;
                    dgvArticulos.Columns[_claveAgrupador].Visible = false;
                    dgvArticulos.Columns[_claveLinea].Visible = false;
                    dgvArticulos.Columns["CONTIENE"].Visible = false;
                    dgvArticulos.Columns["CUOTA"].Visible = false;
                }

                dgvArticulos.Columns[_Consecutivo].FillWeight = 1;
                dgvArticulos.Columns[_Clave].FillWeight = 2;
                dgvArticulos.Columns[_Nombre].FillWeight = 10;
                dgvArticulos.Columns[_Cantidad].FillWeight = 2;
                dgvArticulos.Columns[_Unidad].FillWeight = 2;
                dgvArticulos.Columns[_Costo].FillWeight = 2;
                dgvArticulos.Columns[_Subtotal].FillWeight = 3;
                dgvArticulos.Columns[_IVA_CALCULADO].FillWeight = 2;
                dgvArticulos.Columns[_IEPS_CALCULADO].FillWeight = 2;
                dgvArticulos.Columns[_Importe].FillWeight = 3;
            }
            else
            {
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void llenarGrid(bool esPreMovimiento)
        {
            espremovimiento = esPreMovimiento;
            if (origen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                if (lstOrigenes.Count > 1)
                {
                    MessageBox.Show("No se puede consultar más de un origen", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (lstOrigenes.Count > 0)
                    {
                        Result<List<int>> resMAD = null;

                        if (esPreMovimiento)
                        {
                            resMAD = iMAD.consultarListaIDsMADetallePorMAPre(lstOrigenes[0]);
                        }
                        else
                        {
                            resMAD = iMAD.consultarListaIDsMADetallePorMA(lstOrigenes[0]);
                        }


                        if (resMAD.isSuccess())
                        {

                            string query = crearQuery(resMAD.getResult(), true);
                            Result<DataTable> res = null;

                            if (esPreMovimiento)
                            {
                                res = iOCD.consultarListaArticulos(query.Replace(":tabla", "premovimiento_almacen_detalle").Replace(":join", "").Replace(":condicionExtra", "").Replace(":articuloPromocion", ""));
                            }
                            else
                            {
                                res = iOCD.consultarListaArticulos(query.Replace(":tabla", "movimiento_almacen_detalle").Replace(":join", "").Replace(":condicionExtra", "").Replace(":articuloPromocion", ""));
                            }


                            cargarGrid(res, true);
                        }
                        else
                        {
                            mensajeError += "Error al cargar artículos del movimiento. \n";
                            errorCarga = true;
                        }
                    }
                }
            }
            else
            {
                if (lstArticulos.Count > 0)
                {
                    Result<DataTable> res = null;
                    string query;
                    if (ema.Equals(EsquemaMovimientosAlmacen.Compra))
                    {

                        query = crearQuery(lstArticulos, false);
                        res = iOCD.consultarListaArticulos(query.Replace(":tabla", "orden_compra_detalle").Replace(":join", "").Replace(":condicionExtra", "").Replace(":articuloPromocion", ""));
                        positivo = true;
                        soloProveedor = true;
                        if (res.isSuccess())
                            cargarGrid(res, false);
                        else
                        {
                            mensajeError += "Error al cargar artículos del movimiento. \n";
                            errorCarga = true;
                        }
                    }
                    else if (ema.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                    {
                        query = crearQuery(lstArticulos, false);
                        res = iOCD.consultarListaArticulos(query.Replace(":tabla", "pretransferencia_detalle").Replace(":join", "").Replace(":condicionExtra", "").Replace(":articuloPromocion", ""));
                        positivo = true;
                        if (res.isSuccess())
                            cargarGrid(res, false);
                        else
                        {
                            mensajeError += "Error al cargar artículos del movimiento. \n";
                            errorCarga = true;
                        }
                    }
                    else if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
                    {
                        query = crearQuery(lstArticulos, true);
                        query = query.Replace("cantidad",
                            "(cantidad - ISNULL((SELECT " +
                                "SUM(cantidad) " +
                            "FROM " +
                                "movimiento_almacen_detalle madAux " +
                                "LEFT JOIN movimiento_almacen maAux ON madAux.id_movimiento_almacen = maAux.id_movimiento_almacen " +
                                "LEFT JOIN articulo aAux ON madAux.id_articulo = aAux.id_articulo " +
                            "WHERE " +
                                "maAux.referencia LIKE '%' + ma.folio + '%' AND " +
                                "madAux.id_referencia_detalle = :tabla.id_movimiento_almacen_detalle),0))");
                        query = query.Replace(":articuloPromocion", ", f.clave AS ClaveFamilia, aa.clave AS ClaveAgrupador, ln.clave AS ClaveLinea ");
                        query = query.Replace(":join", "LEFT OUTER JOIN movimiento_almacen ma ON movimiento_almacen_detalle.id_movimiento_almacen = ma.id_movimiento_almacen " +
                            "LEFT JOIN agrupador_articulo aa ON articulo.id_agrupador_articulo = aa.id_agrupador_articulo " +
                            "LEFT JOIN familia f ON aa.id_familia = f.id_familia " +
                            "LEFT JOIN linea_negocio ln ON articulo.id_linea_negocio = ln.id_linea_negocio ");
                        //query = query.Replace(":condicionExtra", "AND costo_unitario != 0");
                        query = query.Replace(":condicionExtra", "");

                        query = query.Replace(":tabla", "movimiento_almacen_detalle");
                        res = iOCD.consultarListaArticulos(query);
                        positivo = true;
                        if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
                            soloProveedor = true;
                        if (res.isSuccess())
                            cargarGrid(res, true);
                        else
                        {
                            mensajeError += "Error al cargar artículos del movimiento. \n";
                            errorCarga = true;
                        }
                    }
                    else
                    {
                        query = crearQuery(lstArticulos, true);
                        res = iOCD.consultarListaArticulos(query.Replace(":tabla", "movimiento_almacen_detalle").Replace(":join", ""));
                        if (res.isSuccess())
                            cargarGrid(res, true);
                        else
                        {
                            mensajeError += "Error al cargar artículos del movimiento. \n";
                            errorCarga = true;
                        }
                    }
                }
                else
                {
                    inicializarDtArticulos();
                    if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor) || ema.Equals(EsquemaMovimientosAlmacen.Compra))
                        soloProveedor = true;
                }
            }
        }
        private void hacerVisiblesBotones(bool visible)
        {
            btnAgregar.Visible = visible;
            btnEliminar.Visible = visible;
            btnLimpiarDetalle.Visible = visible;
        }

        private EsquemaModulos obtenerModuloActual()
        {
            EsquemaModulos mod = EsquemaModulos.marca;
            if (ema == EsquemaMovimientosAlmacen.Compra)
            { mod = EsquemaModulos.compras; }
            else if (ema == EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)
            { mod = EsquemaModulos.transfernciaSuccursalEntrada; }
            else if (ema == EsquemaMovimientosAlmacen.TransferenciaSucursalSalida)
            { mod = EsquemaModulos.transferenciaSucursalSalida; }
            else if (ema == EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada)
            { mod = EsquemaModulos.transferenciaAlmacen; }
            else if (ema == EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida)
            { mod = EsquemaModulos.transferenciaAlmacen; }
            else if (ema == EsquemaMovimientosAlmacen.TransferenciaAlmacenes)
            { mod = EsquemaModulos.transferenciaAlmacen; }
            else if (ema == EsquemaMovimientosAlmacen.AuditoriaEntrada)
            { mod = EsquemaModulos.auditoria; }
            else if (ema == EsquemaMovimientosAlmacen.ReversaConsumoMerma)
            { mod = EsquemaModulos.auditoria; }
            else if (ema == EsquemaMovimientosAlmacen.AuditoriaSalida)
            { mod = EsquemaModulos.auditoria; }
            else if (ema == EsquemaMovimientosAlmacen.DevolucionCliente)
            { mod = EsquemaModulos.devolucionCliente; }
            else if (ema == EsquemaMovimientosAlmacen.DevolucionProveedor)
            { mod = EsquemaModulos.devolucionProveedor; }
            else if (ema == EsquemaMovimientosAlmacen.AjusteInventarioEntrada)
            { mod = EsquemaModulos.ajusteInventario; }
            else if (ema == EsquemaMovimientosAlmacen.AjusteInventarioSalida)
            { mod = EsquemaModulos.ajusteInventario; }
            else if (ema == EsquemaMovimientosAlmacen.Caducado)
            { mod = EsquemaModulos.ajusteInventario; }
            else if (ema == EsquemaMovimientosAlmacen.AjusteInventario)
            { mod = EsquemaModulos.ajusteInventario; }
            else if (ema == EsquemaMovimientosAlmacen.Venta)
            { mod = EsquemaModulos.venta; }
            else if (ema == EsquemaMovimientosAlmacen.Merma)
            { mod = EsquemaModulos.merma; }
            else if (ema == EsquemaMovimientosAlmacen.ConsumoInterno)
            { mod = EsquemaModulos.auditoria; }

            return mod;
        }

        public void permisoAgregarArticulo()
        {

            
            EsquemaModulos mod = obtenerModuloActual();
            EsquemaPermisos permiso = EsquemaPermisos.alta;
            var titulo = "Agregar artículo";
            if (editar)
            {
                permiso = EsquemaPermisos.edicion;
                titulo = "Editar artículo";
                agregar = false;
            }
            else
            {
                agregar = true;
            }

            if (mod == EsquemaModulos.marca)
            { MessageBox.Show("No se ha podido identificar el módulo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(mod, permiso, titulo);//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(verificarPermisoAgregarLista);
                control.verificaAutorizacion();
            }
        }

        private void verificarPermisoAgregarLista(bool autorizado)
        {
            if (autorizado)
            {
                EsquemaModulos mod = obtenerModuloActual();

                if (agregar)
                {
                   
                    if ((mod == EsquemaModulos.transferenciaSucursalSalida) && !PermiteAgregar || (mod == EsquemaModulos.compras) && !PermiteAgregar && !tbClave.Text.StartsWith("XZ") && tbClaveP.Text != "BIM001")
                    {


                        if ((Sesion.usuario.idPerfil != 1 && Sesion.usuario.idPerfil != 14))
                        {
                            MessageBox.Show("No se pueden agregar más articulos de los que ya estan precargados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            agregarArticuloALista();
                        }



                    }
                    else
                    {
                        
                        agregarArticuloALista();
                        
                    }
                }
                else
                {
                    if (mod == EsquemaModulos.transferenciaSucursalSalida && (Convert.ToDecimal(tbCantidad.Text)>cantidadAEditar && !PermiteAgregar))
                    {

                        if ((Sesion.usuario.idPerfil != 1 && Sesion.usuario.idPerfil != 14))
                        {
                            MessageBox.Show("No se puede agregar más cantidad de la propuesta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {

                            agregarArticuloALista();
                        }
                    }
                    else
                    
                    {

                        agregarArticuloALista();
                    }
                }
               
                   
                

            }
        }

        public void agregarArticuloALista()
        {
            if (ema.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) && !editar)
            {
                MessageBox.Show(Errores.NO_AGREGAR_ARTICULO_MOVIMIENTO.Replace(":movimiento", ema.ToString()), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                bool pedirProveedor = false;
                if (soloProveedor)
                {
                    if (idProveedor == 0)
                    {
                        pedirProveedor = true;
                    }
                }
                if (idAlmacenOrigenActual != 0)
                {
                    if (pedirProveedor)
                    {
                        MessageBox.Show(Errores.NO_PROVEEDOR_ELEGIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string mensaje = validarCampos();
                        bool existenciaValida = false, stockMaxSuperado = false, stockMinSuperado = false, descontinuado = false;
                        decimal existenciaActual = 0;
                        decimal cantidadSugerida = 0;
                        if (mensaje.Equals(""))
                        {
                            if (idArticulo == 0)
                            {
                                MessageBox.Show(Errores.ARTICULO_NO_EXISTE.Replace(":articulo", tbNombre.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                Result<ArticulosExistencia> result = iAE.ConsultarDatos(idArticulo, idAlmacenOrigenActual, Sesion.usuario.idSucursal);
                                if (result.isSuccess())
                                {
                                    ArticulosExistencia ae = result.getResult();
                                    decimal cant;
                                    if (Convert.ToInt32(cmbUnidad.SelectedValue) == idUnidadCompraActual)
                                        cant = Convert.ToDecimal(tbCantidad.Text.Trim()) * relacionVentaActual;
                                    else
                                        cant = Convert.ToDecimal(tbCantidad.Text.Trim());
                                    existenciaActual = ae.existenciaActual;
                                    if (ema == EsquemaMovimientosAlmacen.DevolucionProveedor || ema == EsquemaMovimientosAlmacen.AuditoriaSalida || ema == EsquemaMovimientosAlmacen.TransferenciaSucursalSalida || ema == EsquemaMovimientosAlmacen.TransferenciaAlmacenes || ema == EsquemaMovimientosAlmacen.Merma || ema == EsquemaMovimientosAlmacen.ConsumoInterno || ema == EsquemaMovimientosAlmacen.Caducado)
                                    {
                                        existenciaValida = ae.existenciaActual >= cant;
                                        stockMinSuperado = ((existenciaActual - cant) < ae.stockMinimo);
                                        cantidadSugerida = existenciaActual - ae.stockMinimo;
                                    }
                                    else if (ema == EsquemaMovimientosAlmacen.AjusteInventario)
                                    {
                                        if (cant < 0)
                                        {
                                            existenciaValida = ae.existenciaActual >= cant * -1;
                                            stockMinSuperado = ((existenciaActual - (cant * -1)) < ae.stockMinimo);
                                            cantidadSugerida = existenciaActual - ae.stockMinimo;
                                        }
                                        else
                                        {
                                            existenciaValida = true;
                                            stockMaxSuperado = ((existenciaActual + cant) > ae.stockMaximo);
                                            cantidadSugerida = ae.stockMaximo - existenciaActual;
                                        }
                                    }
                                    else
                                    {
                                        existenciaValida = true;
                                        stockMaxSuperado = ((existenciaActual + cant) > ae.stockMaximo);
                                        cantidadSugerida = ae.stockMaximo - existenciaActual;
                                        if (ema == EsquemaMovimientosAlmacen.Compra)
                                        {
                                            Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(idArticulo);
                                            if (resAdicionales.isSuccess())
                                            {
                                                ArticuloAdicionales artad = resAdicionales.getResult();
                                                descontinuado = artad.descontinuado;
                                            }

                                        }
                                    }

                                }
                                else
                                {
                                    if (result.getError()._message.Equals(Errores.SIN_RESULTADOS))
                                    {
                                        if (ema != EsquemaMovimientosAlmacen.DevolucionProveedor && ema != EsquemaMovimientosAlmacen.AuditoriaSalida && ema != EsquemaMovimientosAlmacen.TransferenciaSucursalSalida && ema != EsquemaMovimientosAlmacen.TransferenciaAlmacenes && ema != EsquemaMovimientosAlmacen.Merma && ema != EsquemaMovimientosAlmacen.ConsumoInterno && ema != EsquemaMovimientosAlmacen.Caducado)
                                        {
                                            existenciaValida = true;
                                        }
                                        else
                                        {
                                            existenciaValida = false;
                                        }
                                    }

                                    else
                                    {
                                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Existencias"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        if (ema != EsquemaMovimientosAlmacen.DevolucionProveedor && ema != EsquemaMovimientosAlmacen.AuditoriaSalida && ema != EsquemaMovimientosAlmacen.TransferenciaSucursalSalida && ema != EsquemaMovimientosAlmacen.TransferenciaAlmacenes && ema != EsquemaMovimientosAlmacen.Merma && ema != EsquemaMovimientosAlmacen.ConsumoInterno && ema != EsquemaMovimientosAlmacen.Caducado)
                                        {
                                            existenciaValida = true;
                                        }
                                        else
                                        {
                                            existenciaValida = false;
                                        }
                                    }
                                }


                                if (existenciaValida)
                                {
                                    if (stockMaxSuperado)
                                    {
                                        MessageBox.Show(Errores.STOCK_MAX_SUPERADO, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                    else if (stockMinSuperado)
                                    {
                                        MessageBox.Show(Errores.STOCK_MIN_SUPERADO, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                    if (descontinuado)
                                    {
                                        MessageBox.Show(Errores.ARTICULO_DESCONTINUADO, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                    if (editar)
                                    {
                                        decimal cant = Convert.ToDecimal(tbCantidad.Text.Trim());
                                        if (unidadActualEsUnidadCompra == 1)
                                        {
                                            cant = cant * relacionVentaActual;
                                        }
                                        else
                                        {

                                        }


                                        if (cantidadAEditar < cant)
                                        {
                                            if (ema == EsquemaMovimientosAlmacen.DevolucionCliente || ema == EsquemaMovimientosAlmacen.DevolucionProveedor)
                                            {
                                                string tipoMov;
                                                if (ema == EsquemaMovimientosAlmacen.DevolucionCliente)
                                                    tipoMov = "Venta";
                                                else
                                                    tipoMov = "Compra";

                                                if (cantidadDevolucionesValida(cant))
                                                {
                                                    actualizarFila(indexArticulo);
                                                }
                                                else
                                                {
                                                    MessageBox.Show(Errores.DEVOLUCIONES_CANTIDAD_NO_MAYOR_A_INICIAL.Replace(":tipoDevolucion", tipoMov).Replace(":cantidad", cantidadDevolucionMax.ToString("0.##")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                }
                                            }
                                            else
                                            {
                                                if (controlAutorizaciones.tieneAutorizacion(EsquemaPermisos.edicion, "Autorización Agregar Artículo"))
                                                {
                                                    actualizarFila(indexArticulo);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            actualizarFila(indexArticulo);
                                        }
                                    }
                                    else
                                    {
                                        if (controlAutorizaciones.tieneAutorizacion(EsquemaPermisos.alta, "Autorización Agregar Artículo"))
                                        {
                                            DataRow dr = obtenerDataRow();
                                            int numArts = dgvArticulos.Rows.Count;
                                            if (dtArticulos.Rows.Count == 0)
                                            {
                                                dtArticulos.Rows.InsertAt(dr, numArts);
                                                dgvArticulos.DataSource = dtArticulos;
                                                dgvArticulos.Columns[_IdArticulo].Visible = false;
                                                dgvArticulos.Columns[_IdUnidadMedida].Visible = false;
                                                dgvArticulos.Columns[_ivaTasa].Visible = false;
                                                dgvArticulos.Columns[_iepsTasa].Visible = false;
                                                dgvArticulos.Columns[_Consecutivo].FillWeight = 1;
                                                dgvArticulos.Columns[_Clave].FillWeight = 2;
                                                dgvArticulos.Columns[_Nombre].FillWeight = 10;
                                                dgvArticulos.Columns[_Cantidad].FillWeight = 2;
                                                dgvArticulos.Columns[_Unidad].FillWeight = 2;
                                                dgvArticulos.Columns[_Costo].FillWeight = 2;
                                                dgvArticulos.Columns[_Subtotal].FillWeight = 3;
                                                dgvArticulos.Columns[_IVA_CALCULADO].FillWeight = 2;
                                                dgvArticulos.Columns[_IEPS_CALCULADO].FillWeight = 2;
                                                dgvArticulos.Columns[_Importe].FillWeight = 3;
                                                dgvArticulos.Columns["CONTIENE"].Visible=false;
                                                dgvArticulos.Columns["CUOTA"].Visible=false;
                                                articuloAgregado();
                                                if (Convert.ToDecimal(dr[_Cantidad]) > 0)
                                                    positivo = true;
                                                else
                                                    positivo = false;
                                            }
                                            else
                                            {
                                                if (esEntrada())
                                                    if (Convert.ToDecimal(dr[_Cantidad]) > 0)
                                                    {
                                                        dtArticulos.Rows.InsertAt(dr, numArts);
                                                        dgvArticulos.DataSource = dtArticulos;
                                                        dgvArticulos.Columns[_IdArticulo].Visible = false;
                                                        dgvArticulos.Columns[_IdUnidadMedida].Visible = false;
                                                        dgvArticulos.Columns[_ivaTasa].Visible = false;
                                                        dgvArticulos.Columns[_iepsTasa].Visible = false;
                                                        dgvArticulos.Columns[_Consecutivo].FillWeight = 1;
                                                        dgvArticulos.Columns[_Clave].FillWeight = 2;
                                                        dgvArticulos.Columns[_Nombre].FillWeight = 10;
                                                        dgvArticulos.Columns[_Cantidad].FillWeight = 2;
                                                        dgvArticulos.Columns[_Unidad].FillWeight = 2;
                                                        dgvArticulos.Columns[_Costo].FillWeight = 2;
                                                        dgvArticulos.Columns[_Subtotal].FillWeight = 3;
                                                        dgvArticulos.Columns[_IVA_CALCULADO].FillWeight = 2;
                                                        dgvArticulos.Columns[_IEPS_CALCULADO].FillWeight = 2;
                                                        dgvArticulos.Columns[_Importe].FillWeight = 3;
                                                        dgvArticulos.Columns["CONTIENE"].Visible = false;
                                                        dgvArticulos.Columns["CUOTA"].Visible = false;
                                                        articuloAgregado();
                                                    }
                                                    else
                                                        MessageBox.Show("Si el primer registro es entrada, todos deben de ser entradas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                else
                                                    if (Convert.ToDecimal(dr[_Cantidad]) < 0 || espremovimiento)
                                                {
                                                    dtArticulos.Rows.InsertAt(dr, numArts);
                                                    dgvArticulos.DataSource = dtArticulos;
                                                    dgvArticulos.Columns[_IdArticulo].Visible = false;
                                                    dgvArticulos.Columns[_IdUnidadMedida].Visible = false;
                                                    dgvArticulos.Columns[_ivaTasa].Visible = false;
                                                    dgvArticulos.Columns[_iepsTasa].Visible = false;
                                                    dgvArticulos.Columns[_Consecutivo].FillWeight = 1;
                                                    dgvArticulos.Columns[_Clave].FillWeight = 2;
                                                    dgvArticulos.Columns[_Nombre].FillWeight = 10;
                                                    dgvArticulos.Columns[_Cantidad].FillWeight = 2;
                                                    dgvArticulos.Columns[_Unidad].FillWeight = 2;
                                                    dgvArticulos.Columns[_Costo].FillWeight = 2;
                                                    dgvArticulos.Columns[_Subtotal].FillWeight = 3;
                                                    dgvArticulos.Columns[_IVA_CALCULADO].FillWeight = 2;
                                                    dgvArticulos.Columns[_IEPS_CALCULADO].FillWeight = 2;
                                                    dgvArticulos.Columns[_Importe].FillWeight = 3;
                                                    dgvArticulos.Columns["CONTIENE"].Visible = false;
                                                    dgvArticulos.Columns["CUOTA"].Visible = false;
                                                    articuloAgregado();
                                                }
                                                else
                                                    MessageBox.Show("Si el primer registro es salida, todos deben de ser salidas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                        }
                                    }
                                    limpiarSP();
                                    tbClave.Focus();
                                }
                                else
                                {
                                    MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(Errores.NO_ALMACEN_ELEGIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private bool cantidadDevolucionesValida(decimal cantidad)
        {
            if (lstArticulosCantidadesIniciales != null)
            {
                foreach (MovimientoAlmacenArticuloCantidad m in lstArticulosCantidadesIniciales)
                {
                    if (m.idArticulo == idArticulo)
                    {
                        if (cantidad > m.cantidadInicial)
                        {
                            if (unidadActualEsUnidadCompra == 1)
                            {
                                if (relacionVentaActual != 0)
                                    cantidadDevolucionMax = m.cantidadInicial / relacionVentaActual;
                                else
                                    cantidadDevolucionMax = 0;
                            }
                            else
                                cantidadDevolucionMax = m.cantidadInicial;
                            return false;
                        }
                    }
                }
            }
            cantidadDevolucionMax = 0;
            return true;
        }
        public void eliminarArticulo()
        {
            int index;
            if (dgvArticulos.CurrentRow != null)
            {
                string clave = dgvArticulos.CurrentRow.Cells[_Clave].Value.ToString();
                //MessageBox.Show("Sí eliminas este artículo tendras que utilizar otra orden de compra para darle entrada. Si no se entregan los artículos regresa al preselector y escribe el nombre del proveedor, selecciona la orden y los articulos que SÍ entran","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);                
                DialogResult dRes = MessageBox.Show("¿Seguro que desea eliminar :clave?".Replace(":clave", clave), "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    if (controlAutorizaciones.tieneAutorizacion(EsquemaPermisos.eliminarArticulo, "Autorización Elimiar Artículo"))
                    {
                        index = dgvArticulos.CurrentRow.Index;
                        dtArticulos.Rows.RemoveAt(index);
                        rnMA.ReordenarArticulos(dtArticulos);
                        indexArticulo = 0;
                        editar = false;
                        if (dgvArticulos.Rows.Count == 0)
                        {
                            limpiarSP();
                            ultimaFilaEliminada();
                        }
                        tbClave.Focus();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay fila seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void actualizarFila(int indexArticulo)
        {
            dtArticulos.Columns[_esUnidadCompra].ReadOnly = false;
            DataRow fila = dtArticulos.Rows[indexArticulo];
            foreach (Control control in lstControles)
            {
                switch (control.Name)
                {
                    case "tbCantidad":
                        fila[_Cantidad] = Decimal.Parse(control.Text);
                        break;
                    case "cmbUnidad":
                        fila[_Unidad] = control.Text;
                        int idUn = Convert.ToInt32(((ComboBox)control).SelectedValue);
                        fila[_IdUnidadMedida] = idUn;
                        if (idUn == idUnidadCompraActual)
                            fila[_esUnidadCompra] = 1;
                        else
                            fila[_esUnidadCompra] = 0;
                        break;
                    case "tbCosto":
                        fila[_Costo] = string.IsNullOrEmpty(control.Text) ? "0" : control.Text;
                        break;
                    //case "tbDescuento":
                    //    fila[_Descuento] = control.Text;
                    //    break;
                    case "tbIVA":
                        fila[_IVA_CALCULADO] = string.IsNullOrEmpty(control.Text) ? "0" : control.Text;
                        break;
                    case "tbIEPS":
                        fila[_IEPS_CALCULADO] = string.IsNullOrEmpty(control.Text) ? "0" : control.Text;
                        break;
                    case "tbImporte":
                        fila[_Importe] = string.IsNullOrEmpty(control.Text) ? "0" : control.Text;
                        break;
                    default:
                        break;
                }
            }
            fila[_Subtotal] = Math.Abs(Convert.ToDecimal(fila[_Costo]) * Convert.ToDecimal(fila[_Cantidad]));
            dtArticulos.AcceptChanges();
        }
        /// <summary>
        /// Eliminar todos los artículos que no pertenezcan al Proveedor indicado.
        /// </summary>
        /// <param name="idProveedor"></param>
        public void dgvArticulosSoloProveedor(int idProveedor)
        {
            List<DataRow> lstArtsEliminar = new List<DataRow>();
            foreach (DataRow dr in dtArticulos.Rows)
            {
                Result<List<ArticuloProveedor>> resAP = iAP.consultaPorArticulo(Convert.ToInt32(dr[_IdArticulo]));
                if (resAP.isSuccess())
                {
                    List<ArticuloProveedor> lstAP = resAP.getResult();
                    bool existeAP = false;
                    foreach (ArticuloProveedor ap in lstAP)
                    {
                        if (ap.idProveedor == idProveedor)
                        {
                            existeAP = true;
                        }
                    }
                    if (!existeAP)
                    {
                        lstArtsEliminar.Add(dr);
                    }
                }
            }
            foreach (DataRow dr in lstArtsEliminar)
            {
                dtArticulos.Rows.Remove(dr);
            }
            rnMA.ReordenarArticulos(dtArticulos);
        }
        #endregion

        #region consultas
        private void consultarUnidadesDeMedida()
        {
            Result<List<UnidadDeMedida>> resUM = iUM.consultarCatalogoCompleto();
            if (resUM.isSuccess())
            {
                lstUnidades = resUM.getResult();
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalgo", "Unidad de Medida") + "\n";
                errorCarga = true;
            }
        }
        private void consultarArticuloPorClave()
        {
            if (!string.IsNullOrWhiteSpace(tbClave.Text))
            {
                Result<Core.Modelos.Articulo> res = iAIG.consultaPorClave(tbClave.Text);
                Result<decimal> res2 = iAIG.consultaPorClaveCosto(tbClave.Text, (int)ema);



                if (res.isSuccess())
                {
                    if (!res.getResult().activo)
                    {
                        MessageBox.Show(Errores.NO_MOVIMIENTOS_ART_INACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (validarProveedor(res.getResult().idArticulo))
                    {
                        //if (res2.isSuccess())
                        //{
                        //    decimal nuevocosto = res2.getResult();

                        //    if (nuevocosto > 0)
                        //    {
                        //        res.getResult().costoUltimo = nuevocosto;
                        //    }
                        //}
                        llenarArticulo(res);
                    }

                }
                else
                {
                    tbNombre.Text = "";
                    costoUnitarioActual = -1;
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void consultarArticuloPorDescSup()
        {
            Result<Core.Modelos.Articulo> res = iAIG.consultaPorDescSup(tbNombre.Text);
            if (res.isSuccess())
            {
                if (validarProveedor(res.getResult().idArticulo))
                    llenarArticulo(res);
            }
            else
            {
                tbClave.Text = "";
                costoUnitarioActual = -1;
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void consultarArticuloPorID(string ID)
        {
            Result<Core.Modelos.Articulo> res = iAIG.consultaPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                if (validarProveedor(res.getResult().idArticulo))
                {
                    llenarArticulo(res);
                }
            }
            else
            {
                costoUnitarioActual = -1;
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private bool validarProveedor(int idArticulo)
        {
            bool valido = true;
            if (ema.Equals(EsquemaMovimientosAlmacen.Compra) || soloProveedor)
            {
                if (idProveedor == 0)
                {
                    MessageBox.Show(Errores.NO_PROVEEDOR_ELEGIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbClave.Text = "";
                    tbClave.Select();
                    valido = false;
                }
                else
                {
                    Result<List<ArticuloProveedor>> resP = iAP.consultaPorArticulo(idArticulo);
                    if (resP.isSuccess())
                    {
                        if (!resP.getResult().Exists(p => p.idProveedor == idProveedor))
                        {
                            MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbClave.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClave.Text = "";
                            tbClave.Select();
                            valido = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbClave.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbClave.Text = "";
                        tbClave.Select();
                        valido = false;
                    }
                }
            }
            return valido;
        }
        #endregion

        #region eventos
        private void btnLimpiarDetalleClic(object sender, EventArgs e)
        {
            limpiar();
        }
        private void btnEliminarClic(object sender, EventArgs e)
        {
            //if(ema != EsquemaMovimientosAlmacen.Compra) 
            eliminarArticulo();

        }
        private void btnAgregarClic(object sender, EventArgs e)
        {
            permisoAgregarArticulo();

        }
        private void dgvArticulosDobleClic(object sender, DataGridViewCellEventArgs e)
        {
            //Si es consulta no debe de hacer nada
            if ((!origen.Equals(EsquemaSelectorOrigen.Consulta) || (Sesion.usuario.idPerfil == 14 && ema == EsquemaMovimientosAlmacen.ConsumoInterno)) || PremovimientoAlmacen != 0)
                if (e.RowIndex != -1)
                {
                    indexArticulo = e.RowIndex;
                    editar = true;
                    llenarControlesDetalle(indexArticulo);
                }
        }
        private void tbClaveLeave(object sender, EventArgs e)
        { consultarArticuloPorClave(); }
        private void tbClaveKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultarArticuloPorClave();
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaArticulo busquedaAvanzada = new WFBusquedaAvanzadaArticulo(new DAOBusquedaAvanzadaArticulo(), new DAOVariableConfiguracion(), tbClave.Text, idProveedor);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaArticulo.delegadoBusqueda(consultarArticuloPorID);
                busquedaAvanzada.StartPosition = FormStartPosition.CenterScreen;
                busquedaAvanzada.ShowDialog();
            }
        }
        private void tbNombreArticuloLeave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                consultarArticuloPorDescSup();
            }
        }
        private void tbNombreKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultarArticuloPorDescSup();
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, tbNombre.Text, idProveedor);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarArticuloPorID);
                busquedaAvanzada.ShowDialog();
            }
        }
        private void dgvArticulosSelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.Focused)
            {
                if (dgvArticulos.CurrentRow != null)
                    cambioFila(Int32.Parse(dgvArticulos.CurrentRow.Cells[_IdArticulo].Value.ToString()));
            }
        }
        private void calcularImporte(object sender, EventArgs e)
                {
            decimal costo;
            if (!decimal.TryParse(tbCosto.Text, out costo))
                costo = 0;
            decimal cantidad;
            if (!decimal.TryParse(tbCantidad.Text, out cantidad))
                cantidad = 0;

            if (costo == 0 || cantidad == 0)
            {
                tbIVA.Text = "";
                tbIEPS.Text = "";
                tbImporte.Text = "";
            }
            else
            {
                decimal subtotal = costo * cantidad;
                
                decimal ieps = 0;
                if (!cuota)
                {
                     ieps = Herramientas.truncar(Herramientas.redondearSiempreArriba(subtotal * valorIEPS / 100, 6), 2);
                }
                else
                {

                    if (cmbUnidad.SelectedItem != null)
                    {
                        if (((UnidadDeMedida)cmbUnidad.SelectedItem).idUnidadDeMedida == idUnidadCompraActual || ((UnidadDeMedida)cmbUnidad.SelectedItem).idUnidadDeMedida ==0)
                        {
                            ieps = Herramientas.truncar(Herramientas.redondearSiempreArriba((cantidad * relacionVentaActual) * ((valorIEPS) * contiene), 6), 4);
                        }
                        else
                        {
                            ieps = Herramientas.truncar(Herramientas.redondearSiempreArriba((cantidad) * ((valorIEPS) * contiene), 6), 4);
                        }
                    }
                    else
                    {
                        ieps = Herramientas.truncar(Herramientas.redondearSiempreArriba((cantidad * relacionVentaActual) * ((valorIEPS) * contiene), 6), 4);
                    }
                }
                iepsActual = ieps;

                decimal iva = Herramientas.truncar(Herramientas.redondearSiempreArriba((subtotal+ieps) * valorIVA / 100, 6), 2);

                decimal descuento;
                if (!decimal.TryParse(tbCosto.Text, out descuento))
                    descuento = 0;
                decimal importe = subtotal + iva + ieps;// -descuento;
                if (importe != 0)
                {
                    tbIVA.Text = Math.Abs(iva).ToString("0.00##");
                    tbIEPS.Text = Math.Abs(ieps).ToString("0.00##");
                    tbImporte.Text = Math.Abs(importe).ToString("0.00##");
                }

                decimal cant;
                if (Decimal.TryParse(tbCantidad.Text, out cant))
                {
                    if (!reglas.esEntrada || cant < 0)
                    {
                        if (cmbUnidad.SelectedItem != null)
                        {
                            if (((UnidadDeMedida)cmbUnidad.SelectedItem).idUnidadDeMedida == idUnidadCompraActual)
                            {
                                if (costoUnitarioActual != -1)
                                    tbCosto.Text = costoUnitarioActual.ToString("0.00##");
                                else
                                    tbCosto.Text = "";
                            }
                            else if (((UnidadDeMedida)cmbUnidad.SelectedItem).idUnidadDeMedida != 0 && ((UnidadDeMedida)cmbUnidad.SelectedItem).idUnidadDeMedida != -1)
                            {
                                if (costoUnitarioActual != -1)
                                    tbCosto.Text = (costoUnitarioActual / relacionVentaActual).ToString("0.00##");
                                else
                                    tbCosto.Text = "";
                            }
                            else
                            {
                                tbCosto.Text = "";
                                tbIVA.Text = "";
                                tbIEPS.Text = "";
                                tbImporte.Text = "";
                            }
                        }
                    }
                }
                else
                {
                    if (!(ema == EsquemaMovimientosAlmacen.Compra && origen == EsquemaSelectorOrigen.Libre))
                        tbCosto.Text = "";
                    tbIVA.Text = "";
                    tbIEPS.Text = "";
                    tbImporte.Text = "";
                }


                //if (ema.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes) || ema.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                //{
                //    if (cant < 0)
                //        tbCosto.Enabled = false;
                //    else
                //        tbCosto.Enabled = true;
                //}

                //if (ema == EsquemaMovimientosAlmacen.Compra && origen == EsquemaSelectorOrigen.Libre)
                //    tbCosto.Text = costoUnitarioActual.ToString("0.##");
            }
        }
        private void dgvArticulosRowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            gridRepintado();
        }
        private void dgvArticulosKeyDown(object sender, KeyEventArgs e)
        {
            //Si es consulta no debe de hacer nada
            if (!origen.Equals(EsquemaSelectorOrigen.Consulta) || PremovimientoAlmacen != 0)
                //Si la tecla presionada es Enter
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;//Desactiva la función anterior asociada al evento
                    indexArticulo = dgvArticulos.CurrentRow.Index;
                    llenarControlesDetalle(indexArticulo);
                }
        }
        void validaTextBoxEnKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;
            switch (tb.Name)
            {
                case "tbCantidad":
                    Regex val = new Regex(@"^[-]?[0-9]{0,6}([.][0-9]{0,4})?$");
                    if (val.IsMatch(texto) || Char.IsControl(e.KeyChar))
                    {
                        valido = true;
                    }
                    break;
                case "tbCosto":
                case "tbDescuento":
                    valido = (Validador.esDecimal(texto, false, 0, 0) || Char.IsControl(e.KeyChar));
                    break;
                case "tbClaveArticulo":
                    valido = (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar));
                    break;
                case "tbNombreArticulo":
                    valido = (Validador.esAlfanumericoConEspacio(texto) || Char.IsControl(e.KeyChar));
                    break;

            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }
        private void unidadMedidaSelectedIndexChange(object sender, EventArgs e)
        {
            int idUnidadSeleccionada;
            if (((ComboBox)sender).SelectedValue != null)
            {
                if (!Int32.TryParse(((ComboBox)sender).SelectedValue.ToString(), out idUnidadSeleccionada))
                    idUnidadSeleccionada = 0;
            }
            else
            {
                idUnidadSeleccionada = 0;
            }


            if (idUnidadSeleccionada == idUnidadCompraActual)
                unidadActualEsUnidadCompra = 1;
            else
                unidadActualEsUnidadCompra = 0;

            decimal cant;
            Decimal.TryParse(tbCantidad.Text, out cant);

            if (idUnidadSeleccionada == idUnidadCompraActual)
            {
                if (costoUnitarioActual != -1)
                {
                    /*if ((ema.Equals(EsquemaMovimientosAlmacen.Compra) || ema.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                        && !origen.Equals(EsquemaSelectorOrigen.Libre))
                        tbCosto.Text = Herramientas.truncar(costoUnitarioActual * relacionVentaActual,4).ToString("0.00##");
                    else
                        tbCosto.Text = Herramientas.truncar(costoUnitarioActual,4).ToString("0.00##");*/

                    tbCosto.Text = Herramientas.truncar(costoUnitarioActual, 2).ToString("0.00##");
                    //if (cuota)
                    //{
                    //    tbIEPS.Text = Herramientas.truncar(iepsActual, 4).ToString("0.0000##");
                    //}
                }
                else
                {
                    tbCosto.Text = "";
                }
            }
            else if (idUnidadSeleccionada != 0 && idUnidadSeleccionada != -1)
            {
                if (costoUnitarioActual != -1)
                {
                    /*if ((ema.Equals(EsquemaMovimientosAlmacen.Compra) || ema.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                        && !origen.Equals(EsquemaSelectorOrigen.Libre))
                        tbCosto.Text = Herramientas.truncar(costoUnitarioActual, 4).ToString("0.00##");
                    else
                        tbCosto.Text = Herramientas.truncar(costoUnitarioActual / relacionVentaActual, 4).ToString("0.00##");*/

                    tbCosto.Text = Herramientas.truncar(costoUnitarioActual / relacionVentaActual, 2).ToString("0.00##");
                    //if (cuota)
                    //{
                    //    tbIEPS.Text = Herramientas.truncar(iepsActual / relacionVentaActual, 4).ToString("0.0000##");
                    //}
                }
                else
                {
                    tbCosto.Text = "";
                }
            }
            else
            {
                tbCosto.Text = "";
                tbIVA.Text = "";
                tbIEPS.Text = "";
                tbImporte.Text = "";
            }

        }
        #endregion

        public void actualizarOrigenMovimiento(OrigenMovimiento _orgMov)
        {
            this.ema = _orgMov.movimiento;
            this.origen = _orgMov.selectorOrigen;
            this.lstOrigenes = _orgMov.listaOrigenes;
            this.lstArticulos = _orgMov.listaArticulos;
        }
        public void establecerReglas(MovimientoAlmacenReglas _reglas)
        {
            this.reglas = _reglas;
        }
        /// <summary>
        /// Verifica que todos los campos estén vacios, al igual que en el DataGridView no existan registros
        /// </summary>
        /// <returns></returns>
        public bool sinCambios()
        {
            string str = tbCantidad.Text + tbClave.Text + tbNombre.Text + tbCosto.Text + tbIEPS.Text + tbIVA.Text + tbImporte.Text;
            if (!str.Equals(""))
                return false;
            if (cmbUnidad.SelectedIndex > 0)
                return false;
            if (dtArticulos.Rows.Count != 0)
                return false;
            return true;
        }
        public void soloLectura(bool lectura)
        {
            habilitarControles(!lectura);
            hacerVisiblesBotones(!lectura);
        }
        public void establecerOrigenYListas(EsquemaSelectorOrigen _origen, List<int> _lstOrigenes, List<int> _lstArticulos)
        {
            this.origen = _origen;
            this.lstOrigenes = _lstOrigenes;
            this.lstArticulos = _lstArticulos;
            controlAutorizaciones.establecerSelectorOrigen(origen);
        }
        public bool verificarExistencia(int idAlmacen)
        {
            bool error = false;
            if (idAlmacen == 0 || ema.Equals(EsquemaMovimientosAlmacen.Compra))
                return error;
            if (reglas != null)
            {
                if (!reglas.esEntrada)
                {
                    foreach (DataGridViewRow row in dgvArticulos.Rows)
                    {
                        int idArticulo = (int)row.Cells[_IdArticulo].Value;
                        Result<ArticulosExistencia> res = iAE.ConsultarDatos(idArticulo, idAlmacen, Sesion.usuario.idSucursal);
                        if (res.isSuccess())
                        {
                            decimal cantidad;
                            if ((bool)row.Cells[_esUnidadCompra].Value)
                                cantidad = (decimal)row.Cells[_Cantidad].Value * (decimal)row.Cells[_relacionVenta].Value;
                            else
                                cantidad = (decimal)row.Cells[_Cantidad].Value;
                            if (cantidad > res.getResult().existenciaActual)
                            {
                                error = true;
                                row.DefaultCellStyle.BackColor = Color.Red;
                                //break;
                            }
                        }
                    }
                }
            }
            return error;
        }
        public int obtenerAlmacenActual()
        { return idAlmacenOrigenActual; }
        public void limpiarConsulta()
        {
            foreach (Control control in lstControles)
            {
                if (control.GetType().Equals(typeof(TextBox)))
                    control.Text = "";
                else if (control.GetType().Equals(typeof(ComboBox)))
                    ((ComboBox)control).DataSource = null;
                else if (control.GetType().Equals(typeof(CheckBox)))
                    ((CheckBox)control).Checked = false;
            }
        }
    }
}
