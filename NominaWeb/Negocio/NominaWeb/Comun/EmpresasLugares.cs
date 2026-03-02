using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class EmpresasLugares
    {
        #region get/set
        public int Identificador { get; set; }
        public string Nombre { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        #endregion

        public void CrearEmpresasLugares(ManagerNomina _mn, string Nombre)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_EmpresasLugar (nombre, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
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

            _mn.login_datos.maestroempresaslugares = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasLugares(_mn);
        }

        public void ActualizarEmpresasLugares(ManagerNomina _mn, string Nombre, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_EmpresasLugar " +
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

            _mn.login_datos.maestroempresaslugares = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasLugares(_mn);
        }

        public string BorrarEmpresasLugares(ManagerNomina _mn, int Codigo)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_EmpresasLugar", Codigo);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_EmpresasLugar " +
                             "where id = '" + Codigo + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroempresaslugares = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasLugares(_mn);

            return "";
        }

        public List<EmpresasLugares> ListaEmpresasLugares(ManagerNomina _mn, int Identificador, string Litwhere)
        {
            if (_mn.login_datos.maestroempresaslugares != null && _mn.login_datos.maestroempresaslugares.Count > 0 && string.IsNullOrEmpty(Litwhere))
            {
                if (Identificador > 0)
                {
                    return _mn.login_datos.maestroempresaslugares.FindAll(x => x.Identificador == Identificador);
                }
                else
                {
                    return _mn.login_datos.maestroempresaslugares;
                }
            }

            string litwheremontado = " where c_EmpresasLugar.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (Identificador > 0)
            {
                litwheremontado = litwheremontado + " and c_EmpresasLugar.id = '" + Identificador + "' ";
            }
            if (string.IsNullOrEmpty(Litwhere) == false)
            {
                litwheremontado = litwheremontado + Litwhere;
            }

            List<EmpresasLugares> LosTopes = new List<EmpresasLugares>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_EmpresasLugar.id, " +
                                "c_EmpresasLugar.nombre, " +
                                "c_EmpresasLugar.instalacion_id,c_EmpresasLugar.instalacionemp_id,c_EmpresasLugar.instalacioncent_id,c_EmpresasLugar.instalaciongrup_id " +
                         "from c_EmpresasLugar " + litwheremontado;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        EmpresasLugares ElTope = new EmpresasLugares();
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
                             "and c_EmpresasLugar.codigo = " + Codigo;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_EmpresasLugar.codigo, c_EmpresasLugar.nombre " +
                      "from c_EmpresasLugar " + _condicion;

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

            Comando = "select c_EmpresasLugar.id " +
                      "from c_EmpresasLugar " + _condicion;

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

        public EmpresasLugares()
        {

        }
    }

}
