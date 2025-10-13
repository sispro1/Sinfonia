using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsForms.MovimientosAlmacen;
using FunGenerales;
using MySql.Data.MySqlClient;
using Conexion = Facturacion.Conexion;

namespace WindowsForms.Catalogo
{
    public class AtualizadorPrecioEtiquetas
    {
        //SqlDataReader TB, TD;

        public void precioEtiqueta()
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            List<articuloFecha> articulo = new List<articuloFecha>();

            string sql = "select id_articulo, DATEADD (DAY,1,fecha_termino) from articulo_oferta where activo = 1 and CONVERT(DATE,fecha_termino) = CONVERT(DATE, GETDATE())";

            bd.Conectar();
            SqlDataReader dr = bd.consulta_sql(sql);
            articuloFecha objArticuloFecha = new articuloFecha();


            while (dr.Read())
            {
                objArticuloFecha = new articuloFecha();
                objArticuloFecha.id_articulo = Convert.ToInt32(dr.GetValue(0));
                objArticuloFecha.fecha_termino = Convert.ToDateTime(dr.GetValue(1));

                articulo.Add(objArticuloFecha);
            }

            bd.Cerrar();

            bd.Conectar();
            bd.Begin();

            foreach (articuloFecha obj in articulo)
            {

              

                sql = "update articulo_precio set fecha_modificacion = '" + obj.fecha_termino.ToString("dd-MM-yy") + "' where id_articulo = " + obj.id_articulo + " ";

                bd.Command(sql);
                bd.Transaccion(sql);

            }
            bd.Commit();
            bd.Cerrar();
        }
    }

    internal class articuloFecha
    {
        public int id_articulo { get; set; }
        public DateTime fecha_termino { get; set; }
    }
}