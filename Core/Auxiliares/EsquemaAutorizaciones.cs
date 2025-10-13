using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public enum EsquemaPermisos { 
        consultar = 1,
        alta,
        edicion,
        imprimir,
        cancelarVenta,
        eliminarArticulo,
        iniciar_auditoria,
        conteo_auditoria,
        aplicar_auditoria,
        eliminar_forma_pago
    }

    public enum EsquemaModulos { 
        sucursal = 1,
        almacen,
        marca,
        submarca,
        lineaNegocio,
        familia,
        agrupadorArticulo,
        categoria,
        subcategoria,
        formaPago,
        banco,
        denominacion,
        proveedor,
        cliente,
        usuario,
        permiso,
        caja,
        precioAgrupador,
        impuesto,
        unidadMedida,
        articulo,
        articuloPrecio,
        articuloOferta,
        articuloProveedor,
        articuloExistencia,
        articuloEquivalentes,
        articuloAdicionales,
        articuloSucursal,
        compras,
        transfernciaSuccursalEntrada,
        transferenciaSucursalSalida,
        transferenciaAlmacen,
        transferenciaA,
        devolucionCliente,
        ajusteInventario,
        venta,
        devolucionProveedor,
        consumoInterno,
        habilitar,
        retiro,
        retiroMorralla,
        incremento,
        incrementoMorralla,
        intercambioMB,
        impresionRetiro,
        corte,
        bancos,
        gastos,
        pvSuper,
        pvMayoreo,
        pvCotizacion,
        promociones,
        cierre,
        consolidacion,
        facturacion,
        reportesSucursal,
        reportesCorporativo,
        scriptsSQL,
        arqueo,
        merma,
        variableConfiguracion,
        cajon,
        auditoria,
        cerrar_sesion,
        configuracion_monitoreo,
        consulta_monitoreo,
        chequeo,
        caducado
    }

    public enum EsquemaPerfiles { 
        Rol1 = 1,
        Rol2 = 2,
        Rol3 = 3
    }
}
