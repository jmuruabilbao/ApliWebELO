using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace NominaWeb
{
    public class MaestroPuestos
    {
        #region get/set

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

        public int CrearMaestroMaestroPuestos(ManagerNomina _mn, string Codigo, string Nombre, string Desde, string Hasta, int Numero, string Observaciones, string TipoPuesto, int Grado_Id)
        {
            int _rdo = -1;
            if (string.IsNullOrEmpty(Desde)) Desde = "null";
            if (string.IsNullOrEmpty(Hasta)) Hasta = "null";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into t_maestropuestos (codigo,nombre, vac_desdefecha, vac_hastafecha, vac_numero, vac_observaciones, tipopuesto, grado_id, "+
                             "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id) " +
                             "values ('" +
                             Codigo + "','" +
                             Nombre + "','" +
                             Desde + "','" +
                             Hasta + "','" +
                             Numero + "','" +
                             Observaciones + "','" +
                             TipoPuesto + "','" +
                             Grado_Id + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "'); SELECT SCOPE_IDENTITY();";

            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            var _idreciencreado = EstaInst.ExecuteScalar();
            _rdo = Convert.ToInt32(_idreciencreado);

            Conexion.Close();
            return _rdo;
        }

        public void ActualizarMaestroMaestroPuestos(ManagerNomina _mn, string Codigo, string Nombre, int Identificador, string Desde, string Hasta, int Numero, string Observaciones, string TipoPuesto, int Grado_Id)
        {
            if (string.IsNullOrEmpty(Desde)) Desde = "null";
            if (string.IsNullOrEmpty(Hasta)) Hasta = "null";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update t_maestropuestos " +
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

        public string BorrarMaestroMaestroPuestos(ManagerNomina _mn, int Id)
        {
            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaPuestos + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Id, true);
            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaVacantesCarpeta + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Id, true);
          
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "t_maestropuestos", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from t_maestropuestos " +
                             "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
            
            return "";
        }

        public List<MaestroPuestos> ListaMaestroMaestroPuestos(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where t_maestropuestos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<int[]> CuantosPorPuesto = this.CuantosTrabajadoresEnUnPuesto(_mn);
            int[] _este = new int[0];

            List<MaestroPuestos> LosTopes = new List<MaestroPuestos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select t_maestropuestos.id, " +
                      "t_maestropuestos.codigo, " +
                      "t_maestropuestos.nombre, " +
                      "t_maestropuestos.vac_desdefecha, " +
                      "t_maestropuestos.vac_hastafecha, " +
                      "t_maestropuestos.vac_numero, " +
                      "t_maestropuestos.vac_observaciones, " +
                      "isnull(t_maestropuestos.tipopuesto,'1') tipopuesto, " +
                      "isnull(t_maestropuestos.grado_id,-1) grado_id, " +
                      "t_maestropuestos.instalacion_id,t_maestropuestos.instalacionemp_id,t_maestropuestos.instalacioncent_id,t_maestropuestos.instalaciongrup_id, " +
                      "isnull(t_maestrocodigosgrado.codigo,'') codgrado, isnull(t_maestrocodigosgrado.nombre,'') nomgrado " +
                      "from t_maestropuestos " +
                      "left join t_maestrocodigosgrado on t_maestrocodigosgrado.id = t_maestropuestos.grado_id " +
                      litwheremontado + " " +
                      "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by t_maestropuestos.codigo";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroPuestos ElTope = new MaestroPuestos();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]).Trim();
                        ElTope.Nombre = Convert.ToString(reader["nombre"]).Trim();

                        ElTope.HastaStr = Convert.ToString(reader["vac_hastafecha"] is DBNull ? "" : Convert.ToDateTime(reader["vac_hastafecha"]).ToShortDateString());
                        ElTope.DesdeStr = Convert.ToString(reader["vac_desdefecha"] is DBNull ? "" : Convert.ToDateTime(reader["vac_desdefecha"]).ToShortDateString());

                        ElTope.Numero = Convert.ToInt32(reader["vac_numero"] is DBNull ? 0 : reader["vac_numero"]);
                        ElTope.Observaciones = Convert.ToString(reader["vac_observaciones"]).Trim();
                        ElTope.TipoPuesto = Convert.ToInt32(reader["tipopuesto"]);
                        ElTope.TipoPuestoNombre = "";
                        if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // IrizarEM
                        {
                            switch (ElTope.TipoPuesto)
                            {
                                case 01: { ElTope.TipoPuestoNombre = "Nómina"; break; }
                                case 02: { ElTope.TipoPuestoNombre = "RRHH"; break; }
                                case 03: { ElTope.TipoPuestoNombre = "Evaluación Riesgos"; break; }
                                case 04: { ElTope.TipoPuestoNombre = "Área Operativa"; break; }
                                case 05: { ElTope.TipoPuestoNombre = "Sanitario"; break; }
                                case 06: { ElTope.TipoPuestoNombre = "Proyectos"; break; }
                            }
                        }

                        ElTope.CuantosTrab = 0;
                        if (CuantosPorPuesto != null)
                        {
                            _este = CuantosPorPuesto.Find(x => x[0] == ElTope.Identificador);
                            if (_este != null) { ElTope.CuantosTrab = _este[1]; }
                        }

                        ElTope.Grado_Id = Convert.ToInt32(reader["grado_id"]);
                        ElTope.CodGrado = Convert.ToString(reader["codgrado"]).Trim();
                        ElTope.NomGrado = Convert.ToString(reader["nomgrado"]).Trim();
                        ElTope.Nom_y_CodGrado = ElTope.CodGrado + "-" + ElTope.NomGrado.Trim();
                        ElTope.Nom_y_CodGrado = ElTope.Nom_y_CodGrado.Replace("-", "").Trim();

                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        ElTope.CodigoYNombre = Convert.ToInt32(ElTope.Codigo).ToString("0000") + " - " + ElTope.Nombre;

                        LosTopes.Add(ElTope);

                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;

        }

        public List<MaestroPuestos> ListaPuestoDelTrabajador(ManagerNomina _mn, string TrabCod, string TipoPuesto, string litwhere)
        {
            string _litjoin = "";
            string _litwheremontado = " where t_maestropuestos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(TrabCod) == false && TrabCod != "0")
            {
                if (Convert.ToInt32(TrabCod) > 0)
                {
                    _litjoin = " inner join t_trabajadorpuesto on t_trabajadorpuesto.puesto_id = t_maestropuestos.id " +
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
                        _litwheremontado = _litwheremontado + " and t_maestropuestos.tipopuesto = '" + TipoPuesto + "' ";
                    }
                }
            }

            if (string.IsNullOrEmpty(litwhere) == false)
            {
                _litwheremontado = _litwheremontado + " " + litwhere;
            }

            List<int[]> CuantosPorPuesto = this.CuantosTrabajadoresEnUnPuesto(_mn);
            int[] _este = new int[0];

            List<MaestroPuestos> LosTopes = new List<MaestroPuestos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            Comando = "select t_maestropuestos.id, " +
                      "t_maestropuestos.codigo, " +
                      "t_maestropuestos.nombre, " +
                      "t_maestropuestos.vac_desdefecha, " +
                      "t_maestropuestos.vac_hastafecha, " +
                      "t_maestropuestos.vac_numero, " +
                      "t_maestropuestos.vac_observaciones, " +
                      "isnull(t_maestropuestos.tipopuesto,'1') tipopuesto, " +
                      "isnull(t_maestropuestos.grado_id,-1) grado_id, " +
                      "t_maestropuestos.instalacion_id,t_maestropuestos.instalacionemp_id,t_maestropuestos.instalacioncent_id,t_maestropuestos.instalaciongrup_id, " +
                      "isnull(t_maestrocodigosgrado.codigo,'') codgrado, isnull(t_maestrocodigosgrado.nombre,'') nomgrado " +
                      "from t_maestropuestos " +
                      "left join t_maestrocodigosgrado on t_maestrocodigosgrado.id = t_maestropuestos.grado_id " +
                      _litjoin + " " +
                      _litwheremontado + " " +
                      "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        MaestroPuestos ElTope = new MaestroPuestos();

                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);

                        ElTope.HastaStr = Convert.ToString(reader["vac_hastafecha"] is DBNull ? "" : Convert.ToDateTime(reader["vac_hastafecha"]).ToShortDateString());
                        ElTope.DesdeStr = Convert.ToString(reader["vac_desdefecha"] is DBNull ? "" : Convert.ToDateTime(reader["vac_desdefecha"]).ToShortDateString());

                        ElTope.Numero = Convert.ToInt32(reader["vac_numero"] is DBNull ? 0 : reader["vac_numero"]);
                        ElTope.Observaciones = Convert.ToString(reader["vac_observaciones"]);
                        ElTope.TipoPuesto = Convert.ToInt32(reader["tipopuesto"]);
                        ElTope.TipoPuestoNombre = "";
                        if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // IrizarEM
                        {
                            switch (ElTope.TipoPuesto)
                            {
                                case 01: { ElTope.TipoPuestoNombre = "Nómina"; break; }
                                case 02: { ElTope.TipoPuestoNombre = "RRHH"; break; }
                                case 03: { ElTope.TipoPuestoNombre = "Evaluación Riesgos"; break; }
                                case 04: { ElTope.TipoPuestoNombre = "Área Operativa"; break; }
                                case 05: { ElTope.TipoPuestoNombre = "Sanitario"; break; }
                                case 06: { ElTope.TipoPuestoNombre = "Proyectos"; break; }
                            }
                        }

                        ElTope.CuantosTrab = 0;
                        if (CuantosPorPuesto != null)
                        {
                            _este = CuantosPorPuesto.Find(x => x[0] == ElTope.Identificador);
                            if (_este != null) { ElTope.CuantosTrab = _este[1]; }
                        }

                        ElTope.Grado_Id = Convert.ToInt32(reader["grado_id"]);
                        ElTope.CodGrado = Convert.ToString(reader["codgrado"]);
                        ElTope.NomGrado = Convert.ToString(reader["nomgrado"]);
                        ElTope.Nom_y_CodGrado = ElTope.CodGrado + "-" + ElTope.NomGrado;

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
                _condicion = "where t_maestropuestos.instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_maestropuestos.codigo = '" + Codigo + "' ";
            }
            else
            {
                _condicion = "where t_maestropuestos.instalacion_id   = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and t_maestropuestos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and t_maestropuestos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and t_maestropuestos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and t_maestropuestos.codigo = '" + Codigo + "' " +
                             "and t_maestropuestos.id    <> '" + Identificador + "' ";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestropuestos.codigo, t_maestropuestos.nombre " +
                      "from t_maestropuestos " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                            DatosError = 1; //Se repite el codigo
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador, int TipoPuesto)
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
                             "and tipopuesto = '" + TipoPuesto + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " "+
                             "and tipopuesto = " + TipoPuesto + " " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select t_maestropuestos.id " +
                      "from t_maestropuestos " + _condicion;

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

        public MaestroPuestos()
        {

        }
    }

}
