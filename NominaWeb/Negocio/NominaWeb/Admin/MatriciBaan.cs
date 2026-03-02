using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;
using System.Globalization;
namespace NominaWeb
{
    public class MatriciBaan
    {
        #region generacion gestion.txt
        public string GenerarBaan(ManagerNomina _mn,
                                  int NumeroListado,
                                  string DesdeT, string HastaT,
                                  string DesdeF, string HastaF)
        {
            bool _algotratado = false;
            ParametrosCP _parcp = new ParametrosCP().Get_ParametrosCP(_mn);
            if (string.IsNullOrEmpty(_parcp.Cano))
            {
                return new Traduccion().Traduce(_mn, "Error en Parametros CP");
            }
            // Cambiar el nombre del fichero (habitualmente fchronos por gestion.txt)
            string _nombreficherofinal = _parcp.Cano.Substring(_parcp.Cano.LastIndexOf('\\') + 1);
            string _nombreF = _parcp.Cano.Replace(_nombreficherofinal, "gestion.txt");

            try
            {
                DefinicionListadosCab ElListadoCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + NumeroListado + "' ")[0];
                List<DefinicionListadosLin> ElListadoLin = new DefinicionListadosLin().ListaDefinicionListadosLin(_mn, " p_definicionlistadoslin.codi_id = '" + ElListadoCab.Id + "' ");
                List<EmpresasCP> ListaEmpresasCP = new EmpresasCP().ListaEmpresas(_mn);
                List<TrabajadoresCP> ListaTrabajadoresCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
                List<Grupos> MaestroGrupos = new Grupos().ListaMaestroGrupos(_mn, "N");
                List<Incidencias> MaestroIncidencias = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
                // Situacion en MOD (codigo=30)
                List<TrabajadoresSituaciones> _lostrabsitu = new TrabajadoresSituaciones().ListaTrabajadoresSituacion(_mn, -1, 30, "");

                HcoLin _accesohl = new HcoLin();
                MatriciPijama _accesopi = new MatriciPijama();
                int Pant_emp;
                string Pant_desdetra;
                string Pant_hastatra;
                string Pant_tipomes;
                string Pant_tipocale;
                int Pant_ano;
                int Pant_desdemes;
                int Pant_hastames;
                string Pant_desdefecha;
                string Pant_hastafecha;
                string Pant_historicooactual;
                bool Pant_soloactivos;
                bool Pant_solobajas;
                bool Pant_aplicarfechavalidez;
                string[] Pant_Trabas;

                Pant_emp = 1;
                Pant_tipomes = "N";
                //Pant_tipocale = tipocale;
           
                Pant_desdefecha = DesdeF;
                Pant_hastafecha = HastaF;
                Pant_historicooactual = "A";
                Pant_soloactivos = false;
                Pant_solobajas = false;
                Pant_aplicarfechavalidez = true;
                Pant_Trabas = null; //Trabas;
                Pant_desdetra = "";
                Pant_hastatra = "";

                DateTime _desdefecha = DateTime.MinValue;
                DateTime _hastafecha = DateTime.MinValue;
                DateTime _desdefechadiario = DateTime.MinValue;
                DateTime _hastafechadiario = DateTime.MinValue;
                _desdefechadiario = Convert.ToDateTime(DesdeF);
                _hastafechadiario = Convert.ToDateTime(HastaF);

                Pant_ano = _hastafechadiario.Year;
                Pant_desdemes = Convert.ToInt32(1);
                Pant_hastames = Convert.ToInt32(12);

                string _desgloseenlistado = "MT"; string _bazaerror = "";
                DateTime _inianocompensatorias = new DateTime(Pant_ano, 1, 1);

                DateTime _ultimaactualizada = ListaEmpresasCP[0].Fact;

                List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasdiasTODOS = new List<PersonalizadosRdo>();

                // Para no leer tantos datos de la select, se crea una lista
                // con las únicas incidencias que intervienen en el listado
                int _inc = 0;
                List<int> IncidenciasAListar = new List<int>();
                foreach (DefinicionListadosLin _form in ElListadoLin)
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
                // Añadir a cola la incidencia 41-Horas Opcionales (no esta en la definiion del listado)
                IncidenciasAListar.Add(41);

                // Todos los trabajadores que intervienen
                List<HcoCab> _trabestos = new HcoCab().ListaTodoHcoCab(_mn,
                                              " and p_hcocab.fech > '" + _desdefechadiario.AddDays(-1) + "' " +
                                              " and p_hcocab.fech < '" + _hastafechadiario.AddDays(1) + "' " +
                                              " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                                              " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' " +
                                              " and p_trabajadores.trat <> 7 ",
                                              ListaTrabajadoresCP);
                // Valor de Presencia, PLanificado y 41-Horas Opcionales
                // A la columna Valor01 de Planificado se le RESTAN las 41-Horas Opcionales (esto ya esta en GetPersonalizadosMontarResumen)
                // A la columna Valor09 de 43-Vacaciones se le han de SUMAR los minutos de 41-Horas Opcionales (esto lo hacemos aqui)
                // Tambien lee la 51-Compensacion de Jornada para restarle a Valor01, pero ya no hay
                // nadie con esa incidencia
                List<PresenYPlanifCabecera> _lapresyplan = new List<PresenYPlanifCabecera>();
                _lapresyplan = _accesohl.PresenciaYPlanifDeCabecera(_mn, Pant_desdetra, Pant_tipomes, Pant_ano, 1, 12,
                                                                    " and p_hcocab.fech > '" + _desdefechadiario.AddDays(-1).ToString() + "' " +
                                                                    " and p_hcocab.fech < '" + _hastafechadiario.AddDays(1).ToString() + "' " +
                                                                    " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                                                                    " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' ");

                string _condicionvuelta; string _estatusimprimir = "";
                // Primera vuelta: los correctos y aceptados de p_hcocab.stat <> 'X' and p_hcolin.vali in ('S','A')
                // Segunda vuelta: los incorrectos o rechazados de p_hcocab.stat = 'X' or p:hcolin.vali_012 = 'R'
                for (int _vuelta = 1; _vuelta <= 1; _vuelta = _vuelta + 1)
                {
                    if (_vuelta == 1)
                    {
                        _estatusimprimir = "S";
                        _condicionvuelta = " and p_hcocab.stat <> 'X' and p_hcolin.vali in ('S','A') " +
                                           " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                                           " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' ";
                    }
                    else
                    {
                        _estatusimprimir = "X";
                        _condicionvuelta = " and (p_hcocab.stat = 'X' or p_hcolin.vali = 'R') " +
                                           " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                                           " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' ";
                    }

                    List<IncidenciaMesValor> _losdatosano = new List<IncidenciaMesValor>();
                    _losdatosano = _accesohl.GetPersonalizadoDatosDePartida(_mn,
                                     -1,                                // Desde-Hasta Empresa
                                     Pant_desdetra, Pant_hastatra,      // Desde-Hasta Trabajador
                                                                        //Pant_tipomes, Pant_ano, Pant_desdemes, Pant_hastames, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                                                                        //Pant_desdefecha, Pant_hastafecha,  // Desde-Hasta Fecha

                                     Pant_tipomes, Pant_ano, 1, 12, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                                     _desdefechadiario.ToString(), _hastafechadiario.ToString(),  // Desde-Hasta Fecha
                                     Pant_historicooactual,             // Secciones Históricas ó Actuales
                                     Pant_soloactivos,                  // Sólo activos
                                     Pant_solobajas,                    // Sólo bajas
                                     false,                             // Formato Plantilla (sólo ZFPamplona a true)
                                     Pant_aplicarfechavalidez,          // Aplicar fecha de válidez en listados
                                     Pant_Trabas,                       // Trabajadores
                                     IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                                     "TR-PijamaMatrici",                // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                                     "Todos",                           // Vacío ó un código de Seccón ó un código de Trabajador 
                                     ElListadoLin.Where(x => x.Form.Contains("Y")).Count(),
                                     ListaTrabajadoresCP,
                                     MaestroIncidencias,
                                     _condicionvuelta,
                                     "N");
                    if (_losdatosano.Count > 0)
                    {
                        //// Borrar 81-Amortizadas, 41-Opcionales y 43-Vacaciones la 1ª semana del año
                        //(from cadauno in _losdatosano.FindAll(x => ((x.Fech >= Convert.ToDateTime("01/01/2018") && x.Fech <= Convert.ToDateTime("07/01/2018")) &&
                        //                             (x.IncidenciaCodigo == 41 || x.IncidenciaCodigo == 43 || x.IncidenciaCodigo == 81)))
                        // select cadauno).ToList().ForEach((cadauno) =>
                        // {
                        //     cadauno.Valor = 0; cadauno.ValorMinutos = 0;
                        // });

                        // Solo tener en cuenta la 69-Horas Normales si el planificado para ese dia ha sido cero
                        (from cadauno in _losdatosano.FindAll(x => x.IncidenciaCodigo == 69)
                         select cadauno).ToList().ForEach((cadauno) =>
                         {
                             PresenYPlanifCabecera _prpl = _lapresyplan.Find(x => x.Fecha == cadauno.Fech && x.Trab_Id == cadauno.TrabajadorId);
                             if (_prpl != null)
                             {
                                 if (_prpl.Planificado != 0)
                                 {
                                     cadauno.Valor = 0; cadauno.ValorMinutos = 0;
                                 }
                             }
                         });

                        // Para la proxima funcion GetPersonalizadosMontarResumen, decir que no va por meses
                        (from cadadato in _losdatosano select cadadato).ToList().ForEach((cadadato) =>
                        {
                            cadadato.Mes = 99;
                        });

                        // Una vez leidos todos los datos, ahora por cada Trabajador 
                        List<HcoCab> _todosestos = _trabestos.GroupBy(x => new { x.Trab }).Select(group => group.First()).ToList();
                        foreach (var _estetrabid in _todosestos)
                        {
                            TrabajadoresCP _tr = ListaTrabajadoresCP.Find(X => X.Trab_id == _estetrabid.Trab);
                            _bazaerror = _tr.CodigoEmpresa + " " + _tr.CodigoTrabajador;

                            List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasdiario = new List<PersonalizadosRdo>();
                            List<IncidenciaMesValor> _soloestetrab = _losdatosano.FindAll(x => x.TrabajadorId == _tr.Trab_id);
                            List<PresenYPlanifCabecera> _soloestetrabpresyplan = _lapresyplan.FindAll(x => x.Trab_Id == _tr.Trab_id);

                            // Por cada dia
                            for (DateTime _fecha = Convert.ToDateTime(Pant_desdefecha); _fecha <= Convert.ToDateTime(Pant_hastafecha); _fecha = _fecha.AddDays(1.0))
                            {
                                _bazaerror = _tr.CodigoEmpresa + " " + _tr.CodigoTrabajador + " Dia " + _fecha;
                                if (_fecha > _ultimaactualizada)
                                {
                                    break;
                                }

                                // 'Fabricar' las columnas del listado (acumula suma de incidencias por columnas)
                                // segun los datos leidos
                                List<IncidenciaMesValor> _soloestetrabdiario = _soloestetrab.FindAll(x => x.TrabajadorId == _tr.Trab_id && x.Fech == _fecha);
                                List<PresenYPlanifCabecera> _soloestetrabdiariopresyplan = _soloestetrabpresyplan.FindAll(x => x.Trab_Id == _tr.Trab_id && x.Fecha == _fecha);
                                List<PersonalizadosRdo> _este = _accesohl.GetPersonalizadosMontarResumen(_mn,
                                                                                             _soloestetrabdiario,
                                                                                             _soloestetrabdiariopresyplan,
                                                                                             ElListadoCab,
                                                                                             ElListadoLin,
                                                                                             IncidenciasAListar,
                                                                                             "N", // Sí agrupar por meses
                                                                                             _desgloseenlistado, // Agrupar datos por trab o secc/mes
                                                                                             null, // No busca ninguna seccion ni trabajador// Aunque no haya dato, se crea la línea vacía
                                                                                             _fecha,
                                                                                             _fecha, -1,
                                                                                             ListaTrabajadoresCP,
                                                                                             null, false);

                                if (_este.Count > 0)
                                {
                                    _este[0].NombMesCorto = "";
                                    _este[0].NomDiv4 = "";
                                    _este[0].TipoLinea = "S";
                                    _este[0].Consecutivo = -1;
                                    _este[0].Mes = -1;
                                    _este[0].NombreTrab = _este[0].NombreTrab.ToUpper();
                                    _este[0].UnidadNegocioId = "-1";
                                    _este[0].CalendarioId = "-1";
                                    _este[0].Fecha = _fecha;
                                    _este[0].SFlexDiaAnterior = -1;

                                    // Pasar la columna 9 (43-Vacaciones) a minutos...
                                    _este[0].Valor09 = _este[0].Valor09 * 8 * 60;
                                    _este[0].DecimalHora = "S";
                                    // ... para sumarle los minutos de 41-Horas Opcionales
                                    decimal _comp = _soloestetrab.Where(x => x.TrabajadorId == _tr.Trab_id &&
                                                                             x.Fech == _este[0].Fecha &&
                                                                             x.IncidenciaCodigo == 41).Sum(x => x.Valor);
                                    if (_comp != 0)
                                    {
                                        _este[0].Valor09 = _este[0].Valor09 + _comp;
                                    }

                                    _losrdosdespuesdeaplicarformulasdiario.Add(_este[0]);
                                }
                                else
                                {

                                    PersonalizadosRdo _alta = new PersonalizadosRdo();
                                    _alta.Trab_Id = _tr.Trab_id;
                                    _alta.CodTrab = _tr.Codigo;
                                    _alta.Fecha = _fecha;
                                    _alta.CodigoTrab = _tr.CodigoEmpresa + _tr.Codigo;
                                    _alta.Valor01 = 0; _alta.Valor02 = 0; _alta.Valor03 = 0; _alta.Valor04 = 0;
                                    _alta.Valor05 = 0; _alta.Valor06 = 0; _alta.Valor07 = 0; _alta.Valor08 = 0;
                                    _alta.Valor09 = 0; _alta.Valor10 = 0; _alta.Valor11 = 0; _alta.Valor12 = 0;
                                    _alta.Valor13 = 0; _alta.Valor14 = 0; _alta.Valor15 = 0; _alta.Valor16 = 0;
                                    _alta.Valor17 = 0; _alta.Valor18 = 0; _alta.Valor19 = 0; _alta.Valor20 = 0;
                                    _alta.Valor21 = 0; _alta.Valor22 = 0; _alta.Valor23 = 0; _alta.Valor24 = 0;
                                    _alta.Valor25 = 0; _alta.Valor26 = 0; _alta.Valor27 = 0; _alta.Valor28 = 0;
                                    _alta.Valor29 = 0; _alta.Valor30 = 0;
                                    _losrdosdespuesdeaplicarformulasdiario.Add(_alta);
                                }
                            } // fin de los dias

                            // Juntar las fechas sueltas en un solo elemento
                            foreach (PersonalizadosRdo _aa in _losrdosdespuesdeaplicarformulasdiario)
                            {
                                PersonalizadosRdo _acreomod = _losrdosdespuesdeaplicarformulasdiasTODOS.Find(x => x.Trab_Id == _aa.Trab_Id && x.EstatusImprimir == _estatusimprimir);
                                if (_acreomod == null)
                                {
                                    _aa.EstatusImprimir = _estatusimprimir;
                                    _losrdosdespuesdeaplicarformulasdiasTODOS.Add(_aa);
                                }
                                else
                                {
                                    _acreomod.Valor01 = _acreomod.Valor01 + _aa.Valor01;
                                    _acreomod.Valor02 = _acreomod.Valor02 + _aa.Valor02;
                                    _acreomod.Valor03 = _acreomod.Valor03 + _aa.Valor03;
                                    _acreomod.Valor04 = _acreomod.Valor04 + _aa.Valor04;
                                    _acreomod.Valor05 = _acreomod.Valor05 + _aa.Valor05;
                                    _acreomod.Valor06 = _acreomod.Valor06 + _aa.Valor06;
                                    _acreomod.Valor07 = _acreomod.Valor07 + _aa.Valor07;
                                    _acreomod.Valor08 = _acreomod.Valor08 + _aa.Valor08;
                                    _acreomod.Valor09 = _acreomod.Valor09 + _aa.Valor09;
                                    _acreomod.Valor10 = _acreomod.Valor10 + _aa.Valor10;
                                    _acreomod.Valor11 = _acreomod.Valor11 + _aa.Valor11;
                                    _acreomod.Valor12 = _acreomod.Valor12 + _aa.Valor12;
                                    _acreomod.Valor13 = _acreomod.Valor13 + _aa.Valor13;
                                }
                            }

                        } // fin de todos los trab
                    } // _losdatosano con datos
                } // fin de las dos vueltas

                ///////////////////////////////////////////////////////////////////////////////
                // Volcar a Fichero ///////////////////////////////////////////////////////////
                ///////////////////////////////////////////////////////////////////////////////

                FileInfo aCopiar = new FileInfo(_nombreF);

                // Borrar el fichero que ya existia
                if (aCopiar.Exists)
                {
                    aCopiar.Delete();
                }
                // Crear el fichero
                if (!File.Exists(_nombreF))
                {
                    string _linea = "";
                    TextWriter sw = new StreamWriter(_nombreF);
                    // Leer lineas de p_TrabajadoresNominas
                    foreach (PersonalizadosRdo _cada in _losrdosdespuesdeaplicarformulasdiasTODOS.OrderBy(x => x.CodigoTrab).ToList())
                    {
                        TrabajadoresCP _trab = ListaTrabajadoresCP.Find(x => x.Trab_id == _cada.Trab_Id);
                        if (_trab != null)
                        {
                            List<TrabajadoresSituaciones> _lasitu = _lostrabsitu.FindAll(x => x.IdTrabajador == _trab.Trab_id &&
                                                                                              x.Situacion == 30 &&
                                                                                              ((x.HastaF == DateTime.MinValue &&
                                                                                                 DateTime.Now >= x.DesdeF) ||
                                                                                              
                                                                                                (DateTime.Now >= x.DesdeF &&
                                                                                                 DateTime.Now <= x.HastaF)));
                            if (_lasitu.Count == 0)
                            {
                            }
                            else
                            {
                                // Hay datos en p_TrabajadoresSituaciones para este trabajador
                                foreach (TrabajadoresSituaciones _estas in _lasitu)
                                {
                                    // Si este rango no tiene fecha hasta, es Mano de Obra Directa
                                    if (_estas.HastaF == DateTime.MinValue)
                                    { _trab.Maob = 1; break; }
                                    // Si a fecha de inicio de esta exportacion estaba entre el desde / hasta
                                    // se le considera como Mano de Obra Directa
                                    if (Convert.ToDateTime(_desdefechadiario) >= _estas.DesdeF &&
                                        Convert.ToDateTime(_desdefechadiario) <= _estas.HastaF)
                                    {
                                        _trab.Maob = 1; continue;
                                    }
                                    else { _trab.Maob = 0; }
                                }
                            }

                            _algotratado = true;

                            Grupos _gru = MaestroGrupos.Find(x => x.Identificador == _trab.Div1);

                            _cada.Valor01 = (_cada.Valor01 * 100 / 60) / 100;
                            _cada.Valor02 = (_cada.Valor02 * 100 / 60) / 100;
                            _cada.Valor03 = (_cada.Valor03 * 100 / 60) / 100;
                            _cada.Valor04 = (_cada.Valor04 * 100 / 60) / 100;
                            _cada.Valor05 = (_cada.Valor05 * 100 / 60) / 100;
                            _cada.Valor06 = (_cada.Valor06 * 100 / 60) / 100;
                            _cada.Valor07 = (_cada.Valor07 * 100 / 60) / 100;
                            _cada.Valor08 = (_cada.Valor08 * 100 / 60) / 100;
                            _cada.Valor09 = (_cada.Valor09 * 100 / 60) / 100;
                            _cada.Valor10 = (_cada.Valor10 * 100 / 60) / 100;
                            _cada.Valor11 = (_cada.Valor11 * 100 / 60) / 100;
                            _cada.Valor12 = (_cada.Valor12 * 100 / 60) / 100;

                            _linea = _gru.Codigo.Substring(1, 3) + "|" +
                                     _trab.Maob + "|" +
                                     _cada.Valor01.ToString("N02") + "|" +
                                     _cada.Valor02.ToString("N02") + "|" +
                                     _cada.Valor03.ToString("N02") + "|" +
                                     _cada.Valor04.ToString("N02") + "|" +
                                     _cada.Valor05.ToString("N02") + "|" +
                                     _cada.Valor06.ToString("N02") + "|" +
                                     _cada.Valor07.ToString("N02") + "|" +
                                     _cada.Valor08.ToString("N02") + "|" +
                                     _cada.CodigoTrab + "|" +
                                     _cada.Valor09.ToString("N02") + "|" +
                                     _cada.Valor10.ToString("N02") + "|" +
                                     _cada.Valor11.ToString("N02") + "|" +
                                     _cada.Valor12.ToString("N02");
                            //+ "|" + _cada.EstatusImprimir;
                            sw.WriteLine(_linea);
                        }
                    }
                    sw.Close();
                }
            }
            catch
            {
                return new Traduccion().Traduce(_mn, "Error en proceso");
            }


            if (_algotratado)
            {
                return new Traduccion().Traduce(_mn, "Fichero Ok. " + _nombreF);
            }
            else
            {
                return new Traduccion().Traduce(_mn, "No hay datos según la selección");
            }
        }
        #endregion

        public string GenerarProduccion(ManagerNomina _mn,
                               int NumeroListado,
                               string DesdeT, string HastaT,
                               string DesdeF, string HastaF)
        {
            List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            List<Incidencias> _lasinci = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            List<Grupos> _losgr = new Grupos().ListaMaestroGrupos(_mn, "");
            List<TrabajadoresSituaciones> _lostrabsitu = new TrabajadoresSituaciones().ListaTrabajadoresSituacion(_mn, -1, 30, "");

            string _litwhere = ""; int _vaca = 0; int _baja = 0; decimal _valor = 0; decimal _aminutos = 0;
            bool _algotratado = false;
            bool _generaSoloManoObraDirectasegunfechassituacion = true;
            ParametrosCP _parcp = new ParametrosCP().Get_ParametrosCP(_mn);
            if (string.IsNullOrEmpty(_parcp.Cano))
            {
                return new Traduccion().Traduce(_mn, "Error en Parametros CP");
            }
            string _nombreficherofinal = _parcp.Cano.Substring(_parcp.Cano.LastIndexOf('\\') + 1);
            // Cambiar el nombre del fichero (habitualmente fchronos por estancia.txt)
            string _nombreF = _parcp.Cano.Replace(_nombreficherofinal, "goitek.txt");

            try
            {
                _litwhere = " and p_hcocab.fech > '" + Convert.ToDateTime(DesdeF).AddDays(-1) + "' " +
                            " and p_hcocab.fech < '" + Convert.ToDateTime(HastaF).AddDays(1) + "' " +
                            // " and p_hcolin.inci_id in (22,28,34,35,42,45,46,47,48,49) " +
                            " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                            " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' " +
                            " and p_trabajadores.trat <> 7 and p_trabajadores.trat <> 9 " +
                            //" and p_trabajadores.maob = 1 " +
                            " and p_hcocab.stat <> 'X' ";
                List<HcoCab> _listaHcoCab = new HcoCab().ListaTodoHcoCab(_mn, _litwhere, _lostrab);

                _litwhere = " and p_hcolin.fech > '" + Convert.ToDateTime(DesdeF).AddDays(-1) + "' " +
                            " and p_hcolin.fech < '" + Convert.ToDateTime(HastaF).AddDays(1) + "' " +
                            //" and p_hcolin.inci_id in (22,28,34,35,42,45,46,47,48,49) " +
                            " and c_empresas.empresa + c_trabajadores.codigo >= '" + DesdeT + "' " +
                            " and c_empresas.empresa + c_trabajadores.codigo <= '" + HastaT + "' " +
                            " and p_trabajadores.trat <> 7 and p_trabajadores.trat <> 9 " +
                            //" and p_trabajadores.maob = 1 " +
                            " and p_hcocab.stat <> 'X' ";
                List<HcoLin> _listaHcoLin = new HcoLin().Get_ListaHcoLin(_mn, _litwhere, _litwhere, null);
                // Desechar los que no ean Mano de Obra Directa


                FileInfo aCopiar = new FileInfo(_nombreF);
                // Borrar el fichero que ya existia
                if (aCopiar.Exists)
                {
                    aCopiar.Delete();
                }
                // Crear el fichero
                if (!File.Exists(_nombreF))
                {
                    string _linea = "";
                    TextWriter sw = new StreamWriter(_nombreF);

                    foreach (HcoCab _este in _listaHcoCab.OrderBy(x => x.CodigoEmpresa).ThenBy(x => x.CodTrab).ThenBy(x => x.Fech).ToList())
                    {
                        TrabajadoresCP _tr = _lostrab.Find(x => x.Id == _este.Trab);
                        if (_tr != null)
                        {
                            // Si no es Mano de Obra Directa no tenerlo en cuenta
                            _generaSoloManoObraDirectasegunfechassituacion = true;
                            List<TrabajadoresSituaciones> _lasitu = _lostrabsitu.FindAll(x => x.IdTrabajador == _tr.Trab_id);
                            // Si no hay datos en p_TrabajadoresSituaciones para Mano de Obra Directa se
                            // lo comprueba en p_trabajadores.Maob 
                            if (_lasitu.Count == 0)
                            {
                                if (_tr.Maob == 0) // 0=MOI 1=MOD
                                {
                                    _generaSoloManoObraDirectasegunfechassituacion = false;
                                }
                            }
                            else
                            {
                                // Hay datos en p_TrabajadoresSituaciones para este trabajador
                                foreach (TrabajadoresSituaciones _estas in _lasitu)
                                {
                                    // Si este rango no tiene fecha hasta, es de Mano de Obra Directa
                                    if (_estas.HastaF == DateTime.MinValue)
                                    { _generaSoloManoObraDirectasegunfechassituacion = true; break; }
                                    // Si a fecha de inicio de esta exportacion estaba entre el desde / hasta
                                    // se le considera como Mano de Obra Directa
                                    if (_este.Fech >= _estas.DesdeF &&
                                        _este.Fech <= _estas.HastaF)
                                    {
                                        _generaSoloManoObraDirectasegunfechassituacion = true; continue;
                                    }
                                    else { _generaSoloManoObraDirectasegunfechassituacion = false; }
                                }
                            }

                            // Si no es MOD no debe exportar nada
                            if (_generaSoloManoObraDirectasegunfechassituacion == true)
                            {
                                _algotratado = true;
                                Grupos _gru = _losgr.Find(x => x.Identificador == _tr.Div1);
                                if (_gru != null)
                                {
                                    _baja = 0; _vaca = 0;
                                    if (_este.Tota == 0)
                                    {
                                        List<HcoLin> _deeste = _listaHcoLin.FindAll(x => x.Trab == _tr.Trab_id);
                                        if (_deeste.Find(x => x.CodigoIncidencia == 80 && x.FechaIncidencia == _este.Fech) != null)   // HORAS EXTRAS
                                        {
                                            _vaca = 1;
                                        }

                                        if (_deeste.Find(x => x.CodigoIncidencia == 22 && x.FechaIncidencia == _este.Fech) != null || // ACC. 80%
                                            _deeste.Find(x => x.CodigoIncidencia == 28 && x.FechaIncidencia == _este.Fech) != null || // ACC. 90%
                                            _deeste.Find(x => x.CodigoIncidencia == 34 && x.FechaIncidencia == _este.Fech) != null || // ACC.
                                            _deeste.Find(x => x.CodigoIncidencia == 35 && x.FechaIncidencia == _este.Fech) != null || // ACC. CONT.
                                            _deeste.Find(x => x.CodigoIncidencia == 42 && x.FechaIncidencia == _este.Fech) != null || // LACTANCIA
                                            _deeste.Find(x => x.CodigoIncidencia == 45 && x.FechaIncidencia == _este.Fech) != null || // PERMISO RETRIBUIDO
                                            _deeste.Find(x => x.CodigoIncidencia == 46 && x.FechaIncidencia == _este.Fech) != null || // PERMISO MEDICO
                                            _deeste.Find(x => x.CodigoIncidencia == 47 && x.FechaIncidencia == _este.Fech) != null || // PERMISO FAMILIAR
                                            _deeste.Find(x => x.CodigoIncidencia == 48 && x.FechaIncidencia == _este.Fech) != null || // PERMISOS ABONABLES ESPEC.
                                            _deeste.Find(x => x.CodigoIncidencia == 49 && x.FechaIncidencia == _este.Fech) != null)   // PERMISO MATRIMONIAL
                                        {
                                            _baja = 1;
                                        }
                                    }

                                    _aminutos = _mn.Convertir_MinutosDecAFormatoInt(_este.Tota);
                                    _valor = Math.Round(Convert.ToDecimal((_aminutos * 100 / 60) / 100), 2);
                                    _valor = Math.Round(Convert.ToDecimal(_valor.ToString().Replace(",", "."), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);

                                    _linea = _este.Fech.ToShortDateString() + "|" +
                                             _gru.Codigo.Substring(1, 3) + "|" +
                                             _tr.CodigoEmpresaYTrabajador + "|" +
                                             _valor.ToString("N02") + "|" +
                                             _vaca + "|" +
                                             _baja;
                                    sw.WriteLine(_linea);
                                }
                            }
                        }
                    }
                    sw.Close();
                }

            }
            catch
            {
                return new Traduccion().Traduce(_mn, "Error en proceso");
            }

            if (_algotratado)
            {
                return new Traduccion().Traduce(_mn, "Fichero Ok. " + _nombreF);
            }
            else
            {
                return new Traduccion().Traduce(_mn, "No hay datos según la selección");
            }
        }

        public MatriciBaan()
        {

        }
    }

}
