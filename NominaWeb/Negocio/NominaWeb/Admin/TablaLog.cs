using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class TablaLog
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
        private string camposSinId;
        public string CamposSinId
        {
            get { return camposSinId; }
            set { camposSinId = value; }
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

        public void CrearMaestroTablaLog(ManagerNomina _mn, string Nombre, string CamposSinId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_tablalog (tabla, campos_sin_id,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" + Nombre + "','" + CamposSinId + "','" +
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

        public void ActualizarMaestroTablaLog(ManagerNomina _mn, int IdTaskLog, string Tabla, string CamposSinId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_tablalog set tabla ='" + Tabla + "', campos_sin_id ='" + CamposSinId + "', " +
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

        public string BorrarMaestroTablaLog(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo = _este.BorrePrevio(_mn, "a_tablalog", Identificador);
            if (string.IsNullOrEmpty(_rdo) == false)
            {
                return _rdo;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_tablalog where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            return "";
        }

        public List<TablaLog> ListaMaestroTablaLog(ManagerNomina _mn)
        {
            List<TablaLog> LosTopes = new List<TablaLog>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select a_tablalog.id, a_tablalog.tabla,a_tablalog.campos_sin_id, " +
                             "a_tablalog.instalacion_id,a_tablalog.instalacionemp_id,a_tablalog.instalacioncent_id,a_tablalog.instalaciongrup_id " +
                             "from a_tablalog "+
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
                        TablaLog ElTope = new TablaLog();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Tabla = Convert.ToString(reader["tabla"]);
                        ElTope.CamposSinId = Convert.ToString(reader["campos_sin_id"]);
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
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and a_tablalog.tabla = '" + Nombre + "' ";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' "+
                             "and a_tablalog.tabla   = '" + Nombre + "' ";
            }

            List<TablaLog> LosTopes = new List<TablaLog>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_tablalog.id, a_tablalog.tabla " +
                      "from a_tablalog " + _condicion;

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

        public string ant_CrearLog(ManagerNomina _mn, TablaLog LogTabla, int Identificador, string Estatus)
        {
            string _tablalog = "x_" + _mn.login_datos.instalacion_datos.IdInstalacion + "_" + LogTabla.Tabla;

            int _existe = 0;
            string _rdo = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select 1 from sysobjects " +
                      "where xtype = 'U' and name = '" + _tablalog + "'";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _existe = 1;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            // Si no existe la tabla log crearla vacia
            if (_existe == 0)
            {
                Comando = "select * into " + _tablalog + " FROM " + LogTabla.Tabla + " where 1 = 2";
                using (SqlConnection connection2 = new SqlConnection(Conecta))
                {
                    connection2.Open();
                    SqlCommand select = new SqlCommand(Comando, connection2);
                    SqlDataReader reader2 = select.ExecuteReader();
                    if (reader2.HasRows)
                    {
                        while (reader2.Read())
                        {
                            _existe = 1;
                        }

                        reader2.Close();
                    }
                    connection2.Close();
                }
            }
            // Si no existen, añadir a cola los campos usuario, fecha, estatus crearlos
            _existe = 0;
            Comando = "select 1 from sys.columns " +
                      "where Name = 'id_usuario' and object_id = object_id('" + _tablalog + "')";
            using (SqlConnection connection3 = new SqlConnection(Conecta))
            {
                connection3.Open();
                SqlCommand select3 = new SqlCommand(Comando, connection3);
                SqlDataReader reader3 = select3.ExecuteReader();
                if (reader3.HasRows)
                {
                    while (reader3.Read())
                    {
                        _existe = 1;
                        break;
                    }

                    reader3.Close();
                }
                connection3.Close();
            }
            if (_existe == 0)
            {
                Comando = "alter table " + _tablalog + " " +
                          "add id_usuario int null, fecha datetime null, hora datetime null, estatus varchar(50) null";
                SqlConnection connection4 = new SqlConnection(Conecta);
                connection4.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, connection4);
                EstaInst.ExecuteNonQuery();
                connection4.Close();
            }

            // Crear los datos caso de baja Y modificacion
            if (Estatus == "BAJA" || Estatus == "MODI")
            {
                Comando = "insert into " + _tablalog + " " +
                          "select " + LogTabla.CamposSinId + ", " +
                          "'" + _mn.login_datos.Identificador + "'," +
                          "'" + DateTime.Now.ToShortDateString() + "'," +
                          "'" + DateTime.Now.ToShortTimeString() + "'," +
                          "'" + Estatus + "' " +
                          "from " + LogTabla.Tabla + " " +
                          "where identificador = '" + Identificador + "'";
                SqlConnection connection5 = new SqlConnection(Conecta);
                connection5.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, connection5);
                EstaInst.ExecuteNonQuery();
                connection5.Close();
            }

            return _rdo;
        }

        public void AuditarTabla(ManagerNomina _mn, int LoginId, string Tabla, string Accion, string Contenido)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_auditoria (login_id, fecha, tabla, accion, contenido, instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values (" + LoginId + ",'" + DateTime.Now + "','" + Tabla + "','" + Accion + "','" + Contenido + "','" +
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

        public TablaLog()
        {

        }
    }

}
