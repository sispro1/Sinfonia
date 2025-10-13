using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Modelos;
using System.Data.SqlClient;
using FunGenerales;

using Core.Interfaces.Repositorio;
using Repositorio.Repositorio;

namespace WindowsForms.Auditoria
{
    public partial class EstadisticasGenerales : Form
    {
        public IFamilia iFamilias;
        int idSuc = 0;
        String nombreSuc = "";
        private string IDAuditoria = "";
        private string fam = "";
        SqlDataReader TB;

        String fechaDia = "";
        String fechaInicio = "";
        String pro1;
        String subIDLiena = "";

      

        List<string> ListAuditorias;
        List<string> ListAuditoriasBienAllenar;
        List<string> ListLineasFamilias;

        List<string> ListLineas;
        List<string> ListFamilias;

        DateTime fechaInicioAudi;
        DateTime horaFin;
       // DateTime tiempoConteo;

        TimeSpan tiempo=TimeSpan.Zero;

        TimeSpan tiempoReva1 = TimeSpan.Zero;



        String Claves = "";

        String ClavesAudi = "";

        int existenAudi =0 ;

        public EstadisticasGenerales(string IDAuditoria)
        {
            InitializeComponent();

            try
            {
                this.CenterToScreen();

                dgrEstadisticaGeneral.Rows.Clear();


                TB = BD.Tabla("select * from auditoria where id_auditoria=" + IDAuditoria + " ");

                while (TB.Read())
                {
                    fechaDia = Convert.ToString(TB.GetValue(2));
                    fechaInicio=Convert.ToString(TB.GetValue(5));

                }
                TB.Close();

                DateTime date = Convert.ToDateTime(fechaInicio);
                String ffechaAudi=date.ToString("dd-MM-yyyy");


                    idSuc = Sesion.usuario.idSucursal;
                    nombreSuc = Sesion.usuario.sucursal;

                    idSucc.Text = idSuc.ToString() + " - " + nombreSuc.ToString();

                    this.IDAuditoria = IDAuditoria;

                    int auxili = 0;
           
                    //auxili = fechaDia.IndexOf('_');
                    auxili = fechaDia.LastIndexOf('_');

                    subIDLiena = fechaDia.Substring(auxili+1,11 );
                    diaAudi.Text = subIDLiena;


                List<string> ListAuditorias = new List<string>();
                List<string> ListAuditoriasBienAllenar = new List<string>();
                List<string> ListLineasFamilias = new List<string>();



                List<string> ListLineas = new List<string>();
                List<string> ListFamilias = new List<string>();


                TB = BD.Tabla("select cast(fecha_inicio as date) as 'fecha_Inicio',id_auditoria,nombre,familias,almacenes from auditoria where cast(fecha_inicio as date)= cast('"+ ffechaAudi + "' as date) ");

                while (TB.Read())
                {
                    ListAuditorias.Add(Convert.ToString(TB.GetValue(2)));
                    

                }
                TB.Close();

                

                foreach (string audiConJ in ListAuditorias)
                {
                    if (audiConJ.StartsWith("J")) {

                        ListAuditoriasBienAllenar.Add(audiConJ);

                        Claves += "'"+audiConJ + "'" + ",";

                    }

                }


                TB = BD.Tabla("select count(nombre_Auditoria) from auditoria_Estadisticas where nombre_Auditoria in (" + Claves.Trim(',') + ") ");

                while (TB.Read()) {
                    existenAudi = Convert.ToInt32(TB.GetValue(0));

                }
                TB.Close();


                if (existenAudi == 0)
                {


                    List<Auditorias> ListAuditoriasFamLine = new List<Auditorias>();

                    //TB = BD.Tabla("select nombre,RIGHT('0'+ LTRIM(RIGHT(CONVERT(varchar, fecha_inicio, 100),8)),8) as 'Inicio_Auditoria',familias from auditoria where nombre in (" + Claves.Trim(',') + ") ");

                    TB = BD.Tabla("select nombre,fecha_inicio,  familias from auditoria where nombre in (" + Claves.Trim(',') + ") ");

                    while (TB.Read())
                    {
                        Auditorias auditorias = new Auditorias();

                        auditorias.Nombre = TB.GetValue(0).ToString();
                        auditorias.InicioAudi = Convert.ToDateTime(TB.GetValue(1));

                        auditorias.LineasFamilias = TB.GetValue(2).ToString();

                        ListAuditoriasFamLine.Add(auditorias);


                        // dgrEstadisticaGeneral.Rows.Add(TB.GetValue(0), "","",TB.GetValue(1));
                        // ListLineasFamilias.Add(Convert.ToString( TB.GetValue(2)));
                    }
                    TB.Close();

                    List<Auditorias> LstAuditoriasIndividuales = new List<Auditorias>();

                    foreach (Auditorias item in ListAuditoriasFamLine)
                    {



                        string lineasFamilias = item.LineasFamilias;


                        if (lineasFamilias.Contains(','))
                        {

                            //Si contiene mas de una linea-familia lo recorre

                            //Auditorias auditorias = new Auditorias();

                            //auditorias.Nombre = item.Nombre;
                            //auditorias.InicioAudi = item.InicioAudi;


                            string[] lineas = lineasFamilias.Split(',');

                            foreach (string str in lineas)
                            {

                                string[] familias = str.Split('-');
                                string Linea = familias[0];
                                string familia = familias[1];

                                Auditorias auditorias = new Auditorias();
                                auditorias.Nombre = item.Nombre;
                                auditorias.InicioAudi = item.InicioAudi;
                                auditorias.Linea = Linea;
                                auditorias.Familia = familia;

                                LstAuditoriasIndividuales.Add(auditorias);
                            }
                        }

                        else
                        {
                            //si solo contiene una linea-familia

                            string[] familias = lineasFamilias.Split('-');
                            string Linea = familias[0];
                            string familia = familias[1];


                            if (familia.Contains("00"))
                            {
                                familia = "";
                            }

                            Auditorias auditorias = new Auditorias();
                            auditorias.Nombre = item.Nombre;
                            auditorias.InicioAudi = item.InicioAudi;
                            auditorias.Linea = Linea;
                            auditorias.Familia = familia;

                            LstAuditoriasIndividuales.Add(auditorias);


                        }

                    }

                    IFamilia iFam = new DAOFamilia();

                    Result<List<Familia>> res = iFam.consultarCatalogoCompleto();

                    List<Familia> lstFamilia = new List<Familia>();
                    if (res.isSuccess())
                    {
                        lstFamilia = res.getResult();
                    }

                    ILineaNegocioABC iLin = new DAOLineaNegocio();

                    Result<List<LineaNegocio>> res2 = iLin.consultarCatalogoCompleto();
                    List<LineaNegocio> lineaNegocios = new List<LineaNegocio>();
                    if (res2.isSuccess())
                    {
                        lineaNegocios = res2.getResult();
                    }

                    foreach (Auditorias item in LstAuditoriasIndividuales)
                    {
                        if (item.Linea != "0")
                        {
                            item.Linea = item.Linea + "-" + (from lin in lineaNegocios
                                                             where lin.Clave == item.Linea
                                                             select lin.Descripcion).FirstOrDefault();
                        }
                        else
                        {
                            item.Linea = "";
                        }

                        if (item.Familia != "0")
                        {

                            item.Familia = item.Familia + "-" + (from lin in lstFamilia
                                                                 where lin.Clave == item.Familia
                                                                 select lin.Descripcion).FirstOrDefault();
                        }
                        else{
                            item.Familia = "";
                        }


                        dgrEstadisticaGeneral.Rows.Add(item.Nombre, item.Linea, item.Familia, item.InicioAudi);


                        // DateTime fechaConvertido = Convert.ToDateTime(item.InicioAudi);


                        BD.Ejecuta("INSERT INTO auditoria_Estadisticas " +
                            "(nombre_Auditoria,lineas,familias,fecha_inicio,fecha_fin,tiempo_conteo,termino_revalidacion,tiempo_revalidacion,num_auditories) " +
                            "VALUES ('" + item.Nombre + "', '" + item.Linea + "', '" + item.Familia + "', '" + item.InicioAudi.ToString("dd/MM/yyyy HH:mm:ss") + "' ,null,null,null,null,null  )"); ; ; ;



                    }


                }
                else {

                    List<Existen>listexisten = new List<Existen>();

                    TB = BD.Tabla("select * from auditoria_Estadisticas where nombre_Auditoria in (" + Claves.Trim(',') + ") ");

                    while (TB.Read())
                    {
                        Existen existen = new Existen();

                        existen.NombreAuditoria = Convert.ToString(TB.GetValue(1));

                        existen.LineasExisten = Convert.ToString(TB.GetValue(2));

                        existen.FamiliasExisten = Convert.ToString(TB.GetValue(3));

                        existen.FechaInicioExisten = Convert.ToDateTime(TB.GetValue(4));


                        string FechaFIN = "";
                        try
                        {
                            existen.FechaFinExiste = Convert.ToDateTime(TB.GetValue(5));
                            FechaFIN = existen.FechaFinExiste.ToString();
                        }
                        catch
                        {
                            FechaFIN = "";
                        }


                        existen.TiempoConteo = Convert.ToString(TB.GetValue(6));

                        string FechaAplicando = "";
                        try
                        {
                            existen.TerminoRevalidacion = Convert.ToDateTime(TB.GetValue(7));
                            FechaAplicando = existen.TerminoRevalidacion.ToString();
                        }
                        catch
                        {
                            FechaAplicando = "";
                        }
                        

                        existen.TiempoRevalidacion = Convert.ToString(TB.GetValue(8));


                        if (existen.TerminoRevalidacion.ToString() != "")
                        {

                          
                        }
                        else {

                            existen.TiempoRevalidacion = Convert.ToString(TB.GetValue(8));

                        }
                        
                        string aa = "";

                        // if (existen.FechaFinExiste != null && existen.TerminoRevalidacion != null)

                        if (FechaFIN!="" && FechaAplicando!="")
                        {

                            //TimeSpan a = existen.TerminoRevalidacion - existen.FechaFinExiste;

                            TimeSpan a = TimeSpan.Zero;

                             a = existen.TerminoRevalidacion - existen.FechaFinExiste;


                            double minutos = a.TotalMinutes;


                             aa = DevolverTiempo(Convert.ToInt32(minutos));
                        }
                       

                        existen.Auditores = Convert.ToString(TB.GetValue(9));



                        existen.termino = existen.FechaFinExiste.ToString() == "" ? false : true;

                        listexisten.Add(existen);

                        dgrEstadisticaGeneral.Rows.Add(existen.NombreAuditoria, existen.LineasExisten, existen.FamiliasExisten, existen.FechaInicioExisten, existen.termino,FechaFIN, existen.TiempoConteo, FechaAplicando, aa, existen.Auditores);

                    }
                    TB.Close();



                    //foreach (Existen existen in listexisten)
                    //{
                       
                    //}

                }

                TB.Close();

            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo generar la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void dgrEstadisticaGeneral_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int row = e.RowIndex;
            //if(e.ColumnIndex == 4)
            //{
            //    DateTimePicker dateTimePicker = new DateTimePicker();
            //    dgrEstadisticaGeneral.Controls.Add(dateTimePicker);
            //    dateTimePicker.Format = DateTimePickerFormat.Time;
            //    Rectangle rect = dgrEstadisticaGeneral.GetCellDisplayRectangle(e.ColumnIndex,e.RowIndex,true);
            //    dateTimePicker.Size=new Size(rect.Width, rect.Height);

            //    dateTimePicker.Location=new Point(rect.X, rect.Y);
            //}
        }

        private void dgrEstadisticaGeneral_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {   
            if (e.ColumnIndex ==4) {

                if (dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value!=null )
                {
                    if (dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value.ToString() != "")
                    {
                        dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value = "";

                        dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[6].Value = "";


                    }
                    else
                    {
                        dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value = DateTime.Now.ToString();
                        tiempo = Convert.ToDateTime(dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value) - Convert.ToDateTime(dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[3].Value);

                        double minutos = tiempo.TotalMinutes;




                        string Tiempo = DevolverTiempo(Convert.ToInt32(minutos));
                        dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[6].Value = Tiempo;


                        // BD.Ejecuta("UPDATE auditoria SET fecha_inicio=GETDATE(),id_auditoria_estatus='2' WHERE id_auditoria='" + IDAuditoria + "'");


                    }
                }
                
                else
                {
                    dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value = DateTime.Now.ToString();

                    tiempo = Convert.ToDateTime(dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[5].Value) - Convert.ToDateTime(dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[3].Value);


                    double minutos = tiempo.TotalMinutes;




                    string Tiempo = DevolverTiempo(Convert.ToInt32(minutos));

                    dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[6].Value = Tiempo;






                }

               string a = dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[4].GetType().ToString();

                DataGridViewCheckBoxCell A = (DataGridViewCheckBoxCell)dgrEstadisticaGeneral.Rows[e.RowIndex].Cells[4];

               // string b=A.Value.ToString();

                //string datetime = DateTime.Now.ToString("hh:mm tt");

                //dgrEstadisticaGeneral.Rows.Add(datetime.ToString());

            }
        }

        private string DevolverTiempo(int minutos)
        {
            string tiempo = "";




            int Horas = minutos / 60;

            int restante = minutos - (Horas * 60);


            if(Horas > 0)
            {
                tiempo += Horas + " Horas ";

                if(restante > 0)
                {
                    tiempo += "y "+restante+" Minutos";
                }
            }
            else
            {
                if (restante > 0)
                {
                    tiempo +=restante + " Minutos";
                }
            }





            return tiempo;
        }

        private void btnGuardarEstadisticas_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in dgrEstadisticaGeneral.Rows)
            {
                
                Existen existen = new Existen();

                existen.NombreAuditoria =Convert.ToString( dr.Cells[0].Value);

                existen.LineasExisten = Convert.ToString(dr.Cells[1].Value);

                existen.FamiliasExisten = Convert.ToString(dr.Cells[2].Value);

                existen.FechaInicioExisten = Convert.ToDateTime(dr.Cells[3].Value);

                existen.TiempoConteo = Convert.ToString(dr.Cells[6].Value);

                existen.Auditores = Convert.ToString(dr.Cells[9].Value);

                existen.TiempoRevalidacion = Convert.ToString(dr.Cells[8].Value);

                try
                {
                    existen.FechaFinExiste = Convert.ToDateTime(dr.Cells[5].Value);

                    BD.Ejecuta(" UPDATE auditoria_Estadisticas SET  fecha_fin = '" + existen.FechaFinExiste.ToString("dd/MM/yyyy HH:mm:ss") + "' , tiempo_conteo  = '" + existen.TiempoConteo + "' , tiempo_revalidacion= '" + existen.TiempoRevalidacion + "' ,num_auditories = '" + existen.Auditores + "'  " +
                        "WHERE nombre_Auditoria='" + existen.NombreAuditoria + "' and lineas = '" + existen.LineasExisten + "' and familias = '" + existen.FamiliasExisten + "' ");
                }
                catch (Exception ex)
                {

                }


                try
                {
                    

                    existen.TerminoRevalidacion = Convert.ToDateTime(dr.Cells[7].Value);

                    BD.Ejecuta(" UPDATE auditoria_Estadisticas SET  tiempo_conteo  = '" + existen.TiempoConteo + "', termino_revalidacion = '" + existen.TerminoRevalidacion.ToString("dd/MM/yyyy HH:mm:ss") + "' , tiempo_revalidacion= '" + existen.TiempoRevalidacion + "' ,num_auditories = '" + existen.Auditores + "'  " +
                   "WHERE nombre_Auditoria='" + existen.NombreAuditoria + "' and lineas = '" + existen.LineasExisten + "' and familias = '" + existen.FamiliasExisten + "' ");


                }
                catch
                {

                }
                try
                {

                    BD.Ejecuta(" UPDATE auditoria_Estadisticas SET  fecha_fin = '" + existen.FechaFinExiste.ToString("dd/MM/yyyy HH:mm:ss") + "' , tiempo_conteo  = '" + existen.TiempoConteo + "', termino_revalidacion = '" + existen.TerminoRevalidacion.ToString("dd/MM/yyyy HH:mm:ss") + "' , tiempo_revalidacion= '" + existen.TiempoRevalidacion + "' ,num_auditories = '" + existen.Auditores + "'  " +
                        "WHERE nombre_Auditoria='" + existen.NombreAuditoria + "' and lineas = '" + existen.LineasExisten + "' and familias = '" + existen.FamiliasExisten + "' ");

                }
                catch (Exception ex)
                {

                }
                //existen.termino = existen.FechaFinExiste == "" ? false : true;



            }

            MessageBox.Show("Guardado con exito", "Guardar Información");


        }
    }


    public class Auditorias {
        public String Nombre { get; set; }
        public DateTime InicioAudi { get; set; }
        public String LineasFamilias { get; set; }

        public String Linea { get; set; }
        public String Familia { get; set; }
    }


    public class Existen
    {
        public String NombreAuditoria { get; set; }
        public String LineasExisten { get; set; }
        public String FamiliasExisten { get; set; }
        public DateTime FechaInicioExisten { get; set; }
        public DateTime FechaFinExiste { get; set; }
        public String TiempoConteo { get; set; }
        public DateTime TerminoRevalidacion { get; set; }
        public String TiempoRevalidacion { get; set; }
        public String Auditores { get; set; }
        public bool termino { get; set; }
    }



}
