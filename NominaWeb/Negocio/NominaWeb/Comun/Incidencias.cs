using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace NominaWeb
{
    public class Incidencias
    {

        #region get/set

        /// <summary>
        /// Id de registro
        /// </summary>
        public int Identificador { get; set; }

        /// <summary>
        /// Codigo de Incidencia
        /// </summary>
        public int Incidencia { get; set; }

        /// <summary>
        /// Nombre de Incidencia
        /// </summary>
        public string NombreIncidencia { get; set; }

        /// <summary>
        /// Codigo de Incidencia
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// Incidencia continuado S/N
        /// </summary>
        public string IncidenciaContinua { get; set; }

        /// <summary>
        /// Efecto sobre el saldo
        /// </summary>
        public string EfectoSaldo { get; set; }

        /// <summary>
        /// Efecto sobre la Nomina
        /// </summary>
        public string EfectoNomina { get; set; }

        public int HorasTOAbsentismo { get; set; }

        /// <summary>
        /// Absentismo -- Suma o Resta
        /// </summary>
        public string AbsentismoSuRe { get; set; }

        /// <summary>
        /// Disponibilidad/Gestion - Diferenciar si es usuario o Responsable/Mando
        /// </summary>
        public string DiferenciaUsuario { get; set; }

        /// <summary>
        /// Tope Máximo dias/horas
        /// </summary>
        public decimal TopeMaximo { get; set; }

        /// <summary>
        /// Tope Máximo dias/horas String
        /// </summary>
        public string TopeMaximoStr { get; set; }

        /// <summary>
        /// Tope Mínimo dias/horas
        /// </summary>
        public decimal TopeMinimo { get; set; }

        /// <summary>
        /// Maximo horas dia
        /// </summary>
        public decimal MaximoHorasDia { get; set; }

        /// <summary>
        /// Resto de horas a partir del maximo
        /// </summary>
        public int RestoMaximo { get; set; }

        /// <summary>
        /// Generar por tramos de cuartos de hora
        /// </summary>
        public int GeneraTramos { get; set; }

        /// <summary>
        /// Generar por tramos a partir de
        /// </summary>
        public int TramosApartir { get; set; }

        /// <summary>
        /// Generar los Lunes
        /// </summary>
        public string GeneLunes { get; set; }

        /// <summary>
        /// Formula Lunes
        /// </summary>
        public string FormulaLunes { get; set; }

        /// <summary>
        /// Generar los Martes
        /// </summary>
        public string GeneMartes { get; set; }

        /// <summary>
        /// Formula Martes
        /// </summary>
        public string FormulaMartes { get; set; }

        /// <summary>
        /// Generar los Miercoles
        /// </summary>
        public string GeneMiercoles { get; set; }

        /// <summary>
        /// Formula Miercoles
        /// </summary>
        public string FormulaMiercoles { get; set; }

        /// <summary>
        /// Generar los Jueves
        /// </summary>
        public string GeneJueves { get; set; }

        /// <summary>
        /// Formula Jueves
        /// </summary>
        public string FormulaJueves { get; set; }

        /// <summary>
        /// Generar los Viernes
        /// </summary>
        public string GeneViernes { get; set; }

        /// <summary>
        /// Formula Viernes
        /// </summary>
        public string FormulaViernes { get; set; }

        /// <summary>
        /// Generar los Sabados
        /// </summary>
        public string GeneSabado { get; set; }

        /// <summary>
        /// Formula Sabado con horario
        /// </summary>
        public string FormulaSabadoConH { get; set; }

        /// <summary>
        /// Formula Sabado sin horario
        /// </summary>
        public string FormulaSabadoSinH { get; set; }

        /// <summary>
        /// Generar los Domingos
        /// </summary>
        public string GeneDomingo { get; set; }

        /// <summary>
        /// Formula Domingos con Horario
        /// </summary>
        public string FormulaDomingoConH { get; set; }

        /// <summary>
        /// Formula Domingos sin Horario
        /// </summary>
        public string FormulaDomingoSinH { get; set; }

        /// <summary>
        /// Generar los Festivos
        /// </summary>
        public string GeneFestivo { get; set; }

        /// <summary>
        /// Formula Festivos con Horario
        /// </summary>
        public string FormulaFestivoConH { get; set; }

        /// <summary>
        /// Formula Festivos sin Horario
        /// </summary>
        public string FormulaFestivoSinH { get; set; }

        /// <summary>
        /// Generar los Descansos
        /// </summary>
        public string GeneDescanso { get; set; }

        /// <summary>
        /// Formula Descansos
        /// </summary>
        public string FormulaDescanso { get; set; }

        /// <summary>
        /// Generar desde hora
        /// </summary>
        public DateTime Apa1 { get; set; }

        public string Apa1Str { get; set; }

        /// <summary>
        /// Generar hasta hora
        /// </summary>
        public DateTime Apa2 { get; set; }

        public string Apa2Str { get; set; }

        /// <summary>
        /// Resto hasta el maximo
        /// </summary>
        public int RestoHastaMaximo { get; set; }

        /// <summary>
        /// Maximo horas hasta
        /// </summary>
        public decimal MaximoHorasHasta { get; set; }

        /// <summary>
        /// Formula Inicial con horario > 0
        /// </summary>
        public string FormulaInicialNo0 { get; set; }

        /// <summary>
        /// Formula Inicial con horario 0
        /// </summary>
        public string FormulaInicialSi0 { get; set; }

        /// <summary>
        /// Formato Decimal o Sexagesimal
        /// </summary>
        public string FormatoDS { get; set; }

        /// <summary>
        /// Generar si horario mayor que 0 y resultado final desde
        /// </summary>
        public decimal Rde1 { get; set; }

        /// <summary>
        /// Generar si horario mayor que 0 y resultado final hasta
        /// </summary>
        public decimal Rde2 { get; set; }

        /// <summary>
        /// Sustituir por si horario mayor que 0
        /// </summary>
        public decimal Rde3 { get; set; }

        /// <summary>
        /// Operacion a realizar si horario mayor que 0
        /// </summary>
        public string Rde7 { get; set; }
        /// <summary>
        /// Generar si horario igual a 0 y resultado final desde
        /// </summary>
        public decimal Rde4 { get; set; }

        /// <summary>
        /// Generar si horario igual a 0 y resultado final hasta
        /// </summary>
        public decimal Rde5 { get; set; }

        /// <summary>
        /// Sustituir por si horario igual a 0
        /// </summary>
        public decimal Rde6 { get; set; }

        /// <summary>
        /// Operacion a realizar si horario igual a 0
        /// </summary>
        public string Rde8 { get; set; }
        /// <summary>
        /// Generar incidencia 1
        /// </summary>
        public int Dupl { get; set; }

        /// <summary>
        /// Valor incidencia generada 1
        /// </summary>
        public decimal ValorIncidencia1 { get; set; }

        /// <summary>
        /// Generar incidencia 2
        /// </summary>
        public int GeneIncidencia2 { get; set; }


        /// <summary>
        /// Valor incidencia generada 2
        /// </summary>
        public decimal ValorIncidencia2 { get; set; }

        /// <summary>
        /// Generar incidencia 3
        /// </summary>
        public int GeneIncidencia3 { get; set; }


        /// <summary>
        /// Valor incidencia generada 3
        /// </summary>
        public decimal ValorIncidencia3 { get; set; }

        /// <summary>
        /// Generar incidencia 4
        /// </summary>
        public int GeneIncidencia4 { get; set; }

        /// <summary>
        /// Valor incidencia generada 4
        /// </summary>
        public decimal ValorIncidencia4 { get; set; }

        /// <summary>
        /// Redondeo en minutos
        /// </summary>
        public int RedondeoMinutos { get; set; }

        /// <summary>
        /// Minutos de horas que se han de trabajar
        /// </summary>
        public decimal MinutosTrabajar { get; set; }

        /// <summary>
        /// Si numero acumulado 
        /// </summary>
        public int Acum { get; set; }

        /// <summary>
        /// Mayor Limite acumulador
        /// </summary>
        public decimal Limi { get; set; }

        /// <summary>
        /// Acumular Valores si caracter 1
        /// </summary>
        public string Acc1 { get; set; }

        /// <summary>
        /// Valor de la incidencia 1
        /// </summary>
        public decimal Acv1 { get; set; }

        /// <summary>
        /// Nueva incidencia a generar 1
        /// </summary>
        public int Acui { get; set; }

        /// <summary>
        /// Acumular Valores si caracter 2
        /// </summary>
        public string Acc2 { get; set; }
        /// <summary>
        /// Valor de la incidencia 2
        /// </summary>
        public decimal Acv2 { get; set; }


        /// <summary>
        /// Nueva incidencia a generar 2
        /// </summary>
        public int Aci2 { get; set; }

        /// <summary>
        /// Acumular Valores si caracter 3
        /// </summary>
        public string Acc3 { get; set; }

        /// <summary>
        /// Valor de la incidencia 3
        /// </summary>
        public decimal Acv3 { get; set; }


        /// <summary>
        /// Nueva incidencia a generar 3
        /// </summary>
        public int Aci3 { get; set; }

        /// <summary>
        /// Acumular Valores si caracter 4
        /// </summary>
        public string Acc4 { get; set; }

        /// <summary>
        /// Valor de la incidencia 4
        /// </summary>
        public decimal Acv4 { get; set; }


        /// <summary>
        /// Nueva incidencia a generar 4
        /// </summary>
        public int Aci4 { get; set; }

        /// <summary>
        /// No generar si
        /// </summary>
        public string Noge { get; set; }


        /// <summary>
        /// Generar si
        /// </summary>
        public string Sige { get; set; }


        /// <summary>
        /// Completar si
        /// </summary>
        public string Coge { get; set; }


        /// <summary>
        /// A partir de pres./Planif. Con horario diferente de 0
        /// </summary>
        public string Aph1 { get; set; }


        /// <summary>
        /// A partir de pres./Planif. Con horario igual a 0
        /// </summary>
        public string Aph0 { get; set; }


        /// <summary>
        /// Incidencia no actua en este horario
        /// </summary>
        public int Noho { get; set; }


        /// <summary>
        /// Creada como Hora / decimal
        /// </summary>
        public string Dese { get; set; }
        /// <summary>
        /// Horario continuado S/N
        /// </summary>
        public string Ndmm { get; set; }
        /// <summary>
        /// Signo para correccion de incidencias +/-
        /// </summary>
        public string Sign { get; set; }
        /// <summary>
        /// Valores posibles de corrección de incidencias. Entre cero y el valor
        /// 0 = Cualquier valor
        /// </summary>
        public decimal Vapo { get; set; }


        /// <summary>
        /// 1=Red Linea 2=Red Final
        /// </summary>
        public int Redo { get; set; }


        /// <summary>
        /// Mostrar en portal S/N
        /// </summary>
        public string Pomo { get; set; }


        /// <summary>
        /// Valida para responsable de portal S/N
        /// </summary>
        public string Pore { get; set; }


        /// <summary>
        /// Completar valor hasta planificado
        /// </summary>
        public int Copl { get; set; }



        /// <summary>
        /// Sum/Rest valor de la incidencia
        /// </summary>
        public string Fva1 { get; set; }


        /// <summary>
        /// Inc. de la que coje el valor
        /// </summary>
        public int Fva2 { get; set; }

        /// <summary>
        /// Sum/Rest valor a la incidencia
        /// </summary>
        public string Mva1 { get; set; }


        /// <summary>
        /// Inc. a la que coje el valor
        /// </summary>
        public int Mva2 { get; set; }

        /// <summary>
        /// Sum/Rest valor de la incidencia
        /// </summary>
        public string Fva3 { get; set; }


        /// <summary>
        /// Inc. de la que coje el valor
        /// </summary>
        public int Fva4 { get; set; }

        /// <summary>
        /// Inc. de la que coje el valor
        /// </summary>
        public int Fva5 { get; set; }

        /// <summary>
        /// Respetar en recalculo
        /// </summary>
        public string Reca { get; set; }


        /// <summary>
        /// Acumulador de la ficha del trabajador
        /// </summary>
        public int Acnu { get; set; }


        /// <summary>
        /// Limite acumulador
        /// </summary>
        public decimal Linu { get; set; }


        /// <summary>
        /// Nueva incidencia a generar
        /// </summary>
        public int Ainu { get; set; }
        /// <summary>
        /// Generar si Marcaje Automatico
        /// </summary>
        public string Gmau { get; set; }


        /// <summary>
        /// Generar si Marcaje Automatico en festivos
        /// </summary>
        public string Gfes { get; set; }


        /// <summary>
        /// Se ha tecleado en el reloj
        /// </summary>
        public int Sus2 { get; set; }
        /// <summary>
        /// Inc. de la que coje el valor
        /// </summary>
        public int Fva6 { get; set; }
        /// <summary>
        /// Inc. de la que coje el valor
        /// </summary>
        public int Fva7 { get; set; }
        /// <summary>
        /// Tabla donde inserta el portal
        /// </summary>
        public string Pota { get; set; }


        /// <summary>
        /// Dias permitidos a generar,
        /// </summary>
        public string Podi { get; set; }


        /// <summary>
        /// Sustituirla por esta
        /// </summary>
        public int Psu1 { get; set; }


        /// <summary>
        /// Sustituirla cambiando signo
        /// </summary>
        public string Pos1 { get; set; }


        /// <summary>
        /// Sustituirla por esta
        /// </summary>
        public int Psu2 { get; set; }


        /// <summary>
        /// Sustituirla cambiando signo
        /// </summary>
        public string Pos2 { get; set; }


        /// <summary>
        /// Sustituir tope por lo que hay en resto
        /// </summary>
        public int Tore { get; set; }

        /// <summary>
        /// Sum/Rest valor de las incidencias de IT
        /// </summary>
        public string Fsit { get; set; }


        /// <summary>
        /// Sum/Rest valor de Alta Parcial
        /// </summary>
        public string Fsap { get; set; }


        /// <summary>
        /// Si hco. mes a que columna
        /// </summary>
        public int Hcco { get; set; }


        /// <summary>
        /// Limite semanal
        /// </summary>
        public decimal Lise { get; set; }


        /// <summary>
        /// Resto limite semanal
        /// </summary>
        public int Rlse { get; set; }
        /// <summary>
        /// Tener en cuenta en horario 0
        /// </summary>
        public string Nogf { get; set; }
        public string Gviaje { get; set; }
        public decimal Factor { get; set; }


        /// <summary>
        /// Mostrar en peticion solo si esta en empleado
        /// </summary>
        public string Npip { get; set; }


        /// <summary>
        /// No permitida en la correcion so no esta en su lista
        /// </summary>
        public string Noci { get; set; }


        /// <summary>
        /// Si no hay marcajes, completar con planificado  N=No H=Hora D=Decimal
        /// </summary>
        public string Pcpl { get; set; }


        /// <summary>
        /// Uso por Responsable
        /// </summary>
        public string Resp { get; set; }


        /// <summary>
        /// Status X en act si negativo
        /// </summary>
        public string Negx { get; set; }


        /// <summary>
        /// Absentismo en grafico
        /// </summary>
        public string Grab { get; set; }


        public string Imagen { get; set; }


        public int Pet_DiasAntelacion { get; set; }
        public string Pet_PedirCantidad { get; set; }
        public string Pet_PedirCantidadRH { get; set; }
        public string Pet_CodigoNomina { get; set; }
        public string Pet_FormaEnlaceNomina { get; set; }
        public string Pet_FechasAnteriores { get; set; }
        public string Pet_TopeNaturalLaboral { get; set; }
        public string Pet_TurnoNoCp { get; set; }
        public string Pet_SoloPersonal { get; set; }
        public string Pet_SinControl { get; set; }
        public string Pet_FechasAnterioresAlta { get; set; }
        /// <summary>
        /// Instalacion
        /// </summary>
        public int Instalacion { get; set; }


        /// <summary>
        /// Instalacion estadisticas Empresa
        /// </summary>
        public int InstalacionEmp { get; set; }


        /// <summary>
        /// Instalacion estadisticas Centro
        /// </summary>
        public int InstalacionCent { get; set; }


        /// <summary>
        /// Instalacion estadisticas Grupo
        /// </summary>
        public int InstalacionGrup { get; set; }

        /// <summary>
        public string CodigoYNombre { get; set; }

        public string GenePuente { get; set; }
        public string FormulaPuenteConH { get; set; }
        public string FormulaPuenteSinH { get; set; }

        public string GeneEspecial { get; set; }
        public string FormulaEspecial { get; set; }
        public string FormulaEspecialSinH { get; set; }

        public string GeneEspecialVispera { get; set; }
        public string FormulaEspecialVispera { get; set; }
        public string FormulaEspecialVisperaSinH { get; set; }
        public int Fva8 { get; set; }
        public int Fva9 { get; set; }
        public string Revisarsicoinciden { get; set; }
        public string Nogenerasiviajeyhorario { get; set; }
        public string Nogenerasiempresa { get; set; }
        public string SinvalidarcambioId { get; set; }
        public string SinvalidarborreId { get; set; }
        public string Esaviso { get; set; }
        public string EsFechasCierre { get; set; }
        public string MostrarHoraIniFin { get; set; }
        public DateTime NoCuentaDesde { get; set; }
        public string NoCuentaDesdeStr { get; set; }
        public DateTime NoCuentaHasta { get; set; }
        public string NoCuentaHastaStr { get; set; }
        public string GenerarEnFechasCierre { get; set; }
        public string EmailARespSiFicha { get; set; }
        public string RegistroDisciplinario { get; set; }
        public int AvisarAlMes { get; set; }
        public string NoErrorSiGenerada { get; set; }
        public string AsignarHorario0 { get; set; }
        public string Colorh { get; set; }
        public string ImpedirFichaje { get; set; }
        public int RestoAOtraId { get; set; }
        public string RegSiReloj { get; set; }

        public string Mofi { get; set; }
        public int Unli_id { get; set; }
        public string Negp { get; set; }
        public decimal Sxe6 { get; set; }
        public int Calfesnoche_id { get; set; }
        public string ForCalfesnoche { get; set; }
        public string Partes { get; set; }
        public int PartesOrden { get; set; }
        public string TextReloj { get; set; }
        public string CompletarSiMarcajes { get; set; }
        public string NoEliminarSiMarcajes { get; set; }
        public DateTime TopeHasta { get; set; }
        public string TopeHastaStr { get; set; }

        public int PosicionEnSaldo { get; set; }
        public string TipoSal { get; set; }
        public string IncluPrev { get; set; }
        public string PoreSoloRH { get; set; }
        public string FestivosRH { get; set; }
        public string ModoNegativo { get; set; }
        #endregion

        private string comandoselect = "select id,codigo,nombre,cont,ec03,eg01,isnull(HorasTOAbsentismo,0) HorasTOAbsentismo,tope,tomi," +
                                      "maxi,rest_id,gepo,tram,lune,mart,mier," +
                                      "juev,vier,saba,domi,fest,desca,folu," +
                                      "foma,fomi,foju,fovi,fosa,fodo,fofe," +
                                      "fods,fofs,fdsh,apa1,apa2,res1_id,max1," +
                                      "form,foin,rde1,rde2,rde3,dupl_id,duva," +
                                      "miho,mire,foss,acum_id,limi,acui_id,noge," +
                                      "sige,coge,aph0,aph1,noho_id,fonn,rde4," +
                                      "rde5,rde6,dese,ndmm,sign,vapo,dup2_id," +
                                      "duv2,dup3_id,duv3,dup4_id,duv4,rde7," +
                                      "rde8,redo,pomo,pore,acc1,acv1,acc2," +
                                      "acv2,aci2_id,acc3,acv3,aci3_id,acc4," +
                                      "acv4,aci4_id,copl_id,fva1,fva2_id,mva1," +
                                      "mva2_id,fva3,fva4_id,fva5_id,reca,acnu_id," +
                                      "linu,ainu_id,gmau,sus2_id,fva6_id,pota," +
                                      "podi,psu1,pos1,psu2,pos2,tore_id,fsit," +
                                      "fva7_id,fsap,gfes,hcco,lise,rlse_id," +
                                      "nogf,npip,noci,pcpl,resp,negx,grab,imagen, " +
                                      "pet_diasantelacion,pet_pedircantidad,pet_codigonomina," +
                                      "pet_formaenlacenomina,pet_fechasanteriores,pet_topenaturallaboral," +
                                      "pet_turnoNoCp,pet_solopersonal,pet_sincontrol," +
                                      "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id, " +
                                      "puen,fpue1,fpue2,fva8_id,revisarsicoinciden,nogenerasiviajeyhorario," +
                                      "nogenerasiempresa,sinvalidarcambio_id,sinvalidarborre_id,esaviso,esfechascierre," +
                                      "MostrarHoraIniFin,NoCuentaDesde,NoCuentaHasta,GenerarEnFechasCierre,fva9_id,"+
                                      "EmailARespSiFicha,RegistroDisciplinario,AbsentismoSuRe,DiferenciaUsuario,"+
                                      "AvisarAlMes,NoErrorSiGenerada,isnull(AsignarHorario0,'N') AsignarHorario0," +
                                      "isnull(colorh,'#ffffff') colorh,impedirfichaje,isnull(resl_id,-1) resl_id,regsireloj,mofi,unli_id,gviaje,isnull(factor,0) factor," +
                                      "espe, espevispera, foespe, foespevispera,negp,foespes, foespevisperas,sxe6,Calfesnoche_id,ForCalfesnoche,partes,cpltarsim,noelimsimar,topehasta,posicionensaldo," +
                                      "pet_fechasanterioresalta,pet_cantrh,tiposal,incluprev,poresolorh,festivosrh,modonegativo,isnull(partesorden,0) partesorden,isnull(textreloj,'') textreloj  " +
                                      "from c_incidencias ";

        public void ActualizarMaestroIncidencias(ManagerNomina _mn, Incidencias R, string Tipo)
        {
            string sql1 = "";

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            SqlConnection Conexion = new SqlConnection(Conecta);

            switch (Tipo)
            {
                case "CRE":
                    {
                        sql1 = "INSERT INTO c_incidencias " +
                               "(codigo,nombre,cont,ec03,eg01,HorasTOAbsentismo,tope,tomi, " +
                               "maxi,rest_id,gepo,tram,lune,mart,mier," +
                               "juev,vier,saba,domi,fest,desca,folu," +
                               "foma,fomi,foju,fovi,fosa,fodo,fofe," +
                               "fods,fofs,fdsh,apa1,apa2,res1_id,max1," +
                               "form,foin,rde1,rde2,rde3,dupl_id,duva," +
                               "miho,mire,foss,acum_id,limi,acui_id,noge," +
                               "sige,coge,aph0,aph1,noho_id,fonn,rde4," +
                               "rde5,rde6,dese,ndmm,sign,vapo,dup2_id," +
                               "duv2,dup3_id,duv3,dup4_id,duv4,rde7," +
                               "rde8,redo,pomo,pore,acc1,acv1,acc2," +
                               "acv2,aci2_id,acc3,acv3,aci3_id,acc4," +
                               "acv4,aci4_id,copl_id,fva1,fva2_id,mva1," +
                               "mva2_id,fva3,fva4_id,fva5_id,reca,acnu_id," +
                               "linu,ainu_id,gmau,sus2_id,fva6_id,pota," +
                               "podi,psu1,pos1,psu2,pos2,tore_id,fsit," +
                               "fva7_id,fsap,gfes,hcco,lise,rlse_id, " +
                               "nogf,npip,noci,pcpl,resp,negx,grab,imagen, " +
                               "pet_diasantelacion,pet_pedircantidad,pet_codigonomina," +
                               "pet_formaenlacenomina,pet_fechasanteriores,pet_topenaturallaboral," +
                               "pet_turnoNoCp,pet_solopersonal,pet_sincontrol," +
                               "instalacion_id,instalacionemp_id,instalacioncent_id,instalaciongrup_id," +
                               "puen,fpue1,fpue2,fva8_id,revisarsicoinciden,nogenerasiviajeyhorario," +
                               "nogenerasiempresa,sinvalidarcambio_id,sinvalidarborre_id,esaviso,esfechascierre," +
                               "MostrarHoraIniFin,NoCuentaDesde,NoCuentaHasta,GenerarEnFechasCierre,fva9_id," +
                               "EmailARespSiFicha,RegistroDisciplinario,AbsentismoSuRe,DiferenciaUsuario," +
                               "AvisarAlMes,NoErrorSiGenerada,AsignarHorario0,colorh,impedirfichaje,resl_id,regsireloj,mofi,unli_id,gviaje,factor, " +
                               "espe,espevispera,foespe, foespevispera,negp,foespes, foespevisperas,sxe6,Calfesnoche_id,ForCalfesnoche,partes,cpltarsim,noelimsimar,topehasta,posicionensaldo, " +
                               "pet_fechasanterioresalta,pet_cantrh,tiposal,incluprev,poresolorh,festivosrh,modonegativo,partesorden,textreloj)" +
                               "values " +
                               "(@codigo,@nombre,@cont,@ec03,@eg01,@HorasTOAbsentismo,@tope,@tomi, " +
                                "@maxi,@rest_id,@gepo,@tram,@lune,@mart,@mier," +
                                "@juev,@vier,@saba,@domi,@fest,@desca,@folu," +
                                "@foma,@fomi,@foju,@fovi,@fosa,@fodo,@fofe," +
                                "@fods,@fofs,@fdsh,@apa1,@apa2,@res1_id,@max1," +
                                "@form,@foin,@rde1,@rde2,@rde3,@dupl_id,@duva," +
                                "@miho,@mire,@foss,@acum_id,@limi,@acui_id,@noge," +
                                "@sige,@coge,@aph0,@aph1,@noho_id,@fonn,@rde4," +
                                "@rde5,@rde6,@dese,@ndmm,@sign,@vapo,@dup2_id," +
                                "@duv2,@dup3_id,@duv3,@dup4_id,@duv4,@rde7," +
                                "@rde8,@redo,@pomo,@pore,@acc1,@acv1,@acc2," +
                                "@acv2,@aci2_id,@acc3,@acv3,@aci3_id,@acc4," +
                                "@acv4,@aci4_id,@copl_id,@fva1,@fva2_id,@mva1," +
                                "@mva2_id,@fva3,@fva4_id,@fva5_id,@reca,@acnu_id," +
                                "@linu,@ainu_id,@gmau,@sus2_id,@fva6_id,@pota," +
                                "@podi,@psu1,@pos1,@psu2,@pos2,@tore_id,@fsit," +
                                "@fva7_id,@fsap,@gfes,@hcco,@lise,@rlse_id, " +
                                "@nogf,@npip,@noci,@pcpl,@resp,@negx,@grab,@imagen, " +
                                "@pet_diasantelacion,@pet_pedircantidad,@pet_codigonomina," +
                                "@pet_formaenlacenomina,@pet_fechasanteriores,@pet_topenaturallaboral," +
                                "@pet_turnoNoCp,@pet_solopersonal,@pet_sincontrol," +
                                "@instalacion_id,@instalacionemp_id,@instalacioncent_id,@instalaciongrup_id, " +
                                "@puen,@fpue1,@fpue2,@fva8_id,@revisarsicoinciden,@nogenerasiviajeyhorario," +
                                "@nogenerasiempresa,@sinvalidarcambio_id,@sinvalidarborre_id,@esaviso,@esfechascierre," +
                                "@MostrarHoraIniFin,@NoCuentaDesde,@NoCuentaHasta,@GenerarEnFechasCierre,@fva9_id," +
                                "@EmailARespSiFicha,@RegistroDisciplinario,@AbsentismoSuRe,@DiferenciaUsuario," +
                                "@AvisarAlMes,@NoErrorSiGenerada,@AsignarHorario0,@colorh,@impedirfichaje,@resl_id,@regsireloj,@mofi,@unli_id,@gviaje,@factor, "+
                                "@espe,@espevispera,@foespe, @foespevispera, @negp, @foespes, @foespevisperas, @sxe6, @Calfesnoche_id, @ForCalfesnoche,@partes,@cpltarsim,@noelimsimar,@topehasta,@posicionensaldo," +
                                "@pet_fechasanterioresalta,@pet_cantrh,@tiposal,@incluprev,@poresolorh,@festivosrh,@modonegativo,@partesorden,@textreloj)";
                        break;
                    }
                case "MOD":
                    {
                        sql1 = "UPDATE c_incidencias " +
                               "set codigo   = @codigo , " +
                                  " nombre   = @nombre , " +
                                  " cont     = @cont   , " +
                                  " ec03     = @ec03   , " +
                                  " eg01     = @eg01   , " +
                                  " HorasTOAbsentismo = @HorasTOAbsentismo, " +
                                  " tope     = @tope   , " +
                                  " tomi     = @tomi   , " +
                                  " maxi     = @maxi   , " +
                                  " rest_id  = @rest_id, " +
                                  " gepo     = @gepo   , " +
                                  " tram     = @tram   , " +
                                  " lune     = @lune   , " +
                                  " mart     = @mart   , " +
                                  " mier     = @mier   , " +
                                  " juev     = @juev   , " +
                                  " vier     = @vier   , " +
                                  " saba     = @saba   , " +
                                  " domi     = @domi   , " +
                                  " fest     = @fest   , " +
                                  " desca    = @desca  , " +
                                  " folu     = @folu   , " +
                                  " foma     = @foma   , " +
                                  " fomi     = @fomi   , " +
                                  " foju     = @foju   , " +
                                  " fovi     = @fovi   , " +
                                  " fosa     = @fosa   , " +
                                  " fodo     = @fodo   , " +
                                  " fofe     = @fofe   , " +
                                  " fods     = @fods   , " +
                                  " fofs     = @fofs   , " +
                                  " fdsh     = @fdsh   , " +
                                  " apa1     = @apa1   , " +
                                  " apa2     = @apa2   , " +
                                  " res1_id  = @res1_id, " +
                                  " max1     = @max1   , " +
                                  " form     = @form   , " +
                                  " foin     = @foin   , " +
                                  " rde1     = @rde1   , " +
                                  " rde2     = @rde2   , " +
                                  " rde3     = @rde3   , " +
                                  " dupl_id  = @dupl_id, " +
                                  " duva     = @duva   , " +
                                  " miho     = @miho   , " +
                                  " mire     = @mire   , " +
                                  " foss     = @foss   , " +
                                  " acum_id  = @acum_id, " +
                                  " limi     = @limi   , " +
                                  " acui_id  = @acui_id, " +
                                  " noge     = @noge   , " +
                                  " sige     = @sige   , " +
                                  " coge     = @coge   , " +
                                  " aph0     = @aph0   , " +
                                  " aph1     = @aph1   , " +
                                  " noho_id  = @noho_id, " +
                                  " fonn     = @fonn   , " +
                                  " rde4     = @rde4   , " +
                                  " rde5     = @rde5   , " +
                                  " rde6     = @rde6   , " +
                                  " dese     = @dese   , " +
                                  " ndmm     = @ndmm   , " +
                                  " sign     = @sign   , " +
                                  " vapo     = @vapo   , " +
                                  " dup2_id  = @dup2_id, " +
                                  " duv2     = @duv2   , " +
                                  " dup3_id  = @dup3_id, " +
                                  " duv3     = @duv3   , " +
                                  " dup4_id  = @dup4_id, " +
                                  " duv4     = @duv4   , " +
                                  " rde7     = @rde7   , " +
                                  " rde8     = @rde8   , " +
                                  " redo     = @redo   , " +
                                  " pomo     = @pomo   , " +
                                  " pore     = @pore   , " +
                                  " acc1     = @acc1   , " +
                                  " acv1     = @acv1   , " +
                                  " acc2     = @acc2   , " +
                                  " acv2     = @acv2   , " +
                                  " aci2_id  = @aci2_id, " +
                                  " acc3     = @acc3   , " +
                                  " acv3     = @acv3   , " +
                                  " aci3_id  = @aci3_id, " +
                                  " acc4     = @acc4   , " +
                                  " acv4     = @acv4   , " +
                                  " aci4_id  = @aci4_id, " +
                                  " copl_id  = @copl_id, " +
                                  " fva1     = @fva1   , " +
                                  " fva2_id  = @fva2_id, " +
                                  " mva1     = @mva1   , " +
                                  " mva2_id  = @mva2_id, " +
                                  " fva3     = @fva3   , " +
                                  " fva4_id  = @fva4_id, " +
                                  " fva5_id  = @fva5_id, " +
                                  " reca     = @reca   , " +
                                  " acnu_id  = @acnu_id, " +
                                  " linu     = @linu   , " +
                                  " ainu_id  = @ainu_id, " +
                                  " gmau     = @gmau   , " +
                                  " sus2_id  = @sus2_id, " +
                                  " fva6_id  = @fva6_id, " +
                                  " pota     = @pota   , " +
                                  " podi     = @podi   , " +
                                  " psu1     = @psu1   , " +
                                  " pos1     = @pos1   , " +
                                  " psu2     = @psu2   , " +
                                  " pos2     = @pos2   , " +
                                  " tore_id  = @tore_id, " +
                                  " fsit     = @fsit   , " +
                                  " fva7_id  = @fva7_id, " +
                                  " fsap     = @fsap   , " +
                                  " gfes     = @gfes   , " +
                                  " hcco     = @hcco   , " +
                                  " lise     = @lise   , " +
                                  " rlse_id  = @rlse_id, " +
                                  " nogf     = @nogf   , " +
                                  " npip     = @npip   , " +
                                  " noci     = @noci   , " +
                                  " pcpl     = @pcpl   , " +
                                  " resp     = @resp   , " +
                                  " negx     = @negx   , " +
                                  " grab     = @grab   , " +
                                  " imagen   = @imagen , " +
                                  " pet_diasantelacion   = @pet_diasantelacion , " +
                                  " pet_pedircantidad    = @pet_pedircantidad , " +
                                  " pet_cantrh           = @pet_cantrh , " +
                                  " pet_codigonomina     = @pet_codigonomina , " +
                                  " pet_formaenlacenomina     = @pet_formaenlacenomina , " +
                                  " pet_fechasanteriores = @pet_fechasanteriores , " +
                                  " pet_topenaturallaboral = @pet_topenaturallaboral , " +
                                  " pet_turnoNoCp = @pet_turnoNoCp , " +
                                  " pet_solopersonal = @pet_solopersonal , " +
                                  " pet_sincontrol = @pet_sincontrol , " +
                                  "instalacionemp_id  = @instalacionemp_id, " +
                                  "instalacioncent_id = @instalacioncent_id, " +
                                  "instalaciongrup_id = @instalaciongrup_id, " +
                                  "puen                    = @puen, " +
                                  "fpue1                   = @fpue1," +
                                  "fpue2                   = @fpue2," +
                                  "fva8_id                 = @fva8_id," +
                                  "revisarsicoinciden      = @revisarsicoinciden," +
                                  "nogenerasiviajeyhorario = @nogenerasiviajeyhorario," +
                                  "nogenerasiempresa       = @nogenerasiempresa," +
                                  "sinvalidarcambio_id     = @sinvalidarcambio_id," +
                                  "sinvalidarborre_id      = @sinvalidarborre_id," +
                                  "esaviso                 = @esaviso," +
                                  "esfechascierre          = @esfechascierre," +
                                  "MostrarHoraIniFin       = @MostrarHoraIniFin," +
                                  "NoCuentaDesde           = @NoCuentaDesde," +
                                  "NoCuentaHasta           = @NoCuentaHasta," +
                                  "GenerarEnFechasCierre   = @GenerarEnFechasCierre, " +
                                  "fva9_id                 = @fva9_id, " +
                                  "EmailARespSiFicha       = @EmailARespSiFicha, " +
                                  "RegistroDisciplinario   = @RegistroDisciplinario, " +
                                  "AbsentismoSuRe          = @AbsentismoSure, " +
                                  "DiferenciaUsuario       = @DiferenciaUsuario, " +
                                  "AvisarAlMes             = @AvisarAlMes, " +
                                  "NoErrorSiGenerada       = @NoErrorSiGenerada, " +
                                  "AsignarHorario0         = @AsignarHorario0, " +
                                  "colorh                  = @colorh, " +
                                  "impedirfichaje          = @impedirfichaje, " +
                                  "resl_id                 = @resl_id, " +
                                  "regsireloj              = @regsireloj, " +
                                  "mofi                    = @mofi," +
                                  "unli_id                 = @unli_id, " +
                                  "gviaje                  = @gviaje," +
                                  "factor                  = @factor, " +
                                  "espe                    = @espe, " +
                                  "espevispera             = @espevispera, " +
                                  "foespe                  = @foespe, " +
                                  "foespevispera           = @foespevispera, " +
                                  "foespes                 = @foespes, " +
                                  "foespevisperas          = @foespevisperas, " +
                                  "negp                    = @negp, " +
                                  "sxe6                    = @sxe6, " +
                                  "Calfesnoche_id          = @Calfesnoche_id, " +
                                  "ForCalfesnoche          = @ForCalfesnoche, " +
                                  "partes                  = @partes, " +
                                  "cpltarsim               = @cpltarsim, " +
                                  "noelimsimar             = @noelimsimar, " +
                                  "topehasta               = @topehasta, " +
                                  "posicionensaldo         = @posicionensaldo, " +
                                  "pet_fechasanterioresalta = @pet_fechasanterioresalta, " +
                                  "tiposal                  = @tiposal, " +
                                  "incluprev                = @incluprev, " +
                                  "poresolorh               = @poresolorh, " +
                                  "festivosrh               = @festivosrh," +
                                  "modonegativo             = @modonegativo, " +
                                  "partesorden              = @partesorden, " +
                                  "textreloj                = @textreloj " +
                               "WHERE id = @id and instalacion_id = @instalacion_id";
                        break;
                    }
                case "BOR":
                    {
                        sql1 = "DELETE FROM c_incidencias " +
                               "WHERE id = @id and instalacion_id = @instalacion_id";

                        break;
                    }
            }

            SqlCommand cmd = new SqlCommand(sql1, Conexion);

            cmd.Parameters.Add("@id                    ", SqlDbType.Int);
            cmd.Parameters.Add("@codigo                ", SqlDbType.Int);
            cmd.Parameters.Add("@nombre                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@cont                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@ec03                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@eg01                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@HorasTOAbsentismo     ", SqlDbType.Int);
            cmd.Parameters.Add("@tope                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@tomi                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@maxi                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rest_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@gepo                  ", SqlDbType.Int);
            cmd.Parameters.Add("@tram                  ", SqlDbType.Int);
            cmd.Parameters.Add("@lune                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@mart                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@mier                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@juev                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@vier                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@saba                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@domi                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fest                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@desca                 ", SqlDbType.VarChar);
            cmd.Parameters.Add("@folu                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foma                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fomi                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foju                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fovi                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fosa                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fodo                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fofe                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fods                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fofs                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fdsh                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@apa1                  ", SqlDbType.DateTime);
            cmd.Parameters.Add("@apa2                  ", SqlDbType.DateTime);
            cmd.Parameters.Add("@res1_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@max1                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@form                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foin                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@rde1                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rde2                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rde3                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@dupl_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@duva                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@miho                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@mire                  ", SqlDbType.Int);
            cmd.Parameters.Add("@foss                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acum_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@limi                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@acui_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@noge                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@sige                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@coge                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@aph0                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@aph1                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@noho_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fonn                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@rde4                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rde5                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rde6                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@dese                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@ndmm                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@sign                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@vapo                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@dup2_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@duv2                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@dup3_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@duv3                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@dup4_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@duv4                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rde7                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@rde8                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@redo                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pomo                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pore                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acc1                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acv1                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@acc2                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acv2                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@aci2_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@acc3                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acv3                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@aci3_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@acc4                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acv4                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@aci4_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@copl_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fva1                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fva2_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@mva1                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@mva2_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fva3                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fva4_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fva5_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@reca                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@acnu_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@linu                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@ainu_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@gmau                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@sus2_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fva6_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@pota                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@podi                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@psu1                  ", SqlDbType.Int);
            cmd.Parameters.Add("@pos1                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@psu2                  ", SqlDbType.Int);
            cmd.Parameters.Add("@pos2                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@tore_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fsit                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fva7_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@fsap                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@gfes                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@hcco                  ", SqlDbType.Int);
            cmd.Parameters.Add("@lise                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@rlse_id               ", SqlDbType.BigInt);
            cmd.Parameters.Add("@nogf                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@npip                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@noci                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pcpl                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@resp                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@negx                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@grab                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@imagen                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_diasantelacion    ", SqlDbType.Int);
            cmd.Parameters.Add("@pet_pedircantidad     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_cantrh            ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_codigonomina      ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_formaenlacenomina ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_fechasanteriores  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_topenaturallaboral", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_turnoNoCp         ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_solopersonal      ", SqlDbType.VarChar);
            cmd.Parameters.Add("@pet_sincontrol        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@instalacion_id        ", SqlDbType.Int);
            cmd.Parameters.Add("@instalacionemp_id     ", SqlDbType.Int);
            cmd.Parameters.Add("@instalacioncent_id    ", SqlDbType.Int);
            cmd.Parameters.Add("@instalaciongrup_id    ", SqlDbType.Int);
            cmd.Parameters.Add("@puen                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fpue1                 ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fpue2                 ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fva8_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@revisarsicoinciden    ", SqlDbType.VarChar);
            cmd.Parameters.Add("@nogenerasiviajeyhorario", SqlDbType.VarChar);
            cmd.Parameters.Add("@nogenerasiempresa     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@sinvalidarcambio_id   ", SqlDbType.Int);
            cmd.Parameters.Add("@sinvalidarborre_id    ", SqlDbType.Int);
            cmd.Parameters.Add("@esaviso               ", SqlDbType.VarChar);
            cmd.Parameters.Add("@esfechascierre        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@MostrarHoraIniFin     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@NoCuentaDesde         ", SqlDbType.VarChar);
            cmd.Parameters.Add("@NoCuentaHasta         ", SqlDbType.VarChar);
            cmd.Parameters.Add("@GenerarEnFechasCierre ", SqlDbType.VarChar);
            cmd.Parameters.Add("@fva9_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@EmailARespSiFicha     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@RegistroDisciplinario ", SqlDbType.VarChar);
            cmd.Parameters.Add("@AbsentismoSuRe        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@DiferenciaUsuario     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@AvisarAlMes           ", SqlDbType.Int);
            cmd.Parameters.Add("@NoErrorSiGenerada     ", SqlDbType.VarChar);
            cmd.Parameters.Add("@AsignarHorario0       ", SqlDbType.VarChar);
            cmd.Parameters.Add("@colorh                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@impedirfichaje        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@resl_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@regsireloj            ", SqlDbType.VarChar);
            cmd.Parameters.Add("@mofi                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@unli_id               ", SqlDbType.Int);
            cmd.Parameters.Add("@gviaje                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@factor                ", SqlDbType.Decimal);
            cmd.Parameters.Add("@espe                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@espevispera           ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foespe                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foespevispera         ", SqlDbType.VarChar);
            cmd.Parameters.Add("@negp                  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foespes               ", SqlDbType.VarChar);
            cmd.Parameters.Add("@foespevisperas        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@sxe6                  ", SqlDbType.Decimal);
            cmd.Parameters.Add("@Calfesnoche_id        ", SqlDbType.Int);
            cmd.Parameters.Add("@ForCalfesnoche        ", SqlDbType.VarChar);
            cmd.Parameters.Add("@partes                ", SqlDbType.VarChar);
            cmd.Parameters.Add("@cpltarsim             ", SqlDbType.VarChar);
            cmd.Parameters.Add("@noelimsimar           ", SqlDbType.VarChar);
            cmd.Parameters.Add("@topehasta             ", SqlDbType.VarChar);
            cmd.Parameters.Add("@posicionensaldo       ", SqlDbType.Int);
            cmd.Parameters.Add("@pet_fechasanterioresalta  ", SqlDbType.VarChar);
            cmd.Parameters.Add("@tiposal               ", SqlDbType.VarChar);
            cmd.Parameters.Add("@incluprev             ", SqlDbType.VarChar);
            cmd.Parameters.Add("@poresolorh            ", SqlDbType.VarChar);
            cmd.Parameters.Add("@festivosrh            ", SqlDbType.VarChar);
            cmd.Parameters.Add("@modonegativo          ", SqlDbType.VarChar);
            cmd.Parameters.Add("@partesorden           ", SqlDbType.Int);
            cmd.Parameters.Add("@textreloj             ", SqlDbType.VarChar);

            cmd.Parameters["@id                    "].Value = R.Identificador;
            cmd.Parameters["@codigo                "].Value = R.Incidencia;
            cmd.Parameters["@nombre                "].Value = R.NombreIncidencia;
            cmd.Parameters["@cont                  "].Value = R.IncidenciaContinua;
            cmd.Parameters["@ec03                  "].Value = R.EfectoSaldo;
            cmd.Parameters["@eg01                  "].Value = R.EfectoNomina;
            cmd.Parameters["@HorasTOAbsentismo     "].Value = R.HorasTOAbsentismo;
            cmd.Parameters["@tope                  "].Value = R.TopeMaximo;
            cmd.Parameters["@tomi                  "].Value = R.TopeMinimo;
            cmd.Parameters["@maxi                  "].Value = R.MaximoHorasDia;
            cmd.Parameters["@rest_id               "].Value = R.RestoMaximo;
            cmd.Parameters["@gepo                  "].Value = R.GeneraTramos;
            cmd.Parameters["@tram                  "].Value = R.TramosApartir;
            cmd.Parameters["@lune                  "].Value = R.GeneLunes;
            cmd.Parameters["@mart                  "].Value = R.GeneMartes;
            cmd.Parameters["@mier                  "].Value = R.GeneMiercoles;
            cmd.Parameters["@juev                  "].Value = R.GeneJueves;
            cmd.Parameters["@vier                  "].Value = R.GeneViernes;
            cmd.Parameters["@saba                  "].Value = R.GeneSabado;
            cmd.Parameters["@domi                  "].Value = R.GeneDomingo;
            cmd.Parameters["@fest                  "].Value = R.GeneFestivo;
            cmd.Parameters["@desca                 "].Value = R.GeneDescanso;
            cmd.Parameters["@folu                  "].Value = R.FormulaLunes;
            cmd.Parameters["@foma                  "].Value = R.FormulaMartes;
            cmd.Parameters["@fomi                  "].Value = R.FormulaMiercoles;
            cmd.Parameters["@foju                  "].Value = R.FormulaJueves;
            cmd.Parameters["@fovi                  "].Value = R.FormulaViernes;
            cmd.Parameters["@fosa                  "].Value = R.FormulaSabadoConH;
            cmd.Parameters["@fodo                  "].Value = R.FormulaDomingoConH;
            cmd.Parameters["@fofe                  "].Value = R.FormulaFestivoConH;
            cmd.Parameters["@fods                  "].Value = R.FormulaDomingoSinH;
            cmd.Parameters["@fofs                  "].Value = R.FormulaFestivoSinH;
            cmd.Parameters["@fdsh                  "].Value = R.FormulaDescanso;

            if (R.Apa1 == DateTime.MinValue)
            {
                cmd.Parameters["@apa1                  "].Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters["@apa1                  "].Value = R.Apa1;
            }

            if (R.Apa2 == DateTime.MinValue)
            {
                cmd.Parameters["@apa2                  "].Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters["@apa2                  "].Value = R.Apa2;
            }

            cmd.Parameters["@res1_id               "].Value = R.RestoHastaMaximo;
            cmd.Parameters["@max1                  "].Value = R.MaximoHorasHasta;
            cmd.Parameters["@form                  "].Value = R.FormatoDS;
            cmd.Parameters["@foin                  "].Value = R.FormulaInicialNo0;
            cmd.Parameters["@rde1                  "].Value = R.Rde1;
            cmd.Parameters["@rde2                  "].Value = R.Rde2;
            cmd.Parameters["@rde3                  "].Value = R.Rde3;
            cmd.Parameters["@dupl_id               "].Value = R.Dupl;
            cmd.Parameters["@duva                  "].Value = R.ValorIncidencia1;
            cmd.Parameters["@miho                  "].Value = R.MinutosTrabajar;
            cmd.Parameters["@mire                  "].Value = R.RedondeoMinutos;
            cmd.Parameters["@foss                  "].Value = R.FormulaSabadoSinH;
            cmd.Parameters["@acum_id               "].Value = R.Acum;
            cmd.Parameters["@limi                  "].Value = R.Limi;
            cmd.Parameters["@acui_id               "].Value = R.Acui;
            cmd.Parameters["@noge                  "].Value = R.Noge;
            cmd.Parameters["@sige                  "].Value = R.Sige;
            cmd.Parameters["@coge                  "].Value = R.Coge;
            cmd.Parameters["@aph0                  "].Value = R.Aph0;
            cmd.Parameters["@aph1                  "].Value = R.Aph1;
            cmd.Parameters["@noho_id               "].Value = R.Noho;
            cmd.Parameters["@fonn                  "].Value = R.FormulaInicialSi0;
            cmd.Parameters["@rde4                  "].Value = R.Rde4;
            cmd.Parameters["@rde5                  "].Value = R.Rde5;
            cmd.Parameters["@rde6                  "].Value = R.Rde6;
            cmd.Parameters["@dese                  "].Value = R.FormatoDS;
            cmd.Parameters["@ndmm                  "].Value = R.Ndmm;
            cmd.Parameters["@sign                  "].Value = R.Sign;
            cmd.Parameters["@vapo                  "].Value = R.Vapo;
            cmd.Parameters["@dup2_id               "].Value = R.GeneIncidencia2;
            cmd.Parameters["@duv2                  "].Value = R.ValorIncidencia2;
            cmd.Parameters["@dup3_id               "].Value = R.GeneIncidencia3;
            cmd.Parameters["@duv3                  "].Value = R.ValorIncidencia3;
            cmd.Parameters["@dup4_id               "].Value = R.GeneIncidencia4;
            cmd.Parameters["@duv4                  "].Value = R.ValorIncidencia4;
            cmd.Parameters["@rde7                  "].Value = R.Rde7;
            cmd.Parameters["@rde8                  "].Value = R.Rde8;
            cmd.Parameters["@redo                  "].Value = R.Redo;
            cmd.Parameters["@pomo                  "].Value = R.Pomo;
            cmd.Parameters["@pore                  "].Value = R.Pore;
            cmd.Parameters["@acc1                  "].Value = R.Acc1;
            cmd.Parameters["@acv1                  "].Value = R.Acv1;
            cmd.Parameters["@acc2                  "].Value = R.Acc2;
            cmd.Parameters["@acv2                  "].Value = R.Acv2;
            cmd.Parameters["@aci2_id               "].Value = R.Aci2;
            cmd.Parameters["@acc3                  "].Value = R.Acc3;
            cmd.Parameters["@acv3                  "].Value = R.Acv3;
            cmd.Parameters["@aci3_id               "].Value = R.Aci3;
            cmd.Parameters["@acc4                  "].Value = R.Acc4;
            cmd.Parameters["@acv4                  "].Value = R.Acv4;
            cmd.Parameters["@aci4_id               "].Value = R.Aci4;
            cmd.Parameters["@copl_id               "].Value = R.Copl;
            cmd.Parameters["@fva1                  "].Value = R.Fva1;
            cmd.Parameters["@fva2_id               "].Value = R.Fva2;
            cmd.Parameters["@mva1                  "].Value = R.Mva1;
            cmd.Parameters["@mva2_id               "].Value = R.Mva2;
            cmd.Parameters["@fva3                  "].Value = R.Fva3;
            cmd.Parameters["@fva4_id               "].Value = R.Fva4;
            cmd.Parameters["@fva5_id               "].Value = R.Fva5;
            cmd.Parameters["@reca                  "].Value = R.Reca;
            cmd.Parameters["@acnu_id               "].Value = R.Acnu;
            cmd.Parameters["@linu                  "].Value = R.Linu;
            cmd.Parameters["@ainu_id               "].Value = R.Ainu;
            cmd.Parameters["@gmau                  "].Value = R.Gmau;
            cmd.Parameters["@sus2_id               "].Value = R.Sus2;
            cmd.Parameters["@fva6_id               "].Value = R.Fva6;
            cmd.Parameters["@pota                  "].Value = R.Pota;
            cmd.Parameters["@podi                  "].Value = R.Podi;
            cmd.Parameters["@psu1                  "].Value = R.Psu1;
            cmd.Parameters["@pos1                  "].Value = R.Pos1;
            cmd.Parameters["@psu2                  "].Value = R.Psu2;
            cmd.Parameters["@pos2                  "].Value = R.Pos2;
            cmd.Parameters["@tore_id               "].Value = R.Tore;
            cmd.Parameters["@fsit                  "].Value = R.Fsit;
            cmd.Parameters["@fva7_id               "].Value = R.Fva7;
            cmd.Parameters["@fsap                  "].Value = R.Fsap;
            cmd.Parameters["@gfes                  "].Value = R.Gfes;
            cmd.Parameters["@hcco                  "].Value = R.Hcco;
            cmd.Parameters["@lise                  "].Value = R.Lise;
            cmd.Parameters["@rlse_id               "].Value = R.Rlse;
            cmd.Parameters["@nogf                  "].Value = R.Nogf;
            cmd.Parameters["@npip                  "].Value = R.Npip;
            cmd.Parameters["@noci                  "].Value = R.Noci;
            cmd.Parameters["@pcpl                  "].Value = R.Pcpl;
            cmd.Parameters["@resp                  "].Value = R.Resp;
            cmd.Parameters["@negx                  "].Value = R.Negx;
            cmd.Parameters["@grab                  "].Value = R.Grab;
            cmd.Parameters["@imagen                "].Value = R.Imagen;
            cmd.Parameters["@pet_diasantelacion    "].Value = R.Pet_DiasAntelacion;
            cmd.Parameters["@pet_pedircantidad     "].Value = R.Pet_PedirCantidad;
            cmd.Parameters["@pet_cantrh            "].Value = R.Pet_PedirCantidadRH;
            cmd.Parameters["@pet_codigonomina      "].Value = R.Pet_CodigoNomina;
            cmd.Parameters["@pet_formaenlacenomina "].Value = R.Pet_FormaEnlaceNomina;
            cmd.Parameters["@pet_fechasanteriores  "].Value = R.Pet_FechasAnteriores;
            cmd.Parameters["@pet_topenaturallaboral"].Value = R.Pet_TopeNaturalLaboral;
            cmd.Parameters["@pet_turnoNoCp         "].Value = R.Pet_TurnoNoCp;
            cmd.Parameters["@pet_solopersonal      "].Value = R.Pet_SoloPersonal;
            cmd.Parameters["@pet_sincontrol        "].Value = R.Pet_SinControl;
            cmd.Parameters["@instalacion_id        "].Value = _mn.login_datos.instalacion_datos.IdInstalacion;
            cmd.Parameters["@instalacionemp_id     "].Value = _mn.login_datos.instalacion_datos.EmpresaEstad;
            cmd.Parameters["@instalacioncent_id    "].Value = _mn.login_datos.instalacion_datos.CentroEstad;
            cmd.Parameters["@instalaciongrup_id    "].Value = _mn.login_datos.instalacion_datos.GrupoEstad;
            cmd.Parameters["@puen                  "].Value = R.GenePuente;
            cmd.Parameters["@fpue1                 "].Value = R.FormulaPuenteConH;
            cmd.Parameters["@fpue2                 "].Value = R.FormulaPuenteSinH;
            cmd.Parameters["@fva8_id               "].Value = R.Fva8;
            cmd.Parameters["@fva9_id               "].Value = R.Fva9;
            cmd.Parameters["@revisarsicoinciden    "].Value = R.Revisarsicoinciden;
            cmd.Parameters["@nogenerasiviajeyhorario"].Value = R.Nogenerasiviajeyhorario;
            cmd.Parameters["@nogenerasiempresa     "].Value = R.Nogenerasiempresa;
            cmd.Parameters["@sinvalidarcambio_id   "].Value = R.SinvalidarcambioId;
            cmd.Parameters["@sinvalidarborre_id    "].Value = R.SinvalidarborreId;
            cmd.Parameters["@esaviso               "].Value = R.Esaviso;
            cmd.Parameters["@esfechascierre        "].Value = R.EsFechasCierre;
            cmd.Parameters["@MostrarHoraIniFin     "].Value = R.MostrarHoraIniFin;
            //cmd.Parameters["@NoCuentaDesde         "].Value = R.NoCuentaDesdeStr;
            //cmd.Parameters["@NoCuentaHasta         "].Value = R.NoCuentaHastaStr;
            cmd.Parameters["@GenerarEnFechasCierre "].Value = R.GenerarEnFechasCierre;
            cmd.Parameters["@EmailARespSiFicha     "].Value = R.EmailARespSiFicha;
            cmd.Parameters["@RegistroDisciplinario "].Value = R.RegistroDisciplinario;
            cmd.Parameters["@AbsentismoSuRe        "].Value = R.AbsentismoSuRe;
            cmd.Parameters["@DiferenciaUsuario     "].Value = R.DiferenciaUsuario;
            cmd.Parameters["@AvisarAlMes           "].Value = R.AvisarAlMes;
            cmd.Parameters["@NoErrorSiGenerada     "].Value = R.NoErrorSiGenerada;
            cmd.Parameters["@AsignarHorario0       "].Value = R.AsignarHorario0;
            cmd.Parameters["@colorh                "].Value = R.Colorh;
            cmd.Parameters["@impedirfichaje        "].Value = R.ImpedirFichaje;
            cmd.Parameters["@resl_id               "].Value = R.RestoAOtraId;
            cmd.Parameters["@regsireloj            "].Value = R.RegSiReloj;
            cmd.Parameters["@mofi                  "].Value = R.Mofi;
            cmd.Parameters["@unli_id               "].Value = R.Unli_id;
            cmd.Parameters["@gviaje                "].Value = R.Gviaje;
            cmd.Parameters["@factor                "].Value = R.Factor;
            cmd.Parameters["@espe                  "].Value = R.GeneEspecial;
            cmd.Parameters["@espevispera           "].Value = R.GeneEspecialVispera;
            cmd.Parameters["@foespe                "].Value = R.FormulaEspecial;
            cmd.Parameters["@foespes               "].Value = R.FormulaEspecialSinH;
            cmd.Parameters["@foespevispera         "].Value = R.FormulaEspecialVispera;
            cmd.Parameters["@foespevisperas        "].Value = R.FormulaEspecialVisperaSinH;
            cmd.Parameters["@Calfesnoche_id        "].Value = R.Calfesnoche_id;
            cmd.Parameters["@ForCalfesnoche        "].Value = R.ForCalfesnoche;

            if (string.IsNullOrEmpty(R.NoCuentaDesdeStr)) { R.NoCuentaDesdeStr = "NULL"; cmd.Parameters["@NoCuentaDesde         "].Value = DBNull.Value; }
            else { cmd.Parameters["@NoCuentaDesde         "].Value = R.NoCuentaDesdeStr; }
            if (string.IsNullOrEmpty(R.NoCuentaHastaStr)) { R.NoCuentaHastaStr = "NULL"; cmd.Parameters["@NoCuentaHasta         "].Value = DBNull.Value; }
            else { cmd.Parameters["@NoCuentaHasta         "].Value = R.NoCuentaHastaStr; }

            cmd.Parameters["@negp                  "].Value = R.Negp;
            cmd.Parameters["@sxe6                  "].Value = R.Sxe6;
            cmd.Parameters["@partes                "].Value = R.Partes;
            cmd.Parameters["@cpltarsim             "].Value = R.CompletarSiMarcajes;
            cmd.Parameters["@noelimsimar           "].Value = R.NoEliminarSiMarcajes;
            if (string.IsNullOrEmpty(R.TopeHastaStr)) { R.TopeHastaStr = "NULL"; cmd.Parameters["@topehasta             "].Value = DBNull.Value; }
            else { cmd.Parameters["@topehasta             "].Value = R.TopeHastaStr; }

            cmd.Parameters["@posicionensaldo       "].Value = R.PosicionEnSaldo;
            cmd.Parameters["@pet_fechasanterioresalta  "].Value = R.Pet_FechasAnterioresAlta;

            cmd.Parameters["@tiposal               "].Value = R.TipoSal;
            cmd.Parameters["@incluprev             "].Value = R.IncluPrev;
            cmd.Parameters["@poresolorh            "].Value = R.PoreSoloRH;
            cmd.Parameters["@festivosrh            "].Value = R.FestivosRH;
            cmd.Parameters["@modonegativo          "].Value = R.ModoNegativo;
            cmd.Parameters["@partesorden           "].Value = R.PartesOrden;
            cmd.Parameters["@textreloj             "].Value = R.TextReloj;
            Conexion.Open();
            cmd.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroincidencias = null;
            new MaestrosEnMemoria().CargaMaestro_Incidencias(_mn);
        }

        public List<Incidencias> ListaIncidencias(ManagerNomina _mn)
        {
            if (_mn.login_datos.maestroincidencias != null && _mn.login_datos.maestroincidencias.Count > 0) 
            {
                return _mn.login_datos.maestroincidencias;
            }

            List<Incidencias> LosTopes = new List<Incidencias>();
            string _s = "";
            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_incidencias.id, c_incidencias.codigo, c_incidencias.nombre, c_incidencias.pore, c_incidencias.imagen, c_incidencias.mofi, c_incidencias.unli_id, "+
                             "c_incidencias.pet_codigonomina,c_incidencias.partes, c_incidencias.cpltarsim, c_incidencias.noelimsimar, c_incidencias.topehasta, c_incidencias.poresolorh, "+
                             "c_incidencias.festivosrh,c_incidencias.modonegativo,isnull(c_incidencias.partesorden,0) partesorden " +
                      "from c_incidencias " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                        "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                        "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                        "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by nombre ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Incidencias ElTope = new Incidencias();
                        ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        ElTope.Incidencia = Convert.ToInt32(reader["codigo"]);
                        ElTope.NombreIncidencia = Convert.ToString(reader["nombre"]);
                        ElTope.Pore = Convert.ToString(reader["pore"]);
                        ElTope.PoreSoloRH = Convert.ToString(reader["poresolorh"]);
                        ElTope.FestivosRH = Convert.ToString(reader["festivosrh"]);
                        ElTope.ModoNegativo = Convert.ToString(reader["modonegativo"]);
                        ElTope.Imagen = Convert.ToString(reader["imagen"]);
                        ElTope.Mofi = Convert.ToString(reader["mofi"]);
                        ElTope.Unli_id = Convert.ToInt32(reader["unli_id"]);
                        ElTope.Pet_CodigoNomina = Convert.ToString(reader["Pet_CodigoNomina"]);
                        ElTope.Partes = Convert.ToString(reader["partes"]);
                        ElTope.CompletarSiMarcajes = Convert.ToString(reader["cpltarsim"]);
                        ElTope.NoEliminarSiMarcajes = Convert.ToString(reader["noelimsimar"]);
                        _s = Convert.ToString(reader["topehasta"]);
                        if (string.IsNullOrEmpty(_s)) { ElTope.TopeHastaStr = ""; } else { ElTope.TopeHasta = Convert.ToDateTime(_s); ElTope.TopeHastaStr = Convert.ToDateTime(_s).ToShortDateString(); }
                        ElTope.PartesOrden = Convert.ToInt32(reader["partesorden"]);
                        LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public List<Incidencias> ListaIncidencias(ManagerNomina _mn, string litwhere)
        {
            if (string.IsNullOrEmpty(litwhere))
            {
                if (_mn.login_datos.maestroincidencias != null && _mn.login_datos.maestroincidencias.Count > 0)
                {
                    return _mn.login_datos.maestroincidencias;
                }
                litwhere = "";
            }

            List<Incidencias> LosTopes = new List<Incidencias>();

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = comandoselect + " " +
                      "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                      litwhere +
                      "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                      "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                      "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                      "order by nombre ";

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Incidencias _este = this.MoverReaderAClase(reader);
                        if (_este != null)
                        {
                            LosTopes.Add(_este);
                        }

                        //Incidencias ElTope = new Incidencias();
                        //ElTope.Identificador = Convert.ToInt32(reader["id"]);
                        //ElTope.Incidencia = Convert.ToInt32(reader["codigo"]);
                        //ElTope.NombreIncidencia = Convert.ToString(reader["nombre"]);
                        //ElTope.Pore = Convert.ToString(reader["pore"]);
                        //ElTope.Imagen = Convert.ToString(reader["imagen"]);
                        //LosTopes.Add(ElTope);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return LosTopes;
        }

        public Incidencias Get_Incidencia(ManagerNomina _mn, int Identificador)
        {
            if (_mn.login_datos.maestroincidencias != null && _mn.login_datos.maestroincidencias.Count > 0)
            {
                return _mn.login_datos.maestroincidencias.Find(x => x.Identificador == Identificador);
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " +
                             "where id = '" + Identificador + "' " +
                             "and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' ";
            Incidencias R = new Incidencias();

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        R = this.MoverReaderAClase(reader);
                    }

                    reader.Close();
                }
                connection.Close();
            }
            return R;
        }

        public string BuscaDescripcionIncidencia(ManagerNomina _mn, List<Incidencias> EnEstaLista, int Codigo)
        {
            string descripcion = "";

            if (Codigo == 0)
            {
                return descripcion;
            }

            Incidencias _esta = EnEstaLista.Find(x => x.Incidencia == Codigo);
            if (_esta != null)
            {
                return _esta.NombreIncidencia;
            }

            return descripcion;
        }

        public int ComprobarCodigo(ManagerNomina _mn, int Codigo, int Identificador)
        {
            int DatosError = 0;  // 0=ok  1=se repite codigo

            string _condicion = "";
            if (Identificador == -1)
            {
                // Alta
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_incidencias.codigo = '" + Codigo + "'";
            }
            else
            {
                _condicion = "where instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "and c_incidencias.codigo = '" + Codigo + "' and c_incidencias.id <> '" + Identificador + "'";
            }

            string Comando = "";
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;

            Comando = "select c_incidencias.codigo " +
                      "from c_incidencias " + _condicion;

            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int _Codigo = Convert.ToInt32(reader["codigo"]);

                        if (Codigo == _Codigo)
                        {
                            DatosError = 1; //Se repite el codigo
                        }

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

            Comando = "select c_incidencias.nombre " +
                      "from c_incidencias " + _condicion;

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

        public string BorrarMaestroIncidencias(ManagerNomina _mn, int Identificador)
        {
            TablasBorres _este = new TablasBorres();
            string _rdo1 = _este.BorrePrevio(_mn, "c_incidencias", Identificador);
            if (string.IsNullOrEmpty(_rdo1) == false)
            {
                return _rdo1;
            }

            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = "delete from c_incidencias " +
                             "where id = '" + Identificador + "' and instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "'";

            SqlConnection Conexion = new SqlConnection(Conecta);
            Conexion.Open();
            SqlCommand EstaInst = new SqlCommand(Comando, Conexion);
            EstaInst.ExecuteNonQuery();
            Conexion.Close();

            _mn.login_datos.maestroincidencias = null;
            new MaestrosEnMemoria().CargaMaestro_Incidencias(_mn);

            return "";
        }

        public Incidencias MoverReaderAClase(SqlDataReader reader)
        {
            string _s = "";

            Incidencias R = new Incidencias();

            R.Identificador = Convert.ToInt32(reader["id"]);
            R.Incidencia = Convert.ToInt32(reader["codigo"]);
            R.Codigo = Convert.ToString(reader["codigo"]);

            R.NombreIncidencia = Convert.ToString(reader["nombre"]);
            R.CodigoYNombre = R.Incidencia.ToString("0000") + " - " + R.NombreIncidencia;
            R.IncidenciaContinua = Convert.ToString(reader["cont"]);
            R.EfectoSaldo = Convert.ToString(reader["ec03"]);
            R.EfectoNomina = Convert.ToString(reader["eg01"]);
            R.HorasTOAbsentismo = Convert.ToInt32(reader["HorasTOAbsentismo"]);

            R.TopeMaximoStr = Convert.ToString(reader["tope"]);

            _s = Convert.ToString(reader["tope"]);
            if (string.IsNullOrEmpty(_s)) { R.TopeMaximo = 0; } else { R.TopeMaximo = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["tomi"]);
            if (string.IsNullOrEmpty(_s)) { R.TopeMinimo = 0; } else { R.TopeMinimo = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            _s = Convert.ToString(reader["maxi"]);
            if (string.IsNullOrEmpty(_s)) { R.MaximoHorasDia = 0; } else { R.MaximoHorasDia = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["rest_id"]);
            if (string.IsNullOrEmpty(_s)) { R.RestoMaximo = 0; } else { R.RestoMaximo = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["gepo"]);
            if (string.IsNullOrEmpty(_s)) { R.GeneraTramos = 0; } else { R.GeneraTramos = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["tram"]);
            if (string.IsNullOrEmpty(_s)) { R.TramosApartir = 0; } else { R.TramosApartir = Convert.ToInt32(_s); }

            R.GeneLunes = Convert.ToString(reader["lune"]);
            R.GeneMartes = Convert.ToString(reader["mart"]);
            R.GeneMiercoles = Convert.ToString(reader["mier"]);
            R.GeneJueves = Convert.ToString(reader["juev"]);
            R.GeneViernes = Convert.ToString(reader["vier"]);
            R.GeneSabado = Convert.ToString(reader["saba"]);
            R.GeneDomingo = Convert.ToString(reader["domi"]);
            R.GeneFestivo = Convert.ToString(reader["fest"]);
            R.GeneDescanso = Convert.ToString(reader["desca"]);
            R.FormulaLunes = Convert.ToString(reader["folu"]);
            R.FormulaMartes = Convert.ToString(reader["foma"]);
            R.FormulaMiercoles = Convert.ToString(reader["fomi"]);
            R.FormulaJueves = Convert.ToString(reader["foju"]);
            R.FormulaViernes = Convert.ToString(reader["fovi"]);
            R.FormulaSabadoConH = Convert.ToString(reader["fosa"]);
            R.FormulaDomingoConH = Convert.ToString(reader["fodo"]);
            R.FormulaFestivoConH = Convert.ToString(reader["fofe"]);
            R.FormulaDomingoSinH = Convert.ToString(reader["fods"]);
            R.FormulaFestivoSinH = Convert.ToString(reader["fofs"]);
            R.FormulaDescanso = Convert.ToString(reader["fdsh"]);

            _s = Convert.ToString(reader["apa1"]);
            if (string.IsNullOrEmpty(_s)) { R.Apa1Str = ""; } else { R.Apa1 = Convert.ToDateTime(_s); R.Apa1Str = Convert.ToDateTime(_s).ToString("HH:mm"); }

            _s = Convert.ToString(reader["apa2"]);
            if (string.IsNullOrEmpty(_s)) { R.Apa2Str = ""; } else { R.Apa2 = Convert.ToDateTime(_s); R.Apa2Str = Convert.ToDateTime(_s).ToString("HH:mm"); }

            _s = Convert.ToString(reader["res1_id"]);
            if (string.IsNullOrEmpty(_s)) { R.RestoHastaMaximo = 0; } else { R.RestoHastaMaximo = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["max1"]);
            if (string.IsNullOrEmpty(_s)) { R.MaximoHorasHasta = 0; } else { R.MaximoHorasHasta = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            R.FormatoDS = Convert.ToString(reader["dese"]);
            R.FormulaInicialNo0 = Convert.ToString(reader["foin"]);

            _s = Convert.ToString(reader["rde1"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde1 = 0; } else { R.Rde1 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            _s = Convert.ToString(reader["rde2"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde2 = 0; } else { R.Rde2 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            _s = Convert.ToString(reader["rde3"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde3 = 0; } else { R.Rde3 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["dupl_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Dupl = 0; } else { R.Dupl = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["duva"]);
            if (string.IsNullOrEmpty(_s)) { R.ValorIncidencia1 = 0; } else { R.ValorIncidencia1 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["miho"]);
            if (string.IsNullOrEmpty(_s)) { R.MinutosTrabajar = 0; } else { R.MinutosTrabajar = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["mire"]);
            if (string.IsNullOrEmpty(_s)) { R.RedondeoMinutos = 0; } else { R.RedondeoMinutos = Convert.ToInt32(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            R.FormulaSabadoSinH = Convert.ToString(reader["foss"]);

            _s = Convert.ToString(reader["acum_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Acum = 0; } else { R.Acum = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["limi"]);
            if (string.IsNullOrEmpty(_s)) { R.Limi = 0; } else { R.Limi = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["acui_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Acui = 0; } else { R.Acui = Convert.ToInt32(_s); }

            R.Noge = Convert.ToString(reader["noge"]);
            R.Sige = Convert.ToString(reader["sige"]);
            R.Coge = Convert.ToString(reader["coge"]);
            R.Aph0 = Convert.ToString(reader["aph0"]);
            R.Aph1 = Convert.ToString(reader["aph1"]);

            _s = Convert.ToString(reader["noho_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Noho = 0; } else { R.Noho = Convert.ToInt32(_s); }
            R.FormulaInicialSi0 = Convert.ToString(reader["fonn"]);

            _s = Convert.ToString(reader["rde4"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde4 = 0; } else { R.Rde4 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            _s = Convert.ToString(reader["rde5"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde5 = 0; } else { R.Rde5 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            _s = Convert.ToString(reader["rde6"]);
            if (string.IsNullOrEmpty(_s)) { R.Rde6 = 0; } else { R.Rde6 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            R.FormatoDS = Convert.ToString(reader["dese"]);
            R.Ndmm = Convert.ToString(reader["ndmm"]);
            R.Sign = Convert.ToString(reader["sign"]);

            _s = Convert.ToString(reader["vapo"]);
            if (string.IsNullOrEmpty(_s)) { R.Vapo = 0; } else { R.Vapo = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["dup2_id"]);
            if (string.IsNullOrEmpty(_s)) { R.GeneIncidencia2 = 0; } else { R.GeneIncidencia2 = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["duv2"]);
            if (string.IsNullOrEmpty(_s)) { R.ValorIncidencia2 = 0; } else { R.ValorIncidencia2 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["dup3_id"]);
            if (string.IsNullOrEmpty(_s)) { R.GeneIncidencia3 = 0; } else { R.GeneIncidencia3 = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["duv3"]);
            if (string.IsNullOrEmpty(_s)) { R.ValorIncidencia3 = 0; } else { R.ValorIncidencia3 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }


            _s = Convert.ToString(reader["dup4_id"]);
            if (string.IsNullOrEmpty(_s)) { R.GeneIncidencia4 = 0; } else { R.GeneIncidencia4 = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["duv4"]);
            if (string.IsNullOrEmpty(_s)) { R.ValorIncidencia4 = 0; } else { R.ValorIncidencia4 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            R.Rde7 = Convert.ToString(reader["rde7"]);
            R.Rde8 = Convert.ToString(reader["rde8"]);

            _s = Convert.ToString(reader["redo"]);
            if (string.IsNullOrEmpty(_s)) { R.Redo = 0; } else { R.Redo = Convert.ToInt32(_s); }

            R.Pomo = Convert.ToString(reader["pomo"]);
            R.Pore = Convert.ToString(reader["pore"]);
            R.PoreSoloRH = Convert.ToString(reader["poresolorh"]);
            R.FestivosRH = Convert.ToString(reader["festivosrh"]);
            R.ModoNegativo = Convert.ToString(reader["modonegativo"]);
            R.Acc1 = Convert.ToString(reader["acc1"]);

            _s = Convert.ToString(reader["acv1"]);
            if (string.IsNullOrEmpty(_s)) { R.Acv1 = 0; } else { R.Acv1 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }
            R.Acc2 = Convert.ToString(reader["acc2"]);

            _s = Convert.ToString(reader["acv2"]);
            if (string.IsNullOrEmpty(_s)) { R.Acv2 = 0; } else { R.Acv2 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["aci2_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Aci2 = 0; } else { R.Aci2 = Convert.ToInt32(_s); }
            R.Acc3 = Convert.ToString(reader["acc3"]);

            _s = Convert.ToString(reader["acv3"]);
            if (string.IsNullOrEmpty(_s)) { R.Acv3 = 0; } else { R.Acv3 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["aci3_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Aci3 = 0; } else { R.Aci3 = Convert.ToInt32(_s); }

            R.Acc4 = Convert.ToString(reader["acc4"]);
            _s = Convert.ToString(reader["acv4"]);
            if (string.IsNullOrEmpty(_s)) { R.Acv4 = 0; } else { R.Acv4 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["aci4_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Aci4 = 0; } else { R.Aci4 = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["copl_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Copl = 0; } else { R.Copl = Convert.ToInt32(_s); }

            R.Fva1 = Convert.ToString(reader["fva1"]);

            _s = Convert.ToString(reader["fva2_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Fva2 = 0; } else { R.Fva2 = Convert.ToInt32(_s); }

            R.Mva1 = Convert.ToString(reader["mva1"]);

            _s = Convert.ToString(reader["mva2_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Mva2 = 0; } else { R.Mva2 = Convert.ToInt32(_s); }

            R.Fva3 = Convert.ToString(reader["fva3"]);

            _s = Convert.ToString(reader["fva4_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Fva4 = 0; } else { R.Fva4 = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["fva5_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Fva5 = 0; } else { R.Fva5 = Convert.ToInt32(_s); }

            R.Reca = Convert.ToString(reader["reca"]);

            _s = Convert.ToString(reader["acnu_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Acnu = 0; } else { R.Acnu = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["linu"]);
            if (string.IsNullOrEmpty(_s)) { R.Linu = 0; } else { R.Linu = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["ainu_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Ainu = 0; } else { R.Ainu = Convert.ToInt32(_s); }

            R.Gmau = Convert.ToString(reader["gmau"]);

            _s = Convert.ToString(reader["sus2_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Sus2 = 0; } else { R.Sus2 = Convert.ToInt32(_s); }

            _s = Convert.ToString(reader["fva6_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Fva6 = 0; } else { R.Fva6 = Convert.ToInt32(_s); }

            R.Pota = Convert.ToString(reader["pota"]);
            R.Podi = Convert.ToString(reader["podi"]);

            _s = Convert.ToString(reader["psu1"]);
            if (string.IsNullOrEmpty(_s)) { R.Psu1 = 0; } else { R.Psu1 = Convert.ToInt32(_s); }
            R.Pos1 = Convert.ToString(reader["pos1"]);

            _s = Convert.ToString(reader["psu2"]);
            if (string.IsNullOrEmpty(_s)) { R.Psu2 = 0; } else { R.Psu2 = Convert.ToInt32(_s); }
            R.Pos2 = Convert.ToString(reader["pos2"]);

            _s = Convert.ToString(reader["tore_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Tore = 0; } else { R.Tore = Convert.ToInt32(_s); }

            R.Fsit = Convert.ToString(reader["fsit"]);

            _s = Convert.ToString(reader["fva7_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Fva7 = 0; } else { R.Fva7 = Convert.ToInt32(_s); }

            R.Fsap = Convert.ToString(reader["fsap"]);
            R.Gfes = Convert.ToString(reader["gfes"]);

            _s = Convert.ToString(reader["hcco"]);
            if (string.IsNullOrEmpty(_s)) { R.Hcco = 0; } else { R.Hcco = Convert.ToInt32(_s); }
            _s = Convert.ToString(reader["lise"]);
            if (string.IsNullOrEmpty(_s)) { R.Lise = 0; } else { R.Lise = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["rlse_id"]);
            if (string.IsNullOrEmpty(_s)) { R.Rlse = 0; } else { R.Rlse = Convert.ToInt32(_s); }

            R.Nogf = Convert.ToString(reader["nogf"]);
            R.Npip = Convert.ToString(reader["npip"]);
            R.Noci = Convert.ToString(reader["noci"]);
            R.Pcpl = Convert.ToString(reader["pcpl"]);
            R.Resp = Convert.ToString(reader["resp"]);
            R.Negx = Convert.ToString(reader["negx"]);
            R.Grab = Convert.ToString(reader["grab"]);
            R.Imagen = Convert.ToString(reader["imagen"]);

            R.Pet_DiasAntelacion = Convert.ToInt32(reader["pet_diasantelacion"]);
            R.Pet_PedirCantidad = Convert.ToString(reader["pet_pedircantidad"]);
            R.Pet_PedirCantidadRH = Convert.ToString(reader["pet_cantrh"]);
            R.Pet_CodigoNomina = Convert.ToString(reader["pet_codigonomina"]);
            R.Pet_FormaEnlaceNomina = Convert.ToString(reader["pet_formaenlacenomina"]);
            R.Pet_FechasAnteriores = Convert.ToString(reader["pet_fechasanteriores"]);
            R.Pet_TopeNaturalLaboral = Convert.ToString(reader["pet_topenaturallaboral"]);
            R.Pet_TurnoNoCp = Convert.ToString(reader["pet_turnoNoCp"]);
            R.Pet_SoloPersonal = Convert.ToString(reader["pet_solopersonal"]);
            R.Pet_SinControl = Convert.ToString(reader["pet_sincontrol"]);
            R.Pet_FechasAnterioresAlta = Convert.ToString(reader["pet_fechasanterioresalta"]);

            R.Instalacion = Convert.ToInt32(reader["instalacion_id"]);
            R.InstalacionEmp = Convert.ToInt32(reader["instalacionemp_id"]);
            R.InstalacionCent = Convert.ToInt32(reader["instalacioncent_id"]);
            R.InstalacionGrup = Convert.ToInt32(reader["instalaciongrup_id"]);

            R.GenePuente = Convert.ToString(reader["puen"]);
            R.FormulaPuenteConH = Convert.ToString(reader["fpue1"]);
            R.FormulaPuenteSinH = Convert.ToString(reader["fpue2"]);
            R.Fva8 = reader["fva8_id"] != DBNull.Value ? Convert.ToInt32(reader["fva8_id"]) : -1;
            R.Revisarsicoinciden = Convert.ToString(reader["revisarsicoinciden"]);
            R.Nogenerasiviajeyhorario = Convert.ToString(reader["nogenerasiviajeyhorario"]);
            R.Nogenerasiempresa = Convert.ToString(reader["nogenerasiempresa"]);
            R.SinvalidarcambioId = Convert.ToString(reader["sinvalidarcambio_id"]);
            R.SinvalidarborreId = Convert.ToString(reader["sinvalidarborre_id"]);
            R.Esaviso = Convert.ToString(reader["esaviso"]);
            R.EsFechasCierre = Convert.ToString(reader["esfechascierre"]);
            R.MostrarHoraIniFin = Convert.ToString(reader["MostrarHoraIniFin"]);
            //R.NoCuentaDesdeStr = Convert.ToString(reader["NoCuentaDesde"]);
            //R.NoCuentaHastaStr = Convert.ToString(reader["NoCuentaHasta"]);
            R.GenerarEnFechasCierre = Convert.ToString(reader["GenerarEnFechasCierre"]);
            R.Fva9 = reader["fva9_id"] != DBNull.Value ? Convert.ToInt32(reader["fva9_id"]) : -1;
            R.EmailARespSiFicha = Convert.ToString(reader["EmailARespSiFicha"]);
            R.RegistroDisciplinario = Convert.ToString(reader["RegistroDisciplinario"]);
            R.AbsentismoSuRe = Convert.ToString(reader["AbsentismoSuRe"]);
            R.DiferenciaUsuario = Convert.ToString(reader["DiferenciaUsuario"]);
            R.AvisarAlMes = Convert.ToInt32(reader["AvisarAlMes"]);
            R.NoErrorSiGenerada = Convert.ToString(reader["NoErrorSiGenerada"]);
            R.AsignarHorario0 = Convert.ToString(reader["AsignarHorario0"]);
            R.Colorh = Convert.ToString(reader["Colorh"]);
            if (R.Colorh == "" || R.Colorh == null || R.Colorh == "#ffffff") { R.Colorh = "#81f781"; }
            R.ImpedirFichaje = Convert.ToString(reader["impedirfichaje"]);
            R.RestoAOtraId = Convert.ToInt32(reader["resl_id"]);
            R.RegSiReloj = Convert.ToString(reader["regsireloj"]);
            R.Mofi = Convert.ToString(reader["mofi"]);
            R.Unli_id = Convert.ToInt32(reader["unli_id"]);
            R.Gviaje = Convert.ToString(reader["gviaje"]);
            _s = Convert.ToString(reader["factor"]);
            if (string.IsNullOrEmpty(_s)) { R.Factor = 0; } else { R.Factor = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            _s = Convert.ToString(reader["NoCuentaDesde"]);
            if (string.IsNullOrEmpty(_s)) { R.NoCuentaDesdeStr = ""; } else { R.NoCuentaDesde = Convert.ToDateTime(_s); R.NoCuentaDesdeStr = Convert.ToDateTime(_s).ToShortDateString(); }
            _s = Convert.ToString(reader["NoCuentaHasta"]);
            if (string.IsNullOrEmpty(_s)) { R.NoCuentaHastaStr = ""; } else { R.NoCuentaHasta = Convert.ToDateTime(_s); R.NoCuentaHastaStr = Convert.ToDateTime(_s).ToShortDateString(); }

            R.GeneEspecial = Convert.ToString(reader["espe"]);
            R.FormulaEspecial = Convert.ToString(reader["foespe"]);
            R.FormulaEspecialSinH = Convert.ToString(reader["foespes"]);

            R.GeneEspecialVispera = Convert.ToString(reader["espevispera"]);
            R.FormulaEspecialVispera = Convert.ToString(reader["foespevispera"]);
            R.FormulaEspecialVisperaSinH = Convert.ToString(reader["foespevisperas"]);

            R.Negp = Convert.ToString(reader["negp"]);

            _s = Convert.ToString(reader["sxe6"]);
            if (string.IsNullOrEmpty(_s)) { R.Sxe6 = 0; } else { R.Sxe6 = Convert.ToDecimal(_s.Replace(",", "."), CultureInfo.InvariantCulture); }

            R.Calfesnoche_id = Convert.ToInt32(reader["Calfesnoche_id"]);
            R.ForCalfesnoche = Convert.ToString(reader["ForCalfesnoche"]);
            R.Partes = Convert.ToString(reader["partes"]);
            R.CompletarSiMarcajes = Convert.ToString(reader["cpltarsim"]);
            R.NoEliminarSiMarcajes = Convert.ToString(reader["noelimsimar"]);
            _s = Convert.ToString(reader["topehasta"]);
            if (string.IsNullOrEmpty(_s)) { R.TopeHastaStr = ""; } else { R.TopeHasta = Convert.ToDateTime(_s); R.TopeHastaStr = Convert.ToDateTime(_s).ToShortDateString(); }

            _s = Convert.ToString(reader["posicionensaldo"]);
            if (string.IsNullOrEmpty(_s)) { R.PosicionEnSaldo = 0; } else { R.PosicionEnSaldo = Convert.ToInt32(_s); }

            R.TipoSal = Convert.ToString(reader["tiposal"]);
            R.IncluPrev = Convert.ToString(reader["incluprev"]);
            R.PartesOrden = Convert.ToInt32(reader["partesorden"]);
            R.TextReloj = Convert.ToString(reader["textreloj"]);
            return R;
        }

        public List<Incidencias> Get_ListaIncidenciasFichaTrabajador(ManagerNomina _mn, int Identificador, int Codigo)
        {
            List<Incidencias> _listai = new Incidencias().Get_ListaIncidencias(_mn, -1, -1);
            List<Incidencias> _rdo = this.ClonaListaIncidencias(_listai);
            if (_mn.login_datos.instalacion_datos.IdInstalacion == 116) // Matrici pestaña Otros Ficha Trabajador
            {
                if (_rdo != null)
                {
                    _rdo.RemoveAll(x => x.Codigo == "66" ||
                                        x.Codigo == "76" ||
                                        x.Codigo == "77" ||
                                        x.Codigo == "78" ||
                                        x.Codigo == "80");
                }
                return _rdo;
            }
            else
            {
                return _listai;
            }
        }

        public List<Incidencias> Get_ListaIncidencias(ManagerNomina _mn, int Identificador, int Codigo)
        {
            if (_mn.login_datos.maestroincidencias != null && _mn.login_datos.maestroincidencias.Count > 0)
            {
                if (Identificador > 0)
                {
                    return _mn.login_datos.maestroincidencias.FindAll(x => x.Identificador == Identificador);
                }
                else
                {
                    if (Codigo >= 0)
                    {
                        return _mn.login_datos.maestroincidencias.FindAll(x => x.Incidencia == Codigo);
                    }
                    else
                    {
                        return _mn.login_datos.maestroincidencias;
                    }
                }
            }

            string litwheremontado = " where c_incidencias.instalacion_id = '" + _mn.login_datos.instalacion_datos.IdInstalacion + "' ";
            if (Identificador > 0)
            {
                litwheremontado = litwheremontado + " and c_incidencias.id = '" + Identificador + "' ";
            }
            if (Codigo > 0)
            {
                litwheremontado = litwheremontado + " and c_incidencias.codigo = '" + Codigo + "' ";
            }

            List<Incidencias> listaincidencias = new List<Incidencias>();
            string Conecta = _mn.login_datos.instalacion_datos.Conexion;
            string Comando = comandoselect + " " + litwheremontado + " " +
                             "and instalacionemp_id  = '" + _mn.login_datos.instalacion_datos.EmpresaEstad + "' " +
                             "and instalacioncent_id = '" + _mn.login_datos.instalacion_datos.CentroEstad + "' " +
                             "and instalaciongrup_id = '" + _mn.login_datos.instalacion_datos.GrupoEstad + "' " +
                             "order by c_incidencias.codigo ";
            Incidencias R = new Incidencias();
            using (SqlConnection connection = new SqlConnection(Conecta))
            {
                connection.Open();
                SqlCommand select = new SqlCommand(Comando, connection);
                SqlDataReader reader = select.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Incidencias _este = this.MoverReaderAClase(reader);
                        if (_este != null)
                        {
                            listaincidencias.Add(_este);
                        }
                    }
                    reader.Close();
                }
                connection.Close();
            }
            return listaincidencias;
        }

        public Incidencias ClonaIncidencia(Incidencias _este)
        {
            if (_este == null)
            {
                return null;
            }

            Incidencias _rdo = new Incidencias();
            _rdo.Identificador = _este.Identificador;
            _rdo.Incidencia = _este.Incidencia;
            _rdo.NombreIncidencia = _este.NombreIncidencia;
            _rdo.Codigo = _este.Codigo;
            _rdo.IncidenciaContinua = _este.IncidenciaContinua;
            _rdo.EfectoSaldo = _este.EfectoSaldo;
            _rdo.EfectoNomina = _este.EfectoNomina;
            _rdo.TopeMaximo = _este.TopeMaximo;
            _rdo.TopeMaximoStr = _este.TopeMaximoStr;
            _rdo.TopeMinimo = _este.TopeMinimo;
            _rdo.MaximoHorasDia = _este.MaximoHorasDia;
            _rdo.RestoMaximo = _este.RestoMaximo;
            _rdo.GeneraTramos = _este.GeneraTramos;
            _rdo.TramosApartir = _este.TramosApartir;
            _rdo.GeneLunes = _este.GeneLunes;
            _rdo.FormulaLunes = _este.FormulaLunes;
            _rdo.GeneMartes = _este.GeneMartes;
            _rdo.FormulaMartes = _este.FormulaMartes;
            _rdo.GeneMiercoles = _este.GeneMiercoles;
            _rdo.FormulaMiercoles = _este.FormulaMiercoles;
            _rdo.GeneJueves = _este.GeneJueves;
            _rdo.FormulaJueves = _este.FormulaJueves;
            _rdo.GeneViernes = _este.GeneViernes;
            _rdo.FormulaViernes = _este.FormulaViernes;
            _rdo.GeneSabado = _este.GeneSabado;
            _rdo.FormulaSabadoConH = _este.FormulaSabadoConH;
            _rdo.FormulaSabadoSinH = _este.FormulaSabadoSinH;
            _rdo.GeneDomingo = _este.GeneDomingo;
            _rdo.FormulaDomingoConH = _este.FormulaDomingoConH;
            _rdo.FormulaDomingoSinH = _este.FormulaDomingoSinH;
            _rdo.GeneFestivo = _este.GeneFestivo;
            _rdo.FormulaFestivoConH = _este.FormulaFestivoConH;
            _rdo.FormulaFestivoSinH = _este.FormulaFestivoSinH;
            _rdo.GeneDescanso = _este.GeneDescanso;
            _rdo.FormulaDescanso = _este.FormulaDescanso;
            _rdo.Apa1 = _este.Apa1;
            _rdo.Apa1Str = _este.Apa1Str;
            _rdo.Apa2 = _este.Apa2;
            _rdo.Apa2Str = _este.Apa2Str;
            _rdo.RestoHastaMaximo = _este.RestoHastaMaximo;
            _rdo.MaximoHorasHasta = _este.MaximoHorasHasta;
            _rdo.FormulaInicialNo0 = _este.FormulaInicialNo0;
            _rdo.FormulaInicialSi0 = _este.FormulaInicialSi0;
            _rdo.FormatoDS = _este.FormatoDS;
            _rdo.Rde1 = _este.Rde1;
            _rdo.Rde2 = _este.Rde2;
            _rdo.Rde3 = _este.Rde3;
            _rdo.Rde7 = _este.Rde7;
            _rdo.Rde4 = _este.Rde4;
            _rdo.Rde5 = _este.Rde5;
            _rdo.Rde6 = _este.Rde6;
            _rdo.Rde8 = _este.Rde8;
            _rdo.Dupl = _este.Dupl;
            _rdo.ValorIncidencia1 = _este.ValorIncidencia1;
            _rdo.GeneIncidencia2 = _este.GeneIncidencia2;
            _rdo.ValorIncidencia2 = _este.ValorIncidencia2;
            _rdo.GeneIncidencia3 = _este.GeneIncidencia3;
            _rdo.ValorIncidencia3 = _este.ValorIncidencia3;
            _rdo.GeneIncidencia4 = _este.GeneIncidencia4;
            _rdo.ValorIncidencia4 = _este.ValorIncidencia4;
            _rdo.RedondeoMinutos = _este.RedondeoMinutos;
            _rdo.MinutosTrabajar = _este.MinutosTrabajar;
            _rdo.Acum = _este.Acum;
            _rdo.Limi = _este.Limi;
            _rdo.Acc1 = _este.Acc1;
            _rdo.Acv1 = _este.Acv1;
            _rdo.Acui = _este.Acui;
            _rdo.Acc2 = _este.Acc2;
            _rdo.Acv2 = _este.Acv2;
            _rdo.Aci2 = _este.Aci2;
            _rdo.Acc3 = _este.Acc3;
            _rdo.Acv3 = _este.Acv3;
            _rdo.Aci3 = _este.Aci3;
            _rdo.Acc4 = _este.Acc4;
            _rdo.Acv4 = _este.Acv4;
            _rdo.Aci4 = _este.Aci4;
            _rdo.Noge = _este.Noge;
            _rdo.Sige = _este.Sige;
            _rdo.Coge = _este.Coge;
            _rdo.Aph1 = _este.Aph1;
            _rdo.Aph0 = _este.Aph0;
            _rdo.Noho = _este.Noho;
            _rdo.Dese = _este.Dese;
            _rdo.Ndmm = _este.Ndmm;
            _rdo.Sign = _este.Sign;
            _rdo.Vapo = _este.Vapo;
            _rdo.Redo = _este.Redo;
            _rdo.Pomo = _este.Pomo;
            _rdo.Pore = _este.Pore;
            _rdo.Copl = _este.Copl;
            _rdo.Fva1 = _este.Fva1;
            _rdo.Fva2 = _este.Fva2;
            _rdo.Mva1 = _este.Mva1;
            _rdo.Mva2 = _este.Mva2;
            _rdo.Fva3 = _este.Fva3;
            _rdo.Fva4 = _este.Fva4;
            _rdo.Fva5 = _este.Fva5;
            _rdo.Reca = _este.Reca;
            _rdo.Acnu = _este.Acnu;
            _rdo.Linu = _este.Linu;
            _rdo.Ainu = _este.Ainu;
            _rdo.Gmau = _este.Gmau;
            _rdo.Gfes = _este.Gfes;
            _rdo.Sus2 = _este.Sus2;
            _rdo.Fva6 = _este.Fva6;
            _rdo.Fva7 = _este.Fva7;
            _rdo.Pota = _este.Pota;
            _rdo.Podi = _este.Podi;
            _rdo.Psu1 = _este.Psu1;
            _rdo.Pos1 = _este.Pos1;
            _rdo.Psu2 = _este.Psu2;
            _rdo.Pos2 = _este.Pos2;
            _rdo.Tore = _este.Tore;
            _rdo.Fsit = _este.Fsit;
            _rdo.Fsap = _este.Fsap;
            _rdo.Hcco = _este.Hcco;
            _rdo.Lise = _este.Lise;
            _rdo.Rlse = _este.Rlse;
            _rdo.Nogf = _este.Nogf;
            _rdo.Npip = _este.Npip;
            _rdo.Noci = _este.Noci;
            _rdo.Pcpl = _este.Pcpl;
            _rdo.Resp = _este.Resp;
            _rdo.Negx = _este.Negx;
            _rdo.Grab = _este.Grab;
            _rdo.Imagen = _este.Imagen;
            _rdo.Pet_DiasAntelacion = _este.Pet_DiasAntelacion;
            _rdo.Pet_PedirCantidad = _este.Pet_PedirCantidad;
            _rdo.Pet_PedirCantidadRH = _este.Pet_PedirCantidadRH;
            _rdo.Pet_CodigoNomina = _este.Pet_CodigoNomina;
            _rdo.Pet_FormaEnlaceNomina = _este.Pet_FormaEnlaceNomina;
            _rdo.Pet_FechasAnteriores = _este.Pet_FechasAnteriores;
            _rdo.Pet_TopeNaturalLaboral = _este.Pet_TopeNaturalLaboral;
            _rdo.Pet_TurnoNoCp = _este.Pet_TurnoNoCp;
            _rdo.Pet_SoloPersonal = _este.Pet_SoloPersonal;
            _rdo.Pet_SinControl = _este.Pet_SinControl;
            _rdo.Instalacion = _este.Instalacion;
            _rdo.InstalacionEmp = _este.InstalacionEmp;
            _rdo.InstalacionCent = _este.InstalacionCent;
            _rdo.InstalacionGrup = _este.InstalacionGrup;
            _rdo.CodigoYNombre = _este.CodigoYNombre;
            _rdo.GenePuente = _este.GenePuente;
            _rdo.FormulaPuenteConH = _este.FormulaPuenteConH;
            _rdo.FormulaPuenteSinH = _este.FormulaPuenteSinH;
            _rdo.Fva8 = _este.Fva8;
            _rdo.Fva9 = _este.Fva9;
            _rdo.Revisarsicoinciden = _este.Revisarsicoinciden;
            _rdo.Nogenerasiviajeyhorario = _este.Nogenerasiviajeyhorario;
            _rdo.Nogenerasiempresa = _este.Nogenerasiempresa;
            _rdo.SinvalidarcambioId = _este.SinvalidarcambioId;
            _rdo.SinvalidarborreId = _este.SinvalidarborreId;
            _rdo.Esaviso = _este.Esaviso;
            _rdo.EsFechasCierre = _este.EsFechasCierre;
            _rdo.MostrarHoraIniFin = _este.MostrarHoraIniFin;
            _rdo.NoCuentaDesde = _este.NoCuentaDesde;
            _rdo.NoCuentaDesdeStr = _este.NoCuentaDesdeStr;
            _rdo.NoCuentaHasta = _este.NoCuentaHasta;
            _rdo.NoCuentaHastaStr = _este.NoCuentaHastaStr;
            _rdo.GenerarEnFechasCierre = _este.GenerarEnFechasCierre;
            _rdo.EmailARespSiFicha = _este.EmailARespSiFicha;
            _rdo.RegistroDisciplinario = _este.RegistroDisciplinario;
            _rdo.AbsentismoSuRe = _este.AbsentismoSuRe;
            _rdo.DiferenciaUsuario = _este.DiferenciaUsuario;
            _rdo.AvisarAlMes = _este.AvisarAlMes;
            _rdo.NoErrorSiGenerada = _este.NoErrorSiGenerada;
            _rdo.AsignarHorario0 = _este.AsignarHorario0;
            _rdo.Colorh = _este.Colorh;
            _rdo.ImpedirFichaje = _este.ImpedirFichaje;
            _rdo.RestoAOtraId = _este.RestoAOtraId;
            _rdo.RegSiReloj = _este.RegSiReloj;
            _rdo.Mofi = _este.Mofi;
            _rdo.Unli_id = _este.Unli_id;
            _rdo.Gviaje = _este.Gviaje;
            _rdo.Factor = _este.Factor;

            _rdo.GeneEspecial = _este.GeneEspecial;
            _rdo.FormulaEspecial = _este.FormulaEspecial;
            _rdo.FormulaEspecialVispera = _este.FormulaEspecialVispera;

            _rdo.GeneEspecialVispera = _este.GeneEspecialVispera;
            _rdo.FormulaEspecialSinH = _este.FormulaEspecialSinH;
            _rdo.FormulaEspecialVisperaSinH = _este.FormulaEspecialVisperaSinH;

            _rdo.Negp = _este.Negp;
            _rdo.Sxe6 = _este.Sxe6;
            _rdo.Calfesnoche_id = _este.Calfesnoche_id;
            _rdo.ForCalfesnoche = _este.ForCalfesnoche;
            _rdo.Partes = _este.Partes;
            _rdo.CompletarSiMarcajes = _este.CompletarSiMarcajes;
            _rdo.NoEliminarSiMarcajes = _este.NoEliminarSiMarcajes;
            _rdo.TopeHasta = _este.TopeHasta;
            _rdo.TopeHastaStr = _este.TopeHastaStr;
            _rdo.PosicionEnSaldo = _este.PosicionEnSaldo;
            _rdo.Pet_FechasAnterioresAlta = _este.Pet_FechasAnterioresAlta;
            _rdo.TipoSal = _este.TipoSal;
            _rdo.IncluPrev = _este.IncluPrev;
            _rdo.PoreSoloRH = _este.PoreSoloRH;
            _rdo.FestivosRH = _este.FestivosRH;
            _rdo.ModoNegativo = _este.ModoNegativo;
            _rdo.PartesOrden = _este.PartesOrden;
            _rdo.TextReloj = _este.TextReloj;
            return _rdo;
        }

        public List<Incidencias> ClonaListaIncidencias(List<Incidencias> _esta)
        {
            if (_esta == null)
            {
                return null;
            }
            List<Incidencias> _rdo = new List<Incidencias>();
            foreach (Incidencias _cada in _esta)
            {
                Incidencias _unaauna = this.ClonaIncidencia(_cada);
                _rdo.Add(_unaauna);
            }
            return _rdo;
        }

        public Incidencias()
        {

        }

    }
}