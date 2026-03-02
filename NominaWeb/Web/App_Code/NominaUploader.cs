using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.IO;
using System.Configuration;
using NominaWeb;

/// <summary>
/// Summary description for NominaUploader
/// </summary>
[WebService(Namespace = "http://www.berbahr.com/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class NominaUploaderWs : System.Web.Services.WebService
{

    public static Logines _loginconectado;

    public NominaUploaderWs()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 

    }

    [WebMethod]
    public bool GuardarMarcaje(string Tarjeta)
    {
        ManagerNomina _mntmp = new ManagerNomina();
        _mntmp.login_datos = new Logines();
        _mntmp.login_datos.instalacion_datos = new Instalaciones();
        _mntmp.login_datos.instalacion_datos.Conexion = "Server=5.56.60.114;Database=SligaVesuvius;User ID=SLI;Password=SLI;Trusted_Connection=False";
        _mntmp.login_datos.instalacion_datos.IdInstalacion = 120;
        _mntmp.login_datos.instalacion_datos.EmpresaEstad = 0;
        _mntmp.login_datos.instalacion_datos.CentroEstad = 0;
        _mntmp.login_datos.instalacion_datos.GrupoEstad = 0;

        ManagerNomina _mn = _mntmp;

        new ParametrosGenericos().CrearMaestroParametrosGenericos(_mn, "CargadoDesdeWS", Tarjeta, DateTime.Now.ToLongTimeString());

        return true;
    }

    [WebMethod(Description = "Guarda un archivo en la ruta correcta según los parámetros")]
    public bool GuardarArchivo(string CarpetaNomina,
                              string ConexionBD,
                              string Empresa,
                              string Trabajador,
                              string Tipo,
                              string Anyo,
                              string Mes,
                              string docname,
                              Byte[] docbinaryarray)
    {
        ManagerNomina MNom = new ManagerNomina();

        bool DESDE_MOVIL = false;
        bool DESDE_NOMINAUPLOADER = true;
        string _desdeaqui = new ManagerNomina().CryptoAige("D", ConexionBD);
        _loginconectado = new Logines().ComprobarAcceso("", "", _desdeaqui, DESDE_MOVIL, DESDE_NOMINAUPLOADER,"","N");

        NominaWeb.ManagerNomina MiManager1 = new NominaWeb.ManagerNomina(_loginconectado.Instalacion, _loginconectado.Conexion);
        MiManager1.login_datos = _loginconectado;

        Instalaciones _datosinstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(MiManager1, _loginconectado.Instalacion, _loginconectado.Conexion);
        MiManager1.login_datos.instalacion_datos = _datosinstalacion;

        string _email_aviso_asunto = ""; string _email_aviso_cuerpo = "";
        try
        {
            _email_aviso_asunto = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(MiManager1, " and nombre = 'AVISO_ENVIO_NOMINA_ASUNTO' ")[0].Valor);
        }
        catch { }
        try
        {
            _email_aviso_cuerpo = Convert.ToString(new ParametrosGenericos().ListaMaestroParametrosGenericos(MiManager1, " and nombre = 'AVISO_ENVIO_NOMINA_CUERPO' ")[0].Valor);
        }
        catch { }
        _email_aviso_cuerpo = _email_aviso_cuerpo.Replace("_WW_", "<br />");

        bool ProcesoOk = true;
        FileStream objfilestream = null;
        string SaveDirPath1 = null;

        if (docbinaryarray.Length > 0)
        {
            try
            {

                // Sustituir 
                // c:\\z-javi\\apliweb\\nominaweb\\web\\Carpetas\\TrabNominas/001001/0090/Nóminas/2017/7/
                // y poner 
                // ~/Carpetas/TrabNominas/001001/0090/Nóminas/2017/7/

                string _carpeta = MiManager1.login_datos.instalacion_datos.RutaNominas;
                int _posicion = _carpeta.LastIndexOf("\\Carpetas");
                _carpeta = @"~\" + _carpeta.Substring(_posicion, _carpeta.Length - _posicion);
                _carpeta = _carpeta.Replace(@"\", @"/");

                SaveDirPath1 = _carpeta
                            + "/" + Empresa
                            + "/" + Trabajador
                            + "/" + Tipo
                            + "/" + Anyo
                            + "/" + Mes + "/";

                if (SaveDirPath1.Substring(SaveDirPath1.Length - 1, 1) != "/")
                {
                    //Forzamos a que la ruta acabe con "\" si no lo hace.
                    SaveDirPath1 = SaveDirPath1 + "/";
                }


                SaveDirPath1 = Server.MapPath(SaveDirPath1);
                //Verificamos si el directorio existe y si no es así lo creamos.
                if (Directory.Exists(SaveDirPath1) == false)
                {
                    Directory.CreateDirectory(SaveDirPath1);
                }

                objfilestream = new FileStream(SaveDirPath1 + docname, FileMode.Create, FileAccess.ReadWrite);
                objfilestream.Write(docbinaryarray, 0, docbinaryarray.Length);
                objfilestream.Close();
                Crypto Encriptador = new Crypto();
                Encriptador.EncriptarFicheroNominaUploader(MiManager1, _carpeta, SaveDirPath1 + docname, SaveDirPath1 + docname + ".encrypt");
            }
            catch
            {
                ProcesoOk = false;
            }

        }
        else
        {
            ProcesoOk = false;
            SaveDirPath1 = null;
            docname = null;
        }
        return ProcesoOk;
    }
}

