using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class PerfilesPrograma
    {
        #region get/set
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private string observaciones;
        public string Observaciones
        {
            get { return observaciones; }
            set { observaciones = value; }
        }
        private int perfilAccesos;
        public int PerfilAccesos
        {
            get { return perfilAccesos; }
            set { perfilAccesos = value; }
        }
        private int programa;
        public int Programa
        {
            get { return programa; }
            set { programa = value; }
        }
        private string acceder;
        public string Acceder
        {
            get { return acceder; }
            set { acceder = value; }
        }
        private string crear;
        public string Crear
        {
            get { return crear; }
            set { crear = value; }
        }
        private string borrar;
        public string Borrar
        {
            get { return borrar; }
            set { borrar = value; }
        }
        private string modificar;
        public string Modificar
        {
            get { return modificar; }
            set { modificar = value; }
        }
        private string ofimatica;
        public string Ofimatica
        {
            get { return ofimatica; }
            set { ofimatica = value; }
        }
        private string nombrePrograma;
        public string NombrePrograma
        {
            get { return nombrePrograma; }
            set { nombrePrograma = value; }
        }
        private string funcionPrograma;
        public string FuncionPrograma
        {
            get { return funcionPrograma; }
            set { funcionPrograma = value; }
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

        public void CrearMaestroPerfilesPrograma(ManagerNomina _mn, string Observaciones, int Perfil, int Programa, string Acceder, string Crear, string Borrar, string Modificar, string Ofimatica)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_perfilesprograma (observaciones, perfilaccesos_id, programa_id, acceder, crear, borrar, modificar, ofimatica," +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Observaciones + "','" +
                             Perfil     + "','" +
                             Programa   + "','" +
                             Acceder    + "','" +
                             Crear      + "','" +
                             Borrar     + "','" +
                             Modificar  + "','" +
                             Ofimatica  + "','" +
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

        public void ActualizarMaestroPerfilesPrograma(ManagerNomina _mn, int IdTaskLog, string Observaciones, int Perfil, int Programa, string Acceder, string Crear, string Borrar, string Modificar, string Ofimatica)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_perfilesprograma set observaciones ='" + Observaciones + "', " +
                             "perfilaccesos_id ='" + Perfil + "', " +
                             "programa_id ='" + Programa + "', " +
                             "acceder   ='" + Acceder   + "', " +
                             "crear     ='" + Crear     + "', " +
                             "borrar    ='" + Borrar    + "', " +
                             "modificar ='" + Modificar + "', " +
                             "ofimatica ='" + Ofimatica + "', " +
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
            string _rdo = _este.BorrePrevio(_mn, "a_perfilesprograma", Identificador);
            if (string.IsNullOrEmpty(_rdo) == false)
            {
                return _rdo;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_perfilesprograma where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public List<PerfilesPrograma> ListaMaestroPerfilesPrograma(string Conecta,
                                                                   int IdInstalacion,
                                                                   string litwhere)
        {
            List<PerfilesPrograma> LosTopesPp = new List<PerfilesPrograma>();

            string litwheremontado = " where a_perfilesprograma.instalacion_id = '" + IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            string Comando = "select a_perfilesprograma.id, a_perfilesprograma.observaciones, a_perfilesprograma.perfilaccesos_id," +
                             "a_perfilesprograma.programa_id,a_perfilesprograma.acceder, " +
                             "a_perfilesprograma.crear,a_perfilesprograma.borrar,a_perfilesprograma.modificar,a_perfilesprograma.ofimatica," +
                             "a_perfilesprograma.instalacion_id,a_perfilesprograma.instalacionemp_id,a_perfilesprograma.instalacioncent_id,a_perfilesprograma.instalaciongrup_id, " +
                             "a_programas.nombre nombrep, a_programas.funcion funcionp " +
                             "from a_perfilesprograma " +
                             "inner join a_programas on a_programas.id = a_perfilesprograma.programa_id " +
                             litwheremontado;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Paises ElPai = new Paises();

                        PerfilesPrograma ElPp = new PerfilesPrograma();
                        ElPp.Identificador = Convert.ToInt32(reader["id"]);
                        ElPp.Observaciones = Convert.ToString(reader["observaciones"]);
                        ElPp.PerfilAccesos = Convert.ToInt32(reader["perfilaccesos_id"]);
                        ElPp.Programa = Convert.ToInt32(reader["programa_id"]);

                        
                        ElPp.Acceder = Convert.ToString(reader["acceder"]);
                        ElPp.Crear = Convert.ToString(reader["crear"]);
                        ElPp.Borrar = Convert.ToString(reader["borrar"]);
                        ElPp.Modificar = Convert.ToString(reader["modificar"]);
                        ElPp.Ofimatica = Convert.ToString(reader["ofimatica"]);

                        ElPp.NombrePrograma = Convert.ToString(reader["nombrep"]);
                        ElPp.FuncionPrograma = Convert.ToString(reader["funcionp"]);

                        ElPp.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElPp.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElPp.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElPp.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        LosTopesPp.Add(ElPp);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopesPp.OrderBy(x => x.NombrePrograma).ToList();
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
                             "and a_perfilesprograma.nombre = '" + Nombre + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_perfilesprograma.nombre   = '" + Nombre + "' ";
            }

            List<PerfilesPrograma> LosTopes = new List<PerfilesPrograma>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_perfilesprograma.id, a_perfilesprograma.nombre " +
                      "from a_perfilesprograma " + _condicion;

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
        public PerfilesPrograma()
        {

        }
    }

}
