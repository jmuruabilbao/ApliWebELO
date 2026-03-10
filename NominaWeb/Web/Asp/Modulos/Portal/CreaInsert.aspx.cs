using NominaWeb;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web;
using System.Web.Services;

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
    public static string generarComprimirSQL(string contenido, string nombreTabla, bool delete)
    {
        string rutaTemp = HttpContext.Current.Server.MapPath("~/Temp/");

        if (!Directory.Exists(rutaTemp))
            Directory.CreateDirectory(rutaTemp);

        if (delete)
        {
            contenido = "DELETE FROM " + nombreTabla + ";" + Environment.NewLine + contenido;
        }

        string nombreBase = "INSERT_" + nombreTabla;
        string rutaZip = Path.Combine(rutaTemp, nombreBase + ".zip");

        using (MemoryStream ms = new MemoryStream())
        {
            using (ZipArchive zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                var entry = zip.CreateEntry(nombreBase + ".sql");

                using (StreamWriter writer = new StreamWriter(entry.Open(), Encoding.UTF8))
                {
                    writer.Write(contenido);
                }
            }

            File.WriteAllBytes(rutaZip, ms.ToArray());
        }

        // 👇 devolvemos la ruta relativa
        return "/Temp/" + nombreBase + ".zip";
    }
}