<%@ WebHandler Language="C#" Class="Handler" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web.SessionState;
using NominaWeb;

public class Handler : IHttpHandler, IRequiresSessionState
{

    public void ProcessRequest(HttpContext context)
    {
        ManagerNomina _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        //context.Response.ContentType = "text/plain";
        //context.Response.Write("Hello World");

        //context.Response.ContentType = "text/plain";

        Documentos _accesoD = new Documentos();

        string TipoDocumento = context.Request.QueryString["Origen"];
        string NombreDocume = context.Request.QueryString["Nombre"];
        int OrigenId = Convert.ToInt32(context.Request.QueryString["OrigenId"]);

        string CodigoPC = "";

        if (TipoDocumento == "FAPC")
        {
            OrigenId = -1;
            CodigoPC = context.Request.QueryString["CodigoPC"];
        }

        try
        {
            // Sólo borrar el documento anterior para los albaranes (sólo puede haber un documento por albarán)
            if (TipoDocumento == "FAAL")
            {
                new Documentos().BorrarMaestroDocumentosSegunOrigen(_mn, TipoDocumento, OrigenId);
            }
            string _carpetaTmp = _accesoD.GetDondeGuardarDocumentoTmp(_mn, "S");

            HttpPostedFile PostedFile = context.Request.Files[0];
            string FileName = System.IO.Path.GetFileName(PostedFile.FileName);
            PostedFile.SaveAs(_carpetaTmp + "\\" + FileName);


            // Cargar _listaadjuntos si es que ha subido algo a tmp
            string _listaadjuntos = "";
            string[] _adjuntos = Directory.GetFiles(_carpetaTmp, "*.*").Select(path => Path.GetFileName(path)).ToArray();
            for (int j = 0; j < _adjuntos.Length; j++)
            {
                _listaadjuntos += _adjuntos[j] + ";";
            }

            _listaadjuntos = _listaadjuntos.Substring(0, _listaadjuntos.Length - 1);

            int _nuevoDocuId = _accesoD.GuardarDocumento(_mn,
                                        TipoDocumento,
                                        NombreDocume,
                                        -1, // AreaID (SOLO PARA TIPO TRAB)
                                        "", // informacion del documento
                                        "S",
                                        OrigenId,
                                        _listaadjuntos,
                                        _carpetaTmp,
                                        true,
                                        "N",
                                        CodigoPC,"N");

            context.Response.Write(_nuevoDocuId);
        }
        catch (Exception ac)
        {

        }

    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}