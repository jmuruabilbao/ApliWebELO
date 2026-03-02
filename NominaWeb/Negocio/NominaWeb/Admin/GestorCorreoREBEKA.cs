using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;
using System.IO;
using System.Net.Mime;

using System.Windows.Forms;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using MimeKit;
using System.Threading;
using Google.Apis.Util.Store;
using System.Threading.Tasks;
using System.Web;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Auth;

namespace NominaWeb
{

    /// <summary>
    /// Clase para enviar correos electrónicos
    /// </summary>
    public class GestorCorreo
    {
        #region NUEVO
        private static string ApplicationName;
        private static readonly string[] Scopes = { GmailService.Scope.GmailSend };
        #endregion

        Traduccion _elM = new Traduccion();

        #region Propiedades y variables

        /* Datos de conexion */
        /// <summary>
        /// Host/IP del servidor de correo
        /// </summary>
        public string Host
        {
            get { return host; }
            set { host = value; }
        }
        private string host;
        /// <summary>
        /// Usuario para la autentificación en el servidor de correo.
        /// </summary>
        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; }
        }
        private string usuario;
        /// <summary>
        /// Contraseña de conexión al servidor de correo
        /// </summary>
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private string password;
        /// <summary>
        /// Puerto para la conexión al servidor de correo (Por defecto 25)
        /// </summary>
        public int Port
        {
            get { return port; }
            set { port = value; }
        }
        private int port = 25;
        /// <summary>
        /// La conexión al servidor de correo requiere 
        /// utilizar SSL (True=Si/False=No)
        /// </summary>
        public bool RequiereSsl
        {
            get { return requiereSsl; }
            set { requiereSsl = value; }
        }
        private bool requiereSsl = false;
        /// <summary>
        /// Indica si el servidor de correo requiere autentificación
        /// </summary>
        public bool RequiereAutentificacion
        {
            get { return requiereAutentificacion; }
            set { requiereAutentificacion = value; }
        }
        private bool requiereAutentificacion = false;

        /// <summary>
        /// El sistema lanza excepciones cuando se  produzcan (True)
        /// o las ignora y finaliza sin advertencias (False).
        /// </summary>
        public bool LanzarExcepciones { get; set; }

        /* Datos del mensaje */

        /// <summary>
        /// Prioridad del mensaje
        /// </summary>
        public MailPriority Prioridad { get; set; }
        /// <summary>
        /// Asunto del mensaje
        /// </summary>
        public string Asunto { get; set; }
        public string LinkAcceso { get; set; }
        /// <summary>
        /// Cuerpo del mensaje
        /// </summary>
        public string Mensaje { get; set; }
        /// <summary>
        /// Formato HTML (true/false)
        /// </summary>
        public bool FormatoHtml { get; set; }
        /// <summary>
        /// Direccion email del remitente
        /// </summary>
        public string Remitente { get; set; }
        public string OtroUsuario { get; set; }
        public string OtraContrasena { get; set; }
        /// <summary>
        /// Dirección email del destinatario para los mensajes de prueba 
        /// (Si esta propiedad tiene valor se ignora a los destinatarios 
        /// originales y se envía únicamente a esta dirección)
        /// </summary>
        public string DestinatarioDebug { get; set; }
        /// <summary>
        /// Lista de direcciones email de los destinatarios del mensaje
        /// </summary>
        public MailAddressCollection Destinatarios { get; set; }
        /// <summary>
        /// Lista de direcciones email para enviar copia del correo
        /// </summary>
        public MailAddressCollection DestinatariosCC { get; set; }
        /// <summary>
        /// Lista de direcciones email para enviar copia oculta del correo
        /// </summary>
        public MailAddressCollection DestinatariosCCO { get; set; }
        /// <summary>
        /// Lista de adjuntos
        /// </summary>
        public List<Attachment> Adjuntos { get; set; }

        #endregion

        #region Constructores

        /// <summary>
        /// Por defecto trata de inicializar su configuración con los datos de 
        /// conexión del fichero config [ver: InicializarDesdeConfig()]
        /// </summary>
        public GestorCorreo(ManagerNomina _mn, string otroremiteusuario, string otroremitecontrasena)
        {
            this.Asunto = "";
            this.FormatoHtml = true;
            this.Mensaje = "";
            this.Remitente = "";
            this.OtroUsuario = otroremiteusuario;
            this.OtraContrasena = otroremitecontrasena;
            this.Destinatarios = new MailAddressCollection();
            this.DestinatariosCC = new MailAddressCollection();
            this.DestinatariosCCO = new MailAddressCollection();
            this.Prioridad = MailPriority.Normal;
            this.LanzarExcepciones = true;
            this.Adjuntos = new List<Attachment>(0);
            this.InicializarDesdeConfig(_mn);
        }

        #endregion

        #region Metodos

        /// <summary>
        /// Inicializa los datos de conexión desde el fichero de configuracion.
        /// Leera, siempre que tengan valor, las siguientes claves:
        /// MAIL_HOST, MAIL_PORT, MAIL_AUTH, MAIL_USER, MAIL_PASSWD, MAIL_SSL,
        /// MAIL_FROM, MAIL_DEBUG_ADRESS
        /// </summary>
        public void InicializarDesdeConfig(ManagerNomina _mn)
        {
            this.host = _mn.login_datos.instalacion_datos.CorreoServidor; //GestorConfig.ObtenerClave("MAIL_HOST");
            this.usuario = _mn.login_datos.instalacion_datos.CorreoUsuario; //GestorConfig.ObtenerClave("MAIL_USER");
            this.password = _mn.login_datos.instalacion_datos.CorreoContrasena; //GestorConfig.ObtenerClave("MAIL_PASSWD", true);
            if (string.IsNullOrEmpty(this.OtroUsuario))
            {
                this.Remitente = _mn.login_datos.instalacion_datos.CorreoRemite; //GestorConfig.ObtenerClave("MAIL_FROM");
            }
            else
            {
                this.usuario = this.OtroUsuario; //GestorConfig.ObtenerClave("MAIL_USER");
                this.password = this.OtraContrasena; //GestorConfig.ObtenerClave("MAIL_PASSWD", true);
                this.Remitente = _mn.login_datos.instalacion_datos.CorreoRemite; //GestorConfig.ObtenerClave("MAIL_FROM");
            }

            this.DestinatarioDebug = _mn.login_datos.instalacion_datos.CorreoDebug; //GestorConfig.ObtenerClave("MAIL_DEBUG_ADRESS");

            try
            {
                this.port = Convert.ToInt32(_mn.login_datos.instalacion_datos.CorreoPuerto); //Convert.ToInt32(GestorConfig.ObtenerClave("MAIL_PORT"));
            }
            catch
            {
                this.port = 25;
            }

            //if (GestorConfig.ObtenerClave("MAIL_AUTH") == "S")
            if (_mn.login_datos.instalacion_datos.CorreoAutenti == "S")
            {
                this.requiereAutentificacion = true;
            }


            //if (GestorConfig.ObtenerClave("MAIL_SSL") == "S")
            if (_mn.login_datos.instalacion_datos.CorreoSsl == "S")
            {
                this.requiereSsl = true;
            }


        }

        /// <summary>
        /// Actualiza la lista de destinatarios a partir de una cadena de 
        /// texto con los emails separados por ";".
        /// </summary>
        /// <param name="p_destinatarios">Lista de destinatarios separada por ;</param>
        public void SetDestinatarios(string p_destinatarios)
        {
            //Por cada destinatario.
            this.Destinatarios.Clear();
            if (p_destinatarios.Contains(";") == false)
            {
                this.Destinatarios.Add(p_destinatarios);
                return;
            }

            List<string> _listaEmails = new List<string>();

            foreach (string _destinatario in p_destinatarios.Split(';'))
            {
                if (string.IsNullOrEmpty(_destinatario) == false)
                {
                    if (_listaEmails.Find(x => x == _destinatario) == null)
                    {
                        _listaEmails.Add(_destinatario.Trim());
                    }
                }
            }

            foreach (string _email in _listaEmails)
            {
                this.Destinatarios.Add(_email);
            }
        }
        /// <summary>
        /// Actualiza la lista de DestinatariosCC (copia visible) 
        /// a partir de una cadena de texto con los emails separados por ";".
        /// </summary>
        /// <param name="p_destinatarios">Lista de destinatarios separada por ;</param>
        public void SetDestinatariosCC(string p_destinatarios)
        {
            //Por cada destinatario.
            this.DestinatariosCC.Clear();
            if (p_destinatarios.Contains(";") == false)
            {
                this.DestinatariosCC.Add(p_destinatarios);
                return;
            }

            foreach (string _destinatario in p_destinatarios.Split(';'))
            {
                if (string.IsNullOrEmpty(_destinatario) == false)
                {
                    this.DestinatariosCC.Add(_destinatario.Trim());
                }
            }
        }
        /// <summary>
        /// Actualiza la lista de DestinatariosCCO (copia oculta) 
        /// a partir de una cadena de texto con los emails separados por ";".
        /// </summary>
        /// <param name="p_destinatarios">Lista de destinatarios separada por ;</param>
        public void SetDestinatariosCCO(string p_destinatarios)
        {
            //Por cada destinatario.
            this.DestinatariosCCO.Clear();
            if (p_destinatarios.Contains(";") == false)
            {
                this.DestinatariosCCO.Add(p_destinatarios);
                return;
            }
            foreach (string _destinatario in p_destinatarios.Split(';'))
            {
                if (string.IsNullOrEmpty(_destinatario) == false)
                {
                    this.DestinatariosCCO.Add(_destinatario.Trim());
                }

            }
        }

        /// <summary>
        /// Actualiza la lista de adjuntos con una cadena de texto con los 
        /// diferentes "Fullpath" separadas por ";".
        /// </summary>
        /// <param name="p_ficheros">cadena de texto con los fullpath de los 
        /// diferentes ficheros separados por ";". 
        /// Ej: c:\\tmp\\archivo1.txt;c:\\tmp\\archivo2.txt </param>
        public void SetAdjuntos(string p_ficheros)
        {
            if (string.IsNullOrEmpty(p_ficheros) == false)
            {
                //Por cada destinatario.
                //this.DestinatariosCCO.Clear();
                this.Adjuntos.Clear();
                foreach (string _fichero in p_ficheros.Split(';'))
                {
                    this.Adjuntos.Add(new Attachment(_fichero.Trim()));
                }
            }
        }

        /// <summary>
        /// Envía el correo con los datos proporcionados.
        /// </summary>
        /// <param name="p_asunto">Asunto del mensaje</param>
        /// <param name="p_mensaje">Cuerpo del mensaje</param>
        /// <param name="p_destinatarios">Lista de emails de destinatarios (separados por ;)</param>
        /// <returns>True si se ha enviado correctamente, False en caso de error.</returns>
        public bool Enviar(ManagerNomina _mn, string p_asunto, string p_mensaje, string p_destinatarios, string p_copiasocultas, string p_adjuntos, string basemail)
        {
            if (string.IsNullOrEmpty(p_destinatarios) == false)
            {
                this.SetDestinatarios(p_destinatarios);
            }
            if (string.IsNullOrEmpty(p_copiasocultas) == false)
            {
                this.SetDestinatariosCCO(p_copiasocultas);
            }
            this.SetAdjuntos(p_adjuntos);
            this.Mensaje = p_mensaje;
            this.Asunto = p_asunto;
            this.LinkAcceso = _mn.login_datos.instalacion_datos.CorreoLinkAcceso;
            return Enviar(_mn, basemail).GetAwaiter().GetResult();
        }

        public bool Enviar(ManagerNomina _mn, string p_asunto, string p_mensaje, string p_destinatarios, string p_copiasocultas, string p_adjuntos, string basemail, string p_otrolinkacceso)
        {
            this.SetDestinatarios(p_destinatarios);
            if (string.IsNullOrEmpty(p_copiasocultas) == false)
            {
                this.SetDestinatariosCCO(p_copiasocultas);
            }
            this.SetAdjuntos(p_adjuntos);
            this.Mensaje = p_mensaje;
            this.Asunto = p_asunto;
            string _enlaceidioma = _elM.Traduce(_mn, "Enlace");
            if (string.IsNullOrEmpty(p_otrolinkacceso))
            {
                this.LinkAcceso = _mn.login_datos.instalacion_datos.CorreoLinkAcceso;
            }
            else
            {
                this.LinkAcceso = "<a href=" + p_otrolinkacceso + " > Link </a> ";
            }
            return Enviar(_mn, basemail).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Envia un mensaje de correo electronico con los datos definidos.
        /// </summary>
        /// <returns><c>True</c> si ha podido enviar los mensajes <c>False</c> 
        /// en caso contrario.</returns>
        public async Task<bool> Enviar(ManagerNomina _mn, string basemail)
        {

            //Activado el control de excepciones.
            if (this.LanzarExcepciones == true)
            {
                if (string.IsNullOrEmpty(this.Host) == true) { return false; throw new ApplicationException("No se ha especificado un servidor."); };
            }

            if (string.IsNullOrEmpty(this.host) == false)
            {

                try
                {
                    string _mensajeformatedo = "<html><head><style type='text/css'> " +
                                     "body {font-family: Verdana, Arial, Helvetica, sans-serif;font-size: 12px;filter: progid:DXImageTransform.Microsoft.gradient(enabled ='true',gradientType=0,startColorStr=#f3f2f0,endColorStr=#FFFFFF);background: -moz-linear-gradient(top, #f3f2f0 , #FFFFFF);}.Titulo{font-size:14px;font-weight:bold;}.DivPeticion{width:40%;background-color:#D7D7D7;padding:3px;} " +
                                     "</style></head><body>";

                    using (MailMessage _newCorreo = new MailMessage())
                    {
                        _newCorreo.Priority = this.Prioridad;
                        _newCorreo.IsBodyHtml = this.FormatoHtml;
                        _newCorreo.Subject = this.Asunto;

                        // Plantilla email
                        string _Cuerpo = this.GetPlantilla(_mn, basemail);

                        // Montar el link de acceso al portal
                        if (string.IsNullOrEmpty(this.LinkAcceso) == false)
                        {
                            _Cuerpo = _Cuerpo.Replace("#enlace#", this.LinkAcceso.Trim());
                            //_Cuerpo = _Cuerpo.Replace("#enlace#", " <a href=\"#accesoportal#\">Enlace gesti&oacute;n</a> ");
                            //_Cuerpo = _Cuerpo.Replace("#accesoportal#", this.LinkAcceso.Trim());
                        }


                        // Montar la contraseña si ha venido desde bienvenida (viene en el campo basemail)
                        if (basemail != "NOTIFICACION" && basemail != "NOTIFICACIONCAMBIOCONTRA")
                        {
                            _Cuerpo = _Cuerpo.Replace("#contrasena#", " <br/> " + basemail.Trim() + " ");
                        }

                        _mensajeformatedo += this.Mensaje + "</body></html>";
                        // Montar el cuerpo
                        _Cuerpo = _Cuerpo.Replace("#cuerpo#", _mensajeformatedo);

                        // Imagen logo
                        LinkedResource _Logo = null;
                        string _ImgLogoEmpresa = _mn.login_datos.instalacion_datos.Logo;
                        _ImgLogoEmpresa = AppDomain.CurrentDomain.BaseDirectory + @"images/logos/" + _ImgLogoEmpresa;
                        try
                        {
                            if (_Cuerpo.IndexOf("cid:img1") != -1)
                            {
                                _Logo = new LinkedResource(_ImgLogoEmpresa, new System.Net.Mime.ContentType("image/gif; name='img1.gif'"));
                                _Logo.ContentId = "img1";
                            }
                        }
                        catch { }

                        // Imágenes
                        AlternateView av1 = AlternateView.CreateAlternateViewFromString(
                            _Cuerpo, null, MediaTypeNames.Text.Html);
                        if (_Logo != null)
                        {
                            av1.LinkedResources.Add(_Logo);
                        }

                        _newCorreo.Body = _Cuerpo;

                        //Remitente
                        if (string.IsNullOrEmpty(this.Remitente) == false)
                        {
                            _newCorreo.From = new MailAddress(this.Remitente);
                        }

                        //Destinatarios
                        if (string.IsNullOrEmpty(this.DestinatarioDebug) == false)
                        {
                            _newCorreo.To.Add(new MailAddress(this.DestinatarioDebug));
                        }
                        else
                        {
                            foreach (MailAddress _mailAdress in this.Destinatarios)
                            {
                                _newCorreo.To.Add(_mailAdress);
                            }

                            foreach (MailAddress _mailAdress in this.DestinatariosCC)
                            {
                                _newCorreo.CC.Add(_mailAdress);
                            }

                            foreach (MailAddress _mailAdress in this.DestinatariosCCO)
                            {
                                _newCorreo.Bcc.Add(_mailAdress);
                            }

                        }

                        //Documentos adjuntos.
                        if (this.Adjuntos != null)
                        {
                            foreach (Attachment _adjunto in this.Adjuntos)
                            {
                                _newCorreo.Attachments.Add(_adjunto);
                            }
                        }

                        //Preparamos para enviar.
                        SmtpClient _smtp = new SmtpClient();

                        //Host/IP
                        _smtp.Host = this.host;

                        //Puerto
                        try
                        {
                            _smtp.Port = this.port;
                        }
                        catch { }

                        //Se requiere autentificación
                        try
                        {
                            if (this.requiereAutentificacion == true)
                            {
                                _smtp.UseDefaultCredentials = false;
                            }
                        }
                        catch { }

                        //Login / Anonimo
                        if (this.usuario != null && string.IsNullOrEmpty(this.usuario) == false)
                        {
                            //Utilizamos User/Pass especificos.
                            _smtp.Credentials = new NetworkCredential(this.usuario, this.password);
                        }

                        //Requiere SSL?
                        try
                        {
                            if (this.requiereSsl == true)
                            {
                                _smtp.EnableSsl = true;
                            }
                        }
                        catch { }

                        if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.OAuth2Carpeta))
                        {
                            _smtp.Timeout = 1000000;
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            _smtp.Send(_newCorreo);
                        }
                        else
                        {
                            // Nueva OAuth2
                            await SendEmailAsync(_mn, "j.baza@berbahr.com", "aaa", "bb");
                        }

                        CorreosRegistro _nuevoCorreo = new CorreosRegistro();
                        _nuevoCorreo.Asunto = this.Asunto;
                        _nuevoCorreo.Mensaje = this.Mensaje;
                        foreach (var item in this.Destinatarios)
                        {
                            _nuevoCorreo.Destinatarios += item + ";";
                        }
                        foreach (var item in this.DestinatariosCCO)
                        {
                            _nuevoCorreo.Destinatarios += item + "_CCO;";
                        }
                        _nuevoCorreo.Enviado = "S";
                        _nuevoCorreo.Error = "";
                        _nuevoCorreo.Enlace = this.LinkAcceso;
                        _nuevoCorreo.Insert(_mn, _nuevoCorreo);

                        return true;
                    }
                }
                catch (Exception err)
                {
                    CorreosRegistro _nuevoCorreo = new CorreosRegistro();
                    _nuevoCorreo.Asunto = this.Asunto;
                    _nuevoCorreo.Mensaje = this.Mensaje;
                    foreach (var item in this.Destinatarios)
                    {
                        _nuevoCorreo.Destinatarios += item + ";";
                    }
                    foreach (var item in this.DestinatariosCCO)
                    {
                        _nuevoCorreo.Destinatarios += item + "_CCO;";
                    }
                    _nuevoCorreo.Enviado = "N";
                    _nuevoCorreo.Error = err.Message.Length <= 500 ? err.Message : err.Message.Substring(0, 480) + "...";
                    _nuevoCorreo.Enlace = this.LinkAcceso;
                    _nuevoCorreo.Insert(_mn, _nuevoCorreo);

                    if (this.LanzarExcepciones == true)
                    {
                        throw err;
                    }
                    return false;
                }
            }
            else
            {
                return false;
            }

        }

        #endregion

        #region Otros
        // De todos los mails, diferenciar el primero de
        // todos los demás. Enviará este correo para un solo
        // destinatario, y a todos los demas el mismo pero como
        // copia oculta
        public string[] SepararMails(string mails)
        {
            string _primermail = ""; string _restomails = ""; int _vez = 0;
            foreach (string _email in mails.Split(';'))
            {
                if (_vez == 0)
                {
                    _vez = 1;
                    _primermail = _email;
                }
                else
                {
                    if (string.IsNullOrEmpty(_restomails))
                    {
                        _restomails = _email;
                    }
                    else
                    {
                        _restomails = _restomails + ";" + _email;
                    }
                }
            }

            string[] _rdo = new string[] { _primermail, _restomails };
            return _rdo;
        }


        #endregion

        /// <summary>
        /// Devuelve el contenido de la plantilla pasada como parámetro.
        /// </summary>
        /// <param name="LaPlantilla">Plantilla que deseamos obtener</param>
        /// <returns>El contenido de la plantilla o blanco si no la encuentra.</returns>
        public string GetPlantilla(ManagerNomina _mn, string basemail)
        {
            //Obtener la plantilla en el idioma standard de la aplicación
            string _PathPlantillaDefecto = _mn.login_datos.instalacion_datos.RutaPlantillaCarpeta;
            if (_PathPlantillaDefecto.EndsWith(@"\") == false)
            {
                _PathPlantillaDefecto = _PathPlantillaDefecto + @"\\";
            }

            string _Retorno = "";

            if (basemail == "NOTIFICACION" || basemail == "NOTIFICACIONCAMBIOCONTRA" ||
                basemail == "NOTIFICACIONAUTOMATICA")
            {
                _PathPlantillaDefecto = _PathPlantillaDefecto + "BASE_EMAIL.HTM";
                _Retorno = "<html xmlns='http://www.w3.org/1999/xhtml'><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\" />" +
                    "</head> " +
                "<body style=\"background-color: ffffff; font-family: Trebuchet MS;\"> " +
                "    <div align=\"center\" style =\"padding -top:20px\" > " +
                "        <div align=\"center\" style =\"background -color: #ffffff; width: 90%;\" > " +
                "            <!-- Cuerpo mail --> " +
                "            <table width='95%' style=\"border: solid 1px #426C96;\" > " +
                "                <tr> " +
                "                    <td style=\"font-size: 12px; padding: 10px; text-align: left;\" > " +
                "                        <div> " +
                "                            <br /> " +
                "                            #cuerpo# " +
                "                            <br /> " +
                "                            #enlace# " +
                "							<br /> " +
                "                        </div> " +
                "                    </td> " +
                "                </tr> " +
                //"                <tr> " +
                //"                    <td style=\"font-size: 12px; padding: 10px; text-align: left;\" > " + 
                //"                        <hr /> " +
                //"                        <span style=\"color: green\" > Antes de imprimir, piensa en tu responsabilidad y compromiso " +
                //"                            con el MEDIO AMBIENTE! </span> " +
                //"                    </td> " +
                //"                </tr> " +
                "            </table> " +
                "            <br /> " +
                "        </div> " +
                "        <br /> " +
                "    </div> " +
                "</body> " +
                "</html>";
                // Para Maier y Notificaciones automáticas, quitar #enlace#
                if (_mn.login_datos.instalacion_datos.IdInstalacion == 112 &&
                    basemail == "NOTIFICACIONAUTOMATICA")
                {
                    _Retorno = _Retorno.Replace("#enlace#", "");
                }
            }
            else if (basemail == "LISTACUMPLES")
            {
                _PathPlantillaDefecto = _PathPlantillaDefecto + "BASE_EMAIL.HTM";
                _Retorno = "<html xmlns='http://www.w3.org/1999/xhtml'><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\" />" +
                    "</head> " +
                "<body style=\"background-color: ffffff; font-family: Trebuchet MS;\"> " +
                    "#cuerpo#" +
                "</body> " +
                "</html>";
            }
            else if (basemail == "BASE_SMS_VODAFONE")
            {
                _PathPlantillaDefecto = _PathPlantillaDefecto + "BASE_SMS_VODAFONE.HTM";
                _Retorno = _PathPlantillaDefecto;
            }
            else
            {
                //_PathPlantillaDefecto = _PathPlantillaDefecto + "BASE_BIENVENIDA.HTM";
                _PathPlantillaDefecto = _PathPlantillaDefecto + basemail;
                //Obtenemos el contenido de la plantilla y lo devolvemos.
                if (File.Exists(_PathPlantillaDefecto))
                {
                    try
                    {
                        using (StreamReader _MiPlantilla = new StreamReader(_PathPlantillaDefecto))
                        {
                            _Retorno = _MiPlantilla.ReadToEnd();
                        }
                    }
                    catch { }
                }
            }

            //Continuamos...
            //string _Retorno = "";
            ////Obtenemos el contenido de la plantilla y lo devolvemos.

            //Valor devuelto.
            return _Retorno;
        }

        #region NUEVO


        public async Task SendEmailAsync(ManagerNomina _mn, string recipientEmail, string subject, string body)
        {
            //UserCredential credential = await GetCredentialsAsync(_mn);

            //// Create Gmail API service.
            //var service = new GmailService(new BaseClientService.Initializer()
            //{
            //    HttpClientInitializer = credential,
            //    ApplicationName = ApplicationName,
            //});

            //var emailMessage = CreateEmail(_mn, recipientEmail, "me", subject, body);

            //var request = service.Users.Messages.Send(emailMessage, "me");
            //await request.ExecuteAsync();

            /*ENVIAR NOMINAS GMAIL*/
            var clientSecret = _mn.login_datos.instalacion_datos.Clientsecret;
            var clientId = _mn.login_datos.instalacion_datos.Clientid;
            string redirectUri = _mn.login_datos.instalacion_datos.OAuth2Carpeta; // "http://localhost:51701/Asp/Modulos/Admin/GoogleLoginCallBack.aspx";

            ClientSecrets clientSecrets = new ClientSecrets
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
            };

            var authorizationCodeFlow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = clientSecrets,
                Scopes = new[] { GmailService.Scope.GmailSend },
            });


            //byte[] googleLoginCode = HttpContext.Session.Get("googleLoginCode");
            byte[] googleLoginCode = (byte[])HttpContext.Current.Session["googleLoginCode"];
            //string _googleLoginCode = _mn.CryptoAige("D", googleLoginCode);
            string _googleLoginCode = new Crypto().DecryptStringFromBytes_Aes(googleLoginCode);

            TokenResponse token = null;
            try
            {
                token = await authorizationCodeFlow.ExchangeCodeForTokenAsync("user", _googleLoginCode, redirectUri, CancellationToken.None);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            UserCredential userCredential = new UserCredential(authorizationCodeFlow, "user", token);
            //UserCredentialDto userCredentialDto = new UserCredentialDto
            //{
            //    GoogleAuthorizationCodeFlow = authorizationCodeFlow,
            //    UserId = "user",
            //    TokenResponse = token
            //};
            /*FIN ENVIAR NOMINAS GMAIL*/




            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = userCredential,
                ApplicationName = "Envio Geslaboral",
            });

            try
            {

                var emailMessage = CreateEmail(_mn, recipientEmail, "me", subject, body);
                var request = service.Users.Messages.Send(emailMessage, "me");
                await request.ExecuteAsync();


            }
            catch (Exception ex)
            {
                // TODO: handle exception
                throw new InvalidOperationException(ex.Message);
            }
        }

        private async Task<UserCredential> GetCredentialsAsync(ManagerNomina _mn)
        {
            UserCredential credential;

            using (var stream = new FileStream(_mn.login_datos.instalacion_datos.OAuth2Carpeta + @"\\credentials.json", FileMode.Open, FileAccess.Read))
            {
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.Load(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(_mn.login_datos.instalacion_datos.OAuth2Carpeta, true));
            }

            return credential;
        }

        private Google.Apis.Gmail.v1.Data.Message CreateEmail(ManagerNomina _mn, string to, string from, string subject, string body)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("", from));
            emailMessage.To.Add(new MailboxAddress("", to));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart("plain") { Text = body };

            using (var memoryStream = new MemoryStream())
            {
                emailMessage.WriteTo(memoryStream);
                var rawMessage = Convert.ToBase64String(memoryStream.ToArray())
                    .Replace('+', '-')
                    .Replace('/', '_')
                    .Replace("=", "");
                return new Google.Apis.Gmail.v1.Data.Message { Raw = rawMessage };
            }
        }
        #endregion

    }
}
