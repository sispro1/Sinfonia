using Core.Auxiliares;
using Core.Interfaces.Catalogo;
using Core.Interfaces.Logger;
using Core.Modelos;
using Repositorio.Extensions.DatabaseExtensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Core.Modelos.AWS;

namespace Repositorio.AWS
{
    public class DAOAws
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();


		public Result<List<FamiliaAdd>> GetFamiliasParaAws(string claves)
		{
			try
			{
				List<FamiliaAdd> listaFamilias = new List<FamiliaAdd>();

				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
				{

					using (IDataReader reader = conn.ExecuteProcedureReader("spGetFamiliasInexistentesEnAws", new DbParameterDefinition(DbType.String, "@strClaves", claves)))
					{
						while (reader.Read())
						{
							var familia = new FamiliaAdd();
							familia.Clave = reader.GetString(reader.GetOrdinal("clave"));
							familia.Descripcion	 = reader.GetString(reader.GetOrdinal("descripcion"));
							listaFamilias.Add(familia);
						}
						return new Result<List<FamiliaAdd>>(listaFamilias, null);
					}
				}
			}
			catch (Exception e)
			{
				iLogger.LogException("Error al obtener familias para agregar a AWS", e);
				return new Result<List<FamiliaAdd>>(null, new Error(Errores.SIN_RESULTADOS, claves, new Error(e.Message, claves)));
			}
		}

		public Result<List<LineaAdd>> GetLineasParaAws(string claves)
		{
			try
			{
				List<LineaAdd> listaLineas = new List<LineaAdd>();

				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
				{

					using (IDataReader reader = conn.ExecuteProcedureReader("spGetLineasInexistentesEnAws", new DbParameterDefinition(DbType.String, "@strClaves", claves)))
					{
						while (reader.Read())
						{
							var linea = new LineaAdd();
							linea.Clave = reader.GetString(reader.GetOrdinal("clave"));
							linea.Descripcion = reader.GetString(reader.GetOrdinal("descripcion"));
							listaLineas.Add(linea);
						}
						return new Result<List<LineaAdd>>(listaLineas, null);
					}
				}
			}
			catch (Exception e)
			{
				iLogger.LogException("Error al obtener familias para agregar a AWS", e);
				return new Result<List<LineaAdd>>(null, new Error(Errores.SIN_RESULTADOS, claves, new Error(e.Message, claves)));
			}
		}


		public Result<List<ArticuloAdd>> GetArticulosParaAws(string claves)
        {
            try
            {
				List<ArticuloAdd> listaProductos = new List<ArticuloAdd>();

				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
                {

                    using(IDataReader reader = conn.ExecuteProcedureReader("spGetArticulosInexistentesEnAws", new DbParameterDefinition(DbType.String, "@strClaves", claves)))
                    {
						while (reader.Read())
						{
							var producto = new ArticuloAdd();
							producto.CodigoAcv = reader.GetString(reader.GetOrdinal("clave"));
							producto.CodigoPz = reader.IsDBNull(reader.GetOrdinal("codigo_barras1"))? null : reader.GetString(reader.GetOrdinal("codigo_barras1"));
							producto.CodigoCj = reader.IsDBNull(reader.GetOrdinal("codigo_barras2"))? null : reader.GetString(reader.GetOrdinal("codigo_barras2"));
							producto.DescripcionSuper = reader.GetString(reader.GetOrdinal("desc_super"));
							producto.DescripcionMayoreo = reader.GetString(reader.GetOrdinal("desc_mayoreo"));
							producto.UnidadCompra = reader.GetString(reader.GetOrdinal("UnidadCompra"));
							producto.RelacionVenta = reader.GetDecimal(reader.GetOrdinal("RelacionVenta"));
							producto.UnidadVenta = reader.GetString(reader.GetOrdinal("UnidadVenta"));
							producto.Familia = reader.GetString(reader.GetOrdinal("familia"));
							producto.Linea = reader.GetString(reader.GetOrdinal("linea"));
							producto.Estatus = reader.GetInt32(reader.GetOrdinal("estatus"));
							listaProductos.Add(producto);
						}
						return new Result<List<ArticuloAdd>>(listaProductos, null);
                    }
                }
            }
            catch (Exception e)
            {
                iLogger.LogException("Error al obtener articulos para agregar a AWS", e);
                return new Result<List<ArticuloAdd>>(null, new Error(Errores.SIN_RESULTADOS, claves, new Error(e.Message, claves)));
            }
        }
		

		public Result<List<ArticuloEquivalenteAdd>> GetArticulosEquivalenteParaAws(string claves, long sucursal)
		{
			try
			{
				List<ArticuloEquivalenteAdd> listaProductos = new List<ArticuloEquivalenteAdd>();

				using (IDbConnection conn = DatabaseExtensions.GetDefaultDbConnectionFromConfig())
				{

					using (IDataReader reader = conn.ExecuteProcedureReader("spGetArticulosEquivalentesInexistentesEnAws", new DbParameterDefinition(DbType.String, "@strClaves", claves)))
					{
						while (reader.Read())
						{
							var producto = new ArticuloEquivalenteAdd();
							producto.CodigoAcv = reader.GetString(reader.GetOrdinal("clave"));
							producto.Codigo = reader.GetString(reader.GetOrdinal("codigo_barras"));
							producto.Estatus = reader.GetInt32(reader.GetOrdinal("activo"));
							producto.Sucursal = sucursal;
							listaProductos.Add(producto);
						}
						return new Result<List<ArticuloEquivalenteAdd>>(listaProductos, null);
					}
				}
			}
			catch (Exception e)
			{
				iLogger.LogException("Error al obtener articulos equi. para agregar a AWS", e);
				return new Result<List<ArticuloEquivalenteAdd>>(null, new Error(Errores.SIN_RESULTADOS, claves, new Error(e.Message, claves)));
			}
		}

	}
}
