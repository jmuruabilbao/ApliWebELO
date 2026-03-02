using System;
using System.Collections.Generic;
using System.Web;
using NominaWeb;

/// <summary>
/// Summary description for Mensaje
/// </summary>
public class Mensaje
{
    private string titulo;
    public string Titulo
    {
        get { return this.titulo; }
        set { this.titulo = value; }
    }

    private string programa;
    public string Programa
    {
        get { return this.programa; }
        set { this.programa = value; }
    }


    private string actividad;
    public string Actividad
    {
        get { return this.actividad; }
        set { this.actividad = value; }
    }

    private string tituloMensaje;
    public string TituloMensaje
    {
        get { return this.tituloMensaje; }
        set { this.tituloMensaje = value; }
    }

    private string textoMensaje;
    public string TextoMensaje
    {
        get { return this.textoMensaje; }
        set { this.textoMensaje = value; }
    }

    private string textoBoton;
    public string TextoBoton
    {
        get { return this.textoBoton; }
        set { this.textoBoton = value; }
    }

    private string urlBoton;
    public string UrlBoton
    {
        get { return this.urlBoton; }
        set { this.urlBoton = value; }
    }

    private string masDetalle;
    public string MasDetalle
    {
        get { return masDetalle; }
        set { masDetalle = value; }
    }

    Traduccion _elM = new Traduccion();

    public Mensaje(ManagerNomina _mn)
    {
        this.titulo = _elM.Traduce(_mn, "Mensaje");
        this.programa = "";
        this.actividad = "";
        this.textoMensaje = _elM.Traduce(_mn, "Se ha producido un error");
        this.tituloMensaje = _elM.Traduce(_mn, "Error");
        this.textoBoton = _elM.Traduce(_mn, "Aceptar");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
        this.masDetalle = "";
    }

    public void SetErrorRol(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Permisos insuficientes");
        this.textoMensaje = _elM.Traduce(_mn, "No posee los permisos necesarios para realizar la operación");
    }

    public void SetErrorAcceso(ManagerNomina _mn, string UrlDestino)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Acceso restringido");
        this.textoMensaje = _elM.Traduce(_mn, "No tiene acceso a la pagina solicitada");
        if (UrlDestino.Length > 0)
        {
            this.urlBoton = UrlDestino;
        }
        else
        {
            this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
        }

    }

    public void SetErrorLogin(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Login Incorrecto");
        this.textoMensaje = _elM.Traduce(_mn, "Datos de inicio de sesión incorrectos");
        this.textoBoton = _elM.Traduce(_mn, "Volver");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }

    public void SetErrorUsuarioInactivo(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Cuenta no activa");
        this.textoMensaje = _elM.Traduce(_mn, @"Cuenta no activa. Póngase en contacto con su administrador");
        this.textoBoton = _elM.Traduce(_mn, "Aceptar");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }

    public void SetErrorGeneral(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Error");
        this.textoBoton = _elM.Traduce(_mn, "Aceptar");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }

    public void SetMensajeGeneral(ManagerNomina _mn)
    {
        this.SetMensajeGeneral(_mn, "");
    }

    public void SetMensajeGeneral(ManagerNomina _mn, string ElMensaje)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Información");
        this.textoMensaje = ElMensaje;
        this.textoBoton = _elM.Traduce(_mn, "Aceptar");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }
    
    public void SetErrorGeneral(ManagerNomina _mn, Exception LaExcepcion)
    {
        this.masDetalle = "#NT#";
        if (LaExcepcion.InnerException != null)
        {
            this.masDetalle = this.masDetalle +
                              "<p><b>Inner Exception:</b>" +
                              LaExcepcion.InnerException.Message +
                              "</p>";
        }

        this.masDetalle = this.masDetalle +
                          "<p><b>StackTrace:</b>" +
                          LaExcepcion.StackTrace +
                          "</p>";

        this.masDetalle = this.masDetalle +
                          "<p><b>Texto Completo:</b>" +
                          LaExcepcion.ToString() +
                          "</p>";
        

        this.tituloMensaje = "#NT#" + LaExcepcion.GetType().ToString();
        if (LaExcepcion.InnerException != null)
        {
            if (LaExcepcion.GetType().ToString() == "PedidosWeb.PedidosWebException")
            {
                this.tituloMensaje = "#NT#" + LaExcepcion.InnerException.GetType().ToString();
            }

            if (LaExcepcion.GetType().ToString() == "ControlProyectos.ControlProyectosException")
            {
                this.tituloMensaje = "#NT#" + LaExcepcion.InnerException.GetType().ToString();
            }


        }
        this.textoMensaje = "#NT#" + LaExcepcion.Message;
        this.textoBoton = _elM.Traduce(_mn, "Aceptar");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }



    public void SetErrorDetalle(ManagerNomina _mn, string UrlDestino)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Error detalle");
        this.textoMensaje = _elM.Traduce(_mn, "No se ha seleccionado un registro");
        this.textoBoton = _elM.Traduce(_mn, "Volver");
        if (UrlDestino.Length > 0)
        {
            this.urlBoton= UrlDestino;
        }
        else
        {
            this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
        }
    }

    public void SetUsuarioBaneado(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Usuario Baneado");
        this.textoMensaje = _elM.Traduce(_mn, "El usuario en estos momentos está baneado");
        this.textoBoton = _elM.Traduce(_mn, "Volver");
        this.urlBoton = "~" + System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }

    public void SetIpBaneada(ManagerNomina _mn)
    {
        this.tituloMensaje = _elM.Traduce(_mn, "Ip Baneada");
        this.textoMensaje = _elM.Traduce(_mn, "La dirección Ip en estos momentos está baneada");
        this.textoBoton = _elM.Traduce(_mn, "Volver");
        this.urlBoton = "~"+ System.Configuration.ConfigurationManager.AppSettings["DefaultPorDefecto"].ToString();
    }

}
