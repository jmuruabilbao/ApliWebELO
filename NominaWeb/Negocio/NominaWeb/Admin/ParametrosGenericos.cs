using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class ParametrosGenericos
    {
        #region get/set
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Valor { get; set; }
        public string Info { get; set; }
        #endregion

        public void CrearMaestroParametrosGenericos(ManagerNomina _mn, string Nombre, string Valor, string Info)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_parametros (nombre,valor,info,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Nombre + "','" + Valor + "','" + Info + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroparamgen = null;
            new MaestrosEnMemoria().CargaMaestro_ParametrosGenericos(_mn);
        }

        public void ActualizarMaestroParametrosGenericos(ManagerNomina _mn, string Nombre, string Valor, string Info, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_parametros " +
                             "set nombre = '" + Nombre + "', valor = '" + Valor + "', info = '" + Info + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroparamgen = null;
            new MaestrosEnMemoria().CargaMaestro_ParametrosGenericos(_mn);
        }

        public void ActualizarMaestroParametrosGenericos(ManagerNomina _mn, string Nombre, string Valor)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_parametros " +
                             "set valor = '" + Valor + "' " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and nombre = '" + Nombre + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroparamgen = null;
            new MaestrosEnMemoria().CargaMaestro_ParametrosGenericos(_mn);
        }
        public void ActualizarSinMN(string Nombre, string Valor)
        {
            int InstalacionID = Convert.ToInt32(ConfigurationManager.AppSettings["InstId"].ToString());
            string Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta = new ManagerNomina().CryptoAige("D", Conecta);
            string Comando = "update a_parametros set valor = '" + Valor + "' " +
                             "where instalacion_id = '" + InstalacionID + "' " +
                             "  and nombre = '" + Nombre + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroParametrosGenericos(ManagerNomina _mn, int Identificador)
        {
            //int CodigoBorrar = new ParametrosGenericos().ListaMaestroParametrosGenericos().Find(x => x.Id == Identificador).Codigo;
            //if (CodigoBorrar == 0) return NominaWeb.ManagerNomina._elM.Traduce(_mn, "No se puede borrar el código 0.");

            //TablasBorres _este = new TablasBorres();
            //string _rdo1 = _este.BorrePrevio("a_parametros", Identificador);
            //if (string.IsNullOrEmpty(_rdo1) == false)
            //{
            //    return _rdo1;
            //}


            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_parametros " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroparamgen = null;
            new MaestrosEnMemoria().CargaMaestro_ParametrosGenericos(_mn);

            return "";
        }

        public List<ParametrosGenericos> ListaMaestroParametrosGenericos(ManagerNomina _mn, string where)
        {
            if (_mn != null)
            {
                if (_mn.login_datos != null)
                {
                    if (_mn.login_datos.maestroparamgen != null && _mn.login_datos.maestroparamgen.Count > 0)
                    {
                        if (string.IsNullOrEmpty(where) == false)
                        {
                            where = where.Replace("and a_parametros.nombre = ", "");
                            where = where.Replace("and nombre = ", "");
                            where = where.Replace("'", "");
                            where = where.Trim();
                            List<ParametrosGenericos> _rdo = _mn.login_datos.maestroparamgen.FindAll(x => x.Nombre == where);
                            if (_rdo.Count >= 0)
                            {
                                return _rdo;
                            }
                            else
                            {
                                List<ParametrosGenericos> _vaciol = new List<ParametrosGenericos>();
                                ParametrosGenericos _vacio = new ParametrosGenericos();
                                _vacio.Id = -1;
                                _vacio.Nombre = "";
                                _vacio.Valor = "";
                                _vacio.Info = "";
                                _vaciol.Add(_vacio);
                                return _vaciol;
                            }
                        }
                        return _mn.login_datos.maestroparamgen;
                    }
                }
            }

            List<ParametrosGenericos> LosTopes = new List<ParametrosGenericos>();
            string Conecta = "";
            string Litwhere = "";

            if (_mn == null)
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = new ManagerNomina().CryptoAige("D", Conecta);
                Litwhere = " where 1=1 ";
            }
            else
            {
                Conecta = _mn.login_datos.instalacion_datos.Conexion;

                Litwhere = "where instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                            "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                            "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                            "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            if (!string.IsNullOrEmpty(where))
            {
                Litwhere += where;
            }

           string Comando = "select a_parametros.id, " +
                                    "a_parametros.nombre, " +
                                    "a_parametros.valor, " +
                                    "a_parametros.info " +
                             "from a_parametros " + Litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ParametrosGenericos ElTope = new ParametrosGenericos();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Valor = Convert.ToString(reader["valor"]);
                        ElTope.Info = Convert.ToString(reader["info"]);
                        if (string.IsNullOrEmpty(ElTope.Nombre) == false) { ElTope.Nombre = ElTope.Nombre.Replace("W_W", "'"); }
                        if (string.IsNullOrEmpty(ElTope.Valor) == false) { ElTope.Valor = ElTope.Valor.Replace("W_W", "'"); }
                        if (string.IsNullOrEmpty(ElTope.Info) == false) { ElTope.Info = ElTope.Info.Replace("W_W", "'"); }


                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<ParametrosGenericos> ListaMaestroParametrosGenericosOtro(ManagerNomina _mn, string where)
        {
            List<ParametrosGenericos> LosTopes = new List<ParametrosGenericos>();
            string Conecta = "";
            string Litwhere = "";
            Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Litwhere = "where instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                        "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                        "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                        "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            if (!string.IsNullOrEmpty(where))
            {
                Litwhere += where;
            }

            string Comando = "select a_parametros.id, " +
                                    "a_parametros.nombre, " +
                                    "a_parametros.valor, " +
                                    "a_parametros.info " +
                             "from a_parametros " + Litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ParametrosGenericos ElTope = new ParametrosGenericos();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Valor = Convert.ToString(reader["valor"]);
                        ElTope.Info = Convert.ToString(reader["info"]);
                        if (string.IsNullOrEmpty(ElTope.Nombre) == false) { ElTope.Nombre = ElTope.Nombre.Replace("W_W", "'"); }
                        if (string.IsNullOrEmpty(ElTope.Valor) == false) { ElTope.Valor = ElTope.Valor.Replace("W_W", "'"); }
                        if (string.IsNullOrEmpty(ElTope.Info) == false) { ElTope.Info = ElTope.Info.Replace("W_W", "'"); }

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador)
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
                             "and nombre  = '" + Nombre + "'";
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

            Comando = "select a_parametros.nombre " +
                      "from a_parametros " + _condicion;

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

        public ParametrosGenericos()
        {

        }
    }

}
