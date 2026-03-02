using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.IO;
using NominaWeb;

/// <summary>
/// Summary description for CoreAspBase
/// </summary>
public class CoreAspBase : System.Web.UI.Page
{

    #region Propiedades y variables


    //
    // Los numeros deben coincider con los [codigo] de la tabla [t_operacion]
    //
    public enum Roles
    {
        Listar = 1,
        Modificar = 2,
        Nuevo = 3,
        Borrar = 4,
        Comercial = 5,
        Administrar = 6
    }


    //PRUEBA MANU
    //public CPWeb.UtilControlPresencia MiManagerCP
    //{
    //    get
    //    {
    //        return (CPWeb.UtilControlPresencia)Session["ManagerCP"];
    //    }
    //    set
    //    {
    //        Session["ManagerCP"] = value;
    //    }

    //}

    /// <summary>
    /// Manager de acceso a datos de la nómina y de la conexión.
    /// </summary>
    public ManagerNomina MiManagerNomina
    {
        get
        {
            return (ManagerNomina)this.Session["ManagerNomina"];
        }
        set
        {
            this.Session["ManagerNomina"] = value;
        }
    }

    public Mensaje MiMensaje
    {
        get
        {
            return (Mensaje)Session["Mensaje"];
        }
        set
        {
            Session["Mensaje"] = value;
        }

    }
    public string TituloPagina { get; set; }

    protected string TablaNegocio;
    protected string AspUrl;

    #endregion

    //---------------------------------------------
    // BASE: INICIALIZAR BASE
    //---------------------------------------------
    public void InicializarBase()
    {
        //this.MiManager = (Manager)Session["Manager"];

        this.Session.Remove("Mensaje");
        this.AspUrl = this.AppRelativeVirtualPath;

        //if (this.AspUrl != "~/Default.aspx" && this.AspUrl != "~/Asp/Core/Login.aspx")
        //{
        //    //Si es la de redireccion tampoco redireccionamos
        //    if (this.AspUrl != "~/Asp/Core/Redireccion.aspx")
        //    {
        //        if (this.ClienteWeb == null)
        //        {
        //            Session["UrlRedir"] = this.AspUrl + "?" + this.Request.QueryString;
        //            Response.Redirect("~/Asp/Core/Login.aspx");
        //        }
        //        else
        //        {
        //            //Guardamos a que programa a accedido el usuario.
        //            this.MiManager.GuardarAcceso(this.AspUrl,this.Session.SessionID);                    
        //        }
        //    }
        //}


        //if (ManagerNomina.login_datos != null)
        //{
        //    if (ManagerNomina.login_datos.Idioma_id == 0)
        //    {
        //        ManagerNomina.login_datos.Idioma_id = ManagerNomina.ID_IDIOMA_CASTELLANO;
        //    }
        //    else
        //    {
        //        ManagerNomina.login_datos.Idioma_id = ManagerNomina.ID_IDIOMA_CASTELLANO;
        //    }

        //    if (ManagerNomina.login_datos.idiomasdellogin == null)
        //    {
        //        Idiomas _este = new Idiomas();
        //        List<Idiomas> _estaLista = _este.GetIdiomas("INICIO", null, -1);
        //        ManagerNomina.idioma_actual_plugin = _estaLista.Find(x => x.Id == ManagerNomina.login_datos.Idioma_id).FicheroIni;
        //    }
        //    else
        //    {
        //        ManagerNomina.idioma_actual_plugin = ManagerNomina.login_datos.idiomasdellogin.Find(x => x.Id == ManagerNomina.login_datos.Idioma_id).FicheroIni;
        //    }
        //}

        if (this.Form != null)
        {
            foreach (Control c in this.Form.Controls)
            {
                this.TraduceControl(c);
            }
        }
    }

    //public void RepintarTraduccion()
    //{
    //    foreach (Control c in this.Controls)
    //    {
    //        this.TraduceControl(c);
    //    }
    //}
    public void TraduceControl(Control ElControl)
    {

        Traduccion _miNomina = new Traduccion();

        //if (ElControl is TextBox)
        //{
        //    string TextoControl = ((TextBox)ElControl).Text;
        //    ((TextBox)ElControl).Text = _miNomina.Traduce(TextoControl);
        //}

        if (ElControl is Label)
        {
            if (ElControl.NamingContainer is RepeaterItem)
            {
                //No traducimos labels dentro de los repeater.
                //Deben traducirse manualmente.
            }
            else
            {
                Label ElLabel = (Label)ElControl;
                if (ElLabel.Text == "Hasta")
                {

                }
                if (ElLabel.ID == "LbIdiomaPlugin")
                {
                    ((Label)ElControl).Text = ManagerNomina.idioma_actual_plugin;
                }
                else
                {
                    //No traducimos los Label que comienzan con guion bajo ("_")
                    //if (ElLabel.ID == null || ElLabel.ID.Length > 1 && ElLabel.ID.Substring(0, 1) != "_")
                    if (ElLabel.Text.Length > 1 && ElLabel.Text.Substring(0, 1) != "_")
                    {
                        if (string.IsNullOrEmpty(ElLabel.Text) == false)
                        {
                            ((Label)ElControl).Text = _miNomina.Traduce(MiManagerNomina, ElLabel.Text);
                        }
                    }
                }
            }

        }

        //if (ElControl is PlaceHolder)
        //{
        //    string TextoControl = ((LiteralControl)ElControl.Controls[0]).Text;
        //    ((LiteralControl)ElControl.Controls[0]).Text = _miNomina.Traduce(TextoControl);
        //    //((Button)ElControl).Text = _miNomina.Traduce(TextoControl);
        //}

        if (ElControl is Button)
        {
            string TextoControl = ((Button)ElControl).Text;
            ((Button)ElControl).Text = _miNomina.Traduce(MiManagerNomina, TextoControl);
        }

        if (ElControl is LinkButton)
        {
            if (ElControl.NamingContainer is GridViewRow ||
                ElControl.NamingContainer is RepeaterItem)
            {
                //No traducimos linkbuttons dentro de los grid.
                //No traducimos labels dentro de los repeater.
            }
            else
            {

                LinkButton ElLinkButton = (LinkButton)ElControl;
                //No traducimos los Label que comienzan con guion bajo ("_")
                if (ElLinkButton.ID == null || ElLinkButton.ID.Length > 1 && ElLinkButton.ID.Substring(0, 1) != "_")
                {
                    ((LinkButton)ElControl).Text = _miNomina.Traduce(MiManagerNomina, ElLinkButton.Text);
                    ((LinkButton)ElControl).ToolTip = _miNomina.Traduce(MiManagerNomina, ElLinkButton.ToolTip);
                }
            }
        }

        if (ElControl is CheckBox)
        {
            if (ElControl.NamingContainer is GridViewRow ||
                ElControl.NamingContainer is RepeaterItem)
            {
                //No traducimos linkbuttons dentro de los grid.
                //No traducimos labels dentro de los repeater.
            }
            else
            {
                string TextoControl = ((CheckBox)ElControl).Text;
                ((CheckBox)ElControl).Text = _miNomina.Traduce(MiManagerNomina, TextoControl);
            }
        }

        if (ElControl.HasControls() == true)
        {
            foreach (Control childc in ElControl.Controls)
            {
                this.TraduceControl(childc);
            }
        }
    }

    //---------------------------------------------
    // BASE: MOSTRAR PAGINA DE MENSAJE
    //---------------------------------------------
    protected void ShowMsg(string UrlDestino)
    {
        this.MiMensaje.UrlBoton = UrlDestino;
        this.ShowMsg();
    }

    protected void ShowMsg()
    {
        Response.Redirect("~/Asp/Modulos/Admin/Mensaje.aspx", true);
    }

    //---------------------------------------------
    // Funcion que abre una asp en una pagina nueva
    //---------------------------------------------
    public void AbrirVentana(string pagina)
    {

        ScriptManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "Abrir"
                , "window.open('" + pagina + "');", true);
    }

    /// <summary>
    /// Verifica si el navegador permite el uso de JavaScript 
    /// </summary>
    /// <returns>Devuelve true si el navegador permite el uso de 
    /// javascript y false en caso contrario.</returns>
    public bool JavaScriptPermitido()
    {
        //Verificar si JavaScript esta activado.
        if (Session["JSChecked"] == null)
        {
            // evita loop infinito
            Session["JSChecked"] = "Checked";

            string path = Request.Url + "?JScript=1";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "redirect",
              "window.location.href='" + path + "';", true);
        }
        if (Request.QueryString["JScript"] == null)
        {
            return false;
        }
        return false;
    }
}
