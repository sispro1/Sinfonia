# CV-Sinfonia

# Sintáxis para commits de github

- feat:  Nueva funcionalidad, de codigo
- fix:  Arreglo de bugs
- docs: Agregar comentarios
- style: Enchulamiento de código
- refactor: Reestructuracion de código
- wip: Work in progress
- ui: Cambios sólo en ui

# Sintáxis de ayuda para generar scripts

Como buena práctica para desarrollo de base de datos se propone la siguiente manera de trabajo.

El flujo seŕa el siguiente:

1. Se asignará una tarea con respecto a un feature : ejemplo el abc de cátalogos de sucursales
2. Se tomará un ticket en la siguiente página {inserte aqui link} el ticket regresa como ejemplo el #75
3. Con ese número se harán los nombres de los scripts:

075_001_CreateTableSucursales.sql
075_002_CreateProcedureInsertTableSucursales.sql
075_003_CreateProcedureInsertSucursal.sql
075_004_CreateProcedureFindSucursalByName.sql
075_005_AlterSucursalAddFechaCreacion.sql

Convención para generar scripts

Se compone de 3 secciones :
1.Número consecutivo que se obtuvo, seguido de guión bajo 
075_

2.Consecutivo interno hasta terminar feature seguido de guión bajo 
001_

3.Descripción de script sobre lo que hace con la siguiente estructura.

{Acción:Insert,Create,Update,Delete,Alter,Drop}
{Tabla,Columna,Vista o Función}
{Descripción adicional}

Ejemplos

- CreateTableProductos.sql
- AlterTableProductosAddFecha.sql
- DropVistaProductoPrecioPromedio.sql
- CreateConstraintUniqueCodigoBarras.sql
- CreateFKUsuarioRolePermiso.sql
- CreateFunctionReplaceProveedor.sql


# Estructura
- DB (Solo scripts)
	- Solamente la carpeta "Scripts_0000"
- Bitacora
	- Solo Jorge le mueve
- Core  (Modelo e Interfaces que se ocupen en los demás proyectos)
	- Modelos
	- Interfaces
		- Repositorio
		- Negocio
- WindowsForms (Todas las pantallas)
  	- Catalogos
  	- Negocio
- Reportes (Lógica para generar los reportes)
  	- Sin carpetas
- Repositorio (selects, inserts, update, sp, deletes, etc. Lo que tenga que ver con base de datos)
  	- Repositorio
  	- Negocio
- Negocio
  	- Negocio
- Rutinas (servicio de windows, que se corren cada x tiempo)
  	- Subrutinas (solo esta carpeta)

# Ejemplo Estructura
```
==CORE
   - Modelos
       + Articulo.cs     
            | int id
            | string clave
            | string nombre
            | .....
            | array<Proveedor> proveedores
            | array<Precio> precios
            | array<CodigoEquivalente> codigosEquivalentes
            | array<Compuesto> compuestos
            | array<Impuesto> impuestos
            | ArticuloAdicionales articuloAdicionales
       + Proveedor.cs
       + Precio.cs
       + CodigoEquivalente.cs
       + Compuesto.cs
       + ArticuloAdicionales.cs
       + Impuesto.cs
       + .....
   - Interfaces
       + Repositorio
           * IArticuloABC.cs
           * IProveedorABC.cs (agregar busquedaPorArticulo())
           * ICompuestoABC.cs
           * ICodigoEquivalenteABC.cs
           * IImpuestoABC.cs
       + Articulo
           * IArticuloPrecio.cs
           * IConsultaExistencia.cs
==WINDOWSFORMS
   - Articulo
      + WFArticulo
   - PuntoDeVenta
      + WFPuntoVenta
      + WFBusquedaArticulo
==NEGOCIO
   - Articulo
      + RNPrecios.cs
	   | calculoPrecio()
	   | esValidoMargenUtilidad()
	   | calcularUltimoCosto()
==REPOSITORIO
   - Repositorio
	+ DAOArticulo.cs
   - Articulo
	+ DAOArticuloPrecio.cs
	+ DAOConsultaExistencia.cs
==DB
   - Scripts_0000
	+ 017_001_CrearSPAltaArticulo.sql
```
# 
