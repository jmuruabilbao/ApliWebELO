using System;
using System.Collections.Generic;
using System.Web;
using NominaWeb;

/// <summary>
/// Descripción breve de NominaWebBase
/// </summary>
public class NominaWebBase : CoreAspBase
{
    //public ManagerNomina MiManagerNomina;

    //---------------------------------------------
    // BASE: INICIALIZAR PAGINA
    //---------------------------------------------
    protected void InicializarNominaWeb()
    {
        InicializarBase();
        //this.MiManagerNomina = (ManagerNomina)this.Session["ManagerNomina"];
    }

}
