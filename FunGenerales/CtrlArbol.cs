using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;

namespace FunGenerales
{
    public class CtrlArbol
    {
        TreeView Arbol;
        TreeNode NodoPN0 = null;
        TreeNode NodoPN1 = null;
        TreeNode NodoPN2 = null;
        TreeNode NodoPN3 = null;
        Int32 NActual = -1;
        SqlDataReader TB;

        public CtrlArbol(TreeView Arbol)
        {
            this.Arbol = Arbol;
        }

        public void Pon_Nodos(Int16 Accion)
        {
            if (Accion == 0)
            {
                Arbol.Nodes.Clear();
            }
            else
            {
                AddNodo(Arbol, "C", -1);
            }
        }

        public void Pon_Nodos(String Pendiente, String Consulta, Int16 Tipo)
        {
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            TB = Comando.ExecuteReader(CommandBehavior.CloseConnection);
            TB.Read();
            if (TB.HasRows)
            {
                AddNodo(Arbol, Pendiente,0);
                String Grupo = TB.GetString(0);
                AddNodo(Arbol, Grupo, 1, 0, 0, false, Grupo);
                do
                {
                    if (Grupo != TB.GetString(0))
                    {
                        Grupo = TB.GetString(0);
                        AddNodo(Arbol, Grupo, 1, 0, 0, false, Grupo);
                    }
                    switch (Tipo)
                    {
                        case 0:
                            AddNodo(Arbol, TB.GetString(1) + "  " + TB.GetString(2), 2, 0, 1, false, TB.GetString(1));
                            break;
                        case 1:
                            AddNodo(Arbol, TB.GetString(2) + "  " + TB.GetString(3), 2, 0, 1, false, TB.GetString(1), 0, TB.GetString(2));
                            break;
                    }
                } while (TB.Read());
            }
            TB.Close();
        }

        public void Pon_Nodos()
        {
            Variables.Mensajes = 0;
            SqlConnection Conecta = new SqlConnection(Variables.CadCon);
            Conecta.Open();
            SqlCommand Comando = new SqlCommand("SELECT Numero,Origen,Fecha FROM Mensajes WHERE Estado='N' AND Destino='" + Variables.Usuario + "' ORDER BY Origen,Fecha", Conecta);
            TB = Comando.ExecuteReader(CommandBehavior.CloseConnection);
            TB.Read();
            if (TB.HasRows)
            {
                String Grupo = TB.GetString(1);
                AddNodo(Arbol, Grupo, 0);
                do
                {
                    if (Grupo != TB.GetString(1))
                    {
                        Grupo = TB.GetString(1);
                        AddNodo(Arbol, Grupo, 0);
                    }
                    AddNodo(Arbol, TB.GetDateTime(2).ToString("dd-MMM-yyyy  HH:mm"), 1, 0, 1, false, TB.GetInt32(0).ToString(), 0);
                    Variables.Mensajes += 1;
                } while (TB.Read());
            }
            TB.Close();
        }

        public void AddNodo(TreeView Arbol, String Tx, Int32 Nivel, Int16 Ico0 = 0, Int16 Ico1 = 1, Boolean Marcado = false, String Nombre = "", Int16 Color = 0, String Tag = "")
        {
            switch (NActual)
            {
                case 0:
                    switch (Nivel)
                    {
                        case -1:
                            Arbol.Nodes.Add(NodoPN0);
                            break;
                        case 0:
                            Arbol.Nodes.Add(NodoPN0);
                            NodoPN0 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN0, Nombre, Marcado, 0, Color, Tag);
                            break;
                        case 1:
                            NodoPN1 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN1, Nombre, Marcado, 1, Color, Tag);
                            break;
                        default:
                            MessageBox.Show("Error en secuencia");
                            break;
                    }
                    break;
                case 1:
                    switch (Nivel)
                    {
                        case -1:
                            NodoPN0.Nodes.Add(NodoPN1);
                            Arbol.Nodes.Add(NodoPN0);
                            break;
                        case 0:
                            NodoPN0.Nodes.Add(NodoPN1);
                            Arbol.Nodes.Add(NodoPN0);
                            NodoPN0 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN0, Nombre, Marcado, 0, Color, Tag);
                            break;
                        case 1:
                            NodoPN0.Nodes.Add(NodoPN1);
                            NodoPN1 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN1, Nombre, Marcado, 1, Color, Tag);
                            break;
                        case 2:
                            NodoPN2 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN2,Nombre, Marcado, 2, Color, Tag);
                            break;
                        case 3:
                            NodoPN3 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN3, Nombre, Marcado, 3, Color, Tag);
                            break;
                    }
                    break;
                case 2:
                    switch (Nivel)
                    {
                        case -1:
                            NodoPN1.Nodes.Add(NodoPN2);
                            NodoPN0.Nodes.Add(NodoPN1);
                            Arbol.Nodes.Add(NodoPN0);
                            break;
                        case 0:
                            NodoPN1.Nodes.Add(NodoPN2);
                            NodoPN0.Nodes.Add(NodoPN1);
                            Arbol.Nodes.Add(NodoPN0);
                            NodoPN0 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN0, Nombre, Marcado, 0, Color, Tag);
                            break;
                        case 1:
                            NodoPN1.Nodes.Add(NodoPN2);
                            NodoPN0.Nodes.Add(NodoPN1);
                            NodoPN1 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN1, Nombre, Marcado, 1, Color, Tag);
                            break;
                        case 2:
                            NodoPN1.Nodes.Add(NodoPN2);
                            NodoPN2 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN2, Nombre, Marcado, 2, Color, Tag);
                            break;

                        case 3:
                            NodoPN1.Nodes.Add(NodoPN2);
                            NodoPN3 = new TreeNode(Tx, Ico0, Ico1);
                            Prop_Nodo(NodoPN2, Nombre, Marcado, 2, Color, Tag);
                            break;
                    }
                    break;
                default:
                    NodoPN0 = new TreeNode(Tx, Ico0, Ico1);
                    Prop_Nodo(NodoPN0, Nombre, Marcado, 0, Color, Tag);
                    break;
            }
            NActual = Nivel;
            //if (Nivel == -1)
            //{
            //    if (Tx == "")
            //    {
            //        Arbol.ExpandAll();
            //    }
            //    else
            //    {
            //        Arbol.CollapseAll();
            //    }
            //}
        }

        private void Prop_Nodo(TreeNode Nodo, String Nombre, Boolean Marcado, Int16 Nivel, Int16 Colores, String Tag)
        {
            Nodo.Name = Nombre;
            Nodo.Tag = Tag;
            if (Marcado) Nodo.ForeColor = Color.Blue;
            switch (Nivel)
            {
                case 0:
                    Nodo.ForeColor = Color.Black;
                    break;
                case 1:
                    Nodo.ForeColor = Color.DodgerBlue;
                    break;
                case 2:
                    Nodo.ForeColor = Color.Blue;
                    break;
                case 3:
                    Nodo.ForeColor = Color.Red;
                    break;
            }
            if (Colores > 0)
            {
                Nodo.ForeColor = Color.White;
                switch (Colores)
                {
                    case 1:
                        Nodo.BackColor = Color.Green;
                        break;
                    case 2:
                        Nodo.BackColor = Color.Gray;
                        break;
                    case 3:
                        Nodo.BackColor = Color.Red;
                        break;
                    case 4:
                        Nodo.BackColor = Color.Black;
                        Nodo.ForeColor = Color.Yellow;
                        break;
                }
            }
        }
    }
}
