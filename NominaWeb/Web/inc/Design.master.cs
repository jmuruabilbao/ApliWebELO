using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

using System.Configuration.Assemblies;

public partial class inc_Design : System.Web.UI.MasterPage
{

    //private Manager MiManager
    //{
    //    get
    //    {
    //        return (Manager)this.Session["Manager"];
    //    }
    //}

    private bool MenuPlegado
    {
        set
        {
            Session["MenuPlegado"] = value;
        }
        get
        {
            if (Session["MenuPlegado"] == null)
            {
                this.MenuPlegado = false;
            }
            return (bool)Session["MenuPlegado"];
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {

        string FicheroCss = "";
        //try
        //{
        //    FicheroCss = MiManager.GetParametroValor("FICHERO_CSS");
        //}
        //catch { }


        HtmlLink css = new HtmlLink();
        css.Href = "~/css/" + FicheroCss;
        css.Attributes["rel"] = "stylesheet";
        css.Attributes["type"] = "text/css";
        css.Attributes["media"] = "all";
        Page.Header.Controls.Add(css);

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Page.Title = ConfigurationManager.AppSettings["AppTitle"];
        this.TratarMenu();
    }

    protected void IBtTratarMenu_Click(object sender, ImageClickEventArgs e)
    {
        if (this.MenuPlegado == true)
        {
            this.MenuPlegado = false;
        }
        else
        {
            this.MenuPlegado = true;
        }

        this.TratarMenu();
    }

    protected void Menu_Click(object sender, EventArgs e)
    {
        if (this.MenuPlegado == true)
        {
            this.MenuPlegado = false;
        }
        else
        {
            this.MenuPlegado = true;
        }

        this.TratarMenu();
    }

    private void TratarMenu()
    {
        if (this.MenuPlegado)
        {
            this.DivMenu.Visible = false;
            this.DivInicioSesion.Visible = false;
            this.DivCentro.Style["Width"] = "95%";
            this.DivCentro.Style["Width"] = "95%";
            //this.DivTitulo.Style["Width"] = "1100px"; //"945px";
            //this.DivCentro.Style["Width"] = "100.9em"; //"94.9em";
            //this.DivTitulo.Style["Width"] = "1100px"; //"945px";
            //this.DivPrograma.Style["Width"] = "921px";
            //this.DivBarraGris.Style["Width"] = "92em";
            //this.IBtTratarMenu.ImageUrl = "~/images/core/mostrar.png";
        }
        else
        {
            this.DivMenu.Visible = true;
            this.DivInicioSesion.Visible = false;
            this.DivCentro.Style["Width"] = "95%";
            this.DivCentro.Style["Width"] = "95%";

            //this.DivCentro.Style["Width"] = "100.9em"; //"75.7em";
            //this.DivTitulo.Style["Width"] = "1100px"; //"75.7em";
            //this.DivTitulo.Style["Width"] = "754px";
            //this.DivPrograma.Style["Width"] = "729px";
            //this.DivBarraGris.Style["Width"] = "72em";
            //this.IBtTratarMenu.ImageUrl = "~/images/core/ocultar.png";
        }
    }
}
