using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.MovimientosAlmacen;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Xml.Linq;

namespace Negocio.Preselector
{

    public class ArchivoPartitura
    {
        static IProveedorRepositorio iProveedor                     = new DAOProveedor();
        static ISucursal iSucursal                                  = new DAOSucursal();
        static IArticuloInfoGeneralABC iArticulo                    = new DAOArticulo();
        static IOrdenCompraABC iOrdenCompra                         = new DAOOrdenCompra();
        static IOrdenCompraDetalle iOrdenCompraDetalle              = new DAOOrdenCompraDetalle();
        static IPretransferenciaABC iPretransferencia               = new DAOPretransferencia();
        static IPretransferenciaDetalleABC iPretransferenciaDetalle = new DAOPretrasnferenciaDetalle();
        static IUnidadesDeMedida iUnidad                            = new DAOUnidadDeMedida();

        public static List<OrdenCompraDetalle> cargarPartituraOrdenCompra(String uri)
        {
            XDocument xmlDoc = null;

            // Carga el documento de la ruta indicada, debe ser un xml valido, si no lanza una excepción, entonces debe de ir dentro de un try catch
            try
            {
                xmlDoc = XDocument.Load(uri);
            }
            catch (Exception e)
            {
                throw new Exception(Errores.ESTRUCTURA_PARTITURA,e);
            }            

            // parsea el documento obtenido en la clase deseada, este debe de poner en un try catch, para que si no jala, se cache la excepción y se avise que el documento no machea con el tipo de la clase
            ArchivoOrdenCompra archivo = null;

            try
            {
                archivo = xmlDoc.XmlStringDeserialize<ArchivoOrdenCompra>();
            }
            catch (Exception e)
            {
                throw new Exception(Errores.CARGA_PARTITURA, e);
            }
            
            //Console.WriteLine("Correcto: " + ArchivoCompositor.validacionArchivoOrdenCompra(ordenCompra));
            OrdenCompra ordenCompra = validarOrdenCompraArchivo(archivo);

            if (!ordenCompra.isSuccess())
            {
                throw new Exception(ordenCompra.errores);
            }

            //List<OrdenCompraDetalle> detalles = validarOrdenCompraDetalle(archivo);
            List<OrdenCompraDetalle> result = crearOrdenCompra(ordenCompra);

            return result;
        }

        public static List<PretransferenciaDetalle> cargarPartituraPretransferencia(String uri)
        {
            // Carga el documento de la ruta indicada, debe ser un xml valido, si no lanza una excepción, entonces debe de ir dentro de un try catch
            XDocument xmlDoc = null;

            try
            {
                xmlDoc = XDocument.Load(uri);
            }
            catch (Exception e)
            {
                throw new Exception(Errores.ESTRUCTURA_PARTITURA, e);
            }  

            // parsea el documento obtenido en la clase deseada, este debe de poner en un try catch, para que si no jala, se cache la excepción y se avise que el documento no machea con el tipo de la clase
            ArchivoPretransferencia archivo = null;

            try
            {
                archivo = xmlDoc.XmlStringDeserialize<ArchivoPretransferencia>();
            }
            catch (Exception e)
            {
                throw new Exception(Errores.CARGA_PARTITURA,e);
            }
            
            //Console.WriteLine("Correcto: " + ArchivoCompositor.validacionPretransferencia(pretransferencia));
            Pretransferencia pre = validarPretransferencia(archivo);

            if (!pre.isSuccess())
            {
                throw new Exception(pre.errores);
            }

            List<PretransferenciaDetalle> list = crearPretransferencia(pre);

            return list;         
        }

        public static OrdenCompra validarOrdenCompraArchivo(ArchivoOrdenCompra archivo)
        {
          
            bool valido                 = true;
            String errores              = "";
            Result<Proveedor> proveedor = iProveedor.consultarPorClave(archivo.ClaveProveedor);
            Result<Sucursal> sucursal   = iSucursal.consultarPorClave(Sesion.usuario.idSucursal < 10 ?Sesion.usuario.idSucursal.ToString(): archivo.ClaveSucursal);
            Result<OrdenCompra> orden   = iOrdenCompra.consultaPorFolio(archivo.Folio);
            
            int idEstado;
            archivo.Subtotal  = archivo.Subtotal.formatoDecimal();
            archivo.TotalNeto = archivo.TotalNeto.formatoDecimal();
            archivo.Descuento = archivo.Descuento.Value.formatoDecimal();

            if (archivo.Estado.ToUpper().Equals("CERRADA"))
            {
                idEstado = 3;
            }
            else if (archivo.Estado.ToUpper().Equals("PENDIENTE"))
            {
                idEstado = 1;
            }
            else
            {
                idEstado = 2;
            }

            List<OrdenCompraDetalle> articulos = new List<OrdenCompraDetalle>();

            if(string.IsNullOrWhiteSpace(archivo.Folio))
            {
                valido   = false;
                errores += "El folio no puede estar vacio.\n";
            }
            else
            {
                if (orden.isSuccess())
                {
                    valido   = false;
                    errores += "El folio " + archivo.Folio + " ya existe.\n";
                }
            }
            
            if (!proveedor.isSuccess())
            {
                valido   = false;
                errores += "El proveedor " + archivo.ClaveProveedor + " no existe.\n";
            }

            if (!sucursal.isSuccess())  
            {
                valido   = false;
                errores += "La sucursal " + archivo.ClaveSucursal + " no existe.\n";
            }

            /*if (archivo.FechaFinVigencia.quitarHora() < DateTime.Now.quitarHora())
            {
                valido   = false;
                errores += "La fecha de vigencia expiro.\n";
            }*/

            if (idEstado != 1)
            {
                valido   = false;
                errores += "El estado de la orden de compra es invalido.\n";
            }

            if(archivo.TotalNeto <= 0 || archivo.Subtotal <= 0)
            {
                valido   = false;
                errores += "Los totales deben ser mayor a 0.\n";
            }

            int i = 1;

            List<String> errorPorArticulo = new List<String>();

            foreach (var item in archivo.Articulos)
            {
                Result<Core.Modelos.Articulo> articulo = null;
                Result<UnidadDeMedida> unidad          = null;
                String faltantes                       = "";
                String error                           = "";

              /*  item.Cantidad      = item.Cantidad.formatoDecimal();
                item.CostoUnitario = item.CostoUnitario.formatoDecimal();
                item.Descuento     = item.Descuento.Value.formatoDecimal();
                item.Importe       = item.Importe.formatoDecimal();
                */
                if (string.IsNullOrWhiteSpace(item.ClaveArticulo))
                {
                    valido     = false;
                    faltantes += "clave, ";
                }
                else
                {
                    if (proveedor.isSuccess())
                    {
                        Proveedor p = proveedor.getResult();
                        articulo    = iArticulo.consultaPorClaveYProveedor(item.ClaveArticulo, p.idProveedor);
                        //Result<decimal> res2 = iArticulo.consultaPorClaveCosto(item.ClaveArticulo,1);

                        //if (res2.isSuccess())
                        //{
                        //    decimal nuevocosto = res2.getResult();

                        //    if (nuevocosto > 0)
                        //    {
                        //        articulo.getResult().costoUltimo = nuevocosto;
                        //    }
                        //}

                        if (!articulo.isSuccess())
                        {
                            valido = false;
                            error += item.ClaveArticulo + " no pertenece al proveedor, ";
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(item.DescripcionUnidadMedida))
                {
                    valido     = false;
                    faltantes += "unidad de medida, ";
                }
                else
                {
                    unidad = iUnidad.consultarPorDescripcion(item.DescripcionUnidadMedida);

                    if (!unidad.isSuccess())
                    {
                        valido = false;
                        error += item.DescripcionUnidadMedida + " no existe, ";
                    }
                    else
                    {
                        if (articulo.isSuccess())
                        {
                            UnidadDeMedida um       = unidad.getResult();
                            Core.Modelos.Articulo a = articulo.getResult();

                            if (um.idUnidadDeMedida != a.idUnidadCompra && um.idUnidadDeMedida != a.idUnidadVenta)
                            {
                                valido = false;
                                error += "la unidad del articulo "+item.ClaveArticulo+" no pertenece al articulo, ";
                            }
                        }
                    }
                }

                if (item.Cantidad <= 0)
                {
                    valido     = false;
                    faltantes += "cantidad, ";
                }

                if (item.Importe <= 0 && !item.ClaveArticulo.StartsWith("XZ"))
                {
                    valido     = false;
                    faltantes += "importe, ";
                }

                if (item.CostoUnitario <= 0 && !item.ClaveArticulo.StartsWith("XZ"))
                {
                    valido     = false;
                    faltantes += "costo unitario, ";
                }  

                if (valido)
                {
                    articulos.Add(new OrdenCompraDetalle(0, 0, articulo.getResult().idArticulo, (int)item.Consecutivo, (decimal)item.Cantidad, item.CostoUnitario, unidad.getResult().idUnidadDeMedida, item.Descuento != null ? item.Descuento : 0, item.Importe, false, 0));
                }
                else
                {
                    if (!error.Equals("") || !faltantes.Equals(""))
                    {
                        String detalle = "";
                        detalle += error.Equals("") ? error : (" -> errores: " + error.Trim().Substring(0, error.Count() - 2) + "\n");
                        detalle += faltantes.Equals("") ? faltantes : (" -> falta: " + faltantes.Trim().Substring(0, faltantes.Count() - 2) + "\n");
                        errorPorArticulo.Add("Articulo " + i + ":" + detalle);
                    }
                    
                }

                i++;               
            }

            if (valido)
            {
                return new OrdenCompra(sucursal.getResult().IdSucursal, archivo.Folio, archivo.Observaciones, archivo.Subtotal, archivo.TotalNeto, archivo.Descuento, proveedor.getResult().idProveedor, archivo.FechaFinVigencia, idEstado, articulos);
            }
            else
            {
                foreach(String s in errorPorArticulo)
                {
                    errores += s;
                }

                return new OrdenCompra(errores);
            }
        }

        public static Pretransferencia validarPretransferencia(ArchivoPretransferencia archivo)
        {
            Result<Pretransferencia> pre    = iPretransferencia.consultaPorFolio(archivo.Folio);
            Result<Sucursal> sucursal       = iSucursal.consultarPorClave(archivo.ClaveSucursal);
            Result<Sucursal> sucursalOrigen = iSucursal.consultarPorClave(archivo.ClaveSucursalOrigen);

            int idEstado;

            if (archivo.Estado.ToUpper().Equals("CERRADA"))
            {
                idEstado = 3;
            }
            else if (archivo.Estado.ToUpper().Equals("PENDIENTE"))
            {
                idEstado = 1;
            }
            else
            {
                idEstado = 2;
            }

            bool valido    = true;
            String errores = "";

            List<PretransferenciaDetalle> articulos = new List<PretransferenciaDetalle>();

            if (string.IsNullOrWhiteSpace(archivo.Folio))
            {
                valido   = false;
                errores += "El folio no puede estar vacio.\n";
            }
            else
            {
                if (pre.isSuccess())
                {
                    valido   = false;
                    errores += "El folio " + archivo.Folio + " ya existe.\n";
                }
            }

            if (!sucursal.isSuccess())
            {
                valido   = false;
                errores += "La sucursal " + archivo.ClaveSucursal + " no existe.\n";
            }

            if (!sucursalOrigen.isSuccess())
            {
                valido   = false;
                errores += "La sucursal de origen " + archivo.ClaveSucursalOrigen + " no existe.\n";
            }

            /*if (archivo.FechaFinVigencia.quitarHora() < DateTime.Now.quitarHora())
            {
                valido   = false;
                errores += "La fecha de vigencia expiro.\n";
            }*/

            if (idEstado != 1)
            {
                valido   = false;
                errores += "El estado de la pretransferencia es invalido.\n";
            }

            if(archivo.TotalNeto <= 0 || archivo.Subtotal <= 0)
            {
                valido   = false;
                errores += "Los totales deben ser mayor a 0.\n";
            }

            int i = 1;

            List<String> errorPorArticulo = new List<String>();

            foreach (var item in archivo.Articulos)
            {
                Result<Core.Modelos.Articulo> articulo = null;
                Result<UnidadDeMedida> unidad          = null;
                String faltantes                       = "";
                String error                           = "";

                if (string.IsNullOrWhiteSpace(item.ClaveArticulo))
                {
                    valido     = false;
                    faltantes += "clave, ";
                }
                else
                {
                    articulo = iArticulo.consultaPorClave(item.ClaveArticulo);

                    if (!articulo.isSuccess())
                    {
                        valido = false;
                        error += item.ClaveArticulo + " no existe, ";
                    }
                }

                if (string.IsNullOrWhiteSpace(item.DescripcionUnidadMedida))
                {
                    valido     = false;
                    faltantes += "unidad de medida, ";
                }
                else
                {
                    unidad = iUnidad.consultarPorDescripcion(item.DescripcionUnidadMedida);

                    if (!unidad.isSuccess())
                    {
                        valido = false;
                        error += item.DescripcionUnidadMedida + " no existe, ";
                    }
                    else
                    {
                        if(articulo.isSuccess())
                        {
                            UnidadDeMedida um       = unidad.getResult();
                            Core.Modelos.Articulo a = articulo.getResult();

                            if (um.idUnidadDeMedida != a.idUnidadCompra && um.idUnidadDeMedida != a.idUnidadVenta)
                            {
                                valido = false;
                                error += "la unidad no pertenece al articulo, ";
                            }
                        }
                    }
                }

                if (item.Cantidad <= 0)
                {
                    valido     = false;
                    faltantes += "cantidad, ";
                }

                if (item.Importe <= 0 && !item.ClaveArticulo.StartsWith("XZ"))
                {
                    valido     = false;
                    faltantes += "importe, ";
                }

                if (item.CostoUnitario <= 0 && !item.ClaveArticulo.StartsWith("XZ"))
                {
                    valido     = false;
                    faltantes += "costo unitario, ";
                }  
   
                if(valido)
                {
                    articulos.Add(new PretransferenciaDetalle(0, 0, articulo.getResult().idArticulo, (int)item.Consecutivo, (decimal)item.Cantidad, item.CostoUnitario, unidad.getResult().idUnidadDeMedida, archivo.Descuento != null ? archivo.Descuento : 0, item.Importe));
                }
                else
                {
                    if (!error.Equals("") || !faltantes.Equals(""))
                    {
                        String detalle = "";
                        detalle += error.Equals("") ? error : (" -> errores: " + error.Trim().Substring(0, error.Count() - 2) + "\n");
                        detalle += faltantes.Equals("") ? faltantes : (" -> falta: " + faltantes.Trim().Substring(0, faltantes.Count() - 2) + "\n");
                        errorPorArticulo.Add("Articulo " + i + ":" + detalle);
                    }

                }

                i++; 
            }            

            if (valido)
            {
                return new Pretransferencia(0,sucursal.getResult().IdSucursal,archivo.Folio,archivo.Observaciones,archivo.Subtotal,archivo.Descuento,archivo.TotalNeto,DateTime.Now,sucursalOrigen.getResult().IdSucursal,null,archivo.FechaFinVigencia,idEstado,0,articulos);
            }
            else
            {
                foreach (String s in errorPorArticulo)
                {
                    errores += s;
                }

                return new Pretransferencia(errores);
            }            
        }

        public static List<OrdenCompraDetalle> crearOrdenCompra(OrdenCompra ordenCompra)
        {
            List<OrdenCompraDetalle> result = new List<OrdenCompraDetalle>();
             
            if (ordenCompra != null && ordenCompra.articulos.Count > 0)
            {
                Result<int> idOrdenCompra = iOrdenCompra.guardar(ordenCompra);
                
                if (idOrdenCompra.isSuccess())
                {
                    foreach (var item in ordenCompra.articulos)
                    {
                        item.setIdOrdenCompra(idOrdenCompra.getResult());

                        Result<int> idDetalle = iOrdenCompraDetalle.guardar(item);

                        if (idDetalle.isSuccess())
                        {
                            item.setIdOrdenCompraDetalle(idDetalle.getResult());
                            result.Add(item);
                        }
                    }
                }
            }

            return result;            
        }

        public static List<PretransferenciaDetalle> crearPretransferencia(Pretransferencia pretransferencia)
        {
            List<PretransferenciaDetalle> result = new List<PretransferenciaDetalle>();

            if (pretransferencia != null && pretransferencia.articulos.Count > 0)
            {
                Result<int> idPretransferencia = iPretransferencia.guardar(pretransferencia);

                if (idPretransferencia.isSuccess())
                {
                    foreach (var item in pretransferencia.articulos)
                    {
                        item.setIdPretransferencia(idPretransferencia.getResult());
                        Result<int> idDetalle = iPretransferenciaDetalle.guardar(item);

                        if (idDetalle.isSuccess())
                        {
                            item.setIdPretransferenciaDetalle(idDetalle.getResult());
                            result.Add(item);
                        }
                    }
                }
            }

            return result;
        }

        public static void generarPartitura(ArchivoOrdenCompra archivo, String ruta)
        {
            Type t  = archivo.GetType();
            var doc = archivo.XmlStringSerialize<ArchivoOrdenCompra>();           

            // guarda el documento en la ruta indicada
            XDocument.Parse(doc).Save(ruta, SaveOptions.DisableFormatting);
        }

        public static void generarPartitura(ArchivoPretransferencia archivo, String ruta)
        {
            Type t  = archivo.GetType();
            var doc = archivo.XmlStringSerialize<ArchivoPretransferencia>();
            if(Sesion.usuario.nombreUsuario != "MASTER")
            ruta = ruta.Substring(0, ruta.LastIndexOf("\\")) + "\\" + archivo.Folio + ".xml";
            // guarda el documento en la ruta indicada
            XDocument.Parse(doc).Save(ruta, SaveOptions.DisableFormatting);
        }

        public static List<OrdenCompraDetalle> cargarPartituraOrdenCompra(int idPremov)
        {

            // Carga el documento de la ruta indicada, debe ser un xml valido, si no lanza una excepción, entonces debe de ir dentro de un try catch
           

            // parsea el documento obtenido en la clase deseada, este debe de poner en un try catch, para que si no jala, se cache la excepción y se avise que el documento no machea con el tipo de la clase
            ArchivoOrdenCompra archivo = null;

            try
            {
                archivo = convertirArchivoOrden(idPremov);
            }
            catch (Exception e)
            {
                throw new Exception(Errores.CARGA_PARTITURA, e);
            }

            //Console.WriteLine("Correcto: " + ArchivoCompositor.validacionArchivoOrdenCompra(ordenCompra));
            OrdenCompra ordenCompra = validarOrdenCompraArchivo(archivo);

            if (!ordenCompra.isSuccess())
            {
                throw new Exception(ordenCompra.errores);
            }

            //List<OrdenCompraDetalle> detalles = validarOrdenCompraDetalle(archivo);
            List<OrdenCompraDetalle> result = crearOrdenCompra(ordenCompra);

            return result;
        }


        public static List<PretransferenciaDetalle> cargarPartituraOrdenTransfer(int idPremov)
        {

            // Carga el documento de la ruta indicada, debe ser un xml valido, si no lanza una excepción, entonces debe de ir dentro de un try catch


            // parsea el documento obtenido en la clase deseada, este debe de poner en un try catch, para que si no jala, se cache la excepción y se avise que el documento no machea con el tipo de la clase
            

            ArchivoPretransferencia archivo = null;

            try
            {
                archivo = convertirArchivoOrdenT(idPremov);
            }
            catch (Exception e)
            {
                throw new Exception(Errores.CARGA_PARTITURA, e);
            }

            //Console.WriteLine("Correcto: " + ArchivoCompositor.validacionArchivoOrdenCompra(ordenCompra));
            Pretransferencia ordenTransferencia = validarPretransferencia(archivo);

            if (!ordenTransferencia.isSuccess())
            {
                throw new Exception(ordenTransferencia.errores);
            }

            //List<OrdenCompraDetalle> detalles = validarOrdenCompraDetalle(archivo);
            List<PretransferenciaDetalle> result = crearPretransferencia(ordenTransferencia);

            return result;
        }


        private static ArchivoOrdenCompra convertirArchivoOrden(int idPremov)
        {
            ArchivoOrdenCompra obj=new ArchivoOrdenCompra();


            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select * from preOrden_compra where id_preorden_compra="+idPremov;

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    string folio = dr[1].ToString();
                    decimal subtotal = Convert.ToDecimal(dr[2].ToString());
                    decimal descuento = Convert.ToDecimal(dr[3].ToString());
                    decimal totalNeto = Convert.ToDecimal(dr[4].ToString());
                    DateTime fecha= Convert.ToDateTime(dr[5].ToString());
                    string claveProveedor= dr[6].ToString();
                    DateTime vigencia= Convert.ToDateTime(dr[7].ToString());
                    string estado = "Pendiente";

                    obj.ClaveSucursal = Sesion.usuario.cveSucursal;
                    obj.Folio = folio;
                    obj.Observaciones = "";
                    obj.Subtotal = subtotal;
                    obj.Descuento = descuento;
                    obj.TotalNeto = totalNeto;
                    obj.Fecha = fecha;
                    obj.ClaveProveedor = claveProveedor;
                    obj.FechaFinVigencia   =vigencia;
                    obj.Estado = estado;

                   // permiteFactura = Convert.ToBoolean(dr[0].ToString());
                }

                bd.Cerrar();
              //  return permiteFactura;
            }
            catch (Exception)
            {
              //  MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
               // return false;
            }

            List<ArchivoArticulo> articulos = new List<ArchivoArticulo> ();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select pre.*,iva.tasa,ieps.tasa from preOrden_compra_detalle pre inner join articulo art on pre.clave=art.clave inner join impuesto iva on art.id_iva_venta=iva.id_impuesto inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto where id_preOrden_compra=" + idPremov +" order by clave";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);
                int cont = 1;
                while (dr.Read())
                {

                    ArchivoArticulo archivo= new ArchivoArticulo();

                    string clave = dr[2].ToString();
                    decimal cantidad = Convert.ToDecimal(dr[3].ToString());
                    decimal unitario = Convert.ToDecimal(dr[4].ToString());
                    string unidadMedida = dr[5].ToString();
                    decimal descuento = Convert.ToDecimal(dr[6].ToString());
                    decimal importe = Convert.ToDecimal(dr[7].ToString());
                    decimal iva = Convert.ToDecimal(dr[8].ToString());
                    decimal ieps = Convert.ToDecimal(dr[9].ToString());
                    int consecutivo = cont;

                    archivo.ClaveArticulo = clave;
                    archivo.Consecutivo = (uint)consecutivo;
                    archivo.Cantidad = cantidad;
                    archivo.CostoUnitario = unitario;
                    archivo.DescripcionUnidadMedida=unidadMedida;
                    archivo.Descuento = descuento;
                    archivo.Importe = importe;
                    archivo.Iva = iva;
                    archivo.Ieps = ieps;   



                    cont++;

                    // permiteFactura = Convert.ToBoolean(dr[0].ToString());

                    articulos.Add(archivo);
                }

                bd.Cerrar();
                //  return permiteFactura;
            }
            catch (Exception)
            {
                //  MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // return false;
            }

            obj.Articulos = articulos;

            return obj;
        }




        private static ArchivoPretransferencia convertirArchivoOrdenT(int idPremov)
        {
            ArchivoPretransferencia obj = new ArchivoPretransferencia();


            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select * from preOrden_transferencia where id_preOrden_transferencia=" + idPremov;

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    string folio = dr[2].ToString();
                    decimal subtotal = Convert.ToDecimal(dr[3].ToString());
                    decimal descuento = Convert.ToDecimal(dr[4].ToString());
                    decimal totalNeto = Convert.ToDecimal(dr[5].ToString());
                    DateTime fecha = Convert.ToDateTime(dr[6].ToString());
                    string cvs_origen = dr[7].ToString();
                    string cvs_destino = dr[8].ToString();
                    DateTime vigencia = Convert.ToDateTime(dr[9].ToString());
                    string estado = "Pendiente";

                    obj.ClaveSucursal = Sesion.usuario.cveSucursal;
                    obj.Folio = folio;
                    obj.Observaciones = "";
                    obj.Subtotal = subtotal;
                    obj.Descuento = descuento;
                    obj.TotalNeto = totalNeto;
                    obj.Fecha = fecha;
                    obj.ClaveSucursalOrigen = cvs_origen;
                    obj.ClaveSucursalDestino = cvs_destino;
                    obj.FechaFinVigencia = vigencia;
                    obj.Estado = estado;

                    // permiteFactura = Convert.ToBoolean(dr[0].ToString());
                }

                bd.Cerrar();
                //  return permiteFactura;
            }
            catch (Exception)
            {
                //  MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // return false;
            }

            List<ArchivoArticulo> articulos = new List<ArchivoArticulo>();

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select pre.*,iva.tasa,ieps.tasa from preOrden_Transferencia_Detalle pre inner join articulo art on pre.clave=art.clave inner join impuesto iva on art.id_iva_venta=iva.id_impuesto inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto where id_preOrden_Transferencia=" + idPremov + " order by clave";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);
                int cont = 1;
                while (dr.Read())
                {

                    ArchivoArticulo archivo = new ArchivoArticulo();

                    string clave = dr[2].ToString();
                    decimal cantidad = Convert.ToDecimal(dr[3].ToString());
                    decimal unitario = Convert.ToDecimal(dr[4].ToString());
                    string unidadMedida = dr[5].ToString();
                    decimal descuento = Convert.ToDecimal(dr[6].ToString());
                    decimal importe = Convert.ToDecimal(dr[7].ToString());
                    decimal iva = Convert.ToDecimal(dr[8].ToString());
                    decimal ieps = Convert.ToDecimal(dr[9].ToString());
                    int consecutivo = cont;

                    archivo.ClaveArticulo = clave;
                    archivo.Consecutivo = (uint)consecutivo;
                    archivo.Cantidad = cantidad;
                    archivo.CostoUnitario = unitario;
                    archivo.DescripcionUnidadMedida = unidadMedida;
                    archivo.Descuento = descuento;
                    archivo.Importe = importe;
                    archivo.Iva = iva;
                    archivo.Ieps = ieps;



                    cont++;

                    // permiteFactura = Convert.ToBoolean(dr[0].ToString());

                    articulos.Add(archivo);
                }

                bd.Cerrar();
                //  return permiteFactura;
            }
            catch (Exception)
            {
                //  MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // return false;
            }

            obj.Articulos = articulos;

            return obj;
        }

    }
}