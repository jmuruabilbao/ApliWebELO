using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Programas
    {
        #region get/set
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string funcion;
        public string Funcion
        {
            get { return funcion; }
            set { funcion = value; }
        }
        private string urlImagen;
        public string UrlImagen
        {
            get { return urlImagen; }
            set { urlImagen = value; }
        }
        private string info;
        public string Info
        {
            get { return info; }
            set { info = value; }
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

        public int CrearMaestroPerfilesPrograma(ManagerNomina _mn, string Nombre, string Funcion, string UrlImagen, string Info)
        {
            int IdNuevo = -1;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_programas (nombre, funcion, url_imagen, info," +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Nombre + "','" +
                             Funcion   + "','" +
                             UrlImagen + "','" +
                             Info      + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "'); SELECT SCOPE_IDENTITY();";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);

            var id_elemento_insertado = EstaInst.ExecuteScalar();
            IdNuevo = Convert.ToInt32(id_elemento_insertado);
            Conexion.Close();

            return IdNuevo;
        }

        public void ActualizarMaestroPerfilesPrograma(ManagerNomina _mn, int IdTaskLog, string Nombre, string Funcion, string UrlImagen, string Info)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_programas set nombre ='" + Nombre + "', " +
                             "funcion    ='" + Funcion   + "', " +
                             "url_imagen ='" + UrlImagen + "', " +
                             "info       ='" + Info      + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + IdTaskLog + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroPerfilesPrograma(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo = _este.BorrePrevio(_mn, "a_programas", Identificador);
            if (string.IsNullOrEmpty(_rdo) == false)
            {
                return _rdo;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_programas where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public List<Programas> ListaMaestroProgramas(ManagerNomina _mn, string litwhere)
        {
            List<Programas> LosTopes = new List<Programas>();

            string litwheremontado = " where a_programas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select a_programas.id, a_programas.nombre, a_programas.funcion, a_programas.url_imagen, a_programas.info, " +
                             "a_programas.instalacion_id,a_programas.instalacionemp_id,a_programas.instalacioncent_id,a_programas.instalaciongrup_id " +
                             "from a_programas " +
                             litwheremontado + " " +
                             "and a_programas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and a_programas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and a_programas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Programas ElTope = new Programas();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Funcion = Convert.ToString(reader["funcion"]);
                        ElTope.UrlImagen = Convert.ToString(reader["url_imagen"]);
                        ElTope.Info = Convert.ToString(reader["info"]);
                        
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

        public int ComprobarClave(ManagerNomina _mn, string Nombre, int Identificador)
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
                             "and a_programas.nombre = '" + Nombre + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_programas.nombre   = '" + Nombre + "' ";
            }

            List<PerfilesPrograma> LosTopes = new List<PerfilesPrograma>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_programas.id, a_programas.nombre " +
                      "from a_programas " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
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
        public Programas()
        {

        }
    }

}
