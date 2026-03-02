using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using NominaWeb;
using System.IO;
using System.Drawing;
using System.Web.Services;
using System.Threading;
using ASP;
using System.Configuration;
using System.Web.Configuration;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

public partial class _DefaultBerbaHR : CoreAspBase
{
    public ManagerNomina _mn;
    public static string _RutaServer { get; set; }
    public static string _Msg { get; set; }
    public static int _InstID { get; set; }
    private string DesdeDonde
    {
        get { return Session["DesdeDonde"] == null ? null : (string)Session["DesdeDonde"]; }
        set { Session["DesdeDonde"] = value; }
    }

    private string UsuarioExterno;
    private string CalendarioAmenabar;

    public int Id { get; set; }
    public string Nombre { get; set; }
    private ProcesoMultiHilo ElProceso
    {
        get
        {
            return (ProcesoMultiHilo)this.Session["ProcEnvioDatosEconomicos"];
        }
        set
        {
            this.Session["ProcEnvioDatosEconomicos"] = value;
        }
    }

    private void Inicializar()
    {
        this.InicializarBase();
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        this.Inicializar();
        if (IsPostBack == false)
        {
            Session.Abandon();
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now);

            this.Page.Session.Clear();
            Session.Clear();
            Session.RemoveAll();
            Session.Contents.RemoveAll();
            Session.Abandon();
            MiManagerNomina = null;
            ManagerNomina.MiManager = null;

            Session["LoginOK"] = -1;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        _InstID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
        //this.Inicializar();
        if (IsPostBack == false)
        {
            string estamosEnBerba = ConfigurationManager.AppSettings["EstamosEnBerba"];
            // Si el valor no es "S" o está vacío o no existe, ocultamos el select de BBDD
            if (string.IsNullOrEmpty(estamosEnBerba) || estamosEnBerba != "S")
            {
                var select = this.FindControl("i_slctipo") as System.Web.UI.HtmlControls.HtmlSelect;
                if (select != null)
                {
                    select.Visible = false;
                }
            }

            string _usuario = System.Web.HttpContext.Current.User.Identity.Name.ToString();

            _Msg = new ManagerNomina().ControlLlave();

            this.UsuarioExterno = Request.QueryString["US"];

            //string mensaje = this.UsuarioExterno;
            //string script = string.Format("<script>console.log('{0}');</script>", mensaje);
            //litScript.Text = script;

            this.CalendarioAmenabar = "N";
            this.CalendarioAmenabar = Request.QueryString["CALEAME"];
            if (string.IsNullOrEmpty(this.UsuarioExterno) == false)
            {
                // Si es Matz-Erreka, damos de alta a los usuarios del Portal Antiguo (t_usuario) en Sliga (a_logines)
                // (usuarios fichar LIQUIDACIONES -no movil- Erreka)
                string _erreka = System.Configuration.ConfigurationManager.AppSettings["CrearLoginesErreka"].ToString();
                if (string.IsNullOrEmpty(_erreka) == false)
                {
                    string[] Separador = new string[1];
                    Separador[0] = ";";
                    string[] CamposFiltro = this.UsuarioExterno.Split(Separador, StringSplitOptions.None);
                    string _iderp = CamposFiltro[0].ToString();
                    _iderp = _iderp.Replace("001012", "001002");
                    string _menul = CamposFiltro[1].ToString();
                    string _idio = CamposFiltro[2].ToString();

                    string _logincreado = new Logines().CrearLoginesErreka_DesdeDefaultMovil("LIQUIDACIONES", _iderp, Convert.ToInt32(_menul), Convert.ToInt32(_idio));

                    Logines _recien = new Logines().LeerLogineErreka_RecienCreado(_logincreado);

                    //this.TxLoginMain.Text = _recien.Login;
                    //this.TxPassMain.Text = _recien.Contrasena;
                    this.TxLoginMain141.Text = _recien.Login;
                    this.TxPassMain141.Text = _recien.Contrasena;
                }
                else
                {
                    //this.TxLoginMain.Text = "P";
                    //this.TxPassMain.Text = "P";
                    this.TxLoginMain141.Text = "P";
                    this.TxPassMain141.Text = "P";
                }
                this.BtEntrarMain_Click(null, null);
            }
        }
        //this.TxLoginMain.Text = System.Security.Principal.WindowsIdentity.GetCurrent().Name;

        string lan = Request.QueryString["lan"];
        if (!string.IsNullOrEmpty(lan))
        {
            int _idiomaid = ManagerNomina.ID_IDIOMA_CASTELLANO;
            switch (lan)
            {
                case "ES": _idiomaid = ManagerNomina.ID_IDIOMA_CASTELLANO; break;
                case "EU": _idiomaid = ManagerNomina.ID_IDIOMA_EUSKERA; break;
                case "CA": _idiomaid = ManagerNomina.ID_IDIOMA_CATALAN; break;
                default: break;
            }
            new ParametrosGenericos().ActualizarSinMN("DEFAULT_IDIOMA", _idiomaid.ToString());
        }

        _RutaServer = Server.MapPath("~");
    }

    [WebMethod]
    public static string DefinirDestino(string Destino)
    {
        string DesdeDonde = Destino;
        HttpContext.Current.Session["DesdeDonde"] = DesdeDonde;
        return "ok";
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadores(int AltaOMod)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        ManagerNomina _este = new ManagerNomina();
        return _este.LupaTrabajadores(_mn, AltaOMod);
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadoresDH(int AltaOMod, int Desde, int Hasta, string DesdeHasta, int CodEmpresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        ManagerNomina _este = new ManagerNomina();
        return _este.LupaTrabajadoresDH(_mn, AltaOMod, Desde, Hasta, DesdeHasta, CodEmpresa);
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadoresConEmpresa(int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.Get_ListaTrabajadores(_mn, " and c_empresas.id = '" + Empresa + "' ");
    }
    //[WebMethod]
    //public static List<Notificaciones> Get_Notificaciones()
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    NotificacionesUsuario _este = new NotificacionesUsuario();
    //    return _este.ListaNotificacionesPorLogin(_mn, " and situacion = '0' and login_id = '" + _mn.login_datos.Identificador + "' ");
    //}

    //[WebMethod]
    //public static Notificaciones Get_Notificacion(int NotiId)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    NotificacionesUsuario _este = new NotificacionesUsuario();
    //    return _este.ListaNotificacionesPorLogin(_mn, " and a_NotificacionesUsuario.id = '" + NotiId + "' ")[0];
    //}

    //[WebMethod]
    //public static void NotificacionLeida(int NotiId)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    NotificacionesUsuario _este = new NotificacionesUsuario();
    //    _este.NotificaconLeida(_mn, NotiId);
    //}

    //[WebMethod]
    //public static string EnviarNotificacion(string Mensaje)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    //    string EmailDestinatario = "", _rdo = "", MensajeFinal = "";

    //    string Asunto = "AVISO DESDE PORTAL "; //

    //    try
    //    {
    //        TrabajadoresAdmin _trab = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.id = '" + _mn.login_datos.Trab_id + "' ")[0];
    //        MensajeFinal += _trab.CodEmpresa + "" + _trab.Codigo + " - " + _trab.ApellidosYNombre + " <br />";
    //        Asunto += " - " + _trab.CodEmpresa + "" + _trab.Codigo;
    //    }
    //    catch { }

    //    Asunto += " - " + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString();

    //    MensajeFinal += DateTime.Now.ToLongDateString() + " - " + DateTime.Now.ToLongTimeString() + " <br />" + Mensaje;

    //    try
    //    {
    //        EmailDestinatario = _mn.login_datos.instalacion_datos.CorreoDptoPers1 + ";" + _mn.login_datos.instalacion_datos.CorreoDptoPers2 + ";";

    //        new Notificaciones().CrearNotificacionDesdeMovil(_mn, "AVIS", _mn.login_datos.Trab_id, Asunto, MensajeFinal, EmailDestinatario);
    //    }
    //    catch (Exception ex)
    //    {
    //        _rdo = ManagerNomina._elM.Traduce(_mn, "Error en el envío");
    //    }

    //    return _rdo;
    //}

    [WebMethod]
    public static List<Documentos> Get_Documentos(int NotiId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Documentos _este = new Documentos();
        return _este.ListaMaestroDocumentos(_mn, " and c_documentos.origen = '0' and c_documentos.origen_id = '" + NotiId + "' ");
    }


    [WebMethod]
    public static List<Documentos> ListarDocumentos(string Origen, int OrigenId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<Documentos> LosDocus = new List<Documentos>();
        List<Documentos> _ListaDocumentos = new Documentos().ListaMaestroDocumentos(_mn, "and c_documentos.origen='" + Origen + "' and c_documentos.origen_id= '" + OrigenId + "' ");

        foreach (Documentos _esteDocu in _ListaDocumentos)
        {
            string RutaDocumentosCarpeta = _esteDocu.Ruta;
            string[] _adjuntos = Directory.GetFiles(RutaDocumentosCarpeta, "*.*").Select(path => Path.GetFileName(path)).ToArray();
            for (int j = 0; j < _adjuntos.Length; j++)
            {
                Documentos ElDocu = new Documentos();
                ElDocu.NombreFichero = _adjuntos[j];
                ElDocu.Nombre = _esteDocu.Nombre;
                ElDocu.Identificador = _esteDocu.Identificador;

                LosDocus.Add(ElDocu);
            }
        }

        return LosDocus;
    }

    [WebMethod]
    public static void BorrarFichero(int DocumentoId, string NombreFichero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        try
        {
            string RutaDocumentosCarpeta = new Documentos().ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + DocumentoId + "' ")[0].Ruta;

            string fichero = RutaDocumentosCarpeta + "/" + NombreFichero;

            if (System.IO.File.Exists(fichero))
            {
                System.IO.File.Delete(fichero);
            }

            if (Directory.GetFiles(RutaDocumentosCarpeta).Length == 0)
            {
                Directory.Delete(RutaDocumentosCarpeta);
                Documentos doc = new Documentos();
                doc.BorrarMaestroDocumentos(_mn, DocumentoId);
            }
        }
        catch
        {
        }
    }

    [WebMethod]
    public static string BorrarFicheroSoloDocId(int DocumentoId)
    {
        string Rdo = "";
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Documentos _accesoD = new Documentos();

        try
        {
            string RutaDocumentosCarpeta = _accesoD.ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + DocumentoId + "' ")[0].Ruta;
            string[] Documentos = Directory.GetFiles(RutaDocumentosCarpeta);

            if (File.Exists(Documentos[0]))
            {
                File.Delete(Documentos[0]);
            }

            if (Directory.GetFiles(RutaDocumentosCarpeta).Length == 0)
            {
                Directory.Delete(RutaDocumentosCarpeta);
                _accesoD.BorrarMaestroDocumentos(_mn, DocumentoId);
            }
        }
        catch
        {
            return "Error";
        }

        return Rdo;
    }

    [WebMethod]
    public static string DesencriptaFicheroSoloDocId(int DocumentoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Documentos _accesoD = new Documentos();
        string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "N");
        try
        {
            string RutaDocumentosCarpeta = _accesoD.ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + DocumentoId + "' ")[0].Ruta;
            string[] Documentos = Directory.GetFiles(RutaDocumentosCarpeta);
            string NombreFichero = _accesoD.DesEncriptarFichero(Documentos[0], _carpetaTmp, "R");
            return _mn.login_datos.Instalacion + "/" + _mn.login_datos.Identificador + "/" + NombreFichero;
        }
        catch
        {
            return "";
        }
    }

    [WebMethod]
    public static string DesencriptaFichero(int DocumentoId, string NombreFichero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Documentos _accesoD = new Documentos();
        string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "N");
        try
        {
            string RutaDocumentosCarpeta = new Documentos().ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + DocumentoId + "' ")[0].Ruta;
            NombreFichero = _accesoD.DesEncriptarFichero(RutaDocumentosCarpeta + "\\" + NombreFichero, _carpetaTmp, "R");
            return _mn.login_datos.Instalacion + "/" + _mn.login_datos.Identificador + "/" + NombreFichero;
        }
        catch
        {
            return "";
        }
    }

    [WebMethod]
    public static string Download_Documento(int DocumentoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Documentos _este = new Documentos();

        string _Ruta = _este.ListaMaestroDocumentos(_mn, " and c_documentos.id = '" + DocumentoId + "' ")[0].Ruta;

        string InstalacionId = Convert.ToString(_mn.login_datos.instalacion_datos.IdInstalacion);
        string LoginId = Convert.ToString(_mn.login_datos.DatosLogin.Id);

        string _carpetaTmp = _este.GetDondeGuardarDocumentoTmp(_mn, "N");
        string NombreFichero = _este.DesEncriptarFichero(_Ruta, _carpetaTmp, "R");

        return InstalacionId + "/" + LoginId + "/" + NombreFichero;
    }

    [WebMethod]
    public static List<EmpresasCP> Get_Empresas()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        EmpresasCP _este = new EmpresasCP();
        return _este.ListaEmpresas(_mn);
    }

    //[WebMethod]
    //public static string EnviarAviso(string Tipo)
    //{
    //    ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];


    //    string TipoNotificacion = "1";
    //    int IdUsuarioRemitente = _mn.login_datos.DatosLogin.Id;
    //    string tipoAviso = "";
    //    switch (Tipo)
    //    {
    //        case "domicilio": tipoAviso = "su domicilio"; break;
    //        case "telefono": tipoAviso = "su teléfono"; break;
    //        case "hijos": tipoAviso = "el número de hijos"; break;
    //        case "email": tipoAviso = "su email"; break;
    //        case "irpf": tipoAviso = "su irpf"; break;
    //        case "banco": tipoAviso = "sus datos bancarios."; break;
    //        case "estadoCivil": tipoAviso = "su estado civil."; break;
    //    }
    //    string Asunto = "Modificación de datos personales del usuario " +
    //        _mn.login_datos.DatosLogin.Apellido1 + " " +
    //        _mn.login_datos.DatosLogin.Apellido2 + " " +
    //        _mn.login_datos.DatosLogin.Nombre;

    //    string Mensaje = "El usuario " + _mn.login_datos.DatosLogin.CodEmpresa + _mn.login_datos.DatosLogin.Codigo + " " + _mn.login_datos.DatosLogin.Apellido1 + " " +
    //        _mn.login_datos.DatosLogin.Apellido2 + " " +
    //        _mn.login_datos.DatosLogin.Nombre + " ha solicitado un cambio en " + tipoAviso;

    //    string NotificarAPersonal = "";

    //    string CorreoPers1 = _mn.login_datos.instalacion_datos.CorreoDptoPers1;
    //    string CorreoPers2 = _mn.login_datos.instalacion_datos.CorreoDptoPers2;

    //    if (!string.IsNullOrEmpty(CorreoPers1)) NotificarAPersonal += CorreoPers1 + ";";
    //    if (!string.IsNullOrEmpty(CorreoPers2)) NotificarAPersonal += CorreoPers2 + ";";

    //    Notificaciones _este = new Notificaciones();
    //    _este.CrearNotificacionDesdeMovil(_mn,
    //                                      TipoNotificacion,
    //                                      IdUsuarioRemitente,
    //                                      Asunto,
    //                                      Mensaje,
    //                                      NotificarAPersonal);
    //    return "";
    //}

    [WebMethod]
    public static string ReestablecerPW(string Usuario)
    {
        string Rdo = "";
        return Rdo;
    }

    [WebMethod]
    public static void CambiaCliente(int NewValue)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        _mn.login_datos.FabricadoClienteActual = NewValue;

        HttpContext.Current.Session["ManagerNomina"] = _mn;
    }

    [WebMethod]
    public static string CargaEnlace(string Codigo)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        string _rdo = "";

        try
        {
            _rdo = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and a_parametros.nombre = 'ENLACE_" + Codigo + "' ")[0].Valor;
        }
        catch { }

        return _rdo;
    }

    //Parte modificable.
    protected void BtEntrarMain_Click(object sender, EventArgs e)
    {
        bool _ipContr = true;
        Session["LoginOK"] = -1;
        var LoginRealizadoOk = -1;
        Logines _este = new Logines();
        string Desdedonde = (string)HttpContext.Current.Session["DesdeDonde"];

        //string _activ = System.Configuration.ConfigurationManager.AppSettings["Elec"] ?? "";
        //if (string.IsNullOrEmpty(_activ) == false)
        //{
        //    var _nuevo = new NominaWeb.ManagerNomina().CambiarWebConfig(this.TxLoginMain.Text);
        //    if (_nuevo != null)
        //    {
        //        ConfigurationManager.RefreshSection("appSettings");
        //        HttpRuntime.UnloadAppDomain();
        //        string[] Args = _nuevo.Split(new Char[] { '|' });
        //        this.TxLoginMain.Text = Convert.ToString(Args[0]);
        //        this.TxPassMain.Text = Convert.ToString(Args[1]); ;
        //    }
        //}

        bool DESDE_MOVIL = false;
        bool DESDE_NOMINAUPLOADER = false;
        //// Acceso a la BD inicial a recoger la stringconnecton (usa la del web.config) valida. 
        //if (string.IsNullOrEmpty(this.TxLoginMain141.Text) == false)
        //{
        //    this.TxLoginMain.Text = this.TxLoginMain141.Text;
        //    this.TxPassMain.Text = this.TxPassMain141.Text;
        //}
        Logines _loginconectado = _este.ComprobarAcceso(this.TxLoginMain141.Text, this.TxPassMain141.Text, "INICIO", DESDE_MOVIL, DESDE_NOMINAUPLOADER, this.UsuarioExterno, this.CalendarioAmenabar);
        if (_loginconectado.Instalacion != -1)
        {
            // Acceso a la BD final. Usa la strinconnection de la BD inicial

            //MerNomina.login_datos = _loginconectado;
            //_loginconectado = _este.ComprobarAcceso(this.TxLoginMain.Text, this.TxPassMain.Text, _loginconectado.Conexion, DESDE_MOVIL, DESDE_NOMINAUPLOADER);
            LoginRealizadoOk = _loginconectado.Instalacion;
            Session["LoginOK"] = _loginconectado.Instalacion;
            //ManagerNomina.login_datos = _loginconectado;
            NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(_loginconectado.Instalacion, _loginconectado.Conexion);
            MiManager1.login_datos = _loginconectado;

            // Guadar en la Session el Manager solo del usuario que se ha conectado.
            // Está definido en CoreAspBase.cs 
            this.MiManagerNomina = MiManager1;

            // Impedir acceso solo si: windows + ips + sin menu fich (aparte: matrici no tiene opcioens movil pero ve la aplicacion aunque sea de modo chungo en el movil)
            string _datosip = ""; _ipContr = false;
            if (Request.Browser.IsMobileDevice || this.MiManagerNomina.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_PERSONAL || this.MiManagerNomina.login_datos.Instalacion == 116)
            {
                _ipContr = true;
            }
            else
            {
                // windows
                try
                {
                    _datosip = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(null, " and nombre = 'IPERMITIDAS' ")[0].Valor);
                }
                catch { _datosip = ""; _ipContr = true; }
                string _ip = HttpContext.Current.Request.UserHostAddress;
                // ips
                if (string.IsNullOrEmpty(_datosip) == false)
                {
                    // menu fich
                    List<Programas> _ep = new Programas().ListaMaestroProgramas(this.MiManagerNomina, " and a_programas.nombre = 'fichar.aspx' ");
                    List<Menus> _menconfichar = new Menus().ListaMenus(this.MiManagerNomina, this.MiManagerNomina.login_datos.MenuId, -1, "N", "");
                    if (_menconfichar[0].L1b1progra_id == _ep[0].Identificador || _menconfichar[0].L1b2progra_id == _ep[0].Identificador ||
                        _menconfichar[0].L1b3progra_id == _ep[0].Identificador || _menconfichar[0].L1b4progra_id == _ep[0].Identificador ||
                        _menconfichar[0].L1b5progra_id == _ep[0].Identificador ||
                        _menconfichar[0].L2b1progra_id == _ep[0].Identificador || _menconfichar[0].L2b2progra_id == _ep[0].Identificador ||
                        _menconfichar[0].L2b3progra_id == _ep[0].Identificador || _menconfichar[0].L2b4progra_id == _ep[0].Identificador ||
                        _menconfichar[0].L2b5progra_id == _ep[0].Identificador)
                    {
                        _ipContr = true;
                    }
                    else
                    {
                        string[] Args = _datosip.Split(new Char[] { ';' });
                        if (Args.Length > 1)
                        {
                            foreach (var item in Args)
                            {
                                if (string.IsNullOrEmpty(item) == false && _ip.StartsWith(item))
                                {
                                    _ipContr = true;
                                }
                            }
                        }
                    }
                }
            }
            if (_ipContr == true)
            {

                //// Crea cookie con codigo de a_menus para despues recogerlo desde menu.aspx y poder cargarlo
                //if (DesdeDonde == "CP" || string.IsNullOrEmpty(DesdeDonde))
                //{
                //    Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuId)));
                //}
                //else if (DesdeDonde == "RH")
                //{
                //    Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuRHId)));
                //}
                //else if (DesdeDonde == "NO")
                //{
                //    Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuNOId)));
                //}

                // Menu 900: menu movil usuario  Menu 901: menu movil responsable
                int _codigoMenuMovUsu = 900; int _codigoMenuMovRes = 901;
                List<Menus> _menumovil = new List<Menus>();
                List<Menus> _menumovilR = new List<Menus>();
                List<Menus> _menus = new Menus().ListaMenus(MiManager1, -1, -1, "N", "");
                string _haymenumovil = "N"; int _menumovildefinitivo = -1;
                _menumovil = _menus.FindAll(x => x.MovilUsu == "S");
                if (_menumovil != null)
                {
                    if (_menumovil.Find(x => x.Codigo == _codigoMenuMovUsu) != null)
                    {
                        _haymenumovil = "S";
                    }
                }
                // Menu 901: menu movil responsable
                string _haymenumovilR = "N";
                _menumovilR = _menus.FindAll(x => x.MovilRes == "S");
                if (_menumovilR != null)
                {
                    if (_menumovilR.Find(x => x.Codigo == _codigoMenuMovRes) != null)
                    {
                        _haymenumovilR = "S";
                    }
                }

                if (_loginconectado.TIENEPERSONASASUCARGO == "S")
                {
                    if (_haymenumovilR == "S")
                    {
                        _menumovildefinitivo = _menumovilR[0].Identificador; //Movil Responsable
                    }
                }
                else
                {
                    if (_haymenumovil == "S")
                    {
                        _menumovildefinitivo = _menumovil[0].Identificador; //Movil Usuario
                    }
                }

                if (this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion == 132 || this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion == 116) // Betico o Demo
                {
                    if (this.MiManagerNomina.login_datos.empresa_actual != 1)
                    {
                        _menumovildefinitivo = new Menus().ListaMenus(MiManager1, -1, _codigoMenuMovRes, "N", "")[0].Identificador;
                    }
                }


                if (this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion == 108 || this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion == 116) // Zahor o Demo
                {
                    this.MiManagerNomina.login_datos.PuedeFicharDesdeElMovil = true;
                }

                if (this.MiManagerNomina.login_datos.PuedeFicharDesdeElMovil == false)
                {
                    _menumovildefinitivo = -1;
                }

                if (Request.Browser.IsMobileDevice && this.MiManagerNomina.login_datos.PuedeFicharDesdeElMovil == false)
                {
                    var loginCorrecto = "-999";
                }
                else
                {
                    if (this.MiManagerNomina.login_datos.Instalacion == 116) // Demo
                    {
                        // menu tradicional
                        Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuId)));
                    }
                    else
                    {
                        if (Request.Browser.IsMobileDevice && (_haymenumovil == "S" || _haymenumovilR == "S") &&
                            _menumovildefinitivo > 0)
                        {
                            if (_loginconectado.MenuRHId > 0) // si tiene menu movil particular
                            {
                                _menumovildefinitivo = _loginconectado.MenuRHId;
                            }
                            Response.Cookies.Add(new HttpCookie("_AIGE_Menu", _menumovildefinitivo.ToString()));
                        }
                        else
                        {
                            // menu tardicional
                            Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuId)));
                        }
                    }

                    Response.Cookies.Add(new HttpCookie("_AIGE_Defa", "N"));

                    new MaestrosEnMemoria().MaestrosInicialesEnManager(this.MiManagerNomina);

                    //PARTES - COMPROBAR HORA FIN 
                    //try
                    //{
                    //    List<TrabajadoresPartesInicios> _lpti = new TrabajadoresPartesInicios().Listar(MiManager1, " and t_trabajadorpartesiniciosinicios.hora_fin = '99:99' ");

                    //    if (_lpti.Count > 0)
                    //    {
                    //        string _HoraFin = "18:30";
                    //        List<ParametrosGenericos> _listaParametros = new ParametrosGenericos().ListaMaestroParametrosGenericos(MiManager1, " and a_parametros.nombre = 'PARTES_HORA_FIN' ");
                    //        if (_listaParametros.Count > 0)
                    //        {
                    //            _HoraFin = _listaParametros[0].Valor;
                    //        }

                    //        foreach (TrabajadoresPartesInicios _estepti in _lpti)
                    //        {
                    //            if (_estepti.Fecha != DateTime.Today)
                    //            {
                    //                _estepti.HoraFinStr = _HoraFin;

                    //                new TrabajadoresPartesInicios().Actualizar(MiManager1, _estepti);
                    //            }
                    //        }
                    //    }
                    //}
                    //catch { }

                    if (this.MiManagerNomina.login_datos.ForzarContrasena != "S")
                    {
                        string GestionID = Request.QueryString["GI"];

                        if (!string.IsNullOrEmpty(GestionID))
                        {
                        }
                    }
                    else
                    {
                        Response.Redirect("~/Asp/Modulos/Portal/CambiarContrasena.aspx");
                    }


                    if (this.CalendarioAmenabar == "S")
                    {
                        if (new NominaWeb.TrabajadoresCP().Get_TrabajadorCP(this.MiManagerNomina, this.MiManagerNomina.login_datos.Trab_id) != null)
                        {
                            int _turnoid = new NominaWeb.TrabajadoresCP().Get_TrabajadorCP(this.MiManagerNomina, this.MiManagerNomina.login_datos.Trab_id).Cale;
                            int _ano = DateTime.Now.Year;
                            Response.Redirect("/Asp/Modulos/CP/Calendario.aspx?Turno=" + _turnoid + "&Anio=" + _ano);


                            // Generar la URL con los parámetros
                            string url = "/Asp/Modulos/CP/Calendario.aspx?Turno=" + _turnoid + "&Anio=" + _ano;

                            // Ejecutar el script de JavaScript para abrir la URL en una nueva ventana
                            //ScriptManager.RegisterStartupScript(this, GetType(), "AbrirVentanaNueva", "window.open('" + url + "', '_blank');", true);
                        }
                    }
                    else
                    {
                        Response.Redirect("~/Asp/Modulos/menu/Menu.aspx");
                    }
                }
                //}
            }
            else
            {
                var loginCorrecto = "-999";
            }
        }
        else
        {
            var loginCorrecto = "-999";
        }
    }

    public void CargaMaestros(object _pData)
    {
        System.Web.SessionState.HttpSessionState s = (System.Web.SessionState.HttpSessionState)_pData;

        //Actualizamos los datos del proceso
        lock (s.SyncRoot)
        {
            new MaestrosEnMemoria().MaestrosInicialesEnManager(this.MiManagerNomina);
        }
        this.ElProceso = null;
    }

    [WebMethod]
    public static void ActualizarConfiguracion(string Id)
    {
        try
        {
            string path = HttpContext.Current.Server.MapPath("~/Web.config");
            string configText = File.ReadAllText(path);

            string newInstId = "";
            string newConn = "";
            string _rdo = new ManagerNomina().relacionID(Id);

            newInstId = Id; if (Id == "105m" || Id == "105r") { newInstId = "105"; } //Mex comparte el 105
            newConn = _rdo;

            // Expresiones regulares
            Regex regexInst = new Regex("(<add\\s+key=\"InstId\"\\s+value=\")[^\"]*(\" ?/>)",
                                        RegexOptions.IgnoreCase);
            Regex regexConn = new Regex("(<add\\s+key=\"ConnectionAutoCompleter\"\\s+value=\")[^\"]*(\" ?/>)",
                                        RegexOptions.IgnoreCase);

            // Usamos MatchEvaluator para no tener problemas con $1, $2
            configText = regexInst.Replace(configText, delegate (Match m)
            {
                return m.Groups[1].Value + newInstId + m.Groups[2].Value;
            });

            configText = regexConn.Replace(configText, delegate (Match m)
            {
                return m.Groups[1].Value + newConn + m.Groups[2].Value;
            });

            // Copia de seguridad opcional
            //File.Copy(path, path + ".bak", true);

            // Guardamos el archivo
            File.WriteAllText(path, configText);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error al actualizar web.config: " + ex.Message);
        }
    }

    //[WebMethod]
    //public static List<Maier.CodigoCharYNombre> CargaBerba()
    //{
    //    List<Maier.CodigoCharYNombre> _rdo = new List<Maier.CodigoCharYNombre>();
    //    _rdo = new ManagerNomina().EstasBD();
    //    return _rdo;
    //}

    [WebMethod]
    public static string Posicion()
    {
        string valor = "SligaAmpo";
        string _actual = System.Configuration.ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
        _actual = new ManagerNomina().CryptoAige("D", _actual);
        var builder = new SqlConnectionStringBuilder(_actual);
        _actual = builder.InitialCatalog.ToString().ToUpper();
        return _actual;
    }
}
