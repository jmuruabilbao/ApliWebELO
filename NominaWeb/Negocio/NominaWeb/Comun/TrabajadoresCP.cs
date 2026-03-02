using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Globalization;

namespace NominaWeb
{
    public class TrabajadoresCP
    {
        #region get/set

        /// Id de registro
        public int Id { get; set; }
        /// Codigo de empresa de c_trabajadores
        public int Empresa { get; set; }
        /// Id de trabajador de c_trabajadores
        public int Trab_id { get; set; }
        /// Codigo de trabajador
        public string Codigo { get; set; }
        /// Codigo de empresa
        public string CodigoEmpresa { get; set; }
        /// Razon Social
        public string RazonSocial { get; set; }
        /// Codigo de trabajador
        public string CodigoTrabajador { get; set; }
        /// Codigo de empresa y codigo de trabajador
        public string CodigoEmpresaYTrabajador { get; set; }
        /// Tarjeta
        public string Tarj { get; set; }
        /// Tarjeta 2
        public string Tar2 { get; set; }
        public string TarjUltimos6 { get; set; }
        /// Tarjeta 2
        public string Tar2Ultimos6 { get; set; }

        /// Baja tipo 1/2
        public string Soci { get; set; }
        /// Versión
        public string Vers { get; set; }
        /// Apellido 1
        public string Apellido1 { get; set; }
        /// Apellido 2
        public string Apellido2 { get; set; }
        /// Nombre
        public string Nombre { get; set; }
        /// Apellidos y Nombre
        public string ApellidosyNombre { get; set; }
        public string CodigoyApellidosyNombre { get; set; }
        public string EmpresaCodigoyApellidosyNombre { get; set; }

        // Fecha Nacimiento
        public DateTime FechaNacimiento { get; set; }
        public string FechaNacimientoStr { get; set; }
        public string Sexo { get; set; }
        public int Edad { get; set; }
        /// Tipo Dni
        public string TipoDni { get; set; }
        /// Dni
        public string Dni { get; set; }
        /// Clave Domicilio
        public int ClaveDomicilio { get; set; }
        /// Domicilio
        public string Domicilio { get; set; }
        /// Numero
        public string Numero { get; set; }
        /// Piso
        public string Piso { get; set; }
        /// Letra
        public string Letra { get; set; }
        /// Mano
        public string Mano { get; set; }
        /// Domicilio Completo
        public string DomicilioCompleto { get; set; }
        /// CPostal
        public string CPostal { get; set; }
        /// Poblacion
        public int Poblacion { get; set; }
        public string PoblacionNombre { get; set; }
        /// Provincia
        public int Provincia { get; set; }
        public string ProvinciaNombre { get; set; }
        /// Pais
        public int Pais { get; set; }
        /// Telefono1
        public string Telefono1 { get; set; }
        /// Telefono2
        public string Telefono2 { get; set; }
        /// Email
        public string Email { get; set; }
        /// Email 2
        public string Email2 { get; set; }
        /// PdfContrasena
        public string PdfContrasena { get; set; }
        /// Imagen
        public string Imagen { get; set; }

        public int IdiomaId { get; set; }
        /// Grupo
        public int Div1 { get; set; }
        /// Codigo de turno
        public int Cale { get; set; }
        public string CaleCodigo { get; set; }
        public string CaleStr { get; set; }
        /// Tratamiento
        public int Trat { get; set; }
        public string TratNombre { get; set; }
        /// Incidencia continuada
        public int Inco { get; set; }
        /// Dias de vacaciones 1
        public decimal Dvac { get; set; }
        /// Dias de vacaciones 2
        public decimal Dva2 { get; set; }
        /// Dias de vacaciones 3
        public decimal Dva3 { get; set; }
        /// Dias de vacaciones 4
        public decimal Dva4 { get; set; }
        /// Generar Incidencia 1
        public int Inc1 { get; set; }
        /// Valor de la incidencia 1
        public decimal Val1 { get; set; }
        /// Generar Incidencia 2
        public int Inc2 { get; set; }
        /// Valor de la incidencia 2
        public decimal Val2 { get; set; }
        /// Generar Incidencia 3
        public int Inc3 { get; set; }
        /// Valor de la incidencia 3
        public decimal Val3 { get; set; }
        /// Generar Incidencia 4
        public int Inc4 { get; set; }
        /// Valor de la incidencia 4
        public decimal Val4 { get; set; }
        /// Generar Incidencia 5
        public int Inc5 { get; set; }
        /// Valor de la incidencia 5
        public decimal Val5 { get; set; }
        /// Generar Incidencia 6
        public int Inc6 { get; set; }
        /// Valor de la incidencia 6
        public decimal Val6 { get; set; }
        /// Generar Incidencia 7
        public int Inc7 { get; set; }
        /// Valor de la incidencia 7
        public decimal Val7 { get; set; }
        /// Generar Incidencia 8
        public int Inc8 { get; set; }
        /// Valor de la incidencia 8
        public decimal Val8 { get; set; }
        /// Generar Incidencia 9
        public int Inc9 { get; set; }
        /// Valor de la incidencia 9
        public decimal Val9 { get; set; }
        /// Generar Incidencia 10
        public int In10 { get; set; }
        /// Valor de la incidencia 10
        public decimal Va10 { get; set; }
        /// Generar Incidencia 11
        public int In11 { get; set; }
        /// Valor de la incidencia 11
        public decimal Va11 { get; set; }
        /// Generar Incidencia 12
        public int In12 { get; set; }
        /// Valor de la incidencia 12
        public decimal Va12 { get; set; }
        /// Generar Incidencia 13
        public int In13 { get; set; }
        /// Valor de la incidencia 13
        public decimal Va13 { get; set; }
        /// Generar Incidencia 14
        public int In14 { get; set; }
        /// Valor de la incidencia 14
        public decimal Va14 { get; set; }
        /// Generar Incidencia 15
        public int In15 { get; set; }
        /// Valor de la incidencia 15
        public decimal Va15 { get; set; }
        /// Generar Incidencia 16
        public int In16 { get; set; }
        /// Valor de la incidencia 16
        public decimal Va16 { get; set; }
        /// Generar Incidencia 17
        public int In17 { get; set; }
        /// Valor de la incidencia 17
        public decimal Va17 { get; set; }
        /// Generar Incidencia 18
        public int In18 { get; set; }
        /// Valor de la incidencia 18
        public decimal Va18 { get; set; }
        /// Generar Incidencia 19
        public int In19 { get; set; }
        /// Valor de la incidencia 19
        public decimal Va19 { get; set; }
        /// Generar Incidencia 20
        public int In20 { get; set; }
        /// Valor de la incidencia 20
        public decimal Va20 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 1
        public string Baj1 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 2
        public string Baj2 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 3
        public string Baj3 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 4
        public string Baj4 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 5
        public string Baj5 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 6
        public string Baj6 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 7
        public string Baj7 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 8
        public string Baj8 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 9
        public string Baj9 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 10
        public string Ba10 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 11
        public string Ba11 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 12
        public string Ba12 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 13
        public string Ba13 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 14
        public string Ba14 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 15
        public string Ba15 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 16
        public string Ba16 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 17
        public string Ba17 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 8
        public string Ba18 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia19
        public string Ba19 { get; set; }
        /// Generar en caso de Baja (S/N) incidencia 20
        public string Ba20 { get; set; }
        /// marcajes automaticos (S/N)
        public string Maut { get; set; }
        /// Paso a nomina (S/N)
        public string Pano { get; set; }
        /// Control Incidencia 1
        public int Coi1 { get; set; }
        /// Acumular incidencia 1
        public decimal Aci1 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 1
        public string Des1 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 1
        public string Ctr1 { get; set; }
        /// Control Incidencia 2
        public int Coi2 { get; set; }
        /// Acumular incidencia 2
        public decimal Aci2 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 2
        public string Des2 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 2
        public string Ctr2 { get; set; }
        /// Control Incidencia 3
        public int Coi3 { get; set; }
        /// Acumular incidencia 3
        public decimal Aci3 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 3
        public string Des3 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 3
        public string Ctr3 { get; set; }
        /// Control Incidencia 4
        public int Coi4 { get; set; }
        /// Acumular incidencia 4
        public decimal Aci4 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 4
        public string Des4 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 4
        public string Ctr4 { get; set; }
        /// Control Incidencia 5
        public int Coi5 { get; set; }
        /// Acumular incidencia 5
        public decimal Aci5 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 5
        public string Des5 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 5
        public string Ctr5 { get; set; }
        /// Control Incidencia 6
        public int Coi6 { get; set; }
        /// Acumular incidencia 6
        public decimal Aci6 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 6
        public string Des6 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 6
        public string Ctr6 { get; set; }
        /// Control Incidencia 7
        public int Coi7 { get; set; }
        /// Acumular incidencia 7
        public decimal Aci7 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 7
        public string Des7 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 7
        public string Ctr7 { get; set; }
        /// Control Incidencia 8
        public int Coi8 { get; set; }
        /// Acumular incidencia 8
        public decimal Aci8 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 8
        public string Des8 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 8
        public string Ctr8 { get; set; }
        /// Control Incidencia 9
        public int Coi9 { get; set; }
        /// Acumular incidencia 9
        public decimal Aci9 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 1
        public string Des9 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 9
        public string Ctr9 { get; set; }
        /// Control Incidencia 10
        public int Coi0 { get; set; }
        /// Acumular incidencia 10
        public decimal Aci0 { get; set; }
        /// Decimal/Sexagesimal/Unidad (D/S/U) incidencia 10
        public string Des0 { get; set; }
        /// Acumular en Actualizacion (S/N) incidencia 10
        public string Ctr0 { get; set; }
        /// Acumulado de accidentes 1
        public decimal Acb1 { get; set; }
        /// Tipo de acumulado de accidentes 1 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib1 { get; set; }
        /// Acumulado de accidentes 2
        public decimal Acb2 { get; set; }
        /// Tipo de acumulado de accidentes 2 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib2 { get; set; }
        /// Acumulado de accidentes 3
        public decimal Acb3 { get; set; }
        /// Tipo de acumulado de accidentes 3 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib3 { get; set; }
        /// Acumulado de enfermedad 1
        public decimal Enb1 { get; set; }
        /// Tipo de acumulado de enfermedad 1 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib4 { get; set; }
        /// Acumulado de enfermedad 2
        public decimal Enb2 { get; set; }
        /// Tipo de acumulado de enfermedad 2 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib5 { get; set; }
        /// Acumulado de enfermedad 3
        public decimal Enb3 { get; set; }
        /// Tipo de acumulado de enfermedad 3 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib6 { get; set; }
        /// Acumulado de maternidad 1
        public decimal Mab1 { get; set; }
        /// Tipo de acumulado de maternidad 1 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib7 { get; set; }
        /// Acumulado de maternidad 2
        public decimal Mab2 { get; set; }
        /// Tipo de acumulado de maternidad 2 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib8 { get; set; }
        /// Acumulado de maternidad 3
        public decimal Mab3 { get; set; }
        /// Tipo de acumulado de maternidad 3 Decimal/Sexagesimal/Unidad (D/S/U)
        public string Tib9 { get; set; }
        /// Grupo turno 0
        public int Grc0 { get; set; }
        /// Fecha de creacion
        public DateTime Fcre { get; set; }
        public string FcreStr { get; set; }
        /// Fecha validez desde
        public DateTime Ftde { get; set; }
        public string FtdeStr { get; set; }
        /// Fecha validez hasta
        public DateTime Ftha { get; set; }
        public string FthaStr { get; set; }
        /// Fecha validez Incidencias/Listados
        public DateTime Fvai { get; set; }
        public string FvaiStr { get; set; }
        /// Sumar/restar hora al planificado
        public decimal Code { get; set; }
        public int Div2 { get; set; }
        public int Div3 { get; set; }
        /// Rotar solo entre horarios del grupo
        public int Gruh { get; set; }
        public string GruhCodigoyNombre { get; set; }
        /// Mostrar en portal (S/N)
        public string Pomo { get; set; }
        /// Fecha a partir de la cual se generan bajas
        public DateTime Fbaj { get; set; }
        public string FbajStr { get; set; }
        /// Mano de obra 0=Indirecto 1=Directo
        public int Maob { get; set; }
        /// Permitido generar esta incidencia
        public int Per1 { get; set; }
        /// Permitido fichar en Web (S/N)
        public string Pofi { get; set; }
        /// margen de entrada en Presencia Obligada
        public DateTime Mepo { get; set; }
        public string MepoStr { get; set; }
        /// Plus Larga Estancia 0=No 1=Si
        public int Mail { get; set; }
        /// Marcar como error si sale antes del fin de jornada (S/N)
        public string Eraf { get; set; }
        /// MAut. forzar este horario lunes
        public int Foho { get; set; }
        /// MAut. forzar este horario martes
        public int Fohm { get; set; }
        /// MAut. forzar este horario Miercoles
        public int Fohx { get; set; }
        /// MAut. forzar este horario jueves
        public int Fohj { get; set; }
        /// MAut. forzar este horario viernes
        public int Fohv { get; set; }
        /// MAut. forzar este horario sabado
        public int Fohs { get; set; }
        /// MAut. forzar este horario domingo
        public int Fohd { get; set; }
        /// Forzar correccion diaria (S/N)
        public string Fcdi { get; set; }
        /// Relevo/Normal (R/N)
        public string Rele { get; set; }
        /// Minifabrica
        public int Div4 { get; set; }
        /// Unidades de Negocio - Liquidaciones
        public int Unli { get; set; }
        /// Generar horas extras (S/N)
        public string Hoex { get; set; }

        public DateTime Dfhe { get; set; }
        public DateTime Hfhe { get; set; }
        public DateTime Nuhe { get; set; }
        public DateTime Hhcu { get; set; }
        public string DfheStr { get; set; }
        public string HfheStr { get; set; }
        public string NuheStr { get; set; }
        public string HhcuStr { get; set; }
        public string Dicu { get; set; }
        public string TieneHuella { get; set; }
        public string FicharMovil { get; set; }
        public string AjustarPlan { get; set; }
        public string FicharMovilGeo { get; set; }
        public string CompletarMarcajes { get; set; }
        public string JRedu { get; set; }
        public string TryOut { get; set; }
        public string Foma { get; set; }
        public string Canarias { get; set; }
        public int GrupoTermiPermitidos { get; set; }
        public string GrupoTermiPermitidosNombre { get; set; }
        public string PuedeComunicar { get; set; }
        public string PuedeElegirResp { get; set; }
        public string TratPortal { get; set; }
        public string Director { get; set; }
        /// Instalacion estadisticas Empresa
        public int InstalacionEmp { get; set; }
        /// Instalacion estadisticas Centro
        public int InstalacionCent { get; set; }
        /// Instalacion estadisticas Grupo
        public int InstalacionGrup { get; set; }
        /// Turnos Maestros: nocturno al dia siguiente
        public string Bdsi { get; set; }
        public string Nodisi { get; set; }
        //public string Login { get; set; }
        //public string Contrasena { get; set; }
        public string CodigoPuesto { get; set; }
        public string Puesto { get; set; }
        public string CCprov { get; set; }
        public string CCCuenta { get; set; }
        public string CCdigi { get; set; }
        public string EstCivil { get; set; }
        public int HijosHac { get; set; }
        public decimal TpRetencion { get; set; }
        public decimal IrpfSolic { get; set; }
        public string GrupoTarifaLit { get; set; }
        public string CategoriaLit { get; set; }
        public string ProfesionLit { get; set; }
        public string DiscaLit { get; set; }
        public string BancoLit { get; set; }
        public string Nacionalidad { get; set; }
        public string DescUbicacionIrizarEM { get; set; }
        public string Contrasenapdf { get; set; }
        public string CodContrato { get; set; }
        public string DescContrato { get; set; }
        public string CodyDescContrato { get; set; }
        public string Div1Codigo { get; set; }
        public string Div1Nombre { get; set; }
        public string Div2Codigo { get; set; }
        public string Div2Nombre { get; set; }
        public string Div3Codigo { get; set; }
        public string Div3Nombre { get; set; }
        public string Div4Codigo { get; set; }
        public string Div4Nombre { get; set; }
        public int In21 { get; set; }
        public decimal Va21 { get; set; }
        public string Ba21 { get; set; }
        public int In22 { get; set; }
        public decimal Va22 { get; set; }
        public string Ba22 { get; set; }
        public int In23 { get; set; }
        public decimal Va23 { get; set; }
        public string Ba23 { get; set; }
        public int In24 { get; set; }
        public decimal Va24 { get; set; }
        public string Ba24 { get; set; }
        public int In25 { get; set; }
        public decimal Va25 { get; set; }
        public string Ba25 { get; set; }
        public int In26 { get; set; }
        public decimal Va26 { get; set; }
        public string Ba26 { get; set; }
        public List<Documentos> ListaDocumentos { get; set; }
        public int Titu1Id { get; set; }
        public int Titu1Ano { get; set; }
        public string Titu1Codi { get; set; }
        public string Titu1Desc { get; set; }
        public int Titu2Id { get; set; }
        public int Titu2Ano { get; set; }
        public string Titu2Codi { get; set; }
        public string Titu2Desc { get; set; }
        public int Titu3Id { get; set; }
        public int Titu3Ano { get; set; }
        public string Titu3Codi { get; set; }
        public string Titu3Desc { get; set; }
        public int Titu4Id { get; set; }
        public int Titu4Ano { get; set; }
        public string Titu4Codi { get; set; }
        public string Titu4Desc { get; set; }
        public int Grad1Id { get; set; }
        public int Grad1Ano { get; set; }
        public string Grad1Codi { get; set; }
        public string Grad1Desc { get; set; }
        public int Grad2Id { get; set; }
        public int Grad2Ano { get; set; }
        public string Grad2Codi { get; set; }
        public string Grad2Desc { get; set; }
        public int Grad3Id { get; set; }
        public int Grad3Ano { get; set; }
        public string Grad3Codi { get; set; }
        public string Grad3Desc { get; set; }
        public int Grad4Id { get; set; }
        public int Grad4Ano { get; set; }
        public string Grad4Codi { get; set; }
        public string Grad4Desc { get; set; }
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
        public int Menu_id { get; set; }
        public int MenuMovil_id { get; set; }
        public string Telfempr { get; set; }
        public string Telfemer { get; set; }
        public string Carnet { get; set; }
        public string Pasapo { get; set; }
        public DateTime FechaCarnet { get; set; }
        public string FechaCarnetStr { get; set; }
        public DateTime FechaPasapo { get; set; }
        public string FechaPasapoStr { get; set; }
        public string Comoper { get; set; }
        #endregion

        public class ExcelTrabs
        {
            public string A { get; set; }
            public string B { get; set; }
            public string C { get; set; }
            public string D { get; set; }
            public DateTime E { get; set; }
            public int F { get; set; }
            public string G { get; set; }
            public string H { get; set; }
            public string I { get; set; }
            public string J { get; set; }
            public string K { get; set; }
            public string L { get; set; }
            public string M { get; set; }
            public string N { get; set; }
            public string O { get; set; }
            public string P { get; set; }
            public string Q { get; set; }
            public string R { get; set; }
            public string S { get; set; }
            public string T { get; set; }
            public string U { get; set; }
            public DateTime V { get; set; }
            public DateTime W { get; set; }
            public string X { get; set; }
            public string Y { get; set; }
            public string Z { get; set; }
            public string AA { get; set; }
            public string AB { get; set; }
            public string AC { get; set; }
            public string AD { get; set; }
            public string AE { get; set; }
        }
        public class TrabajadoresCPCodNom
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string ApellidosYNombre { get; set; }
            public string Nombre { get; set; }
            public int Trat { get; set; }
            public string TratPortal { get; set; }
            public string Director { get; set; }
            public string Empresa { get; set; }
            public DateTime FechaDesde { get; set; }
            public DateTime FechaHasta { get; set; }
            public string Comoper { get; set; }
        }

        private ManagerNomina MNom = new ManagerNomina();


        private string comandoselect =
                             "select distinct isnull(p_trabajadores.id, '-1') id, isnull(c_trabajadores.empresa_id, '-1') empr_id, isnull(c_trabajadores.id, '-1') trab_id, " +
                             "c_trabajadores.codigo,isnull(p_trabajadores.tarj, '-1') tarj, isnull(p_trabajadores.vers, '-1') vers, isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') APELLIDOS," +
                             "c_trabajadores.nombre,isnull(p_trabajadores.cale_id, '-1') cale_id,  " +
                             "isnull(p_trabajadores.trat, '-1') trat, isnull(p_trabajadores.inco_id, '-1') inco_id, isnull(p_trabajadores.dvac, '-1') dvac, " +
                             "isnull(p_trabajadores.dva2, '-1') dva2, isnull(p_trabajadores.dva3, '-1') dva3, isnull(p_trabajadores.dva4, '-1') dva4, isnull(p_trabajadores.inc1_id, '-1') inc1_id,  " +
                             "isnull(p_trabajadores.val1, '-1') val1, isnull(p_trabajadores.baj1, '-1') baj1, isnull(p_trabajadores.inc2_id, '-1') inc2_id, " +
                             "isnull(p_trabajadores.val2, '-1') val2, isnull(p_trabajadores.baj2, '-1') baj2, isnull(p_trabajadores.inc3_id, '-1') inc3_id, isnull(p_trabajadores.val3, '-1') val3, isnull(p_trabajadores.baj3, '-1') baj3,  " +
                             "isnull(p_trabajadores.inc4_id, '-1') inc4_id, isnull(p_trabajadores.val4, '-1') val4, isnull(p_trabajadores.baj4, '-1') baj4, isnull(p_trabajadores.inc5_id, '-1') inc5_id, " +
                             "isnull(p_trabajadores.val5, '-1') val5, isnull(p_trabajadores.baj5, '-1') baj5, isnull(p_trabajadores.inc6_id, '-1') inc6_id, isnull(p_trabajadores.val6, '-1') val6,  " +
                             "isnull(p_trabajadores.baj6, '-1') baj6, isnull(p_trabajadores.maut, '-1') maut, isnull(p_trabajadores.pano, '-1') pano, isnull(p_trabajadores.coi1_id, '-1') coi1_id, " +
                             "isnull(p_trabajadores.aci1, '-1') aci1, isnull(p_trabajadores.coi2_id, '-1') coi2_id, isnull(p_trabajadores.aci2, '-1') aci2, isnull(p_trabajadores.coi3_id, '-1') coi3_id,  " +
                             "isnull(p_trabajadores.aci3, '-1') aci3, isnull(p_trabajadores.coi4_id, '-1') coi4_id, isnull(p_trabajadores.aci4, '-1') aci4, isnull(p_trabajadores.soci, '-1') soci, " +
                             "isnull(p_trabajadores.coi5_id, '-1') coi5_id, isnull(p_trabajadores.aci5, '-1') aci5, isnull(p_trabajadores.coi6_id, '-1') coi6_id, isnull(p_trabajadores.aci6, '-1') aci6,  " +
                             "isnull(p_trabajadores.coi7_id, '-1') coi7_id, isnull(p_trabajadores.aci7, '-1') aci7, isnull(p_trabajadores.coi8_id, '-1') coi8_id, isnull(p_trabajadores.aci8, '-1') aci8, " +
                             "isnull(p_trabajadores.coi9_id, '-1') coi9_id, isnull(p_trabajadores.aci9, '-1') aci9, isnull(p_trabajadores.coi0_id, '-1') coi0_id, isnull(p_trabajadores.aci0, '-1') aci0,  " +
                             "isnull(p_trabajadores.des1, '-1') des1, isnull(p_trabajadores.des2, '-1') des2, isnull(p_trabajadores.des3, '-1') des3, isnull(p_trabajadores.des4, '-1') des4, " +
                             "isnull(p_trabajadores.des5, '-1') des5, isnull(p_trabajadores.des6, '-1') des6, isnull(p_trabajadores.des7, '-1') des7, isnull(p_trabajadores.des8, '-1') des8, isnull(p_trabajadores.des9, '-1') des9,  " +
                             "isnull(p_trabajadores.des0, '-1') des0, isnull(p_trabajadores.acb1, '-1') acb1, isnull(p_trabajadores.tib1, '-1') tib1, isnull(p_trabajadores.acb2, '-1') acb2, " +
                             "isnull(p_trabajadores.tib2, '-1') tib2, isnull(p_trabajadores.acb3, '-1') acb3, isnull(p_trabajadores.tib3, '-1') tib3, isnull(p_trabajadores.enb1, '-1') enb1, isnull(p_trabajadores.tib4, '-1') tib4,  " +
                             "isnull(p_trabajadores.enb2, '-1') enb2, isnull(p_trabajadores.tib5, '-1') tib5, isnull(p_trabajadores.enb3, '-1') enb3, isnull(p_trabajadores.tib6, '-1') tib6, " +
                             "isnull(p_trabajadores.mab1, '-1') mab1, isnull(p_trabajadores.tib7, '-1') tib7, isnull(p_trabajadores.mab2, '-1') mab2, isnull(p_trabajadores.tib8, '-1') tib8, isnull(p_trabajadores.mab3, '-1') mab3,  " +
                             "isnull(p_trabajadores.tib9, '-1') tib9, isnull(p_trabajadores.inc7_id, '-1') inc7_id, isnull(p_trabajadores.val7, '-1') val7, isnull(p_trabajadores.baj7, '-1') baj7, " +
                             "isnull(p_trabajadores.inc8_id, '-1') inc8_id, isnull(p_trabajadores.val8, '-1') val8, isnull(p_trabajadores.baj8, '-1') baj8, isnull(p_trabajadores.inc9_id, '-1') inc9_id,  " +
                             "isnull(p_trabajadores.val9, '-1') val9, isnull(p_trabajadores.baj9, '-1') baj9, isnull(p_trabajadores.in10_id, '-1') in10_id, isnull(p_trabajadores.va10, '-1') va10, " +
                             "isnull(p_trabajadores.ba10, '-1') ba10, isnull(p_trabajadores.in11_id, '-1') in11_id, isnull(p_trabajadores.va11, '-1') va11, isnull(p_trabajadores.ba11, '-1') ba11, isnull(p_trabajadores.in12_id, '-1') in12_id,  " +
                             "isnull(p_trabajadores.va12, '-1') va12, isnull(p_trabajadores.ba12, '-1') ba12, isnull(p_trabajadores.in13_id, '-1') in13_id, isnull(p_trabajadores.va13, '-1') va13, " +
                             "isnull(p_trabajadores.ba13, '-1') ba13, isnull(p_trabajadores.in14_id, '-1') in14_id, isnull(p_trabajadores.va14, '-1') va14, isnull(p_trabajadores.ba14, '-1') ba14, isnull(p_trabajadores.in15_id, '-1') in15_id,  " +
                             "isnull(p_trabajadores.va15, '-1') va15, isnull(p_trabajadores.ba15, '-1') ba15, isnull(p_trabajadores.in16_id, '-1') in16_id, isnull(p_trabajadores.va16, '-1') va16, isnull(p_trabajadores.ba16, '-1') ba16, " +
                             "isnull(p_trabajadores.in17_id, '-1') in17_id, isnull(p_trabajadores.va17, '-1') va17, isnull(p_trabajadores.ba17, '-1') ba17, isnull(p_trabajadores.in18_id, '-1') in18_id,  " +
                             "isnull(p_trabajadores.va18, '-1') va18, isnull(p_trabajadores.ba18, '-1') ba18, isnull(p_trabajadores.in19_id, '-1') in19_id, isnull(p_trabajadores.va19, '-1') va19, " +
                             "isnull(p_trabajadores.ba19, '-1') ba19, isnull(p_trabajadores.in20_id, '-1') in20_id, isnull(p_trabajadores.va20, '-1') va20, isnull(p_trabajadores.ba20, '-1') ba20, isnull(p_trabajadores.ctr1, '-1') ctr1,  " +
                             "isnull(p_trabajadores.ctr2, '-1') ctr2, isnull(p_trabajadores.ctr3, '-1') ctr3, isnull(p_trabajadores.ctr4, '-1') ctr4, isnull(p_trabajadores.ctr5, '-1') ctr5, isnull(p_trabajadores.ctr6, '-1') ctr6, " +
                             "isnull(p_trabajadores.ctr7, '-1') ctr7, isnull(p_trabajadores.ctr8, '-1') ctr8, isnull(p_trabajadores.ctr9, '-1') ctr9, isnull(p_trabajadores.ctr0, '-1') ctr0, isnull(p_trabajadores.grc0, '-1') grc0,  " +
                             "p_trabajadores.fcre, p_trabajadores.ftde, p_trabajadores.ftha, p_trabajadores.fvai, isnull(p_trabajadores.code, '-1') code, " +
                             "isnull(p_trabajadores.gruh_id, '-1') gruh_id, isnull(p_trabajadores.tar2, '-1') tar2, isnull(p_horariosgruposcab.codi,'0') gruhcodigo, isnull(p_horariosgruposcab.descr,'') gruhnombre, " +
                             "isnull(p_trabajadores.pomo, '-1') pomo, p_trabajadores.fbaj, isnull(p_trabajadores.maob, '-1') maob, isnull(p_trabajadores.per1_id, '-1') per1_id, " +
                             "isnull(p_trabajadores.pofi, '-1') pofi, p_trabajadores.mepo, isnull(p_trabajadores.mail, '-1') mail, " +
                             "isnull(p_trabajadores.eraf, '-1') eraf, isnull(p_trabajadores.foho_id, '-1') foho_id,  " +
                             "isnull(p_trabajadores.fohm_id, '-1') fohm_id, isnull(p_trabajadores.fohx_id, '-1') fohx_id, isnull(p_trabajadores.fohj_id, '-1') fohj_id, isnull(p_trabajadores.fohv_id, '-1') fohv_id, " +
                             "isnull(p_trabajadores.fohs_id, '-1') fohs_id, isnull(p_trabajadores.fohd_id, '-1') fohd_id, isnull(p_trabajadores.fcdi, '-1') fcdi, isnull(p_trabajadores.rele, '-1') rele,  " +
                             "isnull(p_trabajadores.hoex, '-1') hoex, " +
                             "p_trabajadores.dfhe, p_trabajadores.hfhe, p_trabajadores.nuhe, p_trabajadores.Hhcu, p_trabajadores.dicu, p_trabajadores.tienehuella,p_trabajadores.FicharMovil,p_trabajadores.AjustarPlan, p_trabajadores.FicharMovilGeo,p_trabajadores.completarmarcajes, " +
                             "p_trabajadores.JRedu,p_trabajadores.TryOut,p_trabajadores.foma,p_trabajadores.canarias,isnull(p_trabajadores.tegr_id, -1) tegr_id,isnull(p_terminalesgruposcab.nombre,'') tegrNombre, " +
                             "isnull(p_trabajadores.instalacion_id, '-1') instalacion_id,  " +

                             "c_empresas.id IDAEMPRESAS,c_empresas.empresa CODEMPRESA, c_empresas.razonsocial, " +

                             "c_trabajadores.id,c_trabajadores.empresa_id,c_trabajadores.codigo CODTRABAJADOR, " +
                             "c_trabajadores.apellido1,c_trabajadores.apellido2,c_trabajadores.nombre, " +
                             "c_trabajadores.fechanaci,c_trabajadores.Sexo,c_trabajadores.identificacion_id,c_trabajadores.dni,isnull(c_trabajadores.clavedomi_id,0) clavedomi_id, " +
                             "c_trabajadores.domicilio,c_trabajadores.numero,c_trabajadores.letra, " +
                             "c_trabajadores.piso,c_trabajadores.mano,c_trabajadores.cpostal, " +
                             "isnull(c_trabajadores.poblacion_id,1) poblacion_id,isnull(c_trabajadores.provincia_id,1) provincia_id,isnull(c_trabajadores.pais_id,1) pais_id, isnull(c_provincia.nombre,'') provincianombre, isnull(c_localidades.nombre,'') poblacionnombre," +
                             "c_trabajadores.telf1,c_trabajadores.telf2,c_trabajadores.email,isnull(c_trabajadores.imagen,'no_image.png') imagen, " +
                             "isnull(c_trabajadores.div1_id,1) div1_id,isnull(c_trabajadores.div2_id,1) div2_id,isnull(c_trabajadores.div3_id,1) div3_id,isnull(c_trabajadores.div4_id,1) div4_id,isnull(c_trabajadores.unli_id,1) unli_id," +
                             "c_trabajadores.email2, isnull(c_trabajadores.contrasenapdf,'') contrasenapdf, " +
                             "isnull(c_trabajadores.ccprov,'') ccprov,isnull(c_trabajadores.cccuenta,'') cccuenta,isnull(c_trabajadores.ccdigi,'') ccdigi," +
                             "isnull(c_trabajadores.estcivil,'') estcivil,isnull(c_trabajadores.hijoshac,0) hijoshac,isnull(c_trabajadores.tpretencion,0) tpretencion, " +
                             "isnull(c_trabajadores.PuedeComunicar,'N') puedecomunicar, isnull(c_trabajadores.PuedeElegirResp,'N') puedeelegirresp,isnull(c_trabajadores.TratPortal,'N') TratPortal," +
                             "isnull(c_trabajadores.Director,'N') Director," +

                             "isnull(c_trabajadores.expt_id,1) expt_id, isnull(c_trabajadores.exti,0) exti, isnull(c_trabajadores.exco,0) exco," +
                             "c_trabajadores.exfd, c_trabajadores.exfh, c_trabajadores.exfb,  " +
                             "isnull(c_trabajadores.telfempr,'') telfempr,isnull(c_trabajadores.telfemer,'') telfemer,isnull(c_trabajadores.carnet,'N') carnet,isnull(c_trabajadores.pasapo,'N') pasapo, " +
                             "c_trabajadores.fechacarnet,c_trabajadores.fechapasapo,isnull(c_trabajadores.comoper,'N') comoper, " +
                             "isnull(cgr8.codigo,'') excodpuesto, isnull(cgr8.nombre,'') exdescpuesto," +

                             "isnull(canarias,'N') canarias, isnull(p_trabajadores.tegr_id, -1) tegr_id,isnull(p_terminalesgruposcab.nombre,'') tegrNombre, " +

                             "c_trabajadores.instalacionemp_id,c_trabajadores.instalacioncent_id,c_trabajadores.instalaciongrup_id, " +
                             "isnull(a_logines.menu_id, -1) menu_id, " +
                             "isnull(a_logines.menurh_id, -1) menumovil_id, " +
                             "t_maestropuestos.codigo codigopuesto, " +
                             "t_maestropuestos.nombre nombrepuesto, " +
                             "p_turnosmaestros.bdsi, p_turnosmaestros.nodisi, " +
                             "isnull(cgd1.codigo,'-1') div1cod, isnull(cgd1.nombre,'') div1nom, " +
                             "isnull(cgd2.codigo,'-1') div2cod, isnull(cgd2.nombre,'') div2nom," +
                             "isnull(cgd3.codigo,'-1') div3cod, isnull(cgd3.nombre,'') div3nom," +
                             "isnull(cgd4.codigo,'-1') div4cod, isnull(cgd4.nombre,'') div4nom, " +

                             "CASE WHEN c_trabajadores.fechanaci IS NULL THEN 0 " +
                             "ELSE " +
                             "DATEDIFF(YEAR, c_trabajadores.fechanaci, GETDATE()) - CASE WHEN MONTH(c_trabajadores.fechanaci) > MONTH(GETDATE()) OR (MONTH(c_trabajadores.fechanaci) = MONTH(GETDATE()) AND DAY(c_trabajadores.fechanaci) > DAY(GETDATE())) THEN 1 ELSE 0 END END AS EDAD " +

                             "from c_trabajadores ";
        private string comandoselectSinDatosDePuesto =
                             "select distinct isnull(p_trabajadores.id, '-1') id, isnull(c_trabajadores.empresa_id, '-1') empr_id, isnull(c_trabajadores.id, '-1') trab_id, " +
                             "c_trabajadores.codigo,isnull(p_trabajadores.tarj, '-1') tarj, isnull(p_trabajadores.vers, '-1') vers, isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') APELLIDOS," +
                             "c_trabajadores.nombre,isnull(p_trabajadores.cale_id, '-1') cale_id,  " +
                             "isnull(p_trabajadores.trat, '-1') trat, isnull(p_trabajadores.inco_id, '-1') inco_id, isnull(p_trabajadores.dvac, '-1') dvac, " +
                             "isnull(p_trabajadores.dva2, '-1') dva2, isnull(p_trabajadores.dva3, '-1') dva3, isnull(p_trabajadores.dva4, '-1') dva4, isnull(p_trabajadores.inc1_id, '-1') inc1_id,  " +
                             "isnull(p_trabajadores.val1, '-1') val1, isnull(p_trabajadores.baj1, '-1') baj1, isnull(p_trabajadores.inc2_id, '-1') inc2_id, " +
                             "isnull(p_trabajadores.val2, '-1') val2, isnull(p_trabajadores.baj2, '-1') baj2, isnull(p_trabajadores.inc3_id, '-1') inc3_id, isnull(p_trabajadores.val3, '-1') val3, isnull(p_trabajadores.baj3, '-1') baj3,  " +
                             "isnull(p_trabajadores.inc4_id, '-1') inc4_id, isnull(p_trabajadores.val4, '-1') val4, isnull(p_trabajadores.baj4, '-1') baj4, isnull(p_trabajadores.inc5_id, '-1') inc5_id, " +
                             "isnull(p_trabajadores.val5, '-1') val5, isnull(p_trabajadores.baj5, '-1') baj5, isnull(p_trabajadores.inc6_id, '-1') inc6_id, isnull(p_trabajadores.val6, '-1') val6,  " +
                             "isnull(p_trabajadores.baj6, '-1') baj6, isnull(p_trabajadores.maut, '-1') maut, isnull(p_trabajadores.pano, '-1') pano, isnull(p_trabajadores.coi1_id, '-1') coi1_id, " +
                             "isnull(p_trabajadores.aci1, '-1') aci1, isnull(p_trabajadores.coi2_id, '-1') coi2_id, isnull(p_trabajadores.aci2, '-1') aci2, isnull(p_trabajadores.coi3_id, '-1') coi3_id,  " +
                             "isnull(p_trabajadores.aci3, '-1') aci3, isnull(p_trabajadores.coi4_id, '-1') coi4_id, isnull(p_trabajadores.aci4, '-1') aci4, isnull(p_trabajadores.soci, '-1') soci, " +
                             "isnull(p_trabajadores.coi5_id, '-1') coi5_id, isnull(p_trabajadores.aci5, '-1') aci5, isnull(p_trabajadores.coi6_id, '-1') coi6_id, isnull(p_trabajadores.aci6, '-1') aci6,  " +
                             "isnull(p_trabajadores.coi7_id, '-1') coi7_id, isnull(p_trabajadores.aci7, '-1') aci7, isnull(p_trabajadores.coi8_id, '-1') coi8_id, isnull(p_trabajadores.aci8, '-1') aci8, " +
                             "isnull(p_trabajadores.coi9_id, '-1') coi9_id, isnull(p_trabajadores.aci9, '-1') aci9, isnull(p_trabajadores.coi0_id, '-1') coi0_id, isnull(p_trabajadores.aci0, '-1') aci0,  " +
                             "isnull(p_trabajadores.des1, '-1') des1, isnull(p_trabajadores.des2, '-1') des2, isnull(p_trabajadores.des3, '-1') des3, isnull(p_trabajadores.des4, '-1') des4, " +
                             "isnull(p_trabajadores.des5, '-1') des5, isnull(p_trabajadores.des6, '-1') des6, isnull(p_trabajadores.des7, '-1') des7, isnull(p_trabajadores.des8, '-1') des8, isnull(p_trabajadores.des9, '-1') des9,  " +
                             "isnull(p_trabajadores.des0, '-1') des0, isnull(p_trabajadores.acb1, '-1') acb1, isnull(p_trabajadores.tib1, '-1') tib1, isnull(p_trabajadores.acb2, '-1') acb2, " +
                             "isnull(p_trabajadores.tib2, '-1') tib2, isnull(p_trabajadores.acb3, '-1') acb3, isnull(p_trabajadores.tib3, '-1') tib3, isnull(p_trabajadores.enb1, '-1') enb1, isnull(p_trabajadores.tib4, '-1') tib4,  " +
                             "isnull(p_trabajadores.enb2, '-1') enb2, isnull(p_trabajadores.tib5, '-1') tib5, isnull(p_trabajadores.enb3, '-1') enb3, isnull(p_trabajadores.tib6, '-1') tib6, " +
                             "isnull(p_trabajadores.mab1, '-1') mab1, isnull(p_trabajadores.tib7, '-1') tib7, isnull(p_trabajadores.mab2, '-1') mab2, isnull(p_trabajadores.tib8, '-1') tib8, isnull(p_trabajadores.mab3, '-1') mab3,  " +
                             "isnull(p_trabajadores.tib9, '-1') tib9, isnull(p_trabajadores.inc7_id, '-1') inc7_id, isnull(p_trabajadores.val7, '-1') val7, isnull(p_trabajadores.baj7, '-1') baj7, " +
                             "isnull(p_trabajadores.inc8_id, '-1') inc8_id, isnull(p_trabajadores.val8, '-1') val8, isnull(p_trabajadores.baj8, '-1') baj8, isnull(p_trabajadores.inc9_id, '-1') inc9_id,  " +
                             "isnull(p_trabajadores.val9, '-1') val9, isnull(p_trabajadores.baj9, '-1') baj9, isnull(p_trabajadores.in10_id, '-1') in10_id, isnull(p_trabajadores.va10, '-1') va10, " +
                             "isnull(p_trabajadores.ba10, '-1') ba10, isnull(p_trabajadores.in11_id, '-1') in11_id, isnull(p_trabajadores.va11, '-1') va11, isnull(p_trabajadores.ba11, '-1') ba11, isnull(p_trabajadores.in12_id, '-1') in12_id,  " +
                             "isnull(p_trabajadores.va12, '-1') va12, isnull(p_trabajadores.ba12, '-1') ba12, isnull(p_trabajadores.in13_id, '-1') in13_id, isnull(p_trabajadores.va13, '-1') va13, " +
                             "isnull(p_trabajadores.ba13, '-1') ba13, isnull(p_trabajadores.in14_id, '-1') in14_id, isnull(p_trabajadores.va14, '-1') va14, isnull(p_trabajadores.ba14, '-1') ba14, isnull(p_trabajadores.in15_id, '-1') in15_id,  " +
                             "isnull(p_trabajadores.va15, '-1') va15, isnull(p_trabajadores.ba15, '-1') ba15, isnull(p_trabajadores.in16_id, '-1') in16_id, isnull(p_trabajadores.va16, '-1') va16, isnull(p_trabajadores.ba16, '-1') ba16, " +
                             "isnull(p_trabajadores.in17_id, '-1') in17_id, isnull(p_trabajadores.va17, '-1') va17, isnull(p_trabajadores.ba17, '-1') ba17, isnull(p_trabajadores.in18_id, '-1') in18_id,  " +
                             "isnull(p_trabajadores.va18, '-1') va18, isnull(p_trabajadores.ba18, '-1') ba18, isnull(p_trabajadores.in19_id, '-1') in19_id, isnull(p_trabajadores.va19, '-1') va19, " +
                             "isnull(p_trabajadores.ba19, '-1') ba19, isnull(p_trabajadores.in20_id, '-1') in20_id, isnull(p_trabajadores.va20, '-1') va20, isnull(p_trabajadores.ba20, '-1') ba20, isnull(p_trabajadores.ctr1, '-1') ctr1,  " +
                             "isnull(p_trabajadores.ctr2, '-1') ctr2, isnull(p_trabajadores.ctr3, '-1') ctr3, isnull(p_trabajadores.ctr4, '-1') ctr4, isnull(p_trabajadores.ctr5, '-1') ctr5, isnull(p_trabajadores.ctr6, '-1') ctr6, " +
                             "isnull(p_trabajadores.ctr7, '-1') ctr7, isnull(p_trabajadores.ctr8, '-1') ctr8, isnull(p_trabajadores.ctr9, '-1') ctr9, isnull(p_trabajadores.ctr0, '-1') ctr0, isnull(p_trabajadores.grc0, '-1') grc0,  " +
                             "p_trabajadores.fcre, p_trabajadores.ftde, p_trabajadores.ftha, p_trabajadores.fvai, isnull(p_trabajadores.code, '-1') code, " +
                             "isnull(p_trabajadores.gruh_id, '-1') gruh_id, isnull(p_trabajadores.tar2, '-1') tar2, isnull(p_horariosgruposcab.codi,'0') gruhcodigo, isnull(p_horariosgruposcab.descr,'') gruhnombre, " +
                             "isnull(p_trabajadores.pomo, '-1') pomo, p_trabajadores.fbaj, isnull(p_trabajadores.maob, '-1') maob, isnull(p_trabajadores.per1_id, '-1') per1_id, " +
                             "isnull(p_trabajadores.pofi, '-1') pofi, p_trabajadores.mepo, isnull(p_trabajadores.mail, '-1') mail, " +
                             "isnull(p_trabajadores.eraf, '-1') eraf, isnull(p_trabajadores.foho_id, '-1') foho_id,  " +
                             "isnull(p_trabajadores.fohm_id, '-1') fohm_id, isnull(p_trabajadores.fohx_id, '-1') fohx_id, isnull(p_trabajadores.fohj_id, '-1') fohj_id, isnull(p_trabajadores.fohv_id, '-1') fohv_id, " +
                             "isnull(p_trabajadores.fohs_id, '-1') fohs_id, isnull(p_trabajadores.fohd_id, '-1') fohd_id, isnull(p_trabajadores.fcdi, '-1') fcdi, isnull(p_trabajadores.rele, '-1') rele,  " +
                             "isnull(p_trabajadores.hoex, '-1') hoex, " +
                             "p_trabajadores.dfhe, p_trabajadores.hfhe, p_trabajadores.nuhe, p_trabajadores.Hhcu, p_trabajadores.dicu, p_trabajadores.tienehuella,p_trabajadores.FicharMovil,p_trabajadores.AjustarPlan, p_trabajadores.FicharMovilGeo,p_trabajadores.completarmarcajes, " +
                             "p_trabajadores.JRedu,p_trabajadores.TryOut,p_trabajadores.foma,p_trabajadores.canarias,isnull(p_trabajadores.tegr_id, -1) tegr_id,isnull(p_terminalesgruposcab.nombre,'') tegrNombre, " +
                             "isnull(p_trabajadores.instalacion_id, '-1') instalacion_id,  " +

                             "c_empresas.id IDAEMPRESAS,c_empresas.empresa CODEMPRESA, c_empresas.razonsocial, " +

                             "c_trabajadores.id,c_trabajadores.empresa_id,c_trabajadores.codigo CODTRABAJADOR, " +
                             "c_trabajadores.apellido1,c_trabajadores.apellido2,c_trabajadores.nombre, " +
                             "c_trabajadores.fechanaci,c_trabajadores.Sexo,c_trabajadores.identificacion_id,c_trabajadores.dni,isnull(c_trabajadores.clavedomi_id,0) clavedomi_id, " +
                             "c_trabajadores.domicilio,c_trabajadores.numero,c_trabajadores.letra, " +
                             "c_trabajadores.piso,c_trabajadores.mano,c_trabajadores.cpostal, " +
                             "isnull(c_trabajadores.poblacion_id,1) poblacion_id,isnull(c_trabajadores.provincia_id,1) provincia_id,isnull(c_trabajadores.pais_id,1) pais_id, isnull(c_provincia.nombre,'') provincianombre, isnull(c_localidades.nombre,'') poblacionnombre, " +
                             "c_trabajadores.telf1,c_trabajadores.telf2,c_trabajadores.email,isnull(c_trabajadores.imagen,'no_image.png') imagen, " +
                             "isnull(c_trabajadores.div1_id,1) div1_id,isnull(c_trabajadores.div2_id,1) div2_id,isnull(c_trabajadores.div3_id,1) div3_id,isnull(c_trabajadores.div4_id,1) div4_id,isnull(c_trabajadores.unli_id,1) unli_id," +
                             "c_trabajadores.email2, isnull(c_trabajadores.contrasenapdf,'') contrasenapdf, " +
                             "isnull(c_trabajadores.ccprov,'') ccprov,isnull(c_trabajadores.cccuenta,'') cccuenta,isnull(c_trabajadores.ccdigi,'') ccdigi," +
                             "isnull(c_trabajadores.estcivil,'') estcivil,isnull(c_trabajadores.hijoshac,0) hijoshac,isnull(c_trabajadores.tpretencion,0) tpretencion, " +
                             "isnull(c_trabajadores.PuedeComunicar,'N') puedecomunicar, isnull(c_trabajadores.PuedeElegirResp,'N') puedeelegirresp,isnull(c_trabajadores.TratPortal,'N') TratPortal," +
                             "isnull(c_trabajadores.Director,'N') Director," +

                             "isnull(c_trabajadores.expt_id,1) expt_id, isnull(c_trabajadores.exti,0) exti, isnull(c_trabajadores.exco,0) exco," +
                             "c_trabajadores.exfd, c_trabajadores.exfh, c_trabajadores.exfb,  " +
                             "isnull(c_trabajadores.telfempr,'') telfempr,isnull(c_trabajadores.telfemer,'') telfemer,isnull(c_trabajadores.carnet,'N') carnet,isnull(c_trabajadores.pasapo,'N') pasapo, " +
                             "c_trabajadores.fechacarnet,c_trabajadores.fechapasapo,isnull(c_trabajadores.comoper,'N') comoper, " +
                             "isnull(cgr8.codigo,'') excodpuesto, isnull(cgr8.nombre,'') exdescpuesto," +

                             "isnull(canarias,'N') canarias, isnull(p_trabajadores.tegr_id, -1) tegr_id,isnull(p_terminalesgruposcab.nombre,'') tegrNombre, " +

                             "c_trabajadores.instalacionemp_id,c_trabajadores.instalacioncent_id,c_trabajadores.instalaciongrup_id, " +
                             "isnull(a_logines.menu_id, -1) menu_id, " +
                             "isnull(a_logines.menurh_id, -1) menumovil_id, " +

                             "'' codigopuesto, " +
                             "'' nombrepuesto, " +

                             "p_turnosmaestros.bdsi, p_turnosmaestros.nodisi, " +
                             "isnull(cgd1.codigo,'-1') div1cod, isnull(cgd1.nombre,'') div1nom, " +
                             "isnull(cgd2.codigo,'-1') div2cod, isnull(cgd2.nombre,'') div2nom," +
                             "isnull(cgd3.codigo,'-1') div3cod, isnull(cgd3.nombre,'') div3nom," +
                             "isnull(cgd4.codigo,'-1') div4cod, isnull(cgd4.nombre,'') div4nom, " +

                             "CASE WHEN c_trabajadores.fechanaci IS NULL THEN 0 " +
                             "ELSE " +
                             "DATEDIFF(YEAR, c_trabajadores.fechanaci, GETDATE()) - CASE WHEN MONTH(c_trabajadores.fechanaci) > MONTH(GETDATE()) OR (MONTH(c_trabajadores.fechanaci) = MONTH(GETDATE()) AND DAY(c_trabajadores.fechanaci) > DAY(GETDATE())) THEN 1 ELSE 0 END END AS EDAD " +


                             "from c_trabajadores ";

        public void ActualizarMaestroTrabajadoresCP(ManagerNomina _mn, TrabajadoresCP R, string Tipo, int _esteiddetrabajador, int _estaempresaAmenabar)
        {
            if (R.Imagen == null) { R.Imagen = ""; }
            if (R.Email2 == null) { R.Email2 = ""; }
            if (R.CCprov == null) { R.CCprov = ""; }
            if (R.CCCuenta == null) { R.CCCuenta = ""; }
            if (R.CCdigi == null) { R.CCdigi = ""; }
            if (R.EstCivil == null) { R.EstCivil = ""; }
            if (R.PuedeElegirResp == null) { R.PuedeElegirResp = "N"; }
            if (R.TratPortal == null) { R.TratPortal = "N"; }
            if (R.Director == null) { R.Director = "N"; }
            if (R.Contrasenapdf == null) { R.Contrasenapdf = ""; }
            if (R.PdfContrasena == null) { R.PdfContrasena = ""; }
            if (R.FtdeStr.ToUpper() == "NULL") { R.FtdeStr = ""; }
            if (R.FthaStr.ToUpper() == "NULL") { R.FthaStr = ""; }
            if (R.DfheStr.ToUpper() == "NULL") { R.DfheStr = ""; }
            if (R.HfheStr.ToUpper() == "NULL") { R.HfheStr = ""; }
            if (R.FechaCarnetStr.ToUpper() == "NULL") { R.FechaCarnetStr = ""; }
            if (R.FechaPasapoStr.ToUpper() == "NULL") { R.FechaPasapoStr = ""; }
            if (R.Comoper == null) { R.Comoper = "N"; }
            string sql1 = "";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);

            // Cambios en c_trabajadores //////////////////////////////
            switch (Tipo)
            {
                case "CRE":
                    {
                        sql1 = "INSERT INTO c_trabajadores " +
                               "(empresa_id,codigo,apellido1,apellido2,nombre,fechanaci,Sexo,identificacion_id,dni, " +
                               "clavedomi_id,domicilio,numero,letra,piso,mano,cpostal,poblacion_id," +
                               "provincia_id,pais_id,telf1,telf2,email,imagen," +
                               "div1_id,div2_id,div3_id,div4_id,unli_id,email2, contrasenapdf, " +
                               "expt_id, exti , exfd , exfh , exfb, exco, " +
                               "ccprov,cccuenta,ccdigi,estcivil,hijoshac,tpretencion,puedecomunicar,puedeelegirresp,TratPortal,Director," +
                               "telfempr,telfemer,carnet,pasapo,fechacarnet,fechapasapo,comoper," +
                               "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                               "values " +
                               "(@empresa_id,@codigo,@apellido1,@apellido2,@nombre,@fechanaci,@Sexo,@identificacion_id,@dni, " +
                               "@clavedomi_id,@domicilio,@numero,@letra,@piso,@mano,@cpostal,@poblacion_id," +
                               "@provincia_id,@pais_id,@telf1,@telf2,@email,@imagen," +
                               "@div1_id,@div2_id,@div3_id,@div4_id,@unli_id,@email2, @contrasenapdf, " +
                               "@expt_id, @exti , @exfd , @exfh , @exfb, @exco, " +
                               "@ccprov,@cccuenta,@ccdigi,@estcivil,@hijoshac,@tpretencion,@puedecomunicar, @puedeelegirresp, @TratPortal, @Director," +
                               "@telfempr,@telfemer,@carnet,@pasapo,@fechacarnet,@fechapasapo,@comoper," +
                               "@instalacion_id,@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id ) ";
                        break;
                    }
                case "MOD":
                    {
                        sql1 = "UPDATE c_trabajadores " +
                               "set apellido1          = @apellido1, " +
                               "apellido2          = @apellido2, " +
                               "nombre             = @nombre, " +
                               "codigo             = @codigo, " +
                               "fechanaci          = @fechanaci, " +
                               "Sexo               = @Sexo, " +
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
                               "unli_id            = @unli_id, " +
                               "email2             = @email2, " +
                               "contrasenapdf      = @contrasenapdf, " +
                               "ccprov             = @ccprov, " +
                               "cccuenta           = @cccuenta, " +
                               "ccdigi             = @ccdigi, " +
                               "estcivil           = @estcivil, " +
                               "hijoshac           = @hijoshac, " +
                               "tpretencion        = @tpretencion, " +
                               "puedecomunicar     = @puedecomunicar, " +
                               "puedeelegirresp    = @puedeelegirresp, " +
                               "TratPortal         = @TratPortal, " +
                               "Director           = @Director, " +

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
                               "instalacionemp_id  = @instalacionemp_id, " +
                               "instalacioncent_id = @instalacioncent_id, " +
                               "instalaciongrup_id = @instalaciongrup_id " +
                               "WHERE id       = @trab_id and instalacion_id = @instalacion_id";
                        break;
                    }
            }

            SqlCommand cmd1 = new SqlCommand(sql1, Conexion);

            cmd1.Parameters.Add("@empresa_id           ", SqlDbType.Int);
            cmd1.Parameters.Add("@trab_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@codigo               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@apellido1            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@apellido2            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@nombre               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@fechanaci            ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@Sexo                 ", SqlDbType.VarChar);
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
            cmd1.Parameters.Add("@pais_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@telf1                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@telf2                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@email                ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@imagen               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@div1_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div2_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div3_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@div4_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@unli_id              ", SqlDbType.Int);
            cmd1.Parameters.Add("@email2               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@contrasenapdf        ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@ccprov               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@cccuenta             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@ccdigi               ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@estcivil             ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@hijoshac             ", SqlDbType.Int);
            cmd1.Parameters.Add("@tpretencion          ", SqlDbType.Decimal);
            cmd1.Parameters.Add("@puedecomunicar       ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@puedeelegirresp      ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@TratPortal           ", SqlDbType.VarChar);
            cmd1.Parameters.Add("@Director             ", SqlDbType.VarChar);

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
            cmd1.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
            cmd1.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);

            if (_estaempresaAmenabar > 0)
            {
                R.Empresa = _estaempresaAmenabar;
            }

            cmd1.Parameters["@empresa_id           "].Value = R.Empresa;
            cmd1.Parameters["@trab_id              "].Value = R.Trab_id;
            cmd1.Parameters["@codigo               "].Value = R.Codigo;
            cmd1.Parameters["@apellido1            "].Value = R.Apellido1;
            cmd1.Parameters["@apellido2            "].Value = R.Apellido2;
            cmd1.Parameters["@nombre               "].Value = R.Nombre;
            if (string.IsNullOrEmpty(R.FechaNacimientoStr)) { cmd1.Parameters["@fechanaci            "].Value = DBNull.Value; }
            else { cmd1.Parameters["@fechanaci            "].Value = R.FechaNacimientoStr; }
            cmd1.Parameters["@Sexo                 "].Value = R.Sexo;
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
            cmd1.Parameters["@div1_id              "].Value = R.Div1;
            cmd1.Parameters["@div2_id              "].Value = R.Div2;
            cmd1.Parameters["@div3_id              "].Value = R.Div3;
            cmd1.Parameters["@div4_id              "].Value = R.Div4;
            cmd1.Parameters["@unli_id              "].Value = R.Unli;
            cmd1.Parameters["@email2               "].Value = R.Email2;
            cmd1.Parameters["@contrasenapdf        "].Value = R.PdfContrasena;
            cmd1.Parameters["@ccprov               "].Value = R.CCprov;
            cmd1.Parameters["@cccuenta             "].Value = R.CCCuenta;
            cmd1.Parameters["@ccdigi               "].Value = R.CCdigi;
            cmd1.Parameters["@estcivil             "].Value = R.EstCivil;
            cmd1.Parameters["@hijoshac             "].Value = R.HijosHac;
            cmd1.Parameters["@tpretencion          "].Value = R.TpRetencion;
            cmd1.Parameters["@puedecomunicar       "].Value = R.PuedeComunicar;
            cmd1.Parameters["@puedeelegirresp      "].Value = R.PuedeElegirResp;
            cmd1.Parameters["@TratPortal           "].Value = R.TratPortal;
            cmd1.Parameters["@Director             "].Value = R.Director;
            cmd1.Parameters["@expt_id              "].Value = R.ExternoPuestoId;
            cmd1.Parameters["@exti                 "].Value = R.ExternoTipo;
            if (string.IsNullOrEmpty(R.ExternoFechaDesdeStr)) { cmd1.Parameters["@exfd                 "].Value = DBNull.Value; }
            else { cmd1.Parameters["@exfd                 "].Value = R.ExternoFechaDesdeStr; }
            if (string.IsNullOrEmpty(R.ExternoFechaHastaStr)) { cmd1.Parameters["@exfh                 "].Value = DBNull.Value; }
            else { cmd1.Parameters["@exfh                 "].Value = R.ExternoFechaHastaStr; }
            if (string.IsNullOrEmpty(R.ExternoFechaBajaStr)) { cmd1.Parameters["@exfb                 "].Value = DBNull.Value; }
            else { cmd1.Parameters["@exfb                 "].Value = R.ExternoFechaBajaStr; }

            cmd1.Parameters["@telfempr             "].Value = R.Telfempr;
            cmd1.Parameters["@telfemer             "].Value = R.Telfemer;
            cmd1.Parameters["@carnet               "].Value = R.Carnet;
            cmd1.Parameters["@pasapo               "].Value = R.Pasapo;
            cmd1.Parameters["@comoper              "].Value = R.Comoper;
            if (string.IsNullOrEmpty(R.FechaCarnetStr)) { cmd1.Parameters["@fechacarnet          "].Value = DBNull.Value; }
            else { cmd1.Parameters["@fechacarnet          "].Value = R.FechaCarnetStr; }
            if (string.IsNullOrEmpty(R.FechaPasapoStr)) { cmd1.Parameters["@fechapasapo          "].Value = DBNull.Value; }
            else { cmd1.Parameters["@fechapasapo          "].Value = R.FechaPasapoStr; }

            cmd1.Parameters["@exco                 "].Value = R.ExternoCosteHora;
            cmd1.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
            cmd1.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
            cmd1.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
            cmd1.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;

            // Solo ejecuta si no ha venido desde FichaUnica
            if (_esteiddetrabajador == -1)
            {
                Conexion.Open();
                cmd1.ExecuteNonQuery();
                Conexion.Close();
            }

            if (_estaempresaAmenabar > 0)
            {
                string _comando = "update c_trabajadores set empresa_id = '" + _estaempresaAmenabar + "' where id = " + R.Trab_id;
                SqlConnection Conexion1 = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion);
                Conexion1.Open();
                SqlCommand EstaInst1 = new SqlCommand(_comando, Conexion1);
                EstaInst1.ExecuteNonQuery();
                Conexion1.Close();
            }

            // Si tiene CP, cambios en p_trabajadores
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                // Cambios en p_trabajadores //////////////////////////////
                switch (Tipo)
                {
                    case "CRE":
                        {
                            if (_estaempresaAmenabar > 0)
                            {
                                R.Trab_id = this.GetIdTrabajadorAmenabar(_mn, _estaempresaAmenabar, R.Codigo);
                            }
                            else
                            {
                                R.Trab_id = this.GetIdTrabajadorAmenabar(_mn, _mn.login_datos.empresa_actual, R.Codigo);
                            }
                            // Si ha venido desde FichaUnica y viene con el id de trabajador creado
                            if (_esteiddetrabajador > 0)
                            {
                                R.Trab_id = _esteiddetrabajador;
                            }

                            sql1 = "INSERT INTO p_Trabajadores " +
                                   "(empr_id,trab_id,tarj,vers,cale_id, " +
                                   "trat,inco_id,dvac,dva2,dva3,dva4,inc1_id, " +
                                   "val1,baj1,inc2_id,val2,baj2,inc3_id,val3,baj3, " +
                                   "inc4_id,val4,baj4,inc5_id,val5,baj5,inc6_id,val6, " +
                                   "baj6,maut,pano,coi1_id,aci1,coi2_id,aci2,coi3_id, " +
                                   "aci3,coi4_id,aci4,soci,coi5_id,aci5,coi6_id,aci6, " +
                                   "coi7_id,aci7,coi8_id,aci8,coi9_id,aci9,coi0_id,aci0, " +
                                   "des1,des2,des3,des4,des5,des6,des7,des8,des9, " +
                                   "des0,acb1,tib1,acb2,tib2,acb3,tib3,enb1,tib4, " +
                                   "enb2,tib5,enb3,tib6,mab1,tib7,mab2,tib8,mab3, " +
                                   "tib9,inc7_id,val7,baj7,inc8_id,val8,baj8,inc9_id, " +
                                   "val9,baj9,in10_id,va10,ba10,in11_id,va11,ba11,in12_id, " +
                                   "va12,ba12,in13_id,va13,ba13,in14_id,va14,ba14,in15_id, " +
                                   "va15,ba15,in16_id,va16,ba16,in17_id,va17,ba17,in18_id, " +
                                   "va18,ba18,in19_id,va19,ba19,in20_id,va20,ba20,ctr1, " +
                                   "ctr2,ctr3,ctr4,ctr5,ctr6,ctr7,ctr8,ctr9,ctr0,grc0, " +
                                   "fcre,ftde,ftha,fvai,code,gruh_id,tar2, " +
                                   "pomo,fbaj,maob,per1_id,pofi,mepo,mail,eraf,foho_id, " +
                                   "fohm_id,fohx_id,fohj_id,fohv_id,fohs_id,fohd_id,fcdi,rele, " +
                                   "hoex,dfhe,hfhe,nuhe,Hhcu,dicu,tienehuella,FicharMovil,AjustarPlan,FicharMovilGeo,completarmarcajes,jredu,tryout,foma,canarias,tegr_id, " +
                                   "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                                   "values " +
                                   "(@empr_id,@trab_id,@tarj,@vers,@cale_id, " +
                                   "@trat,@inco_id,@dvac,@dva2,@dva3,@dva4,@inc1_id, " +
                                   "@val1,@baj1,@inc2_id,@val2,@baj2,@inc3_id,@val3,@baj3, " +
                                   "@inc4_id,@val4,@baj4,@inc5_id,@val5,@baj5,@inc6_id,@val6, " +
                                   "@baj6,@maut,@pano,@coi1_id,@aci1,@coi2_id,@aci2,@coi3_id, " +
                                   "@aci3,@coi4_id,@aci4,@soci,@coi5_id,@aci5,@coi6_id,@aci6, " +
                                   "@coi7_id,@aci7,@coi8_id,@aci8,@coi9_id,@aci9,@coi0_id,@aci0, " +
                                   "@des1,@des2,@des3,@des4,@des5,@des6,@des7,@des8,@des9, " +
                                   "@des0,@acb1,@tib1,@acb2,@tib2,@acb3,@tib3,@enb1,@tib4, " +
                                   "@enb2,@tib5,@enb3,@tib6,@mab1,@tib7,@mab2,@tib8,@mab3, " +
                                   "@tib9,@inc7_id,@val7,@baj7,@inc8_id,@val8,@baj8,@inc9_id, " +
                                   "@val9,@baj9,@in10_id,@va10,@ba10,@in11_id,@va11,@ba11,@in12_id, " +
                                   "@va12,@ba12,@in13_id,@va13,@ba13,@in14_id,@va14,@ba14,@in15_id, " +
                                   "@va15,@ba15,@in16_id,@va16,@ba16,@in17_id,@va17,@ba17,@in18_id, " +
                                   "@va18,@ba18,@in19_id,@va19,@ba19,@in20_id,@va20,@ba20,@ctr1, " +
                                   "@ctr2,@ctr3,@ctr4,@ctr5,@ctr6,@ctr7,@ctr8,@ctr9,@ctr0,@grc0, " +
                                   "@fcre,@ftde,@ftha,@fvai,@code,@gruh_id,@tar2, " +
                                   "@pomo,@fbaj,@maob,@per1_id,@pofi,@mepo,@mail,@eraf,@foho_id, " +
                                   "@fohm_id,@fohx_id,@fohj_id,@fohv_id,@fohs_id,@fohd_id,@fcdi,@rele, " +
                                   "@hoex,@dfhe,@hfhe,@nuhe,@Hhcu,@dicu,@tienehuella,@FicharMovil,@AjustarPlan,@FicharMovilGeo,@completarmacajes,@jredu,@tryout,@foma,@canarias,@tegr_id," +
                                   "@instalacion_id,@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id ) ";
                            break;
                        }
                    case "MOD":
                        {
                            sql1 = "UPDATE p_trabajadores " +
                                   "set empr_id          = @empr_id        , " +
                                       "trab_id          = @trab_id        , " +
                                       "tarj             = @tarj           , " +
                                       "vers             = @vers           , " +
                                       "cale_id          = @cale_id        , " +
                                       "trat             = @trat           , " +
                                       "inco_id          = @inco_id        , " +
                                       "dvac             = @dvac           , " +
                                       "dva2             = @dva2           , " +
                                       "dva3             = @dva3           , " +
                                       "dva4             = @dva4           , " +
                                       "inc1_id          = @inc1_id        , " +
                                       "val1             = @val1           , " +
                                       "baj1             = @baj1           , " +
                                       "inc2_id          = @inc2_id        , " +
                                       "val2             = @val2           , " +
                                       "baj2             = @baj2           , " +
                                       "inc3_id          = @inc3_id        , " +
                                       "val3             = @val3           , " +
                                       "baj3             = @baj3           , " +
                                       "inc4_id          = @inc4_id        , " +
                                       "val4             = @val4           , " +
                                       "baj4             = @baj4           , " +
                                       "inc5_id          = @inc5_id        , " +
                                       "val5             = @val5           , " +
                                       "baj5             = @baj5           , " +
                                       "inc6_id          = @inc6_id        , " +
                                       "val6             = @val6           , " +
                                       "baj6             = @baj6           , " +
                                       "maut             = @maut           , " +
                                       "pano             = @pano           , " +
                                       "coi1_id          = @coi1_id        , " +
                                       "aci1             = @aci1           , " +
                                       "coi2_id          = @coi2_id        , " +
                                       "aci2             = @aci2           , " +
                                       "coi3_id          = @coi3_id        , " +
                                       "aci3             = @aci3           , " +
                                       "coi4_id          = @coi4_id        , " +
                                       "aci4             = @aci4           , " +
                                       "soci             = @soci           , " +
                                       "coi5_id          = @coi5_id        , " +
                                       "aci5             = @aci5           , " +
                                       "coi6_id          = @coi6_id        , " +
                                       "aci6             = @aci6           , " +
                                       "coi7_id          = @coi7_id        , " +
                                       "aci7             = @aci7           , " +
                                       "coi8_id          = @coi8_id        , " +
                                       "aci8             = @aci8           , " +
                                       "coi9_id          = @coi9_id        , " +
                                       "aci9             = @aci9           , " +
                                       "coi0_id          = @coi0_id        , " +
                                       "aci0             = @aci0           , " +
                                       "des1             = @des1           , " +
                                       "des2             = @des2           , " +
                                       "des3             = @des3           , " +
                                       "des4             = @des4           , " +
                                       "des5             = @des5           , " +
                                       "des6             = @des6           , " +
                                       "des7             = @des7           , " +
                                       "des8             = @des8           , " +
                                       "des9             = @des9           , " +
                                       "des0             = @des0           , " +
                                       "acb1             = @acb1           , " +
                                       "tib1             = @tib1           , " +
                                       "acb2             = @acb2           , " +
                                       "tib2             = @tib2           , " +
                                       "acb3             = @acb3           , " +
                                       "tib3             = @tib3           , " +
                                       "enb1             = @enb1           , " +
                                       "tib4             = @tib4           , " +
                                       "enb2             = @enb2           , " +
                                       "tib5             = @tib5           , " +
                                       "enb3             = @enb3           , " +
                                       "tib6             = @tib6           , " +
                                       "mab1             = @mab1           , " +
                                       "tib7             = @tib7           , " +
                                       "mab2             = @mab2           , " +
                                       "tib8             = @tib8           , " +
                                       "mab3             = @mab3           , " +
                                       "tib9             = @tib9           , " +
                                       "inc7_id          = @inc7_id        , " +
                                       "val7             = @val7           , " +
                                       "baj7             = @baj7           , " +
                                       "inc8_id          = @inc8_id        , " +
                                       "val8             = @val8           , " +
                                       "baj8             = @baj8           , " +
                                       "inc9_id          = @inc9_id        , " +
                                       "val9             = @val9           , " +
                                       "baj9             = @baj9           , " +
                                       "in10_id          = @in10_id        , " +
                                       "va10             = @va10           , " +
                                       "ba10             = @ba10           , " +
                                       "in11_id          = @in11_id        , " +
                                       "va11             = @va11           , " +
                                       "ba11             = @ba11           , " +
                                       "in12_id          = @in12_id        , " +
                                       "va12             = @va12           , " +
                                       "ba12             = @ba12           , " +
                                       "in13_id          = @in13_id        , " +
                                       "va13             = @va13           , " +
                                       "ba13             = @ba13           , " +
                                       "in14_id          = @in14_id        , " +
                                       "va14             = @va14           , " +
                                       "ba14             = @ba14           , " +
                                       "in15_id          = @in15_id        , " +
                                       "va15             = @va15           , " +
                                       "ba15             = @ba15           , " +
                                       "in16_id          = @in16_id        , " +
                                       "va16             = @va16           , " +
                                       "ba16             = @ba16           , " +
                                       "in17_id          = @in17_id        , " +
                                       "va17             = @va17           , " +
                                       "ba17             = @ba17           , " +
                                       "in18_id          = @in18_id        , " +
                                       "va18             = @va18           , " +
                                       "ba18             = @ba18           , " +
                                       "in19_id          = @in19_id        , " +
                                       "va19             = @va19           , " +
                                       "ba19             = @ba19           , " +
                                       "in20_id          = @in20_id        , " +
                                       "va20             = @va20           , " +
                                       "ba20             = @ba20           , " +
                                       "ctr1             = @ctr1           , " +
                                       "ctr2             = @ctr2           , " +
                                       "ctr3             = @ctr3           , " +
                                       "ctr4             = @ctr4           , " +
                                       "ctr5             = @ctr5           , " +
                                       "ctr6             = @ctr6           , " +
                                       "ctr7             = @ctr7           , " +
                                       "ctr8             = @ctr8           , " +
                                       "ctr9             = @ctr9           , " +
                                       "ctr0             = @ctr0           , " +
                                       "grc0             = @grc0           , " +
                                       "fcre             = @fcre           , " +
                                       "ftde             = @ftde           , " +
                                       "ftha             = @ftha           , " +
                                       "fvai             = @fvai           , " +
                                       "code             = @code           , " +
                                       "gruh_id          = @gruh_id        , " +
                                       "tar2             = @tar2           , " +
                                       "pomo             = @pomo           , " +
                                       "fbaj             = @fbaj           , " +
                                       "maob             = @maob           , " +
                                       "per1_id          = @per1_id        , " +
                                       "pofi             = @pofi           , " +
                                       "mepo             = @mepo           , " +
                                       "mail             = @mail           , " +
                                       "eraf             = @eraf           , " +
                                       "foho_id          = @foho_id        , " +
                                       "fohm_id          = @fohm_id        , " +
                                       "fohx_id          = @fohx_id        , " +
                                       "fohj_id          = @fohj_id        , " +
                                       "fohv_id          = @fohv_id        , " +
                                       "fohs_id          = @fohs_id        , " +
                                       "fohd_id          = @fohd_id        , " +
                                       "fcdi             = @fcdi           , " +
                                       "rele             = @rele           , " +
                                       "hoex             = @hoex           , " +
                                       "dfhe             = @dfhe           , " +
                                       "hfhe             = @hfhe           , " +
                                       "nuhe             = @nuhe           , " +
                                       "Hhcu             = @Hhcu           , " +
                                       "dicu             = @dicu           , " +
                                       "tienehuella      = @tienehuella    , " +
                                       "FicharMovil      = @FicharMovil    , " +
                                       "AjustarPlan      = @AjustarPlan    , " +
                                       "FicharMovilGeo   = @FicharMovilGeo , " +
                                       "completarmarcajes   = @completarmarcajes, " +
                                       "jredu            = @jredu          , " +
                                       "tryout           = @tryout         , " +
                                       "foma             = @foma           , " +
                                       "canarias         = @canarias       , " +
                                       "tegr_id          = @tegr_id        , " +
                                       "instalacionemp_id  = @instalacionemp_id, " +
                                       "instalacioncent_id = @instalacioncent_id, " +
                                       "instalaciongrup_id = @instalaciongrup_id " +
                                   "WHERE id = @id and instalacion_id = @instalacion_id";
                            break;
                        }
                    case "BOR":
                        {
                            sql1 = "DELETE FROM p_trabajadores " +
                                   "WHERE id = @id and instalacion_id = @instalacion_id";
                            break;
                        }
                }

                SqlCommand cmd = new SqlCommand(sql1, Conexion);

                cmd.Parameters.Add("@id                   ", SqlDbType.BigInt);
                cmd.Parameters.Add("@empr_id              ", SqlDbType.Int);
                cmd.Parameters.Add("@trab_id              ", SqlDbType.Int);
                cmd.Parameters.Add("@codigo               ", SqlDbType.VarChar);
                cmd.Parameters.Add("@tarj                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@vers                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@cale_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@trat                 ", SqlDbType.Int);
                cmd.Parameters.Add("@inco_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@dvac                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@dva2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@dva3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@dva4                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@inc1_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val1                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj1                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc2_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj2                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc3_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj3                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc4_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val4                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj4                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc5_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val5                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj5                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc6_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val6                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj6                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@maut                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@pano                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@coi1_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci1                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi2_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi3_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi4_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci4                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@soci                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@coi5_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci5                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi6_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci6                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi7_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci7                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi8_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci8                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi9_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci9                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@coi0_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@aci0                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@des1                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des2                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des3                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des4                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des5                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des6                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des7                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des8                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des9                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@des0                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@acb1                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib1                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@acb2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib2                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@acb3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib3                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@enb1                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib4                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@enb2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib5                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@enb3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib6                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@mab1                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib7                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@mab2                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib8                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@mab3                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@tib9                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc7_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val7                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj7                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc8_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val8                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj8                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@inc9_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@val9                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@baj9                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in10_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va10                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba10                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in11_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va11                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba11                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in12_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va12                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba12                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in13_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va13                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba13                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in14_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va14                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba14                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in15_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va15                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba15                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in16_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va16                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba16                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in17_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va17                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba17                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in18_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va18                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba18                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in19_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va19                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba19                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@in20_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@va20                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@ba20                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr1                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr2                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr3                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr4                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr5                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr6                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr7                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr8                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr9                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@ctr0                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@grc0                 ", SqlDbType.Int);
                cmd.Parameters.Add("@fcre                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@ftde                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@ftha                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@fvai                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@code                 ", SqlDbType.Decimal);
                cmd.Parameters.Add("@gruh_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@tar2                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@pomo                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@fbaj                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@maob                 ", SqlDbType.Int);
                cmd.Parameters.Add("@per1_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@pofi                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@mepo                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@mail                 ", SqlDbType.Int);
                cmd.Parameters.Add("@eraf                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@foho_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohm_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohx_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohj_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohv_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohs_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fohd_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@fcdi                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@rele                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@hoex                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@dfhe                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@hfhe                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@nuhe                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@Hhcu                 ", SqlDbType.DateTime);
                cmd.Parameters.Add("@dicu                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@tienehuella          ", SqlDbType.VarChar);
                cmd.Parameters.Add("@FicharMovil          ", SqlDbType.VarChar);
                cmd.Parameters.Add("@AjustarPlan          ", SqlDbType.VarChar);
                cmd.Parameters.Add("@FicharMovilGeo       ", SqlDbType.VarChar);
                cmd.Parameters.Add("@completarmarcajes    ", SqlDbType.VarChar);
                cmd.Parameters.Add("@jredu                ", SqlDbType.VarChar);
                cmd.Parameters.Add("@tryout               ", SqlDbType.VarChar);
                cmd.Parameters.Add("@foma                 ", SqlDbType.VarChar);
                cmd.Parameters.Add("@canarias             ", SqlDbType.VarChar);
                cmd.Parameters.Add("@tegr_id              ", SqlDbType.BigInt);
                cmd.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
                cmd.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
                cmd.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
                cmd.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);

                // Con el id que ha venido (c_trabajadores) obtener el id de (p_trabajadores)
                TrabajadoresCP DatosEnP_Trabajadores = this.Get_TrabajadorCP(_mn, R.Trab_id);
                if (DatosEnP_Trabajadores != null)
                {
                    cmd.Parameters["@id                   "].Value = DatosEnP_Trabajadores.Id;
                    cmd.Parameters["@empr_id              "].Value = R.Empresa;
                    cmd.Parameters["@trab_id              "].Value = R.Trab_id;
                    cmd.Parameters["@codigo               "].Value = R.Codigo;
                    cmd.Parameters["@tarj                 "].Value = R.Tarj;
                    cmd.Parameters["@vers                 "].Value = R.Vers;
                    cmd.Parameters["@cale_id              "].Value = R.Cale;
                    cmd.Parameters["@trat                 "].Value = R.Trat;
                    cmd.Parameters["@inco_id              "].Value = R.Inco;
                    cmd.Parameters["@dvac                 "].Value = R.Dvac;
                    cmd.Parameters["@dva2                 "].Value = R.Dva2;
                    cmd.Parameters["@dva3                 "].Value = R.Dva3;
                    cmd.Parameters["@dva4                 "].Value = R.Dva4;
                    cmd.Parameters["@inc1_id              "].Value = R.Inc1;
                    cmd.Parameters["@val1                 "].Value = R.Val1;
                    cmd.Parameters["@baj1                 "].Value = R.Baj1;
                    cmd.Parameters["@inc2_id              "].Value = R.Inc2;
                    cmd.Parameters["@val2                 "].Value = R.Val2;
                    cmd.Parameters["@baj2                 "].Value = R.Baj2;
                    cmd.Parameters["@inc3_id              "].Value = R.Inc3;
                    cmd.Parameters["@val3                 "].Value = R.Val3;
                    cmd.Parameters["@baj3                 "].Value = R.Baj3;
                    cmd.Parameters["@inc4_id              "].Value = R.Inc4;
                    cmd.Parameters["@val4                 "].Value = R.Val4;
                    cmd.Parameters["@baj4                 "].Value = R.Baj4;
                    cmd.Parameters["@inc5_id              "].Value = R.Inc5;
                    cmd.Parameters["@val5                 "].Value = R.Val5;
                    cmd.Parameters["@baj5                 "].Value = R.Baj5;
                    cmd.Parameters["@inc6_id              "].Value = R.Inc6;
                    cmd.Parameters["@val6                 "].Value = R.Val6;
                    cmd.Parameters["@baj6                 "].Value = R.Baj6;
                    cmd.Parameters["@maut                 "].Value = R.Maut;
                    cmd.Parameters["@pano                 "].Value = R.Pano;
                    cmd.Parameters["@coi1_id              "].Value = R.Coi1;
                    cmd.Parameters["@aci1                 "].Value = R.Aci1;
                    cmd.Parameters["@coi2_id              "].Value = R.Coi2;
                    cmd.Parameters["@aci2                 "].Value = R.Aci2;
                    cmd.Parameters["@coi3_id              "].Value = R.Coi3;
                    cmd.Parameters["@aci3                 "].Value = R.Aci3;
                    cmd.Parameters["@coi4_id              "].Value = R.Coi4;
                    cmd.Parameters["@aci4                 "].Value = R.Aci4;
                    cmd.Parameters["@soci                 "].Value = R.Soci;
                    cmd.Parameters["@coi5_id              "].Value = R.Coi5;
                    cmd.Parameters["@aci5                 "].Value = R.Aci5;
                    cmd.Parameters["@coi6_id              "].Value = R.Coi6;
                    cmd.Parameters["@aci6                 "].Value = R.Aci6;
                    cmd.Parameters["@coi7_id              "].Value = R.Coi7;
                    cmd.Parameters["@aci7                 "].Value = R.Aci7;
                    cmd.Parameters["@coi8_id              "].Value = R.Coi8;
                    cmd.Parameters["@aci8                 "].Value = R.Aci8;
                    cmd.Parameters["@coi9_id              "].Value = R.Coi9;
                    cmd.Parameters["@aci9                 "].Value = R.Aci9;
                    cmd.Parameters["@coi0_id              "].Value = R.Coi0;
                    cmd.Parameters["@aci0                 "].Value = R.Aci0;
                    cmd.Parameters["@des1                 "].Value = R.Des1;
                    cmd.Parameters["@des2                 "].Value = R.Des2;
                    cmd.Parameters["@des3                 "].Value = R.Des3;
                    cmd.Parameters["@des4                 "].Value = R.Des4;
                    cmd.Parameters["@des5                 "].Value = R.Des5;
                    cmd.Parameters["@des6                 "].Value = R.Des6;
                    cmd.Parameters["@des7                 "].Value = R.Des7;
                    cmd.Parameters["@des8                 "].Value = R.Des8;
                    cmd.Parameters["@des9                 "].Value = R.Des9;
                    cmd.Parameters["@des0                 "].Value = R.Des0;
                    cmd.Parameters["@acb1                 "].Value = R.Acb1;
                    cmd.Parameters["@tib1                 "].Value = R.Tib1;
                    cmd.Parameters["@acb2                 "].Value = R.Acb2;
                    cmd.Parameters["@tib2                 "].Value = R.Tib2;
                    cmd.Parameters["@acb3                 "].Value = R.Acb3;
                    cmd.Parameters["@tib3                 "].Value = R.Tib3;
                    cmd.Parameters["@enb1                 "].Value = R.Enb1;
                    cmd.Parameters["@tib4                 "].Value = R.Tib4;
                    cmd.Parameters["@enb2                 "].Value = R.Enb2;
                    cmd.Parameters["@tib5                 "].Value = R.Tib5;
                    cmd.Parameters["@enb3                 "].Value = R.Enb3;
                    cmd.Parameters["@tib6                 "].Value = R.Tib6;
                    cmd.Parameters["@mab1                 "].Value = R.Mab1;
                    cmd.Parameters["@tib7                 "].Value = R.Tib7;
                    cmd.Parameters["@mab2                 "].Value = R.Mab2;
                    cmd.Parameters["@tib8                 "].Value = R.Tib8;
                    cmd.Parameters["@mab3                 "].Value = R.Mab3;
                    cmd.Parameters["@tib9                 "].Value = R.Tib9;
                    cmd.Parameters["@inc7_id              "].Value = R.Inc7;
                    cmd.Parameters["@val7                 "].Value = R.Val7;
                    cmd.Parameters["@baj7                 "].Value = R.Baj7;
                    cmd.Parameters["@inc8_id              "].Value = R.Inc8;
                    cmd.Parameters["@val8                 "].Value = R.Val8;
                    cmd.Parameters["@baj8                 "].Value = R.Baj8;
                    cmd.Parameters["@inc9_id              "].Value = R.Inc9;
                    cmd.Parameters["@val9                 "].Value = R.Val9;
                    cmd.Parameters["@baj9                 "].Value = R.Baj9;
                    cmd.Parameters["@in10_id              "].Value = R.In10;
                    cmd.Parameters["@va10                 "].Value = R.Va10;
                    cmd.Parameters["@ba10                 "].Value = R.Ba10;
                    cmd.Parameters["@in11_id              "].Value = R.In11;
                    cmd.Parameters["@va11                 "].Value = R.Va11;
                    cmd.Parameters["@ba11                 "].Value = R.Ba11;
                    cmd.Parameters["@in12_id              "].Value = R.In12;
                    cmd.Parameters["@va12                 "].Value = R.Va12;
                    cmd.Parameters["@ba12                 "].Value = R.Ba12;
                    cmd.Parameters["@in13_id              "].Value = R.In13;
                    cmd.Parameters["@va13                 "].Value = R.Va13;
                    cmd.Parameters["@ba13                 "].Value = R.Ba13;
                    cmd.Parameters["@in14_id              "].Value = R.In14;
                    cmd.Parameters["@va14                 "].Value = R.Va14;
                    cmd.Parameters["@ba14                 "].Value = R.Ba14;
                    cmd.Parameters["@in15_id              "].Value = R.In15;
                    cmd.Parameters["@va15                 "].Value = R.Va15;
                    cmd.Parameters["@ba15                 "].Value = R.Ba15;
                    cmd.Parameters["@in16_id              "].Value = R.In16;
                    cmd.Parameters["@va16                 "].Value = R.Va16;
                    cmd.Parameters["@ba16                 "].Value = R.Ba16;
                    cmd.Parameters["@in17_id              "].Value = R.In17;
                    cmd.Parameters["@va17                 "].Value = R.Va17;
                    cmd.Parameters["@ba17                 "].Value = R.Ba17;
                    cmd.Parameters["@in18_id              "].Value = R.In18;
                    cmd.Parameters["@va18                 "].Value = R.Va18;
                    cmd.Parameters["@ba18                 "].Value = R.Ba18;
                    cmd.Parameters["@in19_id              "].Value = R.In19;
                    cmd.Parameters["@va19                 "].Value = R.Va19;
                    cmd.Parameters["@ba19                 "].Value = R.Ba19;
                    cmd.Parameters["@in20_id              "].Value = R.In20;
                    cmd.Parameters["@va20                 "].Value = R.Va20;
                    cmd.Parameters["@ba20                 "].Value = R.Ba20;
                    cmd.Parameters["@ctr1                 "].Value = R.Ctr1;
                    cmd.Parameters["@ctr2                 "].Value = R.Ctr2;
                    cmd.Parameters["@ctr3                 "].Value = R.Ctr3;
                    cmd.Parameters["@ctr4                 "].Value = R.Ctr4;
                    cmd.Parameters["@ctr5                 "].Value = R.Ctr5;
                    cmd.Parameters["@ctr6                 "].Value = R.Ctr6;
                    cmd.Parameters["@ctr7                 "].Value = R.Ctr7;
                    cmd.Parameters["@ctr8                 "].Value = R.Ctr8;
                    cmd.Parameters["@ctr9                 "].Value = R.Ctr9;
                    cmd.Parameters["@ctr0                 "].Value = R.Ctr0;
                    cmd.Parameters["@grc0                 "].Value = R.Grc0;

                    if (R.Fcre == DateTime.MinValue) { cmd.Parameters["@fcre                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@fcre                 "].Value = Convert.ToDateTime(R.Fcre); }

                    if (string.IsNullOrEmpty(R.FtdeStr)) { R.FtdeStr = "NULL"; cmd.Parameters["@ftde                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@ftde                 "].Value = Convert.ToDateTime(R.FtdeStr); }

                    if (string.IsNullOrEmpty(R.FthaStr)) { R.FthaStr = "NULL"; cmd.Parameters["@ftha                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@ftha                 "].Value = Convert.ToDateTime(R.FthaStr); }

                    // Pasar valor de ftde a fvai
                    //if (string.IsNullOrEmpty(R.FvaiStr)) { R.FvaiStr = "NULL"; cmd.Parameters["@fvai                 "].Value = DBNull.Value; }
                    //else { cmd.Parameters["@fvai                 "].Value = R.FvaiStr; }
                    if (string.IsNullOrEmpty(R.FtdeStr)) { R.FvaiStr = "NULL"; cmd.Parameters["@fvai                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@fvai                 "].Value = R.FtdeStr; }

                    cmd.Parameters["@code                 "].Value = R.Code;
                    cmd.Parameters["@gruh_id              "].Value = R.Gruh;
                    cmd.Parameters["@tar2                 "].Value = R.Tar2;
                    cmd.Parameters["@pomo                 "].Value = R.Pomo;

                    if (R.Fbaj == DateTime.MinValue) { cmd.Parameters["@fbaj                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@fbaj                 "].Value = Convert.ToDateTime(R.Fbaj); }

                    cmd.Parameters["@maob                 "].Value = R.Maob;
                    cmd.Parameters["@per1_id              "].Value = R.Per1;
                    cmd.Parameters["@pofi                 "].Value = R.Pofi;

                    if (R.Mepo == DateTime.MinValue) { cmd.Parameters["@mepo                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@mepo                 "].Value = Convert.ToDateTime(R.Mepo); }

                    cmd.Parameters["@mail                 "].Value = R.Mail;
                    cmd.Parameters["@eraf                 "].Value = R.Eraf;
                    cmd.Parameters["@foho_id              "].Value = R.Foho;
                    cmd.Parameters["@fohm_id              "].Value = R.Fohm;
                    cmd.Parameters["@fohx_id              "].Value = R.Fohx;
                    cmd.Parameters["@fohj_id              "].Value = R.Fohj;
                    cmd.Parameters["@fohv_id              "].Value = R.Fohv;
                    cmd.Parameters["@fohs_id              "].Value = R.Fohs;
                    cmd.Parameters["@fohd_id              "].Value = R.Fohd;
                    cmd.Parameters["@fcdi                 "].Value = R.Fcdi;
                    cmd.Parameters["@rele                 "].Value = R.Rele;
                    cmd.Parameters["@hoex                 "].Value = R.Hoex;

                    if (string.IsNullOrEmpty(R.DfheStr)) { R.DfheStr = "NULL"; cmd.Parameters["@dfhe                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@dfhe                 "].Value = Convert.ToDateTime(R.DfheStr); }

                    if (string.IsNullOrEmpty(R.HfheStr)) { R.HfheStr = "NULL"; cmd.Parameters["@hfhe                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@hfhe                 "].Value = Convert.ToDateTime(R.HfheStr); }


                    if (R.Nuhe == DateTime.MinValue) { cmd.Parameters["@nuhe                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@nuhe                 "].Value = Convert.ToDateTime(R.Nuhe); }

                    if (R.Hhcu == DateTime.MinValue) { cmd.Parameters["@Hhcu                 "].Value = DBNull.Value; }
                    else { cmd.Parameters["@Hhcu                 "].Value = Convert.ToDateTime(R.Hhcu); }

                    cmd.Parameters["@dicu                 "].Value = R.Dicu;
                    cmd.Parameters["@tienehuella          "].Value = R.TieneHuella;
                    cmd.Parameters["@FicharMovil          "].Value = R.FicharMovil;
                    cmd.Parameters["@AjustarPlan          "].Value = R.AjustarPlan;
                    cmd.Parameters["@FicharMovilGeo       "].Value = R.FicharMovilGeo;
                    cmd.Parameters["@completarmarcajes    "].Value = R.CompletarMarcajes;
                    cmd.Parameters["@jredu                "].Value = R.JRedu;
                    cmd.Parameters["@tryout               "].Value = R.TryOut;
                    cmd.Parameters["@foma                 "].Value = R.Foma;
                    cmd.Parameters["@canarias             "].Value = R.Canarias;
                    cmd.Parameters["@tegr_id              "].Value = R.GrupoTermiPermitidos;
                    cmd.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
                    cmd.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
                    cmd.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
                    cmd.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;

                    if (_esteiddetrabajador > 0)
                    {
                        R.Id = -1;
                    }

                    DateTime _activodesde = new DateTime(); DateTime _activohasta = new DateTime();
                    _activodesde = DateTime.MinValue; _activohasta = DateTime.MinValue;
                    if (R.FthaStr.ToUpper() != "NULL") { _activohasta = Convert.ToDateTime(R.FthaStr); }
                    if (R.FtdeStr.ToUpper() != "NULL") { _activodesde = Convert.ToDateTime(R.FtdeStr); }

                    // Solo cambiar el Trat es 0 2 y si tiene desde o hasta rellenos
                    // Si los dos están vacíos, respetar el Trat que llega
                    if (R.Trat == 0 || R.Trat == 2)
                    {
                        if (_activodesde != DateTime.MinValue || _activohasta != DateTime.MinValue)
                        {
                            if (_activohasta != DateTime.MinValue) // Tiene fecha hasta activación (y se supone que desde)
                            {
                                // Sólo debe estar activo si la fecha que estamos actualizando
                                // está entre el desde y el hasta fecha de activación
                                if (DateTime.Today >= _activodesde && DateTime.Today <= _activohasta)
                                {
                                    R.Trat = 0;
                                }
                                else
                                {
                                    R.Trat = 2;
                                }
                            }
                            else // No tiene fecha hasta activación (sólo desde)
                            {
                                // Sólo debe estar activo si la fecha que estamos actualizando
                                // es >= que la fecha desde activación 
                                // (han dado de alta al trabajador en el CP
                                // unos días antes de que empiece qa fichar)
                                if (DateTime.Today >= _activodesde)
                                {
                                    R.Trat = 0;
                                }
                                else
                                {
                                    R.Trat = 2;
                                }
                            }
                        }
                    }
                    string _linea = "";
                    if (Tipo == "CRE")
                    {
                        _linea = "INSERT INTO p_Trabajadores " +
                                       "(empr_id,trab_id,tarj,vers,cale_id, " +
                                       "trat,inco_id,dvac,dva2,dva3,dva4,inc1_id, " +
                                       "val1,baj1,inc2_id,val2,baj2,inc3_id,val3,baj3, " +
                                       "inc4_id,val4,baj4,inc5_id,val5,baj5,inc6_id,val6, " +
                                       "baj6,maut,pano,coi1_id,aci1,coi2_id,aci2,coi3_id, " +
                                       "aci3,coi4_id,aci4,soci,coi5_id,aci5,coi6_id,aci6, " +
                                       "coi7_id,aci7,coi8_id,aci8,coi9_id,aci9,coi0_id,aci0, " +
                                       "des1,des2,des3,des4,des5,des6,des7,des8,des9, " +
                                       "des0,acb1,tib1,acb2,tib2,acb3,tib3,enb1,tib4, " +
                                       "enb2,tib5,enb3,tib6,mab1,tib7,mab2,tib8,mab3, " +
                                       "tib9,inc7_id,val7,baj7,inc8_id,val8,baj8,inc9_id, " +
                                       "val9,baj9,in10_id,va10,ba10,in11_id,va11,ba11,in12_id, " +
                                       "va12,ba12,in13_id,va13,ba13,in14_id,va14,ba14,in15_id, " +
                                       "va15,ba15,in16_id,va16,ba16,in17_id,va17,ba17,in18_id, " +
                                       "va18,ba18,in19_id,va19,ba19,in20_id,va20,ba20,ctr1, " +
                                       "ctr2,ctr3,ctr4,ctr5,ctr6,ctr7,ctr8,ctr9,ctr0,grc0, " +
                                       "fcre,ftde,ftha,fvai,code,gruh_id,tar2, " +
                                       "pomo,fbaj,maob,per1_id,pofi,mepo,mail,eraf,foho_id, " +
                                       "fohm_id,fohx_id,fohj_id,fohv_id,fohs_id,fohd_id,fcdi,rele, " +
                                       "hoex,dfhe,hfhe,nuhe,Hhcu,dicu,tienehuella,FicharMovil,AjustarPlan,FicharMovilGeo,completarmarcajes,jredu,tryout,foma,canarias,tegr_id, " +
                                       "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                                       "values " +
                                       "('" +
                                       R.Empresa + "','" +
                                       R.Trab_id + "','" +
                                       R.Tarj + "','" + R.Vers + "','" + R.Cale + "','" +
                                       R.Trat + "','" + R.Inco + "','" +
                                       R.Dvac.ToString().Replace(",", ".") + "','" + R.Dva2.ToString().Replace(",", ".") + "','" + R.Dva3.ToString().Replace(",", ".") + "','" + R.Dva4.ToString().Replace(",", ".") + "','" +
                                       R.Inc1 + "','" + R.Val1.ToString().Replace(",", ".") + "','" + R.Baj1 + "','" +
                                       R.Inc2 + "','" + R.Val2.ToString().Replace(",", ".") + "','" + R.Baj2 + "','" +
                                       R.Inc3 + "','" + R.Val3.ToString().Replace(",", ".") + "','" + R.Baj3 + "','" +
                                       R.Inc4 + "','" + R.Val4.ToString().Replace(",", ".") + "','" + R.Baj4 + "','" +
                                       R.Inc5 + "','" + R.Val5.ToString().Replace(",", ".") + "','" + R.Baj5 + "','" +
                                       R.Inc6 + "','" + R.Val6.ToString().Replace(",", ".") + "','" + R.Baj6 + "','" +
                                       R.Maut + "','" + R.Pano + "','" +
                                       R.Coi1 + "','" + R.Aci1.ToString().Replace(",", ".") + "','" +
                                       R.Coi2 + "','" + R.Aci2.ToString().Replace(",", ".") + "','" +
                                       R.Coi3 + "','" + R.Aci3.ToString().Replace(",", ".") + "','" +
                                       R.Coi4 + "','" + R.Aci4.ToString().Replace(",", ".") + "','" +
                                       R.Soci + "','" +
                                       R.Coi5 + "','" + R.Aci5.ToString().Replace(",", ".") + "','" +
                                       R.Coi6 + "','" + R.Aci6.ToString().Replace(",", ".") + "','" +
                                       R.Coi7 + "','" + R.Aci7.ToString().Replace(",", ".") + "','" +
                                       R.Coi8 + "','" + R.Aci8.ToString().Replace(",", ".") + "','" +
                                       R.Coi9 + "','" + R.Aci9.ToString().Replace(",", ".") + "','" +
                                       R.Coi0 + "','" + R.Aci0.ToString().Replace(",", ".") + "','" +
                                       R.Des1 + "','" + R.Des2 + "','" + R.Des3 + "','" + R.Des4 + "','" + R.Des5 + "','" + R.Des6 + "','" + R.Des7 + "','" + R.Des8 + "','" + R.Des9 + "','" +
                                       R.Des0 + "','" + R.Acb1.ToString().Replace(",", ".") + "','" + R.Tib1 + "','" + R.Acb2.ToString().Replace(",", ".") + "','" + R.Tib2 + "','" + R.Acb3.ToString().Replace(",", ".") + "','" +
                                       R.Tib3 + "','" + R.Enb1.ToString().Replace(",", ".") + "','" + R.Tib4 + "','" + R.Enb2.ToString().Replace(",", ".") + "','" + R.Tib5 + "','" + R.Enb3.ToString().Replace(",", ".") + "','" +
                                       R.Tib6 + "','" + R.Mab1.ToString().Replace(",", ".") + "','" + R.Tib7 + "','" + R.Mab2.ToString().Replace(",", ".") + "','" + R.Tib8 + "','" + R.Mab3.ToString().Replace(",", ".") + "','" +
                                       R.Tib9 + "','" +
                                       R.Inc7 + "','" + R.Val7.ToString().Replace(",", ".") + "','" + R.Baj7 + "','" +
                                       R.Inc8 + "','" + R.Val8.ToString().Replace(",", ".") + "','" + R.Baj8 + "','" +
                                       R.Inc9 + "','" + R.Val9.ToString().Replace(",", ".") + "','" + R.Baj9 + "','" +
                                       R.In10 + "','" + R.Va10.ToString().Replace(",", ".") + "','" + R.Ba10 + "','" +
                                       R.In11 + "','" + R.Va11.ToString().Replace(",", ".") + "','" + R.Ba11 + "','" +
                                       R.In12 + "','" + R.Va12.ToString().Replace(",", ".") + "','" + R.Ba12 + "','" +
                                       R.In13 + "','" + R.Va13.ToString().Replace(",", ".") + "','" + R.Ba13 + "','" +
                                       R.In14 + "','" + R.Va14.ToString().Replace(",", ".") + "','" + R.Ba14 + "','" +
                                       R.In15 + "','" + R.Va15.ToString().Replace(",", ".") + "','" + R.Ba15 + "','" +
                                       R.In16 + "','" + R.Va16.ToString().Replace(",", ".") + "','" + R.Ba16 + "','" +
                                       R.In17 + "','" + R.Va17.ToString().Replace(",", ".") + "','" + R.Ba17 + "','" +
                                       R.In18 + "','" + R.Va18.ToString().Replace(",", ".") + "','" + R.Ba18 + "','" +
                                       R.In19 + "','" + R.Va19.ToString().Replace(",", ".") + "','" + R.Ba19 + "','" +
                                       R.In20 + "','" + R.Va20.ToString().Replace(",", ".") + "','" + R.Ba20 + "','" +
                                       R.Ctr1 + "','" +
                                       R.Ctr2 + "','" + R.Ctr3 + "','" + R.Ctr4 + "','" + R.Ctr5 + "','" + R.Ctr6 + "','" + R.Ctr7 + "','" + R.Ctr8 + "','" + R.Ctr9 + "','" + R.Ctr0 + "','" + R.Grc0 + "','" +
                                       R.Fcre + "','" +
                                       R.FtdeStr + "','" + R.FthaStr + "','" + R.FtdeStr + "','" +
                                       //R.FtdeStr + "','" + R.FthaStr + "','" + R.FvaiStr + "','" +
                                       R.Code.ToString().Replace(",", ".") + "','" + R.Gruh + "','" + R.Tar2 + "','" +
                                       R.Pomo + "','" + R.Fbaj + "','" + R.Maob + "','" + R.Per1 + "','" + R.Pofi + "','" + R.Mepo + "','" + R.Mail + "','" + R.Eraf + "','" + R.Foho + "','" +
                                       R.Fohm + "','" + R.Fohx + "','" + R.Fohj + "','" + R.Fohv + "','" + R.Fohs + "','" + R.Fohd + "','" + R.Fcdi + "','" + R.Rele + "','" +
                                       R.Hoex + "','" +
                                       R.DfheStr + "','" + R.HfheStr + "','" +
                                       R.Nuhe + "','" + R.Hhcu + "','" + R.Dicu + "','" + R.TieneHuella + "','" + R.FicharMovil + "','" + R.AjustarPlan + "','" + R.FicharMovilGeo + "','" +
                                       R.CompletarMarcajes + "','" + R.JRedu + "','" + R.TryOut + "','" + R.Foma + "','" + R.Canarias + "','" + R.GrupoTermiPermitidos + "','" +
                                       _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
                                      _mn.login_datos.instalacion_datos.EmpresaEstad + "','" +
                                       _mn.login_datos.instalacion_datos.CentroEstad + "','" +
                                       _mn.login_datos.instalacion_datos.GrupoEstad + "')";
                    }
                    else
                    {
                        _linea = "UPDATE p_Trabajadores SET " +
                                      "empr_id = '" + R.Empresa + "'," +
                                      "trab_id = '" + R.Trab_id + "'," +
                                      "tarj = '" + R.Tarj + "'," +
                                      "vers = '" + R.Vers + "'," +
                                      "cale_id = '" + R.Cale + "'," +
                                      "trat = '" + R.Trat + "'," +
                                      "inco_id = '" + R.Inco + "'," +
                                      "dvac = '" + R.Dvac.ToString().Replace(",", ".") + "'," +
                                      "dva2 = '" + R.Dva2.ToString().Replace(",", ".") + "'," +
                                      "dva3 = '" + R.Dva3.ToString().Replace(",", ".") + "'," +
                                      "dva4 = '" + R.Dva4.ToString().Replace(",", ".") + "'," +
                                      "inc1_id = '" + R.Inc1 + "'," +
                                      "val1 = '" + R.Val1.ToString().Replace(",", ".") + "'," +
                                      "baj1 = '" + R.Baj1 + "'," +
                                      "inc2_id = '" + R.Inc2 + "'," +
                                      "val2 = '" + R.Val2.ToString().Replace(",", ".") + "'," +
                                      "baj2 = '" + R.Baj2 + "'," +
                                      "inc3_id = '" + R.Inc3 + "'," +
                                      "val3 = '" + R.Val3.ToString().Replace(",", ".") + "'," +
                                      "baj3 = '" + R.Baj3 + "'," +
                                      "inc4_id = '" + R.Inc4 + "'," +
                                      "val4 = '" + R.Val4.ToString().Replace(",", ".") + "'," +
                                      "baj4 = '" + R.Baj4 + "'," +
                                      "inc5_id = '" + R.Inc5 + "'," +
                                      "val5 = '" + R.Val5.ToString().Replace(",", ".") + "'," +
                                      "baj5 = '" + R.Baj5 + "'," +
                                      "inc6_id = '" + R.Inc6 + "'," +
                                      "val6 = '" + R.Val6.ToString().Replace(",", ".") + "'," +
                                      "baj6 = '" + R.Baj6 + "'," +
                                      "maut = '" + R.Maut + "'," +
                                      "pano = '" + R.Pano + "'," +
                                      "coi1_id = '" + R.Coi1 + "'," +
                                      "aci1 = '" + R.Aci1.ToString().Replace(",", ".") + "'," +
                                      "coi2_id = '" + R.Coi2 + "'," +
                                      "aci2 = '" + R.Aci2.ToString().Replace(",", ".") + "'," +
                                      "coi3_id = '" + R.Coi3 + "'," +
                                      "aci3 = '" + R.Aci3.ToString().Replace(",", ".") + "'," +
                                      "coi4_id = '" + R.Coi4 + "'," +
                                      "aci4 = '" + R.Aci4.ToString().Replace(",", ".") + "'," +
                                      "soci = '" + R.Soci + "'," +
                                      "coi5_id = '" + R.Coi5 + "'," +
                                      "aci5 = '" + R.Aci5.ToString().Replace(",", ".") + "'," +
                                      "coi6_id = '" + R.Coi6 + "'," +
                                      "aci6 = '" + R.Aci6.ToString().Replace(",", ".") + "'," +
                                      "coi7_id = '" + R.Coi7 + "'," +
                                      "aci7 = '" + R.Aci7.ToString().Replace(",", ".") + "'," +
                                      "coi8_id = '" + R.Coi8 + "'," +
                                      "aci8 = '" + R.Aci8.ToString().Replace(",", ".") + "'," +
                                      "coi9_id = '" + R.Coi9 + "'," +
                                      "aci9 = '" + R.Aci9.ToString().Replace(",", ".") + "'," +
                                      "coi0_id = '" + R.Coi0 + "'," +
                                      "aci0 = '" + R.Aci0.ToString().Replace(",", ".") + "'," +
                                      "des1 = '" + R.Des1 + "'," +
                                      "des2 = '" + R.Des2 + "'," +
                                      "des3 = '" + R.Des3 + "'," +
                                      "des4 = '" + R.Des4 + "'," +
                                      "des5 = '" + R.Des5 + "'," +
                                      "des6 = '" + R.Des6 + "'," +
                                      "des7 = '" + R.Des7 + "'," +
                                      "des8 = '" + R.Des8 + "'," +
                                      "des9 = '" + R.Des9 + "'," +
                                      "des0 = '" + R.Des0 + "'," +
                                      "acb1 = '" + R.Acb1.ToString().Replace(",", ".") + "'," +
                                      "tib1 = '" + R.Tib1 + "'," +
                                      "acb2 = '" + R.Acb2.ToString().Replace(",", ".") + "'," +
                                      "tib2 = '" + R.Tib2 + "'," +
                                      "acb3 = '" + R.Acb3.ToString().Replace(",", ".") + "'," +
                                      "tib3 = '" + R.Tib3 + "'," +
                                      "enb1 = '" + R.Enb1.ToString().Replace(",", ".") + "'," +
                                      "tib4 = '" + R.Tib4 + "'," +
                                      "enb2 = '" + R.Enb2.ToString().Replace(",", ".") + "'," +
                                      "tib5 = '" + R.Tib5 + "'," +
                                      "enb3 = '" + R.Enb3.ToString().Replace(",", ".") + "'," +
                                      "tib6 = '" + R.Tib6 + "'," +
                                      "mab1 = '" + R.Mab1.ToString().Replace(",", ".") + "'," +
                                      "tib7 = '" + R.Tib7 + "'," +
                                      "mab2 = '" + R.Mab2.ToString().Replace(",", ".") + "'," +
                                      "tib8 = '" + R.Tib8 + "'," +
                                      "mab3 = '" + R.Mab3.ToString().Replace(",", ".") + "'," +
                                      "tib9 = '" + R.Tib9 + "'," +
                                      "inc7_id = '" + R.Inc7 + "'," +
                                      "val7 = '" + R.Val7.ToString().Replace(",", ".") + "'," +
                                      "baj7 = '" + R.Baj7 + "'," +
                                      "inc8_id = '" + R.Inc8 + "'," +
                                      "val8 = '" + R.Val8.ToString().Replace(",", ".") + "'," +
                                      "baj8 = '" + R.Baj8 + "'," +
                                      "inc9_id = '" + R.Inc9 + "'," +
                                      "val9 = '" + R.Val9.ToString().Replace(",", ".") + "'," +
                                      "baj9 = '" + R.Baj9 + "'," +
                                      "in10_id = '" + R.In10 + "'," +
                                      "va10 = '" + R.Va10.ToString().Replace(",", ".") + "'," +
                                      "ba10 = '" + R.Ba10 + "'," +
                                      "in11_id = '" + R.In11 + "'," +
                                      "va11 = '" + R.Va11.ToString().Replace(",", ".") + "'," +
                                      "ba11 = '" + R.Ba11 + "'," +
                                      "in12_id = '" + R.In12 + "'," +
                                      "va12 = '" + R.Va12.ToString().Replace(",", ".") + "'," +
                                      "ba12 = '" + R.Ba12 + "'," +
                                      "in13_id = '" + R.In13 + "'," +
                                      "va13 = '" + R.Va13.ToString().Replace(",", ".") + "'," +
                                      "ba13 = '" + R.Ba13 + "'," +
                                      "in14_id = '" + R.In14 + "'," +
                                      "va14 = '" + R.Va14.ToString().Replace(",", ".") + "'," +
                                      "ba14 = '" + R.Ba14 + "'," +
                                      "in15_id = '" + R.In15 + "'," +
                                      "va15 = '" + R.Va15.ToString().Replace(",", ".") + "'," +
                                      "ba15 = '" + R.Ba15 + "'," +
                                      "in16_id = '" + R.In16 + "'," +
                                      "va16 = '" + R.Va16.ToString().Replace(",", ".") + "'," +
                                      "ba16 = '" + R.Ba16 + "'," +
                                      "in17_id = '" + R.In17 + "'," +
                                      "va17 = '" + R.Va17.ToString().Replace(",", ".") + "'," +
                                      "ba17 = '" + R.Ba17 + "'," +
                                      "in18_id = '" + R.In18 + "'," +
                                      "va18 = '" + R.Va18.ToString().Replace(",", ".") + "'," +
                                      "ba18 = '" + R.Ba18 + "'," +
                                      "in19_id = '" + R.In19 + "'," +
                                      "va19 = '" + R.Va19.ToString().Replace(",", ".") + "'," +
                                      "ba19 = '" + R.Ba19 + "'," +
                                      "in20_id = '" + R.In20 + "'," +
                                      "va20 = '" + R.Va20.ToString().Replace(",", ".") + "'," +
                                      "ba20 = '" + R.Ba20 + "'," +
                                      "ctr1 = '" + R.Ctr1 + "'," +
                                      "ctr2 = '" + R.Ctr2 + "'," +
                                      "ctr3 = '" + R.Ctr3 + "'," +
                                      "ctr4 = '" + R.Ctr4 + "'," +
                                      "ctr5 = '" + R.Ctr5 + "'," +
                                      "ctr6 = '" + R.Ctr6 + "'," +
                                      "ctr7 = '" + R.Ctr7 + "'," +
                                      "ctr8 = '" + R.Ctr8 + "'," +
                                      "ctr9 = '" + R.Ctr9 + "'," +
                                      "ctr0 = '" + R.Ctr0 + "'," +
                                      "grc0 = '" + R.Grc0 + "'," +
                                      "fcre = '" + R.Fcre + "'," +
                                      "ftde = '" + R.FtdeStr + "'," +
                                      "ftha = '" + R.FthaStr + "'," +
                                      //"fvai = '" + R.FvaiStr + "'," +
                                      "fvai = '" + R.FtdeStr + "'," +
                                      "code = '" + R.Code.ToString().Replace(",", ".") + "'," +
                                      "gruh_id = '" + R.Gruh + "'," +
                                      "tar2 = '" + R.Tar2 + "'," +
                                      "pomo = '" + R.Pomo + "'," +
                                      "fbaj = '" + R.Fbaj + "'," +
                                      "maob = '" + R.Maob + "'," +
                                      "per1_id = '" + R.Per1 + "'," +
                                      "pofi = '" + R.Pofi + "'," +
                                      "mepo = '" + R.Mepo + "'," +
                                      "mail = '" + R.Mail + "'," +
                                      "eraf = '" + R.Eraf + "'," +
                                      "foho_id = '" + R.Foho + "'," +
                                      "fohm_id = '" + R.Fohm + "'," +
                                      "fohx_id = '" + R.Fohx + "'," +
                                      "fohj_id = '" + R.Fohj + "'," +
                                      "fohv_id = '" + R.Fohv + "'," +
                                      "fohs_id = '" + R.Fohs + "'," +
                                      "fohd_id = '" + R.Fohd + "'," +
                                      "fcdi = '" + R.Fcdi + "'," +
                                      "rele = '" + R.Rele + "'," +
                                      "hoex = '" + R.Hoex + "'," +
                                      "dfhe = '" + R.DfheStr + "'," +
                                      "hfhe = '" + R.HfheStr + "'," +
                                      "nuhe = '" + R.Nuhe + "'," +
                                      "tienehuella = '" + R.TieneHuella + "'," +
                                      "ficharmovil = '" + R.FicharMovil + "'," +
                                      "ajustarplan = '" + R.AjustarPlan + "'," +
                                      "dicu = '" + R.Dicu + "'," +
                                      "hhcu = '" + R.Hhcu + "'," +
                                      "ficharmovilgeo = '" + R.FicharMovilGeo + "'," +
                                      "completarmarcajes = '" + R.CompletarMarcajes + "'," +
                                      "jredu = '" + R.JRedu + "'," +
                                      "tryout = '" + R.TryOut + "', " +
                                      "foma = '" + R.Foma + "', " +
                                      "canarias = '" + R.Canarias + "', " +
                                      "tegr_id = '" + R.GrupoTermiPermitidos + "', " +
                                      "instalacionemp_id = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "'," +
                                      "instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "'," +
                                      "instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                                 "where p_trabajadores.id = '" + DatosEnP_Trabajadores.Id + "' and " +
                                 "instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
                    }

                    _linea = _linea.Replace("01/01/0001 0:00:00", "NULL");
                    _linea = _linea.Replace("01/01/1900", "NULL");
                    _linea = _linea.Replace("01.01.0001 00:00:00", "NULL");
                    _linea = _linea.Replace("'NULL'", "NULL");

                    SqlConnection Conexion1 = new SqlConnection(Conecta);
                    Conexion1.Open();
                    SqlCommand EstaInst1 = new SqlCommand(_linea, Conexion1);
                    EstaInst1.ExecuteNonQuery();
                    Conexion1.Close();

                    // Si es baja en el CP borrarlo como Responsable, como Mando y desactivar acceso al Portal
                    if (R.Trat == 2)
                    {
                        if (_mn.login_datos.instalacion_datos.IdInstalacion == 116) // Matrici
                        {
                            // Si es responsable / mando no lo elimina, para no perder 
                            // la relación de sus empleados / secciones.
                            // Primero duplicar al nuevo responsable/ mando 
                            // y luego eliminarlo a mano de la relación.

                            //new TrabajadoresResponsables().BorrarRespTrab(_mn, R.Trab_id);
                            //new TrabajadoresMandos().BorrarMando(_mn, R.Trab_id);
                            new Logines().DesactivarAccesoAlPortal(_mn, R.Trab_id);
                        }
                    }

                    // Ya no se usa la de comandos, sino la anterior
                    //Conexion.Open();
                    //cmd.ExecuteNonQuery();
                    //Conexion.Close();
                }
            }

            // Si viene con menu_id o menurh_id (menu movil) actualizar
            if (R.Menu_id > 0 && string.IsNullOrEmpty(R.Dni) == false)
            {
                new Logines().ActualizarMenuDesdeTrabajadores(_mn, R);
            }

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_trabajadores");
            if (_busca != null)
            {
                string Accion = "";

                switch (Tipo)
                {
                    case "CRE": Accion = "A"; break;
                    case "MOD": Accion = "M"; break;
                }

                string CodEmpre = new EmpresasAdmin().Get_EmpresaAdmin(_mn, R.Empresa, "").Codigo;

                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", Accion, CodEmpre + R.Codigo);
            }
        }

        public string BorrarMaestroTrabajadoresCP(ManagerNomina _mn, int Id)
        {
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                // Con el id que ha venido (c_trabajadores) obtener el id de (p_trabajadores)
                TrabajadoresCP DatosEnP_Trabajadores = this.Get_TrabajadorCP(_mn, Id);
                if (DatosEnP_Trabajadores != null)
                {
                    TablasBorres _este = new TablasBorres();
                    string _rdo1 = _este.BorrePrevio(_mn, "p_trabajadores", DatosEnP_Trabajadores.Id);
                    if (string.IsNullOrEmpty(_rdo1) == false)
                    {
                        return _rdo1;
                    }

                    string Conecta = _mn.login_datos.instalacion_datos.Conexion;
                    string Comando = "update p_trabajadores " +
                                     "set trat = 2 " +
                                     "where id = '" + DatosEnP_Trabajadores.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                    TablaLog _esta = new TablaLog();
                    TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_trabajadores");
                    if (_busca != null)
                    {
                        TrabajadoresAdmin Empleado = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.id = '" + Id + "' ")[0];
                        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "M", Empleado.CodEmpresa + Empleado.Codigo);
                    }

                    SqlConnection Conexion = new SqlConnection(Conecta);
                    Conexion.Open();
                    SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                    EstaInst.ExecuteNonQuery();
                    Conexion.Close();
                }
            }
            else
            {
                TablasBorres _este = new TablasBorres();
                string _rdo1 = _este.BorrePrevio(_mn, "c_trabajadores", Id);
                if (string.IsNullOrEmpty(_rdo1) == false)
                {
                    return _rdo1;
                }

                TablaLog _esta = new TablaLog();
                TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_trabajadores");
                if (_busca != null)
                {
                    TrabajadoresAdmin Empleado = new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.id = '" + Id + "' ")[0];
                    _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "B", Empleado.CodEmpresa + Empleado.Codigo);
                }

                string Conecta = _mn.login_datos.instalacion_datos.Conexion;
                string Comando = "delete from c_trabajadores " +
                                 "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                SqlConnection Conexion = new SqlConnection(Conecta);
                Conexion.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }

            return "";
        }

        public int EditarCodigo(ManagerNomina _mn, string Codigo, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_trabajadores set codigo = '" + Codigo + "' " +
                             "where id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return 1;
        }

        public int ActualizarIncidenciaContinuada(ManagerNomina _mn, int TrabId, Incidencias LaIncidencia)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update p_trabajadores set inco_id = '" + LaIncidencia.Identificador + "' " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and trab_id = '" + TrabId + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return 1;
        }

        public int CambiarEmpresa(ManagerNomina _mn, int EmpresaId, int TrabId)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_trabajadores set empresa_id = '" + EmpresaId + "' " +
                             "where id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                Conecta = _mn.login_datos.instalacion_datos.Conexion;
                Comando = "update p_trabajadores set empr_id = '" + EmpresaId + "' " +
                                 "where trab_id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                Conexion = new SqlConnection(Conecta);
                Conexion.Open();
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }
            return 1;
        }

        public void CambiarEmail(ManagerNomina _mn, int TrabId, string Email)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update c_trabajadores set email = '" + Email + "' " +
                             "where id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public TrabajadoresCP Get_TrabajadorCP(ManagerNomina _mn, int Identificador)
        {
            if (Identificador == -1)
            {
                return new TrabajadoresCP();
            }

            //string andempresa = " ";
            //if (_mn.login_datos.empresa_actual > 0)
            //{
            //    andempresa = " and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
            //}

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " +
                             "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "left join a_logines on a_logines.trab_id = c_trabajadores.id " +
                             "left join t_trabajadorpuesto on t_trabajadorpuesto.trab_id = c_trabajadores.id " +
                             "left join t_maestropuestos on t_maestropuestos.id = t_trabajadorpuesto.puesto_id " +
                             "left join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                             "left join c_grupos CGD1 on CGD1.id = c_trabajadores.div1_id " +
                             "left join c_grupos CGD2 on CGD2.id = c_trabajadores.div2_id " +
                             "left join c_grupos CGD3 on CGD3.id = c_trabajadores.div3_id " +
                             "left join c_grupos CGD4 on CGD4.id = c_trabajadores.div4_id " +
                             "left join t_maestropuestos CGR8 on CGR8.id = c_trabajadores.expt_id " +
                             "left join p_TerminalesGruposCab on p_TerminalesGruposCab.id = p_trabajadores.tegr_id " +
                             "left join c_localidades on c_localidades.id = c_trabajadores.poblacion_id " +
                             "left join c_provincia on c_provincia.id = c_trabajadores.provincia_id " +
                             "left join p_horariosgruposcab on p_horariosgruposcab.id = p_trabajadores.gruh_id " +
                             "where c_trabajadores.id = '" + Identificador + "' " +
                             //andempresa + " " +
                             "and c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            if (_mn.login_datos.instalacion_datos.TieneCP == "N")
            {
                Comando = Comando.Replace("select distinct p_trabajadores.id,p_trabajadores.empr_id,p_trabajadores.trab_id,",
                                          "select distinct c_trabajadores.id,c_trabajadores.empresa_id empr_id,c_trabajadores.id trab_id,");
            }

            TrabajadoresCP R = new TrabajadoresCP();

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
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return R;
        }

        public int ComprobarCodigo(ManagerNomina _mn, string Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo  2=se repite nombre

            string _condicion = "";

            if (Identificador == -1)
            {
                // Alta
                _condicion = "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' " +
                             //"and c_trabajadores.codigo = FORMAT(" + Codigo + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ")";
                             "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ")";
            }
            else
            {
                // Modificacion
                _condicion = "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' " +
                             "and id <> " + Identificador + " " +
                             "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ")";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_trabajadores.id " +
                      "from c_trabajadores " +
                      "inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                      _condicion;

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

            Comando = "select c_trabajadores.nombre " +
                      "from c_trabajadores " + _condicion;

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

        public int GetIdTrabajador(ManagerNomina _mn, int EmpresaId, string Codigo)
        {
            int Identificador = -1;
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string _litwhereempresa = "";
            if (EmpresaId > 0)
            {
                _litwhereempresa = "and c_trabajadores.empresa_id = '" + EmpresaId + "' ";
            }

            Comando = "select top 1 c_trabajadores.id " +
                      "from c_trabajadores " +
                      " where c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         _litwhereempresa + " " +
                         "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ")";
            //"and c_trabajadores.codigo = FORMAT(" + Codigo + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ")";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Identificador = Convert.ToInt32(reader["id"]);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return Identificador;
        }

        public int GetIdTrabajadorAmenabar(ManagerNomina _mn, int EmpresaId, string Codigo)
        {
            int Identificador = -1;
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;


            Comando = "select c_trabajadores.id " +
                      "from c_trabajadores " +
                      " where c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         "and c_trabajadores.empresa_id = '" + EmpresaId + "' " +
                         "and c_trabajadores.codigo = '" + Codigo + "' ";
            //"and c_trabajadores.codigo = FORMAT(" + Codigo + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ")";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Identificador = Convert.ToInt32(reader["id"]);
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return Identificador;
        }

        public List<TrabajadoresCP> GetCodEmpresayCodTrabajador_DesdeId(ManagerNomina _mn, int TrabId)
        {
            List<TrabajadoresCP> _rdo = new List<TrabajadoresCP>();

            string _litwhere = "";
            if (TrabId > 0)
            {
                _litwhere = " and c_trabajadores.Id = '" + TrabId + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_empresas.empresa , c_Trabajadores.codigo, c_trabajadores.Id " +
                      "from c_trabajadores " +
                      "inner join c_Empresas on c_Empresas.id = c_Trabajadores.empresa_id " +
                      "where c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      _litwhere;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP _este = new TrabajadoresCP();
                        _este.Id = Convert.ToInt32(reader["Id"]);
                        _este.CodigoEmpresa = Convert.ToString(reader["empresa"]);
                        _este.CodigoTrabajador = Convert.ToString(reader["codigo"]);
                        _rdo.Add(_este);

                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _rdo;
        }

        public List<TrabajadoresCP.TrabajadoresCPCodNom> ListaTrabajadoresCodigoYNombre(ManagerNomina _mn,
                                                                                        string litwhere,
                                                                                        string litwhereptrabajadores)
        {
            List<TrabajadoresCP.TrabajadoresCPCodNom> LosTopes = new List<TrabajadoresCP.TrabajadoresCPCodNom>();
            string Comando = ""; string _s = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string CodigoLOPD = "";

            string joinempresa = " ";
            if (_mn.login_datos.empresa_actual > 0)
            {
                if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
                {
                    joinempresa = " and c_trabajadores.empresa_id = '" + _mn.login_datos.DatosLogin.Empresa + "' ";
                }
                else
                {
                    joinempresa = "and c_trabajadores.empresa_id = '" + _mn.login_datos.empresa_actual + "' ";
                }
            }

            Comando = "select c_trabajadores.id, c_trabajadores.codigo, " +
                         "isnull(c_trabajadores.apellido1,'') + ' ' + isnull(c_trabajadores.apellido2,'') + ' ' + isnull(c_trabajadores.nombre,'') apellidosynombre, " +
                          "isnull(c_trabajadores.nombre,'') nombre, " +
                         "isnull(p_trabajadores.trat,-1) trat, " +
                         "isnull(p_trabajadores.tarj,'') tarj, " +
                         "isnull(p_trabajadores.tar2,'') tar2, " +
                         "isnull(p_turnosmaestros.codigo,-1) codigo, " +
                         "isnull(c_empresas.empresa,'') empresa, " +
                         "p_trabajadores.ftde, " +
                         "p_trabajadores.ftha, " +
                         "isnull(c_trabajadores.tratportal,'N') tratportal, " +
                         "isnull(c_trabajadores.director,'N') director, " +
                         "isnull(c_trabajadores.comoper,'N') comoper " +
                  "from c_trabajadores " +
                  "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                  "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                                               litwhereptrabajadores + " " +
                  "left join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                  "where c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                  litwhere + " " +
                  joinempresa + " " +
                  "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                  "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                  "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                  "order by p_trabajadores.trat, apellidosynombre";

            if (_mn.login_datos.instalacion_datos.TieneCP == "N")
            {
                Comando = Comando.Replace("select p_trabajadores.id",
                                          "select c_trabajadores.id");
            }
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                Comando = Comando.Replace("left join p_trabajadores", "inner join p_trabajadores");
                //Comando = Comando.Replace("left join p_turnosmaestros", "inner join p_turnosmaestros");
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
                        TrabajadoresCP.TrabajadoresCPCodNom ElTope = new TrabajadoresCP.TrabajadoresCPCodNom();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Empresa = reader["empresa"].ToString();
                        ElTope.Codigo = Convert.ToString(reader["codigo"]);
                        ElTope.Trat = Convert.ToInt32(reader["trat"]);
                        ElTope.ApellidosYNombre = Convert.ToString(reader["apellidosynombre"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        ElTope.TratPortal = Convert.ToString(reader["tratportal"]);
                        ElTope.Director = Convert.ToString(reader["director"]);
                        ElTope.Comoper = Convert.ToString(reader["comoper"]);

                        _s = Convert.ToString(reader["ftde"]);
                        if (string.IsNullOrEmpty(_s)) { } else { ElTope.FechaDesde = Convert.ToDateTime(_s); }
                        _s = Convert.ToString(reader["ftha"]);
                        if (string.IsNullOrEmpty(_s)) { } else { ElTope.FechaHasta = Convert.ToDateTime(_s); }


                        CodigoLOPD += reader["empresa"].ToString() + ElTope.Codigo + ", ";

                        //if (_mn.login_datos.instalacion_datos.TieneNO == "S")
                        //{
                        //    DatosPersonales _ennomina = new DatosPersonales().Get_DatosEnNomina(Convert.ToString(reader["empresa"]), ElTope.Codigo);
                        //    if (_ennomina != null)
                        //    {
                        //        ElTope.ApellidosYNombre = _ennomina.NombreCompleto;
                        //    }
                        //}

                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }


            //TablaLog _esta = new TablaLog();
            //TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_trabajadores");
            //if (_busca != null)
            //{
            //    if (CodigoLOPD.Length < 8000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD);
            //    }
            //    if (CodigoLOPD.Length >= 8000 && CodigoLOPD.Length < 16000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD.Substring(0, 7999));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD.Substring(7999, CodigoLOPD.Length - 8000));
            //    }
            //    if (CodigoLOPD.Length >= 16000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD.Substring(0, 7999));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD.Substring(7999, CodigoLOPD.Length - 16000));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_trabajadores", "C", CodigoLOPD.Substring(15999, CodigoLOPD.Length - 8000));
            //    }
            //}

            return LosTopes;
        }

        public List<TrabajadoresCP> ListaTurnosMaestros(ManagerNomina _mn)
        {
            List<TrabajadoresCP> LosTopes = new List<TrabajadoresCP>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select p_turnosmaestros.id, CAST(p_turnosmaestros.codigo AS VARCHAR) + ' -  ' + p_turnosmaestros.nombre nombre " +
                      "from p_turnosmaestros ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP ElTope = new TrabajadoresCP();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<TrabajadoresCP> Get_TrabajadoresCodigoYNombre(ManagerNomina _mn)
        {
            List<TrabajadoresCP> _rdo = new List<TrabajadoresCP>();

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select p_trabajadores.id,p_trabajadores.trab_id,p_trabajadores.trat," +
                             "c_trabajadores.codigo,tarj,tar2,cale_id, " +
                             "isnull(c_trabajadores.apellido1,'') apellido1," +
                             "isnull(c_trabajadores.apellido2,'') apellido2," +
                             "isnull(c_trabajadores.nombre,'') nombre, " +
                             "p_turnosmaestros.bdsi, p_turnosmaestros.nodisi, " +
                             "isnull(p_trabajadores.tegr_id, -1) tegr_id,isnull(p_terminalesgruposcab.nombre, '') tegrNombre " +
                             "from c_trabajadores " +
                             "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "left join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                             "left join p_TerminalesGruposCab on p_TerminalesGruposCab.id = p_trabajadores.tegr_id " +
                             "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            if (_mn.login_datos.instalacion_datos.TieneCP == "N")
            {
                Comando = Comando.Replace("select p_trabajadores.id",
                                          "select c_trabajadores.id");
            }
            else
            {
                Comando += " and p_trabajadores.id is not null ";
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
                        TrabajadoresCP R = new TrabajadoresCP();

                        R.Id = Convert.ToInt32(reader["id"]);
                        R.Trab_id = Convert.ToInt32(reader["trab_id"]);
                        R.Codigo = Convert.ToString(reader["codigo"]);
                        R.Tarj = Convert.ToString(reader["tarj"]);
                        R.Tar2 = Convert.ToString(reader["tar2"]);
                        R.Trat = Convert.ToInt32(reader["trat"]);
                        R.Cale = Convert.ToInt32(reader["cale_id"]);
                        R.Apellido1 = Convert.ToString(reader["apellido1"]);
                        R.Apellido2 = Convert.ToString(reader["apellido2"]);
                        R.Nombre = Convert.ToString(reader["nombre"]);
                        R.ApellidosyNombre = R.Apellido1 + " " + R.Apellido2 + ", " + R.Nombre;
                        R.CodigoyApellidosyNombre = R.Codigo + "-" + R.ApellidosyNombre;
                        R.Bdsi = Convert.ToString(reader["bdsi"]);
                        R.Nodisi = Convert.ToString(reader["nodisi"]);
                        R.GrupoTermiPermitidos = Convert.ToInt32(reader["tegr_id"]);
                        R.GrupoTermiPermitidosNombre = Convert.ToString(reader["tegrNombre"]);

                        R.TarjUltimos6 = ""; R.Tar2Ultimos6 = "";
                        if (R.Tarj.Length == 8)
                        {
                            R.TarjUltimos6 = R.Tarj.Substring(2, 6);
                        }
                        if (R.Tar2.Length == 8)
                        {
                            R.Tar2Ultimos6 = R.Tar2.Substring(2, 6);
                        }
                        _rdo.Add(R);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _rdo;
        }

        public TrabajadoresCP MoverReaderAClase(ManagerNomina _mn, SqlDataReader reader)
        {
            string _s = "";

            TrabajadoresCP R = new TrabajadoresCP();

            R.Id = Convert.ToInt32(reader["id"]);
            R.Empresa = Convert.ToInt32(reader["empresa_id"]);
            R.Trab_id = Convert.ToInt32(reader["trab_id"]);
            R.ApellidosyNombre = Convert.ToString(reader["APELLIDOS"]) + ", " + Convert.ToString(reader["Nombre"]);
            R.Codigo = Convert.ToString(reader["codigo"]);

            //R.Cale = 0;
            R.Cale = Convert.ToInt32(reader["cale_id"]);
            R.CaleStr = "";
            if (R.Cale > 0)
            {
                R.CaleCodigo = "";
                R.CaleStr = "";
            }
            R.Trat = 0;
            R.Inco = 0;
            R.Dvac = 0;
            R.Dva2 = 0;
            R.Dva3 = 0;
            R.Dva4 = 0;
            R.Inc1 = 0;
            R.Val1 = 0;
            R.Inc2 = 0;
            R.Val2 = 0;
            R.Inc3 = 0;
            R.Val3 = 0;
            R.Inc4 = 0;
            R.Val4 = 0;
            R.Inc5 = 0;
            R.Val5 = 0;
            R.Inc6 = 0;
            R.Val6 = 0;
            R.Coi1 = 0;
            R.Aci1 = 0;
            R.Coi2 = 0;
            R.Aci2 = 0;
            R.Coi3 = 0;
            R.Aci3 = 0;
            R.Coi4 = 0;
            R.Aci4 = 0;
            R.Coi5 = 0;
            R.Aci5 = 0;
            R.Coi6 = 0;
            R.Aci6 = 0;
            R.Coi7 = 0;
            R.Aci7 = 0;
            R.Coi8 = 0;
            R.Aci8 = 0;
            R.Coi9 = 0;
            R.Aci9 = 0;
            R.Coi0 = 0;
            R.Aci0 = 0;
            R.Acb1 = 0;
            R.Acb2 = 0;
            R.Acb3 = 0;
            R.Enb1 = 0;
            R.Enb2 = 0;
            R.Enb3 = 0;
            R.Mab1 = 0;
            R.Mab2 = 0;
            R.Mab3 = 0;
            R.Inc7 = 0;
            R.Val7 = 0;
            R.Inc8 = 0;
            R.Val8 = 0;
            R.Inc9 = 0;
            R.Val9 = 0;
            R.In10 = 0;
            R.Va10 = 0;
            R.In11 = 0;
            R.Va11 = 0;
            R.In12 = 0;
            R.Va12 = 0;
            R.In13 = 0;
            R.Va13 = 0;
            R.In14 = 0;
            R.Va14 = 0;
            R.In15 = 0;
            R.Va15 = 0;
            R.In16 = 0;
            R.Va16 = 0;
            R.In17 = 0;
            R.Va17 = 0;
            R.In18 = 0;
            R.Va18 = 0;
            R.In19 = 0;
            R.Va19 = 0;
            R.In20 = 0;
            R.Va20 = 0;
            R.Grc0 = 0;
            R.Code = 0;
            R.Div2 = 0;
            R.Div3 = 0;
            R.Gruh = 0;
            R.Maob = 0;
            R.Per1 = 0;
            R.Mail = 0;
            R.Foho = 0;
            R.Fohm = 0;
            R.Fohx = 0;
            R.Fohj = 0;
            R.Fohv = 0;
            R.Fohs = 0;
            R.Fohd = 0;
            R.Div4 = 0;
            R.Unli = 0;

            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                R.Tarj = Convert.ToString(reader["tarj"]);
                R.Vers = Convert.ToString(reader["vers"]);
                R.Cale = Convert.ToInt32(reader["cale_id"]);
                R.Inco = Convert.ToInt32(reader["inco_id"]);
                R.Dvac = Convert.ToDecimal(reader["dvac"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Dva2 = Convert.ToDecimal(reader["dva2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Dva3 = Convert.ToDecimal(reader["dva3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Dva4 = Convert.ToDecimal(reader["dva4"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Inc1 = Convert.ToInt32(reader["inc1_id"]);
                R.Val1 = Convert.ToDecimal(reader["val1"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj1 = Convert.ToString(reader["baj1"]);
                R.Inc2 = Convert.ToInt32(reader["inc2_id"]);
                R.Val2 = Convert.ToDecimal(reader["val2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj2 = Convert.ToString(reader["baj2"]);
                R.Inc3 = Convert.ToInt32(reader["inc3_id"]);
                R.Val3 = Convert.ToDecimal(reader["val3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj3 = Convert.ToString(reader["baj3"]);
                R.Inc4 = Convert.ToInt32(reader["inc4_id"]);
                R.Val4 = Convert.ToDecimal(reader["val4"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj4 = Convert.ToString(reader["baj4"]);
                R.Inc5 = Convert.ToInt32(reader["inc5_id"]);
                R.Val5 = Convert.ToDecimal(reader["val5"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj5 = Convert.ToString(reader["baj5"]);
                R.Inc6 = Convert.ToInt32(reader["inc6_id"]);
                R.Val6 = Convert.ToDecimal(reader["val6"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj6 = Convert.ToString(reader["baj6"]);
                R.Maut = Convert.ToString(reader["maut"]);
                R.Pano = Convert.ToString(reader["pano"]);
                R.Coi1 = Convert.ToInt32(reader["coi1_id"]);
                R.Aci1 = Convert.ToDecimal(reader["aci1"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi2 = Convert.ToInt32(reader["coi2_id"]);
                R.Aci2 = Convert.ToDecimal(reader["aci2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi3 = Convert.ToInt32(reader["coi3_id"]);
                R.Aci3 = Convert.ToDecimal(reader["aci3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi4 = Convert.ToInt32(reader["coi4_id"]);
                R.Aci4 = Convert.ToDecimal(reader["aci4"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Soci = Convert.ToString(reader["soci"]);
                R.Coi5 = Convert.ToInt32(reader["coi5_id"]);
                R.Aci5 = Convert.ToDecimal(reader["aci5"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi6 = Convert.ToInt32(reader["coi6_id"]);
                R.Aci6 = Convert.ToDecimal(reader["aci6"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi7 = Convert.ToInt32(reader["coi7_id"]);
                R.Aci7 = Convert.ToDecimal(reader["aci7"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi8 = Convert.ToInt32(reader["coi8_id"]);
                R.Aci8 = Convert.ToDecimal(reader["aci8"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi9 = Convert.ToInt32(reader["coi9_id"]);
                R.Aci9 = Convert.ToDecimal(reader["aci9"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Coi0 = Convert.ToInt32(reader["coi0_id"]);
                R.Aci0 = Convert.ToDecimal(reader["aci0"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Des1 = Convert.ToString(reader["des1"]);
                R.Des2 = Convert.ToString(reader["des2"]);
                R.Des3 = Convert.ToString(reader["des3"]);
                R.Des4 = Convert.ToString(reader["des4"]);
                R.Des5 = Convert.ToString(reader["des5"]);
                R.Des6 = Convert.ToString(reader["des6"]);
                R.Des7 = Convert.ToString(reader["des7"]);
                R.Des8 = Convert.ToString(reader["des8"]);
                R.Des9 = Convert.ToString(reader["des9"]);
                R.Des0 = Convert.ToString(reader["des0"]);
                R.Acb1 = Convert.ToDecimal(reader["acb1"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib1 = Convert.ToString(reader["tib1"]);
                R.Acb2 = Convert.ToDecimal(reader["acb2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib2 = Convert.ToString(reader["tib2"]);
                R.Acb3 = Convert.ToDecimal(reader["acb3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib3 = Convert.ToString(reader["tib3"]);
                R.Enb1 = Convert.ToDecimal(reader["enb1"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib4 = Convert.ToString(reader["tib4"]);
                R.Enb2 = Convert.ToDecimal(reader["enb2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib5 = Convert.ToString(reader["tib5"]);
                R.Enb3 = Convert.ToDecimal(reader["enb3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib6 = Convert.ToString(reader["tib6"]);
                R.Mab1 = Convert.ToDecimal(reader["mab1"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib7 = Convert.ToString(reader["tib7"]);
                R.Mab2 = Convert.ToDecimal(reader["mab2"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib8 = Convert.ToString(reader["tib8"]);
                R.Mab3 = Convert.ToDecimal(reader["mab3"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Tib9 = Convert.ToString(reader["tib9"]);
                R.Inc7 = Convert.ToInt32(reader["inc7_id"]);
                R.Val7 = Convert.ToDecimal(reader["val7"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj7 = Convert.ToString(reader["baj7"]);
                R.Inc8 = Convert.ToInt32(reader["inc8_id"]);
                R.Val8 = Convert.ToDecimal(reader["val8"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj8 = Convert.ToString(reader["baj8"]);
                R.Inc9 = Convert.ToInt32(reader["inc9_id"]);
                R.Val9 = Convert.ToDecimal(reader["val9"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Baj9 = Convert.ToString(reader["baj9"]);
                R.In10 = Convert.ToInt32(reader["in10_id"]);
                R.Va10 = Convert.ToDecimal(reader["va10"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba10 = Convert.ToString(reader["ba10"]);
                R.In11 = Convert.ToInt32(reader["in11_id"]);
                R.Va11 = Convert.ToDecimal(reader["va11"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba11 = Convert.ToString(reader["ba11"]);
                R.In12 = Convert.ToInt32(reader["in12_id"]);
                R.Va12 = Convert.ToDecimal(reader["va12"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba12 = Convert.ToString(reader["ba12"]);
                R.In13 = Convert.ToInt32(reader["in13_id"]);
                R.Va13 = Convert.ToDecimal(reader["va13"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba13 = Convert.ToString(reader["ba13"]);
                R.In14 = Convert.ToInt32(reader["in14_id"]);
                R.Va14 = Convert.ToDecimal(reader["va14"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba14 = Convert.ToString(reader["ba14"]);
                R.In15 = Convert.ToInt32(reader["in15_id"]);
                R.Va15 = Convert.ToDecimal(reader["va15"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba15 = Convert.ToString(reader["ba15"]);
                R.In16 = Convert.ToInt32(reader["in16_id"]);
                R.Va16 = Convert.ToDecimal(reader["va16"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba16 = Convert.ToString(reader["ba16"]);
                R.In17 = Convert.ToInt32(reader["in17_id"]);
                R.Va17 = Convert.ToDecimal(reader["va17"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba17 = Convert.ToString(reader["ba17"]);
                R.In18 = Convert.ToInt32(reader["in18_id"]);
                R.Va18 = Convert.ToDecimal(reader["va18"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba18 = Convert.ToString(reader["ba18"]);
                R.In19 = Convert.ToInt32(reader["in19_id"]);
                R.Va19 = Convert.ToDecimal(reader["va19"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba19 = Convert.ToString(reader["ba19"]);
                R.In20 = Convert.ToInt32(reader["in20_id"]);
                R.Va20 = Convert.ToDecimal(reader["va20"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ba20 = Convert.ToString(reader["ba20"]);
                R.Ctr1 = Convert.ToString(reader["ctr1"]);
                R.Ctr2 = Convert.ToString(reader["ctr2"]);
                R.Ctr3 = Convert.ToString(reader["ctr3"]);
                R.Ctr4 = Convert.ToString(reader["ctr4"]);
                R.Ctr5 = Convert.ToString(reader["ctr5"]);
                R.Ctr6 = Convert.ToString(reader["ctr6"]);
                R.Ctr7 = Convert.ToString(reader["ctr7"]);
                R.Ctr8 = Convert.ToString(reader["ctr8"]);
                R.Ctr9 = Convert.ToString(reader["ctr9"]);
                R.Ctr0 = Convert.ToString(reader["ctr0"]);
                R.Grc0 = Convert.ToInt32(reader["grc0"]);

                _s = Convert.ToString(reader["fcre"]);
                if (string.IsNullOrEmpty(_s)) { R.FcreStr = ""; } else { R.Fcre = Convert.ToDateTime(_s); R.FcreStr = Convert.ToDateTime(_s).ToShortDateString(); }
                _s = Convert.ToString(reader["ftde"]);
                if (string.IsNullOrEmpty(_s)) { R.FtdeStr = ""; } else { R.Ftde = Convert.ToDateTime(_s); R.FtdeStr = Convert.ToDateTime(_s).ToShortDateString(); }
                _s = Convert.ToString(reader["ftha"]);
                if (string.IsNullOrEmpty(_s)) { R.FthaStr = ""; } else { R.Ftha = Convert.ToDateTime(_s); R.FthaStr = Convert.ToDateTime(_s).ToShortDateString(); }
                _s = Convert.ToString(reader["fvai"]);
                if (string.IsNullOrEmpty(_s)) { R.FvaiStr = ""; } else { R.Fvai = Convert.ToDateTime(_s); R.FvaiStr = Convert.ToDateTime(_s).ToShortDateString(); }

                R.Code = Convert.ToDecimal(reader["code"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Div2 = Convert.ToInt32(reader["div2_id"]);
                R.Div3 = Convert.ToInt32(reader["div3_id"]);
                R.Gruh = Convert.ToInt32(reader["gruh_id"]);
                R.GruhCodigoyNombre = "";
                if (Convert.ToInt32(reader["gruhcodigo"]) > 0)
                {
                    R.GruhCodigoyNombre = Convert.ToString(reader["gruhcodigo"]) + "-" + Convert.ToString(reader["gruhnombre"]);
                }
                R.Tar2 = Convert.ToString(reader["tar2"]);
                R.Pomo = Convert.ToString(reader["pomo"]);

                _s = Convert.ToString(reader["fbaj"]);
                if (string.IsNullOrEmpty(_s)) { R.FbajStr = ""; } else { R.Fbaj = Convert.ToDateTime(_s); R.FbajStr = Convert.ToDateTime(_s).ToShortDateString(); }

                R.Maob = Convert.ToInt32(reader["maob"]);
                R.Per1 = Convert.ToInt32(reader["per1_id"]);
                R.Pofi = Convert.ToString(reader["pofi"]);

                _s = Convert.ToString(reader["mepo"]);
                if (string.IsNullOrEmpty(_s)) { R.MepoStr = ""; } else { R.Mepo = Convert.ToDateTime(_s); R.MepoStr = Convert.ToDateTime(_s).ToString("HH:mm"); }

                R.Mail = Convert.ToInt32(reader["mail"]);
                R.Eraf = Convert.ToString(reader["eraf"]);
                R.Foho = Convert.ToInt32(reader["foho_id"]);
                R.Fohm = Convert.ToInt32(reader["fohm_id"]);
                R.Fohx = Convert.ToInt32(reader["fohx_id"]);
                R.Fohj = Convert.ToInt32(reader["fohj_id"]);
                R.Fohv = Convert.ToInt32(reader["fohv_id"]);
                R.Fohs = Convert.ToInt32(reader["fohs_id"]);
                R.Fohd = Convert.ToInt32(reader["fohd_id"]);
                R.Fcdi = Convert.ToString(reader["fcdi"]);
                R.Rele = Convert.ToString(reader["rele"]);
                R.Div4 = Convert.ToInt32(reader["div4_id"]);
                R.Unli = Convert.ToInt32(reader["unli_id"]);
                R.Hoex = Convert.ToString(reader["hoex"]);

                _s = Convert.ToString(reader["Dfhe"]);
                if (string.IsNullOrEmpty(_s)) { R.DfheStr = ""; } else { R.Dfhe = Convert.ToDateTime(_s); R.DfheStr = Convert.ToDateTime(_s).ToShortDateString(); }

                _s = Convert.ToString(reader["Hfhe"]);
                if (string.IsNullOrEmpty(_s)) { R.HfheStr = ""; } else { R.Hfhe = Convert.ToDateTime(_s); R.HfheStr = Convert.ToDateTime(_s).ToShortDateString(); }

                _s = Convert.ToString(reader["nuhe"]);
                if (string.IsNullOrEmpty(_s)) { R.NuheStr = ""; } else { R.Nuhe = Convert.ToDateTime(_s); R.NuheStr = Convert.ToDateTime(_s).ToString("HH:mm"); }

                _s = Convert.ToString(reader["Hhcu"]);
                if (string.IsNullOrEmpty(_s)) { R.HhcuStr = ""; } else { R.Hhcu = Convert.ToDateTime(_s); R.HhcuStr = Convert.ToDateTime(_s).ToString("HH:mm"); }

                R.Dicu = Convert.ToString(reader["Dicu"]);
                R.TieneHuella = Convert.ToString(reader["tienehuella"]);
                R.FicharMovil = Convert.ToString(reader["FicharMovil"]);
                R.AjustarPlan = Convert.ToString(reader["AjustarPlan"]);
                R.FicharMovilGeo = Convert.ToString(reader["FicharMovilGeo"]);
                R.CompletarMarcajes = Convert.ToString(reader["completarmarcajes"]);
                R.JRedu = Convert.ToString(reader["jredu"]);
                if (string.IsNullOrEmpty(R.JRedu)) { R.JRedu = "N"; }
                R.TryOut = Convert.ToString(reader["tryout"]);
                if (string.IsNullOrEmpty(R.TryOut)) { R.TryOut = "N"; }
                R.Foma = Convert.ToString(reader["foma"]);
                if (string.IsNullOrEmpty(R.Foma)) { R.Foma = "N"; }
                R.Canarias = Convert.ToString(reader["canarias"]);
                if (string.IsNullOrEmpty(R.Canarias)) { R.Canarias = "N"; }
                R.GrupoTermiPermitidos = Convert.ToInt32(reader["tegr_id"]);
                R.GrupoTermiPermitidosNombre = Convert.ToString(reader["tegrNombre"]);
                R.PuedeComunicar = Convert.ToString(reader["PuedeComunicar"]);
                if (string.IsNullOrEmpty(R.PuedeComunicar)) { R.PuedeComunicar = "N"; }
                R.PuedeElegirResp = Convert.ToString(reader["PuedeElegirResp"]);
                if (string.IsNullOrEmpty(R.PuedeElegirResp)) { R.PuedeElegirResp = "N"; }

                R.TratPortal = Convert.ToString(reader["TratPortal"]);
                R.Director = Convert.ToString(reader["Director"]);

                R.TarjUltimos6 = ""; R.Tar2Ultimos6 = "";
                if (R.Tarj.Length == 8)
                {
                    R.TarjUltimos6 = R.Tarj.Substring(2, 6);
                }
                if (R.Tar2.Length == 8)
                {
                    R.Tar2Ultimos6 = R.Tar2.Substring(2, 6);
                }
            }

            // c_trabajadores
            R.Apellido1 = Convert.ToString(reader["apellido1"]);
            R.Apellido2 = Convert.ToString(reader["apellido2"]);
            R.Nombre = Convert.ToString(reader["nombre"]);

            R.FechaNacimientoStr = Convert.ToString(reader["fechanaci"] is DBNull ? "" : Convert.ToDateTime(reader["fechanaci"]).ToShortDateString());
            R.FechaNacimiento = Convert.ToDateTime(reader["fechanaci"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaNacimientoStr));
            R.Sexo = Convert.ToString(reader["Sexo"]);
            R.Edad = Convert.ToInt32(reader["Edad"]);

            _s = Convert.ToString(reader["identificacion_id"]).Trim();
            if (_s != "1" && _s != "2" && _s != "6" && _s != "9")
            {
                _s = "1";
            }
            R.TipoDni = _s;
            R.Dni = Convert.ToString(reader["dni"]);
            R.ClaveDomicilio = Convert.ToInt32(reader["clavedomi_id"]);
            R.Domicilio = Convert.ToString(reader["domicilio"]);
            R.Numero = Convert.ToString(reader["numero"]);
            R.Letra = Convert.ToString(reader["letra"]);
            R.Piso = Convert.ToString(reader["piso"]);
            R.Mano = Convert.ToString(reader["mano"]);

            R.CPostal = Convert.ToString(reader["cpostal"]);
            R.Poblacion = Convert.ToInt32(reader["poblacion_id"] is DBNull ? -1 : Convert.ToInt32(reader["poblacion_id"]));
            R.PoblacionNombre = Convert.ToString(reader["poblacionnombre"]);
            R.Provincia = Convert.ToInt32(reader["provincia_id"] is DBNull ? -1 : Convert.ToInt32(reader["provincia_id"]));
            R.ProvinciaNombre = Convert.ToString(reader["provincianombre"]);
            R.Pais = Convert.ToInt32(reader["pais_id"] is DBNull ? -1 : Convert.ToInt32(reader["pais_id"]));
            if (R.Pais == 0)
            {
                if (_mn.login_datos.maestropaises != null)
                {
                    R.Pais = _mn.login_datos.maestropaises.Find(x => x.Codigo == 724).Identificador;
                }
            }

            R.Telefono1 = Convert.ToString(reader["telf1"]);
            R.Telefono2 = Convert.ToString(reader["telf2"]);
            R.Telfemer = Convert.ToString(reader["telfemer"]);
            R.Telfempr = Convert.ToString(reader["telfempr"]);
            R.Carnet = Convert.ToString(reader["carnet"]);
            R.Pasapo = Convert.ToString(reader["pasapo"]);
            R.Comoper = Convert.ToString(reader["comoper"]);
            R.FechaCarnetStr = Convert.ToString(reader["fechacarnet"] is DBNull ? "" : Convert.ToDateTime(reader["fechacarnet"]).ToShortDateString());
            R.FechaCarnet = Convert.ToDateTime(reader["fechacarnet"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaCarnetStr));
            R.FechaPasapoStr = Convert.ToString(reader["fechapasapo"] is DBNull ? "" : Convert.ToDateTime(reader["fechapasapo"]).ToShortDateString());
            R.FechaPasapo = Convert.ToDateTime(reader["fechapasapo"] is DBNull ? Convert.ToDateTime(null) : Convert.ToDateTime(R.FechaPasapoStr));

            R.Email = Convert.ToString(reader["email"]);
            R.Email2 = Convert.ToString(reader["email2"]);
            R.PdfContrasena = Convert.ToString(reader["contrasenapdf"]);
            R.Imagen = Convert.ToString(reader["imagen"]);

            R.Div1 = Convert.ToInt32(reader["div1_id"] is DBNull ? -1 : Convert.ToInt32(reader["div1_id"]));
            R.Div2 = Convert.ToInt32(reader["div2_id"] is DBNull ? -1 : Convert.ToInt32(reader["div2_id"]));
            R.Div3 = Convert.ToInt32(reader["div3_id"] is DBNull ? -1 : Convert.ToInt32(reader["div3_id"]));
            R.Div4 = Convert.ToInt32(reader["div4_id"] is DBNull ? -1 : Convert.ToInt32(reader["div4_id"]));
            R.Unli = Convert.ToInt32(reader["unli_id"] is DBNull ? -1 : Convert.ToInt32(reader["unli_id"]));

            R.Div1Codigo = Convert.ToString(reader["div1cod"]);
            R.Div1Nombre = Convert.ToString(reader["div1nom"]);
            R.Div2Codigo = Convert.ToString(reader["div2cod"]);
            R.Div2Nombre = Convert.ToString(reader["div2nom"]);
            R.Div3Codigo = Convert.ToString(reader["div3cod"]);
            R.Div3Nombre = Convert.ToString(reader["div3nom"]);
            R.Div4Codigo = Convert.ToString(reader["div4cod"]);
            R.Div4Nombre = Convert.ToString(reader["div4nom"]);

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
            R.Canarias = Convert.ToString(reader["canarias"]);
            R.GrupoTermiPermitidos = Convert.ToInt32(reader["tegr_id"]);
            R.GrupoTermiPermitidosNombre = Convert.ToString(reader["tegrNombre"]);
            //R.Login = Convert.ToString(reader["login"]);
            //R.Contrasena = Convert.ToString(reader["contrasena"]);
            //if (string.IsNullOrEmpty(R.Contrasena) == false)
            //{
            //    R.Contrasena = this.MNom.CryptoAige("D", R.Contrasena);
            //}

            R.Puesto = Convert.ToString(reader["nombrepuesto"]);
            if (string.IsNullOrEmpty(R.Puesto))
            {
                R.Puesto = "";
            }
            R.CodigoPuesto = Convert.ToString(reader["codigopuesto"]);
            if (string.IsNullOrEmpty(R.CodigoPuesto))
            {
                R.CodigoPuesto = "";
            }

            R.DomicilioCompleto = R.Domicilio + ",  " +
                                  R.Numero + "  " +
                                  R.Piso + "  " +
                                  R.Letra + "  " +
                                  R.Mano;

            R.CCprov = Convert.ToString(reader["ccprov"]);
            R.CCCuenta = Convert.ToString(reader["cccuenta"]);
            R.CCdigi = Convert.ToString(reader["ccdigi"]);
            R.EstCivil = Convert.ToString(reader["estcivil"]);
            R.HijosHac = Convert.ToInt32(reader["hijoshac"]);
            // R.TpRetencion = Convert.ToDecimal(reader["tpretencion"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
            R.PuedeComunicar = Convert.ToString(reader["puedecomunicar"]);
            R.PuedeElegirResp = Convert.ToString(reader["puedeelegirresp"]);
            R.TratPortal = Convert.ToString(reader["TratPortal"]);
            R.Director = Convert.ToString(reader["Director"]);

            R.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
            R.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
            R.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);
            R.ApellidosyNombre = R.Apellido1 + " " + R.Apellido2 + ", " + R.Nombre;
            R.CodigoyApellidosyNombre = R.Codigo + "-" + R.ApellidosyNombre;
            R.EmpresaCodigoyApellidosyNombre = R.Empresa + R.Codigo + "-" + R.ApellidosyNombre;

            // c_empresas
            R.CodigoEmpresa = Convert.ToString(reader["CODEMPRESA"]);
            R.RazonSocial = Convert.ToString(reader["RAZONSOCIAL"]);
            R.CodigoTrabajador = Convert.ToString(reader["CODTRABAJADOR"]);
            R.CodigoEmpresaYTrabajador = R.CodigoEmpresa + R.CodigoTrabajador;
            R.Bdsi = Convert.ToString(reader["bdsi"]);
            R.Nodisi = Convert.ToString(reader["nodisi"]);
            R.Maut = "N";
            R.Menu_id = Convert.ToInt32(reader["menu_id"]);
            R.MenuMovil_id = Convert.ToInt32(reader["menumovil_id"]);
            R.Trat = Convert.ToInt32(reader["trat"]);
            R.TratNombre = "";
            switch (R.Trat)
            {
                case 0: R.TratNombre = "Alta"; break;
                case 2: R.TratNombre = "Baja"; break;
                case 7: R.TratNombre = "Invitación"; break;
                case 8: R.TratNombre = "Baja desde cambio"; break;
                case 9: R.TratNombre = "Alta sin CP"; break;
            }

            R.IrpfSolic = 0;

            return R;
        }

        public List<TrabajadoresCP> Get_ListaTrabajadores(ManagerNomina _mn, string litwhere)
        {
            string litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresCP> listatrabajadores = new List<TrabajadoresCP>();
            string Comando = comandoselect + " " +
                             "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "left join a_logines on a_logines.trab_id = c_trabajadores.id " +
                             "left join t_trabajadorpuesto on t_trabajadorpuesto.trab_id = c_trabajadores.id " +
                             "left join t_maestropuestos on t_maestropuestos.id = t_trabajadorpuesto.puesto_id " +
                             "left join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                             "left join c_grupos CGD1 on CGD1.id = c_trabajadores.div1_id " +
                             "left join c_grupos CGD2 on CGD2.id = c_trabajadores.div2_id " +
                             "left join c_grupos CGD3 on CGD3.id = c_trabajadores.div3_id " +
                             "left join c_grupos CGD4 on CGD4.id = c_trabajadores.div4_id " +
                             "left join t_maestropuestos CGR8 on CGR8.id = c_trabajadores.expt_id " +
                             "left join p_TerminalesGruposCab on p_TerminalesGruposCab.id = p_trabajadores.tegr_id " +
                             "left join c_localidades on c_localidades.id = c_trabajadores.poblacion_id " +
                             "left join c_provincia on c_provincia.id = c_trabajadores.provincia_id " +
                             "left join p_horariosgruposcab on p_horariosgruposcab.id = p_trabajadores.gruh_id " +
                             litwheremontado + " ";

            TrabajadoresCP R = new TrabajadoresCP();
            using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP _este = this.MoverReaderAClase(_mn, reader);
                        if (_este != null)
                        {
                            if (_este.Trab_id == 617)
                            {
                            }

                            //// Erreka: si es usuario de solo liquidaciones que no cuenten (tiene L + dni)
                            //if (_mn.login_datos.instalacion_datos.IdInstalacion == 104)
                            //{
                            //    if (string.IsNullOrEmpty(_este.Login) == false)
                            //    {
                            //        if (_este.Login.Substring(0, 1) == "L") 
                            //        {
                            //            continue;
                            //        }
                            //    }
                            //}
                            listatrabajadores.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return listatrabajadores;
        }

        public List<TrabajadoresCP> Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(ManagerNomina _mn, string litwhere)
        {

            string litwheremontado = " where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (!string.IsNullOrEmpty(litwhere))
            {
                litwheremontado = litwheremontado + " " + litwhere;
            }

            List<TrabajadoresCP> listatrabajadores = new List<TrabajadoresCP>();
            string Comando = comandoselectSinDatosDePuesto + " " +
                             "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                             "left join a_logines on a_logines.trab_id = c_trabajadores.id " +
                             "left join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                             "left join c_grupos CGD1 on CGD1.id = c_trabajadores.div1_id " +
                             "left join c_grupos CGD2 on CGD2.id = c_trabajadores.div2_id " +
                             "left join c_grupos CGD3 on CGD3.id = c_trabajadores.div3_id " +
                             "left join c_grupos CGD4 on CGD4.id = c_trabajadores.div4_id " +
                             "left join t_maestropuestos CGR8 on CGR8.id = c_trabajadores.expt_id " +
                             "left join p_TerminalesGruposCab on p_TerminalesGruposCab.id = p_trabajadores.tegr_id " +
                             "left join c_localidades on c_localidades.id = c_trabajadores.poblacion_id " +
                             "left join c_provincia on c_provincia.id = c_trabajadores.provincia_id " +
                             "left join p_horariosgruposcab on p_horariosgruposcab.id = p_trabajadores.gruh_id " +
                             litwheremontado + " ";

            TrabajadoresCP R = new TrabajadoresCP();
            using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP _este = this.MoverReaderAClase(_mn, reader);
                        if (_este != null)
                        {
                            if (_este.Trab_id == 617)
                            {
                            }

                            //// Erreka: si es usuario de solo liquidaciones que no cuenten (tiene L + dni)
                            //if (_mn.login_datos.instalacion_datos.IdInstalacion == 104)
                            //{
                            //    if (string.IsNullOrEmpty(_este.Login) == false)
                            //    {
                            //        if (_este.Login.Substring(0, 1) == "L") 
                            //        {
                            //            continue;
                            //        }
                            //    }
                            //}
                            listatrabajadores.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return listatrabajadores;
        }

        public List<TrabajadoresCP> ComprobarTrabajador(ManagerNomina _mn, string Codigo, int EmpresaId)
        {
            List<TrabajadoresCP> LosTopes = new List<TrabajadoresCP>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string condicion = "";
            EmpresaId = -1; // 04/02/2026
            if (EmpresaId != -1)
            {
                if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
                {
                    condicion += "and c_trabajadores.empresa_id = '" + _mn.login_datos.DatosLogin.Empresa + "' ";
                }
                else
                {
                    condicion += "and c_trabajadores.empresa_id = '" + EmpresaId + "' ";
                }
            }

            Comando = "select c_trabajadores.id,c_trabajadores.nombre, " +
                      "isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') APELLIDOS " +
                      "from c_trabajadores " +
                      "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                      "where  c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         //"and c_trabajadores.Codigo             = FORMAT(" + Codigo + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ") " +
                         "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                         condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP ElTope = new TrabajadoresCP();
                        var _Apellidos = Convert.ToString(reader["APELLIDOS"]);
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = _Apellidos + ", " + Convert.ToString(reader["nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                else
                {
                    TrabajadoresCP ElTope = new TrabajadoresCP();
                    ElTope.Id = -999;
                    ElTope.Nombre = "Error";
                    LosTopes.Add(ElTope);
                }
                connection.Close();
            }

            return LosTopes;
        }

        public List<TrabajadoresCP> ComprobarTrabajadorAltaEnCP(ManagerNomina _mn, string Codigo, int EmpresaId, string leeprimerpuesto)
        {
            List<TrabajadoresCP> LosTopes = new List<TrabajadoresCP>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            string condicion = "";
            EmpresaId = -1; // 04/02/2026
            if (EmpresaId != -1)
            {
                if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
                {
                    condicion += "and c_trabajadores.empresa_id = '" + _mn.login_datos.DatosLogin.Empresa + "' ";
                }
                else
                {
                    condicion += "and c_trabajadores.empresa_id = '" + EmpresaId + "' ";
                }
            }


            Comando = "select c_trabajadores.id,c_trabajadores.nombre, " +
                      "isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') APELLIDOS " +
                      "from c_trabajadores " +
                      "inner join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                      "where  c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and (p_trabajadores.trat = 0 or p_trabajadores.trat = 9) " +
                         "and c_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                         condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        TrabajadoresCP ElTope = new TrabajadoresCP();
                        var _Apellidos = Convert.ToString(reader["APELLIDOS"]);
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = _Apellidos + ", " + Convert.ToString(reader["nombre"]);
                        ElTope.Puesto = "";
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                else
                {
                    TrabajadoresCP ElTope = new TrabajadoresCP();
                    ElTope.Id = -999;
                    ElTope.Nombre = "Error";
                    ElTope.Puesto = "";
                    LosTopes.Add(ElTope);
                }
                connection.Close();
            }

        

            if (_mn.login_datos.PerfilGestionId != ManagerNomina.TIPOUSUARIO_PERSONAL && _mn.login_datos.DatosLogin.Comoper == "N" &&
                _mn.login_datos.TIENEPERSONASASUCARGO == "S" && LosTopes[0].Id != -999)
            {
                // Borrar los codigos que no sean de ese Responsable
                List<TrabDiv1Nombre> _losdeeste = new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(_mn, "S", "S", "S", _mn.login_datos.Trab_id, "N", "S");
                if (_losdeeste != null)
                {
                    if (_losdeeste.Count > 0)
                    {
                        int cantidadPositivos = _losdeeste.Count(t => t.TrabId > 0);
                        if (cantidadPositivos > 0)
                        {
                            var _idsExistentesR = new HashSet<int>(_losdeeste.Select(x => x.TrabId));
                            LosTopes.RemoveAll(x => !_idsExistentesR.Contains(x.Id));
                            if (LosTopes.Count == 0)
                            {
                                TrabajadoresCP ElTope = new TrabajadoresCP();
                                ElTope.Id = -999;
                                ElTope.Nombre = "Error";
                                ElTope.Puesto = "";
                                LosTopes.Add(ElTope);
                            }
                        }
                    }
                }
            }

            return LosTopes;
        }

        public List<TrabajadoresCP> ComprobarTrabajadorSoloCodigo(ManagerNomina _mn, string Codigo)
        {
            List<TrabajadoresCP> LosTopes = new List<TrabajadoresCP>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;


            Comando = "select c_trabajadores.id,c_trabajadores.nombre, " +
                      "isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') APELLIDOS " +
                      "from c_trabajadores " +
                      "left join p_trabajadores on p_trabajadores.trab_id = c_trabajadores.id " +
                      "where  c_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         //"and c_trabajadores.Codigo             = FORMAT(" + Codigo + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ") " +
                         "and c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + Codigo + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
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
                        TrabajadoresCP ElTope = new TrabajadoresCP();
                        var _Apellidos = Convert.ToString(reader["APELLIDOS"]);
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = _Apellidos + ", " + Convert.ToString(reader["nombre"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                else
                {
                    TrabajadoresCP ElTope = new TrabajadoresCP();
                    ElTope.Id = -999;
                    ElTope.Nombre = "Error";
                    LosTopes.Add(ElTope);
                }
                connection.Close();
            }

            return LosTopes;
        }

        public string ComprobarTarjeta(ManagerNomina _mn, int TrabId, string Tarjeta, string Tarjeta2)
        {
            string litwhere = "";
            if (!string.IsNullOrEmpty(Tarjeta))
            {
                litwhere = "and ((p_trabajadores.tarj = '" + Tarjeta + "' or p_trabajadores.tar2 = '" + Tarjeta + "' ) ";

                if (!string.IsNullOrEmpty(Tarjeta2))
                {
                    litwhere += " or (p_trabajadores.tarj = '" + Tarjeta2 + "' or p_trabajadores.tar2 = '" + Tarjeta2 + "' )) ";
                }
                else
                {
                    litwhere += ") ";
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(Tarjeta2))
                {
                    litwhere += "and (p_trabajadores.tarj = '" + Tarjeta2 + "' or p_trabajadores.tar2 = '" + Tarjeta2 + "' ) ";
                }
                else
                {
                    return "";
                }
            }

            if (TrabId > -1)
            {
                litwhere += " and c_trabajadores.id <> '" + TrabId + "' ";
            }

            string Rdo = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select c_empresas.empresa + '' + c_trabajadores.codigo CodigoTrabajador " +
                             "from p_trabajadores " +
                             "inner join c_trabajadores on c_trabajadores.id = p_trabajadores.trab_id    " +
                             "inner join c_empresas     on c_empresas.id     = c_trabajadores.empresa_id " +
                             "where p_trabajadores.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                               "and p_trabajadores.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                               "and p_trabajadores.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                               "and p_trabajadores.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                               litwhere;
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Rdo = Convert.ToString(reader["CodigoTrabajador"]);
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return Rdo;
        }

        public void ModificarTrabajadores_ActDia(ManagerNomina _mn, List<TrabajadoresCP> LosTratados)
        {
            List<Incidencias> _lasinci = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            Incidencias _inci0 = _lasinci.Find(x => x.Codigo == "0");

            string _litincicontinuada = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            foreach (TrabajadoresCP _este in LosTratados)
            {
                _litincicontinuada = "";
                if (_lasinci.Find(x => x.Identificador == _este.Inco &&
                                       x.IncidenciaContinua == "S") != null)
                {
                    _litincicontinuada = " inco_id = '" + _este.Inco + "', ";
                }
                else
                {
                    _litincicontinuada = " inco_id = '" + _inci0.Identificador + "', ";
                }

                Comando = "update p_trabajadores set " +
                          _litincicontinuada +
                          "maut = '" + _este.Maut + "', " +
                          "trat = '" + _este.Trat + "' " +
                          "where id = '" + _este.Id + "' " +
                          "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
            }
            Conexion.Close();
        }

        public int AsignarIncidenciasFicha(ManagerNomina _mn,
                                            int IdEmpresa,
                                            string DesdeTrab, string HastaTrab,
                                            string DesdeSecc, string HastaSecc,
                                            int Incid01, string Valor01, string GenerarSiNoViene01, string RespetarActual01,
                                            int Incid02, string Valor02, string GenerarSiNoViene02, string RespetarActual02,
                                            int Incid03, string Valor03, string GenerarSiNoViene03, string RespetarActual03,
                                            int Incid04, string Valor04, string GenerarSiNoViene04, string RespetarActual04,
                                            int Incid05, string Valor05, string GenerarSiNoViene05, string RespetarActual05,
                                            int Incid06, string Valor06, string GenerarSiNoViene06, string RespetarActual06,
                                            int Incid07, string Valor07, string GenerarSiNoViene07, string RespetarActual07,
                                            int Incid08, string Valor08, string GenerarSiNoViene08, string RespetarActual08,
                                            int Incid09, string Valor09, string GenerarSiNoViene09, string RespetarActual09,
                                            int Incid10, string Valor10, string GenerarSiNoViene10, string RespetarActual10,
                                            int Incid11, string Valor11, string GenerarSiNoViene11, string RespetarActual11,
                                            int Incid12, string Valor12, string GenerarSiNoViene12, string RespetarActual12,
                                            int Incid13, string Valor13, string GenerarSiNoViene13, string RespetarActual13,
                                            int Incid14, string Valor14, string GenerarSiNoViene14, string RespetarActual14,
                                            int Incid15, string Valor15, string GenerarSiNoViene15, string RespetarActual15,
                                            int Incid16, string Valor16, string GenerarSiNoViene16, string RespetarActual16,
                                            int Incid17, string Valor17, string GenerarSiNoViene17, string RespetarActual17,
                                            int Incid18, string Valor18, string GenerarSiNoViene18, string RespetarActual18,
                                            int Incid19, string Valor19, string GenerarSiNoViene19, string RespetarActual19,
                                            int Incid20, string Valor20, string GenerarSiNoViene20, string RespetarActual20)
        {
            string _literalset01 = ""; string _literalset02 = ""; string _literalset03 = ""; string _literalset04 = ""; string _literalset05 = "";
            string _literalset06 = ""; string _literalset07 = ""; string _literalset08 = ""; string _literalset09 = ""; string _literalset10 = "";
            string _literalset11 = ""; string _literalset12 = ""; string _literalset13 = ""; string _literalset14 = ""; string _literalset15 = "";
            string _literalset16 = ""; string _literalset17 = ""; string _literalset18 = ""; string _literalset19 = ""; string _literalset20 = "";

            if (RespetarActual01 == "N") { _literalset01 = " inc1_id = '" + Incid01 + "', val1 = '" + Valor01.Replace(",", ".") + "', baj1 = '" + GenerarSiNoViene01 + "' "; }
            if (RespetarActual02 == "N") { _literalset02 = " inc2_id = '" + Incid02 + "', val2 = '" + Valor02.Replace(",", ".") + "', baj2 = '" + GenerarSiNoViene02 + "' "; }
            if (RespetarActual03 == "N") { _literalset03 = " inc3_id = '" + Incid03 + "', val3 = '" + Valor03.Replace(",", ".") + "', baj3 = '" + GenerarSiNoViene03 + "' "; }
            if (RespetarActual04 == "N") { _literalset04 = " inc4_id = '" + Incid04 + "', val4 = '" + Valor04.Replace(",", ".") + "', baj4 = '" + GenerarSiNoViene04 + "' "; }
            if (RespetarActual05 == "N") { _literalset05 = " inc5_id = '" + Incid05 + "', val5 = '" + Valor05.Replace(",", ".") + "', baj5 = '" + GenerarSiNoViene05 + "' "; }
            if (RespetarActual06 == "N") { _literalset06 = " inc6_id = '" + Incid06 + "', val6 = '" + Valor06.Replace(",", ".") + "', baj6 = '" + GenerarSiNoViene06 + "' "; }
            if (RespetarActual07 == "N") { _literalset07 = " inc7_id = '" + Incid07 + "', val7 = '" + Valor07.Replace(",", ".") + "', baj7 = '" + GenerarSiNoViene07 + "' "; }
            if (RespetarActual08 == "N") { _literalset08 = " inc8_id = '" + Incid08 + "', val8 = '" + Valor08.Replace(",", ".") + "', baj8 = '" + GenerarSiNoViene08 + "' "; }
            if (RespetarActual09 == "N") { _literalset09 = " inc9_id = '" + Incid09 + "', val9 = '" + Valor09.Replace(",", ".") + "', baj9 = '" + GenerarSiNoViene09 + "' "; }
            if (RespetarActual10 == "N") { _literalset10 = " in10_id = '" + Incid10 + "', va10 = '" + Valor10.Replace(",", ".") + "', ba10 = '" + GenerarSiNoViene10 + "' "; }
            if (RespetarActual11 == "N") { _literalset11 = " in11_id = '" + Incid11 + "', va11 = '" + Valor11.Replace(",", ".") + "', ba11 = '" + GenerarSiNoViene11 + "' "; }
            if (RespetarActual12 == "N") { _literalset12 = " in12_id = '" + Incid12 + "', va12 = '" + Valor12.Replace(",", ".") + "', ba12 = '" + GenerarSiNoViene12 + "' "; }
            if (RespetarActual13 == "N") { _literalset13 = " in13_id = '" + Incid13 + "', va13 = '" + Valor13.Replace(",", ".") + "', ba13 = '" + GenerarSiNoViene13 + "' "; }
            if (RespetarActual14 == "N") { _literalset14 = " in14_id = '" + Incid14 + "', va14 = '" + Valor14.Replace(",", ".") + "', ba14 = '" + GenerarSiNoViene14 + "' "; }
            if (RespetarActual15 == "N") { _literalset15 = " in15_id = '" + Incid15 + "', va15 = '" + Valor15.Replace(",", ".") + "', ba15 = '" + GenerarSiNoViene15 + "' "; }
            if (RespetarActual16 == "N") { _literalset16 = " in16_id = '" + Incid16 + "', va16 = '" + Valor16.Replace(",", ".") + "', ba16 = '" + GenerarSiNoViene16 + "' "; }
            if (RespetarActual17 == "N") { _literalset17 = " in17_id = '" + Incid17 + "', va17 = '" + Valor17.Replace(",", ".") + "', ba17 = '" + GenerarSiNoViene17 + "' "; }
            if (RespetarActual18 == "N") { _literalset18 = " in18_id = '" + Incid18 + "', va18 = '" + Valor18.Replace(",", ".") + "', ba18 = '" + GenerarSiNoViene18 + "' "; }
            if (RespetarActual19 == "N") { _literalset19 = " in19_id = '" + Incid19 + "', va19 = '" + Valor19.Replace(",", ".") + "', ba19 = '" + GenerarSiNoViene19 + "' "; }
            if (RespetarActual20 == "N") { _literalset20 = " in20_id = '" + Incid20 + "', va20 = '" + Valor20.Replace(",", ".") + "', ba20 = '" + GenerarSiNoViene20 + "' "; }

            if (string.IsNullOrEmpty(_literalset01) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset01, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset02) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset02, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset03) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset03, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset04) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset04, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset05) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset05, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset06) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset06, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset07) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset07, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset08) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset08, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset09) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset09, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset10) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset10, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset11) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset11, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset12) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset12, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset13) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset13, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset14) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset14, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset15) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset15, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset16) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset16, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset17) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset17, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset18) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset18, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset19) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset19, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }
            if (string.IsNullOrEmpty(_literalset20) == false) { this.AsignarIncidenciasFicha2(_mn, _literalset20, IdEmpresa, DesdeTrab, HastaTrab, DesdeSecc, HastaSecc); }

            return 1;
        }

        public void AsignarIncidenciasFicha2(ManagerNomina _mn,
                                             string literalset,
                                             int IdEmpresa,
                                             string DesdeTrab, string HastaTrab,
                                             string DesdeSecc, string HastaSecc)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();

            if (DesdeTrab == "") { DesdeTrab = "00000000"; }
            if (HastaTrab == "") { HastaTrab = "99999999"; }
            if (DesdeSecc == "") { DesdeSecc = "        "; }
            if (HastaSecc == "") { HastaSecc = "ZZZZZZZZ"; }

            string Comando = "update p_trabajadores set " + literalset + " " +
                             "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and trab_id in (select c_trabajadores.id " +
                                             "from c_trabajadores " +
                                             "inner join c_grupos on c_grupos.id = c_trabajadores.div1_id " +
                                                                   " and c_grupos.codigo between '" + DesdeSecc + "' and '" + HastaSecc + "' " +
                                             "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                                                                  "and c_empresas.id = '" + IdEmpresa + "' " +
                                             //" where c_trabajadores.codigo between FORMAT(" + DesdeTrab + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ") "+
                                             //" and FORMAT(" + HastaTrab + "," + "'" + _mn.login_datos.DIGITOS_TRABAJADOR + "'" + ")) ";
                                             "where c_trabajadores.codigo between RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeTrab + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                             " and  RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaTrab + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + "))";

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();

            Conexion.Close();
        }

        public int AsignarIncidenciasResto(ManagerNomina _mn,
                                    int IdEmpresa,
                                    string ValorTS,
                                    string DesdeTrab, string HastaTrab,
                                    string DesdeSecc, string HastaSecc,
                                    int Incid01, string RespetarActual01,
                                    int Incid02, string RespetarActual02,
                                    int Incid03, string RespetarActual03,
                                    int Incid04, string RespetarActual04,
                                    int Incid05, string RespetarActual05,
                                    int Incid06, string RespetarActual06,
                                    int Incid07, string RespetarActual07,
                                    int Incid08, string RespetarActual08,
                                    int Incid09, string RespetarActual09,
                                    int Incid10, string RespetarActual10,
                                    string segun01Enero)
        {


            return 1;
        }


        public int AsignarIncidenciasRestoDesdeFichero(ManagerNomina _mn, int IdEmpresa,
                                                       int Incidencia, string Delimitador,
                                                       int PosicionEnElFichero, string Fichero)
        {
    

            return 1;
        }

        public string SwitchSeccionesActivas(ManagerNomina _mn)
        {
            string _rdo = "";
            Grupos _accesoS1 = new Grupos();
            Grupos _seccCod0 = _accesoS1.ListaMaestroGrupos(_mn, "N").Find(x => Convert.ToInt32(x.Codigo) == 0);
            if (_seccCod0 == null)
            {
                _seccCod0 = _accesoS1.ListaMaestroGrupos(_mn, "N").Find(x => Convert.ToInt32(x.Codigo) == 0);
            }

            int _cuantas1 = 0; int _cuantas2 = 0; int _cuantas3 = 0; int _cuantas4 = 0;
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "select count(*) cuantas " +
                             "from c_trabajadores " +
                             "inner join c_grupos on c_grupos.id = c_trabajadores.div1_id " +
                                                "and c_grupos.pomo = 'S'" +
                             "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                             "c_trabajadores.div1_id <> '" + _seccCod0.Identificador + "'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _cuantas1 = Convert.ToInt32(reader["cuantas"]);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            Comando = "select count(*) cuantas " +
                      "from c_trabajadores " +
                      "inner join c_grupos on c_grupos.id = c_trabajadores.div2_id " +
                                         "and c_grupos.pomo = 'S'" +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                      "c_trabajadores.div2_id <> '" + _seccCod0.Identificador + "'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _cuantas2 = Convert.ToInt32(reader["cuantas"]);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            Comando = "select count(*) cuantas " +
                      "from c_trabajadores " +
                      "inner join c_grupos on c_grupos.id = c_trabajadores.div3_id " +
                                         "and c_grupos.pomo = 'S'" +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                      "c_trabajadores.div3_id <> '" + _seccCod0.Identificador + "'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _cuantas3 = Convert.ToInt32(reader["cuantas"]);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            Comando = "select count(*) cuantas " +
                      "from c_trabajadores " +
                      "inner join c_grupos on c_grupos.id = c_trabajadores.div4_id " +
                                         "and c_grupos.pomo = 'S'" +
                      "where c_trabajadores.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and " +
                      "c_trabajadores.div4_id <> '" + _seccCod0.Identificador + "'";
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _cuantas4 = Convert.ToInt32(reader["cuantas"]);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            if (_cuantas1 > 0) { _rdo = _rdo + "S"; } else { _rdo = _rdo + "N"; }
            if (_cuantas2 > 0) { _rdo = _rdo + "|S"; } else { _rdo = _rdo + "|N"; }
            if (_cuantas3 > 0) { _rdo = _rdo + "|S"; } else { _rdo = _rdo + "|N"; }
            if (_cuantas4 > 0) { _rdo = _rdo + "|S"; } else { _rdo = _rdo + "|N"; }

            return _rdo;
        }


        public List<ExcelTrabs> DatosListadoExcel(ManagerNomina _mn, string diferentesgrupos, List<TrabajadoresCP.TrabajadoresCPCodNom> lalista)
        {
            List<ExcelTrabs> _rdo = new List<ExcelTrabs>();
            string _litwheretrabajadores = " ";
            lalista = lalista.OrderBy(x => x.Codigo).ToList();
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 134)
            {
                // Para Amenabar que saque los datos de todas las empresas, no solo de la seleccionada
            }
            else
            {
                // Literal con solo los trabajadores del Pulgin
                if (lalista != null)
                {
                    if (lalista.Count > 0)
                    {
                        if (lalista.Count == 1)
                        {
                            _litwheretrabajadores = " and c_trabajadores.id= '" + lalista[0].Id + "' ";
                        }
                        else
                        {
                            _litwheretrabajadores = " and c_trabajadores.id in (";
                            foreach (TrabajadoresCP.TrabajadoresCPCodNom _este in lalista)
                            {
                                _litwheretrabajadores = _litwheretrabajadores + _este.Id + ",";
                            }
                            _litwheretrabajadores = _litwheretrabajadores + ") ";
                            _litwheretrabajadores = _litwheretrabajadores.Replace(",)", ")");
                        }
                    }
                }
            }

            List<TrabajadoresCP> _datos = this.Get_ListaTrabajadores(_mn, _litwheretrabajadores);
            foreach (TrabajadoresCP _cada in _datos)
            {
                ExcelTrabs _parae = new ExcelTrabs();
                _parae.A = _cada.CodigoEmpresa;
                _parae.B = _cada.Codigo;
                _parae.C = _cada.ApellidosyNombre;
                _parae.D = _cada.Sexo;
                _parae.E = _cada.FechaNacimiento;
                _parae.F = _cada.Edad;
                _parae.G = _cada.Telefono1;
                _parae.H = _cada.Telefono2;
                _parae.I = _cada.Telfempr;
                _parae.J = _cada.Telfemer;
                _parae.K = _cada.Email;
                _parae.L = _cada.Email2;
                _parae.M = _cada.Dni;
                _parae.N = _cada.DomicilioCompleto;
                _parae.O = _cada.CPostal;
                _parae.P = _cada.PoblacionNombre;
                _parae.Q = _cada.ProvinciaNombre;
                _parae.R = "";
                if (_cada.Carnet == "S")
                {
                    _parae.R = _cada.Carnet + " " + _cada.FechaCarnetStr;
                }
                _parae.S = "";
                if (_cada.Pasapo == "S")
                {
                    _parae.S = _cada.Pasapo + " " + _cada.FechaPasapoStr;
                }
                _parae.T = _cada.Tarj + " " + _cada.Tar2;
                if (_mn.login_datos.instalacion_datos.IdInstalacion == 137)
                {
                    _parae.T = _cada.Tarj + " " + _cada.Tar2 + " (" + _cada.GrupoTermiPermitidosNombre.Trim() + ")";
                }
                _parae.U = _cada.TratNombre;
                _parae.V = _cada.Ftde;
                _parae.W = _cada.Ftha;
                _parae.X = _cada.CaleCodigo + "-" + _cada.CaleStr;
                _parae.Y = _cada.GruhCodigoyNombre;
                string[] Args0 = diferentesgrupos.Split(new Char[] { '|' });
                if (Args0[0] == "S")
                {
                    _parae.Z = _cada.Div1Codigo + "-" + _cada.Div1Nombre;
                }
                // Div2 no aparece si todos tienen cero
                if (Args0[1] == "S")
                {
                    _parae.AA = _cada.Div2Codigo + "-" + _cada.Div2Nombre;
                }
                // Div3 no aparece si todos tienen cero
                if (Args0[2] == "S")
                {
                    _parae.AB = _cada.Div3Codigo + "-" + _cada.Div3Nombre;
                }
                // Div4 no aparece si todos tienen cero
                if (Args0[3] == "S")
                {
                    _parae.AC = _cada.Div4Codigo + "-" + _cada.Div4Nombre;
                }

                _parae.AD = _cada.CodigoPuesto + "-" + _cada.Puesto;
                _parae.AE = _cada.DescUbicacionIrizarEM;
                _rdo.Add(_parae);
            }
            return _rdo;
        }


        public void ActualizarTieneHuella(ManagerNomina _mn, int TrabId, string TieneHuella)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "update p_trabajadores set tienehuella = '" + TieneHuella + "' " +
                             "where trab_id = '" + TrabId + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();
        }

        public void ActualizaTratamientoYMAutomDesdeActDiaria(ManagerNomina _mn, List<TrabajadoresCP> LosDeLaActualizacion)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            foreach (TrabajadoresCP _estos in LosDeLaActualizacion)
            {
                Comando = "update p_trabajadores set trat = '" + _estos.Trat + "', maut = '" + _estos.Maut + "' " +
                          "where id = '" + _estos.Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();

                // Si es baja en el CP borrarlo como Responsable, como Mando y desactivar acceso al Portal
                if (_estos.Trat == 2)
                {
                    if (_mn.login_datos.instalacion_datos.IdInstalacion == 116) // Matrici
                    {
                        // Si es responsable / mando no lo elimina, para no perder 
                        // la relación de sus empleados / secciones.
                        // Primero duplicar al nuevo responsable/ mando 
                        // y luego eliminarlo a mano de la relación.

                        //new TrabajadoresResponsables().BorrarRespTrab(_mn, _estos.Id);
                        //new TrabajadoresMandos().BorrarMando(_mn, _estos.Id);
                        new Logines().DesactivarAccesoAlPortal(_mn, _estos.Id);
                    }
                }
            }
            Conexion.Close();
        }


        public string GetSaldoIncidencia(ManagerNomina _mn, int TrabId, int InciId, int Agno)
        {
            string _rdo = "";
            string Comando = "";

            Comando = "select sum(time) SumaTotal " +
                      "from p_HcoLin " +
                      "where fech >  '01/01/" + Agno + "' " +
                      "  and fech <= '31/12/" + Agno + "' " +
                      "  and trab_id = '" + TrabId + "' " +
                      "  and inci_id = '" + InciId + "' ";

            using (SqlConnection connection = new SqlConnection(_mn.login_datos.instalacion_datos.Conexion))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        _rdo = reader["SumaTotal"] == DBNull.Value ? "0" : Convert.ToString(reader["SumaTotal"]);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _rdo;
        }

        public string GetSaldoIncidenciaSegunLista(ManagerNomina _mn, int TrabId, int InciId, int Agno)
        {
            return "";
        }

        public int CreaDesdeFichaUnica(ManagerNomina _mn, TrabajadoresCP R, int idtrabreciencreado)
        {
            int _rdo = 0;

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "INSERT INTO p_trabajadores " +
                             "(trab_id,empr_id,instalacion_id," +
                             "instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                             "values ('" +
                             idtrabreciencreado + "','" +
                             R.Empresa + "','" +
                             _mn.login_datos.instalacion_datos.IdInstalacion + "','" +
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

        public List<TrabajadoresCP> ClonaListaTrabajadoresCP(List<TrabajadoresCP> _esta)
        {
            if (_esta == null)
            {
                return null;
            }
            List<TrabajadoresCP> _rdo = new List<TrabajadoresCP>();
            foreach (TrabajadoresCP _cada in _esta)
            {
                TrabajadoresCP _unaauna = this.ClonaTrabajadoresCP(_cada);
                _rdo.Add(_unaauna);
            }
            return _rdo;
        }

        public TrabajadoresCP ClonaTrabajadoresCP(TrabajadoresCP _este)
        {
            if (_este == null)
            {
                return null;
            }

            TrabajadoresCP _rdo = new TrabajadoresCP();
            _rdo.Id = _este.Id;
            _rdo.Empresa = _este.Empresa;
            _rdo.Trab_id = _este.Trab_id;
            _rdo.Codigo = _este.Codigo;
            _rdo.CodigoEmpresa = _este.CodigoEmpresa;
            _rdo.RazonSocial = _este.RazonSocial;
            _rdo.CodigoTrabajador = _este.CodigoTrabajador;
            _rdo.CodigoEmpresaYTrabajador = _este.CodigoEmpresaYTrabajador;
            _rdo.Tarj = _este.Tarj;
            _rdo.Tar2 = _este.Tar2;
            _rdo.TarjUltimos6 = _este.TarjUltimos6;
            _rdo.Tar2Ultimos6 = _este.Tar2Ultimos6;
            _rdo.Soci = _este.Soci;
            _rdo.Vers = _este.Vers;
            _rdo.Apellido1 = _este.Apellido1;
            _rdo.Apellido2 = _este.Apellido2;
            _rdo.Nombre = _este.Nombre;
            _rdo.ApellidosyNombre = _este.ApellidosyNombre;
            _rdo.FechaNacimiento = _este.FechaNacimiento;
            _rdo.FechaNacimientoStr = _este.FechaNacimientoStr;
            _rdo.Sexo = _este.Sexo;
            _rdo.TipoDni = _este.TipoDni;
            _rdo.Dni = _este.Dni;
            _rdo.ClaveDomicilio = _este.ClaveDomicilio;
            _rdo.Domicilio = _este.Domicilio;
            _rdo.Numero = _este.Numero;
            _rdo.Piso = _este.Piso;
            _rdo.Letra = _este.Letra;
            _rdo.Mano = _este.Mano;
            _rdo.DomicilioCompleto = _este.DomicilioCompleto;
            _rdo.CPostal = _este.CPostal;
            _rdo.Poblacion = _este.Poblacion;
            _rdo.Provincia = _este.Provincia;
            _rdo.Pais = _este.Pais;
            _rdo.Telefono1 = _este.Telefono1;
            _rdo.Telefono2 = _este.Telefono2;
            _rdo.Telfemer = _este.Telfemer;
            _rdo.Telfempr = _este.Telfempr;
            _rdo.Carnet = _este.Carnet;
            _rdo.Pasapo = _este.Pasapo;
            _rdo.Comoper = _este.Comoper;
            _rdo.FechaCarnetStr = _este.FechaCarnetStr;
            _rdo.FechaCarnet = _este.FechaCarnet;
            _rdo.FechaPasapoStr = _este.FechaPasapoStr;
            _rdo.FechaPasapo = _este.FechaPasapo;
            _rdo.Email = _este.Email;
            _rdo.Email2 = _este.Email2;
            _rdo.PdfContrasena = _este.PdfContrasena;
            _rdo.Imagen = _este.Imagen;
            _rdo.IdiomaId = _este.IdiomaId;
            _rdo.Div1 = _este.Div1;
            _rdo.Cale = _este.Cale;
            _rdo.CaleStr = _este.CaleStr;
            _rdo.Trat = _este.Trat;
            _rdo.Inco = _este.Inco;
            _rdo.Dvac = _este.Dvac;
            _rdo.Dva2 = _este.Dva2;
            _rdo.Dva3 = _este.Dva3;
            _rdo.Dva4 = _este.Dva4;
            _rdo.Inc1 = _este.Inc1;
            _rdo.Val1 = _este.Val1;
            _rdo.Inc2 = _este.Inc2;
            _rdo.Val2 = _este.Val2;
            _rdo.Inc3 = _este.Inc3;
            _rdo.Val3 = _este.Val3;
            _rdo.Inc4 = _este.Inc4;
            _rdo.Val4 = _este.Val4;
            _rdo.Inc5 = _este.Inc5;
            _rdo.Val5 = _este.Val5;
            _rdo.Inc6 = _este.Inc6;
            _rdo.Val6 = _este.Val6;
            _rdo.Inc7 = _este.Inc7;
            _rdo.Val7 = _este.Val7;
            _rdo.Inc8 = _este.Inc8;
            _rdo.Val8 = _este.Val8;
            _rdo.Inc9 = _este.Inc9;
            _rdo.Val9 = _este.Val9;
            _rdo.In10 = _este.In10;
            _rdo.Va10 = _este.Va10;
            _rdo.In11 = _este.In11;
            _rdo.Va11 = _este.Va11;
            _rdo.In12 = _este.In12;
            _rdo.Va12 = _este.Va12;
            _rdo.In13 = _este.In13;
            _rdo.Va13 = _este.Va13;
            _rdo.In14 = _este.In14;
            _rdo.Va14 = _este.Va14;
            _rdo.In15 = _este.In15;
            _rdo.Va15 = _este.Va15;
            _rdo.In16 = _este.In16;
            _rdo.Va16 = _este.Va16;
            _rdo.In17 = _este.In17;
            _rdo.Va17 = _este.Va17;
            _rdo.In18 = _este.In18;
            _rdo.Va18 = _este.Va18;
            _rdo.In19 = _este.In19;
            _rdo.Va19 = _este.Va19;
            _rdo.In20 = _este.In20;
            _rdo.Va20 = _este.Va20;
            _rdo.Baj1 = _este.Baj1;
            _rdo.Baj2 = _este.Baj2;
            _rdo.Baj3 = _este.Baj3;
            _rdo.Baj4 = _este.Baj4;
            _rdo.Baj5 = _este.Baj5;
            _rdo.Baj6 = _este.Baj6;
            _rdo.Baj7 = _este.Baj7;
            _rdo.Baj8 = _este.Baj8;
            _rdo.Baj9 = _este.Baj9;
            _rdo.Ba10 = _este.Ba10;
            _rdo.Ba11 = _este.Ba11;
            _rdo.Ba12 = _este.Ba12;
            _rdo.Ba13 = _este.Ba13;
            _rdo.Ba14 = _este.Ba14;
            _rdo.Ba15 = _este.Ba15;
            _rdo.Ba16 = _este.Ba16;
            _rdo.Ba17 = _este.Ba17;
            _rdo.Ba18 = _este.Ba18;
            _rdo.Ba19 = _este.Ba19;
            _rdo.Ba20 = _este.Ba20;
            _rdo.Maut = _este.Maut;
            _rdo.Pano = _este.Pano;
            _rdo.Coi1 = _este.Coi1;
            _rdo.Aci1 = _este.Aci1;
            _rdo.Des1 = _este.Des1;
            _rdo.Ctr1 = _este.Ctr1;
            _rdo.Coi2 = _este.Coi2;
            _rdo.Aci2 = _este.Aci2;
            _rdo.Des2 = _este.Des2;
            _rdo.Ctr2 = _este.Ctr2;
            _rdo.Coi3 = _este.Coi3;
            _rdo.Aci3 = _este.Aci3;
            _rdo.Des3 = _este.Des3;
            _rdo.Ctr3 = _este.Ctr3;
            _rdo.Coi4 = _este.Coi4;
            _rdo.Aci4 = _este.Aci4;
            _rdo.Des4 = _este.Des4;
            _rdo.Ctr4 = _este.Ctr4;
            _rdo.Coi5 = _este.Coi5;
            _rdo.Aci5 = _este.Aci5;
            _rdo.Des5 = _este.Des5;
            _rdo.Ctr5 = _este.Ctr5;
            _rdo.Coi6 = _este.Coi6;
            _rdo.Aci6 = _este.Aci6;
            _rdo.Des6 = _este.Des6;
            _rdo.Ctr6 = _este.Ctr6;
            _rdo.Coi7 = _este.Coi7;
            _rdo.Aci7 = _este.Aci7;
            _rdo.Des7 = _este.Des7;
            _rdo.Ctr7 = _este.Ctr7;
            _rdo.Coi8 = _este.Coi8;
            _rdo.Aci8 = _este.Aci8;
            _rdo.Des8 = _este.Des8;
            _rdo.Ctr8 = _este.Ctr8;
            _rdo.Coi9 = _este.Coi9;
            _rdo.Aci9 = _este.Aci9;
            _rdo.Des9 = _este.Des9;
            _rdo.Ctr9 = _este.Ctr9;
            _rdo.Coi0 = _este.Coi0;
            _rdo.Aci0 = _este.Aci0;
            _rdo.Des0 = _este.Des0;
            _rdo.Ctr0 = _este.Ctr0;
            _rdo.Acb1 = _este.Acb1;
            _rdo.Tib1 = _este.Tib1;
            _rdo.Acb2 = _este.Acb2;
            _rdo.Tib2 = _este.Tib2;
            _rdo.Acb3 = _este.Acb3;
            _rdo.Tib3 = _este.Tib3;
            _rdo.Enb1 = _este.Enb1;
            _rdo.Tib4 = _este.Tib4;
            _rdo.Enb2 = _este.Enb2;
            _rdo.Tib5 = _este.Tib5;
            _rdo.Enb3 = _este.Enb3;
            _rdo.Tib6 = _este.Tib6;
            _rdo.Mab1 = _este.Mab1;
            _rdo.Tib7 = _este.Tib7;
            _rdo.Mab2 = _este.Mab2;
            _rdo.Tib8 = _este.Tib8;
            _rdo.Mab3 = _este.Mab3;
            _rdo.Tib9 = _este.Tib9;
            _rdo.Grc0 = _este.Grc0;
            _rdo.Fcre = _este.Fcre;
            _rdo.FcreStr = _este.FcreStr;
            _rdo.Ftde = _este.Ftde;
            _rdo.FtdeStr = _este.FtdeStr;
            _rdo.Ftha = _este.Ftha;
            _rdo.FthaStr = _este.FthaStr;
            _rdo.Fvai = _este.Fvai;
            _rdo.FvaiStr = _este.FvaiStr;
            _rdo.Code = _este.Code;
            _rdo.Div2 = _este.Div2;
            _rdo.Div3 = _este.Div3;
            _rdo.Gruh = _este.Gruh;
            _rdo.Pomo = _este.Pomo;
            _rdo.Fbaj = _este.Fbaj;
            _rdo.FbajStr = _este.FbajStr;
            _rdo.Maob = _este.Maob;
            _rdo.Per1 = _este.Per1;
            _rdo.Pofi = _este.Pofi;
            _rdo.Mepo = _este.Mepo;
            _rdo.MepoStr = _este.MepoStr;
            _rdo.Mail = _este.Mail;
            _rdo.Eraf = _este.Eraf;
            _rdo.Foho = _este.Foho;
            _rdo.Fohm = _este.Fohm;
            _rdo.Fohx = _este.Fohx;
            _rdo.Fohj = _este.Fohj;
            _rdo.Fohv = _este.Fohv;
            _rdo.Fohs = _este.Fohs;
            _rdo.Fohd = _este.Fohd;
            _rdo.Fcdi = _este.Fcdi;
            _rdo.Rele = _este.Rele;
            _rdo.Div4 = _este.Div4;
            _rdo.Unli = _este.Unli;
            _rdo.Hoex = _este.Hoex;
            _rdo.Dfhe = _este.Dfhe;
            _rdo.Hfhe = _este.Hfhe;
            _rdo.Nuhe = _este.Nuhe;
            _rdo.Hhcu = _este.Hhcu;
            _rdo.DfheStr = _este.DfheStr;
            _rdo.HfheStr = _este.HfheStr;
            _rdo.NuheStr = _este.NuheStr;
            _rdo.HhcuStr = _este.HhcuStr;
            _rdo.Dicu = _este.Dicu;
            _rdo.TieneHuella = _este.TieneHuella;
            _rdo.FicharMovil = _este.FicharMovil;
            _rdo.AjustarPlan = _este.AjustarPlan;
            _rdo.FicharMovilGeo = _este.FicharMovilGeo;
            _rdo.CompletarMarcajes = _este.CompletarMarcajes;
            _rdo.JRedu = _este.JRedu;
            _rdo.TryOut = _este.TryOut;
            _rdo.Foma = _este.Foma;
            _rdo.Canarias = _este.Canarias;
            _rdo.GrupoTermiPermitidos = _este.GrupoTermiPermitidos;
            _rdo.GrupoTermiPermitidosNombre = _este.GrupoTermiPermitidosNombre;
            _rdo.PuedeComunicar = _este.PuedeComunicar;
            _rdo.PuedeElegirResp = _este.PuedeElegirResp;
            _rdo.TratPortal = _este.TratPortal;
            _rdo.Director = _este.Director;
            _rdo.InstalacionEmp = _este.InstalacionEmp;
            _rdo.InstalacionCent = _este.InstalacionCent;
            _rdo.InstalacionGrup = _este.InstalacionGrup;
            _rdo.Bdsi = _este.Bdsi;
            _rdo.Nodisi = _este.Nodisi;
            _rdo.CodigoPuesto = _este.CodigoPuesto;
            _rdo.Puesto = _este.Puesto;
            _rdo.CCprov = _este.CCprov;
            _rdo.CCCuenta = _este.CCCuenta;
            _rdo.CCdigi = _este.CCdigi;
            _rdo.EstCivil = _este.EstCivil;
            _rdo.HijosHac = _este.HijosHac;
            _rdo.TpRetencion = _este.TpRetencion;
            _rdo.Contrasenapdf = _este.Contrasenapdf;
            _rdo.In21 = _este.In21;
            _rdo.Va21 = _este.Va21;
            _rdo.Ba21 = _este.Ba21;
            _rdo.In22 = _este.In22;
            _rdo.Va22 = _este.Va22;
            _rdo.Ba22 = _este.Ba22;
            _rdo.In23 = _este.In23;
            _rdo.Va23 = _este.Va23;
            _rdo.Ba23 = _este.Ba23;
            _rdo.In24 = _este.In24;
            _rdo.Va24 = _este.Va24;
            _rdo.Ba24 = _este.Ba24;
            _rdo.In25 = _este.In25;
            _rdo.Va25 = _este.Va25;
            _rdo.Ba25 = _este.Ba25;
            _rdo.In26 = _este.In26;
            _rdo.Va26 = _este.Va26;
            _rdo.Ba26 = _este.Ba26;
            _rdo.ListaDocumentos = _este.ListaDocumentos;
            return _rdo;
        }

        // Prueba Gestion de Turnos
        public int CambiarTurnoTrabajador(ManagerNomina _mn, int TrabId, int TurnoId, int HorarioId, DateTime Fecha)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";

            if (TurnoId > 1)
            {
                Comando = "update p_trabajadores set cale_id = '" + TurnoId + "' where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' and trab_id = '" + TrabId + "'";
                SqlConnection Conexion = new SqlConnection(Conecta);
                Conexion.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
                Conexion.Close();
            }


            return 1;
        }


        public TrabajadoresCP()
        {

        }
    }

}

