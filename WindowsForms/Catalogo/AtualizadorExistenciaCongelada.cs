using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsForms.MovimientosAlmacen;
using FunGenerales;
using MySql.Data.MySqlClient;
using Conexion = Facturacion.Conexion;

namespace WindowsForms.Catalogo
{
    public class AtualizadorExistenciaCongelada
    {
        //SqlDataReader TB, TD;

        public void actualizarExistenciaCongelada()
        {
            String sql = string.Empty;
            Conexion.SqlServer bd = new Conexion.SqlServer();

            bd.Conectar();
            bd.Begin();

            sql = "delete from articulo_existencia_congelada";
            bd.Command(sql);
            bd.Transaccion(sql);

           
            bd.Commit();
            bd.Cerrar();


            bd.Conectar();
            bd.Begin();

            sql = "insert into articulo_existencia_congelada (id_articulo,id_almacen,total_entradas,total_salidas,existencia_actual,existencia_apartado,existencia_venta,ubicacion,stock_minimo,stock_maximo,existencia_inicial) select id_articulo,id_almacen,total_entradas,total_salidas,existencia_actual,existencia_apartado,existencia_venta,ubicacion,stock_minimo,stock_maximo,existencia_inicial from articulo_existencia";
            bd.Command(sql);
            bd.Transaccion(sql);


            bd.Commit();
            bd.Cerrar();

        }
    }

    //internal class articuloFecha
    //{
    //    public int id_articulo { get; set; }
    //    public DateTime fecha_termino { get; set; }
    //}
}