using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using NominaWeb;

namespace NominaWeb
{
    public class Conceptos
    {
        #region get/set
     //   public int ID { get; set; }
     //   public string CODEMPRESA { get; set; }
     //   public int CODCONCEPTO { get; set; }
     //   public string DESCCONC { get; set; }
     //   public string DESCCONC2 { get; set; }
     //   public string DESCCONCR { get; set; }
     //   public string TIPOCALC { get; set; }
     //   public string GRUPOEX { get; set; }
     //   public string CONVENIO { get; set; }
     //   public string DEVENGO { get; set; }
     //   public string DEDUCCION { get; set; }
     //   public string JORNADA { get; set; }
     //   public string TIPODED { get; set; }
     //   public string IMPCANTE { get; set; }
     //   public string IMPCANTO { get; set; }
     //   public string IMPIMPE { get; set; }
     //   public string IMPIMPO { get; set; }
     //   public string IMPTOTE { get; set; }
     //   public string IMPTOTO { get; set; }
     //   public string INTANT { get; set; }
     //   public string INTCTA { get; set; }
     //   public string INTVAC { get; set; }
     //   public string INTINDE { get; set; }
     //   public string INTART68 { get; set; }
     //   public string INTGARE { get; set; }
     //   public string INTGARA { get; set; }
     //   public string INTGARM { get; set; }
     //   public string INTGARSAL { get; set; }
     //   public string ATRASOS { get; set; }
     //   public string DTOCC { get; set; }
     //   public string DTOACC { get; set; }
     //   public string DTOHEFM { get; set; }
     //   public string DTOHEOT { get; set; }
     //   public int DTOIRPF { get; set; }
     //   public string DTORETRI { get; set; }
     //   public string DTOCTA { get; set; }
     //   public string DTODEV { get; set; }
     //   public string PAGA1 { get; set; }
     //   public decimal TPPAG1 { get; set; }
     //   public string PAGA2 { get; set; }
     //   public decimal TPPAG2 { get; set; }
     //   public string PAGA3 { get; set; }
     //   public decimal TPPAG3 {get; set; }
	    //public string PAGA4 { get; set; }
     //   public decimal TPPAG4 { get; set; }
     //   public string PAGA5 { get; set; }
     //   public decimal TPPAG5 { get; set; }
     //   public string PAGA6 { get; set; }
     //   public decimal TPPAG6 { get; set; }
     //   public string PAGA7 { get; set; }
     //   public decimal TPPAG7 { get; set; }
     //   public string PAGA8 { get; set; }
     //   public decimal TPPAG8 { get; set; }
     //   public string PERI1 { get; set; } 
     //   public string PERI2 { get; set; }
     //   public string PERI3 { get; set; } 
	    //public string PERI4 { get; set; } 
	    //public string PERI5 { get; set; } 
	    //public string PERI6 { get; set; } 
	    //public string PERI7 { get; set; } 
	    //public string PERI8 { get; set; } 
	    //public string PERI9 { get; set; } 
	    //public string PERI10 { get; set; } 
	    //public string PERI11 { get; set; }
     //   public string PERI12 { get; set; } 
	    //public DateTime FECVENCI { get; set; }
     //   public string FECVENCISTR { get; set; }

     //   public string TIPOCONC { get; set; } 
	    //public string PFECPAGO { get; set; } 
	    //public string PINIPROR { get; set; }
     //   public string PFINPROR { get; set; }
     //   public int PDIASPRORE { get; set; }
     //   public int PDIASPRORO { get; set; }
     //   public int PDIASNDEVE { get; set; }
     //   public int PDIASNDEVO { get; set; }
     //   public int PDIASLDEVE { get; set; }
	    //public int PDIASLDEVO { get; set; }
	    //public decimal PTPPAGAR { get; set; }
	    //public string PCALCULAR { get; set; }
     //   public int FORMACALC { get; set; }
	    //public string BASECOMPT { get; set; }
     //   public string CINDICESOCIO { get; set; } 
	    //public decimal PORCENSOCIO { get; set; }
	    //public int SOBRECONCSOCIO { get; set; }
	    //public int SOBREINDISOCIO { get; set; }
     //   public string CINDICEEVENT { get; set; } 
	    //public decimal PORCENEVENT { get; set; }
	    //public int SOBRECONCEVENT { get; set; }
	    //public int SOBREINDIEVENT { get; set; }
     //   public string PDEVSOCIO { get; set; } 
	    //public string PDEVEVENTUAL { get; set; } 
	    //public string DTOHORAANTICIPO { get; set; } 
	    //public string DTOHORACUOTA { get; set; } 
	    //public string PRORFINIQUITO { get; set; } 
	    //public string SUBFAMILIA { get; set; } 
	    //public string PDESGLOSE { get; set; } 
	    //public int CODIGOT84 { get; set; }

        #endregion

        #region NUEVO GET/SET/
        public int ID { get; set; }
        public int CODEMPRESA_ID { get; set; }
        public int CODCONCEPTO { get; set; }
        public string DESCRIPCION { get; set; }
        public string DESCREDUCIDA { get; set; }
        public string DESCRIPCION2 { get; set; }
        public string DESCREDUCIDA2 { get; set; }
        public int FAMILIA { get; set; }
        public int SUBFAMILIA { get; set; }
        public int CODCALCULO_ID { get; set; }
        public int TRATESPECIAL { get; set; }
        public string DECONVENIO { get; set; }
        public string DEVENGO  { get; set; }
        public string DEDUCCION { get; set; }
        public string TIPODEDUCCION { get; set; }
        public string JORNADA { get; set; }
        public string IMPRIMIRCANTIDAD { get; set; }
        public string IMPRIMIRIMPORTE { get; set; }
        public string IMPRIMIRTOTAL { get; set; }
        public int CASILLAROS { get; set; }
        public string INTERANTIG { get; set; }
        public string INTERCTACONVENIO { get; set; }
        public string INTERVACACIONES { get; set; }
        public string INTERINDEMNIZACION { get; set; }
        public string INTERGARENFERMEDAD { get; set; }
        public string INTERGARACCIDENTE { get; set; }
        public string INTERGARMATERNIDAD { get; set; }
        public string INTERGARSALARIAL { get; set; }
        public string INTERPAGA1 { get; set; }
        public string INTERPAGA2  { get; set; }
        public string INTERPAGA3  { get; set; }
        public string INTERPAGA4  { get; set; }
        public string INTERPAGA5  { get; set; }
        public string ATRASOS { get; set; }
        public string COTCONTCOMUNES { get; set; }
        public string COTACCIDENTES { get; set; }
        public string COTHHEEFMAYOR { get; set; }
        public string COTOTRASHHEE { get; set; }
        public string COTHHCOMPLEMENTARIAS { get; set; }
        public int T84CRACODIGO_ID { get; set; }
        public string CLAVE_ID { get; set; }
        public string SUBCLAVE_ID { get; set; }
        public string TIPORETRIBUCION { get; set; }
        public string REPERCUTIDO { get; set; }
        public string FIJOVARIABLE { get; set; }
        public int PFECPAGODIA { get; set; }
        public int PFECPAGOMES { get; set; }
        public string PINIPRORAGNOANTERIOR { get; set; }
        public int PINIPRORDIA { get; set; }
        public int PINIPRORMES { get; set; }
        public string PFINPRORAGNOANTERIOR { get; set; }
        public int PFINPRORDIA { get; set; }
        public int PFINPRORMES { get; set; }
        public int PDIASPRORMENSUAL { get; set; }
        public int PDIASPRORDIARIO { get; set; }
        public int PDIASNATUMENSUAL { get; set; }
        public int PDIASNATUDIARIO { get; set; }
        public decimal PTPPAGAR { get; set; }
        public string PDESGLOSAR { get; set; }

        #endregion

        public List<Conceptos> ListaMaestroConceptos(ManagerNomina _mn, string litwhere)
        {
            List<Conceptos> ListaRdo = new List<Conceptos>();
            string _s = "";
            int _id = 1;
            
            string Comando = "SELECT * FROM CONCEPTOS " + litwhere;
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Conceptos FilaRdo = new Conceptos();

                        FilaRdo.ID = _id++;
                        //FilaRdo.CODEMPRESA = "TODAS";
                        FilaRdo.CODCONCEPTO          = Convert.ToInt32(reader["CODCONCEPTO"]);
                        FilaRdo.DESCRIPCION          = Convert.ToString(reader["DESCRIPCION"]);
                        FilaRdo.DESCRIPCION2         = Convert.ToString(reader["DESCRIPCION2"]);
                        FilaRdo.DESCREDUCIDA         = Convert.ToString(reader["DESCREDUCIDA"]);
                        FilaRdo.DESCREDUCIDA2        = Convert.ToString(reader["DESCREDUCIDA2"]);
                        FilaRdo.FAMILIA              = reader["FAMILIA"]        != DBNull.Value ? Convert.ToInt32(reader["FAMILIA"]) : -1;
                        FilaRdo.SUBFAMILIA           = reader["SUBFAMILIA"]     != DBNull.Value ? Convert.ToInt32(reader["SUBFAMILIA"]) : -1;
                        FilaRdo.CODCALCULO_ID        = reader["CODCALCULO_ID"]  != DBNull.Value ? Convert.ToInt32(reader["CODCALCULO_ID"]) : -1;
                        FilaRdo.TRATESPECIAL         = reader["TRATESPECIAL"]   != DBNull.Value ? Convert.ToInt32(reader["TRATESPECIAL"]) : -1;
                        FilaRdo.DECONVENIO           = Convert.ToString(reader["DECONVENIO"]);
                        FilaRdo.DEVENGO              = Convert.ToString(reader["DEVENGO"]);
                        FilaRdo.DEDUCCION            = Convert.ToString(reader["DEDUCCION"]);
                        FilaRdo.TIPODEDUCCION        = Convert.ToString(reader["TIPODEDUCCION"]);
                        FilaRdo.JORNADA              = Convert.ToString(reader["JORNADA"]);
                        FilaRdo.IMPRIMIRCANTIDAD     = Convert.ToString(reader["IMPRIMIRCANTIDAD"]);
                        FilaRdo.IMPRIMIRIMPORTE      = Convert.ToString(reader["IMPRIMIRIMPORTE"]);
                        FilaRdo.IMPRIMIRTOTAL        = Convert.ToString(reader["IMPRIMIRTOTAL"]);
                        FilaRdo.CASILLAROS           = reader["CASILLAROS"] != DBNull.Value ? Convert.ToInt32(reader["CASILLAROS"]) : -1;
                        FilaRdo.INTERANTIG           = Convert.ToString(reader["INTERANTIG"]);
                        FilaRdo.INTERCTACONVENIO     = Convert.ToString(reader["INTERCTACONVENIO"]);
                        FilaRdo.INTERVACACIONES      = Convert.ToString(reader["INTERVACACIONES"]);
                        FilaRdo.INTERINDEMNIZACION   = Convert.ToString(reader["INTERINDEMNIZACION"]);
                        FilaRdo.INTERGARENFERMEDAD   = Convert.ToString(reader["INTERGARENFERMEDAD"]);
                        FilaRdo.INTERGARACCIDENTE    = Convert.ToString(reader["INTERGARACCIDENTE"]);
                        FilaRdo.INTERGARMATERNIDAD   = Convert.ToString(reader["INTERGARMATERNIDAD"]);
                        FilaRdo.INTERGARSALARIAL     = Convert.ToString(reader["INTERGARSALARIAL"]);
                        FilaRdo.INTERPAGA1           = Convert.ToString(reader["INTERPAGA1"]);
                        FilaRdo.INTERPAGA2           = Convert.ToString(reader["INTERPAGA2"]);
                        FilaRdo.INTERPAGA3           = Convert.ToString(reader["INTERPAGA3"]);
                        FilaRdo.INTERPAGA4           = Convert.ToString(reader["INTERPAGA4"]);
                        FilaRdo.INTERPAGA5           = Convert.ToString(reader["INTERPAGA5"]);
                        FilaRdo.ATRASOS              = Convert.ToString(reader["ATRASOS"]);
                        FilaRdo.COTCONTCOMUNES       = Convert.ToString(reader["COTCONTCOMUNES"]);
                        FilaRdo.COTACCIDENTES        = Convert.ToString(reader["COTACCIDENTES"]);
                        FilaRdo.COTHHEEFMAYOR        = Convert.ToString(reader["COTHHEEFMAYOR"]);
                        FilaRdo.COTOTRASHHEE         = Convert.ToString(reader["COTOTRASHHEE"]);
                        FilaRdo.COTHHCOMPLEMENTARIAS = Convert.ToString(reader["COTHHCOMPLEMENTARIAS"]);
                        FilaRdo.T84CRACODIGO_ID      = reader["T84CRACODIGO_ID"] != DBNull.Value ? Convert.ToInt32(reader["T84CRACODIGO_ID"]) : -1;
                        FilaRdo.CLAVE_ID             = Convert.ToString(reader["CLAVE_ID"]);
                        FilaRdo.SUBCLAVE_ID          = Convert.ToString(reader["SUBCLAVE_ID"]);
                        FilaRdo.TIPORETRIBUCION      = Convert.ToString(reader["TIPORETRIBUCION"]);
                        FilaRdo.REPERCUTIDO          = Convert.ToString(reader["REPERCUTIDO"]);
                        FilaRdo.FIJOVARIABLE         = Convert.ToString(reader["FIJOVARIABLE"]);
                        FilaRdo.PFECPAGODIA          = reader["PFECPAGODIA"] != DBNull.Value ? Convert.ToInt32(reader["PFECPAGODIA"]) : -1;
                        FilaRdo.PFECPAGOMES          = reader["PFECPAGOMES"] != DBNull.Value ? Convert.ToInt32(reader["PFECPAGOMES"]) : -1;
                        FilaRdo.PINIPRORAGNOANTERIOR = Convert.ToString(reader["PINIPRORAGNOANTERIOR"]);
                        FilaRdo.PINIPRORDIA          = reader["PINIPRORDIA"] != DBNull.Value ? Convert.ToInt32(reader["PINIPRORDIA"]) : -1;
                        FilaRdo.PINIPRORMES          = reader["PINIPRORMES"] != DBNull.Value ? Convert.ToInt32(reader["PINIPRORMES"]) : -1;
                        FilaRdo.PFINPRORAGNOANTERIOR = Convert.ToString(reader["PFINPRORAGNOANTERIOR"]);
                        FilaRdo.PFINPRORDIA          = reader["PFINPRORDIA"]        != DBNull.Value ? Convert.ToInt32(reader["PFINPRORDIA"]) : -1;
                        FilaRdo.PFINPRORMES          = reader["PFINPRORMES"]        != DBNull.Value ? Convert.ToInt32(reader["PFINPRORMES"]) : -1;
                        FilaRdo.PDIASPRORMENSUAL     = reader["PDIASPRORMENSUAL"]   != DBNull.Value ? Convert.ToInt32(reader["PDIASPRORMENSUAL"]) : -1;
                        FilaRdo.PDIASPRORDIARIO      = reader["PDIASPRORDIARIO"]    != DBNull.Value ? Convert.ToInt32(reader["PDIASPRORDIARIO"]) : -1;
                        FilaRdo.PDIASNATUMENSUAL     = reader["PDIASNATUMENSUAL"]   != DBNull.Value ? Convert.ToInt32(reader["PDIASNATUMENSUAL"]) : -1;
                        FilaRdo.PDIASNATUDIARIO      = reader["PDIASNATUDIARIO"]    != DBNull.Value ? Convert.ToInt32(reader["PDIASNATUDIARIO"]) : -1;
                        FilaRdo.PTPPAGAR             = reader["PTPPAGAR"]           != DBNull.Value ? Convert.ToInt32(reader["PTPPAGAR"]) : -1;
                        FilaRdo.PDESGLOSAR           = Convert.ToString(reader["PDESGLOSAR"]);
                        
                        ListaRdo.Add(FilaRdo);
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return ListaRdo;
        }

        public List<Conceptos> ListaMaestroConceptosEmpresas(ManagerNomina _mn, string litwhere)
        {
            List<Conceptos> ListaRdo = new List<Conceptos>();
            string _s = "";
            int _id = 1;

            string Comando = "SELECT * FROM CONCEPTOSEMPRESA " + litwhere;
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Conceptos FilaRdo = new Conceptos();

                        FilaRdo.ID = _id++;
                        FilaRdo.CODEMPRESA_ID        = Convert.ToInt32(reader["CODEMPRESA_ID"]);
                        FilaRdo.CODCONCEPTO          = Convert.ToInt32(reader["CODCONCEPTO_ID"]);
                        FilaRdo.DESCRIPCION          = Convert.ToString(reader["DESCRIPCION"]);
                        FilaRdo.DESCRIPCION2         = Convert.ToString(reader["DESCRIPCION2"]);
                        FilaRdo.DESCREDUCIDA         = Convert.ToString(reader["DESCREDUCIDA"]);
                        FilaRdo.DESCREDUCIDA2        = Convert.ToString(reader["DESCREDUCIDA2"]);
                        FilaRdo.FAMILIA              = reader["FAMILIA"]        != DBNull.Value ? Convert.ToInt32(reader["FAMILIA"]) : -1;
                        FilaRdo.SUBFAMILIA           = reader["SUBFAMILIA"]     != DBNull.Value ? Convert.ToInt32(reader["SUBFAMILIA"]) : -1;
                        FilaRdo.CODCALCULO_ID        = reader["CODCALCULO_ID"]  != DBNull.Value ? Convert.ToInt32(reader["CODCALCULO_ID"]) : -1;
                        FilaRdo.TRATESPECIAL         = reader["TRATESPECIAL"]   != DBNull.Value ? Convert.ToInt32(reader["TRATESPECIAL"]) : -1;
                        FilaRdo.DECONVENIO           = Convert.ToString(reader["DECONVENIO"]);
                        FilaRdo.DEVENGO              = Convert.ToString(reader["DEVENGO"]);
                        FilaRdo.DEDUCCION            = Convert.ToString(reader["DEDUCCION"]);
                        FilaRdo.TIPODEDUCCION        = Convert.ToString(reader["TIPODEDUCCION"]);
                        FilaRdo.JORNADA              = Convert.ToString(reader["JORNADA"]);
                        FilaRdo.IMPRIMIRCANTIDAD     = Convert.ToString(reader["IMPRIMIRCANTIDAD"]);
                        FilaRdo.IMPRIMIRIMPORTE      = Convert.ToString(reader["IMPRIMIRIMPORTE"]);
                        FilaRdo.IMPRIMIRTOTAL        = Convert.ToString(reader["IMPRIMIRTOTAL"]);
                        FilaRdo.CASILLAROS           = reader["CASILLAROS"] != DBNull.Value ? Convert.ToInt32(reader["CASILLAROS"]) : -1;
                        FilaRdo.INTERANTIG           = Convert.ToString(reader["INTERANTIG"]);
                        FilaRdo.INTERCTACONVENIO     = Convert.ToString(reader["INTERCTACONVENIO"]);
                        FilaRdo.INTERVACACIONES      = Convert.ToString(reader["INTERVACACIONES"]);
                        FilaRdo.INTERINDEMNIZACION   = Convert.ToString(reader["INTERINDEMNIZACION"]);
                        FilaRdo.INTERGARENFERMEDAD   = Convert.ToString(reader["INTERGARENFERMEDAD"]);
                        FilaRdo.INTERGARACCIDENTE    = Convert.ToString(reader["INTERGARACCIDENTE"]);
                        FilaRdo.INTERGARMATERNIDAD   = Convert.ToString(reader["INTERGARMATERNIDAD"]);
                        FilaRdo.INTERGARSALARIAL     = Convert.ToString(reader["INTERGARSALARIAL"]);
                        FilaRdo.INTERPAGA1           = Convert.ToString(reader["INTERPAGA1"]);
                        FilaRdo.INTERPAGA2           = Convert.ToString(reader["INTERPAGA2"]);
                        FilaRdo.INTERPAGA3           = Convert.ToString(reader["INTERPAGA3"]);
                        FilaRdo.INTERPAGA4           = Convert.ToString(reader["INTERPAGA4"]);
                        FilaRdo.INTERPAGA5           = Convert.ToString(reader["INTERPAGA5"]);
                        FilaRdo.ATRASOS              = Convert.ToString(reader["ATRASOS"]);
                        FilaRdo.COTCONTCOMUNES       = Convert.ToString(reader["COTCONTCOMUNES"]);
                        FilaRdo.COTACCIDENTES        = Convert.ToString(reader["COTACCIDENTES"]);
                        FilaRdo.COTHHEEFMAYOR        = Convert.ToString(reader["COTHHEEFMAYOR"]);
                        FilaRdo.COTOTRASHHEE         = Convert.ToString(reader["COTOTRASHHEE"]);
                        FilaRdo.COTHHCOMPLEMENTARIAS = Convert.ToString(reader["COTHHCOMPLEMENTARIAS"]);
                        FilaRdo.T84CRACODIGO_ID      = reader["T84CRACODIGO_ID"] != DBNull.Value ? Convert.ToInt32(reader["T84CRACODIGO_ID"]) : -1;
                        FilaRdo.CLAVE_ID             = Convert.ToString(reader["CLAVE_ID"]);
                        FilaRdo.SUBCLAVE_ID          = Convert.ToString(reader["SUBCLAVE_ID"]);
                        FilaRdo.TIPORETRIBUCION      = Convert.ToString(reader["TIPORETRIBUCION"]);
                        FilaRdo.REPERCUTIDO          = Convert.ToString(reader["REPERCUTIDO"]);
                        FilaRdo.FIJOVARIABLE         = Convert.ToString(reader["FIJOVARIABLE"]);
                        FilaRdo.PFECPAGODIA          = reader["PFECPAGODIA"] != DBNull.Value ? Convert.ToInt32(reader["PFECPAGODIA"]) : -1;
                        FilaRdo.PFECPAGOMES          = reader["PFECPAGOMES"] != DBNull.Value ? Convert.ToInt32(reader["PFECPAGOMES"]) : -1;
                        FilaRdo.PINIPRORAGNOANTERIOR = Convert.ToString(reader["PINIPRORAGNOANTERIOR"]);
                        FilaRdo.PINIPRORDIA          = reader["PINIPRORDIA"] != DBNull.Value ? Convert.ToInt32(reader["PINIPRORDIA"]) : -1;
                        FilaRdo.PINIPRORMES          = reader["PINIPRORMES"] != DBNull.Value ? Convert.ToInt32(reader["PINIPRORMES"]) : -1;
                        FilaRdo.PFINPRORAGNOANTERIOR = Convert.ToString(reader["PFINPRORAGNOANTERIOR"]);
                        FilaRdo.PFINPRORDIA          = reader["PFINPRORDIA"]        != DBNull.Value ? Convert.ToInt32(reader["PFINPRORDIA"]) : -1;
                        FilaRdo.PFINPRORMES          = reader["PFINPRORMES"]        != DBNull.Value ? Convert.ToInt32(reader["PFINPRORMES"]) : -1;
                        FilaRdo.PDIASPRORMENSUAL     = reader["PDIASPRORMENSUAL"]   != DBNull.Value ? Convert.ToInt32(reader["PDIASPRORMENSUAL"]) : -1;
                        FilaRdo.PDIASPRORDIARIO      = reader["PDIASPRORDIARIO"]    != DBNull.Value ? Convert.ToInt32(reader["PDIASPRORDIARIO"]) : -1;
                        FilaRdo.PDIASNATUMENSUAL     = reader["PDIASNATUMENSUAL"]   != DBNull.Value ? Convert.ToInt32(reader["PDIASNATUMENSUAL"]) : -1;
                        FilaRdo.PDIASNATUDIARIO      = reader["PDIASNATUDIARIO"]    != DBNull.Value ? Convert.ToInt32(reader["PDIASNATUDIARIO"]) : -1;
                        FilaRdo.PTPPAGAR             = reader["PTPPAGAR"]           != DBNull.Value ? Convert.ToInt32(reader["PTPPAGAR"]) : -1;
                        FilaRdo.PDESGLOSAR           = Convert.ToString(reader["PDESGLOSAR"]);

                        ListaRdo.Add(FilaRdo);
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return ListaRdo;
        }

        public Conceptos UnificarConceptosEmpresa(Conceptos ElConcepto)
        {
            Conceptos rdo = new Conceptos();

            ElConcepto.ID = rdo.ID;
            ElConcepto.CODEMPRESA_ID = rdo.CODEMPRESA_ID;
            ElConcepto.CODCONCEPTO = rdo.CODCONCEPTO;
            ElConcepto.DESCRIPCION = rdo.DESCRIPCION;
            ElConcepto.DESCRIPCION2 = rdo.DESCRIPCION2;
            ElConcepto.DESCREDUCIDA = rdo.DESCREDUCIDA;
            ElConcepto.DESCREDUCIDA2 = rdo.DESCREDUCIDA2;
            ElConcepto.FAMILIA = rdo.FAMILIA;
            ElConcepto.SUBFAMILIA = rdo.SUBFAMILIA;
            ElConcepto.CODCALCULO_ID = rdo.CODCALCULO_ID;
            ElConcepto.TRATESPECIAL = rdo.TRATESPECIAL;
            ElConcepto.DECONVENIO = rdo.DECONVENIO;
            ElConcepto.DEVENGO = rdo.DEVENGO;
            ElConcepto.DEDUCCION = rdo.DEDUCCION;
            ElConcepto.TIPODEDUCCION = rdo.TIPODEDUCCION;
            ElConcepto.JORNADA = rdo.JORNADA;
            ElConcepto.IMPRIMIRCANTIDAD = rdo.IMPRIMIRCANTIDAD;
            ElConcepto.IMPRIMIRIMPORTE = rdo.IMPRIMIRIMPORTE;
            ElConcepto.IMPRIMIRTOTAL = rdo.IMPRIMIRTOTAL;
            ElConcepto.CASILLAROS = rdo.CASILLAROS;
            ElConcepto.INTERANTIG = rdo.INTERANTIG;
            ElConcepto.INTERCTACONVENIO = rdo.INTERCTACONVENIO;
            ElConcepto.INTERVACACIONES = rdo.INTERVACACIONES;
            ElConcepto.INTERINDEMNIZACION = rdo.INTERINDEMNIZACION;
            ElConcepto.INTERGARENFERMEDAD = rdo.INTERGARENFERMEDAD;
            ElConcepto.INTERGARACCIDENTE = rdo.INTERGARACCIDENTE;
            ElConcepto.INTERGARMATERNIDAD = rdo.INTERGARMATERNIDAD;
            ElConcepto.INTERGARSALARIAL = rdo.INTERGARSALARIAL;
            ElConcepto.INTERPAGA1 = rdo.INTERPAGA1;
            ElConcepto.INTERPAGA2 = rdo.INTERPAGA2;
            ElConcepto.INTERPAGA3 = rdo.INTERPAGA3;
            ElConcepto.INTERPAGA4 = rdo.INTERPAGA4;
            ElConcepto.INTERPAGA5 = rdo.INTERPAGA5;
            ElConcepto.ATRASOS = rdo.ATRASOS;
            ElConcepto.COTCONTCOMUNES = rdo.COTCONTCOMUNES;
            ElConcepto.COTACCIDENTES = rdo.COTACCIDENTES;
            ElConcepto.COTHHEEFMAYOR = rdo.COTHHEEFMAYOR;
            ElConcepto.COTOTRASHHEE = rdo.COTOTRASHHEE;
            ElConcepto.COTHHCOMPLEMENTARIAS = rdo.COTHHCOMPLEMENTARIAS;
            ElConcepto.T84CRACODIGO_ID = rdo.T84CRACODIGO_ID;
            ElConcepto.CLAVE_ID = rdo.CLAVE_ID;
            ElConcepto.SUBCLAVE_ID = rdo.SUBCLAVE_ID;
            ElConcepto.TIPORETRIBUCION = rdo.TIPORETRIBUCION;
            ElConcepto.REPERCUTIDO = rdo.REPERCUTIDO;
            ElConcepto.FIJOVARIABLE = rdo.FIJOVARIABLE;
            ElConcepto.PFECPAGODIA = rdo.PFECPAGODIA;
            ElConcepto.PFECPAGOMES = rdo.PFECPAGOMES;
            ElConcepto.PINIPRORAGNOANTERIOR = rdo.PINIPRORAGNOANTERIOR;
            ElConcepto.PINIPRORDIA = rdo.PINIPRORDIA;
            ElConcepto.PINIPRORMES = rdo.PINIPRORMES;
            ElConcepto.PFINPRORAGNOANTERIOR = rdo.PFINPRORAGNOANTERIOR;
            ElConcepto.PFINPRORDIA = rdo.PFINPRORDIA;
            ElConcepto.PFINPRORMES = rdo.PFINPRORMES;
            ElConcepto.PDIASPRORMENSUAL = rdo.PDIASPRORMENSUAL;
            ElConcepto.PDIASPRORDIARIO = rdo.PDIASPRORDIARIO;
            ElConcepto.PDIASNATUMENSUAL = rdo.PDIASNATUMENSUAL;
            ElConcepto.PDIASNATUDIARIO = rdo.PDIASNATUDIARIO;
            ElConcepto.PTPPAGAR = rdo.PTPPAGAR;
            ElConcepto.PDESGLOSAR = rdo.PDESGLOSAR;
            return rdo;
        }

        public Conceptos()
        {

        }
    }
}
