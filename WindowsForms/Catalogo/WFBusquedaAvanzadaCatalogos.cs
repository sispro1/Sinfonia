using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repositorio.Auxiliares;
using Core.Auxiliares;
using Core.Interfaces;
using Core.Modelos;
using Core.Extensiones;

namespace WindowsForms
{

    public partial class WFBusquedaAvanzadaCatalogos : Form
    {

        public delegate void delegadoBusqueda(string ID);
        public event delegadoBusqueda elementoSeleccionado;
        private IRealizaBusquedaAvanzadaCatalogos iBusqueda;
        private EsquemaBusquedaAvanzada catalogo;
        private DataTable datos;
        private int idProveedor= 0;
        private bool bloqueado = false;
        /// <summary>
        /// Constructor para catálogos, sólo con la captura que se debe buscar inicialmente
        /// </summary>
        /// <param name="_iBusqueda"></param>
        /// <param name="_catalogo"></param>
        /// <param name="_captura"></param>
        public WFBusquedaAvanzadaCatalogos(IRealizaBusquedaAvanzadaCatalogos _iBusqueda, EsquemaBusquedaAvanzada _catalogo, string _captura)
        {
            InitializeComponent();
            iBusqueda = _iBusqueda;
            catalogo = _catalogo;
            this.tbBusqueda.Text = _captura;
            this.Text = "Búsqueda Avanzada " + catalogo.ToString().AgregarEspaciosAntesDeMayusculas();
            if (_catalogo==EsquemaBusquedaAvanzada.FolioFiscal)
            {
                realizaBusquedaFolioFiscal(_captura);
            }
            else if (_catalogo == EsquemaBusquedaAvanzada.Almacenes)
            {
                realizaBusquedaPorSucursal(_captura);
            }
            else if (_catalogo == EsquemaBusquedaAvanzada.Cajas)
            {
                realizaBusquedaPorSucursal(_captura);
            }
            else {
                realizaBusqueda(_captura);
            }
            tbBusqueda.Select();
        }
        private void realizaBusquedaPorSucursal(string captura)
        {
            Result<DataTable> result = iBusqueda.obtenerResultadosBusqueda(catalogo, captura, Sesion.usuario.idSucursal);
            if (result.isSuccess())
            {
                datos = result.getResult();
                if (datos.Rows.Count > 0)
                {
                    dgResultadosBusqueda.DataSource = datos;
                    dgResultadosBusqueda.Columns["ID"].Visible = false;
                    if (dgResultadosBusqueda.Columns["Activo"] != null)
                        dgResultadosBusqueda.Columns["Activo"].Visible = false;

                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 1;
                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaDescripcion(catalogo)].FillWeight = 3;

                    lblTotalRegistros.Text = datos.Rows.Count.ToString();
                }
                else
                {
                    datos.Clear();
                    dgResultadosBusqueda.DataSource = datos;
                }

            }
            else
            {
                MessageBox.Show("Error al consultar los datos");
            }
        }
        public WFBusquedaAvanzadaCatalogos(IRealizaBusquedaAvanzadaCatalogos _iBusqueda, EsquemaBusquedaAvanzada _catalogo, string _captura, bool _bloqueado)
        {
            InitializeComponent();
            iBusqueda = _iBusqueda;
            catalogo = _catalogo;
            this.bloqueado = _bloqueado;
            if (bloqueado) {
                tbBusqueda.Enabled = false;
                btnLimpiar.Visible = false;
            }
            this.tbBusqueda.Text = _captura;
            this.Text = "Búsqueda Avanzada " + catalogo.ToString().AgregarEspaciosAntesDeMayusculas();
            if (_catalogo == EsquemaBusquedaAvanzada.FolioFiscal)
            {
                realizaBusquedaFolioFiscal(_captura);
            }
            else
            {
                realizaBusqueda(_captura);
            }
            tbBusqueda.Select();
        }
        /// <summary>
        /// Constructor para busqueda de artículos de un proveedor indicado.
        /// </summary>
        /// <param name="_iBusqueda"></param>
        /// <param name="_catalogo"></param>
        /// <param name="_captura"></param>
        /// <param name="idProveedor"></param>
        public WFBusquedaAvanzadaCatalogos(IRealizaBusquedaAvanzadaCatalogos _iBusqueda, EsquemaBusquedaAvanzada _catalogo, string _captura, int _idProveedor) {
            InitializeComponent();
            iBusqueda = _iBusqueda;
            catalogo = _catalogo;
            idProveedor = _idProveedor;
            this.tbBusqueda.Text = _captura;
            this.Text = "Búsqueda Avanzada " + catalogo.ToString().AgregarEspaciosAntesDeMayusculas();
            if (_idProveedor == 0)
            {
                realizaBusqueda(_captura);
            }
            else {
                realizaBusquedaArtículoPorProveedor(_captura, _idProveedor);
            }
            tbBusqueda.Select();
        }
        /// <summary>
        /// Función privada que realiza la busqueda
        /// </summary>
        /// <param name="captura"></param>
        private void realizaBusqueda(string captura)
        {
            Result<DataTable> result = iBusqueda.obtenerResultadosBusqueda(catalogo, captura);
            if (result.isSuccess())
            {
                datos = result.getResult();
                if (datos.Rows.Count > 0)
                {
                    dgResultadosBusqueda.DataSource = datos;
                    dgResultadosBusqueda.Columns["ID"].Visible = false;
                    if (dgResultadosBusqueda.Columns["Activo"] != null)
                        dgResultadosBusqueda.Columns["Activo"].Visible = false;

                    if (EsquemaBD.catalogoTieneCampoClave(catalogo)) { 
                        if(catalogo == EsquemaBusquedaAvanzada.Cliente)
                            dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 3;
                        else
                            dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 1;
                    }
                        

                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaDescripcion(catalogo)].FillWeight = 5;

                    lblTotalRegistros.Text = datos.Rows.Count.ToString();
                }else{
                    datos.Clear();
                    dgResultadosBusqueda.DataSource = datos;
                }

            }
            else
            {
                MessageBox.Show("Error al consultar los datos");
            }
        }
        /// <summary>
        /// Función privada que realiza la busqueda
        /// </summary>
        /// <param name="captura"></param>
        private void realizaBusquedaFolioFiscal(string captura)
        {
            Result<DataTable> result = iBusqueda.obtenerResultadosBusqueda(catalogo, captura);
            if (result.isSuccess())
            {
                datos = result.getResult();
                if (datos.Rows.Count > 0)
                {
                    dgResultadosBusqueda.DataSource = datos;
                    dgResultadosBusqueda.Columns["ID"].Visible = false;
                    dgResultadosBusqueda.Columns["Activo"].Visible = false;
                    dgResultadosBusqueda.Columns["id_proveedor"].Visible = false;


                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 4;
                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaDescripcion(catalogo)].FillWeight = 2;

                    lblTotalRegistros.Text = datos.Rows.Count.ToString();
                }
                else
                {
                    datos.Clear();
                    dgResultadosBusqueda.DataSource = datos;
                    dgResultadosBusqueda.Columns["ID"].Visible = false;
                    dgResultadosBusqueda.Columns["Activo"].Visible = false;
                    dgResultadosBusqueda.Columns["id_proveedor"].Visible = false;
                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 4;
                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaDescripcion(catalogo)].FillWeight = 2;
                }

            }
            else
            {
                MessageBox.Show("Error al consultar los datos");
            }
        }
        private void realizaBusquedaArtículoPorProveedor(string captura, int idProveedor)
        {
            Result<DataTable> result = iBusqueda.obtenerResultadosBusquedaArticuloPorProveedor(catalogo, captura, idProveedor);
            if (result.isSuccess())
            {
                datos = result.getResult();
                if (datos.Rows.Count > 0)
                {
                    dgResultadosBusqueda.DataSource = datos;
                    dgResultadosBusqueda.Columns["ID"].Visible = false;
                    if (dgResultadosBusqueda.Columns["Activo"] != null)
                        dgResultadosBusqueda.Columns["Activo"].Visible = false;

                    if (EsquemaBD.catalogoTieneCampoClave(catalogo))
                    {
                        if (catalogo == EsquemaBusquedaAvanzada.Cliente)
                            dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 3;
                        else
                            dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaClave(catalogo)].FillWeight = 1;
                    }


                    dgResultadosBusqueda.Columns[EsquemaBD.obtenerNombreColumnaDescripcion(catalogo)].FillWeight = 5;

                    lblTotalRegistros.Text = datos.Rows.Count.ToString();
                }
                else
                {
                    datos.Clear();
                    dgResultadosBusqueda.DataSource = datos;
                }

            }
            else
            {
                MessageBox.Show("Error al consultar los datos");
            }
        }

        private void btnBuscarClick(object sender, EventArgs e)
        {
            if (EsquemaBusquedaAvanzada.Cajas == catalogo || EsquemaBusquedaAvanzada.Almacenes == catalogo)
            {
                realizaBusquedaPorSucursal(tbBusqueda.Text);
            }
            else if (EsquemaBusquedaAvanzada.FolioFiscal == catalogo)
            {
                realizaBusquedaFolioFiscal(tbBusqueda.Text);
            }
            else if (idProveedor == 0)
            {
                realizaBusqueda(tbBusqueda.Text);
            }
            else {
                realizaBusquedaArtículoPorProveedor(tbBusqueda.Text, idProveedor);
            }
        }

        private void btnLimpiarClick(object sender, EventArgs e)
        {
            limpiar();
        }

        //Evento doble click en una celda del datagridview
        private void dgResultadosBusquedaCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
                enviarID(e.RowIndex);
        }

        //Evento click enter en una celda del datagridview
        private void dgResultadosBusquedaCellEnter(object sender, KeyEventArgs e)
        {
            //Si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;//Desactiva la función anterior asociada al evento
                enviarID(((System.Windows.Forms.DataGridView)(sender)).CurrentRow.Index);
            }
        }

        //Envia el ID del elemento seleccionado a través del evento asociado al delegado
        private void enviarID(int rowIndex)
        {
            if (catalogo == EsquemaBusquedaAvanzada.Compras || catalogo == EsquemaBusquedaAvanzada.Pretransferencia)
                elementoSeleccionado(this.dgResultadosBusqueda.Rows[rowIndex].Cells[1].Value.ToString());
            else
                elementoSeleccionado(this.dgResultadosBusqueda.Rows[rowIndex].Cells[0].Value.ToString());
            this.Close();
        }

        private void limpiar()
        {
            datos.Clear();
            tbBusqueda.Clear();
            lblTotalRegistros.Text = "--";
        }

        private void tbBusquedaKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Si presionan enter
            {
                if (catalogo == EsquemaBusquedaAvanzada.FolioFiscal)
                {
                    realizaBusquedaFolioFiscal(tbBusqueda.Text);
                }
                else if (catalogo == EsquemaBusquedaAvanzada.Almacenes)
                {
                    realizaBusquedaPorSucursal(tbBusqueda.Text);
                }
                else if (catalogo == EsquemaBusquedaAvanzada.Cajas)
                {
                    realizaBusquedaPorSucursal(tbBusqueda.Text);
                }
                else
                {
                    realizaBusqueda(tbBusqueda.Text);
                }
            }
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                this.Close();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                limpiar();
            }
            if (e.KeyCode == Keys.Escape) {
                this.Close();
            }
        }
        //Evento que se ejecuta cuando una fila es pintada en el datagrid
        private void dgResultadosBusqueda_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (dgResultadosBusqueda.Columns["Activo"] != null)
            {
                if (EsquemaBD.catalogoTieneCampoClave(catalogo))
                {
                    if (!(EsquemaBusquedaAvanzada.FolioFiscal == catalogo))
                    {
                        if (Convert.ToInt32(dgResultadosBusqueda.Rows[e.RowIndex].Cells[3].Value) == 0)
                        {
                            dgResultadosBusqueda.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.FromArgb(234, 85, 61);
                            dgResultadosBusqueda.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.FromArgb(234, 85, 61);
                            dgResultadosBusqueda.Rows[e.RowIndex].Cells[1].Style.ForeColor = System.Drawing.Color.White;
                            dgResultadosBusqueda.Rows[e.RowIndex].Cells[2].Style.ForeColor = System.Drawing.Color.White;
                        }
                    }
                 
                }
                else
                {
                    if (Convert.ToInt32(dgResultadosBusqueda.Rows[e.RowIndex].Cells[2].Value) == 0)
                    {
                        dgResultadosBusqueda.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.FromArgb(234, 85, 61);
                        dgResultadosBusqueda.Rows[e.RowIndex].Cells[1].Style.ForeColor = System.Drawing.Color.White;
                    }
                }
            }
        }

        private void WFBusquedaAvanzadaCatalogos_Load(object sender, EventArgs e)
        {
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
        }
    }
}
