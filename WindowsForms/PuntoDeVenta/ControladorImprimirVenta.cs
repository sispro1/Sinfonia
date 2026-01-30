using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.GeneradorFormatos;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.PuntoDeVenta;
using Repositorio.Configuraciones;
using Repositorio.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorImprimirVenta
    {
        /// <summary>
        /// Imprimir ticket.
        /// </summary>
        public static void imprimirTicket(string folio, string vendedor, TotalesPV totales, List<ArticuloPuntoVenta> lstSuper, List<ArticuloPuntoVenta> lstMayoreo, List<ArticuloPuntoVenta> lstPromociones, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, IVariablesConfiguracion iVC, List<KeyValuePair<String, decimal>> formasPago, EsquemaModulos modulo, List<Almacen> almacenes,bool concursoActivo,int numeroIntentos,bool registroTicket, DateTime fechaTicket,string region,decimal totalConcurso)
        {

            ILineaNegocioABC lineaNegocioABC = new Repositorio.Repositorio.DAOLineaNegocio();

            Result<List<LineaNegocio>> linea = lineaNegocioABC.consultarCatalogoCompleto();

            //foreach  linea.getResult();

            FormatoVenta venta = new FormatoVenta();
            venta.sucursal = Sesion.usuario.sucursal;
            venta = obtenerDatosSucursal(Sesion.usuario.idSucursal, venta, iVC);
                
            venta.folioVenta = folio;
            venta.cajero = Sesion.usuario.nombreUsuario;
            venta.iva = totales.totalIVA;
            venta.ieps = totales.totalIEPS;
            venta.total = totales.totalIU;

            venta.formasPago = formasPago;
            venta.cambio = totales.cambio;

            FormatoVentaDetalle detalleVenta = null;
            List<FormatoVentaDetalle> ventasSuper = new List<FormatoVentaDetalle>();
            foreach (ArticuloPuntoVenta artPV in lstSuper)
            {
                detalleVenta = new FormatoVentaDetalle();
                detalleVenta.clave = artPV.claveArticulo;
                detalleVenta.precioSugerido = artPV.precioSugerido;
                detalleVenta.descripcion = artPV.nombreArticulo;
                detalleVenta.precio = artPV.precioUnitario;
                detalleVenta.piezas = artPV.cantidad;
                detalleVenta.unidad = artPV.unidad;
                detalleVenta.almacen = almacenes.Find(x=>x.IdAlmacen == artPV.idAlmacen).Nombre;
                detalleVenta.Linea = (from lin in linea.getResult()
                                      where lin.Clave==artPV.claveLineaNegocio
                                      select lin.Descripcion).FirstOrDefault();
                ventasSuper.Add(detalleVenta);

            }
            List<FormatoVentaDetalle> ventasMayoreo = new List<FormatoVentaDetalle>();
            foreach (ArticuloPuntoVenta artPV in lstMayoreo)
            {
                detalleVenta = new FormatoVentaDetalle();
                detalleVenta.clave = artPV.claveArticulo;
                detalleVenta.precioSugerido = artPV.precioSugerido;
                detalleVenta.descripcion = artPV.nombreArticulo;
                detalleVenta.precio = artPV.precioUnitario;
                detalleVenta.piezas = artPV.cantidad;
                detalleVenta.unidad = artPV.unidad;
                detalleVenta.almacen = almacenes.Find(x => x.IdAlmacen == artPV.idAlmacen).Nombre;
                detalleVenta.Linea = (from lin in linea.getResult()
                                      where lin.Clave == artPV.claveLineaNegocio
                                      select lin.Descripcion).FirstOrDefault();
                ventasMayoreo.Add(detalleVenta);
            }
            List<FormatoVentaDetalle> ventasPromocion = new List<FormatoVentaDetalle>();
            foreach (ArticuloPuntoVenta artPV in lstPromociones)
            {
                detalleVenta = new FormatoVentaDetalle();
                detalleVenta.clave = artPV.claveArticulo;
                detalleVenta.precioSugerido = artPV.precioSugerido;
                detalleVenta.descripcion = artPV.nombreArticulo;
                detalleVenta.precio = artPV.precioUnitario;
                detalleVenta.piezas = artPV.cantidad;
                detalleVenta.unidad = artPV.unidad;
                detalleVenta.almacen = almacenes.Find(x => x.IdAlmacen == artPV.idAlmacen).Nombre;
                detalleVenta.Linea = (from lin in linea.getResult()
                                      where lin.Clave == artPV.claveLineaNegocio
                                      select lin.Descripcion).FirstOrDefault();
                ventasPromocion.Add(detalleVenta);
            }
            venta.super = ventasSuper;
            venta.mayoreo = ventasMayoreo;
            venta.promociones = ventasPromocion;
            venta.unidades = totales.totalUnidadArticulos;
            venta.articulos = totales.totalCantidadArticulos;
            venta.fecha = fechaTicket;
            venta.concursoActivo = concursoActivo;
            venta.intentos = numeroIntentos;
            venta.registroTicket = registroTicket;
            venta.region=region;
            venta.totalConcurso = totalConcurso;
            ControlImpresion control = new ControlImpresion(EsquemaImpresion.ventaTicket, venta, generador, iBitacora, modulo);
            control.imprimir();
        }

        /// <summary>
        /// Impresion ticket desde folio del movimiento
        /// </summary>
        /// <param name="mae"></param>
        /// <param name="sucursal"></param>
        /// <param name="totales"></param>
        /// <param name="generador"></param>
        /// <param name="iBitacora"></param>
        /// <param name="iVC"></param>
        /// <param name="iMC"></param>
        /// <param name="iMAD"></param>
        public static void imprimirTicket(MovimientoAlmacenEncabezado mae,string sucursal, TotalesPV totales,IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, IVariablesConfiguracion iVC, IGuardarMovimientoCaja iMC, IMovimientoAlmacenDetalle iMAD, EsquemaModulos modulo)
        {
            FormatoVenta venta = new FormatoVenta();
            venta.esReimpresion = true;
            venta.fecha = mae.fechaRegistro;
            venta.sucursal = sucursal;
            venta = obtenerDatosSucursal(mae.idSucursal,venta, iVC);

            venta.folioVenta = mae.folio;
            venta = obtenerFormasPago(venta, iMC);
            venta = obtenerDatosCajero(venta, mae.idUsuarioLogueado);
            //venta.iva = Herramientas.truncar(totales.totalIVA,2);
            //venta.total = Herramientas.truncar(totales.total,2);
            //venta.ieps = Herramientas.truncar(totales.totalIEPS, 2);
            //venta.iva = Math.Truncate(totales.totalIVA*100)/100;
            //venta.total = Math.Truncate(totales.total*100)/100;
            //venta.ieps = Math.Truncate(totales.totalIEPS*100)/100;
            venta.iva = Math.Round(totales.totalIVA, 2);
            venta.total = Math.Round(totales.total, 2);
            venta.ieps = Math.Round(totales.totalIEPS, 2);

            venta = obtenerArticulos(venta, iMAD);

            venta.unidades = totales.totalUnidadArticulos;
            venta.articulos = totales.totalCantidadArticulos;
            //venta.totalConcurso=tot
            ControlImpresion control = new ControlImpresion(EsquemaImpresion.ventaTicket, venta, generador, iBitacora, modulo);
            control.imprimir();
        }

        public static void imprimirTicketVacio()
        {
            string ruta = @"C:\Sinfonia\DocumentoAbrirCajon.pdf";
                            
            ControlImpresion control = new ControlImpresion(ruta,true);
            control.imprimirMovimientoCaja(ruta);
        }

        /// <summary>
        /// Obtener Datos de la sucursal
        /// </summary>
        /// <param name="idSucursal"></param>
        /// <param name="venta"></param>
        /// <param name="iVC"></param>
        /// <returns></returns>
        private static FormatoVenta obtenerDatosSucursal(int idSucursal,FormatoVenta venta,IVariablesConfiguracion iVC)
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(idSucursal, "DIRECCION_SUCURSAL");
            if (res.isSuccess())
            {
                venta.direccionSucursal = res.getResult().valor;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            res = iVC.obtenerVariableSN(idSucursal, "CP_SUCURSAL");
            if (res.isSuccess())
            {
                venta.cpSucursal = res.getResult().valor;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            res = iVC.obtenerVariableSN(idSucursal, "TELEFONO_SUCURSAL");
            if (res.isSuccess())
            {
                venta.telefonoSucursal = res.getResult().valor;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return venta;
        }

        private static FormatoVenta obtenerDatosCajero(FormatoVenta venta, int idCajero)
        {
            IUsuario iUsuario = new Repositorio.Repositorio.DAOUsuario();
            Result<Usuario> resultU = iUsuario.consultarPorId(idCajero);
            if (resultU.isSuccess())
            {
                var usuario = resultU.getResult();
                venta.cajero = usuario.nombre;
            }

            return venta;
        }

        /// <summary>
        /// Obtener Formas de pago del movimiento de caja por el folio de venta
        /// </summary>
        /// <param name="venta"></param>
        /// <param name="iMC"></param>
        /// <returns></returns>
        private static FormatoVenta obtenerFormasPago(FormatoVenta venta,IGuardarMovimientoCaja iMC)
        {
            Result<List<Tuple<String, Decimal>>> res = iMC.consultaFormasPagoTicket(venta.folioVenta);
            if (res.isSuccess())
            {
                venta.formasPago = new List<KeyValuePair<string,decimal>>();
                foreach (Tuple<String,Decimal> item in res.getResult())
                {
                    if (item.Item2 < 0)
                    {
                        venta.cambio = item.Item2 * -1;
                    }
                    else
                    {
                        venta.formasPago.Add(new KeyValuePair<String, Decimal>(item.Item1, item.Item2));
                    }
                }
            }
            else
            {
                MessageBox.Show("Formas de Pago: " + res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return venta;
        }

        /// <summary>
        /// Obtener detalles de los articulos del movimiento por folio
        /// </summary>
        /// <param name="venta"></param>
        /// <param name="iMAD"></param>
        /// <returns></returns>
        private static FormatoVenta obtenerArticulos(FormatoVenta venta, IMovimientoAlmacenDetalle iMAD)
        {
            venta.total = 0;
            IVariablesConfiguracion iVC = new DAOVariableConfiguracion();
            const string VARIABLE_DECIMALES = "TIPO_RECORTE_2_DECIMALES_PV";
            string tipoRedondeo = "redondear";
            Result<VariableConfiguracion> resV = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);
            if (resV.isSuccess())
            {
                tipoRedondeo = resV.getResult().valor;
            }
            else
            {
                tipoRedondeo = "redondear";
            }
            Result<List<FormatoVentaDetalle>> res = iMAD.consultaArticulosTicket(venta.folioVenta);
            ArticuloPuntoVenta art;
            bool esMayoreo = false;
            if (res.isSuccess())
            {
                venta.super = new List<FormatoVentaDetalle>();
                venta.mayoreo = new List<FormatoVentaDetalle>();
                venta.promociones = new List<FormatoVentaDetalle>();
                foreach (FormatoVentaDetalle articulo in res.getResult())
                {
                    if (articulo.precio == 0)
                    {
                        venta.promociones.Add(articulo);
                    }else{
                        art = new ArticuloPuntoVenta(articulo.precio, articulo.tasaIVA, articulo.tasaIEPS, articulo.piezas, articulo.relacionVenta, articulo.cuota, articulo.contiene);

                        if (Sesion.usuario.idSucursal == 3)
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 4 || articulo.id_almacen == 6)
                            {
                                esMayoreo = true;
                            }
                            else
                                esMayoreo = false;
                        }
                        else
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 5)
                            {
                                esMayoreo = true;
                            }
                            else 
                                esMayoreo= false;
                        }
                        if (esMayoreo)
                        {
                            RNPuntoDeVenta.calcularPreciosMayoreoReimpresion(art, true, tipoRedondeo);

                            if (articulo.id_unidad_compra != articulo.id_unidad_medida)
                            {
                                articulo.precio = articulo.precio * articulo.relacionVenta;
                            }
                            else
                            {
                                articulo.precio = art.precioUnitarioUI;
                            }


                           // articulo.precio = art.precioUnitario * (art.relacionVenta * art.cantidad);
                            //venta.total = Math.Round(venta.total,3);
                            venta.mayoreo.Add(articulo);
                            venta.total += art.importeUI;

                        }
                        else
                        {
                            RNPuntoDeVenta.calcularPrecios(art, false, tipoRedondeo);
                            articulo.precio = art.precioUnitarioUI;
                            venta.super.Add(articulo);
                            venta.total += art.importeUI;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Articulos: " + res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return venta;
        }


        private static FormatoVenta obtenerArticulosCombo(FormatoVenta venta, IMovimientoAlmacenDetalle iMAD)
        {
            venta.total = 0;
            IVariablesConfiguracion iVC = new DAOVariableConfiguracion();
            const string VARIABLE_DECIMALES = "TIPO_RECORTE_2_DECIMALES_PV";
            string tipoRedondeo = "redondear";
            Result<VariableConfiguracion> resV = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);
            if (resV.isSuccess())
            {
                tipoRedondeo = resV.getResult().valor;
            }
            else
            {
                tipoRedondeo = "redondear";
            }
            Result<List<FormatoVentaDetalle>> res = iMAD.consultaArticulosTicketCombo(venta.folioVenta);
            ArticuloPuntoVenta art;
            bool esMayoreo = false;
            if (res.isSuccess())
            {
                venta.super = new List<FormatoVentaDetalle>();
                venta.mayoreo = new List<FormatoVentaDetalle>();
                venta.promociones = new List<FormatoVentaDetalle>();
                venta.combos = new List<FormatoVentaDetalle>();
                foreach (FormatoVentaDetalle articulo in res.getResult())
                {
                    

                    if (articulo.precio == 0)
                    {
                        venta.promociones.Add(articulo);
                    }
                    else if (articulo.idCombo != 0)
                    {
                        venta.combos.Add(articulo);

                        art = new ArticuloPuntoVenta(articulo.precio, articulo.tasaIVA, articulo.tasaIEPS, articulo.piezas, articulo.relacionVenta,articulo.cuota,articulo.contiene);

                        if (Sesion.usuario.idSucursal == 3)
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 4 || articulo.id_almacen == 6)
                            {
                                esMayoreo = true;
                            }
                            else
                                esMayoreo = false;
                        }
                        else
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 5)
                            {
                                esMayoreo = true;
                            }
                            else
                                esMayoreo = false;
                        }
                        if (esMayoreo)
                        {
                            RNPuntoDeVenta.calcularPreciosMayoreoReimpresion(art, true, tipoRedondeo);

                            if (articulo.id_unidad_compra != articulo.id_unidad_medida)
                            {
                                articulo.precio = articulo.precio * articulo.relacionVenta;
                            }
                            else
                            {
                                articulo.precio = art.precioUnitarioUI;
                            }


                            // articulo.precio = art.precioUnitario * (art.relacionVenta * art.cantidad);
                            //venta.total = Math.Round(venta.total,3);
                            //venta.mayoreo.Add(articulo);
                            venta.total += art.importeUI;

                        }
                        else
                        {
                            RNPuntoDeVenta.calcularPrecios(art, false, tipoRedondeo);
                            articulo.precio = art.precioUnitarioUI;
                           // venta.super.Add(articulo);
                            venta.total += art.importeUI;
                        }
                    }

                    else
                    {
                        art = new ArticuloPuntoVenta(articulo.precio, articulo.tasaIVA, articulo.tasaIEPS, articulo.piezas, articulo.relacionVenta,articulo.cuota,articulo.contiene);

                        if (Sesion.usuario.idSucursal == 3)
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 4 || articulo.id_almacen == 6)
                            {
                                esMayoreo = true;
                            }
                            else
                                esMayoreo = false;
                        }
                        else
                        {
                            if (articulo.id_almacen == 2 || articulo.id_almacen == 5)
                            {
                                esMayoreo = true;
                            }
                            else
                                esMayoreo = false;
                        }
                        if (esMayoreo)
                        {
                            RNPuntoDeVenta.calcularPreciosMayoreoReimpresion(art, true, tipoRedondeo);

                            if (articulo.id_unidad_compra != articulo.id_unidad_medida)
                            {
                                articulo.precio = articulo.precio * articulo.relacionVenta;
                            }
                            else
                            {
                                articulo.precio = art.precioUnitarioUI;
                            }


                            // articulo.precio = art.precioUnitario * (art.relacionVenta * art.cantidad);
                            //venta.total = Math.Round(venta.total,3);
                            venta.mayoreo.Add(articulo);
                            venta.total += art.importeUI;

                        }
                        else
                        {
                            RNPuntoDeVenta.calcularPrecios(art, false, tipoRedondeo);
                            articulo.precio = art.precioUnitarioUI;
                            venta.super.Add(articulo);
                            venta.total += art.importeUI;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("ControladorImprimirVenta\nconsultaArticulosTicketCombo","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //MessageBox.Show("Articulos: " + res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return venta;
        }

        public static void imprimirTicketDescuento(string folio, string nombreUsuario, TotalesPV totales, List<ArticuloPuntoVenta> listaVentaSuper, List<ArticuloPuntoVenta> listaVentaMayoreo, List<ArticuloPuntoVenta> listaPromociones, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, IVariablesConfiguracion iVC, List<KeyValuePair<string, decimal>> formasPago, EsquemaModulos modulo, List<Almacen> almacens, bool concursoActivo, int totalIntentos, bool success, DateTime fechaTicket, string region,decimal totalconcurso,bool concursoNestleActivo,List<int> ltsArticulosParticipantes)
        {
            FormatoVenta venta = new FormatoVenta();
            venta.sucursal = Sesion.usuario.sucursal;
            venta = obtenerDatosSucursal(Sesion.usuario.idSucursal, venta, iVC);

            venta.folioVenta = folio;
            venta.cajero = Sesion.usuario.nombreUsuario;
            venta.iva = totales.totalIVA;
            venta.ieps = totales.totalIEPS;
            venta.total = totales.totalIU;

            venta.formasPago = formasPago;
            venta.cambio = totales.cambio;

            venta.fecha = fechaTicket;
            venta.concursoActivo = concursoActivo;
            venta.intentos = totalIntentos;
            venta.registroTicket = true;
            venta.region = region;
            venta.concursoActivoNestle = concursoNestleActivo;
            //venta.iva = Herramientas.truncar(totales.totalIVA,2);
            //venta.total = Herramientas.truncar(totales.total,2);
            //venta.ieps = Herramientas.truncar(totales.totalIEPS, 2);
            //venta.iva = Math.Truncate(totales.totalIVA*100)/100;
            //venta.total = Math.Truncate(totales.total*100)/100;
            //venta.ieps = Math.Truncate(totales.totalIEPS*100)/100;
            //venta.iva = Math.Round(totales.totalIVA, 2);
            //venta.total = Math.Round(totales.total, 2);
            //venta.ieps = Math.Round(totales.totalIEPS, 2);

            venta = obtenerArticulos(venta, new DAOMovimientoAlmacenDetalle());
            venta.participantes = ltsArticulosParticipantes;

            venta.unidades = totales.totalUnidadArticulos;
            venta.articulos = totales.totalCantidadArticulos;
            venta.totalConcurso = totalconcurso;
            ControlImpresion control = new ControlImpresion(EsquemaImpresion.ventaTicket, venta, generador, iBitacora, modulo);
            control.imprimir();
        }

        public static void imprimirTicketCombo(string folio, string nombreUsuario, TotalesPV totales, List<ArticuloPuntoVenta> listaVentaSuper, List<ArticuloPuntoVenta> listaVentaMayoreo, List<ArticuloPuntoVenta> listaPromociones, List<ArticuloPuntoVenta> listaComboVenta, List<ArticuloPuntoVenta> listaComboDetalles, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora, IVariablesConfiguracion iVC, List<KeyValuePair<string, decimal>> formasPago, EsquemaModulos modulo, List<Almacen> almacens, bool concursoActivo, int totalIntentos, bool success, DateTime fechaTicket, string region, decimal totalconcurso, bool concursoNestleActivo, List<int> ltsArticulosParticipantes,List<ArticulosPromoTiempo> lstArticulosPromoTiempo, List<ArticulosPromoTiempo> lstArticulosPromoTiempoDefault,decimal ahorroGana,decimal monedero)
        {
            FormatoVenta venta = new FormatoVenta();
            venta.sucursal = Sesion.usuario.sucursal;
            venta = obtenerDatosSucursal(Sesion.usuario.idSucursal, venta, iVC);

            venta.folioVenta = folio;
            venta.cajero = Sesion.usuario.nombreUsuario;
            venta.iva = totales.totalIVA;
            venta.ieps = totales.totalIEPS;
            venta.total = totales.totalIU;

            venta.formasPago = formasPago;
            venta.cambio = totales.cambio;

            venta.fecha = fechaTicket;
            venta.concursoActivo = concursoActivo;
            venta.intentos = totalIntentos;
            venta.registroTicket = true;
            venta.region = region;
            venta.concursoActivoNestle = concursoNestleActivo;
            venta.almacenados = lstArticulosPromoTiempo;
            venta.promoDefault = lstArticulosPromoTiempoDefault;
            venta.idClienteCRM = VariablesGlobales.idClienteCRM;
            venta.nombreClienteCRM = VariablesGlobales.numeroCliente;
            venta.ahorroGana = ahorroGana;
            venta.precioGanaGana = VariablesGlobales.precioGanaGana;

            //venta.iva = Herramientas.truncar(totales.totalIVA,2);
            //venta.total = Herramientas.truncar(totales.total,2);
            //venta.ieps = Herramientas.truncar(totales.totalIEPS, 2);
            //venta.iva = Math.Truncate(totales.totalIVA*100)/100;
            //venta.total = Math.Truncate(totales.total*100)/100;
            //venta.ieps = Math.Truncate(totales.totalIEPS*100)/100;
            //venta.iva = Math.Round(totales.totalIVA, 2);
            //venta.total = Math.Round(totales.total, 2);
            //venta.ieps = Math.Round(totales.totalIEPS, 2);

            venta = obtenerArticulosCombo(venta, new DAOMovimientoAlmacenDetalle());
            venta.participantes = ltsArticulosParticipantes;

            venta.unidades = totales.totalUnidadArticulos;
            venta.articulos = totales.totalCantidadArticulos;
            venta.total = totales.totalIU;
            venta.totalConcurso = totalconcurso;

            venta.monedero = monedero;
            ControlImpresion control = new ControlImpresion(EsquemaImpresion.ventaTicket, venta, generador, iBitacora, modulo);
            control.imprimir();
        }

        public static void imprimirBoletoJardines(ClienteJardines clienteJardines, IGeneradorFormatos generador, IBitacoraImpresionDAO iBitacora)
        {
            ControlImpresion control = new ControlImpresion(clienteJardines, generador, iBitacora);
            control.imprimirBoleto();
        }
    }
}
