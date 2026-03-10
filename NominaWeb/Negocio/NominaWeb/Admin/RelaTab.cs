using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace NominaWeb
{
    public class RelaTab
    {
        #region get/set

        public string buscar { get; set; }
        public string sustituir { get; set; }
        public string relacion { get; set; }
        public int Identificador { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string DesdeStr { get; set; }
        public string HastaStr { get; set; }
        public int Numero { get; set; }
        public int CuantosTrab { get; set; }
        public string Observaciones { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public string CodigoYNombre { get; set; }
        public int TipoPuesto { get; set; }
        public string TipoPuestoNombre { get; set; }
        public int Grado_Id { get; set; }
        public string CodGrado { get; set; }
        public string NomGrado { get; set; }
        public string Nom_y_CodGrado { get; set; }
        #endregion


        public List<RelaTab> GetRelaciones(ManagerNomina _mn)
        {
            List<RelaTab> RelaTablas = new List<RelaTab>();

            string _conecta = _mn.login_datos.instalacion_datos.Conexion;
            string _comando = "SELECT * FROM a_relatab";

            using (SqlConnection connection = new SqlConnection(_conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(_comando, connection);
                SqlDataReader reader = select.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        RelaTab TablaRel = new RelaTab();
                        TablaRel.buscar = Convert.ToString(reader["buscar"]);
                        TablaRel.sustituir = Convert.ToString(reader["sustituir"]);
                        TablaRel.relacion = Convert.ToString(reader["relacion"]);
                        RelaTablas.Add(TablaRel);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return RelaTablas;
        }

        public int CrearMaestroRelaTab(ManagerNomina _mn, int id, string buscar, string sustituir, string relacion)
        {
            int _rdo = -1;

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "INSERT INTO a_RelaTab (buscar, sustituir, relacion) " +
                             "VALUES (@buscar, @sustituir, @relacion); " +
                             "SELECT SCOPE_IDENTITY();";

            using (SqlConnection Conexion = new SqlConnection(Conecta))
            {
                Conexion.Open();
                using (SqlCommand EstaInst = new SqlCommand(Comando, Conexion))
                {
                    EstaInst.Parameters.AddWithValue("@buscar", (object)buscar ?? DBNull.Value);
                    EstaInst.Parameters.AddWithValue("@sustituir", (object)sustituir ?? DBNull.Value);
                    EstaInst.Parameters.AddWithValue("@relacion", (object)relacion ?? DBNull.Value);

                    var _idreciencreado = EstaInst.ExecuteScalar();
                    _rdo = Convert.ToInt32(_idreciencreado);
                }
            }
            return _rdo;
        }

        public void ActualizarMaestroRelaTab(ManagerNomina _mn, string Codigo, string Nombre, int Identificador, string Desde, string Hasta, int Numero, string Observaciones, string TipoPuesto, int Grado_Id)
        {
            if (string.IsNullOrEmpty(Desde)) Desde = "null";
            if (string.IsNullOrEmpty(Hasta)) Hasta = "null";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_RelaTab " +
                             "set codigo = '" + Codigo + "', " +
                             "nombre = '" + Nombre + "', " +
                             "vac_desdefecha = '" + Desde + "', " +
                             "vac_hastafecha = '" + Hasta + "', " +
                             "vac_numero = '" + Numero + "', " +
                             "vac_observaciones = '" + Observaciones + "', " +
                             "tipopuesto = '" + TipoPuesto + "', " +
                             "grado_id = '" + Grado_Id + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroRelaTab(ManagerNomina _mn, int Id)
        {
            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaPuestos + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Id, true);
            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaVacantesCarpeta + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Id, true);

            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "a_RelaTab", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_RelaTab " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public List<RelaTab> ListaMaestroRelaTab(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where a_RelaTab.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<int[]> CuantosPorPuesto = this.CuantosTrabajadoresEnUnPuesto(_mn);
            int[] _este = new int[0];

            List<RelaTab> LosTopes = new List<RelaTab>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select * " +
                      "from a_RelaTab";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        RelaTab ElTope = new RelaTab();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.buscar = Convert.ToString(reader["buscar"]).Trim();
                        ElTope.sustituir = Convert.ToString(reader["sustituir"]).Trim();
                        ElTope.relacion = Convert.ToString(reader["relacion"]).Trim();

                        LosTopes.Add(ElTope);

                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;

        }

        public List<RelaTab> ListaPuestoDelTrabajador(ManagerNomina _mn, string TrabCod, string TipoPuesto, string litwhere)
        {
            string _litjoin = "";
            string _litwheremontado = " where a_RelaTab.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(TrabCod) == false && TrabCod != "0")
            {
                if (Convert.ToInt32(TrabCod) > 0)
                {
                    _litjoin = " inner join t_trabajadorpuesto on t_trabajadorpuesto.puesto_id = a_RelaTab.id " +
                           " inner join c_trabajadores on c_trabajadores.id = t_trabajadorpuesto.trab_id " +
                                  " and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + TrabCod + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") ";
                }
            }

            if (string.IsNullOrEmpty(_litjoin))
            {
                if (string.IsNullOrEmpty(TipoPuesto) == false)
                {
                    if (Convert.ToInt32(TipoPuesto) > 0)
                    {
                        _litwheremontado = _litwheremontado + " and a_RelaTab.tipopuesto = '" + TipoPuesto + "' ";
                    }
                }
            }

            if (string.IsNullOrEmpty(litwhere) == false)
            {
                _litwheremontado = _litwheremontado + " " + litwhere;
            }

            List<int[]> CuantosPorPuesto = this.CuantosTrabajadoresEnUnPuesto(_mn);
            int[] _este = new int[0];

            List<RelaTab> LosTopes = new List<RelaTab>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select * " +
                      "from a_RelaTab";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        RelaTab ElTope = new RelaTab();


                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.buscar = Convert.ToString(reader["buscar"]).Trim();
                        ElTope.sustituir = Convert.ToString(reader["sustituir"]).Trim();
                        ElTope.relacion = Convert.ToString(reader["relacion"]).Trim();

                        LosTopes.Add(ElTope);

                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador, int TipoPuesto)
        {
            int DatosError = 0;  // 0=ok  1=se repite nombre

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_RelaTab.id " +
                      "from a_RelaTab " +
                      "where a_RelaTab.id = " + Identificador;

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

        public List<int[]> CuantosTrabajadoresEnUnPuesto(ManagerNomina _mn)
        {
            List<int[]> _rdo = new List<int[]>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_trabajadorpuesto.puesto_id,count(*) cuantos from t_trabajadorpuesto " +
                      "inner join c_trabajadores on c_trabajadores.id = t_trabajadorpuesto.trab_id " +
                      "where t_trabajadorpuesto.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and t_trabajadorpuesto.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_trabajadorpuesto.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_trabajadorpuesto.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "and c_trabajadores.tratportal = 'S' " +
                      "group by t_trabajadorpuesto.puesto_id";

            int _puestoid = 0; int _cuantos = 0;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _puestoid = Convert.ToInt32(reader["puesto_id"]);
                        _cuantos = Convert.ToInt32(reader["cuantos"]);

                        int[] _rdo0 = new int[] { _puestoid, _cuantos };
                        _rdo.Add(_rdo0);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            return _rdo;
        }
        public List<TrabajadoresAdmin> ListarTrabajadoresPuestos(ManagerNomina _mn, string litwhere)
        {
            List<TrabajadoresAdmin> LosTopes = new List<TrabajadoresAdmin>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            Comando = "select  c_empresas.empresa, c_trabajadores.id, c_trabajadores.codigo," +
                            " isnull(c_trabajadores.Apellido1,'') + ' '  + isnull(c_trabajadores.Apellido2,'') + ', '+  isnull(c_trabajadores.nombre,'')  NombreTrabajador, " +
                            "c_trabajadores.instalacion_id,c_trabajadores.instalacionemp_id,c_trabajadores.instalacioncent_id,c_trabajadores.instalaciongrup_id " +
                         "from t_trabajadorpuesto " +
                         "inner join c_trabajadores on c_trabajadores.id = t_trabajadorpuesto.trab_id " +
                         "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                         "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         "and c_trabajadores.tratportal = 'S' " +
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
                        TrabajadoresAdmin ElTope = new TrabajadoresAdmin();

                        ElTope.CodEmpresa = Convert.ToString(reader["empresa"]);
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["NombreTrabajador"]);

                        ElTope.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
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

        public RelaTab()
        {

        }
    }

}
