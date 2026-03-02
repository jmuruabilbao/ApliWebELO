using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
namespace NominaWeb
{
    public class MatriciListadoIT
    {
        public class RdoMatriciAnual
        {
            public Incidencias Incidencia { get; set; }
            public string MOD { get; set; }
            public string MOI { get; set; }
        }
        public class RdoMatriciListadoIT
        {
            public string CodEmpresa { get; set; }
            public string NumeroSocio { get; set; }
            public string NombreSocio { get; set; }
            public DateTime FechaBaja { get; set; }
            public string FechaBajaStr { get; set; }
            public string CodEnfermedad { get; set; }
            public string CodBaja { get; set; }
            public string CodMedico { get; set; }
            public DateTime FechaAlta { get; set; }
            public string FechaAltaStr { get; set; }
            public string CodAlta { get; set; }
            public decimal Horas80 { get; set; }
            public decimal Horas90 { get; set; }
            public decimal Horas40 { get; set; }
            public string Horas80Str { get; set; }
            public string Horas90Str { get; set; }
            public string Horas40Str { get; set; }

        }

        public List<RdoMatriciListadoIT> GenerarITMatrici(ManagerNomina _mn,
                                                          string Empresa,
                                                          string DesdeT, string HastaT,
                                                          string DesdeF, string HastaF)
        {
            string _litwhereempresa = "";
            List<RdoMatriciListadoIT> _rdo = new List<RdoMatriciListadoIT>();

            DateTime _desdefechaHco = new DateTime(); _desdefechaHco = DateTime.MinValue;
            DateTime _hastafechaHco = new DateTime(); _hastafechaHco = DateTime.MinValue;

            // (id=7) 22-ACC. 80%    
            // (id=6) 20 -I.L.T. 80%  
            // (id=9) 28-ACC. 90%
            // (id=8) 25-I.L.T. 90%  
            // (id=5) 19-ILT 40% (3 dias 2º baja)
            // (id=20) 40-MATERNIDAD
            string[] _inciAListar = new string[] { "7", "6", "9", "8", "5", "20" };

            decimal ac_70 = 0; decimal ac_80 = 0; decimal ac_90 = 0; decimal ac_40 = 0;

            DateTime _desdefechadiario = DateTime.MinValue;
            DateTime _hastafechadiario = DateTime.MinValue;
            _desdefechadiario = Convert.ToDateTime(DesdeF);
            _hastafechadiario = Convert.ToDateTime(HastaF);

            if (Empresa != "-1")
            {
                _litwhereempresa = " and c_empresas.empresa = '" + Empresa + "' ";
            }

            // Para acceso a p_trabajadoresIT
            string _litwhere = " and " +
                               " ( " +
                               "  falt is null and " +
                               "  fbaj <= '" + HastaF + "' " +
                               "      or fbaj between '" + DesdeF + "' and '" + HastaF + "' " +
                               "      or falt between '" + DesdeF + "' and '" + HastaF + "' " +
                               "      or (fbaj <= '" + DesdeF + "' and falt >= '" + HastaF + "') " +
                               "      or coal > 3 " +
                               " ) " +
                               " and c_trabajadores.codigo >= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + DesdeT + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                               " and c_trabajadores.codigo <= RIGHT('" + _mn.login_datos.DIGITOS_TRABAJADOR + "' + CAST(" + HastaT + " AS varchar), " + _mn.login_datos.DIGITOS_TRABAJADOR.Length + ") " +
                               _litwhereempresa;
            ;
            List<TrabajadoresIT> _datosIT = new TrabajadoresIT().ListaTrabajadoresIT(_mn, _litwhere, null, null);
            List<EmpresasCP> _listaEmpresasCP = new EmpresasCP().ListaEmpresas(_mn);
            List<TrabajadoresCP> _listaTrabajadoresCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
            List<Incidencias> _listaIncidencias = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            List<IncidenciaMesValor> _datosITenHco = new List<IncidenciaMesValor>();

            // Leer datos del Hco.
            _datosITenHco = new HcoLin().Get_IncidenciasAnualesMesAMesUnTrabajador(_mn,
                                         -1,      // Empresa
                                         "", "",  // Desde Hasta Empleado
                                         "N",     // TipoMes
                                         Convert.ToDateTime(DesdeF).Year,
                                         Convert.ToDateTime(DesdeF).Month,
                                         Convert.ToDateTime(HastaF).Month,
                                         DesdeF,
                                         HastaF,
                                         "A",     // Seccion actual
                                         true,    // Solo activos
                                         false,   // Solo bajas
                                         false,   // Usar fecha validez
                                         null,    // Solo estas incidencias
                                         null,    // Solo estos trabas
                                         _inciAListar,  // Solo estas incis
                                         " and p_trabajadores.trat in (0,9) ", // Con estos tratamientos
										 "");     // Litwhere

            // Por cada trabajador de los datos leidos de IT
            foreach (TrabajadoresIT _estaIT in _datosIT.OrderBy(x => x.CodigoTrabajador).ThenBy(x => x.Baja).ThenBy(x => x.Alta).ToList())
            {
                if (_estaIT.Coba == 40 || _estaIT.Enfc_id == 40)
                {

                }

                // Tratamiento 0 no incluir
                TrabajadoresCP _encp = _listaTrabajadoresCP.Find(x => x.Trab_id == _estaIT.Trabajador);
                if (_encp == null) { continue; }
                //if (_encp.Trat != 0) { continue; }

                // Calcular fechas desde y hasta para acceder a p_hcolin
                _hastafechaHco = _hastafechadiario;
                _desdefechaHco = _desdefechadiario;
                if (_estaIT.Alta >= _desdefechaHco && _estaIT.Alta <= _hastafechaHco)
                {
                    _hastafechaHco = _estaIT.Alta;
                }
                if (_estaIT.Baja >= _desdefechaHco && _estaIT.Baja <= _hastafechaHco)
                {
                    _desdefechaHco = _estaIT.Baja;
                }

                // Acceso a p_hcocab
                ac_70 = 0; ac_80 = 0; ac_90 = 0; ac_40 = 0;
                List<IncidenciaMesValor> _loshcotrab =
                          _datosITenHco.FindAll(x => x.TrabajadorId == _estaIT.Trabajador &&
                                                     x.Fech >= _desdefechaHco &&
                                                     x.Fech <= _hastafechaHco &&
                                                     (x.Inci_Id == 27 || x.Inci_Id == 24 ||
                                                      x.Inci_Id == 22 || x.Inci_Id == 20 ||
                                                      x.Inci_Id == 28 || x.Inci_Id == 25 ||
                                                      x.Inci_Id == 19));
                foreach (IncidenciaMesValor _enhco in _loshcotrab)
                {
                    // 24 y 27 no existen como codigos de incidencia
                    if (_enhco.Inci_Id == 27 ||
                        _enhco.Inci_Id == 24)
                    {
                        ac_70 = ac_70 + _enhco.ValorMinutos;
                    }
                    if (_enhco.Inci_Id == 22 ||
                        _enhco.Inci_Id == 20)
                    {
                        ac_80 = ac_80 + _enhco.ValorMinutos;
                    }
                    if (_enhco.Inci_Id == 28 ||
                        _enhco.Inci_Id == 25)
                    {
                        ac_90 = ac_90 + _enhco.ValorMinutos;
                    }
                    if (_enhco.Inci_Id == 19)
                    {
                        ac_40 = ac_40 + _enhco.ValorMinutos;
                    }
                }

                RdoMatriciListadoIT _uno = new RdoMatriciListadoIT();
                _uno.NumeroSocio = this.ConvertirCodigo_a_NumeroLA(_encp.CodigoEmpresaYTrabajador);
                _uno.NombreSocio = _encp.ApellidosyNombre;
                _uno.CodEmpresa = _encp.CodigoEmpresa;
                _uno.FechaBaja = _estaIT.Baja;
                _uno.FechaBajaStr = _estaIT.BajaStr;
                _uno.CodEnfermedad = _estaIT.Coen;
                _uno.CodBaja = string.Format("{0:00}", Convert.ToDecimal(_estaIT.Coba.ToString()));
                _uno.CodMedico = string.Format("{0:00000}", Convert.ToDecimal(_estaIT.Come.ToString()));
                _uno.FechaAlta = _estaIT.Alta;
                _uno.FechaAltaStr = _estaIT.AltaStr;
                _uno.CodAlta = string.Format("{0:0}", Convert.ToDecimal(_estaIT.Coal.ToString()));
                _uno.Horas80Str = ""; _uno.Horas90Str = ""; _uno.Horas40Str = "";
                _uno.Horas80 = ac_80 / 60;
                _uno.Horas90 = ac_90 / 60;
                _uno.Horas40 = ac_40 / 60;
                if (_uno.Horas80 != 0) { _uno.Horas80Str = _uno.Horas80.ToString("#.##"); }
                if (_uno.Horas90 != 0) { _uno.Horas90Str = _uno.Horas90.ToString("#.##"); }
                if (_uno.Horas40 != 0) { _uno.Horas40Str = _uno.Horas40.ToString("#.##"); }
                _rdo.Add(_uno);
            }
            return _rdo.OrderBy(x => x.CodEmpresa).ThenBy(x => x.NumeroSocio).ToList();
        }

        public string ConvertirCodigo_a_NumeroLA(string Codigo)
        {
            string _rdo = "";
            string trab1 = ""; int trab2 = 0; decimal trab3 = 0; int d0 = 0; int b4 = 0;
            string _ultimos3 = ""; int k = 0; decimal kdecimal = 0;

            trab1 = " "; trab2 = 0; trab3 = 0; d0 = 0; b4 = 0;
            // Ultimas 3 posiciones del cosigo de trabajador
            _ultimos3 = Codigo.Substring(Codigo.Length - 3);
            k = 3;
            // Los 3 ultimos caracteres (3,2,1)
            for (k = 3; k >= 1; k--)
            {
                kdecimal = k;
                trab1 = string.Format("{0:00000000.0}", Convert.ToDecimal((kdecimal / 2).ToString()));
                //trab3 = Convert.ToDecimal("0." + trab1.Substring(9,1)); // Ultima Posicion

                // Tratar caracter a caracter
                b4 = Convert.ToInt32(_ultimos3.Substring(k - 1, 1));
                if (trab1.Substring(9) == "0")
                {
                    b4 = b4 * 1;
                }
                if (trab1.Substring(9) != "0")
                {
                    b4 = b4 * 2;
                }

                kdecimal = b4;
                trab1 = string.Format("{0:00000000.0}", Convert.ToDecimal((kdecimal / 10).ToString()));
                trab2 = Convert.ToInt32(trab1.Substring(0, 8)); // 8 primeras posiciones

                trab3 = Convert.ToDecimal("0," + trab1.Substring(9)); // Ultima de las 10 posiciones
                if (b4 >= 10)
                {
                    d0 = Convert.ToInt32(d0 + trab2 + (trab3 * 10));
                }
                if (b4 < 10)
                {
                    d0 = d0 + b4;
                }
            }

            kdecimal = d0;
            trab1 = string.Format("{0:00000000.0}", Convert.ToDecimal((kdecimal / 10).ToString()));
            trab3 = Convert.ToDecimal("0," + trab1.Substring(9)); // Ultima de las 10 posiciones

            if (d0 >= 10)
            {
                d0 = Convert.ToInt32(trab3 * 10);
            }
            if (d0 == 0)
            {
                d0 = 10;
            }

            b4 = 10 - d0;

            // Posiciones de la 7 a la 10 + el calculado
            _rdo = Codigo.Substring(6, 4) + Convert.ToString(b4);

            return _rdo;
        }


        public MatriciListadoIT()
        {

        }
    }

}
