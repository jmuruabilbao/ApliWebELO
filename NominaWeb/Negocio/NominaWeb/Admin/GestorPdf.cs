using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using NominaWeb.WsNomina;
using System.Data.Odbc;
using System.Reflection;
using System.Data.SqlClient;
using System.Data.OleDb;
using iTextSharp.text.pdf;
using System.IO;

namespace NominaWeb
{
    public class GestorPdf
    {
        public readonly static string[] Months = { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" };
        
        public string GetPdfTrabajador(ManagerNomina _mn, string CodEmpr, string CodTrab, int Anio, string FechMode)
        {
            string _rdo = "";
            string _rutaTmp = _mn.login_datos.instalacion_datos.RutaTmp + "\\";

            string Hacienda = new Hacienda10T().GetHacienda(_mn, CodEmpr, CodTrab, Anio);
            Hacienda = "00";
            PdfStamper pdfStamper = null;
            try
            {
                string ruta = "";
                if (Hacienda == "48") ruta = _rutaTmp + "10-TEurCas.pdf";
                if (Hacienda == "00") ruta = _rutaTmp + "10-TEstatal.pdf";


                PdfReader pdfReader = new PdfReader(ruta);
                PdfReader.unethicalreading = true;


                string rutaFinal = _rutaTmp + CodEmpr + CodTrab + "_10T.pdf";
                //Guardo el pdf relleno
                pdfStamper = new PdfStamper(pdfReader, new FileStream(rutaFinal, FileMode.Create));

                AcroFields pdfFormFields = pdfStamper.AcroFields;
                
                //pdfStamper.SetEncryption(
                //    // null user password => users can open document __without__ pasword
                //    System.Text.Encoding.UTF8.GetBytes("12345"),
                //    // owner password => required to __modify__ document/permissions        
                //    System.Text.Encoding.UTF8.GetBytes("ownerPassword"),
                //    // bitwise or => see iText API for permission parameter:
                //    // http://api.itextpdf.com/itext/com/itextpdf/text/pdf/PdfWriter.html
                //    PdfWriter.ALLOW_PRINTING | PdfWriter.ALLOW_COPY,
                //    // encryption level also in documentation referenced above        
                //    PdfWriter.ENCRYPTION_AES_128
                //);

                // rellenar cada campo del PDF dependiendo de cual estemos editando
                pdfFormFields = TipoPDF(_mn, pdfFormFields, CodEmpr, CodTrab, Anio, FechMode, Hacienda);

                _rdo = CodEmpr + CodTrab + "_10T.pdf";

                //para que sea editable: false
                pdfStamper.FormFlattening = true;

                pdfStamper.Close();
            }
            catch(Exception ex)
            {
                _rdo = "";
            }
            finally
            {
                if (pdfStamper != null)
                {
                    pdfStamper.Close();
                }
            }

            return _rdo;
        }

        public AcroFields TipoPDF(ManagerNomina _mn, AcroFields _este, string CodEmpr, string CodTrab, int Agno, string FechMode, string Hacienda)
        {
            Hacienda10T.Casillas _Linea = new Hacienda10T.Casillas();


            if (Hacienda == "48") // MODELO 10-T BIZKAIA
            {
                Hacienda10T _DatosCabecera = new Hacienda10T().DatosCabecera(_mn, CodEmpr, CodTrab);

                //RELLENAR CAMPOS

                _este.SetField("Botón18", "");                             // 01 botón de limpiar
                _este.SetField("Texto16", Agno.ToString());                            // 02
                _este.SetField("Texto17", _DatosCabecera.DniTrabajador);    // 03
                _este.SetField("Texto18", _DatosCabecera.NombreCompleto);   // 04
                _este.SetField("Texto19", _DatosCabecera.DescProvTrab);     // 05
                _este.SetField("Texto20", _DatosCabecera.CIF);              // 06
                _este.SetField("Texto21", _DatosCabecera.RazonSocial);      // 07 
                _este.SetField("Texto22", _DatosCabecera.DescProvEmpr);     // 08
                _este.SetField("Texto23", _DatosCabecera.DniRepre);         // 09
                _este.SetField("Texto24", _DatosCabecera.NombreRepresen);   // 10
                _este.SetField("Texto25", _DatosCabecera.CargoRepresen);    // 11

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "", "A", "", "", " AND (TIPORETRIBUCION = 'D' OR TIPORETRIBUCION = 'I') ");

                _este.SetField("Texto26", _Linea.ImporteIntegro.ToString());    // 12 CASILLA 1
                _este.SetField("Texto27", _Linea.ImporteNoIntegrar.ToString()); // 13 CASILLA 2
                _este.SetField("Texto28", _Linea.ImporteIntegrar.ToString());   // 14 CASILLA 3
                _este.SetField("Texto29", _Linea.ImporteRetenido.ToString());   // 15 CASILLA 4
                _este.SetField("Texto30", ""); // 16 CASILLA 05
                _este.SetField("Texto31", ""); // 17 CASILLA 06
                _este.SetField("Texto32", ""); // 18 CASILLA 07
                _este.SetField("Texto33", ""); // 19 CASILLA 08
                _este.SetField("Texto34", ""); // 20 CASILLA 09
                _este.SetField("Texto35", ""); // 21 CASILLA 10
                _este.SetField("Texto36", ""); // 22 CASILLA 11
                _este.SetField("Texto37", ""); // 23 CASILLA 12

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "E", "", "", "", "");
                _este.SetField("Texto38", _Linea.ImporteIntegro); // 24 /ASILLA 13

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "E", "", "", "S", "");
                _este.SetField("Texto39", _Linea.ImporteRetenido); // 25 CASILLA 14

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "E", "", "", "N", "");
                _este.SetField("Texto40", _Linea.ImporteRetenido); // 26 CASILLA 15

                _este.SetField("Texto41", ""); // 27 CASILLA 16
                _este.SetField("Texto42", ""); // 28 CASILLA 17
                _este.SetField("Texto43", ""); // 29 CASILLA 18
                _este.SetField("Texto44", ""); // 30 CASILLA 19
                _este.SetField("Texto45", ""); // 31 CASILLA 20
                _este.SetField("Texto46", ""); // 32 CASILLA 21
                _este.SetField("Texto47", ""); // 33 CASILLA 22
                _este.SetField("Texto48", ""); // 34 CASILLA 23
                _este.SetField("Texto49", ""); // 35 CASILLA 24

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "", "L", "01", "", "");
                _este.SetField("Texto50", _Linea.ImporteIntegro); // 36 CASILLA 25

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "", "L", "05", "", "");
                _este.SetField("Texto51", _Linea.ImporteIntegro); // 37 CASILLA 26

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "", "L", "", "", " AND SUBCLAVE <> '01' AND SUBCLAVE <> '05' ");
                _este.SetField("Texto52", _Linea.ImporteIntegro); // 38 CASILLA 27

                _este.SetField("Texto53", ""); // 39 CASILLA 28
                _este.SetField("Texto55", ""); // 40 CASILLA 29
                _este.SetField("Texto56", ""); // 41 CASILLA 30
                _este.SetField("Texto57", ""); // 42 CASILLA 31
                _este.SetField("Texto58", ""); // 43 CASILLA 32
                _este.SetField("Texto59", ""); // 44 CASILLA 33
                _este.SetField("Texto60", ""); // 45 CASILLA 34
                _este.SetField("Texto61", ""); // 46 CASILLA 35
                _este.SetField("Texto62", ""); // 47 CASILLA 36
                _este.SetField("Texto64", ""); // 48 CASILLA 37
                _este.SetField("Texto65", ""); // 49 CASILLA 38
                _este.SetField("Texto66", ""); // 50 CASILLA 39
                _este.SetField("Texto67", ""); // 51 CASILLA 40
                _este.SetField("Texto68", ""); // 52 CASILLA 41


                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "D", "K", "", "", "");
                _este.SetField("Texto69", _Linea.ImporteIntegro);   // 53 CASILLA 42
                _este.SetField("Texto70", _Linea.ImporteRetenido);  // 54 CASILLA 43

                _Linea = new Hacienda10T().DatosLinea(_mn, CodEmpr, CodTrab, Agno, "E", "K", "", "", "");
                _este.SetField("Texto71", _Linea.ImporteIntegro);   // 55 CASILLA 44
                _este.SetField("Texto72", _Linea.ImporteRetenido);  // 56 CASILLA 45

                _este.SetField("Texto73", _DatosCabecera.PoblaEmpre); // 57 POBLACION
                _este.SetField("Texto74", Convert.ToDateTime(FechMode).Day.ToString());     // 58 DIA
                _este.SetField("Texto75", Months[Convert.ToDateTime(FechMode).Month - 1]);  // 59 MES
                _este.SetField("Texto76", Convert.ToDateTime(FechMode).Year.ToString());    // 60 AÑO

            }
            else if(Hacienda == "00")
            {
                _este.SetField("dato.48",       "1");
                _este.SetField("dato.a.nif.3",  "2");
                _este.SetField("dato.a.nif.4",  "3");
                _este.SetField("dato.49",       "4");
                _este.SetField("dato.1",        "5");
                _este.SetField("dato.nif.2",    "6");
                _este.SetField("dato.nif.3",    "7");
                _este.SetField("dato.50",       "8");
                _este.SetField("dato.51",       "9");
                _este.SetField("dato.52",       "10");
                _este.SetField("dato.53",       "11");
                _este.SetField("dato.54",       "12");
                _este.SetField("dato.55",       "13");
                _este.SetField("dato.56",       "14");
                _este.SetField("dato.57",       "15");
                _este.SetField("dato.58",       "16");
                _este.SetField("dato.59",       "17");
                _este.SetField("dato.60",       "18");
                _este.SetField("dato.61",       "19");
                _este.SetField("dato.62",       "20");
                _este.SetField("dato.63",       "21");
                _este.SetField("dato.64",       "22");
                _este.SetField("dato.65",       "23");
                _este.SetField("dato.66",       "24");
                _este.SetField("dato.67",       "25");
                _este.SetField("dato.68",       "26");
                _este.SetField("dato.69",       "27");
                _este.SetField("dato.70",       "28");
                _este.SetField("dato.71",       "29");
                _este.SetField("dato.72",       "30");
                _este.SetField("dato.73",       "31");
                _este.SetField("dato.74",       "32");
                _este.SetField("dato.75",       "33");
                _este.SetField("dato.76",       "34");
                _este.SetField("dato.77",       "35");
                _este.SetField("dato.78",       "36");
                _este.SetField("dato.79",       "37");
                _este.SetField("bot.reset",     "38");
                _este.SetField("acc.camposVerificados", "39");
                _este.SetField("contador.campos_dato",  "40");
                _este.SetField("contador.campos_nif",   "41");
                _este.SetField("contador.campos_ccc",   "42");
                _este.SetField("contador.campos_fecha", "43");
                _este.SetField("acc.campoInicial.0",    "44");
                _este.SetField("acc.codigoModelo",      "45");
            }
            return _este;
        }
        
        public GestorPdf()
        {

        }

        #region MODELO INDEFINIDO
        //_este.SetField("MODELO", "1");
        //_este.SetField("ID_EMPR", "2");
        //_este.SetField("Texto4", "3");
        //_este.SetField("Texto5", "4");
        //_este.SetField("Texto6", "5");
        //_este.SetField("Texto7", "6");
        //_este.SetField("Texto8", "7");
        //_este.SetField("Texto9", "8");
        //_este.SetField("Texto10", "9");
        //_este.SetField("Texto13", "10");
        //_este.SetField("Texto14", "11");
        //_este.SetField("Texto19", "12");
        //_este.SetField("REG_CCC", "13");
        //_este.SetField("PRV_CCC", "14");
        //_este.SetField("NUM_CCC", "15");
        //_este.SetField("DC_CCC", "16");
        //_este.SetField("Texto3331", "17");
        //_este.SetField("Texto3441", "18");
        //_este.SetField("DEN_PAISCT", "19");
        //_este.SetField("COD_PAISCT", "20");
        //_este.SetField("DEN_MUNCT", "21");
        //_este.SetField("COD_MUNCT", "22");
        //_este.SetField("NOM_TRA", "23");
        //_este.SetField("APE1_TRA", "24");
        //_este.SetField("APE2_TRA", "25");
        //_este.SetField("NIFNIE_TRA", "26");
        //_este.SetField("FX_NAC_TRA", "27");
        //_este.SetField("NUM_NASS", "28");
        //_este.SetField("PRV_NASS", "29");
        //_este.SetField("DC_NASS", "30");
        //_este.SetField("DEN_NVFOR", "31");
        //_este.SetField("COD_NVFOR", "32");
        //_este.SetField("DEN_NACTRA", "33");
        //_este.SetField("COD_NACTRA", "34");
        //_este.SetField("DEN_MUNDO", "35");
        //_este.SetField("COD_MUNDO", "36");
        //_este.SetField("DEN_PAISDO", "37");
        //_este.SetField("COD_PAISDO", "38");
        //_este.SetField("Texto6851", "39");
        //_este.SetField("Texto67", "40");
        //_este.SetField("Texto69", "41");
        //_este.SetField("DEN_OCUP", "42");
        //_este.SetField("Texto 16", "43");
        //_este.SetField("Texto 17", "44");
        //_este.SetField("Texto 18", "45");
        //_este.SetField("Texto 19", "46");
        //_este.SetField("Texto verificación 20", "47");
        //_este.SetField("Texto 21", "48");
        //_este.SetField("Texto 22a", "49");
        //_este.SetField("Texto 22", "50");
        //_este.SetField("Texto 24", "51");
        //_este.SetField("Texto 23", "52");
        //_este.SetField("Texto 25", "53");
        //_este.SetField("Texto 26", "54");
        //_este.SetField("Texto 27", "55");
        //_este.SetField("Texto 28", "56");
        //_este.SetField("Texto 29", "57");
        //_este.SetField("Texto Botón 3", "58");
        //_este.SetField("Texto 30", "59");
        //_este.SetField("BOTON_TIPOJORNADA", "60");
        //_este.SetField("FIN_JORN_COMPLETA", "61");
        //_este.SetField("HORAS_COMPLETA", "62");
        //_este.SetField("INI_JORN_COMPLETA", "63");
        //_este.SetField("HOR_JOR_HH", "64");
        //_este.SetField("HOR_JOR_MM", "65");
        //_este.SetField("BOTON_JORN", "66");
        //_este.SetField("DIST_JORN_PARCIAL", "67");
        //_este.SetField("BOTON_JORN_PARCIALHC", "68");
        //_este.SetField("NUMPAGINA_1", "69");
        //_este.SetField("FX_INICIO", "70");
        //_este.SetField("Texto 38", "71");
        //_este.SetField("Texto 39", "72");
        //_este.SetField("Texto 40", "73");
        //_este.SetField("Texto 41", "74");
        //_este.SetField("Texto 42", "75");
        //_este.SetField("Texto 43 a", "76");
        //_este.SetField("Texto 43 b", "77");
        //_este.SetField("BOTON_REL1", "78");
        //_este.SetField("Texto 44", "79");
        //_este.SetField("BOTON_REL2", "80");
        //_este.SetField("Texto 45", "81");
        //_este.SetField("Texto 46", "82");
        //_este.SetField("Texto 47", "83");
        //_este.SetField("Texto 48", "84");
        //_este.SetField("NOM_TRAR", "85");
        //_este.SetField("APE1_TRAR", "86");
        //_este.SetField("Texto 49", "87");
        //_este.SetField("APE2_TRAR", "88");
        //_este.SetField("Texto2", "89");
        //_este.SetField("Texto 50", "90");
        //_este.SetField("Texto 51", "91");
        //_este.SetField("Texto 52", "92");
        //_este.SetField("Texto 53", "93");
        //_este.SetField("Texto 54", "94");
        //_este.SetField("Texto 56", "95");
        //_este.SetField("Texto 55", "96");
        //_este.SetField("Texto 59", "97");
        //_este.SetField("Texto 57", "98");
        //_este.SetField("Texto 58", "99");
        //_este.SetField("NUMPAGINA_2", "100");
        //_este.SetField("PAG_CLAU10", "101");
        //_este.SetField("PAG_CLAU20", "102");
        //_este.SetField("BOTON_CLA1", "103");
        //_este.SetField("PAG_CLAU30", "104");
        //_este.SetField("PAG_CLAU40", "105");
        //_este.SetField("PAG_CLAU50", "106");
        //_este.SetField("PAG_CLAU60", "107");
        //_este.SetField("PAG_CLAU70", "108");
        //_este.SetField("PAG_CLAU80", "109");
        //_este.SetField("PAG_CLAU90", "110");
        //_este.SetField("PAG_CLAU100", "111");
        //_este.SetField("PAG_CLAU110", "112");
        //_este.SetField("PAG_CLAU120", "113");
        //_este.SetField("PAG_CLAU130", "114");
        //_este.SetField("PAG_CLAU140", "115");
        //_este.SetField("PAG_CLAU145", "116");
        //_este.SetField("PAG_CLAU147", "117");
        //_este.SetField("PAG_CLAU150", "118");
        //_este.SetField("PAG_CLAU160", "119");
        //_este.SetField("NUMPAGINA_3", "120");
        //_este.SetField("BOTON_PLANA1", "121");
        //_este.SetField("BOTON_TPCON1", "122");
        //_este.SetField("BOTON_PAE1", "123");
        //_este.SetField("NUMPAGINA_4", "124");
        //_este.SetField("Texto  verificación 60", "125");
        //_este.SetField("Texto 61", "126");
        //_este.SetField("BOTON_DISC1", "127");
        //_este.SetField("Texto 62aaa", "128");
        //_este.SetField("Texto 62", "129");
        //_este.SetField("NUMPAGINA_5", "130");
        //_este.SetField("Texto  verificación 61", "131");
        //_este.SetField("Texto 63", "132");
        //_este.SetField("Texto 64", "133");
        //_este.SetField("Texto 65", "134");
        //_este.SetField("Texto 66", "135");
        //_este.SetField("Texto 67", "136");
        //_este.SetField("Texto 68", "137");
        //_este.SetField("NUMPAGINA_6", "138");
        //_este.SetField("Texto  verificación 69", "139");
        //_este.SetField("Texto 70", "140");
        //_este.SetField("Texto 71", "141");
        //_este.SetField("BOTON_ENCL", "142");
        //_este.SetField("BOTON_DISC2", "143");
        //_este.SetField("NUMPAGINA_7", "144");
        //_este.SetField("Texto verificación 72", "145");
        //_este.SetField("Texto  verificación 73", "146");
        //_este.SetField("Texto verificación 74", "147");
        //_este.SetField("Texto verificación 75", "148");
        //_este.SetField("BOTON_EMPR1", "149");
        //_este.SetField("Texto verificación 76", "150");
        //_este.SetField("Texto verificación 77", "151");
        //_este.SetField("Texto  verificación 78", "152");
        //_este.SetField("BOTON_EMPR2", "153");
        //_este.SetField("BOTON_EMPR3", "154");
        //_este.SetField("NUMPAGINA_8", "155");
        //_este.SetField("Texto verificación 79", "156");
        //_este.SetField("BOTON_REDU1", "157");
        //_este.SetField("Texto 80", "158");
        //_este.SetField("Texto 81", "159");
        //_este.SetField("NUMPAGINA_9", "160");
        //_este.SetField("Texto verificación 82", "161");
        //_este.SetField("Texto 83", "162");
        //_este.SetField("Texto 84", "163");
        //_este.SetField("NUMPAGINA_10", "164");
        //_este.SetField("Texto verificación 85", "165");
        //_este.SetField("BOTON_COM1", "166");
        //_este.SetField("BOTON_VINFO", "167");
        //_este.SetField("Texto 86", "168");
        //_este.SetField("Texto 87", "169");
        //_este.SetField("BOTON_POR1", "170");
        //_este.SetField("Texto 88", "171");
        //_este.SetField("NUMPAGINA_11", "172");
        //_este.SetField("Texto verificación 89", "173");
        //_este.SetField("BOTON_BON1", "174");
        //_este.SetField("Texto 90", "175");
        //_este.SetField("BOTON_EXCL", "176");
        //_este.SetField("Texto 90 A", "177");
        //_este.SetField("BOTON_INS", "178");
        //_este.SetField("Texto 91", "179");
        //_este.SetField("BOTON_VICT", "180");
        //_este.SetField("Texto 92", "181");
        //_este.SetField("NUMPAGINA_12", "182");
        //_este.SetField("Texto verificación 93", "183");
        //_este.SetField("Texto 94888888", "184");
        //_este.SetField("Texto 94", "185");
        //_este.SetField("BOTON_EX44", "186");
        //_este.SetField("IND_EIN44", "187");
        //_este.SetField("IND_MEN44", "188");
        //_este.SetField("Texto 95", "189");
        //_este.SetField("NUMPAGINA_13", "190");
        //_este.SetField("Texto verificación 96", "191");
        //_este.SetField("Texto verificación 98", "192");
        //_este.SetField("Texto verificación 97", "193");
        //_este.SetField("BOTON_MAY", "194");
        //_este.SetField("Texto 99", "195");
        //_este.SetField("NUMPAGINA_14", "196");
        //_este.SetField("Texto  verificación 100", "197");
        //_este.SetField("NUMPAGINA_15", "198");
        //_este.SetField("Texto verificación 101", "199");
        //_este.SetField("NUMPAGINA_16", "200");
        //_este.SetField("Texto  verificación 102", "201");
        //_este.SetField("NUMPAGINA_17", "202");
        //_este.SetField("Texto  verificación 103", "203");
        //_este.SetField("Texto  verificación 104", "204");
        //_este.SetField("Texto  verificación 105", "205");
        //_este.SetField("Texto 106", "206");
        //_este.SetField("Texto 107", "207");
        //_este.SetField("Texto verificación 108", "208");
        //_este.SetField("Texto  verificación 109", "209");
        //_este.SetField("texto  verificación 110", "210");
        //_este.SetField("Texto  verificación 111", "211");
        //_este.SetField("Texto 113", "212");
        //_este.SetField("Texto  verificación 112", "213");
        //_este.SetField("Texto  verificación 114", "214");
        //_este.SetField("Texto  verificación 115", "215");
        //_este.SetField("Casilla de verificación 21 Octubre bis", "216");
        //_este.SetField("NUMPAGINA_18", "217");
        //_este.SetField("TEXTOCasilla de verificación8", "218");
        //_este.SetField("Texto69360", "219");
        //_este.SetField("Texto70", "220");
        //_este.SetField("Texto72", "221");
        //_este.SetField("Texto88", "222");
        //_este.SetField("NUMPAGINA_19", "223");
        //_este.SetField("Texto de verificación 102bis", "224");
        //_este.SetField("BOTON_OTR", "225");
        //_este.SetField("NUMPAGINA_20", "226");
        //_este.SetField("Texto  verificación 116", "227");
        //_este.SetField("Texto verificación 117", "228");
        //_este.SetField("Texto verificación 118", "229");
        //_este.SetField("Texto de verificación 127", "230");
        //_este.SetField("BOTON_REDUCONV", "231");
        //_este.SetField("Texto 119", "232");
        //_este.SetField("FXCONVE", "233");
        //_este.SetField("Texto  verificación 120", "234");
        //_este.SetField("Texto verificación 121", "235");
        //_este.SetField("Texto 122", "236");
        //_este.SetField("Texto 123", "237");
        //_este.SetField("Texto 124a", "238");
        //_este.SetField("Texto 124", "239");
        //_este.SetField("Texto 125", "240");
        //_este.SetField("Texto 126", "241");
        //_este.SetField("NUMPAGINA_21", "242");
        //_este.SetField("Texto 128", "243");
        //_este.SetField("Texto 129", "244");
        //_este.SetField("Texto 130", "245");
        //_este.SetField("Texto 131", "246");
        //_este.SetField("Texto 132", "247");
        //_este.SetField("Texto 133", "248");
        //_este.SetField("Texto 134", "249");
        //_este.SetField("Texto 135", "250");
        //_este.SetField("Texto 136", "251");
        //_este.SetField("Texto 137", "252");
        //_este.SetField("Texto 138", "253");
        //_este.SetField("Texto 139", "254");
        //_este.SetField("Texto 140", "255");
        //_este.SetField("Texto 141", "256");
        //_este.SetField("Texto 142", "257");
        //_este.SetField("Texto 143", "258");
        //_este.SetField("Texto 144", "259");
        //_este.SetField("Texto 145", "260");
        //_este.SetField("Texto 146", "261");
        //_este.SetField("Texto 147", "262");
        //_este.SetField("Texto 148", "263");
        //_este.SetField("Texto 149", "264");
        //_este.SetField("Texto 150", "265");
        //_este.SetField("Texto 151", "266");
        //_este.SetField("Texto 152", "267");
        //_este.SetField("Texto 153", "268");
        //_este.SetField("Texto 154", "269");
        //_este.SetField("Texto 155", "270");
        //_este.SetField("Texto 156", "271");
        //_este.SetField("Texto 157", "272");
        //_este.SetField("Texto 158", "273");
        //_este.SetField("Texto 159", "274");
        //_este.SetField("NUMPAGINA_22", "275");
        #endregion
    }
}