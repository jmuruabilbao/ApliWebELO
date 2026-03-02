using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Localidades
    {
        #region get/set
        public int Identificador { get; set; }
        public int Provincia_id { get; set; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Pronombre { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        #endregion

        public int ComprobarClave(ManagerNomina _mn, int Provin, string Nombre, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite Cod

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             //"and c_localidades.provincia_id = '" + Provin + "' " +
                             "and c_localidades.codigo       = '" + Codigo + "' ";
                //"and c_localidades.nombre       = '" + Nombre + "' ";
            }
            else
            {
                _condicion = "where instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             //"and c_localidades.provincia_id = '" + Provin + "' " +
                             "and c_localidades.codigo       = '" + Codigo + "' " +
                             //"and c_localidades.nombre       = '" + Nombre + "' " +
                             "and c_localidades.id          <> '" + Identificador + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_localidades.id " +
                      "from c_localidades " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1; //Se repite
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }


        public void CrearPoblaciones(ManagerNomina _mn, int provincia_id, string Nombre, int Codigo)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "insert into c_localidades (provincia_id,Nombre,Codigo, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                      "values ('" + provincia_id + "','" + Nombre + "','" + Codigo + "','" +
                      _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                      _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                      _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrolocalidades = null;
            new MaestrosEnMemoria().CargaMaestro_Localidades(_mn);
        }

        public string BorrarPoblaciones(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_localidades", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "delete from c_localidades " +
                      "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrolocalidades = null;
            new MaestrosEnMemoria().CargaMaestro_Localidades(_mn);

            return "";
        }

        public void ActualizarPoblaciones(ManagerNomina _mn, int Identificador, int provincia_id, string Nombre, int Codigo)
        {
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "update c_localidades " +
                      "set provincia_id = '" + provincia_id + "', nombre = '" + Nombre + "', codigo ='" + Codigo + "', " +
                      "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrolocalidades = null;
            new MaestrosEnMemoria().CargaMaestro_Localidades(_mn);
        }

        public List<Localidades> ListaPoblacionesPorProvincia(ManagerNomina _mn, int ProvinciaId)
        {
            if (_mn.login_datos.maestrolocalidades != null && _mn.login_datos.maestrolocalidades.Count > 0)
            {
                if (ProvinciaId > 0)
                {
                    return _mn.login_datos.maestrolocalidades.FindAll(x => x.Provincia_id == ProvinciaId);
                }
                else
                {
                    return _mn.login_datos.maestrolocalidades;
                }
            }

            string litwhere = "";
            if (ProvinciaId > 0)
            {
                litwhere = " and c_localidades.provincia_id = '" + ProvinciaId + "' ";
            }

            List<Localidades> LosTopes = new List<Localidades>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_provincia.nombre pronombre, " +
                             "c_localidades.Id, " +
                             "c_localidades.provincia_id, " +
                             "c_localidades.nombre, " +
                             "c_localidades.codigo, " +
                             "c_localidades.instalacion_id,c_localidades.instalacionemp_id,c_localidades.instalacioncent_id,c_localidades.instalaciongrup_id " +
                      "from c_localidades " +
                      "inner join c_provincia on c_provincia.id = c_localidades.provincia_id " +
                      "where c_localidades.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_localidades.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and c_localidades.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and c_localidades.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      litwhere +
                      "ORDER BY c_localidades.nombre";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Localidades ElTope = new Localidades();

                        ElTope.Identificador = Convert.ToInt32(reader["Id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Provincia_id = Convert.ToInt32(reader["provincia_id"]);
                        ElTope.Pronombre = Convert.ToString(reader["pronombre"]);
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

        public List<Localidades> ListaPoblacionesSoloEstas(ManagerNomina _mn)
        {
            if (_mn.login_datos.maestrolocalidades != null && _mn.login_datos.maestrolocalidades.Count > 0)
            {
                return _mn.login_datos.maestrolocalidades;
            }

            List<Localidades> LosTopes = new List<Localidades>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";

            try
            {
                Comando = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and a_parametros.nombre = 'LISTA_LOCALIDADES' ")[0].Valor;
                Comando = Comando.Replace("#", Convert.ToString(_mn.login_datos.instalacion_datos.IdInstalacion));
            }
            catch { }

            if (string.IsNullOrEmpty(Comando))
            {
                Comando = "select c_provincia.nombre pronombre, " +
                             "c_localidades.Id, " +
                             "c_localidades.provincia_id, " +
                             "c_localidades.nombre, " +
                             "c_localidades.codigo, " +
                             "c_localidades.instalacion_id,c_localidades.instalacionemp_id,c_localidades.instalacioncent_id,c_localidades.instalaciongrup_id " +
                      "from c_localidades " +
                      "inner join c_provincia on c_provincia.id = c_localidades.provincia_id " +
                      "where c_localidades.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_localidades.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and c_localidades.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and c_localidades.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "ORDER BY c_localidades.nombre";
            }

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Localidades ElTope = new Localidades();

                        ElTope.Identificador = Convert.ToInt32(reader["Id"]);
                        ElTope.Codigo = Convert.ToInt32(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Provincia_id = Convert.ToInt32(reader["provincia_id"]);
                        ElTope.Pronombre = Convert.ToString(reader["pronombre"]);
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

        public Localidades()
        {

        }
    }

}
