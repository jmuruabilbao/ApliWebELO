using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class CPostales
    {
        #region get/set
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string poblacion;
        public string Poblacion
        {
            get { return poblacion; }
            set { poblacion = value; }
        }
        private string descripcion;
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        private string provincia;
        public string Provincia
        {
            get { return provincia; }
            set { provincia = value; }
        }
        private string pais;
        public string Pais
        {
            get { return pais; }
            set { pais = value; }
        }
        private string codigopo;
        public string CodigoPo
        {
            get { return codigopo; }
            set { codigopo = value; }
        }
        private string nombrepo;
        public string NombrePo
        {
            get { return nombrepo; }
            set { nombrepo = value; }
        }
        private string nombreprovincia;
        public string NombreProvincia
        {
            get { return nombreprovincia; }
            set { nombreprovincia = value; }
        }
        private string codigoprovincia;
        public string CodigoProvincia
        {
            get { return codigoprovincia; }
            set { codigoprovincia = value; }
        }
        private string nombrepais;
        public string NombrePais
        {
            get { return nombrepais; }
            set { nombrepais = value; }
        }
        private string codigopais;
        public string CodigoPais
        {
            get { return codigopais; }
            set { codigopais = value; }
        }
        private int instalacion_id;
        public int Instalacion_id
        {
            get { return instalacion_id; }
            set { instalacion_id = value; }
        }
        private int instalacionEmp;
        public int InstalacionEmp
        {
            get { return instalacionEmp; }
            set { instalacionEmp = value; }
        }
        private int instalacionCent;
        public int InstalacionCent
        {
            get { return instalacionCent; }
            set { instalacionCent = value; }
        }
        private int instalacionGrup;
        public int InstalacionGrup
        {
            get { return instalacionGrup; }
            set { instalacionGrup = value; }
        }
        #endregion

        public void CrearCPostales(ManagerNomina _mn, string Poblacion, string Descripcion, string Provincia, string Pais)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "insert into c_CPostales "+
                      "(poblacion, descripcion, provincia, pais, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                      "values ('" + Poblacion + "', '" + Descripcion + "', '" + 
                      Provincia + "', '" + Pais + "','" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarCPostales(ManagerNomina _mn, int Codigo)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_cpostales", Codigo);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "delete from c_CPostales where id = " + Codigo + " and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public void ActualizarCPostales(ManagerNomina _mn, string Poblacion, string Descripcion, string Provincia, string Pais, int Codigo)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "update c_CPostales set poblacion = '" + Poblacion + "', "+
                      "descripcion = '" + Descripcion + "', provincia = '" + Provincia + "', pais = '" + Pais + "', "+
                      "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "where id = '" + Codigo + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<CPostales> ListaCPostales(ManagerNomina _mn, string litwhere)
        {
            List<CPostales> LosTopes = new List<CPostales>();

            string litwheremontado = " where c_cpostales.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_cpostales.id, " +
                             "c_cpostales.poblacion, " +
                             "c_cpostales.descripcion, " +
                             "c_cpostales.provincia, " +
                             "c_pais.nombre nombre1, " +
                             "c_provincia.nombre nombre2, " +
                             "c_cpostales.instalacion_id,c_cpostales.instalacionemp_id,c_cpostales.instalacioncent_id,c_cpostales.instalaciongrup_id " +
                       "from c_cpostales " +
                       "left join c_pais on c_pais.codigo  = c_cpostales.pais " +
                       "left join c_provincia on c_provincia.codigo  = c_cpostales.provincia " +
                       litwheremontado +" "+
                       " and c_cpostales.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                       " and c_cpostales.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                       " and c_cpostales.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                       " order by poblacion ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        CPostales ElTope = new CPostales();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Poblacion = Convert.ToString(reader["poblacion"]);
                        ElTope.Descripcion = Convert.ToString(reader["descripcion"]);
                        ElTope.Provincia = Convert.ToString(reader["provincia"]);
                        ElTope.Pais = Convert.ToString(reader["nombre1"]);
                        ElTope.NombreProvincia = Convert.ToString(reader["nombre2"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);                       

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }


        public List<CPostales> ListaProvincia(ManagerNomina _mn)
        {
            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select distinct c_provincia.codigo, c_provincia.nombre " +
                      "from c_provincia "+
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        CPostales ElTope = new CPostales();
                        ElTope.CodigoProvincia = Convert.ToString(reader["codigo"]);
                        ElTope.NombreProvincia = Convert.ToString(reader["nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<CPostales> ListaPais(ManagerNomina _mn)
        {
            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;


            Comando = "select distinct c_pais.codigo, c_pais.nombre " +
                      "from c_pais "+
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        CPostales ElTope = new CPostales();
                        ElTope.CodigoPais = Convert.ToString(reader["codigo"]);
                        ElTope.NombrePais = Convert.ToString(reader["nombre"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }


        public int ComprobarRegistro(ManagerNomina _mn, int Codigo, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and (identificador = " + Codigo + " or nombre COLLATE Modern_Spanish_CI_AI =  '" + Nombre + "')";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and identificador <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_cpostales.identificador,c_cpostales.nombre " +
                      "from c_cpostales " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["identificador"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        if (Identificador == _Identificador)
                        {
                            DatosError = 1; //Se repite el codigo
                        }
                        if (Nombre == _Nombre)
                        {
                            DatosError = 2; //Se repite el nombre
                        }

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }

        public int ComprobarCodigo(ManagerNomina _mn, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "";


            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and c_cpostales.poblacion = " + Codigo;
            }
            else
            {
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and c_cpostales.poblacion = " + Codigo + " and id <> " + Identificador + "";
            }

            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_cpostales.poblacion " +
                      "from c_cpostales " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["poblacion"]);

                        if (Codigo == _Identificador)
                        {
                            DatosError = 1; //Se repite el codigo
                        }

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }

        public int ComprobarNombre(ManagerNomina _mn, int Codigo, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " + 
                             "and identificador <> " + Codigo + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_cpostales.identificador,c_cpostales.nombre " +
                      "from c_cpostales " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["identificador"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        ManagerNomina _miNomina = new ManagerNomina();
                        DatosError = _miNomina.ComprobarSignos(Nombre, _Nombre);

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }



        public CPostales()
        {

        }
    }

}
