using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Services;
using NominaWeb;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
public partial class Asp_ListadoHcoGenerado : NominaWebBase
{
    public ManagerNomina _mn;

    #region Variables
    private string CodigoSeccTrabADesglosar
    {
        set
        {
            Session["CodigoSeccTrabADesglosar"] = value;
        }
        get
        {
            return (string)Session["CodigoSeccTrabADesglosar"];
        }
    }

    private string BuscarEsto
    {
        set
        {
            Session["BuscarEsto"] = value;
        }
        get
        {
            return (string)Session["BuscarEsto"];
        }
    }

    private string SacarTrabajadoMeses
    {
        set
        {
            Session["SacarTrabajadoMeses"] = value;
        }
        get
        {
            return (string)Session["SacarTrabajadoMeses"];
        }
    }

    private static List<int> IncidenciasAListar
    {
        get;
        set;
    }

    public static List<Incidencias> ListaIncidencias
    {
        get;
        set;
    }




    public static int numero
    {
        get;
        set;
    }

   

    public static string ListadoconP00T00
    {
        get;
        set;
    }

  
    public static List<TrabajadoresCP> ListaTrabajadoresCP
    {
        get;
        set;
    }

  

    private ManagerNomina MNom = new ManagerNomina();

    public static int Pant_emp { get; set; }
    public static string Pant_desdetra { get; set; }
    public static string Pant_hastatra { get; set; }
    public static string Pant_tipomes { get; set; }
    public static string Pant_tipocale { get; set; }
    public static int Pant_ano { get; set; }
    public static int Pant_desdemes { get; set; }
    public static int Pant_hastames { get; set; }
    public static string Pant_desdefecha { get; set; }
    public static string Pant_hastafecha { get; set; }
    public static string Pant_historicooactual { get; set; }
    public static bool Pant_soloactivos { get; set; }
    public static bool Pant_solobajas { get; set; }
    public static bool Pant_aplicarfechavalidez { get; set; }
    public static bool Pant_plantilla { get; set; }
    public static string[] Pant_Trabas { get; set; }
    public static int ListadoId { get; set; }

    #endregion

    Traduccion _elM = new Traduccion();
    private void Inicializar()
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];


        base.InicializarBase();
        this.Master.InicioCP.Visible = false;
        this.Master.InicioPO.Visible = false;
        this.Master.InicioHO.Visible = false;
        this.Master.ImageLogo.Visible = false;
        this.Master.LabDrpEmpresas.Visible = true;
        this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Informes");
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        if (IsPostBack == false)
        {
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
                return;
            }
            ListaTrabajadoresCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
        }



        this.tipo2IdPeriodos.Items.Clear();

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Inicializar();
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.CodigoTrabaj.Text = "";

        if (IsPostBack == false)
        {
            this.ChkVistaSeccion.Checked = true;

            this.CodigoTrabaj.Text = Request.QueryString["TrabId"];


            CargarEmpresas();

            // Cargar drop tipos meses
            ListItem Item;
            Item = new ListItem("Naturales", "N"); this.DrpTiposMes.Items.Add(Item);
            Item = new ListItem("Días Cierre", "C"); this.DrpTiposMes.Items.Add(Item);
            this.DrpTiposMes.SelectedIndex = 0;

            // Cargar drop origen seccion
            ListItem Item1;
            Item1 = new ListItem("Actuales", "A"); this.DrpOrigenSeccion.Items.Add(Item1);
            Item1 = new ListItem("Históricas", "H"); this.DrpOrigenSeccion.Items.Add(Item1);
            this.DrpOrigenSeccion.SelectedIndex = 0;

            // Cargar drop desde hasta mes
            ListItem Item2;
            Item2 = new ListItem("1", "1"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("2", "2"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("3", "3"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("4", "4"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("5", "5"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("6", "6"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("7", "7"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("8", "8"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("9", "9"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("10", "10"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("11", "11"); this.DrpDesdeMes.Items.Add(Item2);
            Item2 = new ListItem("12", "12"); this.DrpDesdeMes.Items.Add(Item2);
            this.DrpDesdeMes.SelectedValue = "1";
            this.DrpHastaMes.SelectedValue = "12";

            // Cargar drop desde hasta mes
            ListItem Item3;
            Item3 = new ListItem("1", "1"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("2", "2"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("3", "3"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("4", "4"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("5", "5"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("6", "6"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("7", "7"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("8", "8"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("9", "9"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("10", "10"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("11", "11"); this.DrpHastaMes.Items.Add(Item3);
            Item3 = new ListItem("12", "12"); this.DrpHastaMes.Items.Add(Item3);
            this.DrpDesdeMes.SelectedValue = "1";
            this.DrpHastaMes.SelectedValue = "12";

            // Cargar drop formato
            ListItem Item4;
            Item4 = new ListItem("Mensual", "M"); this.DrpFormato.Items.Add(Item4);
            Item4 = new ListItem("Personalizado", "P"); this.DrpFormato.Items.Add(Item4);
            this.DrpFormato.SelectedIndex = 0;

            // Cargar drop formato
            ListItem Item5, Item6;
            Item5 = new ListItem("Grupo 1", "S1"); this.DrpVistaGrupos.Items.Add(Item5);
            Item5 = new ListItem("Grupo 2", "S2"); this.DrpVistaGrupos.Items.Add(Item5);
            Item5 = new ListItem("Grupo 3", "S3"); this.DrpVistaGrupos.Items.Add(Item5);
            Item5 = new ListItem("Grupo 4", "S4"); this.DrpVistaGrupos.Items.Add(Item5);
            Item5 = new ListItem("Trab. Nombre", "TR"); this.DrpVistaGrupos.Items.Add(Item5);
            Item6 = new ListItem("Trab. Codigo", "TRC"); this.DrpVistaGrupos.Items.Add(Item6);

            string VistaGrupos = "";
            try
            {
                VistaGrupos = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and a_parametros.nombre = 'LISTADOHCOGENERADO_DROPTRAB' ")[0].Valor;
            }
            catch { }

            if (VistaGrupos == "1")
            {
                this.DrpVistaGrupos.SelectedIndex = 4;
            }
            else
            {
                this.DrpVistaGrupos.SelectedIndex = 0;
            }


            // Rellenar Años de arriba


            //// Rellenar Listados
            //DefinicionListadosCab _estoslc = new DefinicionListadosCab();
            //List<DefinicionListadosCab> _estlc = _estoslc.ListaDefinicionListadosCab("");
            //this.DrpListados.Items.Clear();
            //this.DrpListados.Items.Add(new ListItem("Elija listado", "-1"));
            //foreach (var mrj in _estlc)
            //{
            //    this.DrpListados.Items.Add(new ListItem(mrj.Codi.ToString("0000") + " - " + mrj.Descr, Convert.ToString(mrj.Codi)));
            //}
            //this.DrpListados.SelectedIndex = 0;

            //try
            //{
            //    this.RellenoInicialDeDrops();
            //    this.DrpListados.SelectedIndex = 4;
            //    this.DrpAnosArriba.SelectedIndex = 1;
            //    this.DrpListados_SelectedIndexChanged(null, null);
            //    this.MostrarEnPantallaSegunDisenoListado();
            //}
            //catch { }

            ListaIncidencias = new Incidencias().ListaIncidencias(_mn);
            foreach (var item in ListaIncidencias)
            {
                var newOption = new ListItem(item.Incidencia + " - " + item.NombreIncidencia, item.Identificador.ToString());
                this.tipo1Inci.Items.Add(newOption);
                this.hcoInciGe01.Items.Add(newOption);
                this.hcoInciGe02.Items.Add(newOption);
                this.hcoInciGe03.Items.Add(newOption);
                this.hcoInciGe04.Items.Add(newOption);
                this.hcoInciGe05.Items.Add(newOption);
            }

            // Viene con Trabajador
        }
    }

    private void CargarEmpresas()
    {
        selecEmpresas.DataSource = new EmpresasCP().ListaEmpresas(_mn); // tu método
        selecEmpresas.DataTextField = "razonsocial";
        selecEmpresas.DataValueField = "Empresa";
        selecEmpresas.DataBind();
    }

    [WebMethod]
    public static int Graf(string Codigo, int Columna)
    {
        return 1;
    }

    [WebMethod]
    public static List<EmpresasCP> Get_Empresas()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        EmpresasCP _este = new EmpresasCP();
        return _este.ListaEmpresas(_mn);
    }

    [WebMethod]
    public static List<Grupos> ListaSecciones()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Grupos _este = new Grupos();
        return _este.ListaMaestroGrupos(_mn, "N");
    }
    //[WebMethod]
    //public static List<GruposAlternativas> ListaSeccionesAlternativas()
    //{
    //    GruposAlternativas _este = new GruposAlternativas();
    //    return _este.ListaMaestroAlternativas("", "");
    //}

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadores(int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        ManagerNomina _este = new ManagerNomina();
        List<TrabajadoresCP> lista = _este.LupaTrabajadoresEmp(_mn, Empresa);
        return lista;
    }

    [WebMethod]
    public static List<TrabajadoresCP> ComprobarCodigo(string Codigo, int Empresa)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        TrabajadoresCP _este = new TrabajadoresCP();

        return _este.ComprobarTrabajador(_mn, Codigo, Empresa);
    }

    [WebMethod]
    public static string Get_Fechas(string TipoMes, int Anio, int DesdeMes, int HastaMes)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        ManagerNomina _este = new ManagerNomina();
        return _este.MontaFechas(_mn, TipoMes, Anio, DesdeMes, HastaMes, "N");
    }

    [WebMethod]
    public static string Get_MinMaxAnos()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return "";
    }

    [WebMethod]
    public static string Get_ListadosCab()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return "";
    }

    [WebMethod]
    public static List<Incidencias> Get_Incidencias()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Incidencias _este = new Incidencias();
        return _este.ListaIncidencias(_mn);
    }

    [WebMethod]
    public static int Get_Parametros()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return 1;
    }

    [WebMethod]
    public static int ComprobarY()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        return 1;
    }

    #region Rellenar drops
    protected void RellenoInicialDeDrops()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];


        // Rellenar Empresas
        this.DrpEmpresas.Items.Clear();
        this.DrpEmpresas.Items.Add(new ListItem("Todas", "-1"));
        List<EmpresasAdmin> distintasempr = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, "");
        foreach (EmpresasAdmin mrj in distintasempr)
        {
            this.DrpEmpresas.Items.Add(new ListItem(mrj.CodigoYNombre, Convert.ToString(mrj.Codigo)));
        }
        this.DrpEmpresas.SelectedIndex = 0;
    }

    protected void RellenarCambioDrops()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    }

    protected void RellenarDropTrabajadoresSeccion()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    #endregion

    #region Cambio elemento del drop
    protected void DrpListados_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

    }

    protected void DrpAnosArriba_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    protected void DrpTrabajadoresSeccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.LbError.Text = "";
        this.LbError.Visible = false;

        this.SacarTrabajadoMeses = "S";
        this.BuscarEsto = Convert.ToString(this.DrpTrabajadoresSeccion.SelectedValue);
        this.MostrarSoloDosColumnasGrDatos(this.DrpTrabajadoresSeccion.SelectedItem.Text);
        this.SacarTrabajadoMeses = "N";
        if (this.DrpTrabajadoresSeccion.SelectedIndex == 0)
        {
            this.GrMesesTrab.Visible = false;
        }
    }

    protected void DrpVistaGrupos_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpEmpresas_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpTrabajadoresArriba_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpGrup1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpGrup2_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpGrup3_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void DrpGrup4_SelectedIndexChanged(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.ActivarCambiosDrops();
    }

    protected void ActivarCambiosDrops()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.LbDetalleMeses.Visible = false;
        this.DrpTrabajadoresSeccion.Visible = false;
        this.LbError.Visible = false;
        this.GrDatos.Visible = false;
        this.RellenarCambioDrops();
        this.MostrarEnPantallaSegunDisenoListado();
    }
    #endregion

    #region Grid principal (GrDatos)

    protected void GrDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    protected void GrDatos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    #endregion

    #region Grid Seccion-Meses (GrMesesSecc)
    protected void GrMesesSecc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    #endregion

    #region Grid Trabajador-Meses (GrMesesTrab)
    protected void GrMesesTrab_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    #endregion

    #region Botones aceptar y cancelar de los sliders ANTIGUO
    protected void BtCancelarFiltros_Click(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.PnlMasOpciones.Visible = false;
        this.PnlRdoGrid.Visible = true;
    }

    protected void BtAplicarFiltros_Click(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        //this.PnlMasOpciones.Visible = false;
        //this.PnlRdoGrid.Visible = true;
        //if (this.DrpAnos.SelectedValue != "-1")
        //{
        //    this.DrpAnosArriba.SelectedIndex = this.DrpAnos.SelectedIndex;
        //    this.BuscarDespuesDeFiltro();
        //}
    }
    #endregion

    [WebMethod]
    public static void DefinirVariables(int EmpresaId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        Pant_emp = EmpresaId;
        Pant_desdetra = "";
        Pant_hastatra = "";

       
    }

    #region Búsqueda inicial (para una demo) o desde sliders o drop cambio de año
    protected void BuscarDespuesDeFiltro(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        this.PrimeraCarga.Text = "";

        this.hcoGe01.Items.Clear();
        this.hcoGe02.Items.Clear();
        this.hcoGe03.Items.Clear();
        this.hcoGe04.Items.Clear();
        this.hcoGe05.Items.Clear();

        //this.hcoInciGe01.Items.Clear();
        //this.hcoInciGe02.Items.Clear();
        //this.hcoInciGe03.Items.Clear();
        //this.hcoInciGe04.Items.Clear();
        //this.hcoInciGe05.Items.Clear();

        var newOption = new ListItem("0", "0");
        this.hcoGe01.Items.Add(newOption);
        this.hcoGe02.Items.Add(newOption);
        this.hcoGe03.Items.Add(newOption);
        this.hcoGe04.Items.Add(newOption);
        this.hcoGe05.Items.Add(newOption);


    }

    protected void ParaElgoibar(List<Incidencias> _lasinci)
    {
        string _elgoibaarrasateSaldoPos = "11"; string _elgoibaarrasateSaldoNeg = "10"; string _elgoibaarrasateSaldoDif = "80";

    }

    // Desde las busquedas o desde los drops, con los datos en bruto 
    // monta el resumen segun esa nueva busqueda o ese nuevo drop
    protected void MostrarEnPantallaSegunDisenoListado()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    protected void MostrarTodasLasColumnasGrDatos()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    #endregion

    #region Búsqueda de una sección o trabajador en concreto (meses 1-12)
    protected void MostrarSoloDosColumnasGrDatos(string buscaunsolotrabajador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    #endregion

    #region CrystalReports
    protected void Crystal_ListadoGeneradoPDF(object sender, EventArgs e)
    {
        this.Crystal_ListadoGenerado("pdf");
    }

    protected void Crystal_ListadoGeneradoWORD(object sender, EventArgs e)
    {
        this.Crystal_ListadoGenerado("word");
    }

    protected void Crystal_ListadoGeneradoEXCEL(object sender, EventArgs e)
    {
        this.Crystal_ListadoGenerado("excel");
    }

    public void Crystal_ListadoGenerado(string tipo)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }

    // Si ha elegido cualquiera de los 2 formatos por meses, va por aqui
    // ya que tiene que leer de nuevo, desde el principio (es distinta esta
    // lectura que la inicial (agrupada y más rapida) que esta (por meses)
    public void Crystal_ListadoGeneradoPorMeses(string tipo,
                                    bool _rupturaporseccion,
                                    bool _saltopaginaporseccion,
                                    bool _soloresumen,
                                    int seccionruptura,
                                    string desdegr,
                                    string hastagr)
    {

    }
    #endregion

    #region Volcar Datos

    protected void ProcesoVolcarDatos(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
    #endregion

    #region Otro Excel
    protected void OtroExcel()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
    }
   #endregion

}
