using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.IO.Packaging;
using System.Net.Mime;

namespace NominaWeb
{
    public class Instalaciones
    {
        #region get/set
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Nombrebd { get; set; }
        public string Conexion { get; set; }
        public string ConexionNomina { get; set; }
        public string ConexionOtra { get; set; }
        public string ConexionLOPD { get; set; }
        public int IdInstalacion { get; set; }
        public string Logo { get; set; }
        public string TieneCP { get; set; }
        public string TieneRH { get; set; }
        public string TieneNO { get; set; }
        public string TieneTRA { get; set; }
        public string ActivaAuditoria { get; set; }
        public string ActivaNivelSeguridad { get; set; }
        public string Observaciones { get; set; }
        public string ObservacionesInstalacion { get; set; }
        public string Fondo { get; set; }
        public string CopiabdCarpeta { get; set; }
        public string RutaFotos { get; set; }
        public string RutaInciImg { get; set; }
        public string RutaRepor { get; set; }
        public int IdiomaBase { get; set; }
        public int IdiomaLink1 { get; set; }
        public int IdiomaLink2 { get; set; }
        public int IdiomaLink3 { get; set; }
        public string RutaNominas { get; set; }
        public string RutaPuestos { get; set; }
        public string RutaProyectos { get; set; }
        public string RutaCursos { get; set; }
        public string RutaTmp { get; set; }
        public string RutaNotificaciones { get; set; }
        public string RutaTrabParticular { get; set; }
        public string RutaTrabCursos { get; set; }
        public string RutaTrabPoryectos { get; set; }
        public string RutaTrabIncidencias { get; set; }
        public string RutaSaveCarpeta { get; set; }
        public string RutaGruposCarpeta { get; set; }
        public string RutaPlantillaCarpeta { get; set; }
        public string RutaEmpresaCarpeta { get; set; }
        public string RutaVacantesCarpeta { get; set; }
        public string RutaTablonCarpeta { get; set; }
        public string RutaCorreccion { get; set; }
        public string RutaFabricadoPedidoCompra { get; set; }
        public string RutaFabricadoOrdenFabrica { get; set; }
        public string RutaFabricadoArticulo { get; set; }
        public string RutaFabricadoAlbaran { get; set; }
        public string RutaFabricadoLogoCliente { get; set; }
        public string Favicon { get; set; }
        public string ReportImagen { get; set; }
        public string CorreoServidor { get; set; }
        public string CorreoPuerto { get; set; }
        public string CorreoSsl { get; set; }
        public string CorreoAutenti { get; set; }
        public string CorreoUsuario { get; set; }
        public string CorreoContrasena { get; set; }
        public string CorreoRemite { get; set; }
        public string CorreoDebug { get; set; }
        public string CorreoDptoPers1 { get; set; }
        public string CorreoDptoPers2 { get; set; }
        public string CorreoAvisos { get; set; }
        public string CorreoLinkAcceso { get; set; }
        public string MostrarNot { get; set; }
        public string MostrarBan { get; set; }
        public string PasswSegura { get; set; }
        public string PasswCambioInicial { get; set; }
        public string PasswCaracteresEspeciales { get; set; }
        public string PasswNumeros { get; set; }
        public string PasswMayusculas { get; set; }
        public string PasswMinusculas { get; set; }
        public string PasswMayYMin { get; set; }
        public int PasswLongitudMinima { get; set; }
        public int PasswLongitudMaxima { get; set; }
        public int EmpresaEstad { get; set; }
        public int CentroEstad { get; set; }
        public int GrupoEstad { get; set; }
        public int CodigoNomina { get; set; }
        public int DigitosTrab { get; set; }
        public int DigitosEmpr { get; set; }
        public string NombreGrupo1 { get; set; }
        public string NombreGrupo2 { get; set; }
        public string NombreGrupo3 { get; set; }
        public string NombreGrupo4 { get; set; }
        public DateTime FechaActuvers { get; set; }
        public string FechaActuversStr { get; set; }
        public string NombreInicioCurso { get; set; }
        public string NombreFinCurso { get; set; }
        public string colorB01 { get; set; }
        public string colorB02 { get; set; }
        public string Clientid { get; set; }
        public string Projectid { get; set; }
        public string Clientsecret { get; set; }
        public string OAuth2Carpeta { get; set; }
        public string RutaTrabTitulos { get; set; }
        public string SmsTfno { get; set; }
        public string SmsTfnoDebug { get; set; }
        public string SmsSid { get; set; }
        public string SmsToken { get; set; }
        public string MuestraDeta { get; set; }
        public string UsuFoto { get; set; }
        public string UsuDocs { get; set; }
        public string NuevaNo { get; set; }
        #endregion

        private ManagerNomina MNom = new ManagerNomina();
        public void CrearInstalaciones(ManagerNomina _mn, Instalaciones R)
        {
            R.Conexion = Uri.UnescapeDataString(R.Conexion);
            R.ConexionNomina = Uri.UnescapeDataString(R.ConexionNomina);
            R.CopiabdCarpeta = Uri.UnescapeDataString(R.CopiabdCarpeta);
            R.RutaFotos = Uri.UnescapeDataString(R.RutaFotos);
            R.RutaInciImg = Uri.UnescapeDataString(R.RutaInciImg);
            R.RutaRepor = Uri.UnescapeDataString(R.RutaRepor);
            R.CorreoLinkAcceso = Uri.UnescapeDataString(R.CorreoLinkAcceso);
            R.Clientid = Uri.UnescapeDataString(R.Clientid);
            R.Projectid = Uri.UnescapeDataString(R.Projectid);
            R.Clientsecret = Uri.UnescapeDataString(R.Clientsecret);
            R.OAuth2Carpeta = Uri.UnescapeDataString(R.OAuth2Carpeta);

            if (string.IsNullOrEmpty(R.Conexion) == false)
            {
                R.Conexion = this.MNom.CryptoAige("E", R.Conexion);
            }
            if (string.IsNullOrEmpty(R.ConexionNomina) == false)
            {
                R.ConexionNomina = this.MNom.CryptoAige("E", R.ConexionNomina);
            }
            if (string.IsNullOrEmpty(R.CorreoServidor) == false)
            {
                R.CorreoServidor = this.MNom.CryptoAige("E", R.CorreoServidor);
            }
            if (string.IsNullOrEmpty(R.CorreoPuerto) == false)
            {
                R.CorreoPuerto = this.MNom.CryptoAige("E", R.CorreoPuerto);
            }
            if (string.IsNullOrEmpty(R.CorreoSsl) == false)
            {
                R.CorreoSsl = this.MNom.CryptoAige("E", R.CorreoSsl);
            }
            if (string.IsNullOrEmpty(R.CorreoAutenti) == false)
            {
                R.CorreoAutenti = this.MNom.CryptoAige("E", R.CorreoAutenti);
            }
            if (string.IsNullOrEmpty(R.CorreoUsuario) == false)
            {
                R.CorreoUsuario = this.MNom.CryptoAige("E", R.CorreoUsuario);
            }
            if (string.IsNullOrEmpty(R.CorreoContrasena) == false)
            {
                R.CorreoContrasena = this.MNom.CryptoAige("E", R.CorreoContrasena);
            }
            if (string.IsNullOrEmpty(R.CorreoRemite) == false)
            {
                R.CorreoRemite = this.MNom.CryptoAige("E", R.CorreoRemite);
            }
            if (string.IsNullOrEmpty(R.CorreoDebug) == false)
            {
                R.CorreoDebug = this.MNom.CryptoAige("E", R.CorreoDebug);
            }
            if (string.IsNullOrEmpty(R.CorreoDptoPers1) == false)
            {
                R.CorreoDptoPers1 = this.MNom.CryptoAige("E", R.CorreoDptoPers1);
            }
            if (string.IsNullOrEmpty(R.CorreoDptoPers2) == false)
            {
                R.CorreoDptoPers2 = this.MNom.CryptoAige("E", R.CorreoDptoPers2);
            }
            if (string.IsNullOrEmpty(R.CorreoAvisos) == false)
            {
                R.CorreoAvisos = this.MNom.CryptoAige("E", R.CorreoAvisos);
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "insert into a_Instalaciones " +
                      "(descripcion,nombrebd,conexion,conexionNomina,conexionOtra,conexionLOPD,id_instalacion,logo," +
                      "tienecp,tienerh,tieneno,tienetra,activaauditoria, activanivelseguridad, observaciones,observaciones_instalacion,fondo," +
                      "copiabd_carpeta,trabfotos_carpeta,inciimg_carpeta,repor_carpeta,idiomabase_id,idiomalink1_id,idiomalink2_id,idiomalink3_id," +
                      "trabnominas_carpeta, puestos_carpeta, proyectos_carpeta, cursos_carpeta, tmp_carpeta, notificaciones_carpeta, " +
                      "trabparticular_carpeta, trabcursos_carpeta, trabproyectos_carpeta, trabincidencias_carpeta, save_carpeta, grupos_carpeta, " +
                      "plantilla_carpeta, empresa_carpeta, vacantes_carpeta,tablon_carpeta, favicon, reportimagen," +
                      "correo_servidor,correo_puerto,correo_ssl, " +
                      "correo_autenti,correo_usuario,correo_contrasena, " +
                      "correo_remite,correo_debug,correo_avisos, " +
                      "correo_dptopers1,correo_dptopers2,correo_linkacceso,correo_avisos, " +
                      "mostrarNot, mostrarbanco, " +
                      "passwSegura,passwCambioInicial,passwDebeTenerCEspeciales," +
                      "passwDebeTenerNumeros,passwDebeTenerMayuscula,passwDebeTenerMinuscula," +
                      "passwDebeTenerMayMin,passwDebeTenerLongMinima,passwDebeTenerLongMaxima," +
                      "empresaestad_id,centroestad_id,grupoestad_id,codigoInstNomina,digitosTrabajador,digitosEmpresa, " +
                      "NombreGrupo1,NombreGrupo2,NombreGrupo3,NombreGrupo4,correccion_carpeta,fechaactuvers, titulos_carpeta," +
                      "smstfno,smstfnodebug,smssid,smstoken,muestradeta,usufoto,usudocs,nuevano) " +
                      "values ('" +
                      R.Descripcion + "','" +
                      R.Nombrebd + "','" +
                      R.Conexion + "','" +
                      R.ConexionNomina + "','" +
                      R.ConexionOtra + "','" +
                      R.ConexionLOPD + "','" +
                      R.IdInstalacion + "','" +
                      R.Logo + "','" +

                      R.TieneCP + "','" +
                      R.TieneRH + "','" +
                      R.TieneNO + "','" +
                      R.TieneTRA + "','" +
                      R.ActivaAuditoria + "','" +
                      R.ActivaNivelSeguridad + "','" +
                      R.Observaciones + "','" +
                      R.ObservacionesInstalacion + "','" +
                      R.Fondo + "','" +

                      R.CopiabdCarpeta + "','" +
                      R.RutaFotos + "','" +
                      R.RutaInciImg + "','" +
                      R.RutaRepor + "','" +
                      R.IdiomaBase + "','" +
                      R.IdiomaLink1 + "','" +
                      R.IdiomaLink2 + "','" +
                      R.IdiomaLink3 + "','" +

                      R.RutaNominas + "','" +
                      R.RutaPuestos + "','" +
                      R.RutaProyectos + "','" +
                      R.RutaCursos + "','" +
                      R.RutaTmp + "','" +
                      R.RutaNotificaciones + "','" +
                      R.RutaTrabParticular + "','" +
                      R.RutaTrabCursos + "','" +
                      R.RutaTrabPoryectos + "','" +
                      R.RutaTrabIncidencias + "','" +
                      R.RutaSaveCarpeta + "','" +
                      R.RutaGruposCarpeta + "','" +
                      R.RutaPlantillaCarpeta + "','" +
                      R.RutaEmpresaCarpeta + "','" +
                      R.RutaVacantesCarpeta + "','" +
                      R.RutaTablonCarpeta + "','" +
                      R.RutaCorreccion + "','" +
                      R.RutaFabricadoPedidoCompra + "','" +
                      R.RutaFabricadoOrdenFabrica + "','" +
                      R.RutaFabricadoArticulo + "','" +
                      R.RutaFabricadoAlbaran + "','" +
                      R.RutaFabricadoLogoCliente + "','" +
                      R.Favicon + "','" +
                      R.ReportImagen + "','" +

                      R.CorreoServidor + "','" +
                      R.CorreoPuerto + "','" +
                      R.CorreoSsl + "','" +
                      R.CorreoAutenti + "','" +
                      R.CorreoUsuario + "','" +
                      R.CorreoContrasena + "','" +
                      R.CorreoRemite + "','" +
                      R.CorreoDebug + "','" +
                      R.CorreoAvisos + "','" +
                      R.CorreoDptoPers1 + "','" +
                      R.CorreoDptoPers2 + "','" +
                      R.CorreoLinkAcceso + "','" +
                      R.CorreoAvisos + "','" +

                      R.MostrarNot + "','" +
                      R.MostrarBan + "','" +

                      R.PasswSegura + "','" +
                      R.PasswCaracteresEspeciales + "','" +
                      R.PasswCambioInicial + "','" +
                      R.PasswNumeros + "','" +
                      R.PasswMayusculas + "','" +
                      R.PasswMinusculas + "','" +
                      R.PasswMayYMin + "','" +
                      R.PasswLongitudMinima + "','" +
                      R.PasswLongitudMaxima + "','" +

                      R.EmpresaEstad + "','" +
                      R.CentroEstad + "','" +
                      R.GrupoEstad + "','" +
                      R.CodigoNomina + "','" +
                      R.DigitosTrab + "','" +
                      R.DigitosEmpr + "','" +
                      R.NombreGrupo1 + "','" +
                      R.NombreGrupo2 + "','" +
                      R.NombreGrupo3 + "','" +
                      R.NombreGrupo4 + "', " +
                      R.FechaActuvers + "',  " +
                      R.RutaTrabTitulos + "',  " +
                      R.SmsTfno + "',  " +
                      R.SmsTfnoDebug + "',  " +
                      R.SmsSid + "',  " +
                      R.SmsToken + "',  " +
                      R.MuestraDeta + "',  " +
                      R.UsuFoto + "',  " +
                      R.UsuDocs + "', " +
                      R.NuevaNo + "'  " +
                      ")";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarInstalacion(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "a_instalaciones", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "delete from a_instalaciones where id = '" + Id + "'";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public void ActualizarInstalacion(ManagerNomina _mn, Instalaciones R, bool Restablecer)
        {
            if (string.IsNullOrEmpty(R.Conexion) == false) { R.Conexion = Uri.UnescapeDataString(R.Conexion); } else { R.Conexion = ""; }
            if (string.IsNullOrEmpty(R.ConexionNomina) == false) { R.ConexionNomina = Uri.UnescapeDataString(R.ConexionNomina); } else { R.ConexionNomina = ""; }
            if (string.IsNullOrEmpty(R.ConexionOtra) == false) { R.ConexionOtra = Uri.UnescapeDataString(R.ConexionOtra); } else { R.ConexionOtra = ""; }
            if (string.IsNullOrEmpty(R.ConexionLOPD) == false) { R.ConexionLOPD = Uri.UnescapeDataString(R.ConexionLOPD); } else { R.ConexionLOPD = ""; }
            if (string.IsNullOrEmpty(R.CopiabdCarpeta) == false) { R.CopiabdCarpeta = Uri.UnescapeDataString(R.CopiabdCarpeta); } else { R.CopiabdCarpeta = ""; }
            if (string.IsNullOrEmpty(R.RutaFotos) == false) { R.RutaFotos = Uri.UnescapeDataString(R.RutaFotos); } else { R.RutaFotos = ""; }
            if (string.IsNullOrEmpty(R.RutaInciImg) == false) { R.RutaInciImg = Uri.UnescapeDataString(R.RutaInciImg); } else { R.RutaInciImg = ""; }
            if (string.IsNullOrEmpty(R.RutaRepor) == false) { R.RutaRepor = Uri.UnescapeDataString(R.RutaRepor); } else { R.RutaRepor = ""; }
            if (string.IsNullOrEmpty(R.CorreoLinkAcceso) == false) { R.CorreoLinkAcceso = Uri.UnescapeDataString(R.CorreoLinkAcceso); } else { R.CorreoLinkAcceso = ""; }
            if (string.IsNullOrEmpty(R.Clientid) == false) { R.Clientid = Uri.UnescapeDataString(R.Clientid); } else { R.Clientid = ""; }
            if (string.IsNullOrEmpty(R.Projectid) == false) { R.Projectid = Uri.UnescapeDataString(R.Projectid); } else { R.Projectid = ""; }
            if (string.IsNullOrEmpty(R.Clientsecret) == false) { R.Clientsecret = Uri.UnescapeDataString(R.Clientsecret); } else { R.Clientsecret = ""; }
            if (string.IsNullOrEmpty(R.OAuth2Carpeta) == false) { R.OAuth2Carpeta= Uri.UnescapeDataString(R.OAuth2Carpeta); } else { R.OAuth2Carpeta= ""; }

            if (string.IsNullOrEmpty(R.Conexion) == false)
            {
                R.Conexion = this.MNom.CryptoAige("E", R.Conexion);
            }
            if (string.IsNullOrEmpty(R.ConexionNomina) == false)
            {
                R.ConexionNomina = this.MNom.CryptoAige("E", R.ConexionNomina);
            }
            if (string.IsNullOrEmpty(R.ConexionOtra) == false)
            {
                R.ConexionOtra = this.MNom.CryptoAige("E", R.ConexionOtra);
            }
            if (string.IsNullOrEmpty(R.ConexionLOPD) == false)
            {
                R.ConexionLOPD = this.MNom.CryptoAige("E", R.ConexionLOPD);
            }
            if (string.IsNullOrEmpty(R.CorreoServidor) == false)
            {
                R.CorreoServidor = this.MNom.CryptoAige("E", R.CorreoServidor);
            }
            if (string.IsNullOrEmpty(R.CorreoPuerto) == false)
            {
                R.CorreoPuerto = this.MNom.CryptoAige("E", R.CorreoPuerto);
            }
            if (string.IsNullOrEmpty(R.CorreoSsl) == false)
            {
                R.CorreoSsl = this.MNom.CryptoAige("E", R.CorreoSsl);
            }
            if (string.IsNullOrEmpty(R.CorreoAutenti) == false)
            {
                R.CorreoAutenti = this.MNom.CryptoAige("E", R.CorreoAutenti);
            }
            if (string.IsNullOrEmpty(R.CorreoUsuario) == false)
            {
                R.CorreoUsuario = this.MNom.CryptoAige("E", R.CorreoUsuario);
            }
            if (string.IsNullOrEmpty(R.CorreoContrasena) == false)
            {
                R.CorreoContrasena = this.MNom.CryptoAige("E", R.CorreoContrasena);
            }
            if (string.IsNullOrEmpty(R.CorreoRemite) == false)
            {
                R.CorreoRemite = this.MNom.CryptoAige("E", R.CorreoRemite);
            }
            if (string.IsNullOrEmpty(R.CorreoDebug) == false)
            {
                R.CorreoDebug = this.MNom.CryptoAige("E", R.CorreoDebug);
            }
            if (string.IsNullOrEmpty(R.CorreoDptoPers1) == false)
            {
                R.CorreoDptoPers1 = this.MNom.CryptoAige("E", R.CorreoDptoPers1);
            }
            if (string.IsNullOrEmpty(R.CorreoDptoPers2) == false)
            {
                R.CorreoDptoPers2 = this.MNom.CryptoAige("E", R.CorreoDptoPers2);
            }
            if (string.IsNullOrEmpty(R.CorreoAvisos) == false)
            {
                R.CorreoAvisos = this.MNom.CryptoAige("E", R.CorreoAvisos);
            }
            if (string.IsNullOrEmpty(R.CorreoLinkAcceso) == false)
            {
                R.CorreoLinkAcceso = this.MNom.CryptoAige("E", R.CorreoLinkAcceso);
            }
            if (string.IsNullOrEmpty(R.Clientid) == false)
            {
                R.Clientid = this.MNom.CryptoAige("E", R.Clientid);
            }
            if (string.IsNullOrEmpty(R.Projectid) == false)
            {
                R.Projectid = this.MNom.CryptoAige("E", R.Projectid);
            }
            if (string.IsNullOrEmpty(R.Clientsecret) == false)
            {
                R.Clientsecret = this.MNom.CryptoAige("E", R.Clientsecret);
            }

            string colores = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            if (Restablecer)
            {

                colores = "colorB01    = '#808080' , " +
                 "colorB02  = '#1b92a8', ";


            }
            else {
                colores = "colorB01    = '" + R.colorB01 + "', " +
                    "colorB02  = '" + R.colorB02 + "', ";
            }
            Comando = "update a_instalaciones set " +
                      "descripcion               = '" + R.Descripcion + "', " +
                      "nombrebd                  = '" + R.Nombrebd + "', " +
                      "conexion                  = '" + R.Conexion + "', " +
                      "conexionNomina            = '" + R.ConexionNomina + "', " +
                      "conexionOtra              = '" + R.ConexionOtra + "', " +
                      "conexionLOPD              = '" + R.ConexionLOPD + "', " +
                      "id_instalacion            = '" + R.IdInstalacion + "', " +
                      "logo                      = '" + R.Logo + "', " +
                      "tienecp                   = '" + R.TieneCP + "', " +
                      "tienerh                   = '" + R.TieneRH + "', " +
                      "tieneno                   = '" + R.TieneNO + "', " +
                      "tienetra                  = '" + R.TieneTRA + "', " +
                      "activaauditoria           = '" + R.ActivaAuditoria + "', " +
                      "activanivelseguridad      = '" + R.ActivaNivelSeguridad + "', " +
                      "observaciones             = '" + R.Observaciones + "', " +
                      "observaciones_instalacion = '" + R.ObservacionesInstalacion + "', " +
                      "fondo                     = '" + R.Fondo + "', " +
                      "copiabd_carpeta           = '" + R.CopiabdCarpeta + "', " +
                      "trabfotos_carpeta         = '" + R.RutaFotos + "', " +
                      "inciimg_carpeta           = '" + R.RutaInciImg + "', " +
                      "repor_carpeta             = '" + R.RutaRepor + "', " +
                      "idiomabase_id             = '" + R.IdiomaBase + "', " +
                      "idiomalink1_id            = '" + R.IdiomaLink1 + "', " +
                      "idiomalink2_id            = '" + R.IdiomaLink2 + "', " +
                      "idiomalink3_id            = '" + R.IdiomaLink3 + "', " +

                      "trabnominas_carpeta       = '" + R.RutaNominas + "', " +
                      "puestos_carpeta           = '" + R.RutaPuestos + "', " +
                      "proyectos_carpeta         = '" + R.RutaProyectos + "', " +
                      "cursos_carpeta            = '" + R.RutaCursos + "', " +
                      "tmp_carpeta               = '" + R.RutaTmp + "', " +
                      "notificaciones_carpeta    = '" + R.RutaNotificaciones + "', " +
                      "trabparticular_carpeta    = '" + R.RutaTrabParticular + "', " +
                      "trabcursos_carpeta        = '" + R.RutaTrabCursos + "', " +
                      "trabproyectos_carpeta     = '" + R.RutaTrabPoryectos + "', " +
                      "trabincidencias_carpeta   = '" + R.RutaTrabIncidencias + "', " +
                      "save_carpeta              = '" + R.RutaSaveCarpeta + "', " +
                      "grupos_carpeta            = '" + R.RutaGruposCarpeta + "', " +
                      "plantilla_carpeta         = '" + R.RutaPlantillaCarpeta + "', " +
                      "empresa_carpeta           = '" + R.RutaEmpresaCarpeta + "', " +
                      "vacantes_carpeta          = '" + R.RutaVacantesCarpeta + "', " +
                      "tablon_carpeta            = '" + R.RutaTablonCarpeta + "', " +
                      "correccion_carpeta        = '" + R.RutaCorreccion + "'," +
                      "fabricadopc_carpeta       = '" + R.RutaFabricadoPedidoCompra + "'," +
                      "fabricadoof_carpeta       = '" + R.RutaFabricadoOrdenFabrica + "'," +
                      "fabricadoart_carpeta      = '" + R.RutaFabricadoArticulo + "'," +
                      "fabricadoalb_carpeta      = '" + R.RutaFabricadoAlbaran + "'," +
                      "fabricadoloc_carpeta      = '" + R.RutaFabricadoLogoCliente + "'," +
                      "favicon                   = '" + R.Favicon + "', " +
                      "reportimagen              = '" + R.ReportImagen + "', " +

                      "correo_servidor           = '" + R.CorreoServidor + "', " +
                      "correo_puerto             = '" + R.CorreoPuerto + "', " +
                      "correo_ssl                = '" + R.CorreoSsl + "', " +
                      "correo_autenti            = '" + R.CorreoAutenti + "', " +
                      "correo_usuario            = '" + R.CorreoUsuario + "', " +
                      "correo_contrasena         = '" + R.CorreoContrasena + "', " +
                      "correo_remite             = '" + R.CorreoRemite + "', " +
                      "correo_debug              = '" + R.CorreoDebug + "', " +
                      "correo_dptopers1          = '" + R.CorreoDptoPers1 + "', " +
                      "correo_dptopers2          = '" + R.CorreoDptoPers2 + "', " +
                      "correo_avisos             = '" + R.CorreoAvisos + "', " +
                      "correo_linkacceso         = '" + R.CorreoLinkAcceso + "', " +
                      "clientid                  = '" + R.Clientid + "', " +
                      "projectid                 = '" + R.Projectid + "', " +
                      "clientsecret              = '" + R.Clientsecret + "', " +
                      "oauth2carpeta             = '" + R.OAuth2Carpeta + "', " +

                      "mostrarNot                = '" + R.MostrarNot + "', " +
                      "mostrarbanco                = '" + R.MostrarBan + "', " +
                      "passwSegura               = '" + R.PasswSegura + "', " +
                      "passwCambioInicial        = '" + R.PasswCambioInicial + "', " +
                      "passwDebeTenerCEspeciales = '" + R.PasswCaracteresEspeciales + "', " +
                      "passwDebeTenerNumeros     = '" + R.PasswNumeros + "', " +
                      "passwDebeTenerMayuscula   = '" + R.PasswMayusculas + "', " +
                      "passwDebeTenerMinuscula   = '" + R.PasswMinusculas + "', " +
                      "passwDebeTenerMayMin      = '" + R.PasswMayYMin + "', " +
                      "passwDebeTenerLongMinima  = '" + R.PasswLongitudMinima + "', " +
                      "passwDebeTenerLongMaxima  = '" + R.PasswLongitudMaxima + "', " +

                      "empresaestad_id           = '" + R.EmpresaEstad + "', " +
                      "centroestad_id            = '" + R.CentroEstad + "', " +
                      "grupoestad_id             = '" + R.GrupoEstad + "', " +
                      "codigoInstNomina          = '" + R.CodigoNomina + "', " +
                      "digitosTrabajador         = '" + R.DigitosTrab + "', " +
                      "digitosEmpresa            = '" + R.DigitosEmpr + "', " +

                      "NombreGrupo1              = '" + R.NombreGrupo1 + "', " +
                      "NombreGrupo2              = '" + R.NombreGrupo2 + "', " +
                      "NombreGrupo3              = '" + R.NombreGrupo3 + "', " +
                      "NombreGrupo4              = '" + R.NombreGrupo4 + "', " +
                   colores +

                      "fechaactuvers             = '" + R.FechaActuversStr + "',  " +
                      "titulos_carpeta           = '" + R.RutaTrabTitulos + "', " +
                      "smstfno                   = '" + R.SmsTfno + "', " +
                      "smstfnodebug              = '" + R.SmsTfnoDebug + "', " +
                      "smssid                    = '" + R.SmsSid + "', " +
                      "smstoken                  = '" + R.SmsToken + "', " +
                      "muestradeta               = '" + R.MuestraDeta + "', " +
                      "usufoto                   = '" + R.UsuFoto + "', " +
                      "usudocs                   = '" + R.UsuDocs + "', " +
                      "nuevano                   = '" + R.NuevaNo + "' " +
                      "where id = '" + R.Id + "' ";

            SqlConnection SqlConnection = new SqlConnection(Conecta);
            SqlConnection.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, SqlConnection);
            EstaInst.ExecuteNonQuery();
            SqlConnection.Close();
        }

        public List<Instalaciones> ListaInstalaciones(ManagerNomina _mn,
                                                      string litwhere,
                                                      string desdedonde)
        {
            List<Instalaciones> LosTopes = new List<Instalaciones>();
            string _s = "";
            string Comando = "";
            string Conecta = "";
            if (desdedonde == "INICIO")
            {
                Conecta = ConfigurationManager.AppSettings["ConnectionAutoCompleter"].ToString();
                Conecta = this.MNom.CryptoAige("D", Conecta);
            }
            else
            {
                if (string.IsNullOrEmpty(desdedonde) == false)
                {
                    Conecta = desdedonde;
                }
                else
                {
                    Conecta = _mn.login_datos.instalacion_datos.Conexion;
                }
            }
            
            new Actuvers().ActualizarUltimafecha(null);

            Comando = "select id,descripcion,nombrebd,conexion,conexionNomina,conexionOtra, conexionLOPD,id_instalacion,logo," +
                      "tienecp,tienerh,tieneno,tienetra,activaauditoria,activanivelseguridad,observaciones,observaciones_instalacion,fondo," +
                      "copiabd_carpeta,trabfotos_carpeta,inciimg_carpeta,repor_carpeta," +
                      "idiomabase_id,idiomalink1_id,idiomalink2_id,idiomalink3_id," +
                      "trabnominas_carpeta, puestos_carpeta, proyectos_carpeta, cursos_carpeta, tmp_carpeta, notificaciones_carpeta, " +
                      "trabparticular_carpeta, trabcursos_carpeta, trabproyectos_carpeta, trabincidencias_carpeta,save_carpeta,grupos_carpeta, " +
                      "plantilla_carpeta, empresa_carpeta, vacantes_carpeta,tablon_carpeta, favicon, reportimagen, " +
                      "correo_servidor,correo_puerto,correo_ssl, " +
                      "correo_autenti,correo_usuario,correo_contrasena, " +
                      "correo_remite,correo_debug,correo_avisos, " +
                      "correo_dptopers1,correo_dptopers2,correo_linkacceso, " +
                      "mostrarNot, mostrarbanco, " +
                      "passwSegura,passwCambioInicial,passwDebeTenerCEspeciales," +
                      "passwDebeTenerNumeros,passwDebeTenerMayuscula,passwDebeTenerMinuscula," +
                      "passwDebeTenerMayMin,passwDebeTenerLongMinima,passwDebeTenerLongMaxima," +
                      "empresaestad_id,centroestad_id,grupoestad_id,codigoInstNomina,digitosTrabajador,digitosEmpresa," +
                      "NombreGrupo1,NombreGrupo2,NombreGrupo3,NombreGrupo4,correccion_carpeta,fechaactuvers,fabricadopc_carpeta,fabricadoof_carpeta,fabricadoart_carpeta,fabricadoalb_carpeta,fabricadoloc_carpeta,"+
                      "colorB01,colorB02,clientid,projectid,clientsecret,oauth2carpeta,titulos_carpeta,"+
                      "isnull(smstfno,'') smstfno,isnull(smstfnodebug,'') smstfnodebug,isnull(smssid,'') smssid,isnull(smstoken,'') smstoken,isnull(muestradeta,'N') muestradeta, " +
                      "isnull(usufoto,'N') usufoto,isnull(usudocs,'N') usudocs,isnull(nuevano,'N') nuevano " + 
                      "from a_instalaciones " +
                      litwhere + " " +
                      "order by descripcion ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Instalaciones ElTope = new Instalaciones();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Descripcion = Convert.ToString(reader["descripcion"]);
                        ElTope.Nombrebd = Convert.ToString(reader["nombrebd"]);
                        ElTope.Conexion = Convert.ToString(reader["conexion"]);
                        if (string.IsNullOrEmpty(ElTope.Conexion) == false)
                        {
                            ElTope.Conexion = this.MNom.CryptoAige("D", ElTope.Conexion);
                        }
                        //if (_mn != null && _mn.login_datos != null)
                        //{
                        //	ElTope.Conexion += ";Application Name=" + _mn.login_datos.Login + '|' + _mn.login_datos.Trab_id;
                        //}

                        ElTope.ConexionNomina = Convert.ToString(reader["conexionNomina"]);
                        if (string.IsNullOrEmpty(ElTope.ConexionNomina) == false)
                        {
                            ElTope.ConexionNomina = this.MNom.CryptoAige("D", ElTope.ConexionNomina);
                        }
                        ElTope.ConexionOtra = Convert.ToString(reader["ConexionOtra"]);
                        if (string.IsNullOrEmpty(ElTope.ConexionOtra) == false)
                        {
                            ElTope.ConexionOtra = this.MNom.CryptoAige("D", ElTope.ConexionOtra);
                        }
                        ElTope.ConexionLOPD = Convert.ToString(reader["ConexionLOPD"]);
                        if (string.IsNullOrEmpty(ElTope.ConexionLOPD) == false)
                        {
                            ElTope.ConexionLOPD = this.MNom.CryptoAige("D", ElTope.ConexionLOPD);
                        }
                        ElTope.IdInstalacion = Convert.ToInt32(reader["id_instalacion"]);
                        ElTope.Logo = Convert.ToString(reader["logo"]);
                        ElTope.TieneCP = Convert.ToString(reader["tienecp"]);
                        ElTope.TieneRH = Convert.ToString(reader["tienerh"]);
                        ElTope.TieneNO = Convert.ToString(reader["tieneno"]);
                        ElTope.TieneTRA = Convert.ToString(reader["tienetra"]);
                        ElTope.ActivaAuditoria = Convert.ToString(reader["activaauditoria"]);
                        ElTope.ActivaNivelSeguridad = Convert.ToString(reader["activanivelseguridad"]);
                        ElTope.Observaciones = Convert.ToString(reader["observaciones"]);
                        ElTope.ObservacionesInstalacion = Convert.ToString(reader["observaciones_instalacion"]);
                        ElTope.Fondo = Convert.ToString(reader["fondo"]);
                        ElTope.CopiabdCarpeta = Convert.ToString(reader["copiabd_carpeta"]);
                        ElTope.RutaFotos = Convert.ToString(reader["trabfotos_carpeta"]);
                        ElTope.RutaInciImg = Convert.ToString(reader["inciimg_carpeta"]);
                        ElTope.RutaRepor = Convert.ToString(reader["repor_carpeta"]);
                        ElTope.RutaNominas = Convert.ToString(reader["trabnominas_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaNominas) == false)
                        //{
                        //    ElTope.RutaNominas = this.MNom.CryptoAige("D", ElTope.RutaNominas);
                        //}
                        ElTope.RutaPuestos = Convert.ToString(reader["puestos_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaPuestos) == false)
                        //{
                        //    ElTope.RutaPuestos = this.MNom.CryptoAige("D", ElTope.RutaPuestos);
                        //}
                        ElTope.RutaProyectos = Convert.ToString(reader["proyectos_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaProyectos) == false)
                        //{
                        //    ElTope.RutaProyectos = this.MNom.CryptoAige("D", ElTope.RutaProyectos);
                        //}
                        ElTope.RutaCursos = Convert.ToString(reader["cursos_carpeta"]);
                        if (string.IsNullOrEmpty(ElTope.RutaCursos) == false)
                            //{
                            //    ElTope.RutaCursos = this.MNom.CryptoAige("D", ElTope.RutaCursos);
                            //}
                            ElTope.RutaTmp = Convert.ToString(reader["tmp_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaTmp) == false)
                        //{
                        //    ElTope.RutaTmp = this.MNom.CryptoAige("D", ElTope.RutaTmp);
                        //}
                        ElTope.RutaNotificaciones = Convert.ToString(reader["notificaciones_carpeta"]);
                        ElTope.RutaTrabParticular = Convert.ToString(reader["trabparticular_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaTrabParticular) == false)
                        //{
                        //    ElTope.RutaTrabParticular = this.MNom.CryptoAige("D", ElTope.RutaTrabParticular);
                        //}
                        ElTope.RutaTrabCursos = Convert.ToString(reader["trabcursos_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaTrabCursos) == false)
                        //{
                        //    ElTope.RutaTrabCursos = this.MNom.CryptoAige("D", ElTope.RutaTrabCursos);
                        //}
                        ElTope.RutaTrabPoryectos = Convert.ToString(reader["trabproyectos_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaTrabPoryectos) == false)
                        //{
                        //    ElTope.RutaTrabPoryectos = this.MNom.CryptoAige("D", ElTope.RutaTrabPoryectos);
                        //}
                        ElTope.RutaTrabIncidencias = Convert.ToString(reader["trabincidencias_carpeta"]);
                        //if (string.IsNullOrEmpty(ElTope.RutaTrabIncidencias) == false)
                        //{
                        //    ElTope.RutaTrabIncidencias = this.MNom.CryptoAige("D", ElTope.RutaTrabIncidencias);
                        //}
                        ElTope.RutaSaveCarpeta = Convert.ToString(reader["save_carpeta"]);

                        ElTope.RutaGruposCarpeta = Convert.ToString(reader["grupos_carpeta"]);

                        ElTope.RutaPlantillaCarpeta = Convert.ToString(reader["plantilla_carpeta"]);

                        ElTope.RutaEmpresaCarpeta = Convert.ToString(reader["empresa_carpeta"]);

                        ElTope.RutaVacantesCarpeta = Convert.ToString(reader["vacantes_carpeta"]);

                        ElTope.RutaTablonCarpeta = Convert.ToString(reader["tablon_carpeta"]);

                        ElTope.RutaCorreccion = Convert.ToString(reader["correccion_carpeta"]);

                        ElTope.RutaFabricadoPedidoCompra = Convert.ToString(reader["fabricadopc_carpeta"]);

                        ElTope.RutaFabricadoOrdenFabrica = Convert.ToString(reader["fabricadoof_carpeta"]);

                        ElTope.RutaFabricadoArticulo = Convert.ToString(reader["fabricadoart_carpeta"]);

                        ElTope.RutaFabricadoAlbaran = Convert.ToString(reader["fabricadoalb_carpeta"]);

                        ElTope.RutaFabricadoLogoCliente = Convert.ToString(reader["fabricadoloc_carpeta"]);

                        ElTope.Favicon = Convert.ToString(reader["favicon"]);

                        ElTope.ReportImagen = Convert.ToString(reader["reportimagen"]);

                        ElTope.CorreoServidor = Convert.ToString(reader["correo_servidor"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoServidor) == false)
                        {
                            ElTope.CorreoServidor = this.MNom.CryptoAige("D", ElTope.CorreoServidor);
                        }
                        ElTope.CorreoPuerto = Convert.ToString(reader["correo_puerto"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoPuerto) == false)
                        {
                            ElTope.CorreoPuerto = this.MNom.CryptoAige("D", ElTope.CorreoPuerto);
                        }
                        ElTope.CorreoSsl = Convert.ToString(reader["correo_ssl"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoSsl) == false)
                        {
                            ElTope.CorreoSsl = this.MNom.CryptoAige("D", ElTope.CorreoSsl);
                        }
                        ElTope.CorreoAutenti = Convert.ToString(reader["correo_autenti"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoAutenti) == false)
                        {
                            ElTope.CorreoAutenti = this.MNom.CryptoAige("D", ElTope.CorreoAutenti);
                        }
                        ElTope.CorreoUsuario = Convert.ToString(reader["correo_usuario"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoUsuario) == false)
                        {
                            ElTope.CorreoUsuario = this.MNom.CryptoAige("D", ElTope.CorreoUsuario);
                        }
                        ElTope.CorreoContrasena = Convert.ToString(reader["correo_contrasena"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoContrasena) == false)
                        {
                            ElTope.CorreoContrasena = this.MNom.CryptoAige("D", ElTope.CorreoContrasena);
                        }
                        ElTope.CorreoRemite = Convert.ToString(reader["correo_remite"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoRemite) == false)
                        {
                            ElTope.CorreoRemite = this.MNom.CryptoAige("D", ElTope.CorreoRemite);
                        }
                        ElTope.CorreoDebug = Convert.ToString(reader["correo_debug"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoDebug) == false)
                        {
                            ElTope.CorreoDebug = this.MNom.CryptoAige("D", ElTope.CorreoDebug);
                        }
                        ElTope.CorreoDptoPers1 = Convert.ToString(reader["correo_dptopers1"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoDptoPers1) == false)
                        {
                            ElTope.CorreoDptoPers1 = this.MNom.CryptoAige("D", ElTope.CorreoDptoPers1);
                        }
                        ElTope.CorreoDptoPers2 = Convert.ToString(reader["correo_dptopers2"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoDptoPers2) == false)
                        {
                            ElTope.CorreoDptoPers2 = this.MNom.CryptoAige("D", ElTope.CorreoDptoPers2);
                        }
                        ElTope.CorreoAvisos = Convert.ToString(reader["correo_avisos"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoAvisos) == false)
                        {
                            ElTope.CorreoAvisos = this.MNom.CryptoAige("D", ElTope.CorreoAvisos);
                        }
                        ElTope.CorreoLinkAcceso = Convert.ToString(reader["correo_linkacceso"]);
                        if (string.IsNullOrEmpty(ElTope.CorreoLinkAcceso) == false)
                        {
                            ElTope.CorreoLinkAcceso = this.MNom.CryptoAige("D", ElTope.CorreoLinkAcceso);
                        }
                        ElTope.Clientid = Convert.ToString(reader["Clientid"]);
                        if (string.IsNullOrEmpty(ElTope.Clientid) == false)
                        {
                            ElTope.Clientid = this.MNom.CryptoAige("D", ElTope.Clientid);
                        }
                        ElTope.Projectid = Convert.ToString(reader["Projectid"]);
                        if (string.IsNullOrEmpty(ElTope.Projectid) == false)
                        {
                            ElTope.Projectid = this.MNom.CryptoAige("D", ElTope.Projectid);
                        }
                        ElTope.Clientsecret = Convert.ToString(reader["Clientsecret"]);
                        if (string.IsNullOrEmpty(ElTope.Clientsecret) == false)
                        {
                            ElTope.Clientsecret = this.MNom.CryptoAige("D", ElTope.Clientsecret);
                        }
                        ElTope.OAuth2Carpeta = Convert.ToString(reader["OAuth2carpeta"]);

                        ElTope.IdiomaBase = Convert.ToInt32(reader["idiomabase_id"]);
                        ElTope.IdiomaLink1 = Convert.ToInt32(reader["idiomalink1_id"]);
                        ElTope.IdiomaLink2 = Convert.ToInt32(reader["idiomalink2_id"]);
                        ElTope.IdiomaLink3 = Convert.ToInt32(reader["idiomalink3_id"]);

                        ElTope.MostrarNot = Convert.ToString(reader["mostrarNot"]);
                        ElTope.MostrarBan = Convert.ToString(reader["mostrarbanco"]);
                        ElTope.PasswSegura = Convert.ToString(reader["passwSegura"]);
                        ElTope.PasswCambioInicial = Convert.ToString(reader["passwCambioInicial"]);
                        ElTope.PasswCaracteresEspeciales = Convert.ToString(reader["passwDebeTenerCEspeciales"]);
                        ElTope.PasswNumeros = Convert.ToString(reader["passwDebeTenerNumeros"]);
                        ElTope.PasswMayusculas = Convert.ToString(reader["passwDebeTenerMayuscula"]);
                        ElTope.PasswMinusculas = Convert.ToString(reader["passwDebeTenerMinuscula"]);
                        ElTope.PasswMayYMin = Convert.ToString(reader["passwDebeTenerMayMin"]);
                        ElTope.PasswLongitudMinima = Convert.ToInt32(reader["passwDebeTenerLongMinima"]);
                        ElTope.PasswLongitudMaxima = Convert.ToInt32(reader["passwDebeTenerLongMaxima"]);

                        ElTope.EmpresaEstad = Convert.ToInt32(reader["empresaestad_id"]);
                        ElTope.CentroEstad = Convert.ToInt32(reader["centroestad_id"]);
                        ElTope.GrupoEstad = Convert.ToInt32(reader["grupoestad_id"]);
                        ElTope.CodigoNomina = Convert.ToInt32(reader["codigoInstNomina"]);
                        ElTope.DigitosTrab = Convert.ToInt32(reader["digitosTrabajador"]);
                        ElTope.DigitosEmpr = Convert.ToInt32(reader["digitosEmpresa"]);

                        ElTope.NombreGrupo1 = Convert.ToString(reader["NombreGrupo1"]);
                        ElTope.NombreGrupo2 = Convert.ToString(reader["NombreGrupo2"]);
                        ElTope.NombreGrupo3 = Convert.ToString(reader["NombreGrupo3"]);
                        ElTope.NombreGrupo4 = Convert.ToString(reader["NombreGrupo4"]);
                        if (ElTope.IdInstalacion == 105)
                        {
                            ElTope.NombreInicioCurso = "Ini inscripción";
                            ElTope.NombreFinCurso = "Fin inscripción";
                        }
                        else
                        {
                            ElTope.NombreInicioCurso = "Inicio";
                            ElTope.NombreFinCurso = "Fin";
                        }
                        ElTope.colorB01 = Convert.ToString(reader["colorB01"]);
                        ElTope.colorB02 = Convert.ToString(reader["colorB02"]);

                        _s = Convert.ToString(reader["fechaactuvers"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FechaActuversStr = ""; } else { ElTope.FechaActuvers = Convert.ToDateTime(_s); ElTope.FechaActuversStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        ElTope.RutaTrabTitulos = Convert.ToString(reader["titulos_carpeta"]);
                        ElTope.SmsTfno = Convert.ToString(reader["smstfno"]);
                        ElTope.SmsTfnoDebug = Convert.ToString(reader["smstfnodebug"]);
                        ElTope.SmsSid = Convert.ToString(reader["smssid"]);
                        ElTope.SmsToken = Convert.ToString(reader["smstoken"]);
                        ElTope.MuestraDeta = Convert.ToString(reader["muestradeta"]);
                        ElTope.UsuFoto = Convert.ToString(reader["usufoto"]);
                        ElTope.UsuDocs = Convert.ToString(reader["usudocs"]);
                        ElTope.NuevaNo = Convert.ToString(reader["nuevano"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<Instalaciones> ListaInstalacionesListar(ManagerNomina _mn)
        {
            List<Instalaciones> LosTopes = new List<Instalaciones>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_instalaciones.id,a_instalaciones.descripcion,a_instalaciones.MostrarNot " +
                      "from a_instalaciones " +
                      "order by a_instalaciones.descripcion";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Instalaciones ElTope = new Instalaciones();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Descripcion = Convert.ToString(reader["descripcion"]);
                        ElTope.MostrarNot = Convert.ToString(reader["MostrarNot"]);

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public int ComprobarRegistro(ManagerNomina _mn, int instalacion_id, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite descripcion

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where id_instalacion = '" + instalacion_id + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where id <> " + Identificador + " and id_instalacion = '" + instalacion_id + "'";
            }

            List<Instalaciones> LosTopes = new List<Instalaciones>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_instalaciones.id, a_instalaciones.id_instalacion " +
                      "from a_instalaciones " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1;

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        // Usa la conexion del web.config
        // Solo se le llama despues de haber metido usuario y contraseña
        public Instalaciones GetDatosInstalacionDesdeLogin(ManagerNomina _mn, int IdInstalacion, string Conexion)
        {
            try
            {
                Instalaciones _esta = this.ListaInstalaciones(_mn, " where a_instalaciones.id_instalacion = '" + IdInstalacion + "'", Conexion)[0];
                return _esta;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public string CopiarBD(ManagerNomina _mn)
        {
            string _comando = "";
            DateTime DT = DateTime.Now;
            string strDate = DT.Year.ToString("0000") + DT.Month.ToString("00") + DT.Day.ToString("00") + "_" +
                             DT.Hour.ToString("00") + DT.Minute.ToString("00") + DT.Second.ToString("00");

            string copiaBDNombre = _mn.login_datos.instalacion_datos.Nombrebd + "_" + strDate;

            _comando = "BACKUP DATABASE " + _mn.login_datos.instalacion_datos.Nombrebd + " " +
                            "TO DISK = '" + _mn.login_datos.instalacion_datos.CopiabdCarpeta + "\\" + copiaBDNombre + ".bak" +
                            "' WITH INIT";

            SqlConnection Conexion = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(_comando, Conexion);
            EstaInst.CommandTimeout = 150000000;
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            new Documentos().MoverDocumentoASaveTmp(_mn, _mn.login_datos.instalacion_datos.CopiabdCarpeta + "\\" + copiaBDNombre + ".bak", copiaBDNombre + ".bak");

            string rutaTMP = _mn.login_datos.instalacion_datos.RutaSaveCarpeta + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + _mn.login_datos.Identificador;
            string copiaTMP = rutaTMP + "\\" + copiaBDNombre;

            Comprimir(rutaTMP, copiaTMP);
            File.Delete(copiaTMP + ".bak");
            string zip = _mn.login_datos.instalacion_datos.IdInstalacion + "/" + _mn.login_datos.Identificador + "/" + copiaBDNombre + ".zip";
            return zip;
        }

        public void Comprimir(string carpeta, string fichero)
        {
            using (Package Zip = Package.Open(fichero + ".zip",
                                              FileMode.Create))
            {
                string ficherobak = fichero + ".bak";
                string F1 = ficherobak.Replace(' ', '_'); //ZipPackage can't handle spaces in filenames.
                Uri URI = new Uri(F1.Substring(carpeta.Length), UriKind.Relative);
                PackagePart ZipPart = Zip.CreatePart(PackUriHelper.CreatePartUri(URI),
                                                     MediaTypeNames.Application.Zip,
                                                     CompressionOption.Maximum);
                byte[] B = File.ReadAllBytes(ficherobak);
                ZipPart.GetStream().Write(B, 0, B.Length);
            }
        }

        public void ComprimirCarpeta(string carpeta)
        {
            string fichero = carpeta + @"\marcajesysaldos";
            try
            {
                using (Package zip = Package.Open(fichero + ".zip", FileMode.Create))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(carpeta);
                    FileInfo[] files = directoryInfo.GetFiles("*.pdf");

                    foreach (FileInfo file in files)
                    {
                        string fileName = file.FullName;
                        string fileNameInZip = fileName.Substring(carpeta.Length).Replace(' ', '_'); // Eliminar el nombre de la carpeta y reemplazar espacios
                        //string fileNameInZip = fileName.Substring(carpeta.Length + 1).Replace(' ', '_'); // Eliminar el nombre de la carpeta y reemplazar espacios

                        Uri uri = new Uri(fileNameInZip, UriKind.Relative);
                        PackagePart zipPart = zip.CreatePart(PackUriHelper.CreatePartUri(uri), System.Net.Mime.MediaTypeNames.Application.Zip, CompressionOption.Maximum);

                        byte[] bytes = File.ReadAllBytes(fileName);
                        zipPart.GetStream().Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }


        public List<string[]> Get_DistintasBDCopiadas(ManagerNomina _mn)
        {
            List<string[]> _rdo = new List<string[]>();

            DirectoryInfo ElDirectorio = new DirectoryInfo(_mn.login_datos.instalacion_datos.CopiabdCarpeta);
            if (ElDirectorio.Exists == true)
            {
                foreach (FileInfo ElAdjunto in ElDirectorio.GetFiles())
                {
                    if (ElAdjunto.Extension == ".bak")
                    {
                        _rdo.Add(new string[] { ElAdjunto.Name, ElAdjunto.FullName });
                    }
                }
            }
            return _rdo.OrderByDescending(x => x[0]).ToList();
        }


        public string RestaurarBD(ManagerNomina _mn, string Fichero)
        {
            string _respuesta = "1";

            Fichero = Uri.UnescapeDataString(Fichero);

            using (SqlConnection con = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion))
            {
                con.Open();
                try
                {
                    string UseMaster = "USE master";
                    SqlCommand UseMasterCommand = new SqlCommand(UseMaster, con);
                    UseMasterCommand.ExecuteNonQuery();

                    string Alter1 = @"ALTER DATABASE [" + _mn.login_datos.instalacion_datos.Nombrebd + "] SET Single_User WITH Rollback Immediate";
                    SqlCommand Alter1Cmd = new SqlCommand(Alter1, con);
                    Alter1Cmd.ExecuteNonQuery();

                    string Restore = @"RESTORE DATABASE [" + _mn.login_datos.instalacion_datos.Nombrebd + "] FROM DISK = N'" + Fichero + @"' WITH  RECOVERY, FILE = 1,  NOUNLOAD,  STATS = 10";
                    SqlCommand RestoreCmd = new SqlCommand(Restore, con);
                    RestoreCmd.CommandTimeout = 150000000;
                    RestoreCmd.ExecuteNonQuery();

                    string Alter2 = @"ALTER DATABASE [" + _mn.login_datos.instalacion_datos.Nombrebd + "] SET Multi_User";
                    SqlCommand Alter2Cmd = new SqlCommand(Alter2, con);
                    Alter2Cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    _respuesta = ex.ToString();
                }
            }

            return _respuesta;
        }


        public Instalaciones()
        {

        }
    }
}