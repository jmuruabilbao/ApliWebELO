using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.IO;

namespace NominaWeb
{
    public class TrabDiv1Nombre
    {
        public int TrabId { get; set; }
        public int Div1Id { get; set; }
        public int Empresa { get; set; }
        public string CodEmpresa { get; set; }
        public string Codigo { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Nombre { get; set; }
        public string NombreTrab { get; set; }
        public string CodigoyApellidosyNombre { get; set; }
        public string EmpresaCodigoyApellidosyNombre { get; set; }
    }

    public class DatosNomina
    {
        public int TrabId { get; set; }
        public string CodEmpresa { get; set; }
        public string CodTrabajador { get; set; }
        public string NombreTrabajador { get; set; }
        public string ContratoCodigo { get; set; }
        public string ContratoDescripcion { get; set; }
        public DateTime FecAlta { get; set; }
        public string FecAltaStr { get; set; }
        public DateTime FecBaja { get; set; }
        public string FecBajaStr { get; set; }
        public DateTime FecFinContrato { get; set; }
        public string FecFinContratoStr { get; set; }
        public string CodSocioLagunAro { get; set; }
    }

    public class DatosEdades
    {
        public int TrabId { get; set; }
        public TrabajadoresAdmin Trabajador { get; set; }
        public string ApellidosNombre { get; set; }
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string FechaNacimientoStr { get; set; }
        public string Sexo { get; set; }
        public int Edad { get; set; }
        public int Div1_id { get; set; }
        public int Cale_id { get; set; }
    }

    public class TrabajadoresAdmin
    {
        #region get/set
        public int Id { get; set; }
        public int Empresa { get; set; }
        public string Codigo { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Nombre { get; set; }
        public string ApellidosYNombre { get; set; }
        public string ApellidosYNombreAbreviado { get; set; }
        public string CodigoyApellidosyNombre { get; set; }
        public string EmpresaCodigoyApellidosyNombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string FechaNacimientoStr { get; set; }
        public string Sexo { get; set; }
        public string TipoDni { get; set; }
        public string Dni { get; set; }
        public int ClaveDomicilio { get; set; }
        public string Domicilio { get; set; }
        public string Numero { get; set; }
        public string Piso { get; set; }
        public string Letra { get; set; }
        public string Mano { get; set; }
        public string DomicilioCompleto { get; set; }
        public string CPostal { get; set; }
        public int Poblacion { get; set; }
        public int Provincia { get; set; }
        public int Pais { get; set; }
        public string Telefono1 { get; set; }
        public string Telefono2 { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }
        public int PuestoId { get; set; }
        public string PuestoNombre { get; set; }
        public int Div1Id { get; set; }
        public int Div2Id { get; set; }
        public int Div3Id { get; set; }
        public int Div4Id { get; set; }
        public int GrupoMandoId { get; set; }
        public string Email2 { get; set; }
        public string Div1Nombre { get; set; }
        public string Div2Nombre { get; set; }
        public string Div3Nombre { get; set; }
        public string Div4Nombre { get; set; }
        public DateTime FechaInicioCurso { get; set; }
        public string FechaInicioCursoStr { get; set; }
        public int Instalacion { get; set; }
        public int InstalacionEmp { get; set; }
        public int InstalacionCent { get; set; }
        public int InstalacionGrup { get; set; }
        public string CodEmpresa { get; set; }
        public string RazonSocial { get; set; }
        public string CCprov { get; set; }
        public string CCCuenta { get; set; }
        public string CCdigi { get; set; }
        public string EstCivil { get; set; }
        public int HijosHac { get; set; }
        public decimal TpRetencion { get; set; }
        public string ActivarGeolocalizacion { get; set; }
        public string TratPortal { get; set; }
        public string EsUsuarioDirector { get; set; }
        public string BuscarEnNominaComo { get; set; }
        public string EsUsuarioGestor { get; set; }
        public string EsDirectorDeUnaSolaEmpresa { get; set; }
        public string EsResponsableSorteos { get; set; }
        public int CalendarioId { get; set; }
        public string Provcod { get; set; }
        public string Provnom { get; set; }
        public string Locacod { get; set; }
        public string Locanom { get; set; }
        public string Callecod { get; set; }
        public string Tarjeta1CP { get; set; }
        public string Tarjeta2CP { get; set; }
        public int ExternoPuestoId { get; set; }
        public string ExternoPuestoCodi { get; set; }
        public string ExternoPuestoDesc { get; set; }
        public int ExternoTipo { get; set; }
        public DateTime ExternoFechaDesde { get; set; }
        public string ExternoFechaDesdeStr { get; set; }
        public DateTime ExternoFechaHasta { get; set; }
        public string ExternoFechaHastaStr { get; set; }
        public DateTime ExternoFechaBaja { get; set; }
        public string ExternoFechaBajaStr { get; set; }
        public decimal ExternoCosteHora { get; set; }
        public int IdiomaId { get; set; }
        public string Telfempr { get; set; }
        public string Telfemer { get; set; }
        public string Carnet { get; set; }
        public string Pasapo { get; set; }
        public DateTime FechaCarnet { get; set; }
        public string FechaCarnetStr { get; set; }
        public DateTime FechaPasapo { get; set; }
        public string FechaPasapoStr { get; set; }
        public string Comoper { get; set; }
        public string Externo { get; set; }
        #endregion

        private string comandoselect =
                             "select c_trabajadores.id,c_trabajadores.empresa_id,c_trabajadores.codigo, " +
                             "isnull(c_trabajadores.apellido1,'') apellido1,isnull(c_trabajadores.apellido2,'') apellido2,isnull(c_trabajadores.nombre,'') nombre, " +
                             "c_trabajadores.fechanaci,c_trabajadores.sexo,isnull(c_trabajadores.identificacion_id,0) identificacion_id,c_trabajadores.dni,isnull(c_trabajadores.clavedomi_id,0) clavedomi_id, " +
                             "c_trabajadores.domicilio,c_trabajadores.numero,c_trabajadores.letra, " +
                             "c_trabajadores.piso,c_trabajadores.mano,c_trabajadores.cpostal, " +
                             "c_trabajadores.poblacion_id,c_trabajadores.provincia_id,c_trabajadores.pais_id, " +
                             "c_trabajadores.telf1,c_trabajadores.telf2,c_trabajadores.email,isnull(c_trabajadores.imagen,'no_image.png') imagen, " +
                             "isnull(c_trabajadores.div1_id,1) div1_id, isnull(c_trabajadores.div2_id,1) div2_id," +
                             "isnull(c_trabajadores.div3_id,1) div3_id, isnull(c_trabajadores.div4_id,1) div4_id, " +
                             "c_trabajadores.email2,isnull(c_trabajadores.unli_id,0) unli_id, " +
                             "isnull(c_trabajadores.ccprov,'') ccprov,isnull(c_trabajadores.cccuenta,'') cccuenta,isnull(c_trabajadores.ccdigi,'') ccdigi," +
                             "isnull(c_trabajadores.estcivil,'') estcivil,isnull(c_trabajadores.hijoshac,0) hijoshac,isnull(c_trabajadores.tpretencion,0) tpretencion, c_trabajadores.tratportal," +
                             "isnull(c_trabajadores.director,'N') director," +
                             "c_trabajadores.instalacion_id,c_trabajadores.instalacionemp_id,c_trabajadores.instalacioncent_id,c_trabajadores.instalaciongrup_id, " +
                             "c_empresas.empresa, c_empresas.razonsocial, " +
                             "isnull(c_provincia.codigo,0) provcod ,isnull(c_provincia.nombre,'') provnom, " +
                             "isnull(c_localidades.codigo,0) locacod ,isnull(c_localidades.nombre,'') locanom, " +
                             "isnull(c_trabajadores.expt_id,1) expt_id, isnull(c_trabajadores.exti,0) exti, isnull(c_trabajadores.exco,0) exco," +
                             "c_trabajadores.exfd, c_trabajadores.exfh, c_trabajadores.exfb,  " +
                             "isnull(c_trabajadores.telfempr,'') telfempr,isnull(c_trabajadores.telfemer,'') telfemer,isnull(c_trabajadores.carnet,'N') carnet,isnull(c_trabajadores.pasapo,'N') pasapo,isnull(c_trabajadores.comoper,'N') comoper, " +
                             "c_trabajadores.fechacarnet,c_trabajadores.fechapasapo,isnull(c_trabajadores.comoper,'N') comoper, " +
                             "isnull(cgr8.codigo,'') excodpuesto, isnull(cgr8.nombre,'') exdescpuesto," +
                             "isnull(c_calles.codcalle,'') callecod, isnull(a_logines.idioma_id,3) idioma_id, isnull(a_logines.externo,'') externo " +
                             ",XXXXXX" + // se sustituira por "p_trabajadores.ficharmovilgeo " con su inner join  si es que la instalacion tiene cp
                             "from c_trabajadores " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "left join c_provincia on c_provincia.id = c_trabajadores.provincia_id " +
                             "left join c_localidades on c_localidades.id = c_trabajadores.poblacion_id " +
                             "left join c_calles on c_calles.id = c_trabajadores.clavedomi_id " +
                             "left join t_maestropuestos CGR8 on CGR8.id = c_trabajadores.expt_id " +
                             "left join a_logines on a_logines.trab_id = c_trabajadores.id ";


        public void ActualizarMaestroTrabajadoresAdmin(ManagerNomina _mn, TrabajadoresAdmin R, string Tipo)
        {
            if (R.Imagen == null) { R.Imagen = ""; }
            if (R.Email2 == null) { R.Email2 = ""; }
            if (R.CCprov == null) { R.CCprov = ""; }
            if (R.CCCuenta == null) { R.CCCuenta = ""; }
            if (R.CCdigi == null) { R.CCdigi = ""; }
            if (R.EstCivil == null) { R.EstCivil = ""; }

            string sql1 = "";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);

            switch (Tipo)
            {
                case "CRE":
                    {
                        sql1 = "INSERT INTO c_trabajadores " +
                               "(empresa_id,codigo,apellido1,apellido2,nombre,fechanaci,sexo,identificacion_id,dni, " +
                               "clavedomi_id,domicilio,numero,letra,piso,mano,cpostal,poblacion_id," +
                               "provincia_id,pais_id,telf1,telf2,email,imagen,instalacion_id," +
                               "div1_id,div2_id,div3_id,div4_id,email2," +
                               "expt_id, exti , exfd , exfh , exfb, exco, " +
                               "ccprov,cccuenta,ccdigi,estcivil,hijoshac,tpretencion,tratportal,director," +
                               "telfempr,telfemer,carnet,pasapo,fechacarnet,fechapasapo,comoper," +
                               "instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                               "values " +
                               "(@empresa_id,@codigo,@apellido1,@apellido2,@nombre,@fechanaci,@sexo,@identificacion_id,@dni, " +
                               "@clavedomi_id,@domicilio,@numero,@letra,@piso,@mano,@cpostal,@poblacion_id," +
                               "@provincia_id,@pais_id,@telf1,@telf2,@email,@imagen,@instalacion_id," +
                               "@div1_id,@div2_id,@div3_id,@div4_id,@email2," +
                               "@expt_id, @exti , @exfd , @exfh , @exfb, @exco, " +
                               "@ccprov,@cccuenta,@ccdigi,@estcivil,@hijoshac,@tpretencion,@tratportal,@director," +
                               "@telfempr,@telfemer,@carnet,@pasapo,@fechacarnet,@fechapasapo,@comoper," +
                               "@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id)";
                        break;
                    }
                case "MOD":
                    {
                        //string pp = "";
                        //StringBuilder sRb = new StringBuilder("UPDATE c_trabajadores ");
                        //sRb.Append("edtgeth");
                        //pp = sRb.ToString();
                        sql1 = "UPDATE c_trabajadores " +
                               "set empresa_id         = @empresa_id, " +
                                   "codigo             = @codigo, " +
                                   "apellido1          = @apellido1, " +
                                   "apellido2          = @apellido2, " +
                                   "nombre             = @nombre, " +
                                   "fechanaci          = @fechanaci, " +
                                   "sexo               = @sexo, " +
                                   "identificacion_id  = @identificacion_id, " +
                                   "dni                = @dni, " +
                                   "Clavedomi_id       = @clavedomi_id, " +
                                   "domicilio          = @domicilio, " +
                                   "numero             = @numero, " +
                                   "letra              = @letra, " +
                                   "piso               = @piso, " +
                                   "mano               = @mano, " +
                                   "cpostal            = @cpostal, " +
                                   "poblacion_id       = @poblacion_id, " +
                                   "provincia_id       = @provincia_id, " +
                                   "pais_id            = @pais_id, " +
                                   "telf1              = @telf1, " +
                                   "telf2              = @telf2, " +
                                   "email              = @email, " +
                                   "imagen             = @imagen, " +
                                   "div1_id            = @div1_id, " +
                                   "div2_id            = @div2_id, " +
                                   "div3_id            = @div3_id, " +
                                   "div4_id            = @div4_id, " +
                                   "email2             = @email2, " +
                                   "ccprov             = @ccprov, " +
                                   "cccuenta           = @cccuenta, " +
                                   "ccdigi             = @ccdigi, " +
                                   "estcivil           = @estcivil, " +
                                   "hijoshac           = @hijoshac, " +
                                   "tpretencion        = @tpretencion, " +
                                   "tratportal         = @tratportal, " +
                                   "director           = @director, " +
                                   "expt_id            = @expt_id, " +
                                   "exti               = @exti, " +
                                   "exfd               = @exfd, " +
                                   "exfh               = @exfh, " +
                                   "exfb               = @exfb, " +
                                   "exco               = @exco, " +
                                   "telfempr           = @telfempr, " +
                                   "telfemer           = @telfemer, " +
                                   "carnet             = @carnet, " +
                                   "pasapo             = @pasapo, " +
                                   "fechacarnet        = @fechacarnet, " +
                                   "fechapasapo        = @fechapasapo, " +
                                   "comoper            = @comoper, " +
                                   "instalacion_id     = @instalacion_id, " +
                                   "instalacionemp_id  = @instalacionemp_id, " +
                                   "instalacioncent_id = @instalacioncent_id, " +
                                   "instalaciongrup_id = @instalaciongrup_id " +
                               "WHERE id = @id and " +
                                     "instalacion_id = @instalacion_id";
                        break;
                    }
            }

            SqlCommand cmd1 = new SqlCommand(sql1, Conexion);

            cmd1.Parameters.Add("@id                   ", SqlDbType.Int);
            cmd1.Parameters.Add("@empresa_id           ", SqlDbType.Int);
            cmd1.Parameters.Add("@codigo               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@apellido1            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@apellido2            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@nombre               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@fechanaci            ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@sexo                 ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@identificacion_id    ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@dni                  ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@clavedomi_id         ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@domicilio            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@numero               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@letra                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@piso                 ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@mano                 ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@cpostal              ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@poblacion_id         ", SqlDbType.Int);
            cmd1.Parameters.Add("@provincia_id         ", SqlDbType.Int);
            cmd1.Parameters.Add("@pais_id              ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@telf1                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@telf2                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@email                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@imagen               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@div1_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div2_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div3_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div4_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@email2               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@ccprov               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@cccuenta             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@ccdigi               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@estcivil             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@hijoshac             ", SqlDbType.Int);
            cmd1.Parameters.Add("@tpretencion          ", SqlDbType.Decimal);
            cmd1.Parameters.Add("@tratportal           ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@director             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);
            cmd1.Parameters.Add("@empresa              ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@razonsocial          ", SqlDbType.VarChar);

            cmd1.Parameters.Add("@expt_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@exti                 ", SqlDbType.Int);
            cmd1.Parameters.Add("@exfd                 ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@exfh                 ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@exfb                 ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@exco                 ", SqlDbType.Decimal);

            cmd1.Parameters.Add("@telfempr             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@telfemer             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@carnet               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@pasapo               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@fechacarnet          ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@fechapasapo          ", SqlDbType.DateTime);
            cmd1.Parameters.Add("@comoper              ", SqlDbType.VarChar);

            cmd1.Parameters["@id                   "].Value = R.Id;
            cmd1.Parameters["@empresa_id           "].Value = R.Empresa;
            cmd1.Parameters["@codigo               "].Value = R.Codigo;
            cmd1.Parameters["@apellido1            "].Value = R.Apellido1;
            cmd1.Parameters["@apellido2            "].Value = R.Apellido2;
            cmd1.Parameters["@nombre               "].Value = R.Nombre;
            cmd1.Parameters["@fechanaci            "].Value = R.FechaNacimientoStr;
            cmd1.Parameters["@sexo                 "].Value = R.Sexo;
            cmd1.Parameters["@identificacion_id    "].Value = R.TipoDni;
            cmd1.Parameters["@dni                  "].Value = R.Dni;
            cmd1.Parameters["@clavedomi_id         "].Value = R.ClaveDomicilio;
            cmd1.Parameters["@domicilio            "].Value = R.Domicilio;
            cmd1.Parameters["@numero               "].Value = R.Numero;
            cmd1.Parameters["@letra                "].Value = R.Letra;
            cmd1.Parameters["@piso                 "].Value = R.Piso;
            cmd1.Parameters["@mano                 "].Value = R.Mano;
            cmd1.Parameters["@cpostal              "].Value = R.CPostal;
            cmd1.Parameters["@poblacion_id         "].Value = R.Poblacion;
            cmd1.Parameters["@provincia_id         "].Value = R.Provincia;
            cmd1.Parameters["@pais_id              "].Value = R.Pais;
            cmd1.Parameters["@telf1                "].Value = R.Telefono1;
            cmd1.Parameters["@telf2                "].Value = R.Telefono2;
            cmd1.Parameters["@email                "].Value = R.Email;
            cmd1.Parameters["@imagen               "].Value = R.Imagen;
            cmd1.Parameters["@div1_id              "].Value = R.Div1Id;
            cmd1.Parameters["@div2_id              "].Value = R.Div2Id;
            cmd1.Parameters["@div3_id              "].Value = R.Div3Id;
            cmd1.Parameters["@div4_id              "].Value = R.Div4Id;
            cmd1.Parameters["@email2               "].Value = R.Email2;
            cmd1.Parameters["@ccprov               "].Value = R.CCprov;
            cmd1.Parameters["@cccuenta             "].Value = R.CCCuenta;
            cmd1.Parameters["@ccdigi               "].Value = R.CCdigi;
            cmd1.Parameters["@estcivil             "].Value = R.EstCivil;
            cmd1.Parameters["@hijoshac             "].Value = R.HijosHac;
            cmd1.Parameters["@tpretencion          "].Value = R.TpRetencion;
            cmd1.Parameters["@tratportal           "].Value = R.TratPortal;
            cmd1.Parameters["@director             "].Value = R.EsUsuarioDirector;
            cmd1.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
            cmd1.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
            cmd1.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
            cmd1.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;
            cmd1.Parameters["@empresa              "].Value = R.CodEmpresa;
            cmd1.Parameters["@razonsocial          "].Value = R.RazonSocial;

            cmd1.Parameters["@expt_id              "].Value = R.ExternoPuestoId;
            cmd1.Parameters["@exti                 "].Value = R.ExternoTipo;
            cmd1.Parameters["@exfd                 "].Value = R.ExternoFechaDesdeStr;
            cmd1.Parameters["@exfh                 "].Value = R.ExternoFechaHastaStr;
            cmd1.Parameters["@exfb                 "].Value = R.ExternoFechaBajaStr;
            cmd1.Parameters["@exco                 "].Value = R.ExternoCosteHora;

            cmd1.Parameters["@telfempr             "].Value = R.Telfempr;
            cmd1.Parameters["@telfemer             "].Value = R.Telfemer;
            cmd1.Parameters["@carnet               "].Value = R.Carnet;
            cmd1.Parameters["@pasapo               "].Value = R.Pasapo;
            cmd1.Parameters["@fechacarnet          "].Value = R.FechaCarnetStr;
            cmd1.Parameters["@fechapasapo          "].Value = R.FechaPasapoStr;
            cmd1.Parameters["@comoperr             "].Value = R.Comoper;

            Conexion.Open();
            cmd1.ExecuteNonQuery();
            Conexion.Close();
        }

        public string BorrarMaestroTrabajadoresAdmin(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_trabajadores", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_trabajadores " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return "";
        }

        public TrabajadoresAdmin Get_TrabajadorAdmin(ManagerNomina _mn, Instalaciones esta_instalacion, int Identificador)
        {
            List<Grupos> _estasd = new Grupos().ListaGrupos(_mn, esta_instalacion, null);

            string _inercp = "";
            //if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            //{
            _inercp = " left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id ";
            comandoselect = comandoselect.Replace(",XXXXXX",
                                                  " ,isnull(p_trabajadores.ficharmovilgeo,'') ficharmovilgeo, isnull(p_trabajadores.cale_id,-1) cale_id ");
            //}
            //else
            //{
            //    _inercp = "";
            //    comandoselect = comandoselect.Replace(",XXXXXX", "  ");
            //}

            string Conecta = esta_instalacion.Conexion;
            string Comando = comandoselect + " " + _inercp + " " +
                             "where c_trabajadores.id = '" + Identificador + "' " +
                             "and c_trabajadores.instalacion_id = '" + esta_instalacion.IdInstalacion + "' ";

            TrabajadoresAdmin R = new TrabajadoresAdmin();

            int _puestoid = -1; string _puestonombre = "";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        R = this.MoverReaderAClase(_mn, reader);
                        R.PuestoId = _puestoid;
                        R.PuestoNombre = _puestonombre;
                        R.Div1Nombre = _estasd.Find(x => x.Identificador == R.Div1Id).Nombre;
                        R.Div2Nombre = _estasd.Find(x => x.Identificador == R.Div2Id).Nombre;
                        R.Div3Nombre = _estasd.Find(x => x.Identificador == R.Div3Id).Nombre;
                        R.Div4Nombre = _estasd.Find(x => x.Identificador == R.Div4Id).Nombre;
                    }

                    reader.Close();
                }
                else { R.Comoper = "N"; }
                connection.Close();
            }

            return R;
        }

        public int ComprobarNombre(ManagerNomina _mn, string Nombre, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }
            else
            {
                // Modificacion
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and id <> " + Identificador + " and nombre COLLATE Modern_Spanish_CI_AI = '" + Nombre + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select a_empleados.nombre " +
                      "from a_empleados " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string _Nombre = Convert.ToString(reader["nombre"]);

                        ManagerNomina _miNomina = new ManagerNomina();
                        DatosError = _miNomina.ComprobarSignos(Nombre, _Nombre);

                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;
        }

        public TrabajadoresAdmin MoverReaderAClase(ManagerNomina _mn, SqlDataReader reader)
        {
            string _s = "";

            TrabajadoresAdmin R = new TrabajadoresAdmin();

            R.Id = Convert.ToInt32(reader["id"]);
            R.Empresa = Convert.ToInt32(reader["empresa_id"]);
            R.CodEmpresa = Convert.ToString(reader["empresa"]);
            R.Codigo = Convert.ToString(reader["codigo"]);
            R.IdiomaId = Convert.ToInt32(reader["idioma_id"]);

            // Betico. Las de abajo buscar en otra BD con este cod. empresa
            R.BuscarEnNominaComo = "";
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 132)
            {
                if (R.CodEmpresa == "001002" || R.CodEmpresa == "001004" ||
                    R.CodEmpresa == "001005" || R.CodEmpresa == "001006" ||
                    R.CodEmpresa == "001007" || R.CodEmpresa == "001008" ||
                    R.CodEmpresa == "001009")
                {
                    R.BuscarEnNominaComo = "001001";
                }
            }
            else
            {
                R.BuscarEnNominaComo = R.CodEmpresa;
            }
            R.EsUsuarioGestor = "N";
            if (Convert.ToInt32(reader["unli_id"]) == 10000) //Id asociado a 'USUARIO GESTOR DE UNA SOLA EMPRESA' 
            {
                R.EsUsuarioGestor = "S";
            }
            R.EsDirectorDeUnaSolaEmpresa = "N";
            if (Convert.ToInt32(reader["unli_id"]) == 10001) //Id asociado a 'USUARIO DIRECTOR DE UNA SOLA EMPRESA' 
            {
                R.EsDirectorDeUnaSolaEmpresa = "S";
            }
            R.EsResponsableSorteos = "N";
            if (Convert.ToInt32(reader["unli_id"]) >= 20000 && Convert.ToInt32(reader["unli_id"]) <= 29999) //Id asociado a 'Responsable sorteos' 
            {
                R.EsResponsableSorteos = "S";
            }
            R.EsUsuarioDirector = Convert.ToString(reader["director"]);

            _s = Convert.ToString(reader["apellido1"]);
            if (string.IsNullOrEmpty(_s)) { R.Apellido1 = ""; } else { R.Apellido1 = _s; }
            _s = Convert.ToString(reader["apellido2"]);
            if (string.IsNullOrEmpty(_s)) { R.Apellido2 = ""; } else { R.Apellido2 = _s; }
            _s = Convert.ToString(reader["nombre"]);
            if (string.IsNullOrEmpty(_s)) { R.Nombre = ""; } else { R.Nombre = _s; }
            R.ApellidosYNombre = R.Apellido1 + " " + R.Apellido2 + ", " + R.Nombre;
            R.CodigoyApellidosyNombre = R.Codigo + "-" + R.ApellidosYNombre;
            R.EmpresaCodigoyApellidosyNombre = R.CodEmpresa + R.Codigo + "-" + R.ApellidosYNombre;

            R.FechaNacimientoStr = Convert.ToString(reader["fechanaci"] is DBNull ? "" : Convert.ToDateTime(reader["fechanaci"]).ToShortDateString());
            R.FechaNacimiento = Convert.ToDateTime(reader["fechanaci"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaNacimientoStr));
            R.Sexo = Convert.ToString(reader["sexo"]);
            _s = Convert.ToString(reader["identificacion_id"]).Trim();
            if (_s != "1" && _s != "2" && _s != "6" && _s != "9")
            {
                _s = "1";
            }
            R.TipoDni = Convert.ToString(_s);
            R.Dni = Convert.ToString(reader["dni"]);
            R.ClaveDomicilio = Convert.ToInt32(reader["clavedomi_id"]);
            R.Domicilio = Convert.ToString(reader["domicilio"]);
            R.Numero = Convert.ToString(reader["numero"]);
            R.Letra = Convert.ToString(reader["letra"]);
            R.Piso = Convert.ToString(reader["piso"]);
            R.Mano = Convert.ToString(reader["mano"]);
            R.CPostal = Convert.ToString(reader["cpostal"]);
            R.Provcod = Convert.ToString(reader["provcod"]);
            R.Provnom = Convert.ToString(reader["provnom"]);
            R.Locacod = Convert.ToString(reader["locacod"]);
            R.Locanom = Convert.ToString(reader["locanom"]);
            R.Callecod = Convert.ToString(reader["callecod"]);

            _s = Convert.ToString(reader["poblacion_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.Poblacion = -1;
            }
            else { R.Poblacion = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["provincia_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.Provincia = -1;
            }
            else { R.Provincia = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["pais_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.Pais = -1;
            }
            else { R.Pais = Convert.ToInt32(_s); }

            R.Telefono1 = Convert.ToString(reader["telf1"]);
            R.Telefono2 = Convert.ToString(reader["telf2"]);
            R.Telfemer = Convert.ToString(reader["telfemer"]);
            R.Telfempr = Convert.ToString(reader["telfempr"]);
            R.Carnet = Convert.ToString(reader["carnet"]);
            R.Pasapo = Convert.ToString(reader["pasapo"]);
            R.FechaCarnetStr = Convert.ToString(reader["fechacarnet"] is DBNull ? "" : Convert.ToDateTime(reader["fechacarnet"]).ToShortDateString());
            R.FechaCarnet = Convert.ToDateTime(reader["fechacarnet"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaCarnetStr));
            R.FechaPasapoStr = Convert.ToString(reader["fechapasapo"] is DBNull ? "" : Convert.ToDateTime(reader["fechapasapo"]).ToShortDateString());
            R.FechaPasapo = Convert.ToDateTime(reader["fechapasapo"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaPasapoStr));
            R.Comoper = Convert.ToString(reader["comoper"]);

            R.Email = Convert.ToString(reader["email"]);
            R.Imagen = Convert.ToString(reader["imagen"]);
            R.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
            R.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
            R.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
            R.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
            R.CodEmpresa = Convert.ToString(reader["empresa"]);
            R.RazonSocial = Convert.ToString(reader["razonsocial"]);
            R.Div1Id = Convert.ToInt32(reader["div1_id"]);
            R.Div2Id = Convert.ToInt32(reader["div2_id"]);
            R.Div3Id = Convert.ToInt32(reader["div3_id"]);
            R.Div4Id = Convert.ToInt32(reader["div4_id"]);
            R.Email2 = Convert.ToString(reader["email2"]);

            R.ExternoPuestoId = Convert.ToInt32(reader["expt_id"]);
            R.ExternoPuestoCodi = Convert.ToString(reader["excodpuesto"]);
            R.ExternoPuestoDesc = Convert.ToString(reader["exdescpuesto"]);
            R.ExternoFechaDesdeStr = Convert.ToString(reader["exfd"] is DBNull ? "" : Convert.ToDateTime(reader["exfd"]).ToShortDateString());
            R.ExternoFechaDesde = Convert.ToDateTime(reader["exfd"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.ExternoFechaDesdeStr));
            R.ExternoFechaHastaStr = Convert.ToString(reader["exfh"] is DBNull ? "" : Convert.ToDateTime(reader["exfh"]).ToShortDateString());
            R.ExternoFechaHasta = Convert.ToDateTime(reader["exfh"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.ExternoFechaHastaStr));
            R.ExternoFechaBajaStr = Convert.ToString(reader["exfb"] is DBNull ? "" : Convert.ToDateTime(reader["exfb"]).ToShortDateString());
            R.ExternoFechaBaja = Convert.ToDateTime(reader["exfb"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.ExternoFechaBajaStr));
            R.ExternoCosteHora = Convert.ToDecimal(reader["exco"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);

            R.CCprov = Convert.ToString(reader["ccprov"]);
            R.CCCuenta = Convert.ToString(reader["cccuenta"]);
            R.CCdigi = Convert.ToString(reader["ccdigi"]);
            R.EstCivil = Convert.ToString(reader["estcivil"]);
            R.HijosHac = Convert.ToInt32(reader["hijoshac"]);
            R.TpRetencion = Convert.ToDecimal(reader["tpretencion"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
            R.TratPortal = Convert.ToString(reader["tratportal"]);

            var ape1 = (string)null; ; var ape2 = (string)null; ; var nomb = (string)null; ;
            if (string.IsNullOrEmpty(R.Apellido1) == false)
            {
                ape1 = R.Apellido1 != null ?
                   R.Apellido1.Substring(0, R.Apellido1.Length >= 3 ? 3 : R.Apellido1.Length) :
                   null;
            }
            if (string.IsNullOrEmpty(R.Apellido2) == false)
            {
                ape2 = R.Apellido2 != null ?
                   R.Apellido2.Substring(0, R.Apellido2.Length >= 3 ? 3 : R.Apellido2.Length) :
                   null;
            }
            if (string.IsNullOrEmpty(R.Nombre) == false)
            {
                nomb = R.Nombre != null ?
                   R.Nombre.Substring(0, R.Nombre.Length >= 3 ? 3 : R.Nombre.Length) :
                   null;
            }
            R.ApellidosYNombreAbreviado = ape1 + " " + ape2 + " " + nomb;
            R.ActivarGeolocalizacion = Convert.ToString(reader["ficharmovilgeo"]);
            R.CalendarioId = Convert.ToInt32(reader["cale_id"]);

            R.DomicilioCompleto = R.Domicilio + ",  " +
                      R.Numero + "  " +
                      R.Piso + "  " +
                      R.Letra + "  " +
                      R.Mano;

            R.Externo = Convert.ToString(reader["externo"]);

            return R;
        }

        public List<TrabajadoresAdmin> Get_ListaTrabajadores(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = "";
            if (string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                  " and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }
            else
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                if (string.IsNullOrEmpty(litwhere) == false)
                {
                    litwheremontado = litwheremontado + " " + litwhere;
                }
            }

            List<TrabajadoresAdmin> R = new List<TrabajadoresAdmin>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string _inercp = "";
            //if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            //{
            _inercp = "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id ";
            comandoselect = comandoselect.Replace(",XXXXXX", " ,p_trabajadores.ficharmovilgeo, isnull(p_trabajadores.cale_id, -1) cale_id ");

            //}
            //else
            //{
            //    _inercp = "";
            //    comandoselect = comandoselect.Replace(",XXXXXX", "  ");
            //}

            string Comando = comandoselect + " " +
                             _inercp + " " +
                             litwheremontado + " " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresAdmin _este = this.MoverReaderAClase(_mn, reader);
                        if (_este != null)
                        {
                            R.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return R.OrderBy(x => x.ApellidosYNombre).ToList();
        }

        public List<TrabajadoresAdmin> Get_ListaTrabajadoresSoloAltas(ManagerNomina _mn, string litwhere, string excluirbajasennomina)
        {
       

            List<TrabajadoresAdmin> R = new List<TrabajadoresAdmin>();

                return R;
        }

        public List<TrabajadoresAdmin> Get_ListaTrabajadoresSoloCP(ManagerNomina _mn, string litwhere, bool soloAlta = true)
        {
            TrabajadoresCP _accesotcp = new TrabajadoresCP();

            string _soloAltaLitWhere = soloAlta ? " and p_trabajadores.trat <> 2 " : "";

            List<TrabajadoresCP> _encp = _accesotcp.Get_ListaTrabajadores(_mn, _soloAltaLitWhere);

            string litwheremontado = "";
            if (string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                  " and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }
            else
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                if (string.IsNullOrEmpty(litwhere) == false)
                {
                    litwheremontado = litwheremontado + " " + litwhere;
                }
            }

            List<TrabajadoresAdmin> R = new List<TrabajadoresAdmin>();
            string _inercp = "";
            //if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            //{
            _inercp = " inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id ";
            comandoselect = comandoselect.Replace(",XXXXXX", " ,p_trabajadores.ficharmovilgeo, isnull(p_trabajadores.cale_id, -1) cale_id ");
            //}
            //else
            //{
            //    _inercp = " left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id ";
            //    comandoselect = comandoselect.Replace(",XXXXXX", " ,p_trabajadores.ficharmovilgeo ");
            //}

            string Comando = comandoselect + " " + _inercp + " " +
                 litwheremontado + " ";

            using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresAdmin _este = this.MoverReaderAClase(_mn, reader);
                        if (_este != null)
                        {
                            if (_encp.Count > 0)
                            {
                                if (_encp.Find(x => x.Trab_id == _este.Id) == null)
                                {
                                    continue;
                                }
                                else
                                {
                                    R.Add(_este);
                                }
                            }
                            else
                            {
                                R.Add(_este);
                            }
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return R;
        }

        public List<TrabDiv1Nombre> GetTrabajadoresYGrupo1(ManagerNomina _mn, string litwhere, List<TrabajadoresCP> ListaTrabjadoresEnCP)
        {
            List<TrabDiv1Nombre> _rdo = new List<TrabDiv1Nombre>();
            if (string.IsNullOrEmpty(litwhere))
            {
                litwhere = " and c_trabajadores.id > 0 ";
            }
            foreach (TrabajadoresAdmin _cadatrab in this.Get_ListaTrabajadoresSoloAltas(_mn, litwhere, ""))
            {
                TrabDiv1Nombre _este = new TrabDiv1Nombre();
                _este.TrabId = _cadatrab.Id;
                _este.Div1Id = _cadatrab.Div1Id;
                _este.Empresa = _cadatrab.Empresa;
                _este.CodEmpresa = _cadatrab.CodEmpresa;
                _este.Codigo = _cadatrab.Codigo;
                _este.Apellido1 = _cadatrab.Apellido1;
                _este.Apellido2 = _cadatrab.Apellido2;
                _este.Nombre = _cadatrab.Nombre;
                _este.NombreTrab = _este.CodEmpresa + _este.Codigo + " " + _este.Apellido1 + " " + _este.Apellido2 + ", " + _este.Nombre;
                _rdo.Add(_este);
            }
            return _rdo;
        }

        public List<DatosNomina> GetDatosNomina(ManagerNomina _mn, string litwhere, bool DescartarExistenesEnPortal)
        {
            List<TrabajadoresAdmin> _trabdelportal = new List<TrabajadoresAdmin>();
            if (DescartarExistenesEnPortal == true)
            {
                _trabdelportal = this.Get_ListaTrabajadores(_mn, " and 1 = 1");
            }

            List<DatosNomina> LosTopes = new List<DatosNomina>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;
            //try
            //{
            //    if (string.IsNullOrEmpty(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + _mn.login_datos.DatosLogin.CodEmpresa + "' ")[0].Valor) == false)
            //    {
            //        Conecta = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + _mn.login_datos.DatosLogin.CodEmpresa + "' ")[0].Valor;
            //        Conecta = Conecta.Replace("/", @"\");
            //    }
            //}
            //catch { Conecta = _mn.login_datos.instalacion_datos.ConexionNomina; }

            // Amenabar Timereport
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
            {
                Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;
            }

            Comando = "select codempresa,codtrabajador," +
                      "isnull(trabajadores.apellido1, '') + ' ' + isnull(trabajadores.apellido2, '') + ' - ' + isnull(trabajadores.nombre, '') NombreTrabajador,  " +
                      "isnull(trabajadores.contrato,'') contrato,isnull(contratos.desccontrato,'') desccontrato," +
                      "trabajadores.fecalta,trabajadores.fecbaja,trabajadores.fecfincont " +
                      "from trabajadores " +
                      "left join contratos on contratos.codcontrato = trabajadores.contrato " +
                      litwhere;
            // Amenabar Timereport
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
            {
                string _origenBD = "";
                Comando = "select Valor from Parametros where clave = 'viewsDB'";
                using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.ConexionOtra))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            _origenBD = reader["valor"].ToString();
                        }

                        reader.Close();
                    }
                    connection.Close();
                }

                Comando = "select RIGHT('000000'+ISNULL(CodEmpresa,''),6) CodEmpresa," +
                                 "right(CODEMPLEADO, charindex('-', reverse(CODEMPLEADO)) - 1) codtrabajador," +
                                 "EMPLEADO NombreTrabajador,  " +
                                 "'' contrato,'' desccontrato," +
                                 "null fecalta,null fecbaja,null fecfincont " +
                                 "ffrom " + _origenBD + ".dbo._TIMEREPORT$vw_Empleados " +
                                 litwhere;
            }
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosNomina ElTope = new DatosNomina();
                        ElTope.CodEmpresa = Convert.ToString(reader["codempresa"]);
                        ElTope.CodTrabajador = Convert.ToString(reader["codtrabajador"]);
                        // Amenabar Timereport
                        if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
                        {
                            ElTope.CodTrabajador = Convert.ToInt32(reader["codtrabajador"]).ToString("00000");
                        }
                        ElTope.NombreTrabajador = Convert.ToString(reader["NombreTrabajador"]);
                        ElTope.ContratoCodigo = Convert.ToString(reader["contrato"]);
                        ElTope.ContratoDescripcion = Convert.ToString(reader["desccontrato"]);

                        ElTope.FecAltaStr = Convert.ToString(reader["fecalta"] is DBNull ? "" : Convert.ToDateTime(reader["fecalta"]).ToShortDateString());
                        ElTope.FecAlta = Convert.ToDateTime(reader["fecalta"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(ElTope.FecAltaStr));

                        ElTope.FecBajaStr = Convert.ToString(reader["fecbaja"] is DBNull ? "" : Convert.ToDateTime(reader["fecbaja"]).ToShortDateString());
                        ElTope.FecBaja = Convert.ToDateTime(reader["fecbaja"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(ElTope.FecBajaStr));

                        ElTope.FecFinContratoStr = Convert.ToString(reader["fecfincont"] is DBNull ? "" : Convert.ToDateTime(reader["fecfincont"]).ToShortDateString());
                        ElTope.FecFinContrato = Convert.ToDateTime(reader["fecfincont"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(ElTope.FecFinContratoStr));

                        if (DescartarExistenesEnPortal == true)
                        {
                            if (_trabdelportal.Count > 0)
                            {
                                ElTope.TrabId = -1;
                                if (_trabdelportal.Find(x => x.CodEmpresa == ElTope.CodEmpresa &&
                                                             x.Codigo == ElTope.CodTrabajador) != null)
                                {
                                    ElTope.TrabId = _trabdelportal.Find(x => x.CodEmpresa == ElTope.CodEmpresa &&
                                                                             x.Codigo == ElTope.CodTrabajador).Id;
                                    if (DescartarExistenesEnPortal) continue;
                                }
                            }
                        }

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<TrabajadoresAdmin> Get_ListaTrabajadoresSoloAltaNomina(ManagerNomina _mn, string litwhere)
        {
            List<DatosNomina> _ennomina = this.GetDatosNomina(_mn, " ", false);

            string litwheremontado = "";
            if (string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                  " and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            }
            else
            {
                litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                if (string.IsNullOrEmpty(litwhere) == false)
                {
                    litwheremontado = litwheremontado + " " + litwhere;
                }
            }

            List<TrabajadoresAdmin> R = new List<TrabajadoresAdmin>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string _inercp = "";
            //if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            //{
            _inercp = "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id ";
            comandoselect = comandoselect.Replace(",XXXXXX", " ,p_trabajadores.ficharmovilgeo, isnull(p_trabajadores.cale_id, -1) cale_id ");
            //}
            //else
            //{
            //    _inercp = "";
            //    comandoselect = comandoselect.Replace(",XXXXXX", "  ");
            //}

            string Comando = comandoselect + " " +
                             _inercp + " " +
                             litwheremontado + " " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "order by c_trabajadores.apellido1, c_trabajadores.apellido2, c_trabajadores.nombre";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresAdmin _este = this.MoverReaderAClase(_mn, reader);
                        if (_este != null)
                        {
                            if (_ennomina.Find(x => x.CodEmpresa == _este.CodEmpresa &&
                                                    x.CodTrabajador == _este.Codigo &&
                                                    x.FecBaja > Convert.ToDateTime("01/01/1940")) != null)
                            {
                                continue;
                            }

                            R.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return R;
        }
        public List<ManagerNomina.CodigoStrYNombre> GetListaContratos(ManagerNomina _mn)
        {
            List<ManagerNomina.CodigoStrYNombre> _rdo = new List<ManagerNomina.CodigoStrYNombre>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;
            //try
            //{
            //    if (string.IsNullOrEmpty(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + _mn.login_datos.DatosLogin.CodEmpresa + "' ")[0].Valor) == false)
            //    {
            //        Conecta = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + _mn.login_datos.DatosLogin.CodEmpresa + "' ")[0].Valor;
            //        Conecta = Conecta.Replace("/", @"\");
            //    }
            //}
            //catch { Conecta = _mn.login_datos.instalacion_datos.ConexionNomina; }

            if (string.IsNullOrEmpty(Conecta))
            {
                return _rdo;
            }
            Comando = "select isnull(codcontrato,'') codcontrato,isnull(desccontrato,'') desccontrato " +
                      "from contratos ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ManagerNomina.CodigoStrYNombre ElTope = new ManagerNomina.CodigoStrYNombre();
                        ElTope.IdStr = Convert.ToString(reader["codcontrato"]);
                        ElTope.Dato = ElTope.IdStr + "-" + Convert.ToString(reader["desccontrato"]);
                        _rdo.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return _rdo;
        }

        public void CrearEnNomina(ManagerNomina _mn, TrabajadoresCP R, string Empresa, string Trabajador)
        {

            // Leer paises
            List<Paises> _lospaises = new Paises().ListaMaestroPais(_mn, "");
            string _codigopais = _lospaises.Find(x => x.Identificador == R.Pais).Codigo.ToString();

            List<Provincias> _lasprovs = new Provincias().ListaProvincias(_mn);


            List<Localidades> _laspobls = new Localidades().ListaPoblacionesSoloEstas(_mn);
            Localidades _nombrepoblacion = _laspobls.Find(x => x.Identificador == R.Poblacion);

            string _codigoprovincia = _lasprovs.Find(x => x.Identificador == R.Provincia).Codigo.ToString();

            List<Calles> _lascalles = new Calles().ListaMaestroCalles(_mn);
            Calles _calle = _lascalles.Find(x => x.Identificador == Convert.ToInt32(R.ClaveDomicilio));

            string Conecta = _mn.login_datos.instalacion_datos.ConexionNomina;
            //try
            //{
            //    if (string.IsNullOrEmpty(new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + Empresa + "' ")[0].Valor) == false)
            //    {
            //        Conecta = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'NOMINA_EMP_" + Empresa + "' ")[0].Valor;
            //        Conecta = Conecta.Replace("/", @"\");
            //    }
            //}
            //catch { Conecta = _mn.login_datos.instalacion_datos.ConexionNomina; }

            string Comando = "INSERT INTO TRABAJADORES(CODEMPRESA, CODTRABAJADOR, TRABAJADOR, IDENTIFICACION, GRUPO, NOMBRE, APELLIDO1, APELLIDO2, " +
                             "DNI, CLAVEDOMI, DOMICILIO, NUMERO, LETRA, PISO, MANO, CPOSTAL, POBLACION, PROVINCIA, PAIS, NACIONALIDAD, " +
                             "TELF1, TELF2, FECALTA, FECBAJA, FECANTI, " +
                             "CODBAJA, DEFINITIVA, COOP, FECNACI, FECSANTO, PROVNACI, LOCANACI, PAISNACI, NPADRE, NMADRE, SEXO, ESTCIVIL, ESTUDIOS, PROFESION, TITULACION, CODCENTRO, CONTRATO, INTERINIDAD, CARENCIA, FECFINCONT, CCPROV, CCCUENTA, CCDIGI, GRUPOTAR, EPIG1, EPIG2, TABLASS, COTIZACION, OTRASCOT, TPPLURI, TPJORNADA, AUTOPLURI, REPRCOM, BONIAUTO, TPBONIFICACION, BDDESSEG, BDDESACC, CONVENIO, CATPROF, NIVSALARIAL, DEVENGO, VACONVENIO, ATRASOS, SINDICATO, HORASDIA, HORASSEM, HORASMES, FORMACOB, PTOTRABAJO, SECCION, MANOBRA, TIPOTRAB, FECEVENT, FECASPIR, FECSOCIO, FECLAGUN, COOPTRASP, TIPOSOCIO, CLAVE193, FECAPORT, TABLALA, NUMELAGUN, SOCIODUR, SITUAFAM, NIFCONY, DISCAPAC, MINUSVALIDO, NECEAYUDA, REDMOVIL, FECMOVIL, PROLONACT, ESFORAL, HACIENDA, OPCIONHAC, HIJOSHAC, TPRETENCION, BRUTOANUAL, BRDCCU, BRDACCU, BRDHEU, BRDCC, BRDACC, BRDHE, FECENFER, FECACCI, FECMATER, CONTENFER, CONTACCI, CONTMATER, DIASBENFER, DIASBACCI, DIASBMATER, NBAJASENFER, NBAJASACCI, NBAJASMATER, EDAD, FOTO, CALENDARIO, DTPLUNES, DTPMARTES, DTPMIERCOLES, DTPJUEVES, DTPVIERNES, DTPSABADO, DTPDOMINGO, SOCIO, RELACIONLAB, HORASMESTP, AGNOCONVENIO, PRECIOHORAIT, HORARIO, HORASMCOTIZ, HORASMDEVE, CODCALENDARIO, FRANJANOMINA, CUENTACONT, RELABORAL, OCUPACION, FECFINSDD, LANGUNE, PILOTO, EMAIL, HORASAGNO, CLOCALIDAD, CUSTODIA, PRESVIVIENDA, MODACOTI, CNO, EXCLUDESEM, PRORROGA, FECDESDEMP, FECHASTAMP, TPMP, FECDESDEDP, FECHASTADP, TPDP, FECITDIFERIDA, CONTITDIFENF, CONTITDIFACC, RESIDENTE, OBSEHACIENDA, ESTUDIOSTEXTO, BASERETA, BASEREAL, PRESVIVIENDA11, METAPOSTA, CLAVEMETAPOSTA, PENA540, MODSALARIO, DESPLAZADO, LOCALIDAD) " +
                             "VALUES ('" +
                             Empresa + "', '" + Trabajador + "', '" + Empresa + Trabajador + "', '" +
                             R.TipoDni + "', '00', '" + R.Nombre + "', '" + R.Apellido1 + "', '" + R.Apellido2 + "', '" +
                             R.Dni + "', '" +
                             _calle.CodCalle + "', '" +
                             R.Domicilio + "', '" +
                             R.Numero + "', '" +
                             R.Letra + "', '" +
                             R.Piso + "', '" +
                             R.Mano + "', '" +
                             R.CPostal + "', '" +
                             _nombrepoblacion.Nombre + "', '" +
                             _codigoprovincia + "', '" +
                             _codigopais + "', 'ESPAÑOLA', '" +
                             R.Telefono1 + "', '" +
                             R.Telefono2 + "', '" +
                             DateTime.Now.ToShortDateString() + "',null,'" +
                             DateTime.Now.ToShortDateString() + "','00', " +
                             "'N', NULL, " +
                             "NULL, NULL, '48', NULL, '724', null, NULL, 'H', 'S', '0000', '0000', '0000', '01', '000', 'N', 'S', NULL, '48', '00000000', '59', '00', NULL, NULL, '01', '0', '0000', 0, 0, NULL, 'N', 'S', 0, 0, 0, '0000', '0000', '0000', '0', 'S', 'S', '00', 0, 0, 0, 'T', '0000', '00000', '0', 'E', NULL, NULL, NULL, NULL, '0000', 0, NULL, NULL, '02', '000000', 'S', '3', NULL, 'N', NULL, 'N', 'N', NULL, 'N', 'F', '48', 'S', 0, 0, 0, 0, 0, 0, 0, 0, 0, NULL, NULL, NULL, 'N', 'N', 'N', 0, 0, 0, 0, 0, 0, 0, NULL, 'N', 0, 0, 0, 0, 0, 0, 0, '0000', '1', 0, 0, 0, 0, 0, 0, 0, 0, NULL, '0000', '000', NULL, NULL, NULL, 'EMAIL@GMAIL.COM', 0, NULL, 'N', 'N', 'J', NULL, 'N', 0, NULL, NULL, 0, NULL, NULL, 0, NULL, 'N', 'N', 'S', NULL, NULL, 0, 0, 'N', 'N', NULL, 'N', 'N', 'N', '" +
                             _nombrepoblacion.Codigo + "')";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public int CreaDesdeFichaUnica(ManagerNomina _mn, TrabajadoresAdmin R)
        {
            int _rdo = 0;
            string _retencion = R.TpRetencion.ToString();
            if (string.IsNullOrEmpty(_retencion)) { _retencion = "null"; }
            R.Div1Id = 1; R.Div2Id = 1; R.Div3Id = 1; R.Div4Id = 1;

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "INSERT INTO c_trabajadores " +
                             "(empresa_id,codigo,apellido1,apellido2,nombre,identificacion_id,dni, " +
                             "clavedomi_id,domicilio,numero,letra,piso,mano,cpostal,poblacion_id," +
                             "provincia_id,pais_id,telf1,telf2,email,imagen,instalacion_id," +
                             "div1_id,div2_id,div3_id,div4_id,email2," +
                             "ccprov,cccuenta,ccdigi,estcivil,hijoshac,tpretencion,tratportal,director," +
                             "instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                             "values (" +
                             "'" + R.Empresa + "','" +
                             R.Codigo + "','" +
                             R.Apellido1 + "','" +
                             R.Apellido2 + "','" +
                             R.Nombre + "','" +
                             R.TipoDni + "','" +
                             R.Dni + "','" +
                             R.ClaveDomicilio + "','" +
                             R.Domicilio + "','" +
                             R.Numero + "','" +
                             R.Letra + "','" +
                             R.Piso + "','" +
                             R.Mano + "','" +
                             R.CPostal + "','" +
                             R.Poblacion + "','" +
                             R.Provincia + "','" +
                             R.Pais + "','" +
                             R.Telefono1 + "','" +
                             R.Telefono2 + "','" +
                             R.Email + "','" +
                             R.Imagen + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                             R.Div1Id + "','" +
                             R.Div2Id + "','" +
                             R.Div3Id + "','" +
                             R.Div4Id + "','" +
                             R.Email2 + "','" +
                             R.CCprov + "','" +
                             R.CCCuenta + "','" +
                             R.CCdigi + "','" +
                             R.EstCivil + "','" +
                             R.HijosHac + "','" +
                             _retencion.Replace(",", ".") + "','" +
                             R.TratPortal + "','" +
                             R.EsUsuarioDirector + "','" +
                             _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                             _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                             _mn.login_datos.instalacion_datos.GrupoEstad + "'); SELECT SCOPE_IDENTITY();";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            var _idreciencreado = EstaInst.ExecuteScalar();
            _rdo = Convert.ToInt32(_idreciencreado);
            Conexion.Close();
            return _rdo;
        }

        public List<DatosEdades> Get_FechasCumpleaños(ManagerNomina _mn, int ProximosDias, int GrupoId, int CaleId)
        {
            List<DatosEdades> _rdo = new List<DatosEdades>();
            string Comando = "", litwhere = "", Conecta = _mn.login_datos.instalacion_datos.Conexion;

            if (ProximosDias > 0)
            {
                litwhere += " and 1 = (FLOOR(DATEDIFF(dd,EMP.fechanaci,GETDATE()+ " + ProximosDias + " ) / 365.25)) " +
                            "          - " +
                            "         (FLOOR(DATEDIFF(dd,EMP.fechanaci,GETDATE()) / 365.25)) ";
            }


            if (GrupoId > -1)
            {
                litwhere += " and EMP.div1_id = '" + GrupoId + "' ";
            }

            if (CaleId > -1)
            {
                litwhere += " and p_trabajadores.cale_id = '" + CaleId + "' ";
            }
            else
            {
                //if (_mn.login_datos.instalacion_datos.IdInstalacion == 120)
                //{
                //    litwhere += " and p_trabajadores.cale_id <> '25' "; // NO MOSTRAR VENTAS
                //}
            }

            Comando = "SELECT EMP.id, " +
                      "EMP.codigo + ' - ' + EMP.apellido1 + ' ' + EMP.apellido2 + ', ' + EMP.nombre Empleado, " +
                      "EMP.nombre, EMP.apellido1, EMP.apellido2, " +
                      "  EMP.fechanaci, EMP.sexo, EMP.div1_id, p_Trabajadores.cale_id, " +
                      "  FLOOR(DATEDIFF(dd,EMP.fechanaci,GETDATE() + " + ProximosDias + ") / 365.25) AS Prox " +
                      "FROM c_Trabajadores EMP " +
                      "inner join p_Trabajadores on p_Trabajadores.trab_id = EMP.id " +
                      "WHERE p_Trabajadores.trat <> 2 " +
                      "  and fechanaci is not null " +
                      "  and fechanaci > '01/01/1900' " + litwhere;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosEdades ElTope = new DatosEdades();
                        ElTope.Trabajador = new TrabajadoresAdmin().Get_TrabajadorAdmin(_mn, _mn.login_datos.instalacion_datos, Convert.ToInt32(reader["id"]));
                        ElTope.ApellidosNombre = Convert.ToString(reader["Empleado"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.Apellido1 = Convert.ToString(reader["apellido1"]);
                        ElTope.Apellido2 = Convert.ToString(reader["apellido2"]);
                        ElTope.FechaNacimientoStr = Convert.ToString(reader["fechanaci"] is DBNull ? "" : Convert.ToDateTime(reader["fechanaci"]).ToShortDateString());
                        ElTope.FechaNacimiento = Convert.ToDateTime(reader["fechanaci"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(ElTope.FechaNacimientoStr));
                        ElTope.Sexo = Convert.ToString(reader["sexo"]);
                        ElTope.Edad = Convert.ToInt32(reader["Prox"]);
                        ElTope.Div1_id = Convert.ToInt32(reader["div1_id"]);
                        ElTope.Cale_id = Convert.ToInt32(reader["cale_id"]);
                        _rdo.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return _rdo;
        }

        public string Get_LitWhereResponsableMando(ManagerNomina _mn, int TrabId)
        {
            List<string> _TrabsIds = new TrabajadoresMandos().ListaMandoOResponsableEnCascada(_mn, TrabId);
            string[] Trabas = _TrabsIds.ToArray();

            string _litwhere = "";

            if (Trabas.Count() > 0)
            {
                _litwhere = " and c_trabajadores.id in (";
                foreach (string s in Trabas)
                {
                    _litwhere += s + ",";
                }
                _litwhere = _litwhere + ") ";
                _litwhere = _litwhere.Replace(",)", ")");
            }
            return _litwhere + " ";
        }

        public TrabajadoresAdmin()
        {

        }
    }

}
