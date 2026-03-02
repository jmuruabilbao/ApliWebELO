using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;
namespace NominaWeb
{
    public class MatriciRetroListaFin
    {
        public int TrabId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal PulPos { get; set; }
        public decimal Disfrute { get; set; }
        public decimal Extras { get; set; }
        public decimal FlexibleDeHcoCab { get; set; }
        public decimal Flexible { get; set; }
        public decimal Normales { get; set; }
        public string PulPosVali { get; set; }
        public string DisfruteVali { get; set; }
        public string ExtrasVali { get; set; }
        public string FlexibleVali { get; set; }
        public string NormalesVali { get; set; }
        public decimal PulPosIni { get; set; }
        public decimal DisfruteIni { get; set; }
        public decimal ExtrasIni { get; set; }
        public decimal FlexibleIni { get; set; }
        public decimal NormalesIni { get; set; }
        public int Div1Id { get; set; }
        public int Div2Id { get; set; }
        public int Div3Id { get; set; }
        public int Div4Id { get; set; }
        public int HorarioCodigo { get; set; }
        public string HaCambiado { get; set; }
        public decimal AcumuladoSFlexPartida { get; set; }
        public decimal DescuentoNominaIni { get; set; }
        public decimal DescuentoNominaCalculado { get; set; }
        public string CodigoTrabajador { get; set; }
        public string ApellidosNombre { get; set; }
        public decimal PulPosOblg { get; set; }
        public string PulPosOblgVali { get; set; }
        public decimal PulPosOblgIni { get; set; }
        public Incidencias IncidenciaCmabiadaSegunFechas { get; set; }
        public decimal CasuisticaRechazadas { get; set; }
        public string Estatus60Relevo { get; set; }
        public string Estatus61Nocturnidad { get; set; }
        public string Estatus62Festivo { get; set; }
        public decimal HorasRelevo { get; set; }
        public decimal HorasNocturno { get; set; }
        public decimal HorasFestivo { get; set; }
    }

    public class MatriciCreada55
    {
        public int TrabId { get; set; }
        public DateTime Fecha { get; set; }
        public string Codigo { get; set; }
        public string ApelidosYNombre { get; set; }
        public Incidencias InciCreada { get; set; }
    }
    public class MatriciRetroActivo
    {
        private string AlgunCambio = "N";
        private int ValorQAcumFlexDiaAnteriorIni = 0;
        private int ValorQAcumFlexDiaPropio = 0;
        private int ValorQAcumFlexDiaAnterior = 0;
        private int ValorQAcumFlexDiaAnteriorPARALOG = 0;
        private decimal DtoNominaCalculado = 0;
        private decimal PulPos = 0; private decimal Disfrute = 0; private decimal Extras = 0; private decimal Flexible = 0; private decimal Normales = 0;
        private decimal PulPosIni = 0; private decimal DisfruteIni = 0; private decimal ExtrasIni = 0; private decimal FlexibleIni = 0; private decimal NormalesIni = 0;
        private decimal DtoNomiIni = 0;
        private string PulPosVali = ""; private string DisfruteVali = ""; private string ExtrasVali = ""; private string FlexibleVali = ""; private string NormalesVali = "";
        private decimal PulPosOblg = 0; private decimal PulPosOblgIni = 0; private string PulPosOblgVali = "";
        private int NuevoExceso = 0;
        private string PuedePulmon = "N"; private string PuedeExtras = "N"; private string PuedeDisfrute = "N";
        private DateTime DesdeCalculoPijama = DateTime.MinValue;
        private DateTime HastaCalculoPijama = DateTime.MinValue;
        private string[] ListaTrabidACalcular = new string[0];

        private List<TrabajadoresCP> LosTrabCP = new List<TrabajadoresCP>();
        private List<Incidencias> LasInci = new List<Incidencias>();
        private List<EmpresasAdmin> LasEmpresas = new List<EmpresasAdmin>();
        private TrabajadoresCP SoloEsteTrab = new TrabajadoresCP();
        private List<MatriciRetroListaFin> Rdo = new List<MatriciRetroListaFin>();
        private List<MatriciPijama> DatosPijamaPeriodoActual = new List<MatriciPijama>();
        private List<CrystalImpimir> DatosPijamaOtroPeriodo = new List<CrystalImpimir>();
        private List<TrabajadoresIncPermitidas> ListaTrabajadoresIncPermitidas = new List<TrabajadoresIncPermitidas>();
        private List<CrystalImpimir> _pijamaotrop = new List<CrystalImpimir>();
        private Incidencias IncidenciaCero;
        private int InciAComprobarSiCambia;
        private Incidencias IncidenciaCambiadaSegunFechas;
        private TrabajadoresCP TR = new TrabajadoresCP();
        private List<IncidenciaMesValor> LosDatosDePartida = new List<IncidenciaMesValor>();
        private List<IncidenciaMesValor> LosDatosDePartidaClonada = new List<IncidenciaMesValor>();
        private List<TrabajadoresCambioIncidencia> LasIncidenciasCambios = new List<TrabajadoresCambioIncidencia>();
        private List<PreviasCabLin> LosAvisos = new List<PreviasCabLin>();
        private List<MatriciCreada55> CreadosPor55YAvisos = new List<MatriciCreada55>();

        public string CalculoRetroactivo(ManagerNomina _mn, int InciId,
                                         string DesdeTraba, string HastaTraba,
                                         string DesdeFecha, string HastaFecha,
                                         bool SoloExcel)
        {
            decimal _casuisticaRechazadas = 0;

            this.LasInci = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            this.IncidenciaCero = this.LasInci.Find(x => Convert.ToInt32(x.Codigo) == 0);
            this.LasEmpresas = new EmpresasAdmin().Get_ListaEmpresasAdmin(_mn, "");
            this.LosTrabCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            this.ListaTrabajadoresIncPermitidas = new TrabajadoresIncPermitidas().GetTrabajadoresIncPermitidasCompleto(_mn, -1, -1, -1);
            DefinicionListadosCab _elListadoCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + 7 + "' ")[0];
            List<DefinicionListadosLin> _elListadoLin = new DefinicionListadosLin().ListaDefinicionListadosLin(_mn, " p_definicionlistadoslin.codi_id = '" + _elListadoCab.Id + "' ");

            DateTime _primeradesbloquedasdelperiodoytrabajador = new DateTime();
            DateTime _dFecha, _hFecha;
            int _dtraba, _htraba;
            _dFecha = Convert.ToDateTime(DesdeFecha);
            _hFecha = Convert.ToDateTime(HastaFecha);
            _dtraba = Convert.ToInt32(DesdeTraba);
            _htraba = Convert.ToInt32(HastaTraba);

            string _litwheretrabaconfecha = " and (year(p_TrabajadoresCambioIncidencia.desf) = '" + _dFecha.Year + "' " +
                                            " or year(p_TrabajadoresCambioIncidencia.hasf)  = '" + _dFecha.Year + "') ";
            this.LasIncidenciasCambios = new TrabajadoresCambioIncidencia().ListaIncidenciasCambios(_mn, _litwheretrabaconfecha);

            // Facilitar accesos si es el mismo trabajador
            if (DesdeTraba == HastaTraba)
            {
                this.SoloEsteTrab = this.LosTrabCP.Find(x => Convert.ToInt32(x.Codigo) == Convert.ToInt32(DesdeTraba) && x.Trat == 0);
            }
            else
            {
                this.SoloEsteTrab.Empresa = -1; this.SoloEsteTrab.Codigo = ""; this.SoloEsteTrab.Id = -1;
            }

            List<string> _TrabsIds = new List<string>();
            if (this.SoloEsteTrab != null)
            {
                if (DesdeTraba == HastaTraba)
                {
                    _TrabsIds.Add(this.SoloEsteTrab.Trab_id.ToString());
                    this.ListaTrabidACalcular = _TrabsIds.ToArray();
                }
            }

            // Para no leer tantos datos de la select, se crea una lista
            // con las únicas incidencias que intervienen en el listado
            int _inc = 0;
            List<int> IncidenciasAListar = new List<int>();
            foreach (DefinicionListadosLin _form in _elListadoLin)
            {
                if (_form.Form != "I00")
                {
                    for (int i = 1; i < _form.Form.Length; i++)
                    {
                        if (string.IsNullOrEmpty(_form.Form.Substring(i - 1, 1)))
                        {
                            break;
                        }
                        else
                        {
                            if (_form.Form.Substring(i - 1, 1) != "I" &&
                                _form.Form.Substring(i - 1, 1) != "N" &&
                                _form.Form.Substring(i - 1, 1) != "R" &&
                                _form.Form.Substring(i - 1, 1) != "Y")
                            {
                                continue;
                            }
                        }

                        if (_form.Form.Substring(i - 1, 1) == "I")
                        {
                            _inc = Convert.ToInt32(_form.Form.Substring(i, 2));
                            IncidenciasAListar.Add(_inc);
                        }
                    }
                }
            }

            // Paso previo. Leer todo p_hcolin del periodo que: no tenga marcajes, que tenga solo la 55, que tenga un 
            // aviso para ese dia con una incidencia con la marca de 'si no hay marcajes completar con el planificado'
            string _litavisos =
                    " and c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeTraba + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                    " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaTraba + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                    " and c_TrabajadoresAvisoscab.fdes between '" + DesdeFecha + "' and '" + HastaFecha + "' ";
            this.LosAvisos = new TrabajadoresAvisosCab().ListaPreviasCabLin(_mn, _litavisos);


            // Leer datos Hco p_hcocab y p_hcolin
            List<PresenYPlanifCabecera> _lapresyplan = new HcoLin().PresenciaYPlanifDeCabecera(_mn,
                                          this.SoloEsteTrab.Id.ToString(),
                                          "C",
                                          _hFecha.Year, 1, _hFecha.Month,
                                          " ");

            string _litwherefechaexcluidas_codigos = new ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and nombre = 'INCIDENCIAS_FECHASEXCLUIDAS_PIJAMA' ")[0].Valor;
            _litwherefechaexcluidas_codigos = _litwherefechaexcluidas_codigos.Replace("#", "'");

            string _condicionvuelta = " and c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeTraba + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                      " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaTraba + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                      " and p_hcocab.stat = 'S' " +
                                      //" and p_hcocab.bloqueado <> 'S' " +
                                      " and p_trabajadores.trat = '0' " +
                                      //" and ((c_incidencias.codigo = 99) or " +
                                      //" (c_incidencias.codigo <> 99 and p_hcolin.vali in ('S', 'A'))) ";
                                      " and p_hcolin.vali in ('S', 'A','R') " +
                                      _litwherefechaexcluidas_codigos;

            this.LosDatosDePartida = new HcoLin().GetPersonalizadoDatosDePartida(_mn,
                                      -1,                                // Desde-Hasta Empresa
                                      "", "",                            // Desde-Hasta Trabajador
                                      "C",                               // Pant_tipomes 
                                      _hFecha.Year,                      // Pant_ano
                                       1, 12,                            // Pant_desdemes, Pant_hastames
                                      "01/01/" + _hFecha.Year,            // Pant_desdefecha
                                      _hFecha.ToShortDateString(),       // Pant_hastafecha
                                      "A",                               // Secciones Históricas ó Actuales
                                      false,                             // Sólo activos
                                      false,                             // Sólo bajas
                                      false,                             // Formato Plantilla (sólo ZFPamplona a true)
                                      false,                             // Aplicar fecha de válidez en listados
                                      null,                              // Lista de solo estos Trabajadores
                                      IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                                      "TR-PijamaMatrici",                // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                                      "Todos",                           // Vacío ó un código de Seccón ó un código de Trabajador 
                                      0,                                 // Cuantas lines de p_DefinicionListadLin tiene la casuistica de la Y
                                      this.LosTrabCP,                    // Maestro TrabajadoresCP
                                      this.LasInci,                      // Maestro de Incidencias
                                      _condicionvuelta,                  // Otra condicion añadida
                                      "N");                              // Busca por lista de solo estas incidencias (no es un listado P00T00)
            if (this.LosDatosDePartida.Count == 0)
            {
                return "0";
            }

            // Inicio Paso previo. Leer todo p_hcolin del periodo que: no tenga marcajes, que tenga solo la 55, que tenga un 
            // aviso para ese dia con una incidencia con la marca de 'si no hay marcajes completar con el planificado'
            List<IncidenciaMesValor> _conla55 = this.LosDatosDePartida.FindAll(x => x.IncidenciaCodigo == 55);
            // Creada la 55 para ese dia
            foreach (IncidenciaMesValor _esta in _conla55)
            {
                // Sin presencia ese dia
                PresenYPlanifCabecera _presenDia = (_lapresyplan.Find(x => x.Trab_Id == _esta.TrabajadorId &&
                                                                           x.Fecha == _esta.Fech &&
                                                                           x.Presencia == 0));
                if (_presenDia != null)
                {
                    // Solo la 55 ese dia
                    if (this.LosDatosDePartida.FindAll(x => x.TrabajadorId == _esta.TrabajadorId &&
                                                            x.Fech == _esta.Fech).Count == 1)
                    {
                        // Un aviso para ese dia
                        PreviasCabLin _avisoenestedia = this.LosAvisos.Find(x => x.Trab == _esta.TrabajadorId &&
                                                                                 x.Fdes == _esta.Fech);
                        if (_avisoenestedia != null)
                        {
                            // El aviso de ese dia debe tener la marca de si no hay marcajes completar con el planificado
                            Incidencias _incidesdeavisos = this.LasInci.Find(x => x.Identificador == _avisoenestedia.Inci &&
                                                                                  x.Pcpl == "S");
                            if (_incidesdeavisos != null)
                            {
                                MatriciCreada55 _aexcel = new MatriciCreada55();

                                TrabajadoresCP _estetr = this.LosTrabCP.Find(x => x.Trab_id == _esta.TrabajadorId);

                                // Borrar la 55 de ese dia
                                new HcoLin().BorrarHcoLinFechaTrabajador(_mn, _esta.TrabajadorId, _esta.Fech);

                                // Dar de alta en p_hcolin la incidencia de avisos 
                                new HcoLin().AsignarIncidenciaHistorico(_mn,
                                        _estetr.Empresa,
                                        _estetr.Codigo,
                                        _estetr.Codigo,
                                        " ", "ZZZZZZZZ", // D-H Seccion
                                        1, 999999, // D-H Calendario
                                        _avisoenestedia.Inci, // Incidencia que ha venido desde avisos
                                        -1, // Incidencia 2 (ninguna)
                                        _esta.Fech.ToShortDateString(),
                                        _mn.Convertir_MinutosIntAFormatoDecimal(_presenDia.Planificado),
                                        false,true);

                                // Para resumen final
                                _aexcel.TrabId = _esta.TrabajadorId;
                                _aexcel.Fecha = _esta.Fech;
                                _aexcel.Codigo = _estetr.CodigoEmpresaYTrabajador;
                                _aexcel.ApelidosYNombre = _estetr.ApellidosyNombre;
                                _aexcel.InciCreada = _incidesdeavisos;
                                CreadosPor55YAvisos.Add(_aexcel);

                                this.AlgunCambio = "S"; // Switch si ha habido cambios en el proeso entero
                            }
                        }
                    }
                }
            }
            // Fin Paso previo.

            this.LosDatosDePartidaClonada = new HcoLin().ClonaIncidenciaMesValor(this.LosDatosDePartida);

            // Los distintos trabajadores de la lista a tratar
            List<IncidenciaMesValor> distintostrabas = new List<IncidenciaMesValor>();
            distintostrabas = this.LosDatosDePartida.GroupBy(x => new { x.TrabajadorId }).Select(group => group.First()).ToList();

            // Todos los trabajadores ///////////////////////////////////////////////
            foreach (IncidenciaMesValor _trleido in distintostrabas)
            {
                // Por cada trabajador: datos trabajadores
                this.TR = this.LosTrabCP.Find(x => x.Trab_id == _trleido.TrabajadorId);

                if (this.TR.Codigo == "2165")
                { }

                // Por cada trabajador: datos incidencias de todo el año
                List<IncidenciaMesValor> _incidstrab = this.LosDatosDePartida.FindAll(x => x.TrabajadorId == this.TR.Trab_id);

                // Por cada trabajador: incidencias permitidas en fechas (leer de p_TrabajadoresIncPermitidas)
                List<TrabajadoresIncPermitidas> _laspermi = this.ListaTrabajadoresIncPermitidas.FindAll(x => x.IdTrabajador == this.TR.Trab_id);

                // Por cada trabajador: si esta bloqueado o no
                List<PresenYPlanifCabecera> _laspresenyplportraba = _lapresyplan.OrderBy(x => x.Fecha).ToList().FindAll(x => x.Trab_Id == _trleido.TrabajadorId);

                // Por cada trabajador: Buscar la primera fecha desbloqueada del periodo
                PresenYPlanifCabecera _primeradesbloqueada = new PresenYPlanifCabecera();
                try
                {
                    if (_laspresenyplportraba.First(x => x.Bloqueado != "S" &&
                                                         x.Fecha >= _dFecha &&
                                                         x.Fecha <= _hFecha) != null)
                    {
                        _primeradesbloqueada = _laspresenyplportraba.First(x => x.Bloqueado != "S" &&
                                                                                x.Fecha >= _dFecha &&
                                                                                x.Fecha <= _hFecha);
                    }
                }
                catch { }

                if (_primeradesbloqueada.Trab_Id != 0 && _primeradesbloqueada.Trab_Id != -1)
                {
                    _primeradesbloquedasdelperiodoytrabajador = _primeradesbloqueada.Fecha;
                }
                else
                {
                    _primeradesbloquedasdelperiodoytrabajador = _dFecha;
                }

                // Por cada trabajador: Dia a dia      //for (DateTime i = _dFecha; i <= _hFecha; i = i.AddDays(1))
                for (DateTime i = _primeradesbloquedasdelperiodoytrabajador; i <= _hFecha; i = i.AddDays(1))
                {
                    if (i == Convert.ToDateTime("21/03/2019"))
                    { }

                    this.LeerDatosDePijama(_mn, i,
                                           _dFecha, _hFecha,
                                           DesdeTraba, HastaTraba,
                                           this.LosTrabCP,
                                           _elListadoCab,
                                           _elListadoLin,
                                           _lapresyplan,
                                           this.LosDatosDePartida,
                                           _primeradesbloquedasdelperiodoytrabajador);

                    // Si este día entre medias estaba bloqueado
                    if (_laspresenyplportraba.Find(x => x.Trab_Id == _trleido.TrabajadorId &&
                                                        Convert.ToDateTime(x.Fecha) == i &&
                                                        x.Bloqueado == "S") != null)
                    {
                        ValorQAcumFlexDiaAnterior = this.ValorQAcumFlexDiaPropio;
                    }
                    else
                    {
                        // ULTIMO. Descomentada esta siguiente:
                        this.ValorQAcumFlexDiaAnteriorPARALOG = ValorQAcumFlexDiaAnterior;

                        // Recargar si genera o no Incidencias (ficha del trabajador) segun Fechas Incidencias Permitidas
                        this.ActualizarSiGeneraIncidenciasDeLaFicha(_mn, i, _laspermi);

                        // Trabajador HcoLin. Leer todas las incidencias de ese Trabajador - Fecha.
                        // Guardar valores en minutos de la 76-PULMON POSITIVO 66-H.EXTRAS A DISFRUTAR
                        // 80-HORAS EXTRAS 99-SALDO FLEXIBLE y 69-HORAS NORMALES
                        // Ya vienen convertidas a minutos
                        this.PulPos = 0; this.Disfrute = 0; this.Extras = 0; this.Flexible = 0; this.Normales = 0;
                        this.PulPosIni = 0; this.DisfruteIni = 0; this.ExtrasIni = 0; this.FlexibleIni = 0; this.NormalesIni = 0;
                        this.PulPosVali = ""; this.DisfruteVali = ""; this.ExtrasVali = ""; this.FlexibleVali = ""; this.NormalesVali = "";
                        this.PulPosOblg = 0; this.PulPosOblgIni = 0; this.PulPosOblgVali = "";
                        List<IncidenciaMesValor> _estasfechastrab = _incidstrab.FindAll(x => x.TrabajadorId == this.TR.Trab_id &&
                                                                                             x.Fech == i);
                        if (_estasfechastrab.Count > 0)
                        {
                            foreach (IncidenciaMesValor _estas in _estasfechastrab)
                            {
                                if (_estas.IncidenciaCodigo == 76) { this.PulPosIni = _estas.Valor; this.PulPos = _estas.Valor; this.PulPosVali = _estas.Validada; }
                                if (_estas.IncidenciaCodigo == 78) { this.PulPosOblgIni = _estas.Valor; this.PulPosOblg = _estas.Valor; this.PulPosOblgVali = _estas.Validada; }
                                if (_estas.IncidenciaCodigo == 66) { this.DisfruteIni = _estas.Valor; this.Disfrute = _estas.Valor; this.DisfruteVali = _estas.Validada; }
                                if (_estas.IncidenciaCodigo == 80) { this.ExtrasIni = _estas.Valor; this.Extras = _estas.Valor; this.ExtrasVali = _estas.Validada; }
                                if (_estas.IncidenciaCodigo == 99) { this.FlexibleIni = _estas.Valor; this.Flexible = _estas.Valor; this.FlexibleVali = _estas.Validada; }
                                if (_estas.IncidenciaCodigo == 69) { this.NormalesIni = _estas.Valor; this.Normales = _estas.Valor; this.NormalesVali = _estas.Validada; }
                            }

                            // Recalcular exceso de la 76-PULMON POSITIVO 66-H.EXTRAS A DISFRUTAR
                            // 80-HORAS EXTRAS 
                            // Si el dia anterior partía de un Acumulado Flexible negativo
                            if (this.ValorQAcumFlexDiaAnterior < 0)
                            {
                                if (
                                    (this.PulPos > 0 &&
                                    (this.PulPosVali == "A" || this.PulPosVali == "S"))
                                    ||
                                    (this.PulPos == 0 && this.PuedePulmon == "S")
                                   ) { RecalcularExceso(76, this.PulPos); }

                                if (
                                    (this.Disfrute > 0 &&
                                    (this.DisfruteVali == "A" || this.DisfruteVali == "S"))
                                    ||
                                    (this.Disfrute == 0 && this.PuedeDisfrute == "S")
                                   ) { RecalcularExceso(66, this.Disfrute); }

                                if (
                                    (this.Extras > 0 &&
                                    (this.ExtrasVali == "A" || this.ExtrasVali == "S"))
                                    ||
                                    (this.Extras == 0 && this.PuedeExtras == "S")
                                   ) { RecalcularExceso(80, this.Extras); }
                            }
                            else
                            {
                                // Si el dia anterior partía de un Acumulado Flexible positivo
                                // y ha hecho más de 1 hora de su planificado
                                // (o 1/2 hora si puede tener Pulmon o Disfrute)
                                if (
                                     (this.FlexibleVali == "S") &&
                                     (
                                      (this.Flexible > 59) ||
                                      (this.Flexible > 29 && (this.PulPos > 0 || this.Disfrute > 0 || this.Extras > 0))
                                     )
                                   )
                                {
                                    // Si puede generar Horas Extras
                                    if (this.PuedeExtras == "S")
                                    {
                                        RecalcularExceso(80, this.Extras);
                                    }
                                    else
                                    {
                                        // Si puede generar Disfrute
                                        if (this.PuedeDisfrute == "S")
                                        {
                                            RecalcularExceso(66, this.Disfrute);
                                        }
                                        else
                                        {
                                            // Si puede generar Pulmon
                                            if (this.PuedePulmon == "S")
                                            {
                                                RecalcularExceso(76, this.PulPos);
                                            }
                                        }
                                    }
                                }

                                _casuisticaRechazadas = 0;
                                // Siempre sumar las RECHAZADAS al flexible
                                if (this.PulPosOblg > 0 && this.PulPosOblgVali == "R")
                                {
                                    // Pasar el valor a Flexible y rechazada, y borrar la propia
                                    this.Flexible = this.Flexible + this.PulPosOblg; this.FlexibleVali = "R";
                                    this.Normales = this.Normales + this.PulPosOblg;
                                    _casuisticaRechazadas += this.PulPosOblg;
                                    this.PulPosOblg = 0;
                                }
                                if (this.PulPos > 0 && this.PulPosVali == "R")
                                {
                                    // Pasar el valor a Flexible y rechazada, y borrar la propia
                                    this.Flexible = this.Flexible + this.PulPos; this.FlexibleVali = "R";
                                    this.Normales = this.Normales + this.PulPos;
                                    _casuisticaRechazadas += this.PulPos;
                                    this.PulPos = 0;
                                }
                                if (this.Disfrute > 0 && this.DisfruteVali == "R")
                                {
                                    // Pasar el valor a Flexible y rechazada, y borrar la propia
                                    this.Flexible = this.Flexible + this.Disfrute; this.FlexibleVali = "R";
                                    this.Normales = this.Normales + this.Disfrute;
                                    _casuisticaRechazadas += this.Disfrute;
                                    this.Disfrute = 0;
                                }
                                if (this.Extras > 0 && this.ExtrasVali == "R")
                                {
                                    // Pasar el valor a Flexible y rechazada, y borrar la propia
                                    this.Flexible = this.Flexible + this.Extras; this.FlexibleVali = "R";
                                    this.Normales = this.Normales + this.Extras;
                                    _casuisticaRechazadas += this.Extras;
                                    this.Extras = 0;
                                }
                            }


                            // Descuento en Nomina Calculado para mostar en el Log
                            this.DtoNominaCalculado = 0;

                            this.ValorQAcumFlexDiaAnterior = this.ValorQAcumFlexDiaAnterior + Convert.ToInt32(this.Flexible);
                            // Nuevo acumulado flexible dia anterior: Limitarlo a -4
                            if (this.ValorQAcumFlexDiaAnterior < -240)
                            {
                                this.DtoNominaCalculado = ((this.ValorQAcumFlexDiaAnterior * -1) - 240) * -1;
                                this.ValorQAcumFlexDiaAnterior = -240;
                            }

                            // Nuevo acumulado flexible dia anterior: Limitarlo a +4 (solo el domingo)
                            if (this.ValorQAcumFlexDiaAnterior > 240 &&
                                i.DayOfWeek == 0)
                            {
                                this.ValorQAcumFlexDiaAnterior = 240;
                            }

                            // NO miro antes si ya esta creada. No deberia, pero en el 
                            // caso del Flexible puede que genere 2 lineas.
                            if (this.PulPos != this.PulPosIni ||
                                this.Disfrute != this.DisfruteIni ||
                                this.Extras != this.ExtrasIni ||
                                this.Flexible != this.FlexibleIni ||
                                this.Normales != this.NormalesIni ||
                                this.DtoNominaCalculado != this.DtoNomiIni ||
                                this.PulPosOblg != this.PulPosOblgIni)
                            {
                                MatriciRetroListaFin _grabaeste = new MatriciRetroListaFin();
                                _grabaeste.TrabId = _estasfechastrab[0].TrabajadorId;
                                _grabaeste.Fecha = _estasfechastrab[0].Fech;
                                _grabaeste.HaCambiado = "N";
                                _grabaeste.CodigoTrabajador = _estasfechastrab[0].Empresa +
                                                              _estasfechastrab[0].TrabajadorCodigo;
                                _grabaeste.ApellidosNombre = _estasfechastrab[0].TrabajadorApellidos + ", " +
                                                             _estasfechastrab[0].TrabajadorSoloNombre;

                                _grabaeste.FlexibleDeHcoCab = this.ValorQAcumFlexDiaAnteriorPARALOG; // this.ValorQAcumFlexDiaAnteriorIni;
                                _grabaeste.AcumuladoSFlexPartida = this.ValorQAcumFlexDiaAnterior;
                                _grabaeste.DescuentoNominaIni = this.DtoNomiIni;
                                _grabaeste.DescuentoNominaCalculado = this.DtoNominaCalculado;
                                _grabaeste.PulPosVali = this.PulPosVali;
                                _grabaeste.PulPosIni = this.PulPosIni; _grabaeste.PulPos = this.PulPos;
                                _grabaeste.DisfruteVali = this.DisfruteVali;
                                _grabaeste.DisfruteIni = this.DisfruteIni; _grabaeste.Disfrute = this.Disfrute;
                                _grabaeste.ExtrasVali = this.ExtrasVali;
                                _grabaeste.ExtrasIni = this.ExtrasIni; _grabaeste.Extras = this.Extras;
                                _grabaeste.FlexibleVali = this.FlexibleVali;
                                _grabaeste.FlexibleIni = this.FlexibleIni; _grabaeste.Flexible = this.Flexible;
                                _grabaeste.NormalesVali = this.NormalesVali;
                                _grabaeste.NormalesIni = this.NormalesIni; _grabaeste.Normales = this.Normales;
                                _grabaeste.PulPosOblgVali = this.PulPosOblgVali;
                                _grabaeste.PulPosOblgIni = this.PulPosOblgIni; _grabaeste.PulPosOblg = this.PulPosOblg;
                                _grabaeste.CasuisticaRechazadas = _casuisticaRechazadas;

                                _grabaeste.Estatus60Relevo = "";
                                _grabaeste.HorasRelevo = 0;
                                IncidenciaMesValor _esta = this.LosDatosDePartida.Find(x => x.Fech == i && x.IncidenciaCodigo == 60);
                                if (_esta != null)
                                {
                                    _grabaeste.HorasRelevo = _esta.Valor;
                                    _grabaeste.Estatus60Relevo = _esta.Validada;
                                }
                                _grabaeste.Estatus61Nocturnidad = "";
                                _grabaeste.HorasNocturno = 0;
                                _esta = this.LosDatosDePartida.Find(x => x.Fech == i && x.IncidenciaCodigo == 61);
                                if (_esta != null)
                                {
                                    _grabaeste.HorasNocturno = _esta.Valor;
                                    _grabaeste.Estatus61Nocturnidad = _esta.Validada;
                                }
                                _grabaeste.Estatus62Festivo = "";
                                _grabaeste.HorasFestivo = 0;
                                _esta = this.LosDatosDePartida.Find(x => x.Fech == i && x.IncidenciaCodigo == 62);
                                if (_esta != null)
                                {
                                    _grabaeste.HorasFestivo = _esta.Valor;
                                    _grabaeste.Estatus62Festivo = _esta.Validada;
                                }

                                this.Rdo.Add(_grabaeste);
                            }
                        } // No ha tenido lineas ese dia
                    } // Guardado (no estaba bloqueado para retroactivo)
                } // Fin Trabajador Fecha
            } // Fin todos los trabajadores

            /////////////////////////////////////////////////////////////
            // FINAL ////////////////////////////////////////////////////
            /////////////////////////////////////////////////////////////

            // Por cada trabajador - fecha, si ha habido cambio, borrar e insertar datos en p_HcoLin
            var distintostrab = this.Rdo.GroupBy(x => new { x.TrabId, x.Fecha }).Select(group => group.First());
            foreach (var mrj in distintostrab)
            {
                this.IncidenciaCambiadaSegunFechas = null;

                if (mrj.PulPos != mrj.PulPosIni) { this.GrabaNuevosValores(_mn, "76", mrj.PulPosIni, mrj.PulPos, mrj.PulPosVali, 901, mrj, SoloExcel); }
                if (mrj.Disfrute != mrj.DisfruteIni) { this.GrabaNuevosValores(_mn, "66", mrj.DisfruteIni, mrj.Disfrute, mrj.DisfruteVali, 902, mrj, SoloExcel); }
                if (mrj.Extras != mrj.ExtrasIni) { this.GrabaNuevosValores(_mn, "80", mrj.ExtrasIni, mrj.Extras, mrj.ExtrasVali, 903, mrj, SoloExcel); }
                if (mrj.PulPosOblg != mrj.PulPosOblgIni) { this.GrabaNuevosValores(_mn, "78", mrj.PulPosOblgIni, mrj.PulPosOblg, mrj.PulPosOblgVali, 905, mrj, SoloExcel); }
                if (mrj.Flexible != mrj.FlexibleIni) { this.GrabaNuevosValores(_mn, "99", mrj.FlexibleIni, mrj.Flexible, mrj.FlexibleVali, 904, mrj, SoloExcel); }
                if (mrj.Normales != mrj.NormalesIni && mrj.NormalesIni != 0) { this.GrabaNuevosValores(_mn, "69", mrj.NormalesIni, mrj.Normales, mrj.NormalesVali, 906, mrj, SoloExcel); }

                // Si se han rechazado
                if (mrj.CasuisticaRechazadas != 0 && SoloExcel == false)
                {
                    // Si hay HORASRELEVO y son <= que rechazadas, pone Estatus R a HORASRELEVO
                    if (string.IsNullOrEmpty(mrj.Estatus60Relevo) == false)
                    {
                        if (mrj.HorasRelevo != 0 && mrj.HorasRelevo <= mrj.CasuisticaRechazadas)
                        {
                            new UpdateEnTabla().UpdateInstr(_mn, "update p_hcolin set p_hcolin.vali = 'R' ",
                                                                 " and p_hcolin.trab_id = '" + mrj.TrabId + "' " +
                                                                 " and p_hcolin.fech = '" + mrj.Fecha + "' " +
                                                                 " and p_hcolin.inci_id = '" + this.LasInci.Find(x => x.Codigo == "60").Identificador + "' ");
                        }
                    }

                    // Si hay HORASNOCTURNO y son <= que rechazadas, pone Estatus R a HORASNOCTURNO
                    if (string.IsNullOrEmpty(mrj.Estatus61Nocturnidad) == false)
                    {
                        if (mrj.HorasNocturno != 0 && mrj.HorasNocturno <= mrj.CasuisticaRechazadas)
                        {
                            new UpdateEnTabla().UpdateInstr(_mn, "update p_hcolin set p_hcolin.vali = 'R' ",
                                                                 " and p_hcolin.trab_id = '" + mrj.TrabId + "' " +
                                                                 " and p_hcolin.fech = '" + mrj.Fecha + "' " +
                                                                 " and p_hcolin.inci_id = '" + this.LasInci.Find(x => x.Codigo == "61").Identificador + "' ");
                        }
                        else
                        {
                            // Cambio estatus a P
                            new UpdateEnTabla().UpdateInstr(_mn, "update p_hcolin set p_hcolin.vali = 'P' ",
                                                                 " and p_hcolin.trab_id = '" + mrj.TrabId + "' " +
                                                                 " and p_hcolin.fech = '" + mrj.Fecha + "' " +
                                                                 " and p_hcolin.inci_id = '" + this.LasInci.Find(x => x.Codigo == "61").Identificador + "' ");
                        }
                    }
                    // Si hay HORASFESTIVO y son <= que rechazadas, pone Estatus R a HORASFESTIVO
                    if (string.IsNullOrEmpty(mrj.Estatus62Festivo) == false && mrj.HorasFestivo != 0)
                    {
                        if (mrj.HorasFestivo <= mrj.CasuisticaRechazadas)
                        {
                            new UpdateEnTabla().UpdateInstr(_mn, "update p_hcolin set p_hcolin.vali = 'R' ",
                                                                 " and p_hcolin.trab_id = '" + mrj.TrabId + "' " +
                                                                 " and p_hcolin.fech = '" + mrj.Fecha + "' " +
                                                                 " and p_hcolin.inci_id = '" + this.LasInci.Find(x => x.Codigo == "62").Identificador + "' ");
                        }
                    }
                }

                // Siempre saca resumen en Excel, actualizar los valores
                MatriciRetroListaFin _resu = this.Rdo.Find(x => x.TrabId == mrj.TrabId && x.Fecha == mrj.Fecha);
                if (_resu != null)
                {
                    _resu.FlexibleDeHcoCab = mrj.FlexibleDeHcoCab;
                    _resu.AcumuladoSFlexPartida = mrj.AcumuladoSFlexPartida;
                    _resu.DescuentoNominaIni = mrj.DescuentoNominaIni;
                    _resu.DescuentoNominaCalculado = mrj.DescuentoNominaCalculado;
                    _resu.PulPos = mrj.PulPos;
                    _resu.Disfrute = mrj.Disfrute;
                    _resu.Extras = mrj.Extras;
                    _resu.Flexible = mrj.Flexible;
                    _resu.Normales = mrj.Normales;
                    _resu.PulPosIni = mrj.PulPosIni;
                    _resu.DisfruteIni = mrj.DisfruteIni;
                    _resu.ExtrasIni = mrj.ExtrasIni;
                    _resu.FlexibleIni = mrj.FlexibleIni;
                    _resu.NormalesIni = mrj.NormalesIni;
                    _resu.PulPosVali = mrj.PulPosVali;
                    _resu.DisfruteVali = mrj.DisfruteVali;
                    _resu.ExtrasVali = mrj.ExtrasVali;
                    _resu.FlexibleVali = mrj.FlexibleVali;
                    _resu.NormalesVali = mrj.NormalesVali;
                    _resu.PulPosOblg = mrj.PulPosOblg;
                    _resu.PulPosOblgIni = mrj.PulPosOblgIni;
                    _resu.PulPosOblgVali = mrj.PulPosOblgVali;
                    _resu.IncidenciaCmabiadaSegunFechas = this.IncidenciaCambiadaSegunFechas;
                }

                if (mrj.PulPos != mrj.PulPosIni || mrj.Disfrute != mrj.DisfruteIni ||
                    mrj.Extras != mrj.ExtrasIni || mrj.Flexible != mrj.FlexibleIni ||
                    mrj.Normales != mrj.NormalesIni ||
                    mrj.PulPosOblg != mrj.PulPosOblgIni ||
                    mrj.DescuentoNominaCalculado != mrj.DescuentoNominaIni)
                {
                    this.AlgunCambio = "S"; // Switch si ha habido cambios en el proeso entero
                    mrj.HaCambiado = "S"; // Switch si ha habido cambio para esta Fecha-Trabajador
                }
            }

            if (this.AlgunCambio == "N")
            {
                return "N";
            }

            // Se ha ejecutado este calculo para GRABAR. H grabado anteriormente.
            // Ahora ha de calcular el pijama actual.
            if (SoloExcel == false)
            {
                // Antes de calcular el Pijama, montar una lista para que calcule
                // el Pijama solo a los trabajadores a los que se le haya cambiado algo
                string[] _trabidX = new string[0]; List<string> _TrabsIdsX = new List<string>();
                foreach (MatriciRetroListaFin _cadaX in this.Rdo.Where(x => x.HaCambiado == "S"))
                {
                    if (_TrabsIdsX.Find(s => s == _cadaX.TrabId.ToString()) == null)
                    {
                        _TrabsIdsX.Add(_cadaX.TrabId.ToString());
                    }
                }
                foreach (MatriciCreada55 _masestas in CreadosPor55YAvisos)
                {
                    if (_TrabsIdsX.Find(s => s == _masestas.TrabId.ToString()) == null)
                    {
                        _TrabsIdsX.Add(_masestas.TrabId.ToString());
                    }
                }
                _trabidX = _TrabsIdsX.ToArray();


                ///////////////////////////////////////////////////////////
                // Antes de salir del programa llamar al cálculo del pijama
                // Monta las fechas que necesita la llamada al Pijama (Today)
                string[] ArgsDiasDESDE = _mn.MontaFechas(_mn, "C", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Month, "N").Split(new Char[] { '|' });
                DateTime _desdefechadiario = Convert.ToDateTime(ArgsDiasDESDE[0]);
                DateTime _hastafechadiario = Convert.ToDateTime(ArgsDiasDESDE[1]);

                DefinicionListadosCab _lisCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + 7 + "' ")[0];
                List<DefinicionListadosLin> _lisLin = new DefinicionListadosLin().ListaDefinicionListadosLin(_mn, " p_definicionlistadoslin.codi_id = '" + _elListadoCab.Id + "' ");

                this.LosDatosDePartida = new HcoLin().GetPersonalizadoDatosDePartida(_mn,
                                          -1,                                // Desde-Hasta Empresa
                                          "", "",                            // Desde-Hasta Trabajador
                                          "C",                               // Pant_tipomes 
                                          _hFecha.Year,                      // Pant_ano
                                           1, 12,                            // Pant_desdemes, Pant_hastames
                                          "01/01/" + _hFecha.Year,            // Pant_desdefecha
                                          _hFecha.ToShortDateString(),       // Pant_hastafecha
                                          "A",                               // Secciones Históricas ó Actuales
                                          false,                             // Sólo activos
                                          false,                             // Sólo bajas
                                          false,                             // Formato Plantilla (sólo ZFPamplona a true)
                                          false,                             // Aplicar fecha de válidez en listados
                                          null,                              // Lista de solo estos Trabajadores
                                          IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                                          "TR-PijamaMatrici",                // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                                          "Todos",                           // Vacío ó un código de Seccón ó un código de Trabajador 
                                          0,                                 // Cuantas lines de p_DefinicionListadLin tiene la casuistica de la Y
                                          this.LosTrabCP,                    // Maestro TrabajadoresCP
                                          this.LasInci,                      // Maestro de Incidencias
                                          _condicionvuelta,                  // Otra condicion añadida
                                          "N");                              // Busca por lista de solo estas incidencias (no es un listado P00T00)

                _lapresyplan = new HcoLin().PresenciaYPlanifDeCabecera(_mn,
                                                      "",
                                                      "C",
                                                      DateTime.Today.Year, 1, 12,
                                                      " and p_hcocab.stat <> 'X' ");

                List<CrystalImpimir> _datos = new MatriciPijama().GenerarPijama(_mn,
                                                      7,                                     // Id del Listado Pijama
                                                      -1,                                    // Empresa
                                                      "",                                    // Un solo trabajador
                                                      DateTime.Today.Year.ToString(),        // Año
                                                      "C",                                   // Usar Dias de Cierre 
                                                      "1".ToString(),                        // Desde Mes
                                                      _hastafechadiario.Month.ToString(),    // Hasta Mes
                                                      _desdefechadiario.ToShortDateString(), // Desde fecha
                                                      _hastafechadiario.ToShortDateString(), // Hasta Fecha
                                                      _trabidX,                              // Lista de solo estos trabajadores 
                                                      _lisCab,
                                                      _lisLin,
                                                      this.LosTrabCP,
                                                      _lapresyplan,
                                                      this.LosDatosDePartida,
													  false);   // Bajas NO
                if (_datos != null)
                {
                    new MatriciPijama().BorradoPrevioPijama(_mn, this.SoloEsteTrab.Empresa, this.SoloEsteTrab.CodigoTrabajador);
                    new MatriciPijama().CrearPijama(_mn, _datos.OrderBy(x => x.Emple).ThenBy(x => x.Numli).ToList());
                }
            }

            // Siempre genera el fichero log
            return this.GenerarFicheroLogRetroActivo(_mn, this.Rdo, DesdeFecha, HastaFecha, SoloExcel);
        }

        public void RecalcularExceso(int codigoincidencia, decimal minutosincidencia)
        {
            this.NuevoExceso = 0; int _nuevosminutos = 0; decimal minutosexceso = 0;
            decimal _flexibleRechazado = 0;

            if (this.FlexibleVali == "P" || this.FlexibleVali == "R")
            {
                _flexibleRechazado = this.Flexible;
                this.Flexible = 0;
            }
            minutosexceso = minutosincidencia + this.Flexible;
            this.Normales = this.Normales - this.Flexible;
            this.Flexible = 0;

            // Sobre el valor dela 76-PULMON POSITIVO 66-H.EXTRAS A DISFRUTAR
            // 80-HORAS EXTRAS
            if (this.ValorQAcumFlexDiaAnterior < 0)
            {
                _nuevosminutos = Convert.ToInt32(minutosexceso) + this.ValorQAcumFlexDiaAnterior;
            }
            else
            {
                _nuevosminutos = Convert.ToInt32(minutosexceso);
            }

            if (_nuevosminutos < 60)
            {
                this.NuevoExceso = 0;
            }
            else
            {
                this.NuevoExceso = (_nuevosminutos / 30) * 30;
            }

            switch (codigoincidencia)
            {
                case 76: { this.PulPos = this.NuevoExceso; break; }
                case 66: { this.Disfrute = this.NuevoExceso; break; }
                case 80: { this.Extras = this.NuevoExceso; break; }
            }

            // Nuevo valor a Flexible y Normales
            this.Flexible = Convert.ToInt32(minutosexceso) - this.NuevoExceso + _flexibleRechazado;
            this.Normales = this.Normales + this.Flexible - _flexibleRechazado;
        }

        public void GrabaNuevosValores(ManagerNomina _mn,
                                       string CodigoInci,
                                       decimal ValorIni,
                                       decimal ValorFin,
                                       string EstatusValidacion,
                                       int Numlin,
                                       MatriciRetroListaFin Datos,
                                       bool SoloExcel)
        {
            if (ValorIni != ValorFin)
            {
                Incidencias _estainci = this.LasInci.Find(x => x.Codigo == CodigoInci);
                this.InciAComprobarSiCambia = _estainci.Identificador;

                if (SoloExcel == false)
                {
                    new HcoLin().BorrarMaestroHcoLinTrabInciFech(_mn,
                                                             Datos.TrabId,
                                                             Datos.Fecha,
                                                             _estainci.Identificador);
                }

                if (ValorFin != 0)
                {
                    HcoLin _estal = new HcoLin();
                    _estal.Trab = Datos.TrabId;
                    _estal.FechaIncidencia = Datos.Fecha;
                    _estal.Inci = this.LasInci.Find(x => x.Codigo == CodigoInci).Identificador;
                    _estal.Inci = _estal.Inci;

                    // Grabar con el Estatus de Validación original
                    _estal.Vali = EstatusValidacion;
                    // Si no tiene Estatus inicial (ha generado la incidencia de cero -nueva-)
                    if (string.IsNullOrEmpty(_estal.Vali))
                    {
                        // Para todos Pendiente...
                        _estal.Vali = "P";
                        // ...excepto para Pulmón y Flexible, que se queda el Estatus a 'S'
                        if (this.LasInci.Find(x => x.Codigo == CodigoInci).Codigo == "76" ||
                            this.LasInci.Find(x => x.Codigo == CodigoInci).Codigo == "99")
                        {
                            _estal.Vali = "S";
                        }
                    }

                    _estal.Numero = Numlin;
                    _estal.Tiempo = _mn.Convertir_MinutosIntAFormatoDecimal(ValorFin);

                    _estal.Status = "S";
                    _estal.Div1 = Convert.ToInt32(Datos.Div1Id);
                    _estal.Div2 = Convert.ToInt32(Datos.Div2Id);
                    _estal.Div3 = Convert.ToInt32(Datos.Div3Id);
                    _estal.Div4 = Convert.ToInt32(Datos.Div4Id);
                    _estal.Horr = Convert.ToInt32(Datos.HorarioCodigo);

                    // Ver si hay que cambiar el codigo de la incidencia segun la fecha que estamos tratando
                    // (para actu='S')
                    if (this.LasIncidenciasCambios.Count > 0)
                    {
                        TrabajadoresCambioIncidencia _acrear = this.LasIncidenciasCambios.FirstOrDefault(x => x.Cuma_id == _estal.Inci &&
                                                                                                    x.Trab_id == _estal.Trab &&
                                                                                                    //x.Actu == "S" &&
                                                                                                    _estal.FechaIncidencia >= x.Desdf &&
                                                                                                    _estal.FechaIncidencia <= x.Hastaf);
                        if (_acrear != null)
                        {
                            _estal.Inci = _acrear.Cume_id;
                            this.IncidenciaCambiadaSegunFechas = this.LasInci.Find(x => x.Identificador == _estal.Inci);
                        }
                    }

                    if (SoloExcel == false)
                    {
                        _estal.ActualizarMaestroHcoLin(_mn, _estal, "CRE");
                    }
                }
            }
        }

        public string GenerarFicheroLogRetroActivo(ManagerNomina _mn, List<MatriciRetroListaFin> Datos,
                                                   string DesdeF, string HastaF,
                                                   bool SoloExcel)
        {
            string _canooriginal = "";
            ParametrosCP _este = new ParametrosCP().Get_ParametrosCP(_mn);
            _canooriginal = _este.Cano;
            if (string.IsNullOrEmpty(_canooriginal))
            {
                return "-1";
            }
            string _nombreficherofinal = _canooriginal.Substring(_canooriginal.LastIndexOf('\\') + 1);
            string _nombresolofichero = "Retro" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
            string _nombreficherofinalconfecha = @"\\Retroactivo\\" + _nombresolofichero;

            // Cambiar el nombre del fichero (habitualmente fchronos por estancia.txt)
            //_este.Cano = _este.Cano.Replace(_nombreficherofinal, "Retroactivo.csv");
            _canooriginal = _canooriginal.Replace(_nombreficherofinal, _nombreficherofinalconfecha);

            FileInfo aCopiar = new FileInfo(_canooriginal);

            // Borrar el fichero que ya existia
            if (aCopiar.Exists)
            {
                aCopiar.Delete();
            }
            // Crear el fichero
            if (!File.Exists(_canooriginal))
            {
                TextWriter excelDoc = new StreamWriter(_canooriginal);

                string s01 = ""; string s02 = ""; string s03 = ""; string s04 = ""; string s05 = ""; string s06 = "";
                string s07 = ""; string s08 = ""; string s09 = ""; string s10 = ""; string s11 = ""; string s12 = "";
                string s13 = ""; string s14 = ""; string s15 = ""; string s16 = "";
                string _incicambiada = "";

                // Dto Nom. Calculado
                string dtonomI = ""; string dtonomF = "";
                string pulposI = ""; string pulposF = ""; string pulposV = "";
                string disfruI = ""; string disfruF = ""; string disfruV = "";
                string extrasI = ""; string extrasF = ""; string extrasV = "";
                string flexibI = ""; string flexibF = ""; string flexibV = "";
                string normalI = ""; string normalF = ""; string normalV = "";
                string pulposoblgI = ""; string pulposoblgF = ""; string pulposoblgV = "";

                excelDoc.WriteLine("Fechas: " + DesdeF + " - " + HastaF);

                excelDoc.WriteLine("TRABAJADOR" + ";" +
                                   "NOMBRE" + ";" +
                                   "FECHA" + ";" +

                                   "FLEXDIA -1" + ";" +
                                   "FLEXACUMULADO" + ";" +

                                   "DTO.NOMINAINI" + ";" +
                                   "DTO.NOMINAFIN" + ";" +

                                   "PULPOSINI" + ";" +
                                   "PULPOSFIN" + ";" +
                                   "PULPOSSTAT" + ";" +

                                   "DISFRUTEINI" + ";" +
                                   "DISFRUTEFIN" + ";" +
                                   "DISFRUTESTAT" + ";" +

                                   "EXTRASINI" + ";" +
                                   "EXTRASFIN" + ";" +
                                   "EXTRASSTAT" + ";" +

                                   "FLEXIBLEINI" + ";" +
                                   "FLEXIBLEFIN" + ";" +
                                   "FLEXIBLESTAT" + ";" +

                                   "NORMALESINI" + ";" +
                                   "NORMALESFIN" + ";" +
                                   "NORMALESSTAT" + ";" +

                                   "PPOSOBLGINI" + ";" +
                                   "PPOSOBLGFIN" + ";" +
                                   "PPOSOBLGSTAT" + ";" +

                                   "NUEVAGENERADA");


                foreach (MatriciRetroListaFin _cada in Datos.Where(x => x.HaCambiado == "S").OrderBy(x => x.CodigoTrabajador).ToList())
                {
                    s01 = ""; s02 = ""; s03 = ""; s04 = ""; s05 = ""; s06 = "";
                    s07 = ""; s08 = ""; s09 = ""; s10 = ""; s11 = ""; s12 = "";
                    s13 = ""; s14 = ""; s15 = ""; s16 = ""; _incicambiada = "";

                    if (_cada.FlexibleDeHcoCab != 0) { s14 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.FlexibleDeHcoCab).ToString("N02"); }
                    if (_cada.AcumuladoSFlexPartida != 0) { s01 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.AcumuladoSFlexPartida).ToString("N02"); }

                    if (_cada.DescuentoNominaCalculado != 0) { s12 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.DescuentoNominaCalculado).ToString("N02"); }
                    if (_cada.DescuentoNominaIni != 0) { s13 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.DescuentoNominaIni).ToString("N02"); }

                    if (_cada.PulPosIni != 0) { s02 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.PulPosIni).ToString("N02"); }
                    if (_cada.DisfruteIni != 0) { s03 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.DisfruteIni).ToString("N02"); }
                    if (_cada.ExtrasIni != 0) { s04 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.ExtrasIni).ToString("N02"); }
                    if (_cada.FlexibleIni != 0) { s05 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.FlexibleIni).ToString("N02"); }
                    if (_cada.NormalesIni != 0) { s06 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.NormalesIni).ToString("N02"); }

                    if (_cada.PulPos != 0) { s07 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.PulPos).ToString("N02"); }
                    if (_cada.Disfrute != 0) { s08 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.Disfrute).ToString("N02"); }
                    if (_cada.Extras != 0) { s09 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.Extras).ToString("N02"); }
                    if (_cada.Flexible != 0) { s10 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.Flexible).ToString("N02"); }
                    if (_cada.Normales != 0 && _cada.NormalesIni != 0) { s11 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.Normales).ToString("N02"); }

                    if (_cada.PulPosOblgIni != 0) { s15 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.PulPosOblgIni).ToString("N02"); }
                    if (_cada.PulPosOblg != 0) { s16 = _mn.Convertir_MinutosIntAFormatoDecimal(_cada.PulPosOblg).ToString("N02"); }


                    dtonomI = ""; dtonomF = "";
                    pulposI = ""; pulposF = ""; pulposV = "";
                    disfruI = ""; disfruF = ""; disfruV = "";
                    extrasI = ""; extrasF = ""; extrasV = "";
                    flexibI = ""; flexibF = ""; flexibV = "";
                    normalI = ""; normalF = ""; normalV = "";
                    pulposoblgI = ""; pulposoblgF = ""; pulposoblgV = "";

                    if (s13 != s12) { dtonomI = s13; dtonomF = s12; }
                    if (s02 != s07)
                    {
                        pulposI = s02; pulposF = s07;
                        pulposV = _cada.PulPosVali;
                        if (string.IsNullOrEmpty(pulposV)) { pulposV = "S"; }
                    }
                    if (s03 != s08)
                    {
                        disfruI = s03;
                        disfruF = s08;
                        disfruV = _cada.DisfruteVali;
                        if (string.IsNullOrEmpty(disfruV)) { disfruV = "S"; }
                    }
                    if (s04 != s09)
                    {
                        extrasI = s04;
                        extrasF = s09;
                        extrasV = _cada.ExtrasVali;
                        if (string.IsNullOrEmpty(extrasV)) { extrasV = "S"; }
                    }
                    if (s05 != s10)
                    {
                        flexibI = s05;
                        flexibF = s10;
                        flexibV = _cada.FlexibleVali;
                        if (string.IsNullOrEmpty(flexibV)) { flexibV = "S"; }
                    }
                    if (s06 != s11)
                    {
                        normalI = s06;
                        normalF = s11;
                        normalV = _cada.NormalesVali;
                        if (string.IsNullOrEmpty(normalV)) { normalV = "S"; }
                    }
                    if (s16 != s15)
                    {
                        pulposoblgI = s15; pulposF = s16;
                        pulposoblgV = _cada.PulPosOblgVali;
                        if (string.IsNullOrEmpty(pulposoblgV)) { pulposoblgV = "S"; }
                    }

                    if (_cada.IncidenciaCmabiadaSegunFechas != null)
                    {
                        _incicambiada = _cada.IncidenciaCmabiadaSegunFechas.CodigoYNombre;
                    }

                    excelDoc.WriteLine(
                            _cada.CodigoTrabajador + ";" +
                            _cada.ApellidosNombre + ";" +
                            _cada.Fecha.ToShortDateString() + ";" +
                            s14 + ";" +
                            s01 + ";" +
                            dtonomI + ";" + dtonomF + ";" +
                            pulposI + ";" + pulposF + ";" + pulposV + ";" +
                            disfruI + ";" + disfruF + ";" + disfruV + ";" +
                            extrasI + ";" + extrasF + ";" + extrasV + ";" +
                            flexibI + ";" + flexibF + ";" + flexibV + ";" +
                            normalI + ";" + normalF + ";" + normalV + ";" +
                            pulposoblgI + ";" + pulposoblgF + ";" + pulposoblgV + ";" +
                            _incicambiada);

                    if (SoloExcel == false)
                    {
                        new UpdateEnTabla().UpdateInstr(_mn,
                                                        "update p_hcocab " +
                                                        "set p_hcocab.obso = 'Retroactivo aplicado (" + _nombresolofichero + ")' ",
                                                        " and p_hcocab.trab_id = '" + _cada.TrabId + "' and fech = '" + _cada.Fecha + "'");
                    }

                }

                // Añadir a cola los creados 55
                foreach (MatriciCreada55 _masestas in CreadosPor55YAvisos)
                {
                    excelDoc.WriteLine(
                           _masestas.Codigo + ";" +
                           _masestas.ApelidosYNombre + ";" +
                           _masestas.Fecha.ToShortDateString() + ";" +
                           "Creada: " + _masestas.InciCreada.CodigoYNombre + ";" +
                           ";" +
                           ";" + ";" +
                           ";" + ";" + ";" +
                           ";" + ";" + ";" +
                           ";" + ";" + ";" +
                           ";" + ";" + ";" +
                           ";" + ";" + ";" +
                           ";" + ";" + ";");

                    if (SoloExcel == false)
                    {
                        new UpdateEnTabla().UpdateInstr(_mn,
                                                     "update p_hcocab " +
                                                     "set p_hcocab.obso = 'Retroactivo cambiada 55 por " + _masestas.InciCreada.CodigoYNombre + "'  ",
                                                     " and p_hcocab.trab_id = '" + _masestas.TrabId + "' and fech = '" + _masestas.Fecha + "'");
                    }
                }

                excelDoc.Flush();
                excelDoc.Close();
            }

            return new Traduccion().Traduce(_mn, "Fichero Ok. " + _canooriginal);
        }

        public void ActualizarSiGeneraHExtras(ManagerNomina _mn,
                                              DateTime EnEstaFEcha,
                                              List<TrabajadoresSituaciones> SituacionFechas)
        {
            // Si hay datos en p_TrabajadoresSituaciones
            if (SituacionFechas != null)
            {
                if (SituacionFechas.Count > 0)
                {
                    // Hay datos en p_TrabajadoresSituaciones para este trabajador
                    foreach (TrabajadoresSituaciones _estas in SituacionFechas)
                    {
                        // Si este rango no tiene fecha hasta, sigue pudiendo generar HExtras
                        if (_estas.HastaF == DateTime.MinValue)
                        {
                            this.TR.Hoex = "S";
                            break;
                        }
                        // Si esta fecha que estamos calculando esta entre el desde / hasta,
                        // si se le puede generar HExtras
                        if (EnEstaFEcha >= _estas.DesdeF && EnEstaFEcha <= _estas.HastaF)
                        {
                            this.TR.Hoex = "S";
                            continue;
                        }
                        else
                        {
                            this.TR.Hoex = "N";
                        }
                    }
                }
            }
        }

        public void ActualizarSiGeneraIncidenciasDeLaFicha(ManagerNomina _mn,
                                                           DateTime EnEstaFecha,
                                                           List<TrabajadoresIncPermitidas> IncidFechas)
        {

            TrabajadoresCP _trtmp = new TrabajadoresIncPermitidas().ActualizarSiGeneraIncidenciasDeLaFicha(
                     _mn, EnEstaFecha, IncidFechas, this.TR, this.IncidenciaCero, null, null, "S", "N");
            this.TR.Inc1 = _trtmp.Inc1; this.TR.Inc2 = _trtmp.Inc2; this.TR.Inc3 = _trtmp.Inc3; this.TR.Inc4 = _trtmp.Inc4; this.TR.Inc5 = _trtmp.Inc5;
            this.TR.Inc6 = _trtmp.Inc6; this.TR.Inc7 = _trtmp.Inc7; this.TR.Inc8 = _trtmp.Inc8; this.TR.Inc9 = _trtmp.Inc9; this.TR.In10 = _trtmp.In10;
            this.TR.In11 = _trtmp.In11; this.TR.In12 = _trtmp.In12; this.TR.In13 = _trtmp.In13; this.TR.In14 = _trtmp.In14; this.TR.In15 = _trtmp.In15;
            this.TR.In16 = _trtmp.In16; this.TR.In17 = _trtmp.In17; this.TR.In18 = _trtmp.In18; this.TR.In19 = _trtmp.In19; this.TR.In20 = _trtmp.In20;
            this.TR.Val1 = _trtmp.Val1; this.TR.Val2 = _trtmp.Val2; this.TR.Val3 = _trtmp.Val3; this.TR.Val4 = _trtmp.Val4; this.TR.Val5 = _trtmp.Val5;
            this.TR.Val6 = _trtmp.Val6; this.TR.Val7 = _trtmp.Val7; this.TR.Val8 = _trtmp.Val8; this.TR.Val9 = _trtmp.Val9; this.TR.Va10 = _trtmp.Va10;
            this.TR.Va11 = _trtmp.Va11; this.TR.Va12 = _trtmp.Va12; this.TR.Va13 = _trtmp.Va13; this.TR.Va14 = _trtmp.Va14; this.TR.Va15 = _trtmp.Va15;
            this.TR.Va16 = _trtmp.Va16; this.TR.Va17 = _trtmp.Va17; this.TR.Va18 = _trtmp.Va18; this.TR.Va19 = _trtmp.Va19; this.TR.Va20 = _trtmp.Va20;

            // Por cada trabajador: marcar si se le puede generar Pulmon, Horas EXtras o Disfrute
            // Depende de si esa incidencia esta en su ficha
            this.PuedePulmon = "N"; this.PuedeExtras = "N"; this.PuedeDisfrute = "N";
            if ((this.TR.Inc1 == 53 && this.TR.Val1 == Convert.ToDecimal("999,99")) || (this.TR.Inc2 == 53 && this.TR.Val2 == Convert.ToDecimal("999,99")) || (this.TR.Inc3 == 53 && this.TR.Val3 == Convert.ToDecimal("999,99")) || (this.TR.Inc4 == 53 && this.TR.Val4 == Convert.ToDecimal("999,99")) || (this.TR.Inc5 == 53 && this.TR.Val5 == Convert.ToDecimal("999,99")) ||
                 (this.TR.Inc6 == 53 && this.TR.Val6 == Convert.ToDecimal("999,99")) || (this.TR.Inc7 == 53 && this.TR.Val7 == Convert.ToDecimal("999,99")) || (this.TR.Inc8 == 53 && this.TR.Val8 == Convert.ToDecimal("999,99")) || (this.TR.Inc9 == 53 && this.TR.Val9 == Convert.ToDecimal("999,99")) || (this.TR.In10 == 53 && this.TR.Va10 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In11 == 53 && this.TR.Va11 == Convert.ToDecimal("999,99")) || (this.TR.In12 == 53 && this.TR.Va12 == Convert.ToDecimal("999,99")) || (this.TR.In13 == 53 && this.TR.Va13 == Convert.ToDecimal("999,99")) || (this.TR.In14 == 53 && this.TR.Va14 == Convert.ToDecimal("999,99")) || (this.TR.In15 == 53 && this.TR.Va15 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In16 == 53 && this.TR.Va16 == Convert.ToDecimal("999,99")) || (this.TR.In17 == 53 && this.TR.Va17 == Convert.ToDecimal("999,99")) || (this.TR.In18 == 53 && this.TR.Va18 == Convert.ToDecimal("999,99")) || (this.TR.In19 == 53 && this.TR.Va19 == Convert.ToDecimal("999,99")) || (this.TR.In20 == 53 && this.TR.Va20 == Convert.ToDecimal("999,99")))
            {
                this.PuedePulmon = "S"; // Id de la incidencia 76-PULMON POSITIVO es el 53
            }
            if ((this.TR.Inc1 == 43 && this.TR.Val1 == Convert.ToDecimal("999,99")) || (this.TR.Inc2 == 43 && this.TR.Val2 == Convert.ToDecimal("999,99")) || (this.TR.Inc3 == 43 && this.TR.Val3 == Convert.ToDecimal("999,99")) || (this.TR.Inc4 == 43 && this.TR.Val4 == Convert.ToDecimal("999,99")) || (this.TR.Inc5 == 43 && this.TR.Val5 == Convert.ToDecimal("999,99")) ||
                 (this.TR.Inc6 == 43 && this.TR.Val6 == Convert.ToDecimal("999,99")) || (this.TR.Inc7 == 43 && this.TR.Val7 == Convert.ToDecimal("999,99")) || (this.TR.Inc8 == 43 && this.TR.Val8 == Convert.ToDecimal("999,99")) || (this.TR.Inc9 == 43 && this.TR.Val9 == Convert.ToDecimal("999,99")) || (this.TR.In10 == 43 && this.TR.Va10 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In11 == 43 && this.TR.Va11 == Convert.ToDecimal("999,99")) || (this.TR.In12 == 43 && this.TR.Va12 == Convert.ToDecimal("999,99")) || (this.TR.In13 == 43 && this.TR.Va13 == Convert.ToDecimal("999,99")) || (this.TR.In14 == 43 && this.TR.Va14 == Convert.ToDecimal("999,99")) || (this.TR.In15 == 43 && this.TR.Va15 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In16 == 43 && this.TR.Va16 == Convert.ToDecimal("999,99")) || (this.TR.In17 == 43 && this.TR.Va17 == Convert.ToDecimal("999,99")) || (this.TR.In18 == 43 && this.TR.Va18 == Convert.ToDecimal("999,99")) || (this.TR.In19 == 43 && this.TR.Va19 == Convert.ToDecimal("999,99")) || (this.TR.In20 == 43 && this.TR.Va20 == Convert.ToDecimal("999,99")))
            {
                this.PuedeDisfrute = "S"; // // Id de la incidencia 66-H.EXTRAS A DISFRUTAR es el 43
            }
            if ((this.TR.Inc1 == 57 && this.TR.Val1 == Convert.ToDecimal("999,99")) || (this.TR.Inc2 == 57 && this.TR.Val2 == Convert.ToDecimal("999,99")) || (this.TR.Inc3 == 57 && this.TR.Val3 == Convert.ToDecimal("999,99")) || (this.TR.Inc4 == 57 && this.TR.Val4 == Convert.ToDecimal("999,99")) || (this.TR.Inc5 == 57 && this.TR.Val5 == Convert.ToDecimal("999,99")) ||
                 (this.TR.Inc6 == 57 && this.TR.Val6 == Convert.ToDecimal("999,99")) || (this.TR.Inc7 == 57 && this.TR.Val7 == Convert.ToDecimal("999,99")) || (this.TR.Inc8 == 57 && this.TR.Val8 == Convert.ToDecimal("999,99")) || (this.TR.Inc9 == 57 && this.TR.Val9 == Convert.ToDecimal("999,99")) || (this.TR.In10 == 57 && this.TR.Va10 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In11 == 57 && this.TR.Va11 == Convert.ToDecimal("999,99")) || (this.TR.In12 == 57 && this.TR.Va12 == Convert.ToDecimal("999,99")) || (this.TR.In13 == 57 && this.TR.Va13 == Convert.ToDecimal("999,99")) || (this.TR.In14 == 57 && this.TR.Va14 == Convert.ToDecimal("999,99")) || (this.TR.In15 == 57 && this.TR.Va15 == Convert.ToDecimal("999,99")) ||
                 (this.TR.In16 == 57 && this.TR.Va16 == Convert.ToDecimal("999,99")) || (this.TR.In17 == 57 && this.TR.Va17 == Convert.ToDecimal("999,99")) || (this.TR.In18 == 57 && this.TR.Va18 == Convert.ToDecimal("999,99")) || (this.TR.In19 == 57 && this.TR.Va19 == Convert.ToDecimal("999,99")) || (this.TR.In20 == 57 && this.TR.Va20 == Convert.ToDecimal("999,99")))
            //this.TR.Per1 == 57) // Per1 es lo de 'Puede generar esta incidencia'
            {
                this.PuedeExtras = "S"; // Id de la incidencia 80-HORAS EXTRAS es el 57
            }
        }

        // Leer Flexible dia anterior y Dto Nomina 
        public void LeerDatosDePijama(ManagerNomina _mn,
                                      DateTime EnEstaFecha,
                                      DateTime InicioFechaCalculo,
                                      DateTime FinFechaCalculo,
                                      string DesdeTraba, string HastaTraba,
                                      List<TrabajadoresCP> LosTrabajadoresCP,
                                      DefinicionListadosCab ListadoCab,
                                      List<DefinicionListadosLin> ListadoLin,
                                      List<PresenYPlanifCabecera> LaPresyPlan,
                                      List<IncidenciaMesValor> losDatosDePartida,
                                      DateTime PrimeraFechaDesbloqueada)
        {
            List<CrystalImpimir> _sitienedatosono = new List<CrystalImpimir>();
            bool _generarpijama = true; DateTime _des = new DateTime(); DateTime _has = new DateTime();
            if (this.DatosPijamaOtroPeriodo.Count > 0)
            {
                _sitienedatosono = this.DatosPijamaOtroPeriodo.FindAll(x => EnEstaFecha >= x.FechaIniCalculo &&
                                                                            EnEstaFecha <= x.FechaFinCalculo).Take(1).ToList();
                if (_sitienedatosono.Count > 0)
                {
                    _des = _sitienedatosono.FindLast(x => EnEstaFecha >= x.FechaIniCalculo &&
                                                          EnEstaFecha <= x.FechaFinCalculo).FechaIniCalculo;
                    _has = _sitienedatosono.FindLast(x => EnEstaFecha >= x.FechaIniCalculo &&
                                                          EnEstaFecha <= x.FechaFinCalculo).FechaFinCalculo;
                    _generarpijama = false;
                }
            }

            //if (this.DatosPijamaOtroPeriodo.FindAll(x => x.FechaIniCalculo == _des &&
            //                                             x.FechaFinCalculo == _has).Count == 0)
            if (_generarpijama == true)
            {
                string[] Args; string _hacefaltacalcularPijama = "N";
                Args = new MatriciPijama().CalculaoNo(_mn, EnEstaFecha, EnEstaFecha);
                _hacefaltacalcularPijama = Convert.ToString(Args[0]);
                _des = Convert.ToDateTime(Args[1]);
                _has = Convert.ToDateTime(Args[2]);
                List<CrystalImpimir> _ajuntar = new List<CrystalImpimir>();
                _ajuntar = new MatriciPijama().GenerarPijama(_mn,
                                                             7,
                                                             this.SoloEsteTrab.Empresa,
                                                             this.SoloEsteTrab.Codigo,
                                                             EnEstaFecha.Year.ToString(),
                                                             "C",
                                                             "1".ToString(),
                                                             FinFechaCalculo.Month.ToString(),
                                                             _des.ToShortDateString(),
                                                             _has.ToShortDateString(),
                                                             this.ListaTrabidACalcular,
                                                             ListadoCab,
                                                             ListadoLin,
                                                             LosTrabajadoresCP,
                                                             LaPresyPlan,
                                                             losDatosDePartida,
													         false);   // Bajas NO
                _ajuntar.RemoveAll(x => x.Fecha == DateTime.MinValue.ToShortDateString());
                (from cadauno in _ajuntar select cadauno).ToList().ForEach((cadauno) =>
                {
                    cadauno.FechaIniCalculo = _des;
                    cadauno.FechaFinCalculo = _has;
                });

                this.DatosPijamaOtroPeriodo.AddRange(_ajuntar);
            }

            // Obtener Acumulado Flexible Dia Anterior y Dto Nomina dia propio
            this.ValorQAcumFlexDiaAnteriorIni = 0; this.DtoNomiIni = 0;
            this._pijamaotrop = new List<CrystalImpimir>();
            this._pijamaotrop = this.DatosPijamaOtroPeriodo.FindAll(x => x.FechaIniCalculo == _des &&
                                                                         x.FechaFinCalculo == _has &&
                                                                         x.TrabId == this.TR.Trab_id);
            CrystalImpimir _pijdia1 = this._pijamaotrop.Find(x => x.TrabId == this.TR.Trab_id &&
                                                                  x.Fecha == EnEstaFecha.ToShortDateString());
            if (_pijdia1 != null)
            {
                this.ValorQAcumFlexDiaPropio = _mn.Convertir_MinutosDecAFormatoInt(Convert.ToDecimal(_pijdia1.Cabe14));
                this.ValorQAcumFlexDiaAnteriorIni = _mn.Convertir_MinutosDecAFormatoInt(Convert.ToDecimal(_pijdia1.Sflexdiaanterior));
                this.DtoNomiIni = _mn.Convertir_MinutosDecAFormatoInt(Convert.ToDecimal(_pijdia1.Cabe15));
                //this.ValorQAcumFlexDiaAnteriorPARALOG = ValorQAcumFlexDiaAnteriorIni;
            }

            // Solo lo iguala en el primer dia del calculo. El resto del proceso
            // va sumando - restando a este
            //if (EnEstaFecha == InicioFechaCalculo)
            if (EnEstaFecha == PrimeraFechaDesbloqueada)
            {
                this.ValorQAcumFlexDiaAnterior = this.ValorQAcumFlexDiaAnteriorIni;
            }
        }

        public MatriciRetroActivo()
        {

        }
    }

}
