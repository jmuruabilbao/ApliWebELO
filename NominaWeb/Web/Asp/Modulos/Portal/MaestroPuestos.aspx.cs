using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Services;
using NominaWeb;
using System.Data;
using System.IO;

public partial class Asp_MaestroPuestos : NominaWebBase
{
    public ManagerNomina _mn;

    #region Inicializar
    private ManagerNomina MNom = new ManagerNomina();
    Traduccion _elM = new Traduccion();
    public static string RutaDocumentosCarpeta { get; set; }
    private void Inicializar()
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];


        this.InicializarBase();
        Traduccion _elM = new Traduccion();
        this.Master.InicioCP.Visible = false;
        this.Master.InicioPO.Visible = false;
        this.Master.InicioHO.Visible = false;
        this.Master.ImageLogo.Visible = false;
        this.Master.LabDrpEmpresas.Visible = true;
        this.Master.LbCabecera.Text = _elM.Traduce(_mn, "Puestos");
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Inicializar();
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (IsPostBack == false)
        {
            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            string[] Args = this.MNom.GetPerfil(_mn, currentPageFileName);
            //No permitir el acceso
            if (Args[0] == "N") { this.PermisoAcceso.Text = "N"; }
            //No permitir altas
            if (Args[1] == "N") { this.ImgAnadir.Visible = false; }
            //No permitir borrar
            if (Args[2] == "N") { this.ImgBorrar.Visible = false; }
            //No permitir modificar
            if (Args[3] == "N") { this.PermisoModificar.Text = "N"; }
            //No permitir ofimatica
            if (Args[4] == "N") { }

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
        }
    }
    #endregion

    [WebMethod]
    public static List<TrabajadoresCP> ComprobarCodigo(string Codigo)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        TrabajadoresCP _este = new TrabajadoresCP();
        return _este.ComprobarTrabajador(_mn, Codigo, _mn.login_datos.empresa_actual);
    }

    [WebMethod]
    public static int ComprobarCodigoPuesto(int Codigo, int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.ComprobarCodigo(_mn, Codigo, Identificador);
    }

    [WebMethod]
    public static int ComprobarNombre(string Nombre, int Identificador, int TipoPuesto)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.ComprobarNombre(_mn, Nombre, Identificador, TipoPuesto);
    }

    [WebMethod]
    public static void UpdateRegistro(string Codigo, string Nombre, int Identificador, string Desde, string Hasta, int Numero, string Observaciones, string TipoPuesto, int Grado_Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        _este.ActualizarMaestroMaestroPuestos(_mn, Codigo, Nombre, Identificador, Desde, Hasta, Numero, Observaciones, TipoPuesto, Grado_Id);


        Documentos _accesoD = new Documentos();
        string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "N");

        // Cargar _listaadjuntos si es que ha subido algo a tmp
        string _listaadjuntos = "";
        string[] _adjuntos = Directory.GetFiles(_carpetaTmp, "*.*").Select(path => Path.GetFileName(path)).ToArray();
        for (int j = 0; j < _adjuntos.Length; j++)
        {
            _listaadjuntos += _adjuntos[j] + ";";
        }
        if (_listaadjuntos.Length > 0)
        {
            _listaadjuntos = _listaadjuntos.Substring(0, _listaadjuntos.Length - 1);
        }

        if (string.IsNullOrEmpty(_listaadjuntos) == false)
        {
            //string[] Args0 = _accesoD.DondeGuardarFin(_mn, ManagerNomina.DOCUMENTO_PUESTO, Identificador);
            //string _carpetaFin = Convert.ToString(Args0[0]);
            //string _tipoOrigenEnTablaC_Documentos = Convert.ToString(Args0[1]);

            _accesoD.GuardarDocumento(_mn,
                                      ManagerNomina.DOCUMENTO_PUESTO,
                                      Nombre,
                                      -1, // AreaID (SOLO PARA TIPO TRAB)
                                      "", // informacion del documento
                                      "P", // publico o privado (P=publico)
                                      Identificador,
                                      _listaadjuntos,
                                      _carpetaTmp,
                                      true,
                                      "N", "", "N");
        }

    }

    [WebMethod]
    public static string BorreRegistro(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.BorrarMaestroMaestroPuestos(_mn, Identificador);
    }

    [WebMethod]
    public static string DesencriptaFichero(string NombreFichero)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Documentos _accesoD = new Documentos();
        string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "N");
        try
        {
            NombreFichero = _accesoD.DesEncriptarFichero(RutaDocumentosCarpeta + "\\" + NombreFichero, _carpetaTmp, "R");
            return _mn.login_datos.Instalacion + "/" + _mn.login_datos.Identificador + "/" + NombreFichero;
        }
        catch
        {
            return "";
        }
    }

    [WebMethod]
    public static void CrearRegistro(string Codigo, string Nombre, string Desde, string Hasta, int Numero, string Observaciones, string TipoPuesto, int Grado_Id)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        int _idCreado = _este.CrearMaestroMaestroPuestos(_mn, Codigo, Nombre, Desde, Hasta, Numero, Observaciones, TipoPuesto, Grado_Id);


        Documentos _accesoD = new Documentos();
        string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "N");

        // Cargar _listaadjuntos si es que ha subido algo a tmp
        string _listaadjuntos = "";
        string[] _adjuntos = Directory.GetFiles(_carpetaTmp, "*.*").Select(path => Path.GetFileName(path)).ToArray();
        for (int j = 0; j < _adjuntos.Length; j++)
        {
            _listaadjuntos += _adjuntos[j] + ";";
        }
        if (_listaadjuntos.Length > 0)
        {
            _listaadjuntos = _listaadjuntos.Substring(0, _listaadjuntos.Length - 1);
        }

        if (string.IsNullOrEmpty(_listaadjuntos) == false && _idCreado > 0)
        {
            //string[] Args0 = _accesoD.DondeGuardarFin(_mn, ManagerNomina.DOCUMENTO_PUESTO, _idCreado);
            //string _carpetaFin = Convert.ToString(Args0[0]);
            //string _tipoOrigenEnTablaC_Documentos = Convert.ToString(Args0[1]);

            _accesoD.GuardarDocumento(_mn,
                                      ManagerNomina.DOCUMENTO_PUESTO,
                                      Nombre,
                                      -1, // AreaID (SOLO PARA TIPO TRAB)
                                      "", // informacion del documento
                                      "P", // publico o privado (P=publico)
                                      _idCreado,
                                      _listaadjuntos,
                                      _carpetaTmp,
                                      true,
                                      "N", "N", "N");
        }

    }

    [WebMethod]
    public static List<MaestroPuestos> Get_Data()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<MaestroPuestos> _estos = new MaestroPuestos().ListaMaestroMaestroPuestos(_mn, null);
        return _estos ;
    }

    [WebMethod]
    public static List<MaestroPuestos> PuestoDelTrabajador(int TrabCod, string TipoPuesto)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.ListaPuestoDelTrabajador(_mn, TrabCod.ToString(), TipoPuesto, "").OrderBy(x => x.Codigo).ToList();
    }

    [WebMethod]
    public static MaestroPuestos Get_Linea(int Identificador)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.ListaMaestroMaestroPuestos(_mn, " and t_maestropuestos.id = '" + Identificador + "' ")[0];
    }

    [WebMethod]
    public static List<TrabajadoresAdmin> ListarTrabajadoresPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        MaestroPuestos _este = new MaestroPuestos();
        return _este.ListarTrabajadoresPuestos(_mn, " and t_trabajadorpuesto.puesto_id = '" + PuestoId + "' ");
    }

    [WebMethod]
    public static List<Puestoriesgos> ListarRiesgosPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoriesgos _este = new Puestoriesgos();
        return _este.ListaRiesgosDePuesto(_mn, PuestoId);
    }

    [WebMethod]
    public static List<PuestosCapacidades> ListarCapacidadesPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        PuestosCapacidades _este = new PuestosCapacidades();
        return _este.Get_ListaPuestosCapacidades(_mn, " and t_puestocapacidad.puesto_id = '" + PuestoId + "' ");
    }

    [WebMethod]
    public static List<Puestoformaciones> ListarFormacionesPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        Puestoformaciones _este = new Puestoformaciones();
        return _este.Get_ListaPuestosFormaciones(_mn, " and t_puestoformacion.puesto_id = '" + PuestoId + "' ");
    }

    [WebMethod]
    public static List<Documentos> ListarDocumentosPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<Documentos> LosDocus = new List<Documentos>();
        List<Documentos> _ListaDocumentos = new Documentos().ListaMaestroDocumentos(_mn, "and c_documentos.origen='PUES' and c_documentos.origen_id= '" + PuestoId + "' ");

        if (_ListaDocumentos.Count > 0)
        {
            RutaDocumentosCarpeta = _ListaDocumentos[0].Ruta;
            string[] _adjuntos = Directory.GetFiles(RutaDocumentosCarpeta, "*.*").Select(path => Path.GetFileName(path)).ToArray();
            for (int j = 0; j < _adjuntos.Length; j++)
            {
                Documentos ElDocu = new Documentos();
                ElDocu.Nombre = _adjuntos[j];
                ElDocu.Identificador = _ListaDocumentos[0].Identificador;

                LosDocus.Add(ElDocu);
            }
        }

        return LosDocus;
    }

    [WebMethod]
    public static List<Documentos> ListarDocumentosVacaPuestos(int PuestoId)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<Documentos> _este = new Documentos().ListaMaestroDocumentos(_mn, "and c_documentos.origen='VACA' and c_documentos.origen_id= '" + PuestoId + "' ");
        return _este;
    }

    [WebMethod]
    public static List<TrabajadoresCP> LupaTrabajadores(int AltaOMod)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        ManagerNomina _este = new ManagerNomina();
        return _este.LupaTrabajadores(_mn, AltaOMod);
    }

    [WebMethod]
    public static List<MaestroCodigosGrado> GetCodigosGrado()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<MaestroCodigosGrado> _codigosgrado = new MaestroCodigosGrado().ListaMaestroCodigosGrado(_mn, "");
        return _codigosgrado;
    }

    protected void ListadoPuestosEXCEL(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        this.ListadoExcelPuestos();
    }

    protected void ListadoExcelSoloNombre(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        this.ListadoExcelSoloN();
    }


    protected void ListadoExcelPuestos()
    {
        //ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        //List<MaestroPuestos> datosexcel = new TrabajadoresPuestos().ListaTrabajadoresPuestosaExcel(_mn, "");
        //StringWriter excelDoc = new StringWriter();

        //// Cabeceras del Excel
        //excelDoc.WriteLine("PUESTO" + ";" +
        //                   "TRABAJADOR");

        //// Lineas del Excel
        //foreach (MaestroPuestos este in datosexcel)
        //{
        //    excelDoc.WriteLine(este.Codigo + ";" +
        //                       este.Nombre);
        //}
        //excelDoc.Close();

        //System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();

        //Response.Clear();
        //Response.ClearContent();
        //Response.ClearHeaders();
        //Response.ContentEncoding = System.Text.Encoding.Unicode;
        //Response.ContentType = "application/octet-stream";
        //Response.AppendHeader("Content-Disposition", "attachment; filename=Puestos.csv");
        //Response.BinaryWrite(encoding.GetBytes(excelDoc.ToString()));
        //Response.End();
    }

    protected void ListadoExcelSoloN()
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        List<MaestroPuestos> _estos = new MaestroPuestos().ListaMaestroMaestroPuestos(_mn, null);
        StringWriter excelDoc = new StringWriter();

        // Cabeceras del Excel
        if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // IrizarEM
        {
            excelDoc.WriteLine("PUESTO" + ";" + "NOMBRE" + ";" + "Tipo" + ";" + "Nivel");
        }
        else
        {
            excelDoc.WriteLine("PUESTO" + ";" + "NOMBRE");
        }
        // Lineas del Excel
        foreach (MaestroPuestos este in _estos)
        {
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 137) // IrizarEM
            {
                excelDoc.WriteLine(este.Codigo + ";" + este.Nombre + ";" + este.TipoPuestoNombre + ";" + este.Nom_y_CodGrado);
            }
            else
            {
                excelDoc.WriteLine(este.Codigo + ";" + este.Nombre);
            }
        }
        excelDoc.Close();

        System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();

        Response.Clear();
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.ContentType = "application/octet-stream";
        Response.AppendHeader("Content-Disposition", "attachment; filename=PuestosN.csv");
        Response.BinaryWrite(encoding.GetBytes(excelDoc.ToString()));
        Response.End();
    }

}
