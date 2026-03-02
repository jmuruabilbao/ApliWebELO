using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;

using System.Xml;
using System.Configuration;
using System.IO;

/// <summary>
/// Servicio Web para accesos al core desde sitios externos.
/// Contiene las herramientas basicas para trabajar con el 
/// Core.
/// </summary>
[WebService(Namespace = "http://www.grupoaige.com/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class CoreWs : System.Web.Services.WebService
{

    public CoreWs()
    {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

}

