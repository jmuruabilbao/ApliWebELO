using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace NominaWeb
{
    public class Grupos
    {
        #region variables
        public int Identificador { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Valor { get; set; }
        public string Info { get; set; }
        public string M1 { get; set; }
        public string M2 { get; set; }
        public string M3 { get; set; }
        public string M4 { get; set; }
        public string M5 { get; set; }
        public string M6 { get; set; }
        public string M7 { get; set; }
        public string M8 { get; set; }
        public string M9 { get; set; }
        public string M10 { get; set; }
        public string M11 { get; set; }
        public string M12 { get; set; }
        public string Pomo { get; set; }
        public int CaleId { get; set; }
        public int UnliId { get; set; }
        public string Email { get; set; }
        public int Instalacion_id { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public int CuantosDiv1 { get; set; }
        public int CuantosDiv2 { get; set; }
        public int CuantosDiv3 { get; set; }
        public int CuantosDiv4 { get; set; }
        public static List<Grupos> ListadoGrupos { get; set; }
        public string CodigoYNombre { get; set; }
        #endregion

        public class COSNIVELES
        {
            public int TipoCos { get; set; }
            public int CodNivel { get; set; }
            public string DescNivel { get; set; }
        }

        public class TraspasoDeNomina
        {
            public string Codigo { get; set; }
            public string CodigoEmpresa { get; set; }
            public string CodigoTrabajador { get; set; }
            public string NombreTrabajador { get; set; }
            public string Apellido1 { get; set; }
            public string Apellido2 { get; set; }
            public string GRUPO1 { get; set; }
            public string NombreGRUPO1 { get; set; }
            public string GRUPO2 { get; set; }
            public string NombreGRUPO2 { get; set; }
            public string GRUPO3 { get; set; }
            public string NombreGRUPO3 { get; set; }
            public string GRUPO4 { get; set; }
            public string NombreGRUPO4 { get; set; }
            public int IdEnNuevo { get; set; }

        }

        public int CrearMaestroGrupos(ManagerNomina _mn, string Codigo, string Nombre, string Mostrar, string Enero, string Febrero, string Marzo, string Abril, string Mayo, string Junio, string Julio, string Agosto, string Septiembre, string Octubre, string Novimbre, string Diciembre, int CaleId, int UnliId, string Email)
        {
            int _rdo = -1;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into c_grupos (codigo,nombre,hend,hfed,hmad,habd," +
                             "hmyd,hjud,hjld,hagd,hsed,hocd,hnod,hdid,pomo,cale_id,unli_id,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id,email) " +
                             "values ('" + Codigo + "', '" + Nombre + "', '" + Enero + "', '" +
                             Febrero + "', '" + Marzo + "', '" + Abril + "', '" + Mayo + "', '" +
                             Junio + "', '" + Julio + "', '" + Agosto + "', '" + Septiembre + "', '" +
                             Octubre + "', '" + Novimbre + "', '" + Diciembre + "', '" + Mostrar + "','" + CaleId + "', '" + UnliId + "', '" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "','" +
                             Email + "'); SELECT SCOPE_IDENTITY();";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            var _idreciencreado = EstaInst.ExecuteScalar();
            _rdo = Convert.ToInt32(_idreciencreado);
            Conexion.Close();

            _mn.login_datos.maestrogrupos = null;
            new MaestrosEnMemoria().CargaMaestro_Grupos(_mn);
            return _rdo;
        }

        public void ActualizarMaestroGrupos(ManagerNomina _mn, int Identificador, string Codigo, string Nombre, string Mostrar, string Enero, string Febrero, string Marzo, string Abril, string Mayo, string Junio, string Julio, string Agosto, string Septiembre, string Octubre, string Noviembre, string Diciembre, int CaleId, int UnliId, string Email)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (string.IsNullOrEmpty(Enero)) { Enero = "null"; }
            if (string.IsNullOrEmpty(Febrero)) { Febrero = "null"; }
            if (string.IsNullOrEmpty(Marzo)) { Marzo = "null"; }
            if (string.IsNullOrEmpty(Abril)) { Abril = "null"; }
            if (string.IsNullOrEmpty(Mayo)) { Mayo = "null"; }
            if (string.IsNullOrEmpty(Junio)) { Junio = "null"; }
            if (string.IsNullOrEmpty(Julio)) { Julio = "null"; }
            if (string.IsNullOrEmpty(Agosto)) { Agosto = "null"; }
            if (string.IsNullOrEmpty(Septiembre)) { Septiembre = "null"; }
            if (string.IsNullOrEmpty(Octubre)) { Octubre = "null"; }
            if (string.IsNullOrEmpty(Noviembre)) { Noviembre = "null"; }
            if (string.IsNullOrEmpty(Diciembre)) { Diciembre = "null"; }

            string Comando = "update c_grupos " +
                             "set codigo='" + Codigo + "', nombre = '" + Nombre + "', hend=" +
                             Enero.Replace(",", ".") + ", hfed=" + Febrero.Replace(",", ".") + ", hmad=" +
                             Marzo.Replace(",", ".") + ", habd=" + Abril.Replace(",", ".") + ", hmyd=" +
                             Mayo.Replace(",", ".") + ", hjud =" + Junio.Replace(",", ".") + ", hjld =" +
                             Julio.Replace(",", ".") + ", hagd =" + Agosto.Replace(",", ".") + ", hsed =" +
                             Septiembre.Replace(",", ".") + ", hocd =" + Octubre.Replace(",", ".") + ", hnod =" +
                             Noviembre.Replace(",", ".") + ", hdid =" + Diciembre.Replace(",", ".") + ", pomo ='" +
                             Mostrar + "', cale_id = '" + CaleId + "', unli_id = '" + UnliId + "', " +
                             "instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "'," +
                             "email = '" + Email + "' " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            Comando = Comando.Replace("'null'", "null");

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrogrupos = null;
            new MaestrosEnMemoria().CargaMaestro_Grupos(_mn);
        }

        public string BorrarMaestroGrupos(ManagerNomina _mn, int Identificador)
        {
            string CodigoBorrar = new Grupos().ListaMaestroGrupos(_mn, "N").Find(x => x.Identificador == Identificador).Codigo;
            if (CodigoBorrar == "0") return NominaWeb.ManagerNomina._elM.Traduce(_mn, "No se puede borrar el código 0.");

            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaGruposCarpeta + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Identificador, true);

            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_grupos", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_grupos " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestrogrupos = null;
            new MaestrosEnMemoria().CargaMaestro_Grupos(_mn);
            return "";
        }

        public List<Grupos> ListaMaestroGrupos(ManagerNomina _mn, string CuantosPorGrupo)
        {
            if (_mn.login_datos.maestrogrupos != null && _mn.login_datos.maestrogrupos.Count > 0 && CuantosPorGrupo == "N")
            {
                return _mn.login_datos.maestrogrupos;
            }

            List<Grupos> LosTopes = new List<Grupos>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_grupos.id, " +
                                     "c_grupos.codigo, " +
                                     "c_grupos.nombre, " +
                                     "c_grupos.hend, " +
                                     "c_grupos.hfed, " +
                                     "c_grupos.hmad, " +
                                     "c_grupos.habd, " +
                                     "c_grupos.hmyd, " +
                                     "c_grupos.hjud, " +
                                     "c_grupos.hjld, " +
                                     "c_grupos.hagd, " +
                                     "c_grupos.hsed, " +
                                     "c_grupos.hocd, " +
                                     "c_grupos.hnod, " +
                                     "c_grupos.hdid, " +
                                     "c_grupos.pomo, " +
                                     "c_grupos.cale_id, " +
                                     "c_grupos.unli_id, " +
                                     "c_grupos.instalacion_id,c_grupos.instalacionemp_id,c_grupos.instalacioncent_id,c_grupos.instalaciongrup_id, Email " +
                              "from c_grupos " +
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
                        Grupos ElTope = new Grupos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]).Trim();
                        ElTope.Nombre = Convert.ToString(reader["nombre"]).Trim();
                        ElTope.CodigoYNombre = ElTope.Codigo + " - " + ElTope.Nombre;
                        ElTope.M1 = Convert.ToString(reader["hend"]);
                        ElTope.M2 = Convert.ToString(reader["hfed"]);
                        ElTope.M3 = Convert.ToString(reader["hmad"]);
                        ElTope.M4 = Convert.ToString(reader["habd"]);
                        ElTope.M5 = Convert.ToString(reader["hmyd"]);
                        ElTope.M6 = Convert.ToString(reader["hjud"]);
                        ElTope.M7 = Convert.ToString(reader["hjld"]);
                        ElTope.M8 = Convert.ToString(reader["hagd"]);
                        ElTope.M9 = Convert.ToString(reader["hsed"]);
                        ElTope.M10 = Convert.ToString(reader["hocd"]);
                        ElTope.M11 = Convert.ToString(reader["hnod"]);
                        ElTope.M12 = Convert.ToString(reader["hdid"]);
                        ElTope.Pomo = Convert.ToString(reader["pomo"]);
                        ElTope.CaleId = reader["cale_id"] == DBNull.Value ? -1 : Convert.ToInt32(reader["cale_id"]);
                        ElTope.UnliId = reader["unli_id"] == DBNull.Value ? -1 : Convert.ToInt32(reader["unli_id"]);

                        ElTope.CuantosDiv1 = 0;
                        ElTope.CuantosDiv2 = 0;
                        ElTope.CuantosDiv3 = 0;
                        ElTope.CuantosDiv4 = 0;
                        if (CuantosPorGrupo == "S")
                        {
                            int[] Args = this.NumeroTrabajadoresPorGrupo(_mn, ElTope.Identificador);
                            ElTope.CuantosDiv1 = Args[0];
                            ElTope.CuantosDiv2 = Args[1];
                            ElTope.CuantosDiv3 = Args[2];
                            ElTope.CuantosDiv4 = Args[3];
                        }

                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        ElTope.Email = Convert.ToString(reader["email"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<Grupos> ListaGrupos(ManagerNomina _mn, Instalaciones esta_instalacion, string litwhere)
        {
            if (_mn.login_datos.maestrogrupos != null && _mn.login_datos.maestrogrupos.Count > 0 && string.IsNullOrEmpty(litwhere))
            {
                return _mn.login_datos.maestrogrupos;
            }

            string _litwhere = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                _litwhere += litwhere;
            }

            List<Grupos> LosTopes = new List<Grupos>();

            string Conecta = esta_instalacion.Conexion;
            string Comando = "select c_grupos.id, " +
                                     "c_grupos.codigo, " +
                                     "c_grupos.nombre, " +
                                     "c_grupos.hend, " +
                                     "c_grupos.hfed, " +
                                     "c_grupos.hmad, " +
                                     "c_grupos.habd, " +
                                     "c_grupos.hmyd, " +
                                     "c_grupos.hjud, " +
                                     "c_grupos.hjld, " +
                                     "c_grupos.hagd, " +
                                     "c_grupos.hsed, " +
                                     "c_grupos.hocd, " +
                                     "c_grupos.hnod, " +
                                     "c_grupos.hdid, " +
                                     "c_grupos.pomo, " +
                                     "c_grupos.cale_id, " +
                                     "c_grupos.unli_id, " +
                                     "c_grupos.instalacion_id,c_grupos.instalacionemp_id,c_grupos.instalacioncent_id,c_grupos.instalaciongrup_id,email " +
                              "from c_grupos " +
                              "where instalacion_id = '" + esta_instalacion.IdInstalacion + "' " +
                              _litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Grupos ElTope = new Grupos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Codigo = Convert.ToString(reader["codigo"]).Trim();
                        ElTope.Nombre = Convert.ToString(reader["nombre"]).Trim();
                        ElTope.CodigoYNombre = ElTope.Codigo + " - " + ElTope.Nombre;
                        ElTope.M1 = Convert.ToString(reader["hend"]);
                        ElTope.M2 = Convert.ToString(reader["hfed"]);
                        ElTope.M3 = Convert.ToString(reader["hmad"]);
                        ElTope.M4 = Convert.ToString(reader["habd"]);
                        ElTope.M5 = Convert.ToString(reader["hmyd"]);
                        ElTope.M6 = Convert.ToString(reader["hjud"]);
                        ElTope.M7 = Convert.ToString(reader["hjld"]);
                        ElTope.M8 = Convert.ToString(reader["hagd"]);
                        ElTope.M9 = Convert.ToString(reader["hsed"]);
                        ElTope.M10 = Convert.ToString(reader["hocd"]);
                        ElTope.M11 = Convert.ToString(reader["hnod"]);
                        ElTope.M12 = Convert.ToString(reader["hdid"]);
                        ElTope.Pomo = Convert.ToString(reader["pomo"]);
                        ElTope.CaleId = Convert.ToInt32(reader["cale_id"]);
                        ElTope.UnliId = Convert.ToInt32(reader["unli_id"]);
                        ElTope.Instalacion_id = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        ElTope.UnliId = Convert.ToInt32(reader["unli_id"]);
                        ElTope.Email = Convert.ToString(reader["email"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        public Grupos()
        {

        }

        public List<Grupos> ComprobarGrupo(ManagerNomina _mn, string Codigo)
        {
            List<Grupos> LosTopes = new List<Grupos>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;


            Comando = "select c_grupos.id, c_grupos.nombre " +
                      "from c_grupos " +
                      "where  c_grupos.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_grupos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_grupos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_grupos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         "and c_grupos.Codigo             = '" + Codigo + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Grupos ElTope = new Grupos();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                else
                {
                    Grupos ElTope = new Grupos();
                    ElTope.Identificador = -999;
                    ElTope.Nombre = "Error";
                    LosTopes.Add(ElTope);
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<TrabajadoresAdmin> ListarTrabajadoresGrupos(ManagerNomina _mn, string litwhere)
        {
            List<TrabajadoresAdmin> LosTopes = new List<TrabajadoresAdmin>();

            string _inercp = "";
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                _inercp = "inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id and p_trabajadores.trat <> 2 ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando;

            string where = "";
            if (!string.IsNullOrEmpty(litwhere))
            {
                where = litwhere;
            }

            Comando = "select  c_empresas.empresa, c_trabajadores.id, c_trabajadores.codigo," +
                         " isnull(c_trabajadores.Apellido1,'') + ' '  + isnull(c_trabajadores.Apellido2,'') + ', '+  isnull(c_trabajadores.nombre,'')  NombreTrabajador, " +
                         " c_trabajadores.instalacion_id,c_trabajadores.instalacionemp_id,c_trabajadores.instalacioncent_id,c_trabajadores.instalaciongrup_id " +
                         "from c_trabajadores " +
                         "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                         _inercp + " " +
                         "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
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

        public int[] NumeroTrabajadoresPorGrupo(ManagerNomina _mn, int idgrupo)
        {
            int _cuantosDiv1 = 0; int _cuantosDiv2 = 0; int _cuantosDiv3 = 0; int _cuantosDiv4 = 0;
            string _inercp = "";

            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                _inercp = "inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id and p_trabajadores.trat <> 2 ";
            }

            // Division 1
            string Comando = "select count(*) from c_trabajadores " +
                             _inercp + " " +
                             "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.div1_id = '" + idgrupo + "'";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            _cuantosDiv1 = (int)EstaInst.ExecuteScalar();

            Comando = "select count(*) from c_trabajadores " +
                      _inercp + " " +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_trabajadores.div2_id = '" + idgrupo + "'";
            EstaInst = new SqlCommand(Comando, Conexion);
            _cuantosDiv2 = (int)EstaInst.ExecuteScalar();

            Comando = "select count(*) from c_trabajadores " +
                      _inercp + " " +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_trabajadores.div3_id = '" + idgrupo + "'";
            EstaInst = new SqlCommand(Comando, Conexion);
            _cuantosDiv3 = (int)EstaInst.ExecuteScalar();

            Comando = "select count(*) from c_trabajadores " +
                      _inercp + " " +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and c_trabajadores.div4_id = '" + idgrupo + "'";
            EstaInst = new SqlCommand(Comando, Conexion);
            _cuantosDiv4 = (int)EstaInst.ExecuteScalar();

            Conexion.Close();

            int[] _args2 = new int[] { _cuantosDiv1, _cuantosDiv2, _cuantosDiv3, _cuantosDiv4 };
            return _args2;
        }

        public List<COSNIVELES> ListaCosNiveles(ManagerNomina _mn)
        {
            List<COSNIVELES> ListadoCosNiveles = new List<COSNIVELES>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;

            Comando = "SELECT TIPOCOS, CODNIVEL, DESCNIVEL FROM COSNIVELES";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        COSNIVELES ElTope = new COSNIVELES();
                        ElTope.TipoCos = Convert.ToInt32(reader["TIPOCOS"]);
                        ElTope.CodNivel = Convert.ToInt32(reader["CODNIVEL"]);
                        ElTope.DescNivel = Convert.ToString(reader["DESCNIVEL"]);
                        ListadoCosNiveles.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return ListadoCosNiveles;
        }

        public List<TraspasoDeNomina> LeerSeccionesDeNomina(ManagerNomina _mn, string litwhere)
        {
            List<TraspasoDeNomina> LosTopes = new List<TraspasoDeNomina>();
            List<TrabajadoresAdmin> _listatrabajadores = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and 1=1 ");

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;
            Comando = "select isnull(trabajadores.trabajador,'') trabajador, " +
                      "         isnull(trabajadores.APELLIDO2, '') APELLIDO2,  isnull(trabajadores.APELLIDO1, '') APELLIDO1,  isnull(trabajadores.NOMBRE, '') NOMBRETRAB, " +
                      "         isnull(cosubic.codigo1, '') DPTO,   " + // Matrici Equipo
                      "         isnull(A.DESCRIPCION, '') NOMBDPTO, " +
                      "         isnull(cosubic.codigo2, '') SECC,   " + // Matrici Area
                      "         isnull(B.DESCRIPCION, '') NOMBSECC, " +
                      "         isnull(cosubic.codigo3, '') MANO,   " + // Matrici Seccion
                      "         isnull(C.DESCRIPCION, '') NOMBMANO, " +
                      "         isnull(cosubic.codigo4, '') GRUPO4,   " + // Matrici ManoObra
                      "         isnull(D.DESCRIPCION, '') NOMBGRUPO4  " +
                      " from trabajadores " +
                      " left join cosubic on(cosubic.tipocos = 1 and " +
                      "                       cosubic.codempresa = trabajadores.CODEMPRESA and " +
                      "                       cosubic.CODTRABAJADOR = trabajadores.CODTRABAJADOR) " +
                      " left join coscontniveles A on(A.tipocos = 1 and  " +
                      "                               A.codnivel = 1 and " +
                      "                               A.codigo = COSUBIC.CODIGO1) " +
                      " left join coscontniveles B on(B.tipocos = 1 and  " +
                      "                               B.codnivel = 2 and " +
                      "                               B.codigo = COSUBIC.CODIGO2) " +
                      " left join coscontniveles C on(C.tipocos = 1 and  " +
                      "                               C.codnivel = 3 and " +
                      "                               C.codigo = COSUBIC.CODIGO3) " +
                      " left join coscontniveles D on(D.tipocos = 1 and  " +
                      "                               D.codnivel = 4 and " +
                      "                               D.codigo = COSUBIC.CODIGO4) " +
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
                        TraspasoDeNomina ElTope = new TraspasoDeNomina();

                        ElTope.Codigo = Convert.ToString(reader["trabajador"]);
                        ElTope.CodigoEmpresa = Convert.ToString(reader["trabajador"]).Substring(0, 6);
                        ElTope.CodigoTrabajador = Convert.ToString(reader["trabajador"]).Substring(6, 4);
                        ElTope.NombreTrabajador = Convert.ToString(reader["NOMBRETRAB"]);
                        ElTope.Apellido1 = Convert.ToString(reader["APELLIDO1"]);
                        ElTope.Apellido2 = Convert.ToString(reader["APELLIDO2"]);
                        ElTope.GRUPO1 = Convert.ToString(reader["DPTO"]);
                        ElTope.NombreGRUPO1 = Convert.ToString(reader["NOMBDPTO"]);
                        ElTope.GRUPO2 = Convert.ToString(reader["SECC"]);
                        ElTope.NombreGRUPO2 = Convert.ToString(reader["NOMBSECC"]);
                        ElTope.GRUPO3 = Convert.ToString(reader["MANO"]);
                        ElTope.NombreGRUPO3 = Convert.ToString(reader["NOMBMANO"]);
                        ElTope.GRUPO4 = Convert.ToString(reader["GRUPO4"]);
                        ElTope.NombreGRUPO4 = Convert.ToString(reader["NOMBGRUPO4"]);

                        TrabajadoresAdmin _esteTrab = _listatrabajadores.Find(x => x.Codigo == ElTope.CodigoTrabajador && x.CodEmpresa == ElTope.CodigoEmpresa);
                        if (_esteTrab != null)
                        {
                            ElTope.IdEnNuevo = _esteTrab.Id;
                        }

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public void ActualizarSeccionesNomina(ManagerNomina _mn, List<TraspasoDeNomina> LosTopes, int GrupoCeroId)
        {
            if (LosTopes.Count > 0)
            {
                List<TrabajadoresAdmin> _ListaTrabajadores = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and 1=1 ");
                foreach (TrabajadoresAdmin _este in _ListaTrabajadores)
                {
                    TraspasoDeNomina _esteTN = LosTopes.Find(x => x.CodigoTrabajador == _este.Codigo && x.CodigoEmpresa == _este.CodEmpresa);
                    if (_esteTN != null)
                    {
                        this.ExisteGrupo(_mn, _esteTN);
                    }
                    else
                    {
                        // Crear los 4 grupos como SinAgrupar
                        this.ActualizarTrabajador(_mn, _este.Id, "div1_id", GrupoCeroId);
                        this.ActualizarTrabajador(_mn, _este.Id, "div2_id", GrupoCeroId);
                        this.ActualizarTrabajador(_mn, _este.Id, "div3_id", GrupoCeroId);
                        this.ActualizarTrabajador(_mn, _este.Id, "div4_id", GrupoCeroId);
                    }
                }

            }
        }

        public void ExisteGrupo(ManagerNomina _mn, TraspasoDeNomina _esteTN)
        {
            string Codigo = ""; string Nombre = "";
            for (int i = 1; i <= 4; i++)
            {
                switch (i)
                {
                    case 1:
                        Codigo = _esteTN.GRUPO1 + "(1)";
                        Nombre = _esteTN.NombreGRUPO1;
                        break;
                    case 2:
                        Codigo = _esteTN.GRUPO2 + "(2)";
                        Nombre = _esteTN.NombreGRUPO2;
                        break;
                    case 3:
                        Codigo = _esteTN.GRUPO3 + "(3)";
                        Nombre = _esteTN.NombreGRUPO3;
                        break;
                    case 4:
                        Codigo = _esteTN.GRUPO4 + "(4)";
                        Nombre = _esteTN.NombreGRUPO4;
                        break;
                    default:
                        break;
                }

                // Actualizar Maestro de Grupos
                Grupos _esteGrupo = ListadoGrupos.Find(x => x.Codigo == Codigo);
                if (_esteGrupo == null)
                {
                    int _idNuevoGrupo = CrearMaestroGrupos(_mn, Codigo, Nombre, "S", "-1", "-1", "-1", "-1", "-1", "-1", "-1", "-1", "-1", "-1", "-1", "-1", -1, -1, "");

                    Grupos _nuevoGrupo = new Grupos()
                    {
                        Identificador = _idNuevoGrupo,
                        Codigo = Codigo,
                        Nombre = Nombre
                    };

                    ListadoGrupos.Add(_nuevoGrupo);
                }

                // Actualizar Trabajadores
                _esteGrupo = ListadoGrupos.Find(x => x.Codigo == Codigo);
                switch (i)
                {
                    case 1:
                        this.ActualizarTrabajador(_mn, _esteTN.IdEnNuevo, "div1_id", _esteGrupo.Identificador);
                        break;
                    case 2:
                        this.ActualizarTrabajador(_mn, _esteTN.IdEnNuevo, "div2_id", _esteGrupo.Identificador);
                        break;
                    case 3:
                        this.ActualizarTrabajador(_mn, _esteTN.IdEnNuevo, "div3_id", _esteGrupo.Identificador);
                        break;
                    case 4:
                        this.ActualizarTrabajador(_mn, _esteTN.IdEnNuevo, "div4_id", _esteGrupo.Identificador);
                        break;
                }
            }
        }

        public void ActualizarTrabajador(ManagerNomina _mn, int TrabId, string NombreCampo, int GrupoId)
        {
            string Comando = "update c_trabajadores set " +
                             NombreCampo + " = '" + GrupoId + "' " +
                             "where id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(_mn.login_datos.Conexion);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public List<Grupos> ClonaListaGrupos(List<Grupos> _esta)
        {
            if (_esta == null)
            {
                return null;
            }
            List<Grupos> _rdo = new List<Grupos>();
            foreach (Grupos _cada in _esta)
            {
                Grupos _unaauna = this.ClonaGrupo(_cada);
                _rdo.Add(_unaauna);
            }
            return _rdo;
        }

        public Grupos ClonaGrupo(Grupos _este)
        {
            if (_este == null)
            {
                return null;
            }

            Grupos _rdo = new Grupos();
            _rdo.Identificador = _este.Identificador;
            _rdo.Codigo = _este.Codigo;
            _rdo.Nombre = _este.Nombre;
            _rdo.Valor = _este.Valor;
            _rdo.Info = _este.Info;
            _rdo.M1 = _este.M1;
            _rdo.M2 = _este.M2;
            _rdo.M3 = _este.M3;
            _rdo.M4 = _este.M4;
            _rdo.M5 = _este.M5;
            _rdo.M6 = _este.M6;
            _rdo.M7 = _este.M7;
            _rdo.M8 = _este.M8;
            _rdo.M9 = _este.M9;
            _rdo.M10 = _este.M10;
            _rdo.M11 = _este.M11;
            _rdo.M12 = _este.M12;
            _rdo.Pomo = _este.Pomo;
            _rdo.CaleId = _este.CaleId;
            _rdo.UnliId = _este.UnliId;
            _rdo.Email = _este.Email;
            _rdo.CuantosDiv1 = _este.CuantosDiv1;
            _rdo.CuantosDiv2 = _este.CuantosDiv2;
            _rdo.CuantosDiv3 = _este.CuantosDiv3;
            _rdo.CuantosDiv4 = _este.CuantosDiv4;
            _rdo.CodigoYNombre = _este.CodigoYNombre;
            return _rdo;
        }

    }
}
