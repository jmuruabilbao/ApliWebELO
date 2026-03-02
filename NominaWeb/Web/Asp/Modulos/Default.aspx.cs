using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NominaWeb;
using System.IO;
using System.Web.Services;

public partial class _Default : CoreAspBase
{
    public ManagerNomina _mn;
    public static string _RutaServer { get; set; }
    private string DesdeDonde
    {
        get { return Session["DesdeDonde"] == null ? null : (string)Session["DesdeDonde"]; }
        set { Session["DesdeDonde"] = value; }
    }

    private string UsuarioExterno;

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
            Traduccion _elM = new Traduccion();
            this.Master.InicioCP.Visible = false;
            this.Master.InicioPO.Visible = false;
            this.Master.InicioHO.Visible = false;
            this.Master.InicioSE.Visible = false;
            this.Master.LabDrpEmpresas.Visible = false;

            List<ParametrosGenericos> _listaParametros = new ParametrosGenericos().ListaMaestroParametrosGenericos(null, " and a_parametros.nombre = 'DEFAULT_LITERAL' ");
            if (_listaParametros.Count > 0)
            {
                this.Master.LbCabecera.Text = _listaParametros[0].Valor;
            }
            else
            {
                this.Master.LbCabecera.Text = "Control de Presencia - Portal del Empleado";
            }

            // Para coger DEFAULT_IDIOMA de a_parametros si aun no hay mn
            ManagerNomina _mn = (ManagerNomina)Session["ManagerNomina"];
            ManagerNomina _mnpaginainicio = (ManagerNomina)Session["ManagerNomina"];
            if (_mnpaginainicio == null)
            {
                _mnpaginainicio = new ManagerNomina();
                _mnpaginainicio.login_datos = new Logines();
                _mnpaginainicio.login_datos.instalacion_datos = new Instalaciones();
                _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
                _mnpaginainicio.login_datos.instalacion_datos.EmpresaEstad = 0;
                Instalaciones _estaInstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mnpaginainicio, _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion, "INICIO");
                if (_estaInstalacion != null)
                {
                    _mnpaginainicio.login_datos.instalacion_datos = _estaInstalacion;
                }
                _mnpaginainicio.login_datos.Idioma_id = 1;
                try
                {
                    _mnpaginainicio.login_datos.Idioma_id = Convert.ToInt32(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mnpaginainicio, " and nombre = 'DEFAULT_IDIOMA' ")[0].Valor);
                }
                catch { _mnpaginainicio.login_datos.Idioma_id = 1; }
                new MaestrosEnMemoria().CargaMaestro_Traducciones(_mnpaginainicio);
            }
            if (_mn == null)
            {
                _mn = _mnpaginainicio;
            }

            string ph1 = ManagerNomina._elM.Traduce(_mn, "Nombre de usuario");
            string ph2 = ManagerNomina._elM.Traduce(_mn, "Contraseña");
            this.TxLoginMain.Attributes.Add("placeholder", ph1);
            this.TxPassMain.Attributes.Add("placeholder", ph2);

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
            Master.LoginRealizadoOk = -1;

            //// valores iniciales
            //Master.Titulo = "Inicio";
            //Master.Programa = "Página de Inicio";
            //Master.Actividad = "";
            //this.Response.Redirect("~/Asp/Core/Home.aspx");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString().ToUpper() != "/ASP/MODULOS/DEFAULT.ASPX")
        {
            Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString());
        }

        //this.Inicializar();
        if (IsPostBack == false)
        {
            string _usuario = System.Web.HttpContext.Current.User.Identity.Name.ToString();

            this.UsuarioExterno = Request.QueryString["US"];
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

                    this.TxLoginMain.Text = _recien.Login;
                    this.TxPassMain.Text = _recien.Contrasena;
                }
                else
                {
                    this.TxLoginMain.Text = "P";
                    this.TxPassMain.Text = "P";
                }
                this.BtEntrarMain_Click(null, null);
            }
        }
        //this.TxLoginMain.Text = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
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
        List<TrabajadoresCP> _rdo = _este.LupaTrabajadores(_mn, AltaOMod);
        if (_mn.login_datos.TIENEPERSONASASUCARGO == "S")
        {
            // Borrar los codigos que no sean de ese Responsable
            List<TrabDiv1Nombre> _losdeeste = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _mn.login_datos.Trab_id, "N", "S");
            if (_losdeeste != null)
            {
                if (_losdeeste.Count > 0)
                {
                    int cantidadPositivos = _losdeeste.Count(t => t.TrabId > 0);
                    if (cantidadPositivos > 0)
                    {
                        var _idsExistentesR = new HashSet<int>(_losdeeste.Select(x => x.TrabId));
                        _rdo.RemoveAll(x => !_idsExistentesR.Contains(x.Trab_id));
                    }
                }
            }
        }
        return _rdo;
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadoresDH(int AltaOMod, int Desde, int Hasta, string DesdeHasta, int CodEmpresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        ManagerNomina _este = new ManagerNomina();

        // Si es Delegado => usuario normal con opcion de Actualizar, es solo de la empresa a la que pertenece
        if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S" || _mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "S")
        {
            CodEmpresa = _mn.login_datos.DatosLogin.Empresa;
        }

        List<TrabajadoresCP> _rdo =_este.LupaTrabajadoresDH(_mn, AltaOMod, Desde, Hasta, DesdeHasta, CodEmpresa);
        if (_mn.login_datos.TIENEPERSONASASUCARGO == "S")
        {
            // Borrar los codigos que no sean de ese Responsable
            List<TrabDiv1Nombre> _losdeeste = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _mn.login_datos.Trab_id, "N", "S");
            if (_losdeeste != null)
            {
                if (_losdeeste.Count > 0)
                {
                    int cantidadPositivos = _losdeeste.Count(t => t.TrabId > 0);
                    if (cantidadPositivos > 0)
                    {
                        var _idsExistentesR = new HashSet<int>(_losdeeste.Select(x => x.TrabId));
                        _rdo.RemoveAll(x => !_idsExistentesR.Contains(x.Trab_id));
                    }
                }
            }
        }
        return _rdo;
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadoresConEmpresa(int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        List<TrabajadoresCP> _rdo = _este.Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, " and c_empresas.id = '" + Empresa + "' ");
        if (_mn.login_datos.TIENEPERSONASASUCARGO == "S")
        {
            // Borrar los codigos que no sean de ese Responsable
            List<TrabDiv1Nombre> _losdeeste = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _mn.login_datos.Trab_id, "N", "S");
            if (_losdeeste != null)
            {
                if (_losdeeste.Count > 0)
                {
                    int cantidadPositivos = _losdeeste.Count(t => t.TrabId > 0);
                    if (cantidadPositivos > 0)
                    {
                        var _idsExistentesR = new HashSet<int>(_losdeeste.Select(x => x.TrabId));
                        _rdo.RemoveAll(x => !_idsExistentesR.Contains(x.Trab_id));
                    }
                }
            }
        }

        return _rdo;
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

            if (File.Exists(fichero))
            {
                File.Delete(fichero);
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
    //public static string EnviarAviso(string Tipo, string Cambio)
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
    //        _mn.login_datos.DatosLogin.Nombre + " ha solicitado un cambio en " + tipoAviso + " , cambio  de " + tipoAviso + " a: " + Cambio;
    //    Mensaje = Mensaje.Replace("Telefonoe:", "Telefono Emergencia");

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

    #region Proceso Multi-hilo

    //Codigo fijo
    protected void BtProcesoDetener_Click(object sender, EventArgs e)
    {
        this.ElProceso.ProcesoCompleto = true;
    }
    protected void TimerProceso(object sender, EventArgs e)
    {
        if (this.ElProceso == null)
        {
            timUpdate.Enabled = false;
            MvvProceso.SetActiveView(vFinalizado);
        }
        else
        {
            //muestra el estado del proceso cada X segundos.
            this.LbProcesoStatus.Text = this.ElProceso.Mensaje;
            if (this.ElProceso.ProcesoCompleto == true)
            {
                timUpdate.Enabled = false;
                MvvProceso.SetActiveView(vFinalizado);
            }
        }
    }
    #endregion

    //Parte modificable.
    protected void BtEntrarMain_Click(object sender, EventArgs e)
    {

        Session["LoginOK"] = -1;
        Master.LoginRealizadoOk = -1;
        Logines _este = new Logines();
        string Desdedonde = (string)HttpContext.Current.Session["DesdeDonde"];

        bool DESDE_MOVIL = false;
        bool DESDE_NOMINAUPLOADER = false;
        // Acceso a la BD inicial a recoger la stringconnecton (usa la del web.config) valida. 
        Logines _loginconectado = _este.ComprobarAcceso(this.TxLoginMain.Text, this.TxPassMain.Text, "INICIO", DESDE_MOVIL, DESDE_NOMINAUPLOADER, "", "N");
        if (_loginconectado.Instalacion != -1)
        {
            // Acceso a la BD final. Usa la strinconnection de la BD inicial

            //MerNomina.login_datos = _loginconectado;
            //_loginconectado = _este.ComprobarAcceso(this.TxLoginMain.Text, this.TxPassMain.Text, _loginconectado.Conexion, DESDE_MOVIL, DESDE_NOMINAUPLOADER,"");
            Master.LoginRealizadoOk = _loginconectado.Instalacion;
            Session["LoginOK"] = _loginconectado.Instalacion;
            //ManagerNomina.login_datos = _loginconectado;
            NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(_loginconectado.Instalacion, _loginconectado.Conexion);
            MiManager1.login_datos = _loginconectado;

            // Guadar en la Session el Manager solo del usuario que se ha conectado.
            // Está definido en CoreAspBase.cs 
            this.MiManagerNomina = MiManager1;

            //new Maier.Comunica().Comenzar(this.MiManagerNomina, DateTime.Today);

            // Crea cookie con codigo de a_menus para despues recogerlo desde menu.aspx y poder cargarlo
            if (DesdeDonde == "CP" || string.IsNullOrEmpty(DesdeDonde))
            {
                Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuId)));
            }
            else if (DesdeDonde == "RH")
            {
                Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuRHId)));
            }
            else if (DesdeDonde == "NO")
            {
                Response.Cookies.Add(new HttpCookie("_AIGE_Menu", Convert.ToString(_loginconectado.MenuNOId)));
            }


            Response.Cookies.Add(new HttpCookie("_AIGE_Defa", "N"));

            new MaestrosEnMemoria().MaestrosInicialesEnManager(this.MiManagerNomina);


            //Vesuvius.NumeroPersonas _rdo = new Vesuvius().GetNumeroPersonas(this.MiManagerNomina, 2019, 1);

            //TraspasoMB _accesotmb = new TraspasoMB();
            //DateTime _fecha = new DateTime(2018, 01, 01, 0, 0, 0);
            //this.MiManagerNomina.login_datos.instalacion_datos.TieneCP = "S";
            //_accesotmb.TaspasoMB0(this.MiManagerNomina, this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion, _fecha);

            //DateTime DT = new DateTime();
            //DT = DateTime.MinValue;

            //List<TrabajadoresCP> ListaTrabajadores = new TrabajadoresCP().Get_ListaTrabajadores(this.MiManagerNomina, "");
            //string _primero = "PRIMERO";
            //foreach(var item in ListaTrabajadores)
            //{
            //    List<CalculoActualizacion> _ReturnActualizacion = new ActDia().ActualizacionDelDia(
            //                                 this.MiManagerNomina,
            //                                 _primero,
            //                                 1,
            //                                 item.Codigo,
            //                                 "0001",
            //                                 "0999",
            //                                 "12/11/2018",
            //                                 "ACT",
            //                                 DT, DT, DT, DT, DT, DT,
            //                                 DT, DT, DT, DT, DT, DT,
            //                                 0, 0, 0, 0, 0, 0, 0, 0,
            //                                 0, 0, 0, 0, 0, 0, 0, null);
            //    _primero = "";
            //}

            //TraspasoMB _accesotmb = new TraspasoMB();
            //this.MiManagerNomina.login_datos.instalacion_datos.TieneCP = "S";
            //new AltaUnica().AltaUnicaDesdeNomina(this.MiManagerNomina);

            //TraspasoNomina _accesotmb = new TraspasoNomina();
            //this.MiManagerNomina.login_datos.instalacion_datos.TieneCP = "S";
            //_accesotmb.TaspasoNomina_0(this.MiManagerNomina, this.MiManagerNomina.login_datos.instalacion_datos.IdInstalacion);

            //List<TrabajadoresAdmin> _trabas = new TrabajadoresAdmin().Get_ListaTrabajadores(this.MiManagerNomina, "and email > '' ");
            //List<Logines> _logines = new Logines().ListaMaestroLogines(this.MiManagerNomina, null);
            //foreach (TrabajadoresAdmin _estetrab in _trabas)
            //{
            //    Logines _estelogin = _logines.Find(x => x.Trab_id == _estetrab.Id);
            //    if (_estelogin != null)
            //    {
            //         new Logines().EmailBienvenida(this.MiManagerNomina, _estelogin, _estetrab);
            //    }
            //}

            /*
             * PARTES - COMPROBAR HORA FIN 
             */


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

            Response.Redirect("~/Asp/Modulos/menu/Menu.aspx");
        }
        else
        {
            this.loginCorrecto.Text = "-999";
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

    //public void btnLogin_Click(object sender, EventArgs e)
    //{
    //    string dominName = string.Empty;
    //    string adPath = string.Empty;
    //    string userName = this.TxLoginMain.Text.Trim().ToUpper();
    //    string strError = string.Empty;
    //    try
    //    {
    //        foreach (string key in System.Configuration.ConfigurationManager.AppSettings.Keys)
    //        {
    //            dominName = key.Contains("DirectoryDomain") ? System.Configuration.ConfigurationManager.AppSettings[key] : dominName;
    //            adPath = key.Contains("DirectoryPath") ? System.Configuration.ConfigurationManager.AppSettings[key] : adPath;
    //            if (!String.IsNullOrEmpty(dominName) && !String.IsNullOrEmpty(adPath))
    //            {
    //                if (true == AuthenticateUser(dominName, userName, this.TxPassMain.Text, adPath, out strError))
    //                {
    //                    Response.Redirect("default.aspx");// Authenticated user redirects to default.aspx
    //                }
    //                dominName = string.Empty;
    //                adPath = string.Empty;
    //                if (String.IsNullOrEmpty(strError)) break;
    //            }

    //        }
    //        if (!string.IsNullOrEmpty(strError))
    //        {
    //            //lblError.Text = "Invalid user name or Password!";
    //        }
    //    }
    //    catch
    //    {

    //    }
    //    finally
    //    {

    //    }
    //}

    //public bool AuthenticateUser(string domain, string username, string password, string LdapPath, out string Errmsg)
    //{
    //    Errmsg = "";
    //    string domainAndUsername = domain + @"\" + username;
    //    DirectoryEntry entry = new DirectoryEntry(LdapPath, domainAndUsername, password);
    //    try
    //    {
    //        // Bind to the native AdsObject to force authentication.
    //        Object obj = entry.NativeObject;
    //        DirectorySearcher search = new DirectorySearcher(entry);
    //        search.Filter = "(SAMAccountName=" + username + ")";
    //        search.PropertiesToLoad.Add("cn");
    //        SearchResult result = search.FindOne();
    //        if (null == result)
    //        {
    //            return false;
    //        }
    //        // Update the new path to the user in the directory
    //        LdapPath = result.Path;
    //        string _filterAttribute = (String)result.Properties["cn"][0];
    //    }
    //    catch (Exception ex)
    //    {
    //        Errmsg = ex.Message;
    //        return false;
    //        throw new Exception("Error authenticating user." + ex.Message);
    //    }
    //    return true;
    //}

    //protected void btnCancel_Click(object sender, EventArgs e)
    //{
    //    this.TxLoginMain.Text = string.Empty;
    //    this.TxPassMain.Text = string.Empty;
    //}

}

