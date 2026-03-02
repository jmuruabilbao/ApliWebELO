using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.IO;

namespace NominaWeb
{
    public class TraspasoNomina
    {
        #region Variables
        private List<EmpresasAdmin> LasE = new List<EmpresasAdmin>();
        private List<TrabajadoresAdmin> LosT = new List<TrabajadoresAdmin>();
        private ManagerNomina MNom = new ManagerNomina();

        private string StringConectaNominaOrigen;
        private string StringConectaNominaDestino;
        private SqlConnection ConexionSLG;
        private string InstSQL;
        public string Query { get; set; }

        #endregion

        public void TaspasoNomina_0(ManagerNomina _mn, int Instala)
        {
            this.StringConectaNominaOrigen = @"Server=SLISERVER12R2\SLISQL2014;Database=GesLaboralR2;User ID=SLI;Password=SLI;Trusted_Connection=False";
            this.StringConectaNominaDestino = @"Server=SLISERVER12R2\SLISQL2014;Database=GesLaboralR2FRAN;User ID=SLI;Password=SLI;Trusted_Connection=False";


            //this.StringConectaNominaOrigen = @"Server=FRAN-PC;Database=GESLABORALLOCAL;User ID=SLI;Password=SLI;Trusted_Connection=False";
            //this.StringConectaNominaDestino = @"Server=FRAN-PC;Database=GESLABORALLOCAL;User ID=SLI;Password=SLI;Trusted_Connection=False";

            _mn.login_datos.maestrolocalidades = null;
            _mn.login_datos.maestrocalles = null;
            _mn.login_datos.maestroprovincias = null;
            _mn.login_datos.maestropaises = null;
            _mn.login_datos.maestroempresasadmin = null;

            this.ConexionSLG = new SqlConnection(this.StringConectaNominaDestino);
            this.ConexionSLG.Open();

            string Conecta = this.StringConectaNominaOrigen;
            string Comando = "select name from sysobjects where xtype = 'U' and name <> 'sysdiagrams' order by name";
            string _nombretabla = "";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _nombretabla = Convert.ToString(reader["name"]);
                        // Primer paso, crear id y los 4 campos de instalaciones
                        this.AnadirIdPkIndices(_mn, _nombretabla, "n_" + _nombretabla);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            //this.Particularidades();
            //this.EjecutarScripts(_mn);


            //n_AUSENCIASMOTIVOS_codigo_id();

            n_CENTROCALENDARIO_CODEMPRESA_id();
            n_CENTROCALENDARIO_n_CENTROCALENDARIO();

            n_CENTROS_CODEMPRESA_ID();
            n_CENTROS_CODCALLE_ID();
            n_CENTROS_CODPROVINCIA_ID();
            n_CENTROS_CODLOCALIDAD_id();
            //n_CENTROS_TABLASS_id();
            n_CENTROS_CODCENTROSS_id();
            n_CENTROS_AUTORIZACIONSILTRA_id();
            n_CENTROS_MUTUA_id();
            n_CENTROS_CNAE_id();

            n_CONCEPTOS_CODCALCULO();
            n_CONCEPTOS_T84CRACODIGO_id();
            n_CONCEPTOS_CLAVE_id();
            n_CONCEPTOS_SUBCLAVE_id();

            n_ConceptosEmpresa_CodEmpresa_id();
            n_ConceptosEmpresa_CODCONCEPTO_id();
            n_ConceptosEmpresa_CODCALCULO_id();
            n_ConceptosEmpresa_T84CRACODIGO_id();
            n_ConceptosEmpresa_CLAVE_id();
            n_ConceptosEmpresa_SUBCLAVE_id();

            n_CretaBasesLN_CODEMPRESA_id();

            n_CretaErrores_CODEMPRESA_id();

            //n_CRETASILTRAERRORES_CODEMPRESA_id();

            n_EMPHACIENDA_CODEMPRESA_id();
            n_EMPHACIENDA_CLAVE_id();
            n_EMPHACIENDA_SUBCLAVE_id();

            n_EMPOBSERVACIONES_CODEMPRESA_id();

            n_EMPRESAS_CODCONVENIO_id();
            n_EMPRESAS_GRUPO_id();
            n_EMPRESAS_CODCALLE_id();
            n_EMPRESAS_CODPROVINCIA_id();
            n_EMPRESAS_CODLOCALIDAD_id();
            n_EMPRESAS_CARGOREPRE_id();
            n_EMPRESAS_ADMON_id();
            n_EMPRESAS_CODEMPRESAIRPF_id();

            n_FICHEROCRA_CODEMPRESA_id();
            n_FICHEROCRA_T84CRACODIGO_id();

            n_FORMACONTINUA_CODEMPRESA_id();

            /////////
            n_INCIDENCIASAUSENCIAS_CODEMPRESA_id();
            n_INCIDENCIASAUSENCIAS_MOTIVO_id();

            n_INCIDENCIASIT_CODEMPRESA_id();
            n_INCIDENCIASIT_MODALIDAD_id();
            /////////

            n_INCIDENCIASITGARANTIAS_CODEMPRESA_id();
            n_INCIDENCIASITGARANTIAS_CODCONCEPTO_id();

            n_INCIDENCIASITGARANTIASCONCEPTOS_CODEMPRESA_id();

            n_ITSMODALIDADES_CODIGOIT_id();

            //n_LOCALIDADES_CODPROVINCIA_id();

            n_NOMINASCB_CODEMPRESA_id();
            //n_NOMINASCB_SECCION_id();
            //n_NOMINASCB_MANOBRA_id();
            //n_NOMINASCB_NIVALARIAL_id();
            //FALTA CODPAGAEXTRA_id

            n_NOMINASIRPF_CODEMPRESA_id();
            n_NOMINASIRPF_CLAVE_id();
            n_NOMINASIRPF_SUBCLAVE_id();

            n_NOMINASUNIDADES_CODEMPRESA_id();
            n_NOMINASUNIDADES_CODIGO_id();


            n_PERIODOS_CODEMPRESA_id();
            n_PERIODOS_CODBAJA_id();
            n_PERIODOS_CAUSAPERIODO_id();
            n_PERIODOS_CODCONTRATO_id();
            n_PERIODOS_CODCALENDARIO_id();
            n_PERIODOS_CONVENIO_id();
            n_PERIODOS_OCUPACION_id();
            n_PERIODOS_CATPROF_id();
            n_PERIODOS_NIVSALARIAL_id();
            n_PERIODOS_SECCION_id();


            /*   REVISAR
                n_PERIODOS_MODALIDAD_id();
                n_PERIODOS_COLECTIVO_id();
                n_PERIODOS_CNO_id();
                n_PERIODOS_DEPARTAMENTO_id();
                n_PERIODOS_MANOBRA_id();
             */

            n_PRHACIENDA_CODEMPRESA_id();
            n_PRHACIENDA_CODPROFESIONAL_id();
            n_PRHACIENDA_CLAVE_id();
            n_PRHACIENDA_SUBCLAVE_id();

            n_PROFESIONALES_CODEMPRESA_id();
            n_PROFESIONALES_CODCALLE_id();
            n_PROFESIONALES_CODPROVINCIA_id();

            n_PROVINCIAS_CODCOMUNIDAD_id();

            n_NOMINASTRAMOSDIARIOS_CODEMPRESA_id();
            n_NOMINASTRAMOSDIARIOS_CAUSAFALTA_id();

            n_TRASCENDIENTES_CODEMPRESA_id();

            n_TRCALENDARIO_CODEMPRESA_id();

            n_TRDESCENDIENTES_CODEMPRESA_id();

            n_TRECONOMICOS_CODEMPRESA_id();
            n_TRECONOMICOS_CODCONCEPTO_id();

            n_TROBSERVACIONES_CODEMPRESA_id();

            n_TRPRESTAMOS_CODEMPRESA_id();

            n_TRPRESTAMOS_CODCONCEPTO_id();
            n_TRRETENJUZGADO_CODEMPRESA_id();
            n_TRRETENJUZGADO_CODCONCEPTO_id();

            n_TRABAJADORES_CODEMPRESA_id();
            n_TRABAJADORES_CODCALLE_id();
            n_TRABAJADORES_CODPROVINCIA_id();
            //n_TRABAJADORES_PAIS_id();
            //n_TRABAJADORES_NACIONALIDAD_id();
            n_TRABAJADORES_GRUPO_id();

            ActualizarIndicesTabla("n_FICHEROCRA", "CODEMPRESA_id", true, true, true, false, true); //CAMBIAR CODCENTRO_id A VARCHAR(20) ANTES DE UPDATE
            ActualizarIndicesTabla("n_FORMACONTINUA", "CODEMPRESA_id", true, false, true, false, true);
            ActualizarIndicesTabla("n_INCIDENCIASAUSENCIAS", "CODEMPRESA_id", false, true, true, false, true);
            ActualizarIndicesTabla("n_INCIDENCIASIT", "CODEMPRESA_id", false, true, true, false, true);
            ActualizarIndicesTabla("n_INCIDENCIASITGARANTIAS", "CODEMPRESA_id", false, true, true, false, true);
            ActualizarIndicesTabla("n_INCIDENCIASITGARANTIASCONCEPTOS", "CODEMPRESA_id", false, true, true, false, true);

            ActualizarIndicesTabla("n_NOMINASCB", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_NOMINASCONCEPTOS", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_NOMINASCOTIZACIONES", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_NOMINASIRPF", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_NOMINASUNIDADES", "CODEMPRESA_id", true, true, true, false, true);

            ActualizarIndicesTabla("n_PERIODOS", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_NOMINASTRAMOSDIARIOS", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_TRASCENDIENTES", "CODEMPRESA_id", false, true, true, false, true);

            ActualizarIndicesTabla("n_TRCALENDARIO", "CODEMPRESA_id", false, true, true, false, true);

            ActualizarIndicesTabla("n_TRDESCENDIENTES", "CODEMPRESA_id", false, true, true, false, true);
            ActualizarIndicesTabla("n_TRECONOMICOS", "CODEMPRESA_id", true, true, true, false, true);

            ActualizarIndicesTabla("n_TROBSERVACIONES", "CODEMPRESA_id", false, true, true, false, true);

            ActualizarIndicesTabla("n_TRPRESTAMOS", "CODEMPRESA_id", false, true, true, false, true);
            ActualizarIndicesTabla("n_TRRETENJUZGADO", "CODEMPRESA_id", false, true, true, false, true);

            ActualizarIndicesTabla("n_CRETABASESCB", "CODEMPRESA_id", true, true, true, false, true);
            ActualizarIndicesTabla("n_CENTROCALENDARIO", "CODEMPRESA_id", true, false, true, false, true);

            this.ConexionSLG.Close();

            return;
        }
        
        public void n_AUSENCIASMOTIVOS_codigo_id()
        {
            string Tabla = "n_AUSENCIASMOTIVOS", Columna = "codigo_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_AUSENCIASMOTIVOS SET codigo_id = n_ausenciascodigos.id FROM n_ausenciascodigos WHERE n_ausenciascodigos.codigo = n_ausenciasmotivos.codigo_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_CENTROCALENDARIO_CODEMPRESA_id()
        {
            string Tabla = "n_CENTROCALENDARIO", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROCALENDARIO SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CENTROCALENDARIO.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROCALENDARIO_n_CENTROCALENDARIO()
        {
            string Tabla = "n_CENTROCALENDARIO", Columna = "CODCALENDARIO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROCALENDARIO SET CODCALENDARIO_id = n_CALENDARIOS.id FROM n_CALENDARIOS WHERE n_CALENDARIOS.CODCALENDARIO = n_CENTROCALENDARIO.CODCALENDARIO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_CENTROS_CODEMPRESA_ID()
        {
            string Tabla = "n_CENTROS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CENTROS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_CODCALLE_ID()
        {
            string Tabla = "n_CENTROS", Columna = "CODCALLE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET CODCALLE_id = n_CALLES.id FROM n_CALLES WHERE n_CALLES.CODCALLE = n_CENTROS.CODCALLE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_CODPROVINCIA_ID()
        {
            string Tabla = "n_CENTROS", Columna = "CODPROVINCIA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET CODPROVINCIA_id = n_PROVINCIAS.id FROM n_PROVINCIAS WHERE n_PROVINCIAS.CODPROVINCIA = n_CENTROS.CODPROVINCIA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_CODLOCALIDAD_id()
        {
            string Tabla = "n_CENTROS", Columna = "CODLOCALIDAD_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET CODLOCALIDAD_id = n_LOCALIDADES.id FROM n_LOCALIDADES WHERE n_LOCALIDADES.CODLOCALIDAD = n_CENTROS.CODLOCALIDAD_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        ///  TABLASS_id QUITAR _id
        public void n_CENTROS_MUTUA_id()
        {
            string Tabla = "n_CENTROS", Columna = "MUTUA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET MUTUA_id = n_MUTUAS.id FROM n_MUTUAS WHERE n_MUTUAS.CODMUTUA = n_CENTROS.MUTUA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_CNAE_id()
        {
            string Tabla = "n_CENTROS", Columna = "CNAE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET CNAE_id = n_CNAE.id FROM n_CNAE WHERE n_CNAE.CNAE = n_CENTROS.CNAE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_CODCENTROSS_id()
        {
            string Tabla = "n_CENTROS", Columna = "CODCENTROSS_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            List<ManagerNomina.CodigoStrYNombre> _listaca = new List<ManagerNomina.CodigoStrYNombre>();
            Query = "select id, codempresa_id, codcentro FROM n_CENTROS";
            
            string Conecta = this.StringConectaNominaDestino;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select2 = new SqlCommand(Query, connection);
                SqlDataReader reader2 = select2.ExecuteReader();
                if (reader2.HasRows)
                {
                    while (reader2.Read())
                    {
                        ManagerNomina.CodigoStrYNombre _este = new ManagerNomina.CodigoStrYNombre();
                        _este.IdStr = Convert.ToString(reader2["id"]);
                        _este.Dato = Convert.ToString(reader2["codempresa_id"]);
                        _este.OtroDato = Convert.ToString(reader2["codcentro"]);

                        _listaca.Add(_este);
                    }
                    reader2.Close();
                }
                connection.Close();
            }
            
            foreach (ManagerNomina.CodigoStrYNombre _este in _listaca)
            {
                Query = "UPDATE n_CENTROS SET CODCENTROSS_id = '" + _este.IdStr + "' WHERE n_CENTROS.CODEMPRESA_id = '" + _este.Dato + "' and n_CENTROS.CODCENTRO = '" + _este.OtroDato + "' ";
                SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
                EstaInst.CommandTimeout = 0;
                EstaInst.ExecuteNonQuery();
            }
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CENTROS_AUTORIZACIONSILTRA_id()
        {
            string Tabla = "n_CENTROS", Columna = "AUTORIZACIONSILTRA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CENTROS SET AUTORIZACIONSILTRA_id = n_CRETAPARAMETROS.id FROM n_CRETAPARAMETROS WHERE n_CRETAPARAMETROS.AUTORIZACIONSILTRA = n_CENTROS.AUTORIZACIONSILTRA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        /// SECTORGEROA_id QUITAR _id
        /// BANCOGEROA_id QUITAR _id

        public void n_CONCEPTOS_CODCALCULO()
        {
            string Tabla = "n_CONCEPTOS", Columna = "CODCALCULO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CONCEPTOS SET CODCALCULO_id = n_CODIGOSCALCULO.id FROM n_CODIGOSCALCULO WHERE n_CODIGOSCALCULO.CODCALCULO = n_CONCEPTOS.CODCALCULO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CONCEPTOS_T84CRACODIGO_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "GRUPO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CONCEPTOS SET T84CRACODIGO_id = n_TABLAT84.id FROM n_TABLAT84 WHERE n_TABLAT84.CODIGO = n_CONCEPTOS.T84CRACODIGO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CONCEPTOS_CLAVE_id()
        {
            string Tabla = "n_CONCEPTOS", Columna = "CLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CONCEPTOS SET CLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.CLAVE = n_CONCEPTOS.CLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_CONCEPTOS_SUBCLAVE_id()
        {
            string Tabla = "n_CONCEPTOS", Columna = "SUBCLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CONCEPTOS SET SUBCLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.SUBCLAVE = n_CONCEPTOS.SUBCLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_ConceptosEmpresa_CodEmpresa_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "CodEmpresa_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET CodEmpresa_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CONCEPTOSEMPRESA.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_ConceptosEmpresa_CODCONCEPTO_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "CODCONCEPTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET CODCONCEPTO_id = n_CONCEPTOS.id FROM n_CONCEPTOS WHERE n_CONCEPTOS.CODCONCEPTO = n_CONCEPTOSEMPRESA.CODCONCEPTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_ConceptosEmpresa_CODCALCULO_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "CODCALCULO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET CODCALCULO_id = n_CODIGOSCALCULO.id FROM n_CODIGOSCALCULO WHERE n_CODIGOSCALCULO.CODCALCULO = n_CONCEPTOSEMPRESA.CODCALCULO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_ConceptosEmpresa_T84CRACODIGO_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "T84CRACODIGO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET T84CRACODIGO_id = n_TABLAT84.id FROM n_TABLAT84 WHERE n_TABLAT84.CODIGO = n_CONCEPTOSEMPRESA.T84CRACODIGO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_ConceptosEmpresa_CLAVE_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "CLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET CLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.CLAVE = n_CONCEPTOSEMPRESA.CLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_ConceptosEmpresa_SUBCLAVE_id()
        {
            string Tabla = "n_CONCEPTOSEMPRESA", Columna = "SUBCLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ConceptosEmpresa SET SUBCLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.SUBCLAVE = n_CONCEPTOSEMPRESA.SUBCLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_CretaBasesLN_CODEMPRESA_id()
        {
            string Tabla = "n_CretaBasesLN", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CretaBasesLN SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CRETABASESLN.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_CretaErrores_CODEMPRESA_id()
        {
            string Tabla = "n_CretaErrores", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CretaErrores SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CretaErrores.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_CRETASILTRAERRORES_CODEMPRESA_id()
        {
            string Tabla = "n_CRETASILTRAERRORES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_CRETASILTRAERRORES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_CRETASILTRAERRORES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_EMPHACIENDA_CODEMPRESA_id()
        {
            string Tabla = "n_EMPHACIENDA", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPHACIENDA SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_EMPHACIENDA.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPHACIENDA_CLAVE_id()
        {
            string Tabla = "n_EMPHACIENDA", Columna = "CLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPHACIENDA SET CLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.CLAVE = n_EMPHACIENDA.CLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPHACIENDA_SUBCLAVE_id()
        {
            string Tabla = "n_EMPHACIENDA", Columna = "SUBCLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPHACIENDA SET SUBCLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.SUBCLAVE = n_EMPHACIENDA.SUBCLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_EMPOBSERVACIONES_CODEMPRESA_id()
        {
            string Tabla = "n_EMPOBSERVACIONES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPOBSERVACIONES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_EMPOBSERVACIONES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_EMPRESAS_CODCONVENIO_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "CODCONVENIO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CODCONVENIO_id = n_TEXTOSCONVENIO.id FROM n_TEXTOSCONVENIO WHERE n_TEXTOSCONVENIO.CODCONVENIO = n_EMPRESAS.CODCONVENIO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_GRUPO_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "GRUPO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET GRUPO_id = n_GRUPOS.id FROM n_GRUPOS WHERE n_GRUPOS.CODGRUPO = n_EMPRESAS.GRUPO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_CODCALLE_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "GRUPO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CODCALLE_id = n_CALLES.id FROM n_CALLES WHERE n_CALLES.CODCALLE = n_EMPRESAS.CODCALLE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_CODPROVINCIA_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "CODPROVINCIA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CODPROVINCIA_id = n_PROVINCIAS.id FROM n_PROVINCIAS WHERE n_PROVINCIAS.CODPROVINCIA = n_EMPRESAS.CODPROVINCIA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_CODLOCALIDAD_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "CODLOCALIDAD_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CODLOCALIDAD_id = n_LOCALIDADES.id FROM n_LOCALIDADES WHERE n_LOCALIDADES.CODLOCALIDAD = n_EMPRESAS.CODLOCALIDAD_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_CARGOREPRE_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "CARGOREPRE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CARGOREPRE_id = n_CARGOS.id FROM n_CARGOS WHERE n_CARGOS.CODCARGO = n_EMPRESAS.CARGOREPRE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_ADMON_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "ADMON_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET ADMON_id = n_ADMONES.id FROM n_ADMONES WHERE n_ADMONES.CODADMON = n_EMPRESAS.ADMON_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_EMPRESAS_CODEMPRESAIRPF_id()
        {
            string Tabla = "n_EMPRESAS", Columna = "CODEMPRESAIRPF_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_EMPRESAS SET CODEMPRESAIRPF_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_EMPRESAS.CODEMPRESAIRPF_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_FICHEROCRA_CODEMPRESA_id()
        {
            string Tabla = "n_FICHEROCRA", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_FICHEROCRA SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_FICHEROCRA.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_FICHEROCRA_T84CRACODIGO_id()
        {
            string Tabla = "n_FICHEROCRA", Columna = "T84CRACODIGO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_FICHEROCRA SET T84CRACODIGO_id = n_TABLAT84.id FROM n_TABLAT84 WHERE n_TABLAT84.CODIGO = n_FICHEROCRA.T84CRACODIGO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_FORMACONTINUA_CODEMPRESA_id()
        {
            string Tabla = "n_FORMACONTINUA", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_FORMACONTINUA SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_FORMACONTINUA.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_INCIDENCIASAUSENCIAS_CODEMPRESA_id()
        {
            string Tabla = "n_INCIDENCIASAUSENCIAS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASAUSENCIAS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_INCIDENCIASAUSENCIAS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_INCIDENCIASAUSENCIAS_MOTIVO_id() // FALTA COMPROBAR Y BORRAR CAMPO CODIGO_ID
        {
            string Tabla = "n_INCIDENCIASAUSENCIAS", Columna = "MOTIVO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASAUSENCIAS SET MOTIVO_id = n_AUSENCIASMOTIVOS.id FROM n_AUSENCIASMOTIVOS WHERE n_AUSENCIASMOTIVOS.CODIGO_id = n_INCIDENCIASAUSENCIAS.CODIGO_id and n_AUSENCIASMOTIVOS.MOTIVO = n_INCIDENCIASAUSENCIAS.MOTIVO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_INCIDENCIASIT_CODEMPRESA_id()
        {
            string Tabla = "n_INCIDENCIASIT", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASIT SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_INCIDENCIASIT.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_INCIDENCIASIT_MODALIDAD_id() // FALTA COMPROBAR Y BORRAR CAMPO CODIGOIT_id
        {
            string Tabla = "n_INCIDENCIASIT", Columna = "MODALIDAD_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASIT SET MODALIDAD_id = n_ITSMODALIDADES.id  FROM n_ITSMODALIDADES  WHERE n_ITSMODALIDADES.CODIGOMODALIDAD = n_INCIDENCIASIT.MODALIDAD_id and n_ITSMODALIDADES.CODIGOIT_id = n_INCIDENCIASIT.CODIGOIT_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_INCIDENCIASITGARANTIAS_CODEMPRESA_id()
        {
            string Tabla = "n_INCIDENCIASITGARANTIAS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASITGARANTIAS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_INCIDENCIASITGARANTIAS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_INCIDENCIASITGARANTIAS_CODCONCEPTO_id()
        {
            string Tabla = "n_INCIDENCIASITGARANTIAS", Columna = "CODCONCEPTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASITGARANTIAS SET CODCONCEPTO_id = n_CONCEPTOS.id FROM n_CONCEPTOS WHERE n_CONCEPTOS.CODCONCEPTO = n_INCIDENCIASITGARANTIAS.CODCONCEPTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }


        public void n_INCIDENCIASITGARANTIASCONCEPTOS_CODEMPRESA_id()
        {
            string Tabla = "n_INCIDENCIASITGARANTIASCONCEPTOS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_INCIDENCIASITGARANTIASCONCEPTOS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_INCIDENCIASITGARANTIASCONCEPTOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_ITSMODALIDADES_CODIGOIT_id()
        {
            string Tabla = "n_ITSMODALIDADES", Columna = "CODIGOIT_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_ITSMODALIDADES SET CODIGOIT_id = n_ITSCODIGOS.id FROM n_ITSCODIGOS WHERE n_ITSCODIGOS.CODIGO = n_ITSMODALIDADES.CODIGOIT_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_LOCALIDADES_CODPROVINCIA_id()
        {
            string Tabla = "c_Localidades", Columna = "provincia_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE c_Localidades SET provincia_id = n_PROVINCIAS.id FROM n_PROVINCIAS WHERE n_PROVINCIAS.CODPROVINCIA = c_Localidades.provincia_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_NOMINASCB_CODEMPRESA_id()
        {
            string Tabla = "n_NOMINASCB", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASCB SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_NOMINASCB.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASCB_SECCION_id()
        {
            string Tabla = "n_NOMINASCB", Columna = "SECCION_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASCB SET SECCION_id = n_SECCIONES.id FROM n_SECCIONES WHERE n_SECCIONES.CODSECCION = n_NOMINASCB.SECCION_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASCB_MANOBRA_id()
        {
            string Tabla = "n_NOMINASCB", Columna = "MANOBRA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASCB SET MANOBRA_id = n_MANOBRA.id FROM n_MANOBRA WHERE n_MANOBRA.CODMANO = n_NOMINASCB.MANOBRA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASCB_NIVALARIAL_id()
        {
            string Tabla = "n_NOMINASCB", Columna = "NIVSALARIAL_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASCB SET NIVSALARIAL_id = n_NIVELSAL.id FROM n_NIVELSAL WHERE n_NIVELSAL.CODNIVEL = n_NOMINASCB.NIVSALARIAL_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_NOMINASIRPF_CODEMPRESA_id()
        {
            string Tabla = "n_NOMINASIRPF", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASIRPF SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_NOMINASIRPF.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASIRPF_CLAVE_id()
        {
            string Tabla = "n_NOMINASIRPF", Columna = "CLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASIRPF SET CLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.CLAVE = n_NOMINASIRPF.CLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASIRPF_SUBCLAVE_id()
        {
            string Tabla = "n_NOMINASIRPF", Columna = "SUBCLAVE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASIRPF SET SUBCLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.SUBCLAVE = n_NOMINASIRPF.SUBCLAVE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_NOMINASUNIDADES_CODEMPRESA_id()
        {
            string Tabla = "n_NOMINASUNIDADES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASUNIDADES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_NOMINASUNIDADES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASUNIDADES_CODIGO_id()
        {
            string Tabla = "n_NOMINASUNIDADES", Columna = "CODIGO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASUNIDADES SET CODIGO_id = n_UNIDADESCODIGOS.id FROM n_UNIDADESCODIGOS WHERE n_UNIDADESCODIGOS.CODIGO = n_NOMINASUNIDADES.CODIGO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_PERIODOS_CODEMPRESA_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_PERIODOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CODBAJA_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CODBAJA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CODBAJA_id = n_CAUSASDEBAJAS.id FROM n_CAUSASDEBAJAS WHERE n_CAUSASDEBAJAS.CODBAJA = n_PERIODOS.CODBAJA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CAUSAPERIODO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CAUSAPERIODO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CAUSAPERIODO_id = n_PERIODOSCAUSAS.id FROM n_PERIODOSCAUSAS WHERE n_PERIODOSCAUSAS.CODIGO = n_PERIODOS.CAUSAPERIODO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CODCONTRATO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CODCONTRATO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CODCONTRATO_id = n_CONTRATOS.id FROM n_CONTRATOS WHERE n_CONTRATOS.CODCONTRATO = n_PERIODOS.CODCONTRATO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CODCALENDARIO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CODCALENDARIO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CODCALENDARIO_id = n_CALENDARIOS.id FROM n_CALENDARIOS WHERE n_CALENDARIOS.CODCALENDARIO = n_PERIODOS.CODCALENDARIO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CONVENIO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CONVENIO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CONVENIO_id = n_TEXTOSCONVENIO.id FROM n_TEXTOSCONVENIO WHERE n_TEXTOSCONVENIO.CODCONVENIO = n_PERIODOS.CONVENIO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_OCUPACION_id()
        {
            string Tabla = "n_PERIODOS", Columna = "OCUPACION_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET OCUPACION_id = n_ocupaciones.id FROM n_ocupaciones WHERE n_ocupaciones.OCUPACION = n_PERIODOS.OCUPACION_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CATPROF_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CATPROF_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CATPROF_id = n_categorias.id FROM n_categorias WHERE n_categorias.codcategoria = n_PERIODOS.CATPROF_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_NIVSALARIAL_id()
        {
            string Tabla = "n_PERIODOS", Columna = "NIVSALARIAL_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET NIVSALARIAL_id = n_nivelsal.id FROM n_nivelsal WHERE n_nivelsal.CODNIVEL = n_PERIODOS.NIVSALARIAL_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_SECCION_id()
        {
            string Tabla = "n_PERIODOS", Columna = "SECCION_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET SECCION_id = n_secciones.id FROM n_secciones WHERE n_secciones.CODSECCION = n_PERIODOS.SECCION_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_MODALIDAD_id()
        {
            string Tabla = "n_PERIODOS", Columna = "MODALIDAD_i";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET MODALIDAD_i = n_.id FROM n_ WHERE n_. = n_PERIODOS.MODALIDAD_i";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_COLECTIVO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "COLECTIVO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET COLECTIVO_id = n_.id FROM n_ WHERE n_. = n_PERIODOS.COLECTIVO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_CNO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "CNO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET CNO_id = n_.id FROM n_ WHERE n_. = n_PERIODOS.CNO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_DEPARTAMENTO_id()
        {
            string Tabla = "n_PERIODOS", Columna = "DEPARTAMENTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET DEPARTAMENTO_id = n_ .id FROM n_ WHERE n_. = n_PERIODOS.DEPARTAMENTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PERIODOS_MANOBRA_id()
        {
            string Tabla = "n_PERIODOS", Columna = "MANOBRA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PERIODOS SET MANOBRA_id = n_.id FROM n_ WHERE n_. = n_PERIODOS.MANOBRA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        
        public void n_PRHACIENDA_CODEMPRESA_id()
        {
            string Tabla = "n_PRHACIENDA", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PRHACIENDA SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_PRHACIENDA.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PRHACIENDA_CODPROFESIONAL_id()
        {
            //string Tabla = "n_PRHACIENDA", Columna = "CODPROFESIONAL_id";
            //ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            //Query = "UPDATE n_PRHACIENDA SET CODPROFESIONAL_id = n_PROFESIONALES.id FROM n_PROFESIONALES WHERE n_PROFESIONALES.CODPROFESIONAL = n_PRHACIENDA.CODPROFESIONAL_id";
            //SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            //EstaInst.CommandTimeout = 0;
            //EstaInst.ExecuteNonQuery();
            //ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PRHACIENDA_CLAVE_id()
        {
            //string Tabla = "n_PRHACIENDA", Columna = "CLAVE_id";
            //ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            //Query = "UPDATE n_PRHACIENDA SET CLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.CLAVE = n_PRHACIENDA.CLAVE_id";
            //SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            //EstaInst.CommandTimeout = 0;
            //EstaInst.ExecuteNonQuery();
            //ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PRHACIENDA_SUBCLAVE_id()
        {
            //string Tabla = "n_PRHACIENDA", Columna = "SUBCLAVE_id";
            //ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            //Query = "UPDATE n_PRHACIENDA SET SUBCLAVE_id = n_CLAVESIRPF.id FROM n_CLAVESIRPF WHERE n_CLAVESIRPF.SUBCLAVE = n_PRHACIENDA.SUBCLAVE_id";
            //SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            //EstaInst.CommandTimeout = 0;
            //EstaInst.ExecuteNonQuery();
            //ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_PROFESIONALES_CODEMPRESA_id()
        {
            string Tabla = "n_PROFESIONALES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PROFESIONALES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_PROFESIONALES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PROFESIONALES_CODCALLE_id()
        {
            string Tabla = "n_PROFESIONALES", Columna = "CODCALLE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PROFESIONALES SET CODCALLE_id = n_CALLES.id FROM n_CALLES WHERE n_CALLES.CODCALLE = n_PROFESIONALES.CODCALLE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_PROFESIONALES_CODPROVINCIA_id()
        {
            string Tabla = "n_PROFESIONALES", Columna = "CODPROVINCIA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PROFESIONALES SET CODPROVINCIA_id = n_PROVINCIAS.id FROM n_PROVINCIAS WHERE n_PROVINCIAS.CODPROVINCIA = n_PROFESIONALES.CODPROVINCIA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_PROVINCIAS_CODCOMUNIDAD_id()
        {
            string Tabla = "n_PROVINCIAS", Columna = "CODCOMUNIDAD_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_PROVINCIAS SET CODCOMUNIDAD_id = n_COMUNIDADES.id FROM n_COMUNIDADES WHERE n_COMUNIDADES.CODCOMUNIDAD = n_PROVINCIAS.CODCOMUNIDAD_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_NOMINASTRAMOSDIARIOS_CODEMPRESA_id()
        {
            string Tabla = "n_NOMINASTRAMOSDIARIOS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASTRAMOSDIARIOS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_NOMINASTRAMOSDIARIOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_NOMINASTRAMOSDIARIOS_CAUSAFALTA_id()
        {
            string Tabla = "n_NOMINASTRAMOSDIARIOS", Columna = "CAUSAFALTA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASTRAMOSDIARIOS SET CAUSAFALTA_id = n_AUSENCIASCODIGOS.id FROM n_AUSENCIASCODIGOS WHERE n_AUSENCIASCODIGOS.CODIGO = n_NOMINASTRAMOSDIARIOS.CAUSAFALTA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRASCENDIENTES_CODEMPRESA_id()
        {
            string Tabla = "n_TRASCENDIENTES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRASCENDIENTES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRASCENDIENTES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRCALENDARIO_CODEMPRESA_id()
        {
            string Tabla = "n_TRCALENDARIO", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRCALENDARIO SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRCALENDARIO.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRDESCENDIENTES_CODEMPRESA_id()
        {
            string Tabla = "n_TRDESCENDIENTES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRDESCENDIENTES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRDESCENDIENTES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRECONOMICOS_CODEMPRESA_id()
        {
            string Tabla = "n_TRECONOMICOS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRECONOMICOS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRECONOMICOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRECONOMICOS_CODCONCEPTO_id()
        {
            string Tabla = "n_TRECONOMICOS", Columna = "CODCONCEPTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRECONOMICOS SET CODCONCEPTO_id = n_CONCEPTOS.id FROM n_CONCEPTOS WHERE n_CONCEPTOS.CODCONCEPTO = n_TRECONOMICOS.CODCONCEPTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TROBSERVACIONES_CODEMPRESA_id()
        {
            string Tabla = "n_TROBSERVACIONES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TROBSERVACIONES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TROBSERVACIONES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRPRESTAMOS_CODEMPRESA_id()
        {
            string Tabla = "n_TRPRESTAMOS", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRPRESTAMOS SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRPRESTAMOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRPRESTAMOS_CODCONCEPTO_id()
        {
            string Tabla = "n_TRPRESTAMOS", Columna = "CODCONCEPTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRPRESTAMOS SET CODCONCEPTO_id = n_CONCEPTOS.id FROM n_CONCEPTOS WHERE n_CONCEPTOS.CODCONCEPTO = n_TRPRESTAMOS.CODCONCEPTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRRETENJUZGADO_CODEMPRESA_id()
        {
            string Tabla = "n_TRRETENJUZGADO", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRRETENJUZGADO SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRRETENJUZGADO.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRRETENJUZGADO_CODCONCEPTO_id()
        {
            string Tabla = "n_TRRETENJUZGADO", Columna = "CODCONCEPTO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRRETENJUZGADO SET CODCONCEPTO_id = n_CONCEPTOS.id FROM n_CONCEPTOS WHERE n_CONCEPTOS.CODCONCEPTO = n_TRRETENJUZGADO.CODCONCEPTO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_TRABAJADORES_CODEMPRESA_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "CODEMPRESA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET CODEMPRESA_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_TRABAJADORES.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRABAJADORES_CODCALLE_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "CODCALLE_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET CODCALLE_id = n_CALLES.id FROM n_CALLES WHERE n_CALLES.CODCALLE = n_TRABAJADORES.CODCALLE_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRABAJADORES_CODPROVINCIA_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "CODPROVINCIA_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET CODPROVINCIA_id = n_PROVINCIAS.id FROM n_PROVINCIAS WHERE n_PROVINCIAS.CODPROVINCIA = n_TRABAJADORES.CODPROVINCIA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRABAJADORES_PAIS_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "PAIS_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET PAIS_id = n_PAISES.id FROM n_PAISES WHERE n_PAISES.CODPAIS = n_TRABAJADORES.PAIS_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRABAJADORES_NACIONALIDAD_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "NACIONALIDAD_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET NACIONALIDAD_id = n_PAISES.id FROM n_PAISES WHERE n_PAISES.CODPAIS = n_TRABAJADORES.NACIONALIDAD_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }
        public void n_TRABAJADORES_GRUPO_id()
        {
            string Tabla = "n_TRABAJADORES", Columna = "GRUPO_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_TRABAJADORES SET GRUPO_id = n_GRUPOS.id FROM n_GRUPOS WHERE n_GRUPOS.CODGRUPO = n_TRABAJADORES.GRUPO_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void n_NOMINASCONCEPTOS_CODEMPRESA_id()
        {
            string Tabla = "n_NOMINASCONCEPTOS", Columna = "CodEmpresa_id";
            ActualizarIndicesTabla(Tabla, Columna, false, false, false, true, true);
            Query = "UPDATE n_NOMINASCONCEPTOS SET CodEmpresa_id = n_EMPRESAS.id FROM n_EMPRESAS WHERE n_EMPRESAS.CODEMPRESA = n_NOMINASCONCEPTOS.CODEMPRESA_id";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
            ActualizarIndicesTabla(Tabla, Columna, false, false, true, false, true);
        }

        public void ActualizarIndicesTabla(string NombreTabla, string NombreColumna, bool ActualizarCentros, bool ActualizarTrabajadores, bool CambiarColumnaAInt, bool CambiarColumnaVarchar50, bool ActualizarIndice)
        {
            string _rdo = "create index i01_" + NombreTabla + " on " + NombreTabla + " (instalacion_id,id";

            if (ActualizarTrabajadores)
            {
                Query = "update " + NombreTabla + " " +
                               "set CODTRABAJADOR_id = n_TRABAJADORES.id " +
                               "from n_TRABAJADORES " +
                               "where n_TRABAJADORES.CODEMPRESA_id = " + NombreTabla + ".CODEMPRESA_id " +
                               "and n_TRABAJADORES.CODTRABAJADOR = " + NombreTabla + ".CODTRABAJADOR_id ";
                SqlCommand EstaInst0 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst0.CommandTimeout = 0;
                EstaInst0.ExecuteNonQuery();
            }

            if (ActualizarCentros)
            {
                Query = "update " + NombreTabla + " " +
                               "set CODCENTRO_id = n_CENTROS.id " +
                               "from n_CENTROS " +
                               "where n_CENTROS.CODEMPRESA_id = " + NombreTabla + ".CODEMPRESA_id " +
                               "and n_CENTROS.CODCENTRO = " + NombreTabla + ".CODCENTRO_id ";
                SqlCommand EstaInst1 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst1.CommandTimeout = 0;
                EstaInst1.ExecuteNonQuery();
            }

            if (ActualizarIndice)
            {
                string _tmp = "";

                string Comando = "SELECT AC.[name] " +
                               "AS[column_name] " +
                               "FROM sys.[tables] AS T " +
                               "  INNER JOIN sys.[indexes] I ON T.[object_id] = I.[object_id] " +
                               "  INNER JOIN sys.[index_columns] IC ON I.[object_id] = IC.[object_id] " +
                               "  INNER JOIN sys.[all_columns] AC ON T.[object_id] = AC.[object_id] AND IC.[column_id] = AC.[column_id] " +
                               "WHERE T.[is_ms_shipped] = 0 AND I.[type_desc] <> 'HEAP'  " +
                               "  and I.[name] = 'i01_" + NombreTabla + "' " +
                               "  and AC.[name] <> '" + NombreColumna + "' " +
                               "  and AC.[name] <> 'INSTALACION_ID' " +
                               "  and AC.[name] <> 'ID' " +
                               "ORDER BY T.[name], I.[index_id], IC.[key_ordinal] ";
                string Conecta = this.StringConectaNominaDestino;
                using (SqlConnection connection = new SqlConnection(Conecta))
                {
                    connection.Open();
                    SqlCommand select2 = new SqlCommand(Comando, connection);
                    SqlDataReader reader2 = select2.ExecuteReader();
                    if (reader2.HasRows)
                    {
                        while (reader2.Read())
                        {
                            _tmp = Convert.ToString(reader2["column_name"]);
                            _rdo += "," + _tmp;
                        }
                        reader2.Close();
                    }
                    _rdo += ")";
                    connection.Close();
                }

                Query = "DROP INDEX " + NombreTabla + ".i01_" + NombreTabla;
                SqlCommand EstaInst2 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst2.CommandTimeout = 0;
                EstaInst2.ExecuteNonQuery();
            }

            if (CambiarColumnaAInt)
            {
                Query = "UPDATE " + NombreTabla + " SET " + NombreColumna + " = '-1' WHERE " + NombreColumna + " IS NULL or ISNUMERIC(" + NombreColumna + ") = 0 ";
                SqlCommand EstaInst31 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst31.CommandTimeout = 0;
                EstaInst31.ExecuteNonQuery();

                Query = "ALTER TABLE " + NombreTabla + " ALTER COLUMN " + NombreColumna + " int NOT NULL;";
                SqlCommand EstaInst32 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst32.CommandTimeout = 0;
                EstaInst32.ExecuteNonQuery();
            }

            if(CambiarColumnaVarchar50)
            {
                Query = "ALTER TABLE " + NombreTabla + " ALTER COLUMN " + NombreColumna + " VARCHAR (50) NULL;";
                SqlCommand EstaInst4 = new SqlCommand(Query, this.ConexionSLG);
                EstaInst4.CommandTimeout = 0;
                EstaInst4.ExecuteNonQuery();
            }

            if (ActualizarIndice)
            {
                SqlCommand EstaInst5 = new SqlCommand(_rdo, this.ConexionSLG);
                EstaInst5.CommandTimeout = 0;
                EstaInst5.ExecuteNonQuery();
            }

            //if (NombreColumna == "CODEMPRESA_id") // SI EL F2 ES CODEMPRESA_id, no es necesario y se borra
            //{
            //    Query = "ALTER TABLE " + NombreTabla + " DROP COLUMN CODEMPRESA_id; ";
            //    EstaInst = new SqlCommand(Query, this.ConexionSLG);
            //    EstaInst.CommandTimeout = 0;
            //    EstaInst.ExecuteNonQuery();
            //}
        }
        
        public void Particularidades()
        {
            // Crear indices y pk a la tabla de provincias
            Query = "alter table c_provincias add CONSTRAINT[PK_c_provincias] PRIMARY KEY CLUSTERED ([ID] ASC)";
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.ExecuteNonQuery();
            Query = "create index i01_c_provincias on c_provincias (instalacion_id,codigo)";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.ExecuteNonQuery();

            // Crear indices y pk a la tabla de localidades
            Query = "alter table c_localidades add CONSTRAINT[PK_c_localidades] PRIMARY KEY CLUSTERED ([ID] ASC)";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.ExecuteNonQuery();
            Query = "create index i01_c_localidades on c_localidades (instalacion_id,codigo)";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.ExecuteNonQuery();
        }

        public void AnadirIdPkIndices(ManagerNomina _mn, string NombreTabla, string NombreNuevo)
        {
            // Crear nueva tabla temporal 
            Query = "select * into NewTable from " + NombreTabla;
            SqlCommand EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Añadir campo id
            Query = "alter table NewTable add id int IDENTITY(1,1) PRIMARY KEY not null";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Añadir el nivel de acceso + los 4 campos de instalaciones
            Query = "alter table Newtable add instalacion_id int, instalacionemp_id int, instalacioncent_id int, instalaciongrup_id int";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Actualizar los 4 valores de los campos de instalaciones
            Query = "update NewTable set instalacion_id = " + _mn.login_datos.Instalacion + ", instalacionemp_id = 0, instalacioncent_id = 0, instalaciongrup_id = 0";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Crear nueva tabla definitiva con el id en primera posicion
            Query = this.CamposDeTabla(NombreTabla, NombreNuevo);
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Crear primary key al campo id
            Query = "alter table " + NombreNuevo + " add CONSTRAINT[PK_" + NombreNuevo + "] PRIMARY KEY CLUSTERED ([ID] ASC)";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Crear indice
            Query = this.IndicesDeTabla(NombreTabla, NombreNuevo);
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Borrar tabla original
            Query = "drop table " + NombreTabla;
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();

            // Borrar tablas usadas como copia
            Query = "drop table NewTable";
            EstaInst = new SqlCommand(Query, this.ConexionSLG);
            EstaInst.CommandTimeout = 0;
            EstaInst.ExecuteNonQuery();
        }

        public string CamposDeTabla(string NombreTabla, string NombreNuevo)
        {
            string _rdo = "Select id";
            string Comando = "";
            string Conecta = this.StringConectaNominaOrigen;

            Comando = "SELECT COLUMN_NAME FROM information_schema.columns " +
                      "WHERE TABLE_NAME = '" + NombreTabla + "'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _rdo = _rdo + "," + Convert.ToString(reader["COLUMN_NAME"]);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            _rdo = _rdo + ", instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id " +
                   "into " + NombreNuevo + " from NewTable";
            return _rdo;
        }

        public string IndicesDeTabla(string NombreTabla, string NombreNuevo)
        {
            string _rdo = " (instalacion_id,id";
            string Comando = "";
            string Conecta = this.StringConectaNominaOrigen;

            Comando = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE " +
                      "WHERE TABLE_NAME = '" + NombreTabla + "' AND CONSTRAINT_NAME LIKE 'PK%'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _rdo = _rdo + "," + Convert.ToString(reader["COLUMN_NAME"]);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            _rdo = "create index i01_" + NombreNuevo + " on " + NombreNuevo + _rdo + ")";

            return _rdo;
        }

        public void EjecutarScripts(ManagerNomina _mn)
        {
            SqlConnection Conexion = new SqlConnection(this.StringConectaNominaDestino);

            // Acceso a la carpeta
            string RutaInicio = @"C:\ApliWeb\NominaWeb\Web\save\Scripts";
            int x = 0; int y = 0; string tabla = "";
            DirectoryInfo ElDirectorio = new DirectoryInfo(RutaInicio);
            if (ElDirectorio.Exists == true)
            {
                foreach (FileInfo ElAdjunto in ElDirectorio.GetFiles())
                {
                    if (ElAdjunto.Name.Contains(".sql") == false)
                    {
                        continue;
                    }

                    using (var file = new System.IO.StreamReader(ElAdjunto.FullName))
                    {
                        string line;
                        while ((line = file.ReadLine()) != null)
                        {
                            if (line == "GO" || line.Contains("USE"))
                            {
                                continue;
                            }
                            // Comienzo de una tabla
                            if (line.Contains("SET IDENTITY_INSERT [dbo].["))
                            {
                                if (line.Contains("] ON"))
                                {
                                    x = line.IndexOf(".["); y = line.IndexOf("] ON");

                                    tabla = line.Substring(x + 2, (y - x - 2));
                                    string Comando = "delete from " + tabla;
                                    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                                    EstaInst.ExecuteNonQuery();

                                    string Comando11 = line;
                                    SqlCommand EstaInst11 = new SqlCommand(Comando11, Conexion);
                                    EstaInst11.ExecuteNonQuery();
                                }
                            }
                            // Es una insert
                            if (line.Contains("]) VALUES ("))
                            {
                                string Comando1 = line;
                                try
                                {
                                    SqlCommand EstaInst1 = new SqlCommand(Comando1, Conexion);
                                    EstaInst1.ExecuteNonQuery();
                                }
                                catch { }
                            }
                            // Fin de una tabla
                            if (line.Contains("SET IDENTITY_INSERT [dbo].["))
                            {
                                if (line.Contains("] OFF"))
                                {
                                    string Comando22 = line;
                                    SqlCommand EstaInst22 = new SqlCommand(Comando22, Conexion);
                                    EstaInst22.ExecuteNonQuery();
                                }
                            }

                        }
                    }
                }
            }
        }
        
    }
}
