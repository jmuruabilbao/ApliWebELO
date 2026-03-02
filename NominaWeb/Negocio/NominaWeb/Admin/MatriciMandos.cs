using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
namespace NominaWeb
{
    public class MatriciMandos
    {
        #region Lista Mandos
        public class Mandos
        {
            public string Traba { get; set; }
            public string NombreTrabajador { get; set; }
            public string Secc { get; set; }
            public string NombreSeccion { get; set; }
            public string TrabaLargo { get; set; }
            public int Numli { get; set; }
            public string Titul { get; set; }
            public string Emple { get; set; }
            public string Fecha { get; set; }
            public string Dias1 { get; set; }
            public string Dias2 { get; set; }
            public string Compensa { get; set; }
            public string Minif { get; set; }
            public string Secci { get; set; }
            public string Calen { get; set; }
            public string Piep1 { get; set; }
            public string Piep2 { get; set; }
            public string Piep3 { get; set; }
            public string Tipol { get; set; }
            public string Cabe00 { get; set; }
            public string Cabe01 { get; set; }
            public string Cabe02 { get; set; }
            public string Cabe03 { get; set; }
            public string Cabe04 { get; set; }
            public string Cabe05 { get; set; }
            public string Cabe06 { get; set; }
            public string Cabe07 { get; set; }
            public string Cabe08 { get; set; }
            public string Cabe09 { get; set; }
            public string Cabe10 { get; set; }
            public string Cabe11 { get; set; }
            public string Cabe12 { get; set; }
            public string Cabe13 { get; set; }
            public string Cabe14 { get; set; }
            public string Cabe15 { get; set; }
            public string Cabe16 { get; set; }
            public string Cabe17 { get; set; }
            public string Cabe18 { get; set; }
            public string Cabe19 { get; set; }
            public string Cabe20 { get; set; }
            public string Ccabe00 { get; set; }
            public string Ccabe01 { get; set; }
            public string Ccabe02 { get; set; }
            public string Ccabe03 { get; set; }
            public string Ccabe04 { get; set; }
            public string Ccabe05 { get; set; }
            public string Ccabe06 { get; set; }
            public string Ccabe07 { get; set; }
            public string Ccabe08 { get; set; }
            public string Ccabe09 { get; set; }
            public string Ccabe10 { get; set; }
            public string Ccabe11 { get; set; }
            public string Ccabe12 { get; set; }
            public string Ccabe13 { get; set; }
            public string Ccabe14 { get; set; }
            public string Ccabe15 { get; set; }
            public string Ccabe16 { get; set; }
            public string Ccabe17 { get; set; }
            public string Ccabe18 { get; set; }
            public string Ccabe19 { get; set; }
            public string Ccabe20 { get; set; }
        }
        #endregion

        #region generacion gestion.txt
        public List<Mandos> GenerarMandos(ManagerNomina _mn,
                                          int NumeroListado,
                                          int ResponsableId,
                                          string DesdeF, string HastaF)
        {
            List<Mandos> ListaMandosNuevo = new List<Mandos>();
            ParametrosCP _parcp = new ParametrosCP().Get_ParametrosCP(_mn);
            if (string.IsNullOrEmpty(_parcp.Cano))
            {
                return null;
            }

            try
            {
                NumeroListado = 9;

                DefinicionListadosCab ElListadoCab = new DefinicionListadosCab().ListaDefinicionListadosCab(_mn, " p_definicionlistadoscab.id = '" + NumeroListado + "' ")[0];
                List<DefinicionListadosLin> ElListadoLin = new DefinicionListadosLin().ListaDefinicionListadosLin(_mn, " p_definicionlistadoslin.codi_id = '" + ElListadoCab.Id + "' ");
                List<EmpresasCP> ListaEmpresasCP = new EmpresasCP().ListaEmpresas(_mn);
                List<TrabajadoresCP> ListaTrabajadoresCP = new TrabajadoresCP().Get_ListaTrabajadores(_mn, "");
                List<Grupos> MaestroGrupos = new Grupos().ListaMaestroGrupos(_mn, "N");
                List<Incidencias> MaestroIncidencias = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);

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
                Pant_ano = Convert.ToInt32(2018);
                Pant_desdemes = Convert.ToInt32(1);
                Pant_hastames = Convert.ToInt32(12);
                Pant_desdefecha = DesdeF;
                Pant_hastafecha = HastaF;
                Pant_historicooactual = "A";
                Pant_soloactivos = false;
                Pant_solobajas = false;
                Pant_aplicarfechavalidez = false;
                Pant_Trabas = null; //Trabas;
                Pant_desdetra = "";
                Pant_hastatra = "";

                DateTime _desdefecha = DateTime.MinValue;
                DateTime _hastafecha = DateTime.MinValue;
                DateTime _desdefechadiario = DateTime.MinValue;
                DateTime _hastafechadiario = DateTime.MinValue;
                string _desgloseenlistado = "MT";
                DateTime _inianocompensatorias = new DateTime(Pant_ano, 1, 1);

                _desdefechadiario = Convert.ToDateTime(DesdeF);
                _hastafechadiario = Convert.ToDateTime(HastaF);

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
                                _form.Form.Substring(i - 1, 1) != "Y" &&
                                _form.Form.Substring(i - 1, 1) != "C")
                            {
                                continue;
                            }
                        }

                        if (_form.Form.Substring(i - 1, 1) == "I" ||
                            _form.Form.Substring(i - 1, 1) == "C")
                        {
                            _inc = Convert.ToInt32(_form.Form.Substring(i, 2));
                            IncidenciasAListar.Add(_inc);
                        }
                    }
                }

                List<TrabajadoresAdmin> _listatrab = new List<TrabajadoresAdmin>();

                // Obtener los trabajadores de un Mando
                List<TrabajadoresAdmin> _listaTrabAdmin = new List<TrabajadoresAdmin>();
                foreach (TrabDiv1Nombre _este in new TrabajadoresMandos().ListaTrabajadoresDeUnMandoOResponsable(
                                                                         _mn, "S", "N", "N", ResponsableId,"N"))
                {
                    TrabajadoresAdmin _esteTrabAdmin = new TrabajadoresAdmin();
                    _esteTrabAdmin.Id = _este.TrabId;
                    _esteTrabAdmin.Div1Id = _este.Div1Id;
                    _esteTrabAdmin.Empresa = _este.Empresa;
                    _esteTrabAdmin.CodEmpresa = _este.CodEmpresa;
                    _esteTrabAdmin.Codigo = _este.Codigo;
                    _esteTrabAdmin.Apellido1 = _este.Apellido1;
                    _esteTrabAdmin.Apellido2 = _este.Apellido2;
                    _esteTrabAdmin.Nombre = _este.Nombre;

                    _listaTrabAdmin.Add(_esteTrabAdmin);
                }
                _listatrab = _listaTrabAdmin;

                string _litwheretrabajadores = " and c_trabajadores.id in (";
                foreach (TrabajadoresAdmin _este in _listatrab)
                {
                    _litwheretrabajadores = _litwheretrabajadores + _este.Id + ",";
                }
                _litwheretrabajadores = _litwheretrabajadores + ") ";
                _litwheretrabajadores = _litwheretrabajadores.Replace(",)", ")");

                // Leer todo el fichero de viajes
                List<TrabajadoresMAutom> _losviajes = new TrabajadoresMAutom().ListaTrabajadoresMAutom(_mn,
                                                                               " and year(p_TrabajadoresMAutom.desf) = '" + Convert.ToDateTime(DesdeF).Year + "' " +
                                                                               _litwheretrabajadores, "S", -1);

                string _condicionleer = "";
                _condicionleer = " and p_hcocab.stat <> 'X' and p_hcolin.vali in ('S','A') " +
                                 " and p_hcocab.fech > '" + _desdefechadiario.AddDays(-1) + "' " +
                                 " and p_hcocab.fech < '" + _hastafechadiario.AddDays(1) + "' " +
                                 _litwheretrabajadores;

                List<IncidenciaMesValor> _losdatosano = new List<IncidenciaMesValor>();
                _losdatosano = _accesohl.GetPersonalizadoDatosDePartida(_mn,
                                 -1,                                // Desde-Hasta Empresa
                                 Pant_desdetra, Pant_hastatra,      // Desde-Hasta Trabajador
                                                                    //Pant_tipomes, Pant_ano, Pant_desdemes, Pant_hastames, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                                                                    //Pant_desdefecha, Pant_hastafecha,  // Desde-Hasta Fecha

                                 Pant_tipomes, _hastafechadiario.Year, 1, 12, // Tipo Mes DrpTiposMes.SelectedValue; Año Convert.ToInt32(DrpAnosArriba.SelectedValue); desde mes Convert.ToInt32(DrpDesdeMes.SelectedValue),; hasta mes Convert.ToInt32(DrpHastaMes.SelectedValue),
                                 _desdefechadiario.ToString(), _hastafechadiario.ToString(),  // Desde-Hasta Fecha
                                 Pant_historicooactual,             // Secciones Históricas ó Actuales
                                 Pant_soloactivos,                  // Sólo activos
                                 Pant_solobajas,                    // Sólo bajas
                                 false,                             // Formato Plantilla (sólo ZFPamplona a true)
                                 Pant_aplicarfechavalidez,          // Aplicar fecha de válidez en listados
                                 Pant_Trabas,                       // Trabajadores
                                 IncidenciasAListar,                // La select leera sólo las incidencias de esta lista (als que intervienen en el listado elejido)  
                                 null,                              // TR=> el siguiente campo es un código de trabajador; S1-S2-S3-S4=> el siguiente campo es un código de grupo 1-2-3-4
                                 "PORMESES",                        // Vacío ó un código de Seccón ó un código de Trabajador 
                                 ElListadoLin.Where(x => x.Form.Contains("Y")).Count(),
                                 ListaTrabajadoresCP,
                                 MaestroIncidencias,
                                 _condicionleer,
                                 "N");
                if (_losdatosano.Count == 0)
                {
                    return null;
                }

                // Para la proxima funcion GetPersonalizadosMontarResumen, decir que no va por meses
                (from cadadato in _losdatosano select cadadato).ToList().ForEach((cadadato) =>
                {
                    cadadato.Mes = 99;
                });

                // Una vez leidos todos los datos, ahora cada Trabajador del Responsable
                List<TrabajadoresAdmin> _todosestos = _listatrab.GroupBy(x => new { x.Div1Id, x.Codigo }).Select(group => group.First()).ToList();
                foreach (var _estetrabid in _todosestos)
                {
                    if (_estetrabid.Codigo == "0313")
                    {

                    }
                    List<PersonalizadosRdo> _losrdosdespuesdeaplicarformulasdiario = new List<PersonalizadosRdo>();
                    List<IncidenciaMesValor> _soloestetrab = _losdatosano.FindAll(x => x.TrabajadorId == _estetrabid.Id);

                    // 'Fabricar' las columnas del listado (acumula suma de incidencias por columnas)
                    // segun los datos leidos
                    List<IncidenciaMesValor> _soloestetrabdiario = _soloestetrab.FindAll(x => x.TrabajadorId == _estetrabid.Id);
                    List<PersonalizadosRdo> _este = _accesohl.GetPersonalizadosMontarResumen(_mn,
                                                                                 _soloestetrabdiario,
                                                                                 null,
                                                                                 ElListadoCab,
                                                                                 ElListadoLin,
                                                                                 IncidenciasAListar,
                                                                                 "N", // Sí agrupar por meses
                                                                                 _desgloseenlistado, // Agrupar datos por trab o secc/mes
                                                                                 null, // No busca ninguna seccion ni trabajador// Aunque no haya dato, se crea la línea vacía
                                                                                 _desdefechadiario,
                                                                                 _hastafechadiario, -1,
                                                                                 ListaTrabajadoresCP,
                                                                                 _losviajes, false);

                    Grupos _gr = MaestroGrupos.Find(x => x.Identificador == _estetrabid.Div1Id);
                    if (_este.Count > 0)
                    {
                        _este[0].Trab_Id = _estetrabid.Id;
                        _este[0].CodTrab = _estetrabid.Codigo;
                        _este[0].CodigoTrab = _estetrabid.CodEmpresa + _estetrabid.Codigo;
                        _este[0].NombreTrab = _estetrabid.Apellido1 + " " + _estetrabid.Apellido2 + ", " + _estetrabid.Nombre;
                        _este[0].SeccionRuptura = "";
                        _este[0].NombreSeccionRuptura = "";
                        if (_gr != null)
                        {
                            _este[0].SeccionRuptura = _gr.Codigo;
                            _este[0].NombreSeccionRuptura = _gr.Nombre;
                        }

                        _este[0].NombMesCorto = "";
                        _este[0].NomDiv4 = "";
                        _este[0].TipoLinea = "S";
                        _este[0].Consecutivo = -1;
                        _este[0].Mes = -1;
                        _este[0].UnidadNegocioId = "-1";
                        _este[0].CalendarioId = "-1";
                        _este[0].SFlexDiaAnterior = -1;

                        TrabajadoresCP _tr = ListaTrabajadoresCP.Find(x => x.Trab_id == _este[0].Trab_Id);
                        if (_tr != null)
                        {
                            _este[0].Valor01 = _tr.Aci1;
                            _este[0].Valor02 = _mn.Convertir_MinutosDecAFormatoInt(_tr.Aci3);
                        }

                        _losrdosdespuesdeaplicarformulasdiario.Add(_este[0]);
                    }
                    else
                    {

                        PersonalizadosRdo _alta = new PersonalizadosRdo();
                        _alta.Trab_Id = _estetrabid.Id;
                        _alta.CodTrab = _estetrabid.Codigo;
                        _alta.Fecha = DateTime.MinValue;
                        _alta.CodigoTrab = _estetrabid.CodEmpresa + _estetrabid.Codigo;
                        _alta.NombreTrab = _estetrabid.Apellido1 + " " + _estetrabid.Apellido2 + ", " + _estetrabid.Nombre;
                        _alta.SeccionRuptura = "";
                        _alta.NombreSeccionRuptura = "";
                        if (_gr != null)
                        {
                            _alta.SeccionRuptura = _gr.Codigo;
                            _alta.NombreSeccionRuptura = _gr.Nombre;
                        }

                        TrabajadoresCP _tr = ListaTrabajadoresCP.Find(x => x.Trab_id == _alta.Trab_Id);
                        if (_tr != null)
                        {
                            _alta.Valor01 = _tr.Aci1;
                            _alta.Valor02 = _mn.Convertir_MinutosDecAFormatoInt(_tr.Aci3);
                        }

                        _alta.Valor03 = 0; _alta.Valor04 = 0;
                        _alta.Valor05 = 0; _alta.Valor06 = 0; _alta.Valor07 = 0; _alta.Valor08 = 0;
                        _alta.Valor09 = 0; _alta.Valor10 = 0; _alta.Valor11 = 0; _alta.Valor12 = 0;
                        _alta.Valor13 = 0; _alta.Valor14 = 0; _alta.Valor15 = 0; _alta.Valor16 = 0;
                        _alta.Valor17 = 0; _alta.Valor18 = 0; _alta.Valor19 = 0; _alta.Valor20 = 0;
                        _alta.Valor21 = 0; _alta.Valor22 = 0; _alta.Valor23 = 0; _alta.Valor24 = 0;
                        _alta.Valor25 = 0; _alta.Valor26 = 0; _alta.Valor27 = 0; _alta.Valor28 = 0;
                        _alta.Valor29 = 0; _alta.Valor30 = 0;
                        _losrdosdespuesdeaplicarformulasdiario.Add(_alta);
                    }

                    //// Columnas 5,6,7,8 tratamiento especial
                    //foreach (PersonalizadosRdo _aa in _losrdosdespuesdeaplicarformulasdiario)
                    //{
                    //    _aa.Valor05 = TratEspecial(_mn, 5, _soloestetrab, _losviajes);
                    //    _aa.Valor06 = TratEspecial(_mn, 6, _soloestetrab, _losviajes);
                    //    _aa.Valor07 = TratEspecial(_mn, 7, _soloestetrab, _losviajes);
                    //    _aa.Valor08 = TratEspecial(_mn, 8, _soloestetrab, _losviajes);
                    //}

                    // Juntar las fechas sueltas en un solo elemento
                    foreach (PersonalizadosRdo _aa in _losrdosdespuesdeaplicarformulasdiario)
                    {
                        PersonalizadosRdo _acreomod = _losrdosdespuesdeaplicarformulasdiasTODOS.Find(x => x.Trab_Id == _aa.Trab_Id);
                        if (_acreomod == null)
                        {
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
                            _acreomod.Valor14 = _acreomod.Valor14 + _aa.Valor14;
                            _acreomod.Valor15 = _acreomod.Valor15 + _aa.Valor15;
                            _acreomod.Valor16 = _acreomod.Valor16 + _aa.Valor16;
                        }
                    } // Fin de un trabajador
                } // Fin de todos los trabajadores del responsable

                // Crear lista final ///////////////////////////////////////////////////////
                int _consecutivo = 1;

                // Cabecera de página
                Mandos MiFila = new Mandos();
                TrabajadoresCP _respon = ListaTrabajadoresCP.Find(x => x.Id == ResponsableId);
                // Por cada seccion
                List<PersonalizadosRdo> _cadaseccion = _losrdosdespuesdeaplicarformulasdiasTODOS.GroupBy(x => new { x.SeccionRuptura }).Select(group => group.First()).OrderBy(x => x.SeccionRuptura).ToList();
                foreach (var _estaseccion in _cadaseccion)
                {
                    MiFila = new Mandos();
                    MiFila.Fecha = "Fecha: " + DateTime.Today.ToShortDateString();
                    MiFila.Titul = "Listado Mandos. " +
                                   _respon.CodigoEmpresaYTrabajador + " "+
                                   _respon.ApellidosyNombre +" "+
                                   "Fechas : " + DesdeF + " - " + HastaF;
                    MiFila.Tipol = "C";
                    MiFila.Numli = _consecutivo;
                    MiFila.Cabe00 = "***** " + _estaseccion.SeccionRuptura + " " + _estaseccion.NombreSeccionRuptura;

                    MiFila.Traba = ""; MiFila.Dias1 = " "; MiFila.Dias2 = " ";
                    MiFila.Compensa = ""; MiFila.Minif = ""; MiFila.Secci = "";
                    MiFila.Secc = ""; MiFila.Calen = ""; MiFila.Emple = "";
                    MiFila.NombreSeccion = " "; MiFila.NombreTrabajador = " ";
                    MiFila.Piep1 = " "; MiFila.Piep2 = " ";
                    MiFila.Cabe01 = " "; MiFila.Cabe02 = " "; MiFila.Cabe03 = " "; MiFila.Cabe04 = " "; MiFila.Cabe05 = " ";
                    MiFila.Cabe06 = " "; MiFila.Cabe07 = " "; MiFila.Cabe08 = " "; MiFila.Cabe09 = " "; MiFila.Cabe10 = " "; MiFila.Cabe11 = " ";
                    MiFila.Cabe12 = " "; MiFila.Cabe13 = " "; MiFila.Cabe14 = " "; MiFila.Cabe15 = " "; MiFila.Cabe16 = " ";
                    MiFila.Cabe17 = " "; MiFila.Cabe18 = " "; MiFila.Cabe19 = " "; MiFila.Cabe20 = " ";
                    MiFila.Cabe01 = "Tot.Vac.";
                    MiFila.Cabe02 = "Tot.Opc.";
                    MiFila.Cabe03 = "Vac.Disf.";
                    MiFila.Cabe04 = "Opc.Disf.";
                    MiFila.Cabe05 = "Ext.Inter";
                    MiFila.Cabe06 = "Ext.Exter";
                    MiFila.Cabe07 = "Disf.Inter";
                    MiFila.Cabe08 = "Disf.Exter";
                    MiFila.Cabe09 = "Pdt.Disfr.";
                    MiFila.Cabe10 = "Pulmon -";
                    MiFila.Cabe11 = "Pulmon +";
                    MiFila.Cabe12 = "Pulmon O-";
                    MiFila.Cabe13 = "Pulmon O+";
                    MiFila.Cabe14 = "Saldo";
                    MiFila.Cabe15 = "Horas Pd.";
                    MiFila.Cabe16 = "Compens.";
                    MiFila.Cabe17 = " "; MiFila.Ccabe18 = " "; MiFila.Ccabe19 = " "; MiFila.Ccabe20 = " ";
                    _consecutivo += 1;
                    ListaMandosNuevo.Add(MiFila);

                    // Inicializa acumulados por seccion
                    PersonalizadosRdo _acumporsecc = new PersonalizadosRdo();
                    _acumporsecc.Valor01 = 0; _acumporsecc.Valor02 = 0; _acumporsecc.Valor03 = 0; _acumporsecc.Valor04 = 0; _acumporsecc.Valor05 = 0;
                    _acumporsecc.Valor06 = 0; _acumporsecc.Valor07 = 0; _acumporsecc.Valor08 = 0; _acumporsecc.Valor09 = 0; _acumporsecc.Valor10 = 0;
                    _acumporsecc.Valor11 = 0; _acumporsecc.Valor12 = 0; _acumporsecc.Valor13 = 0; _acumporsecc.Valor14 = 0; _acumporsecc.Valor15 = 0;
                    _acumporsecc.Valor16 = 0; _acumporsecc.Valor17 = 0; _acumporsecc.Valor18 = 0; _acumporsecc.Valor19 = 0; _acumporsecc.Valor20 = 0;
                    _acumporsecc.Valor21 = 0; _acumporsecc.Valor22 = 0; _acumporsecc.Valor23 = 0; _acumporsecc.Valor24 = 0; _acumporsecc.Valor25 = 0;
                    _acumporsecc.Valor26 = 0; _acumporsecc.Valor27 = 0; _acumporsecc.Valor28 = 0; _acumporsecc.Valor29 = 0; _acumporsecc.Valor30 = 0;

                    // Los trabajadores de esa seccion
                    foreach (PersonalizadosRdo _aa in _losrdosdespuesdeaplicarformulasdiasTODOS.FindAll(x => x.SeccionRuptura == _estaseccion.SeccionRuptura).OrderBy(x => x.CodTrab).ToList())
                    {
                        MiFila = new Mandos();
                        MiFila.Traba = _aa.Trab_Id.ToString();
                        MiFila.Numli = _consecutivo;
                        MiFila.Tipol = "MA";
                        MiFila.Fecha = "Fecha: " + DateTime.Today.ToShortDateString();
                        MiFila.Titul = "Listado Mandos.  Fechas : " + DesdeF + " - " + HastaF;
                        MiFila.Secc = "";
                        MiFila.Secci = " ";
                        MiFila.Calen = " ";
                        MiFila.Dias1 = " ";
                        MiFila.Dias2 = " ";
                        MiFila.Compensa = " ";
                        MiFila.Emple = " ";
                        MiFila.Minif = " ";
                        MiFila.Piep1 = " ";
                        MiFila.Piep2 = " ";
                        MiFila.Ccabe01 = "Tot.Vac.";
                        MiFila.Ccabe02 = "Tot.Opc.";
                        MiFila.Ccabe03 = "Vac.Disf.";
                        MiFila.Ccabe04 = "Opc.Disf.";
                        MiFila.Ccabe05 = "Ext.Inter";
                        MiFila.Ccabe06 = "Ext.Exter";
                        MiFila.Ccabe07 = "Disf.Inter";
                        MiFila.Ccabe08 = "Disf.Exter";
                        MiFila.Ccabe09 = "Pdt.Disfr.";
                        MiFila.Ccabe10 = "Pulmon -";
                        MiFila.Ccabe11 = "Pulmon +";
                        MiFila.Ccabe12 = "Pulmon O-";
                        MiFila.Ccabe13 = "Pulmon O+";
                        MiFila.Ccabe14 = "Saldo";
                        MiFila.Ccabe15 = "Horas Pd.";
                        MiFila.Ccabe16 = "Compens.";
                        MiFila.Ccabe17 = " "; MiFila.Ccabe18 = " "; MiFila.Ccabe19 = " "; MiFila.Ccabe20 = " ";

                        if (String.IsNullOrEmpty(_aa.NombreSeccionRuptura)) { MiFila.NombreSeccion = " "; } else { MiFila.NombreSeccion = _aa.NombreSeccionRuptura; }
                        if (String.IsNullOrEmpty(_aa.NombreTrab)) { MiFila.NombreTrabajador = " "; } else { MiFila.NombreTrabajador = _aa.NombreTrab; }
                        if (String.IsNullOrEmpty(_aa.Empresa + _aa.CodTrab)) { MiFila.TrabaLargo = " "; } else { MiFila.TrabaLargo = _aa.Empresa + _aa.CodTrab; }

                        if (_aa.CodTrab == "0508")
                        {

                        }


                        _acumporsecc.Valor01 = _acumporsecc.Valor01 + _aa.Valor01; _acumporsecc.Valor02 = _acumporsecc.Valor02 + _aa.Valor02; _acumporsecc.Valor03 = _acumporsecc.Valor03 + _aa.Valor03; _acumporsecc.Valor04 = _acumporsecc.Valor04 + _aa.Valor04; _acumporsecc.Valor05 = _acumporsecc.Valor05 + _aa.Valor05;
                        _acumporsecc.Valor06 = _acumporsecc.Valor06 + _aa.Valor06; _acumporsecc.Valor07 = _acumporsecc.Valor07 + _aa.Valor07; _acumporsecc.Valor08 = _acumporsecc.Valor08 + _aa.Valor08; _acumporsecc.Valor09 = _acumporsecc.Valor09 + _aa.Valor09; _acumporsecc.Valor10 = _acumporsecc.Valor10 + _aa.Valor10;
                        _acumporsecc.Valor11 = _acumporsecc.Valor11 + _aa.Valor11; _acumporsecc.Valor12 = _acumporsecc.Valor12 + _aa.Valor12; _acumporsecc.Valor13 = _acumporsecc.Valor13 + _aa.Valor13; _acumporsecc.Valor14 = _acumporsecc.Valor14 + _aa.Valor14; _acumporsecc.Valor15 = _acumporsecc.Valor15 + _aa.Valor15;
                        _acumporsecc.Valor16 = _acumporsecc.Valor16 + _aa.Valor16; _acumporsecc.Valor17 = _acumporsecc.Valor17 + _aa.Valor17; _acumporsecc.Valor18 = _acumporsecc.Valor18 + _aa.Valor18; _acumporsecc.Valor19 = _acumporsecc.Valor19 + _aa.Valor19; _acumporsecc.Valor20 = _acumporsecc.Valor20 + _aa.Valor20;
                        _acumporsecc.Valor21 = _acumporsecc.Valor21 + _aa.Valor21; _acumporsecc.Valor22 = _acumporsecc.Valor22 + _aa.Valor22; _acumporsecc.Valor23 = _acumporsecc.Valor23 + _aa.Valor23; _acumporsecc.Valor24 = _acumporsecc.Valor24 + _aa.Valor24; _acumporsecc.Valor25 = _acumporsecc.Valor25 + _aa.Valor25;
                        _acumporsecc.Valor26 = _acumporsecc.Valor26 + _aa.Valor26; _acumporsecc.Valor27 = _acumporsecc.Valor27 + _aa.Valor27; _acumporsecc.Valor28 = _acumporsecc.Valor28 + _aa.Valor28; _acumporsecc.Valor29 = _acumporsecc.Valor29 + _aa.Valor29; _acumporsecc.Valor30 = _acumporsecc.Valor30 + _aa.Valor30;

                        if (ElListadoLin[0].Sede == "H") { _aa.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor01); }
                        if (ElListadoLin[1].Sede == "H") { _aa.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor02); }
                        if (ElListadoLin[2].Sede == "H") { _aa.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor03); }
                        if (ElListadoLin[3].Sede == "H") { _aa.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor04); }
                        if (ElListadoLin[4].Sede == "H") { _aa.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor05); }
                        if (ElListadoLin[5].Sede == "H") { _aa.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor06); }
                        if (ElListadoLin[6].Sede == "H") { _aa.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor07); }
                        if (ElListadoLin[7].Sede == "H") { _aa.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor08); }
                        if (ElListadoLin[8].Sede == "H") { _aa.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor09); }
                        if (ElListadoLin[9].Sede == "H") { _aa.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor10); }
                        if (ElListadoLin[10].Sede == "H") { _aa.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor11); }
                        if (ElListadoLin[11].Sede == "H") { _aa.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor12); }
                        if (ElListadoLin[12].Sede == "H") { _aa.Valor13 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor13); }
                        if (ElListadoLin[13].Sede == "H") { _aa.Valor14 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor14); }
                        if (ElListadoLin[14].Sede == "H") { _aa.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor15); }
                        if (ElListadoLin[15].Sede == "H") { _aa.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_aa.Valor16); }

                        MiFila.Cabe00 = _aa.CodTrab + " " + _aa.NombreTrab;
                        if (_aa.Valor01 == 0) { MiFila.Cabe01 = " "; } else { MiFila.Cabe01 = _aa.Valor01.ToString(); };
                        if (_aa.Valor02 == 0) { MiFila.Cabe02 = " "; } else { MiFila.Cabe02 = _aa.Valor02.ToString(); };
                        if (_aa.Valor03 == 0) { MiFila.Cabe03 = " "; } else { MiFila.Cabe03 = _aa.Valor03.ToString(); };
                        if (_aa.Valor04 == 0) { MiFila.Cabe04 = " "; } else { MiFila.Cabe04 = _aa.Valor04.ToString(); };
                        if (_aa.Valor05 == 0) { MiFila.Cabe05 = " "; } else { MiFila.Cabe05 = _aa.Valor05.ToString(); };
                        if (_aa.Valor06 == 0) { MiFila.Cabe06 = " "; } else { MiFila.Cabe06 = _aa.Valor06.ToString(); };
                        if (_aa.Valor07 == 0) { MiFila.Cabe07 = " "; } else { MiFila.Cabe07 = _aa.Valor07.ToString(); };
                        if (_aa.Valor08 == 0) { MiFila.Cabe08 = " "; } else { MiFila.Cabe08 = _aa.Valor08.ToString(); };
                        if (_aa.Valor09 == 0) { MiFila.Cabe09 = " "; } else { MiFila.Cabe09 = _aa.Valor09.ToString(); };
                        if (_aa.Valor10 == 0) { MiFila.Cabe10 = " "; } else { MiFila.Cabe10 = _aa.Valor10.ToString(); };
                        if (_aa.Valor11 == 0) { MiFila.Cabe11 = " "; } else { MiFila.Cabe11 = _aa.Valor11.ToString(); };
                        if (_aa.Valor12 == 0) { MiFila.Cabe12 = " "; } else { MiFila.Cabe12 = _aa.Valor12.ToString(); };
                        if (_aa.Valor13 == 0) { MiFila.Cabe13 = " "; } else { MiFila.Cabe13 = _aa.Valor13.ToString(); };
                        if (_aa.Valor14 == 0) { MiFila.Cabe14 = " "; } else { MiFila.Cabe14 = _aa.Valor14.ToString(); };
                        if (_aa.Valor15 == 0) { MiFila.Cabe15 = " "; } else { MiFila.Cabe15 = _aa.Valor15.ToString(); };
                        if (_aa.Valor16 == 0) { MiFila.Cabe16 = " "; } else { MiFila.Cabe16 = _aa.Valor16.ToString(); };
                        if (_aa.Valor17 == 0) { MiFila.Cabe17 = " "; } else { MiFila.Cabe17 = _aa.Valor17.ToString(); };
                        if (_aa.Valor18 == 0) { MiFila.Cabe18 = " "; } else { MiFila.Cabe18 = _aa.Valor18.ToString(); };
                        if (_aa.Valor19 == 0) { MiFila.Cabe19 = " "; } else { MiFila.Cabe19 = _aa.Valor19.ToString(); };
                        if (_aa.Valor20 == 0) { MiFila.Cabe20 = " "; } else { MiFila.Cabe20 = _aa.Valor20.ToString(); };
                        _consecutivo += 1;
                        ListaMandosNuevo.Add(MiFila);

                    } // fin de trabajadores de una seccion

                    // Añadir a la lista el total seccion
                    MiFila = new Mandos();
                    MiFila.Traba = "";
                    MiFila.Numli = _consecutivo;
                    MiFila.Tipol = "SA";
                    MiFila.Fecha = "Fecha: " + DateTime.Today.ToShortDateString();
                    MiFila.Titul = "Listado Mandos.  Fechas : " + DesdeF + " - " + HastaF;
                    MiFila.Secc = "";
                    MiFila.Secci = " ";
                    MiFila.Calen = " ";
                    MiFila.Dias1 = " ";
                    MiFila.Dias2 = " ";
                    MiFila.Compensa = " ";
                    MiFila.Emple = " ";
                    MiFila.Minif = " ";
                    MiFila.Piep1 = " ";
                    MiFila.Piep2 = " ";
                    MiFila.Ccabe01 = "Tot.Vac.";
                    MiFila.Ccabe02 = "Tot.Opc.";
                    MiFila.Ccabe03 = "Vac.Disf.";
                    MiFila.Ccabe04 = "Opc.Disf.";
                    MiFila.Ccabe05 = "Ext.Inter";
                    MiFila.Ccabe06 = "Ext.Exter";
                    MiFila.Ccabe07 = "Disf.Inter";
                    MiFila.Ccabe08 = "Disf.Exter";
                    MiFila.Ccabe09 = "Pdt.Disfr.";
                    MiFila.Ccabe10 = "Pulmon -";
                    MiFila.Ccabe11 = "Pulmon +";
                    MiFila.Ccabe12 = "Pulmon O-";
                    MiFila.Ccabe13 = "Pulmon O+";
                    MiFila.Ccabe14 = "Saldo";
                    MiFila.Ccabe15 = "Horas Pd.";
                    MiFila.Ccabe16 = "Compens.";
                    MiFila.Ccabe17 = " "; MiFila.Ccabe18 = " "; MiFila.Ccabe19 = " "; MiFila.Ccabe20 = " ";

                    MiFila.NombreSeccion = " ";
                    MiFila.NombreTrabajador = " ";
                    MiFila.TrabaLargo = " ";

                    if (ElListadoLin[0].Sede == "H") { _acumporsecc.Valor01 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor01); }
                    if (ElListadoLin[1].Sede == "H") { _acumporsecc.Valor02 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor02); }
                    if (ElListadoLin[2].Sede == "H") { _acumporsecc.Valor03 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor03); }
                    if (ElListadoLin[3].Sede == "H") { _acumporsecc.Valor04 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor04); }
                    if (ElListadoLin[4].Sede == "H") { _acumporsecc.Valor05 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor05); }
                    if (ElListadoLin[5].Sede == "H") { _acumporsecc.Valor06 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor06); }
                    if (ElListadoLin[6].Sede == "H") { _acumporsecc.Valor07 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor07); }
                    if (ElListadoLin[7].Sede == "H") { _acumporsecc.Valor08 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor08); }
                    if (ElListadoLin[8].Sede == "H") { _acumporsecc.Valor09 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor09); }
                    if (ElListadoLin[9].Sede == "H") { _acumporsecc.Valor10 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor10); }
                    if (ElListadoLin[10].Sede == "H") { _acumporsecc.Valor11 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor11); }
                    if (ElListadoLin[11].Sede == "H") { _acumporsecc.Valor12 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor12); }
                    if (ElListadoLin[12].Sede == "H") { _acumporsecc.Valor13 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor13); }
                    if (ElListadoLin[13].Sede == "H") { _acumporsecc.Valor14 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor14); }
                    if (ElListadoLin[14].Sede == "H") { _acumporsecc.Valor15 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor15); }
                    if (ElListadoLin[15].Sede == "H") { _acumporsecc.Valor16 = _mn.Convertir_MinutosIntAFormatoDecimal(_acumporsecc.Valor16); }

                    if (_acumporsecc.Valor01 == 0) { MiFila.Cabe01 = " "; } else { MiFila.Cabe01 = _acumporsecc.Valor01.ToString(); };
                    if (_acumporsecc.Valor02 == 0) { MiFila.Cabe02 = " "; } else { MiFila.Cabe02 = _acumporsecc.Valor02.ToString(); };
                    if (_acumporsecc.Valor03 == 0) { MiFila.Cabe03 = " "; } else { MiFila.Cabe03 = _acumporsecc.Valor03.ToString(); };
                    if (_acumporsecc.Valor04 == 0) { MiFila.Cabe04 = " "; } else { MiFila.Cabe04 = _acumporsecc.Valor04.ToString(); };
                    if (_acumporsecc.Valor05 == 0) { MiFila.Cabe05 = " "; } else { MiFila.Cabe05 = _acumporsecc.Valor05.ToString(); };
                    if (_acumporsecc.Valor06 == 0) { MiFila.Cabe06 = " "; } else { MiFila.Cabe06 = _acumporsecc.Valor06.ToString(); };
                    if (_acumporsecc.Valor07 == 0) { MiFila.Cabe07 = " "; } else { MiFila.Cabe07 = _acumporsecc.Valor07.ToString(); };
                    if (_acumporsecc.Valor08 == 0) { MiFila.Cabe08 = " "; } else { MiFila.Cabe08 = _acumporsecc.Valor08.ToString(); };
                    if (_acumporsecc.Valor09 == 0) { MiFila.Cabe09 = " "; } else { MiFila.Cabe09 = _acumporsecc.Valor09.ToString(); };
                    if (_acumporsecc.Valor10 == 0) { MiFila.Cabe10 = " "; } else { MiFila.Cabe10 = _acumporsecc.Valor10.ToString(); };
                    if (_acumporsecc.Valor11 == 0) { MiFila.Cabe11 = " "; } else { MiFila.Cabe11 = _acumporsecc.Valor11.ToString(); };
                    if (_acumporsecc.Valor12 == 0) { MiFila.Cabe12 = " "; } else { MiFila.Cabe12 = _acumporsecc.Valor12.ToString(); };
                    if (_acumporsecc.Valor13 == 0) { MiFila.Cabe13 = " "; } else { MiFila.Cabe13 = _acumporsecc.Valor13.ToString(); };
                    if (_acumporsecc.Valor14 == 0) { MiFila.Cabe14 = " "; } else { MiFila.Cabe14 = _acumporsecc.Valor14.ToString(); };
                    if (_acumporsecc.Valor15 == 0) { MiFila.Cabe15 = " "; } else { MiFila.Cabe15 = _acumporsecc.Valor15.ToString(); };
                    if (_acumporsecc.Valor16 == 0) { MiFila.Cabe16 = " "; } else { MiFila.Cabe16 = _acumporsecc.Valor16.ToString(); };
                    if (_acumporsecc.Valor17 == 0) { MiFila.Cabe17 = " "; } else { MiFila.Cabe17 = _acumporsecc.Valor17.ToString(); };
                    if (_acumporsecc.Valor18 == 0) { MiFila.Cabe18 = " "; } else { MiFila.Cabe18 = _acumporsecc.Valor18.ToString(); };
                    if (_acumporsecc.Valor19 == 0) { MiFila.Cabe19 = " "; } else { MiFila.Cabe19 = _acumporsecc.Valor19.ToString(); };
                    if (_acumporsecc.Valor20 == 0) { MiFila.Cabe20 = " "; } else { MiFila.Cabe20 = _acumporsecc.Valor20.ToString(); };
                    _consecutivo += 1;
                    ListaMandosNuevo.Add(MiFila);

                }
            }
            catch
            {
                return null;
            }
            return ListaMandosNuevo;
        }

        // Condiciones si ha viajado
        public decimal TratEspecial(ManagerNomina _mn, int columna,
                                    List<IncidenciaMesValor> datostrab,
                                    List<TrabajadoresMAutom> losviajes)
        {
            if (datostrab[0].TrabajadorCodigo == "2201")
            {

            }


            decimal _rdo = 0; int _codinci = 0; int _codincibuscar = 0; decimal _valorfinal = 0; decimal _valor = 0;
            if (columna == 5) { _codinci = 80; } // extras internas
            if (columna == 6) { _codinci = 85; } // extras externas
            if (columna == 7) { _codinci = 66; } // disfrute internas
            if (columna == 8) { _codinci = 68; } // disfrute externas 

            _codincibuscar = _codinci;
            if (_codinci == 85) { _codincibuscar = 80; }
            if (_codinci == 68) { _codincibuscar = 66; }

            bool _tieneviaje = false;
            foreach (IncidenciaMesValor _esta in datostrab.FindAll(x => x.IncidenciaCodigo == _codincibuscar))
            {
                _valor = _esta.Valor; _tieneviaje = false;
                if (losviajes.Find(x => x.Trab_id == _esta.TrabajadorId && _esta.Fech >= x.Desf && _esta.Fech <= x.Hasf) != null)
                {
                    _tieneviaje = true;
                }

                if (_tieneviaje == true)
                {
                    if (_codinci == 85 || _codinci == 68)
                    {
                        _valorfinal = _valorfinal + _valor;
                    }
                }
                else
                {
                    if (_codinci == 80 || _codinci == 66)
                    {
                        _valorfinal = _valorfinal + _valor;
                    }
                }
            }

            _rdo = _valorfinal;

            return _rdo;
        }
        #endregion

        public MatriciMandos()
        {

        }
    }

}
