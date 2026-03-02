using System;
using System.Collections.Generic;
using System.Web.Services;
using NominaWeb;
using System.Globalization;
using System.Web;

public partial class _Menu : CoreAspBase
{
    public string NombreYApellidos;
    public ManagerNomina _mn;
    private void Inicializar()
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        

        this.InicializarBase();
        this.Master.InicioCP.Visible = false;
        this.Master.InicioPO.Visible = false;
        this.Master.InicioHO.Visible = false;
        this.Master.ImageLogo.Visible = false;
        this.Master.LabDrpEmpresas.Visible = false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Inicializar();
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        if(_mn == null)
        {
            Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString());
        }

        if (IsPostBack == false)
        {
            if (_mn != null)
            {
                if (_mn.login_datos.Login == "f" && _mn.login_datos.Contrasena == "f")
                {
                    this.PanelDrop.Visible = true;
                }

                if (!string.IsNullOrEmpty(_mn.login_datos.DatosLogin.Apellido1))
                {
                    NombreYApellidos = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(_mn.login_datos.DatosLogin.Apellido1.ToLower() + " " + _mn.login_datos.DatosLogin.Apellido2.ToLower() + ", " + _mn.login_datos.DatosLogin.Nombre.ToLower());
                }
            }
            else
            {
                string _response = System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
                if (string.IsNullOrEmpty(_response) == false)
                {
                    Response.Redirect(_response);
                }
                else
                {
                    Response.Redirect("/asp/Modulos/Default.aspx");
                }
            }
        }
    }

    [WebMethod]
    public static Menus CargarMenu(int MenuId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Menus _este = new Menus();
        if (MenuId == -1)
        {
            MenuId = _este.ListaMenus(_mn, -1, -1, "N", "").Find(x => x.Codigo == 999).Identificador;
        }
        return _este.ListaMenus(_mn, MenuId, -1, "N", "")[0];
    }

    [WebMethod]
    public static List<Menus> Get_Menus()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Menus _este = new Menus();
        return _este.ListaMenus(_mn, -1, -1, "N", "");
    }

    [WebMethod]
    public static string SubidaMarcaje()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return "";
    }


    // Menu CP - Actualizar

    [WebMethod]
    public static string Get_FechaAct(int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        EmpresasCP _este = new EmpresasCP();
        return _este.Get_EmpresaCP(_mn, Empresa).Fact.ToShortDateString();
    }

    [WebMethod]
    public static bool ComprobarFechaAnular(string Fecha, int EmpresaId)
    {
        return false;
    }

    [WebMethod]
    public static List<string[]> Get_DistintasAnulaciones(int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return null;
    }

    [WebMethod]
    public static int AnularActualizacion(int Empresa, string Fecha, string Fichero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return 0;
    }

    // Menu CP - Maestros - Admin
    [WebMethod]
    public static string CopiaBD()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Instalaciones _este = new Instalaciones();
        return _este.CopiarBD(_mn); ;
    }

    [WebMethod]
    public static List<string[]> ListaCopias()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Instalaciones _este = new Instalaciones();
        return _este.Get_DistintasBDCopiadas(_mn);
    }

    [WebMethod]
    public static void RestaurarBD(string Fichero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Instalaciones _este = new Instalaciones();
        _este.RestaurarBD(_mn, Fichero);
    }

    [WebMethod]
    public static List<EmpresasCP> ListaEmpresas()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        EmpresasCP _este = new EmpresasCP();
        return _este.ListaEmpresas(_mn);
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadores(int IdEmpresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.Get_ListaTrabajadores(_mn, "p_trabajadores.empr_id = " + IdEmpresa);
    }

    [WebMethod]
    public static List<TrabajadoresCP> ComprobarTrabajador(string Codigo, int IdEmpresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.ComprobarTrabajador(_mn, Codigo, IdEmpresa);
    }

    [WebMethod]
    public static int BorrarDatosHistorico(int Empresa, string DesdeEmpleado, string HastaEmpleado, string DesdeF, string HastaF)
    {
        return 0;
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
    
    public string PrimeraLetraMayuscula(string Palabra)
    {
        char[] array = Palabra.ToCharArray();
        // Handle the first letter in the string.  
        if (array.Length >= 1)
        {
            if (char.IsLower(array[0]))
            {
                array[0] = char.ToUpper(array[0]);
            }
        }
        // Scan through the letters, checking for spaces.  
        // ... Uppercase the lowercase letters following spaces.  
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i - 1] == ' ')
            {
                if (char.IsLower(array[i]))
                {
                    array[i] = char.ToUpper(array[i]);
                }
            }
        }
        return new string(array);
    }

    public class Enlaces
    {
        public string Enlace { get; set; }
        public string Texto { get; set; }
    }
}