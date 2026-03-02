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
namespace NominaWeb
{
    public class Hacienda10T
    {
        public string DniTrabajador { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string ContrasenaPDF { get; set; }
        public string DescProvTrab { get; set; }
        public string CIF { get; set; }
        public string RazonSocial { get; set; }
        public string DescProvEmpr { get; set; }
        public string DniRepre { get; set; }
        public string NombreRepresen { get; set; }
        public string CargoRepresen { get; set; }
        public string PoblaEmpre { get; set; }
        public string Domicilio { get; set; }
        public string Numero { get; set; }
        public string Piso { get; set; }
        public string Mano { get; set; }
        public string CPostal { get; set; }

        public class Casillas
        {
            public string ImporteIntegro { get; set; }
            public string ImporteNoIntegrar { get; set; }
            public string ImporteIntegrar { get; set; }
            public string ImporteRetenido { get; set; }
        }
        public class CodEmprYTrab
        {
            public string CodigoEmpresa { get; set; }
            public string CodigoEmpleado { get; set; }
        }

        public class CrystalImpimir10TBizkaia
        {
            public int AGNO { get; set; }
            public string CIF { get; set; }
            public string RAZONSOCIAL { get; set; }
            public string POBLACION { get; set; }
            public string PROVINCIAEMP { get; set; }
            public string DNIREPRE { get; set; }
            public string REPRESEN { get; set; }
            public string DESCCARGO { get; set; }
            public string DNI { get; set; }
            public string APELLIDO1 { get; set; }
            public string APELLIDO2 { get; set; }
            public string APELLIDOS { get; set; }
            public string NOMBRE { get; set; }
            public string CODIGO { get; set; }
            public string PROVINCIATRAB { get; set; }
            public string C1 { get; set; }
            public string C2 { get; set; }
            public string C3 { get; set; }
            public string C4 { get; set; }
            public string C5 { get; set; }
            public string C6 { get; set; }
            public string C7 { get; set; }
            public string C8 { get; set; }
            public string C9 { get; set; }
            public string C10 { get; set; }
            public string C11 { get; set; }
            public string C12 { get; set; }
            public string C13 { get; set; }
            public string C14 { get; set; }
            public string C15 { get; set; }
            public string C16 { get; set; }
            public string C17 { get; set; }
            public string C18 { get; set; }
            public string C19 { get; set; }
            public string C20 { get; set; }
            public string C21 { get; set; }
            public string C22 { get; set; }
            public string C23 { get; set; }
            public string C24 { get; set; }
            public string C25 { get; set; }
            public string C26 { get; set; }
            public string C27 { get; set; }
            public string C28 { get; set; }
            public string C29 { get; set; }
            public string C30 { get; set; }
            public string C31 { get; set; }
            public string C32 { get; set; }
            public string C33 { get; set; }
            public string C34 { get; set; }
            public string C35 { get; set; }
            public string C36 { get; set; }
            public string C37 { get; set; }
            public string C38 { get; set; }
            public string C39 { get; set; }
            public string C40 { get; set; }
            public string C41 { get; set; }
            public string C42 { get; set; }
            public string C43 { get; set; }
            public string C44 { get; set; }
            public string C45 { get; set; }
            public string DIA { get; set; }
            public string MES { get; set; }
            public string ANO { get; set; }
        }

        public string GetHacienda(ManagerNomina _mn, string CodEmpresa, string CodTrabajador, int Agno)
        {
            Hacienda10T ElTope = new Hacienda10T();
            string _rdo = "";
            string litwhere = " where ";
            litwhere += "     NOMINASIRPF.CODEMPRESA    = '" + CodEmpresa + "' ";
            litwhere += " and NOMINASIRPF.CODTRABAJADOR = '" + CodTrabajador + "' ";
            litwhere += " and NOMINASIRPF.AGNOIRPF      = '" + Agno + "' ";
            
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;
            string Comando = "select distinct HACIENDA " +
                             "from NOMINASIRPF ";

            if (!string.IsNullOrEmpty(litwhere)) Comando += litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _rdo = Convert.ToString(reader["HACIENDA"]);
                        break;
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return _rdo;
        }
        
        public List<CodEmprYTrab> GetDistintosTrabajadores(ManagerNomina _mn, string TrabOProf, string Empresa, int Agno)
        {
            List<CodEmprYTrab> LosTopes = new List<CodEmprYTrab>();
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;

            StringBuilder sRb = new StringBuilder("SELECT ");

            if (TrabOProf == "T")
            {
                sRb.Append(" DISTINCT NOMINASIRPF.CODEMPRESA_id, NOMINASIRPF.CODTRABAJADOR_id CODIGOEMPLEADO ");
                sRb.Append(" FROM NOMINASIRPF ");

                if (_mn.login_datos.instalacion_datos.ActivaNivelSeguridad == "S")
                {
                    if (_mn.login_datos.NivelAcceso > -1)
                    {
                        sRb.Append(" INNER JOIN TRABAJADORES ON TRABAJADORES.CODEMPRESA_id = NOMINASIRPF.CODEMPRESA_id AND TRABAJADORES.CODTRABAJADOR = NOMINASIRPF.CODTRABAJADOR_id ");
                        sRb.Append(" INNER JOIN EMPRESAS     ON EMPRESAS.CODEMPRESA     = TRABAJADORES.CODEMPRESA_id ");
                    }
                }

                sRb.Append("WHERE NOMINASIRPF.CODEMPRESA_id = '" + Empresa + "' ");
                sRb.Append("  AND NOMINASIRPF.AGNOIRPF   = '" + Agno + "' ");

                if (_mn.login_datos.instalacion_datos.ActivaNivelSeguridad == "S")
                {
                    if (_mn.login_datos.NivelAcceso > -1)
                    {
                        sRb.Append(" AND TRABAJADORES.NIVELACCESO <= '" + _mn.login_datos.NivelAcceso + "' ");
                        sRb.Append(" AND EMPRESAS.NIVELACCESO     <= '" + _mn.login_datos.NivelAcceso + "' ");
                    }
                }
            }
            else
            {
                sRb.Append("DISTINCT PRHACIENDA.CODEMPRESA_id, PRHACIENDA.CODPROFESIONAL CODIGOEMPLEADO ");
                sRb.Append("FROM PRHACIENDA ");
                sRb.Append("WHERE NOMINASIRPF.CODEMPRESA_id = '" + Empresa + "' ");
                sRb.Append("  AND NOMINASIRPF.AGNO = '" + Agno + "' ");
            }

            string Comando = sRb.ToString();
            
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        CodEmprYTrab ElTope = new CodEmprYTrab();
                        ElTope.CodigoEmpresa = Convert.ToString(reader["CODEMPRESA_id"]);
                        ElTope.CodigoEmpleado = Convert.ToString(reader["CODIGOEMPLEADO"]);
                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public Hacienda10T DatosCabecera(ManagerNomina _mn, string CodEmpresa, string CodTrabajador)
        {
            Hacienda10T ElTope = new Hacienda10T();
            ElTope.DniTrabajador = null;

            string litwhere = " where ";
            litwhere += "     TRABAJADORES.CODEMPRESA_id  = '" + CodEmpresa + "' ";
            litwhere += " and TRABAJADORES.CODTRABAJADOR = '" + CodTrabajador + "' ";

            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;
            string Comando = "select TRABAJADORES.DNI, TRABAJADORES.APELLIDO1 + ' ' + TRABAJADORES.APELLIDO2 + ', ' + TRABAJADORES.NOMBRE NombreCompleto, A.DESCPROVINCIA PROVTRAB, " +
                             "       TRABAJADORES.EMAIL, TRABAJADORES.EMAILCLAVE, " + 
                             "       EMPRESAS.CIF, EMPRESAS.RAZONSOCIAL, B.DESCPROVINCIA PROVEMPR, " +
                             "       EMPRESAS.DNIREPRE, EMPRESAS.NOMBREPRE, EMPRESAS.CARGOREPRE_id,    " +
                             "       EMPRESAS.CODLOCALIDAD_id POBLAEMPR,  EMPRESAS.DOMICILIO, EMPRESAS.NUMERO, " +
	                         "       EMPRESAS.PISO, EMPRESAS.MANO, EMPRESAS.CPOSTAL " +
                             "from TRABAJADORES                                                    " +
                             "left join EMPRESAS on EMPRESAS.CODEMPRESA = TRABAJADORES.CODEMPRESA_id  " +
                             "left join PROVINCIAS A on A.CODPROVINCIA = TRABAJADORES.CODPROVINCIA_id    " +
                             "left join PROVINCIAS B on B.CODPROVINCIA = EMPRESAS.CODPROVINCIA_id        ";

            if (!string.IsNullOrEmpty(litwhere)) Comando += litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ElTope.DniTrabajador = Convert.ToString(reader["DNI"]);
                        ElTope.NombreCompleto = Convert.ToString(reader["NombreCompleto"]);
                        ElTope.DescProvTrab = Convert.ToString(reader["PROVTRAB"]);
                        ElTope.Email = Convert.ToString(reader["EMAIL"]);
                        ElTope.ContrasenaPDF = Convert.ToString(reader["EMAILCLAVE"]);
                        ElTope.CIF = Convert.ToString(reader["CIF"]);
                        ElTope.RazonSocial = Convert.ToString(reader["RAZONSOCIAL"]);
                        ElTope.DescProvEmpr = Convert.ToString(reader["PROVEMPR"]);
                        ElTope.DniRepre = Convert.ToString(reader["DNIREPRE"]);
                        ElTope.NombreRepresen = Convert.ToString(reader["NOMBREPRE"]);
                        ElTope.CargoRepresen = Convert.ToString(reader["CARGOREPRE_id"]);
                        ElTope.PoblaEmpre = Convert.ToString(reader["POBLAEMPR"]);
                        ElTope.Domicilio = Convert.ToString(reader["DOMICILIO"]);
                        ElTope.Numero = Convert.ToString(reader["NUMERO"]);
                        ElTope.Piso = Convert.ToString(reader["PISO"]);
                        ElTope.Mano = Convert.ToString(reader["MANO"]);
                        ElTope.CPostal = Convert.ToString(reader["CPOSTAL"]);
                        break;
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return ElTope;
        }
        
        public Casillas DatosLinea(ManagerNomina _mn, string CodEmpresa, string CodTrabajador, int Agno, string TipoRetribucion, string Clave, string SubClave, string Repercutido, string where)
        {
            Casillas ElTope = new Casillas();
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;

            string litwhere = "";
            if (!string.IsNullOrEmpty(CodEmpresa))      litwhere += " where CODEMPRESA_id  = '" + CodEmpresa + "' ";
            if (!string.IsNullOrEmpty(CodTrabajador))   litwhere += " AND CODTRABAJADOR_id = '" + CodTrabajador + "' ";
            if (Agno > 1950)                            litwhere += " AND AGNOIRPF         = '" + Agno + "' ";
            if (!string.IsNullOrEmpty(Clave))           litwhere += " AND CLAVE_id         = '" + Clave + "' ";
            if (!string.IsNullOrEmpty(TipoRetribucion)) litwhere += " AND TIPORETRIBUCION  = '" + TipoRetribucion + "' ";
            if (!string.IsNullOrEmpty(SubClave))        litwhere += " AND SUBCLAVE_id      = '" + SubClave + "' ";
            if (!string.IsNullOrEmpty(Repercutido))     litwhere += " AND REPERCUTIDO      = '" + Repercutido + "' ";
            if (!string.IsNullOrEmpty(where))           litwhere += where;


            string Comando = "SELECT isnull(SUM(IMPORTEINTEGRO), '0') IMPORTEINTEGRO, isnull(SUM(IMPORTENOINTEGRAR), '0') IMPORTENOINTEGRAR, isnull(SUM(IMPORTERETENIDO), '0') IMPORTERETENIDO " +
                             "FROM NOMINASIRPF " + litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ElTope.ImporteIntegro    = Convert.ToDouble(reader["IMPORTEINTEGRO"])    == 0 ? "" : Convert.ToDouble(reader["IMPORTEINTEGRO"]).ToString();
                        ElTope.ImporteNoIntegrar = Convert.ToDouble(reader["IMPORTENOINTEGRAR"]) == 0 ? "" : Convert.ToDouble(reader["IMPORTENOINTEGRAR"]).ToString();
                        double _resta = (Convert.ToDouble(reader["IMPORTEINTEGRO"]) - Convert.ToDouble(reader["IMPORTENOINTEGRAR"]));
                        ElTope.ImporteIntegrar   = _resta == 0 ? "" : _resta.ToString();
                        ElTope.ImporteRetenido   = Convert.ToDouble(reader["IMPORTERETENIDO"]) == 0 ? "" : Convert.ToDouble(reader["IMPORTERETENIDO"]).ToString();
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return ElTope;
        }

        public Casillas DatosLineaProfesionales(ManagerNomina _mn, string CodEmpresa, string CodTrabajador, int Agno, string Clave, string TipoRetribucion, string where)
        {
            Casillas ElTope = new Casillas();
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;

            string litwhere = "";

            if (!string.IsNullOrEmpty(CodEmpresa))      litwhere += " where CODEMPRESA_id = '" + CodEmpresa + "' ";
            if (!string.IsNullOrEmpty(CodTrabajador))   litwhere += " AND CODPROFESIONAL  = '" + CodTrabajador + "' ";
            if (Agno > 1950)                            litwhere += " AND AGNO            = '" + Agno + "' ";
            if (!string.IsNullOrEmpty(Clave))           litwhere += " AND CLAVE           = '" + Clave + "' ";
            if (!string.IsNullOrEmpty(TipoRetribucion)) litwhere += " AND TIPORETRIBUCION = '" + TipoRetribucion + "' ";
            if (!string.IsNullOrEmpty(where))           litwhere += where;


            string Comando = "SELECT ISNULL(SUM(BASE1+BASE2+BASE3+BASE4+BASE5+BASE6+BASE7+BASE8+BASE9+BASE10+BASE11+BASE12), '0') IMPORTEINTEGRO , " +
                             "ISNULL(SUM(RETENIDO1+RETENIDO2+RETENIDO3+RETENIDO4+RETENIDO5+RETENIDO6+RETENIDO7+RETENIDO8+RETENIDO9+RETENIDO10+RETENIDO11+RETENIDO12), '0') IMPORTERETENIDO " +
                             " FROM PRHACIENDA " + litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ElTope.ImporteIntegro = Convert.ToDouble(reader["IMPORTEINTEGRO"]) == 0 ? "0" : Convert.ToDouble(reader["IMPORTEINTEGRO"]).ToString();
                        ElTope.ImporteRetenido = Convert.ToDouble(reader["IMPORTERETENIDO"]) == 0 ? "0" : Convert.ToDouble(reader["IMPORTERETENIDO"]).ToString();
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return ElTope;
        }

        public Casillas DatosCasilla25(ManagerNomina _mn, string litwhere)
        {
            Casillas ElTope = new Casillas();
            string Conecta = _mn.login_datos.instalacion_datos.ConexionOtra;
            string Comando = "SELECT isnull(SUM(IMPORTEINTEGRO), '0') IMPORTEINTEGRO " +
                             "FROM NOMINASIRPF ";

            if (!string.IsNullOrEmpty(litwhere)) Comando += litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ElTope.ImporteIntegro = Convert.ToDouble(reader["IMPORTEINTEGRO"]) == 0 ? "" : Convert.ToDouble(reader["IMPORTEINTEGRO"]).ToString();
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return ElTope;
        }


        public Hacienda10T()
        {

        }
    }

}
