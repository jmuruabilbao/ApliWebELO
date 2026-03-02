using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace NominaWeb
{

    public class EmpresasCP
    {

        #region get/set

        /// <summary>
        /// Id de registro
        /// </summary>
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        /// <summary>
        /// Id de la empresa
        /// </summary>
        private int empresa_id;
        public int Empresa_id
        {
            get { return empresa_id; }
            set { empresa_id = value; }
        }

        /// <summary>
        /// Id de p_empresas
        /// </summary>
        private int pempresaid;
        public int Pempresaid
        {
            get { return pempresaid; }
            set { pempresaid = value; }
        }

        /// <summary>
        /// Codigo de empresa
        /// </summary>
        private string codigo;
        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        /// <summary>
        /// Empresa
        /// </summary>
        private string empresa;
        public string Empresa
        {
            get { return empresa; }
            set { empresa = value; }
        }
        /// <summary>
        /// Nombre de empresa
        /// </summary>
        private string razonSocial;
        public string RazonSocial
        {
            get { return razonSocial; }
            set { razonSocial = value; }
        }

        /// <summary>
        /// Tipo Cif
        /// </summary>
        private string tipoCif;
        public string TipoCif
        {
            get { return tipoCif; }
            set { tipoCif = value; }
        }
        /// <summary>
        /// Cif
        /// </summary>
        private string cif;
        public string Cif
        {
            get { return cif; }
            set { cif = value; }
        }
        /// <summary>
        /// Clave Domicilio
        /// </summary>
        private string claveDomicilio;
        public string ClaveDomicilio
        {
            get { return claveDomicilio; }
            set { claveDomicilio = value; }
        }
        public int AreaId { get; set; }
        public int ObjetoId { get; set; }
        public int DuracionId { get; set; }
        public int LugarId { get; set; }
        public int Area2Id { get; set; }
        public int Objeto2Id { get; set; }
        public int Duracion2Id { get; set; }
        public int Lugar2Id { get; set; }
        public int Area3Id { get; set; }
        public int Objeto3Id { get; set; }
        public int Duracion3Id { get; set; }
        public int Lugar3Id { get; set; }

        /// <summary>
        /// Domicilio
        /// </summary>
        private string domicilio;
        public string Domicilio
        {
            get { return domicilio; }
            set { domicilio = value; }
        }
        /// <summary>
        /// Numero
        /// </summary>
        private string numero;
        public string Numero
        {
            get { return numero; }
            set { numero = value; }
        }
        /// <summary>
        /// Piso
        /// </summary>
        private string piso;
        public string Piso
        {
            get { return piso; }
            set { piso = value; }
        }
        /// <summary>
        /// Letra
        /// </summary>
        private string letra;
        public string Letra
        {
            get { return letra; }
            set { letra = value; }
        }
        /// <summary>
        /// Mano
        /// </summary>
        private string mano;
        public string Mano
        {
            get { return mano; }
            set { mano = value; }
        }
        /// <summary>
        /// CPostal
        /// </summary>
        public string CPostal { get; set; }

        /// <summary>
        /// Poblacion
        /// </summary>
        private string poblacion;
        public string Poblacion
        {
            get { return poblacion; }
            set { poblacion = value; }
        }
        /// <summary>
        /// Provincia
        /// </summary>
        private int provincia;
        public int Provincia
        {
            get { return provincia; }
            set { provincia = value; }
        }
        /// <summary>
        /// Ultima actualización de marcajes
        /// </summary>
        private DateTime fact;
        public DateTime Fact
        {
            get { return fact; }
            set { fact = value; }
        }
        private string factStr;
        public string FactStr
        {
            get { return factStr; }
            set { factStr = value; }
        }
        /// <summary>
        /// Id Cierre
        /// </summary>
        private int idCierre;
        public int IdCierre
        {
            get { return idCierre; }
            set { idCierre = value; }
        }
        /// <summary>
        /// Nada
        /// </summary>
        private int nada;
        public int Nada
        {
            get { return nada; }
            set { nada = value; }
        }
        /// <summary>
        /// Anio
        /// </summary>
        private int anio;
        public int Anio
        {
            get { return anio; }
            set { anio = value; }
        }
        /// <summary>
        /// Nuevo Anio
        /// </summary>
        private int nuevoAnio;
        public int NuevoAnio
        {
            get { return nuevoAnio; }
            set { nuevoAnio = value; }
        }
        /// <summary>
        /// Cierre de Enero 
        /// </summary>
        private string cierreEnero;
        public string CierreEnero
        {
            get { return cierreEnero; }
            set { cierreEnero = value; }
        }
        /// <summary>
        /// Cierre de Febrero
        /// </summary>
        private string cierreFebrero;
        public string CierreFebrero
        {
            get { return cierreFebrero; }
            set { cierreFebrero = value; }
        }
        /// <summary>
        /// Cierre de Marzo
        /// </summary>
        private string cierreMarzo;
        public string CierreMarzo
        {
            get { return cierreMarzo; }
            set { cierreMarzo = value; }
        }
        /// <summary>
        /// Cierre de Abril
        /// </summary>
        private string cierreAbril;
        public string CierreAbril
        {
            get { return cierreAbril; }
            set { cierreAbril = value; }
        }
        /// <summary>
        /// Cierre de Mayo
        /// </summary>
        private string cierreMayo;
        public string CierreMayo
        {
            get { return cierreMayo; }
            set { cierreMayo = value; }
        }
        /// <summary>
        /// Cierre de Junio
        /// </summary>
        private string cierreJunio;
        public string CierreJunio
        {
            get { return cierreJunio; }
            set { cierreJunio = value; }
        }
        /// <summary>
        /// Cierre de Julio
        /// </summary>
        private string cierreJulio;
        public string CierreJulio
        {
            get { return cierreJulio; }
            set { cierreJulio = value; }
        }
        /// <summary>
        /// Cierre de Agosto
        /// </summary>
        private string cierreAgosto;
        public string CierreAgosto
        {
            get { return cierreAgosto; }
            set { cierreAgosto = value; }
        }
        /// <summary>
        /// Cierre de Septiembre
        /// </summary>
        private string cierreSeptiembre;
        public string CierreSeptiembre
        {
            get { return cierreSeptiembre; }
            set { cierreSeptiembre = value; }
        }
        /// <summary>
        /// Cierre de Octubre
        /// </summary>
        private string cierreOctubre;
        public string CierreOctubre
        {
            get { return cierreOctubre; }
            set { cierreOctubre = value; }
        }
        /// <summary>
        /// Cierre de Noviembre 
        /// </summary>
        private string cierreNoviembre;
        public string CierreNoviembre
        {
            get { return cierreNoviembre; }
            set { cierreNoviembre = value; }
        }
        /// <summary>
        /// Cierre de Diciembre
        /// </summary>
        private string cierreDiciembre;
        public string CierreDiciembre
        {
            get { return cierreDiciembre; }
            set { cierreDiciembre = value; }
        }
        /// <summary>
        /// Dias o meses a contabilizar en accidente
        /// </summary>
        private string amdi;
        public string Amdi
        {
            get { return amdi; }
            set { amdi = value; }
        }
        /// <summary>
        /// Accidente desde 1
        /// </summary>
        private decimal ac1d;
        public decimal Ac1d
        {
            get { return ac1d; }
            set { ac1d = value; }
        }
        /// <summary>
        /// Accidente hasta 1
        /// </summary>
        private decimal ac1h;
        public decimal Ac1h
        {
            get { return ac1h; }
            set { ac1h = value; }
        }
        /// <summary>
        /// incidencia a generar en accidente 1
        /// </summary>
        private int aci1;
        public int Aci1
        {
            get { return aci1; }
            set { aci1 = value; }
        }
        /// <summary>
        /// Accidente desde 2
        /// </summary>
        private decimal ac2d;
        public decimal Ac2d
        {
            get { return ac2d; }
            set { ac2d = value; }
        }
        /// <summary>
        /// Accidente hasta 2
        /// </summary>
        private decimal ac2h;
        public decimal Ac2h
        {
            get { return ac2h; }
            set { ac2h = value; }
        }
        /// <summary>
        /// incidencia a generar en accidente 2
        /// </summary>
        private int aci2;
        public int Aci2
        {
            get { return aci2; }
            set { aci2 = value; }
        }
        /// <summary>
        /// Accidente desde 3
        /// </summary>
        private decimal ac3d;
        public decimal Ac3d
        {
            get { return ac3d; }
            set { ac3d = value; }
        }
        /// <summary>
        /// Accidente hasta 3
        /// </summary>
        private decimal ac3h;
        public decimal Ac3h
        {
            get { return ac3h; }
            set { ac3h = value; }
        }
        /// <summary>
        /// incidencia a generar en accidente 3
        /// </summary>
        private int aci3;
        public int Aci3
        {
            get { return aci3; }
            set { aci3 = value; }
        }
        /// <summary>
        /// Dias o meses a contabilizar en enfermadad
        /// </summary>
        private string emdi;
        public string Emdi
        {
            get { return emdi; }
            set { emdi = value; }
        }
        /// <summary>
        /// Enfermedad desde 1
        /// </summary>
        private decimal en1d;
        public decimal En1d
        {
            get { return en1d; }
            set { en1d = value; }
        }
        /// <summary>
        /// Enfermedad hasta 1
        /// </summary>
        private decimal en1h;
        public decimal En1h
        {
            get { return en1h; }
            set { en1h = value; }
        }
        /// <summary>
        /// incidencia a generar en Enfermedad 1
        /// </summary>
        private int eni1;
        public int Eni1
        {
            get { return eni1; }
            set { eni1 = value; }
        }
        /// <summary>
        /// Enfermedad desde 2
        /// </summary>
        private decimal en2d;
        public decimal En2d
        {
            get { return en2d; }
            set { en2d = value; }
        }
        /// <summary>
        /// Enfermedad hasta 2
        /// </summary>
        private decimal en2h;
        public decimal En2h
        {
            get { return en2h; }
            set { en2h = value; }
        }
        /// <summary>
        /// incidencia a generar en Enfermedad 2
        /// </summary>
        private int eni2;
        public int Eni2
        {
            get { return eni2; }
            set { eni2 = value; }
        }
        /// <summary>
        /// Enfermedad desde 3
        /// </summary>
        private decimal en3d;
        public decimal En3d
        {
            get { return en3d; }
            set { en3d = value; }
        }
        /// <summary>
        /// Enfermedad hasta 3
        /// </summary>
        private decimal en3h;
        public decimal En3h
        {
            get { return en3h; }
            set { en3h = value; }
        }
        /// <summary>
        /// incidencia a generar en Enfermedad 3
        /// </summary>
        private int eni3;
        public int Eni3
        {
            get { return eni3; }
            set { eni3 = value; }
        }
        /// <summary>
        /// Dias o meses a contabilizar en maternidad
        /// </summary>
        private string mmdi;
        public string Mmdi
        {
            get { return mmdi; }
            set { mmdi = value; }
        }
        /// <summary>
        /// Maternidad desde 1
        /// </summary>
        private decimal ma1d;
        public decimal Ma1d
        {
            get { return ma1d; }
            set { ma1d = value; }
        }
        /// <summary>
        /// Maternidad hasta 1
        /// </summary>
        private decimal ma1h;
        public decimal Ma1h
        {
            get { return ma1h; }
            set { ma1h = value; }
        }
        /// <summary>
        /// incidencia a generar en Maternidad 1
        /// </summary>
        private int mai1;
        public int Mai1
        {
            get { return mai1; }
            set { mai1 = value; }
        }
        /// <summary>
        /// Maternidad desde 2
        /// </summary>
        private decimal ma2d;
        public decimal Ma2d
        {
            get { return ma2d; }
            set { ma2d = value; }
        }
        /// <summary>
        /// Maternidad hasta 2
        /// </summary>
        private decimal ma2h;
        public decimal Ma2h
        {
            get { return ma2h; }
            set { ma2h = value; }
        }
        /// <summary>
        /// incidencia a generar en Maternidad 2
        /// </summary>
        private int mai2;
        public int Mai2
        {
            get { return mai2; }
            set { mai2 = value; }
        }
        /// <summary>
        /// Maternidad desde 3
        /// </summary>
        private decimal ma3d;
        public decimal Ma3d
        {
            get { return ma3d; }
            set { ma3d = value; }
        }
        /// <summary>
        /// Maternidad hasta 3
        /// </summary>
        private decimal ma3h;
        public decimal Ma3h
        {
            get { return ma3h; }
            set { ma3h = value; }
        }
        /// <summary>
        /// incidencia a generar en Maternidad 3
        /// </summary>
        private int mai3;
        public int Mai3
        {
            get { return mai3; }
            set { mai3 = value; }
        }
        /// <summary>
        /// Accidente dias naturales desde 1
        /// </summary>
        private decimal as1d;
        public decimal As1d
        {
            get { return as1d; }
            set { as1d = value; }
        }
        /// <summary>
        /// Accidente dias naturales hasta 1
        /// </summary>
        private decimal as1h;
        public decimal As1h
        {
            get { return as1h; }
            set { as1h = value; }
        }
        /// <summary>
        /// incidencia a generar Accidente dias naturales 1
        /// </summary>
        private int asi1;
        public int Asi1
        {
            get { return asi1; }
            set { asi1 = value; }
        }
        /// <summary>
        /// Accidente dias naturales desde 2
        /// </summary>
        private decimal as2d;
        public decimal As2d
        {
            get { return as2d; }
            set { as2d = value; }
        }
        /// <summary>
        /// Accidente dias naturales hasta 2
        /// </summary>
        private decimal as2h;
        public decimal As2h
        {
            get { return as2h; }
            set { as2h = value; }
        }
        /// <summary>
        /// incidencia a generar Accidente dias naturales 2
        /// </summary>
        private int asi2;
        public int Asi2
        {
            get { return asi2; }
            set { asi2 = value; }
        }
        /// <summary>
        /// Accidente dias naturales desde 3
        /// </summary>
        private decimal as3d;
        public decimal As3d
        {
            get { return as3d; }
            set { as3d = value; }
        }
        /// <summary>
        /// Accidente dias naturales hasta 3
        /// </summary>
        private decimal as3h;
        public decimal As3h
        {
            get { return as3h; }
            set { as3h = value; }
        }
        /// <summary>
        /// incidencia a generar Accidente dias naturales 3
        /// </summary>
        private int asi3;
        public int Asi3
        {
            get { return asi3; }
            set { asi3 = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales desde 1
        /// </summary>
        private decimal es1d;
        public decimal Es1d
        {
            get { return es1d; }
            set { es1d = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales hasta 1
        /// </summary>
        private decimal es1h;
        public decimal Es1h
        {
            get { return es1h; }
            set { es1h = value; }
        }
        /// <summary>
        /// incidencia a generar Enfermedad dias naturales 1
        /// </summary>
        private int esi1;
        public int Esi1
        {
            get { return esi1; }
            set { esi1 = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales desde 2
        /// </summary>
        private decimal es2d;
        public decimal Es2d
        {
            get { return es2d; }
            set { es2d = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales hasta 2
        /// </summary>
        private decimal es2h;
        public decimal Es2h
        {
            get { return es2h; }
            set { es2h = value; }
        }
        /// <summary>
        /// incidencia a generar Enfermedad dias naturales 2
        /// </summary>
        private int esi2;
        public int Esi2
        {
            get { return esi2; }
            set { esi2 = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales desde 3
        /// </summary>
        private decimal es3d;
        public decimal Es3d
        {
            get { return es3d; }
            set { es3d = value; }
        }
        /// <summary>
        /// Enfermedad dias naturales hasta 3
        /// </summary>
        private decimal es3h;
        public decimal Es3h
        {
            get { return es3h; }
            set { es3h = value; }
        }
        /// <summary>
        /// incidencia a generar Enfermedad dias naturales 3
        /// </summary>
        private int esi3;
        public int Esi3
        {
            get { return esi3; }
            set { esi3 = value; }
        }
        /// <summary>
        /// Maternidad dias naturales desde 1
        /// </summary>
        private decimal ms1d;
        public decimal Ms1d
        {
            get { return ms1d; }
            set { ms1d = value; }
        }
        /// <summary>
        /// Maternidad dias naturales hasta 1
        /// </summary>
        private decimal ms1h;
        public decimal Ms1h
        {
            get { return ms1h; }
            set { ms1h = value; }
        }
        /// <summary>
        /// incidencia a generar Maternidad dias naturales 1
        /// </summary>
        private int msi1;
        public int Msi1
        {
            get { return msi1; }
            set { msi1 = value; }
        }
        /// <summary>
        /// Maternidad dias naturales desde 2
        /// </summary>
        private decimal ms2d;
        public decimal Ms2d
        {
            get { return ms2d; }
            set { ms2d = value; }
        }
        /// <summary>
        /// Maternidad dias naturales hasta 2
        /// </summary>
        private decimal ms2h;
        public decimal Ms2h
        {
            get { return ms2h; }
            set { ms2h = value; }
        }
        /// <summary>
        /// incidencia a generar Maternidad dias naturales 2
        /// </summary>
        private int msi2;
        public int Msi2
        {
            get { return msi2; }
            set { msi2 = value; }
        }
        /// <summary>
        /// Maternidad dias naturales desde 3
        /// </summary>
        private decimal ms3d;
        public decimal Ms3d
        {
            get { return ms3d; }
            set { ms3d = value; }
        }
        /// <summary>
        /// Maternidad dias naturales hasta 3
        /// </summary>
        private decimal ms3h;
        public decimal Ms3h
        {
            get { return ms3h; }
            set { ms3h = value; }
        }
        /// <summary>
        /// incidencia a generar Accidente dias naturales 3
        /// </summary>
        private int msi3;
        public int Msi3
        {
            get { return msi3; }
            set { msi3 = value; }
        }
        /// <summary>
        /// Desde Ultima actualización de topes
        /// </summary>
        private DateTime uda1;
        public DateTime Uda1
        {
            get { return uda1; }
            set { uda1 = value; }
        }
        private string uda1Str;
        public string Uda1Str
        {
            get { return uda1Str; }
            set { uda1Str = value; }
        }
        private DateTime uda2;
        public DateTime Uda2
        {
            get { return uda2; }
            set { uda2 = value; }
        }
        private string uda2Str;
        public string Uda2Str
        {
            get { return uda2Str; }
            set { uda2Str = value; }
        }
        /// <summary>
        /// Password
        /// </summary>
        private string pass;
        public string Pass
        {
            get { return pass; }
            set { pass = value; }
        }
        /// <summary>
        /// Accidente dias naturales 1
        /// </summary>
        private int dnas;
        public int Dnas
        {
            get { return dnas; }
            set { dnas = value; }
        }
        /// <summary>
        /// Enfermadad dias naturales 1
        /// </summary>
        private int dnes;
        public int Dnes
        {
            get { return dnes; }
            set { dnes = value; }
        }
        /// <summary>
        /// Maternidad dias naturales 1
        /// </summary>
        private int dnms;
        public int Dnms
        {
            get { return dnms; }
            set { dnms = value; }
        }
        /// <summary>
        /// Accidente dias naturales 1
        /// </summary>
        private int dnan;
        public int Dnan
        {
            get { return dnan; }
            set { dnan = value; }
        }
        /// <summary>
        /// Enfermadad dias naturales 1
        /// </summary>
        private int dnen;
        public int Dnen
        {
            get { return dnen; }
            set { dnen = value; }
        }
        /// <summary>
        /// Maternidad dias naturales 1
        /// </summary>
        private int dnmn;
        public int Dnmn
        {
            get { return dnmn; }
            set { dnmn = value; }
        }
        /// <summary>
        /// Guarda datos
        /// </summary>
        private string indi;
        public string Indi
        {
            get { return indi; }
            set { indi = value; }
        }
        /// <summary>
        /// Mostrar en portal S/N
        /// </summary>
        private string pomo;
        public string Pomo
        {
            get { return pomo; }
            set { pomo = value; }
        }
        /// <summary>
        /// Mostrar en portal fecha desde
        /// </summary>
        private DateTime pofd;
        public DateTime Pofd
        {
            get { return pofd; }
            set { pofd = value; }
        }
        private string pofdStr;
        public string PofdStr
        {
            get { return pofdStr; }
            set { pofdStr = value; }
        }
        /// <summary>
        /// Mostrar en portal fecha hasta
        /// </summary>
        private DateTime pofh;
        public DateTime Pofh
        {
            get { return pofh; }
            set { pofh = value; }
        }
        private string pofhStr;
        public string PofhStr
        {
            get { return pofhStr; }
            set { pofhStr = value; }
        }
        /// <summary>
        /// Absentismo en portal
        /// </summary>
        private string poab;
        public string Poab
        {
            get { return poab; }
            set { poab = value; }
        }
        /// <summary>
        /// Baja accidente desde 1
        /// </summary>
        private decimal a21d;
        public decimal A21d
        {
            get { return a21d; }
            set { a21d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 1
        /// </summary>
        private decimal a21h;
        public decimal A21h
        {
            get { return a21h; }
            set { a21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 1
        /// </summary>
        private int a2i1;
        public int A2i1
        {
            get { return a2i1; }
            set { a2i1 = value; }
        }
        /// <summary>
        /// Baja accidente desde 2
        /// </summary>
        private decimal a22d;
        public decimal A22d
        {
            get { return a22d; }
            set { a22d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 2
        /// </summary>
        private decimal a22h;
        public decimal A22h
        {
            get { return a22h; }
            set { a22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 2
        /// </summary>
        private int a2i2;
        public int A2i2
        {
            get { return a2i2; }
            set { a2i2 = value; }
        }
        /// <summary>
        /// Baja accidente desde 3
        /// </summary>
        private decimal a23d;
        public decimal A23d
        {
            get { return a23d; }
            set { a23d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 3
        /// </summary>
        private decimal a23h;
        public decimal A23h
        {
            get { return a23h; }
            set { a23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 3
        /// </summary>
        private int a2i3;
        public int A2i3
        {
            get { return a2i3; }
            set { a2i3 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 1
        /// </summary>
        private decimal e21d;
        public decimal E21d
        {
            get { return e21d; }
            set { e21d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 1
        /// </summary>
        private decimal e21h;
        public decimal E21h
        {
            get { return e21h; }
            set { e21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 1
        /// </summary>
        private int e2i1;
        public int E2i1
        {
            get { return e2i1; }
            set { e2i1 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 2
        /// </summary>
        private decimal e22d;
        public decimal E22d
        {
            get { return e22d; }
            set { e22d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 2
        /// </summary>
        private decimal e22h;
        public decimal E22h
        {
            get { return e22h; }
            set { e22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 2
        /// </summary>
        private int e2i2;
        public int E2i2
        {
            get { return e2i2; }
            set { e2i2 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 3
        /// </summary>
        private decimal e23d;
        public decimal E23d
        {
            get { return e23d; }
            set { e23d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 3
        /// </summary>
        private decimal e23h;
        public decimal E23h
        {
            get { return e23h; }
            set { e23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 3
        /// </summary>
        private int e2i3;
        public int E2i3
        {
            get { return e2i3; }
            set { e2i3 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 1
        /// </summary>
        private decimal m21d;
        public decimal M21d
        {
            get { return m21d; }
            set { m21d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 1
        /// </summary>
        private decimal m21h;
        public decimal M21h
        {
            get { return m21h; }
            set { m21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 1
        /// </summary>
        private int m2i1;
        public int M2i1
        {
            get { return m2i1; }
            set { m2i1 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 2
        /// </summary>
        private decimal m22d;
        public decimal M22d
        {
            get { return m22d; }
            set { m22d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 2
        /// </summary>
        private decimal m22h;
        public decimal M22h
        {
            get { return m22h; }
            set { m22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 2
        /// </summary>
        private int m2i2;
        public int M2i2
        {
            get { return m2i2; }
            set { m2i2 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 3
        /// </summary>
        private decimal m23d;
        public decimal M23d
        {
            get { return m23d; }
            set { m23d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 3
        /// </summary>
        private decimal m23h;
        public decimal M23h
        {
            get { return m23h; }
            set { m23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 3
        /// </summary>
        private int m2i3;
        public int M2i3
        {
            get { return m2i3; }
            set { m2i3 = value; }
        }
        /// <summary>
        /// SEGUNDAS BAJAS NO SOCIOS.
        /// Baja accidente desde 1
        /// </summary>
        private decimal t21d;
        public decimal T21d
        {
            get { return t21d; }
            set { t21d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 1
        /// </summary>
        private decimal t21h;
        public decimal T21h
        {
            get { return t21h; }
            set { t21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 1
        /// </summary>
        private int t2i1;
        public int T2i1
        {
            get { return t2i1; }
            set { t2i1 = value; }
        }
        /// <summary>
        /// Baja accidente desde 2
        /// </summary>
        private decimal t22d;
        public decimal T22d
        {
            get { return t22d; }
            set { t22d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 2
        /// </summary>
        private decimal t22h;
        public decimal T22h
        {
            get { return t22h; }
            set { t22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 2
        /// </summary>
        private int t2i2;
        public int T2i2
        {
            get { return t2i2; }
            set { t2i2 = value; }
        }
        /// <summary>
        /// Baja accidente desde 3
        /// </summary>
        private decimal t23d;
        public decimal T23d
        {
            get { return t23d; }
            set { t23d = value; }
        }
        /// <summary>
        /// Baja accidente hasta 3
        /// </summary>
        private decimal t23h;
        public decimal T23h
        {
            get { return t23h; }
            set { t23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja accidente 3
        /// </summary>
        private int t2i3;
        public int T2i3
        {
            get { return t2i3; }
            set { t2i3 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 1
        /// </summary>
        private decimal f21d;
        public decimal F21d
        {
            get { return f21d; }
            set { f21d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 1
        /// </summary>
        private decimal f21h;
        public decimal F21h
        {
            get { return f21h; }
            set { f21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 1
        /// </summary>
        private int f2i1;
        public int F2i1
        {
            get { return f2i1; }
            set { f2i1 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 2
        /// </summary>
        private decimal f22d;
        public decimal F22d
        {
            get { return f22d; }
            set { f22d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 2
        /// </summary>
        private decimal f22h;
        public decimal F22h
        {
            get { return f22h; }
            set { f22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 2
        /// </summary>
        private int f2i2;
        public int F2i2
        {
            get { return f2i2; }
            set { f2i2 = value; }
        }
        /// <summary>
        /// Baja enfermedad desde 3
        /// </summary>
        private decimal f23d;
        public decimal F23d
        {
            get { return f23d; }
            set { f23d = value; }
        }
        /// <summary>
        /// Baja enfermedad hasta 3
        /// </summary>
        private decimal f23h;
        public decimal F23h
        {
            get { return f23h; }
            set { f23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja enfermedad 3
        /// </summary>
        private int f2i3;
        public int F2i3
        {
            get { return f2i3; }
            set { f2i3 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 1
        /// </summary>
        private decimal d21d;
        public decimal D21d
        {
            get { return d21d; }
            set { d21d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 1
        /// </summary>
        private decimal d21h;
        public decimal D21h
        {
            get { return d21h; }
            set { d21h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 1
        /// </summary>
        private int d2i1;
        public int D2i1
        {
            get { return d2i1; }
            set { d2i1 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 2
        /// </summary>
        private decimal d22d;
        public decimal D22d
        {
            get { return d22d; }
            set { d22d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 2
        /// </summary>
        private decimal d22h;
        public decimal D22h
        {
            get { return d22h; }
            set { d22h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 2
        /// </summary>
        private int d2i2;
        public int D2i2
        {
            get { return d2i2; }
            set { d2i2 = value; }
        }
        /// <summary>
        /// Baja maternidad desde 3
        /// </summary>
        private decimal d23d;
        public decimal D23d
        {
            get { return d23d; }
            set { d23d = value; }
        }
        /// <summary>
        /// Baja maternidad hasta 3
        /// </summary>
        private decimal d23h;
        public decimal D23h
        {
            get { return d23h; }
            set { d23h = value; }
        }
        /// <summary>
        /// incidencia a generar por baja maternidad 3
        /// </summary>
        private int d2i3;
        public int D2i3
        {
            get { return d2i3; }
            set { d2i3 = value; }
        }
        /// <summary>
        /// Instalacion
        /// </summary>
        private int instalacion;
        public int Instalacion
        {
            get { return instalacion; }
            set { instalacion = value; }
        }
        /// <summary>
        /// Instalacion estadisticas Empresa
        /// </summary>
        private int instalacionEmp;
        public int InstalacionEmp
        {
            get { return instalacionEmp; }
            set { instalacionEmp = value; }
        }
        /// <summary>
        /// Instalacion estadisticas Centro
        /// </summary>
        private int instalacionCent;
        public int InstalacionCent
        {
            get { return instalacionCent; }
            set { instalacionCent = value; }
        }
        /// <summary>
        /// Instalacion estadisticas Grupo
        /// </summary>
        private int instalacionGrup;
        public int InstalacionGrup
        {
            get { return instalacionGrup; }
            set { instalacionGrup = value; }
        }
        public string SoloInci { get; set; }
        public string PestaInci { get; set; }
        public string PestaSaldo { get; set; }
        #endregion

        private string comandoselect =
                "select p_empresas.id,p_empresas.empresa_id,c_empresas.empresa,c_empresas.razonsocial," +
                "fact,amdi,ac1d,ac1h,aci1_id, " +
                "ac2d,ac2h,aci2_id,ac3d,ac3h,aci3_id,emdi,en1d,en1h,eni1_id, " +
                "en2d,en2h,eni2_id,en3d,en3h,eni3_id,mmdi,ma1d,ma1h,mai1_id, " +
                "ma2d,ma2h,mai2_id,ma3d,ma3h,mai3_id,as1d,as1h,asi1_id,as2d, " +
                "as2h,asi2_id,as3d,as3h,asi3_id,es1d,es1h,esi1_id,es2d,es2h, " +
                "esi2_id,es3d,es3h,esi3_id,ms1d,ms1h,msi1_id,ms2d,ms2h,msi2_id, " +
                "ms3d,ms3h,msi3_id,uda1,uda2,pass,dnas_id,dnes_id,dnms_id,dnan_id, " +
                "dnen_id,dnmn_id,indi,pomo,pofd,pofh,poab,a21d,a21h,a2i1_id,a22d, " +
                "a22h,a2i2_id,a23d,a23h,a2i3_id,e21d,e21h,e2i1_id,e22d,e22h,e2i2_id, " +
                "e23d,e23h,e2i3_id,m21d,m21h,m2i1_id,m22d,m22h,m2i2_id,m23d,m23h, " +
                "m2i3_id,t21d,t21h,t2i1_id,t22d,t22h,t2i2_id,t23d,t23h,t2i3_id,f21d, " +
                "f21h,f2i1_id,f22d,f22h,f2i2_id,f23d,f23h,f2i3_id,d21d,d21h,d2i1_id, " +
                "d22d,d22h,d2i2_id,d23d,d23h,d2i3_id,p_empresas.instalacion_id, " +

                "c_empresas.id,c_empresas.empresa,c_empresas.razonsocial," +
                "c_empresas.identificacion_id,c_empresas.cif, " +
                "c_empresas.clavedomi_id,c_empresas.domicilio,c_empresas.numero," +
                "c_empresas.letra,c_empresas.piso,c_empresas.mano,c_empresas.cpostal," +
                "c_empresas.poblacion,c_empresas.provincia_id,c_empresas.instalacion_id, " +
                "c_empresas.instalacionemp_id,c_empresas.instalacioncent_id,c_empresas.instalaciongrup_id, " +
                "isnull(c_empresas.area_id,-1) area_id,isnull(c_empresas.obje_id,-1) obje_id," +
                "isnull(c_empresas.dura_id,-1) dura_id,isnull(c_empresas.luga_id,-1) luga_id, " +
                "isnull(c_empresas.area2_id,-1) area2_id,isnull(c_empresas.obje2_id,-1) obje2_id," +
                "isnull(c_empresas.dura2_id,-1) dura2_id,isnull(c_empresas.luga2_id,-1) luga2_id," +
                "isnull(c_empresas.area3_id,-1) area3_id,isnull(c_empresas.obje3_id,-1) obje3_id," +
                "isnull(c_empresas.dura3_id,-1) dura3_id,isnull(c_empresas.luga3_id,-1) luga3_id, p_empresas.soloinci,p_empresas.pestainci,p_empresas.pestasaldo " +
                "from c_empresas " +
                "left join p_empresas on p_empresas.empresa_id = c_empresas.id ";
        //"inner join c_empresas on c_empresas.id = p_empresas.empresa_id " +
        //"and c_empresas.instalacion_id = p_empresas.instalacion_id ";

        public void ActualizarMaestroEmpresasCP(ManagerNomina _mn, EmpresasCP R, string Tipo, string EmpresaACrear)
        {
            string _sqlinsert_c_empresas = "";
            string _sqlupdate_c_empresas = "";
            string _sqlinsert_p_empresas = "";
            string _sqlupdate_p_empresas = "";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);

            _sqlinsert_c_empresas =
                         "INSERT INTO c_empresas " +
                         "(empresa,razonsocial,identificacion_id,cif, " +
                         "clavedomi_id,domicilio,numero,letra,piso,mano,cpostal,poblacion," +
                         "area_id,obje_id,dura_id,luga_id," +
                         "area2_id,obje2_id,dura2_id,luga2_id," +
                         "area3_id,obje3_id,dura3_id,luga3_id," +
                         "provincia_id,instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id ) " +
                         "values " +
                         "(@empresa,@razonsocial,@identificacion_id,@cif, " +
                         "@clavedomi_id,@domicilio,@numero,@letra,@piso,@mano,@cpostal,@poblacion," +
                         "@area_id,@obje_id,@dura_id,@luga_id," +
                         "@area2_id,@obje2_id,@dura2_id,@luga2_id," +
                         "@area3_id,@obje3_id,@dura3_id,@luga3_id," +
                         "@provincia_id,@instalacion_id,@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id ) ";

            _sqlupdate_c_empresas =
                         "UPDATE c_empresas " +
                         "set empresa            = @empresa, " +
                             "razonsocial        = @razonsocial, " +
                             "identificacion_id  = @identificacion_id, " +
                             "cif                = @cif, " +
                             "Clavedomi_id       = @clavedomi_id, " +
                             "domicilio          = @domicilio, " +
                             "numero             = @numero, " +
                             "letra              = @letra, " +
                             "piso               = @piso, " +
                             "mano               = @mano, " +
                             "cpostal            = @cpostal, " +
                             "poblacion          = @poblacion, " +
                             "provincia_id       = @provincia_id, " +
                             "area_id            = @area_id, " +
                             "obje_id            = @obje_id, " +
                             "dura_id            = @dura_id, " +
                             "luga_id            = @luga_id, " +
                             "area2_id           = @area2_id, " +
                             "obje2_id           = @obje2_id, " +
                             "dura2_id           = @dura2_id, " +
                             "luga2_id           = @luga2_id, " +
                             "area3_id           = @area3_id, " +
                             "obje3_id           = @obje3_id, " +
                             "dura3_id           = @dura3_id, " +
                             "luga3_id           = @luga3_id, " +
                             "instalacionemp_id  = @instalacionemp_id, " +
                             "instalacioncent_id = @instalacioncent_id, " +
                             "instalaciongrup_id = @instalaciongrup_id " +
                         "WHERE id = @id and instalacion_id = @instalacion_id";

            _sqlinsert_p_empresas =
                         "INSERT INTO p_Empresas " +
                         "(empresa_id,fact,amdi,ac1d,ac1h,aci1_id, " +
                         "ac2d,ac2h,aci2_id,ac3d,ac3h,aci3_id,emdi,en1d,en1h,eni1_id, " +
                         "en2d,en2h,eni2_id,en3d,en3h,eni3_id,mmdi,ma1d,ma1h,mai1_id, " +
                         "ma2d,ma2h,mai2_id,ma3d,ma3h,mai3_id,as1d,as1h,asi1_id,as2d, " +
                         "as2h,asi2_id,as3d,as3h,asi3_id,es1d,es1h,esi1_id,es2d,es2h, " +
                         "esi2_id,es3d,es3h,esi3_id,ms1d,ms1h,msi1_id,ms2d,ms2h,msi2_id, " +
                         "ms3d,ms3h,msi3_id,uda1,uda2,pass,dnas_id,dnes_id,dnms_id,dnan_id, " +
                         "dnen_id,dnmn_id,indi,pomo,pofd,pofh,poab,a21d,a21h,a2i1_id,a22d, " +
                         "a22h,a2i2_id,a23d,a23h,a2i3_id,e21d,e21h,e2i1_id,e22d,e22h,e2i2_id, " +
                         "e23d,e23h,e2i3_id,m21d,m21h,m2i1_id,m22d,m22h,m2i2_id,m23d,m23h, " +
                         "m2i3_id,t21d,t21h,t2i1_id,t22d,t22h,t2i2_id,t23d,t23h,t2i3_id,f21d, " +
                         "f21h,f2i1_id,f22d,f22h,f2i2_id,f23d,f23h,f2i3_id,d21d,d21h,d2i1_id, " +
                         "d22d,d22h,d2i2_id,d23d,d23h,d2i3_id,instalacion_id, " +
                         "instalacionemp_id,instalacioncent_id,instalaciongrup_id,soloinci,pestainci,pestasaldo) " +
                         "values " +
                         "(@empresa_id,@fact,@amdi,@ac1d,@ac1h,@aci1_id, " +
                         "@ac2d,@ac2h,@aci2_id,@ac3d,@ac3h,@aci3_id,@emdi,@en1d,@en1h,@eni1_id, " +
                         "@en2d,@en2h,@eni2_id,@en3d,@en3h,@eni3_id,@mmdi,@ma1d,@ma1h,@mai1_id, " +
                         "@ma2d,@ma2h,@mai2_id,@ma3d,@ma3h,@mai3_id,@as1d,@as1h,@asi1_id,@as2d, " +
                         "@as2h,@asi2_id,@as3d,@as3h,@asi3_id,@es1d,@es1h,@esi1_id,@es2d,@es2h, " +
                         "@esi2_id,@es3d,@es3h,@esi3_id,@ms1d,@ms1h,@msi1_id,@ms2d,@ms2h,@msi2_id, " +
                         "@ms3d,@ms3h,@msi3_id,@uda1,@uda2,@pass,@dnas_id,@dnes_id,@dnms_id,@dnan_id, " +
                         "@dnen_id,@dnmn_id,@indi,@pomo,@pofd,@pofh,@poab,@a21d,@a21h,@a2i1_id,@a22d, " +
                         "@a22h,@a2i2_id,@a23d,@a23h,@a2i3_id,@e21d,@e21h,@e2i1_id,@e22d,@e22h,@e2i2_id, " +
                         "@e23d,@e23h,@e2i3_id,@m21d,@m21h,@m2i1_id,@m22d,@m22h,@m2i2_id,@m23d,@m23h, " +
                         "@m2i3_id,@t21d,@t21h,@t2i1_id,@t22d,@t22h,@t2i2_id,@t23d,@t23h,@t2i3_id,@f21d, " +
                         "@f21h,@f2i1_id,@f22d,@f22h,@f2i2_id,@f23d,@f23h,@f2i3_id,@d21d,@d21h,@d2i1_id, " +
                         "@d22d,@d22h,@d2i2_id,@d23d,@d23h,@d2i3_id,@instalacion_id, " +
                         "@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id,@soloinci,@pestainci,@pestasaldo) ";

            _sqlupdate_p_empresas =
                         "UPDATE p_Empresas " +
                         "set empresa_id     = @empresa_id , " +
                             "fact           = @fact       , " +
                             "amdi           = @amdi       , " +
                             "ac1d           = @ac1d       , " +
                             "ac1h           = @ac1h       , " +
                             "aci1_id        = @aci1_id    , " +
                             "ac2d           = @ac2d       , " +
                             "ac2h           = @ac2h       , " +
                             "aci2_id        = @aci2_id    , " +
                             "ac3d           = @ac3d       , " +
                             "ac3h           = @ac3h       , " +
                             "aci3_id        = @aci3_id    , " +
                             "emdi           = @emdi       , " +
                             "en1d           = @en1d       , " +
                             "en1h           = @en1h       , " +
                             "eni1_id        = @eni1_id    , " +
                             "en2d           = @en2d       , " +
                             "en2h           = @en2h       , " +
                             "eni2_id        = @eni2_id    , " +
                             "en3d           = @en3d       , " +
                             "en3h           = @en3h       , " +
                             "eni3_id        = @eni3_id    , " +
                             "mmdi           = @mmdi       , " +
                             "ma1d           = @ma1d       , " +
                             "ma1h           = @ma1h       , " +
                             "mai1_id        = @mai1_id    , " +
                             "ma2d           = @ma2d       , " +
                             "ma2h           = @ma2h       , " +
                             "mai2_id        = @mai2_id    , " +
                             "ma3d           = @ma3d       , " +
                             "ma3h           = @ma3h       , " +
                             "mai3_id        = @mai3_id    , " +
                             "as1d           = @as1d       , " +
                             "as1h           = @as1h       , " +
                             "asi1_id        = @asi1_id    , " +
                             "as2d           = @as2d       , " +
                             "as2h           = @as2h       , " +
                             "asi2_id        = @asi2_id    , " +
                             "as3d           = @as3d       , " +
                             "as3h           = @as3h       , " +
                             "asi3_id        = @asi3_id    , " +
                             "es1d           = @es1d       , " +
                             "es1h           = @es1h       , " +
                             "esi1_id        = @esi1_id    , " +
                             "es2d           = @es2d       , " +
                             "es2h           = @es2h       , " +
                             "esi2_id        = @esi2_id    , " +
                             "es3d           = @es3d       , " +
                             "es3h           = @es3h       , " +
                             "esi3_id        = @esi3_id    , " +
                             "ms1d           = @ms1d       , " +
                             "ms1h           = @ms1h       , " +
                             "msi1_id        = @msi1_id    , " +
                             "ms2d           = @ms2d       , " +
                             "ms2h           = @ms2h       , " +
                             "msi2_id        = @msi2_id    , " +
                             "ms3d           = @ms3d       , " +
                             "ms3h           = @ms3h       , " +
                             "msi3_id        = @msi3_id    , " +
                             "uda1           = @uda1       , " +
                             "uda2           = @uda2       , " +
                             "pass           = @pass       , " +
                             "dnas_id        = @dnas_id    , " +
                             "dnes_id        = @dnes_id    , " +
                             "dnms_id        = @dnms_id    , " +
                             "dnan_id        = @dnan_id    , " +
                             "dnen_id        = @dnen_id    , " +
                             "dnmn_id        = @dnmn_id    , " +
                             "indi           = @indi       , " +
                             "pomo           = @pomo       , " +
                             "pofd           = @pofd       , " +
                             "pofh           = @pofh       , " +
                             "poab           = @poab       , " +
                             "a21d           = @a21d       , " +
                             "a21h           = @a21h       , " +
                             "a2i1_id        = @a2i1_id    , " +
                             "a22d           = @a22d       , " +
                             "a22h           = @a22h       , " +
                             "a2i2_id        = @a2i2_id    , " +
                             "a23d           = @a23d       , " +
                             "a23h           = @a23h       , " +
                             "a2i3_id        = @a2i3_id    , " +
                             "e21d           = @e21d       , " +
                             "e21h           = @e21h       , " +
                             "e2i1_id        = @e2i1_id    , " +
                             "e22d           = @e22d       , " +
                             "e22h           = @e22h       , " +
                             "e2i2_id        = @e2i2_id    , " +
                             "e23d           = @e23d       , " +
                             "e23h           = @e23h       , " +
                             "e2i3_id        = @e2i3_id    , " +
                             "m21d           = @m21d       , " +
                             "m21h           = @m21h       , " +
                             "m2i1_id        = @m2i1_id    , " +
                             "m22d           = @m22d       , " +
                             "m22h           = @m22h       , " +
                             "m2i2_id        = @m2i2_id    , " +
                             "m23d           = @m23d       , " +
                             "m23h           = @m23h       , " +
                             "m2i3_id        = @m2i3_id    , " +
                             "t21d           = @t21d       , " +
                             "t21h           = @t21h       , " +
                             "t2i1_id        = @t2i1_id    , " +
                             "t22d           = @t22d       , " +
                             "t22h           = @t22h       , " +
                             "t2i2_id        = @t2i2_id    , " +
                             "t23d           = @t23d       , " +
                             "t23h           = @t23h       , " +
                             "t2i3_id        = @t2i3_id    , " +
                             "f21d           = @f21d       , " +
                             "f21h           = @f21h       , " +
                             "f2i1_id        = @f2i1_id    , " +
                             "f22d           = @f22d       , " +
                             "f22h           = @f22h       , " +
                             "f2i2_id        = @f2i2_id    , " +
                             "f23d           = @f23d       , " +
                             "f23h           = @f23h       , " +
                             "f2i3_id        = @f2i3_id    , " +
                             "d21d           = @d21d       , " +
                             "d21h           = @d21h       , " +
                             "d2i1_id        = @d2i1_id    , " +
                             "d22d           = @d22d       , " +
                             "d22h           = @d22h       , " +
                             "d2i2_id        = @d2i2_id    , " +
                             "d23d           = @d23d       , " +
                             "d23h           = @d23h       , " +
                             "d2i3_id        = @d2i3_id    , " +
                             "soloinci       = @soloinci   , " +
                             "pestainci      = @pestainci  , " +
                             "pestasaldo     = @pestasaldo , " +
                             "instalacionemp_id  = @instalacionemp_id, " +
                             "instalacioncent_id = @instalacioncent_id, " +
                             "instalaciongrup_id = @instalaciongrup_id " +
                         "WHERE empresa_id = @id and instalacion_id = @instalacion_id";

            SqlCommand cmd_c_empresas = new SqlCommand();
            SqlCommand cmd_p_empresas = new SqlCommand();

            // Dar valores a c_empresas.Parameters
            int _idatratar = -1;
            EmpresasAdmin _acceso = new EmpresasAdmin();
            EmpresasAdmin _este = new EmpresasAdmin();
            if (string.IsNullOrEmpty(EmpresaACrear) == false)
            {
                // Opcion Copia de Empresas
                _este = _acceso.Get_EmpresaAdmin(_mn, -1, R.Empresa);
                _este.Id = -1;
                _idatratar = _este.Id;
                _este.Codigo = EmpresaACrear;
                R.Empresa = EmpresaACrear;

                Tipo = "CRE";
                cmd_c_empresas = new SqlCommand(_sqlinsert_c_empresas, Conexion);
            }
            else
            {
                // Opcion habitual, CRE ó MOD
                //if (_este.Id > 0)
                if (Tipo == "MOD")
                {
                    R.Id = _acceso.Get_EmpresaAdmin(_mn, -1, R.Empresa).Id;
                    cmd_c_empresas = new SqlCommand(_sqlupdate_c_empresas, Conexion);
                }
                else
                {
                    Tipo = "CRE";
                    cmd_c_empresas = new SqlCommand(_sqlinsert_c_empresas, Conexion);
                }
            }

            cmd_c_empresas.Parameters.Add("@empresa              ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@razonsocial          ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@identificacion_id    ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@cif                  ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@clavedomi_id         ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@domicilio            ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@numero               ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@letra                ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@piso                 ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@mano                 ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@cpostal              ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@poblacion            ", SqlDbType.VarChar);
            cmd_c_empresas.Parameters.Add("@provincia_id         ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@area_id              ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@obje_id              ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@dura_id              ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@luga_id              ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@area2_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@obje2_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@dura2_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@luga2_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@area3_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@obje3_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@dura3_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@luga3_id             ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@id                   ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
            cmd_c_empresas.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);

            cmd_c_empresas.Parameters["@empresa              "].Value = R.Empresa;
            cmd_c_empresas.Parameters["@razonsocial          "].Value = R.RazonSocial;
            cmd_c_empresas.Parameters["@identificacion_id    "].Value = R.TipoCif;
            cmd_c_empresas.Parameters["@cif                  "].Value = R.Cif;
            cmd_c_empresas.Parameters["@clavedomi_id         "].Value = R.ClaveDomicilio;
            cmd_c_empresas.Parameters["@domicilio            "].Value = R.Domicilio;
            cmd_c_empresas.Parameters["@numero               "].Value = R.Numero;
            cmd_c_empresas.Parameters["@letra                "].Value = R.Letra;
            cmd_c_empresas.Parameters["@piso                 "].Value = R.Piso;
            cmd_c_empresas.Parameters["@mano                 "].Value = R.Mano;
            cmd_c_empresas.Parameters["@cpostal              "].Value = R.CPostal;
            cmd_c_empresas.Parameters["@poblacion            "].Value = R.Poblacion;
            cmd_c_empresas.Parameters["@provincia_id         "].Value = R.Provincia;
            cmd_c_empresas.Parameters["@area_id              "].Value = R.AreaId;
            cmd_c_empresas.Parameters["@obje_id              "].Value = R.ObjetoId;
            cmd_c_empresas.Parameters["@dura_id              "].Value = R.DuracionId;
            cmd_c_empresas.Parameters["@luga_id              "].Value = R.LugarId;
            cmd_c_empresas.Parameters["@area2_id             "].Value = R.Area2Id;
            cmd_c_empresas.Parameters["@obje2_id             "].Value = R.Objeto2Id;
            cmd_c_empresas.Parameters["@dura2_id             "].Value = R.Duracion2Id;
            cmd_c_empresas.Parameters["@luga2_id             "].Value = R.Lugar2Id;
            cmd_c_empresas.Parameters["@area3_id             "].Value = R.Area3Id;
            cmd_c_empresas.Parameters["@obje3_id             "].Value = R.Objeto3Id;
            cmd_c_empresas.Parameters["@dura3_id             "].Value = R.Duracion3Id;
            cmd_c_empresas.Parameters["@luga3_id             "].Value = R.Lugar3Id;
            cmd_c_empresas.Parameters["@id                   "].Value = R.Id;
            cmd_c_empresas.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
            cmd_c_empresas.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
            cmd_c_empresas.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
            cmd_c_empresas.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
            cmd_c_empresas.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;

            Conexion.Open();
            cmd_c_empresas.ExecuteNonQuery();
            Conexion.Close();

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_empresas");
            if (_busca != null)
            {
                string Accion = "";

                switch (Tipo)
                {
                    case "CRE": Accion = "A"; break;
                    case "MOD": Accion = "M"; break;
                }

                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", Accion, R.Empresa);
            }

            _mn.login_datos.maestroempresasadmin = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasAdmin(_mn);

            // Si tiene CP, campios en p_empresas
            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                int _idempresa = -1;
                if (string.IsNullOrEmpty(EmpresaACrear) == false)
                {
                    // Opcion Copia de Empresas
                    R.Empresa = EmpresaACrear;
                    EmpresasAdmin _accesoad = new EmpresasAdmin();
                    EmpresasAdmin _estead = new EmpresasAdmin();
                    _estead = _accesoad.Get_EmpresaAdmin(_mn, -1, R.Empresa);
                    _idempresa = _estead.Id;

                    cmd_p_empresas = new SqlCommand(_sqlinsert_p_empresas, Conexion);
                }
                else
                {
                    EmpresasAdmin _accesoad = new EmpresasAdmin();
                    EmpresasAdmin _estead = new EmpresasAdmin();
                    _estead = _accesoad.Get_EmpresaAdmin(_mn, -1, R.Empresa);
                    _idempresa = _estead.Id;

                    if (Tipo == "MOD")
                    {
                        cmd_p_empresas = new SqlCommand(_sqlupdate_p_empresas, Conexion);
                    }
                    else
                    {
                        cmd_p_empresas = new SqlCommand(_sqlinsert_p_empresas, Conexion);
                    }
                }


                cmd_p_empresas.Parameters.Add("@id                   ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@empresa_id           ", SqlDbType.Int);
                cmd_p_empresas.Parameters.Add("@fact                 ", SqlDbType.DateTime);
                cmd_p_empresas.Parameters.Add("@amdi                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@ac1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ac1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@aci1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ac2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ac2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@aci2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ac3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ac3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@aci3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@emdi                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@en1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@en1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@eni1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@en2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@en2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@eni2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@en3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@en3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@eni3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@mmdi                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@ma1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ma1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@mai1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ma2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ma2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@mai2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ma3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ma3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@mai3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@as1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@as1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@asi1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@as2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@as2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@asi2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@as3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@as3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@asi3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@es1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@es1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@esi1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@es2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@es2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@esi2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@es3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@es3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@esi3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ms1d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ms1h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@msi1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ms2d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ms2h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@msi2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@ms3d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@ms3h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@msi3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@uda1                 ", SqlDbType.DateTime);
                cmd_p_empresas.Parameters.Add("@uda2                 ", SqlDbType.DateTime);
                cmd_p_empresas.Parameters.Add("@pass                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@dnas_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@dnes_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@dnms_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@dnan_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@dnen_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@dnmn_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@indi                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@pomo                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@pofd                 ", SqlDbType.DateTime);
                cmd_p_empresas.Parameters.Add("@pofh                 ", SqlDbType.DateTime);
                cmd_p_empresas.Parameters.Add("@poab                 ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@a21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@a22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@a23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@a2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@e21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@e22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@e23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@e2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@m21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@m22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@m23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@m2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@t21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@t22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@t23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@t2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@f21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@f22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@f23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@f2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@d21d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d21h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d2i1_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@d22d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d22h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d2i2_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@d23d                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d23h                 ", SqlDbType.Decimal);
                cmd_p_empresas.Parameters.Add("@d2i3_id              ", SqlDbType.BigInt);
                cmd_p_empresas.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
                cmd_p_empresas.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
                cmd_p_empresas.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
                cmd_p_empresas.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);
                cmd_p_empresas.Parameters.Add("@soloinci             ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@pestainci            ", SqlDbType.VarChar);
                cmd_p_empresas.Parameters.Add("@pestasaldo           ", SqlDbType.VarChar);

                cmd_p_empresas.Parameters["@id                   "].Value = R.Id;
                cmd_p_empresas.Parameters["@empresa_id           "].Value = _idempresa;

                if (string.IsNullOrEmpty(R.FactStr)) { cmd_p_empresas.Parameters["@fact                 "].Value = DBNull.Value; }
                else { cmd_p_empresas.Parameters["@fact                 "].Value = R.FactStr; }

                cmd_p_empresas.Parameters["@amdi                 "].Value = R.Amdi;
                cmd_p_empresas.Parameters["@ac1d                 "].Value = R.Ac1d;
                cmd_p_empresas.Parameters["@ac1h                 "].Value = R.Ac1h;
                cmd_p_empresas.Parameters["@aci1_id              "].Value = R.Aci1;
                cmd_p_empresas.Parameters["@ac2d                 "].Value = R.Ac2d;
                cmd_p_empresas.Parameters["@ac2h                 "].Value = R.Ac2h;
                cmd_p_empresas.Parameters["@aci2_id              "].Value = R.Aci2;
                cmd_p_empresas.Parameters["@ac3d                 "].Value = R.Ac3d;
                cmd_p_empresas.Parameters["@ac3h                 "].Value = R.Ac3h;
                cmd_p_empresas.Parameters["@aci3_id              "].Value = R.Aci3;
                cmd_p_empresas.Parameters["@emdi                 "].Value = R.Emdi;
                cmd_p_empresas.Parameters["@en1d                 "].Value = R.En1d;
                cmd_p_empresas.Parameters["@en1h                 "].Value = R.En1h;
                cmd_p_empresas.Parameters["@eni1_id              "].Value = R.Eni1;
                cmd_p_empresas.Parameters["@en2d                 "].Value = R.En2d;
                cmd_p_empresas.Parameters["@en2h                 "].Value = R.En2h;
                cmd_p_empresas.Parameters["@eni2_id              "].Value = R.Eni2;
                cmd_p_empresas.Parameters["@en3d                 "].Value = R.En3d;
                cmd_p_empresas.Parameters["@en3h                 "].Value = R.En3h;
                cmd_p_empresas.Parameters["@eni3_id              "].Value = R.Eni3;
                cmd_p_empresas.Parameters["@mmdi                 "].Value = R.Mmdi;
                cmd_p_empresas.Parameters["@ma1d                 "].Value = R.Ma1d;
                cmd_p_empresas.Parameters["@ma1h                 "].Value = R.Ma1h;
                cmd_p_empresas.Parameters["@mai1_id              "].Value = R.Mai1;
                cmd_p_empresas.Parameters["@ma2d                 "].Value = R.Ma2d;
                cmd_p_empresas.Parameters["@ma2h                 "].Value = R.Ma2h;
                cmd_p_empresas.Parameters["@mai2_id              "].Value = R.Mai2;
                cmd_p_empresas.Parameters["@ma3d                 "].Value = R.Ma3d;
                cmd_p_empresas.Parameters["@ma3h                 "].Value = R.Ma3h;
                cmd_p_empresas.Parameters["@mai3_id              "].Value = R.Mai3;
                cmd_p_empresas.Parameters["@as1d                 "].Value = R.As1d;
                cmd_p_empresas.Parameters["@as1h                 "].Value = R.As1h;
                cmd_p_empresas.Parameters["@asi1_id              "].Value = R.Asi1;
                cmd_p_empresas.Parameters["@as2d                 "].Value = R.As2d;
                cmd_p_empresas.Parameters["@as2h                 "].Value = R.As2h;
                cmd_p_empresas.Parameters["@asi2_id              "].Value = R.Asi2;
                cmd_p_empresas.Parameters["@as3d                 "].Value = R.As3d;
                cmd_p_empresas.Parameters["@as3h                 "].Value = R.As3h;
                cmd_p_empresas.Parameters["@asi3_id              "].Value = R.Asi3;
                cmd_p_empresas.Parameters["@es1d                 "].Value = R.Es1d;
                cmd_p_empresas.Parameters["@es1h                 "].Value = R.Es1h;
                cmd_p_empresas.Parameters["@esi1_id              "].Value = R.Esi1;
                cmd_p_empresas.Parameters["@es2d                 "].Value = R.Es2d;
                cmd_p_empresas.Parameters["@es2h                 "].Value = R.Es2h;
                cmd_p_empresas.Parameters["@esi2_id              "].Value = R.Esi2;
                cmd_p_empresas.Parameters["@es3d                 "].Value = R.Es3d;
                cmd_p_empresas.Parameters["@es3h                 "].Value = R.Es3h;
                cmd_p_empresas.Parameters["@esi3_id              "].Value = R.Esi3;
                cmd_p_empresas.Parameters["@ms1d                 "].Value = R.Ms1d;
                cmd_p_empresas.Parameters["@ms1h                 "].Value = R.Ms1h;
                cmd_p_empresas.Parameters["@msi1_id              "].Value = R.Msi1;
                cmd_p_empresas.Parameters["@ms2d                 "].Value = R.Ms2d;
                cmd_p_empresas.Parameters["@ms2h                 "].Value = R.Ms2h;
                cmd_p_empresas.Parameters["@msi2_id              "].Value = R.Msi2;
                cmd_p_empresas.Parameters["@ms3d                 "].Value = R.Ms3d;
                cmd_p_empresas.Parameters["@ms3h                 "].Value = R.Ms3h;
                cmd_p_empresas.Parameters["@msi3_id              "].Value = R.Msi3;

                if (string.IsNullOrEmpty(R.Uda1Str)) { cmd_p_empresas.Parameters["@uda1                 "].Value = DBNull.Value; }
                else { cmd_p_empresas.Parameters["@uda1                 "].Value = R.Uda1Str; }

                if (string.IsNullOrEmpty(R.Uda2Str)) { cmd_p_empresas.Parameters["@uda2                 "].Value = DBNull.Value; }
                else { cmd_p_empresas.Parameters["@uda2                 "].Value = R.Uda2Str; }

                cmd_p_empresas.Parameters["@pass                 "].Value = R.Pass;
                cmd_p_empresas.Parameters["@dnas_id              "].Value = R.Dnas;
                cmd_p_empresas.Parameters["@dnes_id              "].Value = R.Dnes;
                cmd_p_empresas.Parameters["@dnms_id              "].Value = R.Dnms;
                cmd_p_empresas.Parameters["@dnan_id              "].Value = R.Dnan;
                cmd_p_empresas.Parameters["@dnen_id              "].Value = R.Dnen;
                cmd_p_empresas.Parameters["@dnmn_id              "].Value = R.Dnmn;
                cmd_p_empresas.Parameters["@indi                 "].Value = R.Indi;
                cmd_p_empresas.Parameters["@pomo                 "].Value = R.Pomo;

                if (string.IsNullOrEmpty(R.PofdStr)) { cmd_p_empresas.Parameters["@pofd                 "].Value = DBNull.Value; }
                else { cmd_p_empresas.Parameters["@pofd                 "].Value = R.PofdStr; }

                if (string.IsNullOrEmpty(R.PofhStr)) { cmd_p_empresas.Parameters["@pofh                 "].Value = DBNull.Value; }
                else { cmd_p_empresas.Parameters["@pofh                 "].Value = R.PofhStr; }

                cmd_p_empresas.Parameters["@poab                 "].Value = R.Poab;
                cmd_p_empresas.Parameters["@a21d                 "].Value = R.A21d;
                cmd_p_empresas.Parameters["@a21h                 "].Value = R.A21h;
                cmd_p_empresas.Parameters["@a2i1_id              "].Value = R.A2i1;
                cmd_p_empresas.Parameters["@a22d                 "].Value = R.A22d;
                cmd_p_empresas.Parameters["@a22h                 "].Value = R.A22h;
                cmd_p_empresas.Parameters["@a2i2_id              "].Value = R.A2i2;
                cmd_p_empresas.Parameters["@a23d                 "].Value = R.A23d;
                cmd_p_empresas.Parameters["@a23h                 "].Value = R.A23h;
                cmd_p_empresas.Parameters["@a2i3_id              "].Value = R.A2i3;
                cmd_p_empresas.Parameters["@e21d                 "].Value = R.E21d;
                cmd_p_empresas.Parameters["@e21h                 "].Value = R.E21h;
                cmd_p_empresas.Parameters["@e2i1_id              "].Value = R.E2i1;
                cmd_p_empresas.Parameters["@e22d                 "].Value = R.E22d;
                cmd_p_empresas.Parameters["@e22h                 "].Value = R.E22h;
                cmd_p_empresas.Parameters["@e2i2_id              "].Value = R.E2i2;
                cmd_p_empresas.Parameters["@e23d                 "].Value = R.E23d;
                cmd_p_empresas.Parameters["@e23h                 "].Value = R.E23h;
                cmd_p_empresas.Parameters["@e2i3_id              "].Value = R.E2i3;
                cmd_p_empresas.Parameters["@m21d                 "].Value = R.M21d;
                cmd_p_empresas.Parameters["@m21h                 "].Value = R.M21h;
                cmd_p_empresas.Parameters["@m2i1_id              "].Value = R.M2i1;
                cmd_p_empresas.Parameters["@m22d                 "].Value = R.M22d;
                cmd_p_empresas.Parameters["@m22h                 "].Value = R.M22h;
                cmd_p_empresas.Parameters["@m2i2_id              "].Value = R.M2i2;
                cmd_p_empresas.Parameters["@m23d                 "].Value = R.M23d;
                cmd_p_empresas.Parameters["@m23h                 "].Value = R.M23h;
                cmd_p_empresas.Parameters["@m2i3_id              "].Value = R.M2i3;
                cmd_p_empresas.Parameters["@t21d                 "].Value = R.T21d;
                cmd_p_empresas.Parameters["@t21h                 "].Value = R.T21h;
                cmd_p_empresas.Parameters["@t2i1_id              "].Value = R.T2i1;
                cmd_p_empresas.Parameters["@t22d                 "].Value = R.T22d;
                cmd_p_empresas.Parameters["@t22h                 "].Value = R.T22h;
                cmd_p_empresas.Parameters["@t2i2_id              "].Value = R.T2i2;
                cmd_p_empresas.Parameters["@t23d                 "].Value = R.T23d;
                cmd_p_empresas.Parameters["@t23h                 "].Value = R.T23h;
                cmd_p_empresas.Parameters["@t2i3_id              "].Value = R.T2i3;
                cmd_p_empresas.Parameters["@f21d                 "].Value = R.F21d;
                cmd_p_empresas.Parameters["@f21h                 "].Value = R.F21h;
                cmd_p_empresas.Parameters["@f2i1_id              "].Value = R.F2i1;
                cmd_p_empresas.Parameters["@f22d                 "].Value = R.F22d;
                cmd_p_empresas.Parameters["@f22h                 "].Value = R.F22h;
                cmd_p_empresas.Parameters["@f2i2_id              "].Value = R.F2i2;
                cmd_p_empresas.Parameters["@f23d                 "].Value = R.F23d;
                cmd_p_empresas.Parameters["@f23h                 "].Value = R.F23h;
                cmd_p_empresas.Parameters["@f2i3_id              "].Value = R.F2i3;
                cmd_p_empresas.Parameters["@d21d                 "].Value = R.D21d;
                cmd_p_empresas.Parameters["@d21h                 "].Value = R.D21h;
                cmd_p_empresas.Parameters["@d2i1_id              "].Value = R.D2i1;
                cmd_p_empresas.Parameters["@d22d                 "].Value = R.D22d;
                cmd_p_empresas.Parameters["@d22h                 "].Value = R.D22h;
                cmd_p_empresas.Parameters["@d2i2_id              "].Value = R.D2i2;
                cmd_p_empresas.Parameters["@d23d                 "].Value = R.D23d;
                cmd_p_empresas.Parameters["@d23h                 "].Value = R.D23h;
                cmd_p_empresas.Parameters["@d2i3_id              "].Value = R.D2i3;
                cmd_p_empresas.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
                cmd_p_empresas.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
                cmd_p_empresas.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
                cmd_p_empresas.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;
                cmd_p_empresas.Parameters["@soloinci             "].Value = R.SoloInci;
                cmd_p_empresas.Parameters["@pestainci            "].Value = R.PestaInci;
                cmd_p_empresas.Parameters["@pestasaldo           "].Value = R.PestaSaldo;

                // Actualizar c_empresas y p_empresas
                Conexion.Open();
                cmd_p_empresas.ExecuteNonQuery();
                Conexion.Close();

                //Conexion.Open();
                //Conexion.Close();
                //                string _upd =
                //"update p_empresas set " +
                //"empresa_id           = '" + _idempresa + "', " +
                //"fact                 = '" + R.FactStr + "', " +
                //"amdi                 = '" + R.Amdi + "', " +
                //"ac1d                 = '" + R.Ac1d + "', " +
                //"ac1h                 = '" + R.Ac1h + "', " +
                //"aci1_id              = '" + R.Aci1 + "', " +
                //"ac2d                 = '" + R.Ac2d + "', " +
                //"ac2h                 = '" + R.Ac2h + "', " +
                //"aci2_id              = '" + R.Aci2 + "', " +
                //"ac3d                 = '" + R.Ac3d + "', " +
                //"ac3h                 = '" + R.Ac3h + "', " +
                //"aci3_id              = '" + R.Aci3 + "', " +
                //"emdi                 = '" + R.Emdi + "', " +
                //"en1d                 = '" + R.En1d + "', " +
                //"en1h                 = '" + R.En1h + "', " +
                //"eni1_id              = '" + R.Eni1 + "', " +
                //"en2d                 = '" + R.En2d + "', " +
                //"en2h                 = '" + R.En2h + "', " +
                //"eni2_id              = '" + R.Eni2 + "', " +
                //"en3d                 = '" + R.En3d + "', " +
                //"en3h                 = '" + R.En3h + "', " +
                //"eni3_id              = '" + R.Eni3 + "', " +
                //"mmdi                 = '" + R.Mmdi + "', " +
                //"ma1d                 = '" + R.Ma1d + "', " +
                //"ma1h                 = '" + R.Ma1h + "', " +
                //"mai1_id              = '" + R.Mai1 + "', " +
                //"ma2d                 = '" + R.Ma2d + "', " +
                //"ma2h                 = '" + R.Ma2h + "', " +
                //"mai2_id              = '" + R.Mai2 + "', " +
                //"ma3d                 = '" + R.Ma3d + "', " +
                //"ma3h                 = '" + R.Ma3h + "', " +
                //"mai3_id              = '" + R.Mai3 + "', " +
                //"as1d                 = '" + R.As1d + "', " +
                //"as1h                 = '" + R.As1h + "', " +
                //"asi1_id              = '" + R.Asi1 + "', " +
                //"as2d                 = '" + R.As2d + "', " +
                //"as2h                 = '" + R.As2h + "', " +
                //"asi2_id              = '" + R.Asi2 + "', " +
                //"as3d                 = '" + R.As3d + "', " +
                //"as3h                 = '" + R.As3h + "', " +
                //"asi3_id              = '" + R.Asi3 + "', " +
                //"es1d                 = '" + R.Es1d + "', " +
                //"es1h                 = '" + R.Es1h + "', " +
                //"esi1_id              = '" + R.Esi1 + "', " +
                //"es2d                 = '" + R.Es2d + "', " +
                //"es2h                 = '" + R.Es2h + "', " +
                //"esi2_id              = '" + R.Esi2 + "', " +
                //"es3d                 = '" + R.Es3d + "', " +
                //"es3h                 = '" + R.Es3h + "', " +
                //"esi3_id              = '" + R.Esi3 + "', " +
                //"ms1d                 = '" + R.Ms1d + "', " +
                //"ms1h                 = '" + R.Ms1h + "', " +
                //"msi1_id              = '" + R.Msi1 + "', " +
                //"ms2d                 = '" + R.Ms2d + "', " +
                //"ms2h                 = '" + R.Ms2h + "', " +
                //"msi2_id              = '" + R.Msi2 + "', " +
                //"ms3d                 = '" + R.Ms3d + "', " +
                //"ms3h                 = '" + R.Ms3h + "', " +
                //"msi3_id              = '" + R.Msi3 + "', " +
                //"uda1                 = '" + R.Uda1Str + "', " +
                //"uda2                 = '" + R.Uda2Str + "', " +
                //"pass                 = '" + R.Pass + "', " +
                //"dnas_id              = '" + R.Dnas + "', " +
                //"dnes_id              = '" + R.Dnes + "', " +
                //"dnms_id              = '" + R.Dnms + "', " +
                //"dnan_id              = '" + R.Dnan + "', " +
                //"dnen_id              = '" + R.Dnen + "', " +
                //"dnmn_id              = '" + R.Dnmn + "', " +
                //"indi                 = '" + R.Indi + "', " +
                //"pomo                 = '" + R.Pomo + "', " +
                //"pofd                 = '" + R.PofdStr + "', " +
                //"pofh                 = '" + R.PofhStr + "', " +
                //"poab                 = '" + R.Poab + "', " +
                //"a21d                 = '" + R.A21d + "', " +
                //"a21h                 = '" + R.A21h + "', " +
                //"a2i1_id              = '" + R.A2i1 + "', " +
                //"a22d                 = '" + R.A22d + "', " +
                //"a22h                 = '" + R.A22h + "', " +
                //"a2i2_id              = '" + R.A2i2 + "', " +
                //"a23d                 = '" + R.A23d + "', " +
                //"a23h                 = '" + R.A23h + "', " +
                //"a2i3_id              = '" + R.A2i3 + "', " +
                //"e21d                 = '" + R.E21d + "', " +
                //"e21h                 = '" + R.E21h + "', " +
                //"e2i1_id              = '" + R.E2i1 + "', " +
                //"e22d                 = '" + R.E22d + "', " +
                //"e22h                 = '" + R.E22h + "', " +
                //"e2i2_id              = '" + R.E2i2 + "', " +
                //"e23d                 = '" + R.E23d + "', " +
                //"e23h                 = '" + R.E23h + "', " +
                //"e2i3_id              = '" + R.E2i3 + "', " +
                //"m21d                 = '" + R.M21d + "', " +
                //"m21h                 = '" + R.M21h + "', " +
                //"m2i1_id              = '" + R.M2i1 + "', " +
                //"m22d                 = '" + R.M22d + "', " +
                //"m22h                 = '" + R.M22h + "', " +
                //"m2i2_id              = '" + R.M2i2 + "', " +
                //"m23d                 = '" + R.M23d + "', " +
                //"m23h                 = '" + R.M23h + "', " +
                //"m2i3_id              = '" + R.M2i3 + "', " +
                //"t21d                 = '" + R.T21d + "', " +
                //"t21h                 = '" + R.T21h + "', " +
                //"t2i1_id              = '" + R.T2i1 + "', " +
                //"t22d                 = '" + R.T22d + "', " +
                //"t22h                 = '" + R.T22h + "', " +
                //"t2i2_id              = '" + R.T2i2 + "', " +
                //"t23d                 = '" + R.T23d + "', " +
                //"t23h                 = '" + R.T23h + "', " +
                //"t2i3_id              = '" + R.T2i3 + "', " +
                //"f21d                 = '" + R.F21d + "', " +
                //"f21h                 = '" + R.F21h + "', " +
                //"f2i1_id              = '" + R.F2i1 + "', " +
                //"f22d                 = '" + R.F22d + "', " +
                //"f22h                 = '" + R.F22h + "', " +
                //"f2i2_id              = '" + R.F2i2 + "', " +
                //"f23d                 = '" + R.F23d + "', " +
                //"f23h                 = '" + R.F23h + "', " +
                //"f2i3_id              = '" + R.F2i3 + "', " +
                //"d21d                 = '" + R.D21d + "', " +
                //"d21h                 = '" + R.D21h + "', " +
                //"d2i1_id              = '" + R.D2i1 + "', " +
                //"d22d                 = '" + R.D22d + "', " +
                //"d22h                 = '" + R.D22h + "', " +
                //"d2i2_id              = '" + R.D2i2 + "', " +
                //"d23d                 = '" + R.D23d + "', " +
                //"d23h                 = '" + R.D23h + "', " +
                //"d2i3_id              = '" + R.D2i3 + "', " +
                //"instalacion_id       = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "', " +
                //"instalacionemp_id    = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "', " +
                //"instalacioncent_id   = '" + _mn.login_datos.instalacion_datos.CentroEstad + "', " +
                //"instalaciongrup_id   = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                //"where " +
                //"id                   = '" + R.Id + "' and " +
                //"empresa_id           = '" + _idempresa + "' ";
                //string Conecta = _mn.login_datos.instalacion_datos.Conexion;
                //SqlConnection Conexion = new SqlConnection(Conecta);
                //Conexion.Open();

                //SqlCommand EstaInst = new SqlCommand(_upd, Conexion);
                //EstaInst.ExecuteNonQuery();
                //Conexion.Close();


                ////// CAMBIOS EN p_empresascierres //////////////////////////////////

                int nAño = R.nuevoAnio;
                int nada = R.Nada;
                string sql3 = "";

                if (nada != -1)
                {
                    if (nAño == -1)
                    {
                        sql3 = "INSERT into p_empresascierres " +
                            "(codi_id, agno, dc01, dc02, dc03, dc04, dc05, " +
                            "dc06, dc07, dc08, dc09, dc10, dc11, dc12, " +
                            "instalacion_id, instalacionemp_id, instalacioncent_id, instalaciongrup_id) " +
                            "values (@codi_id, @agno, @dc01, @dc02, @dc03, @dc04, " +
                            "@dc05, @dc06, @dc07, @dc08, @dc09, @dc10, @dc11, @dc12, " +
                            "@instalacion_id, @instalacionemp_id, @instalacioncent_id, @instalaciongrup_id)";
                    }
                    else
                    {
                        sql3 = "UPDATE p_empresascierres " +
                            "set dc01   = @dc01 , " +
                               " dc02   = @dc02 , " +
                               " dc03   = @dc03 , " +
                               " dc04   = @dc04 , " +
                               " dc05   = @dc05 , " +
                               " dc06   = @dc06 , " +
                               " dc07   = @dc07 , " +
                               " dc08   = @dc08 , " +
                               " dc09   = @dc09 , " +
                               " dc10   = @dc10 , " +
                               " dc11   = @dc11 , " +
                               " dc12   = @dc12 , " +
                               " instalacion_id     = @instalacion_id     , " +
                               " instalacionemp_id  = @instalacionemp_id  , " +
                               " instalacioncent_id = @instalacioncent_id , " +
                               " instalaciongrup_id = @instalaciongrup_id   " +
                            "where id               = @id " +
                            "  and instalacion_id   = @instalacion_id ";
                    }


                    SqlCommand cmd3 = new SqlCommand(sql3, Conexion);

                    cmd3.Parameters.Add("@id                   ", SqlDbType.Int);
                    cmd3.Parameters.Add("@codi_id              ", SqlDbType.Int);
                    cmd3.Parameters.Add("@dc01                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc02                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc03                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc04                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc05                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc06                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc07                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc08                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc09                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc10                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc11                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@dc12                 ", SqlDbType.VarChar);
                    cmd3.Parameters.Add("@agno                 ", SqlDbType.Int);
                    cmd3.Parameters.Add("@instalacion_id       ", SqlDbType.Int);
                    cmd3.Parameters.Add("@instalacionemp_id    ", SqlDbType.Int);
                    cmd3.Parameters.Add("@instalacioncent_id   ", SqlDbType.Int);
                    cmd3.Parameters.Add("@instalaciongrup_id   ", SqlDbType.Int);

                    cmd3.Parameters["@id                   "].Value = R.IdCierre;
                    cmd3.Parameters["@codi_id              "].Value = R.Id;
                    cmd3.Parameters["@dc01                 "].Value = R.CierreEnero;
                    cmd3.Parameters["@dc02                 "].Value = R.CierreFebrero;
                    cmd3.Parameters["@dc03                 "].Value = R.CierreMarzo;
                    cmd3.Parameters["@dc04                 "].Value = R.CierreAbril;
                    cmd3.Parameters["@dc05                 "].Value = R.CierreMayo;
                    cmd3.Parameters["@dc06                 "].Value = R.CierreJunio;
                    cmd3.Parameters["@dc07                 "].Value = R.CierreJulio;
                    cmd3.Parameters["@dc08                 "].Value = R.CierreAgosto;
                    cmd3.Parameters["@dc09                 "].Value = R.CierreSeptiembre;
                    cmd3.Parameters["@dc10                 "].Value = R.CierreOctubre;
                    cmd3.Parameters["@dc11                 "].Value = R.CierreNoviembre;
                    cmd3.Parameters["@dc12                 "].Value = R.CierreDiciembre;
                    cmd3.Parameters["@agno                 "].Value = R.Anio;
                    cmd3.Parameters["@instalacion_id       "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
                    cmd3.Parameters["@instalacionemp_id    "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
                    cmd3.Parameters["@instalacioncent_id   "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
                    cmd3.Parameters["@instalaciongrup_id   "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;


                    Conexion.Open();
                    cmd3.ExecuteNonQuery();
                    Conexion.Close();

                }
                _mn.login_datos.maestroempresasadmin = null;
                _mn.login_datos.maestroempresaslupacp = null;
                new MaestrosEnMemoria().CargaMaestro_EmpresasAdmin(_mn);
                new MaestrosEnMemoria().CargaMaestro_EmpresasLupaCP(_mn);
            }
        }

        public string BorrarMaestroEmpresasCP(ManagerNomina _mn, int Id)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_empresas", Id);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            new Documentos().BorrarCarpeta(_mn.login_datos.instalacion_datos.RutaEmpresaCarpeta + "\\" + _mn.login_datos.instalacion_datos.IdInstalacion + "\\" + Id, true);

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "";
            SqlConnection Conexion = new SqlConnection(Conecta);

            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                Comando = "delete from p_empresas " +
                          "where empresa_id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
                Conexion.Open();
                SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();

                Comando = "delete from p_empresascierres " +
                          "where codi_id = '" + Id + "' " +
                          " and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
                EstaInst = new SqlCommand(Comando, Conexion);
                EstaInst.ExecuteNonQuery();
            }

            TablaLog _esta = new TablaLog();
            TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_empresas");
            if (_busca != null)
            {
                string Codigo = new EmpresasAdmin().Get_EmpresaAdmin(_mn, Id, "").Codigo;
                _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "B", Codigo);
            }

            Comando = "delete from c_empresas " +
                      "where id = '" + Id + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";
            SqlCommand EstaInstA = new SqlCommand(Comando, Conexion);
            EstaInstA.ExecuteNonQuery();

            Conexion.Close();

            _mn.login_datos.maestroempresasadmin = null;
            _mn.login_datos.maestroempresaslupacp = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasAdmin(_mn);
            new MaestrosEnMemoria().CargaMaestro_EmpresasLupaCP(_mn);

            return "";
        }

        public EmpresasCP Get_EmpresaCP(ManagerNomina _mn, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " +
                             "where c_empresas.id = '" + Identificador + "' " +
                             "and c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            if (_mn.login_datos.instalacion_datos.TieneCP == "N")
            {
                Comando = Comando.Replace("select p_empresas.id,p_empresas.empresa_id,c_empresas.empresa,c_empresas.razonsocial,",
                                          "select c_empresas.id,c_empresas.id empresa_id,c_empresas.empresa,c_empresas.razonsocial,");
            }


            EmpresasCP R = new EmpresasCP();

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

        public List<EmpresasCP> Get_EmpresaCPusandoReader(ManagerNomina _mn, int Identificador)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " ";
            if (Identificador > 0)
            {
                comandoselect += "where c_empresas.id = '" + Identificador + "' " +
                                 "and c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                 "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                                 "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                                 "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }
            else
            {
                comandoselect += "where c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                 "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                                 "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                                 "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            }

            if (_mn.login_datos.instalacion_datos.TieneCP == "N")
            {
                Comando = Comando.Replace("select p_empresas.id,p_empresas.empresa_id,c_empresas.empresa,c_empresas.razonsocial,",
                                          "select c_empresas.id,c_empresas.id empresa_id,c_empresas.empresa,c_empresas.razonsocial,");
            }

            List<EmpresasCP> _rdo = new List<EmpresasCP>();

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        EmpresasCP R = new EmpresasCP();
                        R = this.MoverReaderAClase(_mn, reader);
                        _rdo.Add(R);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return _rdo;
        }

        public List<EmpresasCP> ListaEmpresas(ManagerNomina _mn, string usarmanager = "")
        {
            if (string.IsNullOrEmpty(usarmanager))
            {
                if (_mn.login_datos.maestroempresaslupacp != null && _mn.login_datos.maestroempresaslupacp.Count > 0)
                {
                    return _mn.login_datos.maestroempresaslupacp;
                }
            }

            List<EmpresasCP> LosTopes = new List<EmpresasCP>();
            string Comando = ""; string _s = ""; string CodigoLOPD = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_empresas.id, c_empresas.razonsocial, c_empresas.empresa, p_empresas.id pempresasid, isnull(p_empresas.empresa_id, '-1') empresa_id, p_empresas.fact " +
                      "from c_empresas " +
                      "left join p_empresas on p_empresas.empresa_id = c_empresas.id " +
                      " where c_empresas.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by case when p_empresas.id is null then 1 else 0 end, p_empresas.id ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        EmpresasCP ElTope = new EmpresasCP();
                        ElTope.Id = Convert.ToInt32(reader["id"]);
                        ElTope.Nombre = Convert.ToString(reader["razonsocial"]);
                        ElTope.Empresa = Convert.ToString(reader["empresa"]);
                        ElTope.Codigo = Convert.ToString(reader["empresa"]);

                        ElTope.Empresa_id = Convert.ToInt32(reader["empresa_id"]);
                        _s = Convert.ToString(reader["fact"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.FactStr = ""; } else { ElTope.Fact = Convert.ToDateTime(_s); ElTope.FactStr = Convert.ToDateTime(_s).ToShortDateString(); }

                        _s = Convert.ToString(reader["pempresasid"]);
                        if (string.IsNullOrEmpty(_s) == false)
                        {
                            ElTope.Pempresaid = Convert.ToInt32(reader["pempresasid"]);
                        }
                        CodigoLOPD += ElTope.Codigo + ", ";

                        LosTopes.Add(ElTope);
                    }
                    reader.Close();
                }
                connection.Close();
            }

            //TablaLog _esta = new TablaLog();
            //TablaLog _busca = _esta.ListaMaestroTablaLog(_mn).Find(x => x.Tabla == "c_empresas");
            //if (_busca != null)
            //{
            //    if (CodigoLOPD.Length < 8000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD);
            //    }
            //    if (CodigoLOPD.Length >= 8000 && CodigoLOPD.Length < 16000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD.Substring(0, 7999));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD.Substring(7999, CodigoLOPD.Length - 8000));
            //    }
            //    if (CodigoLOPD.Length >= 16000)
            //    {
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD.Substring(0, 7999));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD.Substring(7999, CodigoLOPD.Length - 16000));
            //        _esta.AuditarTabla(_mn, _mn.login_datos.Identificador, "c_empresas", "C", CodigoLOPD.Substring(15999, CodigoLOPD.Length - 24000));
            //    }
            //}


            // Si es Deleagdo => usuario normal pero con poder para Actualizar (tiene esta opcion en el menu)
            // solo de la empresa a la que pertenece. Se borran los demas.
            if (_mn.login_datos.ES_DIRECTOR_DELGRUPO == "S" || _mn.login_datos.PerfilGestionId == ManagerNomina.TIPOUSUARIO_PERSONAL || _mn.login_datos.TIENEPERSONASASUCARGO == "S")
            {
            }
            else
            {
                //if (_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA == "S" || _mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA == "S")
                //{
                if (_mn.login_datos.DatosLogin != null) // Si viene desde Amanabar desde el Timereport Datoslogin va a nulos y casaca
                {
                    LosTopes.RemoveAll(x => x.Codigo != _mn.login_datos.DatosLogin.CodEmpresa);
                }
                //}
            }

            return LosTopes;
        }

        public int ComprobarCodigo(ManagerNomina _mn, string Codigo)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "where c_empresas.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                                 "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                                 "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                                 "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                                 "and c_empresas.empresa = '" + Codigo + "'";

            List<CPostales> LosTopes = new List<CPostales>();
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_empresas.id " +
                      "from c_empresas " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DatosError = 1; //Se repite el codigo
                        break;
                    }

                    reader.Close();
                }
                connection.Close();
            }

            return DatosError;

        }

        public int GetIdEmpresa(ManagerNomina _mn, string Empresa)
        {
            int Identificador = -1;
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_empresas.id " +
                      "from c_empresas " +
                      " where c_empresas.instalacion_id     = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                         "and c_empresas.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                         "and c_empresas.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                         "and c_empresas.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                         "and c_empresas.Empresa = '" + Empresa + "'";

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

        public EmpresasCP MoverReaderAClase(ManagerNomina _mn, SqlDataReader reader)
        {
            string _s = "";

            EmpresasCP R = new EmpresasCP();

            R.Id = Convert.ToInt32(reader["id"]);
            R.Empresa_id = Convert.ToInt32(reader["empresa_id"]);

            R.CierreEnero = "";
            R.CierreFebrero = "";
            R.CierreMarzo = "";
            R.CierreAbril = "";
            R.CierreMayo = "";
            R.CierreJunio = "";
            R.CierreJulio = "";
            R.CierreAgosto = "";
            R.CierreSeptiembre = "";
            R.CierreOctubre = "";
            R.CierreNoviembre = "";
            R.CierreDiciembre = "";
            R.Ac1d = 0;
            R.Ac1h = 0;
            R.Aci1 = 0;
            R.Ac2d = 0;
            R.Ac2h = 0;
            R.Aci2 = 0;
            R.Ac3d = 0;
            R.Ac3h = 0;
            R.Aci3 = 0;
            R.En1d = 0;
            R.En1h = 0;
            R.Eni1 = 0;
            R.En2d = 0;
            R.En2h = 0;
            R.Eni2 = 0;
            R.En3d = 0;
            R.En3h = 0;
            R.Eni3 = 0;
            R.Ma1d = 0;
            R.Ma1h = 0;
            R.Mai1 = 0;
            R.Ma2d = 0;
            R.Ma2h = 0;
            R.Mai2 = 0;
            R.Ma3d = 0;
            R.Ma3h = 0;
            R.Mai3 = 0;
            R.As1d = 0;
            R.As1h = 0;
            R.Asi1 = 0;
            R.As2d = 0;
            R.As2h = 0;
            R.Asi2 = 0;
            R.As3d = 0;
            R.As3h = 0;
            R.Asi3 = 0;
            R.Es1d = 0;
            R.Es1h = 0;
            R.Esi1 = 0;
            R.Es2d = 0;
            R.Es2h = 0;
            R.Esi2 = 0;
            R.Es3d = 0;
            R.Es3h = 0;
            R.Esi3 = 0;
            R.Ms1d = 0;
            R.Ms1h = 0;
            R.Msi1 = 0;
            R.Ms2d = 0;
            R.Ms2h = 0;
            R.Msi2 = 0;
            R.Ms3d = 0;
            R.Ms3h = 0;
            R.Msi3 = 0;
            R.Dnas = 0;
            R.Dnes = 0;
            R.Dnms = 0;
            R.Dnan = 0;
            R.Dnen = 0;
            R.Dnmn = 0;
            R.A21d = 0;
            R.A21h = 0;
            R.A2i1 = 0;
            R.A22d = 0;
            R.A22h = 0;
            R.A2i2 = 0;
            R.A23d = 0;
            R.A23h = 0;
            R.A2i3 = 0;
            R.E21d = 0;
            R.E21h = 0;
            R.E2i1 = 0;
            R.E22d = 0;
            R.E22h = 0;
            R.E2i2 = 0;
            R.E23d = 0;
            R.E23h = 0;
            R.E2i3 = 0;
            R.M21d = 0;
            R.M21h = 0;
            R.M2i1 = 0;
            R.M22d = 0;
            R.M22h = 0;
            R.M2i2 = 0;
            R.M23d = 0;
            R.M23h = 0;
            R.M2i3 = 0;
            R.T21d = 0;
            R.T21h = 0;
            R.T2i1 = 0;
            R.T22d = 0;
            R.T22h = 0;
            R.T2i2 = 0;
            R.T23d = 0;
            R.T23h = 0;
            R.T2i3 = 0;
            R.F21d = 0;
            R.F21h = 0;
            R.F2i1 = 0;
            R.F22d = 0;
            R.F22h = 0;
            R.F2i2 = 0;
            R.F23d = 0;
            R.F23h = 0;
            R.F2i3 = 0;
            R.D21d = 0;
            R.D21h = 0;
            R.D2i1 = 0;
            R.D22d = 0;
            R.D22h = 0;
            R.D2i2 = 0;
            R.D23d = 0;
            R.D23h = 0;
            R.D2i3 = 0;

            if (_mn.login_datos.instalacion_datos.TieneCP == "S")
            {
                _s = Convert.ToString(reader["fact"]);
                if (string.IsNullOrEmpty(_s)) { R.FactStr = ""; } else { R.Fact = Convert.ToDateTime(_s); R.FactStr = Convert.ToDateTime(_s).ToShortDateString(); }
                R.Amdi = Convert.ToString(reader["amdi"]);
                R.Ac1d = Convert.ToDecimal(reader["ac1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ac1h = Convert.ToDecimal(reader["ac1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Aci1 = Convert.ToInt32(reader["aci1_id"]);
                R.Ac2d = Convert.ToDecimal(reader["ac2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ac2h = Convert.ToDecimal(reader["ac2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Aci2 = Convert.ToInt32(reader["aci2_id"]);
                R.Ac3d = Convert.ToDecimal(reader["ac3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ac3h = Convert.ToDecimal(reader["ac3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Aci3 = Convert.ToInt32(reader["aci3_id"]);
                R.Emdi = Convert.ToString(reader["emdi"]);
                R.En1d = Convert.ToDecimal(reader["en1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.En1h = Convert.ToDecimal(reader["en1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Eni1 = Convert.ToInt32(reader["eni1_id"]);
                R.En2d = Convert.ToDecimal(reader["en2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.En2h = Convert.ToDecimal(reader["en2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Eni2 = Convert.ToInt32(reader["eni2_id"]);
                R.En3d = Convert.ToDecimal(reader["en3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.En3h = Convert.ToDecimal(reader["en3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Eni3 = Convert.ToInt32(reader["eni3_id"]);
                R.Mmdi = Convert.ToString(reader["mmdi"]);
                R.Ma1d = Convert.ToDecimal(reader["ma1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ma1h = Convert.ToDecimal(reader["ma1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Mai1 = Convert.ToInt32(reader["mai1_id"]);
                R.Ma2d = Convert.ToDecimal(reader["ma2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ma2h = Convert.ToDecimal(reader["ma2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Mai2 = Convert.ToInt32(reader["mai2_id"]);
                R.Ma3d = Convert.ToDecimal(reader["ma3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ma3h = Convert.ToDecimal(reader["ma3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Mai3 = Convert.ToInt32(reader["mai3_id"]);
                R.As1d = Convert.ToDecimal(reader["as1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.As1h = Convert.ToDecimal(reader["as1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Asi1 = Convert.ToInt32(reader["asi1_id"]);
                R.As2d = Convert.ToDecimal(reader["as2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.As2h = Convert.ToDecimal(reader["as2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Asi2 = Convert.ToInt32(reader["asi2_id"]);
                R.As3d = Convert.ToDecimal(reader["as3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.As3h = Convert.ToDecimal(reader["as3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Asi3 = Convert.ToInt32(reader["asi3_id"]);
                R.Es1d = Convert.ToDecimal(reader["es1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Es1h = Convert.ToDecimal(reader["es1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Esi1 = Convert.ToInt32(reader["esi1_id"]);
                R.Es2d = Convert.ToDecimal(reader["es2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Es2h = Convert.ToDecimal(reader["es2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Esi2 = Convert.ToInt32(reader["esi2_id"]);
                R.Es3d = Convert.ToDecimal(reader["es3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Es3h = Convert.ToDecimal(reader["es3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Esi3 = Convert.ToInt32(reader["esi3_id"]);
                R.Ms1d = Convert.ToDecimal(reader["ms1d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ms1h = Convert.ToDecimal(reader["ms1h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Msi1 = Convert.ToInt32(reader["msi1_id"]);
                R.Ms2d = Convert.ToDecimal(reader["ms2d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ms2h = Convert.ToDecimal(reader["ms2h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Msi2 = Convert.ToInt32(reader["msi2_id"]);
                R.Ms3d = Convert.ToDecimal(reader["ms3d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Ms3h = Convert.ToDecimal(reader["ms3h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.Msi3 = Convert.ToInt32(reader["msi3_id"]);

                _s = Convert.ToString(reader["uda1"]);
                if (string.IsNullOrEmpty(_s)) { R.Uda1Str = ""; } else { R.Uda1 = Convert.ToDateTime(_s); R.Uda1Str = Convert.ToDateTime(_s).ToShortDateString(); }

                _s = Convert.ToString(reader["uda2"]);
                if (string.IsNullOrEmpty(_s)) { R.Uda2Str = ""; } else { R.Uda2 = Convert.ToDateTime(_s); R.Uda2Str = Convert.ToDateTime(_s).ToShortDateString(); }

                R.Pass = Convert.ToString(reader["pass"]);
                R.Dnas = Convert.ToInt32(reader["dnas_id"]);
                R.Dnes = Convert.ToInt32(reader["dnes_id"]);
                R.Dnms = Convert.ToInt32(reader["dnms_id"]);
                R.Dnan = Convert.ToInt32(reader["dnan_id"]);
                R.Dnen = Convert.ToInt32(reader["dnen_id"]);
                R.Dnmn = Convert.ToInt32(reader["dnmn_id"]);
                R.Indi = Convert.ToString(reader["indi"]);
                R.Pomo = Convert.ToString(reader["pomo"]);

                _s = Convert.ToString(reader["pofd"]);
                if (string.IsNullOrEmpty(_s)) { R.PofdStr = ""; } else { R.Pofd = Convert.ToDateTime(_s); R.PofdStr = Convert.ToDateTime(_s).ToShortDateString(); }

                _s = Convert.ToString(reader["pofh"]);
                if (string.IsNullOrEmpty(_s)) { R.PofhStr = ""; } else { R.Pofh = Convert.ToDateTime(_s); R.PofhStr = Convert.ToDateTime(_s).ToShortDateString(); }

                R.Poab = Convert.ToString(reader["poab"]);
                R.A21d = Convert.ToDecimal(reader["a21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A21h = Convert.ToDecimal(reader["a21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A2i1 = Convert.ToInt32(reader["a2i1_id"]);
                R.A22d = Convert.ToDecimal(reader["a22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A22h = Convert.ToDecimal(reader["a22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A2i2 = Convert.ToInt32(reader["a2i2_id"]);
                R.A23d = Convert.ToDecimal(reader["a23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A23h = Convert.ToDecimal(reader["a23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.A2i3 = Convert.ToInt32(reader["a2i3_id"]);
                R.E21d = Convert.ToDecimal(reader["e21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E21h = Convert.ToDecimal(reader["e21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E2i1 = Convert.ToInt32(reader["e2i1_id"]);
                R.E22d = Convert.ToDecimal(reader["e22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E22h = Convert.ToDecimal(reader["e22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E2i2 = Convert.ToInt32(reader["e2i2_id"]);
                R.E23d = Convert.ToDecimal(reader["e23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E23h = Convert.ToDecimal(reader["e23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.E2i3 = Convert.ToInt32(reader["e2i3_id"]);
                R.M21d = Convert.ToDecimal(reader["m21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M21h = Convert.ToDecimal(reader["m21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M2i1 = Convert.ToInt32(reader["m2i1_id"]);
                R.M22d = Convert.ToDecimal(reader["m22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M22h = Convert.ToDecimal(reader["m22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M2i2 = Convert.ToInt32(reader["m2i2_id"]);
                R.M23d = Convert.ToDecimal(reader["m23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M23h = Convert.ToDecimal(reader["m23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.M2i3 = Convert.ToInt32(reader["m2i3_id"]);
                R.T21d = Convert.ToDecimal(reader["t21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T21h = Convert.ToDecimal(reader["t21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T2i1 = Convert.ToInt32(reader["t2i1_id"]);
                R.T22d = Convert.ToDecimal(reader["t22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T22h = Convert.ToDecimal(reader["t22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T2i2 = Convert.ToInt32(reader["t2i2_id"]);
                R.T23d = Convert.ToDecimal(reader["t23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T23h = Convert.ToDecimal(reader["t23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.T2i3 = Convert.ToInt32(reader["t2i3_id"]);
                R.F21d = Convert.ToDecimal(reader["f21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F21h = Convert.ToDecimal(reader["f21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F2i1 = Convert.ToInt32(reader["f2i1_id"]);
                R.F22d = Convert.ToDecimal(reader["f22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F22h = Convert.ToDecimal(reader["f22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F2i2 = Convert.ToInt32(reader["f2i2_id"]);
                R.F23d = Convert.ToDecimal(reader["f23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F23h = Convert.ToDecimal(reader["f23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.F2i3 = Convert.ToInt32(reader["f2i3_id"]);
                R.D21d = Convert.ToDecimal(reader["d21d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D21h = Convert.ToDecimal(reader["d21h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D2i1 = Convert.ToInt32(reader["d2i1_id"]);
                R.D22d = Convert.ToDecimal(reader["d22d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D22h = Convert.ToDecimal(reader["d22h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D2i2 = Convert.ToInt32(reader["d2i2_id"]);
                R.D23d = Convert.ToDecimal(reader["d23d"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D23h = Convert.ToDecimal(reader["d23h"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                R.D2i3 = Convert.ToInt32(reader["d2i3_id"]);

                R.SoloInci = Convert.ToString(reader["soloinci"]);
                R.PestaInci = Convert.ToString(reader["pestainci"]);
                R.PestaSaldo = Convert.ToString(reader["pestasaldo"]);
            }

            //c_empresas
            R.Empresa = Convert.ToString(reader["empresa"]);
            if (R.Empresa == "011001")
            {

            }
            R.RazonSocial = Convert.ToString(reader["razonsocial"]);
            R.Codigo = R.Empresa;

            R.TipoCif = Convert.ToString(reader["identificacion_id"]);
            R.Cif = Convert.ToString(reader["cif"]);
            R.ClaveDomicilio = Convert.ToString(reader["clavedomi_id"]);
            R.Domicilio = Convert.ToString(reader["domicilio"]);
            R.Numero = Convert.ToString(reader["numero"]);
            R.Letra = Convert.ToString(reader["letra"]);
            R.Piso = Convert.ToString(reader["piso"]);
            R.Mano = Convert.ToString(reader["mano"]);
            R.CPostal = Convert.ToString(reader["cpostal"]);
            R.Poblacion = Convert.ToString(reader["poblacion"]);
            R.AreaId = Convert.ToInt32(reader["area_id"]);
            R.ObjetoId = Convert.ToInt32(reader["obje_id"]);
            R.DuracionId = Convert.ToInt32(reader["dura_id"]);
            R.LugarId = Convert.ToInt32(reader["luga_id"]);
            R.Area2Id = Convert.ToInt32(reader["area2_id"]);
            R.Objeto2Id = Convert.ToInt32(reader["obje2_id"]);
            R.Duracion2Id = Convert.ToInt32(reader["dura2_id"]);
            R.Lugar2Id = Convert.ToInt32(reader["luga2_id"]);
            R.Area3Id = Convert.ToInt32(reader["area3_id"]);
            R.Objeto3Id = Convert.ToInt32(reader["obje3_id"]);
            R.Duracion3Id = Convert.ToInt32(reader["dura3_id"]);
            R.Lugar3Id = Convert.ToInt32(reader["luga3_id"]);
            _s = Convert.ToString(reader["provincia_id"]);
            if (string.IsNullOrEmpty(_s))
            {
                R.Provincia = -1;
            }
            else { R.Provincia = Convert.ToInt32(_s); }
            R.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
            R.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
            R.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

            return R;
        }

        public void ModificarEmpresas_ActDia(ManagerNomina _mn, EmpresasCP LaTratada, DateTime LaFecha)
        {
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            string Comando = "update p_empresas " +
                             "set fact ='" + LaFecha + "' " +
                             "where id = '" + LaTratada.Id + "' " +
                             "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroempresaslupacp = null;
            new MaestrosEnMemoria().CargaMaestro_EmpresasLupaCP(_mn);
        }

        public EmpresasCP ClonaEmpresasCP(EmpresasCP _este)
        {
            if (_este == null)
            {
                return null;
            }

            EmpresasCP _rdo = new EmpresasCP();
            _rdo.Id = _este.Id;
            _rdo.Nombre = _este.Nombre;
            _rdo.Empresa_id = _este.Empresa_id;
            _rdo.Pempresaid = _este.Pempresaid;
            _rdo.Codigo = _este.Codigo;
            _rdo.Empresa = _este.Empresa;
            _rdo.RazonSocial = _este.RazonSocial;
            _rdo.TipoCif = _este.TipoCif;
            _rdo.Cif = _este.Cif;
            _rdo.ClaveDomicilio = _este.ClaveDomicilio;
            _rdo.Domicilio = _este.Domicilio;
            _rdo.Numero = _este.Numero;
            _rdo.Piso = _este.Piso;
            _rdo.Letra = _este.Letra;
            _rdo.Mano = _este.Mano;
            _rdo.CPostal = _este.CPostal;
            _rdo.Poblacion = _este.Poblacion;
            _rdo.Provincia = _este.Provincia;
            _rdo.AreaId = _este.AreaId;
            _rdo.ObjetoId = _este.ObjetoId;
            _rdo.DuracionId = _este.DuracionId;
            _rdo.LugarId = _este.LugarId;
            _rdo.Area2Id = _este.Area2Id;
            _rdo.Objeto2Id = _este.Objeto2Id;
            _rdo.Duracion2Id = _este.Duracion2Id;
            _rdo.Lugar2Id = _este.Lugar2Id;
            _rdo.SoloInci = _este.SoloInci;
            _rdo.PestaInci = _este.PestaInci;
            _rdo.PestaSaldo = _este.PestaSaldo;
            _rdo.Area3Id = _este.Area3Id;
            _rdo.Objeto3Id = _este.Objeto3Id;
            _rdo.Duracion3Id = _este.Duracion3Id;
            _rdo.Lugar3Id = _este.Lugar3Id;
            _rdo.Fact = _este.Fact;
            _rdo.FactStr = _este.FactStr;
            _rdo.IdCierre = _este.IdCierre;
            _rdo.Nada = _este.Nada;
            _rdo.Anio = _este.Anio;
            _rdo.NuevoAnio = _este.NuevoAnio;
            _rdo.CierreEnero = _este.CierreEnero;
            _rdo.CierreFebrero = _este.CierreFebrero;
            _rdo.CierreMarzo = _este.CierreMarzo;
            _rdo.CierreAbril = _este.CierreAbril;
            _rdo.CierreMayo = _este.CierreMayo;
            _rdo.CierreJunio = _este.CierreJunio;
            _rdo.CierreJulio = _este.CierreJulio;
            _rdo.CierreAgosto = _este.CierreAgosto;
            _rdo.CierreSeptiembre = _este.CierreSeptiembre;
            _rdo.CierreOctubre = _este.CierreOctubre;
            _rdo.CierreNoviembre = _este.CierreNoviembre;
            _rdo.CierreDiciembre = _este.CierreDiciembre;
            _rdo.Amdi = _este.Amdi;
            _rdo.Ac1d = _este.Ac1d;
            _rdo.Ac1h = _este.Ac1h;
            _rdo.Aci1 = _este.Aci1;
            _rdo.Ac2d = _este.Ac2d;
            _rdo.Ac2h = _este.Ac2h;
            _rdo.Aci2 = _este.Aci2;
            _rdo.Ac3d = _este.Ac3d;
            _rdo.Ac3h = _este.Ac3h;
            _rdo.Aci3 = _este.Aci3;
            _rdo.Emdi = _este.Emdi;
            _rdo.En1d = _este.En1d;
            _rdo.En1h = _este.En1h;
            _rdo.Eni1 = _este.Eni1;
            _rdo.En2d = _este.En2d;
            _rdo.En2h = _este.En2h;
            _rdo.Eni2 = _este.Eni2;
            _rdo.En3d = _este.En3d;
            _rdo.En3h = _este.En3h;
            _rdo.Eni3 = _este.Eni3;
            _rdo.Mmdi = _este.Mmdi;
            _rdo.Ma1d = _este.Ma1d;
            _rdo.Ma1h = _este.Ma1h;
            _rdo.Mai1 = _este.Mai1;
            _rdo.Ma2d = _este.Ma2d;
            _rdo.Ma2h = _este.Ma2h;
            _rdo.Mai2 = _este.Mai2;
            _rdo.Ma3d = _este.Ma3d;
            _rdo.Ma3h = _este.Ma3h;
            _rdo.Mai3 = _este.Mai3;
            _rdo.As1d = _este.As1d;
            _rdo.As1h = _este.As1h;
            _rdo.Asi1 = _este.Asi1;
            _rdo.As2d = _este.As2d;
            _rdo.As2h = _este.As2h;
            _rdo.Asi2 = _este.Asi2;
            _rdo.As3d = _este.As3d;
            _rdo.As3h = _este.As3h;
            _rdo.Asi3 = _este.Asi3;
            _rdo.Es1d = _este.Es1d;
            _rdo.Es1h = _este.Es1h;
            _rdo.Esi1 = _este.Esi1;
            _rdo.Es2d = _este.Es2d;
            _rdo.Es2h = _este.Es2h;
            _rdo.Esi2 = _este.Esi2;
            _rdo.Es3d = _este.Es3d;
            _rdo.Es3h = _este.Es3h;
            _rdo.Esi3 = _este.Esi3;
            _rdo.Ms1d = _este.Ms1d;
            _rdo.Ms1h = _este.Ms1h;
            _rdo.Msi1 = _este.Msi1;
            _rdo.Ms2d = _este.Ms2d;
            _rdo.Ms2h = _este.Ms2h;
            _rdo.Msi2 = _este.Msi2;
            _rdo.Ms3d = _este.Ms3d;
            _rdo.Ms3h = _este.Ms3h;
            _rdo.Msi3 = _este.Msi3;
            _rdo.Uda1 = _este.Uda1;
            _rdo.Uda1Str = _este.Uda1Str;
            _rdo.Uda2 = _este.Uda2;
            _rdo.Uda2Str = _este.Uda2Str;
            _rdo.Pass = _este.Pass;
            _rdo.Dnas = _este.Dnas;
            _rdo.Dnes = _este.Dnes;
            _rdo.Dnms = _este.Dnms;
            _rdo.Dnan = _este.Dnan;
            _rdo.Dnen = _este.Dnen;
            _rdo.Dnmn = _este.Dnmn;
            _rdo.Indi = _este.Indi;
            _rdo.Pomo = _este.Pomo;
            _rdo.Pofd = _este.Pofd;
            _rdo.PofdStr = _este.PofdStr;
            _rdo.Pofh = _este.Pofh;
            _rdo.PofhStr = _este.PofhStr;
            _rdo.Poab = _este.Poab;
            _rdo.A21d = _este.A21d;
            _rdo.A21h = _este.A21h;
            _rdo.A2i1 = _este.A2i1;
            _rdo.A22d = _este.A22d;
            _rdo.A22h = _este.A22h;
            _rdo.A2i2 = _este.A2i2;
            _rdo.A23d = _este.A23d;
            _rdo.A23h = _este.A23h;
            _rdo.A2i3 = _este.A2i3;
            _rdo.E21d = _este.E21d;
            _rdo.E21h = _este.E21h;
            _rdo.E2i1 = _este.E2i1;
            _rdo.E22d = _este.E22d;
            _rdo.E22h = _este.E22h;
            _rdo.E2i2 = _este.E2i2;
            _rdo.E23d = _este.E23d;
            _rdo.E23h = _este.E23h;
            _rdo.E2i3 = _este.E2i3;
            _rdo.M21d = _este.M21d;
            _rdo.M21h = _este.M21h;
            _rdo.M2i1 = _este.M2i1;
            _rdo.M22d = _este.M22d;
            _rdo.M22h = _este.M22h;
            _rdo.M2i2 = _este.M2i2;
            _rdo.M23h = _este.M23h;
            _rdo.M2i3 = _este.M2i3;
            _rdo.T21d = _este.T21d;
            _rdo.T21h = _este.T21h;
            _rdo.T2i1 = _este.T2i1;
            _rdo.T22d = _este.T22d;
            _rdo.T22h = _este.T22h;
            _rdo.T2i2 = _este.T2i2;
            _rdo.T23d = _este.T23d;
            _rdo.T23h = _este.T23h;
            _rdo.T2i3 = _este.T2i3;
            _rdo.F21d = _este.F21d;
            _rdo.F21h = _este.F21h;
            _rdo.F2i1 = _este.F2i1;
            _rdo.F22d = _este.F22d;
            _rdo.F22h = _este.F22h;
            _rdo.F2i2 = _este.F2i2;
            _rdo.F23d = _este.F23d;
            _rdo.F23h = _este.F23h;
            _rdo.F2i3 = _este.F2i3;
            _rdo.D21d = _este.D21d;
            _rdo.D21h = _este.D21h;
            _rdo.D2i1 = _este.D2i1;
            _rdo.D22d = _este.D22d;
            _rdo.D22h = _este.D22h;
            _rdo.D2i2 = _este.D2i2;
            _rdo.D23d = _este.D23d;
            _rdo.D23h = _este.D23h;
            _rdo.D2i3 = _este.D2i3;
            _rdo.Instalacion = _este.Instalacion;
            _rdo.InstalacionEmp = _este.InstalacionEmp;
            _rdo.InstalacionCent = _este.InstalacionCent;
            _rdo.InstalacionGrup = _este.InstalacionGrup;
            return _rdo;
        }

        public EmpresasCP()
        {

        }
    }

}
