using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class MaestroTiposGrado
    {
        #region get/set
        public int Identificador { get; set; }
        public string Nombre { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        #endregion

        public void CrearMaestroMaestroTiposGrado(ManagerNomina _mn, string Nombre)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_MaestroTiposGrado (nombre, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Nombre + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            //_mn.login_datos.MaestroTiposGrado = null;
            //new MaestrosEnMemoria().CargaMaestro_Areas(_mn);
        }

        public void ActualizarMaestroMaestroTiposGrado(ManagerNomina _mn, string Nombre, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_MaestroTiposGrado " +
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

            //_mn.login_datos.MaestroTiposGrado = null;
            //new MaestrosEnMemoria().CargaMaestro_Areas(_mn);
        }

        public string BorrarMaestroMaestroTiposGrado(ManagerNomina _mn, int Codigo)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_MaestroTiposGrado", Codigo);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_MaestroTiposGrado " +
                             "where id = '" + Codigo + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            //_mn.login_datos.MaestroTiposGrado = null;
            //new MaestrosEnMemoria().CargaMaestro_Areas(_mn);

            return "";
        }

        public List<MaestroTiposGrado> ListaMaestroMaestroTiposGrado(ManagerNomina _mn, int Identificador, string litwhere)
        {
            //if (_mn.login_datos.MaestroTiposGrado != null && _mn.login_datos.MaestroTiposGrado.Count > 0 && string.IsNullOrEmpty(litwhere))
            //{
            //    if (Identificador > 0)
            //    {
            //        return _mn.login_datos.MaestroTiposGrado.FindAll(x => x.Identificador == Identificador);
            //    }
            //    else
            //    {
            //        return _mn.login_datos.MaestroTiposGrado;
            //    }
            //}
            List<MaestroTiposGrado> LosTopes = new List<MaestroTiposGrado>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            Comando = "select t_MaestroTiposGrado.id, " +
                                "t_MaestroTiposGrado.nombre, " +
                                "t_MaestroTiposGrado.instalacion_id,t_MaestroTiposGrado.instalacionemp_id,t_MaestroTiposGrado.instalacioncent_id,t_MaestroTiposGrado.instalaciongrup_id " +
                         "from t_MaestroTiposGrado " +
                         "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         where;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {

                        MaestroTiposGrado ElTope = new MaestroTiposGrado();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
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
                             "and t_MaestroTiposGrado.codigo = " + Codigo;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_MaestroTiposGrado.codigo, t_MaestroTiposGrado.nombre " +
                      "from t_MaestroTiposGrado " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Codigo = Convert.ToInt32(reader["codigo"]);
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        if (Codigo == _Codigo)
                        {
                            DatosError = 1; //Se repite el codigo
                            break;
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_MaestroTiposGrado.id " +
                      "from t_MaestroTiposGrado " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1;
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public List<MaestroTiposGrado> ListaMaestroMaestroTiposGradoDeEquivalencias(ManagerNomina _mn, int Identificador, string litwhere)
        {
            List<MaestroTiposGrado> LosTopes = new List<MaestroTiposGrado>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            Comando = "select t_MaestroTiposGrado.id, " +
                             "t_MaestroTiposGrado.nombre, " +
                             "t_MaestroTiposGrado.instalacion_id,t_MaestroTiposGrado.instalacionemp_id,t_MaestroTiposGrado.instalacioncent_id,t_MaestroTiposGrado.instalaciongrup_id " +
                      "from t_MaestroTiposGrado " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                        "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                        "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                        "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                        "and t_MaestroTiposGrado.id in (select tipo_id from t_maestrocodigosgrado " +
                                                       "where tipo_id = t_maestrotiposgrado.id " +
                                                         "and t_maestrocodigosgrado.id in (select codgrado_id from t_maestrocapacidades " +
                                                                                          "where codgrado_id = t_maestrocodigosgrado.id)) ";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {

                        MaestroTiposGrado ElTope = new MaestroTiposGrado();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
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


        public MaestroTiposGrado()
        {

        }
    }

}
