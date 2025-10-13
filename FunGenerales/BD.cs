using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms.VisualStyles;
using System.Collections;

namespace FunGenerales
{
    public static class BD
    {
		//este es un apreuba chida 1
		//esta es un aprueba chida 2

		//esta es una prueba chida 3
		public static SqlDataReader Tabla(string Consulta, bool Leer = false, bool Suc = false)
		{
			try
			{
				IDbConnection conn = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());

				string CC = Suc ? Variables.CadSuc : Variables.CadCon;
				//SqlConnection Conecta = new SqlConnection(CC);
				SqlConnection Conecta = new SqlConnection(conn.ConnectionString);
				Conecta.Open();
				SqlCommand Comando = new SqlCommand(Consulta, Conecta);
				Comando.CommandTimeout = 0;
				if (Leer)
				{
					SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
					Regis.Read();
					return Regis;
				}
				else
				{
					return Comando.ExecuteReader(CommandBehavior.CloseConnection);
				}
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public static SqlDataReader TblSuc(string Consulta, string Srv, string Base,string PassW, bool Leer = false)
        {
            SqlConnection Conecta;
            if (Srv.Equals("192.168.1.10"))
            {
                Conecta = new SqlConnection("Connection Timeout=120;Password=" + PassW + ";User ID=sa;Persist Security Info=False;Data Source=192.168.1.10;Initial Catalog=" + Base);
            }
            else
            {
                Conecta = new SqlConnection("Connection Timeout=120;Password=" + PassW + ";User ID=sa;Persist Security Info=False;Data Source=" + Srv + ";Initial Catalog=" + Base);
            }
            try
            {
                Conecta.Open();
                SqlCommand Comando = new SqlCommand(Consulta, Conecta);
                Comando.CommandTimeout = 0;
                Variables.Error = false;
                if (Leer)
                {
                    SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
                    Regis.Read();
                    return Regis;
                }
                else
                {
                    return Comando.ExecuteReader(CommandBehavior.CloseConnection);
                }
            }
            catch
            {
                Variables.Error = true;
                return null;
            }
        }

        public static DataTable MostrarDatos(string Criterio = "")
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadSuc);
            DataSet ds = new DataSet();
            if (!Criterio.Equals("")) Criterio = "WHERE " + Criterio;
            SqlCommand cmd = new SqlCommand("select * from ZACVETI " + Criterio + " order by ART", Conecta);
            cmd.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            ad.Fill(ds, "tabla");
            Conecta.Close();
            return ds.Tables["tabla"];
        }

        public static DataTable MDatos(string Criterio = "")
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadSuc);
            DataSet ds = new DataSet();
            string Cadena = "";
            if (Variables.Base.StartsWith("CV"))
            {
                Cadena = "SELECT Proveedor,Articulos.Articulo,Categoria,LEFT(Articulos.Articulo, 2),Subfamilia,CodigoBarras,Nombre,Descripcion,IEPSVenta,IVAVenta,UnidadVenta,UnidadCompra,EXISVER.EXI,P01.Precio*(1+CAST(IEPSVenta AS real)/100)*(1+CAST(IVAVenta AS real)/100),P01.CantidadAutomatico,P02.Precio*(1+CAST(IEPSVenta AS real)/100)*(1+CAST(IVAVenta AS real)/100),P02.CantidadAutomatico,P03.Precio*(1+CAST(IEPSVenta AS real)/100)*(1+CAST(IVAVenta AS real)/100),P03.CantidadAutomatico,FactorVenta,P03.Precio*FactorVenta*(1+CAST(IEPSVenta AS real)/100)*(1+CAST(IVAVenta AS real)/100),P01.FechaUltimaModificacion FROM Articulos INNER JOIN (SELECT Articulo AS ART, SUM(ExistenciaInicialRegular+EntradaRegular-SalidaRegular) AS EXI FROM Existencias GROUP BY Articulo) AS EXISVER ON EXISVER.ART=Articulos.Articulo INNER JOIN PreciosT AS P01 ON P01.Articulo=Articulos.Articulo INNER JOIN PreciosT AS P02 ON P02.Articulo=Articulos.Articulo INNER JOIN PreciosT AS P03 ON P03.Articulo=Articulos.Articulo INNER JOIN Productos ON Productos.Articulo=Articulos.Articulo WHERE  " + Criterio + " order by Articulos.Articulo";
            }
            else
            {
                Cadena = "SELECT Proveedor,Articulo,Linea,Familia,Subfamilia,codigobarras,Nombre,Descripcion,TasaIEPS,TasaIVA,UnidadVenta,UnidadCompra,ExSuperUC+ExMayoreoUC,Precio1=Precio1*(1+TasaIEPS/100)*(1+TasaIVA/100),CantidadAutomatico1,Precio2=Precio2*(1+TasaIEPS/100)*(1+TasaIVA/100),CantidadAutomatico2,Precio3=Precio3*(1+TasaIEPS/100)*(1+TasaIVA/100),CantidadAutomatico3,FactorVenta,Precio3IVAUC,FechaCambio1 FROM ACV_ArticulosInve WHERE " + Criterio + " ORDER BY Articulo";
            }
            SqlCommand cmd = new SqlCommand(Cadena, Conecta);
            cmd.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            ad.Fill(ds, "tabla");
            Conecta.Close();
            return ds.Tables["tabla"];
        }

        public static void Muestra_PDF(string Ruta, bool web = false)
        {
            if (web)
            {
                string Refer = "http://" + Variables.Server + "/" + Ruta + ".pdf";
                Process.Start(Refer);
            }
            else
            {
                string Refer = "\\\\" + Variables.Server + "\\SISTEMA\\";
                if (Ruta.EndsWith(".PDF") | Ruta.EndsWith(".pdf"))
                {
                    Refer += Ruta;
                }
                else
                {
                    Refer += Ruta + ".PDF";
                }
                if (File.Exists(Refer))
                {
                    if (Variables.NivelU != 2)
                    {
                        Process.Start(Refer);
                    }
                    else
                    {
                        try
                        {
                            Process.Start("C:\\Archivos de programa\\Adobe\\Acrobat 6.0\\Acrobat\\Acrobat.exe " + Refer, ProcessWindowStyle.Maximized.ToString());
                        }
                        catch (Exception)
                        {
                            Process.Start(Refer);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No se encontró el archivo " + Refer);
                }
            }
        }

        public static DateTime FServer()
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand("SELECT GETDATE()", Conecta);
            SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
            Regis.Read();
            DateTime Fecha = Regis.GetDateTime(0);
            Regis.Close();
            return Fecha;
        }

        public static void Ejecuta(string Consulta)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta.Replace("E-","0"), Conecta);
            Comando.CommandTimeout = 0;
            Variables.NRA = Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public static void Ejecuta(string Consulta, bool Suc)
        {
            string CC = Suc ? Variables.CadSuc : Variables.CadCon;
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            Comando.CommandTimeout = 0;
            Variables.NRA = Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public static void Ejecuta(string Consulta, ref SqlConnection Conecta)
        {
            SqlCommand Comando = new SqlCommand();
            Comando.Connection = Conecta;
            Comando.CommandText = Consulta;
            Comando.ExecuteNonQuery();
        }

        public static bool Ejecuta(string Consulta, string Srv, string Base, string PassW)
        {
            SqlConnection Conecta = new SqlConnection("Connection Timeout=120;Password=" + PassW + ";User ID=sa;Persist Security Info=False;Data Source=" + Srv + ";Initial Catalog=" + Base);
            try
            {
                Conecta.Open();
                SqlCommand Comando = new SqlCommand(Consulta, Conecta);
                Comando.CommandTimeout = 0;
                Comando.ExecuteNonQuery();
                Conecta.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static Int32 EjecutaR(string Consulta)
        {
            Int32 Res;
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            Res = Comando.ExecuteNonQuery();
            Conecta.Close();
            return Res;
        }

        public static void Envia(string Origen, string Destino, string Mensaje)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand("INSERT INTO Mensajes (Destino,Origen,Estado,Fecha,Mensaje) VALUES ('" + Destino + "','" + Origen + "','N',GETDATE(),'" + Mensaje  + "')", Conecta);
            Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public static void Bitacora(string Evento)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand("INSERT INTO Bitacora VALUES (GETDATE(),'" + FunGenerales.Variables.Usuario + "','" + Evento +  "')", Conecta);
            Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public static string Crea_Ref(string Concepto, Int16 Tipo = 3, string Fecha = "")
        {
            String CR = "";
            SqlDataReader Regis;
            SqlCommand Comando;
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            if (Fecha == "")
            {
                Comando = new SqlCommand("SELECT GETDATE()", Conecta);
                Regis = Comando.ExecuteReader(CommandBehavior.Default);
                Regis.Read();
                CR = Regis.GetDateTime(0).ToString("yyMM").Substring(1, 3);
                Regis.Close();
            }
            else
            {
                CR = Fecha.Substring(1, 3);
            }
            Comando = new SqlCommand("SELECT Letras,Valor FROM Consecutivos WHERE Concepto='" + Concepto + "'", Conecta);
            Regis = Comando.ExecuteReader(CommandBehavior.Default);
            if (Regis.HasRows)
            {
                Regis.Read();
                Int32 Valor = Regis.GetInt32(1);
                if (Tipo == 3)
                {
                    if (Valor == 999)
                    {
                        Valor = 0;
                    }
                    else
                    {
                        Valor += 1;
                    }
                    CR = Regis.GetString(0) + "-" + CR + "-" + Valor.ToString("000");
                }
                else
                {
                    if (Valor == 9999)
                    {
                        Valor = 0;
                    }
                    else
                    {
                        Valor += 1;
                    }
                    CR = Regis.GetString(0) + "-" + CR + "-" + Valor.ToString("0000");
                }
                Regis.Close();
                Comando = new SqlCommand("UPDATE Consecutivos SET Valor='" + Valor.ToString() + "' WHERE Concepto='" + Concepto + "'", Conecta);
                Comando.ExecuteNonQuery();
                Conecta.Close();
            }
            else
            {
                Regis.Close();
                CR = "";
            }
            Conecta.Close();
            return CR;
        }

        public static void Ajusta(string TX, int NC, ref ArrayList TLi)
        {
            TLi.Clear();
            if (string.IsNullOrEmpty(TX))
            {
                TLi.Add("");
            }
            else
            {
                Int16 I = 0;
                while (TX.Length > 0)
                {
                    if (TX.Length < (NC + 1))
                    {
                        TLi.Add(TX.Trim());
                        TX = "";
                        goto Sig;
                    }
                    for (Int16 C = Convert.ToInt16(NC + 1); C >= 1; C += -1)
                    {
                        if (TX.Substring(1 + C, 1) == " ")
                        {
                            TLi.Add((TX.Substring(1, C).Trim()));
                            TX = (TX.Substring(TX.Length - TLi[I].ToString().Length)).Trim();
                            goto Sig;
                        }
                    }
                Sig:
                    I += 1;
                    if (I > 20)
                        break; // TODO: might not be correct. Was : Exit Do
                }
                I = 0;
                if (TLi.Count == 0 & TX.Length > 0)
                {

                    TLi.Add((TX.Substring(1, NC)));
                    TX = (TX.Substring(TX.Length - TLi[I].ToString().Length)).Trim();
                    I += 1;
                    if (TX.Length > 0)
                    {
                        TLi.Add((TX.Substring(1, NC)));
                        TX = (TX.Substring(TX.Length - TLi[I].ToString().Length)).Trim();
                        I += 1;
                        if (TX.Length > 0)
                        {
                            TLi.Add(TX.Substring(1, NC));
                            TX = (TX.Substring(TX.Length - TLi[I].ToString().Length)).Trim();
                            I += 1;
                        }
                    }
                }
            }
        }

        public static void Ajusta(string TX, string TXR, int NC, ref ArrayList TLi, ref ArrayList TLiR)
        {
            Int16 I = 0;
            TLi.Clear();
            TLiR.Clear();
            while (TX.Length > 0)
            {
                if (TX.Length < (NC + 1))
                {
                    TLi.Add(TX.Trim());
                    TX = "";
                    goto Sig;
                }
                for (Int16 C = Convert.ToInt16(NC + 1); C >= 1; C += -1)
                {
                    if (TX.Substring(1 + C, 1) == " ")
                    {
                        TLi.Add(TX.Substring(1, C));
                        TX = (TX.Substring(TX.Length - TLi[I].ToString().Length)).Trim();
                        TLi[I] = (TLi[I]).ToString().Trim();
                        goto Sig;
                    }
                }
            Sig:
                I += 1;
                if (I > 20)
                    break; // TODO: might not be correct. Was : Exit Do
            }
            I = 0;
            while (TXR.Length > 0)
            {
                if (TXR.Length < (NC + 1))
                {
                    TLiR.Add((TXR).Trim());
                    TXR = "";
                    goto SigR;
                }
                for (Int16 C = Convert.ToInt16(NC + 1); C >= 1; C += -1)
                {
                    if (TXR.Substring(1 + C, 1) == " ")
                    {
                        TLiR.Add(TXR.Substring(1, C));
                        TXR = TXR.Substring(TXR.Length - TLiR[I].ToString().Length).Trim();
                        TLiR[I] = (TLiR[I]).ToString().Trim();
                        goto SigR;
                    }
                }
            SigR:
                I += 1;
                if (I > 20)
                    break; // TODO: might not be correct. Was : Exit Do
            }
        }

        public static DataSet Base(string Consulta)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlDataAdapter Adaptador = new SqlDataAdapter(Consulta, Conecta);
            DataSet BS = new DataSet();
            Adaptador.Fill(BS);
            Conecta.Close();
            return BS;
        }

        public static void FCombo(ComboBox cmb, String Consulta, bool Borrar = true, bool Suc=false)
        {
            string CC = Suc ? Variables.CadSuc : Variables.CadCon;
            SqlConnection Conecta = new SqlConnection(CC);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            SqlDataReader TB = Comando.ExecuteReader(CommandBehavior.CloseConnection);
            if (Borrar)
            {
                cmb.Items.Clear();
                if (TB.HasRows) cmb.Items.Add("");
            }
            while (TB.Read())
            {
                cmb.Items.Add(TB.GetValue(0).ToString());
            }
            TB.Close();
            cmb.Text = "";
        }

        public static void FComboB(ComboBox cmb, String Consulta)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            SqlDataAdapter Adaptador = new SqlDataAdapter(Consulta, Conecta);
            DataSet BS = new DataSet();
            Adaptador.Fill(BS);
            cmb.DataSource = BS.Tables[0];
            cmb.DisplayMember = BS.Tables[0].Columns[0].ColumnName;
            cmb.ValueMember = BS.Tables[0].Columns[1].ColumnName;
        }

    }
}
