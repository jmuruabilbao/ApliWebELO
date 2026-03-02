using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Configuration;
using System.IO;
using NominaWeb;

public class LineaMenu
{
    private string texto;

    public string Texto
    {
        get { return texto; }
        set { texto = value; }
    }

    public LineaMenu(string ElTexto)
    {
        if (ElTexto != null)
        {
            this.texto = ElTexto;
        }
        else
        {
            this.texto = "";
        }
    }
}

public partial class inc_Core : System.Web.UI.MasterPage
{
    public ManagerNomina MiManager;

    public ScriptManager MiScriptManager
    {
        get
        {
            return this.ScriptManager1;
        }

        set
        {
            this.ScriptManager1 = value;
        }

    }

    string LbTitulo;
    public string Titulo
    {
        set
        {
            this.LbTitulo = value;
        }
        get
        {
            return this.LbTitulo;
        }
    }

    public ImageButton InicioCP
    {
        set
        {
            this.ImgCP = value;
        }
        get
        {
            return this.ImgCP;
        }
    }

    public ImageButton InicioPO
    {
        set
        {
            this.ImgPO = value;
        }
        get
        {
            return this.ImgPO;
        }
    }

    public ImageButton InicioHO
    {
        set
        {
            this.ImgHO = value;
        }
        get
        {
            return this.ImgHO;
        }
    }

    public Image ImageLogo
    {
        set
        {
            this.ImgLg = value;
        }
        get
        {
            return this.ImgLg;
        }
    }

    public LinkButton InicioSE
    {
        set
        {
            this.ImgSE = value;
        }
        get
        {
            return this.ImgSE;
        }
    }

    public DropDownList DrpEmpresas
    {
        set
        {
            this.DrpEmpresa = value;
        }
        get
        {
            return this.DrpEmpresa;
        }
    }

    //public DropDownList DrpIdiomas
    //{
    //    set
    //    {
    //        this.DrpIdioma = value;
    //    }
    //    get
    //    {
    //        return this.DrpIdioma;
    //    }
    //}

    public Label LabDrpEmpresas
    {
        set
        {
            this.LabDrpEmpresa = value;
        }
        get
        {
            return this.LabDrpEmpresa;
        }
    }

    public Label LbCabecera
    {
        set
        {
            this.LbCabe = value;
        }
        get
        {
            return this.LbCabe;
        }
    }

    public string Programa
    {
        set
        {
            this.LbPrograma.Text = value;
        }
        get
        {
            return this.LbPrograma.Text;
        }
    }

    private int IdiomaElegido
    {
        set
        {
            Session["IdiomaElegido"] = value;
        }
        get
        {
            return (int)Session["IdiomaElegido"];
        }
    }

    string LbActividad;
    public string Actividad
    {
        set
        {
            this.LbActividad = value;
        }
        get
        {
            return this.LbActividad;
        }
    }

    //public string NombreUsuario
    //{
    //    set
    //    {
    //        this._LbUsuario.Text = value;
    //    }
    //    get
    //    {
    //        return this._LbUsuario.Text;
    //    }
    //}

    //public bool MostrarCerrarSesion
    //{
    //    set
    //    {
    //        this.LnkCerrarSesion.Visible = value;
    //    }
    //    get
    //    {
    //        return this.LnkCerrarSesion.Visible;
    //    }
    //}

    //public LinkButton LabIdioma1
    //{
    //    set
    //    {
    //        this.LnkId1 = value;
    //    }
    //    get
    //    {
    //        return this.LnkId1;
    //    }
    //}

    //public LinkButton LabIdioma2
    //{
    //    set
    //    {
    //        this.LnkId2 = value;
    //    }
    //    get
    //    {
    //        return this.LnkId2;
    //    }
    //}

    //public LinkButton LabIdioma3
    //{
    //    set
    //    {
    //        this.LnkId3 = value;
    //    }
    //    get
    //    {
    //        return this.LnkId3;
    //    }
    //}

    private int id_idioma1;
    private int id_idioma2;
    private int id_idioma3;

    public int LoginRealizadoOk;

    public string Connectionstringinicial;
    public int Instalacionidinicial;
    public string LogoArribaInicial;
    public string default_barra_gris = "";

    public ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    public ManagerNomina _mnpaginainicio = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    protected void Page_Load(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)Session["ManagerNomina"];
        ManagerNomina _mnpaginainicio = (ManagerNomina)Session["ManagerNomina"];

        if (_mnpaginainicio == null)
        {
            _mnpaginainicio = new ManagerNomina();
            _mnpaginainicio.login_datos = new Logines();
            _mnpaginainicio.login_datos.instalacion_datos = new Instalaciones();
            _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
            _mnpaginainicio.login_datos.instalacion_datos.EmpresaEstad = 0;
            _mnpaginainicio.login_datos.PerfilGestionId = -1;
            Instalaciones _estaInstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mnpaginainicio, _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion, "INICIO");
            if (_estaInstalacion != null)
            {
                _mnpaginainicio.login_datos.instalacion_datos = _estaInstalacion;
                LogoArribaInicial = _estaInstalacion.Favicon;
            }
            else
            {
                LogoArribaInicial = "default.png";
            }
        }
        if (_mn != null)
        {
            _mn = _mnpaginainicio;
            LogoArribaInicial = _mn.login_datos.instalacion_datos.Favicon;
        }

        List<ParametrosGenericos> _listaparametros = new List<ParametrosGenericos>();
        _listaparametros = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, null);

        this.LnkId1.Visible = false; this.LnkId2.Visible = false; this.LnkId3.Visible = false;

        // Mostrar logo de la instalacion y banderas de los lenguajes.
        var pp = this.Session["LoginOK"];
        if (string.IsNullOrEmpty(Convert.ToString(pp)))
        {
            this.LoginRealizadoOk = -1;
        }
        else
        {
            try
            {
                this.LoginRealizadoOk = (int)this.Session["LoginOK"];
            }
            catch { this.LoginRealizadoOk = -1; }
        }

        // Idioma, Logo y banderas si ya está logeado
        if (this.LoginRealizadoOk != -1)
        {
            //if (ManagerNomina.login_datos.instalacion_datos != null)
            //{
            if (!string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.Logo))
            {
                this.ImgLg.ImageUrl = "~/images/logos/" + _mn.login_datos.instalacion_datos.Logo;
            }
            //}
            //else
            //{
            //    this.ImgLg.ImageUrl = "~/images/logos/empresa.png";
            //}

            if (_mn.login_datos.instalacion_datos.IdiomaLink1 > 0)
            {
                this.LnkId1.Visible = true;
                this.id_idioma1 = _mn.login_datos.instalacion_datos.IdiomaLink1;
            }
            if (_mn.login_datos.instalacion_datos.IdiomaLink2 > 0)
            {
                this.LnkId2.Visible = true;
                this.id_idioma2 = _mn.login_datos.instalacion_datos.IdiomaLink2;
            }
            if (_mn.login_datos.instalacion_datos.IdiomaLink3 > 0)
            {
                this.LnkId3.Visible = true;
                this.id_idioma3 = _mn.login_datos.instalacion_datos.IdiomaLink3;
            }

            if (_mn.login_datos.instalacion_datos.IdiomaLink1 == 0 &&
               _mn.login_datos.instalacion_datos.IdiomaLink2 == 0 &&
               _mn.login_datos.instalacion_datos.IdiomaLink3 == 0)
            {
                this.ImgLeng.Visible = false;
            }

            this.Connectionstringinicial = _mn.login_datos.Conexion;
            this.Instalacionidinicial = _mn.login_datos.instalacion_datos.IdInstalacion;
        }
        else
        {
            // ConectionString e instalacion_id de la BD por defecto
            Instalaciones _accesoin = new Instalaciones();
            List<Instalaciones> _listainstalacionesbdinicial = new List<Instalaciones>();
            _listainstalacionesbdinicial = _accesoin.ListaInstalaciones(_mn, null, "INICIO");
            if (_listainstalacionesbdinicial != null)
            {
                if (_listainstalacionesbdinicial.Count == 1)
                {
                    this.Connectionstringinicial = _listainstalacionesbdinicial[0].Conexion;
                    this.Instalacionidinicial = _listainstalacionesbdinicial[0].IdInstalacion;
                }
                else
                {
                    // Si en la BD inicial hay muchas BBDD, la inicial es
                    // lo que tiene el id_instalacion = 0
                    this.Connectionstringinicial = _listainstalacionesbdinicial.Find(x => x.IdInstalacion == 0).Conexion;
                    this.Instalacionidinicial = _listainstalacionesbdinicial.Find(x => x.IdInstalacion == 0).IdInstalacion;
                }
            }

            // Idiomas si aun no está logeado
            if (_mn != null)
            {
                if (_mn.login_datos.idiomasdellogin == null)
                {
                    Idiomas _estosi = new Idiomas();
                    _mn.login_datos.idiomasdellogin = _estosi.GetIdiomas(_mn, "INICIO",
                                                                       this.Connectionstringinicial,
                                                                       this.Instalacionidinicial);
                }
                else
                {
                    if (_mn.login_datos.idiomasdellogin.Count == 0)
                    {
                        Idiomas _estosi = new Idiomas();
                        _mn.login_datos.idiomasdellogin = _estosi.GetIdiomas(_mn, "INICIO",
                                                                           this.Connectionstringinicial,
                                                                           this.Instalacionidinicial);
                    }
                }
            }

            //if (ManagerNomina.login_datos.instalacion_datos != null)
            //{
            //    if (string.IsNullOrEmpty(ManagerNomina.login_datos.instalacion_datos.Logo))
            //    {
            //        this.ImgLg.ImageUrl = "~/images/logos/empresa.png";
            //    }
            //    else
            //    {
            //        this.ImgLg.ImageUrl = "~/images/logos/" + ManagerNomina.login_datos.instalacion_datos.Logo;
            //    }
            //}
            //else
            //{
            //    this.ImgLg.ImageUrl = "~/images/logos/empresa.png";
            //}

            // Logo y banderas si aún no está logeado.
            // Coje los valores de a_parametros de la BD inicial

            string _valorparametro = "";
            

            if (_listaparametros.Count > 0)
            {
                //_valorparametro = _listaparametros.Find(x => x.Nombre == "DEFAULT_LOGO").Valor;
                //if (_valorparametro != null)
                //{
                //    this.ImgLg.ImageUrl = "~/images/logos/" + _valorparametro;
                //}
                //else
                //{
                //    this.ImgLg.ImageUrl = "~/images/logos/empresa.png";
                //}
                _valorparametro = _listaparametros.Find(x => x.Nombre == "DEFAULT_ID1").Valor;
                if (_valorparametro != null)
                {
                    this.LnkId1.Visible = true;
                    this.id_idioma1 = Convert.ToInt32(_valorparametro);
                }
                _valorparametro = _listaparametros.Find(x => x.Nombre == "DEFAULT_ID2").Valor;
                if (_valorparametro != null)
                {
                    this.LnkId2.Visible = true;
                    this.id_idioma2 = Convert.ToInt32(_valorparametro);
                }
                _valorparametro = _listaparametros.Find(x => x.Nombre == "DEFAULT_ID3").Valor;
                if (_valorparametro != null)
                {
                    this.LnkId3.Visible = true;
                    this.id_idioma3 = Convert.ToInt32(_valorparametro);
                }
            }
        }

        default_barra_gris = "";
        if (_listaparametros.Find(x => x.Nombre == "DEFAULT_BARRA_GRIS") != null)
        {
            default_barra_gris = new Traduccion().Traduce(_mn, _listaparametros.Find(x => x.Nombre == "DEFAULT_BARRA_GRIS").Valor);
            if (default_barra_gris == null) default_barra_gris = "";
        }
       

        Traduccion _esta = new Traduccion();

        //_mn.login_datos.Idioma_id = 1;
        //try
        //{
        //    _mn.login_datos.Idioma_id = Convert.ToInt32(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'DEFAULT_IDIOMA' ")[0].Valor);
        //}
        //catch { _mn.login_datos.Idioma_id = 1; }

        this.ImgHO.ToolTip = _esta.Traduce(_mn, "Inicio");
        this.ImgCP.ToolTip = _esta.Traduce(_mn, "Inicio Control de Presencia");
        this.ImgPO.ToolTip = _esta.Traduce(_mn, "Inicio Portal");
        this.ImgSE.ToolTip = _esta.Traduce(_mn, "Cerrar sesión");

        if (_mn != null)
        {
            if (_mn.login_datos.instalacion_datos != null)
            {
                int _contIdiomas = 0;
                if (_mn.login_datos.instalacion_datos.IdiomaLink1 != -1)
                {
                    _contIdiomas++;
                }
                if (_mn.login_datos.instalacion_datos.IdiomaLink2 != -1)
                {
                    _contIdiomas++;
                }
                if (_mn.login_datos.instalacion_datos.IdiomaLink3 != -1)
                {
                    _contIdiomas++;
                }

                if (_contIdiomas <= 1)
                {
                    this.ImgLeng.Visible = false;
                }

                if (_mn.login_datos.instalacion_datos.IdiomaBase == -1)
                {
                    this.ImgLeng.Visible = false;
                }

                switch (_mn.login_datos.Idioma_id)
                {
                    case 1:
                        this.IdiomaElegido = ManagerNomina.ID_IDIOMA_CASTELLANO;
                        this.LbIdiomaPlugin.Text = "plugEspanol";
                        break;
                    case 2:
                        this.IdiomaElegido = ManagerNomina.ID_IDIOMA_INGLES;
                        this.LbIdiomaPlugin.Text = "plugEnglish";
                        break;
                    case 3:
                        this.IdiomaElegido = ManagerNomina.ID_IDIOMA_EUSKERA;
                        this.LbIdiomaPlugin.Text = "plugEuskera";
                        break;
                    default:
                        this.IdiomaElegido = ManagerNomina.ID_IDIOMA_CASTELLANO;
                        this.LbIdiomaPlugin.Text = "plugEspanol";
                        break;
                }

            }



            try
            {
                Registro _reg = new Registro();
                _reg.UserId = _mn.login_datos.Identificador;
                _reg.Fecha = DateTime.Now;
                _reg.URL = HttpContext.Current.Request.Url.AbsoluteUri;

                new Registro().Crear(_mn, _reg);
            }
            catch (Exception ex) { }
        }

        this.ImgLeng.ToolTip = _esta.Traduce(_mn, "Idioma");
    }

    protected void AccesoHome_Click(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)Session["ManagerNomina"];
        Response.Cookies.Add(new HttpCookie("Menu", Convert.ToString(_mn.login_datos.MenuId)));
        Response.Redirect("~/Asp/Modulos/Menu/Menu.aspx");
    }

    protected void AccesoCP_Click(object sender, EventArgs e)
    {
        //Response.Cookies.Add(new HttpCookie("Menu", "999"));
        //Response.Redirect("~/Asp/Modulos/Menu/Menu.aspx");
    }

    protected void AccesoPO_Click(object sender, EventArgs e)
    {
        //Response.Cookies.Add(new HttpCookie("Menu", "998"));
        //Response.Redirect("~/Asp/Modulos/Menu/Menu.aspx");
    }

    protected void AccesoConfiguracion_Click(object sender, EventArgs e)
    {
    }

    protected void AccesoIdioma_Click(object sender, EventArgs e)
    {
    }

    protected void AccesoCerrar_Click(object sender, EventArgs e)
    {
        //string Valor = "~/Asp/Modulos/Default.aspx";
        string Valor = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();

        if (Request.Cookies["_AIGE_Defa"] != null)
        {
            if (Request.Cookies["_AIGE_Defa"].Value == "M") // SI HA HECHO LOGIN DESDE MOVIL
            {
                Valor = "~/Asp/Modulos/DefaultMovilNuevo.aspx";
            }
        }

        this.Page.Session.Clear();
        Session.Clear();
        Session.RemoveAll();
        Session.Contents.RemoveAll();
        Session.Abandon();
        ManagerNomina.MiManager = null;

        Response.Redirect(Valor);
    }

    protected void DrpEmpresa_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)this.Session["ManagerNomina"];
        _mn.login_datos.empresa_actual = Convert.ToInt32(this.DrpEmpresa.SelectedValue);
    }

    // Castellano
    protected void LnkId1_Click(object sender, EventArgs e)
    {
        //ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        //_mn.login_datos.Idioma_id = this.id_idioma1;
        //Idiomas _este = new Idiomas();
        //List<Idiomas> _estaLista = _este.GetIdiomas(_mn, "INICIO",
        //                                            this.Connectionstringinicial,
        //                                            this.Instalacionidinicial);
        //ManagerNomina.idioma_actual_plugin = _estaLista.Find(x => x.Id == _mn.login_datos.Idioma_id).FicheroIni;
        ManagerNomina.idioma_actual_plugin = "1";
        Response.Redirect(Request.RawUrl);
    }

    // Euskera
    protected void LnkId2_Click(object sender, EventArgs e)
    {
        //ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        //_mn.login_datos.Idioma_id = this.id_idioma2;
        //Idiomas _este = new Idiomas();
        //List<Idiomas> _estaLista = _este.GetIdiomas(_mn, "INICIO",
        //                                            this.Connectionstringinicial,
        //                                            this.Instalacionidinicial);
        //ManagerNomina.idioma_actual_plugin = _estaLista.Find(x => x.Id == _mn.login_datos.Idioma_id).FicheroIni;
        ManagerNomina.idioma_actual_plugin = "3";
        Response.Redirect(Request.RawUrl);
    }

    // Ingles
    protected void LnkId3_Click(object sender, EventArgs e)
    {
        //ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        //_mn.login_datos.Idioma_id = this.id_idioma3;
        //Idiomas _este = new Idiomas();
        //List<Idiomas> _estaLista = _este.GetIdiomas(_mn, "INICIO",
        //                                            this.Connectionstringinicial,
        //                                            this.Instalacionidinicial);
        //ManagerNomina.idioma_actual_plugin = _estaLista.Find(x => x.Id == _mn.login_datos.Idioma_id).FicheroIni;

        ManagerNomina.idioma_actual_plugin = "2";
        Response.Redirect(Request.RawUrl);
    }

}
