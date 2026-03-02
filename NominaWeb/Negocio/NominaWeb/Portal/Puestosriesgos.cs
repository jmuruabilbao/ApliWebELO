using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Puestoriesgos
    {
        #region get/set

        public int Identificador { get; set; }
        public int IdentificadorNot { get; set; }
        public int Idpuesto { get; set; }
        public int Idriesgo { get; set; }
        public string CodPuesto { get; set; }
        public string Nombre { get; set; }
        public string CodPuestoNot { get; set; }
        public string NombreNot { get; set; }
        public int ValorMinimo { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        #endregion

        public void InsertNuevo(ManagerNomina _mn, int Idpuesto, int Idriesgo, int ValorMinimo)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_puestoriesgo "+
                             "(puesto_id, riesgo_id, valorminimo, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + Idpuesto + ",'" + Idriesgo + "','"+ValorMinimo+"','" +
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
        
        public string BorrarNuevo(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_puestoriesgo", Idriesgo);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_puestoriesgo where id = " + Id ;

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<Puestoriesgos> ListaMaestroPuestos(ManagerNomina _mn)
        {
            List<Puestoriesgos> LosTopes = new List<Puestoriesgos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct t_puestoriesgo.puesto_id, t_maestropuestos.codigo, t_maestropuestos.nombre " +
                             "from t_puestoriesgo " +
                             "inner join t_maestropuestos on t_maestropuestos.id = t_puestoriesgo.puesto_id " +
                             "inner join t_maestroriesgos on t_maestroriesgos.id = t_puestoriesgo.riesgo_id " +
                             "where t_puestoriesgo.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_puestoriesgo.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestoriesgo.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestoriesgo.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "Order by t_maestropuestos.nombre ASC";
                             // +"left join maestroescalas on maestroescalas.id = Puestoriesgos.instalacion_id ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoriesgos ElTope = new Puestoriesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["puesto_id"]);
                        ElTope.CodPuesto = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                      
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Puestoriesgos> ListaOtrosPuestoriesgos(ManagerNomina _mn)
        {
            List<Puestoriesgos> LosTopes = new List<Puestoriesgos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_maestropuestos.id, t_maestropuestos.codigo, t_maestropuestos.nombre " +
                             "from t_maestropuestos " +
                             "where not t_maestropuestos.id IN( " +
                                 " select distinct t_puestoriesgo.puesto_id " +
                                 " from t_puestoriesgo "+
                                 " where t_puestoriesgo.instalacion_id = t_maestropuestos.instalacion_id " +
                                 ") " +
                             "and t_maestropuestos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "Order by nombre ASC";
                             
                             // +"left join maestroescalas on maestroescalas.id = Puestoriesgos.instalacion_id ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoriesgos ElTope = new Puestoriesgos();
                        ElTope.IdentificadorNot = Convert.ToInt32(reader["id"]);
                        ElTope.CodPuestoNot = Convert.ToString(reader["codigo"]);
                        ElTope.NombreNot = Convert.ToString(reader["nombre"]);
                       
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Puestoriesgos> ListaDeAsignacion(ManagerNomina _mn, int Identificador)
        {

            List<Puestoriesgos> LosTopes = new List<Puestoriesgos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_maestroriesgos.id, t_maestroriesgos.nombre  " +
                             "from t_maestroriesgos  " +
                             "where NOT t_maestroriesgos.id IN ( " +
                                   "select  t_puestoriesgo.riesgo_id " +
                                   "from t_puestoriesgo " +
                                   "where t_puestoriesgo.instalacion_id = t_maestroriesgos.instalacion_id " +
                                   " and t_puestoriesgo.puesto_id = '" + Identificador + "' ) " +
                             "and t_maestroriesgos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestroriesgos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestroriesgos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestroriesgos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoriesgos ElTope = new Puestoriesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["Nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;

        }
        
        public void ActualizarAsignacion(ManagerNomina _mn, int Valorminimo,  int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_puestoriesgo "+
                             "set valorminimo = '" + Valorminimo + "', "+
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' "+
                             "and t_puestoriesgo.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }
        
        public List<Puestoriesgos> ListaRiesgosDePuesto(ManagerNomina _mn, int Identificador)
        {

            List<Puestoriesgos> LosTopes = new List<Puestoriesgos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select t_puestoriesgo.id, t_puestoriesgo.riesgo_id, t_maestroriesgos.nombre, " +
                             "t_puestoriesgo.valorminimo, " +
                             "t_puestoriesgo.instalacion_id,t_puestoriesgo.instalacionemp_id,t_puestoriesgo.instalacioncent_id,t_puestoriesgo.instalaciongrup_id " +
                             "from t_puestoriesgo " +
                             "inner join t_maestroriesgos on t_puestoriesgo.riesgo_id = t_maestroriesgos.id " +
                             "where t_puestoriesgo.puesto_id = '" + Identificador + "' "+
                             "and t_puestoriesgo.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_puestoriesgo.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_puestoriesgo.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_puestoriesgo.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Puestoriesgos ElTope = new Puestoriesgos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.ValorMinimo = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Idriesgo = Convert.ToInt32(reader["riesgo_id"]);
                        ElTope.ValorMinimo = Convert.ToInt32(reader["valorminimo"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);                       
                        
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                //else
                //{
                //    Puestoriesgos ElTope = new Puestoriesgos();
                //    ElTope.Identificador = -1;
                //    ElTope.Nombre = "Sin datos";

                //    LosTopes.Add(ElTope);
                //}
                connection.Close();
            }

            return LosTopes;

        }
        public int ObtenerValorMaximo(ManagerNomina _mn, int Idriesgo)
        {
            string _s = "";
            int DatosError = -1;  // 0=ok  1=se repite codigo

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestroriesgos.id, t_maestroescalas.valormaximo "+
                      "from t_maestroriesgos "+
                      "left join t_maestroescalas on t_maestroescalas.id = t_maestroriesgos.escala_id "+
                      "where t_maestroriesgos.id = '"+Idriesgo+"' "+
                      "and t_maestroriesgos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and t_maestroriesgos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_maestroriesgos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_maestroriesgos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _s = Convert.ToString(reader["valormaximo"]);
                        if (string.IsNullOrEmpty(_s)) { DatosError = 0; } else { DatosError = Convert.ToInt32(_s); }

                        break;
                        
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public Puestoriesgos()
        {

        }
    }

}
