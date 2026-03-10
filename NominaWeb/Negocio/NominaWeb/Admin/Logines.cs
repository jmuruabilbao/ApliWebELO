using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;

namespace NominaWeb
{
    public class DatosPuedenFicharPorElMovil
    {
        public int EmprId { get; set; }
        public int TrabId { get; set; }
        public string EmprCod { get; set; }
        public string TrabCod { get; set; }
        public string EmprTrab { get; set; }

    }

    public class AdmininistradoresLiquidaciones
    {
        public string EmprCod { get; set; }
        public string TrabCod { get; set; }
        public string EmprTrab { get; set; }

    }

    public class DatosPortalAntiguo
    {
        public string Login { get; set; }
        public string Pass { get; set; }
        public string IdErp { get; set; }
        public string Email { get; set; }
        public int IdTipo { get; set; }
        public string Activo { get; set; }
        public int Identificador { get; set; }
        public int IdentificadorComoResponsable { get; set; }
        public int IdentificadorComoPersonal { get; set; }
        public int TrabIDEnNuevoCP { get; set; }
        public int MenuIDEnNuevoCP { get; set; }
        public int EmprIDEnNuevoCP { get; set; }
    }

    public class DatosNotificacionAntiguo
    {
        public int Identificador { get; set; }
        public string Asunto { get; set; }
        public string Cuerpo { get; set; }
        public DateTime FechaAlta { get; set; }
        public int UsuarioAlta { get; set; }
        public int IdTipo { get; set; }
        public DatosPortalAntiguo PortalAnt { get; set; }
    }

    public class DatosAvisosAntiguo
    {
        public int Identificador { get; set; }
        public int UsuarioPide_id { get; set; }
        public int IncidenciaPide_id { get; set; }
        public DateTime FechaPide { get; set; }
        public int AceptaUsuario_id { get; set; }
        public DateTime AceptaFecha { get; set; }
        public DateTime AceptaHora { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
    }

    public class DatosNotificacionUsuarioAntiguo
    {
        public int Identificador { get; set; }
        public int IdNotificacion { get; set; }
        public int IdUsuario { get; set; }
        public int Situacion { get; set; }
        public DatosPortalAntiguo PortalAnt { get; set; }
    }
    public class LoginesEmpresas
    {
        #region get/set
        public int IdEmpresa { get; set; }
        public string RazonSocial { get; set; }
        #endregion

        // Obtener las empresas con las que puede trabajar
        public List<LoginesEmpresas> ListaMaestroLoginesEmpresas(ManagerNomina _mn,
                                                                 string Conecta,
                                                                 int IdInstalacion,
                                                                 int Trab_id,
                                                                 int PerfilGestionId)
        {
            string Comando = "";
            List<LoginesEmpresas> LosTopes = new List<LoginesEmpresas>();

            // Si el usuario conectado es Aige o Dpto. Personal
            if (PerfilGestionId == 1 || PerfilGestionId == 2 || _mn.login_datos.ES_DIRECTOR_DELGRUPO == "S")
            {
                Comando = "select distinct c_empresas.id," +
                                  "isnull(c_empresas.empresa,'') + ' - ' + isnull(c_empresas.razonsocial,'') razonSocial " +
                          "from c_empresas " +
                          "where c_empresas.instalacion_id = '" + IdInstalacion + "' ";

            }
            else
            {
                // Si el usuario conectado es un usuario responsable o mando
                if (PerfilGestionId == 3)
                {
                    Comando = "select distinct c_empresas.id," +
                                      "isnull(c_empresas.empresa,'') + ' - ' + isnull(c_empresas.razonsocial,'') razonSocial " +
                              "from c_empresas " +
                              "inner join a_logines on a_logines.trab_id = '" + Trab_id + "' " +
                              "inner join c_trabajadores on c_trabajadores.id = a_logines.trab_id " +
                                     "and c_trabajadores.empresa_id = c_empresas.id " +
                              "where c_empresas.instalacion_id = '" + IdInstalacion + "' " +
                              "UNION " +
                              "select distinct c_empresas.id," +
                                      "isnull(c_empresas.empresa,'') + ' - ' + isnull(c_empresas.razonsocial,'') razonSocial " +
                              "from c_TrabajadoresResponsables " +
                              "inner join c_trabajadores on c_trabajadores.id = c_TrabajadoresResponsables.trab_id " +
                              "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                              "where c_TrabajadoresResponsables.instalacion_id = '" + IdInstalacion + "' " +
                                "and c_TrabajadoresResponsables.resp_id = '" + Trab_id + "' " +
                              "UNION " +
                              "select distinct c_empresas.id," +
                                      "isnull(c_empresas.empresa,'') + ' - ' + isnull(c_empresas.razonsocial,'') razonSocial " +
                              "from c_Trabajadoresmandos " +
                              "inner join c_grupos on c_grupos.id = c_Trabajadoresmandos.div1_id " +
                              "inner join c_trabajadores on c_trabajadores.div1_id = c_grupos.id " +
                              "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                              "where c_Trabajadoresmandos.instalacion_id = '" + IdInstalacion + "' " +
                                "and c_Trabajadoresmandos.mand_id = '" + Trab_id + "'";
                }
                else
                {
                    // Si el usuario conectado es un usuario normal
                    if (PerfilGestionId == 4)
                    {
                        Comando = "select distinct c_empresas.id," +
                                          "isnull(c_empresas.empresa,'') + ' - ' + isnull(c_empresas.razonsocial,'') razonSocial " +
                                  "from c_empresas " +
                                  "inner join a_logines on a_logines.trab_id = '" + Trab_id + "' " +
                                  "inner join c_trabajadores on c_trabajadores.id = a_logines.trab_id " +
                                         "and c_trabajadores.empresa_id = c_empresas.id " +
                                  "where c_empresas.instalacion_id = '" + IdInstalacion + "' ";
                    }
                }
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
                        LoginesEmpresas ElTope = new LoginesEmpresas();
                        ElTope.IdEmpresa = Convert.ToInt32(reader["id"]);
                        ElTope.RazonSocial = Convert.ToString(reader["razonSocial"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

    }
    public class Logines
    {
        #region get/set
        public int Identificador { get; set; }
        public string Login { get; set; }
        public string Contrasena { get; set; }
        public string ForzarContrasena { get; set; }
        public DateTime FechaContrasena { get; set; }
        public string FechaContrasenaStr { get; set; }
        public DateTime FechaUltimoAcceso { get; set; }
        public string FechaUltimoAccesoStr { get; set; }
        public int ClavesIncorrectas { get; set; }
        public int NivelAcceso { get; set; }
        public string NivelAccesoCondicion { get; set; }
        public string Externo { get; set; }
        public TrabajadoresAdmin DatosLogin { get; set; }
        public List<PerfilesPrograma> PerfilProgramas { get; set; }
        public string Activo { get; set; }
        public int Trab_id { get; set; }
        public int Instalacion { get; set; }
        public string Descripcion { get; set; }
        public int MenuId { get; set; }
        public int MenuRHId { get; set; }
        public int MenuNOId { get; set; }
        public int PerfilAccesosId { get; set; }
        public int PerfilGestionId { get; set; }
        public string PerfilGestionNombre { get; set; }
        public int EmpresaPorDefecto { get; set; }
        public int Idioma_id { get; set; }
        public string Conexion { get; set; }
        public string ConexionNomina { get; set; }
        public string NuevaNo { get; set; }
        public string RecibirNotificacionesComoResponsable { get; set; }
        public bool DesdeMovil { get; set; }
        public bool PuedeFicharDesdeElMovil { get; set; }
        public List<LoginesEmpresas> empresasdellogin { get; set; }
        public List<Idiomas> idiomasdellogin { get; set; }
        public int empresa_actual { get; set; }
        public Instalaciones instalacion_datos { get; set; }
        public string ESTAMOSENUNADEMO { get; set; }
        public string TIENEPERSONASASUCARGO { get; set; }
        public string TIENEPERSONASASUCARGO_SOLOCONSULTA { get; set; }
        public string DIGITOS_EMPRESA { get; set; }
        public string DIGITOS_TRABAJADOR { get; set; }
        public string ES_DIRECTOR_DELGRUPO { get; set; }
        public string ES_DIRECTOR_DEUNASOLAEMPRESA { get; set; }
        public string ES_GESTOR_DELGRUPO { get; set; }
        public string ES_GESTOR_DEUNASOLAEMPRESA { get; set; }
        public string LoginNominaUploader { get; set; }
        public string ContrasenaNominaUploader { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public List<Menus> maestromenus { get; set; }
        public List<ParametrosGenericos> maestroparamgen { get; set; }
        public List<EmpresasAdmin> maestroempresasadmin { get; set; }
        public List<EmpresasCP> maestroempresaslupacp { get; set; }
        public List<string> maestrodistintosanos { get; set; }
        public List<Grupos> maestrogrupos { get; set; }
        public List<Paises> maestropaises { get; set; }
        public List<Incidencias> maestroincidencias { get; set; }
        public List<Provincias> maestroprovincias { get; set; }
        public List<Localidades> maestrolocalidades { get; set; }
        public List<Calles> maestrocalles { get; set; }
        public List<EmpresasAreas> maestroempresasareas { get; set; }
        public List<EmpresasDuraciones> maestroempresasduraciones { get; set; }
        public List<EmpresasLugares> maestroempresaslugares { get; set; }
        public List<EmpresasObjetos> maestroempresasobjetos { get; set; }

        #endregion

        #region Fabricado
        public int FabricadoClienteActual { get; set; } = -1;
        #endregion

        private ManagerNomina MNom = new ManagerNomina();
        Traduccion _elM = new Traduccion();
        private Logines _actual { get; set; }

        public int CrearMaestroLogines(ManagerNomina _mn, string Login, string Contrasena, string ForzarContrasena,
                                        int EmpresaPorDefecto, string Descripcion, int PerfilId, int MenuId, int MenuRHId, int MenuNOId,
                                        int ClavesIncorrectas, int NivelAcceso, string NivelAccesoCondicion,
                                        string Activo, int TrabId, int PerfilGestionId, int Idioma_id, string Externo)
        {
            List<Menus> _listaMenus = new Menus().ListaMenus(_mn, -1, -1, "N", "");

            if (string.IsNullOrEmpty(Contrasena) == false)
            {
                Contrasena = this.MNom.CryptoAige("E", Contrasena);
            }

            // Alta en la BD propia del cliente
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "insert into a_logines (login, contrasena, forzar_contrasena, instalacion_id, empresapordefecto_id," +
                             "descripcion,perfilaccesos_id,menu_id,menurh_id,menuno_id,activo,trab_id,perfilgestion_id," +
                             "clavesincorrectas, nivelacceso, nivelaccesocondicion, idioma_id,externo," +
                             "instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                             "values ('" + Login + "','" +
                             Contrasena + "','" +
                             ForzarContrasena + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             EmpresaPorDefecto + "','" +
                             Descripcion + "','" +
                             PerfilId + "','" +
                             MenuId + "','" +
                             MenuRHId + "','" +
                             MenuNOId + "','" +
                             Activo + "','" +
                             TrabId + "','" +
                             PerfilGestionId + "','" +
                             ClavesIncorrectas + "', '" +
                             NivelAcceso + "', '" +
                             NivelAccesoCondicion + "', '" +
                             Idioma_id + "','" +
                             Externo + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "')" +
                             ";SELECT SCOPE_IDENTITY()";

            SqlConnection ConexionIns = new SqlConnection(Conecta);
            ConexionIns.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, ConexionIns);
            var _idloginreciencreado = EstaInst.ExecuteScalar();
            ConexionIns.Close();


            return Convert.ToInt32(_idloginreciencreado);

            //// Alta en la BD genérica de muchos clientes
            //string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            //Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            //if (Conecta != Conecta2)
            //{
            //    Conexion = new SqlConnection(Conecta2);
            //    Conexion.Open();
            //    EstaInst = new SqlCommand(Comando, Conexion);
            //    EstaInst.ExecuteNonQuery();
            //    Conexion.Close();
            //}
        }

        public void ActualizarMaestroLogines(ManagerNomina _mn, int IdTaskLog, string LoginActual, string LoginNuevo, string Contrasena, string ForzarContrasena, int EmpresaPorDefecto, string Descripcion,
                                             int PerfilId, int MenuId, int MenuRHId, int MenuNOId,
                                             int ClavesIncorrectas, int NivelAcceso, string NivelAccesoCondicion,
                                             int Idioma_id, string Externo, string Activo, int TrabId, int PerfilGestionId)
        {

            if (string.IsNullOrEmpty(Contrasena) == false)
            {
                Contrasena = this.MNom.CryptoAige("E", Contrasena);
            }

            // Modificacion en la BD propia del cliente
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set login             = '" + LoginNuevo + "'," +
                             "contrasena            = '" + Contrasena + "', " +
                             "forzar_contrasena     = '" + ForzarContrasena + "', " +
                             "instalacion_id        = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "', " +
                             "empresapordefecto_id  = '" + EmpresaPorDefecto + "', " +
                             "descripcion           = '" + Descripcion + "', " +
                             "perfilaccesos_id      = '" + PerfilId + "', " +
                             "perfilgestion_id      = '" + PerfilGestionId + "', " +
                             "menu_id               = '" + MenuId + "', " +
                             "menurh_id             = '" + MenuRHId + "', " +
                             "menuno_id             = '" + MenuNOId + "', " +
                             "clavesincorrectas     = '" + ClavesIncorrectas + "', " +
                             "nivelacceso           = '" + NivelAcceso + "', " +
                             "nivelaccesocondicion  = '" + NivelAccesoCondicion + "', " +
                             "activo                = '" + Activo + "', " +
                             "trab_id               = '" + TrabId + "', " +
                             "idioma_id             = '" + Idioma_id + "', " +
                             "externo               = '" + Externo + "', " +
                             "instalacionemp_id     = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                             "instalacioncent_id    = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                             "instalaciongrup_id    = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "where id = '" + IdTaskLog + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set login            = '" + LoginNuevo + "', " +
                          "contrasena           = '" + Contrasena + "', " +
                          "forzar_contrasena     = '" + ForzarContrasena + "', " +
                          "instalacion_id       = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "', " +
                          "empresapordefecto_id = '" + EmpresaPorDefecto + "', " +
                          "descripcion          = '" + Descripcion + "', " +
                          "perfilaccesos_id     = '" + PerfilId + "', " +
                          "perfilgestion_id     = '" + PerfilGestionId + "', " +
                          "menu_id              = '" + MenuId + "', " +
                          "menurh_id            = '" + MenuRHId + "', " +
                          "menuno_id            = '" + MenuNOId + "', " +
                          "clavesincorrectas    = '" + ClavesIncorrectas + "', " +
                          "nivelacceso          = '" + NivelAcceso + "', " +
                          "nivelaccesocondicion = '" + NivelAccesoCondicion + "', " +
                          "activo               = '" + Activo + "', " +
                          "trab_id              = '" + TrabId + "', " +
                          "idioma_id            = '" + Idioma_id + "', " +
                          "externo              = '" + Externo + "', " +
                          "instalacionemp_id    = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                          "instalacioncent_id   = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                          "instalaciongrup_id   = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                          "where login = '" + LoginActual + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }


        }


        public int ComprobarContrasena(ManagerNomina _mn, string ContrasenaInicial, int Id)
        {
            int DatosError = 1;  // 0=ok  1=la contrasena no coincide

            if (string.IsNullOrEmpty(ContrasenaInicial) == false)
            {
                ContrasenaInicial = this.MNom.CryptoAige("E", ContrasenaInicial);
            }

            List<Logines> LosTopes = new List<Logines>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select contrasena " +
                      "from a_logines " +
                      "where instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "and a_logines.trab_id =  '" + Id + "' " +
                      "and a_logines.contrasena =  '" + ContrasenaInicial + "'";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        //int _CodTitulo = Convert.ToInt32(reader["CodTitul"]);
                        //string _DescTitulo = Convert.ToString(reader["DescTitul"]);

                        //if (CodTitulo == _CodTitulo)
                        //{
                        DatosError = 0; //La contrasena es correcta
                        break;
                        //}
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }


        public void ActualizarContrasena(ManagerNomina _mn, string Contrasena, int trab_id)
        {

            if (string.IsNullOrEmpty(Contrasena) == false)
            {
                Contrasena = this.MNom.CryptoAige("E", Contrasena);
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set contrasena = '" + Contrasena + "', " +
                             "forzar_contrasena = 'N', " +
                             "fecha_contrasena = '" + Convert.ToString(DateTime.Now) + "' " +
                             "where trab_id = '" + trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            //string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            //Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            //if (Conecta != Conecta2)
            //{
            //    Comando = "update a_logines " +
            //              "set contrasena = '" + Contrasena + "', " +
            //              "forzar_contrasena = 'N', " +
            //              "fecha_contrasena = '" + Convert.ToString(DateTime.Now) + "' " +
            //              "where login = '" + _mn.login_datos.Login + "'";
            //    Conexion = new SqlConnection(Conecta2);
            //    Conexion.Open();
            //    EstaInst = new SqlCommand(Comando, Conexion);
            //    EstaInst.ExecuteNonQuery();
            //    Conexion.Close();
            //}
        }

        //public void ActualizarActivo(ManagerNomina _mn, string Activo)
        //{
        //    string Conecta = _mn.login_datos.instalacion_datos.Conexion;
        //    string Comando = "update a_logines " +
        //                     "set activo = '" + Activo + "' " +
        //                     "where id = '" + _mn.login_datos.Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

        //    SqlConnection Conexion = new SqlConnection(Conecta);
        //    Conexion.Open();
        //    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
        //    EstaInst.ExecuteNonQuery();
        //    Conexion.Close();

        //    // Modificacion en la BD genérica de muchos clientes
        //    string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
        //    Conecta2 = this.MNom.CryptoAige("D", Conecta2);
        //    if (Conecta != Conecta2)
        //    {
        //        Comando = "update a_logines " +
        //                     "set activo = '" + Activo + "' " +
        //                  "where login = '" + _mn.login_datos.Login + "'";
        //        Conexion = new SqlConnection(Conecta2);
        //        Conexion.Open();
        //        EstaInst = new SqlCommand(Comando, Conexion);
        //        EstaInst.ExecuteNonQuery();
        //        Conexion.Close();
        //    }

        //    // Si Maier, modificar en TRMASDATOS0020
        //    if (_mn.login_datos.instalacion_datos.IdInstalacion == 112)
        //    {
        //        int _trabid
        //        List<Menus> _listaMenus = new Menus().ListaMenus(_mn, -1, -1);
        //        new Maier().ActualizarTRMASDATOS0020(_mn, -9999, _trabid, _listaMenus);
        //    }
        //}

        public void ActualizarContrasenaDesdeBienvenida(ManagerNomina _mn, string Contrasena, Logines ElLogin)
        {

            if (string.IsNullOrEmpty(Contrasena) == false)
            {
                Contrasena = this.MNom.CryptoAige("E", Contrasena);
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set contrasena = '" + Contrasena + "' " +
                             "where id = '" + ElLogin.Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set contrasena = '" + Contrasena + "'  " +
                          "where login = '" + ElLogin.Login + "'";
                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }
        }

        public void ActualizarMenu(ManagerNomina _mn, int loginid, int menuid)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set menu_id = '" + menuid + "', menurh_id = '" + menuid + "', menuno_id = '" + menuid + "' " +
                             "where id = '" + loginid + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

        }

        public void ActualizarIdioma(ManagerNomina _mn, int Idioma_id, int trab_id)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set idioma_id = '" + Idioma_id + "' " +
                             "where trab_id = '" + trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Borre en la BD genérica de muchos clientes
            //string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            //Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            //if (Conecta != Conecta2)
            //{
            //    Comando = "update a_logines " +
            //              "set idioma_id = '" + Idioma_id + "' " +
            //              "where id = '" + _mn.login_datos.Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            //    Conexion = new SqlConnection(Conecta2);
            //    Conexion.Open();
            //    EstaInst = new SqlCommand(Comando, Conexion);
            //    EstaInst.ExecuteNonQuery();
            //    Conexion.Close();
            //}
        }

        public void DesactivarAccesoAlPortal(ManagerNomina _mn, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set activo = 'N' " +
                             "where trab_id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Borre en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set activo = 'N' " +
                          "where trab_id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

        }

        public string BorrarMaestroLogines(ManagerNomina _mn, int IdTaskLog, string Login)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "a_logines", IdTaskLog);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            int _trabid = new Logines().GetDatosLogin(_mn, IdTaskLog).Trab_id;

            // Borre en la BD propia del cliente
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from a_logines " +
                             "where id = '" + IdTaskLog + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Borre en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "delete from a_logines " +
                          "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                          "login = '" + Login + "'";
                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

            return "";
        }

        public void ActualizarMenuDesdeTrabajadores(ManagerNomina _mn, TrabajadoresCP estet)
        {
            List<Logines> _loslo = this.ListaMaestroLogines(_mn, "");
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            if (_loslo.Find(x => x.Trab_id == estet.Trab_id) != null)
            {
                Comando = "update a_logines " +
                          "set menu_id = '" + estet.Menu_id + "', menurh_id = '" + estet.MenuMovil_id + "', menuno_id = '" + estet.Menu_id + "' " +
                          "where trab_id = '" + estet.Trab_id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
            }
            else
            {
                string _formatocontrasena = ""; string _clave = ""; int _idioma = 1; //
                try
                {
                    _formatocontrasena = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'CLAVEGENERAR' ")[0].Valor;
                }
                catch { _formatocontrasena = "AUTO"; }
                switch (_formatocontrasena)
                {
                    case "DNI":
                        {
                            _clave = estet.Dni;
                            break;
                        }
                    case "AUTO":
                        {
                            _clave = "BERBA";
                            break;
                        }
                    default:
                        {
                            _clave = _formatocontrasena;
                            break;
                        }
                }

                if (_mn.login_datos.instalacion_datos.IdInstalacion == 116) // Ampo Por efecto Euskera
                {
                    _idioma = 3;
                }

                this.CrearMaestroLogines(_mn, estet.Dni, _clave, "S",
                                         estet.Empresa, "", 2, estet.Menu_id, estet.Menu_id, estet.Menu_id,
                                         0, 0, "<=",
                                         "S", estet.Trab_id, 3, _idioma, "");
            }
            Conexion.Close();
        }

        public List<ManagerNomina.CodigoYNombre> DropPerfilesGestion(ManagerNomina _mn)
        {
            List<ManagerNomina.CodigoYNombre> _rdo = new List<ManagerNomina.CodigoYNombre>();

            ManagerNomina.CodigoYNombre _este = new ManagerNomina.CodigoYNombre();
            _este.Id = ManagerNomina.TIPOUSUARIO_ADMIN; _este.Dato = _elM.Traduce(_mn, "Admin"); _rdo.Add(_este);
            _este = new ManagerNomina.CodigoYNombre();
            _este.Id = ManagerNomina.TIPOUSUARIO_PERSONAL; _este.Dato = _elM.Traduce(_mn, "Personal"); _rdo.Add(_este);
            _este = new ManagerNomina.CodigoYNombre();
            _este.Id = ManagerNomina.TIPOUSUARIO_NORMAL; _este.Dato = _elM.Traduce(_mn, "Normal"); _rdo.Add(_este);
            return _rdo;
        }

        public Logines GetDatosLogin(ManagerNomina _mn, int IdLogin)
        {
            string _s = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select id, login, contrasena, instalacion_id,descripcion, " +
                      "menu_id,menurh_id,menuno_id, " +
                      "perfilaccesos_id,perfilgestion_id,activo, trab_id,empresapordefecto_id,idioma_id,externo," +
                      "recibirnotpermisos,forzar_contrasena, fecha_contrasena," +
                      "ultimoacceso,clavesincorrectas,nivelacceso,nivelaccesocondicion," +
                      "instalacionemp_id, instalacioncent_id,instalaciongrup_id " +
                      "from a_logines " +
                      "where id = '" + IdLogin + "' " +
                      "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        this._actual.Identificador = Convert.ToInt32(reader["id"]);
                        this._actual.Login = Convert.ToString(reader["login"]);
                        this._actual.Contrasena = Convert.ToString(reader["contrasena"]);
                        if (string.IsNullOrEmpty(this._actual.Contrasena) == false)
                        {
                            this._actual.Contrasena = this.MNom.CryptoAige("D", this._actual.Contrasena);
                        }
                        this._actual.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);

                        _s = Convert.ToString(reader["fecha_contrasena"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaContrasenaStr = ""; } else { this._actual.FechaContrasena = Convert.ToDateTime(_s); this._actual.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.Activo = Convert.ToString(reader["activo"]);
                        this._actual.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        this._actual.Descripcion = Convert.ToString(reader["descripcion"]);
                        this._actual.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                        this._actual.PerfilAccesosId = Convert.ToInt32(reader["perfilaccesos_id"]);
                        this._actual.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                        switch (this._actual.PerfilGestionId)
                        {
                            case ManagerNomina.TIPOUSUARIO_ADMIN:
                                {
                                    this._actual.PerfilGestionNombre = "ADMIN"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_PERSONAL:
                                {
                                    this._actual.PerfilGestionNombre = "PERSONAL"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_NORMAL:
                                {
                                    this._actual.PerfilGestionNombre = "NORMAL"; break;
                                }
                        }
                        this._actual.MenuId = Convert.ToInt32(reader["menu_id"]);
                        this._actual.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                        this._actual.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                        this._actual.Idioma_id = Convert.ToInt32(reader["idioma_id"]);
                        this._actual.Externo = Convert.ToString(reader["externo"]);

                        _s = Convert.ToString(reader["ultimoacceso"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaUltimoAccesoStr = ""; } else { this._actual.FechaUltimoAcceso = Convert.ToDateTime(_s); this._actual.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                        this._actual.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                        this._actual.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);
                        this._actual.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        this._actual.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        this._actual.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return this._actual;
        }

        public Logines GetDatosLoginPorTrab(ManagerNomina _mn, int IdTrab)
        {
            string _s = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select id, login, contrasena, instalacion_id,descripcion, " +
                      "menu_id,menurh_id,menuno_id, " +
                      "perfilaccesos_id,perfilgestion_id,activo, trab_id,empresapordefecto_id,idioma_id,externo," +
                      "recibirnotpermisos,forzar_contrasena, fecha_contrasena," +
                      "ultimoacceso,clavesincorrectas,nivelacceso,nivelaccesocondicion," +
                      "instalacionemp_id, instalacioncent_id,instalaciongrup_id " +
                      "from a_logines " +
                      "where trab_id = '" + IdTrab + "' " +
                      "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        this._actual.Identificador = Convert.ToInt32(reader["id"]);
                        this._actual.Login = Convert.ToString(reader["login"]);
                        this._actual.Contrasena = Convert.ToString(reader["contrasena"]);
                        if (string.IsNullOrEmpty(this._actual.Contrasena) == false)
                        {
                            this._actual.Contrasena = this.MNom.CryptoAige("D", this._actual.Contrasena);
                        }
                        this._actual.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);

                        _s = Convert.ToString(reader["fecha_contrasena"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaContrasenaStr = ""; } else { this._actual.FechaContrasena = Convert.ToDateTime(_s); this._actual.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.Activo = Convert.ToString(reader["activo"]);
                        this._actual.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        this._actual.Externo = Convert.ToString(reader["externo"]);
                        this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        this._actual.Descripcion = Convert.ToString(reader["descripcion"]);
                        this._actual.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                        this._actual.PerfilAccesosId = Convert.ToInt32(reader["perfilaccesos_id"]);
                        this._actual.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                        switch (this._actual.PerfilGestionId)
                        {
                            case ManagerNomina.TIPOUSUARIO_ADMIN:
                                {
                                    this._actual.PerfilGestionNombre = "ADMIN"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_PERSONAL:
                                {
                                    this._actual.PerfilGestionNombre = "PERSONAL"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_NORMAL:
                                {
                                    this._actual.PerfilGestionNombre = "NORMAL"; break;
                                }
                        }
                        this._actual.MenuId = Convert.ToInt32(reader["menu_id"]);
                        this._actual.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                        this._actual.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                        this._actual.Idioma_id = Convert.ToInt32(reader["idioma_id"]);

                        _s = Convert.ToString(reader["ultimoacceso"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaUltimoAccesoStr = ""; } else { this._actual.FechaUltimoAcceso = Convert.ToDateTime(_s); this._actual.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                        this._actual.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                        this._actual.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);
                        this._actual.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        this._actual.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        this._actual.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return this._actual;
        }

        public Logines GetDatosLogin(ManagerNomina _mn, string Login)
        {
            string _s = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            Comando = "select id, login, contrasena, instalacion_id,descripcion, " +
                      "menu_id,menurh_id,menuno_id, " +
                      "perfilaccesos_id,perfilgestion_id,activo, trab_id,empresapordefecto_id,idioma_id,externo," +
                      "recibirnotpermisos,forzar_contrasena, fecha_contrasena," +
                      "ultimoacceso,clavesincorrectas,nivelacceso,nivelaccesocondicion," +
                      "instalacionemp_id, instalacioncent_id,instalaciongrup_id " +
                      "from a_logines " +
                      "where  instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and login = '" + Login + "'";
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        this._actual.Identificador = Convert.ToInt32(reader["id"]);
                        this._actual.Login = Convert.ToString(reader["login"]);
                        this._actual.Contrasena = Convert.ToString(reader["contrasena"]);
                        if (string.IsNullOrEmpty(this._actual.Contrasena) == false)
                        {
                            this._actual.Contrasena = this.MNom.CryptoAige("D", this._actual.Contrasena);
                        }
                        this._actual.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);
                        this._actual.Externo = Convert.ToString(reader["externo"]);
                        _s = Convert.ToString(reader["fecha_contrasena"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaContrasenaStr = ""; } else { this._actual.FechaContrasena = Convert.ToDateTime(_s); this._actual.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.Activo = Convert.ToString(reader["activo"]);
                        this._actual.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        this._actual.Descripcion = Convert.ToString(reader["descripcion"]);
                        this._actual.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                        this._actual.PerfilAccesosId = Convert.ToInt32(reader["perfilaccesos_id"]);
                        this._actual.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                        switch (this._actual.PerfilGestionId)
                        {
                            case ManagerNomina.TIPOUSUARIO_ADMIN:
                                {
                                    this._actual.PerfilGestionNombre = "ADMIN"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_PERSONAL:
                                {
                                    this._actual.PerfilGestionNombre = "PERSONAL"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_NORMAL:
                                {
                                    this._actual.PerfilGestionNombre = "NORMAL"; break;
                                }
                        }
                        this._actual.MenuId = Convert.ToInt32(reader["menu_id"]);
                        this._actual.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                        this._actual.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                        this._actual.Idioma_id = Convert.ToInt32(reader["idioma_id"]);

                        _s = Convert.ToString(reader["ultimoacceso"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaUltimoAccesoStr = ""; } else { this._actual.FechaUltimoAcceso = Convert.ToDateTime(_s); this._actual.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                        this._actual.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                        this._actual.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);
                        this._actual.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        this._actual.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        this._actual.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return this._actual;
        }

        public List<Logines> ListaMaestroLogines(ManagerNomina _mn, string litwhere)
        {
            string _s = "";

            TrabajadoresAdmin _accesota = new TrabajadoresAdmin();
            List<TrabajadoresAdmin> _lostrab = _accesota.Get_ListaTrabajadores(_mn, " and c_trabajadores.empresa_id > 0 ");

            List<Logines> LosTopes = new List<Logines>();

            string litwheremontado = " where a_logines.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (string.IsNullOrEmpty(litwhere) == false)
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select a_logines.id, " +
                                    "LTRIM(RTRIM(a_logines.login)) login, " +
                                    "a_logines.contrasena, " +
                                    "a_logines.instalacion_id, " +
                                    "a_logines.descripcion, " +
                                    "a_logines.menu_id, " +
                                    "a_logines.menurh_id, " +
                                    "a_logines.menuno_id, " +
                                    "a_logines.perfilaccesos_id, " +
                                    "a_logines.perfilgestion_id, " +
                                    "a_logines.activo, " +
                                    "a_logines.trab_id, " +
                                    "a_logines.empresapordefecto_id, " +
                                    "a_logines.idioma_id, " +
                                    "a_logines.externo, " +
                                    "a_logines.recibirnotpermisos," +
                                    "a_logines.forzar_contrasena," +
                                    "a_logines.fecha_contrasena," +
                                    "a_logines.ultimoacceso," +
                                    "a_logines.clavesincorrectas," +
                                    "a_logines.nivelacceso," +
                                    "a_logines.nivelaccesocondicion," +
                                    "a_logines.instalacionemp_id,a_logines.instalacioncent_id,a_logines.instalaciongrup_id " +
                             "from a_logines " + litwheremontado;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Logines ElTope = new Logines();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Login = Convert.ToString(reader["login"]);

                        if (ElTope.Login == "13939881H")
                        {

                        }

                        ElTope.Contrasena = Convert.ToString(reader["contrasena"]);
                        ElTope.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        ElTope.Descripcion = Convert.ToString(reader["descripcion"]);
                        ElTope.MenuId = Convert.ToInt32(reader["menu_id"]);
                        ElTope.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                        ElTope.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                        ElTope.PerfilAccesosId = Convert.ToInt32(reader["perfilaccesos_id"]);
                        ElTope.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                        ElTope.Activo = Convert.ToString(reader["activo"]);
                        if (string.IsNullOrEmpty(ElTope.Contrasena) == false)
                        {
                            try
                            {
                                ElTope.Contrasena = this.MNom.CryptoAige("D", ElTope.Contrasena);
                            }
                            catch { ElTope.Activo = "N"; ElTope.Contrasena = "1"; }
                        }

                        ElTope.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        ElTope.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                        ElTope.Idioma_id = Convert.ToInt32(reader["idioma_id"]);
                        ElTope.Externo = Convert.ToString(reader["externo"]);
                        ElTope.RecibirNotificacionesComoResponsable = Convert.ToString(reader["recibirnotpermisos"]);
                        ElTope.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);
                        _s = Convert.ToString(reader["fecha_contrasena"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FechaContrasenaStr = ""; } else { ElTope.FechaContrasena = Convert.ToDateTime(_s); ElTope.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }
                        _s = Convert.ToString(reader["ultimoacceso"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FechaUltimoAccesoStr = ""; } else { ElTope.FechaUltimoAcceso = Convert.ToDateTime(_s); ElTope.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }
                        ElTope.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                        ElTope.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                        ElTope.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);

                        ElTope.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        ElTope.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        ElTope.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

                        if (ElTope.Trab_id > 0 && _lostrab.Find(x => x.Id == ElTope.Trab_id) != null)
                        {
                            ElTope.Descripcion = _lostrab.Find(x => x.Id == ElTope.Trab_id).ApellidosYNombre;
                        }
                        LosTopes.Add(ElTope);
                        if (LosTopes.Count == 47)
                        {

                        }
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return LosTopes;
        }

        #region Comprobar login repetido
        public int ComprobarCodigo(ManagerNomina _mn, string Login)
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
                             "and (id = '" + Login + "' or nombre COLLATE Modern_Spanish_CI_AI =  '" + Login + "')";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Login + "'";
            }

            List<Logines> LosTopes = new List<Logines>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_logines.login " +
                      "from a_logines " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string _Codigo = Convert.ToString(reader["login"]);
                        if (Login == _Codigo)
                        {
                            DatosError = 1; //Se repite el codigo
                        }

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }
        public int ComprobarNombre(ManagerNomina _mn, int Codigo, string Nombre, int Identificador)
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
                             "and login COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Codigo + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_logines.codigo, t_pais.nombre " +
                      "from a_logines " + _condicion;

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
        public int ComprobarClave(ManagerNomina _mn, string Login, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite Cod

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_logines.login           =  '" + Login + "' ";
            }
            else
            {
                _condicion = "where instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_logines.login    = '" + Login + "' " +
                             "and a_logines.id       <> " + Identificador;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_logines.id " +
                      "from a_logines " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        //int _CodTitulo = Convert.ToInt32(reader["CodTitul"]);
                        //string _DescTitulo = Convert.ToString(reader["DescTitul"]);

                        //if (CodTitulo == _CodTitulo)
                        //{
                        DatosError = 1; //Se repite el CodTitulo
                        break;
                        //}
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }
        public int ComprobarTrabId(ManagerNomina _mn, int Identificador, int TrabId)
        {
            int DatosError = 0;  // 0=ok  1=se repite Cod

            // Erreka puede repetir trabid (Liquidaciones + Fichar movil)
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 104)
            {
                return 0;
            }

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_logines.trab_id         =  '" + TrabId + "' ";
            }
            else
            {
                _condicion = "where instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and a_logines.trab_id    = '" + TrabId + "' " +
                             "and a_logines.id       <> " + Identificador;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_logines.id " +
                      "from a_logines " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        //int _CodTitulo = Convert.ToInt32(reader["CodTitul"]);
                        //string _DescTitulo = Convert.ToString(reader["DescTitul"]);

                        //if (CodTitulo == _CodTitulo)
                        //{
                        DatosError = 1; //Se repite el CodTitulo
                        break;
                        //}
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return DatosError;
        }
        #endregion

        #region Acceso desde el login de la aplicacion
        public Logines ComprobarAcceso(string Login, string Contrasena, string DesdeDonde, bool DesdeElMovil, bool DesdeNominaUploader, string UsuarioExterno, string desdeAmenabarsolomostrarcalendario)
        {
            string _s = "";
            this._actual = new Logines();
            this._actual.Instalacion = -1;
            if (Login.Contains("=") || Login.Contains("*") || Login.Contains("-") || Login.Contains("/") ||
                Login.Contains("'") || Login.Contains("^") || Login.Contains("%") ||
                Login.Contains("1=1") || Login.Contains("1 = 1"))
            {
                return this._actual;
            }

            string ConectaAnteriores = "";
            string Comando = "";
            string Conecta = "";
            if (DesdeDonde == "INICIO")
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = this.MNom.CryptoAige("D", Conecta);
            }
            else
            {
                Conecta = DesdeDonde;
            }

            // Si viene desde NOMINAUPLOADER (el servicioweb que ha recibido el pdf desde la aplicación de nómina antigua)
            // Este mismo proceso ha de enviar notificacion y correo avisando de que hay una nomina o 10T recien subidos al portal
            // Para eso, necesita usuario y contraseña (usamos la del primer usuario de tipo personal)
            // Recogerá los datos de rutas de documentos y parámetros para enviar notificacion y correo 
            this._actual.LoginNominaUploader = "";
            this._actual.ContrasenaNominaUploader = "";
            if (DesdeNominaUploader)
            {
                Comando = "select top 1 login,contrasena from a_logines " +
                          "where perfilgestion_id = '" + ManagerNomina.TIPOUSUARIO_PERSONAL + "'";
                using (SqlConnection connection = new SqlConnection(Conecta))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            this._actual.LoginNominaUploader = Convert.ToString(reader["login"]);
                            this._actual.ContrasenaNominaUploader = Convert.ToString(reader["contrasena"]);
                            Login = this._actual.LoginNominaUploader;
                            Contrasena = this._actual.ContrasenaNominaUploader;
                        }
                    }
                }
            }
            else
            {
                Contrasena = this.MNom.CryptoAige("E", Contrasena);
            }

            int id;
            if (string.IsNullOrEmpty(UsuarioExterno) == false && int.TryParse(UsuarioExterno, out id))
            {
                ManagerNomina _mnpaginainicio = new ManagerNomina();
                _mnpaginainicio.login_datos = new Logines();
                _mnpaginainicio.login_datos.instalacion_datos = new Instalaciones();
                _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
                _mnpaginainicio.login_datos.instalacion_datos.EmpresaEstad = 0;
                _mnpaginainicio.login_datos.DIGITOS_EMPRESA = "6";
                _mnpaginainicio.login_datos.DIGITOS_TRABAJADOR = "4";

                Instalaciones _estaInstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mnpaginainicio, _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion, "INICIO");
                if (_estaInstalacion != null)
                {
                    _mnpaginainicio.login_datos.instalacion_datos = _estaInstalacion;
                }
                _mnpaginainicio.login_datos.Idioma_id = ManagerNomina.ID_IDIOMA_CASTELLANO;

                List<Logines> _todosL = new Logines().ListaMaestroLogines(_mnpaginainicio, "");
                if (_todosL.Count > 0)
                {
                    Logines _esteL = _todosL.Find(x => x.Trab_id == id);
                    if (_esteL != null)
                    {
                        Login = _esteL.Login;
                        Contrasena = this.MNom.CryptoAige("E", _esteL.Contrasena);
                    }
                }

            }

            //    if (UsuarioExterno == "Pc6gRKSR3nHgUZWIGSZSnw==")  // Personal
            //    {
            //        Comando = "select top 1 login,contrasena from a_logines " +
            //                  "where perfilgestion_id = '" + ManagerNomina.TIPOUSUARIO_PERSONAL + "'";
            //        using (SqlConnection connection = new SqlConnection(Conecta))
            //        {
            //            connection.Open();
            //            SqlCommand select = new SqlCommand(Comando, connection);
            //            SqlDataReader reader = select.ExecuteReader();
            //            if (reader.HasRows)
            //            {
            //                while (reader.Read())
            //                {
            //                    Login = Convert.ToString(reader["login"]);
            //                    Contrasena = Convert.ToString(reader["contrasena"]);
            //                }
            //            }
            //        }
            //    }
            //    else
            //    {
            //        if (UsuarioExterno == "3eHj94xZ8Z4=")  // Usuario
            //        {
            //            Comando = "select top 1 login,contrasena from a_logines " +
            //                      "where login = '" + Login + "' "+
            //                       " and contrasena = '" + this.MNom.CryptoAige("E", Contrasena) +"'";
            //            using (SqlConnection connection = new SqlConnection(Conecta))
            //            {
            //                connection.Open();
            //                SqlCommand select = new SqlCommand(Comando, connection);
            //                SqlDataReader reader = select.ExecuteReader();
            //                if (reader.HasRows)
            //                {
            //                    while (reader.Read())
            //                    {
            //                        Login = Convert.ToString(reader["login"]);
            //                        Contrasena = Convert.ToString(reader["contrasena"]);
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}


            Comando = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'a_logines' AND COLUMN_NAME = 'externo'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _s = Convert.ToString(reader["COLUMN_NAME"]);
                    }
                    reader.Close();
                }
                connection.Close();
                if (string.IsNullOrEmpty(_s))
                {
                    Comando = "alter table a_logines add externo varchar(50)";
                    SqlConnection Conexion = new SqlConnection(Conecta);
                    Conexion.Open();
                    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                    EstaInst.ExecuteNonQuery();
                    Conexion.Close();
                }
            }


            // Recoger connectionstring para ese usuario-contraseña en la primera BD
            Comando = "select a_logines.id,a_logines.login,a_logines.contrasena, a_logines.forzar_contrasena, a_logines.fecha_contrasena," +
                  "a_logines.instalacion_id,a_logines.descripcion,a_logines.menu_id, a_logines.menurh_id, a_logines.menuno_id, a_logines.empresapordefecto_id, " +
                  "a_logines.activo,a_logines.trab_id,a_logines.perfilaccesos_id,a_logines.perfilgestion_id," +
                  "a_logines.idioma_id,a_logines.externo,a_logines.recibirnotpermisos," +
                  "a_logines.forzar_contrasena,a_logines.fecha_contrasena," +
                  "a_logines.ultimoacceso,a_logines.clavesincorrectas,a_logines.nivelacceso,a_logines.nivelaccesocondicion," +
                  "a_logines.instalacionemp_id,a_logines.instalacioncent_id,a_logines.instalaciongrup_id, " +
                  "a_instalaciones.conexion, a_instalaciones.conexionnomina, a_instalaciones.nuevano " +
                  "from a_Logines " +
                  "inner join a_instalaciones on a_instalaciones.id_instalacion = a_logines.instalacion_id " +
                  "where login = '" + Login + "' " +
                  "and contrasena = '" + Contrasena + "' ";
            //+"and activo = 'S'";

            if (desdeAmenabarsolomostrarcalendario == "S")
            {
                Comando += "";
            }
            else
            {
                Comando += "and activo = 'S'";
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
                        this._actual.Identificador = Convert.ToInt32(reader["id"]);
                        this._actual.Login = Convert.ToString(reader["login"]);
                        this._actual.Contrasena = Convert.ToString(reader["contrasena"]);
                        this._actual.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);
                        _s = Convert.ToString(reader["fecha_contrasena"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaContrasenaStr = ""; } else { this._actual.FechaContrasena = Convert.ToDateTime(_s); this._actual.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        if (string.IsNullOrEmpty(this._actual.Contrasena) == false)
                        {
                            this._actual.Contrasena = this.MNom.CryptoAige("D", this._actual.Contrasena);
                        }
                        this._actual.Activo = Convert.ToString(reader["activo"]);
                        this._actual.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        this._actual.Idioma_id = Convert.ToInt32(reader["idioma_id"]);
                        this._actual.Externo = Convert.ToString(reader["externo"]);
                        this._actual.Descripcion = Convert.ToString(reader["descripcion"]);
                        this._actual.MenuId = Convert.ToInt32(reader["menu_id"]);
                        this._actual.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                        this._actual.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                        this._actual.PerfilAccesosId = Convert.ToInt32(reader["perfilAccesos_id"]);
                        this._actual.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                        switch (this._actual.PerfilGestionId)
                        {
                            case ManagerNomina.TIPOUSUARIO_ADMIN:
                                {
                                    this._actual.PerfilGestionNombre = "ADMIN"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_PERSONAL:
                                {
                                    this._actual.PerfilGestionNombre = "PERSONAL"; break;
                                }
                            case ManagerNomina.TIPOUSUARIO_NORMAL:
                                {
                                    this._actual.PerfilGestionNombre = "NORMAL"; break;
                                }
                        }
                        this._actual.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                        this._actual.empresa_actual = this._actual.EmpresaPorDefecto;
                        this._actual.Conexion = Convert.ToString(reader["conexion"]);
                        if (string.IsNullOrEmpty(this._actual.Conexion) == false)
                        {
                            if (this._actual.Descripcion.ToUpper() == "ANTERIORES")
                            {
                                ConectaAnteriores = Conecta = ConfigurationManager.AppSettings["ConnectionAnteriores"].ToString();
                                if (String.IsNullOrEmpty(ConectaAnteriores) == false)
                                {
                                    this._actual.Conexion = this.MNom.CryptoAige("D", ConectaAnteriores);
                                    Conecta = this._actual.Conexion;
                                }
                            }
                            else
                            {
                                this._actual.Conexion = this.MNom.CryptoAige("D", this._actual.Conexion);
                            }
                        }
                        this._actual.ConexionNomina = Convert.ToString(reader["conexionnomina"]);
                        if (string.IsNullOrEmpty(this._actual.ConexionNomina) == false)
                        {
                            this._actual.ConexionNomina = this.MNom.CryptoAige("D", this._actual.ConexionNomina);
                        }

                        _s = Convert.ToString(reader["ultimoacceso"]);
                        if (string.IsNullOrEmpty(_s)) { this._actual.FechaUltimoAccesoStr = ""; } else { this._actual.FechaUltimoAcceso = Convert.ToDateTime(_s); this._actual.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        this._actual.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                        this._actual.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                        this._actual.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);

                        this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                        this._actual.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                        this._actual.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                        this._actual.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                        this._actual.RecibirNotificacionesComoResponsable = Convert.ToString(reader["recibirnotpermisos"]);
                        this._actual.DesdeMovil = DesdeElMovil;
                        this._actual.NuevaNo = Convert.ToString(reader["nuevano"]);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            if (this._actual.Instalacion > 0)
            {
                if (Conecta != this._actual.Conexion)
                {
                    Conecta = this._actual.Conexion;
                    using (SqlConnection connection = new SqlConnection(Conecta))
                    {
                        connection.Open();
                        SqlCommand select = new SqlCommand(Comando, connection);
                        SqlDataReader reader = select.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                this._actual.Identificador = Convert.ToInt32(reader["id"]);
                                this._actual.Login = Convert.ToString(reader["login"]);
                                this._actual.Contrasena = Convert.ToString(reader["contrasena"]);
                                this._actual.ForzarContrasena = Convert.ToString(reader["forzar_contrasena"]);

                                _s = Convert.ToString(reader["fecha_contrasena"]);
                                if (string.IsNullOrEmpty(_s)) { this._actual.FechaContrasenaStr = ""; } else { this._actual.FechaContrasena = Convert.ToDateTime(_s); this._actual.FechaContrasenaStr = Convert.ToDateTime(_s).ToShortDateString(); }

                                if (string.IsNullOrEmpty(this._actual.Contrasena) == false)
                                {
                                    this._actual.Contrasena = this.MNom.CryptoAige("D", this._actual.Contrasena);
                                }
                                this._actual.Activo = Convert.ToString(reader["activo"]);
                                this._actual.Trab_id = Convert.ToInt32(reader["trab_id"]);
                                this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                                this._actual.Idioma_id = Convert.ToInt32(reader["idioma_id"]);
                                this._actual.Externo = Convert.ToString(reader["recibirnotpermisos"]);
                                this._actual.Descripcion = Convert.ToString(reader["descripcion"]);
                                this._actual.MenuId = Convert.ToInt32(reader["menu_id"]);
                                this._actual.MenuRHId = Convert.ToInt32(reader["menurh_id"]);
                                this._actual.MenuNOId = Convert.ToInt32(reader["menuno_id"]);
                                this._actual.PerfilAccesosId = Convert.ToInt32(reader["perfilAccesos_id"]);
                                this._actual.PerfilGestionId = Convert.ToInt32(reader["perfilgestion_id"]);
                                this._actual.EmpresaPorDefecto = Convert.ToInt32(reader["empresapordefecto_id"]);
                                this._actual.empresa_actual = this._actual.EmpresaPorDefecto;
                                this._actual.Conexion = Convert.ToString(reader["conexion"]);
                                if (string.IsNullOrEmpty(this._actual.Conexion) == false)
                                {
                                    this._actual.Conexion = this.MNom.CryptoAige("D", this._actual.Conexion);
                                }
                                this._actual.ConexionNomina = Convert.ToString(reader["conexionnomina"]);
                                if (string.IsNullOrEmpty(this._actual.ConexionNomina) == false)
                                {
                                    this._actual.ConexionNomina = this.MNom.CryptoAige("D", this._actual.ConexionNomina);
                                }

                                _s = Convert.ToString(reader["ultimoacceso"]);
                                if (string.IsNullOrEmpty(_s)) { this._actual.FechaUltimoAccesoStr = ""; } else { this._actual.FechaUltimoAcceso = Convert.ToDateTime(_s); this._actual.FechaUltimoAccesoStr = Convert.ToDateTime(_s).ToShortDateString(); }

                                this._actual.ClavesIncorrectas = Convert.ToInt32(reader["clavesincorrectas"]);
                                this._actual.NivelAcceso = Convert.ToInt32(reader["nivelacceso"]);
                                this._actual.NivelAccesoCondicion = Convert.ToString(reader["nivelaccesocondicion"]);

                                this._actual.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
                                this._actual.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
                                this._actual.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
                                this._actual.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
                                this._actual.RecibirNotificacionesComoResponsable = Convert.ToString(reader["recibirnotpermisos"]);
                                this._actual.DesdeMovil = DesdeElMovil;
                                this._actual.NuevaNo = Convert.ToString(reader["nuevano"]);

                                break;
                            }
                            reader.Close();
                        }
                        else
                        {
                            this._actual.Instalacion = -1;
                        }
                        connection.Close();
                    }
                }
            }

            if (this._actual.Instalacion > 0 && DesdeNominaUploader == false)
            {
                if (this._actual.Instalacion != 134) // No hacer para Amenabar
                {
                    new ManagerNomina().ActualizarTrataiemtoyActivo(this._actual);
                }
                new Actuvers().ActualizarCP(this._actual);
                this.ActualizarUltimoAcceso(this._actual);
                this.CargarManagerPorUsuarioConectado(this._actual.EmpresaPorDefecto);
            }

            string _rdo = new ManagerNomina().ComprobarLLave(this._actual.Instalacion);
            if (string.IsNullOrEmpty(_rdo) == false)
            {
                if (_rdo.Substring(0, 1) == "@" || _rdo.Substring(0, 1) == "!")
                {
                    Logines _sinllave = new Logines();
                    _sinllave.Instalacion = -1;
                    return _sinllave;
                }
            }
            return this._actual;
        }
        #endregion

        #region Sesion Manager por cada usuario conectado
        public void CargarManagerPorUsuarioConectado(int EmpresaPorDefectoDelUsuarioConectado)
        {
            ////////////////////////////////////////////////////////////////////////////////
            // Session manager temporal, para acceder a las siguientes funciones ///////////
            ManagerNomina _mntmp = new ManagerNomina();
            _mntmp.login_datos = this._actual;
            _mntmp.login_datos.maestrocalles = null;
            _mntmp.login_datos.maestrolocalidades = null;
            _mntmp.login_datos.maestroprovincias = null;
            _mntmp.login_datos.maestroincidencias = null;
            _mntmp.login_datos.maestropaises = null;
            _mntmp.login_datos.maestrogrupos = null;
            _mntmp.login_datos.maestrodistintosanos = null;
            _mntmp.login_datos.maestromenus = null;
            _mntmp.login_datos.maestroempresasadmin = null;
            _mntmp.login_datos.maestroempresaslupacp = null;

            Instalaciones _datosinstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mntmp, this._actual.Instalacion, this._actual.Conexion);
            this._actual.instalacion_datos = _datosinstalacion;
            TrabajadoresAdmin _estet01 = new TrabajadoresAdmin().Get_TrabajadorAdmin(_mntmp, this._actual.instalacion_datos, this._actual.Trab_id);
            _mntmp.login_datos.DatosLogin = _estet01;

            this._actual.DIGITOS_TRABAJADOR = "";
            for (int i = 0; i < _datosinstalacion.DigitosTrab; i++)
            {
                this._actual.DIGITOS_TRABAJADOR += "0";
            }

            this._actual.DIGITOS_EMPRESA = "";
            for (int i = 0; i < _datosinstalacion.DigitosEmpr; i++)
            {
                this._actual.DIGITOS_EMPRESA += "0";
            }

            this._actual.ESTAMOSENUNADEMO = "N";
            try
            {
                this._actual.ESTAMOSENUNADEMO = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mntmp, " and nombre = 'ESTAMOSENUNADEMO' ")[0].Valor);
            }
            catch { }

            // Si el usuario tiene datos en  c_trabajadoresresponsables con el campo SoloConsulta = S puede ir a la Gestion de Incidencias solo a Consultar
            this._actual.TIENEPERSONASASUCARGO_SOLOCONSULTA = "N";
            if (this._actual.Trab_id > 0)
            {
                string _literalTrabsASuCargo = new TrabajadoresResponsables().LiteralResponsabilizados(_mntmp, " and c_TrabajadoresResponsables.Cons = 'S' ");
                if (string.IsNullOrEmpty(_literalTrabsASuCargo) == false)
                {
                    this._actual.TIENEPERSONASASUCARGO_SOLOCONSULTA = "S";
                }
            }

            if (this._actual.ESTAMOSENUNADEMO == "S")
            {
                this._actual.TIENEPERSONASASUCARGO_SOLOCONSULTA = "N";
            }

            // Si el usuario tiene datos en  c_trabajadoresresponsables. Incompatible con TIENEPERSONASASUCARGO_SOLOCONSULTA
            this._actual.TIENEPERSONASASUCARGO = "N";
            if (this._actual.Trab_id > 0 && this._actual.TIENEPERSONASASUCARGO_SOLOCONSULTA == "N")
            {

                List<TrabDiv1Nombre> _ListaTrabsASuCargo = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mntmp, "S", "S", "N", this._actual.Trab_id, "N");
                if (_ListaTrabsASuCargo.Count > 0)
                {
                    this._actual.TIENEPERSONASASUCARGO = "S";
                }

            }

            this._actual.PuedeFicharDesdeElMovil = false;
            if (_datosinstalacion.TieneCP == "S")
            {
                TrabajadoresCP _tcp = new TrabajadoresCP().Get_TrabajadorCP(_mntmp, this._actual.Trab_id);
                if (_tcp != null)
                {
                    if (_tcp.FicharMovil == "S")
                    {
                        this._actual.PuedeFicharDesdeElMovil = true;
                    }
                    else
                    {
                        this._actual.PuedeFicharDesdeElMovil = false;
                    }
                }
            }

            // Guardar en a_logines los datos de c_trabajadores
            // y dar valor a ES_GESTOR_DELGRUPO (campo unli_id = 100000 Unidad de Negocio)
            this._actual.ES_GESTOR_DELGRUPO = "N"; this._actual.ES_GESTOR_DEUNASOLAEMPRESA = "N";
            this._actual.ES_DIRECTOR_DELGRUPO = "N"; this._actual.ES_DIRECTOR_DEUNASOLAEMPRESA = "N";
            if (this._actual.Trab_id != -1)
            {
                TrabajadoresAdmin _acceso = new TrabajadoresAdmin();
                TrabajadoresAdmin _estet = _acceso.Get_TrabajadorAdmin(_mntmp, this._actual.instalacion_datos, this._actual.Trab_id);
                if (_estet != null)
                {
                    this._actual.DatosLogin = _estet;
                    if (this._actual.DatosLogin.EsUsuarioGestor == "S") // Trabal
                    {
                        this._actual.ES_GESTOR_DEUNASOLAEMPRESA = "S";
                    }
                    else
                    {
                        if (_estet.EsDirectorDeUnaSolaEmpresa == "S") // Carrascosa
                        {
                            this._actual.ES_DIRECTOR_DEUNASOLAEMPRESA = "S";
                        }
                        else
                        {
                            if (_estet.EsUsuarioDirector == "S") // Eugenio
                            {
                                this._actual.ES_DIRECTOR_DELGRUPO = "S";
                            }
                            //else
                            //{
                            //    List<ParametrosGenericos> _estos = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mntmp, " and nombre = 'COMO_PERSONAL' ");
                            //    if (_estos.Count > 0)
                            //    {
                            //        if (_estos[0].Valor.Contains(this._actual.Trab_id.ToString()))
                            //        {
                            //            this._actual.ES_DIRECTOR_DELGRUPO = "S";
                            //        }
                            //    }
                            //}
                        }
                    }
                }
                else
                {
                    this._actual.DatosLogin = new TrabajadoresAdmin();
                    this._actual.DatosLogin.Id = this._actual.Identificador;
                }
            }
            else
            {
                this._actual.DatosLogin = new TrabajadoresAdmin();
                this._actual.DatosLogin.Id = this._actual.Identificador;
            }

            // Si no es Personal, poner como empresa actual la del propio codigo de trabajador,
            // en vez de la que había en a_logines de empresa por defecto
            if (this._actual.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL &&
                this._actual.PerfilGestionId != ManagerNomina.TIPOUSUARIO_FABRICADO_RESPONSABLE) // Y no es Fabricación Prest
            {
                this._actual.empresa_actual = EmpresaPorDefectoDelUsuarioConectado;
            }

            // Guardar Idiomas con los que puede trabajar el Login
            this._actual.idiomasdellogin = new Idiomas().GetIdiomas(_mntmp, "INICIO",
                                                                this._actual.instalacion_datos.Conexion,
                                                                this._actual.instalacion_datos.IdInstalacion);
            // Guardar Empresas con las que puede trabajar el Login
            this._actual.empresasdellogin = new LoginesEmpresas().ListaMaestroLoginesEmpresas(_mntmp,
                                                                               this._actual.instalacion_datos.Conexion,
                                                                               this._actual.Instalacion,
                                                                               this._actual.Trab_id,
                                                                               this._actual.PerfilGestionId);
            // Guardar Menus para el Login
            this._actual.maestromenus = new Menus().ListaMenus(_mntmp, -1, -1, "N", "");

            // Guardar en a_logines los datos de a_perfilesprograma
            List<PerfilesPrograma> _estospp = new PerfilesPrograma().ListaMaestroPerfilesPrograma(
                                                                          this._actual.instalacion_datos.Conexion,
                                                                          this._actual.Instalacion,
                                                                          " and a_perfilesprograma.perfilaccesos_id = '" + this._actual.PerfilAccesosId + "'");
            if (_estospp != null)
            {
                this._actual.PerfilProgramas = _estospp;
            }
            else
            {
                this._actual.PerfilProgramas = null;
            }

            // PARA FICHAR TARJETA DIMARA -- QUE EL LOGIN NO CARGUE TODAS ESTAS LISTAS
            if (this._actual.DesdeMovil == false)
            {
                // Guardar Horarios para el Login

                // Guardar EmpresasAdmin para el Login
                this._actual.maestroempresasadmin = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mntmp, "");

                // Guardar EmpresasLupaCP para el Login
                this._actual.maestroempresaslupacp = new EmpresasCP().ListaEmpresas(_mntmp);


                // Guardar Paises para el Login
                this._actual.maestropaises = new Paises().ListaMaestroPais(_mntmp, "");

                // Guardar Incidencias para el Login
                this._actual.maestroincidencias = new Incidencias().Get_ListaIncidencias(_mntmp, -1, -1);

                // Guardar Provincias para el Login
                this._actual.maestroprovincias = new Provincias().ListaProvincias(_mntmp);

                // Guardar Calles para el Login
                this._actual.maestrocalles = new Calles().ListaMaestroCalles(_mntmp);

                // Guardar Localidades para el Login
                this._actual.maestrolocalidades = new Localidades().ListaPoblacionesSoloEstas(_mntmp);
            }

            // Betico. Si en CP el usuario es de las empresas 001004,5,6,7,8,9 en Nómina están 
            // no solo en otra BD, sino que tambien bajo la empresa 001001 pero en centros 4,5,6,7,8 y 9.
            this._actual.DatosLogin.BuscarEnNominaComo = "";
            if (this._actual.instalacion_datos.IdInstalacion == 132)
            {
                if (this._actual.DatosLogin.CodEmpresa == "001002" || this._actual.DatosLogin.CodEmpresa == "001004" ||
                    this._actual.DatosLogin.CodEmpresa == "001005" || this._actual.DatosLogin.CodEmpresa == "001006" ||
                    this._actual.DatosLogin.CodEmpresa == "001007" || this._actual.DatosLogin.CodEmpresa == "001008" ||
                    this._actual.DatosLogin.CodEmpresa == "001009")
                {
                    this._actual.DatosLogin.BuscarEnNominaComo = "001001";
                }
                else
                {
                    this._actual.DatosLogin.BuscarEnNominaComo = this._actual.DatosLogin.CodEmpresa;
                }
            }
            else
            {
                this._actual.DatosLogin.BuscarEnNominaComo = this._actual.DatosLogin.CodEmpresa;
            }

        }
        #endregion

        #region Gestion Drops Consultas Portal segun perfil de entrada

        // Si el login conectado es Personal, 
        // rellena el Drop con todas las empresas
        public List<ManagerNomina.CodigoYNombre> GestionLogin_DropEmpresas(ManagerNomina _mn)
        {
            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();
            // 1=Admin 2=Personal 3= Responsable/Mando 4= Normal
            if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL)
            {
                return _drops;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select distinct c_empresas.id,c_empresas.empresa+' - '+ isnull(c_empresas.razonsocial,'') dato " +
                             "from c_trabajadores " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Dato = Convert.ToString(reader["dato"]);
                        _drops.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            if (_drops != null)
            {
                if (_drops.Count > 1)
                {
                    ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                    ElTope.Id = -1;
                    ElTope.Dato = _elM.Traduce(_mn, "Elija");
                    _drops.Add(ElTope);
                }
            }
            _drops = _drops.OrderBy(x => x.Id).ToList();
            return _drops;
        }

        // Si el login conectado es Personal, rellena el Drop con todas los grupos
        // Si el login conectado tiene grupos a su cargo, rellena el Drop con estas
        public List<ManagerNomina.CodigoYNombre> GestionLogin_DropGrupos(ManagerNomina _mn, string litwhere)
        {
            string Comando = "";
            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();
            // 1=Admin 2=Personal 3= Responsable/Mando 4= Normal            if (_mn.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_ADMIN ||
            if (_mn.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_NORMAL)
            {
                return _drops;
            }

            // Si es Personal cargará todas los grupos
            if (_mn.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_PERSONAL)
            {
                Comando = "select distinct c_grupos.id,c_grupos.codigo + ' - ' + isnull(c_grupos.nombre,'') dato " +
                          "from c_grupos " +
                          "inner join c_trabajadores on c_trabajadores.div1_id = c_grupos.id " +
                          "where c_grupos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_grupos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_grupos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_grupos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                // Si el login conectado tiene grupos a su cargo, las incluirá en el drop
                Comando = "select distinct c_grupos.id,c_grupos.codigo + ' - ' + isnull(c_grupos.nombre,'') dato " +
                          "from c_grupos " +
                          "inner join c_trabajadores on c_trabajadores.div1_id = c_grupos.id " +
                                                   "and c_trabajadores.id = '" + _mn.login_datos.Trab_id + "' " +
                          "inner join c_trabajadoresmandos on c_trabajadoresmandos.mand_id = c_trabajadores.id " +
                          "where c_grupos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_grupos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_grupos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_grupos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            if (!string.IsNullOrEmpty(litwhere))
            {
                Comando += " " + litwhere;
            }


            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Dato = Convert.ToString(reader["dato"]);
                        _drops.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            if (_drops != null)
            {
                if (_drops.Count > 1)
                {
                    ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                    ElTope.Id = -1;
                    ElTope.Dato = _elM.Traduce(_mn, "Elija");
                    _drops.Add(ElTope);
                }
            }
            _drops = _drops.OrderBy(x => x.Id).ToList();
            return _drops;
        }

        // Cargar una lista de mandos
        public List<ManagerNomina.CodigoYNombre> GestionLogin_DropMandos(ManagerNomina _mn, int PerfilID, int DeEstaDivId)
        {
            string Comando = "";

            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();

            // Si DeEstaDivId viene con un id, mete en el drop 
            // los jefes-mandos a cargo de esta division
            if (DeEstaDivId > 0)
            {
                Comando = "select c_trabajadores.id ,c_empresas.empresa+c_trabajadores.codigo+' - '+isnull(apellido1,'')+' '+isnull(apellido2,'')+', '+isnull(nombre,'') dato " +
                          "from c_trabajadores " +
                          "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                          "where c_trabajadores.id in  " +
                                "(select c_trabajadoresmandos.mand_id " +
                                "from c_trabajadoresmandos " +
                                "where c_trabajadoresmandos.instalacion_id = c_trabajadores.instalacion_id " +
                                  "and c_trabajadoresmandos.mand_id = c_trabajadores.id " +
                                  "and c_trabajadoresmandos.div1_id = '" + DeEstaDivId + "' " +
                                  "and c_trabajadoresmandos.instalacion_id = c_trabajadores.instalacion_id " +
                                  "and c_trabajadoresmandos.instalacionemp_id = c_trabajadores.instalacionemp_id " +
                                  "and c_trabajadoresmandos.instalacioncent_id = c_trabajadores.instalacioncent_id " +
                                  "and c_trabajadoresmandos.instalaciongrup_id = c_trabajadores.instalaciongrup_id ) " +
                          "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                // Si DeEstaDivId viene vacio, cargará todas los trabajadores 
                // que son mandos de cualquier division
                Comando = "select distinct mand_id id,c_empresas.empresa+c_trabajadores.codigo+' - '+isnull(apellido1,'')+' '+isnull(apellido2,'')+', '+isnull(nombre,'') dato " +
                          "from c_trabajadoresmandos " +
                          "inner join c_trabajadores on c_trabajadores.id = c_trabajadoresmandos.mand_id " +
                          "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                          "where c_trabajadoresmandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_trabajadoresmandos.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_trabajadoresmandos.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_trabajadoresmandos.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Dato = Convert.ToString(reader["dato"]);
                        _drops.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            if (_drops != null && DeEstaDivId == -1)
            {
                ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                ElTope.Id = -1;
                ElTope.Dato = _elM.Traduce(_mn, "Elija");
                _drops.Add(ElTope);
            }
            _drops = _drops.OrderBy(x => x.Id).ToList();
            return _drops;
        }

        // Cargar una lista de responsables
        public List<ManagerNomina.CodigoYNombre> GestionLogin_DropResponsables(ManagerNomina _mn, int PerfilID, int DeEsteTrabId)
        {
            string Comando = "";

            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();

            // Si DeEsteTrabId viene con un id, mete en el drop 
            // sus jefes-responsables
            if (DeEsteTrabId > 0)
            {
                Comando = "select c_trabajadores.id ,c_empresas.empresa+c_trabajadores.codigo+' - '+isnull(apellido1,'')+' '+isnull(apellido2,'')+', '+isnull(nombre,'') dato " +
                          "from c_trabajadores " +
                          "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                          "where c_trabajadores.id in  " +
                                "(select c_trabajadoresresponsables.resp_id " +
                                "from c_trabajadoresresponsables " +
                                "where c_trabajadoresresponsables.instalacion_id = c_trabajadores.instalacion_id " +
                                  "and c_trabajadoresresponsables.resp_id = c_trabajadores.id " +
                                  "and c_trabajadoresresponsables.trab_id = '" + DeEsteTrabId + "' " +
                                  "and c_trabajadoresresponsables.instalacion_id = c_trabajadores.instalacion_id " +
                                  "and c_trabajadoresresponsables.instalacionemp_id = c_trabajadores.instalacionemp_id " +
                                  "and c_trabajadoresresponsables.instalacioncent_id = c_trabajadores.instalacioncent_id " +
                                  "and c_trabajadoresresponsables.instalaciongrup_id = c_trabajadores.instalaciongrup_id ) " +
                          "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                // Si DeEsteTrabId viene vacio, cargará todas los trabajadores 
                // que son responsables de un grupo de gente
                Comando = "select trab_id id,c_empresas.empresa+c_trabajadores.codigo+' - '+isnull(apellido1,'')+' '+isnull(apellido2,'')+', '+isnull(nombre,'') dato " +
                          "from c_trabajadoresresponsables " +
                          "inner join c_trabajadores on c_trabajadores.id = c_trabajadoresresponsables.trab_id " +
                          "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                          "where c_trabajadoresresponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and c_trabajadoresresponsables.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and c_trabajadoresresponsables.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and c_trabajadoresresponsables.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Dato = Convert.ToString(reader["dato"]);
                        _drops.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            if (_drops != null && DeEsteTrabId == -1)
            {
                ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                ElTope.Id = -1;
                ElTope.Dato = _elM.Traduce(_mn, "Elija");
                _drops.Add(ElTope);
            }
            _drops = _drops.OrderBy(x => x.Id).ToList();
            return _drops;
        }

        // Cargar una lista conjunta de responsables y mandos de un trabajador
        public List<ManagerNomina.CodigoYNombre> CargaResponsablesYMandosDeUnTrabajador(ManagerNomina _mn, int DeEsteTrabId)
        {
            string Comando = ""; string _litwheremandos = ""; string _litwhereresponsables = "";
            if (DeEsteTrabId > 0)
            {
                _litwheremandos = "and c_trabajadoresmandos.div1_id = (select div1_id from c_trabajadores where id = '" + DeEsteTrabId + "') ";
                _litwhereresponsables = "and c_trabajadoresresponsables.trab_id = '" + DeEsteTrabId + "'";
            }

            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();
            Comando = "select c_trabajadoresmandos.mand_id id,c_empresas.empresa + c_trabajadores.codigo + ' - ' + isnull(apellido1, '') + ' ' + isnull(apellido2, '') + ', ' + isnull(nombre, '') dato " +
                      "from c_trabajadoresmandos " +
                      "inner join c_trabajadores on c_Trabajadores.id = c_TrabajadoresMandos.mand_id " +
                      "inner join c_empresas on c_empresas.id = c_Trabajadores.empresa_id " +
                      "where c_trabajadoresmandos.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " + _litwheremandos + " " +
                      "union " +
                      "select c_trabajadoresresponsables.resp_id id,c_empresas.empresa + c_trabajadores.codigo + ' - ' + isnull(apellido1, '') + ' ' + isnull(apellido2, '') + ', ' + isnull(nombre, '') dato " +
                      "from c_trabajadoresresponsables " +
                      "inner join c_trabajadores on c_Trabajadores.id = c_trabajadoresresponsables.resp_id " +
                      "inner join c_empresas on c_empresas.id = c_Trabajadores.empresa_id " +
                      "where c_trabajadoresresponsables.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " + _litwhereresponsables;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Dato = Convert.ToString(reader["dato"]);
                        _drops.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _drops;
        }


        // Cargar una lista de usuarios del tipo 'Personal'
        public List<ManagerNomina.CodigoYNombre> GestionLogin_TipoPersonal(ManagerNomina _mn)
        {
            List<ManagerNomina.CodigoYNombre> _drops = new List<ManagerNomina.CodigoYNombre>();
            //////string Comando = "";
            //////Comando = "select a_logines.trab_id ,'DPTO.PERSONAL' dato " +
            //////          "from a_logines " +
            //////          "where a_logines.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
            //////          "and a_logines.perfilgestion_id = '" + ManagerNomina.TIPOUSUARIO_PERSONAL + "' " +
            //////          "and a_logines.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
            //////          "and a_logines.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
            //////          "and a_logines.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            //////string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            //////using (SqlConnection connection = new SqlConnection(Conecta))
            //////{
            //////    connection.Open();
            //////    SqlCommand select = new SqlCommand(Comando, connection);
            //////    SqlDataReader reader = select.ExecuteReader();
            //////    if (reader.HasRows)
            //////    {
            //////        while (reader.Read())
            //////        {
            //////            ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
            //////            ElTope.Id = Convert.ToInt32(reader["trab_id"]);
            //////            ElTope.Dato = Convert.ToString(reader["dato"]);
            //////            if (ElTope.Id > 0)
            //////            {
            //////                _drops.Add(ElTope); // Metemos el trab_id asociado a ese login
            //////            }
            //////        }

            //////        reader.Close();
            //////    }
            //////    connection.Close();
            //////}

            // Añadir el email de correo_avisos que esta en a_instalaciones
            if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.CorreoAvisos) == false)
            {
                ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                ElTope.Id = 999990;
                ElTope.Dato = _mn.login_datos.instalacion_datos.CorreoAvisos;
                _drops.Add(ElTope);
            }
            else
            {
                // Añadir tambien los 2 emails de logines de personal que estan en a_instalaciones
                if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.CorreoDptoPers1) == false)
                {
                    ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                    ElTope.Id = 999991;
                    ElTope.Dato = _mn.login_datos.instalacion_datos.CorreoDptoPers1;
                    _drops.Add(ElTope);
                }
                if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.CorreoDptoPers2) == false)
                {
                    ManagerNomina.CodigoYNombre ElTope = new ManagerNomina.CodigoYNombre();
                    ElTope.Id = 999992;
                    ElTope.Dato = _mn.login_datos.instalacion_datos.CorreoDptoPers2;
                    _drops.Add(ElTope);
                }
            }
            _drops = _drops.OrderBy(x => x.Id).ToList();
            return _drops;
        }
        public List<ManagerNomina.CodigoYNombre> GestionLogin_TrabajadoresResultadosDrops(List<TrabajadoresAdmin> Estos,
                                                                                          int IdEmpresa, int IdGrupo,
                                                                                          int IdTrabajadorMando,
                                                                                          int IdTrabajadorResponsable)
        {
            List<ManagerNomina.CodigoYNombre> _rdo = new List<ManagerNomina.CodigoYNombre>();
            foreach (TrabajadoresAdmin _este in Estos)
            {
                if (IdEmpresa != -1)
                {
                    if (_este.Empresa != IdEmpresa)
                    {
                        continue;
                    }
                }
                if (IdGrupo != -1)
                {
                    if (_este.Div1Id != IdGrupo)
                    {
                        continue;
                    }
                }
                if (IdTrabajadorMando != -1)
                {
                    if (_este.Id != IdTrabajadorMando)
                    {
                        continue;
                    }
                }
                if (IdTrabajadorResponsable != -1)
                {
                    if (_este.Id != IdTrabajadorResponsable)
                    {
                        continue;
                    }
                }

                ManagerNomina.CodigoYNombre _ainsertar = new ManagerNomina.CodigoYNombre();
                _ainsertar.Id = _este.Id;
                _ainsertar.Dato = _este.CodEmpresa + _este.Codigo + " - " +
                                  _este.Apellido1 + " " + _este.Apellido2 + ", " + _este.Nombre;

                _rdo.Add(_ainsertar);
            }
            return _rdo;
        }
        #endregion

        #region Contraseña


        public int ComprobarContrasenaInicial(ManagerNomina _mn, string ContrasenaInicial, int IdTrab)
        {
            int DatosError = 1;  // 0=ok  1=la contraseña no coincide

            if (string.IsNullOrEmpty(ContrasenaInicial) == false)
            {
                ContrasenaInicial = this.MNom.CryptoAige("E", ContrasenaInicial);
            }

            List<Logines> LosTopes = new List<Logines>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_logines.contrasena " +
                      "from a_logines " +
                      "where a_logines.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      "and a_logines.contrasena = '" + ContrasenaInicial + "' " +
                      "and a_logines.trab_id = '" + IdTrab + "'" +
                      "and a_logines.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and a_logines.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and a_logines.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 0; //La contraseña coincide
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }

        public bool ComprobarContrasena(ManagerNomina _mn, string Contrasena)
        {
            #region REQUISITOS DE CONTRASENA
            var ck_carac = false;
            var ck_num = false;
            var ck_minus = false;
            var ck_mayus = false;
            var ck_minus_mayus = false;

            if (_mn.login_datos.instalacion_datos.PasswCaracteresEspeciales == "S") ck_carac = true;
            if (_mn.login_datos.instalacion_datos.PasswNumeros == "S") ck_num = true;
            if (_mn.login_datos.instalacion_datos.PasswMayusculas == "S") ck_mayus = true;
            if (_mn.login_datos.instalacion_datos.PasswMinusculas == "S") ck_minus = true;
            if (_mn.login_datos.instalacion_datos.PasswMayYMin == "S") ck_minus_mayus = true;
            var long_min = _mn.login_datos.instalacion_datos.PasswLongitudMinima;
            var long_max = _mn.login_datos.instalacion_datos.PasswLongitudMaxima;

            #endregion

            #region COMPROBAMOS REQUISITOS

            var carac_val = true;
            var num_val = true;
            var minus_val = true;
            var mayus_val = true;
            var minus_mayus_val = true;

            //si la contraseña tiene el tamaño adecuado
            if (Contrasena.Length >= long_min && Contrasena.Length <= long_max)
            {

                #region si tiene el requisito de CARACTERES ESPECIALES
                if (ck_carac == true)
                {

                    carac_val = false;
                    string caracteres = "!#$%&()*+,-./:;<=>?@[]^_{|}~";

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (caracteres.IndexOf(Contrasena[i], 0) != -1)
                        {
                            carac_val = true;
                        }
                    }
                }
                #endregion

                #region si tiene el requisito de NUMEROS
                if (ck_num == true)
                {

                    num_val = false;
                    string numeros = "0123456789";

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (numeros.IndexOf(Contrasena[i], 0) != -1)
                        {
                            num_val = true;
                        }
                    }
                }
                #endregion

                # region si tiene el requisito de MINUSCULAS
                if (ck_minus == true)
                {

                    minus_val = false;
                    string minus = "abcdefghyjklmnñopqrstuvwxyz";

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (minus.IndexOf(Contrasena[i], 0) != -1)
                        {
                            minus_val = true;
                        }
                    }
                }
                #endregion

                #region si tiene el requisito de MAYUSCULAS
                if (ck_mayus == true)
                {

                    mayus_val = false;
                    string mayus = "ABCDEFGHYJKLMNÑOPQRSTUVWXYZ";

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (mayus.IndexOf(Contrasena[i], 0) != -1)
                        {
                            mayus_val = true;
                        }
                    }
                }
                #endregion

                # region si tiene el requisito de MAYUSCULAS y MINUSCULAS
                if (ck_minus_mayus == true)
                {

                    minus_mayus_val = false;
                    minus_val = false;
                    mayus_val = false;

                    string mayus = "ABCDEFGHYJKLMNÑOPQRSTUVWXYZ";
                    string minus = "abcdefghyjklmnñopqrstuvwxyz";

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (minus.IndexOf(Contrasena[i], 0) != -1)
                        {
                            minus_val = true;
                        }
                    }

                    for (int i = 0; i < Contrasena.Length; i++)
                    {
                        if (mayus.IndexOf(Contrasena[i], 0) != -1)
                        {
                            mayus_val = true;
                        }
                    }
                    if (mayus_val == true && minus_val == true)
                    {
                        minus_mayus_val = true;
                    }
                }
                #endregion

                # region si los requisitos se cumplen
                if (carac_val == true && num_val == true && minus_val == true && mayus_val == true && minus_mayus_val == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                #endregion

            }
            else
            {
                return false;
            }
            #endregion
        }

        public List<string> RequisitosPassword(ManagerNomina _mn)
        {

            List<string> requisitos = new List<string>();


            if (_mn.login_datos.instalacion_datos.PasswSegura == "S")
            {
                string pass_segura = "S";
                requisitos.Add(pass_segura);
            }
            else
            {
                string pass_segura = "N";
                requisitos.Add(pass_segura);
                return requisitos;
            }


            if (_mn.login_datos.instalacion_datos.PasswCaracteresEspeciales == "S")
            {
                string ck_carac = new Traduccion().Traduce(_mn, "Debe tener al menos un caracter especial (!#$%&()*+,-./:;<=>?@[]^_{|}~)");
                requisitos.Add(ck_carac);
            }
            if (_mn.login_datos.instalacion_datos.PasswNumeros == "S")
            {
                string ck_num = new Traduccion().Traduce(_mn, "Debe tener al menos un número");
                requisitos.Add(ck_num);
            }
            if (_mn.login_datos.instalacion_datos.PasswMayYMin == "S")
            {
                string ck_minus_mayus = new Traduccion().Traduce(_mn, "Debe tener al menos un letra mayúscula y una letra minúscula");
                requisitos.Add(ck_minus_mayus);
            }
            else
            {
                if (_mn.login_datos.instalacion_datos.PasswMayusculas == "S")
                {
                    string ck_mayus = new Traduccion().Traduce(_mn, "Debe tener al menos un letra mayúscula");
                    requisitos.Add(ck_mayus);
                }
                if (_mn.login_datos.instalacion_datos.PasswMinusculas == "S")
                {
                    string ck_minus = new Traduccion().Traduce(_mn, "Debe tener al menos un letra minúscula");
                    requisitos.Add(ck_minus);
                }
            }

            if (_mn.login_datos.instalacion_datos.PasswLongitudMinima != 0)
            {
                string long_minus = new Traduccion().Traduce(_mn, "Debe tener como mínimo " + _mn.login_datos.instalacion_datos.PasswLongitudMinima + " carácteres");
                requisitos.Add(long_minus);
            }

            if (_mn.login_datos.instalacion_datos.PasswLongitudMaxima != 0)
            {
                string long_mayus = new Traduccion().Traduce(_mn, "Debe tener como máximo " + _mn.login_datos.instalacion_datos.PasswLongitudMaxima + " carácteres");
                requisitos.Add(long_mayus);
            }

            return requisitos;
        }

        public void ActualizarUltimoAcceso(Logines estelogin)
        {
            string Conecta = estelogin.Conexion;
            string Comando = "update a_logines " +
                             "set ultimoacceso = '" + DateTime.Now.ToString("dd/MM/yyyy H:mm:ss ") + "' " +
                             //"set ultimoacceso = '" + DateTime.Now + "' " +
                             "where id = '" + estelogin.Identificador + "' and instalacion_id = '" + estelogin.Instalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set ultimoacceso = '" + DateTime.Now + "' " +
                          "where login = '" + estelogin.Identificador + "'";
                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }
        }

        public void ActualizarMenu(ManagerNomina _mn, Logines estelogin, int menuid, int idiomaenportal)
        {
            string _litidioma = "";
            if (idiomaenportal > 0)
            {
                _litidioma = ", idioma_id = '" + idiomaenportal + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set menu_id = '" + menuid + "',  " +
                                 "menurh_id = '" + menuid + "', " +
                                 "menuno_id = '" + menuid + "' " +
                                 _litidioma + " " +
                             "where id = '" + estelogin.Identificador + "' and instalacion_id = '" + estelogin.Instalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set menu_id = '" + menuid + "',  " +
                              "menurh_id = '" + menuid + "', " +
                              "menuno_id = '" + menuid + "' " +
                              _litidioma + " " +
                          "where id = '" + estelogin.Identificador + "' and instalacion_id = '" + estelogin.Instalacion + "'";
                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

        }

        public void ActualizarLoginComoParaAmenabar(ManagerNomina _mn, Logines estelogin, int menuid, int idiomaenportal, int trabid)
        {
            string _litidioma = "";
            if (idiomaenportal > 0)
            {
                _litidioma = ", idioma_id = '" + idiomaenportal + "' ";
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update a_logines " +
                             "set trab_id = " + trabid + ", " +
                                 "menu_id = '" + menuid + "',  " +
                                 "menurh_id = '" + menuid + "', " +
                                 "menuno_id = '" + menuid + "' " +
                                 _litidioma + " " +
                             "where id = '" + estelogin.Identificador + "' and instalacion_id = '" + estelogin.Instalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            // Modificacion en la BD genérica de muchos clientes
            string Conecta2 = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            Conecta2 = this.MNom.CryptoAige("D", Conecta2);
            if (Conecta != Conecta2)
            {
                Comando = "update a_logines " +
                          "set menu_id = '" + menuid + "',  " +
                              "menurh_id = '" + menuid + "', " +
                              "menuno_id = '" + menuid + "' " +
                              _litidioma + " " +
                          "where id = '" + estelogin.Identificador + "' and instalacion_id = '" + estelogin.Instalacion + "'";
                Conexion = new SqlConnection(Conecta2);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

        }
        #endregion

        public void EmailBienvenida(ManagerNomina _mn, Logines estelogin, TrabajadoresAdmin estetrab)
        {
        }

        #region Erreka
        public string CrearLoginesErreka_DesdeDefaultMovil(string desdedonde, string trabliquidaciones, int menuliquidaciones, int idiomaenportal)
        {
            string _portalantiguo = System.Configuration.ConfigurationManager.AppSettings["ConexionPortalAntiguo"].ToString();
            _portalantiguo = new ManagerNomina().CryptoAige("D", _portalantiguo);
            string _nuevosliga = System.Configuration.ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            _nuevosliga = new ManagerNomina().CryptoAige("D", _nuevosliga);
            _nuevosliga = _nuevosliga.Replace("SligaMatzInicial", "SligaMatz");

            ManagerNomina _mn = new ManagerNomina();
            _mn.login_datos = new Logines();
            _mn.login_datos.instalacion_datos = new Instalaciones();
            _mn.login_datos.instalacion_datos.IdInstalacion = 104;
            _mn.login_datos.instalacion_datos.Conexion = _nuevosliga;
            _mn.login_datos.instalacion_datos.EmpresaEstad = 0;
            _mn.login_datos.instalacion_datos.CentroEstad = 0;
            _mn.login_datos.instalacion_datos.GrupoEstad = 0;
            _mn.login_datos.instalacion_datos.TieneCP = "S";

            List<AdmininistradoresLiquidaciones> _admliq = new List<AdmininistradoresLiquidaciones>();
            List<DatosPuedenFicharPorElMovil> _pormovilsi = new List<DatosPuedenFicharPorElMovil>();
            List<DatosPortalAntiguo> _loginesantiguo = new List<DatosPortalAntiguo>();
            List<DatosPortalAntiguo> _loginesactuales = new List<DatosPortalAntiguo>();

            string Comando = "";
            string Conecta = "";

            // Leer todos los que tengan la marca de 'Pueden Fichar en el Movil'
            Conecta = _nuevosliga;
            Comando = "select empr_id, trab_id, empresa, codigo " +
                      "from p_trabajadores " +
                      "inner join c_empresas on c_empresas.id = p_trabajadores.empr_id " +
                      "inner join c_trabajadores on c_trabajadores.id = p_trabajadores.trab_id ";
            if (desdedonde == "MOVIL")
            {
                Comando = Comando + " where ficharmovil = 'S' ";
            }
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosPuedenFicharPorElMovil _este = new DatosPuedenFicharPorElMovil();
                        _este.EmprId = Convert.ToInt32(reader["empr_id"]);
                        _este.TrabId = Convert.ToInt32(reader["trab_id"]);
                        _este.EmprCod = Convert.ToString(reader["empresa"]);
                        _este.TrabCod = Convert.ToString(reader["codigo"]);
                        _este.EmprTrab = _este.EmprCod + "|" + _este.TrabCod;
                        _pormovilsi.Add(_este);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            // Leer todo t_usuario del Portal Antiguo
            Conecta = _portalantiguo;
            Comando = "select login, pass, id_erp from t_usuario where id_tipo in (4,8)";
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosPortalAntiguo _este = new DatosPortalAntiguo();
                        _este.Login = Convert.ToString(reader["login"]);
                        _este.Pass = Convert.ToString(reader["pass"]);
                        _este.IdErp = Convert.ToString(reader["id_erp"]);
                        _este.IdErp = _este.IdErp.Replace("001012", "001002");
                        if (_este.IdErp == "001002|1135")
                        {

                        }
                        try
                        {
                            _este.Pass = new ManagerNomina().CryptoAige("D", _este.Pass);
                        }
                        catch { }
                        _loginesantiguo.Add(_este);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            // Leer todos los logines de la Aplicacion
            Conecta = _nuevosliga;
            Comando = "select login, contrasena, trab_id from a_logines ";
            this._actual = new Logines();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosPortalAntiguo _este = new DatosPortalAntiguo();
                        _este.Login = Convert.ToString(reader["login"]);
                        _este.Pass = Convert.ToString(reader["contrasena"]);
                        _este.IdErp = Convert.ToString(reader["trab_id"]);
                        _loginesactuales.Add(_este);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            if (desdedonde == "MOVIL")
            {
                // Recorrer los que puedan fichar en el móvil y dar del alta en a_logines 
                foreach (DatosPuedenFicharPorElMovil _este in _pormovilsi)
                {
                    // No tiene creado un Login
                    if (_loginesactuales.Find(x => x.IdErp == Convert.ToString(_este.TrabId)) == null)
                    {
                        // Leer usuario y contraseña del Portal Antiguo
                        DatosPortalAntiguo _anti = _loginesantiguo.Find(x => x.IdErp == _este.EmprTrab);
                        if (_anti != null)
                        {
                            // Crear en a_logines
                            this.CrearMaestroLogines(_mn, _anti.Login, _anti.Pass, "N", _este.EmprId, "", 2, 4070, 4070, 4070, 0, 0, "<=", "S", _este.TrabId, 3, 1, "");
                        }
                    }
                }
                return "";
            }
            else
            {
                // Desde Liquidaciones

                // Leer los dos posibles administradores de Liquidaciones
                Conecta = _nuevosliga;
                Comando = "select AA.empresa Cemp ,A.codigo Trab " +
                          "from c_trabajadores A " +
                          "inner join c_empresas AA on AA.id = A.empresa_id " +
                          "where A.id = (select adm1_id from t_liquiparametros where t_liquiparametros.adm1_id = A.id)  " +
                          "UNION  " +
                          "select BB.empresa Cemp ,B.codigo  Trab " +
                          "from c_trabajadores B  " +
                          "inner join c_empresas BB on BB.id = B.empresa_id  " +
                          "where B.id = (select adm2_id from t_liquiparametros where t_liquiparametros.adm2_id = B.id)";
                this._actual = new Logines();
                using (SqlConnection connection = new SqlConnection(Conecta))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            AdmininistradoresLiquidaciones _aliq = new AdmininistradoresLiquidaciones();
                            _aliq.EmprCod = Convert.ToString(reader["Cemp"]);
                            _aliq.TrabCod = Convert.ToString(reader["Trab"]);
                            _aliq.EmprTrab = _aliq.EmprCod + "|" + _aliq.TrabCod;
                            _admliq.Add(_aliq);
                        }

                        reader.Close();
                    }
                    connection.Close();
                }

                // Ver cual es el usuario administrador Datos en trabajadores Sliga
                menuliquidaciones = 5075; // menu liquidaciones usuario
                if (_admliq.Find(x => x.EmprTrab == trabliquidaciones) != null)
                {
                    menuliquidaciones = 5072; // menu liquidaciones administrador
                }

                DatosPuedenFicharPorElMovil _este = _pormovilsi.Find(x => x.EmprCod + "|" + x.TrabCod == trabliquidaciones);
                if (_este != null)
                {
                    //    menuliquidaciones = 5075; // menu liquidaciones usuario
                    //    try
                    //    {
                    //        string _administrador = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'LIQUIDACIONES_ADMINISTRADOR' ")[0].Valor);
                    //        if (string.IsNullOrEmpty(_administrador) == false)
                    //        {
                    //            if (_pormovilsi.FindAll(x => _este.EmprTrab == _administrador) != null)
                    //            {
                    //                menuliquidaciones = 5072; // menu liquidaciones administrador
                    //            }
                    //        }
                    //    }
                    //    catch { }


                    // Leer usuario y contraseña del Portal Antiguo
                    DatosPortalAntiguo _anti = _loginesantiguo.Find(x => x.IdErp == trabliquidaciones);
                    if (_anti != null)
                    {
                        _anti.Login = "L" + _anti.Login; // Ponemos una L para diferenciarlo de DNI (con DNI entran a menu movil)
                                                         // No tiene creado un Login
                        if (_loginesactuales.Find(x => x.Login == _anti.Login) == null)
                        {
                            // Crear en a_logines
                            this.CrearMaestroLogines(_mn, _anti.Login, _anti.Pass, "N", _este.EmprId, "", 2, menuliquidaciones, menuliquidaciones, menuliquidaciones, 0, 0, "<=", "S", idiomaenportal, 3, 1, "");
                            return _anti.Login;
                        }
                        else
                        {
                            Logines _esteconectado = this.ListaMaestroLogines(_mn, " and a_logines.login = '" + _anti.Login + "' ")[0];
                            this.ActualizarMenu(_mn, _esteconectado, menuliquidaciones, idiomaenportal);
                            return _loginesactuales.Find(x => x.Login == _anti.Login).Login;
                        }
                    }
                }
                return "";
            }
        }

        public Logines LeerLogineErreka_RecienCreado(string logincreado)
        {
            string _portalantiguo = System.Configuration.ConfigurationManager.AppSettings["ConexionPortalAntiguo"].ToString();
            _portalantiguo = new ManagerNomina().CryptoAige("D", _portalantiguo);
            string _nuevosliga = System.Configuration.ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
            _nuevosliga = new ManagerNomina().CryptoAige("D", _nuevosliga);
            _nuevosliga = _nuevosliga.Replace("SligaMatzInicial", "SligaMatz");

            ManagerNomina _mn = new ManagerNomina();
            _mn.login_datos = new Logines();
            _mn.login_datos.instalacion_datos = new Instalaciones();
            _mn.login_datos.instalacion_datos.IdInstalacion = 104;
            _mn.login_datos.instalacion_datos.Conexion = _nuevosliga;
            _mn.login_datos.instalacion_datos.EmpresaEstad = 0;
            _mn.login_datos.instalacion_datos.CentroEstad = 0;
            _mn.login_datos.instalacion_datos.GrupoEstad = 0;

            Logines _este = this.ListaMaestroLogines(_mn, " and login = '" + logincreado + "'")[0];

            return _este;
        }
        #endregion

        public Logines()
        {

        }
    }

}