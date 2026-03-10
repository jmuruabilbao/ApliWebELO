using NominaWeb;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;

public partial class Asp_CreaDato : NominaWebBase
{
    public ManagerNomina _mn;


    protected void descargarExcel(object sender, EventArgs e)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        string json = hdParametros.Value;

        var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        var parametros = serializer.Deserialize<Dictionary<string, string>>(json);

        string nombreTabla = parametros["tabla"];
        string select = parametros["select"];
        string where = parametros["where"];
        string contenido = parametros["contenido"];
        var list = new List<Dictionary<string, object>>();
        if (contenido == "")
        {
            list = new CreaInsert().selectSeleccionado(_mn, nombreTabla, select, where);
        }
        else
        {
            list = new CreaInsert().selectPersonalizado(_mn, contenido);
        }
        

        if (list == null || list.Count == 0)
            return;

        using (var p = new OfficeOpenXml.ExcelPackage())
        {
            var ws = p.Workbook.Worksheets.Add("DATOS");

            var columnas = list.First().Keys.ToList();
            var columnaFechas = new List<int>();

            ws.Cells[1, 1, list.Count + 1, columnas.Count].AutoFilter = true;

            // Cabeceras
            for (int col = 0; col < columnas.Count; col++)
            {
                ws.Cells[1, col + 1].Value = columnas[col];
                ws.Cells[1, col + 1].Style.Font.Bold = true;
            }

            // Datos
            for (int fila = 0; fila < list.Count; fila++)
            {
                for (int col = 0; col < columnas.Count; col++)
                {
                    object valor = null;
                    list[fila].TryGetValue(columnas[col], out valor);
                    if (valor is DateTime)
                    {
                        var fecha = (DateTime)valor;
                        if (fecha.Hour == 0 && fecha.Minute == 0 && fecha.Second == 0)
                        {
                            ws.Cells[fila + 2, col + 1].Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        else
                        {
                            ws.Cells[fila + 2, col + 1].Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";
                        }
                        ws.Cells[fila + 2, col + 1].Value = fecha;
                        for (int i = 0; i < columnaFechas.Count; i++)
                        {
                            if (columnaFechas[i] != col + 1)
                            {
                                columnaFechas.Add(col + 1);
                            }
                        }
                        if (columnaFechas.Count == 0)
                        {
                            columnaFechas.Add(col + 1);
                        }
                    }
                    else if(valor == null || valor is DBNull)
                    {
                        // Celda vacía, no asignar nada
                    }
                    else
                    {
                        ws.Cells[fila + 2, col + 1].Value = valor;
                    }
                    
                }
            }

            ws.Cells.AutoFitColumns(0);
            for (int i = 0; i < columnaFechas.Count; i++)
            {
                using (var range = ws.Cells[2, columnaFechas[i], list.Count + 1, columnaFechas[i]])
                {
                    range.Style.Numberformat.Format = DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
                }
            }
            

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment; filename=Excel" + nombreTabla + ".xlsx");
            Response.BinaryWrite(p.GetAsByteArray());
            Response.End();
        }
    }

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
    public static List<Dictionary<string, object>> selectSeleccionado(string nombreTabla, string select, string where, string person)
    {
        List<Dictionary<string, object>> list;
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        if (_mn != null)
        {
            if (person == "")
            {
                list = new CreaInsert().selectSeleccionado(_mn, nombreTabla, select, where);
            } else
            {
                list = new CreaInsert().selectPersonalizado(_mn, person);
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
    public static string generarComprimirTXT(string contenido, string nombreTabla)
    {
        string rutaTemp = HttpContext.Current.Server.MapPath("~/Temp/");

        if (!Directory.Exists(rutaTemp))
            Directory.CreateDirectory(rutaTemp);

        string nombreBase = nombreTabla;
        
        if (nombreTabla == "")
        {
            nombreBase = "txtPersonalizado";
        }

        string rutaZip = Path.Combine(rutaTemp, nombreBase + ".zip");

        using (MemoryStream ms = new MemoryStream())
        {
            using (ZipArchive zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                var entry = zip.CreateEntry(nombreBase + ".txt");

                using (StreamWriter writer = new StreamWriter(entry.Open(), Encoding.UTF8))
                {
                    writer.Write(contenido);
                }
            }

            System.IO.File.WriteAllBytes(rutaZip, ms.ToArray());
        }

        // 👇 devolvemos la ruta relativa
        return "/Temp/" + nombreBase + ".zip";
    }
}