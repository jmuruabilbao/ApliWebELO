using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.Services;
using NominaWeb;

public partial class Asp_CreaInsert : NominaWebBase
{
    public ManagerNomina _mn;

    [WebMethod(EnableSession = true)]
    public static List<string> loadTables()
    {
        List<string> list;
        ManagerNomina _mn = (ManagerNomina) HttpContext.Current.Session["ManagerNomina"];
        if (_mn != null)
        {
            list = new CreaInsert().CargarTablas(_mn);
        }
        else
        {
            Console.WriteLine("Es null");
            throw new Exception("La sesión ha expirado o ManagerNomina no está inicializado.");
        }

        return list;
    }

    [WebMethod(EnableSession = true)]
    public static List<string> loadCamposByTablas(string nombreTabla)
    {
        List<string> list;
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (_mn != null)
        {
            list = new CreaInsert().CargarCamposPorTabla(_mn, nombreTabla);
        }
        else
        {
            Console.WriteLine("Es null");
            throw new Exception("La sesión ha expirado o ManagerNomina no está inicializado.");
        }

        return list;
    }

    [WebMethod(EnableSession = true)]
    public static List<Dictionary<string, object>> whereSeleccionado(string nombreTabla, string where)
    {
        List<Dictionary<string, object>> list;
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (_mn != null)
        {
            list = new CreaInsert().whereSeleccionado(_mn, nombreTabla, where);
            foreach (var fila in list)
            {
                foreach (var kvp in fila)
                {
                    Console.WriteLine(kvp.Key + " = " + kvp.Value);
                }
                Console.WriteLine("--------------------");
            }
        }
        else
        {
            Console.WriteLine("Es null");
            throw new Exception("La sesión ha expirado o ManagerNomina no está inicializado.");
        }

        return list;
    }

    [WebMethod(EnableSession = true)]
    public static void generarComprimirSQL(string contenido, string nombreTabla, bool delete)
    {
        string rutaTemp = HttpContext.Current.Server.MapPath("~/Temp/");
        if (!Directory.Exists(rutaTemp))
            Directory.CreateDirectory(rutaTemp);

        string rutaArchivo = Path.Combine(rutaTemp, "INSERT_" + nombreTabla + ".sql");
        string archivoZip = Path.Combine(rutaTemp, "INSERT_" + nombreTabla + ".zip");

        if (delete)
        {
            contenido = "DELETE FROM " + nombreTabla + ";\n" + contenido;
        }
        File.WriteAllText(rutaArchivo, contenido);

        using (ZipArchive zip = ZipFile.Open(archivoZip, ZipArchiveMode.Create))
        {
            zip.CreateEntryFromFile(rutaArchivo, Path.GetFileName(rutaArchivo));
        }
        File.Delete(rutaArchivo);
    }
}