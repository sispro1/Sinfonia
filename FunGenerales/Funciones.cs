using System;
//using Microsoft.Office.Interop.Outlook;
//using Outlook = Microsoft.Office.Interop.Outlook;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FunGenerales
{
    public static class Funciones
    {
        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNumeric(string valor)
        {
			double result;
			return double.TryParse(valor, out result);
        }

        public static DateTime CFecPag(DateTime Fecha, double Plazo)
        {
            if (Plazo == 0)
            {
                Fecha = Fecha.AddDays(1);
            }
            else
            {
                Fecha = Fecha.AddDays(Plazo);
            }
            switch ((Int16)Fecha.DayOfWeek)
            {
                case 6:
                    Fecha = Fecha.AddDays(2);
                    break;
                case 0:
                    Fecha = Fecha.AddDays(1);
                    break;
            }
            return Fecha;
        }

        public static void Asto(string Cta, string Concepto, double Importe, System.IO.StreamWriter Poliza, string Tipo="C")
        {
            Poliza.WriteLine(Cta);
            Poliza.WriteLine(Concepto);
            if (Tipo.Equals("A")) Poliza.WriteLine("");
            Poliza.WriteLine(Importe.ToString("#0.00"));
        }

        //public static Int32 AstoXLS(string Cta, string Concepto, double Importe, Microsoft.Office.Interop.Excel.Workbook Libro, Int32 Ra, string Tipo = "C")
        //{
        //    Libro.Sheets[1].Cells[Ra, 2] = Cta;
        //    Libro.Sheets[1].Cells[Ra, 3] = "0";
        //    Libro.Sheets[1].Cells[Ra, 4] = Concepto;
        //    Libro.Sheets[1].Cells[Ra, 5] = "1";
        //    if (Tipo.Equals("A"))
        //    {
        //        Libro.Sheets[1].Cells[Ra, 7] = Importe.ToString();
        //    }
        //    else
        //    {
        //        Libro.Sheets[1].Cells[Ra, 6] = Importe.ToString();
        //    }
        //    return Ra + 1;
        //}

        public static void PolizaCompras(DateTime FI)
        {
            string cCtaSuc;
            string cConcep;
            string cNomPro;
            string cCVEPRO;
            string cCtaPro;
            string cCtaLin;
            double nImport;
            double nIVA;
            double nDesc;
            double nBase00;
            double nBase08;
            double nBase160;
            double nBase163;
            double nIEPS8;
            double nIEPS163;
            string cCta;
            string cConcepto;
            string cConcepto2;
            DateTime Fecha;
            string Año;
            string Mes;
            string FOLFIS;
            DirectoryInfo oDirectorio;
            ArrayList SinFF = new ArrayList();
            ArrayList SinXML = new ArrayList();
            ArrayList ConXML = new ArrayList();
            SqlDataReader TM;
            SqlDataReader TF;
            SqlDataReader TS = BD.Tabla("SELECT KS_CVESUC,KS_NOMSUC,KS_CTASUC,KS_PREFIJ FROM KSUCURSALES WHERE KS_FEBAJA IS NULL");
            while (TS.Read())
            {
                cCtaSuc = "0"+TS["KS_CTASUC"].ToString();
                cConcep = TS["KS_NOMSUC"].ToString() + " " + FI.ToString("dd/MM/yy");
                TM = BD.Tabla("SELECT MC_CLAVEP,MC_LINPRO,MC_IMPORT=ISNULL(MC_IMPORT,0),MC_IMPIVA=ISNULL(MC_IMPIVA,0),MC_BACERO=ISNULL(MC_BACERO,0),MC_BASE16=ISNULL(MC_BASE16,0),MC_BAIEPS=ISNULL(MC_BAIEPS,0),MC_IVAIEP=ISNULL(MC_IVAIEP,0),MC_IMIEPS=ISNULL(MC_IMIEPS,0),MC_BAS163=ISNULL(MC_BAS163,0),MC_TIPDOC,MC_NUMFAC,MC_IMPDES,MC_CVESUC,MC_NUMREC,MC_NREFER,KP_NOMPRO,KP_CVEPRO,KP_CTACOI,MC_RFCPRO=ISNULL(MC_RFCPRO,''),MC_FOLFIS=UPPER(ISNULL(MC_FOLFIS,'')),MC_FECREC,MC_IDCOMP FROM MCOMPRAS,KPROVEEDORES WHERE MC_FECREC='" + FI.ToString("dd/MM/yyyy") + "' AND MC_CVESUC='" + TS["KS_CVESUC"].ToString() + "' AND (MC_TIPDOC='C' OR MC_TIPDOC='d') AND MC_CLAVEP=KP_CLAVEP ORDER BY MC_NUMREC");
                if (TM.HasRows)
                {
                    using (System.IO.StreamWriter Poliza = new System.IO.StreamWriter(@"\\192.168.1.12\DATOS\CONTAB\POLIZAS\CP\P" + TS["KS_CVESUC"].ToString() + "_" + FI.ToString("ddMMyy") + ".POL"))
                    {
                        Poliza.WriteLine("Cp");
                        Poliza.WriteLine(FI.ToString("dd"));
                        Poliza.WriteLine(cConcep);
                        Poliza.WriteLine();
                        while (TM.Read())
                        {
                            if (TM["MC_FOLFIS"].ToString().Equals(""))
                            {
                                SinFF.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                            }
                            else
                            {
                                FOLFIS = TM["MC_FOLFIS"].ToString().ToUpper();
                                string Carpeta = "P" + TM["MC_CVESUC"].ToString() + "_" + FI.ToString("ddMMyyyy");
                                if (!Directory.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta))
                                {
                                    oDirectorio = new DirectoryInfo(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta);
                                    oDirectorio.Create();
                                }
                                Fecha = Convert.ToDateTime(TM["MC_FECREC"]);
                                Año = Fecha.Year.ToString();
                                Mes = Fecha.Month.ToString("00");
                                if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
                                {
                                    ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                                    if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
                                    {
                                        File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
                                    }
                                    else
                                    {
                                        File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
                                    }
                                }
                                else
                                {
                                    Fecha = Fecha.AddMonths(-1);
                                    Año = Fecha.Year.ToString();
                                    Mes = Fecha.Month.ToString("00");
                                    if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
                                    {
                                        ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                                        if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
                                        {
                                            File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
                                        }
                                        else
                                        {
                                            File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
                                        }
                                    }
                                    else
                                    {
                                        Fecha = Fecha.AddMonths(1);
                                        Año = Fecha.Year.ToString();
                                        Mes = Fecha.Month.ToString("00");
                                        if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
                                        {
                                            ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                                            if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
                                            {
                                                File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
                                            }
                                            else
                                            {
                                                File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
                                            }
                                        }
                                        else 
                                        {
                                            if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
                                            {
                                                ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                                            }
                                            else
                                            {
                                                SinXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
                                            }
                                        }
                                    }
                                }
                            }
                            cNomPro = TM["KP_NOMPRO"].ToString();
                            cCVEPRO = TM["KP_CVEPRO"].ToString();
                            cCtaPro = CtaPro(TM["KP_CTACOI"].ToString());
                            cCtaLin = CtaLin(TM["MC_LINPRO"].ToString());
                            cCta = cCtaLin + "-" + cCtaSuc + "-0000";
                            cConcepto = cCVEPRO + " F." + TM["MC_NUMFAC"].ToString() + " " + cNomPro + " " + cConcep;
                            cConcepto2 = TM["MC_NUMREC"].ToString() + " (" + TM["MC_LINPRO"].ToString() + ") " + cConcep;
                            nBase00 = Math.Abs(Convert.ToDouble(TM["MC_BACERO"]));
                            nBase160 = Math.Abs(Convert.ToDouble(TM["MC_BASE16"]));
                            nBase163 = Math.Abs(Convert.ToDouble(TM["MC_BAS163"]));
                            nBase08 = Math.Abs(Convert.ToDouble(TM["MC_BAIEPS"]));
                            nIEPS163 = Math.Abs(Convert.ToDouble(TM["MC_IVAIEP"]));
                            nIEPS8 = Math.Abs(Convert.ToDouble(TM["MC_IMIEPS"]));
                            nImport = Math.Abs(Convert.ToDouble(TM["MC_IMPORT"]));
                            nIVA = Math.Abs(Convert.ToDouble(TM["MC_IMPIVA"]));
                            nDesc = Math.Abs(Convert.ToDouble(TM["MC_IMPDES"]));
                            if (TM["MC_TIPDOC"].ToString().Equals("C"))
                            {
                                if (nBase00 != 0) Asto("500-" + cCta, cConcepto, nBase00, Poliza);
                                if (nBase08 != 0) Asto("500-" + cCta, cConcepto, nBase08, Poliza);
                                if (nBase160 != 0) Asto("501-" + cCta, cConcepto, nBase160, Poliza);
                                if (nBase163 != 0) Asto("501-" + cCta, cConcepto, nBase163, Poliza);
                                if (nIEPS8 != 0) Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Poliza);
                                if (nIEPS163 != 0) Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Poliza);
                                if (nIVA != 0) Asto("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Poliza);
                                if (nDesc != 0) Asto("503-" + cCta, cConcepto, nDesc, Poliza, "A");
                                Asto("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, nImport + nIEPS163 + nIEPS8 + nIVA - nDesc, Poliza, "A");
                                if (nIEPS163 != 0)
                                {
                                    Asto("108-001-120-0000", cConcepto, nIEPS163, Poliza);
                                    Asto("108-001-120-0000", cConcepto, nIEPS163, Poliza, "A");
                                }
                            }
                            else
                            {
                                if (nBase00 != 0) Asto("504-" + cCta, cConcepto, nBase00, Poliza, "A");
                                if (nBase08 != 0) Asto("504-" + cCta, cConcepto, nBase08, Poliza, "A");
                                if (nBase160 != 0) Asto("505-" + cCta, cConcepto, nBase160, Poliza, "A");
                                if (nBase163 != 0) Asto("505-" + cCta, cConcepto, nBase163, Poliza, "A");
                                if (nIEPS8 != 0) Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Poliza, "A");
                                if (nIEPS163 != 0) Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Poliza, "A");
                                if (nIVA != 0) Asto("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Poliza, "A");
                                Asto("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, nImport + nIEPS163 + nIEPS8 + nIVA - nDesc, Poliza);
                                if (nIEPS163 != 0)
                                {
                                    Asto("108-001-120-0000", cConcepto, nIEPS163, Poliza);
                                    Asto("108-001-120-0000", cConcepto, nIEPS163, Poliza, "A");
                                }
                            }
                            TF = BD.Tabla("SELECT CF_FOLFIS FROM COMFOLFIS WHERE CF_IDCOMP='" + TM["MC_IDCOMP"].ToString() + "'");
                            while (TF.Read())
                            {
                                FOLFIS = TF.GetString(0).ToUpper();
                                string Carpeta = "P" + TM["MC_CVESUC"].ToString() + "_" + FI.ToString("ddMMyyyy");
                                if (!Directory.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta))
                                {
                                    oDirectorio = new DirectoryInfo(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta);
                                    oDirectorio.Create();
                                }
                                Fecha = Convert.ToDateTime(TM["MC_FECREC"]);
                                Año = Fecha.Year.ToString();
                                Mes = Fecha.Month.ToString("00");
                                if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
                                {
                                    File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
                                }
                                else
                                {
                                    Fecha = Convert.ToDateTime(TM["MC_FECREC"]).AddMonths(-1);
                                    Año = Fecha.Year.ToString();
                                    Mes = Fecha.Month.ToString("00");
                                    if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
                                    {
                                        File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTAB_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
                                    }
                                }
                            }
                            TF.Close();
                        }
                        Poliza.WriteLine("FIN");
                    }
                }
                TM.Close();
            }
            TS.Close();
            if (SinFF.Count > 0 || SinXML.Count>0)
            {
                using (System.IO.StreamWriter ReportePC = new System.IO.StreamWriter(@"C:\REPORTES\ReportePC.xls"))
                {
                    ReportePC.WriteLine("GENERACION DE LA POLIZA DE COMPRAS DEL "+FI.ToString("dd-MMM-yyyy"));
                    ReportePC.WriteLine("");
                    ReportePC.WriteLine("COMPRAS SIN FOLIO FISCAL  (" + SinFF.Count.ToString() + ")");
                    ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
                    for (Int16 Re = 0; Re < SinFF.Count; Re++) ReportePC.WriteLine(SinFF[Re].ToString());
                    ReportePC.WriteLine("");
                    ReportePC.WriteLine("COMPRAS SIN ARCHIVO XML  (" + SinXML.Count.ToString() + ")");
                    ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
                    for (Int16 Re = 0; Re < SinXML.Count; Re++) ReportePC.WriteLine(SinXML[Re].ToString());
                    ReportePC.WriteLine("");
                    ReportePC.WriteLine("COMPRAS CON ARCHIVO XML  (" + ConXML.Count.ToString() + ")");
                    ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
                    for (Int16 Re = 0; Re < ConXML.Count; Re++) ReportePC.WriteLine(ConXML[Re].ToString());
                }
            }
        }

        public static void PolizaCheques(string NumPag, string Importe)
        {
            String cNomPro;
            String cCVEPRO = "";
            String cCtaSuc;
            String cCtaPro;
            String cCtaLin;
            SqlDataReader TM;
            double nImport;
            double nIVA;
            double nBase00;
            double nBase08;
            double nBase160;
            double nBase163;
            double nBaseTotal;
            double nIEPS8;
            double nIEPS163;
            double nDescue;
            string cConcep;
            string cConcepto;
            string CtaBanco="";
            String cFactura;
            double nImpDs1=0;
            double nImpDs2=0;
            double nImpDs3=0;
            double nImpDs4=0;
            double nDscIEPS = 0;
            double nDscIVA = 0;
            double nDscTot;
            double Neto = 0;
            TM = BD.Tabla("SELECT MC_CLAVEP,KP_NOMPRO,KP_CVEPRO,KP_CTACOI,MC_NUMFAC,KS_CVESUC,MC_IMPORT=ISNULL(MC_IMPORT,0),MC_IMPIVA=ISNULL(MC_IMPIVA,0),MC_BACERO=ISNULL(MC_BACERO,0),MC_BASE16=ISNULL(MC_BASE16,0),MC_BAIEPS=ISNULL(MC_BAIEPS,0),MC_IVAIEP=ISNULL(MC_IVAIEP,0),MC_IMIEPS=ISNULL(MC_IMIEPS,0),MC_BAS163=ISNULL(MC_BAS163,0),MC_TIPDOC,KS_NOMSUC,KS_CTASUC,MC_LINPRO,MC_IMPDES, MC_IMPDS1, MC_IMPDS2, MC_IMPDS3, MC_IMPDS4, MC_IMPDS5 FROM MCOMPRAS,KPROVEEDORES,KSUCURSALES WHERE MC_NUMPAG = '" + NumPag + "' AND MC_CLAVEP=KP_CLAVEP AND MC_CVESUC=KS_CVESUC ORDER BY MC_ORDENM,MC_NUMFAC", true);
            if (TM.HasRows)
            {
                using (System.IO.StreamWriter Poliza = new System.IO.StreamWriter(@"\\192.168.1.12\DATOS\CONTAB\POLIZAS\EG\P" + NumPag + ".POL"))
                {
                    cNomPro = TM["KP_NOMPRO"].ToString();
                    cCVEPRO = TM["KP_CVEPRO"].ToString();
                    cCtaPro = CtaPro(TM["KP_CTACOI"].ToString());
                    Poliza.WriteLine("Eg");
                    Poliza.WriteLine(DateTime.Now.ToString("dd"));
                    Poliza.WriteLine(cCVEPRO + TM["MC_NUMFAC"].ToString() + cNomPro);
                    Poliza.WriteLine("");
                    do
                    {
                        cCtaSuc = TM["KS_CTASUC"].ToString();
                        cCtaLin = CtaLin(TM["MC_LINPRO"].ToString());
                        cFactura = TM["MC_NUMFAC"].ToString();
                        cConcep = TM["KS_NOMSUC"].ToString() ;
                        cConcepto = cCVEPRO + " F." + TM["MC_NUMFAC"].ToString() + " " + cNomPro + " " + cConcep;
                        nBase00 = Math.Abs(Convert.ToDouble(TM["MC_BACERO"]));
                        nBase160 = Math.Abs(Convert.ToDouble(TM["MC_BASE16"]));
                        nBase163 = Math.Abs(Convert.ToDouble(TM["MC_BAS163"]));
                        nBase08 = Math.Abs(Convert.ToDouble(TM["MC_BAIEPS"]));
                        nBaseTotal = nBase00 + nBase160 + nBase163 + nBase08;
                        nIEPS163 = Math.Abs(Convert.ToDouble(TM["MC_IVAIEP"]));
                        nIEPS8 = Math.Abs(Convert.ToDouble(TM["MC_IMIEPS"]));
                        nImport = Math.Abs(Convert.ToDouble(TM["MC_IMPORT"]));
                        nIVA = Math.Abs(Convert.ToDouble(TM["MC_IMPIVA"]));
                        nDescue = Math.Abs(Convert.ToDouble(TM["MC_IMPDES"]));
                        nDscTot = Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
                        Neto = nImport - nDescue + nIEPS163 + nIEPS8 + nIVA;
                        if (TM["MC_TIPDOC"].ToString().Equals("C"))
                        {
                            Asto("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, Neto, Poliza);
                            if (nIEPS8 != 0)
                            {
                                Asto("108-002-0001-0000", cConcepto, nIEPS8, Poliza);
                                Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Poliza, "A");
                                nDscIEPS += nDscTot * 0.08;
                            }
                            if (nIEPS163 != 0)
                            {
                                Asto("108-002-0002-0000", cConcepto, nIEPS163, Poliza);
                                Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Poliza, "A");
                                nDscIEPS += nDscTot * 0.03;
                            }
                            if (nIVA != 0)
                            {
                                Asto("107-005-0001-0000", cConcepto, nIVA, Poliza);
                                Asto("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Poliza, "A");
                                nDscIVA += nDscTot * 0.16;
                            }
                            nImpDs1 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"]));
                            nImpDs2 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"]));
                            nImpDs3 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"]));
                            nImpDs4 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
                        }
                        else
                        {
                            Asto("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, Neto, Poliza, "A");
                            if (nIEPS8 != 0)
                            {
                                Asto("108-002-0001-0000", cConcepto, nIEPS8, Poliza, "A");
                                Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Poliza);
                                nDscIEPS -= nDscTot * 0.08;
                            }
                            if (nIEPS163 != 0)
                            {
                                Asto("108-002-0002-0000", cConcepto, nIEPS163, Poliza, "A");
                                Asto("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Poliza);
                                nDscIEPS -= nDscTot * 0.03;
                            }
                            if (nIVA != 0)
                            {
                                Asto("107-005-0001-0000", cConcepto, nIVA, Poliza, "A");
                                Asto("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Poliza);
                                nDscIVA -= nDscTot * 0.16;
                            }
                            nImpDs1 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"]));
                            nImpDs2 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"]));
                            nImpDs3 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"]));
                            nImpDs4 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
                        }
                    }
                    while (TM.Read());
                    switch (NumPag.Substring(0, 1))
                    {
                        case "V":
                            CtaBanco = "102-001-0001-0000";
                            break;
                        case "B":
                            CtaBanco = "102-003-0001-0000";
                            break;
                        case "S":
                            CtaBanco = "102-004-0001-0000";
                            break;
                        case "H":
                            CtaBanco = "102-002-0001-0000";
                            break;
                        case "X":
                            CtaBanco = "102-001-0001-0000";
                            break;
                        case "N":
                            CtaBanco = "102-005-0001-0000";
                            break;
                    }
                    if (nImpDs1 + nImpDs2 + nImpDs3 + nImpDs4 > 0)
                    {
                        Asto("506-100-0000-0000", "DESCUENTO FINANCIERO", nImpDs1 + nImpDs2 + nImpDs3 + nImpDs4 - nDscIEPS - nDscIVA, Poliza, "A");
                        if (nDscIEPS > 0) Asto("108-002-0001-0000", "IEPS DEL DESCUENTO FINANCIERO", nDscIEPS, Poliza, "A");
                    }
                    Asto(CtaBanco, cNomPro, Convert.ToDouble(Importe), Poliza, "A");
                    Poliza.WriteLine("FIN");
                }
            }
            TM.Close();
        }

        public static bool PolizaTraspaso(string NumPag, string Importe)
        {
            string cCtaCOI;
            string cNumero;
            string cNBanco;
            string cDesMov;
            SqlDataReader TM;
            SqlDataReader TB;
            Int16 k=0;
            bool Pol = false;
            using (System.IO.StreamWriter Poliza = new System.IO.StreamWriter(@"\\192.168.1.12\DATOS\CONTAB\POLIZAS\EG\P" + NumPag + ".POL"))
            {
                TM = BD.Tabla("SELECT * FROM MOVBANCARIOS WHERE MB_REFMOV = '" + NumPag + "' ORDER BY MB_CLAVEC");
                while (TM.Read())
                {
                    TB = BD.Tabla("SELECT CB_CTANUM,CB_NBANCO,CB_CTACOI FROM CTASBANCARIAS WHERE CB_CLAVEC= '" + TM["MB_CLAVEC"].ToString() + "'", true);
                    cNumero = TB["CB_CTANUM"].ToString();
                    cNBanco = TB["CB_NBANCO"].ToString();
                    if (TB["CB_CTACOI"].ToString().Equals(""))
                    {
                        MessageBox.Show("Faltan Cuenta Contable del Banco " + cNumero);
                        cCtaCOI = "9999";
                    }
                    else
                    {
                        cCtaCOI = TB["CB_CTACOI"].ToString();
                    }
                    TB = BD.Tabla("SELECT KM_DESCRI,KM_TIPMOV FROM KMOVBANCOS WHERE KM_CLAVEM= '" + TM["MB_CLAVEM"].ToString() + "'", true);
                    cDesMov = TB["KM_DESCRI"].ToString();
                    if (k == 0)
                    {
                        k = 1;
                        Poliza.WriteLine("Eg");
                        Poliza.WriteLine(DateTime.Now.ToString("dd"));
                        Poliza.WriteLine(NumPag + " " + cDesMov + " " + cNBanco + " " + cNumero);
                        Poliza.WriteLine("");
                    }
                    if (TB["KM_TIPMOV"].ToString().Equals("Cargo"))
                    {
                        Poliza.WriteLine(cCtaCOI);
                        Poliza.WriteLine(cDesMov + " " + cNBanco + " " + cNumero);
                        Poliza.WriteLine("");
                        Poliza.WriteLine(Importe);
                    }
                    else
                    {
                        Poliza.WriteLine(cCtaCOI);
                        Poliza.WriteLine(cDesMov + " " + cNBanco + " " + cNumero);
                        Poliza.WriteLine(Importe);
                    }
                    TB.Close();
                }
                Poliza.WriteLine("FIN");
                Pol = true;
            }
            return Pol;
        }

        //public static void PolComprasXLS(DateTime FI)
        //{
        //    Microsoft.Office.Interop.Excel.Application ApExcel = new Microsoft.Office.Interop.Excel.Application();
        //    string cCtaSuc;
        //    string cConcep;
        //    string cNomPro;
        //    string cCVEPRO;
        //    string cCtaPro;
        //    string cCtaLin;
        //    double nImport;
        //    double nIVA;
        //    double nDesc;
        //    double nBase00;
        //    double nBase08;
        //    double nBase160;
        //    double nBase163;
        //    double nIEPS8;
        //    double nIEPS163;
        //    string cCta;
        //    string cConcepto;
        //    string cConcepto2;
        //    DateTime Fecha;
        //    string Año;
        //    string Mes;
        //    string FOLFIS;
        //    Int32 Ra;
        //    DirectoryInfo oDirectorio;
        //    ArrayList SinFF = new ArrayList();
        //    ArrayList SinXML = new ArrayList();
        //    ArrayList ConXML = new ArrayList();
        //    SqlDataReader TM;
        //    SqlDataReader TF;
        //    SqlDataReader TS = BD.Tabla("SELECT KS_CVESUC,KS_NOMSUC,KS_CTASUC,KS_PREFIJ FROM KSUCURSALES");
        //    while (TS.Read())
        //    {
        //        cCtaSuc = "0" + TS["KS_CTASUC"].ToString();
        //        cConcep = TS["KS_NOMSUC"].ToString() + " " + FI.ToString("dd/MM/yy");
        //        TM = BD.Tabla("SELECT MC_CLAVEP,MC_LINPRO,MC_IMPORT=ISNULL(MC_IMPORT,0),MC_IMPIVA=ISNULL(MC_IMPIVA,0),MC_BACERO=ISNULL(MC_BACERO,0),MC_BASE16=ISNULL(MC_BASE16,0),MC_BAIEPS=ISNULL(MC_BAIEPS,0),MC_IVAIEP=ISNULL(MC_IVAIEP,0),MC_IMIEPS=ISNULL(MC_IMIEPS,0),MC_BAS163=ISNULL(MC_BAS163,0),MC_TIPDOC,MC_NUMFAC,MC_IMPDES,MC_CVESUC,MC_NUMREC,MC_NREFER,KP_NOMPRO,KP_CVEPRO,KP_CTACOI,MC_RFCPRO=ISNULL(MC_RFCPRO,''),MC_FOLFIS=UPPER(ISNULL(MC_FOLFIS,'')),MC_FECREC,MC_IDCOMP FROM MCOMPRAS,KPROVEEDORES WHERE MC_FECREC='" + FI.ToString("dd/MM/yyyy") + "' AND MC_CVESUC='" + TS["KS_CVESUC"].ToString() + "' AND (MC_TIPDOC='C' OR MC_TIPDOC='d') AND MC_CLAVEP=KP_CLAVEP ORDER BY MC_NUMREC");
        //        if (TM.HasRows)
        //        {
        //            Microsoft.Office.Interop.Excel.Workbook Libro = ApExcel.Workbooks.Add();
        //            Libro.Sheets[1].Cells[3, 1] = "Cp";
        //            Libro.Sheets[1].Cells[3, 2] = "1";
        //            Libro.Sheets[1].Cells[3, 3] = cConcep;
        //            Libro.Sheets[1].Cells[3, 4] = FI.ToString("dd");
        //            Ra = 4;
        //            while (TM.Read())
        //            {
        //                if (TM["MC_FOLFIS"].ToString().Equals(""))
        //                {
        //                    SinFF.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                }
        //                else
        //                {
        //                    FOLFIS = TM["MC_FOLFIS"].ToString().ToUpper();
        //                    string Carpeta = "P" + TM["MC_CVESUC"].ToString() + "_" + FI.ToString("ddMMyyyy");
        //                    if (!Directory.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta))
        //                    {
        //                        oDirectorio = new DirectoryInfo(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta);
        //                        oDirectorio.Create();
        //                    }
        //                    Fecha = Convert.ToDateTime(TM["MC_FECREC"]);
        //                    Año = Fecha.Year.ToString();
        //                    Mes = Fecha.Month.ToString("00");
        //                    if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
        //                    {
        //                        ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                        if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
        //                        {
        //                            File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
        //                        }
        //                        else
        //                        {
        //                            File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        Fecha = Fecha.AddMonths(-1);
        //                        Año = Fecha.Year.ToString();
        //                        Mes = Fecha.Month.ToString("00");
        //                        if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
        //                        {
        //                            ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                            if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
        //                            {
        //                                File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
        //                            }
        //                            else
        //                            {
        //                                File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            Fecha = Fecha.AddMonths(1);
        //                            Año = Fecha.Year.ToString();
        //                            Mes = Fecha.Month.ToString("00");
        //                            if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
        //                            {
        //                                ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                                if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
        //                                {
        //                                    File.Delete(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML");
        //                                }
        //                                else
        //                                {
        //                                    File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
        //                                }
        //                            }
        //                            else
        //                            {
        //                                if (File.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML"))
        //                                {
        //                                    ConXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                                }
        //                                else
        //                                {
        //                                    SinXML.Add(TM["MC_CVESUC"].ToString() + "\t" + TM["KP_CVEPRO"].ToString() + "\t" + TM["MC_NUMREC"].ToString() + "\t" + TM["MC_NUMFAC"].ToString());
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //                cNomPro = TM["KP_NOMPRO"].ToString();
        //                cCVEPRO = TM["KP_CVEPRO"].ToString();
        //                cCtaPro = CtaPro(TM["KP_CTACOI"].ToString());
        //                cCtaLin = CtaLin(TM["MC_LINPRO"].ToString());
        //                cCta = cCtaLin + "-" + cCtaSuc + "-0000";
        //                cConcepto = cCVEPRO + " F." + TM["MC_NUMFAC"].ToString() + " " + cNomPro + " " + cConcep;
        //                cConcepto2 = TM["MC_NUMREC"].ToString() + " (" + TM["MC_LINPRO"].ToString() + ") " + cConcep;
        //                nBase00 = Math.Abs(Convert.ToDouble(TM["MC_BACERO"]));
        //                nBase160 = Math.Abs(Convert.ToDouble(TM["MC_BASE16"]));
        //                nBase163 = Math.Abs(Convert.ToDouble(TM["MC_BAS163"]));
        //                nBase08 = Math.Abs(Convert.ToDouble(TM["MC_BAIEPS"]));
        //                nIEPS163 = Math.Abs(Convert.ToDouble(TM["MC_IVAIEP"]));
        //                nIEPS8 = Math.Abs(Convert.ToDouble(TM["MC_IMIEPS"]));
        //                nImport = Math.Abs(Convert.ToDouble(TM["MC_IMPORT"]));
        //                nIVA = Math.Abs(Convert.ToDouble(TM["MC_IMPIVA"]));
        //                nDesc = Math.Abs(Convert.ToDouble(TM["MC_IMPDES"]));
        //                if (TM["MC_TIPDOC"].ToString().Equals("C"))
        //                {
        //                    if (nBase00 != 0) Ra = AstoXLS("500-" + cCta, cConcepto, nBase00, Libro, Ra);
        //                    if (nBase08 != 0) Ra = AstoXLS("500-" + cCta, cConcepto, nBase08, Libro, Ra);
        //                    if (nBase160 != 0) Ra = AstoXLS("501-" + cCta, cConcepto, nBase160, Libro, Ra);
        //                    if (nBase163 != 0) Ra = AstoXLS("501-" + cCta, cConcepto, nBase163, Libro, Ra);
        //                    if (nIEPS8 != 0) Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Libro, Ra);
        //                    if (nIEPS163 != 0) Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Libro, Ra);
        //                    if (nIVA != 0) Ra = AstoXLS("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Libro, Ra);
        //                    if (nDesc != 0) Ra = AstoXLS("503-" + cCta, cConcepto, nDesc, Libro, Ra, "A");
        //                    Ra = AstoXLS("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, nImport + nIEPS163 + nIEPS8 + nIVA - nDesc, Libro, Ra, "A");
        //                    if (nIEPS163 != 0)
        //                    {
        //                        Ra = AstoXLS("108-001-120-0000", cConcepto, nIEPS163, Libro, Ra);
        //                        Ra = AstoXLS("108-001-120-0000", cConcepto, nIEPS163, Libro, Ra, "A");
        //                    }
        //                }
        //                else
        //                {
        //                    if (nBase00 != 0) Ra = AstoXLS("504-" + cCta, cConcepto, nBase00, Libro, Ra, "A");
        //                    if (nBase08 != 0) Ra = AstoXLS("504-" + cCta, cConcepto, nBase08, Libro, Ra, "A");
        //                    if (nBase160 != 0) Ra = AstoXLS("505-" + cCta, cConcepto, nBase160, Libro, Ra, "A");
        //                    if (nBase163 != 0) Ra = AstoXLS("505-" + cCta, cConcepto, nBase163, Libro, Ra, "A");
        //                    if (nIEPS8 != 0) Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Libro, Ra, "A");
        //                    if (nIEPS163 != 0) Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Libro, Ra, "A");
        //                    if (nIVA != 0) Ra = AstoXLS("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Libro, Ra, "A");
        //                    Ra = AstoXLS("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, nImport + nIEPS163 + nIEPS8 + nIVA - nDesc, Libro, Ra);
        //                    if (nIEPS163 != 0)
        //                    {
        //                        Ra = AstoXLS("108-001-120-0000", cConcepto, nIEPS163, Libro, Ra);
        //                        Ra = AstoXLS("108-001-120-0000", cConcepto, nIEPS163, Libro, Ra, "A");
        //                    }
        //                }

        //                TF = BD.Tabla("SELECT CF_FOLFIS FROM COMFOLFIS WHERE CF_IDCOMP='" + TM["MC_IDCOMP"].ToString() + "'");
        //                while (TF.Read())
        //                {
        //                    FOLFIS = TF.GetString(0).ToUpper();
        //                    string Carpeta = "P" + TM["MC_CVESUC"].ToString() + "_" + FI.ToString("ddMMyyyy");
        //                    if (!Directory.Exists(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta))
        //                    {
        //                        oDirectorio = new DirectoryInfo(@"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta);
        //                        oDirectorio.Create();
        //                    }
        //                    Fecha = Convert.ToDateTime(TM["MC_FECREC"]);
        //                    Año = Fecha.Year.ToString();
        //                    Mes = Fecha.Month.ToString("00");
        //                    if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
        //                    {
        //                        File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTA_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
        //                    }
        //                    else
        //                    {
        //                        Fecha = Convert.ToDateTime(TM["MC_FECREC"]).AddMonths(-1);
        //                        Año = Fecha.Year.ToString();
        //                        Mes = Fecha.Month.ToString("00");
        //                        if (File.Exists(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML"))
        //                        {
        //                            File.Move(@"\\192.168.1.12\XML\RECIBIDOS\" + Año + @"\" + Mes + @"\" + FOLFIS + ".XML", @"\\192.168.1.12\CONTAB_XML\COMPRAS\" + Carpeta + @"\" + FOLFIS + ".XML");
        //                        }
        //                    }
        //                }
        //                TF.Close();

        //            }
        //            Libro.SaveAs(@"\\192.168.1.12\DATOS\CONTAB\POLIZAS\CP\P" + TS["KS_CVESUC"].ToString() + "_" + FI.ToString("dd-MM-yyyy") + ".XLSX");
        //            Libro.Close();
        //            Libro = null;
        //        }
        //        TM.Close();
        //    }
        //    ApExcel = null;
        //    TS.Close();

        //    if (SinFF.Count > 0 || SinXML.Count > 0)
        //    {
        //        using (System.IO.StreamWriter ReportePC = new System.IO.StreamWriter(@"C:\REPORTES\ReportePC.xls"))
        //        {
        //            ReportePC.WriteLine("GENERACION DE LA POLIZA DE COMPRAS DEL " + FI.ToString("dd-MMM-yyyy"));
        //            ReportePC.WriteLine("");
        //            ReportePC.WriteLine("COMPRAS SIN FOLIO FISCAL  (" + SinFF.Count.ToString() + ")");
        //            ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
        //            for (Int16 Re = 0; Re < SinFF.Count; Re++) ReportePC.WriteLine(SinFF[Re].ToString());
        //            ReportePC.WriteLine("");
        //            ReportePC.WriteLine("COMPRAS SIN ARCHIVO XML  (" + SinXML.Count.ToString() + ")");
        //            ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
        //            for (Int16 Re = 0; Re < SinXML.Count; Re++) ReportePC.WriteLine(SinXML[Re].ToString());
        //            ReportePC.WriteLine("");
        //            ReportePC.WriteLine("COMPRAS CON ARCHIVO XML  (" + ConXML.Count.ToString() + ")");
        //            ReportePC.WriteLine("SUCURSAL\tPROVEEDOR\tRECEPCION\tFACTURA");
        //            for (Int16 Re = 0; Re < ConXML.Count; Re++) ReportePC.WriteLine(ConXML[Re].ToString());
        //        }
        //    }
        //}

        //public static void PolChequeXLS(string NumPag, string Importe)
        //{
        //    String cNomPro;
        //    String cCVEPRO = "";
        //    String cCtaSuc;
        //    String cCtaPro;
        //    String cCtaLin;
        //    SqlDataReader TM;
        //    double nImport;
        //    double nIVA;
        //    double nBase00;
        //    double nBase08;
        //    double nBase160;
        //    double nBase163;
        //    double nBaseTotal;
        //    double nIEPS8;
        //    double nIEPS163;
        //    double nDescue;
        //    string cConcep;
        //    string cConcepto;
        //    string CtaBanco = "";
        //    String cFactura;
        //    double nImpDs1 = 0;
        //    double nImpDs2 = 0;
        //    double nImpDs3 = 0;
        //    double nImpDs4 = 0;
        //    double nDscIEPS = 0;
        //    double nDscIVA = 0;
        //    double nDscTot;
        //    double Neto = 0;
        //    TM = BD.Tabla("SELECT MC_CLAVEP,KP_NOMPRO,KP_CVEPRO,KP_CTACOI,MC_NUMFAC,KS_CVESUC,MC_IMPORT=ISNULL(MC_IMPORT,0),MC_IMPIVA=ISNULL(MC_IMPIVA,0),MC_BACERO=ISNULL(MC_BACERO,0),MC_BASE16=ISNULL(MC_BASE16,0),MC_BAIEPS=ISNULL(MC_BAIEPS,0),MC_IVAIEP=ISNULL(MC_IVAIEP,0),MC_IMIEPS=ISNULL(MC_IMIEPS,0),MC_BAS163=ISNULL(MC_BAS163,0),MC_TIPDOC,KS_NOMSUC,KS_CTASUC,MC_LINPRO,MC_IMPDES, MC_IMPDS1, MC_IMPDS2, MC_IMPDS3, MC_IMPDS4, MC_IMPDS5 FROM MCOMPRAS,KPROVEEDORES,KSUCURSALES WHERE MC_NUMPAG = '" + NumPag + "' AND MC_CLAVEP=KP_CLAVEP AND MC_CVESUC=KS_CVESUC ORDER BY MC_ORDENM,MC_NUMFAC", true);
        //    if (TM.HasRows)
        //    {
        //        Microsoft.Office.Interop.Excel.Application ApExcel = new Microsoft.Office.Interop.Excel.Application();
        //        Microsoft.Office.Interop.Excel.Workbook Libro = ApExcel.Workbooks.Add();
        //        cNomPro = TM["KP_NOMPRO"].ToString();
        //        cCVEPRO = TM["KP_CVEPRO"].ToString();
        //        cCtaPro = CtaPro(TM["KP_CTACOI"].ToString());
        //        Libro.Sheets[1].Cells[3, 1] = "Cp";
        //        Libro.Sheets[1].Cells[3, 2] = "1";
        //        Libro.Sheets[1].Cells[3, 3] = cCVEPRO + TM["MC_NUMFAC"].ToString() + cNomPro;
        //        Libro.Sheets[1].Cells[3, 4] = DateTime.Now.ToString("dd");
        //        Int32 Ra = 4;
        //        do
        //        {
        //            cCtaSuc = TM["KS_CTASUC"].ToString();
        //            cCtaLin = CtaLin(TM["MC_LINPRO"].ToString());
        //            cFactura = TM["MC_NUMFAC"].ToString();
        //            cConcep = TM["KS_NOMSUC"].ToString();
        //            cConcepto = cCVEPRO + " F." + TM["MC_NUMFAC"].ToString() + " " + cNomPro + " " + cConcep;
        //            nBase00 = Math.Abs(Convert.ToDouble(TM["MC_BACERO"]));
        //            nBase160 = Math.Abs(Convert.ToDouble(TM["MC_BASE16"]));
        //            nBase163 = Math.Abs(Convert.ToDouble(TM["MC_BAS163"]));
        //            nBase08 = Math.Abs(Convert.ToDouble(TM["MC_BAIEPS"]));
        //            nBaseTotal = nBase00 + nBase160 + nBase163 + nBase08;
        //            nIEPS163 = Math.Abs(Convert.ToDouble(TM["MC_IVAIEP"]));
        //            nIEPS8 = Math.Abs(Convert.ToDouble(TM["MC_IMIEPS"]));
        //            nImport = Math.Abs(Convert.ToDouble(TM["MC_IMPORT"]));
        //            nIVA = Math.Abs(Convert.ToDouble(TM["MC_IMPIVA"]));
        //            nDescue = Math.Abs(Convert.ToDouble(TM["MC_IMPDES"]));
        //            nDscTot = Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"])) + Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
        //            Neto = nImport - nDescue + nIEPS163 + nIEPS8 + nIVA;
        //            if (TM["MC_TIPDOC"].ToString().Equals("C"))
        //            {
        //                Ra = AstoXLS("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, Neto, Libro, Ra);
        //                if (nIEPS8 != 0)
        //                {
        //                    Ra = AstoXLS("108-002-0001-0000", cConcepto, nIEPS8, Libro, Ra);
        //                    Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Libro, Ra, "A");
        //                    nDscIEPS += nDscTot * 0.08;
        //                }
        //                if (nIEPS163 != 0)
        //                {
        //                    Ra = AstoXLS("108-002-0002-0000", cConcepto, nIEPS163, Libro, Ra);
        //                    Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Libro, Ra, "A");
        //                    nDscIEPS += nDscTot * 0.03;
        //                }
        //                if (nIVA != 0)
        //                {
        //                    Ra = AstoXLS("107-005-0001-0000", cConcepto, nIVA, Libro, Ra);
        //                    Ra = AstoXLS("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Libro, Ra, "A");
        //                    nDscIVA += nDscTot * 0.16;
        //                }
        //                nImpDs1 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"]));
        //                nImpDs2 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"]));
        //                nImpDs3 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"]));
        //                nImpDs4 += Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
        //            }
        //            else
        //            {
        //                Ra = AstoXLS("200-" + cCtaLin + "-" + cCtaPro + "-0000", cConcepto, Neto, Libro, Ra, "A");
        //                if (nIEPS8 != 0)
        //                {
        //                    Ra = AstoXLS("108-002-0001-0000", cConcepto, nIEPS8, Libro, Ra, "A");
        //                    Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS8, Libro, Ra);
        //                    nDscIEPS -= nDscTot * 0.08;
        //                }
        //                if (nIEPS163 != 0)
        //                {
        //                    Ra = AstoXLS("108-002-0002-0000", cConcepto, nIEPS163, Libro, Ra, "A");
        //                    Ra = AstoXLS("108-001-" + cCtaSuc + "-0000", cConcepto, nIEPS163, Libro, Ra);
        //                    nDscIEPS -= nDscTot * 0.03;
        //                }
        //                if (nIVA != 0)
        //                {
        //                    Ra = AstoXLS("107-005-0001-0000", cConcepto, nIVA, Libro, Ra, "A");
        //                    Ra = AstoXLS("106-005-" + cCtaSuc + "-0000", cConcepto, nIVA, Libro, Ra);
        //                    nDscIVA -= nDscTot * 0.16;
        //                }
        //                nImpDs1 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS1"]));
        //                nImpDs2 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS2"]));
        //                nImpDs3 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS3"]));
        //                nImpDs4 -= Math.Abs(Convert.ToDouble(TM["MC_IMPDS4"]));
        //            }

        //        } while (TM.Read());
        //        switch (NumPag.Substring(0, 1))
        //        {
        //            case "V":
        //                CtaBanco = "102-001-0001-0000";
        //                break;
        //            case "B":
        //                CtaBanco = "102-003-0001-0000";
        //                break;
        //            case "S":
        //                CtaBanco = "102-004-0001-0000";
        //                break;
        //            case "H":
        //                CtaBanco = "102-002-0001-0000";
        //                break;
        //            case "X":
        //                CtaBanco = "102-001-0001-0000";
        //                break;
        //            case "N":
        //                CtaBanco = "102-005-0001-0000";
        //                break;
        //        }
        //        if (nImpDs1 + nImpDs2 + nImpDs3 + nImpDs4 > 0)
        //        {
        //            Ra = AstoXLS("506-100-0000-0000", "DESCUENTO FINANCIERO", nImpDs1 + nImpDs2 + nImpDs3 + nImpDs4 - nDscIEPS - nDscIVA, Libro, Ra, "A");
        //            if (nDscIEPS > 0) Ra = AstoXLS("108-002-0001-0000", "IEPS DEL DESCUENTO FINANCIERO", nDscIEPS, Libro, Ra, "A");
        //        }
        //        Ra = AstoXLS(CtaBanco, cNomPro, Convert.ToDouble(Importe), Libro, Ra, "A");
        //        Libro.SaveAs(@"\\192.168.1.12\DATOS\CONTAB\POLIZAS\EG\PC_" + NumPag + ".XLSX");
        //        Libro.Close();
        //        Libro = null;
        //        ApExcel = null;
        //    }
        //    TM.Close();
        //}

        public static string CtaPro(string CTACOI)
        {
            string cCtaPro="";
            if (CTACOI.Equals(""))
            {
                cCtaPro = "999";
            }
            else
            {
                cCtaPro = CTACOI;
            }
            return cCtaPro;
        }

        public static string CtaLin(string LINPRO)
        {
            string cCtaLin="";
            switch (LINPRO)
            {
                case "D":
                case "P":
                    cCtaLin = "002";
                    break;
                case "C":
                    cCtaLin = "003";
                    break;
                case "L":
                    cCtaLin = "004";
                    break;
                case "J":
                    cCtaLin = "005";
                    break;
                case "H":
                    cCtaLin = "006";
                    break;
                case "F":
                    cCtaLin = "007";
                    break;
                case "S":
                    cCtaLin = "008";
                    break;
                case "V":
                    cCtaLin = "009";
                    break;
                case "B":
                    cCtaLin = "010";
                    break;
                default:
                    cCtaLin = "001";
                    break;
            }
            return cCtaLin;
        }

        public static void ImpRec(System.Drawing.Printing.PrintPageEventArgs e, ref System.Drawing.Rectangle Rec, String Tx, System.Drawing.Font fnt, Int16 Alinea = 0, Boolean Marco = true, Int16 Fondo = 0, Int16 Ancho = 0, Int16 Inicio = 0, Int16 Alto = 0, Int16 LColor = 0, Int16 MColor = 0)
        {
            StringFormat Pos = new StringFormat();


            if (Ancho != 0) Rec.Width = Ancho;
            Int32 Wa = Rec.Width;
            switch (Fondo)
            {
                case 1:
                    e.Graphics.FillRectangle(Brushes.Green, Rec);
                    break;
                case 2:
                    e.Graphics.FillRectangle(Brushes.Red, Rec);
                    break;
                case 3:
                    e.Graphics.FillRectangle(Brushes.Blue, Rec);
                    break;
                case 4:
                    e.Graphics.FillRectangle(Brushes.Yellow, Rec);
                    break;
                case 5:
                    e.Graphics.FillRectangle(Brushes.Gainsboro, Rec);
                    break;
                case 6:
                    e.Graphics.FillRectangle(Brushes.RoyalBlue, Rec);
                    break;
                case 7:
                    e.Graphics.FillRectangle(Brushes.Orange, Rec);
                    break;
                case 8:
                    e.Graphics.FillRectangle(Brushes.PaleGreen, Rec);
                    break;
                case 9:
                    e.Graphics.FillRectangle(Brushes.Black, Rec);
                    break;
            }
            if (MColor == 0)
            {
                if (Marco) e.Graphics.DrawRectangle(Pens.Gray, Rec);
            }
            else
            {
                if (Marco) e.Graphics.DrawRectangle(Pens.Black, Rec);
            }
            switch (Alinea)
            {
                case 0:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 1:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 2:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                case 3:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 4:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 5:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                case 6:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 7:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 8:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                default:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Far;
                    Rec.Width -= Alinea;
                    break;
            }
            switch (LColor)
            {
                case 0:
                    e.Graphics.DrawString(Tx, fnt, Brushes.Black, Rec, Pos);
                    break;
                case 1:
                    e.Graphics.DrawString(Tx, fnt, Brushes.RoyalBlue, Rec, Pos);
                    break;
                case 2:
                    e.Graphics.DrawString(Tx, fnt, Brushes.Red, Rec, Pos);
                    break;
                case 3:
                    e.Graphics.DrawString(Tx, fnt, Brushes.White, Rec, Pos);
                    break;
                case 4:
                    e.Graphics.DrawString(Tx, fnt, Brushes.DarkGray, Rec, Pos);
                    break;
            }
            Rec.Width = Wa;
            if (Inicio == 0)
            {
                Rec.X += Rec.Width;
            }
            else
            {
                Rec.X = Inicio;
                Rec.Y += Rec.Height + Alto;
            }
        }

        public static void ImpRec(ref PaintEventArgs e, ref System.Drawing.Rectangle Rec, String Tx, System.Drawing.Font fnt, Int16 Alinea = 0, Boolean Marco = true, Int16 Fondo = 0, Int16 Ancho = 0, Int16 Inicio = 0, Int16 Alto = 0, Int16 LColor = 0, Int16 MColor = 0)
        {
            StringFormat Pos = new StringFormat();
            if (Ancho != 0) Rec.Width = Ancho;
            Int32 Wa = Rec.Width;
            switch (Fondo)
            {
                case 1:
                    e.Graphics.FillRectangle(Brushes.Green, Rec);
                    break;
                case 2:
                    e.Graphics.FillRectangle(Brushes.Red, Rec);
                    break;
                case 3:
                    e.Graphics.FillRectangle(Brushes.Blue, Rec);
                    break;
                case 4:
                    e.Graphics.FillRectangle(Brushes.Yellow, Rec);
                    break;
                case 5:
                    e.Graphics.FillRectangle(Brushes.Gainsboro, Rec);
                    break;
                case 6:
                    e.Graphics.FillRectangle(Brushes.RoyalBlue, Rec);
                    break;
                case 7:
                    e.Graphics.FillRectangle(Brushes.Orange, Rec);
                    break;
                case 8:
                    e.Graphics.FillRectangle(Brushes.PaleGreen, Rec);
                    break;
                case 9:
                    e.Graphics.FillRectangle(Brushes.Black, Rec);
                    break;
            }
            if (MColor == 0)
            {
                if (Marco) e.Graphics.DrawRectangle(Pens.Gray, Rec);
            }
            else
            {
                if (Marco) e.Graphics.DrawRectangle(Pens.Black, Rec);
            }
            switch (Alinea)
            {
                case 0:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 1:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 2:
                    Pos.LineAlignment = StringAlignment.Near;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                case 3:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 4:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 5:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                case 6:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Near;
                    break;
                case 7:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Center;
                    break;
                case 8:
                    Pos.LineAlignment = StringAlignment.Far;
                    Pos.Alignment = StringAlignment.Far;
                    break;
                default:
                    Pos.LineAlignment = StringAlignment.Center;
                    Pos.Alignment = StringAlignment.Far;
                    Rec.Width -= Alinea;
                    break;
            }
            switch (LColor)
            {
                case 0:
                    e.Graphics.DrawString(Tx, fnt, Brushes.Black, Rec, Pos);
                    break;
                case 1:
                    e.Graphics.DrawString(Tx, fnt, Brushes.RoyalBlue, Rec, Pos);
                    break;
                case 2:
                    e.Graphics.DrawString(Tx, fnt, Brushes.Red, Rec, Pos);
                    break;
                case 3:
                    e.Graphics.DrawString(Tx, fnt, Brushes.White, Rec, Pos);
                    break;
                case 4:
                    e.Graphics.DrawString(Tx, fnt, Brushes.DarkGray, Rec, Pos);
                    break;
            }
            Rec.Width = Wa;
            if (Inicio == 0)
            {
                Rec.X += Rec.Width;
            }
            else
            {
                Rec.X = Inicio;
                Rec.Y += Rec.Height + Alto;
            }
        }

        public static string TBId(string Campo,string Tabla)
        {
            SqlDataReader TB = BD.Tabla("SELECT Id=MAX(" + Campo + ") FROM " + Tabla,true);
            Int32 Id;
            if (DBNull.Value.Equals(TB["Id"]))
            {
                Id = 0;
            }
            else
            {
                Id = TB.GetInt32(0) + 1;
            }
            return Id.ToString();
        }

        public static string VSQL(object obj,string Tipo="t")
        {
            string Valor = "";
            switch (Tipo)
            {
                case "t":
                    Valor=obj.ToString();
                    break;
                case "d":
                    Valor=Convert.ToDateTime(obj).ToString("dd/MM/yyyy HH:mm");
                    break;
                case "f":
                    Valor = Convert.ToDateTime(obj).ToString("dd/MM/yyyy");
                    break;
                case "n":
                    Valor = Convert.ToDouble(obj).ToString("#0.00");
                    break;
            }
            return Valor;
        }

        public static string NumText(double wMonto,string Moneda="M.N.")
        {
            string wCAP = null;
            string wNUM = null;
            string wCENT = null;
            Int32 wPESO = default(Int32);
            Int32 wCICLO = default(Int32);
            //Int32 wPASO = default(Int32);
            string wCANT = null;
            string wCENTENAS = null;
            string wDECENAS = null;
            string wUNIDADES = null;
            string wUNI = null;
            string wCANT_FIN = null;
            string wCENTAVOS = null;
            wCENTAVOS = wMonto.ToString("#0.00");
            wPESO = Convert.ToInt32(wCENTAVOS.Substring(0,wCENTAVOS.Length-3));
            if (wPESO == 1)
            {
                wCENT = " PESO ";
            }
            else
            {
                wCENT = " PESOS ";
            }
            wCENTAVOS = wCENTAVOS.Substring(wCENTAVOS.Length - 2, 2);
            wCENT = wCENT + wCENTAVOS + "/100 M.N.)";
            wCANT_FIN = wPESO.ToString();
            wCAP = wCANT_FIN.PadLeft(9);
            wNUM = "0";
            wCICLO = 0;
            wCANT_FIN = "";
            while (wCICLO <= 8)
            {
                //wPASO = 0;
                wCANT = "";
                wCENTENAS = "";
                wDECENAS = "";
                wUNIDADES = "";
                wNUM = wCAP.Substring(wCICLO, 3);
                wCICLO = wCICLO + 3;
                switch (wNUM.Substring(0, 1))
                {
                    case "1":
                        wCENTENAS = wCENTENAS + "CIENTO ";
                        break;
                    case "2":
                        wCENTENAS = wCENTENAS + "DOSCIENTOS ";
                        break;
                    case "3":
                        wCENTENAS = wCENTENAS + "TRESCIENTOS ";
                        break;
                    case "4":
                        wCENTENAS = wCENTENAS + "CUATROCIENTOS ";
                        break;
                    case "5":
                        wCENTENAS = wCENTENAS + "QUINIENTOS ";
                        break;
                    case "6":
                        wCENTENAS = wCENTENAS + "SEISCIENTOS ";
                        break;
                    case "7":
                        wCENTENAS = wCENTENAS + "SETECIENTOS ";
                        break;
                    case "8":
                        wCENTENAS = wCENTENAS + "OCHOCIENTOS ";
                        break;
                    case "9":
                        wCENTENAS = wCENTENAS + "NOVECIENTOS ";
                        break;
                }
                switch (wNUM.Substring(1, 1))
                {
                    case "1":
                        wDECENAS = wDECENAS + "DIEZ ";
                        break;
                    case "2":
                        wDECENAS = wDECENAS + "VEINTE ";
                        break;
                    case "3":
                        wDECENAS = wDECENAS + "TREINTA ";
                        break;
                    case "4":
                        wDECENAS = wDECENAS + "CUARENTA ";
                        break;
                    case "5":
                        wDECENAS = wDECENAS + "CINCUENTA ";
                        break;
                    case "6":
                        wDECENAS = wDECENAS + "SESENTA ";
                        break;
                    case "7":
                        wDECENAS = wDECENAS + "SETENTA ";
                        break;
                    case "8":
                        wDECENAS = wDECENAS + "OCHENTA ";
                        break;
                    case "9":
                        wDECENAS = wDECENAS + "NOVENTA ";
                        break;
                }
                switch (wNUM.Substring(2, 1))
                {
                    case "1":
                        wUNIDADES = wUNIDADES + "UN ";
                        break;
                    case "2":
                        wUNIDADES = wUNIDADES + "DOS ";
                        break;
                    case "3":
                        wUNIDADES = wUNIDADES + "TRES ";
                        break;
                    case "4":
                        wUNIDADES = wUNIDADES + "CUATRO ";
                        break;
                    case "5":
                        wUNIDADES = wUNIDADES + "CINCO ";
                        break;
                    case "6":
                        wUNIDADES = wUNIDADES + "SEIS ";
                        break;
                    case "7":
                        wUNIDADES = wUNIDADES + "SIETE ";
                        break;
                    case "8":
                        wUNIDADES = wUNIDADES + "OCHO ";
                        break;
                    case "9":
                        wUNIDADES = wUNIDADES + "NUEVE ";
                        break;
                }
                //wPASO = 0;
                if (wDECENAS == "DIEZ ")
                {
                    //wPASO = 1;
                    wUNI = wUNIDADES;
                    wUNIDADES = "";
                    switch (wUNI)
                    {
                        case "UN ":
                            wDECENAS = "ONCE ";
                            break;
                        case "DOS ":
                            wDECENAS = "DOCE ";
                            break;
                        case "TRES ":
                            wDECENAS = "TRECE ";
                            break;
                        case "CUATRO ":
                            wDECENAS = "CATORCE ";
                            break;
                        case "CINCO ":
                            wDECENAS = "QUINCE ";
                            break;
                        case "SEIS ":
                            wDECENAS = "DIECISEIS ";
                            break;
                        case "SIETE ":
                            wDECENAS = "DIECISIETE ";
                            break;
                        case "OCHO ":
                            wDECENAS = "DIECIOCHO ";
                            break;
                        case "NUEVE ":
                            wDECENAS = "DIECINUEVE ";
                            break;
                    }
                }
                if (wDECENAS == "VEINTE ")
                {
                    //wPASO = 1;
                    wUNI = wUNIDADES;
                    wUNIDADES = "";
                    switch (wUNI)
                    {
                        case "UN ":
                            wDECENAS = "VEINTIUN ";
                            break;
                        case "DOS ":
                            wDECENAS = "VEINTIDOS ";
                            break;
                        case "TRES ":
                            wDECENAS = "VEINTITRES ";
                            break;
                        case "CUATRO ":
                            wDECENAS = "VEINTICUATRO ";
                            break;
                        case "CINCO ":
                            wDECENAS = "VEINTICINCO ";
                            break;
                        case "SEIS ":
                            wDECENAS = "VEINTISEIS ";
                            break;
                        case "SIETE ":
                            wDECENAS = "VEINTISIETE ";
                            break;
                        case "OCHO ":
                            wDECENAS = "VEINTIOCHO ";
                            break;
                        case "NUEVE ":
                            wDECENAS = "VEINTINUEVE ";
                            break;
                    }
                }
                if (wDECENAS.Length != 0 & wUNIDADES.Length != 0)
                {
                    wDECENAS = wDECENAS + "Y ";
                }
                if (string.IsNullOrEmpty(wUNIDADES) & string.IsNullOrEmpty(wDECENAS) & wCENTENAS == "CIENTO ")
                {
                    wCENTENAS = "CIEN ";
                }
                wCANT = wCENTENAS + wDECENAS + wUNIDADES;
                if (wCANT.Length != 0)
                {
                    wCANT_FIN = wCANT_FIN + wCANT;
                    if (wCICLO == 3)
                    {
                        wCANT_FIN = wCANT_FIN + "MILLONES ";
                    }
                    if (wCICLO == 6)
                    {
                        wCANT_FIN = wCANT_FIN + "MIL ";
                    }
                }
            }
            wCANT_FIN = "(" + wCANT_FIN + wCENT;
            return wCANT_FIN;
        }

        //public static void Envia(string Destino, string Asunto="", string Mensaje="", string Adjunto="")
        //{
        //    if (Destino.Equals(""))
        //    {
        //        MessageBox.Show("La dirección de correo no es válida");
        //    }
        //    else
        //    {
        //        Microsoft.Office.Interop.Outlook.Application olkApp1 = new Microsoft.Office.Interop.Outlook.Application();
        //        Microsoft.Office.Interop.Outlook.MailItem eMail = (MailItem)olkApp1.CreateItem(OlItemType.olMailItem);
        //        eMail.Subject = Asunto;
        //        eMail.To = Destino;
        //        eMail.Body = Mensaje;
        //        if (!Adjunto.Equals("")) eMail.Attachments.Add(@"C:\ARCHIVOS\" + Adjunto + ".PDF", Outlook.OlAttachmentType.olByValue, Type.Missing, Type.Missing);
        //        eMail.Importance = Outlook.OlImportance.olImportanceLow;
        //        ((Outlook._MailItem)eMail).Send();
        //    }
        //}

        public static string VC(Object Dato, string Tipo = "s", Int16 Dec = 2)
        {
            string Resp = "";
            if (!Dato.ToString().Equals(""))
            {
                switch (Tipo)
                {
                    case "s":
                        Resp = Dato.ToString();
                        break;
                    case "f":
                        Resp = Convert.ToDateTime(Dato).ToString("dd-MMM-yyyy").Replace(".", "").ToUpper();
                        break;
                    case "n":
                        switch (Dec)
                        {
                            case 0:
                                Resp = Convert.ToDouble(Dato).ToString("#,##0");
                                break;
                            case 1:
                                Resp = Convert.ToDouble(Dato).ToString("#,##0.0");
                                break;
                            case 2:
                                Resp = Convert.ToDouble(Dato).ToString("#,##0.00");
                                break;
                        }
                        break;
                }
            }
            return Resp;
        }

        public static string Valor(string Dato, bool Espacio = true)
        {
            Dato.Trim();
            string Val = "";
            string Signo = "";
            if (Dato.Equals(""))
            {
                return "";
            }
            else
            {
                for (Int16 Re = 0; Re < Dato.Length; Re++)
                {
                    switch (Dato.Substring(Re, 1))
                    {
                        case "1":
                        case "2":
                        case "3":
                        case "4":
                        case "5":
                        case "6":
                        case "7":
                        case "8":
                        case "9":
                        case "0":
                        case ".":
                            Val += Dato.Substring(Re, 1);
                            break;
                        case "-":
                            Signo = "-";
                            break;
                        case " ":
                            if (Espacio) goto salir;
                            break;
                    }
                }
            salir:
                Val = Signo + Val;
                if (Val.Equals("-")) Val = "";
                return Val;
            }
        }

        public static string FechaE(string Dato)
        {
            string FE;
            string[] Col = { "", "", "" };
            Int16 Co = 0;
            for (Int16 Ca = 0; Ca < Dato.Length; Ca++)
            {
                if (Dato.Substring(Ca,1)=="/")
                {
                    Co += 1;
                }
                else
                {
                    Col[Co] += Dato.Substring(Ca, 1);
                }
            }
            FE = Col[1] + "/" + Col[0] + "/" + Col[2];
            if (!Funciones.IsDate(FE)) FE = "";
            return FE;
        }

        public static double Ajusta(object Valor)
        {
            double nCifra = Convert.ToDouble(Valor);
            double nEntero = Math.Round(nCifra, 0);
            double nDifEnt = nCifra - nEntero;
            double nNumDec = 0;
            if (nDifEnt < 0)
            {
                nEntero = nEntero - 1;
                nDifEnt = nCifra - nEntero;
            }
            if (nEntero <= 15)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
                if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
                if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
                if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
                if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
                if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
                if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
                if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
                if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.80;
            }
            else if (nEntero > 15 && nEntero <= 100)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
                if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
                if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
            }
            else
            {
                if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.99;
            }
            return nEntero + nNumDec;
        }

        public static double CostoP(string CVEART)
        {
            double CP = 0;
            double Existen = 0;
            double Cant = 0;
            double FacXSuc = 0;
            double Costo;
            SqlDataReader TB;
            TB = BD.Tabla("SELECT SI_CVESUC,SI_COSTO1,SI_COSTO2,SI_COSTO3,SI_COSTO4,SI_EXIMAY+SI_EXISUP,SI_FACTOR,SI_CVEART,KA_PRIEPS,KA_PORIVA FROM INVESUC,KARTICULOS WHERE SI_CVEART='"+CVEART+"' AND SI_CVEART=KA_CVEART");
            while (TB.Read())
            {
                Cant = Convert.ToDouble(TB.GetValue(5));
                Existen += Cant;
                FacXSuc = Convert.ToDouble(TB.GetValue(6));
                Costo = Convert.ToDouble(TB.GetValue(3)) * FacXSuc;
                if (Costo == 0) Costo = Convert.ToDouble(TB.GetValue(4));
                if (Costo == 0) Costo = Convert.ToDouble(TB.GetValue(1)) * FacXSuc;
                if (Costo == 0) Costo = Convert.ToDouble(TB.GetValue(2));
                Costo = Costo * (1 + Convert.ToDouble(TB.GetValue(8)) / 100) * (1 + Convert.ToDouble(TB.GetValue(9)) / 100);
                CP += Costo * Cant;
            }
            TB.Close();
            if (Existen > 0) CP = CP / Existen;
            return CP;
        }

        public static void DG(DataGridView dgr)
        {
            if (dgr.Rows.Count > 0) dgr.Rows[0].Selected = false;
        }

        public static string Encripta(string Origen)
        {
            return Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(Origen));
        }

        public static string DesEncripta(this string _cadenaAdesencriptar)
        {
            string result = string.Empty;
            byte[] decryted = Convert.FromBase64String(_cadenaAdesencriptar);
            //result = System.Text.Encoding.Unicode.GetString(decryted, 0, decryted.ToArray().Length);
            result = System.Text.Encoding.Unicode.GetString(decryted);
            return result;
        }

        public static void ScanFF(ref TextBox Escaneo, ref TextBox RFC, ref TextBox Importe, ref TextBox FolioF)
        {
            Escaneo.Text = Escaneo.Text.Replace("_", "/").ToUpper();
            Escaneo.Text = Escaneo.Text.Replace("AMPÑ", "").Replace("RE¿", "/RE¿").Replace("//RE¿", "/RE¿");
            Int32 Postt = Escaneo.Text.IndexOf("/TT");
            Int32 Posid = Escaneo.Text.IndexOf("/ID");
            if (Escaneo.Text.StartsWith("HTTPS") | Escaneo.Text.StartsWith("/ID"))
            {
                Int32 Posre = Escaneo.Text.IndexOf("/RE");
                Int32 Posfe = Escaneo.Text.IndexOf("/FE");
                RFC.Text = Escaneo.Text.Substring(Posre + 4, 13).Replace("/", "");
                if (Posfe > Postt)
                {
                    Importe.Text = Convert.ToDouble(Escaneo.Text.Substring(Postt + 4, Posfe - Postt - 4)).ToString();
                }
                else
                {
                    Importe.Text = Convert.ToDouble(Escaneo.Text.Substring(Postt + 4, Escaneo.Text.Length - Postt - 4)).ToString();
                }
                FolioF.Text = Escaneo.Text.Substring(Posid + 4, 36).Replace("'", "-").ToUpper().Replace("/", "");
                if (Variables.Base.StartsWith("PV")) FolioF.Text = FolioF.Text.Replace("-", "");
            }
            else
            {
                RFC.Text = Escaneo.Text.Substring(4, 13).Replace("/", "");
                Importe.Text = Convert.ToDouble(Escaneo.Text.Substring(Postt + 4, Posid - Postt - 4).Replace("/", "")).ToString();
                FolioF.Text = Escaneo.Text.Substring(Posid + 4, 36).Replace("'", "-").ToUpper().Replace("/", "");
            }
            Escaneo.Text = "";
        }


        public static bool Conecta(string IP)
        {
            Ping Ping = new Ping();
            try
            {
                if (Ping.Send(IP, 1000).Status == IPStatus.Success)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }



        //public static async Task EnvWeb(string Cve, string Cadena, Int16 Tipo)
        //{
        //    var url = "http://" + Variables.IPWeb + ":3002/insertChange";
        //    var content = new StringContent("{\"idStore\":\"" + Cve + "\", \"query\":\"" + Cadena.Replace("\r\n", "; ") + "\", \"typeRequest\":\"" + Tipo + "\"}", Encoding.UTF8, "application/json");
        //    using (var client = new HttpClient())
        //    {
        //        try
        //        {
        //            var response = await client.PostAsync(url, content);
        //            var responseString = await response.Content.ReadAsStringAsync();
        //            Console.WriteLine($"Response: {responseString}");
        //            if (responseString.IndexOf("Error") > 0) Variables.Error = true; else Variables.Error = false;
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Web: {ex.Message}");
        //            Variables.Error = true;
        //        }
        //    }
        //    if (Variables.Error)
        //    {
        //        string Archivo = @"C:\REPORTES\SQL\" + Cve + "_" + DateTime.Now.ToString("dd-MM-yy_HH-mm-ss") + ".sql";
        //        using (System.IO.StreamWriter Reporte = new System.IO.StreamWriter(new FileStream(Archivo, FileMode.Create), Encoding.Unicode))
        //        {
        //            Reporte.WriteLine(Cadena);
        //        }
        //    }
        //}

        public static async Task EnvWeb(string Cve, string Cadena, Int16 Tipo)
        {
            var url = "http://" + Variables.IPWeb + ":3002/insertChange";
            Cadena = Cadena.Replace("\r\n", "; ");
            var content = new StringContent("{\"idStore\":\"" + Cve + "\", \"query\":\"" + Cadena + "\", \"typeRequest\":\"" + Tipo + "\"}", Encoding.UTF8, "application/json");
            using (var client = new HttpClient())
            {
                try
                {
                    var response = await client.PostAsync(url, content);
                    var responseString = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Response: {responseString}");
                    if (responseString.IndexOf("Error") > 0) Variables.Error = true; else Variables.Error = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Web: {ex.Message}");
                    Variables.Error = true;
                }
            }
            if (Variables.Error)
            {
                string Archivo = @"C:\TSuc\" + Cve + "_" + DateTime.Now.ToString("dd-MM-yy_HH-mm-ss") + ".sql";
                using (System.IO.StreamWriter Reporte = new System.IO.StreamWriter(new FileStream(Archivo, FileMode.Create), Encoding.Unicode))
                {
                    Reporte.WriteLine(Cadena);
                }
            }
            else
            {
                MessageBox.Show("SE ENVIO LA INFORMACION A LA SUCURSAL");
            }
        }

    }
}
