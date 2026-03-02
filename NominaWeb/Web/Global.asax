<%@ Application Language="C#" %>
<%@ Import Namespace="NominaWeb" %>
<%@ Import Namespace="System.Reflection" %>

<script RunAt="server">


    void Application_Start(object sender, EventArgs e)
    {
        //System.Globalization.CultureInfo newCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
        //System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES", false);
        //System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es-ES", false);
        //System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-ES");

        // Evitar reiniciar la aplicación al borrar directorios
        PropertyInfo p = typeof(System.Web.HttpRuntime).GetProperty("FileChangesMonitor", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
        object o = p.GetValue(null, null);
        FieldInfo f = o.GetType().GetField("_dirMonSubdirs", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.IgnoreCase);
        object monitor = f.GetValue(o);
        MethodInfo m = monitor.GetType().GetMethod("StopMonitoring", BindingFlags.Instance | BindingFlags.NonPublic);
        m.Invoke(monitor, new object[] { });
        // Código que se ejecuta al iniciarse la aplicación
        InicializarAplicacion();

    }

    void Application_AcquireRequestState(object sender, EventArgs e)
    {
        //Comprobamos que antes de proceder a la llamada actual si se conserva o no el MN
        if(HttpContext.Current.Session != null && HttpContext.Current.Session["ManagerNomina"] == null)
        {
            Context.Request.Headers.Add("SinMN", "");
        }
    }

    void Application_EndRequest(object sender, EventArgs e)
    {
        //En caso de que la llamada haya devuelto error (500), se comprueba si ha sido provocado por la pérdida del MN
        if(Context.Response.StatusCode == 500 && Context.Request.Headers["SinMN"] != null)
        {
            //Si ha sido 'SinMN' añadimos la cabecera a la respuesta y por javascript mostraremos la alerta 'Sesión expirada'
            Context.Response.AddHeader("Expirado", "1");
        }

    }

    void Application_End(object sender, EventArgs e)
    {
        //  Código que se ejecuta cuando se cierra la aplicación
    }

    void Application_Error(object sender, EventArgs e)
    {
        if (Request.Cookies["_AIGE_Defa"] != null)
        {
            if(Request.Cookies["_AIGE_Defa"].Value == "M") // SI HA HECHO LOGIN DESDE MOVIL
            {
                Response.Clear();
                Response.Redirect("~/Asp/Modulos/DefaultMovil.aspx");
            }
            else
            {
                Exception exc = Server.GetLastError();

                string dfd = string.Concat("</", "script>\n");

                    string _html = ""
                + "<html style='background-color:#fff6e4;'>\n"
                + "\t<script>\n"
                + "\t\tfunction CopyClipboard(){\n"
                + "\t\t\tlet t = document.createElement('textarea');\n"
                + "\t\t\tt.id = 't';\n"
                + "\t\t\tt.style.height = 0;\n"
                + "\t\t\tdocument.body.appendChild(t);\n"
                + "\t\t\tt.value = document.getElementById('to-copy').innerText;\n"
                + "\t\t\tlet selector = document.querySelector('#t');\n"
                + "\t\t\tselector.select();\n"
                + "\t\t\tdocument.execCommand('copy');\n"
                + "\t\t\tdocument.body.removeChild(t);\n"
                + "\t\t}\n"
                + "\t" + dfd
                + "\t<body style='background-image: linear-gradient(#8b9da9, #fff6e4); height: 100%; margin: 0;'>\n"
                + "\t\t<div style='width: 700px; margin: 0 auto; padding: 2em;'>\n"
                + "\t\t\t<h1 style='text-align: center;'>ERROR</h1>\n"
                + "\t\t\t<h2>" + exc.InnerException.Message + "</h2>\n"
                + "\t\t\t<p style='clear:both;'>" + exc.Message + "</p>\n"
                + "\t\t\t<a href='" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString() + "' style='border: 1px solid rgba(0, 0, 0, 0.2); border-radius: 3px; outline: medium none; padding: 5px 10px; text-decoration: none; background-color: #acacac; color: black;'>Volver a la página inicial</a>\n"
                + "\t\t</div>\n"
                + "<button onClick='CopyClipboard();'>Copiar texto</button>"
                + "<div id='to-copy' style='font-family: monospace;'>" + formatear(new ManagerNomina().CryptoAige("E", exc.ToString())) + "</div>"
                + "\t</body>\n"
                + "</html>\n";

                // Código que se ejecuta al producirse un error no controlado
                Response.Write(_html);

                // Log the exception and notify system operators
                //ExceptionUtility.LogException(exc, "DefaultPage");
                //ExceptionUtility.NotifySystemOps(exc);

            }
            Server.ClearError();
        }
    }

    string formatear(string Encriptado)
    {
        string _rdo = "";

        for(int i = 0; i < Encriptado.Length; i++)
        {
            if(i % 50 == 0)
            {
                _rdo += "<br />";
            }
            _rdo += Encriptado[i];
        }

        return _rdo;
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Código que se ejecuta cuando se inicia una nueva sesión
        InicializarAplicacion();
        PrepararSesion();
    }

    void PrepararSesion()
    {
        //Session.Remove("ClienteWeb");
        //Session.Remove("Manager");
        //Session.Remove("ManagerCP");
        //Session.Remove("ManagerNomina");
        Session.RemoveAll();

        //AplicacionWeb MiAplicacion = (AplicacionWeb)this.Application["InstanciaAplicacion"];
        //Session["Aplicacion"] = MiAplicacion;

        //ManagerNomina MiNuevoManager = new ManagerNomina(MiAplicacion);
        //Session["Manager"] = MiNuevoManager.CoreManager;
        //Session["ManagerNomina"] = MiNuevoManager;
        //PRUEBA MANU
        //Session["ManagerCP"] = new CPWeb.UtilControlPresencia(MiNuevoManager);

    }

    void Session_End(object sender, EventArgs e)
    {
        // Código que se ejecuta cuando finaliza una sesión. 
        // Nota: El evento Session_End se desencadena sólo con el modo sessionstate
        // se establece como InProc en el archivo Web.config. Si el modo de sesión se establece como StateServer 
        // o SQLServer, el evento no se genera.

    }

    void InicializarAplicacion()
    {
        //bool NecesitaInicializar = false;

        //if (this.Application["InstanciaAplicacion"] == null)
        //    NecesitaInicializar = true;
        //else
        //{
        //    Aplicacion MiAplicacion =
        //        (Aplicacion)this.Application["InstanciaAplicacion"];
        //    try
        //    {
        //        string Codigo = MiAplicacion.CodAplicacion;
        //    }
        //    catch
        //    {
        //        NecesitaInicializar = true;
        //    }
        //}

        //if (NecesitaInicializar)
        //{
        //    Aplicacion MiAplicacion = new AplicacionWeb(ConfigurationSettings.AppSettings["AppName"], true);
        //    MiAplicacion.ValidarUsuario("web", "web");
        //    this.Application["InstanciaAplicacion"] = MiAplicacion;
        //}



    }

</script>

