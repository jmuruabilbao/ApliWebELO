using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using NominaWeb;

public partial class inspinia_Design : MasterPage
{
    public ManagerNomina _mn { get; set; }
    protected void Page_Init(object sender, EventArgs e)
    {
        _mn = (ManagerNomina)HttpContext.Current.Session["ManagerNomina"];

        if (_mn == null)
        {
            Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString());
        }

        this.i_favicon.Href = "/images/logos/" + _mn.login_datos.instalacion_datos.Favicon;



        try
        {
            Registro _reg = new Registro();
            _reg.UserId = _mn.login_datos.Identificador;
            _reg.Fecha = DateTime.Now;
            _reg.URL = HttpContext.Current.Request.Url.AbsoluteUri;

            new Registro().Crear(_mn, _reg);
        }
        catch { }
    }
}
