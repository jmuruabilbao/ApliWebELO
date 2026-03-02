using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace NominaWeb
{

    public class MatriciPleTmp
    {
        public int Id { get; set; }
        public string Peri { get; set; }
        public int TrabId { get; set; }
        public string Trabajador { get; set; }
        public int Pl1 { get; set; }
        public int Pl2 { get; set; }
        public int Pl3 { get; set; }
        public int Pl4 { get; set; }
        public int El1 { get; set; }
        public int El2 { get; set; }
        public int El3 { get; set; }
        public int El4 { get; set; }
        public int Rl1 { get; set; }
        public int Rl2 { get; set; }
        public int Rl3 { get; set; }
        public int Rl4 { get; set; }
        public int Pf1 { get; set; }
        public int Pf2 { get; set; }
        public int Pf3 { get; set; }
        public int Pf4 { get; set; }
        public int Ef1 { get; set; }
        public int Ef2 { get; set; }
        public int Ef3 { get; set; }
        public int Ef4 { get; set; }
        public int Rf1 { get; set; }
        public int Rf2 { get; set; }
        public int Rf3 { get; set; }
        public int Rf4 { get; set; }
        public decimal Impo { get; set; }
        public int Tl1 { get; set; }
        public int Tl2 { get; set; }
        public int Tl3 { get; set; }
        public int Tl4 { get; set; }
        public int El11 { get; set; }
        public int El22 { get; set; }
        public int El33 { get; set; }
        public int El44 { get; set; }
        public int Rl11 { get; set; }
        public int Rl22 { get; set; }
        public int Rl33 { get; set; }
        public int Rl44 { get; set; }
        public int Ef11 { get; set; }
        public int Ef22 { get; set; }
        public int Ef33 { get; set; }
        public int Ef44 { get; set; }
        public int Rf11 { get; set; }
        public int Rf22 { get; set; }
        public int Rf33 { get; set; }
        public int Rf44 { get; set; }
        public decimal Pls { get; set; }
        public decimal Pfs { get; set; }
        public decimal Els { get; set; }
        public decimal Eln { get; set; }
        public decimal Efs { get; set; }
        public decimal Efn { get; set; }
        public decimal Rls { get; set; }
        public decimal Rln { get; set; }
        public decimal Rfs { get; set; }
        public decimal Rfn { get; set; }
        public string Disp { get; set; }
    }

    public class MatriciLECalculo
    {
        bool _algoprocesado = false;
        int dpl1; int dpf1;
        int dpl2; int dpf2;
        int dpl3; int dpf3;
        int dpl4; int dpf4;
        int del1; int def1;
        int del2; int def2;
        int del3; int def3;
        int del4; int def4;
        int drl1; int drf1;
        int drl2; int drf2;
        int drl3; int drf3;
        int drl4; int drf4;
        int del11; int def11;
        int del22; int def22;
        int del33; int def33;
        int del44; int def44;
        int drl11; int drf11;
        int drl22; int drf22;
        int drl33; int drf33;
        int drl44; int drf44;
        decimal pls;
        decimal pfs;
        decimal els;
        decimal eln;
        decimal efs;
        decimal efn;
        decimal rls;
        decimal rln;
        decimal rfs;
        decimal rfn;
        string disp;
        int tl1;
        int tl2;
        int tl3;
        int tl4;
        int dtl1;
        int dtl2;
        int dtl3;
        int dtl4;
        int tot;
        int totaldias; int totalfes; int suma;
        int guarda;
        int dedia;
        int[] labofes = new int[36];
        decimal[] pl = new decimal[5];
        decimal[] el = new decimal[5];
        decimal[] rl = new decimal[5];
        decimal[] pf = new decimal[5];
        decimal[] ef = new decimal[5];
        decimal[] rf = new decimal[5];

        public MatriciPleTmp CadaTrab = new MatriciPleTmp();

        public string GenerarDatosPLEMatrici(ManagerNomina _mn,
                                          string AnoMes,
                                          string DesdeCodigo, string HastaCodigo,
                                          string DesdeFecha, string HastaFecha)
        {
            List<MatriciPleTmp> _grabar = new List<MatriciPleTmp>();
            string _rdo = ""; int _multiplicasolomultiplo = 1; string _esEnero = "N"; int _anoEnero = 0;

            try
            {
                int _horariotmp = 1;
                int _connnoches = 0;
                int _ano = Convert.ToInt32(AnoMes.Substring(0, 4));
                int _mes = Convert.ToInt32(AnoMes.Substring(4, 2));
                string _desempr = DesdeCodigo.Substring(0, 6);
                string _hasempr = HastaCodigo.Substring(0, 6);
                string _destrab = DesdeCodigo.Substring(6, 4);
                string _hastrab = HastaCodigo.Substring(6, 4);

                DateTime InicioAgno = new DateTime(_ano, 1, 1, 0, 0, 0);
                DateTime FinAgno = new DateTime(_ano, 12, 31, 0, 0, 0);

                _esEnero = "N";
                if (AnoMes.Substring(4, 2) == "01")
                {
                    _esEnero = "S";
                    _anoEnero = Convert.ToInt32(AnoMes.Substring(0, 4)) - 1;
                    InicioAgno = new DateTime(_anoEnero, 01, 01, 0, 0, 0);
                }

                string[] ArgsDias = _mn.MontaFechas(_mn, "C", _ano, _mes, _mes, "N").Split(new Char[] { '|' });
                DateTime _inicalculo = Convert.ToDateTime(ArgsDias[0]);
                DateTime _fincalculo = Convert.ToDateTime(ArgsDias[1]);

                if (string.IsNullOrEmpty(DesdeFecha) == false)
                {
                    _inicalculo = Convert.ToDateTime(DesdeFecha);
                }
                if (string.IsNullOrEmpty(HastaFecha) == false)
                {
                    _fincalculo = Convert.ToDateTime(HastaFecha);
                }
                // Carga de precios por 'Hasta Noches'. El campo _cadapre.Noche es un numero del 1 al 4
                // 1-:30 noches
                // 2.:31 a 60 noches 
                // 3.:61 a 90 noches
                // 4.: mas de 90 noches
                List<MatriciLEPrecios> _lospre = new MatriciLEPrecios().Listar(_mn);
                foreach (MatriciLEPrecios _cadapre in _lospre)
                {
                    pl[_cadapre.Noche] = _cadapre.Penin; // Precio Laborable Peninsula
                    el[_cadapre.Noche] = _cadapre.Euro;  // Precio Laborable Europa
                    rl[_cadapre.Noche] = _cadapre.Resto; // Precio Laborable Resto
                    pf[_cadapre.Noche] = _cadapre.Penif; // Precio Festivo Peninsula
                    ef[_cadapre.Noche] = _cadapre.Eurof; // Precio Festivo Europa
                    rf[_cadapre.Noche] = _cadapre.Restf; // Precio Festivo Resto
                }
                List<Horarios> _loshora = new Horarios().Get_ListaHorarios(_mn, -1, -1, null);
                List<TurnosMaestros> _loscal = new TurnosMaestros().ListaTurnosMaestros(_mn, -1, "");
                int _calendario100 = _loscal.Find(x => x.Codigo == 100).Id;
                List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
                List<MatriciLEOtroImporte> _amultiplicar = new MatriciLEOtroImporte().Listar(_mn);
                List<EmpresasVacaciones> _fechascierresvacas = new EmpresasVacaciones().Listar(_mn, "");
                List<TrabajadoresSituaciones> _lostrabsitu = new TrabajadoresSituaciones().ListaTrabajadoresSituacion(_mn, -1, 40,"");

                // Leer el fichero de viajes de todo el año
                List<TrabajadoresMAutom> _todoslosviajesdelano = new TrabajadoresMAutom().ListaTrabajadoresMAutom(_mn,
                                        //" and p_TrabajadoresMAutom.desf >= '01/01/" + InicioAgno.Year + "' " +
                                        //---------" and c_trabajadores.codigo = 2476 ",
                                        " and p_TrabajadoresMAutom.desf >= '" + InicioAgno.ToShortDateString() + "' " +
                                        " and loca <> '0' and resp > '' and regl > '' ",
                                        //esta no!! +"and ( (p_TrabajadoresMAutom.hasf - p_TrabajadoresMAutom.desf) >= 3 ) ",
                                        "S", -1);

                // Leer el fichero de viajes del periodo a calcular
                List<TrabajadoresMAutom> _conviajeenesteperiodo = _todoslosviajesdelano.FindAll(x =>
                                               ((x.Desf >= _inicalculo && x.Hasf <= _fincalculo) ||
                                                (x.Hasf >= _fincalculo && x.Desf <= _fincalculo) ||
                                                (x.Desf <= _inicalculo && x.Hasf >= _inicalculo)) &&
                                               (x.Loca != " " && x.Loca != "X" && x.Loca != "B"));

                // Desechar por desde / hasta empresa y trabajador de pantalla
                // Desechar por situacion
                bool _generaPLEsegunfechassituacion = true;
                List<TrabajadoresMAutom> trabasfiltro = _conviajeenesteperiodo.GroupBy(x => new { x.Trab_id }).Select(group => group.First()).ToList();
                (from cadadato in trabasfiltro select cadadato).ToList().ForEach((cadadato) =>
                {
                    // Desechar por desde / hasta empresa y trabajador
                    TrabajadoresCP _eltrab = _lostrab.Find(x => x.Trab_id == cadadato.Trab_id);
                    if (_eltrab.Codigo == "2186")
                    {

                    }
                    if (string.Compare(_eltrab.CodigoEmpresa, _desempr) < 0 || string.Compare(_eltrab.CodigoEmpresa, _hasempr) > 0 ||
                        string.Compare(_eltrab.CodigoTrabajador, _destrab) < 0 || string.Compare(_eltrab.CodigoTrabajador, _hastrab) > 0)
                    {
                        _conviajeenesteperiodo.RemoveAll(x => x.Trab_id == _eltrab.Trab_id);
                        _todoslosviajesdelano.RemoveAll(x => x.Trab_id == _eltrab.Trab_id);
                    }
                    else
                    {
                        // Desechar por situacion
                        _generaPLEsegunfechassituacion = true;
                        List<TrabajadoresSituaciones> _lasitu = _lostrabsitu.FindAll(x => x.IdTrabajador == cadadato.Trab_id);
                        // Si no hay datos en p_TrabajadoresSituaciones para el PLE no calcula
                        if (_lasitu.Count == 0)
                        {
                            _generaPLEsegunfechassituacion = false;
                        }
                        else
                        {
                            // Hay datos en p_TrabajadoresSituaciones para este trabajador
                            foreach (TrabajadoresSituaciones _estas in _lasitu)
                            {
                                // Si este rango no tiene fecha hasta, sigue pudiendo generar PLE
                                if (_estas.HastaF == DateTime.MinValue)
                                { _generaPLEsegunfechassituacion = true; break; }
                                // Si a fecha de inicio de este calculo estaba entre el desde / hasta
                                // se le considera que tiene que generar PLE
                                if (_inicalculo >= _estas.DesdeF &&
                                    _inicalculo <= _estas.HastaF)
                                {
                                    _generaPLEsegunfechassituacion = true; continue;
                                }
                                else { _generaPLEsegunfechassituacion = false; }
                            }
                        }
                        // Si no hay que generarle PLE, se borra lo leido de este trabajador
                        if (_generaPLEsegunfechassituacion == false)
                        {
                            _conviajeenesteperiodo.RemoveAll(x => x.Trab_id == _eltrab.Trab_id);
                            _todoslosviajesdelano.RemoveAll(x => x.Trab_id == _eltrab.Trab_id);
                        }
                    }
                });

                // Leer los del periodo que tengan HParte (si coincide una de las fechas
                // es por cierre de vacaciones, hay que obligar a que ese dia sea horario laboral (900)
                // Montar una cadena con los trabid a borrar
                int[] Trabas; List<int> _TrabsIds = new List<int>(); string _litwheretrabids = "";
                foreach (TrabajadoresMAutom _este in _conviajeenesteperiodo)
                {
                    _TrabsIds.Add(_este.Trab_id);

                }
                Trabas = _TrabsIds.ToArray();

                _litwheretrabids = " and p_hcocab.Trab_id in (" + -9 + ",";
                foreach (int s in Trabas)
                {
                    _litwheretrabids += s + ",";
                }
                _litwheretrabids = _litwheretrabids + ") ";
                _litwheretrabids = _litwheretrabids.Replace(",)", ")");
                List<HcoCab> _desdehorasparte = new HcoCab().ListaTodoHcoCab(_mn,
                                      " and p_hcocab.fech > '" + _inicalculo.AddDays(-1) + "' " +
                                      " and p_hcocab.fech < '" + _fincalculo.AddDays(1) + "' " +
                                      _litwheretrabids + " " +
                                      " and p_hcocab.obsa like '%PARTE%' ",
                                      _lostrab);

                // Empieza el proceso
                List<TrabajadoresMAutom> distintostrabas = _conviajeenesteperiodo.GroupBy(x => new { x.Trab_id }).Select(group => group.First()).ToList();
                List<MatriciPleTmp> _ainsertartodos = new List<MatriciPleTmp>();
                foreach (TrabajadoresMAutom _trleido in distintostrabas)
                {
                    if (_trleido.Trab_id == 802)
                    {

                    }

                    TrabajadoresCP _eltrab = _lostrab.Find(x => x.Trab_id == _trleido.Trab_id);
                    List<TrabajadoresSituaciones> _lasitu = _lostrabsitu.FindAll(x => x.IdTrabajador == _trleido.Trab_id);

                    // Por cada trabajador, leer viajes del periodo y de todo el año
                    List<TrabajadoresMAutom> _deesteperiodo = _conviajeenesteperiodo.FindAll(x => x.Trab_id == _trleido.Trab_id);

                    List<TrabajadoresMAutom> _detodoelano = new List<TrabajadoresMAutom>();
                    if (_esEnero == "S")
                    {
                        _detodoelano = _todoslosviajesdelano.FindAll(x => x.Trab_id == _trleido.Trab_id &&
                                                                    ((x.Desf >= InicioAgno && x.Hasf <= _inicalculo) ||
                                                                     (x.Hasf >= _inicalculo && x.Desf < _inicalculo) ||
                                                                     (x.Desf <= InicioAgno && x.Hasf >= InicioAgno) ||
                                                                     (x.Desf >= InicioAgno && x.Hasf <= FinAgno)) &&
                                                                    (x.Desf <= _fincalculo) &&
                                                                    (x.Loca != " " && x.Loca != "X" && x.Loca != "B"));
                    }
                    else
                    {
                        _detodoelano = _todoslosviajesdelano.FindAll(x => x.Trab_id == _trleido.Trab_id &&
                                                                    ((x.Desf >= InicioAgno && x.Hasf <= _inicalculo) ||
                                                                     (x.Hasf >= _inicalculo && x.Desf < _inicalculo) ||
                                                                     (x.Desf <= InicioAgno && x.Hasf >= InicioAgno)) &&
                                                                    (x.Loca != " " && x.Loca != "X" && x.Loca != "B"));
                    }

                    // Por cada trabajador, sus lineas de viajes de p_TrabajadoresMAutom
                    _connnoches = 0;
                    this.CadaTrab = new MatriciPleTmp();
                    this.CadaTrab.Id = -1;
                    this.CadaTrab.Peri = AnoMes;
                    this.CadaTrab.TrabId = _trleido.Trab_id;
                    this.CadaTrab.Trabajador = _trleido.CodTrab;

                    // Averiguar dias trabajados desde enero
                    int _totalano = 0; int _totalanoenero = 0; DateTime _fechaD = new DateTime(); DateTime _fechaH = new DateTime();
                    foreach (TrabajadoresMAutom _cada in _detodoelano.OrderBy(x => x.Desf).ToList())
                    {
                        if (_cada.CodTrab == "0472")
                        {

                        }
                        // No contabilizar viajes de solo 2 dias
                        if ((_cada.Hasf - _cada.Desf).TotalDays < 3)
                        {
                            continue;
                        }

                        // Comprobar que a estas fechas estaba en situacion de PLE
                        string[] _hcoPLE = this.PLE_ComprobarFechasHco(_cada.Desf, _cada.Hasf, _lasitu).Split(new Char[] { ';' });
                        _fechaD = Convert.ToDateTime(_hcoPLE[0]);
                        _fechaH = Convert.ToDateTime(_hcoPLE[1]);
                        if (_fechaD == DateTime.MinValue && _fechaH == DateTime.MinValue)
                        {
                            continue;
                        }

                        //_fechaH = _cada.Hasf;
                        //_fechaD = _cada.Desf;

                        if (_fechaH >= _inicalculo)
                        {
                            _fechaH = _inicalculo;
                        }
                        if (_fechaD < InicioAgno)
                        {
                            _fechaD = InicioAgno;
                        }

                        if (_esEnero == "S") // Caluclando ENERO
                        {
                            if (_fechaD.Year == Convert.ToInt32(AnoMes.Substring(0, 4)))
                            {
                                // Año de la fecha del viaje propiamente de Enero
                                _totalanoenero = _totalanoenero + Convert.ToInt32((_fincalculo - _cada.Desf).TotalDays);
                            }
                            else
                            {
                                // Año de la fecha del viaje de +- Diciembre año anterior
                                _totalano = _totalano + Convert.ToInt32((_fechaH - _fechaD).TotalDays);
                            }
                        }
                        else // Resto de meses. Calculo de Feb a Dic
                        {
                            _totalano = _totalano + Convert.ToInt32((_fechaH - _fechaD).TotalDays);
                        }
                    }

                    foreach (TrabajadoresMAutom _datos in _deesteperiodo.OrderBy(x => x.Trab_id).ThenBy(x => x.Desf).ToList())
                    {
                        // Comprobar que a estas fechas estaba en situacion de PLE
                        string[] _hcoPLE = this.PLE_ComprobarFechasHco(_datos.Desf, _datos.Hasf, _lasitu).Split(new Char[] { ';' });
                        _fechaD = Convert.ToDateTime(_hcoPLE[0]);
                        _fechaH = Convert.ToDateTime(_hcoPLE[1]);
                        if (_fechaD == DateTime.MinValue && _fechaH == DateTime.MinValue)
                        {
                            continue;
                        }

                        // Iniciliza numero de dias viajados
                        totaldias = 0; totalfes = 0; suma = 0;
                        for (int i = 1; i <= 35; i = i + 1)
                        {
                            labofes[i] = 9;
                        }

                        // Partiendo de cada desde/hasta viaje, monta las fechas del periodo a calcular 
                        // y obtiene laborales y festivos
                        DateTime contdesde = _fechaD; DateTime conthasta = _fechaH;
                        if (_fechaD >= _inicalculo) { contdesde = _fechaD; }
                        if (_fechaD < _inicalculo) { contdesde = _inicalculo; }
                        if (_fechaH > _fincalculo) { conthasta = _fincalculo; }
                        if (_fechaH >= _inicalculo && _fechaH <= _fincalculo)
                        {
                            conthasta = _fechaH.AddDays(-1); // tengo que descontar el ultimo dia ya que no se pernocta
                        }
                        for (DateTime i = contdesde; i <= conthasta; i = i.AddDays(1))
                        {
                            if (_datos.CodTrab == "0472" && i.ToShortDateString() == "18/01/2021")
                            {

                            }

                            _connnoches = 1;
                            // Si es festivo o laboral
                            List<TurnosMeses> _calendario100meses = new TurnosMeses().ListaTurnosMeses(_mn, -1, _calendario100, i.Year, -1, -1, -1, null);
                            TurnosMeses _estecalmes = _calendario100meses.Find(x => x.Agno == i.Year && x.Nmes == i.Month);
                            Horarios _horarioparaesedia = new TurnosMeses().GetHorarioParaEsteDia(_mn, _estecalmes, _loshora, i.Day, -1, DateTime.MinValue);
                            _horariotmp = _horarioparaesedia.Codi;
                            // Si esta es una de las fechas de cierre por vacaciones y 
                            // ha venido desde Horas Parte, poner horario 900
                            // (en estos casos puede que desde HParte haya venido con horario 0
                            // y no es correcto
                            if (_fechascierresvacas != null)
                            {
                                if (_fechascierresvacas.Find(x => x.Fecha == i) != null)
                                {
                                    if (_desdehorasparte.Find(x => x.Trab == _trleido.Trab_id &&
                                                                   x.Fech == i) != null)
                                    {
                                        _horariotmp = 900;
                                    }
                                }
                            }

                            suma = suma + 1;
                            if (_horariotmp == 0)
                            {
                                totalfes = totalfes + 1;
                                labofes[suma] = 0;
                            }
                            else
                            {
                                totaldias = totaldias + 1;
                                labofes[suma] = 1;
                            }
                        } // end for de fechas desde / hasta

                        // Sin noches
                        if (_connnoches == 0)
                        {
                            continue;
                        }

                        // Caluclando ENERO
                        if (_esEnero == "S")
                        {
                            // Y el año de la fecha tratada es propiamente de Enero
                            if (_fechaD.Year == Convert.ToInt32(AnoMes.Substring(0, 4)))
                            {
                                // Inicializamos con eltotal días de Enero
                                _totalano = _totalanoenero;
                            }
                        }

                        // Averiguar tramo inicial de partida
                        if (_totalano > 90)
                        {
                            tl4 = _totalano - 90; tl3 = 30; tl2 = 30; tl1 = 30;
                        }
                        else
                        {
                            if (_totalano > 60)
                            {
                                tl4 = 0; tl3 = _totalano - 60; tl2 = 30; tl1 = 30;
                            }
                            else
                            {
                                if (_totalano > 30)
                                {
                                    tl4 = 0; tl3 = 0; tl2 = _totalano - 30; tl1 = 30;
                                }
                                else
                                {
                                    tl4 = 0; tl3 = 0; tl2 = 0; tl1 = _totalano;
                                }
                            }
                        }

                        // Asignar dias a cada tramo
                        dedia = 1;
                        dtl1 = tl1;
                        dtl2 = tl2;
                        dtl3 = tl3;
                        dtl4 = tl4;

                        if (tl4 > 0)
                        {
                            dtl4 = tl4 + totaldias + totalfes;
                            totaldias = totaldias + totalfes;
                            tot = 4;
                            grabadieta_5(_datos);
                        }
                        else
                        {
                            if (tl3 > 0)
                            {
                                dtl3 = tl3 + totaldias + totalfes;
                                guarda = dtl3;
                                if (dtl3 >= 30)
                                {
                                    dtl3 = 30;
                                    totaldias = (30 - tl3);
                                    tot = 3;
                                    grabadieta_5(_datos);
                                    dedia = totaldias + 1;
                                    dtl4 = guarda - 30;
                                    totaldias = totaldias + dtl4;
                                    tot = 4;
                                    grabadieta_5(_datos);
                                }
                                else
                                {
                                    tot = 3;
                                    totaldias = totaldias + totalfes;
                                    grabadieta_5(_datos);
                                }
                            }
                            else
                            {
                                if (tl2 > 0)
                                {
                                    dtl2 = tl2 + totaldias + totalfes;
                                    guarda = dtl2;
                                    if (dtl2 >= 30)
                                    {
                                        dtl2 = 30;
                                        totaldias = (30 - tl2);
                                        tot = 2;
                                        grabadieta_5(_datos);
                                        dedia = totaldias + 1;
                                        dtl3 = guarda - 30;
                                        totaldias = totaldias + dtl3;
                                        tot = 3;
                                        grabadieta_5(_datos);
                                    }
                                    else
                                    {
                                        tot = 2;
                                        totaldias = totaldias + totalfes;
                                        grabadieta_5(_datos);
                                    }
                                }
                                else
                                {
                                    if (tl1 >= 0)
                                    {
                                        dtl1 = tl1 + totaldias + totalfes;
                                        guarda = dtl1;
                                        if (dtl1 >= 30)
                                        {
                                            dtl1 = 30;
                                            totaldias = (30 - tl1);
                                            tot = 1;
                                            grabadieta_5(_datos);
                                            dedia = totaldias + 1;
                                            dtl2 = guarda - 30;
                                            totaldias = totaldias + dtl2;
                                            tot = 2;
                                            grabadieta_5(_datos);
                                        }
                                        else
                                        {
                                            tot = 1;
                                            totaldias = totaldias + totalfes;
                                            grabadieta_5(_datos);
                                        }
                                    }
                                }
                            }
                        }
                        // Contabilizar viajes a parir de 3 noches
                        if (Convert.ToInt32((_fechaH - _fechaD).TotalDays) > 2)
                        {
                            _totalano = _totalano + totaldias;
                        }
                    }

                    // Fin de cada trabajador. Actualizar totales
                    if (_connnoches == 1)
                    {
                        this.CadaTrab.Impo = (this.CadaTrab.Pl1 * pl[1]) + (this.CadaTrab.Pl2 * pl[2]) + (this.CadaTrab.Pl3 * pl[3]) + (this.CadaTrab.Pl4 * pl[4]) +
                                        (this.CadaTrab.El1 * el[1]) + (this.CadaTrab.El2 * el[2]) + (this.CadaTrab.El3 * el[3]) + (this.CadaTrab.El4 * el[4]) +
                                        (this.CadaTrab.Rl1 * rl[1]) + (this.CadaTrab.Rl2 * rl[2]) + (this.CadaTrab.Rl3 * rl[3]) + (this.CadaTrab.Rl4 * rl[4]) +
                                        (this.CadaTrab.Pf1 * pf[1]) + (this.CadaTrab.Pf2 * pf[2]) + (this.CadaTrab.Pf3 * pf[3]) + (this.CadaTrab.Pf4 * pf[4]) +
                                        (this.CadaTrab.Ef1 * ef[1]) + (this.CadaTrab.Ef2 * ef[2]) + (this.CadaTrab.Ef3 * ef[3]) + (this.CadaTrab.Ef4 * ef[4]) +
                                        (this.CadaTrab.Rf1 * rf[1]) + (this.CadaTrab.Rf2 * rf[2]) + (this.CadaTrab.Rf3 * rf[3]) + (this.CadaTrab.Rf4 * rf[4]) +
                                        (this.CadaTrab.El11 * el[1]) + (this.CadaTrab.El22 * el[2]) + (this.CadaTrab.El33 * el[3]) + (this.CadaTrab.El44 * el[4]) +
                                        (this.CadaTrab.Rl11 * rl[1]) + (this.CadaTrab.Rl22 * rl[2]) + (this.CadaTrab.Rl33 * rl[3]) + (this.CadaTrab.Rl44 * rl[4]) +
                                        (this.CadaTrab.Ef11 * ef[1]) + (this.CadaTrab.Ef22 * ef[2]) + (this.CadaTrab.Ef33 * ef[3]) + (this.CadaTrab.Ef44 * ef[4]) +
                                        (this.CadaTrab.Rf11 * rf[1]) + (this.CadaTrab.Rf22 * rf[2]) + (this.CadaTrab.Rf33 * rf[3]) + (this.CadaTrab.Rf44 * rf[4]);
                        this.CadaTrab.Pls = (this.CadaTrab.Pl1 * pl[1]) + (this.CadaTrab.Pl2 * pl[2]) + (this.CadaTrab.Pl3 * pl[3]) + (this.CadaTrab.Pl4 * pl[4]);
                        this.CadaTrab.Pfs = (this.CadaTrab.Pf1 * pf[1]) + (this.CadaTrab.Pf2 * pf[2]) + (this.CadaTrab.Pf3 * pf[3]) + (this.CadaTrab.Pf4 * pf[4]);
                        this.CadaTrab.Els = (this.CadaTrab.El1 * el[1]) + (this.CadaTrab.El2 * el[2]) + (this.CadaTrab.El3 * el[3]) + (this.CadaTrab.El4 * el[4]);
                        this.CadaTrab.Eln = (this.CadaTrab.El11 * el[1]) + (this.CadaTrab.El22 * el[2]) + (this.CadaTrab.El33 * el[3]) + (this.CadaTrab.El44 * el[4]);
                        this.CadaTrab.Efs = (this.CadaTrab.Ef1 * ef[1]) + (this.CadaTrab.Ef2 * ef[2]) + (this.CadaTrab.Ef3 * ef[3]) + (this.CadaTrab.Ef4 * ef[4]);
                        this.CadaTrab.Efn = (this.CadaTrab.Ef11 * ef[1]) + (this.CadaTrab.Ef22 * ef[2]) + (this.CadaTrab.Ef33 * ef[3]) + (this.CadaTrab.Ef44 * ef[4]);
                        this.CadaTrab.Rls = (this.CadaTrab.Rl1 * rl[1]) + (this.CadaTrab.Rl2 * rl[2]) + (this.CadaTrab.Rl3 * rl[3]) + (this.CadaTrab.Rl4 * rl[4]);
                        this.CadaTrab.Rln = (this.CadaTrab.Rl11 * rl[1]) + (this.CadaTrab.Rl22 * rl[2]) + (this.CadaTrab.Rl33 * rl[3]) + (this.CadaTrab.Rl44 * rl[4]);
                        this.CadaTrab.Rfs = (this.CadaTrab.Rf1 * rf[1]) + (this.CadaTrab.Rf2 * rf[2]) + (this.CadaTrab.Rf3 * rf[3]) + (this.CadaTrab.Rf4 * rf[4]);
                        this.CadaTrab.Rfn = (this.CadaTrab.Rf11 * rf[1]) + (this.CadaTrab.Rf22 * rf[2]) + (this.CadaTrab.Rf33 * rf[3]) + (this.CadaTrab.Rf44 * rf[4]);
                        this.CadaTrab.Disp = "N";

                        // Plus de 15€ por ser de matriceria o control o prensas }
                        //if (seccion[2, 4] = "660" or seccion[2, 4] = "690" or seccion[2, 6] = "18001") then b
                        if (_amultiplicar != null)
                        {
                            MatriciLEOtroImporte _am = _amultiplicar.Find(x => x.GrupoId == _eltrab.Div1);
                            if (_am != null)
                            {
                                _multiplicasolomultiplo = Convert.ToInt32(_am.Formula.Replace("*", ""));
                                this.CadaTrab.Pls = this.CadaTrab.Pls + ((this.CadaTrab.Pl1 + this.CadaTrab.Pl2 + this.CadaTrab.Pl3 + this.CadaTrab.Pl4) * _multiplicasolomultiplo);
                                this.CadaTrab.Pfs = this.CadaTrab.Pfs + ((this.CadaTrab.Pf1 + this.CadaTrab.Pf2 + this.CadaTrab.Pf3 + this.CadaTrab.Pf4) * _multiplicasolomultiplo);
                                this.CadaTrab.Els = this.CadaTrab.Els + ((this.CadaTrab.El1 + this.CadaTrab.El2 + this.CadaTrab.El3 + this.CadaTrab.El4) * _multiplicasolomultiplo);
                                this.CadaTrab.Eln = this.CadaTrab.Eln + ((this.CadaTrab.El11 + this.CadaTrab.El22 + this.CadaTrab.El33 + this.CadaTrab.El44) * _multiplicasolomultiplo);
                                this.CadaTrab.Efs = this.CadaTrab.Efs + ((this.CadaTrab.Ef1 + this.CadaTrab.Ef2 + this.CadaTrab.Ef3 + this.CadaTrab.Ef4) * _multiplicasolomultiplo);
                                this.CadaTrab.Efn = this.CadaTrab.Efn + ((this.CadaTrab.Ef11 + this.CadaTrab.Ef22 + this.CadaTrab.Ef33 + this.CadaTrab.Ef44) * _multiplicasolomultiplo);
                                this.CadaTrab.Rls = this.CadaTrab.Rls + ((this.CadaTrab.Rl1 + this.CadaTrab.Rl2 + this.CadaTrab.Rl3 + this.CadaTrab.Rl4) * _multiplicasolomultiplo);
                                this.CadaTrab.Rln = this.CadaTrab.Rln + ((this.CadaTrab.Rl11 + this.CadaTrab.Rl22 + this.CadaTrab.Rl33 + this.CadaTrab.Rl44) * _multiplicasolomultiplo);
                                this.CadaTrab.Rfs = this.CadaTrab.Rfs + ((this.CadaTrab.Rf1 + this.CadaTrab.Rf2 + this.CadaTrab.Rf3 + this.CadaTrab.Rf4) * _multiplicasolomultiplo);
                                this.CadaTrab.Rfn = this.CadaTrab.Rfn + ((this.CadaTrab.Rf11 + this.CadaTrab.Rf22 + this.CadaTrab.Rf33 + this.CadaTrab.Rf44) * _multiplicasolomultiplo);
                                this.CadaTrab.Impo = this.CadaTrab.Impo + (this.CadaTrab.Pl1 + this.CadaTrab.Pl2 + this.CadaTrab.Pl3 + this.CadaTrab.Pl4 + this.CadaTrab.El1 + this.CadaTrab.El2 + this.CadaTrab.El3 + this.CadaTrab.El4 + this.CadaTrab.Rl1 + this.CadaTrab.Rl2 + this.CadaTrab.Rl3 + this.CadaTrab.Rl4 +
                                                                 this.CadaTrab.Pf1 + this.CadaTrab.Pf2 + this.CadaTrab.Pf3 + this.CadaTrab.Pf4 + this.CadaTrab.Ef1 + this.CadaTrab.Ef2 + this.CadaTrab.Ef3 + this.CadaTrab.Ef4 + this.CadaTrab.Rf1 + this.CadaTrab.Rf2 + this.CadaTrab.Rf3 + this.CadaTrab.Rf4 +
                                                                 this.CadaTrab.El11 + this.CadaTrab.El22 + this.CadaTrab.El33 + this.CadaTrab.El44 + this.CadaTrab.Rl11 + this.CadaTrab.Rl22 + this.CadaTrab.Rl33 + this.CadaTrab.Rl44 + this.CadaTrab.Ef11 + this.CadaTrab.Ef22 + this.CadaTrab.Ef33 + this.CadaTrab.Ef44 + this.CadaTrab.Rf11 + this.CadaTrab.Rf22 + this.CadaTrab.Rf33 + this.CadaTrab.Rf44) * _multiplicasolomultiplo;
                                this.CadaTrab.Disp = "S";
                            }
                        }

                        // Guarda en Lista comun para grabar al final en p_LargaEstanciaRdo
                        _ainsertartodos.Add(this.CadaTrab);
                    }
                }

                // Borrar datos mismo periodo calculado anteriormente y alta en p_largaestanciardo
                int _rdoborre = this.BorreDatosPLE(_mn, AnoMes,
                                                   _desempr, _hasempr, _destrab, _hastrab,
                                                   _ainsertartodos);
                foreach (MatriciPleTmp _cada in _ainsertartodos)
                {
                    _algoprocesado = true;
                    new MatriciLERdo().CrearLargaEstancia(_mn, _cada);
                }
                if (_algoprocesado)
                {
                    _rdo = ""; // Para mesaje de proceso ok
                }
                else
                {
                    _rdo = "No se ha calculado nada según la selección";
                }
            }
            catch
            {
                _rdo = "Error en el cálculo"; // Para mensaje de proceso erroneo
            }
            return _rdo;
        }

        public int BorreDatosPLE(ManagerNomina _mn, string AnoMes,
                                 string DesdeEmpr, string HastaEmpr, string DesdeTrab, string HastaTrab,
                                 List<MatriciPleTmp> Estos)
        {
            string Comando = ""; //string _litwhere = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            // Montar una cadena con los trabid a borrar
            int[] Trabas; List<int> _TrabsIds = new List<int>();
            foreach (MatriciPleTmp _este in Estos)
            {
                _TrabsIds.Add(_este.TrabId);

            }
            Trabas = _TrabsIds.ToArray();

            //_litwhere = " and p_LargaEstanciaRdo.Trab_id in (" + -9 + ",";
            //foreach (int s in Trabas)
            //{
            //    _litwhere += s + ",";
            //}
            //_litwhere = _litwhere + ") ";
            //_litwhere = _litwhere.Replace(",)", ")");

            Comando = "delete from p_LargaEstanciaRdo " +
                          "where p_LargaEstanciaRdo.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                          "and p_LargaEstanciaRdo.peri = '" + AnoMes + "' " +
                          "and p_LargaEstanciaRdo.trab_id in " +
                               "(" +
                               "select c_trabajadores.id " +
                               "from c_trabajadores " +
                               "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                               "where c_empresas.empresa >= RIGHT('" + _mn.login_datos.DIGITOS_EMPRESA + "' + CAST(" + DesdeEmpr + " AS varchar), " + _mn.login_datos.DIGITOS_EMPRESA.Length + ") " +
                                " and c_empresas.empresa <= RIGHT('" + _mn.login_datos.DIGITOS_EMPRESA + "' + CAST(" + HastaEmpr + " AS varchar), " + _mn.login_datos.DIGITOS_EMPRESA.Length + ") " +
                                " and c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeTrab + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaTrab + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                               ") " +
                          //_litwhere + " "+
                          "and p_LargaEstanciaRdo.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                          "and p_LargaEstanciaRdo.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                          "and p_LargaEstanciaRdo.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            return 1;
        }

        public void grabadieta_5(TrabajadoresMAutom cadaviaje)
        {
            dpl1 = 0; dpl2 = 0; dpl3 = 0; dpl4 = 0;
            del1 = 0; del2 = 0; del3 = 0; del4 = 0;
            drl1 = 0; drl2 = 0; drl3 = 0; drl4 = 0;
            dpf1 = 0; dpf2 = 0; dpf3 = 0; dpf4 = 0;
            def1 = 0; def2 = 0; def3 = 0; def4 = 0;
            drf1 = 0; drf2 = 0; drf3 = 0; drf4 = 0;
            del11 = 0; del22 = 0; del33 = 0; del44 = 0;
            drl11 = 0; drl22 = 0; drl33 = 0; drl44 = 0;
            def11 = 0; def22 = 0; def33 = 0; def44 = 0;
            drf11 = 0; drf22 = 0; drf33 = 0; drf44 = 0;
            pls = 0; pfs = 0; els = 0; eln = 0;
            efs = 0; efn = 0; rls = 0; rln = 0;
            rfs = 0; rfn = 0; disp = "N";

            if (cadaviaje.Loca == "P")
            {
                for (int suma = dedia; suma <= totaldias; suma = suma + 1)
                {
                    if (tot == 1)
                    {
                        if (labofes[suma] == 1) { dpl1 = dpl1 + 1; }
                        if (labofes[suma] == 0) { dpf1 = dpf1 + 1; }
                    }
                    if (tot == 2)
                    {
                        if (labofes[suma] == 1) { dpl2 = dpl2 + 1; }
                        if (labofes[suma] == 0) { dpf2 = dpf2 + 1; }
                    }
                    if (tot == 3)
                    {
                        if (labofes[suma] == 1) { dpl3 = dpl3 + 1; }
                        if (labofes[suma] == 0) { dpf3 = dpf3 + 1; }
                    }
                    if (tot == 4)
                    {
                        if (labofes[suma] == 1) { dpl4 = dpl4 + 1; }
                        if (labofes[suma] == 0) { dpf4 = dpf4 + 1; }
                    }
                }
            }
            if (cadaviaje.Loca == "E")
            {
                for (int suma = dedia; suma <= totaldias; suma = suma + 1)
                {
                    if (tot == 1)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { del1 = del1 + 1; }
                            if (labofes[suma] == 0) { def1 = def1 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { del11 = del11 + 1; }
                            if (labofes[suma] == 0) { def11 = def11 + 1; }
                        }
                    }
                    if (tot == 2)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { del2 = del2 + 1; }
                            if (labofes[suma] == 0) { def2 = def2 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { del22 = del22 + 1; }
                            if (labofes[suma] == 0) { def22 = def22 + 1; }
                        }
                    }
                    if (tot == 3)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { del3 = del3 + 1; }
                            if (labofes[suma] == 0) { def3 = def3 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { del33 = del33 + 1; }
                            if (labofes[suma] == 0) { def33 = def33 + 1; }
                        }
                    }
                    if (tot == 4)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { del4 = del4 + 1; }
                            if (labofes[suma] == 0) { def4 = def4 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { del44 = del44 + 1; }
                            if (labofes[suma] == 0) { def44 = def44 + 1; }
                        }
                    }
                }
            }
            if (cadaviaje.Loca == "R")
            {
                for (int suma = dedia; suma <= totaldias; suma = suma + 1)
                {
                    if (tot == 1)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { drl1 = drl1 + 1; }
                            if (labofes[suma] == 0) { drf1 = drf1 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { drl11 = drl11 + 1; }
                            if (labofes[suma] == 0) { drf11 = drf11 + 1; }
                        }
                    }
                    if (tot == 2)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { drl2 = drl2 + 1; }
                            if (labofes[suma] == 0) { drf2 = drf2 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { drl22 = drl22 + 1; }
                            if (labofes[suma] == 0) { drf22 = drf22 + 1; }
                        }
                    }
                    if (tot == 3)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { drl3 = drl3 + 1; }
                            if (labofes[suma] == 0) { drf3 = drf3 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { drl33 = drl33 + 1; }
                            if (labofes[suma] == 0) { drf33 = drf33 + 1; }
                        }
                    }
                    if (tot == 4)
                    {
                        if (cadaviaje.Resp == "S") // Cotiza
                        {
                            if (labofes[suma] == 1) { drl4 = drl4 + 1; }
                            if (labofes[suma] == 0) { drf4 = drf4 + 1; }
                        }
                        else
                        {
                            if (labofes[suma] == 1) { drl44 = drl44 + 1; }
                            if (labofes[suma] == 0) { drf44 = drf44 + 1; }
                        }
                    }
                }
            }

            // Guarda en la lista los resultados
            this.CadaTrab.Pl1 = this.CadaTrab.Pl1 + dpl1;
            this.CadaTrab.Pl2 = this.CadaTrab.Pl2 + dpl2;
            this.CadaTrab.Pl3 = this.CadaTrab.Pl3 + dpl3;
            this.CadaTrab.Pl4 = this.CadaTrab.Pl4 + dpl4;
            this.CadaTrab.El1 = this.CadaTrab.El1 + del1;
            this.CadaTrab.El2 = this.CadaTrab.El2 + del2;
            this.CadaTrab.El3 = this.CadaTrab.El3 + del3;
            this.CadaTrab.El4 = this.CadaTrab.El4 + del4;
            this.CadaTrab.Rl1 = this.CadaTrab.Rl1 + drl1;
            this.CadaTrab.Rl2 = this.CadaTrab.Rl2 + drl2;
            this.CadaTrab.Rl3 = this.CadaTrab.Rl3 + drl3;
            this.CadaTrab.Rl4 = this.CadaTrab.Rl4 + drl4;
            this.CadaTrab.Pf1 = this.CadaTrab.Pf1 + dpf1;
            this.CadaTrab.Pf2 = this.CadaTrab.Pf2 + dpf2;
            this.CadaTrab.Pf3 = this.CadaTrab.Pf3 + dpf3;
            this.CadaTrab.Pf4 = this.CadaTrab.Pf4 + dpf4;
            this.CadaTrab.Ef1 = this.CadaTrab.Ef1 + def1;
            this.CadaTrab.Ef2 = this.CadaTrab.Ef2 + def2;
            this.CadaTrab.Ef3 = this.CadaTrab.Ef3 + def3;
            this.CadaTrab.Ef4 = this.CadaTrab.Ef4 + def4;
            this.CadaTrab.Rf1 = this.CadaTrab.Rf1 + drf1;
            this.CadaTrab.Rf2 = this.CadaTrab.Rf2 + drf2;
            this.CadaTrab.Rf3 = this.CadaTrab.Rf3 + drf3;
            this.CadaTrab.Rf4 = this.CadaTrab.Rf4 + drf4;
            this.CadaTrab.Impo = 0;
            this.CadaTrab.Tl1 = dtl1;
            this.CadaTrab.Tl2 = dtl2;
            this.CadaTrab.Tl3 = dtl3;
            this.CadaTrab.Tl4 = dtl4;
            this.CadaTrab.El11 = this.CadaTrab.El11 + del11;
            this.CadaTrab.El22 = this.CadaTrab.El22 + del22;
            this.CadaTrab.El33 = this.CadaTrab.El33 + del33;
            this.CadaTrab.El44 = this.CadaTrab.El44 + del44;
            this.CadaTrab.Rl11 = this.CadaTrab.Rl11 + drl11;
            this.CadaTrab.Rl22 = this.CadaTrab.Rl22 + drl22;
            this.CadaTrab.Rl33 = this.CadaTrab.Rl33 + drl33;
            this.CadaTrab.Rl44 = this.CadaTrab.Rl44 + drl44;
            this.CadaTrab.Ef11 = this.CadaTrab.Ef11 + def11;
            this.CadaTrab.Ef22 = this.CadaTrab.Ef22 + def22;
            this.CadaTrab.Ef33 = this.CadaTrab.Ef33 + def33;
            this.CadaTrab.Ef44 = this.CadaTrab.Ef44 + def44;
            this.CadaTrab.Rf11 = this.CadaTrab.Rf11 + drf11;
            this.CadaTrab.Rf22 = this.CadaTrab.Rf22 + drf22;
            this.CadaTrab.Rf33 = this.CadaTrab.Rf33 + drf33;
            this.CadaTrab.Rf44 = this.CadaTrab.Rf44 + drf44;
            this.CadaTrab.Pls = this.CadaTrab.Pls + pls;
            this.CadaTrab.Pfs = this.CadaTrab.Pfs + pfs;
            this.CadaTrab.Els = this.CadaTrab.Els + els;
            this.CadaTrab.Eln = this.CadaTrab.Eln + eln;
            this.CadaTrab.Efs = this.CadaTrab.Efs + efs;
            this.CadaTrab.Efn = this.CadaTrab.Efn + efn;
            this.CadaTrab.Rls = this.CadaTrab.Rls + rls;
            this.CadaTrab.Rln = this.CadaTrab.Rln + rln;
            this.CadaTrab.Rfs = this.CadaTrab.Rfs + rfs;
            this.CadaTrab.Rfn = this.CadaTrab.Rfn + rfn;

        }

        public string GenerarFicheroLEstancia(ManagerNomina _mn, string Periodo)
        {
            List<MatriciLEOtroImporte> _amultiplicar = new MatriciLEOtroImporte().Listar(_mn);
            List<MatriciLEPrecios> _lospre = new MatriciLEPrecios().Listar(_mn);
            List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            foreach (MatriciLEPrecios _cadapre in _lospre)
            {
                pl[_cadapre.Noche] = _cadapre.Penin; // Precio Laborable Peninsula
                el[_cadapre.Noche] = _cadapre.Euro;  // Precio Laborable Europa
                rl[_cadapre.Noche] = _cadapre.Resto; // Precio Laborable Resto
                pf[_cadapre.Noche] = _cadapre.Penif; // Precio Festivo Peninsula
                ef[_cadapre.Noche] = _cadapre.Eurof; // Precio Festivo Europa
                rf[_cadapre.Noche] = _cadapre.Restf; // Precio Festivo Resto
            }
            decimal import = 0; int inci = 0; int mas15 = 0;

            ParametrosCP _este = new ParametrosCP().Get_ParametrosCP(_mn);
            if (string.IsNullOrEmpty(_este.Cano))
            {
                return "-1";
            }
            string _nombreficherofinal = _este.Cano.Substring(_este.Cano.LastIndexOf('\\') + 1);
            // Cambiar el nombre del fichero (habitualmente fchronos por estancia.txt)
            _este.Cano = _este.Cano.Replace(_nombreficherofinal, "estancia.txt");

            FileInfo aCopiar = new FileInfo(_este.Cano);

            List<MatriciLERdo> _estos = new MatriciLERdo().Lista(_mn, " and p_LargaEstanciaRdo.peri = '" + Periodo + "' ");
            if (_estos != null)
            {
                if (_estos.Count == 0)
                {
                    return "-2";
                }
            }
            else
            {
                return "-2";
            }

            // Borrar el fichero que ya existia
            if (aCopiar.Exists)
            {
                aCopiar.Delete();
            }
            // Crear el fichero
            if (!File.Exists(_este.Cano))
            {
                string _linea = "";
                TextWriter sw = new StreamWriter(_este.Cano);
                // Leer lineas de p_TrabajadoresNominas
                foreach (MatriciLERdo _cada in _estos.OrderBy(x => x.CodTrabajador).ToList())
                {
                    TrabajadoresCP _eltrab = _lostrab.Find(x => x.Trab_id == _cada.TrabId);
                    if (_eltrab.Codigo == "0396")
                    {

                    }

                    mas15 = 0;
                    if (_amultiplicar != null)
                    {
                        MatriciLEOtroImporte _am = _amultiplicar.Find(x => x.GrupoId == _eltrab.Div1);
                        if (_am != null)
                        {
                            mas15 = 1;
                        }
                    }

                    if (_cada.Pl1 > 0 || _cada.El1 > 0 || _cada.Rl1 > 0)
                    {
                        inci = 2250; // en peninsula europa o resto SC < 30
                        import = (_cada.Pl1 * pl[1]) + (_cada.El1 * el[1]) + (_cada.Rl1 * rl[1]);
                        if (mas15 == 1) { import = import + ((_cada.Pl1 + _cada.El1 + _cada.Rl1) * 15); }

                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }
                    if (_cada.El11 > 0 || _cada.Rl11 > 0)
                    {
                        inci = 2150; //  en europa o resto NC < 30
                        import = (_cada.El11 * el[1]) + (_cada.Rl11 * rl[1]);
                        if (mas15 == 1) { import = import + ((_cada.El11 + _cada.Rl11) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }
                    if (_cada.Pl2 > 0 || _cada.El2 > 0 || _cada.Rl2 > 0)
                    {
                        inci = 2251; // peninsula europa o resto SC    30 - 61
                        import = (_cada.Pl2 * pl[2]) + (_cada.El2 * el[2]) + (_cada.Rl2 * rl[2]);
                        if (mas15 == 1) { import = import + ((_cada.Pl2 + _cada.El2 + _cada.Rl2) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }
                    if (_cada.El22 > 0 || _cada.Rl22 > 0)
                    {
                        inci = 2151; // europa o resto NC 30 - 61
                        import = (_cada.El22 * el[2]) + (_cada.Rl22 * rl[2]);
                        if (mas15 == 1) { import = import + ((_cada.El22 + _cada.Rl22) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pl3 > 0 || _cada.El3 > 0 || _cada.Rl3 > 0)
                    {
                        inci = 2252; // peninsula europa o resto SC
                        import = (_cada.Pl3 * pl[3]) + (_cada.El3 * el[3]) + (_cada.Rl3 * rl[3]);
                        if (mas15 == 1) { import = import + ((_cada.Pl3 + _cada.El3 + _cada.Rl3) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.El33 > 0 || _cada.Rl33 > 0)
                    {
                        inci = 2152; // europa o resto NC 
                        import = (_cada.El33 * el[3]) + (_cada.Rl33 * rl[3]);
                        if (mas15 == 1) { import = import + ((_cada.El33 + _cada.Rl33) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pl4 > 0 || _cada.El4 > 0 || _cada.Rl4 > 0)
                    {
                        inci = 2253; // peninsula europa o resto SC 
                        import = (_cada.Pl4 * pl[4]) + (_cada.El4 * el[4]) + (_cada.Rl4 * rl[4]);
                        if (mas15 == 1) { import = import + ((_cada.Pl4 + _cada.El4 + _cada.Rl4) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.El44 > 0 || _cada.Rl44 > 0)
                    {
                        inci = 2153; // europa o resto NC 
                        import = (_cada.El44 * el[4]) + (_cada.Rl44 * rl[4]);
                        if (mas15 == 1) { import = import + ((_cada.El44 + _cada.Rl44) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pf1 > 0 || _cada.Ef1 > 0 || _cada.Rf1 > 0)
                    {
                        inci = 2255; // peninsula europa o resto SC 
                        import = (_cada.Pf1 * pf[1]) + (_cada.Ef1 * ef[1]) + (_cada.Rf1 * rf[1]);
                        if (mas15 == 1) { import = import + ((_cada.Pf1 + _cada.Ef1 + _cada.Rf1) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Ef11 > 0 || _cada.Rf11 > 0)
                    {
                        inci = 2155; // europa o resto NC 
                        import = (_cada.Ef11 * ef[1]) + (_cada.Rf11 * rf[1]);
                        if (mas15 == 1) { import = import + ((_cada.Ef11 + _cada.Rf11) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pf2 > 0 || _cada.Ef2 > 0 || _cada.Rf2 > 0)
                    {
                        inci = 2256; // peninsula europa o resto SC 
                        import = (_cada.Pf2 * pf[2]) + (_cada.Ef2 * ef[2]) + (_cada.Rf2 * rf[2]);
                        if (mas15 == 1) { import = import + ((_cada.Pf2 + _cada.Ef2 + _cada.Rf2) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Ef22 > 0 || _cada.Rf22 > 0)
                    {
                        inci = 2156; // europa o resto NC 
                        import = (_cada.Ef22 * ef[2]) + (_cada.Rf22 * rf[2]);
                        if (mas15 == 1) { import = import + ((_cada.Ef22 + _cada.Rf22) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pf3 > 0 || _cada.Ef3 > 0 || _cada.Rf3 > 0)
                    {
                        inci = 2257; // peninsula europa o resto SC 
                        import = (_cada.Pf3 * pf[3]) + (_cada.Ef3 * ef[3]) + (_cada.Rf3 * rf[3]);
                        if (mas15 == 1) { import = import + ((_cada.Pf3 + _cada.Ef3 + _cada.Rf3) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Ef33 > 0 || _cada.Rf33 > 0)
                    {
                        inci = 2157; // europa o resto NC 
                        import = (_cada.Ef33 * ef[3]) + (_cada.Rf33 * rf[3]);
                        if (mas15 == 1) { import = import + ((_cada.Ef33 + _cada.Rf33) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Pf4 > 0 || _cada.Ef4 > 0 || _cada.Rf4 > 0)
                    {
                        inci = 2258; // peninsula europa o resto SC
                        import = (_cada.Pf4 * pf[4]) + (_cada.Ef4 * ef[4]) + (_cada.Rf4 * rf[4]);
                        if (mas15 == 1) { import = import + ((_cada.Pf4 + _cada.Ef4 + _cada.Rf4) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }

                    if (_cada.Ef44 > 0 || _cada.Rf44 > 0)
                    {
                        inci = 2158; // europa o resto NC 
                        import = (_cada.Ef44 * ef[4]) + (_cada.Rf44 * rf[4]);
                        if (mas15 == 1) { import = import + ((_cada.Ef44 + _cada.Rf44) * 15); }
                        _linea = _eltrab.CodigoEmpresaYTrabajador.Trim() + "|" +
                                 inci + "|" +
                                 import;
                        sw.WriteLine(_linea);
                    }
                }
                sw.Close();
            }

            return new Traduccion().Traduce(_mn, "Fichero Ok. " + _este.Cano);
        }

        public string PLE_ComprobarFechasHco(DateTime ViajeDesde, DateTime ViajeHasta, List<TrabajadoresSituaciones> DatosHcoTrab)
        {
            DateTime _nuevodesde = new DateTime(); DateTime _nuevohasta = new DateTime();

            // Leer todas las situaciones de este trabajador 
            // en las que ha estado activo como PLE
            foreach (TrabajadoresSituaciones _hco in DatosHcoTrab.OrderBy(x => x.DesdeF).ThenBy(x => x.HastaF).ToList())
            {
                // Inicio del viaje es posterior a Hco_Fecha_Hasta, no esta en este situacion
                // (se han pasado 'por arriba'). Va a mirar el siguiente rango.
                if (ViajeDesde > _hco.HastaF && _hco.HastaF != DateTime.MinValue)
                {
                    continue;
                }
                // Fin del viaje es anterior a Hco_Fecha_Desde, no esta en este situacion
                // (no ha llegado 'por abajo'). Va a mirar el siguiente rango.
                if (ViajeHasta < _hco.DesdeF)
                {
                    continue;
                }

                // Hco_Fecha_Hasta sin fecha de cierre (actualmente en esta situacion)
                if (_hco.HastaF == DateTime.MinValue)
                {
                    if (ViajeDesde >= _hco.DesdeF)
                    {
                        // viaje_desde y viaje_hasta estan de alta esta situacion 
                        _nuevodesde = ViajeDesde; _nuevohasta = ViajeHasta;
                        break;
                    }
                    else
                    {
                        // viaje_desde es menor que el Hco_Fecha_Desde
                        // (el viaje_desde valido es el Hco_Fecha_Desde)
                        _nuevodesde = _hco.DesdeF; _nuevohasta = ViajeHasta;
                        break;
                    }
                }

                // Inicio y Fin del viaje validos
                _nuevodesde = ViajeDesde; _nuevohasta = ViajeHasta;
                // Cambiar Inicio del viaje si es anterior a Hco_Fecha_desde
                if (ViajeDesde <= _hco.DesdeF)
                {
                    _nuevodesde = _hco.DesdeF;
                }
                // Cambiar Fin del viaje si es posterior a Hco_Fecha_hasta
                if (ViajeHasta >= _hco.HastaF)
                {
                    _nuevodesde = _hco.HastaF;
                }
                break;
            }

            return _nuevodesde + ";" + _nuevohasta;
        }

        public MatriciLECalculo()
        {

        }
    }
}