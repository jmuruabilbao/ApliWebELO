using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace NominaWeb
{

    public class MatriciNominaTmp
    {
        public int TrabId { get; set; }
        public int EmpresaId { get; set; }
        public int InciId { get; set; }
        public int Div1Id { get; set; }
        public int InciCodi { get; set; }
        public string NombInci { get; set; }
        public DateTime Fecha { get; set; }
        public int CalendarioCodi { get; set; }
        public string FormatoHD { get; set; }
        public string EfectoNomina { get; set; }
        public decimal Planificado { get; set; }
        public int PlanificadoMinutos { get; set; }
        public decimal Valor { get; set; }
        public int HorarioId { get; set; }
        public int HorarioCodigo { get; set; }
    }
    public class MatriciPasoNomina
    {
        public int GenerarDatosNominaMatrici(ManagerNomina _mn, int IdEmpresa,
                                             string DesdeEmpleado, string HastaEmpleado,
                                             string DesdeF, string HastaF)
        {
            TrabajadoresRdoNomina _accn = new TrabajadoresRdoNomina();
            Horarios horarioinicial = new Horarios();
            int _rdo = 0; int _trabencurso = 0; int _empresaencurso = 0; int _calendarioencurso = 0;
            string _unsolotrab = "N"; string _unasolafech = "N";
            string _litwherefechas = ""; string _litwheretraba = ""; string _litwhereorden = "";
            DateTime InicioAgno = DateTime.MinValue;
            DateTime FinAgno = DateTime.MinValue; int _mas5minutos = 0;
            DateTime _desdeFViaje = new DateTime(); DateTime _hastaFViaje = new DateTime();
            decimal _diasnocoti = 0; decimal _diasboroa = 0;

            try
            {
                int _rdoborre = _accn.BorreDatosNomina(_mn,
                                                       IdEmpresa, DesdeEmpleado, HastaEmpleado,
                                                       DesdeF, HastaF);

                List<Incidencias> _lasinci = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
                List<Horarios> _loshora = new Horarios().Get_ListaHorarios(_mn, -1, -1, null);
                EmpresasCP _laempr = new EmpresasCP().Get_EmpresaCP(_mn, IdEmpresa);
                if (_laempr.E2i1 != 0) // Para que la 2a. baja de enfermedad de socios intervenga en este calculo
                {
                    _laempr.Eni3 = _laempr.E2i1;
                }

                List<TrabajadoresCP> _lostrab = new TrabajadoresCP().Get_ListaTrabajadores(_mn, " and c_empresas.id = '" + _laempr.Id + "' ");
                List<TurnosMaestros> _loscalm = new TurnosMaestros().ListaTurnosMaestros(_mn, -1, "");
                List<TrabajadoresMAutom> _losviajes = new TrabajadoresMAutom().ListaTrabajadoresMAutom(_mn, " and (year(p_TrabajadoresMAutom.desf)= '" + Convert.ToDateTime(DesdeF).Year + "' or year(p_TrabajadoresMAutom.hasf)= '" + Convert.ToDateTime(HastaF).Year + "') ", "N", -1);

                List<MatriciPijama> _listapijama = new MatriciPijama().Listar(_mn,
                        " and tipol = 'T' and cabe15 <> 0 " +
                        " and p_pijama.trab_id in (select c_trabajadores.id " +
                                                  "from c_trabajadores " +
                                                  "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                                                  "where c_empresas.id = '" + _laempr.Id + "' " +
                                                  " and c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeEmpleado + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                                  " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaEmpleado + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ")) ");

                HcoLin _accesohcolin = new HcoLin();

                // Acelerar la select
                if (string.IsNullOrEmpty(DesdeEmpleado) == false || string.IsNullOrEmpty(DesdeEmpleado) == false)
                {
                    if (DesdeEmpleado == HastaEmpleado)
                    {
                        _unsolotrab = "S";
                        _litwheretraba = " c_trabajadores.codigo = RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeEmpleado + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") ";
                    }
                    else
                    {
                        _litwheretraba = " c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeEmpleado + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                                         " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaEmpleado + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") ";
                    }
                }

                DateTime DesdeFecha = Convert.ToDateTime(DesdeF);
                DateTime HastaFecha = Convert.ToDateTime(HastaF);
                InicioAgno = new DateTime(DesdeFecha.Year, 1, 1, 0, 0, 0);
                FinAgno = new DateTime(HastaFecha.Year, 12, 31, 0, 0, 0);

                if (DesdeFecha == HastaFecha)
                {
                    _unasolafech = "N";
                    _litwherefechas = " p_hcocab.fech = '" + DesdeFecha + "' ";
                }
                else
                {
                    _litwherefechas = " p_hcocab.fech > '" + DesdeFecha.AddDays(-1) + "' and p_hcocab.fech < '" + HastaFecha.AddDays(1) + "'";
                }

                if (_unsolotrab == "S" || _unasolafech == "S")
                {
                    if (_unsolotrab == "S" && _unasolafech == "S")
                    {
                        _litwhereorden = " and " + _litwheretraba;
                        if (string.IsNullOrEmpty(_litwherefechas) == false) { _litwhereorden += " and " + _litwherefechas; }
                    }
                    if (_unsolotrab == "S" && _unasolafech == "N")
                    {
                        _litwhereorden = " and " + _litwheretraba;
                        if (string.IsNullOrEmpty(_litwherefechas) == false) { _litwhereorden += " and " + _litwherefechas; }
                    }
                    if (_unsolotrab == "N" && _unasolafech == "S")
                    {
                        _litwhereorden = " and " + _litwherefechas;
                        if (string.IsNullOrEmpty(_litwheretraba) == false) { _litwhereorden += " and " + _litwheretraba; }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(_litwheretraba) == false || string.IsNullOrEmpty(_litwherefechas) == false)
                    {
                        if (string.IsNullOrEmpty(_litwheretraba) == false && string.IsNullOrEmpty(_litwherefechas) == false)
                        {
                            _litwhereorden = " and " + _litwheretraba;
                            if (string.IsNullOrEmpty(_litwherefechas) == false) { _litwhereorden += " and " + _litwherefechas; }
                        }
                        if (string.IsNullOrEmpty(_litwheretraba) == false && string.IsNullOrEmpty(_litwherefechas))
                        {
                            _litwhereorden = " and " + _litwheretraba;
                            if (string.IsNullOrEmpty(_litwherefechas) == false) { _litwhereorden += " and " + _litwherefechas; }
                        }
                        if (string.IsNullOrEmpty(_litwheretraba) && string.IsNullOrEmpty(_litwherefechas) == false)
                        {
                            _litwhereorden = " and " + _litwherefechas;
                            if (string.IsNullOrEmpty(_litwheretraba) == false) { _litwhereorden += " and " + _litwheretraba; }
                        }
                    }
                }

                string Comando = "";
                string Conecta = _mn.login_datos.instalacion_datos.Conexion;
                // Primera pasada: Comun para todos
                Comando = "select p_hcocab.trab_id, isnull(p_hcolin.inci_id,-1) inci_id,p_hcocab.fech, " +
                           "isnull(c_incidencias.codigo,-1) CODINC," +
                           "isnull(c_incidencias.nombre,'') NOMBINC," +
                           "isnull(c_incidencias.dese,'0') dese, " +
                           "isnull(c_incidencias.eg01,'0') eg01," +
                           "isnull(c_trabajadores.div1_id,'') SECCION," +
                           "c_trabajadores.codigo CODTRA, " +
                           "isnull(c_trabajadores.apellido1,'') +' '+ isnull(c_trabajadores.apellido2,'') +', '+ isnull(c_trabajadores.nombre,'') Apellidos, " +
                           "p_turnosmaestros.codigo CODCAL,c_empresas.id empresaid," +
                           "p_hcocab.tpla,p_hcocab.hora_id,p_horarios.codigo codigohor," +
                           "case when c_incidencias.dese = 'H' then (convert(int,time - (time % 1)) * 60  " +
                                                                  "+ convert(int, (time % 1) * 100)) " +
                                                               "else time end " +
                           "from p_hcocab (NOLOCK) " +
                           "inner join p_trabajadores on p_trabajadores.trab_id = p_hcocab.trab_id  " +
                           "inner join c_trabajadores on c_trabajadores.id = p_trabajadores.trab_id " +
                           "inner join c_empresas on c_empresas.id = c_trabajadores.empresa_id " +
                           "inner join p_hcolin on p_hcolin.instalacion_id = p_hcocab.instalacion_id and " +
                                                  "p_hcolin.trab_id = p_hcocab.trab_id and " +
                                                  "p_hcolin.fech = p_hcocab.fech and " +
                                                  "p_hcolin.vali in ('S','A') " +
                           "left join c_incidencias on c_incidencias.id = p_hcolin.inci_id and " +
                                                      "c_incidencias.codigo <> 54 " + // 54-Dto Nomina Secalcula aqui mismo. No debe leerse una vez generada
                           "inner join p_turnosmaestros on p_turnosmaestros.id = p_trabajadores.cale_id " +
                           "inner join p_horarios on p_horarios.id = p_hcocab.hora_id " +
                           "where p_hcocab.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                           _litwhereorden + " " +
                           "and p_trabajadores.trat = 0 " +
                           "and p_hcocab.trab_id = c_trabajadores.id " +
                           "and p_hcocab.stat <> 'X' " +
                           "and c_empresas.Id = '" + IdEmpresa + "' " +
                           "and p_hcocab.instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                           "and p_hcocab.instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                           "and p_hcocab.instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                           "order by p_hcocab.trab_id";

                List<MatriciNominaTmp> _datos = new List<MatriciNominaTmp>();
                List<TrabajadoresRdoNomina.RdoNomGrabar> _grabar = new List<TrabajadoresRdoNomina.RdoNomGrabar>();
                string _s = "";
                using (SqlConnection connection = new SqlConnection(Conecta))
                {
                    connection.Open();
                    SqlCommand select = new SqlCommand(Comando, connection);
                    SqlDataReader reader = select.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            MatriciNominaTmp Tope = new MatriciNominaTmp();
                            Tope.TrabId = Convert.ToInt32(reader["trab_id"]);
                            Tope.EmpresaId = Convert.ToInt32(reader["empresaid"]);
                            Tope.InciId = Convert.ToInt32(reader["inci_id"]);
                            Tope.InciCodi = Convert.ToInt32(reader["codinc"]);
                            Tope.NombInci = Convert.ToString(reader["nombinc"]);
                            Tope.FormatoHD = Convert.ToString(reader["dese"]);
                            Tope.EfectoNomina = Convert.ToString(reader["eg01"]);
                            Tope.Div1Id = Convert.ToInt32(reader["SECCION"]);
                            Tope.Fecha = Convert.ToDateTime(reader["fech"]);
                            Tope.CalendarioCodi = Convert.ToInt32(reader["codcal"]);
                            Tope.Planificado = Convert.ToDecimal(reader["tpla"]);
                            Tope.PlanificadoMinutos = _mn.Convertir_MinutosDecAFormatoInt(Tope.Planificado);
                            Tope.HorarioId = Convert.ToInt32(reader["hora_id"]);
                            Tope.HorarioCodigo = Convert.ToInt32(reader["codigohor"]);
                            _s = Convert.ToString(reader[15]);
                            if (string.IsNullOrEmpty(_s)) { Tope.Valor = 0; } else { Tope.Valor = Convert.ToDecimal(_s); }
                            _datos.Add(Tope);
                        }
                    }
                    connection.Close();
                }

                //////////////////////////////////////////////////////////////////////////////////////////
                // Por cada Trabajador ///////////////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////
                List<MatriciNominaTmp> distintostrabas = _datos.GroupBy(x => new { x.TrabId }).Select(group => group.First()).ToList();
                foreach (MatriciNominaTmp _trleido in distintostrabas)
                {
                    List<MatriciNominaTmp> _datostr = _datos.FindAll(x => x.TrabId == _trleido.TrabId);
                    foreach (MatriciNominaTmp _este in _datostr)
                    {
                        _trabencurso = _trleido.TrabId;
                        _empresaencurso = _trleido.EmpresaId;
                        _calendarioencurso = _trleido.CalendarioCodi;

                        if (_este.EfectoNomina == "0") // No intervienen las que no afectan a nomina
                        {
                            continue;
                        }

                        // Las que no son de IT
                        if (_este.InciId != _laempr.Aci1 && _este.InciId != _laempr.Aci2 && _este.InciId != _laempr.Aci3 &&
                            _este.InciId != _laempr.Eni1 && _este.InciId != _laempr.Eni2 && _este.InciId != _laempr.Eni3 &&
                            _este.InciId != _laempr.Mai1 && _este.InciId != _laempr.Mai2 && _este.InciId != _laempr.Mai3 &&
                            _este.InciId != _laempr.Asi1 && _este.InciId != _laempr.Asi2 && _este.InciId != _laempr.Asi3 &&
                            _este.InciId != _laempr.Esi1 && _este.InciId != _laempr.Esi2 && _este.InciId != _laempr.Esi3 &&
                            _este.InciId != _laempr.Msi1 && _este.InciId != _laempr.Msi2 && _este.InciId != _laempr.Msi3 &&
                            _este.Valor != 0)
                        {
                            // A todas se les acumulan los minutos. 
                            // Pero hay los siguientes casos de cambio de codigo o de valor:

                            // A los de los turnos 501,502,503,504 en vez de 62-PlusFestivo le ha estado generando 72-PlusFestiboTurno500
                            // La diferencia es que lo ha generado incluso si tenian que venir a trabajar. Cara a nómina es el mismo 
                            if (_este.InciCodi == 72)  // 72-Plus Festivo Turno 500
                            {
                                _este.InciCodi = 62; // 62-Plus Festivo
                                _este.InciId = _lasinci.Find(x => x.Codigo == _este.InciCodi.ToString()).Identificador;
                            }

                            // 61-HORAS NOCTURNO no se pagan si son menos de 1/2 hora
                            if (_este.InciCodi == 61)
                            {
                                if (_este.Valor < 30)
                                {
                                    continue;
                                }
                            }

                            // 61-HORAS NOCTURNO y 60-HORAS RELEVO si es justo 8 horas añadir 5 minutos
                            if (_este.InciCodi == 61 || _este.InciCodi == 60)
                            {
                                if (_este.Valor == 480)
                                {
                                    _este.Valor = 485;
                                }
                            }

                            // 50-PERMISO NO RETRIBUIDO 59-HUELGA 56-SANCION 57.DTO. FALTA MARCAJE
                            // Solo para 001001, 001003 y 001009
                            if ((_este.InciCodi == 50 || _este.InciCodi == 59 ||
                                 _este.InciCodi == 56 || _este.InciCodi == 57) && (_este.EmpresaId != 2 && _este.EmpresaId != 6))
                            {
                                _este.Valor = 485;
                            }

                            // Condiciones solo para la 001003 ////////////////////////////////////////////////
                            if (_laempr.Codigo == "001003")
                            {
                                // No generar 62-PLUS FESTIVO
                                if (_este.InciCodi == 62)
                                {
                                    continue;
                                }
                                // Para la 61-HORAS NOCTURNO si viene 8 horas o más, pasar a 7.12. Else * 0.92
                                if (_este.InciCodi == 61)
                                {
                                    if (_este.Valor >= 8) { _este.Valor = Convert.ToDecimal(7.12); }
                                    else { _este.Valor = _este.Valor * Convert.ToDecimal(0.92); }
                                    _este.EfectoNomina = "E";
                                }
                                // Para la 80-HORAS EXTRAS si es domingo convertir el codigo de incidencia a 808
                                // Y de Lunes a Sabado pasa a ser el 809
                                if (_este.InciCodi == 80)
                                {
                                    if (Convert.ToInt32(_este.Fecha.DayOfWeek) == 0)
                                    {
                                        _este.InciCodi = 809;
                                        _este.InciId = _lasinci.Find(x => x.Codigo == _este.InciCodi.ToString()).Identificador;
                                    }
                                    else
                                    {
                                        _este.InciCodi = 808;
                                        _este.InciId = _lasinci.Find(x => x.Codigo == _este.InciCodi.ToString()).Identificador;
                                    }
                                }
                            }

                            // Cambio codigo. Para que no coticen cuando trabajan en el extranjero
                            TrabajadoresMAutom _aviajar = _losviajes.FirstOrDefault(x => x.Trab_id == _este.TrabId &&
                                                                                         x.Desf <= _este.Fecha &&
                                                                                         x.Hasf >= _este.Fecha &&
                                                                                         x.Resp == "N" &&
                                                                                         (x.Loca == "E" || x.Loca == "R"));
                            if (_aviajar != null)
                            {
                                if (_este.InciCodi == 60) { _este.InciCodi = 6; }                     // 60-HORASRELEVO
                                if (_este.InciCodi == 61) { _este.InciCodi = 7; }                     // 61-HORASNOCTURNO
                                if (_este.InciCodi == 64) { _este.InciCodi = 164; }                   // 64-PLUSSABADO  Solo Empresa 00102
                                if (_este.InciCodi == 65) { _este.InciCodi = 165; }                   // 64-PLUSDOMINGO Solo Empresa 00102
                                if (_este.InciCodi == 66) { _este.InciCodi = 9; }                     // 66-HORASEXTRASADISFR
                                if (_este.InciCodi == 80) { _este.InciCodi = 3; }                     // 80-HORASEXTRAS
                                if (_este.InciCodi == 62 || _este.InciCodi == 63) { _este.InciCodi = 8; }  // 62-PLUSFESTIVO 63-PLUSFESTIVOEXT
                                _este.InciId = _lasinci.Find(x => x.Codigo == _este.InciCodi.ToString()).Identificador;
                            }
                        }
                        else
                        {
                            // IT de Socios solo
                            if (_este.EmpresaId == 2 || _este.EmpresaId == 6)
                            {
                                // Para estos horarios, si han hecho presencia = planificado, se le suma 5 minutos.
                                // (sino lo que haya hecho)
                                _mas5minutos = 0;
                                if (_este.HorarioCodigo == 300 || _este.HorarioCodigo == 310 || _este.HorarioCodigo == 320)
                                {
                                    if (_este.PlanificadoMinutos == _este.Valor)
                                    {
                                        _mas5minutos = 5;
                                    }
                                }

                                _este.Valor = _este.Valor + _mas5minutos;
                                _este.EfectoNomina = "S";
                            }
                            else
                            {
                                _este.Valor = 0;
                            }
                        }

                        // Meter en la lista 
                        if (_este.InciCodi == 5) { _este.NombInci = "NORMALES NO COTIZA"; }
                        if (_este.InciCodi == 6) { _este.NombInci = "RELEVO NO COTIZA"; }
                        if (_este.InciCodi == 7) { _este.NombInci = "NOCTURNO NO COTIZA"; }
                        if (_este.InciCodi == 8) { _este.NombInci = "FESTIVO NO COTIZA"; }
                        if (_este.InciCodi == 9) { _este.NombInci = "EXTRAS NO COTIZA(25%) "; }
                        if (_este.InciCodi == 3) { _este.NombInci = "EXTRAS NO COTIZA(100%)"; }
                        if (_este.InciCodi == 164) { _este.NombInci = "SABADO FUERA"; }
                        if (_este.InciCodi == 165) { _este.NombInci = "DOMINGO FUERA"; }
                        if (_este.InciCodi == 808) { _este.NombInci = "EXTRAS LABORALES 001003"; }
                        if (_este.InciCodi == 809) { _este.NombInci = "EXTRAS FESTIVAS 001003"; }

                        if (_este.Valor != 0)
                        {
                            TrabajadoresRdoNomina.RdoNomGrabar _actual = _grabar.FirstOrDefault(x => x.Trab == _trleido.TrabId
                                                                                             && x.CodIn == _este.InciCodi);
                            if (_actual == null)
                            {
                                TrabajadoresRdoNomina.RdoNomGrabar _alta = new TrabajadoresRdoNomina.RdoNomGrabar();
                                _alta.Trab = _trleido.TrabId;
                                _alta.Inci = _este.InciId;
                                _alta.CodIn = _este.InciCodi;
                                _alta.NombreInci = _este.NombInci;
                                _alta.CodCal = _este.CalendarioCodi;
                                _alta.Formato = _este.FormatoHD;
                                _alta.EfectoNomina = _este.EfectoNomina;
                                _alta.Valor = new TrabajadoresRdoNomina().SumaRestaNomina(_este.EfectoNomina, 0, _este.Valor);
                                _grabar.Add(_alta);
                            }
                            else
                            {
                                _actual.Valor = new TrabajadoresRdoNomina().SumaRestaNomina(_este.EfectoNomina, _actual.Valor, _este.Valor);
                            }
                        }
                    }

                    // Fin de un trabajador. Para que no coticen cuando trabajan en el extranjero
                    _diasnocoti = 0; decimal _baza = 0;
                    List<TrabajadoresMAutom> _aviajar2 = _losviajes.FindAll(x => x.Trab_id == _trabencurso &&
                                                                                  (
                                                                                   (x.Desf >= DesdeFecha && x.Hasf <= HastaFecha)
                                                                                   ||
                                                                                   (x.Hasf >= HastaFecha && x.Desf <= HastaFecha)
                                                                                   ||
                                                                                   (x.Desf <= DesdeFecha && x.Hasf >= DesdeFecha)
                                                                                  ) &&
                                                                                x.Resp == "N" &&
                                                                                (x.Loca == "E" || x.Loca == "R")
                                                                           );
                    foreach (TrabajadoresMAutom _acv in _aviajar2)
                    {
                        _desdeFViaje = _acv.Desf; _hastaFViaje = _acv.Hasf;
                        if (DesdeFecha > _acv.Desf) { _desdeFViaje = DesdeFecha; }
                        if (_acv.Hasf > HastaFecha) { _hastaFViaje = HastaFecha; }
                        for (DateTime i = _desdeFViaje; i <= Convert.ToDateTime(_hastaFViaje); i = i.AddDays(1))
                        {
                            MatriciNominaTmp _horariodeesedia = _datos.Find(x => x.TrabId == _trleido.TrabId &
                                                                                 x.Fecha == i);
                            if (_horariodeesedia != null)
                            {
                                if (_horariodeesedia.HorarioCodigo != 0)
                                {
                                    if (_empresaencurso == 2 || _empresaencurso == 6)
                                    {
                                        _baza = _baza + Convert.ToDecimal(8.05);
                                        //_diasnocoti = _diasnocoti + 485; // 8h05min
                                        _diasnocoti = _diasnocoti + Convert.ToDecimal(8.05);
                                    }
                                    else
                                    {
                                        _baza = _baza + 1;
                                        _diasnocoti = _diasnocoti + 1;
                                    }
                                }
                            }
                        }
                    }
                    if (_diasnocoti != 0)
                    {
                        _diasnocoti = _mn.Convertir_MinutosDecAFormatoInt(_diasnocoti);
                        // Meter en la lista
                        TrabajadoresRdoNomina.RdoNomGrabar _alta = new TrabajadoresRdoNomina.RdoNomGrabar();
                        _alta.Trab = _trabencurso;
                        _alta.Inci = _lasinci.Find(x => x.Codigo == "4").Identificador;
                        _alta.CodIn = 4;
                        _alta.NombreInci = "NORMALES NO COTIZA +";
                        _alta.CodCal = _calendarioencurso;
                        _alta.Formato = "D";
                        _alta.EfectoNomina = "S";
                        _alta.Valor = new TrabajadoresRdoNomina().SumaRestaNomina(_alta.EfectoNomina, 0, _diasnocoti);
                        _grabar.Add(_alta);

                        _alta = new TrabajadoresRdoNomina.RdoNomGrabar();
                        _alta.Trab = _trabencurso;
                        _alta.Inci = _lasinci.Find(x => x.Codigo == "5").Identificador;
                        _alta.CodIn = 5;
                        _alta.NombreInci = "NORMALES NO COTIZA -";
                        _alta.CodCal = _calendarioencurso;
                        _alta.Formato = "D";
                        _alta.EfectoNomina = "S";
                        _alta.Valor = new TrabajadoresRdoNomina().SumaRestaNomina(_alta.EfectoNomina, 0, _diasnocoti);
                        _alta.Valor = _alta.Valor * -1;
                        _grabar.Add(_alta);
                    }

                    // Fin de un trabajador. Calcular importe de plus de 15€ por trabjar en Batz&Boroa
                    _diasboroa = 0;
                    _aviajar2 = _losviajes.FindAll(x => x.Trab_id == _trabencurso &&
                                                       (
                                                        (x.Desf >= DesdeFecha && x.Hasf <= HastaFecha)
                                                        ||
                                                        (x.Hasf >= HastaFecha && x.Desf <= HastaFecha)
                                                        ||
                                                        (x.Desf <= DesdeFecha && x.Hasf >= DesdeFecha)
                                                       ) &&
                                                       x.Loca == "B"
                                                  );
                    foreach (TrabajadoresMAutom _acv in _aviajar2)
                    {
                        _desdeFViaje = _acv.Desf; _hastaFViaje = _acv.Hasf;
                        if (DesdeFecha > _acv.Desf) { _desdeFViaje = DesdeFecha; }
                        if (_acv.Hasf > HastaFecha) { _hastaFViaje = HastaFecha; }
                        //for (DateTime i = _desdeFViaje; i <= Convert.ToDateTime(_hastaFViaje); i = i.AddDays(1))
                        //{
                        _diasboroa = _diasboroa +
                              Convert.ToInt32((_hastaFViaje - _desdeFViaje).TotalDays)
                              + 1;
                        //}
                    }
                    if (_diasboroa != 0)
                    {
                        // Meter en la lista
                        TrabajadoresRdoNomina.RdoNomGrabar _alta = new TrabajadoresRdoNomina.RdoNomGrabar();
                        _alta.Trab = _trabencurso;
                        _alta.Inci = _lasinci.Find(x => x.Codigo == "9999").Identificador;
                        _alta.CodIn = 9999;
                        _alta.NombreInci = "ESTANCIA EN BATZ & BOROA";
                        _alta.CodCal = _calendarioencurso;
                        _alta.Formato = "D";
                        _alta.EfectoNomina = "E";
                        _alta.Valor = new TrabajadoresRdoNomina().SumaRestaNomina(_alta.EfectoNomina, 0, _diasboroa);
                        _grabar.Add(_alta);
                    }
                }

                //////////////////////////////////////////////////////////////////////////////////////////
                // Alta en p_trabajadoresnominas /////////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////
                foreach (TrabajadoresRdoNomina.RdoNomGrabar _este in _grabar.Where(x => x.Valor != 0))
                {
                    TrabajadoresRdoNomina _alta = new TrabajadoresRdoNomina();
                    _alta.Trab_id = _este.Trab;
                    _alta.Inci_id = _este.Inci;
                    _alta.Descr = _este.NombreInci;
                    _alta.Desf = DesdeFecha;
                    _alta.Hasf = HastaFecha;
                    _alta.Valor = _este.Valor;
                    if (_este.EfectoNomina == "S")
                    {
                        _alta.Valor = (_alta.Valor * 100 / 60) / 100;
                    }

                    _accn.CrearTrabajadoresNominas(_mn, _alta.Trab_id, _alta.Inci_id, _alta.Descr, _alta.Valor, DesdeF, HastaF,"","");
                }

                //////////////////////////////////////////////////////////////////////////////////////////
                // Descuento en nomina segun Pijama //////////////////////////////////////////////////////
                //////////////////////////////////////////////////////////////////////////////////////////
                Incidencias _inci54id = _lasinci.Find(x => x.Codigo == "54"); // 54-DTO. en NOMINA
                decimal _conv = 0; decimal _ainsertarenrdo = 0;
                foreach (MatriciPijama _pij in _listapijama)
                {
                    TrabajadoresRdoNomina _alta = new TrabajadoresRdoNomina();
                    _alta.Trab_id = _pij.TrabId;
                    _alta.Inci_id = _inci54id.Identificador;
                    _alta.Descr = _inci54id.NombreIncidencia;
                    _alta.Desf = DesdeFecha;
                    _alta.Hasf = HastaFecha;
                    _alta.Valor = Convert.ToDecimal(_pij.Cabe15) * -1;
                    _ainsertarenrdo = _alta.Valor;
                    _conv = _mn.Convertir_MinutosDecAFormatoInt(_alta.Valor);
                    _alta.Valor = (_conv * 100 / 60) / 100;

                    _accn.CrearTrabajadoresNominas(_mn, _alta.Trab_id, _alta.Inci_id, _alta.Descr, _alta.Valor, DesdeF, HastaF,"","");

                    // Buscar primera fecha de p_hcolin con datos del periodo
                    // y añadir la 54
                    //MatriciNominaTmp _prifecha = _datos.FirstOrDefault(x => x.TrabId == _alta.Trab_id);
                    List<MatriciNominaTmp> _prifecha = _datos.FindAll(x => x.TrabId == _alta.Trab_id).OrderBy(x => x.Fecha).ToList();
                    if (_prifecha != null)
                    {
                        TrabajadoresCP _estet = _lostrab.Find(x => x.Trab_id == _alta.Trab_id);
                        if (_estet != null)
                        {
                            new HcoLin().AsignarIncidenciaHistorico(_mn,
                                                                    _estet.Empresa,
                                                                    _estet.Codigo,
                                                                    _estet.Codigo,
                                                                    " ", "ZZZZZZZZ", // D-H Seccion
                                                                    1, 999999, // D-H Calendario
                                                                    _inci54id.Identificador, // Incidencia 54
                                                                    -1, // Incidencia 2 (ninguna)
                                                                    _prifecha[0].Fecha.ToShortDateString(),
                                                                    _ainsertarenrdo,false,true);
                        }
                    }
                }
                _rdo = 1; // Para mesaje de proceso ok
            }
            catch
            {
                _rdo = 0; // Para mensaje de proeso erroneo
            }

            return _rdo;
        }

        public MatriciPasoNomina()
        {

        }
    }
}