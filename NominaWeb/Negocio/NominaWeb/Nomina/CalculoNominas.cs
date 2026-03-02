using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using NominaWeb;

namespace NominaWeb
{
    public class ConceptoTrabajador
    {
        #region ante
        public string EMPRESAID { get; set; }
        public string TRABID { get; set; }
        public int CODCONCEPTO { get; set; }

        public int FAMILIA { get; set; }
        public int SUBFAMILIA { get; set; }
        public int CODCALCULO_ID { get; set; }
        public decimal IMPORTE { get; set; }
        //--TRECONOMICOS.CANTIDAD
        public decimal PORCEUNIDAD { get; set; }
        public DateTime FECDESDE { get; set; }
        public DateTime FECHASTA { get; set; }
        public string PAGAEXTRANETO { get; set; }
        public string JORNADA { get; set; }
        public string DEVENGO { get; set; }
        public string DEDUCCION { get; set; }
        public string TIPODEDUCCION { get; set; }
        public string INTERANTIG { get; set; }
        public decimal IMPORTEANTIGUEDAD { get; set; }
        public string INTERCTACONVENIO { get; set; }
        public decimal IMPORTECUENTACONVENIO { get; set; }
        public string INTERVACACIONES { get; set; }
        public decimal IMPORTEVACACIONE { get; set; }
        public string INTERINDEMNIZACION { get; set; }
        public decimal IMPORTEINDEMNIZACION { get; set; }
        public string INTERGARSALARIAL { get; set; }
        public string INTERGARENFERMEDAD { get; set; }
        public string INTERGARACCIDENTE { get; set; }
        public string INTERGARMATERNIDAD { get; set; }
        public string COTCONTCOMUNES { get; set; }
        public string COTACCIDENTES { get; set; }
        public string COTHHEEFMAYOR { get; set; }
        public string COTOTRASHHEE { get; set; }
        public string COTIZAHORASCOMPLEMENTARIAS { get; set; } // NO EXISTE PON N

        public int T84CRACODIGO_id { get; set; }
        //--ADAPTAR A LO NUEVO


        public string INTERPAGA1 { get; set; }
        public decimal IMPORTEPAGA1 { get; set; }
        public string INTERPAGA2 { get; set; }
        public decimal IMPORTEPAGA2  { get; set; }
        public string INTERPAGA3 { get; set; }
        public decimal IMPORTEPAGA3 { get; set; }
        public string INTERPAGA4 { get; set; }
        public decimal IMPORTEPAGA4 { get; set; }
        public string INTERPAGA5 { get; set; }
        public decimal IMPORTEPAGA5 { get; set; }

        public int PDIASNATUMENSUAL { get; set; }
        #endregion


        /******************** AÑADIDOS *******************/
        public string NombreConcepto { get; set; }
        public int TIPOCALC { get; set; }
        public decimal VALOR { get; set; }
        public decimal SumaImporteAntiguedad { get; set; }
        public decimal SumaImporteCuentaConvenio { get; set; }
        public decimal SumaImporteVacaciones { get; set; }
        public DateTime FechaCalculoDesde { get; set; }
        public DateTime FechaCalculoHasta { get; set; }
    }

    public class CalculoNominas
    {
        public List<ConceptoTrabajador> ListaConceptosTrabajador(ManagerNomina _mn, List<Conceptos> ListaUnificada, string CodEmpre, string DesdeFecha, string HastaFecha, string litwhere)
        {
            List<ConceptoTrabajador> ListaRdo = new List<ConceptoTrabajador>();

            StringBuilder sRb = new StringBuilder("SELECT ");
            string _s = "";

            sRb.Append(" TRECONOMICOS.CODEMPRESA_ID,    ");
            sRb.Append(" TRECONOMICOS.CODTRABAJADOR_ID, ");
            sRb.Append(" TRECONOMICOS.CODCONCEPTO_ID,   ");
            sRb.Append(" CONCEPTOS.FAMILIA,             ");
            sRb.Append(" CONCEPTOS.SUBFAMILIA,          ");
            //sRb.Append(" CONCEPTOS.CODCALCULO_id,       ");
            sRb.Append(" CONCEPTOS.DESCRIPCION,         ");
            sRb.Append(" TRECONOMICOS.CODCALCULO_ID,    ");
            sRb.Append(" TRECONOMICOS.IMPORTE,          ");
            sRb.Append(" TRECONOMICOS.PORCEUNIDAD,      ");
            sRb.Append(" TRECONOMICOS.FECDESDE,         ");
            sRb.Append(" TRECONOMICOS.FECHASTA,         ");
            sRb.Append(" TRECONOMICOS.PAGAEXTRANETO,    ");

            sRb.Append(" CONCEPTOS.JORNADA,             ");
            sRb.Append(" CONCEPTOS.DEVENGO,             ");
            sRb.Append(" CONCEPTOS.DEDUCCION,           ");
            sRb.Append(" CONCEPTOS.TIPODEDUCCION,       ");
            sRb.Append(" CONCEPTOS.INTERANTIG,          ");
            sRb.Append(" CONCEPTOS.INTERCTACONVENIO,    ");
            sRb.Append(" CONCEPTOS.INTERVACACIONES,     ");
            sRb.Append(" CONCEPTOS.INTERINDEMNIZACION,  ");
            sRb.Append(" CONCEPTOS.INTERGARSALARIAL,    ");
            sRb.Append(" CONCEPTOS.INTERGARENFERMEDAD,  ");
            sRb.Append(" CONCEPTOS.INTERGARACCIDENTE,   ");
            sRb.Append(" CONCEPTOS.INTERGARMATERNIDAD,  ");
            sRb.Append(" CONCEPTOS.COTCONTCOMUNES,      ");
            sRb.Append(" CONCEPTOS.COTACCIDENTES,       ");
            sRb.Append(" CONCEPTOS.COTHHEEFMAYOR,       ");
            sRb.Append(" CONCEPTOS.COTOTRASHHEE,        ");
            sRb.Append(" CONCEPTOS.T84CRACODIGO_id,     ");
            sRb.Append(" CONCEPTOS.PDIASNATUMENSUAL,    ");
            sRb.Append(" CONCEPTOS.INTERPAGA1,          ");
            sRb.Append(" CONCEPTOS.INTERPAGA2,          ");
            sRb.Append(" CONCEPTOS.INTERPAGA3,          ");
            sRb.Append(" CONCEPTOS.INTERPAGA4,          ");
            sRb.Append(" CONCEPTOS.INTERPAGA5           ");

            sRb.Append(" FROM TRECONOMICOS ");
            sRb.Append(" INNER JOIN CONCEPTOS ON CONCEPTOS.CODCONCEPTO = TRECONOMICOS.CODCONCEPTO_ID ");

            if (_mn.login_datos.instalacion_datos.ActivaNivelSeguridad == "S")
            {
                if (_mn.login_datos.NivelAcceso > -1)
                {
                    sRb.Append(" INNER JOIN TRABAJADORES ON TRABAJADORES.CODEMPRESA_ID  = TRECONOMICOS.CODEMPRESA_ID AND TRABAJADORES.CODTRABAJADOR = TRECONOMICOS.CODTRABAJADOR_ID ");
                    sRb.Append(" INNER JOIN EMPRESAS     ON EMPRESAS.CODEMPRESA         = TRABAJADORES.CODEMPRESA_ID ");
                }
            }

            sRb.Append(" WHERE TRECONOMICOS.CODEMPRESA_ID = '" + CodEmpre + "' ");
            sRb.Append("   AND ((FECHASTA is null) or ( (FECHASTA is not null) and ('" + DesdeFecha + "' between FECDESDE and FECHASTA) ) ) ");

            if (_mn.login_datos.instalacion_datos.ActivaNivelSeguridad == "S")
            { 
                if (_mn.login_datos.NivelAcceso > -1)
                {
                    sRb.Append(" AND TRABAJADORES.NIVELACCESO <= '" + _mn.login_datos.NivelAcceso + "' ");
                    sRb.Append(" AND EMPRESAS.NIVELACCESO     <= '" + _mn.login_datos.NivelAcceso + "' ");
                }
            }

            if (!string.IsNullOrEmpty(litwhere))
            {
                sRb.Append(litwhere);
            }

            string Comando = sRb.ToString();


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
                        ConceptoTrabajador FilaRdo = new ConceptoTrabajador();
                        FilaRdo.EMPRESAID = Convert.ToString(reader["CODEMPRESA_ID"]);
                        FilaRdo.TRABID = Convert.ToString(reader["CODTRABAJADOR_ID"]);
                        FilaRdo.CODCONCEPTO = Convert.ToInt32(reader["CODCONCEPTO_id"]);
                        FilaRdo.FAMILIA = Convert.ToInt32(reader["FAMILIA"]);
                        FilaRdo.SUBFAMILIA = Convert.ToInt32(reader["SUBFAMILIA"]);
                        FilaRdo.CODCALCULO_ID = Convert.ToInt32(reader["CODCALCULO_id"]);
                        FilaRdo.NombreConcepto = Convert.ToString(reader["DESCRIPCION"]);
                        //FilaRdo.CALCULO_ID = Convert.ToInt32(reader["CALCULO_ID"]);
                        FilaRdo.IMPORTE = Convert.ToInt32(reader["IMPORTE"]);
                        FilaRdo.PORCEUNIDAD = Convert.ToInt32(reader["PORCEUNIDAD"]);

                        _s = Convert.ToString(reader["FECDESDE"]);
                        if (string.IsNullOrEmpty(_s) == false) { FilaRdo.FECDESDE = Convert.ToDateTime(_s); }

                        _s = Convert.ToString(reader["FECHASTA"]);
                        if (string.IsNullOrEmpty(_s) == false) { FilaRdo.FECHASTA = Convert.ToDateTime(_s); }

                        FilaRdo.PAGAEXTRANETO = Convert.ToString(reader["PAGAEXTRANETO"]);
                        FilaRdo.JORNADA = Convert.ToString(reader["JORNADA"]);
                        FilaRdo.DEVENGO = Convert.ToString(reader["DEVENGO"]);
                        FilaRdo.DEDUCCION = Convert.ToString(reader["DEDUCCION"]);
                        FilaRdo.TIPODEDUCCION = Convert.ToString(reader["TIPODEDUCCION"]);
                        FilaRdo.INTERANTIG = Convert.ToString(reader["INTERANTIG"]);
                        FilaRdo.INTERCTACONVENIO = Convert.ToString(reader["INTERCTACONVENIO"]);
                        FilaRdo.INTERVACACIONES = Convert.ToString(reader["INTERVACACIONES"]);
                        FilaRdo.INTERINDEMNIZACION = Convert.ToString(reader["INTERINDEMNIZACION"]);
                        FilaRdo.INTERGARSALARIAL = Convert.ToString(reader["INTERGARSALARIAL"]);
                        FilaRdo.INTERGARENFERMEDAD = Convert.ToString(reader["INTERGARENFERMEDAD"]);
                        FilaRdo.INTERGARACCIDENTE = Convert.ToString(reader["INTERGARACCIDENTE"]);
                        FilaRdo.INTERGARMATERNIDAD = Convert.ToString(reader["INTERGARMATERNIDAD"]);
                        FilaRdo.COTCONTCOMUNES = Convert.ToString(reader["COTCONTCOMUNES"]);
                        FilaRdo.COTACCIDENTES = Convert.ToString(reader["COTACCIDENTES"]);
                        FilaRdo.COTHHEEFMAYOR = Convert.ToString(reader["COTHHEEFMAYOR"]);
                        FilaRdo.COTOTRASHHEE = Convert.ToString(reader["COTOTRASHHEE"]);
                        FilaRdo.T84CRACODIGO_id = Convert.ToInt32(reader["T84CRACODIGO_id"]);
                        FilaRdo.PDIASNATUMENSUAL = Convert.ToInt32(reader["PDIASNATUMENSUAL"]);
                        FilaRdo.INTERPAGA1 = Convert.ToString(reader["INTERPAGA1"]);
                        FilaRdo.INTERPAGA2 = Convert.ToString(reader["INTERPAGA2"]);
                        FilaRdo.INTERPAGA3 = Convert.ToString(reader["INTERPAGA3"]);
                        FilaRdo.INTERPAGA4 = Convert.ToString(reader["INTERPAGA4"]);
                        FilaRdo.INTERPAGA5 = Convert.ToString(reader["INTERPAGA5"]);
                        
                        FilaRdo.FechaCalculoDesde = Convert.ToDateTime(DesdeFecha);
                        
                        if (FilaRdo.FECHASTA == DateTime.MinValue)
                        {
                            FilaRdo.FechaCalculoHasta = Convert.ToDateTime(HastaFecha);
                        }
                        else
                        {
                            if(FilaRdo.FechaCalculoHasta > Convert.ToDateTime(HastaFecha))
                            {
                                FilaRdo.FechaCalculoHasta = Convert.ToDateTime(HastaFecha);
                            }
                            else
                            {
                                FilaRdo.FechaCalculoHasta = FilaRdo.FECHASTA;
                            }
                        }


                        ListaRdo.Add(FilaRdo);
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return ListaRdo;
        }

        public CalculoNominas()
        {

        }


        public class Periodos
        {
            #region get/set
            public string EMPRESAID { get; set; }
            public string TRABID { get; set; }
            public string CENTROID { get; set; }
            public DateTime FECDESDE { get; set; }
            public DateTime FECHASTA { get; set; }
            public DateTime FECALTAEMPRESA { get; set; }
            public DateTime FECANTIGUEDAD { get; set; }
            public DateTime FECCALCULOPAGAS { get; set; }
            public DateTime FECBAJA { get; set; }
            public string BAJAID { get; set; }
            public string CAUSAPERIODOID { get; set; }
            public string CONTRATOID { get; set; }
            public string MODALIDADID { get; set; }
            public string COLECTIVOID { get; set; }
            public string GRUPOCOTIZACION { get; set; }
            public string OCUPACIONID { get; set; }
            public string CNOID { get; set; }
            public string MODALIDADCOTIZACION { get; set; }
            public string MODALIDADAGRARIOS { get; set; }
            public string TRABAJATODOSDIAS { get; set; }
            public decimal TPJORNADA { get; set; }
            public string GUARDIACUSTODIA { get; set; }
            public string CALENDARIOID { get; set; }
            public decimal HORASLUNES { get; set; }
            public decimal HORASMARTES { get; set; }
            public decimal HORASMIERCOLES { get; set; }
            public decimal HORASJUEVES { get; set; }
            public decimal HORASVIERNES { get; set; }
            public decimal HORASSABADO { get; set; }
            public decimal HORASDOMINGO { get; set; }
            public string RELACIONLABORAL { get; set; }
            public string CONVENIOID { get; set; }
            public string CATPROFID { get; set; }
            public string NIVSALARIALID { get; set; }
            public string DEVENGO { get; set; }
            public string VACONVENIO { get; set; }
            public string ATRASOS { get; set; }
            public decimal TPRETENCION { get; set; }
            public decimal TPRETENCIONSOLICITADO { get; set; }
            public decimal BRUTOANUALPREVISTO { get; set; }
            public string FORMADECOBRO { get; set; }
            public string DEPARTAMENTOID { get; set; }
            public string SECCIONID { get; set; }
            public string MANOBRAID { get; set; }
            #endregion

            public List<Periodos> ListaPeriodos(ManagerNomina _mn)
            {
                List<Periodos> ListaRdo = new List<Periodos>();

                StringBuilder sRb = new StringBuilder("SELECT ");

                sRb.Append(" PERIODOS.CODEMPRESA_id,         ");
                sRb.Append(" PERIODOS.CODTRABAJADOR_id,      ");
                sRb.Append(" PERIODOS.CODCENTRO_id,          ");
                sRb.Append(" PERIODOS.FECDESDE,              ");
                sRb.Append(" PERIODOS.FECHASTA,              ");
                sRb.Append(" PERIODOS.FECALTAEMPRESA,        ");
                sRb.Append(" PERIODOS.FECANTIGUEDAD,         ");
                sRb.Append(" PERIODOS.FECCALCULOPAGAS,       ");
                sRb.Append(" PERIODOS.FECBAJA,               ");
                sRb.Append(" PERIODOS.CODBAJA_id,            ");
                sRb.Append(" PERIODOS.CAUSAPERIODO_id,       ");
                sRb.Append(" PERIODOS.CODCONTRATO_id,        ");
                sRb.Append(" PERIODOS.MODALIDAD_id,          ");
                sRb.Append(" PERIODOS.COLECTIVO_id,          ");
                sRb.Append(" PERIODOS.GRUPOCOTIZACION,       ");
                sRb.Append(" PERIODOS.OCUPACION_id,          ");
                sRb.Append(" PERIODOS.CNO_id,                ");
                sRb.Append(" PERIODOS.MODALIDADCOTIZACION,   ");
                sRb.Append(" PERIODOS.MODALIDADAGRARIOS,     ");
                sRb.Append(" PERIODOS.TRABAJATODOSDIAS,      ");
                sRb.Append(" PERIODOS.TPJORNADA,             ");
                sRb.Append(" PERIODOS.GUARDIACUSTODIA,       ");
                sRb.Append(" PERIODOS.CODCALENDARIO_id,      ");
                sRb.Append(" PERIODOS.HORASLUNES,            ");
                sRb.Append(" PERIODOS.HORASMARTES,           ");
                sRb.Append(" PERIODOS.HORASMIERCOLES,        ");
                sRb.Append(" PERIODOS.HORASJUEVES,           ");
                sRb.Append(" PERIODOS.HORASVIERNES,          ");
                sRb.Append(" PERIODOS.HORASSABADO,           ");
                sRb.Append(" PERIODOS.HORASDOMINGO,          ");
                sRb.Append(" PERIODOS.RELACIONLABORAL,       ");
                sRb.Append(" PERIODOS.CONVENIO_id,           ");
                sRb.Append(" PERIODOS.CATPROF_id,            ");
                sRb.Append(" PERIODOS.NIVSALARIAL_id,        ");
                sRb.Append(" PERIODOS.DEVENGO,               ");
                sRb.Append(" PERIODOS.VACONVENIO,            ");
                sRb.Append(" PERIODOS.ATRASOS,               ");
                sRb.Append(" PERIODOS.TPRETENCION,           ");
                sRb.Append(" PERIODOS.TPRETENCIONSOLICITADO, ");
                sRb.Append(" PERIODOS.BRUTOANUALPREVISTO,    ");
                sRb.Append(" PERIODOS.FORMADECOBRO,          ");
                sRb.Append(" PERIODOS.DEPARTAMENTO_id,       ");
                sRb.Append(" PERIODOS.SECCION_id,            ");
                sRb.Append(" PERIODOS.MANOBRA_id             ");
                sRb.Append(" FROM PERIODOS                   ");

                string Comando = sRb.ToString();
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
                            Periodos FilaRdo = new Periodos();
                            FilaRdo.EMPRESAID = Convert.ToString(reader["CODEMPRESA_id"]);
                            FilaRdo.TRABID = Convert.ToString(reader["CODTRABAJADOR_id"]);
                            FilaRdo.CENTROID = Convert.ToString(reader["CODCENTRO_id"]);
                            
                            FilaRdo.FECDESDE = string.IsNullOrEmpty(reader["FECDESDE"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECDESDE"].ToString());
                            FilaRdo.FECHASTA = string.IsNullOrEmpty(reader["FECHASTA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECHASTA"].ToString());
                            FilaRdo.FECALTAEMPRESA = string.IsNullOrEmpty(reader["FECALTAEMPRESA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECALTAEMPRESA"].ToString());
                            FilaRdo.FECANTIGUEDAD = string.IsNullOrEmpty(reader["FECANTIGUEDAD"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECANTIGUEDAD"].ToString());
                            FilaRdo.FECCALCULOPAGAS = string.IsNullOrEmpty(reader["FECCALCULOPAGAS"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECCALCULOPAGAS"].ToString());
                            FilaRdo.FECBAJA = string.IsNullOrEmpty(reader["FECBAJA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECBAJA"].ToString());
                            FilaRdo.BAJAID = Convert.ToString(reader["CODBAJA_id"]);
                            FilaRdo.CAUSAPERIODOID = Convert.ToString(reader["CAUSAPERIODO_id"]);
                            FilaRdo.CONTRATOID = Convert.ToString(reader["CODCONTRATO_id"]);
                            FilaRdo.MODALIDADID = Convert.ToString(reader["MODALIDAD_id"]);
                            FilaRdo.COLECTIVOID = Convert.ToString(reader["COLECTIVO_id"]);
                            FilaRdo.GRUPOCOTIZACION = Convert.ToString(reader["GRUPOCOTIZACION"]);
                            FilaRdo.OCUPACIONID = Convert.ToString(reader["OCUPACION_id"]);
                            FilaRdo.CNOID = Convert.ToString(reader["CNO_id"]);
                            FilaRdo.MODALIDADCOTIZACION = Convert.ToString(reader["MODALIDADCOTIZACION"]);
                            FilaRdo.MODALIDADAGRARIOS = Convert.ToString(reader["MODALIDADAGRARIOS"]);
                            FilaRdo.TRABAJATODOSDIAS = Convert.ToString(reader["TRABAJATODOSDIAS"]);
                            FilaRdo.TPJORNADA = string.IsNullOrEmpty(reader["TPJORNADA"].ToString()) ? 0 : Convert.ToDecimal(reader["TPJORNADA"]);
                            FilaRdo.GUARDIACUSTODIA = Convert.ToString(reader["GUARDIACUSTODIA"]);
                            FilaRdo.CALENDARIOID = Convert.ToString(reader["CODCALENDARIO_id"]);
                            FilaRdo.HORASLUNES = string.IsNullOrEmpty(reader["HORASLUNES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASLUNES"]);
                            FilaRdo.HORASMARTES = string.IsNullOrEmpty(reader["HORASMARTES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASMARTES"]);
                            FilaRdo.HORASMIERCOLES = string.IsNullOrEmpty(reader["HORASMIERCOLES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASMIERCOLES"]);
                            FilaRdo.HORASJUEVES = string.IsNullOrEmpty(reader["HORASJUEVES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASJUEVES"]);
                            FilaRdo.HORASVIERNES = string.IsNullOrEmpty(reader["HORASVIERNES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASVIERNES"]);
                            FilaRdo.HORASSABADO = string.IsNullOrEmpty(reader["HORASSABADO"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASSABADO"]);
                            FilaRdo.HORASDOMINGO = string.IsNullOrEmpty(reader["HORASDOMINGO"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASDOMINGO"]);
                            FilaRdo.RELACIONLABORAL = Convert.ToString(reader["RELACIONLABORAL"]);
                            FilaRdo.CONVENIOID = Convert.ToString(reader["CONVENIO_id"]);
                            FilaRdo.CATPROFID = Convert.ToString(reader["CATPROF_id"]);
                            FilaRdo.NIVSALARIALID = Convert.ToString(reader["NIVSALARIAL_id"]);
                            FilaRdo.DEVENGO = Convert.ToString(reader["DEVENGO"]);
                            FilaRdo.VACONVENIO = Convert.ToString(reader["VACONVENIO"]);
                            FilaRdo.ATRASOS = Convert.ToString(reader["ATRASOS"]);
                            FilaRdo.TPRETENCION = string.IsNullOrEmpty(reader["TPRETENCION"].ToString()) ? 0 : Convert.ToDecimal(reader["TPRETENCION"]);
                            FilaRdo.TPRETENCIONSOLICITADO = string.IsNullOrEmpty(reader["TPRETENCIONSOLICITADO"].ToString()) ? 0 : Convert.ToDecimal(reader["TPRETENCIONSOLICITADO"]);
                            FilaRdo.BRUTOANUALPREVISTO = string.IsNullOrEmpty(reader["BRUTOANUALPREVISTO"].ToString()) ? 0 : Convert.ToDecimal(reader["BRUTOANUALPREVISTO"]);
                            FilaRdo.FORMADECOBRO = Convert.ToString(reader["FORMADECOBRO"]);
                            FilaRdo.DEPARTAMENTOID = Convert.ToString(reader["DEPARTAMENTO_id"]);
                            FilaRdo.SECCIONID = Convert.ToString(reader["SECCION_id"]);
                            FilaRdo.MANOBRAID = Convert.ToString(reader["MANOBRA_id"]);

                            ListaRdo.Add(FilaRdo);
                        }
                    }
                }

                return ListaRdo;
            }

            public Periodos()
            {

            }
        }

        public class TramosDiarios
        {
            #region get/set/
            public string EMPRESAID { get; set; }
            public string TRABID { get; set; }
            public string CENTROID { get; set; }
            public string CALIFICADORID { get; set; }
            public string RECIBO { get; set; }
            public string REVISION { get; set; }
            public DateTime FECDESDE { get; set; }
            public DateTime FECHASTA { get; set; }
            public DateTime FECDIA { get; set; }
            public string PECULIARIDAD { get; set; }
            public decimal TDIACOTIZACION { get; set; }
            public decimal TBASEDIACC { get; set; }
            public decimal TBASEDIAAC { get; set; }
            public decimal TBASEDIAHE { get; set; }
            public decimal TBASEDIAHEN { get; set; }
            public decimal FDIACOTIZACION { get; set; }
            public decimal FBASEDIACC { get; set; }
            public decimal FBASEDIAAC { get; set; }
            public decimal COMPENSACIONDIAIT { get; set; }
            public decimal TDIATRABAJADO { get; set; }
            public decimal TDIASLABORAL { get; set; }
            public decimal THORASTRABAJADAS { get; set; }
            public string TDIASEMANA { get; set; }
            public decimal FDIATRABAJADO { get; set; }
            public decimal FDIASLABORAL { get; set; }
            public decimal FHORASTRABAJADAS { get; set; }
            public string FDIASEMANA { get; set; }
            public string CAUSAFALTAID { get; set; }
            #endregion

            public List<Periodos> ListaPeriodos(ManagerNomina _mn)
            {
                List<Periodos> ListaRdo = new List<Periodos>();

                StringBuilder sRb = new StringBuilder("SELECT ");

                sRb.Append(" TRAMOSDIARIOS.CODEMPRESA_id,         ");
                sRb.Append(" TRAMOSDIARIOS.CODTRABAJADOR_id,      ");
                sRb.Append(" TRAMOSDIARIOS.CODCENTRO_id] [va  ");
                sRb.Append(" TRAMOSDIARIOS.CALIFICADOR_id] [  ");
                sRb.Append(" TRAMOSDIARIOS.RECIBO] [varchar]  ");
                sRb.Append(" TRAMOSDIARIOS.REVISION] [varcha  ");
                sRb.Append(" TRAMOSDIARIOS.FECDESDE] [dateti  ");
                sRb.Append(" TRAMOSDIARIOS.FECHASTA] [dateti  ");
                sRb.Append(" TRAMOSDIARIOS.FECDIA] [datetime  ");
                sRb.Append(" TRAMOSDIARIOS.PECULIARIDAD] [va  ");
                sRb.Append(" TRAMOSDIARIOS.TDIACOTIZACION] [  ");
                sRb.Append(" TRAMOSDIARIOS.TBASEDIACC] [deci  ");
                sRb.Append(" TRAMOSDIARIOS.TBASEDIAAC] [deci  ");
                sRb.Append(" TRAMOSDIARIOS.TBASEDIAHE] [deci  ");
                sRb.Append(" TRAMOSDIARIOS.TBASEDIAHEN] [dec  ");
                sRb.Append(" TRAMOSDIARIOS.FDIACOTIZACION] [  ");
                sRb.Append(" TRAMOSDIARIOS.FBASEDIACC] [deci  ");
                sRb.Append(" TRAMOSDIARIOS.FBASEDIAAC] [deci  ");
                sRb.Append(" TRAMOSDIARIOS.COMPENSACIONDIAIT  ");
                sRb.Append(" TRAMOSDIARIOS.TDIATRABAJADO] [d  ");
                sRb.Append(" TRAMOSDIARIOS.TDIASLABORAL] [de  ");
                sRb.Append(" TRAMOSDIARIOS.THORASTRABAJADAS]  ");
                sRb.Append(" TRAMOSDIARIOS.TDIASEMANA] [varc  ");
                sRb.Append(" TRAMOSDIARIOS.FDIATRABAJADO] [d  ");
                sRb.Append(" TRAMOSDIARIOS.FDIASLABORAL] [de  ");
                sRb.Append(" TRAMOSDIARIOS.FHORASTRABAJADAS]  ");
                sRb.Append(" TRAMOSDIARIOS.FDIASEMANA] [varc  ");
                sRb.Append(" TRAMOSDIARIOS.CAUSAFALTA_id] [v  ");
                sRb.Append(" FROM TRAMOSDIARIOSx                   ");

                string Comando = sRb.ToString();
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
                            Periodos FilaRdo = new Periodos();
                            FilaRdo.EMPRESAID = Convert.ToString(reader["CODEMPRESA_id"]);
                            FilaRdo.TRABID = Convert.ToString(reader["CODTRABAJADOR_id"]);
                            FilaRdo.CENTROID = Convert.ToString(reader["CODCENTRO_id"]);

                            FilaRdo.FECDESDE = string.IsNullOrEmpty(reader["FECDESDE"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECDESDE"].ToString());
                            FilaRdo.FECHASTA = string.IsNullOrEmpty(reader["FECHASTA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECHASTA"].ToString());
                            FilaRdo.FECALTAEMPRESA = string.IsNullOrEmpty(reader["FECALTAEMPRESA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECALTAEMPRESA"].ToString());
                            FilaRdo.FECANTIGUEDAD = string.IsNullOrEmpty(reader["FECANTIGUEDAD"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECANTIGUEDAD"].ToString());
                            FilaRdo.FECCALCULOPAGAS = string.IsNullOrEmpty(reader["FECCALCULOPAGAS"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECCALCULOPAGAS"].ToString());
                            FilaRdo.FECBAJA = string.IsNullOrEmpty(reader["FECBAJA"].ToString()) ? DateTime.MinValue : Convert.ToDateTime(reader["FECBAJA"].ToString());
                            FilaRdo.BAJAID = Convert.ToString(reader["CODBAJA_id"]);
                            FilaRdo.CAUSAPERIODOID = Convert.ToString(reader["CAUSAPERIODO_id"]);
                            FilaRdo.CONTRATOID = Convert.ToString(reader["CODCONTRATO_id"]);
                            FilaRdo.MODALIDADID = Convert.ToString(reader["MODALIDAD_id"]);
                            FilaRdo.COLECTIVOID = Convert.ToString(reader["COLECTIVO_id"]);
                            FilaRdo.GRUPOCOTIZACION = Convert.ToString(reader["GRUPOCOTIZACION"]);
                            FilaRdo.OCUPACIONID = Convert.ToString(reader["OCUPACION_id"]);
                            FilaRdo.CNOID = Convert.ToString(reader["CNO_id"]);
                            FilaRdo.MODALIDADCOTIZACION = Convert.ToString(reader["MODALIDADCOTIZACION"]);
                            FilaRdo.MODALIDADAGRARIOS = Convert.ToString(reader["MODALIDADAGRARIOS"]);
                            FilaRdo.TRABAJATODOSDIAS = Convert.ToString(reader["TRABAJATODOSDIAS"]);
                            FilaRdo.TPJORNADA = string.IsNullOrEmpty(reader["TPJORNADA"].ToString()) ? 0 : Convert.ToDecimal(reader["TPJORNADA"]);
                            FilaRdo.GUARDIACUSTODIA = Convert.ToString(reader["GUARDIACUSTODIA"]);
                            FilaRdo.CALENDARIOID = Convert.ToString(reader["CODCALENDARIO_id"]);
                            FilaRdo.HORASLUNES = string.IsNullOrEmpty(reader["HORASLUNES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASLUNES"]);
                            FilaRdo.HORASMARTES = string.IsNullOrEmpty(reader["HORASMARTES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASMARTES"]);
                            FilaRdo.HORASMIERCOLES = string.IsNullOrEmpty(reader["HORASMIERCOLES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASMIERCOLES"]);
                            FilaRdo.HORASJUEVES = string.IsNullOrEmpty(reader["HORASJUEVES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASJUEVES"]);
                            FilaRdo.HORASVIERNES = string.IsNullOrEmpty(reader["HORASVIERNES"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASVIERNES"]);
                            FilaRdo.HORASSABADO = string.IsNullOrEmpty(reader["HORASSABADO"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASSABADO"]);
                            FilaRdo.HORASDOMINGO = string.IsNullOrEmpty(reader["HORASDOMINGO"].ToString()) ? 0 : Convert.ToDecimal(reader["HORASDOMINGO"]);
                            FilaRdo.RELACIONLABORAL = Convert.ToString(reader["RELACIONLABORAL"]);
                            FilaRdo.CONVENIOID = Convert.ToString(reader["CONVENIO_id"]);
                            FilaRdo.CATPROFID = Convert.ToString(reader["CATPROF_id"]);
                            FilaRdo.NIVSALARIALID = Convert.ToString(reader["NIVSALARIAL_id"]);
                            FilaRdo.DEVENGO = Convert.ToString(reader["DEVENGO"]);
                            FilaRdo.VACONVENIO = Convert.ToString(reader["VACONVENIO"]);
                            FilaRdo.ATRASOS = Convert.ToString(reader["ATRASOS"]);
                            FilaRdo.TPRETENCION = string.IsNullOrEmpty(reader["TPRETENCION"].ToString()) ? 0 : Convert.ToDecimal(reader["TPRETENCION"]);
                            FilaRdo.TPRETENCIONSOLICITADO = string.IsNullOrEmpty(reader["TPRETENCIONSOLICITADO"].ToString()) ? 0 : Convert.ToDecimal(reader["TPRETENCIONSOLICITADO"]);
                            FilaRdo.BRUTOANUALPREVISTO = string.IsNullOrEmpty(reader["BRUTOANUALPREVISTO"].ToString()) ? 0 : Convert.ToDecimal(reader["BRUTOANUALPREVISTO"]);
                            FilaRdo.FORMADECOBRO = Convert.ToString(reader["FORMADECOBRO"]);
                            FilaRdo.DEPARTAMENTOID = Convert.ToString(reader["DEPARTAMENTO_id"]);
                            FilaRdo.SECCIONID = Convert.ToString(reader["SECCION_id"]);
                            FilaRdo.MANOBRAID = Convert.ToString(reader["MANOBRA_id"]);

                            ListaRdo.Add(FilaRdo);
                        }
                    }
                }

                return ListaRdo;
            }


        }
    }

}
