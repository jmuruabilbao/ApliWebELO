using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Provincias
    {
        #region get/set
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }

        private int codigo;
        public int Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        private String nombre;
        public String Nombre
        {
            get { return nombre; }
            set { nombre = value; }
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

        public void CrearProvincias(ManagerNomina _mn, int Codigo, string Nombre)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "insert into c_provincia (codigo, nombre, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                      "values ('" + Codigo + "','" + Nombre + "','" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroprovincias = null;
            new MaestrosEnMemoria().CargaMaestro_Provincias(_mn);
        }

        public string BorrarProvincias(ManagerNomina _mn, int IdTaskLog)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_provincia", IdTaskLog);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "delete from c_provincia " +
                      "where Id = '" + IdTaskLog + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroprovincias = null;
            new MaestrosEnMemoria().CargaMaestro_Provincias(_mn);

            return "";
        }

        public void UpdateRegistro(ManagerNomina _mn, int Identificador, string Nombre)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "update c_provincia " +
                      "set nombre = '" + Nombre + "', " +
                      "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroprovincias = null;
            new MaestrosEnMemoria().CargaMaestro_Provincias(_mn);
        }

        public List<Provincias> ListaProvincias(ManagerNomina _mn)
        {

            if (_mn.login_datos.maestroprovincias != null && _mn.login_datos.maestroprovincias.Count > 0)
            {
                return _mn.login_datos.maestroprovincias;
            }

            List<Provincias> LosTopes = new List<Provincias>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_provincia.id, " +
                             "c_provincia.codigo, " +
                             "c_provincia.nombre, " +
                             "c_provincia.instalacion_id, " +
                             "c_provincia.instalacion_id,c_provincia.instalacionemp_id,c_provincia.instalacioncent_id,c_provincia.instalaciongrup_id " +
                       "from c_provincia " +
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
                        Provincias ElTope = new Provincias();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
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
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_provincia.codigo = " + Codigo;
            }
            else
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_provincia.codigo = " + Codigo + " and Id <> " + Identificador;
            }

            List<Provincias> LosTopes = new List<Provincias>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_provincia.id,c_provincia.codigo,c_provincia.nombre " +
                      "from c_provincia " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["id"]);
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        if (Codigo == _Codigo)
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
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and nombre = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre = '" + Nombre + "'";
            }

            List<Provincias> LosTopes = new List<Provincias>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_provincia.id,c_provincia.codigo,c_provincia.nombre " +
                      "from c_provincia " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Identificador = Convert.ToInt32(reader["id"]);
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        ManagerNomina comparar = new ManagerNomina();
                        DatosError = comparar.ComprobarSignos(Nombre, _Nombre);
                    }

                    reader.Close();
                }
                connection.Close();
            }


            return DatosError;
        }

        public Provincias()
        {

        }
    }

}
