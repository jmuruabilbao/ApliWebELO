using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Configuration;

namespace NominaWeb
{
    public class ManagerNomina
    {
        #region Variables Globales
        public class CodigoYNombre
        {
            public int Id { get; set; }
            public string Dato { get; set; }
            public string UrlGestionSiEsResponsable { get; set; }
        }

        public class CodigoStrYNombre
        {
            public string IdStr { get; set; }
            public string Dato { get; set; }
            public string OtroDato { get; set; }
        }

        public class SemanasDelAno
        {
            public DateTime Desde { get; set; }
            public DateTime Hasta { get; set; }
            public int Numero { get; set; }
        }

        public class ResultadoGuardar
        {
            public string Error { get; set; } = "";
            public int NuevoId { get; set; } = -1;
            public object Tipo { get; set; }
            public string HorasDiaP { get; set; }
            public string HorasDiaD { get; set; }
            public string CadenciaEstimada { get; set; }
            public string CadenciaPedido { get; set; }
            public string CadenciaParte { get; set; }
            public string CadenciaResultado { get; set; }
            public string CosteTotal { get; set; }
            public string FacturacionTotal { get; set; }
            public string FacturacionRdo { get; set; }
            public string UnidadesTotales { get; set; }
            public string DefectivosTotales { get; set; }
            public string DefectivosMedia { get; set; }
            public ResultadoGuardar(object R)
            {
                Tipo = R;
            }
        }

        // Para valoraciones
        public const int VALORACION_PERSONAL = 1;
        public const int VALORACION_MANDO = 2;
        public const int VALORACION_RESPONSABLE = 3;
        public const int VALORACION_TRABAJADOR = 4;
        public const int VALORACION_COMPANERO = 5;
        public const int VALORACION_COMPANEROANONIMO = 6;

        // Para gestión (dibujar drops, ...)
        public const int TIPOUSUARIO_ADMIN = 1;
        public const int TIPOUSUARIO_PERSONAL = 2;
        public const int TIPOUSUARIO_NORMAL = 3;
        public const int TIPOUSUARIO_FABRICADO_RESPONSABLE = 4;

        // Para campo Origen en tabla c_documentos
        public const string DOCUMENTO_EMPRESA = "EMPR";
        public const string DOCUMENTO_GRUPO = "GRUP";
        public const string DOCUMENTO_RESPONSABLE = "RESP";
        public const string DOCUMENTO_CURSO = "CURS";
        public const string DOCUMENTO_PUESTO = "PUES";
        public const string DOCUMENTO_TRABAJADOR = "TRAB";
        public const string DOCUMENTO_TRABAJADORCURSO = "TRAC";
        public const string DOCUMENTO_PROYECTO = "PROY";
        public const string DOCUMENTO_VACANTE = "VACA";
        public const string DOCUMENTO_NOTIFICACIONES = "NOTI";
        public const string DOCUMENTO_INCIDENCIAS = "INCI";
        public const string DOCUMENTO_TABLON = "TABL";
        public const string DOCUMENTO_CORRECCION = "CORR";
        public const string DOCUMENTO_TITULO = "TITU";
        public const string DOCUMENTO_FABRICADO_PEDIDOCOMPRA = "FAPC";
        public const string DOCUMENTO_FABRICADO_ORDENFABRICA = "FAOF";
        public const string DOCUMENTO_FABRICADO_ARTICULO = "FAAR";
        public const string DOCUMENTO_FABRICADO_ALBARAN = "FAAL";
        public const string DOCUMENTO_FABRICADO_LOGO_CLIENTE = "FALC";

        // Para campo TipoNotificacion en tabla a_notificaciones
        public const string NOTIFICACION_DESDEAVISOS = "AVIS";

        // Para descripcion de Estados Civiles
        public const string LIT_ESTADO_CASADO = "Casado";
        public const string LIT_ESTADO_SOLTERO = "Soltero";
        public const string LIT_ESTADO_VIUDO = "Viudo";
        public const string LIT_ESTADO_SEPARADO = "Separado";
        public const string LIT_ESTADO_OTROS = "Otros";

        public const int ID_IDIOMA_CASTELLANO = 1;
        public const int ID_IDIOMA_INGLES = 2;
        public const int ID_IDIOMA_EUSKERA = 3;
        public const int ID_IDIOMA_CATALAN = 4;

        public const int DOCUMENTACION_TIPO_DIRECTORIO = 1;
        public const int DOCUMENTACION_TIPO_ARCHIVO = 2;

        public const int DOCUMENTACION_SEGURIDAD_ADMINISTRADOREMPRESA = 1;
        public const int DOCUMENTACION_SEGURIDAD_TODALAEMPRESA = 2;
        public const int DOCUMENTACION_SEGURIDAD_GRUPOS_EMPRESA = 3;

        public const string DOCUMENTACION_ESTADO_SUBIDO = "S";
        public const string DOCUMENTACION_ESTADO_MODIFICADO = "M";
        public const string DOCUMENTACION_ESTADO_BORRADO = "B";

        // Para Drop de tipo de evaluaciones plantillas
        public const string Tipo_Literal = "LIT";
        public const string Tipo_Conocimiento = "CON";
        public const string Tipo_Aptitud = "APT";
        public const string Tipo_Resto = "RES";
        public const string Tipo_Sumatorio = "SUM";
        public const string Tipo_Observaciones = "OBS";
        public const string Tipo_Formacion = "FOR";

        public static Traduccion _elM = new Traduccion();
        public static List<Localidades> maestrolocalidades;
        public static List<Calles> maestrocalles;
        public static List<Provincias> maestroprovincias;
        public static List<Incidencias> maestroincidencias;
        public static List<Paises> maestropaises;
        public static List<Grupos> maestrogrupos;
        public static List<ParametrosGenericos> maestroparamgen;
        public static List<Traduccion> maestrotraducciones;
        public static List<string> maestrodistintosanos;
        public static List<Menus> maestromenus;
        public static List<EmpresasAdmin> maestroempresasadmin;
        public static List<EmpresasCP> maestroempresaslupacp;
        public static List<EmpresasCP> maestroempresascp;
        public static string idioma_actual_plugin;

        // Propias de cada sesion
        public Logines login_datos;
        public static ManagerNomina MiManager;
        #endregion

        #region Constructores
        public ManagerNomina()
        {
        }

        public ManagerNomina(int IdInstalacion, string Conexion)
        {
        }
        #endregion

        #region Operaciones con Horas

        // Viene con un datetime y devuelve los minutos
        public int Tiempo_MinutosEnTime(DateTime ee)
        {
            int _rdo = (ee.Hour * 60 + ee.Minute);
            return _rdo;
        }

        // Viene con un decimal y devuekve el mismo pero redondeado a cuartos
        public decimal Decimal_DecimalACuartos(decimal numerod)
        {
            string _rdoS = "";

            string a = numerod.ToString("N02");
            string[] aa = new string[2];
            aa = a.Split(',');
            string fraction = "." + aa[1];
            int _fraction = Convert.ToInt32(aa[1]);

            if (_fraction >= 0 && _fraction < 25)
            {
                _fraction = 0;
            }
            else
            {
                if (_fraction >= 25 && _fraction < 50)
                {
                    _fraction = 25;
                }
                else
                {
                    if (_fraction >= 50 && _fraction < 75)
                    {
                        _fraction = 50;
                    }
                    else
                    {
                        _fraction = 75;
                    }
                }
            }

            _rdoS = aa[0] + "," + _fraction;

            return Convert.ToDecimal(_rdoS.Replace(",", "."), CultureInfo.InvariantCulture);
        }

        // Viene con un decimal y devuekve el mismo pero redondeado a medias horas
        public decimal Decimal_DecimalAMedias(decimal numerod)
        {
            string _rdoS = "";

            string a = numerod.ToString("N02");
            string[] aa = new string[2];
            aa = a.Split(',');
            string fraction = "." + aa[1];
            int _fraction = Convert.ToInt32(aa[1]);

            if (_fraction >= 0 && _fraction < 30)
            {
                _fraction = 0;
            }
            else
            {
                _fraction = 30;
            }

            _rdoS = aa[0] + "," + _fraction;

            return Convert.ToDecimal(_rdoS.Replace(",", "."), CultureInfo.InvariantCulture);
        }

        // Viene con dos datetime y devuelve la diferencia en minutos
        public int Tiempo_MinutosEntreDosTimes(DateTime ee, DateTime ss)
        {
            int _rdo = 0;

            if (ss == DateTime.MinValue)
            {
                _rdo = (ee.Hour * 60 + ee.Minute) * -1;
            }
            else
            {
                if (ss.TimeOfDay.Ticks >= ee.TimeOfDay.Ticks)
                {
                    _rdo = (ss.Hour * 60 + ss.Minute) - (ee.Hour * 60 + ee.Minute);
                }
                else
                {
                    _rdo = (ss.Hour * 60 + ss.Minute) - ((ee.Hour * 60 + ee.Minute) - 1440);
                }
            }
            return _rdo;
        }

        // Viene con dos datetime (del mismo dia -tiempo comida-) y devuelve la diferencia en minutos. 
        public int Tiempo_MinutosEntreDosTimesComida(DateTime ee, DateTime ss)
        {
            int _rdo = 0;

            if (ss == DateTime.MinValue)
            {
                _rdo = (ee.Hour * 60 + ee.Minute) * -1;
            }
            else
            {
                if (ss.TimeOfDay.Ticks > ee.TimeOfDay.Ticks)
                {
                    _rdo = ((ss.Hour * 60 + ss.Minute) - (ee.Hour * 60 + ee.Minute));
                }
                else
                {
                    _rdo = (ee.Hour * 60 + ee.Minute) - (ss.Hour * 60 + ss.Minute);
                }
            }
            return _rdo;
        }

        // Viene en un decimal unos minutos (viene como 490)
        // Devuelve esos minutos en formato decimal (devuelve 8,10)
        public decimal Convertir_MinutosIntAFormatoDecimal(Decimal ValorIn)
        {


            decimal _valordecimal = 0;
            //string _fichero = @"C:\inetpub\wwwroot\controlpresencia\test.TXT";
            //TextWriter sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("-----------------------------------------");
            //sw.Close();

            //try
            //{
            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("1. " + ValorIn);
            //sw.Close();

            if (ValorIn == 0)
            {
                return 0;
            }


            decimal _horasdiferencia = Math.Abs(ValorIn) / 60;

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("2. " + _horasdiferencia);
            //sw.Close();

            int _minutosdif = (int)Math.Abs(ValorIn) % 60;

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("3. " + _minutosdif);
            //sw.Close();

            string[] Args = _horasdiferencia.ToString().Replace('.', ',').Split(new Char[] { ',' });

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("4. nada");
            //sw.Close();

            int part1 = Convert.ToInt32(Args[0]);

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("5. " + part1);
            //sw.Close();

            //if (part1 == 0)
            //{
            //    string[] Args2 = ValorIn.ToString().Split(new Char[] { ',' });
            //    _horasdiferencia = part1;
            //    double _ii = Args2.LongLength;
            //    if (_ii == 1)
            //    {
            //        _minutosdif = Convert.ToInt32(Args2[0]);
            //    }
            //    else
            //    {
            //        _minutosdif = Convert.ToInt32(Args2[1]);
            //    }
            //    if (_minutosdif < 0) { _minutosdif = _minutosdif * -1; }
            //}

            string _strdiferencia = part1 + "," + _minutosdif.ToString("00");

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("6. " + _strdiferencia);
            //sw.Close();

            if (ValorIn < 0) { _strdiferencia = "-" + _strdiferencia; }
            _valordecimal = Convert.ToDecimal(_strdiferencia.Replace(",", "."), CultureInfo.InvariantCulture);

            //sw = new StreamWriter(_fichero, true);
            //sw.WriteLine("7. " + _valordecimal);
            //sw.Close();
            //}
            //catch (Exception ex)
            //{

            //    sw.WriteLine(ex);
            //    sw.Close();
            //}
            return _valordecimal;
        }


        //// Viene en un decimal unos minutos (viene como 490)
        //// Devuelve esos minutos en formato decimal (devuelve 8,10)
        //public decimal Convertir_MinutosIntAFormatoDecimal(Decimal ValorIn)
        //{
        //    if (ValorIn == 0)
        //    {
        //        return 0;
        //    }

        //    // Obtener el valor pasado ya a decimal
        //    decimal _horasdiferencia = Math.Abs(ValorIn) / 60;
        //    string _hd0 = String.Format("{0:0.00}", _horasdiferencia);

        //    // Coger solo la parte de las horas
        //    string _hd = _hd0.Substring(0, _hd0.LastIndexOf(","));

        //    // Coger solo la parte de los minutos
        //    string _md = Convert.ToString(_hd0);
        //    int _num = _md.Substring(0, _md.LastIndexOf(",")).Length;
        //    string _nume = _md.Substring(_num + 1, _md.Length - _num -1);

        //    // Devolver horas y minutos a decimal
        //    _nume = _hd + "," + _nume;
        //    decimal _valordecimal = Convert.ToDecimal(_nume);
        //    return _valordecimal;


        //    //string[] Args = _horasdiferencia.ToString().Split(new Char[] { ',' });

        //    //int part1 = Convert.ToInt32(Args[0]);
        //    ////if (part1 == 0)
        //    ////{
        //    ////    string[] Args2 = ValorIn.ToString().Split(new Char[] { ',' });
        //    ////    _horasdiferencia = part1;
        //    ////    double _ii = Args2.LongLength;
        //    ////    if (_ii == 1)
        //    ////    {
        //    ////        _minutosdif = Convert.ToInt32(Args2[0]);
        //    ////    }
        //    ////    else
        //    ////    {
        //    ////        _minutosdif = Convert.ToInt32(Args2[1]);
        //    ////    }
        //    ////    if (_minutosdif < 0) { _minutosdif = _minutosdif * -1; }
        //    ////}

        //    //string _strdiferencia = part1 + "," + _minutosdif.ToString("00");
        //    ////string _strdiferencia = part1 + "," + Args[1].Substring(0, 2); // Convert.ToInt32(Math.Round(Convert.ToDecimal(Args[1]), 2)).ToString("00");
        //    //if (ValorIn < 0) { _strdiferencia = "-" + _strdiferencia; }
        //    // _valordecimal = Convert.ToDecimal(_strdiferencia);

        //    //_valordecimal = Convert.ToDecimal(_nume);

        //    //return _valordecimal;
        //}

        // Viene en un decimal unos minutos (viene como 8,10)
        // Devuelve esos minutos en un int (devuelve 490)
        public int Convertir_MinutosDecAFormatoInt(Decimal ValorIn)
        {
            if (ValorIn == 0) { return 0; }

            int _rdo = 0; int part1 = 0; int part2 = 0; string[] Args = new string[2];

            if (ValorIn.ToString("N2").Contains("."))
            {
                Args = ValorIn.ToString("######.00").Replace('.', ',').Split(new Char[] { ',' });
            }
            else
            {
                Args = ValorIn.ToString("N2").Replace('.', ',').Split(new Char[] { ',' });
            }
            double _ii = Args.LongLength;
            if (_ii == 1)
            {
                part1 = Convert.ToInt32(Convert.ToString(Args[0]).Replace(".", ""));
                part2 = 0;
            }
            else
            {
                part1 = Convert.ToInt32(Convert.ToString(Args[0]).Replace(".", ""));
                part2 = Convert.ToInt32(Args[1]);
            }
            if (part1 >= 0)
            {
                _rdo = (part1 * 60) + part2;
            }
            else
            {
                _rdo = (part1 * 60) + (part2 * -1);
            }
            if (ValorIn < 0 && _rdo > 0) { _rdo = _rdo * -1; }

            return _rdo;
        }

        // Viene en un decimal unos minutos (viene como 22)
        // Decuelve esos minutos en un decimal pasado a sexagesimal (devuelve 0,36)
        public decimal Convertir_ASexagesimal(decimal ValorIn)
        {
            decimal _rdo = 0; int part1 = 0; string part2 = "";
            decimal _horas = Math.Abs(ValorIn) / 60;

            string[] Args = _horas.ToString().Replace('.', ',').Split(new Char[] { ',' });
            double _ii = Args.LongLength;
            if (_ii == 1)
            {
                part1 = Convert.ToInt32(Args[0]);
                part2 = "0";
            }
            else
            {
                part1 = Convert.ToInt32(Args[0]);
                part2 = Convert.ToString(Args[1]);
            }
            _rdo = Convert.ToDecimal((part1 + "," + part2).Replace(",", "."), CultureInfo.InvariantCulture);
            if (ValorIn < 0) { _rdo = _rdo * -1; }

            return Math.Round(_rdo, 2);
        }

        // Viene con Minutos (490)
        // Devuelve un array de 2 elementos: hora y minutos (Args[0]=8 Args[1]=10)
        public string[] Tiempo_DecimalToArray(Decimal ValorASeparar)
        {
            decimal _h = Math.Abs(ValorASeparar) / 60;
            decimal _m = Math.Abs(ValorASeparar) % 60;
            string _h1 = _h.ToString();
            string[] s1 = _h1.Replace('.', ',').Split(new char[] { ',' });
            string first = s1[0];

            string[] _args2 = new string[] { first.ToString(), _m.ToString() };

            return _args2;
        }

        // Viene desde la correccion, con los 12 marcajes, otras y mas tiempo
        // Devuelve un decimal con el totalde la presencia
        public decimal PresenciaCorreccion(DateTime e1, DateTime s1, DateTime e2, DateTime s2,
                                           DateTime e3, DateTime s3, DateTime e4, DateTime s4,
                                           DateTime e5, DateTime s5, DateTime e6, DateTime s6,
                                           decimal otras, Decimal mastiempo)
        {
            decimal rdo = 0;
            int _sumatiempo = 0;

            _sumatiempo = _sumatiempo + this.Convertir_MinutosDecAFormatoInt(otras);
            _sumatiempo = _sumatiempo + Convertir_MinutosDecAFormatoInt(mastiempo);
            _sumatiempo = _sumatiempo + this.Tiempo_MinutosEntreDosTimes(e1, s1) +
                                        this.Tiempo_MinutosEntreDosTimes(e2, s2) +
                                        this.Tiempo_MinutosEntreDosTimes(e3, s3) +
                                        this.Tiempo_MinutosEntreDosTimes(e4, s4) +
                                        this.Tiempo_MinutosEntreDosTimes(e5, s5) +
                                        this.Tiempo_MinutosEntreDosTimes(e6, s6);
            rdo = this.Convertir_MinutosIntAFormatoDecimal(_sumatiempo);
            return rdo;
        }

        // Solo se llama desde ListadoMarcajes
        // Detectamos el inicio y fin de jornada con el primer y el ultimo marcaje
        public DateTime[] LocalizarInicioFinJornada(DateTime e1, DateTime s1, DateTime e2, DateTime s2,
                                                    DateTime e3, DateTime s3, DateTime e4, DateTime s4,
                                                    DateTime e5, DateTime s5, DateTime e6, DateTime s6)
        {
            DateTime _iniciojornada = DateTime.MinValue;
            DateTime _finjornada = DateTime.MinValue;

            _iniciojornada = e1;
            if (s6 != DateTime.MinValue) { _finjornada = s6; }
            else
            {
                if (e6 != DateTime.MinValue) { _finjornada = e6; }
                else
                {
                    if (s5 != DateTime.MinValue) { _finjornada = s5; }
                    else
                    {
                        if (e5 != DateTime.MinValue) { _finjornada = e5; }
                        else
                        {
                            if (s4 != DateTime.MinValue) { _finjornada = s4; }
                            else
                            {
                                if (e4 != DateTime.MinValue) { _finjornada = e4; }
                                else
                                {
                                    if (s3 != DateTime.MinValue) { _finjornada = s3; }
                                    else
                                    {
                                        if (e3 != DateTime.MinValue) { _finjornada = e3; }
                                        else
                                        {
                                            if (s2 != DateTime.MinValue) { _finjornada = s2; }
                                            else
                                            {
                                                if (e2 != DateTime.MinValue) { _finjornada = e2; }
                                                else
                                                {
                                                    if (s1 != DateTime.MinValue) { _finjornada = s1; }
                                                    else
                                                    {
                                                        if (e1 != DateTime.MinValue) { _finjornada = e1; }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            DateTime[] _args2 = new DateTime[] { _iniciojornada, _finjornada };
            return _args2;
        }

        //public string CambiarWebConfig(string este)
        //{
        //    string _id = "";  string _conecta = @"Server=JAVIER-PC\SQL2022;Database=xxxx;User ID=SLI;Password=SLI;Trusted_Connection=False"; string _usua = ""; string _pass = "";
        //    switch (este.ToUpper())
        //    {
        //        case "ZAHOR": { _id = "108"; _conecta = _conecta.Replace("xxxx","SligaZahor"); break; }
        //        case "ZFP": { _id = "136"; _conecta = _conecta.Replace("xxxx", "SligaZFPamplona"); break; }
        //    }

        //    if (_conecta.Contains("xxxx"))
        //    {
        //        return null;
        //    }

        //    string Comando = "select top 1 LTRIM(RTRIM(a_logines.login)) login, a_logines.contrasena from a_logines where a_logines.instalacion_id = '" + _id + "' and perfilaccesos_id = 4 and login <> 'berba' and login <> 'aige'";
        //    using (SqlConnection connection = new SqlConnection(_conecta))
        //    {
        //        connection.Open();
        //        SqlCommand select = new SqlCommand(Comando, connection);
        //        SqlDataReader reader = select.ExecuteReader();
        //        if (reader.HasRows)
        //        {
        //            while (reader.Read())
        //            {
        //                _usua = Convert.ToString(reader["login"]);
        //                _pass = Convert.ToString(reader["contrasena"]);
        //                _pass = new NominaWeb.ManagerNomina().CryptoAige("D", _pass);
        //            }

        //            reader.Close();
        //        }
        //        connection.Close();
        //    }

        //    string configPath = @"C:\\Desarrollo\\ApliWeb\\NominaWeb\\Web\\web.config";
        //    if (!File.Exists(configPath))
        //    {
        //        return "El archivo web.config no existe en la ruta especificada.";
        //    }

        //    try
        //    {
        //        XmlDocument configDoc = new XmlDocument();
        //        configDoc.Load(configPath);

        //        XmlNode appSettingsNode = configDoc.SelectSingleNode("/configuration/appSettings");

        //        if (appSettingsNode == null)
        //        {
        //            return "No se encontró la sección <appSettings> en el archivo web.config.";
        //        }

        //        UpdateAppSetting(appSettingsNode, "InstId", _id);
        //        UpdateAppSetting(appSettingsNode, "ConnectionAutoCompleter", new NominaWeb.ManagerNomina().CryptoAige("E", _conecta));
        //        //ConfigurationManager.RefreshSection("appSettings");

        //        configDoc.Save(configPath);
        //        ConfigurationManager.RefreshSection("appSettings");
        //        string _actualizado = ConfigurationManager.AppSettings["ConnectionAutoCompleter"];

        //        //Console.WriteLine("El archivo web.config se ha actualizado correctamente.");
        //    }
        //    catch (Exception ex)
        //    {
        //        //Console.WriteLine("Ocurrió un error al actualizar el archivo web.config: " + ex.Message);
        //    }

        //    return _usua +"|"+ _pass ;
        //}

        //private static void UpdateAppSetting(XmlNode appSettingsNode, string key, string newValue)
        //{
        //    foreach (XmlNode node in appSettingsNode.ChildNodes)
        //    {
        //        if (node.Name == "add" && node.Attributes["key"]?.Value == key)
        //        {
        //            node.Attributes["value"].Value = newValue;
        //            Console.WriteLine($"Clave '{key}' actualizada a '{newValue}'.");
        //            return;
        //        }
        //    }

        //    Console.WriteLine($"Clave '{key}' no encontrada en la sección <appSettings>.");
        //}

        public string[] CalculadoraHoras(string acumulado, string tiempo)
        {
            decimal _rdodec = 0; decimal _rdosex = 0;
            decimal _acu = 0; decimal _tie = 0; int _acuint = 0; int _tieint = 0;

            if (string.IsNullOrEmpty(acumulado)) { acumulado = "0"; }

            _acu = Math.Round(Convert.ToDecimal(acumulado.Replace(",", "."), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
            _tie = Math.Round(Convert.ToDecimal(tiempo.Replace(",", "."), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
            if (_tie == 0) { _acu = 0; }

            _acuint = this.Convertir_MinutosDecAFormatoInt(_acu);
            _tieint = this.Convertir_MinutosDecAFormatoInt(_tie);

            _acuint = _acuint + _tieint;

            _rdodec = this.Convertir_MinutosIntAFormatoDecimal(_acuint);
            _rdosex = this.Convertir_ASexagesimal(this.Convertir_MinutosDecAFormatoInt(_rdodec));

            string[] _rdo = new string[] { Convert.ToString(_rdodec), Convert.ToString(_rdosex) };
            return _rdo;
        }

        #endregion

        public int ComprobarSignos(string Nombre1, string Nombre2)
        {
            int repetido = 0;
            string consignos = "áàäéèëíìïóòöúùuñÁÀÄÉÈËÍÌÏÓÒÖÚÙÜÑçÇ";
            string sinsignos = "aaaeeeiiiooouuunAAAEEEIIIOOOUUUNcC";

            for (int v = 0; v < sinsignos.Length; v++)
            {
                string i = consignos.Substring(v, 1);
                string j = sinsignos.Substring(v, 1);
                Nombre1 = Nombre1.Replace(i, j);
                Nombre2 = Nombre2.Replace(i, j);
            }

            Nombre1 = Nombre1.ToUpper();
            Nombre2 = Nombre2.ToUpper();

            if (Nombre1.ToUpper() == Nombre2.ToUpper())
            {
                repetido = 1; // Se repite
            }

            return repetido;
        }

        public bool IsNumeric(string input)
        {
            // Regular expression to match numbers or decimal numbers
            Regex regex = new Regex(@"^[0-9]+(\.[0-9]+)?$");

            return regex.IsMatch(input);
        }

        public string EliminarDecimales(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                return "0";
            }
            // Si el número contiene ",00", elimina los decimales
            if (numero.EndsWith(",00"))
            {
                // Elimina los dos últimos caracteres (",00")
                numero = numero.Substring(0, numero.Length - 3);
            }
            return numero;
        }

        public string SinAcentos(string Texto)
        {
            byte[] bytes = System.Text.Encoding.GetEncoding("ISO-8859-8").GetBytes(Texto);
            string cleanText = System.Text.Encoding.UTF8.GetString(bytes);
            return cleanText;
        }


        public string relacionID(string Opcion)
        {
            string _nombre = "";
            switch (Opcion)
            {
                case "141": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkD7DImC7SvqlNZwY/YC1AZiqxQgLpQ2kgNSeee8+uSmdjinHlwwcie20omjdn3212BCFnvKr46cayY0bjlPaHk6uDRhVvXaxRw="; break; } // SligaRMAlicante
                case "140": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkCV1VsHLgmzMOkOeR6NFEPo8mefGuTBUIN1saAJYVb4LSeBrIreHsFlo92+iXSVrdc8vn6/S9JVlrD+dIp8mkaw"; break; } // SligaAmpo        
                case "139": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDOi3bnUeDBR4F/6NrYtkaie8g4gd1OCY4YG+EP2OPEMPVriZP4P+n2RmsojO7P7EEw+x721spNfeqAbrZAZnGu"; break; } // SligaBexen       
                case "138": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkAB/a00Sjku5ImTtASLvaax49baNEHf6vxpDN/lENdJL5DOY+V6S0SPtsAWWZq74UW82iqqQ4nseWOBqGZIGIs2013CBJKLnZE="; break; } // SligaMendaro     
                case "137": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBuXMob/N3s0VfGPLlLLGuffVUUIw7bQK59v1Y42kfMqroGZzrkZIJ3UJQr9WZxsT1CvLwW9SxiEM5N6nNbVjXdv7w96zS5dAs="; break; } // SligaIrizarEM    
                case "136": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBlmGmiVl7VjVoCQWRaqPhEHMSU2iojH6FSeee8+uSmdjinHlwwcie20omjdn3212BCFnvKr46cayY0bjlPaHk6uDRhVvXaxRw="; break; } // SligaZFPamplona  
                case "135": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDjOnt013OMSTN7cQkYEQXAGUoYWLZ8oIfS3n5xEjv+KPOPSWd7iATWBTYABWkk0Llgy1e/G/z4KLXJqGhD7/uxsKBePo/pd8M="; break; } // SligaTxorierri   
                case "134": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkCV1VsHLgmzMBMt+4D/UmmofVUUIw7bQK59v1Y42kfMqroGZzrkZIJ3UJQr9WZxsT1CvLwW9SxiEM5N6nNbVjXdv7w96zS5dAs="; break; } // SligaAmenabar    
                case "133": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDWEi49oxnaE91B4VTLtcw2J31M/JiuVuICYYbdM6rz6X3pn8Mu1UCwWacrIo78+WcxBqtdzah0Ef4JMMN7P9Tm"; break; } // SligaIrizar      
                case "132": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDOi3bnUeDBR/+5aEQ/OEk8J31M/JiuVuICYYbdM6rz6X3pn8Mu1UCwWacrIo78+WcxBqtdzah0Ef4JMMN7P9Tm"; break; } // SligaBetico      
                case "131": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBkfysoBKxZq/j11H3G8Inse8g4gd1OCY4YG+EP2OPEMPVriZP4P+n2RmsojO7P7EEw+x721spNfeqAbrZAZnGu    "; break; } // SligaGrass       
                case "124": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBQaBmuHpPaLRzgQwzShaY9fVUUIw7bQK59v1Y42kfMqroGZzrkZIJ3UJQr9WZxsT1CvLwW9SxiEM5N6nNbVjXdv7w96zS5dAs="; break; } // SligaElgoibar    
                case "123": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDjOnt013OMSU4FIjgJZfYnoGK+ydF/pO7a2NBlx+fnnHzQNRjX9fZk3f1l7fMiVKQ3PQjU2oH/af8FQOFnaaCb"; break; } // SligaTIGroup     
                case "119": { _nombre = "X9dUMT8Djo0SCOCNQI6Bd4u7hVxmXANt+pN3WAtJUkCV1VsHLgmzMGwVwmaYw17t+UYvm+qz+RVSeee8+uSmdjinHlwwcie20omjdn3212BCFnvKr46cayY0bjlPaHk6uDRhVvXaxRw="; break; } // SligaAytoBermeo  
                case "115": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkCV1VsHLgmzMA84CgSPl9Dke8g4gd1OCY4YG+EP2OPEMPVriZP4P+n2RmsojO7P7EEw+x721spNfeqAbrZAZnGu"; break; } // SligaAtusa
                case "114": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDOi3bnUeDBR/Zu7xGVzbgDGUoYWLZ8oIfS3n5xEjv+KPOPSWd7iATWBTYABWkk0Llgy1e/G/z4KLXJqGhD7/uxsKBePo/pd8M="; break; } // SligaBHermanos   
                case "112": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkAB/a00Sjku5J/GJI0cLbAhe8g4gd1OCY4YG+EP2OPEMPVriZP4P+n2RmsojO7P7EEw+x721spNfeqAbrZAZnGu"; break; } // SligaMaier       
                case "111": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBlmGmiVl7VjWHKsWseIMEi49baNEHf6vxpDN/lENdJL5DOY+V6S0SPtsAWWZq74UW82iqqQ4nseWOBqGZIGIs2013CBJKLnZE="; break; } // SligaZFSachs     
                case "110": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBQaBmuHpPaLexRGuHhpFc/8mefGuTBUIN1saAJYVb4LSeBrIreHsFlo92+iXSVrdc8vn6/S9JVlrD+dIp8mkaw"; break; } // SligaEkin        
                case "109": { _nombre = "X9dUMT8Djo0SCOCNQI6Bd4u7hVxmXANt+pN3WAtJUkDWEi49oxnaE+0OclD5Antiie8Vn/6ypRxSeee8+uSmdjinHlwwcie20omjdn3212BCFnvKr46cayY0bjlPaHk6uDRhVvXaxRw="; break; } // SligaIngenieros  
                case "108": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkBlmGmiVl7VjV9gTv+eDc5Ne8g4gd1OCY4YG+EP2OPEMPVriZP4P+n2RmsojO7P7EEw+x721spNfeqAbrZAZnGu"; break; } // SligaZahor       
                case "105": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDbxdKCDMhDqj5FoAyBQfQWe5c6Y8IZApJSeee8+uSmdjinHlwwcie20omjdn3212BCFnvKr46cayY0bjlPaHk6uDRhVvXaxRw="; break; } // SligaPanelFisaMex
                case "105m": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkDbxdKCDMhDqj5FoAyBQfQW6t+WQ4GBXYfyZ58a5MFQg3WxoAlhVvgtJ4Gsit4ewWWj3b6JdJWt1zy+fr9L0lWWsP50inyaRrA="; break; } // SligaPanelFisaN  
                case "116": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkAso/loZlV6D6lczeLQHPVmfVUUIw7bQK59v1Y42kfMqroGZzrkZIJ3UJQr9WZxsT1CvLwW9SxiEM5N6nNbVjXdv7w96zS5dAs="; break; } // SligaDemo
                case "105r": { _nombre = "X9dUMT8Djo0SCOCNQI6BdyXILkL/Wxo9+pN3WAtJUkD7DImC7SvqlIna4JZPpBZlfVUUIw7bQK59v1Y42kfMqroGZzrkZIJ3UJQr9WZxsT1CvLwW9SxiEM5N6nNbVjXdv7w96zS5dAs="; break; } // SligaRegistro
            }
            return _nombre;
        }

        #region Operaciones con Fechas
        public string NombreMes(ManagerNomina _mn, int numeromes)
        {
            string _nombre = "";
            switch (numeromes)
            {
                case 01: { _nombre = _elM.Traduce(_mn, "Enero"); break; }
                case 02: { _nombre = _elM.Traduce(_mn, "Febrero"); break; }
                case 03: { _nombre = _elM.Traduce(_mn, "Marzo"); break; }
                case 04: { _nombre = _elM.Traduce(_mn, "Abril"); break; }
                case 05: { _nombre = _elM.Traduce(_mn, "Mayo"); break; }
                case 06: { _nombre = _elM.Traduce(_mn, "Junio"); break; }
                case 07: { _nombre = _elM.Traduce(_mn, "Julio"); break; }
                case 08: { _nombre = _elM.Traduce(_mn, "Agosto"); break; }
                case 09: { _nombre = _elM.Traduce(_mn, "Septiembre"); break; }
                case 10: { _nombre = _elM.Traduce(_mn, "Octubre"); break; }
                case 11: { _nombre = _elM.Traduce(_mn, "Noviembre"); break; }
                case 12: { _nombre = _elM.Traduce(_mn, "Diciembre"); break; }
            }
            return _nombre;
        }
        public string NombreMesCorto(ManagerNomina _mn, int numeromes)
        {
            string _nombre = "";
            switch (numeromes)
            {
                case 01: { _nombre = _elM.Traduce(_mn, "Ene"); break; }
                case 02: { _nombre = _elM.Traduce(_mn, "Feb"); break; }
                case 03: { _nombre = _elM.Traduce(_mn, "Mar"); break; }
                case 04: { _nombre = _elM.Traduce(_mn, "Abr"); break; }
                case 05: { _nombre = _elM.Traduce(_mn, "May"); break; }
                case 06: { _nombre = _elM.Traduce(_mn, "Jun"); break; }
                case 07: { _nombre = _elM.Traduce(_mn, "Jul"); break; }
                case 08: { _nombre = _elM.Traduce(_mn, "Ago"); break; }
                case 09: { _nombre = _elM.Traduce(_mn, "Sep"); break; }
                case 10: { _nombre = _elM.Traduce(_mn, "Oct"); break; }
                case 11: { _nombre = _elM.Traduce(_mn, "Nov"); break; }
                case 12: { _nombre = _elM.Traduce(_mn, "Dic"); break; }
            }
            return _nombre;
        }
        public string NombreDiaCorto(ManagerNomina _mn, int diasemana)
        {
            string _nombre = "";
            switch (diasemana)
            {
                case 01: { _nombre = _elM.Traduce(_mn, "Lun"); break; }
                case 02: { _nombre = _elM.Traduce(_mn, "Mar"); break; }
                case 03: { _nombre = _elM.Traduce(_mn, "Mié"); break; }
                case 04: { _nombre = _elM.Traduce(_mn, "Jue"); break; }
                case 05: { _nombre = _elM.Traduce(_mn, "Vie"); break; }
                case 06: { _nombre = _elM.Traduce(_mn, "Sáb"); break; }
                case 00: { _nombre = _elM.Traduce(_mn, "Dom"); break; }
            }
            return _nombre;
        }
        public string NombreDiaSuperCorto(ManagerNomina _mn, int diasemana)
        {
            string _nombre = "";
            switch (diasemana)
            {
                case 01: { _nombre = _elM.Traduce(_mn, "L"); break; }
                case 02: { _nombre = _elM.Traduce(_mn, "M"); break; }
                case 03: { _nombre = _elM.Traduce(_mn, "X"); break; }
                case 04: { _nombre = _elM.Traduce(_mn, "J"); break; }
                case 05: { _nombre = _elM.Traduce(_mn, "V"); break; }
                case 06: { _nombre = _elM.Traduce(_mn, "S"); break; }
                case 00: { _nombre = _elM.Traduce(_mn, "D"); break; }
            }
            return _nombre;
        }
        // This presumes that weeks start with Monday.
        // Week 1 is the 1st week of the year with a Thursday in it.
        public int GetIso8601WeekOfYear(DateTime time)
        {
            // Seriously cheat.  If its Monday, Tuesday or Wednesday, then it'll 
            // be the same week# as whatever Thursday, Friday or Saturday are,
            // and we always get those right
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }

            // Return the week of our adjusted day
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        // Primer Dia de la semana 
        public DateTime FirstDateOfWeek(int year, int weekOfYear)
        {
            System.Globalization.CultureInfo ci = CultureInfo.CurrentCulture;
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }

        public string MontaFechas(ManagerNomina _mn, string TipoMes, int Ano, int DesdeMes, int HastaMes, string DesdeLisHcoIncidencias)
        {

            return "|";
        }

        public List<SemanasDelAno> Semanas_Ano_DesdeHastayNumero(int ano)

        {
            List<SemanasDelAno> _rdo = new List<SemanasDelAno>();
            DateTime diainiciomes = new DateTime(ano, 1, 1, 0, 0, 0);
            DateTime diafinmes = new DateTime(ano, 12, 31, 0, 0, 0);
            DateTime desdesemana = new DateTime();
            DateTime hastasemana = new DateTime();

            while (diainiciomes <= diafinmes)
            {
                switch (Convert.ToInt32(diainiciomes.DayOfWeek))
                {
                    case 01: { desdesemana = diainiciomes; hastasemana = diainiciomes.AddDays(6); break; }
                    case 02: { desdesemana = diainiciomes.AddDays(-1); hastasemana = diainiciomes.AddDays(5); break; }
                    case 03: { desdesemana = diainiciomes.AddDays(-2); hastasemana = diainiciomes.AddDays(4); break; }
                    case 04: { desdesemana = diainiciomes.AddDays(-3); hastasemana = diainiciomes.AddDays(3); break; }
                    case 05: { desdesemana = diainiciomes.AddDays(-4); hastasemana = diainiciomes.AddDays(2); break; }
                    case 06: { desdesemana = diainiciomes.AddDays(-5); hastasemana = diainiciomes.AddDays(1); break; }
                    case 00: { desdesemana = diainiciomes.AddDays(-6); hastasemana = diainiciomes.AddDays(0); break; }
                }
                diainiciomes = hastasemana.AddDays(1);

                SemanasDelAno _cada = new SemanasDelAno();
                _cada.Desde = desdesemana;
                _cada.Hasta = hastasemana;

                if (_cada.Desde.Year == ano)
                {
                    _cada.Numero = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(_cada.Desde, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                }
                else
                {
                    _cada.Numero = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(_cada.Hasta, CalendarWeekRule.FirstFullWeek, DayOfWeek.Sunday);
                }
                _rdo.Add(_cada);
            }
            return _rdo;
        }

        #endregion

        #region lupa trabajadores

        public List<TrabajadoresCP> LupaTrabajadoresDH(ManagerNomina _mn, int AltaOMod, int Desde, int Hasta, string DesdeHasta, int CodEmpresa)
        {
            TrabajadoresCP _este = new TrabajadoresCP();
            List<TrabajadoresCP> _milista;
            string condicion = "";

            if (DesdeHasta == "Desde")
            {
                if (Hasta != -1)
                {
                    condicion = (" and c_trabajadores.codigo <= " + Hasta);
                }
            }
            else
            {
                if (Desde != -1)
                {
                    condicion = ("and c_trabajadores.codigo >= " + Desde);
                }
            }

            // Si es responsable ///////
            string _condicionresponsble = "";
            if (_mn.login_datos.TIENEPERSONASASUCARGO == "S" || _mn.login_datos.TIENEPERSONASASUCARGO_SOLOCONSULTA == "S")
            {
                _condicionresponsble = " and c_trabajadores.id in (" + _mn.login_datos.Trab_id + ",";
                List<TrabajadoresAdmin> _listaTrabAdmin = new List<TrabajadoresAdmin>();
                foreach (TrabDiv1Nombre _esteo in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(
                                                                         _mn,
                                                                         "S",
                                                                         "S",
                                                                         "N",
                                                                         _mn.login_datos.Trab_id, "N"))
                {
                    _condicionresponsble += _esteo.TrabId + ",";
                }
                _condicionresponsble = _condicionresponsble + ") ";
                _condicionresponsble = _condicionresponsble.Replace(",)", ")");
                condicion = _condicionresponsble;
            }

            _milista = _este.Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, " and p_trabajadores.empr_id = " + CodEmpresa + " " + condicion + " ");

            return _milista;

        }
        //public List<TrabajadoresCP> LupaTrabajadoresDH(int AltaOMod, int Desde, int Hasta, string DesdeHasta)
        //{
        //    TrabajadoresCP _este = new TrabajadoresCP();
        //    List<TrabajadoresCP> _milista;
        //    _milista = _este.Get_ListaTrabajadores(" and p_trabajadores.empr_id = " + _mn.login_datos.empresa_actual+" ");

        //    if (DesdeHasta == "Desde"){
        //        if (Hasta != -1)
        //    {
        //            _milista = _este.Get_ListaTrabajadores(" and c_trabajadores.codigo <= " + Hasta);
        //        }
        //    }
        //    else{
        //        if (Desde != -1){
        //            _milista = _este.Get_ListaTrabajadores("and c_trabajadores.codigo >= " + Desde);
        //        }
        //    }

        //        return _milista;

        //    }
        public List<TrabajadoresCP> LupaTrabajadores(ManagerNomina _mn, int AltaOMod)
        {
            TrabajadoresCP _este = new TrabajadoresCP();
            int _idempresa_abuscar = _mn.login_datos.empresa_actual;
            if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
            {
                _idempresa_abuscar = _mn.login_datos.DatosLogin.Empresa;
            }

            List<TrabajadoresCP> _milista = _este.Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, " and c_trabajadores.empresa_id = " + _idempresa_abuscar);

            if (AltaOMod == -1) // Alta
            {
                if (_mn.login_datos.instalacion_datos.TieneCP == "N" && _mn.login_datos.instalacion_datos.TieneRH == "S")
                {
                    return _milista.FindAll(x => x.TratPortal == "S");
                }
                return _milista.FindAll(x => x.Trat == 0 || x.Trat == 9);
            }
            else  // Modificacion
            {
                return _milista;
            }
        }

        public List<TrabajadoresCP> LupaTrabajadoresEmp(ManagerNomina _mn, int EmpresaId)
        {
            if (EmpresaId > -1)
            {
                return new TrabajadoresCP().Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, " and p_trabajadores.empr_id = '" + EmpresaId + "' ");
            }
            else
            {
                int _idempresa_abuscar = _mn.login_datos.empresa_actual;
                if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
                {
                    _idempresa_abuscar = _mn.login_datos.DatosLogin.Empresa;
                }
                return new TrabajadoresCP().Get_ListaTrabajadoresSinTenerEnCuentaElPuesto(_mn, " and p_trabajadores.empr_id = " + _idempresa_abuscar);
            }
        }

        public List<TrabajadoresAdmin> LupaTrabajadoresAdmin(ManagerNomina _mn, int EmpresaId)
        {
            if (EmpresaId > -1)
            {
                return new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.empresa_id = '" + EmpresaId + "' ");
            }
            else
            {
                int _idempresa_abuscar = _mn.login_datos.empresa_actual;
                if (_mn.login_datos.ES_GESTOR_DELGRUPO == "S")
                {
                    _idempresa_abuscar = _mn.login_datos.DatosLogin.Empresa;
                }
                return new TrabajadoresAdmin().Get_ListaTrabajadores(_mn, " and c_trabajadores.empresa_id = " + _idempresa_abuscar);
            }
        }

        #endregion

        #region Devolver ruta Reports
        public string[] GetRutaReport(ManagerNomina _mn, string nombrefichero)
        {
            string _rdo = ""; string[] _rdo1;
            _rdo = "~/Carpetas/reports/" + nombrefichero;
            _rdo1 = new string[] { "WEB", _rdo };

            // Si hay carpeta particular en la instalacion del cliente (a_instalaciones - virtualpath)
            // coje esta.
            // Si no la hay, coje la generica de la instalacion(inetpub/wwwroot)
            string Fichero = nombrefichero;
            string _estacarpetaparticular = _mn.login_datos.instalacion_datos.RutaRepor;

            // Tiene carpeta particular
            _estacarpetaparticular = _estacarpetaparticular + "\\" +
                                     _mn.login_datos.instalacion_datos.IdInstalacion;
            DirectoryInfo DirectorioTemporal = new DirectoryInfo(_estacarpetaparticular);
            if (DirectorioTemporal.Exists == true)
            {
                if (File.Exists(_estacarpetaparticular + "\\" +
                                nombrefichero) == true)
                {
                    _rdo = _estacarpetaparticular + "/" + nombrefichero;
                    _rdo1 = new string[] { "PAR", _rdo };
                }
            }
            else
            {
                // No tiene carpeta particular. 
                // Coje el report desde la web ~/ApliWeb/NominaWeb/Web/reports
                _rdo = "~/Carpetas/reports/" + nombrefichero;
                _rdo1 = new string[] { "WEB", _rdo };
            }

            return _rdo1;
        }


        #endregion

        #region Perfiles
        public string[] GetPerfil(ManagerNomina _mn, string NombrePrograma)
        {
            string _acceder = "N"; string _crear = "N"; string _borrar = "N"; string _modificar = "N"; string _ofimatica = "N";
            string[] _rdo1;
            if (_mn != null)
            {
                if (_mn.login_datos.PerfilProgramas.FindAll(x => x.NombrePrograma.ToUpper() == NombrePrograma.ToUpper()).Count == 0)
                {
                    _rdo1 = new string[] { "S", "S", "S", "S", "S" };
                }
                else
                {
                    foreach (PerfilesPrograma _perf in _mn.login_datos.PerfilProgramas.FindAll(x => x.NombrePrograma.ToUpper() == NombrePrograma.ToUpper()))
                    {
                        _acceder = _perf.Acceder;
                        _crear = _perf.Crear;
                        _borrar = _perf.Borrar;
                        _modificar = _perf.Modificar;
                        _ofimatica = _perf.Ofimatica;
                    }
                    _rdo1 = new string[] { _acceder, _crear, _borrar, _modificar, _ofimatica };
                }
            }
            else
            {
                _rdo1 = new string[] { "N", "N", "N", "N", "N" };
            }
            return _rdo1;
        }


        #endregion

        #region Encriptar y Desencriptar
        public string CryptoAige(string accion, string texto)
        {
            //string iv = Properties.Settings.Default.CryptoIV;
            //string llave = Properties.Settings.Default.CryptoKey;

            string llave = "AigeGesLaboral2012";
            string iv = "051ry5so";

            byte[] bytesLlave = Encoding.UTF8.GetBytes(llave);
            byte[] bytesIV = Encoding.UTF8.GetBytes(iv);
            byte[] bytesTexto;
            if (accion.ToUpper() == "E")
            {
                bytesTexto = Encoding.UTF8.GetBytes(texto);
            }
            else
            {
                bytesTexto = Convert.FromBase64String(texto);
            }
            TripleDESCryptoServiceProvider objDecrypt = new TripleDESCryptoServiceProvider();
            PasswordDeriveBytes generadorLlave = new PasswordDeriveBytes(bytesLlave, bytesIV);
            byte[] bytesLlaveMD5 = generadorLlave.CryptDeriveKey("TripleDES", "MD5", 192, bytesIV);
            objDecrypt.Key = bytesLlaveMD5;
            objDecrypt.Mode = CipherMode.ECB;
            objDecrypt.Padding = PaddingMode.PKCS7;
            ICryptoTransform transform;
            if (accion.ToUpper() == "E")
            {
                transform = objDecrypt.CreateEncryptor();
            }
            else
            {
                transform = objDecrypt.CreateDecryptor();
            }
            byte[] bytesProcesados = transform.TransformFinalBlock(bytesTexto, 0, bytesTexto.Length);
            objDecrypt.Clear();
            string TextoRdo;
            if (accion.ToUpper() == "E")
            {
                TextoRdo = Convert.ToBase64String(bytesProcesados, 0, bytesProcesados.Length);
            }
            else
            {
                TextoRdo = Encoding.ASCII.GetString(bytesProcesados, 0, bytesProcesados.Length);
            }
            return TextoRdo;
        }


        #endregion

        #region Operaciones con carpetas
        public void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
        {
            // Get the subdirectories for the specified directory.
            DirectoryInfo dir = new DirectoryInfo(sourceDirName);
            if (!dir.Exists)
            {
                return;
            }

            DirectoryInfo[] dirs = dir.GetDirectories();
            // If the destination directory doesn't exist, create it.
            if (!Directory.Exists(destDirName))
            {
                Directory.CreateDirectory(destDirName);
            }

            // Get the files in the directory and copy them to the new location.
            FileInfo[] files = dir.GetFiles();
            foreach (FileInfo file in files)
            {
                string temppath = Path.Combine(destDirName, file.Name);
                // Para que no de por error si ya existe destino
                try
                {
                    file.CopyTo(temppath, false);
                }
                catch { }
            }

            // If copying subdirectories, copy them and their contents to new location.
            if (copySubDirs)
            {
                foreach (DirectoryInfo subdir in dirs)
                {
                    string temppath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir.FullName, temppath, copySubDirs);
                }
            }
        }

        public void BorrarEnCascada(string path)
        {
            if (!Directory.Exists(path))
                return;

            try
            {
                foreach (string dir in Directory.GetDirectories(path))
                {
                    BorrarEnCascada(dir);
                }

                foreach (string file in Directory.GetFiles(path))
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch { /* Ignorar errores al borrar archivos */ }
                }

                try
                {
                    Directory.Delete(path, false);
                }
                catch { /* Ignorar errores al borrar carpetas */ }
            }
            catch { /* Ignorar errores generales */ }
        }
        #endregion

        #region Control
        public string ControlVersion(ManagerNomina _mn)
        {
            string _rdo = "";

            //if (_mn.login_datos.instalacion_datos.IdInstalacion == 116)
            //{
            //    List<EmpresasCP> _empresas = new EmpresasCP().ListaEmpresas(_mn);
            //    if (_empresas[0].Fact >= Convert.ToDateTime("30/04/2022") ||
            //        _empresas[1].Fact >= Convert.ToDateTime("30/04/2022"))
            //    {
            //        _rdo = "Actualización fallida.";
            //    }
            //}
            return _rdo;
        }

        public string ControlLlave()
        {
            string _rdo = "";
            // Para coger DEFAULT_IDIOMA de a_parametros si aun no hay mn
            ManagerNomina _mnpaginainicio = new ManagerNomina();
            _mnpaginainicio.login_datos = new Logines();
            _mnpaginainicio.login_datos.instalacion_datos = new Instalaciones();
            _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString());
            _mnpaginainicio.login_datos.instalacion_datos.EmpresaEstad = 0;
            Instalaciones _estaInstalacion = new Instalaciones().GetDatosInstalacionDesdeLogin(_mnpaginainicio, _mnpaginainicio.login_datos.instalacion_datos.IdInstalacion, "INICIO");
            if (_estaInstalacion != null)
            {
                _mnpaginainicio.login_datos.instalacion_datos = _estaInstalacion;
                _rdo = this.ComprobarLLave(_estaInstalacion.IdInstalacion);
                if (string.IsNullOrEmpty(_rdo) == false)
                {
                    return _rdo.Substring(1, _rdo.Length - 1);
                }
            }
            return _rdo;
        }

        public string ComprobarLLave(int InstalacionId)
        {
            // Comprobar llave
            // 116 Demo        101 PartesEnGigas
            // 104 Matz        105 Panelfisa    106 Rothenberger
            // 107 TLA         108 Zahor        109 Ingenieros    110 Ekin
            // 111 ZFSachs     112 Maier        113 Dimara        114 BHermanos
            // 115 Atusa       116 Matrici      119 Ayto Bermeo   120 Vesuvius
            // 121 Anasagasti  122 PanelfisaMex 123 TIGroup       124 AytoElgoibar
            // 125 Arteatex    126 Retortillo   127 Simasport     128 AytoArrasate
            // 129 Prest       130 Lana         131 Grass
            string _rdo = "";
            bool _comprobarllave = false;
            switch (InstalacionId)
            {
                case 100: { _comprobarllave = true; break; } // Demo 100 o 116
                case 101: { _comprobarllave = true; break; } // Partes en Gigas

                case 104: { _comprobarllave = true; break; } // Erreka
                case 105: { _comprobarllave = false; break; } // Panelfisa
                case 106: { _comprobarllave = false; break; } // Rothenberger

                case 107: { _comprobarllave = true; break; } // TLA
                case 108: { _comprobarllave = false; break; } // Zahor
                case 109: { _comprobarllave = false; break; } // Ingenieros
                case 110: { _comprobarllave = false; break; } // Ekin

                case 111: { _comprobarllave = false; break; } // ZFSachs
                case 112: { _comprobarllave = false; break; } // Maier
                case 113: { _comprobarllave = true; break; } // Dimara
                case 114: { _comprobarllave = false; break; } // BHermanos

                case 115: { _comprobarllave = false; break; } // Atusa
                case 116: { _comprobarllave = false; break; } // Matrici
                case 119: { _comprobarllave = false; break; } // Beruala
                case 120: { _comprobarllave = true; break; } // Vesuvius

                case 121: { _comprobarllave = true; break; } // Anasagasti
                case 122: { _comprobarllave = false; break; } // Panelfisa Mex
                case 123: { _comprobarllave = false; break; } // TIGroup
                case 124: { _comprobarllave = false; break; } // Ayto Elgoibar

                case 125: { _comprobarllave = false; break; } // Arteatex
                case 126: { _comprobarllave = false; break; } // Retortillo
                case 127: { _comprobarllave = true; break; } // Siamsport
                case 128: { _comprobarllave = true; break; } // Ayto. Arasate

                case 129: { _comprobarllave = false; break; } // Prest
                case 130: { _comprobarllave = false; break; } // Lana
                case 131: { _comprobarllave = false; break; } // Grass

                case 132: { _comprobarllave = false; break; } // Betico
                case 133: { _comprobarllave = false; break; } // Irizar
                case 134: { _comprobarllave = false; break; } // Amenabar
                case 135: { _comprobarllave = false; break; } // Txorierri
                case 136: { _comprobarllave = false; break; } // ZFPamplona
                case 137: { _comprobarllave = false; break; } // IrizarEM
                case 138: { _comprobarllave = false; break; } // Ayto. Mendaro
                case 139: { _comprobarllave = false; break; } // Bexen

                default: { _comprobarllave = false; break; }
            }
            if (_comprobarllave == true)
            {
                if (File.Exists(@"C:\Windows\System32\b$syst.dll") == false)
                {
                    _rdo = "@Llave incorrecta";
                }
            }

            // Faltan x dias para...
            if (DateTime.Today >= Convert.ToDateTime("10/06/2027"))
            {
                _rdo = "#Faltan 5 días para renovar control sobre el programa. " +
                       "Contacte con su proveedor.";
            }
            if (DateTime.Today >= Convert.ToDateTime("11/06/2027"))
            {
                _rdo = "#Faltan 4 días para renovar control sobre el programa. " +
                       "Contacte con su proveedor.";
            }
            if (DateTime.Today >= Convert.ToDateTime("12/06/2027"))
            {
                _rdo = "#Faltan 3 días para renovar control sobre el programa. " +
                       "Contacte con su proveedor.";
            }
            if (DateTime.Today >= Convert.ToDateTime("13/06/2027"))
            {
                _rdo = "#Faltan 2 días para renovar control sobre el programa. " +
                       "Contacte con su proveedor.";
            }
            if (DateTime.Today >= Convert.ToDateTime("14/06/2027"))
            {
                _rdo = "#Faltan 1 días para renovar control sobre el programa. " +
                       "Contacte con su proveedor.";
            }
            if (DateTime.Today >= Convert.ToDateTime("15/06/2027"))
            {
                _rdo = "!Control ERRONEO sobre el programa. " +
                       "Contacte con su proveedor.";
            }

            return _rdo;
        }
        #endregion

        #region actualizar trat y activo
        public void ActualizarTrataiemtoyActivo(Logines IdInstalacionLogeado)
        {
            string _database = ""; string Comando = "";
            SqlConnection Conexion = new SqlConnection(IdInstalacionLogeado.Conexion);
            if (string.IsNullOrEmpty(IdInstalacionLogeado.ConexionNomina) == false)
            {
                var _match = Regex.Match(IdInstalacionLogeado.ConexionNomina, @"Database=([^;]+)");
                if (_match.Success)
                {
                    _database = _match.Groups[1].Value;
                    if (string.IsNullOrEmpty(_database) == false)
                    {
                        if (IdInstalacionLogeado.NuevaNo == "N")
                        {
                            Comando = "update p_trabajadores set trat = 2 " +
                                      "where p_trabajadores.instalacion_id = '" + IdInstalacionLogeado.Instalacion + "' and (trat = 0 or trat = 9) " +
                                        "and trab_id in (select c_trabajadores.id from c_trabajadores " +
                                                        "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                                                        "where c_trabajadores.instalacion_id = '" + IdInstalacionLogeado.Instalacion + "' " +
                                                          "and c_trabajadores.id = p_trabajadores.trab_id " +
                                                          "and c_trabajadores.codigo in (select codtrabajador from " + _database.Trim() + ".dbo.TRABAJADORES TRN " +
                                                                                        "where TRN.CODEMPRESA = c_Empresas.empresa and " +
                                                                                              "TRN.CODTRABAJADOR = c_Trabajadores.codigo and " +
                                                                                              "(TRN.FECBAJA is not null OR TRN.CODBAJA > 0)))";
                        }
                        else
                        {
                            Comando = "update p_trabajadores set trat = 2 " +
                                      "where p_trabajadores.instalacion_id = '" + IdInstalacionLogeado.Instalacion + "' and (trat = 0 or trat = 9) " +
                                        "and trab_id in (select c_trabajadores.id from c_trabajadores " +
                                                        "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                                                        "where c_trabajadores.instalacion_id = '" + IdInstalacionLogeado.Instalacion + "' " +
                                                          "and c_trabajadores.id = p_trabajadores.trab_id " +
                                                          "and c_trabajadores.codigo in (select codtrabajador from " + _database.Trim() + ".dbo.TRABAJADORES TRN " +
                                                                                        "inner join " + _database.Trim() + ".dbo.empresas EMN on EMN.EmpresaId = TRN.EmpresaId " +
                                                                                        "where EMN.CODEMPRESA = c_Empresas.empresa and " +
                                                                                              "TRN.CODTRABAJADOR = c_Trabajadores.codigo and " +
                                                                                              "TRN.TrabajadorId in (SELECT p.TrabajadorId FROM " + _database.Trim() + ".dbo.Periodos p WHERE p.TrabajadorId = TRN.TrabajadorId AND p.fechasta IS NOT NULL)))";
                        }
                        Conexion.Open();
                        SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
                        EstaInst.ExecuteNonQuery();
                        Conexion.Close();
                    }
                }
            }

            Comando = "update a_logines set activo = 'N' " +
                      "where instalacion_id = '" + IdInstalacionLogeado.Instalacion + "' " +
                        "and trab_id in (select trab_id from p_trabajadores where trat = 2)";
            Conexion.Open();
            SqlCommand EstaInst2 = new SqlCommand(Comando, Conexion);
            EstaInst2.ExecuteNonQuery();
            Conexion.Close();
        }
        #endregion

    }
}

