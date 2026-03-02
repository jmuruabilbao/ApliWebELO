using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TablasBorres
    {
        #region get/set
        private int identificador;
        public int Identificador
        {
            get { return identificador; }
            set { identificador = value; }
        }
        private string tabla;
        public string Tabla
        {
            get { return tabla; }
            set { tabla = value; }
        }
        private int sequencial;
        public int Sequencial
        {
            get { return sequencial; }
            set { sequencial = value; }
        }
        private string comprobarEn;
        public string ComprobarEn
        {
            get { return comprobarEn; }
            set { comprobarEn = value; }
        }
        private string instruccion;
        public string Instruccion
        {
            get { return instruccion; }
            set { instruccion = value; }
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

        public int ComprobarClave(ManagerNomina _mn, string Nombre, int Secuencial, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where a_TablasBorres.instalacion_id    = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and a_TablasBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad  + "' " +
                             " and a_TablasBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad   + "' " +
                             " and a_TablasBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad    + "' " +
                             " and a_TablasBorres.tabla      = '" + Nombre     + "' " +
                             " and a_TablasBorres.sequencial = '" + Secuencial + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where a_TablasBorres.instalacion_id    = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             " and a_TablasBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad  + "' " +
                             " and a_TablasBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad   + "' " +
                             " and a_TablasBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad    + "' " +
                             " and a_TablasBorres.tabla      = '" + Nombre     + "' " +
                             " and a_TablasBorres.sequencial = '" + Secuencial + "' " +
                             " and a_TablasBorres.id <> '" + Identificador + "' " ;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_TablasBorres.tabla " +
                      "from a_TablasBorres " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string _Nombre = Convert.ToString(reader["tabla"]);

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

        public void CrearTablasBorres(ManagerNomina _mn, string Tabla, int Sequencial, string ComprobarEn, string Instruccion)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_TablasBorres (tabla,sequencial,comprobaren,instruccion," +
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Tabla + "','" + Sequencial + "','" +
                             ComprobarEn + "','" + Instruccion + "','" +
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

        public void ActualizarTablasBorres(ManagerNomina _mn, int IdTaskLog, string Tabla, int Sequencial, string ComprobarEn, string Instruccion)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_TablasBorres "+
                             "set a_TablasBorres.tabla ='" + Tabla + "', "+
                             "a_TablasBorres.sequencial ='" + Sequencial + "', " +
                             "a_TablasBorres.comprobaren ='" + ComprobarEn + "', instruccion ='" + Instruccion + "', " +
                             "a_TablasBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "a_TablasBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "a_TablasBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where a_TablasBorres.id = '" + IdTaskLog + "' and a_TablasBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarTablasBorres(ManagerNomina _mn, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_TablasBorres " +
                             "where a_TablasBorres.id = '" + Identificador + "' and a_TablasBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public string BorrePrevio(ManagerNomina _mn, string Tabla, int Identificador)
        {
            string _rdo = "";
            string _instruccionSql = "";
            string _comprobarenSql = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select a_TablasBorres.instruccion, a_TablasBorres.comprobaren "+
                      "from a_TablasBorres " +
                      "where a_TablasBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and a_TablasBorres.tabla = '" + Tabla + "' "+
                      "order by a_TablasBorres.sequencial";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _instruccionSql = Convert.ToString(reader["instruccion"]);
                        _comprobarenSql = Convert.ToString(reader["comprobaren"]);
                        _instruccionSql = _instruccionSql.Replace("#",
                                                                  "'" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ");
                        _instruccionSql = _instruccionSql.Replace("?", "'" + Identificador + "'");
                        using (SqlConnection connection2 = new SqlConnection(Conecta))
                        {
                            connection2.Open();
                            SqlCommand selectComprobacion = new SqlCommand(_instruccionSql, connection2);
                            SqlDataReader readerComprobacion = selectComprobacion.ExecuteReader();
                            if (readerComprobacion.HasRows)
                            {
                                while (readerComprobacion.Read())
                                {
                                    _rdo = "No se puede borrar. Aún hay datos en la tabla " + _comprobarenSql;
                                    break;
                                }
                            }
                            connection2.Close();
                            if (string.IsNullOrEmpty(_rdo) == false)
                            {
                                break;
                            }
                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _rdo;
        }

        public List<TablasBorres> ListaTablasBorres(ManagerNomina _mn, string litwhere)
        {
            List<TablasBorres> LosTopes = new List<TablasBorres>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select a_TablasBorres.id,a_TablasBorres.tabla, " +
                             "a_TablasBorres.sequencial,a_TablasBorres.comprobaren,a_TablasBorres.instruccion, " +
                             "a_TablasBorres.instalacion_id,a_TablasBorres.instalacionemp_id,a_TablasBorres.instalacioncent_id,a_TablasBorres.instalaciongrup_id " +
                             "from a_TablasBorres " +
                             "where a_TablasBorres.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and a_TablasBorres.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and a_TablasBorres.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and a_TablasBorres.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TablasBorres ElTope = new TablasBorres();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Tabla = Convert.ToString(reader["tabla"]);
                        ElTope.Sequencial = Convert.ToInt32(reader["sequencial"]);
                        ElTope.ComprobarEn = Convert.ToString(reader["comprobaren"]);
                        ElTope.Instruccion = Convert.ToString(reader["instruccion"]);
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

        public TablasBorres()
        {

        }
    }

}
