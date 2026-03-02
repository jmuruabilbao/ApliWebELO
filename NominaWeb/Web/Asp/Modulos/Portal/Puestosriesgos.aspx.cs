using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using NominaWeb;

public partial class Asp_Puestoriesgos : NominaWebBase
{
    public ManagerNomina _mn;

    #region Inicializar
    private void Inicializar()
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        

        this.InicializarBase();
		Traduccion _elM = new Traduccion();
        this.Master.InicioCP.Visible = false;
        this.Master.InicioPO.Visible = false;
        this.Master.InicioHO.Visible = false;
        this.Master.ImageLogo.Visible = false;
        this.Master.LabDrpEmpresas.Visible = false;
        this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Puestos Riesgos");
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Inicializar();
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (IsPostBack == false)
        {
        }
    }
    #endregion

    [WebMethod]
    public static int ObtenerValorMaximo (int Idriesgo)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ObtenerValorMaximo(_mn, Idriesgo);
    }
    
    [WebMethod]
    public static void UpdateRegistro(int ValorMinimo, int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        _este.ActualizarAsignacion(_mn, ValorMinimo, Identificador);
    }

   [WebMethod]
    public static List<Puestoriesgos> ListaRiesgosDePuesto(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ListaRiesgosDePuesto(_mn, Identificador);
    }

    [WebMethod]
    public static List<Puestoriesgos> ListaDeAsignacion(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ListaDeAsignacion(_mn, Identificador);
    }

    [WebMethod]
    public static List<Puestoriesgos> ListaInicio()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ListaMaestroPuestos(_mn);
    }

    [WebMethod]
    public static List<Puestoriesgos> ListaOtros()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ListaOtrosPuestoriesgos(_mn);
    }
    
    [WebMethod]
    public static void InsertNuevo(int Idpuesto, int Idriesgo, int ValorMinimo)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        _este.InsertNuevo(_mn, Idpuesto,  Idriesgo, ValorMinimo);
    }
    
    [WebMethod]
    public static void BorrarNuevo(int Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        _este.BorrarNuevo(_mn, Id);
    }


}