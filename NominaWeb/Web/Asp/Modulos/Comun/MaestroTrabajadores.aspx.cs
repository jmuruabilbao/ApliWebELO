using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Services;
//using CrystalDecisions.CrystalReports.Engine;
using NominaWeb;
using System.Data;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Threading;
using System.Globalization;
public partial class _MaestroTrabajadores : NominaWebBase
{
    public ManagerNomina _mn;

    public string desdeCorreccion;
    public static int AnioZFSachs { get; set; }
    private ManagerNomina MNom = new ManagerNomina();
    private Traduccion _elM = new Traduccion();
    public List<string> RequisitosPassword { get; set; }
    public static List<string> ListaImagenes { get; set; }
    public List<EmpresasCP> ListaEmpresas { get; set; }
    public List<TrabajadoresAdmin> ListaTrabajadores { get; set; }
    public List<Grupos> ListaGrupos { get; set; }
    public List<Menus> ListaMenus { get; set; }

    private List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin
    {
        get { return Session["LosDatosDelPlugin"] == null ? null : (List<TrabajadoresCP.TrabajadoresCPCodNom>)Session["LosDatosDelPlugin"]; }
        set { Session["LosDatosDelPlugin"] = value; }
    }
    private List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPluginDesdeLupa
    {
        get { return Session["LosDatosDelPluginDesdeLupa"] == null ? null : (List<TrabajadoresCP.TrabajadoresCPCodNom>)Session["LosDatosDelPluginDesdeLupa"]; }
        set { Session["LosDatosDelPluginDesdeLupa"] = value; }
    }

    private void Inicializar()
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        if (_mn == null)
        {
            Response.Redirect("~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString());
        }

        this.InicializarBase();

        this.Master.InicioCP.Visible = false;
        this.Master.InicioPO.Visible = false;
        this.Master.InicioHO.Visible = false;
        this.Master.ImageLogo.Visible = false;
        this.Master.LabDrpEmpresas.Visible = true;
        if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL)
        {
            //Comentado por Rebeka(01/03/2022). Ahora el nombre aparece a la derecha
            //this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Trabajador") + ": " + _mn.login_datos.DatosLogin.Apellido1 + " " + _mn.login_datos.DatosLogin.Apellido2 + ", " + _mn.login_datos.DatosLogin.Nombre;
            this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Trabajador");
        }
        else
        {
            this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Trabajadores");
        }
        if (_mn.login_datos.instalacion_datos.TieneRH == "N")
        {
            this.ppuesto.Visible = false;
        }

        if (desdeCorreccion != null)
        {
            this.Label999.Text = desdeCorreccion;
            this.inCod.Text = desdeCorreccion;
        }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        desdeCorreccion = Request.QueryString["Trabajador"];
        this.Inicializar();
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (IsPostBack == false)
        {
            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            string[] Args = this.MNom.GetPerfil(_mn, currentPageFileName);
            //No permitir el acceso
            if (Args[0] == "N") { this.PermisoAcceso.Text = "N"; }
            //No permitir altas
            if (Args[1] == "N" || (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL) && (_mn.login_datos.ES_GESTOR_DELGRUPO == "N") && (_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "N"))
            {
                this.ImgAnadir.Visible = false;
                this.PermisoAltas.Text = "N";
                this.ImgBorrar.Visible = false;
                this.ImgValidar.Visible = false;
            }
            //No permitir borrar
            if (Args[2] == "N") { this.ImgBorrar.Visible = false; }
            //No permitir modificar
            if (Args[3] == "N")
            {
                this.PermisoModificar.Text = "N";
            }
            //No permitir ofimatica
            if (Args[4] == "N")
            {
                this.PermisoOfimatica.Text = "N";
            }


            //// Alta Unica (Matrici)
            //if (_mn.login_datos.instalacion_datos.IdInstalacion == 116 || _mn.login_datos.instalacion_datos.IdInstalacion == 1161)
            //{
            //    if (_mn.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_PERSONAL)
            //    {
            //        new AltaUnica().AltaUnicaDesdeNomina(_mn);
            //    }
            //}

            if (_mn.login_datos.empresasdellogin.Count > 0)
            {
                this.Master.DrpEmpresas.Items.Clear();
                //this.Master.DrpEmpresas.Items.Add(new ListItem("Todas", "-1"));
                foreach (LoginesEmpresas MiEmp in _mn.login_datos.empresasdellogin)
                {
                    this.Master.DrpEmpresas.Items.Add(new ListItem(MiEmp.RazonSocial, MiEmp.IdEmpresa.ToString()));
                }
                if (_mn.login_datos.empresa_actual == -1)
                {
                    if (_mn.login_datos.EmpresaPorDefecto > 0)
                    {
                        this.Master.DrpEmpresas.SelectedValue = Convert.ToString(_mn.login_datos.EmpresaPorDefecto);
                        _mn.login_datos.empresa_actual = _mn.login_datos.EmpresaPorDefecto;
                    }
                }
                else
                {
                    this.Master.DrpEmpresas.SelectedValue = Convert.ToString(_mn.login_datos.empresa_actual);
                }
            }
            else
            {
                this.PermisoAcceso.Text = "N";
            }
        }

        RequisitosPassword = new Logines().RequisitosPassword(_mn);
        ListaEmpresas = new EmpresasCP().ListaEmpresas(_mn);
        ListaTrabajadores = new TrabajadoresAdmin().Get_ListaTrabajadoresSoloCP(_mn, " and 1 = 1 ", true).OrderBy(x => x.ApellidosYNombre).ToList();
        if (_mn.login_datos.DatosLogin.EsUsuarioGestor == "S")
        {
            ListaTrabajadores.RemoveAll(x => x.CodEmpresa != _mn.login_datos.DatosLogin.CodEmpresa);
        }

        ListaGrupos = new Grupos().ListaMaestroGrupos(_mn, "N").OrderBy(x => x.Codigo).ToList();
        ListaMenus = new Menus().ListaMenus(_mn, -1, -1, "S", " and a_menus.mostrarcreacion = 'S' ");

        ListaImagenes = new List<string>();
        string Ruta = "Carpetas";
        foreach (string _estaimagen in Directory.GetFiles(Server.MapPath(_mn.login_datos.instalacion_datos.RutaFotos)))
        {
            string _este = _estaimagen.Substring(_estaimagen.LastIndexOf(Ruta), _estaimagen.Length - _estaimagen.LastIndexOf(Ruta));
            ListaImagenes.Add(_este);
        }

        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    [WebMethod]
    public static List<Documentos> ListarDocu(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<Documentos> _ListaDocumentos = new Documentos().ListaDocumentosDelTrabajador(_mn, Id);
        List<Documentos> LosDocus = new List<Documentos>();
        foreach (Documentos _esteDocu in _ListaDocumentos)
        {
            string RutaDocumentosCarpeta = _esteDocu.Ruta + "//" + _esteDocu.Identificador;

            if (Directory.Exists(RutaDocumentosCarpeta))
            {
                string[] _adjuntos = Directory.GetFiles(RutaDocumentosCarpeta, "*.*").Select(path => Path.GetFileName(path)).ToArray();
                for (int j = 0; j < _adjuntos.Length; j++)
                {
                    Documentos ElDocu = new Documentos();
                    ElDocu.NombreFichero = _adjuntos[j];
                    ElDocu.Origen = _esteDocu.Origen;
                    ElDocu.Nombre = _esteDocu.Nombre;
                    ElDocu.Identificador = _esteDocu.Identificador;

                    LosDocus.Add(ElDocu);
                }
            }
        }

        return LosDocus;
    }

    [WebMethod]
    public static string ComprobarNif(string Codigo, int valordrop)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        string respuesta = "";
        if (Codigo.Length != 9 || Codigo.Length != 11)
        {
            NumeroNif _accesonn = new NumeroNif(Codigo, valordrop);
            if (_accesonn.EsCorrecto == false)
            {
                respuesta = respuesta = NominaWeb.ManagerNomina._elM.Traduce(_mn, "Incorrecto ");
            }
            else
            {
                respuesta = "Letra correcta";
            }
        }
        else
        {
            respuesta = NominaWeb.ManagerNomina._elM.Traduce(_mn, "Longitud Erronea");
        }
        return respuesta;
    }

    [WebMethod]
    public static int ComprobarCodigo(string Codigo, int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        Codigo = Codigo.PadLeft(_mn.login_datos.instalacion_datos.DigitosTrab, '0');

        return _este.ComprobarCodigo(_mn, Codigo, Identificador);
    }

    [WebMethod]
    public static List<TrabajadoresCP.TrabajadoresCPCodNom> Get_Data(string Codigo,
                                                string Nombre,
                                                string Tarjeta,
                                                string Estatus,
                                                int Calenda,
                                                int Rotar,
                                                int Divisi1,
                                                int Divisi2,
                                                int Divisi3,
                                                int Divisi4,
                                                int Incid,
                                                int Incidencia,
                                                bool TratPortal,
                                                string FechAct
        )
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL &&
               _mn.login_datos.ES_DIRECTOR_DELGRUPO == "N" &&
               _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "N" &&
               _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "N" &&
               _mn.login_datos.TIENEPERSONASASUCARGO == "N")
        {
            return null;
        }

        string where = ""; string whereptraba = ""; string _joinempresamatrici = ""; string _litwhere_resp_mand = ""; List<TrabDiv1Nombre> _soloestos = new List<TrabDiv1Nombre>();
        if (!string.IsNullOrEmpty(Codigo)) where += " and c_trabajadores.codigo like '%" + Codigo + "%' ";
        if (!string.IsNullOrEmpty(Nombre)) where += " and (c_trabajadores.nombre like '%" + Nombre + "%' " +
                                                    " or   c_trabajadores.apellido1 like '%" + Nombre + "%' " +
                                                    " or   c_trabajadores.apellido2 like '%" + Nombre + "%') ";
        if (!string.IsNullOrEmpty(Tarjeta)) where += " and (p_trabajadores.Tarj like '%" + Tarjeta + "%' " +
                                                     " or   p_trabajadores.Tar2 like '%" + Tarjeta + "%') ";

        if (_mn.login_datos.instalacion_datos.TieneCP == "S")
        {
            if (!string.IsNullOrEmpty(Estatus))
            {
                whereptraba = " and p_trabajadores.Trat = '" + Estatus + "' ";
                if (Estatus == "0")
                {
                    // Si ha elegido 0 (activos) que devuelva los activos y los activos sin CP (9)
                    whereptraba = " and p_trabajadores.Trat in ('0','9') ";
                }
            }
            else
            {
                whereptraba = " and p_trabajadores.Trat in (0,2,7,8,9) ";
            }
        }
        else
        {
            if (_mn.login_datos.instalacion_datos.TieneRH == "S")
            {
                if (TratPortal == true)
                {
                    where += " and c_trabajadores.tratportal in ('S','N') ";
                }
                else
                {
                    where += " and c_trabajadores.tratportal = 'S' ";
                }
            }
        }

        if (Calenda > -1) where += "    and p_trabajadores.cale_id = '" + Calenda + "' ";
        if (Rotar > -1) where += "    and p_trabajadores.gruh_id = '" + Rotar + "' ";
        if (Divisi1 > -1) where += "    and c_trabajadores.div1_id = '" + Divisi1 + "' ";
        if (Divisi2 > -1) where += "    and c_trabajadores.div2_id = '" + Divisi2 + "' ";
        if (Divisi3 > -1) where += "    and c_trabajadores.div3_id = '" + Divisi3 + "' ";
        if (Divisi4 > -1) where += "    and c_trabajadores.div4_id = '" + Divisi4 + "' ";

        // INCIDENCIA CONTINUADA
        if (Incidencia > -1) where += " and p_trabajadores.inco_id = '" + Incidencia + "' ";
        if (!string.IsNullOrEmpty(FechAct)) where += " and (p_trabajadores.ftde = '" + FechAct + "' " +
                                                       " or p_trabajadores.ftha = '" + FechAct + "') ";
        // INCIDENCIA, PESTAÑAS "Incid." Y "Tope/Saldo Inicial"
        if (Incid > -1)
        {
            where += " and (  p_trabajadores.inco_id = '" + Incid + "' or p_trabajadores.inc1_id = '" + Incid + "' or  p_trabajadores.inc2_id = '" + Incid + "' or  p_trabajadores.inc3_id = '" + Incid + "' or  p_trabajadores.inc4_id = '" + Incid + "' or  p_trabajadores.inc5_id = '" + Incid + "' or  p_trabajadores.inc6_id = '" + Incid + "' or  p_trabajadores.inc7_id = '" + Incid + "' or  p_trabajadores.inc8_id = '" + Incid + "' or  p_trabajadores.inc9_id = '" + Incid + "' or  p_trabajadores.in10_id = '" + Incid + "' " +
                     "   or  p_trabajadores.in11_id = '" + Incid + "' or  p_trabajadores.in12_id = '" + Incid + "' or  p_trabajadores.in13_id = '" + Incid + "' or  p_trabajadores.in14_id = '" + Incid + "' or  p_trabajadores.in15_id = '" + Incid + "' or  p_trabajadores.in16_id = '" + Incid + "' or  p_trabajadores.in17_id = '" + Incid + "' or  p_trabajadores.in18_id = '" + Incid + "' or  p_trabajadores.in19_id = '" + Incid + "' or  p_trabajadores.in20_id = '" + Incid + "' " +
                     "   or  p_trabajadores.coi0_id = '" + Incid + "' or  p_trabajadores.coi1_id = '" + Incid + "' or  p_trabajadores.coi2_id = '" + Incid + "' or  p_trabajadores.coi3_id = '" + Incid + "' or  p_trabajadores.coi4_id = '" + Incid + "' or  p_trabajadores.coi5_id = '" + Incid + "' or  p_trabajadores.coi6_id = '" + Incid + "' or  p_trabajadores.coi7_id = '" + Incid + "' or  p_trabajadores.coi8_id = '" + Incid + "' or  p_trabajadores.coi9_id = '" + Incid + "' )";
        }
        List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin = new TrabajadoresCP().ListaTrabajadoresCodigoYNombre(_mn, where, whereptraba);

        //// Solo para Matrici, actualizar los 20 campos de 'a generar' segun la 
        //// condicion de p_TrabajadoresIncPermitidas
        //if (_mn.login_datos.instalacion_datos.IdInstalacion == 116 || _mn.login_datos.instalacion_datos.IdInstalacion == 1161)
        //{

        //    if (_mn.login_datos.empresa_actual > 0)
        //    {
        //        _joinempresamatrici = "and c_empresas.id = '" + _mn.login_datos.empresa_actual + "' ";
        //    }
        //    new TrabajadoresIncPermitidas().ActualizarP_Trabajadores(_mn, _joinempresamatrici);
        //}


        // Para ZFPamploma si es Responsable que vea todos los de su grupo
        if ((_mn.login_datos.instalacion_datos.IdInstalacion == 136 || _mn.login_datos.instalacion_datos.IdInstalacion == 140) && _mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL &&
            _mn.login_datos.TIENEPERSONASASUCARGO == "S" &&
            _mn.login_datos.ES_DIRECTOR_DELGRUPO == "N" && _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "N" && _mn.login_datos.ES_GESTOR_DELGRUPO == "N" && _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "N")
        {
            List<TrabajadoresCP.TrabajadoresCPCodNom> trabajadoresFiltrados = new List<TrabajadoresCP.TrabajadoresCPCodNom>();
            _litwhere_resp_mand = " and c_trabajadores.id in (" + _mn.login_datos.Trab_id + ",";
            _soloestos = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(
                                                                      _mn,
                                                                      "N",
                                                                      "S",
                                                                      "S", // Incluir al propio. N para que no pueda autoaceptarse algo rechazado por un Responsable superior
                                                                      _mn.login_datos.Trab_id, "N");

            if (_soloestos.Count > 0)
            {
                // Borrar los que no pertenecen al Responsable / Mando que ha hecho la consulta
                foreach (TrabajadoresCP.TrabajadoresCPCodNom _cada in LosDatosDelPlugin)
                {
                    bool existeEnB = false;
                    // Verificar si el trabajador de A existe en TrabajadoresB
                    foreach (var trabajadorB in _soloestos)
                    {
                        if (trabajadorB.TrabId == _cada.Id)
                        {
                            existeEnB = true;
                            break;
                        }
                    }
                    // Si existe en B, lo añadimos a la lista temporal
                    if (existeEnB)
                    {
                        trabajadoresFiltrados.Add(_cada);
                    }
                }
            }
            HttpContext.Current.Session["LosDatosDelPlugin"] = trabajadoresFiltrados;
            HttpContext.Current.Session["LosDatosDelPluginDesdeLupa"] = trabajadoresFiltrados;
            return trabajadoresFiltrados;
        }
        else
        {

            HttpContext.Current.Session["LosDatosDelPlugin"] = LosDatosDelPlugin;
            HttpContext.Current.Session["LosDatosDelPluginDesdeLupa"] = LosDatosDelPlugin;
            return LosDatosDelPlugin;
        }
    }

    [WebMethod]
    public static TrabajadoresCP Get_TrabajadorCP(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin = new TrabajadoresCP().ListaTrabajadoresCodigoYNombre(_mn, " and p_trabajadores.Trab_id = '" + Identificador + "' ", "");
        //HttpContext.Current.Session["LosDatosDelPlugin"] = LosDatosDelPlugin;

        //// Solo para Matrici, actualizar los 20 campos de 'a generar' segun la 
        //// condicion de p_TrabajadoresIncPermitidas
        //string _joinempresamatrici = "";
        //if (_mn.login_datos.instalacion_datos.IdInstalacion == 116 || _mn.login_datos.instalacion_datos.IdInstalacion == 1161)
        //{

        //    if (_mn.login_datos.empresa_actual > 0)
        //    {
        //        _joinempresamatrici = "and c_empresas.id = '" + _mn.login_datos.empresa_actual + "' " +
        //                              "and c_trabajadores.id = '" + Identificador + "'"; ;
        //    }
        //    new TrabajadoresIncPermitidas().ActualizarP_Trabajadores(_mn, _joinempresamatrici);
        //}

        TrabajadoresCP a = new TrabajadoresCP().Get_TrabajadorCP(_mn, Identificador);


        a.IdiomaId = _mn.login_datos.GetDatosLoginPorTrab(_mn, Identificador).Idioma_id;


        List<Documentos> LosDocus = new List<Documentos>();
        a.ListaDocumentos = LosDocus;
        //return LosDocus;

        return a;
        //return _este.Get_TrabajadorCP(_mn, Identificador);
    }

    [WebMethod]
    public static int EditarCodigo(string Codigo, int TrabId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.EditarCodigo(_mn, Codigo, TrabId);
    }

    [WebMethod]
    public static int ComprobarTrabOtraEmpresa(string Codigo, int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        TrabajadoresCP _esteTrab = _este.ComprobarTrabajador(_mn, Codigo, Empresa)[0];
        if (_esteTrab.Id == -999)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    [WebMethod]
    public static string ComprobarValidacion(TrabajadoresCP R)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        // Maier no tiene CP pero si PORTAL (Puede comunicar, pestaña PORTAL)
        if (_mn.login_datos.instalacion_datos.TieneCP == "S")
        {
            string _rdo = new TrabajadoresCP().ComprobarTarjeta(_mn, R.Id, R.Tarj, R.Tar2);

            if (_rdo != "")
            {
                return ManagerNomina._elM.Traduce(_mn, "Tarjeta existente") + ", " + ManagerNomina._elM.Traduce(_mn, "Trabajador") + ": " + _rdo;
            }

        }

        return "";
    }

    [WebMethod]
    public static int CambiarEmpresa(int EmpresaId, int TrabId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.CambiarEmpresa(_mn, EmpresaId, TrabId);
    }

    [WebMethod]
    public static void Registro(TrabajadoresCP R, string Tipo, string Desde)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        R.Codigo = R.Codigo.PadLeft(_mn.login_datos.instalacion_datos.DigitosTrab, '0');
        if (Tipo == "CRE")
        {
            R.Imagen = "";
        }


        bool _continua = true;
        // Si viene desde Duplicar, no debe existir ya
        if (Desde == "3")
        {
            List<TrabajadoresAdmin> _estos = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.empresa_id = '" + R.Empresa + "' and c_trabajadores.codigo = '" + R.Codigo + "'");
            if (_estos.Count > 0)
            {
                _continua = false;
            }
        }

        if (_continua)
        {
            if (R.Dni == "" && _mn.login_datos.instalacion_datos.TieneNO == "S")
            {
                EmpresasAdmin _empresa = new EmpresasAdmin().Get_EmpresaAdmin(_mn, R.Empresa, "");
                if (_empresa != null)
                {
                }
            }
            TrabajadoresCP _este = new TrabajadoresCP();
            _este.ActualizarMaestroTrabajadoresCP(_mn, R, Tipo, -1, -1);
        }
    }

    [WebMethod]
    public static void ActualizarTrabajadores()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        new MaestrosEnMemoria().ActualizarTrabajadores(_mn, null, _mn.login_datos.ConexionNomina);
    }

    //[WebMethod]
    //public static DatosPersonales ComprobarCodigoEnNomina(string CodigoTrabajador)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    string CodigoEmpresa = new EmpresasAdmin().Get_EmpresaAdmin(_mn, _mn.login_datos.empresa_actual, null).Codigo;

    //    CodigoTrabajador = CodigoTrabajador.PadLeft(_mn.login_datos.instalacion_datos.DigitosTrab, '0');
    //    if (_mn.login_datos.DatosLogin.EsUsuarioGestor == "S")
    //    {
    //        CodigoEmpresa = _mn.login_datos.DatosLogin.CodEmpresa;
    //    }

    //    return new DatosPersonales().Get_DatosEnNomina(_mn, CodigoEmpresa, CodigoTrabajador, "");
    //}

    [WebMethod]
    public static string BorreRegistro(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();

        // Si es baja en el CP borrarlo como Responsable, como Mando y desactivar acceso al Portal
        if (_mn.login_datos.instalacion_datos.IdInstalacion == 116) // Matrici
        {
            // Si es responsable / mando no lo elimina, para no perder 
            // la relación de sus empleados / secciones.
            // Primero duplicar al nuevo responsable/ mando 
            // y luego eliminarlo a mano de la relación.

            //new TrabajadoresResponsables().BorrarRespTrab(_mn,Identificador);
            //new TrabajadoresMandos().BorrarMando(_mn,Identificador);

            new Logines().DesactivarAccesoAlPortal(_mn, Identificador);
        }
        return _este.BorrarMaestroTrabajadoresCP(_mn, Identificador);
    }

    //[WebMethod]
    //public static List<LisHcoMarcajesCab> ListadoHcoMarcaje(int TrabId, string DesdeFecha, string HastaFecha)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    HcoCab _estos = new HcoCab();
    //    List<LisHcoMarcajesCab> LosMarcajesDespuesDeFiltro = new List<LisHcoMarcajesCab>();
    //    List<LisHcoMarcajesCab> prueba = new List<LisHcoMarcajesCab>();
    //    TrabajadoresCP _este = new TrabajadoresCP();

    //    string IdEmpleado = Convert.ToString(TrabId);
    //    prueba = null;
    //    prueba = _estos.Get_ListaHcoCab(
    //                  _mn,
    //                  -1,                       // Desde-Hasta Empresa
    //                  IdEmpleado, IdEmpleado,       // Desde-Hasta Empleado
    //                  "-1", -1, -1, -1,             // Tipo Mes; Año; desde mes; hasta mes
    //                  DesdeFecha, HastaFecha,
    //                  "0", "999",
    //                  1, "0", "999999", // De la lupa inicial viene -1,"",""
    //                  "N", // Solo errores
    //                  "N", // Solo activos
    //                  "A", // Secciones Historico o Actual
    //                  new string[0], // Solo estos trabajadores
    //                  "", "");

    //    //prueba.RemoveAll(x => x.Trabajador.IndexOf("#") != -1);

    //    LosMarcajesDespuesDeFiltro = _estos.GetPresenciaDiariaDespuesDeFiltros(
    //             prueba,
    //             "-1",
    //             "-1",
    //             "-1",
    //             "-1",
    //             -1,
    //             "-1",
    //             "-1");
    //    prueba = null;
    //    return LosMarcajesDespuesDeFiltro;
    //}


    //[WebMethod]
    //public static List<AcumuladosAnoMes> ListadoHcoIncidencias(string TrabId, string DesdeF, string HastaF)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    HcoLin _estos = new HcoLin();
    //    List<AcumuladosAnoMes> LasIncidenciasDespuesDeFiltro = new List<AcumuladosAnoMes>();
    //    List<IncidenciaMesValor> prueba = new List<IncidenciaMesValor>();

    //    prueba = _estos.Get_IncidenciasAnualesMesAMesUnTrabajador(
    //        _mn,
    //        -1,
    //        TrabId, TrabId,
    //        "N",    //TIPO MES
    //        2000,
    //        1,
    //        12,
    //        DesdeF,
    //        HastaF,
    //        "A",    //TIPO SECCION
    //        false,  //SOLOACT
    //        false,  //SOLOBAJ
    //        false,  //UsarFecha
    //        null,   //Solo Estas Incis
    //        null,   //array Trabas
    //        null,   //Array Incis
    //        "",     //Solo con estos tratamientos
    //        "");    //Litwhere

    //    //Ampo borrar las Incidencias no validasd
    //    if (_mn.login_datos.instalacion_datos.IdInstalacion == 140)
    //    {
    //        prueba.RemoveAll(x => x.Validada != "S");
    //    }

    //    LasIncidenciasDespuesDeFiltro = _estos.GetAcumuladosDespuesDeFiltros(_mn,
    //             prueba,
    //             "-1",
    //             "-1",
    //             "-1",
    //             "-1",
    //             "-1",
    //             "-1",
    //             -1);

    //    return LasIncidenciasDespuesDeFiltro;
    //}


    [WebMethod]
    public static int AsignarIncidenciasFicha(string DesdeEmple, string HastaEmple,
                                              string DesdeSecci, string HastaSecci,
                                              int Incid01, string Valor01, string GenerarSiNoViene01, string RespetarActual01,
                                              int Incid02, string Valor02, string GenerarSiNoViene02, string RespetarActual02,
                                              int Incid03, string Valor03, string GenerarSiNoViene03, string RespetarActual03,
                                              int Incid04, string Valor04, string GenerarSiNoViene04, string RespetarActual04,
                                              int Incid05, string Valor05, string GenerarSiNoViene05, string RespetarActual05,
                                              int Incid06, string Valor06, string GenerarSiNoViene06, string RespetarActual06,
                                              int Incid07, string Valor07, string GenerarSiNoViene07, string RespetarActual07,
                                              int Incid08, string Valor08, string GenerarSiNoViene08, string RespetarActual08,
                                              int Incid09, string Valor09, string GenerarSiNoViene09, string RespetarActual09,
                                              int Incid10, string Valor10, string GenerarSiNoViene10, string RespetarActual10,
                                              int Incid11, string Valor11, string GenerarSiNoViene11, string RespetarActual11,
                                              int Incid12, string Valor12, string GenerarSiNoViene12, string RespetarActual12,
                                              int Incid13, string Valor13, string GenerarSiNoViene13, string RespetarActual13,
                                              int Incid14, string Valor14, string GenerarSiNoViene14, string RespetarActual14,
                                              int Incid15, string Valor15, string GenerarSiNoViene15, string RespetarActual15,
                                              int Incid16, string Valor16, string GenerarSiNoViene16, string RespetarActual16,
                                              int Incid17, string Valor17, string GenerarSiNoViene17, string RespetarActual17,
                                              int Incid18, string Valor18, string GenerarSiNoViene18, string RespetarActual18,
                                              int Incid19, string Valor19, string GenerarSiNoViene19, string RespetarActual19,
                                              int Incid20, string Valor20, string GenerarSiNoViene20, string RespetarActual20
        )
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.AsignarIncidenciasFicha(_mn,
                                             _mn.login_datos.empresa_actual, DesdeEmple, HastaEmple,
                                             DesdeSecci, HastaSecci,
                                             Incid01, Valor01, GenerarSiNoViene01, RespetarActual01,
                                             Incid02, Valor02, GenerarSiNoViene02, RespetarActual02,
                                             Incid03, Valor03, GenerarSiNoViene03, RespetarActual03,
                                             Incid04, Valor04, GenerarSiNoViene04, RespetarActual04,
                                             Incid05, Valor05, GenerarSiNoViene05, RespetarActual05,
                                             Incid06, Valor06, GenerarSiNoViene06, RespetarActual06,
                                             Incid07, Valor07, GenerarSiNoViene07, RespetarActual07,
                                             Incid08, Valor08, GenerarSiNoViene08, RespetarActual08,
                                             Incid09, Valor09, GenerarSiNoViene09, RespetarActual09,
                                             Incid10, Valor10, GenerarSiNoViene10, RespetarActual10,
                                             Incid11, Valor11, GenerarSiNoViene11, RespetarActual11,
                                             Incid12, Valor12, GenerarSiNoViene12, RespetarActual12,
                                             Incid13, Valor13, GenerarSiNoViene13, RespetarActual13,
                                             Incid14, Valor14, GenerarSiNoViene14, RespetarActual14,
                                             Incid15, Valor15, GenerarSiNoViene15, RespetarActual15,
                                             Incid16, Valor16, GenerarSiNoViene16, RespetarActual16,
                                             Incid17, Valor17, GenerarSiNoViene17, RespetarActual17,
                                             Incid18, Valor18, GenerarSiNoViene18, RespetarActual18,
                                             Incid19, Valor19, GenerarSiNoViene19, RespetarActual19,
                                             Incid20, Valor20, GenerarSiNoViene20, RespetarActual20);
    }


    [WebMethod]
    public static int AsignarIncidenciasTS(string ValorTS, string DesdeEmple, string HastaEmple,
                                                string DesdeSecci, string HastaSecci,
                                                int Incid01, string RespetarActual01,
                                                int Incid02, string RespetarActual02,
                                                int Incid03, string RespetarActual03,
                                                int Incid04, string RespetarActual04,
                                                int Incid05, string RespetarActual05,
                                                int Incid06, string RespetarActual06,
                                                int Incid07, string RespetarActual07,
                                                int Incid08, string RespetarActual08,
                                                int Incid09, string RespetarActual09,
                                                int Incid10, string RespetarActual10, string segun01Enero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.AsignarIncidenciasResto(_mn,
                                                _mn.login_datos.empresa_actual, ValorTS, DesdeEmple, HastaEmple,
                                                DesdeSecci, HastaSecci,
                                                Incid01, RespetarActual01,
                                                Incid02, RespetarActual02,
                                                Incid03, RespetarActual03,
                                                Incid04, RespetarActual04,
                                                Incid05, RespetarActual05,
                                                Incid06, RespetarActual06,
                                                Incid07, RespetarActual07,
                                                Incid08, RespetarActual08,
                                                Incid09, RespetarActual09,
                                                Incid10, RespetarActual10,
                                                segun01Enero);
    }

    [WebMethod]
    public static int instalacionId()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return _mn.login_datos.instalacion_datos.IdInstalacion;
    }


    [WebMethod]
    public static List<Grupos> LupaSecciones()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Grupos _este = new Grupos();
        return _este.ListaGrupos(_mn, _mn.login_datos.instalacion_datos, "");
    }

    /* Cargas de DropDownList llamando a otras reglas de negocio  */

    [WebMethod]
    public static Logines RellenarDrops()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return _mn.login_datos;
    }

    [WebMethod]
    public static List<Localidades> Get_Poblaciones(int ProvinciaId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Localidades _este = new Localidades();
        return _este.ListaPoblacionesPorProvincia(_mn, ProvinciaId);
    }

    [WebMethod]
    public static List<Provincias> Get_Provincias()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Provincias _este = new Provincias();
        return _este.ListaProvincias(_mn);
    }

    [WebMethod]
    public static List<Paises> Get_Nacionalidades()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Paises _este = new Paises();
        return _este.ListaMaestroPais(_mn, "");
    }



    //[WebMethod]
    //public static List<ZFPamp.RdoSaldos> Get_SaldosTrabajador(int TrabId, int Agno)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<ZFPamp.RdoSaldos> _listaRdo = new List<ZFPamp.RdoSaldos>();
    //    ZFPamp.RdoSaldos _este = new ZFPamp.RdoSaldos();
    //    TrabajadoresCP _accesoT = new TrabajadoresCP();

    //    List<HcoLin> _hcolineas = new HcoLin().Get_ListaHcoLinTrab(_mn, TrabId, Convert.ToDateTime("01/01/" + Agno));
    //    HcoLin _esteLin = new HcoLin();
    //    decimal _sumaTotalSaldoDias = 0, _saldoDias = 0;
    //    decimal _tiempo = 0;
    //    decimal _tiempoDisfrutado = 0;
    //    decimal _resta = 0;

    //    /***** VACACIONES *****/
    //    _esteLin = _hcolineas.Find(x => x.Inci == 49); // Saldo inicial de vacaciones de p_hcolin el 01/Enero de SALDO INICIAL VACACIONES (id=49 codigo=90)
    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Vacaciones";
    //    _este.SaldoInicial = _esteLin != null ? _esteLin.Tiempo.ToString() : "0";
    //    _este.SaldoDisfrutado = _accesoT.GetSaldoIncidencia(_mn, TrabId, 2, Agno); // lo actual de Vacaciones de p_hcolin de todo el año actual de VACACIONES (id=2 codigo=1)

    //    _saldoDias = (_esteLin != null ? _esteLin.Tiempo : 0) - (Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ",")) / 8);
    //    _sumaTotalSaldoDias += _saldoDias;
    //    _este.SaldoDias = _saldoDias.ToString();
    //    _este.bold = false;

    //    _este.SaldoInicial += " días";
    //    _este.SaldoDisfrutado += " horas";
    //    _listaRdo.Add(_este);

    //    /***** CALENDARIO EMPRESA *****/
    //    _esteLin = _hcolineas.Find(x => x.Inci == 51);
    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Calendario Empresa (Horas)";
    //    _este.SaldoInicial = (_esteLin != null ? _esteLin.Tiempo.ToString() : "0");
    //    _este.SaldoDisfrutado = _accesoT.GetSaldoIncidencia(_mn, TrabId, 35, Agno);


    //    _tiempo = _esteLin != null ? _esteLin.Tiempo : 0;
    //    _tiempoDisfrutado = Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ","));
    //    _resta = _tiempo - _tiempoDisfrutado;
    //    _saldoDias = _resta / 8;

    //    //_saldoDias = (_esteLin != null ? _esteLin.Tiempo : 0 - Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ","))) / 8;
    //    _sumaTotalSaldoDias += _saldoDias;
    //    _este.SaldoDias = _saldoDias.ToString();
    //    _este.bold = false;
    //    _este.SaldoInicial += " horas";
    //    _este.SaldoDisfrutado += " horas";
    //    _listaRdo.Add(_este);

    //    /***** CALENDARIO PERSONAL *****/
    //    _esteLin = _hcolineas.Find(x => x.Inci == 50);
    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Calendario Personal (Horas)";
    //    _este.SaldoInicial = (_esteLin != null ? _esteLin.Tiempo.ToString() : "0");
    //    _este.SaldoDisfrutado = _accesoT.GetSaldoIncidencia(_mn, TrabId, 44, Agno);

    //    _tiempo = _esteLin != null ? _esteLin.Tiempo : 0;
    //    _tiempoDisfrutado = Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ","));
    //    _resta = _tiempo - _tiempoDisfrutado;
    //    _saldoDias = _resta / 8;

    //    //_saldoDias = (_esteLin != null ? _esteLin.Tiempo : 0 - Convert.ToDecimal(_este.SaldoDisfrutado)) / 8;
    //    _sumaTotalSaldoDias += _saldoDias;
    //    _este.SaldoDias = _saldoDias.ToString();
    //    _este.bold = false;
    //    _este.SaldoInicial += " horas";
    //    _este.SaldoDisfrutado += " horas";
    //    _listaRdo.Add(_este);

    //    /***** PLUS SABADO Y DOMINGO *****/
    //    decimal _plusSabado = Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 17, Agno));
    //    decimal _plusDomingo = Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 18, Agno));
    //    decimal _disfrute = (_plusSabado + _plusDomingo);

    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Plus sábado y domingo (Horas)";
    //    _este.SaldoInicial = _disfrute.ToString();

    //    decimal _disfrutesabdom = Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 53, Agno));
    //    _este.SaldoDisfrutado = _disfrutesabdom.ToString();
    //    _saldoDias = (_disfrute - _disfrutesabdom) / 8;
    //    _sumaTotalSaldoDias += _saldoDias;
    //    _este.SaldoDias = _saldoDias.ToString();
    //    _este.bold = false;
    //    _este.SaldoInicial += " horas";
    //    _este.SaldoDisfrutado += " horas";
    //    _listaRdo.Add(_este);

    //    /***** DISFRUTE AÑO ANTERIOR *****/
    //    _esteLin = _hcolineas.Find(x => x.Inci == 52);
    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Disfrute año anterior";
    //    _este.SaldoInicial = _esteLin != null ? _esteLin.Tiempo.ToString() : "0";
    //    _este.SaldoDisfrutado = (Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 46, Agno)) / 8).ToString();


    //    _tiempo = _esteLin != null ? _esteLin.Tiempo : 0;
    //    _tiempoDisfrutado = Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ","));
    //    _resta = _tiempo - _tiempoDisfrutado;
    //    _saldoDias = _resta;

    //    //_saldoDias = (_esteLin != null ? _esteLin.Tiempo : 0 - Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ","))) / 8;
    //    _sumaTotalSaldoDias += _saldoDias;
    //    _este.SaldoDias = _saldoDias.ToString();
    //    _este.bold = false;

    //    _este.SaldoInicial += " días";
    //    _este.SaldoDisfrutado += " días";
    //    _listaRdo.Add(_este);

    //    ///***** SALDO TOTAL DIAS *****/
    //    //_este = new RdoSaldos();
    //    //_este.NombreInci = "";
    //    //_este.SaldoInicial = "";
    //    //_este.SaldoDisfrutado = "Saldo días";
    //    //_este.SaldoDias = _sumaTotalSaldoDias.ToString();
    //    //_este.bold = true;
    //    //_listaRdo.Add(_este);

    //    ///***** HORAS EXTRA *****/
    //    //_esteLin = _hcolineas.Find(x => x.Inci == 54);
    //    //_este = new RdoSaldos();
    //    //_este.NombreInci = "Horas Extra";
    //    //_este.SaldoInicial = (Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 13, Agno).Replace(".", ",")) * Convert.ToDecimal("2")).ToString("N2");
    //    //_este.SaldoDisfrutado = _accesoT.GetSaldoIncidencia(_mn, TrabId, 54, Agno);
    //    //_este.SaldoDias = "";
    //    //_este.bold = false;
    //    //_listaRdo.Add(_este);

    //    /***** HORAS EXTRAS A DISFRUTAR *****/
    //    _esteLin = _hcolineas.Find(x => x.Inci == 50); // Saldo inicial de vacaciones de p_hcolin el 01/Enero de H.EXTRAS A DISFRUTAR (id=13 codigo=50)
    //    _este = new ZFPamp.RdoSaldos();
    //    _este.NombreInci = "Horas Extras a disfrutar";
    //    _este.SaldoInicial = _esteLin != null ? _esteLin.Tiempo.ToString() : "0";

    //    _este.SaldoInicial = (Convert.ToDecimal(_accesoT.GetSaldoIncidencia(_mn, TrabId, 13, Agno).Replace(".", ",")) * Convert.ToDecimal("2")).ToString("N2"); // lo actual de H.EXTRAS A DISFRUTAR de p_hcolin de todo el año (id=13 codigo=50)
    //    _este.SaldoDisfrutado = _accesoT.GetSaldoIncidencia(_mn, TrabId, 69, Agno); // lo actual de DISFRUTE HORAS EXTRAS de p_hcolin de todo el año (id=69 codigo=49)

    //    //_saldoDias = (Convert.ToDecimal(_este.SaldoInicial.Replace(".", ",")) - (Convert.ToDecimal(_este.SaldoDisfrutado.Replace(".", ",")) / 8));
    //    //_sumaTotalSaldoDias += _saldoDias;
    //    //_este.SaldoDias = _saldoDias.ToString();
    //    _este.SaldoDias = "";
    //    _este.bold = false;

    //    //_este.SaldoInicial += " días";
    //    //_este.SaldoDisfrutado += " horas";
    //    _listaRdo.Add(_este);


    //    return _listaRdo;
    //}

    //[WebMethod]
    //public static List<ZFPamp.RdoSaldos> Get_SaldosTrabajadorZFPam(int TrabId, int Agno)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    //    List<HcoLin> _hcoa1deEnero = new HcoLin().Get_ListaHcoLinTrab(_mn, TrabId, Convert.ToDateTime("01/01/" + Agno));
    //    List<ZFPamp.RdoSaldos> _unoauno = new ZFPamp().Cal_SaldosTrabajadorZFPam(_mn, TrabId, Agno, _hcoa1deEnero, Convert.ToDateTime("01/01/" + Agno), Convert.ToDateTime("31/12/" + Agno));
    //    return _unoauno;
    //}

    //[WebMethod]
    //public static List<ZFPamp.RdoSaldos> Get_SaldosTrabajadorGenerico(int TrabId, int Agno)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<ZFPamp.RdoSaldos> _listaRdo = new List<ZFPamp.RdoSaldos>();
    //    List<HcoLin> _hcoa1deEnero = new HcoLin().Get_ListaHcoLinTrab(_mn, TrabId, Convert.ToDateTime("01/01/" + Agno));
    //    DateTime _desdef = new DateTime(Agno, 1, 1, 0, 0, 0); DateTime _hastaf = new DateTime(Agno, 12, 31, 0, 0, 0);
    //    List<HcoLin> _hcolinentero = new HcoLin().Get_ListaHcoLin(_mn, " and p_hcocab.trab_id = " + TrabId + " and p_hcocab.fech > '" + _desdef.AddDays(-1) + "' and p_hcocab.fech < '" + _hastaf.AddDays(1) + "' ",
    //                                                                   " and p_hcolin.trab_id = " + TrabId + " and p_hcolin.fech > '" + _desdef.AddDays(-1) + "' and p_hcolin.fech < '" + _hastaf.AddDays(1) + "' ",
    //                                                                   null);
    //    List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, " and c_trabajadores.id = '" + TrabId + "' ");
    //    List<ZFPamp.RdoSaldos> _unoauno = new Ampo().Cal_SaldosTrabajadorGeneral(_mn, Agno, _hcoa1deEnero, Convert.ToDateTime("01/01/" + Agno), Convert.ToDateTime("31/12/" + Agno), _hcolinentero, _lostrab, -1);
    //    return _unoauno;
    //}

    [WebMethod]
    public static Instalaciones Ocultar_Campos(int InstalacionId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return _mn.login_datos.instalacion_datos;
    }

    [WebMethod]
    public static List<CPostales> Get_CPostales()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        CPostales _este = new CPostales();
        return _este.ListaCPostales(_mn, "");
    }

    [WebMethod]
    public static List<Documentos> ListarDocumentos(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<Documentos> _este = new Documentos().ListaDocumentosDelTrabajador(_mn, Id);
        return _este;
    }

    //[WebMethod]
    //public static List<MaestroCursos> ListarCursos(int Id, string Param)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<MaestroCursos> _este = new List<MaestroCursos>();
    //    //if (_mn.login_datos.instalacion_datos.IdInstalacion == 137)
    //    //{
    //    //    _este = new MaestroCursos().ListaCursosDeIEM(_mn, " and t_trabajadorcursos.trab_id = '" + Id + "' ");
    //    //}
    //    //else
    //    //{
    //    _este = new MaestroCursos().ListaCursosDelTrabajador(_mn, " and t_trabajadorcursos.trab_id = '" + Id + "' ", Param);
    //    _este = _este.OrderBy(x => x.Area).ThenBy(x => x.FechaInicio).ToList();
    //    //}
    //    return _este;
    //}

    //[WebMethod]
    //public static List<TrabajadoresCapacidades> ListarFormacionExterna(int Id, string Param)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresCapacidades> _este = new List<TrabajadoresCapacidades>();
    //    _este = new TrabajadoresCapacidades().ListaParaTitulaciones(_mn, " and c_trabajadores.id = " + Id + " ", Param).OrderBy(x => x.NombreAreaFormativa_CodFormacion).ThenBy(x => x.FechaValorDeseable).ToList();
    //    return _este;
    //}

    //[WebMethod]
    //public static List<TrabajadoresPuestosHco> ListarHcoPuestos(int Id, string Param)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresPuestosHco> _este = new List<TrabajadoresPuestosHco>();
    //    _este = new TrabajadoresPuestosHco().ListaTrabajadoresPuestosHco(_mn, " and c_trabajadores.id = " + Id + " ").OrderBy(x => x.DesdeF).ToList();
    //    return _este;
    //}

    //[WebMethod]
    //public static List<TrabajadoresSanciones> ListarSanciones(int Id, string Param)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresSanciones> _este = new List<TrabajadoresSanciones>();
    //    _este = new TrabajadoresSanciones().ListaTrabajadoreSanciones(_mn, " and c_trabajadores.id = " + Id + " ").OrderBy(x => x.Fecha).ToList();
    //    return _este;
    //}

    //[WebMethod]
    //public static List<TrabajadoresRecoMed> ListarMedico(int Id, string Param)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresRecoMed> _este = new List<TrabajadoresRecoMed>();
    //    _este = new TrabajadoresRecoMed().ListaTrabajadoreRecoMed(_mn, " and c_trabajadores.id = " + Id + " ", true, true, null).OrderBy(x => x.FechaRecono).ToList();
    //    return _este;
    //}

    //[WebMethod]
    //public static List<MaestroCapacidades> ListarCapacidades(int Id)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<MaestroCapacidades> _este = new MaestroCapacidades().ListaCapacidadesDelTrabajador(_mn, " and t_trabajadorcapacidad.trab_id = '" + Id + "' and t_maestrocapacidades.area in (1) ", -1);
    //    if (_este.Count == 0)
    //    {
    //        _este = new List<MaestroCapacidades>();
    //        MaestroCapacidades _pp = new MaestroCapacidades();
    //        _pp.Identificador = -1;
    //        _pp.Nombre = "prueba nombre";
    //        _pp.NombreEscala = "escala nombre";
    //        _pp.Vac = 1;
    //        _pp.Vmin = 1;
    //        _pp.FechaV = "24/09/1966";
    //        _este.Add(_pp);

    //    }
    //    return _este;
    //}

    [WebMethod]
    public static List<MaestroRiesgos> ListarRiesgos(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<MaestroRiesgos> _este = new MaestroRiesgos().ListaRiesgosDelTrabajador(_mn, " and t_trabajadorpuesto.trab_id = '" + Id + "' ");
        return _este;
    }

    [WebMethod]
    public static List<TrabajadoresMandos> ListarMandos(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<TrabajadoresMandos> _este = new TrabajadoresMandos().ListaMandosDelTrabajador(_mn, " and c_TrabajadoresMandos.div1_id = '" + Id + "' ");
        return _este;
    }

    [WebMethod]
    public static List<TrabajadoresResponsables> ListarResponsables(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<TrabajadoresResponsables> _este = new TrabajadoresResponsables().ListaResponsablesDelTrabajador(_mn, " and c_TrabajadoresResponsables.trab_id = '" + Id + "' ");
        return _este;
    }

    [WebMethod]
    public static List<Idiomas> Get_Idiomas()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Idiomas _este = new Idiomas();
        return _este.GetIdiomas(_mn, "DATOSCONTRASENA", null, -1);
    }

    [WebMethod]
    public static List<Logines> Get_Idioma_Actual(string Login)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Logines _este = new Logines();
        return _este.ListaMaestroLogines(_mn, " and a_logines.login = '" + Login + "' ");
    }

    [WebMethod]
    public static string CambiarEmail(int TrabId, string Email)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        return "";
    }

    [WebMethod]
    public static string CompletarDatosTrabajador(int TrabId, int TrabIdOrigen)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _accesoTCP = new TrabajadoresCP();

        TrabajadoresCP _esteTrab = _accesoTCP.Get_TrabajadorCP(_mn, TrabId);
        TrabajadoresCP R = _accesoTCP.Get_TrabajadorCP(_mn, TrabIdOrigen);

        // C_TRABAJADORES
        R.Apellido1 = _esteTrab.Apellido1;
        R.Apellido2 = _esteTrab.Apellido2;
        R.Nombre = _esteTrab.Nombre;
        R.Dni = _esteTrab.Dni;
        R.ClaveDomicilio = _esteTrab.ClaveDomicilio;
        R.Domicilio = _esteTrab.Domicilio;
        R.Numero = _esteTrab.Numero;
        R.Letra = _esteTrab.Letra;
        R.Piso = _esteTrab.Piso;
        R.Mano = _esteTrab.Mano;
        R.CPostal = _esteTrab.CPostal;
        R.Poblacion = _esteTrab.Poblacion;
        R.Provincia = _esteTrab.Provincia;
        R.Pais = _esteTrab.Pais;
        R.Telefono1 = _esteTrab.Telefono1;
        R.Telefono2 = _esteTrab.Telefono2;
        R.Email = _esteTrab.Email;
        R.Imagen = _esteTrab.Imagen;
        //Cambiar también los grupos (queno se quede con el que estba, sino con el del modelo patron)
        //R.Div1 = _esteTrab.Div1;
        //R.Div2 = _esteTrab.Div2;
        //R.Div3 = _esteTrab.Div3;
        //R.Div4 = _esteTrab.Div4;
        R.Unli = _esteTrab.Unli;
        R.Email2 = _esteTrab.Email2;
        R.PdfContrasena = _esteTrab.PdfContrasena;
        R.CCprov = _esteTrab.CCprov;
        R.CCCuenta = _esteTrab.CCCuenta;
        R.CCdigi = _esteTrab.CCdigi;
        R.EstCivil = _esteTrab.EstCivil;
        R.TpRetencion = _esteTrab.TpRetencion;

        // P_TRABAJADORES
        R.Trab_id = TrabId;
        R.Id = _esteTrab.Id;
        R.Codigo = _esteTrab.Codigo;
        R.Tarj = _esteTrab.Tarj;
        R.Tar2 = _esteTrab.Tar2;

        _accesoTCP.ActualizarMaestroTrabajadoresCP(_mn, R, "MOD", -1, -1);

        return "";
    }

    [WebMethod]
    public static int ComprobarContrasenaInicial(string ContrasenaInicial)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Logines _este = new Logines();
        return _este.ComprobarContrasenaInicial(_mn, ContrasenaInicial, _mn.login_datos.DatosLogin.Id);
    }

    [WebMethod]
    public static bool ComprobarContrasena(string Contrasena)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Logines _este = new Logines();
        return _este.ComprobarContrasena(_mn, Contrasena);
    }

    [WebMethod]
    public static void EnviarPeticion(string ContrasenaNueva, int IdiomaNuevo, int Trab_id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Logines _este = new Logines();
        _este.ActualizarContrasena(_mn, ContrasenaNueva, Trab_id);
        _este.ActualizarIdioma(_mn, IdiomaNuevo, Trab_id);
    }

    [WebMethod]
    public static void EnviarPeticionSoloIdioma(int IdiomaNuevo, int Trab_id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Logines _este = new Logines();
        _este.ActualizarIdioma(_mn, IdiomaNuevo, Trab_id);
    }

    protected void Crystal_ListadoTrabajadoresEXCEL(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        this.Crystal_ListadoTrabajadores();
    }

    public void Crystal_ListadoTrabajadores()
    {
        return;

        //ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        //List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPlugin"];
        //TrabajadoresCP _accesetcp = new TrabajadoresCP();
        //string _diferentesgrupos = _accesetcp.SwitchSeccionesActivas(_mn);
        //string[] Args0 = _diferentesgrupos.Split(new Char[] { '|' });

        //List<CrystalExcel> datosexcel = _accesetcp.DatosListado(_mn, _diferentesgrupos,
        //                                                        LosDatosDelPlugin);
        //string _ficheroaabrir = ""; string _mododeabrir = ""; string[] Args;
        //Args = this.MNom.GetRutaReport(_mn, "RPT_EXCEL40.Rpt");
        //_mododeabrir = Convert.ToString(Args[0]);
        //_ficheroaabrir = Convert.ToString(Args[1]);

        //ReportDocument MiReport = new ReportDocument();
        //if (_mododeabrir == "WEB")
        //{
        //    MiReport.Load(System.Web.Hosting.HostingEnvironment.MapPath(_ficheroaabrir));
        //}
        //else
        //{
        //    MiReport.Load(_ficheroaabrir);
        //}

        //string campotraducido = "";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe01);
        //MiReport.DataDefinition.FormulaFields["CCABE01"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe02);
        //MiReport.DataDefinition.FormulaFields["CCABE02"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe03);
        //MiReport.DataDefinition.FormulaFields["CCABE03"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe04);
        //MiReport.DataDefinition.FormulaFields["CCABE04"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe05);
        //MiReport.DataDefinition.FormulaFields["CCABE05"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe06);
        //MiReport.DataDefinition.FormulaFields["CCABE06"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe07);
        //MiReport.DataDefinition.FormulaFields["CCABE07"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe08);
        //MiReport.DataDefinition.FormulaFields["CCABE08"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe09);
        //MiReport.DataDefinition.FormulaFields["CCABE09"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe10);
        //MiReport.DataDefinition.FormulaFields["CCABE10"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe11);
        //MiReport.DataDefinition.FormulaFields["CCABE11"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe12);
        //MiReport.DataDefinition.FormulaFields["CCABE12"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe13);
        //MiReport.DataDefinition.FormulaFields["CCABE13"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe14);
        //MiReport.DataDefinition.FormulaFields["CCABE14"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe15);
        //MiReport.DataDefinition.FormulaFields["CCABE15"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe16);
        //MiReport.DataDefinition.FormulaFields["CCABE16"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe17);
        //MiReport.DataDefinition.FormulaFields["CCABE17"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe18);
        //MiReport.DataDefinition.FormulaFields["CCABE18"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe19);
        //MiReport.DataDefinition.FormulaFields["CCABE19"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe20);
        //MiReport.DataDefinition.FormulaFields["CCABE20"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe21);
        //MiReport.DataDefinition.FormulaFields["CCABE21"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe22);
        //MiReport.DataDefinition.FormulaFields["CCABE22"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe23);
        //MiReport.DataDefinition.FormulaFields["CCABE23"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe24);
        //MiReport.DataDefinition.FormulaFields["CCABE24"].Text = "'" + campotraducido + "'";
        //campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe25);
        //MiReport.DataDefinition.FormulaFields["CCABE25"].Text = "'" + campotraducido + "'";

        //// Div2 no aparece si todos tienen cero
        //if (Args0[1] == "S")
        //{
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe26);
        //    MiReport.DataDefinition.FormulaFields["CCABE26"].Text = "'" + campotraducido + "'";
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe27);
        //    MiReport.DataDefinition.FormulaFields["CCABE27"].Text = "'" + campotraducido + "'";
        //}
        //// Div3 no aparece si todos tienen cero
        //if (Args0[2] == "S")
        //{
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe28);
        //    MiReport.DataDefinition.FormulaFields["CCABE28"].Text = "'" + campotraducido + "'";
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe29);
        //    MiReport.DataDefinition.FormulaFields["CCABE29"].Text = "'" + campotraducido + "'";
        //}
        //// Div4 no aparece si todos tienen cero
        //if (Args0[3] == "S")
        //{
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe30);
        //    MiReport.DataDefinition.FormulaFields["CCABE30"].Text = "'" + campotraducido + "'";
        //    campotraducido = _elM.Traduce(_mn, datosexcel[0].Ccabe31);
        //    MiReport.DataDefinition.FormulaFields["CCABE31"].Text = "'" + campotraducido + "'";
        //}

        //datosexcel = datosexcel.OrderBy(x => x.Cabe01).ThenBy(x => x.Cabe02).ThenBy(x => x.Cabe03).ThenBy(x => x.Cabe04).ThenBy(x => x.Cabe05).ToList();
        //MiReport.SetDataSource(datosexcel);

        //Response.Buffer = false;
        //Response.ClearContent();
        //Response.ClearHeaders();

        //MiReport.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.ExcelRecord, Response, true, _elM.Traduce(_mn, "Trabajadores"));

    }

    //[WebMethod]
    //public static List<int> IncidenciasEnFecha(int TrabId)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<int> _rdo = new TrabajadoresIncPermitidas().ListaIDDeUnTrabajadorParaFicha(_mn, TrabId);
    //    return _rdo;
    //}

    //[WebMethod]
    //public static List<string> GetMarcajesGeolocalizados(int TrabId, string DesdeFecha, string HastaFecha)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    //    List<string> Rdo = new List<string>();

    //    string litwhere = " and (ll01 <> '' or ll02  <> '' or ll03  <> '' or ll04  <> '' or ll05  <> '' or ll06  <> '' or ll07 <> '' or ll08  <> '' or ll09  <> '' or ll10  <> '' or ll11  <> '' or ll12  <> '') ";
    //    litwhere += " and p_hcocab.trab_id = '" + TrabId + "' and p_hcocab.fech between '" + DesdeFecha + "' and '" + HastaFecha + "' ";

    //    List<HcoCab> ListaTodoHcoCab = new HcoCab().ListaTodoHcoCab(_mn, litwhere, null);

    //    foreach (var _esteHcoCab in ListaTodoHcoCab)
    //    {
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll01)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent1Str + "|" + _esteHcoCab.Ll01);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll02)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal1Str + "|" + _esteHcoCab.Ll02);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll03)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent2Str + "|" + _esteHcoCab.Ll03);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll04)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal2Str + "|" + _esteHcoCab.Ll04);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll05)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent3Str + "|" + _esteHcoCab.Ll05);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll06)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal3Str + "|" + _esteHcoCab.Ll06);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll07)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent4Str + "|" + _esteHcoCab.Ll07);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll08)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal4Str + "|" + _esteHcoCab.Ll08);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll09)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent5Str + "|" + _esteHcoCab.Ll09);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll10)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal5Str + "|" + _esteHcoCab.Ll10);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll11)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Ent6Str + "|" + _esteHcoCab.Ll11);
    //        if (!string.IsNullOrEmpty(_esteHcoCab.Ll12)) Rdo.Add(_esteHcoCab.FechStr + "|" + _esteHcoCab.Sal6Str + "|" + _esteHcoCab.Ll12);
    //    }

    //    return Rdo;
    //}

    //[WebMethod]
    //public static object GetTrakingGeolocalizados(int TrabId, string DesdeFecha)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    DateTime fecha = Convert.ToDateTime(DesdeFecha).Date;
    //    string litwhere = " and p_TrabajadoresRutas.trab_id = '" + TrabId + "' and CAST(p_TrabajadoresRutas.hora AS DATE) = '" + DesdeFecha + "' ";

    //    List<TrabajadoresRutas> ListaTodoHcoCab = new TrabajadoresRutas().ListaTrabRutas(_mn, litwhere).OrderBy(ord => ord.Fecha).ToList();
    //    var a = new TrabajadoresRutas().ListaTrabRutas(_mn, litwhere).OrderBy(ord => ord.Fecha).GroupBy(grp => new { grp.Fecha.Date, grp.NumRuta }).ToList();

    //    return a;
    //}

    [WebMethod]
    public static string EnviarEmailFirma(int DocumentoId, string Fichero)
    {


        return "";
    }


    //#region Excel Saldos ZFSachs
    //[WebMethod]
    //public static void ExcelSaldosZFSachs_Previo(int Anio)
    //{
    //    AnioZFSachs = Anio;
    //}

    //protected void ExcelSaldosZFSachs(object sender, EventArgs e)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    TrabajadoresCP _accesetcp = new TrabajadoresCP();
    //    string _diferentesgrupos = _accesetcp.SwitchSeccionesActivas(_mn);

    //    List<TrabajadoresCP.TrabajadoresCPCodNom> _losDatosDelPlugintmp = new List<TrabajadoresCP.TrabajadoresCPCodNom>();
    //    _losDatosDelPlugintmp = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPluginDesdeLupa"];

    //    if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL)
    //    {
    //        List<string> _TrabsIds = new List<string>();

    //        _TrabsIds = new TrabajadoresMandos().ListaMandoOResponsableEnCascada(_mn, _mn.login_datos.Trab_id);

    //        string[] Trabas = _TrabsIds.ToArray();
    //        string _where = "";

    //        if (Trabas.Count() > 0)
    //        {
    //            _where = " and c_trabajadores.id in (";
    //            foreach (string s in _TrabsIds.ToArray())
    //            {
    //                _where += s + ",";
    //            }
    //            _where = _where + ") ";
    //            _where = _where.Replace(",)", ")");
    //        }

    //        _losDatosDelPlugintmp = new TrabajadoresCP().ListaTrabajadoresCodigoYNombre(_mn, _where, "");
    //    }

    //    List<CrystalExcel> datosexcelsaldos = _accesetcp.DatosListadoSaldosZFSachs(_mn, _diferentesgrupos,
    //                                                                               _losDatosDelPlugintmp, AnioZFSachs);

    //    CrystalExcel MiFilaExcel = new CrystalExcel();
    //    StringWriter excelDoc = new StringWriter();

    //    excelDoc.WriteLine(";;;;;;;;;DISPONIBLE;;;;;DISFRUTADO;;;;;SALDO;;;;");

    //    excelDoc.WriteLine("Grupo1;" +
    //                       "Nombre1;" +
    //                       "Grupo2;" +
    //                       "Nombre2;" +
    //                       "Grupo3;" +
    //                       "Nombre3;" +
    //                       "Empresa;" +
    //                       "Trabajador;" +
    //                       "Nombre;" +
    //                       "Vacaciones;" +
    //                       "Calendario P;" +
    //                       "Calendario E;" +
    //                       "Sabado/domingo;" +
    //                       "Año Anterior;" +
    //                       "Vacaciones;" +
    //                       "Calendario P;" +
    //                       "Calendario E;" +
    //                       "Sabado/domingo; " +
    //                       "Año Anterior;" +
    //                       "Vacaciones;" +
    //                       "Calendario P;" +
    //                       "Calendario E;" +
    //                       "Sabado/domingo;" +
    //                       "Año Anterior;" +
    //                       "Saldo Total");

    //    int Registros = datosexcelsaldos.Count;
    //    foreach (CrystalExcel este in datosexcelsaldos)
    //    {
    //        //excelDoc.WriteLine(
    //        //                   este.Cabe50 + ";" +
    //        //                   este.Cabe51 + ";" +
    //        //                   este.Cabe52 + ";" +
    //        //                   este.Cabe53 + ";" +
    //        //                   este.Cabe54 + ";" +
    //        //                   este.Cabe55 + ";" +
    //        //                   este.Cabe01 + ";" +
    //        //                   este.Cabe02 + ";" +
    //        //                   este.Cabe03 + ";" +
    //        //                   // desde aqui importes
    //        //                   este.Cabe04 + " ;" +
    //        //                   este.Cabe05 + " ;" +
    //        //                   este.Cabe06 + " ;" +
    //        //                   este.Cabe07 + " ;" +
    //        //                   este.Cabe08 + " ;" +
    //        //                   este.Cabe09 + " ;" +
    //        //                   este.Cabe10 + " ;" +
    //        //                   este.Cabe11 + " ;" +
    //        //                   este.Cabe12 + " ;" +
    //        //                   este.Cabe13 + " ;" +
    //        //                   este.Cabe14 + " ;" +
    //        //                   este.Cabe15 + " ;" +
    //        //                   este.Cabe16 + " ;" +
    //        //                   este.Cabe17 + " ;" +
    //        //                   este.Cabe18 + " ;" +
    //        //                   este.Cabe19 + " ");
    //        // Sin caracter expecial
    //        excelDoc.WriteLine(
    //                           este.Cabe50 + ";" +
    //                           este.Cabe51 + ";" +
    //                           este.Cabe52 + ";" +
    //                           este.Cabe53 + ";" +
    //                           este.Cabe54 + ";" +
    //                           este.Cabe55 + ";" +
    //                           este.Cabe01 + ";" +
    //                           este.Cabe02 + ";" +
    //                           este.Cabe03 + ";" +
    //                           // desde aqui importes
    //                           este.Cabe04 + ";" +
    //                           este.Cabe05 + ";" +
    //                           este.Cabe06 + ";" +
    //                           este.Cabe07 + ";" +
    //                           este.Cabe08 + ";" +
    //                           este.Cabe09 + ";" +
    //                           este.Cabe10 + ";" +
    //                           este.Cabe11 + ";" +
    //                           este.Cabe12 + ";" +
    //                           este.Cabe13 + ";" +
    //                           este.Cabe14 + ";" +
    //                           este.Cabe15 + ";" +
    //                           este.Cabe16 + ";" +
    //                           este.Cabe17 + ";" +
    //                           este.Cabe18 + ";" +
    //                           este.Cabe19);

    //    }
    //    excelDoc.Close();

    //    System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();

    //    Response.Clear();
    //    Response.ClearContent();
    //    Response.ClearHeaders();
    //    Response.ContentEncoding = System.Text.Encoding.Unicode;
    //    Response.ContentType = "application/octet-stream";
    //    Response.AppendHeader("Content-Disposition", "attachment; filename=Saldos.csv");
    //    Response.BinaryWrite(encoding.GetBytes(excelDoc.ToString()));
    //    Response.End();
    //}



    //protected void OtroExcel()
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPlugin"];
    //    TrabajadoresCP _accesetcp = new TrabajadoresCP();
    //    string _diferentesgrupos = _accesetcp.SwitchSeccionesActivas(_mn);
    //    string[] Args0 = _diferentesgrupos.Split(new Char[] { '|' });

    //    List<CrystalExcel> datosexcel = _accesetcp.DatosListado(_mn, _diferentesgrupos,
    //                                                            LosDatosDelPlugin);


    //    CrystalExcel MiFilaExcel = new CrystalExcel();
    //    StringWriter excelDoc = new StringWriter();
    //    string[] Cabecera = new string[37];
    //    // Cabeceras del Excel
    //    Cabecera[00] = "Empresa";
    //    Cabecera[01] = "Código";
    //    Cabecera[02] = "Apellido 1";
    //    Cabecera[03] = "Apellido 2";
    //    Cabecera[04] = "Nombre";

    //    Cabecera[05] = "Sexo";
    //    Cabecera[06] = "F.Nacimiento";
    //    Cabecera[07] = "Edad";

    //    Cabecera[08] = "Teléfono 1";
    //    Cabecera[09] = "Teléfono 2";
    //    Cabecera[10] = "Email";
    //    Cabecera[11] = "Email2";
    //    Cabecera[12] = "Dni";
    //    Cabecera[13] = "Imagen";
    //    Cabecera[14] = "Domicilio";
    //    Cabecera[15] = "CP";
    //    Cabecera[16] = "Localidad";
    //    Cabecera[17] = "Provincia";
    //    Cabecera[18] = "Tarjeta 1";
    //    Cabecera[19] = "Tarjeta 2";
    //    Cabecera[20] = "Estatus";
    //    Cabecera[21] = "F.Inicio";
    //    Cabecera[22] = "F.Fin";
    //    Cabecera[23] = "Turno";
    //    Cabecera[24] = "Nombre";
    //    Cabecera[25] = "Rotar en";
    //    // Div1 no aparece si todos tienen cero
    //    if (Args0[0] == "S")
    //    {
    //        Cabecera[26] = datosexcel[0].Ccabe27;
    //        Cabecera[27] = datosexcel[0].Ccabe28;
    //    }
    //    // Div2 no aparece si todos tienen cero
    //    if (Args0[1] == "S")
    //    {
    //        Cabecera[28] = datosexcel[0].Ccabe29;
    //        Cabecera[29] = datosexcel[0].Ccabe30;
    //    }
    //    // Div3 no aparece si todos tienen cero
    //    if (Args0[2] == "S")
    //    {
    //        Cabecera[30] = datosexcel[0].Ccabe31;
    //        Cabecera[31] = datosexcel[0].Ccabe32;
    //    }
    //    // Div4 no aparece si todos tienen cero
    //    if (Args0[3] == "S")
    //    {
    //        Cabecera[32] = datosexcel[0].Ccabe33;
    //        Cabecera[33] = datosexcel[0].Ccabe34;
    //    }


    //    excelDoc.WriteLine(Cabecera[00] + ";" +
    //                       Cabecera[01] + ";" +
    //                       Cabecera[02] + ";" +
    //                       Cabecera[03] + ";" +
    //                       Cabecera[04] + ";" +

    //                       Cabecera[05] + ";" +
    //                       Cabecera[06] + ";" +
    //                       Cabecera[07] + ";" +

    //                       Cabecera[08] + ";" +
    //                       Cabecera[09] + ";" +
    //                       Cabecera[10] + ";" +
    //                       Cabecera[11] + ";" +
    //                       Cabecera[12] + ";" +
    //                       Cabecera[13] + ";" +
    //                       Cabecera[14] + ";" +
    //                       Cabecera[15] + ";" +
    //                       Cabecera[16] + ";" +
    //                       Cabecera[17] + ";" +
    //                       Cabecera[18] + ";" +
    //                       Cabecera[19] + ";" +
    //                       Cabecera[20] + ";" +
    //                       Cabecera[21] + ";" +
    //                       Cabecera[22] + ";" +
    //                       Cabecera[23] + ";" +
    //                       Cabecera[24] + ";" +
    //                       Cabecera[25] + ";" +
    //                       Cabecera[26] + ";" +
    //                       Cabecera[27] + ";" +
    //                       Cabecera[28] + ";" +
    //                       Cabecera[29] + ";" +
    //                       Cabecera[30] + ";" +
    //                       Cabecera[31] + ";" +
    //                       Cabecera[32] + ";" +
    //                       Cabecera[33] + ";" +
    //                       Cabecera[34] + ";" +
    //                       Cabecera[35] + ";" +
    //                       Cabecera[36]);

    //    int Registros = datosexcel.Count;
    //    foreach (CrystalExcel este in datosexcel.OrderBy(x => x.Cabe01).ThenBy(x => x.Cabe02).ToList())
    //    {
    //        string[,] Datos = new string[Registros, 35];
    //        int fila = 0;

    //        // Lineas del Excel
    //        Datos[fila, 00] = este.Cabe01;
    //        Datos[fila, 01] = este.Cabe02;
    //        Datos[fila, 02] = este.Cabe03;
    //        Datos[fila, 03] = este.Cabe04;
    //        Datos[fila, 04] = este.Cabe05;

    //        Datos[fila, 05] = este.Cabe06;
    //        Datos[fila, 06] = este.Cabe07;
    //        Datos[fila, 07] = este.Cabe08;

    //        Datos[fila, 08] = este.Cabe09;
    //        Datos[fila, 09] = este.Cabe10;
    //        Datos[fila, 10] = este.Cabe11;
    //        Datos[fila, 11] = este.Cabe12;
    //        Datos[fila, 12] = este.Cabe13;
    //        Datos[fila, 13] = este.Cabe14;
    //        Datos[fila, 14] = este.Cabe15;
    //        Datos[fila, 15] = este.Cabe16;
    //        Datos[fila, 16] = este.Cabe17;
    //        Datos[fila, 17] = este.Cabe18;
    //        Datos[fila, 18] = este.Cabe19;
    //        Datos[fila, 19] = este.Cabe20;
    //        Datos[fila, 20] = este.Cabe21;
    //        Datos[fila, 21] = este.Cabe22;
    //        Datos[fila, 22] = este.Cabe23;
    //        Datos[fila, 23] = este.Cabe24;
    //        Datos[fila, 24] = este.Cabe25;

    //        Datos[fila, 25] = este.Cabe26.Replace(";", " ");

    //        Datos[fila, 26] = este.Cabe27;
    //        Datos[fila, 27] = este.Cabe28;
    //        Datos[fila, 28] = este.Cabe29;
    //        Datos[fila, 29] = este.Cabe30;
    //        Datos[fila, 30] = este.Cabe31;
    //        Datos[fila, 31] = este.Cabe32;
    //        Datos[fila, 32] = este.Cabe33;
    //        Datos[fila, 33] = este.Cabe34;

    //        excelDoc.WriteLine(Datos[fila, 00] + ";" +
    //                           Datos[fila, 01] + ";" +
    //                           Datos[fila, 02] + ";" +
    //                           Datos[fila, 03] + ";" +
    //                           Datos[fila, 04] + ";" +
    //                           Datos[fila, 05] + ";" +
    //                           Datos[fila, 06] + ";" +
    //                           Datos[fila, 07] + ";" +
    //                           Datos[fila, 08] + ";" +
    //                           Datos[fila, 09] + ";" +
    //                           Datos[fila, 10] + ";" +
    //                           Datos[fila, 11] + ";" +
    //                           Datos[fila, 12] + ";" +
    //                           Datos[fila, 13] + ";" +
    //                           Datos[fila, 14] + ";" +
    //                           Datos[fila, 15] + ";" +
    //                           Datos[fila, 16] + ";" +
    //                           Datos[fila, 17] + ";" +
    //                           Datos[fila, 18] + ";" +
    //                           Datos[fila, 19] + ";" +
    //                           Datos[fila, 20] + ";" +
    //                           Datos[fila, 21] + ";" +
    //                           Datos[fila, 22] + ";" +
    //                           Datos[fila, 23] + ";" +
    //                           Datos[fila, 24] + ";" +
    //                           Datos[fila, 25] + ";" +
    //                           Datos[fila, 26] + ";" +
    //                           Datos[fila, 27] + ";" +
    //                           Datos[fila, 28] + ";" +
    //                           Datos[fila, 29] + ";" +
    //                           Datos[fila, 30] + ";" +
    //                           Datos[fila, 31] + ";" +
    //                           Datos[fila, 32] + ";" +
    //                           Datos[fila, 33] + ";" +
    //                           Datos[fila, 34]);
    //        fila += 1;
    //    }
    //    excelDoc.Close();

    //    System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();

    //    Response.Clear();
    //    Response.ClearContent();
    //    Response.ClearHeaders();
    //    Response.ContentEncoding = System.Text.Encoding.Unicode;
    //    Response.ContentType = "application/octet-stream";
    //    Response.AppendHeader("Content-Disposition", "attachment; filename=Trabajadores.csv");
    //    Response.BinaryWrite(encoding.GetBytes(excelDoc.ToString()));
    //    Response.End();
    //}

    //[WebMethod]
    //public static string OtroExceNuevo()
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<TrabajadoresCP.TrabajadoresCPCodNom> LosDatosDelPlugin = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPlugin"];
    //    if (LosDatosDelPlugin.Count == 0) { return ""; }

    //    string _diferentesgrupos = new TrabajadoresCP().SwitchSeccionesActivas(_mn);
    //    string[] Args0 = _diferentesgrupos.Split(new Char[] { '|' });
    //    string _hastacolumna1 = "A1:Z1"; string _hastacolumna2 = "Z1:Z1";
    //    if (Args0[1] == "S")
    //    {
    //        _hastacolumna1 = "A1:AA1"; _hastacolumna2 = "Z1:AA1";
    //    }
    //    if (Args0[2] == "S")
    //    {
    //        _hastacolumna1 = "A1:AB1"; _hastacolumna2 = "Z1:AB1";
    //    }
    //    if (Args0[3] == "S")
    //    {
    //        _hastacolumna1 = "A1:AC1"; _hastacolumna2 = "Z1:AC1";
    //    }
    //    if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // Solo IrizarEM
    //    {
    //        _hastacolumna1 = "A1:AD1"; _hastacolumna2 = "Z1:AD1";
    //    }

    //    List<TrabajadoresCP.ExcelTrabs> datosexcel = new TrabajadoresCP().DatosListadoExcel(_mn, _diferentesgrupos, LosDatosDelPlugin);
    //    int _numerolineas = datosexcel.Count() + 1;

    //    using (var p = new ExcelPackage())
    //    {

    //        var ws = p.Workbook.Worksheets.Add("TRABAJADORES");

    //        ws.Cells["A1"].Value = "Empresa";
    //        ws.Cells["B1"].Value = "Código";
    //        ws.Cells["C1"].Value = "Nombre";
    //        ws.Cells["D1"].Value = "Sexo";
    //        ws.Cells["E1"].Value = "F.Nacimiento";
    //        ws.Cells["F1"].Value = "Edad";
    //        ws.Cells["G1"].Value = "Teléfono 1";
    //        ws.Cells["H1"].Value = "Teléfono 2";
    //        ws.Cells["I1"].Value = "Teléfono Empresa";
    //        ws.Cells["J1"].Value = "Teléfono Emergencias";
    //        ws.Cells["K1"].Value = "Email";
    //        ws.Cells["L1"].Value = "Email2";
    //        ws.Cells["M1"].Value = "Dni";
    //        ws.Cells["N1"].Value = "Domicilio";
    //        ws.Cells["O1"].Value = "CP";
    //        ws.Cells["P1"].Value = "Localidad";
    //        ws.Cells["Q1"].Value = "Provincia";
    //        ws.Cells["R1"].Value = "Carnet y Fecha";
    //        ws.Cells["S1"].Value = "Pasaporte y Fecha";
    //        ws.Cells["T1"].Value = "Tarjetas";
    //        if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // Solo IrizarEM
    //        {
    //            ws.Cells["T1"].Value = "Tarjetas y Terminales";
    //        }
    //        ws.Cells["U1"].Value = "Estatus";
    //        ws.Cells["V1"].Value = "F.Inicio";
    //        ws.Cells["W1"].Value = "F.Fin";
    //        ws.Cells["X1"].Value = "Calendario";
    //        ws.Cells["Y1"].Value = "Rotar en";
    //        if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // Solo IrizarEM
    //        {
    //            ws.Cells["Z1"].Value = "Puesto";
    //            ws.Cells["AA1"].Value = "Ubicación";

    //            ws.Cells["AB1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo1;
    //            if (Args0[1] == "S")
    //            {
    //                ws.Cells["AC1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo2;
    //            }
    //            if (Args0[2] == "S")
    //            {
    //                ws.Cells["AD1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo3;
    //            }
    //        }
    //        else
    //        {
    //            if (_mn.login_datos.instalacion_datos.IdInstalacion == 133) // Solo Irizar
    //            {
    //                ws.Cells["Z1"].Value = "Puesto";
    //            }
    //            else
    //            {
    //                // el resto
    //                ws.Cells["Z1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo1;
    //                if (Args0[1] == "S")
    //                {
    //                    ws.Cells["AA1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo2;
    //                }
    //                if (Args0[2] == "S")
    //                {
    //                    ws.Cells["AB1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo3;
    //                }
    //                if (Args0[3] == "S")
    //                {
    //                    ws.Cells["AC1"].Value = _mn.login_datos.instalacion_datos.NombreGrupo4;
    //                }
    //            }
    //        }

    //        using (var range = ws.Cells[_hastacolumna1])
    //        {
    //            range.Style.VerticalAlignment = ExcelVerticalAlignment.Bottom;
    //            range.Style.Font.Bold = true;
    //            range.Style.Font.Size = 12;
    //            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.BorderAround(ExcelBorderStyle.Thick);
    //            range.AutoFilter = true;
    //        }
    //        using (var range = ws.Cells["A1:C1"])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.Beige);
    //            range.Style.Font.Color.SetColor(Color.Black);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }
    //        using (var range = ws.Cells["D1:S1"])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.Orange);
    //            range.Style.Font.Color.SetColor(Color.Black);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }
    //        using (var range = ws.Cells["T1:Y1"])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
    //            range.Style.Font.Color.SetColor(Color.Black);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }
    //        using (var range = ws.Cells[_hastacolumna2])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.Black);
    //            range.Style.Font.Color.SetColor(Color.White);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }

    //        Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
    //        using (var range = ws.Cells["E2:E" + _numerolineas])
    //        {
    //            range.Style.Numberformat.Format = System.Globalization.DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
    //            range.Style.Numberformat.Format = "DD/MM/YYYY";
    //        }
    //        using (var range = ws.Cells["V2:W" + _numerolineas])
    //        {
    //            range.Style.Numberformat.Format = System.Globalization.DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
    //            range.Style.Numberformat.Format = "DD/MM/YYYY";
    //        }

    //        int _fila = 2;
    //        foreach (TrabajadoresCP.ExcelTrabs _cad in datosexcel)
    //        {
    //            if (string.IsNullOrEmpty(_cad.A) == false) { ws.Cells["A" + _fila.ToString()].Value = _cad.A; }
    //            if (string.IsNullOrEmpty(_cad.B) == false) { ws.Cells["B" + _fila.ToString()].Value = _cad.B; }
    //            if (string.IsNullOrEmpty(_cad.C) == false) { ws.Cells["C" + _fila.ToString()].Value = _cad.C; }
    //            if (string.IsNullOrEmpty(_cad.D) == false) { ws.Cells["D" + _fila.ToString()].Value = _cad.D; }
    //            if (_cad.E != DateTime.MinValue) { ws.Cells["E" + _fila.ToString()].Value = _cad.E; }
    //            if (_cad.F > 0) { ws.Cells["F" + _fila.ToString()].Value = _cad.F; }
    //            if (string.IsNullOrEmpty(_cad.G) == false) { ws.Cells["G" + _fila.ToString()].Value = _cad.G; }
    //            if (string.IsNullOrEmpty(_cad.H) == false) { ws.Cells["H" + _fila.ToString()].Value = _cad.H; }
    //            if (string.IsNullOrEmpty(_cad.I) == false) { ws.Cells["I" + _fila.ToString()].Value = _cad.I; }
    //            if (string.IsNullOrEmpty(_cad.J) == false) { ws.Cells["J" + _fila.ToString()].Value = _cad.J; }
    //            if (string.IsNullOrEmpty(_cad.K) == false) { ws.Cells["K" + _fila.ToString()].Value = _cad.K; }
    //            if (string.IsNullOrEmpty(_cad.L) == false) { ws.Cells["L" + _fila.ToString()].Value = _cad.L; }
    //            if (string.IsNullOrEmpty(_cad.M) == false) { ws.Cells["M" + _fila.ToString()].Value = _cad.M; }
    //            if (string.IsNullOrEmpty(_cad.N) == false) { ws.Cells["N" + _fila.ToString()].Value = _cad.N; }
    //            if (string.IsNullOrEmpty(_cad.O) == false) { ws.Cells["O" + _fila.ToString()].Value = _cad.O; }
    //            if (string.IsNullOrEmpty(_cad.P) == false) { ws.Cells["P" + _fila.ToString()].Value = _cad.P; }
    //            if (string.IsNullOrEmpty(_cad.Q) == false) { ws.Cells["Q" + _fila.ToString()].Value = _cad.Q; }
    //            if (string.IsNullOrEmpty(_cad.R) == false) { ws.Cells["R" + _fila.ToString()].Value = _cad.R; }
    //            if (string.IsNullOrEmpty(_cad.S) == false) { ws.Cells["S" + _fila.ToString()].Value = _cad.S; }
    //            if (string.IsNullOrEmpty(_cad.T) == false) { ws.Cells["T" + _fila.ToString()].Value = _cad.T; }
    //            if (string.IsNullOrEmpty(_cad.U) == false) { ws.Cells["U" + _fila.ToString()].Value = _cad.U; }
    //            if (_cad.V != DateTime.MinValue) { ws.Cells["V" + _fila.ToString()].Value = _cad.V; }
    //            if (_cad.W != DateTime.MinValue) { ws.Cells["W" + _fila.ToString()].Value = _cad.W; }
    //            if (string.IsNullOrEmpty(_cad.X) == false) { ws.Cells["X" + _fila.ToString()].Value = _cad.X; }
    //            if (string.IsNullOrEmpty(_cad.Y) == false) { ws.Cells["Y" + _fila.ToString()].Value = _cad.Y; }
    //            if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // Solo IrizarEM
    //            {
    //                if (string.IsNullOrEmpty(_cad.AD) == false) { ws.Cells["Z" + _fila.ToString()].Value = _cad.AD; }
    //                if (string.IsNullOrEmpty(_cad.AE) == false) { ws.Cells["AA" + _fila.ToString()].Value = _cad.AE; }
    //                if (string.IsNullOrEmpty(_cad.Z) == false) { ws.Cells["AB" + _fila.ToString()].Value = _cad.Z; }
    //                if (string.IsNullOrEmpty(_cad.AA) == false) { ws.Cells["AC" + _fila.ToString()].Value = _cad.AA; }
    //                if (string.IsNullOrEmpty(_cad.AB) == false) { ws.Cells["AD" + _fila.ToString()].Value = _cad.AB; }
    //            }
    //            else
    //            {
    //                if (_mn.login_datos.instalacion_datos.IdInstalacion == 133) // Solo Irizar
    //                {
    //                    if (string.IsNullOrEmpty(_cad.AD) == false) { ws.Cells["Z" + _fila.ToString()].Value = _cad.AD; }
    //                }
    //                else
    //                {
    //                    if (string.IsNullOrEmpty(_cad.Z) == false) { ws.Cells["Z" + _fila.ToString()].Value = _cad.Z; }
    //                    if (string.IsNullOrEmpty(_cad.AA) == false) { ws.Cells["AA" + _fila.ToString()].Value = _cad.AA; }
    //                    if (string.IsNullOrEmpty(_cad.AB) == false) { ws.Cells["AB" + _fila.ToString()].Value = _cad.AB; }
    //                    if (string.IsNullOrEmpty(_cad.AC) == false) { ws.Cells["AC" + _fila.ToString()].Value = _cad.AC; }
    //                }
    //            }
    //            _fila++;
    //        }

    //        ws.Cells.AutoFitColumns(0);

    //        string _rutaTmpUsuario = new Documentos().ComprobarRutaParaDocumentos(_mn.login_datos.instalacion_datos.RutaTmp,
    //                                                                              _mn.login_datos.instalacion_datos.IdInstalacion,
    //                                                                              _mn.login_datos.Identificador,
    //                                                                              -1);
    //        //Save the new workbook. We haven't specified the filename so use the Save as method.
    //        p.SaveAs(new FileInfo(_rutaTmpUsuario + @"\ExcelTrabs.xlsx"));
    //    }
    //    return "";
    //}

    //#endregion

    //#region Excel Saldos ZFSachs Pamplona
    //[WebMethod]
    //public static void ExcelSaldosZFSachsPam_Previo(int Anio)
    //{
    //    AnioZFSachs = Anio;
    //}

    //protected void ExcelSaldosZFSachsPam(object sender, EventArgs e)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    TrabajadoresCP _accesetcp = new TrabajadoresCP();
    //    string _diferentesgrupos = _accesetcp.SwitchSeccionesActivas(_mn);

    //    List<TrabajadoresCP.TrabajadoresCPCodNom> _losDatosDelPlugintmp = new List<TrabajadoresCP.TrabajadoresCPCodNom>();
    //    _losDatosDelPlugintmp = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPluginDesdeLupa"];

    //    if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL)
    //    {
    //        List<string> _TrabsIds = new List<string>();

    //        _TrabsIds = new TrabajadoresMandos().ListaMandoOResponsableEnCascada(_mn, _mn.login_datos.Trab_id);

    //        string[] Trabas = _TrabsIds.ToArray();
    //        string _where = "";

    //        if (Trabas.Count() > 0)
    //        {
    //            _where = " and c_trabajadores.id in (";
    //            foreach (string s in _TrabsIds.ToArray())
    //            {
    //                _where += s + ",";
    //            }
    //            _where = _where + ") ";
    //            _where = _where.Replace(",)", ")");
    //        }

    //        _losDatosDelPlugintmp = new TrabajadoresCP().ListaTrabajadoresCodigoYNombre(_mn, _where, "");
    //    }

    //    List<HcoLin> _hcoa1deEnero = new HcoLin().Get_ListaHcoLinTrab(_mn, -1, Convert.ToDateTime("01/01/" + AnioZFSachs));

    //    List<CrystalExcel> datosexcelsaldos = new List<CrystalExcel>();
    //    foreach (TrabajadoresCP.TrabajadoresCPCodNom _cada in _losDatosDelPlugintmp)
    //    {
    //        List<ZFPamp.RdoSaldos> _unoauno = new ZFPamp().Cal_SaldosTrabajadorZFPam(_mn, _cada.Id, AnioZFSachs, _hcoa1deEnero, Convert.ToDateTime("01/01/" + AnioZFSachs), Convert.ToDateTime("31/12/" + AnioZFSachs));
    //        CrystalExcel _lis = new CrystalExcel();
    //        _lis.Cabe01 = _cada.Empresa;
    //        _lis.Cabe02 = _cada.Codigo;
    //        _lis.Cabe03 = _cada.ApellidosYNombre;

    //        _lis.Cabe04 = _unoauno[0].SaldoInicial.Replace(" horas", ""); // Horas
    //        _lis.Cabe05 = _unoauno[3].SaldoInicial.Replace(" días", ""); // Vacaciones
    //        _lis.Cabe06 = _unoauno[4].SaldoInicial.Replace(" días", ""); // Quinquenio Años anteriores
    //        _lis.Cabe07 = _unoauno[5].SaldoInicial.Replace(" días", ""); // Quinquenios
    //        _lis.Cabe08 = _unoauno[6].SaldoInicial.Replace(" días", ""); // Convenio Año anterior
    //        _lis.Cabe09 = _unoauno[7].SaldoInicial.Replace(" días", ""); // Convenio

    //        _lis.Cabe10 = _unoauno[0].SaldoDisfrutado.Replace(" horas", ""); // Horas
    //        _lis.Cabe11 = _unoauno[1].SaldoDisfrutado.Replace(" horas", ""); // Horas Obligadas
    //        _lis.Cabe12 = _unoauno[2].SaldoDisfrutado.Replace(" horas", ""); // Horas Recuperadas
    //        _lis.Cabe13 = _unoauno[3].SaldoDisfrutado.Replace(" días", ""); // Vacaciones
    //        _lis.Cabe14 = _unoauno[4].SaldoDisfrutado.Replace(" días", ""); // Quinquenio Años anteriores
    //        _lis.Cabe15 = _unoauno[5].SaldoDisfrutado.Replace(" días", ""); // Quinquenios
    //        _lis.Cabe16 = _unoauno[6].SaldoDisfrutado.Replace(" días", ""); // Convenio Año anterior
    //        _lis.Cabe17 = _unoauno[7].SaldoObligadoAlza.Replace(" días", ""); // Convenio
    //        _lis.Cabe18 = _unoauno[7].SaldoObligadoBaja.Replace(" días", ""); // D.Obligado
    //        _lis.Cabe20 = _unoauno[8].SaldoDisfrutado.Replace(" horas", ""); // Medico o Acompanante

    //        _lis.Cabe21 = _unoauno[0].SaldoDias.Replace(" horas", ""); // Horas
    //        _lis.Cabe22 = _unoauno[1].SaldoDias.Replace(" horas", ""); // Horas Obligadas
    //        _lis.Cabe23 = _unoauno[2].SaldoDias.Replace(" horas", ""); // Horas Recuperadas
    //        _lis.Cabe24 = _unoauno[3].SaldoDias.Replace(" días", ""); // Vacaciones
    //        _lis.Cabe25 = _unoauno[4].SaldoDias.Replace(" días", ""); // Quinquenio Años anteriores
    //        _lis.Cabe26 = _unoauno[5].SaldoDias.Replace(" días", ""); // Quinquenios 
    //        _lis.Cabe27 = _unoauno[6].SaldoDias.Replace(" días", ""); // Convenio Año anterior
    //        _lis.Cabe28 = _unoauno[7].SaldoDias.Replace(" días", ""); // Convenio Año actual
    //        datosexcelsaldos.Add(_lis);
    //    }

    //    //List<CrystalExcel> datosexcelsaldos = _accesetcp.DatosListadoSaldosZFSachsPam(_mn, _diferentesgrupos,
    //    //                                                                              _losDatosDelPlugintmp, AnioZFSachs);

    //    CrystalExcel MiFilaExcel = new CrystalExcel();
    //    StringWriter excelDoc = new StringWriter();

    //    excelDoc.WriteLine(";;;SALDO INICIAL;;;;;;CONSUMIDO;;;;;;;;;;;PDTE.DISFRUTE;;;;");

    //    excelDoc.WriteLine("Empresa;" +
    //                       "Trabajador;" +
    //                       "Nombre;" +
    //                       // Saldos Inciales
    //                       "Horas;" +
    //                       "Vacaciones;" +
    //                       "Qu.Anterior;" +
    //                       "Qu.Actual;" +
    //                       "Co.Anterior;" +
    //                       "Co.Actual;" +
    //                       // Consumido
    //                       "Horas;" +
    //                       "Horas Obligadas;" +
    //                       "Horas Recuperadas;" +
    //                       "Vacaciones;" +
    //                       "Qu.Anterior;" +
    //                       "Qu.Actual;" +
    //                       "Co.Anterior;" +
    //                       "Co.Act.Alza;" +
    //                       "Co.Act.Baja;" +
    //                       "D.Obligado;" +
    //                       "Médico;" +
    //                       // Pendiente
    //                       "Horas;" +
    //                       "Horas Obligadas;" +
    //                       "Horas Recuperadas;" +
    //                       "Vacaciones;" +
    //                       "Qu.Anterior;" +
    //                       "Qu.Actual;" +
    //                       "Co.Anterior;" +
    //                       "Co.Act.Alza");

    //    int Registros = datosexcelsaldos.Count;
    //    foreach (CrystalExcel este in datosexcelsaldos)
    //    {
    //        excelDoc.WriteLine(
    //                           este.Cabe01 + ";" +
    //                           este.Cabe02 + ";" +
    //                           este.Cabe03 + ";" +
    //                           // Saldos Inciales
    //                           este.Cabe04 + ";" +
    //                           este.Cabe05 + ";" +
    //                           este.Cabe06 + ";" +
    //                           este.Cabe07 + ";" +
    //                           este.Cabe08 + ";" +
    //                           este.Cabe09 + ";" +
    //                           // Consumido
    //                           este.Cabe10 + ";" +
    //                           este.Cabe11 + ";" +
    //                           este.Cabe12 + ";" +
    //                           este.Cabe13 + ";" +
    //                           este.Cabe14 + ";" +
    //                           este.Cabe15 + ";" +
    //                           este.Cabe16 + ";" +
    //                           este.Cabe17 + ";" +
    //                           este.Cabe18 + ";" +
    //                           este.Cabe19 + ";" +
    //                           este.Cabe20 + ";" +

    //                           este.Cabe21 + ";" +
    //                           este.Cabe22 + ";" +
    //                           este.Cabe23 + ";" +
    //                           este.Cabe24 + ";" +
    //                           este.Cabe25 + ";" +
    //                           este.Cabe26 + ";" +
    //                           este.Cabe27 + ";" +
    //                           este.Cabe28 + ";" +
    //                           este.Cabe29);

    //    }
    //    excelDoc.Close();

    //    System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();

    //    Response.Clear();
    //    Response.ClearContent();
    //    Response.ClearHeaders();
    //    Response.ContentEncoding = System.Text.Encoding.Unicode;
    //    Response.ContentType = "application/octet-stream";
    //    Response.AppendHeader("Content-Disposition", "attachment; filename=Saldos.csv");
    //    Response.BinaryWrite(encoding.GetBytes(excelDoc.ToString()));
    //    Response.End();
    //}
    //#endregion

    //[WebMethod]
    //public static List<IncidenciaDiaValor> ModalClickTraba(int eltrab, int ano, int mes, int inci)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    List<IncidenciaMesValor> prueba = new HcoLin().Get_IncidenciasAnualesMesAMesUnTrabajador(
    //                                                  _mn,
    //                                                  -1,
    //                                                  eltrab.ToString(), eltrab.ToString(),
    //                                                  "N",
    //                                                  ano,
    //                                                  1,
    //                                                  12,
    //                                                  "01/01/" + ano,
    //                                                  "31/12/" + ano,
    //                                                  "A",
    //                                                  false,
    //                                                  false,
    //                                                  false,
    //                                                  null,
    //                                                  null,
    //                                                  null,
    //                                                  "", "");


    //    Incidencias _esta = new Incidencias();
    //    List<Incidencias> ListaIncidencias = new List<Incidencias>();
    //    ListaIncidencias = _esta.Get_ListaIncidencias(_mn, -1, -1);

    //    Incidencias Incidencia = ListaIncidencias.Find(x => x.Incidencia == inci);

    //    HcoLin _este = new HcoLin();
    //    return _este.Get_IncidenciasFechasMesUnTrabajador(_mn, prueba, eltrab, ano, mes, Incidencia, null);
    //}

    //[WebMethod]
    //public static AcumuladosActDia ComprobarTopesInci(int CodInci)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    //HcoCab _HcoCabSeleccionado = (HcoCab)HttpContext.Current.Session["_HcoCabSeleccionado"];

    //    //try
    //    //{
    //    //    AcumuladosActDia _este = _HcoCabSeleccionado.LosTopes.Find(x => x.Inci_Codigo == CodInci);
    //    //    if (_este != null)
    //    //    {
    //    //        //ReestableceTopesIncidencia(CodInci);
    //    //        return _este;
    //    //    }
    //    //}
    //    //catch { }

    //    return null;
    //}


    public class ExcelSGVolcado
    {
        public int A { get; set; }
        public string B { get; set; }
        public string C { get; set; }
        public string D { get; set; }
        public decimal E { get; set; }
        public decimal F { get; set; }
        public decimal G { get; set; }
    }

    //[WebMethod]
    //public static string ExcelSaldosGen(int Agno)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    //    List<TrabajadoresCP.TrabajadoresCPCodNom> _losDatosDelPlugintmp = new List<TrabajadoresCP.TrabajadoresCPCodNom>();
    //    _losDatosDelPlugintmp = (List<TrabajadoresCP.TrabajadoresCPCodNom>)HttpContext.Current.Session["LosDatosDelPluginDesdeLupa"];


    //    string _litwhereAccesoComoResponsable = "";
    //    if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL)
    //    {
    //        if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S" || _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "S" || _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "S")
    //        {
    //            _litwhereAccesoComoResponsable = " and c_trabajadores.empresa_id = " + _mn.login_datos.DatosLogin.Empresa + " ";
    //        }
    //        else
    //        {
    //            if (_mn.login_datos.TIENEPERSONASASUCARGO == "S" || _mn.login_datos.TIENEPERSONASASUCARGO_SOLOCONSULTA == "S")
    //            {
    //                _litwhereAccesoComoResponsable = " and c_trabajadores.id in (" + _mn.login_datos.Trab_id + ",";
    //                List<TrabajadoresAdmin> _listaTrabAdmin = new List<TrabajadoresAdmin>();
    //                foreach (TrabDiv1Nombre _este in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(
    //                                                                         _mn,
    //                                                                         "S",
    //                                                                         "S",
    //                                                                         "S",
    //                                                                         _mn.login_datos.Trab_id, "N"))
    //                {
    //                    _litwhereAccesoComoResponsable += _este.TrabId + ",";
    //                }
    //                _litwhereAccesoComoResponsable = _litwhereAccesoComoResponsable + ") ";
    //                _litwhereAccesoComoResponsable = _litwhereAccesoComoResponsable.Replace(",)", ")");
    //            }
    //            else
    //            {
    //                _litwhereAccesoComoResponsable = " and c_trabajadores.id = '" + _mn.login_datos.Trab_id + "' ";
    //            }
    //        }
    //    }

    //    List<HcoLin> _hcoa1deEnero = new HcoLin().Get_ListaHcoLinTrab(_mn, -1, Convert.ToDateTime("01/01/" + Agno));
    //    DateTime _desdef = new DateTime(Agno, 1, 1, 0, 0, 0); DateTime _hastaf = new DateTime(Agno, 12, 31, 0, 0, 0);
    //    List<HcoLin> _hcolinentero = new HcoLin().Get_ListaHcoLin(_mn, " and p_hcocab.fech > '" + _desdef.AddDays(-1) + "' and p_hcocab.fech < '" + _hastaf.AddDays(1) + "' ",
    //                                                                   " and p_hcolin.fech > '" + _desdef.AddDays(-1) + "' and p_hcolin.fech < '" + _hastaf.AddDays(1) + "' ", 
    //                                                                   null);
    //    List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, _litwhereAccesoComoResponsable);
    //    List<ZFPamp.RdoSaldos> _lossaldos = new Ampo().Cal_SaldosTrabajadorGeneral(_mn, Agno, _hcoa1deEnero, Convert.ToDateTime("01/01/" + AnioZFSachs), Convert.ToDateTime("31/12/" + Agno), _hcolinentero, _lostrab, -1);

    //    List<ExcelSGVolcado> datosexcelsaldos = new List<ExcelSGVolcado>();
    //    foreach (TrabajadoresCP _cada in _lostrab)
    //    {
    //        List<ZFPamp.RdoSaldos> _unoauno = _lossaldos.FindAll(x => x.TrabId == _cada.Id);
    //        int _i = 0;
    //        while (_i <= _unoauno.Count - 1)
    //        { 
    //            ExcelSGVolcado _lis = new ExcelSGVolcado();
    //            _lis.A = Agno;
    //            _lis.B = _cada.CodigoEmpresa;
    //            _lis.C = _cada.CodigoyApellidosyNombre;
    //            _lis.D = _unoauno[_i].NombreInci;
    //            _lis.E = 0; if (string.IsNullOrEmpty(_unoauno[_i].SaldoInicial) == false) { _lis.E = Convert.ToDecimal(_unoauno[_i].SaldoInicial.Replace(" días", "").Replace(" horas", "")); }
    //            _lis.F = 0; if (string.IsNullOrEmpty(_unoauno[_i].SaldoDisfrutado) == false) { _lis.F = Convert.ToDecimal(_unoauno[_i].SaldoDisfrutado.Replace(" días", "").Replace(" horas", "")); }
    //            _lis.G = 0; if (string.IsNullOrEmpty(_unoauno[_i].SaldoDias) == false) { _lis.G = Convert.ToDecimal(_unoauno[_i].SaldoDias.Replace(" días", "").Replace(" horas", "")); }
    //            datosexcelsaldos.Add(_lis);
    //            _i+=1;
    //        }
    //    }

    //    int _numerolineas = 0;
    //    using (var p = new ExcelPackage())
    //    {
    //        _numerolineas = datosexcelsaldos.Count() + 1;

    //        var ws = p.Workbook.Worksheets.Add("GRUPOS");

    //        ws.Cells["A1"].Value = "AÑO";
    //        ws.Cells["B1"].Value = "EMPRESA";
    //        ws.Cells["C1"].Value = "TRABAJADOR";
    //        ws.Cells["D1"].Value = "INCIDENCIA";
    //        ws.Cells["E1"].Value = "INCIAL";
    //        ws.Cells["F1"].Value = "DISFRUTADO";
    //        ws.Cells["G1"].Value = "SALDO";

    //        using (var range = ws.Cells["A1:G1"])
    //        {
    //            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    //            range.Style.Font.Bold = true;
    //            range.Style.Font.Size = 12;
    //            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    //            range.Style.Border.BorderAround(ExcelBorderStyle.Thick);
    //            range.AutoFilter = true;
    //        }

    //        using (var range = ws.Cells["A1:C1"])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.Orange);
    //            range.Style.Font.Color.SetColor(Color.Black);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }
    //        using (var range = ws.Cells["D1:G1"])
    //        {
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
    //            range.Style.Font.Color.SetColor(Color.Black);
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //        }


    //        Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
    //        using (var range = ws.Cells["A2:A" + _numerolineas])
    //        {
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
    //            range.Style.Numberformat.Format = "0";
    //        }
    //        using (var range = ws.Cells["B2:D" + _numerolineas])
    //        {
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    //            range.Style.Numberformat.Format = "@";
    //        }
    //        using (var range = ws.Cells["E2:G" + _numerolineas])
    //        {
    //            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
    //            range.Style.Numberformat.Format = "0.00";
    //        }

    //        int _fila = 2;
    //        foreach (ExcelSGVolcado _cad in datosexcelsaldos)
    //        {
    //            if (_cad.A != 0) { ws.Cells["A" + _fila.ToString()].Value = _cad.A; }
    //            if (string.IsNullOrEmpty(_cad.B) == false) { ws.Cells["B" + _fila.ToString()].Value = _cad.B; }
    //            if (string.IsNullOrEmpty(_cad.C) == false) { ws.Cells["C" + _fila.ToString()].Value = _cad.C; }
    //            if (string.IsNullOrEmpty(_cad.D) == false) { ws.Cells["D" + _fila.ToString()].Value = _cad.D; }
    //            if (_cad.E != 0) { ws.Cells["E" + _fila.ToString()].Value = _cad.E; }
    //            if (_cad.F != 0) { ws.Cells["F" + _fila.ToString()].Value = _cad.F; }
    //            if (_cad.G != 0) { ws.Cells["G" + _fila.ToString()].Value = _cad.G; }
    //            _fila++;
    //        }

    //        ws.Cells.AutoFitColumns(0);

    //        string _rutaTmpUsuario = new Documentos().ComprobarRutaParaDocumentos(_mn.login_datos.instalacion_datos.RutaTmp,
    //                                                                              _mn.login_datos.instalacion_datos.IdInstalacion,
    //                                                                              _mn.login_datos.Identificador,
    //                                                                              -1);
    //        //Save the new workbook. We haven't specified the filename so use the Save as method.
    //        p.SaveAs(new FileInfo(_rutaTmpUsuario + @"\ExcelSaldos.xlsx"));

    //        return "";
    //    }
    //}
}
