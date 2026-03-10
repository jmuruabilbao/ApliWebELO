<%@ Page Language="C#"
    AutoEventWireup="true"
    MasterPageFile="~/inc/Core.master"
    CodeFile="MaestroTrabajadores.aspx.cs"
    CodeFileBaseClass="CoreAspBase"
    Inherits="_MaestroTrabajadores" %>

<%@ MasterType VirtualPath="~/inc/Core.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainNoUpdate">

    <link href="../../../libs/leaflet-1.7.1/css/leaflet.css" rel="stylesheet"/>

    <style>
        .invisible {
            visibility: hidden;
        }

        input[type=text] {
            width: 80px;
            margin: 0;
        }


        p {
            margin: 8px 0;
        }

        #tabs {
            overflow: hidden;
            padding-bottom: 2em;
        }

        .colorear {
            background-color: #b0bed9 !important;
        }

        .hide_me {
            display: none;
        }

        #tablaMaestra tbody, #imgBuscarAcum, #imgBuscarInci {
            cursor: pointer;
        }

        .ocultarTrat th:nth-child(4), .ocultarTrat td:nth-child(4),
        .ocultarTrat th:nth-child(5), .ocultarTrat td:nth-child(5) {
            display: none;
        }

        #divGenerales .primerLabel, #divPortal .primerLabel, #divClasificaciones .primerLabel {
            display: inline-block;
            width: 10em;
        }

        .primerLabel {
            display: inline-block;
            width: 8em;
            padding-left: 20px;
        }

        #divGenerales select {
            width: 186px;
            margin-right: 1em;
            min-height: 20px;
        }

        /* PestanaCP */
        #divCP .primerLabel {
            display: inline-block;
            width: 10em;
        }

        #divCP .segundoLabel {
            display: inline-block;
            text-align: right;
            width: 14em;
        }

        #divCP div select {
            margin-right: 2em;
        }

        #divCP select {
            width: 14.6em;
        }

        #divCP .tercerLabel {
            display: inline-block;
            width: 320px;
        }

        /* PestanaIncidencias */
        #divIncidencias select {
            width: 22em;
        }

        /* PestanaAcumulados */
        #divMAutom .primerLabel {
            display: inline-block;
            width: 7em;
            text-align: right;
        }

        #divBusqueda label, #divBusqueda span {
            float: left;
            width: 10em;
            margin-top: 3px;
        }

        #divBusqueda p {
            margin: 5px 0;
        }

        #divBusqueda input {
            width: 130px;
        }

        #divBusqueda select {
            width: 138px;
        }

        #divDialogoIncidencias input[type=text] {
            width: 60px;
        }

        #divDialogoIncidenciasTS input[type=text] {
            width: 190px;
        }

        #divDialogoDuplicar span:not(.error) {
            display: inline-block;
            width: 70px;
        }

        #imgEditCodi, #imgCambEmpr, #imgDuplicar, #imgCompletar, .boton {
            cursor: pointer;
            margin-left: 4px;
            margin-top: 8px;
            vertical-align: top;
            width: 24px;
        }

        #divDialogoEditCodi span:not(.error), #divDialogoNuevoTrab span {
            display: inline-block;
            width: 120px;
        }

        #divDialogoNuevoTrab input {
            width: 180px;
        }

        .enlacesDirectos {
            margin-top: 2em;
            text-align: center;
            font-family: segoe ui;
            font-size: 90%;
        }

            .enlacesDirectos a {
                color: #222;
            }

                .enlacesDirectos a, .enlacesDirectos a:visited, .enlacesDirectos a:hover, .enlacesDirectos a:active {
                    -webkit-backface-visibility: hidden;
                    backface-visibility: hidden;
                    position: relative;
                    transition: 0.5s color ease;
                    text-decoration: none;
                    margin-left: 1em;
                    cursor: pointer;
                    font-size: 1.2em;
                }

                    .enlacesDirectos a:hover {
                        color: #5c9ccc;
                    }

                    .enlacesDirectos a.before:before, .enlacesDirectos a.after:after {
                        content: "";
                        transition: 0.5s all ease;
                        -webkit-backface-visibility: hidden;
                        backface-visibility: hidden;
                        position: absolute;
                    }

                    .enlacesDirectos a.before:before {
                        top: -0.25em;
                    }

                    .enlacesDirectos a.after:after {
                        bottom: -0.25em;
                    }

                    .enlacesDirectos a.before:before, .enlacesDirectos a.after:after {
                        height: 3px;
                        height: 0.15rem;
                        width: 0;
                        background: #5c9ccc;
                    }

                    .enlacesDirectos a.third:after, .enlacesDirectos a.sixth:before, .enlacesDirectos a.sixth:after {
                        left: 50%;
                        -webkit-transform: translateX(-50%);
                        transform: translateX(-50%);
                    }

                    .enlacesDirectos a.before:hover:before, .enlacesDirectos a.after:hover:after {
                        width: 100%;
                    }

        #tablaCapacidades td:nth-child(3), #tablaCapacidades td:nth-child(4) {
            text-align: center;
        }

        #tablaDocumentos td {
            cursor: pointer;
        }

        #tablaRiesgos td:last-child {
            text-align: center;
        }

        #derecha.centrado {
            margin: 0 auto;
            float: none;
        }

        .oculto {
            display: none;
        }

        #inforequisitos {
            display: none;
            background-color: #E3E3E3;
            border: 1px solid black;
            color: #356a8d;
            font-size: 0.7em;
            padding-right: 20px;
            max-width: 300px;
            margin-left: 200px;
            position: absolute;
            right: 100px;
            bottom: 85px;
        }

        .lblEnviar, .lblAcceso {
            background-color: #d3e7f6;
            border: 1px solid #88b7da;
            border-radius: 4px;
            color: #2e6e9e;
            cursor: pointer;
            font-weight: bold;
            padding: 0.3em 2em;
            margin-left: 163px;
        }

        .lupaTraba {
            cursor: pointer;
        }

        #divExport input[type=image] {
            height: 45px;
        }

        #divSaldos table {
            width: 100%;
            border-collapse: collapse;
        }

        #divSaldos td, #divSaldos th {
            padding: 5px 30px;
            text-align: center;
            min-width: 80px;
        }

            #divSaldos td:nth-child(1), #divSaldos th:nth-child(1) {
                text-align: left;
                padding: 5px 30px 5px 15px;
            }

        #divSaldos tbody tr:nth-child(odd) {
            background-color: #f9f9f9;
        }

        #divSaldos tbody tr:nth-child(even) {
            background-color: #ffffff;
        }

        #divSaldos tbody td {
            border-top: 1px solid #ddd;
        }

        #divSaldos tbody tr:hover {
            background-color: whitesmoke;
        }

        #divSaldosPam table {
            width: 100%;
            border-collapse: collapse;
        }

        #divSaldosPam td, #divSaldosPam th {
            padding: 5px 30px;
            text-align: center;
            min-width: 80px;
        }

            #divSaldosPam td:nth-child(1), #divSaldosPam th:nth-child(1) {
                text-align: left;
                padding: 5px 30px 5px 15px;
            }

        #divSaldosPam tbody tr:nth-child(odd) {
            background-color: #f9f9f9;
        }

        #divSaldosPam tbody tr:nth-child(even) {
            background-color: #ffffff;
        }

        #divSaldosPam tbody td {
            border-top: 1px solid #ddd;
        }

        #divSaldosPam tbody tr:hover {
            background-color: whitesmoke;
        }

        #divSaldosGen table {
            width: 100%;
            border-collapse: collapse;
        }

        #divSaldosGen td, #divSaldosGen th {
            padding: 5px 30px;
            text-align: center;
            min-width: 80px;
        }

            #divSaldosGen td:nth-child(1), #divSaldosGen th:nth-child(1) {
                text-align: left;
                padding: 5px 30px 5px 15px;
            }

        #divSaldosGen tbody tr:nth-child(odd) {
            background-color: #f9f9f9;
        }

        #divSaldosGen tbody tr:nth-child(even) {
            background-color: #ffffff;
        }

        #divSaldosGen tbody td {
            border-top: 1px solid #ddd;
        }

        #divSaldosGen tbody tr:hover {
            background-color: whitesmoke;
        }

        #tabs-12 p span {
            display: inline-block;
            width: 140px;
        }

        .solosachs, .soloMatr, .solosachspam, .soloelgoibar, .todooculta, .OcultaARespon, .solopersonal, .soloirizarem {
            display: none;
        }

        .ocultasachs, .ocultasachspam {
            display: none;
        }

        .borrarButtonClass span {
            background-color: #ff0000;
            border: 1px solid #ff0000;
            border-radius: 5px;
            color: #ffffff;
        }

        .ui-datepicker ui-widget ui-widget-content ui-helper-clearfix ui-corner-all {
            z-index: 2 !important;
        }

        #contenedorMap {
            position: sticky;
            z-index: 1;
        }
    </style>

    <!--
		<div id="cabecera">
            <a href="Index.aspx">
			    <img id="img1" src="/images/back.png">
			</a>
			<span class="textocabecera">Gestión CP - Maestros - Trabajadores</span>
			<img src="/images/empresa.png" class="logocabecera">
		</div>
		-->
    <div id="divDialogoDocumento"></div>
    <div id="divExport" style="display: none;">
        <p style="text-align: center;">
            <asp:ImageButton ID="BtDescargar" runat="server" ImageUrl="~/images/core/Excel.png" OnClick="Crystal_ListadoTrabajadoresEXCEL" ToolTip="Excel" />
        </p>
    </div>
    <div id="divModalLupaSec" class="modalLupa">
        <div>
            <table id="tablaModalSec" class="display">
                <thead>
                    <tr>
                        <th>Identificador</th>
                        <th class="LbCodigo"></th>
                        <th class="LbNombre"></th>
                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>
    </div>
    <div id="divDialogoTraba" style="display: none;">
        <table id="tablaTraba" class="display">
            <thead>
                <tr>
                    <th>D&iacute;a </th>
                    <th class="LbFecha"></th>
                    <th>Valor </th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>


    <div id="divModalDocumentos" class="modalLupa">
        <table id="tablaDocumentos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Tipo</th>
                    <th>Nombre</th>
                    <th>Documento</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalCursos" class="modalLupaJavi">
        <table id="tablaCursos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Área") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Curso") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Inicio") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fin") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalFormacionExterna" class="modalLupaJavi">
        <table id="tablaFormacionExterna" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Área") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Grado/Título") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Inicio") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fin") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalHcoPuestos" class="modalLupaJavi">
        <table id="tablaHcoPuestos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Puesto") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Departamento") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Inicio") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fin") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalSanciones" class="modalLupaJavi">
        <table id="tablaSanciones" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Motivo") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sanción") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Observaciones") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Nombre") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalMedico" class="modalLupaJavi">
        <table id="tablaMedico" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Puesto Med.") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Resultado") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "F.Reconocimiento") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Válido hasta") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>

    <div id="divModalMandos" class="modalLupa">
        <table id="tablaMandos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Grupo") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mando") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalResponsables" class="modalLupa">
        <table id="tablaResponsables" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Responsable") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalCapacidades" class="modalLupaJavi">
        <table id="tablaCapacidades" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Capacidad") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Valor actual") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mínimo necesario") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fecha") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalRiesgos" class="modalLupa">
        <table id="tablaRiesgos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Concepto") %></th>
                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Riesgo") %></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div class="clear"></div>
    <div id="contenido" class="conModal" style="padding-top: 20px;">
        <div id="izquierda" class="izqModal">
            <div class="tablaMaestros">
                <table id="tablaMaestra" class="display dataTable ocultarCelda ocultarTrat">
                    <thead>
                        <tr>
                            <th></th>
                            <th class="LbCodigo"></th>
                            <th class="LbNombre"></th>
                            <th>Trat</th>
                            <th>TratPortal</th>
                        </tr>
                    </thead>
                    <tfoot>
                        <tr>
                            <th></th>
                            <th class="LbCodigo"></th>
                            <th class="LbNombre"></th>
                            <th>Trat</th>
                            <th>TratPortal</th>
                        </tr>
                    </tfoot>
                    <tbody>
                    </tbody>
                </table>
            </div>
        </div>
        <div id="derecha" class="derModal">
            <div id="divBuscador" style="margin: 0;">

                <img id="imgBuscar" src="/images/search.png" />
                <asp:Image runat="server" ID="ImgAnadir" ImageUrl="/images/Nuevo.png" />
            </div>
            <div id="divIconos" class="hidden esconder" style="float: left;">
                <asp:Image runat="server" ID="ImgValidar" ImageUrl="/images/ticksi.png" ToolTip="Guardar" /><asp:Image runat="server" ID="ImgBorrar" ImageUrl="/images/tickno.png" ToolTip="Borrar" />
            </div>
            <div>
                <img id="imgCancelar" class="hidden esconder" src="/images/anular.png" style="float: left; margin: 0;">
            </div>

            <div id="divIconos2" class="hidden esconder" style="float: right;">
                <button type="button" class="btn btn-primary float-down solopersonal" id="btnModalExcel" data-toggle="tooltip" data-placement="bottom" title="Excel" style="margin-left: 10px;">
                    <i class="fa fa-download"></i>
                </button>
                <%--<img id="imgExport" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Exportar") %>" class="esconder" src="/images/descargar.png" style="display: none;" />--%>
                <img id="imgEditCodi" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Editar Código") %>" class="esconder" src="/images/edit.png" style="display: none;" />
                <img id="imgDuplicar" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Duplicar Trabajador") %>" class="esconder" src="/images/duplicar.png" style="display: none;" />
                <img id="imgCompletar" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Completar Trabajador") %>" class="esconder" src="/images/menu/portal.png" style="display: none;" />
                <img id="imgCambEmpr" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cambiar Empresa") %>" class="esconder" src="/images/refresh.png" style="display: none;" />
            </div>

            <div class="clear" style="margin-bottom: 1em;"></div>
            <div id="detalle" class="hidden">
                <div id="divTitulo" style="float: left;">
                    <label for="i_trabajador" class="LbTrabajador" id="i_trabajadorlb"></label>
                    <input type="hidden" id="i_trabajador" />
                    <input type="text" id="i_codigo" class="inputTrabCod" disabled="disabled" />
                    <input type="text" id="i_trabajadorNombre" style="width: 350px;" disabled="disabled" />
                </div>

                <div class="clear"></div>

                <div id="tabs">
                    <ul>
                        <li id="t-ficha"><a href="#tabs-1">
                            <asp:Label runat="server" Text="Ficha"> </asp:Label></a></li>
                        <li id="t-cp" class="soloDirectivo IrizarOculta"><a href="#tabs-2">
                            <asp:Label runat="server" Text="C.P."> </asp:Label></a></li>
                        <li id="t-incig" class="soloDirectivo IrizarOculta"><a href="#tabs-3">
                            <asp:Label runat="server" Text="Inci."> </asp:Label></a></li>
                        <li id="t-corre"class="soloDirectivo IrizarOculta"><a href="#tabs-4">
                            <asp:Label runat="server" Text="Corrección"> </asp:Label></a></li>
                        <li id="t-tope" class="soloDirectivo IrizarOculta soloelgoibar"><a href="#tabs-5">
                            <asp:Label runat="server" Text="Tope/Saldo"> </asp:Label></a></li>
                        <li id="t-viaje" class="soloDirectivo IrizarOculta"><a href="#tabs-6">
                            <asp:Label runat="server" Text="M.Autom./Viajes"> </asp:Label></a></li>
                        <li id="t-marca" class="IrizarOculta"><a href="#tabs-7">
                            <asp:Label runat="server" Text="Marcajes"> </asp:Label></a></li>
                        <li id="t-geo" class="IrizarOculta"><a href="#tabs-14">
                            <asp:Label runat="server" Text="Geolocalización"> </asp:Label></a></li>
                        <li id="t-portal" class="ocultaportal IrizarOculta"><a href="#tabs-9">
                            <asp:Label runat="server" Text="Portal"> </asp:Label></a></li>
                        <li id="t-grupos" class="soloDirectivo soloMaier IrizarOculta"><a href="#tabs-10">
                            <asp:Label runat="server" Text="Grupos"> </asp:Label></a></li>
                        <li id="t-docs" class="soloDirectivo PanelfisaMuestraDocs IrizarOculta AmpoOculta"><a href="#tabs-13">
                            <asp:Label runat="server" Text="Docs"> </asp:Label></a></li>
                        <li id="t-salzfl" class="solosachs IrizarOculta"><a href="#tabs-11"><%--saldos ZFLezama--%>
                            <asp:Label runat="server" Text="Saldos"></asp:Label></a></li>
                        <li id="t-salzfp" class="solosachspam IrizarOculta"><a href="#tabs-15"><%--saldos ZFPamplona--%>
                            <asp:Label runat="server" Text="Saldos"></asp:Label></a></li>
                        <li id="t-salresto"><a href="#tabs-16"><%--saldos Ampo y Resto--%>
                            <asp:Label runat="server" Text="Saldos"></asp:Label></a></li>
                        <li id="t-inci" class="IrizarOculta"><a href="#tabs-8">
                            <asp:Label runat="server" Text="Incidencias"> </asp:Label></a></li>

                        <li id="t-matr" class="soloMatr IrizarOculta"><a href="#tabs-12"><%--solo Matrici--%>
                            <asp:Label runat="server" Text="Otros"></asp:Label></a></li>
                        <li id="t-exter" class="soloDirectivo IrizarOculta "><a href="#tabs-17"><%--solo IrizarEM--%>
                            <asp:Label runat="server" Text="Externos"></asp:Label></a></li>
                    </ul>
                    <div id="tabs-1">
                        <div id="divGenerales" style="float: left;">
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Nombre"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_nombre" style="width: 120px;" class="valVacio" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Apellidos"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_apellido1" style="width: 120px;" class="valVacio" />
                                <input class="datosgenerales" type="text" id="i_apellido2" style="width: 120px;" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Fecha nacimiento"></asp:Label>
                                <input class="datosgenerales valFecha" type="text" id="i_fechanaci" style="width: 80px;" maxlength="10" placeholder="dd/mm/aaaa" />
                                <asp:Label ID="Label5" runat="server" Text="Nacionalidad" class="soloirizarem"> </asp:Label>
                                <input class="datosgenerales soloirizarem" type="text" id="i_nacionalidad" style="width: 120px" />
                            </p>
                            <p class="solozfpam">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Sexo"></asp:Label>
                                <select id="i_sexo" class="datosgenerales" style="width: 7em;">
                                    <option value="H"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Hombre")%></option>
                                    <option value="M"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mujer")%></option>
                                </select>
                            </p>
                            <p class="OcultaARespon">
                                <asp:Label runat="server" ID="i_clasedni" CssClass="primerLabel" Text="Clave"> </asp:Label>
                                <select class="datosgenerales" id="i_tipodni" style="width: 4em;">
                                    <option value="1">NIF</option>
                                    <option value="2"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Pasaporte")%></option>
                                    <option value="3">NIE</option>
                                    <option value="4">CIF</option>
                                </select>
                                <input class="datosgenerales" type="text" id="i_dni" style="width: 90px;" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Domicilio"> </asp:Label>
                                <select id="i_clavedomicilio" style="width: 4em;" class="datosgenerales">
                                    <%foreach (NominaWeb.Calles _este in new NominaWeb.Calles().ListaMaestroCalles(_mn))
                                        { %>
                                    <option value="<%=_este.Identificador %>"><%=_este.CodCalle %></option>
                                    <%} %>
                                </select>
                                <input class="datosgenerales" type="text" id="i_domicilio" style="width: 400px;" />
                            </p>
                            <p>
                                <label class="primerLabel"></label>
                                <asp:Label runat="server" Text="Número"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_numero" style="width: 30px" />
                                <asp:Label ID="Label11" runat="server" Text="Piso"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_piso" style="width: 30px" />
                                <asp:Label ID="Label12" runat="server" Text="Letra"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_letra" style="width: 30px" />
                                <asp:Label ID="Label13" runat="server" Text="Mano"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_mano" style="width: 30px" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="CPostal"> </asp:Label>
                                <input type="text" id="i_cpostal" class="datosgenerales" style="width: 70px;" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Provincia"> </asp:Label>
                                <select id="i_provincia" class="datosgenerales">
                                    <%foreach (NominaWeb.Provincias _este in new NominaWeb.Provincias().ListaProvincias(_mn))
                                        { %>
                                    <option value="<%=_este.Identificador %>"><%=_este.Nombre %></option>
                                    <%} %>
                                </select>
                                <asp:Label ID="Label10" runat="server" Text="País" CssClass="solozfpam"> </asp:Label>
                                <select id="i_pais" class="solozfpam datosgenerales">
                                    <%foreach (NominaWeb.Paises _este in new NominaWeb.Paises().ListaMaestroPais(_mn, ""))
                                        { %>
                                    <option value="<%=_este.Identificador %>"><%=_este.Nombre %></option>
                                    <%} %>
                                </select>
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Población"> </asp:Label>
                                <select id="i_poblacion" class="loadPoblaciones datosgenerales" style="width: 470px;"></select>
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Teléfonos"> </asp:Label>
                                <%--<input type="text" id="i_telefono1" class="valTelef datosgenerales" style="width: 80px;" />
                                <input type="text" id="i_telefono2" class="valTelef datosgenerales" style="width: 80px;" />--%>

                                <input type="text" id="i_telefono1" class="datosgenerales" maxlength="10" style="width: 80px;" />
                                <input type="text" id="i_telefono2" class="datosgenerales" maxlength="10" style="width: 80px;" />
                                <asp:Label runat="server" Text="T.Empresa"> </asp:Label>
                                <input type="text" id="i_telefonoempresa" class="datosgenerales" maxlength="10" style="width: 80px;" />
                                <asp:Label runat="server" Text="T.Emergencia"> </asp:Label>
                                <input type="text" id="i_telefonoemergencia" class="datosgenerales" maxlength="10" style="width: 80px;" />

                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="E-mail"> </asp:Label>
                                <input type="text" id="i_email" class="valEmail datosgenerales" style="width: 462px;" />
                                <img id="i_updateemail" src="/images/refresh.png" style="width: 16px; vertical-align: middle; display: none;" />
                            </p>
                            <p class="soloDirectivo">
                                <asp:Label runat="server" CssClass="primerLabel" Text="E-mail 2"> </asp:Label>
                                <input type="text" id="i_email2" class="valEmail  datosgenerales" style="width: 462px;" />
                            </p>
                            <%--<p class="soloDirectivo">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Contrasena Pdf"> </asp:Label>--%>
                            <%--<input type="text" id="i_pdfContrasena" class="datosgenerales" style="width: 462px;" />--%>
                            <%--<textarea id="i_pdfContrasena" class="datosgenerales" style="width: 462px; height: 64px;"></textarea>
                            </p>--%>
                            <p class="soloDirectivo">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Imagen"> </asp:Label>
                                <select id="selectImg" style="width: 470px;" onkeyup="cambiarImagen();">

                                    <% foreach (string _este in ListaImagenes)
                                        {
                                    %>
                                    <option value="/<%=_este %>"><%=_este.Substring(_este.LastIndexOf('\\') + 1, _este.Length - _este.LastIndexOf('\\') - 1) %></option>
                                    <%} %>
                                </select>
                            </p>
                            <p id="p_banco">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Banco"> </asp:Label>
                                <input class="datosgenerales" type="text" id="i_banco" disabled="disabled" style="width: 462px;" />
                            </p>
                            <div class="soloirizarem">
                                <p>
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Carnet Conducir"></asp:Label>
                                    <input type="checkbox" id="i_carnet" />
                                    <asp:Label runat="server" Text="Caduca"> </asp:Label>
                                    <input class="datosgenerales valFecha" type="text" id="i_fechacarnet" style="width: 80px;" maxlength="10" placeholder="dd/mm/aaaa" />
                                </p>
                                <p>
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Pasaporte"></asp:Label>
                                    <input type="checkbox" id="i_pasapo" />
                                    <asp:Label runat="server" Text="Caduca"> </asp:Label>
                                    <input class="datosgenerales valFecha" type="text" id="i_fechapasapo" style="width: 80px;" maxlength="10" placeholder="dd/mm/aaaa" />
                                </p>
                            </div>
                            <div id="enlacesPortalIEM" class="enlacesDirectos solopersonal soloirizarem">
                                <div>
                                    <a id="enlace1" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Formación") %></a>
                                    <a id="enlace2" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Autorizaciones") %></a>
                                    <a id="enlace3" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Itpr") %></a>
                                    <a id="enlace4" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "F.Externa") %></a>
                                    <a id="enlace5" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Hco. Puestos") %></a>
                                    <a id="enlace6" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sanciones") %></a>
                                    <a id="enlace7" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sanitario") %></a>
                                    <a id="enlace8" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ficha") %></a>
                                </div>
                            </div>


                        </div>
                        <div id="divimagen" style="width: 30%; float: right;">
                            <div id="i_imagen" style="width: 50%; margin: 0 auto; margin-bottom: 35px; cursor: pointer;">
                            </div>
                            <div id="divDatosNomina" style="clear: right;">
                                <p class="OcultaARespon">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Número SS"> </asp:Label>
                                    <input type="text" id="ccprov" disabled="disabled" style="width: 15px;" />
                                    <input type="text" id="cccuenta" disabled="disabled" style="width: 66px;" />
                                    <input type="text" id="ccdigi" disabled="disabled" style="width: 15px;" />
                                </p>
                                <p class="solozfpam">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Estado Civil"> </asp:Label>
                                    <select id="i_estadocivil" disabled="disabled" style="width: 120px;">
                                        <option value="N"></option>
                                        <option value="C"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Casado") %></option>
                                        <option value="s"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Soltero") %></option>
                                        <option value="V"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Viudo") %></option>
                                        <option value="P"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Separado") %></option>
                                        <option value="H"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Pareja de hecho") %></option>
                                    </select>
                                </p>
                                <p class="solozfpam">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Número de Hijos"> </asp:Label>
                                    <input type="text" id="i_numhijos" disabled="disabled" class="valNum" value="0" style="width: 40px;" />
                                </p>
                                <p class="OcultaARespon">
                                    <asp:Label runat="server" CssClass="primerLabel muestra1" Text="IRPF/Solicitado"> </asp:Label>
                                    <asp:Label runat="server" CssClass="primerLabel muestra2" Text="IRPF"> </asp:Label>
                                    <input type="text" id="i_irpf" disabled="disabled" class="valComma " value="0" style="width: 40px;" />
                                    <input type="text" id="i_irpf_solic" disabled="disabled" class="valComma  MuestraIrpfSolicitado" value="0" style="width: 40px;" />
                                </p>
                                <p>
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Contrato"> </asp:Label>
                                    <input type="text" id="contrato" disabled="disabled" style="width: 250px;" />
                                </p>

                                <p class="solopersonal">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Banco"> </asp:Label>
                                    <input type="text" id="bancolit" disabled="disabled" style="width: 350px;" />
                                </p>
                                <p class="solopersonal">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Grupo Cot."> </asp:Label>
                                    <input type="text" id="grupotarlit" disabled="disabled" style="width: 350px;" />
                                </p>
                                <p class="solopersonal">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Cat. Prof."> </asp:Label>
                                    <input type="text" id="categorialit" disabled="disabled" style="width: 350px;" />
                                </p>
                                <p class="solopersonal">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Discapacidad"> </asp:Label>
                                    <input type="text" id="discalit" disabled="disabled" style="width: 350px;" />
                                </p>
                                <p>
                                </p>
                            </div>
                        </div>
                    </div>
                    <div id="tabs-2">
                        <div id="divCP">
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Tarjetas">   </asp:Label>
                                <input type="text" id="i_tarj" minlength="8" maxlength="8" />
                                <input type="text" id="i_tar2" minlength="8" maxlength="8" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Estatus">    </asp:Label>
                                <select id="i_trat">
                                    <option value="0"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Alta")%></option>
                                    <option value="2"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Baja")%></option>
                                    <option value="7"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Invitación")%></option>
                                    <option value="8"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Baja desde cambio")%></option>
                                    <option value="9"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Alta sin CP")%></option>
                                </select>
                                <asp:Label ID="Label24" runat="server" CssClass="segundoLabel" Text="Fechas actividades"> </asp:Label>
                                <input type="text" id="i_ftde" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 85px;" />
                                <input type="text" id="i_ftha" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 85px;" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Turno"> </asp:Label>
                                <select id="i_cale">
                                </select>
                                <img src="../../../images/calendar.png" style="width: 18px; vertical-align: bottom; cursor: pointer;" id="btnCalendario" />
                                <asp:Label ID="Label23" runat="server" CssClass="segundoLabel" Text="Bajo incidencia continuada"> </asp:Label>
                                <select id="i_inco" class="loadIncidencias"></select>
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Rotar">      </asp:Label>
                                <select id="i_gruh">
                                </select>
                                <asp:Label ID="Label25" runat="server" CssClass="primerLabel" Text="Tratamiento I.T."></asp:Label>
                                <input type="checkbox" id="i_soci" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Terminales">      </asp:Label>
                                <select id="i_tegr">
                                    <option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Elija") %></option>
                                </select>
                            </p>
                            <p>
                                <input type="checkbox" id="i_FicharMovil" />
                                <asp:Label runat="server" Text="Puede fichar desde el móvil"></asp:Label>
                                <input type="checkbox" id="i_CompletarMarcajes" />
                                <asp:Label runat="server" Text="Completar marcajes"></asp:Label>
                            </p>
                            <p>
                                <input type="checkbox" id="i_ficharmovilgeo" />
                                <asp:Label ID="Label1" runat="server" Text="Activar Geolocalización"></asp:Label>
                                <input type="checkbox" id="i_AjustarPlan" />
                                <asp:Label runat="server" Text="Ajustar al Planificado"></asp:Label>
                            </p>
                            <p>
                                <input type="checkbox" id="i_pano" />
                                <asp:Label ID="Label28" runat="server" CssClass="tercerLabel" Text="Generar datos para nómina"> </asp:Label>
                                <input type="checkbox" id="i_canarias" />
                                <asp:Label runat="server" Text="Canarias"></asp:Label>

                            </p>
                            <p>
                                <input type="checkbox" id="i_jredu" />
                                <asp:Label ID="Label2" runat="server" CssClass="tercerLabel" Text="En jornada reducida"></asp:Label>
                                <input type="checkbox" id="i_director" />
                                <asp:Label runat="server" Text="Director"></asp:Label>

                            </p>
                            <p>
                                <input type="checkbox" disabled="disabled" id="i_maut" />
                                <asp:Label ID="Label27" runat="server" CssClass="tercerLabel" Text="Actualmente en viaje o marcajes automáticos"> </asp:Label>
                                <input type="checkbox" id="i_foma" />
                                <asp:Label runat="server" Text="Forzar marcajes automáticos"></asp:Label>
                            </p>
                            <p>
                                <asp:Label ID="Label26" runat="server" Text="Horas conciliación familiar"> </asp:Label>
                                <input type="text" id="i_mepo" class="valHora" />
                            </p>
                            <p>
                                <asp:Label runat="server" Text="Cursos" Style="display: inline-block;"></asp:Label>
                                <input type="text" id="i_dfhe" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 74px;" />
                                <input type="text" id="i_hfhe" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 74px;" />
                                <input type="text" id="i_dicu" placeholder="LMXJVSD" maxlength="7" style="width: 60px;" />
                                <input type="text" id="i_nuhe" class="valHora" placeholder="hh:mm" maxlength="5" style="width: 43px;" />
                                <input type="text" id="i_hhcu" class="valHora" placeholder="hh:mm" maxlength="5" style="width: 43px;" />
                            </p>
                            <p>
                                <div class="enlacesDirectos">
                                    <a id="enlaceRotar" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Acceso a Rotar en Grupos") %></a>
                                </div>
                            </p>
                        </div>
                    </div>
                    <div id="tabs-3">
                        <div id="divIncidencias">
                            <p style="text-decoration: underline;">
                                <img id="imgGeneraInci" title="<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Herramienta asignación") %>" src="/images/duplicar.png" style="width: 25px; cursor: pointer; margin-right: 2em;" />
                                <asp:Label ID="Label29" runat="server" Text="Incidencias particulares a generar en la actualización"> </asp:Label>
                            </p>

                            <table style="width: 100%; text-align: center;">
                                <thead>
                                    <tr>
                                        <th>
                                            <asp:Label runat="server" Text="Incidencias a generar">    </asp:Label></th>
                                        <th>
                                            <asp:Label runat="server" Text="Valor (*)">                </asp:Label></th>
                                        <th>
                                            <asp:Label runat="server" Text="En ausencia">              </asp:Label></th>
                                        <th>
                                            <asp:Label runat="server" Text="Incidencias a generar">    </asp:Label></th>
                                        <th>
                                            <asp:Label runat="server" Text="Valor (*)">                </asp:Label></th>
                                        <th>
                                            <asp:Label runat="server" Text="En ausencia">              </asp:Label></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <select id="i_inc1" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val1" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj1" /></td>
                                        <td>
                                            <select id="i_in11" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va11" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba11" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc2" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val2" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj2" /></td>
                                        <td>
                                            <select id="i_in12" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va12" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba12" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc3" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val3" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj3" /></td>
                                        <td>
                                            <select id="i_in13" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va13" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba13" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc4" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val4" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj4" /></td>
                                        <td>
                                            <select id="i_in14" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va14" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba14" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc5" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val5" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj5" /></td>
                                        <td>
                                            <select id="i_in15" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va15" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba15" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc6" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val6" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj6" /></td>
                                        <td>
                                            <select id="i_in16" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va16" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba16" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc7" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val7" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj7" /></td>
                                        <td>
                                            <select id="i_in17" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va17" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba17" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc8" class="loadIncidencias"></select></td>
                                        <td>
                                            <input type="text" id="i_val8" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj8" /></td>
                                        <td>
                                            <select id="i_in18" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va18" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba18" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_inc9" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_val9" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_baj9" /></td>
                                        <td>
                                            <select id="i_in19" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va19" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba19" /></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <select id="i_in10" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va10" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba10" /></td>
                                        <td>
                                            <select id="i_in20" class="loadFicha"></select></td>
                                        <td>
                                            <input type="text" id="i_va20" class="valComma" /></td>
                                        <td>
                                            <input type="checkbox" id="i_ba20" /></td>
                                    </tr>
                                </tbody>
                            </table>
                            <div id="divInciFooter1" style="width: 67%; float: left;">
                                <p>
                                    <asp:Label ID="Label37" runat="server" Text="Permitida la generación de"></asp:Label>
                                    <select id="i_per1" class="loadIncidencias"></select>
                                </p>
                                <p>
                                    <asp:Label ID="Label38" runat="server" Text="En listados generados, obtener información de incidencias sólo desde esta fecha"></asp:Label>
                                    <input type="text" id="i_fvai" class="valFecha" />
                                </p>

                                <div class="soloMatr">
                                    <p>
                                        Incidencias en fechas:
                                    </p>

                                    <table style="width: 100%; text-align: center;">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <select id="i_in21" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va21" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba21" disabled="disabled" /></td>
                                                <td>
                                                    <select id="i_in22" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va22" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba22" disabled="disabled" /></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <select id="i_in23" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va23" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba23" disabled="disabled" /></td>
                                                <td>
                                                    <select id="i_in24" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va24" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba24" disabled="disabled" /></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <select id="i_in25" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va25" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba25" disabled="disabled" /></td>
                                                <td>
                                                    <select id="i_in26" class="loadIncidencias" disabled="disabled"></select></td>
                                                <td>
                                                    <input type="text" id="i_va26" class="valComma" disabled="disabled" /></td>
                                                <td>
                                                    <input type="checkbox" id="i_ba26" disabled="disabled" /></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>

                                <p>
                                    <div class="enlacesDirectos">
                                        <a id="enlaceViaje" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Acceso a Incidencias en Fechas") %></a>
                                    </div>
                                </p>
                            </div>
                            <div id="divInciFooter2" style="width: 20%; float: right; font-size: .9em;">
                                <p>
                                    <asp:Label ID="Label39" runat="server" Text="(*) Valores posibles: 999,99 para activar las condiciones de generación; o cualquier otro valor para asignar un valor fijo"></asp:Label>
                                </p>
                            </div>
                        </div>
                    </div>
                    <div id="tabs-4">
                        <div id="divCorreccion">
                            <p style="text-decoration: underline;">
                                <asp:Label ID="Label40" runat="server" Text="Marcar 'a revisar'"></asp:Label>
                            </p>
                            <p>
                                <input type="checkbox" id="i_eraf" /><asp:Label ID="Label41" runat="server" CssClass="primerLabel" Text="Si sale antes del fin de la jornada"></asp:Label>
                            </p>
                            <p>
                                <input type="checkbox" id="i_fcdi" /><asp:Label ID="Label42" runat="server" CssClass="primerLabel" Text="Siempre"> </asp:Label>
                            </p>
                        </div>
                    </div>
                    <div id="tabs-5">
                        <div id="divTope">
                            <p style="text-decoration: underline;">
                                <img id="imgGeneraInciTS" title="<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Herramienta asignación") %>" src="/images/duplicar.png" style="width: 25px; cursor: pointer; margin-right: 2em;" />
                                <asp:Label ID="Label43" runat="server" Text="Tope anual o Saldo de horas de inicio año"> </asp:Label>
                            </p>
                            <p>
                                <select id="i_coi1" class="loadIncidencias"></select>
                                <input type="text" id="i_aci1" />
                            </p>
                            <p>
                                <select id="i_coi2" class="loadIncidencias"></select>
                                <input type="text" id="i_aci2" />
                            </p>
                            <p>
                                <select id="i_coi3" class="loadIncidencias"></select>
                                <input type="text" id="i_aci3" />
                            </p>
                            <p>
                                <select id="i_coi4" class="loadIncidencias"></select>
                                <input type="text" id="i_aci4" />
                            </p>
                            <p>
                                <select id="i_coi5" class="loadIncidencias"></select>
                                <input type="text" id="i_aci5" />
                            </p>
                            <p>
                                <select id="i_coi6" class="loadIncidencias"></select>
                                <input type="text" id="i_aci6" />
                            </p>
                            <p>
                                <select id="i_coi7" class="loadIncidencias"></select>
                                <input type="text" id="i_aci7" />
                            </p>
                            <p>
                                <select id="i_coi8" class="loadIncidencias"></select>
                                <input type="text" id="i_aci8" />
                            </p>
                            <p>
                                <select id="i_coi9" class="loadIncidencias"></select>
                                <input type="text" id="i_aci9" />
                            </p>
                            <p>
                                <select id="i_coi0" class="loadIncidencias"></select>
                                <input type="text" id="i_aci0" />
                            </p>
                        </div>
                    </div>
                    <div id="tabs-6">
                        <div id="divMAutom">
                            <p style="text-decoration: underline;">
                                <asp:Label ID="Label44" runat="server" Text="En caso de estar de Viaje o con Marcajes Automáticos, generar las incidencias asociadas a los siguientes horarios"> </asp:Label>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Lunes"> </asp:Label>
                                <select id="i_foho">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Martes"> </asp:Label>
                                <select id="i_fohm">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Miércoles"> </asp:Label>
                                <select id="i_fohx">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Jueves"> </asp:Label>
                                <select id="i_fohj">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Viernes"> </asp:Label>
                                <select id="i_fohv">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Sábado"> </asp:Label>
                                <select id="i_fohs">
                                </select>
                            </p>
                            <p>
                                <asp:Label CssClass="primerLabel" runat="server" Text="Domingo"> </asp:Label>
                                <select id="i_fohd">
                                </select>
                            </p>
                        </div>
                    </div>
                    <div id="tabs-7">
                        <div id="divAcumulados">

                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Fecha"></asp:Label>
                                <input type="text" id="acum_fecha1" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" />
                                <input type="text" id="acum_fecha2" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" />
                                <img id="imgBuscarAcum" src="/images/refresh.png" style="width: 19px;" />
                            </p>
                            <div id="divResultados" style="display: none;">
                                <table id="tablaResultados" class="display">
                                    <thead>
                                        <tr>
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Código")%></th>
                                            <!-- 0 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Nombre")%></th>
                                            <!-- 1 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fecha")%></th>
                                            <!-- 2 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ent1")%></th>
                                            <!-- 3 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sal1")%></th>
                                            <!-- 4 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ent2")%></th>
                                            <!-- 5 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sal2")%></th>
                                            <!-- 6 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ent3")%></th>
                                            <!-- 7 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sal3")%></th>
                                            <!-- 8 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Otras")%></th>
                                            <!-- 9 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Total")%></th>
                                            <!-- 10 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Teor")%></th>
                                            <!-- 11 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Dif")%></th>
                                            <!-- 12 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Horario")%></th>
                                            <!-- 13 -->
                                            <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Calend")%></th>
                                            <!-- 14 -->

                                            <th>ToolTip</th>
                                            <!-- 15 -->
                                            <th>Seccion</th>
                                            <!-- 16 -->
                                            <th>NombSec</th>
                                            <!-- 17 -->
                                            <th>NomCal</th>
                                            <!-- 18 -->
                                            <th>NombInci</th>
                                            <!-- 19 -->
                                            <th>NomSecc2</th>
                                            <!-- 20 -->
                                            <th>NomSecc3</th>
                                            <!-- 21 -->
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                    <div id="tabs-8">
                        <p>
                            <asp:Label runat="server" CssClass="primerLabel" Text="Fecha"></asp:Label>
                            <input type="text" id="inci_fechad" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" />
                            <input type="text" id="inci_fechah" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" />
                            <img id="imgBuscarInci" src="/images/refresh.png" style="width: 19px;" />
                            <label id="Label7"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Pulse en el círculo para obtener datos, y en la cifra de cada mes para obtener el detalle") %></label>
                        </p>
                        <div id="divResultadosIncidencias" style="display: none;">
                            <table id="tablaResultadosIncidencias" class="display">
                                <thead>
                                    <tr>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cod")%></th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Incidencia")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ene")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Feb")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mar")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Abr")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "May")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Jun")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Jul")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ago")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sep")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Oct")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Nov")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Dic")%> </th>
                                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Total")%> </th>
                                    </tr>
                                </thead>
                                <tbody>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <div id="tabs-9">
                        <div id="divPortal">
                            <p class="hidden">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Login"></asp:Label>
                                <input type="text" id="i_login" disabled="disabled" style="width: 120px;" />
                            </p>
                            <p class="hidden">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Contraseña"></asp:Label>
                                <input type="text" id="i_contrasena" disabled="disabled" style="width: 120px;" />
                            </p>
                            <p>
                                <asp:Label runat="server" CssClass="primerLabel" Text="Contraseña Nueva"></asp:Label>
                                <input type="text" id="contrasena_nueva" style="width: 120px;" />
                                <asp:Label runat="server" CssClass="primerLabel" Text="Repetir Nueva"></asp:Label>
                                <input type="text" id="contrasena_nueva_2" style="width: 120px;" />
                                <%if (RequisitosPassword[0] != "N")
                                    { %>
                                <asp:Image runat="server" ID="question" ImageUrl="/images/question.png" Style="width: 17px; margin-left: 20px; cursor: pointer;" />
                                <div id="inforequisitos" style="float: left;">
                                    <ul id="listarequisitos">
                                        <%for (int i = 1; i < RequisitosPassword.Count; i++)
                                            {%>
                                        <li><%=RequisitosPassword[i] %></li>
                                        <%} %>
                                    </ul>
                                </div>
                                <%} %>
                            </p>
                            <div id="div_idiomas" style="clear: both; float: left;">
                                <div class="idioma" style="float: left;">
                                    <p>
                                        <asp:Label runat="server" Text="Idioma" CssClass="primerLabel"></asp:Label>
                                        <select id="selectIdiomas" class="loadIdiomas" style="width: 128px;"></select>
                                    </p>
                                </div>
                            </div>
                            <p style="display: none;">
                                <input type="checkbox" id="i_pomo" />
                                <asp:Label ID="Label56" runat="server" Text="Puede acceder al Portal"></asp:Label>
                            </p>
                            <div style="clear: both; padding-top: 8px; margin-bottom: 20px;">
                                <asp:Label runat="server" Text="Confirmar" CssClass="lblEnviar" ID="btnEnviar"></asp:Label>
                                <asp:Label runat="server" Text="Acceso" CssClass="lblAcceso" ID="btnAcceso"></asp:Label>
                            </div>
                            <p id="ppofi" style="clear: both;">
                                <input type="checkbox" id="i_pofi" />
                                <asp:Label ID="Label57" runat="server" Text="Puede fichar en el Portal"></asp:Label>
                            </p>
                            <p id="PuedeComunicar" style="clear: both;">
                                <input type="checkbox" id="i_PuedeComunicar" />
                                <asp:Label ID="Label3" runat="server" Text="Puede enviar Comunicaciones"></asp:Label>
                            </p>
                            <p id="PuedeElegirResp" style="clear: both;">
                                <input type="checkbox" id="i_PuedeElegirResp" />
                                <asp:Label ID="Label4" runat="server" Text="Puede elegir Responsable"></asp:Label>
                            </p>
                            <p id="Comoper" style="clear: both;">
                                <input type="checkbox" id="i_Comoper" />
                                <asp:Label ID="Label6" runat="server" Text="Como Adm."></asp:Label>
                            </p>
                            <p class="MostrarSoloPortal">
                                <input type="checkbox" id="i_TratPortal" />
                                <asp:Label runat="server" Text="Mostrar en el portal"></asp:Label>
                            </p>
                            <p id="p_menu">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Menu"> </asp:Label>
                                <select id="i_menu">
                                    <option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Elija") %></option>
                                    <% foreach (NominaWeb.Menus _este in ListaMenus)
                                        { %>
                                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                    <%} %>
                                </select>
                            </p>
                            <p id="p_menum">
                                <asp:Label runat="server" CssClass="primerLabel" Text="Menu Móvil"> </asp:Label>
                                <select id="i_menum">
                                    <option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Elija") %></option>
                                    <% foreach (NominaWeb.Menus _este in ListaMenus)
                                        { %>
                                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                    <%} %>
                                </select>
                            </p>

                        </div>
                    </div>
                    <div id="tabs-10">
                        <div id="divClasificaciones">
                            <div>
                                <p runat="server" id="ppuesto" style="clear: left;">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Puesto"></asp:Label>
                                    <input type="text" id="i_puesto" disabled="disabled" style="width: 400px;" />
                                </p>
                                <p runat="server" id="p1" style="clear: left;" class="soloirizarem">
                                    <asp:Label runat="server" CssClass="primerLabel" Text="C.T."></asp:Label>
                                    <input type="text" id="i_profesion" disabled="disabled" style="width: 400px;" />
                                </p>

                                <p style="text-decoration: underline">
                                    <asp:Label ID="Label22" runat="server" Text="Clasificación">   </asp:Label>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, _mn.login_datos.instalacion_datos.NombreGrupo1) %></span>
                                    <select id="i_secc" class="datosgenerales" style="width: 400px;">
                                        <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                                            { %>
                                        <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                        <%} %>
                                    </select>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, _mn.login_datos.instalacion_datos.NombreGrupo2) %></span>
                                    <select id="i_seab" class="datosgenerales" style="width: 400px;">
                                        <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                                            { %>
                                        <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                        <%} %>
                                    </select>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, _mn.login_datos.instalacion_datos.NombreGrupo3) %></span>
                                    <select id="i_sea2" class="datosgenerales" style="width: 400px;">
                                        <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                                            { %>
                                        <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                        <%} %>
                                    </select>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, _mn.login_datos.instalacion_datos.NombreGrupo4) %></span>
                                    <select id="i_grup" class="datosgenerales" style="width: 400px;">
                                        <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                                            { %>
                                        <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                                        <%} %>
                                    </select>
                                </p>
                                <p>
                                    <asp:Label runat="server" CssClass="primerLabel" Text="Unidad negocio"></asp:Label>
                                    <select id="i_unli" class="datosgenerales" style="width: 400px;">
                                        <option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sin escoger") %></option>
                                    </select>
                                </p>
                                <div class="enlacesDirectos">
                                    <a id="enlaceMand" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mandos") %></a>
                                    <a id="enlaceResp" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Responsables") %></a>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="tabs-11">
                        <div id="divSaldos">
                            <select id="slc_aniosaldo" class="inputCabecera">
                            </select>

                            <div>
                                <table>
                                    <thead>
                                        <tr>
                                            <th></th>
                                            <th>
                                                <asp:Label runat="server" Text="Inicial"></asp:Label></th>
                                            <th>
                                                <asp:Label runat="server" Text="Disfrutado"></asp:Label></th>
                                            <th>
                                                <asp:Label runat="server" Text="Saldo días"></asp:Label></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </div>

                            <img src="/images/core/ExcelN.png" id="exportSachs" style="width: 50px; float: right;" title="Exportar saldos" class="solosachs">
                            <asp:ImageButton ID="BtDescargarExcelTopes" runat="server" ImageUrl="~/images/core/ExcelN.png"  Style="display: none;" />
                        </div>
                    </div>
                    <div id="tabs-15">
                        <div id="divSaldosPam">

                            <select id="slc_aniosaldoPam" class="inputCabecera">
                            </select>

                            <div>
                                <table>
                                    <thead>
                                        <tr>
                                            <th></th>
                                            <th>
                                                <asp:Label runat="server" Text="Inicial Enero"></asp:Label></th>
                                            <th>
                                                <%
                                                    var a = "01/01/1699";
                                                %>
                                                <span>Consumido/Generado a <%=a%></span>
                                            <th>
                                                <span>Obligado Alta a <%=a%></span>
                                            </th>
                                            <th>
                                                <span>Obligado Baja a <%=a%></span>
                                            </th>
                                            <th>
                                                <span>Pdte.Disfrute a <%=a%></span>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </div>
                            <br />
                            <%--<asp:Label runat="server" style="float: left;" Text="<strong> (*) Convenios y Quinquenios Actuales restan primeramente de sus respectivos acumulados iniciales de Enero hasta consumirlos. </strong>"></asp:Label>--%>
                            <img src="/images/core/ExcelN.png" id="exportSachsPam" style="width: 50px; float: right;" title="Exportar saldos">
                            <asp:ImageButton ID="BtDescargarExcelTopesPam" runat="server" ImageUrl="~/images/core/ExcelN.png"  Style="display: none;" />
                        </div>
                    </div>
                    <div id="tabs-16">
                        <div id="divSaldosGen">
                            <select id="slc_aniosaldoGen" class="inputCabecera">
                            </select>

                            <div>
                                <table>
                                    <thead>
                                        <tr>
                                            <th></th>
                                            <th>
                                                <asp:Label runat="server" Text="Inicial"></asp:Label></th>
                                            <th>
                                                <asp:Label runat="server" Text="Disfrutado"></asp:Label></th>
                                            <th>
                                                <asp:Label runat="server" Text="Saldo"></asp:Label></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </div>
                            <%--<input type="image" id="btnModalExcelSaldoisGenerico" src="/images/core/Excel.png" style="border-width: 0px; width: 42px;" autocomplete="off" title="Excel">--%>
                            <img src="/images/core/ExcelN.png" id="exportSaldosGen" style="width: 50px; float: right;" title="Exportar datos">
                        </div>
                    </div>
                    <div id="tabs-12">
                        <p>
                            <asp:Label runat="server" Text="Cobra horas extras"></asp:Label>
                            <input type="checkbox" id="i_hoex" disabled="disabled" />
                            <asp:Label runat="server" Text=" [Baan]"></asp:Label>
                        </p>
                        <p>
                            <asp:Label runat="server" Text="Mano Obra Directa"></asp:Label>
                            <input type="checkbox" id="i_maob" disabled="disabled" />
                            <asp:Label runat="server" Text=" [Viajes; Baan]"></asp:Label>
                        </p>
                        <p>
                            <asp:Label runat="server" Text="Plus larga estancia"></asp:Label>
                            <input type="checkbox" id="i_mail" disabled="disabled" />
                            <asp:Label runat="server" Text=" [Cálculo PLE]"></asp:Label>
                        </p>
                        <p>
                            <asp:Label runat="server" Text="Relevista"></asp:Label>
                            <input type="checkbox" id="i_rele" disabled="disabled" />
                            <asp:Label runat="server" Text=" [Ayuda inicio año]"></asp:Label>
                        </p>
                        <p>
                            <asp:Label runat="server" Text="TryOut"></asp:Label>
                            <input type="checkbox" id="i_tryout" disabled="disabled" />
                            <asp:Label runat="server" Text=" [Cálculo PLE]"></asp:Label>
                        </p>
                        <p>
                            <div class="enlacesDirectos">
                                <a id="enlaceSituaciones" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Acceso a Situaciones en Fechas") %></a>
                            </div>
                        </p>

                    </div>
                    <div id="tabs-13">
                        <img title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actualizar") %>" src="/images/refresh.png" style="float: left;" onclick='(function(){$(".selected").click();})()'>

                        <div class="enlacesDirectos  PanelfisaAdjuntarDocs">
                            <a id="btnAdjuntarDoc" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Adjuntar documento personal") %></a>
                        </div>

                        <table id="tablaAllDocs" class="ocultarCelda">
                            <thead>
                                <tr>
                                    <th>Identificador</th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Área") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Nombre") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fichero") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "F.Subida") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Firma") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "F.Firma") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Consent.") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Acuse Recibo") %></th>
                                    <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "IP Desde") %></th>
                                </tr>
                            </thead>
                            <tbody>
                            </tbody>
                        </table>

                        <div id="enlacesPortal" class="enlacesDirectos">
                            <div>
                                <%--<%if(_mn.login_datos.PerfilGestionId == NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL){ %>--%>
                                <%--<a id="enlaceDocu" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Documentos") %></a>--%>
                                <a id="enlaceCur" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cursos") %></a>
                                <a id="enlaceCapa" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Capacidades") %></a>
                                <a id="enlaceRies" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Riesgos") %></a>
                                <%--<%} %>--%>
                            </div>
                        </div>
                    </div>
                    <div id="tabs-14">

                        <div>
                            <asp:Label runat="server" CssClass="primerLabel" Text="Fecha"></asp:Label>
                            <input type="text" id="geo_fecha1" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" value="01/01/<%=DateTime.Today.Year %>" />
                            <input type="text" id="geo_fecha2" class="valFecha" maxlength="10" style="width: 84px;" placeholder="dd/mm/aaaa" value="31/12/<%=DateTime.Today.Year %>" />
                            <img id="imgBuscarGeo" src="/images/refresh.png" style="width: 19px; padding: 8px" />


                            <select class="datosgenerales" id="i_tipo" style="width: 6em;">
                                <option value="1">Marcaje</option>

                                <option value="2">Traking</option>

                            </select>
                            <%--<span style="padding-left: 10px;" id="distanciaRecorrida" class="d-none"></span>--%>
                        </div>
                        <div id="divDatosTraking" class="hidden">
                            <div id="contenedorDatosRutas" style="width: 100%; display: inline-block;">
                                <h3 id="tituloRuta"></h3>
                                <div id="divRutaRegistrada" style="width: 32%; float: left;">
                                    <p style="text-align: center; margin: 0; padding: 8px 0; border: 1px solid grey;">Ruta registrada</p>
                                    <div id="accordion" style="float: none;"></div>
                                </div>
                                <div id="divRutagoogle" style="width: 32%; float: left; margin-left: 5px;">
                                    <p style="text-align: center; margin: 0; padding: 8px 0; border: 1px solid grey;">Ruta estimada (Google Maps)</p>
                                    <div id="accordion2" style="float: none;"></div>
                                </div>
                                <div id="divInformacionAdicional" style="width: 32%; float: left; margin-left: 10px;">
                                    <p style="text-align: center; margin: 0; padding: 8px 0; border: 1px solid grey;">Información adicional</p>
                                    <div style="border: 1px solid #a6c9e2; border-radius: 5px; padding: 5px; margin-top: 2px;">
                                        <p style="margin-top: 0;"><strong>Tiempo registrado: </strong><span id="spanTiempoRegistrado"></span></p>
                                        <%--<p><strong>Tiempo estimado:  </strong><span id="spanTiempoEstimado"></span></p>--%>
                                        <p style="margin-bottom: 0;"><strong>Distancia total:  </strong><span id="spanDistanciaTotal"></span></p>
                                        <p style="margin-bottom: 0;"><strong>Pausa Jornada:  </strong><span id="spanPausaJornada"></span></p>
                                    </div>

                                </div>
                            </div>
                            <div id="contenedorMap" style="width: 100%; height: 2000px; margin: 10px auto"></div>
                        </div>


                    </div>
                    <div id="tabs-17">
                        <div id="divExterno">
                            <div>
                                <p style="text-decoration: underline">
                                    <asp:Label ID="Label15" runat="server" Text="Como Externo">   </asp:Label>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Puesto") %></span>
                                    <select id="i_expt" class="datosgenerales" style="width: 900px;">
                                        <option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sin escoger") %></option>
                                        <% foreach (NominaWeb.MaestroPuestos _este in new NominaWeb.MaestroPuestos().ListaMaestroMaestroPuestos(_mn, ""))
                                            { %>
                                        <option value="<%=_este.Identificador %>"><%=_este.CodigoYNombre %></option>
                                        <%} %>
                                    </select>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Tipo") %></span>
                                    <select id="i_exti" class="datosgenerales">
                                        <option value="0"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Elija")%></option>
                                        <option value="1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Prácticas")%></option>
                                        <option value="2"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Contrata y Auxiliares")%></option>
                                        <option value="3"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Empresa Grupo")%></option>
                                        <option value="4"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Talleres")%></option>
                                        <option value="5"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "ETT")%></option>
                                    </select>
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Desde") %></span>
                                    <input type="text" id="i_exfd" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 85px;" />
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Hasta") %></span>
                                    <input type="text" id="i_exfh" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 85px;" />
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Baja") %></span>
                                    <input type="text" id="i_exfb" class="valFecha" placeholder="dd/mm/aaaa" maxlength="10" style="width: 85px;" />
                                </p>
                                <p>
                                    <span class="primerLabel"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Coste hora") %></span>
                                    <input type="text" id="i_exco" class="valComma " />
                                </p>
                            </div>
                        </div>
                    </div>


                </div>
            </div>

            <div style="display: none;">
                <asp:Label runat="server" ID="PermisoAcceso"></asp:Label>
                <asp:Label runat="server" ID="PermisoModificar"></asp:Label>
                <asp:Label runat="server" ID="PermisoAltas"></asp:Label>
                <asp:Label runat="server" ID="PermisoOfimatica"></asp:Label>
            </div>

        </div>
        <div id="divDialogo"></div>
        <div id="divDialogoNuevoTrab" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Código"></asp:Label>
                <input type="text" id="n_codi" class="valNum" maxlength="4" style="width: 40px;" />
            </p>
            <p>
                <asp:Label runat="server" Text="Nombre"></asp:Label>
                <input type="text" id="n_nomb" />
            </p>
            <p>
                <asp:Label runat="server" Text="Primer apellido"></asp:Label>
                <input type="text" id="n_ape1" />
            </p>
            <p>
                <asp:Label runat="server" Text="Segundo Apellido"></asp:Label>
                <input type="text" id="n_ape2" />
            </p>
        </div>

        <div id="divDialogoIncidencias" style="display: none;">
            <table style="float: left;">
                <tr>
                    <th>Incidencia </th>
                    <th>Valor </th>
                    <th>Aus </th>
                    <th>Res </th>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci01" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci01" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus01" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes01" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci02" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci02" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus02" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes02" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci03" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci03" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus03" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes03" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci04" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci04" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus04" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes04" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci05" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci05" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus05" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes05" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci06" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci06" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus06" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes06" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci07" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci07" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus07" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes07" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci08" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci08" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus08" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes08" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci09" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci09" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus09" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes09" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci10" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci10" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus10" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes10" checked="checked" />
                    </td>
                </tr>
            </table>

            <table style="float: right;">
                <tr>
                    <th>Incidencia </th>
                    <th>Valor </th>
                    <th>Aus </th>
                    <th>Res </th>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci11" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci11" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus11" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes11" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci12" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci12" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus12" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes12" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci13" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci13" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus13" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes13" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci14" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci14" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus14" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes14" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci15" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci15" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus15" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes15" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci16" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci16" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus16" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes16" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci17" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci17" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus17" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes17" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci18" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci18" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus18" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes18" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci19" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci19" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus19" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes19" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInci20" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="text" id="valorInci20" value="0" class="valComma" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkAus20" />
                    </td>
                    <td>
                        <input type="checkbox" id="checkRes20" checked="checked" />
                    </td>
                </tr>
            </table>

            <div class="clear" style="margin-bottom: 2em;"></div>

            <div style="float: left; width: 50%">
                <p>
                    <asp:Label runat="server" Text="D/H Trabajador" Style="width: 100px; display: inline-block;"></asp:Label>
                    <asp:TextBox runat="server" ID="i_desdeTraba" class="inputTrabCod"></asp:TextBox>
                    <asp:Image runat="server" ImageUrl="/images/search.png" Style="width: 17px;" CssClass="lupaTraba" />
                    <asp:TextBox runat="server" ID="i_hastaTraba" class="inputTrabCod"></asp:TextBox>
                    <asp:Image runat="server" ImageUrl="/images/search.png" Style="width: 17px;" CssClass="lupaTraba" />
                </p>
            </div>
            <div style="float: left; width: 50%">
                <p>
                    <asp:Label runat="server" Text="Desde Sección" Style="width: 100px; display: inline-block;"></asp:Label>
                    <input type="text" id="inputdesdeSecId" style="display: none" />
                    <input type="text" id="inputdesdeSecCod" />
                    <input type="text" id="inputdesdeSecNom" style="width: 200px;" disabled="disabled" />
                    <img id="imgLupaDesde" class="lupaSec" src="/images/search.png" style="width: 20px;" />
                </p>
                <p>
                    <asp:Label runat="server" Text="Hasta Sección" Style="width: 100px; display: inline-block;"></asp:Label>
                    <input type="text" id="inputhastaSecId" style="display: none" />
                    <input type="text" id="inputhastaSecCod" />
                    <input type="text" id="inputhastaSecNom" style="width: 200px;" disabled="disabled" />
                    <img id="imgLupaHasta" class="lupaSec" src="/images/search.png" style="width: 20px;" />
                </p>
            </div>
        </div>
        <div id="divDialogoIncidenciasTS" style="display: none;">
            <table style="float: left; text-align: center;">
                <tr>
                    <th>Incidencia </th>
                    <th>Respetar </th>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS01" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS01" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS02" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS02" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS03" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS03" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS04" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS04" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS05" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS05" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS06" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS06" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS07" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS07" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS08" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS08" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS09" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS09" checked="checked" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <select id="selectInciTS10" class="loadIncidencias"></select>
                    </td>
                    <td>
                        <input type="checkbox" id="checkResTS10" checked="checked" />
                    </td>
                </tr>
            </table>

            <div class="clear" style="margin-bottom: 2em;"></div>
            <hr style="height: 2px; background-color: black; border: none;"
            <table style="float: left;">
                <tr>
                    <td>
                        <asp:Label runat="server" Text="Valor"></asp:Label>
                    </td>
                    <td>
                        <input id="valorTS" type="text" class="valComma" value="0" style="width: 42px;" />
                    </td>
                </tr>
            </table>
            <table >
                <tr>
                    <td>
                        <asp:Label runat="server" Text="D/H Trabajador"></asp:Label>
                    </td>
                    <td>
                        <input id="inDesdeTrabTS" type="text" class="valNum valVacio" maxlength="6" value="000000" style="width: 42px;" />
                    </td>
                    <td>
                        <img src="/images/search.png" class="imgLupaTraba" style="width: 15px;" />
                    </td>
                    <td>
                        <input id="inHastaTrabTS" type="text" class="valNum valVacio" maxlength="6" value="999999" style="width: 42px;" />
                    </td>
                    <td>
                        <img src="/images/search.png" class="imgLupaTraba" style="width: 15px;" />
                    </td>
                    <td>
                        <asp:Label runat="server" Text="D/H Sección"></asp:Label>
                    </td>
                    <td>
                        <input id="inDesdeSeccTS" type="text" class="valNum valVacio" maxlength="8" value="00000000" style="width: 50px;" />
                    </td>
                    <td>
                        <img src="/images/search.png" class="imgLupaSeccion" style="width: 15px;" />
                    </td>
                    <td>
                        <input id="inHastaSeccTS" type="text" class="valNum valVacio" maxlength="8" value="ZZZZZZZZ" style="width: 50px;" />
                    </td>
                    <td>
                        <img src="/images/search.png" class="imgLupaSeccion" style="width: 15px;" />
                    </td>
                </tr>
            </table>
            <hr style="height: 2px; background-color: black; border: none;"
            <table >
                <tr>
                    <td>
                        <asp:Label runat="server" Text="01 Enero - Año"></asp:Label>
                    </td>
                    <td>
                        <input id="inDesde01Ene" type="text" class="valNum" maxlength="4"  style="width: 40px;" />
                    </td>
                </tr>
            </table>
        </div>

        <div id="divDialogoCompletar" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Completar datos con los datos de "></asp:Label>
                <select id="completaTraba" style="width: 370px;">
                    <%foreach (var _este in ListaTrabajadores)
                        { %>
                    <option value="<%=_este.Id %>"><%=_este.CodEmpresa %> - <%=_este.Codigo %> - <%=_este.ApellidosYNombre %></option>
                    <% } %>
                </select>
            </p>
        </div>

        <div id="divDialogoDuplicar" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Empresa"></asp:Label>
                <select id="duplicaEmpresa" style="width: 180px;">
                    <%foreach (NominaWeb.EmpresasCP _este in ListaEmpresas)
                        { %>
                    <option value="<%=_este.Id %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <% } %>
                </select>
            </p>
            <p>
                <asp:Label runat="server" Text="Codigo"></asp:Label>
                <input type="text" id="duplicaCodigo" class="valNum inputTrabCod recorre" />
            </p>
            <p>
                <asp:Label runat="server" Text="Nombre"></asp:Label>
                <input type="text" id="duplicaNombre" class="valText recorre" style="width: 200px;" />
            </p>
            <p>
                <asp:Label runat="server" Text="Apellido1"></asp:Label>
                <input type="text" id="duplicaApe1" class="valText recorre" style="width: 200px;" />
            </p>
            <p>
                <asp:Label runat="server" Text="Apellido2"></asp:Label>
                <input type="text" id="duplicaApe2" class="valText" style="width: 200px;" />
            </p>
        </div>

        <div id="divDialogoEditCodi" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Nuevo código"></asp:Label>
                <input type="text" id="editarCodigo" class="valNum inputTrabCod" />
            </p>
        </div>

        <div id="divDialogoCambEmpr" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Empresa"></asp:Label>
                <select id="selectCambioEmpresa" style="width: 200px;">
                    <%foreach (NominaWeb.EmpresasCP _este in ListaEmpresas)
                        { %>
                    <option value="<%=_este.Id %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <% } %>
                </select>
            </p>
            <asp:Label runat="server" Text="Codigo existente" CssClass="ErrorExisten" Style="display: block; text-align: center;"></asp:Label>
        </div>

        <div id="divDialogoSubir" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Archivo"></asp:Label>
                <input type="file" class="upload" id="f_Upload">
            </p>
        </div>


        <% bool ocultarCP = _mn.login_datos.instalacion_datos.TieneCP == "N" ? true : false; %>

        <div id="divBusqueda" class="hidden">
            <p>
                <asp:Label ID="lbCod" runat="server" Text="Código"> </asp:Label><asp:TextBox runat="server" ID="inCod"></asp:TextBox>
            </p>
            <p>
                <asp:Label ID="lbNombre" runat="server" Text="Nombre"> </asp:Label><input type="text" id="inNom" />
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label ID="Label58" runat="server" Text="Tarjeta"> </asp:Label><input type="text" id="b_tarj" />
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label ID="Label59" runat="server" Text="Estatus"> </asp:Label>
                <select id="b_esta">
                    <option value=""><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Todas") %></option>
                    <option value="0" selected="selected"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Activo") %></option>
                    <option value="2"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Baja") %></option>
                    <option value="7"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Invitación") %></option>
                    <option value="8"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Baja desde cambio") %></option>
                    <option value="9"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Activo sin CP") %></option>
                </select>
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label runat="server" Text="Turno"></asp:Label>
                <select id="b_cale">
                    <option value="-1"></option>
                </select>
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label runat="server" Text="Rotar"></asp:Label>
                <select id="b_rota">
                    <option value="-1"></option>
                </select>
            </p>


            <% string[] diferentesgrupos = new NominaWeb.TrabajadoresCP().SwitchSeccionesActivas(_mn).Split('|'); %>

            <p class="<%=diferentesgrupos[0] == "N" ? "hidden" : "" %>">
                <span><%=NominaWeb.ManagerNomina._elM.Traduce(_mn,_mn.login_datos.instalacion_datos.NombreGrupo1)%></span>
                <select id="b_div1">
                    <option value="-1"></option>
                    <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                        { %>
                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <%} %>
                </select>
            </p>
            <p class="<%=diferentesgrupos[1] == "N" ? "hidden" : "" %>">
                <span><%=NominaWeb.ManagerNomina._elM.Traduce(_mn,_mn.login_datos.instalacion_datos.NombreGrupo2)%></span>
                <select id="b_div2">
                    <option value="-1"></option>
                    <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                        { %>
                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <%} %>
                </select>
            </p>
            <p class="<%=diferentesgrupos[2] == "N" ? "hidden" : "" %>">
                <span><%=NominaWeb.ManagerNomina._elM.Traduce(_mn,_mn.login_datos.instalacion_datos.NombreGrupo3)%></span>
                <select id="b_div3">
                    <option value="-1"></option>
                    <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                        { %>
                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <%} %>
                </select>
            </p>
            <p class="<%=diferentesgrupos[3] == "N" ? "hidden" : "" %>">
                <span><%=NominaWeb.ManagerNomina._elM.Traduce(_mn,_mn.login_datos.instalacion_datos.NombreGrupo4)%></span>
                <select id="b_div4">
                    <option value="-1"></option>
                    <%foreach (NominaWeb.Grupos _este in ListaGrupos)
                        { %>
                    <option value="<%=_este.Identificador %>"><%=_este.Codigo %> - <%=_este.Nombre %></option>
                    <%} %>
                </select>
            </p>
            <p class="MostrarSoloPortal">
                <asp:Label runat="server" Text="Mostrar inactivos"></asp:Label>
                <input id="b_trat" type="checkbox" />
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label runat="server" Text="Incidencia"></asp:Label>
                <select id="b_incid" class="loadIncidencias">
                    <option value="-1"></option>
                </select>
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label runat="server" Text="Continuada"></asp:Label>
                <select id="b_inci" class="loadIncidencias">
                    <option value="-1"></option>
                </select>
            </p>
            <p class="<%=ocultarCP ? "hidden" : "" %>">
                <asp:Label runat="server" Text="Fecha actividad"></asp:Label>
                <input type="text" id="b_fact" placeholder="dd/mm/aaaa" class="valFecha" />
            </p>
            <p style="display: none;">
                <asp:Label ID="Label999" runat="server"></asp:Label>
            </p>
        </div>

    </div>

    <script src="../../../libs/leaflet-1.7.1/css/leaflet.min.js"></script>
    <script src="https://maps.google.com/maps/api/js?key=AIzaSyBFZtsZ-UJgUIfAiTIU3nlHAyOqm2-603M&libraries=geometry"></script>

    <script type="text/javascript">
        var ClaveActual = -1;
        var trabajadorseleccionado = "";
        var ClaveCodTrab = -1;
        var instalacion_id = <%=_mn.login_datos.instalacion_datos.IdInstalacion %>;
        var ClaveATrab = -1;
        var inputCodigo = "";
        var inputNombre = "";
        var contrasenavalida = false;
        var pass_segura = false;
        var TieneHuella = "N";
        // Si solo se encuentra un registro en la tabla, se fuerza el evento Click en el
        var clickar = false;
        // Comprueba que el evento Click en la imagen validar solo se realice una vez
        var PermitirClick = false;

        var idText = "";
        var inputNom = "";
        var nomText = "";
        var inputCod = "";
        var codText = "";

        $(document).ready(function () {

            $('.MostrarSoloPortal').hide();

            <%
        if (_mn.login_datos.instalacion_datos.TieneCP == "N" && _mn.login_datos.instalacion_datos.TieneRH == "S")
        {
            %>
            $('.MostrarSoloPortal').show();
            <%
        }
            %>
            $('.valVacio').keyup(function () {
                var longitud = $(this).val().length;
                if (longitud == 0) {
                    $(this).addClass('errorBefore');
                } else {
                    $(this).removeClass('errorBefore');
                }
            });
            $(iniciar);
        });


        function pad(n, width, z) {
            z = z || '0';
            n = n + '';
            return n.length >= width ? n : new Array(width - n.length + 1).join(z) + n;
        }

        function iniciar() {
            <%
        _mn = (NominaWeb.ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
            %>

            if ($('[id$=PermisoAcceso]').text() == 'N') {
                $('#contenido').remove();
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No tienes permisos de acceso.") %>');
            } else {

                $('#tablaMaestra').DataTable({
                    "language": currentLang,
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": true,
                    "orderClasses": false,
                    "bSort": true,
                    "bInfo": true,
                    "bJQueryUI": true,
                    "bAutoWidth": true,
                    destroy: true,
                    scrollY: "400px"
                });

                if (($('[id$=PermisoAltas]').text() == 'N') || ($('[id$=PermisoModificar]').text() == 'N') || (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "S") {
                    $('#imgEditCodi').remove();
                    $('#imgDuplicar').remove();
                    $('#imgCambEmpr').remove();
                    $('#imgCompletar').remove();
                }
                if ($('[id$=PermisoOfimatica]').text() == 'N') {
                    $('#imgExport').remove();
                }
                /*Oculto el de exportacion para todos*/
                if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>)) {
                    $('#imgExport').remove();
                }

                if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>)) {
                    $('.solopersonal').hide();
                }
                else {
                    $('.solopersonal').show();
                }

                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '137') {
                    $('.soloirizarem').show();
                }
                else {
                    $('.soloirizarem').hide();
                }


                if ((<%=_mn.login_datos.instalacion_datos.IdInstalacion%>) == "136" && (<%="'"+_mn.login_datos.TIENEPERSONASASUCARGO+"'"%>) == "S") {
                    $('.OcultaARespon').hide();
                    //document.getElementById("i_dni").style.display = "none";
                    //document.getElementById("ccprov").style.display = "none";
                    //document.getElementById("cccuenta").style.display = "none";
                    //document.getElementById("ccdigi").style.display = "none";
                    //document.getElementById("i_irpf").style.display = "none";
                    //document.getElementById("i_irpf_solic").style.display = "none";
                }
                else {
                    $('.OcultaARespon').show();
                    if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) &&
                        (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "N" &&
                        (<%="'"+_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA+"'"%>) == "N" &&
                        (<%="'"+_mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA+"'"%>) == "N" &&
                        (<%="'"+_mn.login_datos.ES_DIRECTOR_DELGRUPO+"'"%>) == "N") {
                        $('#izquierda').remove();
                        $('.labelInput').remove();
                        $('#derecha').addClass("centrado");
                        $('#divBuscador').remove();
                        $('#divIconos').remove();
                        $('#divIconos2').remove();
                        $('#imgCancelar').remove();
                        //$('.modalLupa').remove();
                        $('#i_trabajadorlb').hide();
                        $('#i_trabajadorNombre').hide();
                        $('#i_codigo').hide();
                        $('.datosgenerales').attr("disabled", "disabled");
                        $('#p_menu').hide();
                        $('#p_menum').hide();
                    } else {
                        $('#p_banco').hide();
                        $('#divDatosNomina').hide();
                    }
                }

                if ("<%=_mn.login_datos.instalacion_datos.TieneNO %>" == "S") {
                    $('#divDatosNomina').show();
                }
                if ("<%=_mn.login_datos.instalacion_datos.TieneTRA %>" == "N") {
                    $('#div_idiomas').hide();
                }

                load_idiomas();

                /*Perfil Usuario: 1=Sli 2=Personal 3=Responsable o Mando 4=Normal*/
                if ('<%=_mn.login_datos.PerfilAccesosId %>' != '4' && (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "N") {
                    $('.soloDirectivo').hide();
                }
                if ('<%=_mn.login_datos.PerfilAccesosId %>' != '4') {
                    $('.soloDirectivo').hide();
                }

                // Ocultar pestana Portal para directivos
                if ('<%=_mn.login_datos.ES_DIRECTOR_DELGRUPO %>' == 'S' || '<%=_mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA %>' == 'S' || '<%=_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA %>' == 'S') {
                    $('.ocultaportal').hide();
                } else {
                    $('.ocultaportal').show();
                }
                // ZFPamplona. Responsables ven como ES_DIRECTOR_DEUNASOLAEMPRESA
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '136' && '<%=_mn.login_datos.TIENEPERSONASASUCARGO %>' == 'S') {
                    $('.ocultaportal').show();
                }

                // Maier ocultar pestana grupos
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '112') {
                    $('.soloMaier').hide();
                }
                // TIGroup ocultar pestana grupos
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '123' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.soloMaier').hide();
                }
                // ZFpamplona ocultar pestana grupos
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '136') {
                    $('.solozfpam').hide();
                } else {
                    $('.solozfpam').show();
                }

                $('.PanelfisaMuestraDocs').show();
                // Panelfisa muestra pestana docs tambien a usuarios
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '105') {
                    $('.PanelfisaMuestraDocs').show();
                }
                // PanelfisaMex muestra pestana docs tambien a usuarios
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '122') {
                    $('.PanelfisaMuestraDocs').hide();
                }

                // Irizar a los usuarios mostrar solo pestana de datos
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '133' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.IrizarOculta').hide();
                }
                // ZFPamplona lo mismo que Irizar a los usuarios mostrar solo pestana de datos
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '136' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.IrizarOculta').hide();
                }
                // Ampo oculta pestaña docs
                $('.AmpoOculta').show();
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '140' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.AmpoOculta').hide();
                }
                if ('<%=_mn.login_datos.instalacion_datos.UsuDocs %>' == 'S') {
                    $('.PanelfisaMuestraDocs').show();
                }

                // Solo Irizar y Txorierri muestran IRPF solicitado
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' != '133' && '<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' != '135') {
                    $('.MuestraIrpfSolicitado').hide();
                }

                // Solo Irizar muestra IRPF solicitado
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '133') {
                    $('.muestra1').show(); /* muestra irpf/solicitado*/
                    $('.muestra2').hide(); /*ioculta rpf*/
                }
                else {
                    $('.muestra1').hide(); /* oculta irpf/solicitado*/
                    $('.muestra2').show(); /* muestra irpf*/
                }

                $('.PanelfisaAdjuntarDocs').hide();
                <%--if ('<%=_mn.login_datos.PerfilGestionId%>' == '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {--%>
                if (('<%=_mn.login_datos.PerfilGestionId%>' == '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>')
                    || (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "S"
                    || (<%="'"+_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA+"'"%>) == "S"
                    || ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '141')
                    || ('<%=_mn.login_datos.instalacion_datos.UsuDocs %>' == 'S')) {
                    $('.PanelfisaAdjuntarDocs').show();
                }

                // Zahor ocultar pestana documentos a Usuarios
                if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '108' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.PanelfisaMuestraDocs').hide();
                }

                ocultar_campos();
                iniciarEventos();
            }

            <%if (_mn.login_datos.instalacion_datos.IdInstalacion == 120)
        { %>
            $('#i_email').prop('disabled', false);
            $('#i_updateemail').show();
            $('#i_updateemail').click(function () {
                var _seguir = true;
                var $email = $('#i_email');

                if ($email.hasClass('errorBefore')) {
                    _seguir = false;
                }

                if (_seguir) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "MaestroTrabajadores.aspx/CambiarEmail",
                        data: "{TrabId:'" + ClaveActual + "', Email:'" + $email.val() + "'}",
                        dataType: "json",
                        success: function (result) {
                            if (result.d != "") {
                                $().toastmessage('showErrorToast', response.d);
                            } else {
                                $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Email actualizado")%>');
                            }
                        },
                        error: function (result) {
                            console.log("Se ha producido un error durante consulta saldos");
                        }
                    });
                }
            });
            <%}%>

            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '111') { $('.solosachs').show(); $('.ocultasachs').hide(); }
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '136') { $('.solosachspam').show(); $('.ocultasachspam').hide(); }
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' != '111' && '<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' != '136') {
                $('.solosachs').hide(); $('.solosachspam').hide(); $('.ocultasachspam').show();
            }

            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '116') {
                if ('<%=_mn.login_datos.PerfilGestionId%>' == '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                    $('.soloMatr').show();
                }
            }

            $('#tabs').tabs({
                activate: function (event, ui) {

                    // Si se clicka en el tab13 ajustamos el datatables para printar bien las columnas
                    if (ui.newPanel[0].attributes[0].value == "tabs-13") {
                        $('#tablaAllDocs').DataTable().columns.adjust().draw();
                    }
                }
            });

            $('.valComma').validar({ tipo: 'numcomma' });
            $('.valNum').validar({ tipo: 'numerico' })
            $('.valFecha').validar({ tipo: 'fecha' });
            $('.valTelef').validar({ tipo: 'telefono' });
            $('.valEmail').validar({ tipo: 'email' });
            $('.valCpost').validar({ tipo: 'cpostal' });
            $('.valHora').validar({ tipo: 'tiempo' });
            $('.valText').validar({ tipo: 'texto' });
            $('#i_dicu').validar({ tipo: 'semana' });
        }

        function Get_Excel(DesdeAsignar) {
            //var _ruta = "/save/tmp/" +  <%=_mn.login_datos.Instalacion%> + "/" +  <%=_mn.login_datos.Identificador%>;
            //console.log("ruta", _ruta);

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/OtroExceNuevo",
                dataType: "json",
                success: function (response) {
                    if (response.d != "") {
                        $().toastmessage('showErrorToast', response.d);
                    } else {
                        /*window.location.href = "/save/tmp/" + _mn.login_datos.identificador + "/ExcelCursos.xlsx";*/
                        window.location.href = "/save/tmp/" + <%=_mn.login_datos.Instalacion%> + "/" +  <%=_mn.login_datos.Identificador%> + "/ExcelTrabs.xlsx";
                    }
                },
                error: function () {
                    console.log("Error");
                }
            });
        }

        function Get_ExcelSaldosGenerico() {
            console.log("jggjg", $('#slc_aniosaldoGen option:selected').val());
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ExcelSaldosGen",
                data: "{ Agno:'" + $('#slc_aniosaldoGen option:selected').val() + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d != "") {
                        $().toastmessage('showErrorToast', response.d);
                    } else {
                        window.location.href = "/save/tmp/" + <%=_mn.login_datos.Instalacion%> + "/" +  <%=_mn.login_datos.Identificador%> + "/ExcelSaldos.xlsx";
                    }
                },
                error: function () {
                    console.log("Error");
                }
            });
        }

        function datosTrabajador() {

            ClaveActual = <%=_mn.login_datos.Trab_id %>;

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/Get_TrabajadorCP",
                data: "{Identificador:'" + ClaveActual + "'}",
                dataType: 'JSON',
                success: function (response) {

                    $('#i_trabajador').val(response.d.Trabajador);
                    $('#i_codigo').val(response.d.Codigo);
                    $('#i_nomb').val(response.d.Nomb);
                    $('#selectIdiomas').val(response.d.IdiomaId);
                    ClaveATrab = response.d.Trab_id;
                    TieneHuella = response.d.TieneHuella;

                    //                    $('[id$=DrpEmpresa] option').filter(function(i, e) { return $(e).val() == response.d.Empresa; }).prop('selected', 'selected');
                    //console.log(response.d.Empresa);
                    /* Generales */

                    $('#i_nombre').val(response.d.Nombre);
                    trabajadorseleccionado = response.d.Apellido1 + " " + response.d.Apellido2 + ", " + response.d.Nombre;
                    $('#i_trabajadorNombre').val(trabajadorseleccionado);
                    $('#i_apellido1').val(response.d.Apellido1);
                    $('#i_apellido2').val(response.d.Apellido2);
                    $('#i_fechanaci').val(response.d.FechaNacimientoStr);
                    $('#i_nacionalidad').val(response.d.Nacionalidad);
                    $('#i_sexo option').filter(function (i, e) { return $(e).val() == response.d.Sexo; }).prop('selected', 'selected');
                    $('#i_tipodni option').filter(function (i, e) { return $(e).val() == response.d.TipoDni; }).prop('selected', 'selected');
                    $('#i_dni').val(response.d.Dni);
                    $('#i_clavedomicilio option').filter(function (i, e) { return $(e).val() == response.d.ClaveDomicilio; }).prop('selected', 'selected');
                    $('#i_domicilio').val(response.d.Domicilio);
                    $('#i_numero').val(response.d.Numero);
                    $('#i_piso').val(response.d.Piso);
                    $('#i_letra').val(response.d.Letra);
                    $('#i_mano').val(response.d.Mano);
                    $('#i_cpostal').val(response.d.CPostal);
                    $('#i_provincia option').filter(function (i, e) { return $(e).val() == response.d.Provincia; }).prop('selected', 'selected').change();

                    setTimeout(function () {
                        $('#i_poblacion option').filter(function (i, e) { return $(e).val() == response.d.Poblacion; }).prop('selected', 'selected');
                    }, 800);


                    $('#i_pais option').filter(function (i, e) { return $(e).val() == response.d.Pais; }).prop('selected', 'selected');
                    $('#i_telefono1').val(response.d.Telefono1);
                    $('#i_telefono2').val(response.d.Telefono2);
                    $('#i_telefonoempresa').val(response.d.Telfempr);
                    $('#i_telefonoemergencia').val(response.d.Telfemer);
                    response.d.Carnet == "N" ? $('#i_carnet').prop("checked", false) : $('#i_carnet').prop("checked", true);
                    response.d.Pasapo == "N" ? $('#i_pasapo').prop("checked", false) : $('#i_pasapo').prop("checked", true);
                    $('#i_fechacarnet').val(response.d.FechaCarnetStr);
                    $('#i_fechapasapo').val(response.d.FechaPasapoStr);

                    $('#i_email').val(response.d.Email);
                    $('#i_email2').val(response.d.Email2);
                    $('#i_pdfContrasena').val(response.d.PdfContrasena);
                    $('#ccprov').val(response.d.CCprov);
                    $('#cccuenta').val(response.d.CCCuenta);
                    $('#ccdigi').val(response.d.CCdigi);
                    $('#i_estadocivil option').filter(function (i, e) { return $(e).val() == response.d.EstCivil; }).prop('selected', 'selected');
                    $('#i_numhijos').val(response.d.HijosHac);
                    $('#i_irpf').val(response.d.TpRetencion.toFixed(2));
                    $('#i_irpf_solic').val(response.d.IrpfSolic.toFixed(2));
                    $('#contrato').val(response.d.CodyDescContrato);
                    $('#bancolit').val(response.d.BancoLit);
                    $('#grupotarlit').val(response.d.GrupoTarifaLit);
                    $('#categorialit').val(response.d.CategoriaLit);
                    $('#discalit').val(response.d.DiscaLit);
                    $('#i_profesion').val(response.d.ProfesionLit);

                    /* C.P. */

                    $('#i_tarj').val(response.d.Tarj);
                    $('#i_tar2').val(response.d.Tar2);
                    $('#i_trat option').filter(function (i, e) { return $(e).val() == response.d.Trat; }).prop('selected', 'selected');
                    $('#i_ftde').val(response.d.FtdeStr);
                    $('#i_ftha').val(response.d.FthaStr);

                    $('#i_cale option').filter(function (i, e) { return $(e).val() == response.d.Cale; }).prop('selected', 'selected');
                    $('#i_inco option').filter(function (i, e) { return $(e).val() == response.d.Inco; }).prop('selected', 'selected');
                    $('#i_gruh option').filter(function (i, e) { return $(e).val() == response.d.Gruh; }).prop('selected', 'selected');
                    $('#i_tegr option').filter(function (i, e) { return $(e).val() == response.d.GrupoTermiPermitidos; }).prop('selected', 'selected');
                    $('#i_menu option').filter(function (i, e) { return $(e).val() == response.d.Menu_id; }).prop('selected', 'selected');
                    $('#i_menum option').filter(function (i, e) { return $(e).val() == response.d.MenuMovil_id; }).prop('selected', 'selected');

                    response.d.Soci == "N" ? $('#i_soci').prop("checked", false) : $('#i_soci').prop("checked", true);

                    $('#i_secc option').filter(function (i, e) { return $(e).val() == response.d.Div1; }).prop('selected', 'selected');
                    $('#i_seab option').filter(function (i, e) { return $(e).val() == response.d.Div2; }).prop('selected', 'selected');
                    $('#i_sea2 option').filter(function (i, e) { return $(e).val() == response.d.Div3; }).prop('selected', 'selected');
                    $('#i_grup option').filter(function (i, e) { return $(e).val() == response.d.Div4; }).prop('selected', 'selected');
                    $('#i_unli option').filter(function (i, e) { return $(e).val() == response.d.Unli; }).prop('selected', 'selected');
                    $('#i_tit1 option').filter(function (i, e) { return $(e).val() == response.d.Titu1Id; }).prop('selected', 'selected');
                    $('#i_tit2 option').filter(function (i, e) { return $(e).val() == response.d.Titu2Id; }).prop('selected', 'selected');
                    $('#i_tit3 option').filter(function (i, e) { return $(e).val() == response.d.Titu3Id; }).prop('selected', 'selected');
                    $('#i_tit4 option').filter(function (i, e) { return $(e).val() == response.d.Titu4Id; }).prop('selected', 'selected');
                    $('#i_tia1').val(response.d.Titu1Ano);
                    $('#i_tia2').val(response.d.Titu2Ano);
                    $('#i_tia3').val(response.d.Titu3Ano);
                    $('#i_tia4').val(response.d.Titu4Ano);
                    $('#i_grt1 option').filter(function (i, e) { return $(e).val() == response.d.Grad1Id; }).prop('selected', 'selected');
                    $('#i_grt2 option').filter(function (i, e) { return $(e).val() == response.d.Grad2Id; }).prop('selected', 'selected');
                    $('#i_grt3 option').filter(function (i, e) { return $(e).val() == response.d.Grad3Id; }).prop('selected', 'selected');
                    $('#i_grt4 option').filter(function (i, e) { return $(e).val() == response.d.Grad4Id; }).prop('selected', 'selected');
                    $('#i_gra1').val(response.d.Grad1Ano);
                    $('#i_gra2').val(response.d.Grad2Ano);
                    $('#i_gra3').val(response.d.Grad3Ano);
                    $('#i_gra4').val(response.d.Grad4Ano);
                    $('#i_expt option').filter(function (i, e) { return $(e).val() == response.d.ExternoPuestoId; }).prop('selected', 'selected');
                    $('#i_exti option').filter(function (i, e) { return $(e).val() == response.d.ExternoTipo; }).prop('selected', 'selected');
                    $('#i_exfd').val(response.d.ExternoFechaDesdeStr);
                    $('#i_exfh').val(response.d.ExternoFechaHastaStr);
                    $('#i_exfb').val(response.d.ExternoFechaBajaStr);
                    $('#i_exco').val(response.d.ExternoCosteHora);


                    $('#i_dfhe').val(response.d.DfheStr);
                    $('#i_hfhe').val(response.d.HfheStr);
                    $('#i_nuhe').val(response.d.NuheStr);
                    $('#i_hhcu').val(response.d.HhcuStr);
                    $('#i_dicu').val(response.d.Dicu);

                    response.d.FicharMovil == "N" ? $('#i_FicharMovil').prop("checked", false) : $('#i_FicharMovil').prop("checked", true);
                    response.d.AjustarPlan == "N" ? $('#i_AjustarPlan').prop("checked", false) : $('#i_AjustarPlan').prop("checked", true);
                    response.d.CompletarMarcajes == "N" ? $('#i_CompletarMarcajes').prop("checked", false) : $('#i_CompletarMarcajes').prop("checked", true);
                    response.d.PuedeComunicar == "N" ? $('#i_PuedeComunicar').prop("checked", false) : $('#i_PuedeComunicar').prop("checked", true);
                    response.d.PuedeElegirResp == "N" ? $('#i_PuedeElegirResp').prop("checked", false) : $('#i_PuedeElegirResp').prop("checked", true);
                    response.d.Comoper == "N" ? $('#i_Comoper').prop("checked", false) : $('#i_Comoper').prop("checked", true);
                    response.d.Pano == "N" ? $('#i_pano').prop("checked", false) : $('#i_pano').prop("checked", true);
                    response.d.Canarias == "N" ? $('#i_canarias').prop("checked", false) : $('#i_canarias').prop("checked", true);
                    response.d.Maut == "N" ? $('#i_maut').prop("checked", false) : $('#i_maut').prop("checked", true);
                    response.d.FicharMovilGeo == "N" ? $('#i_ficharmovilgeo').prop("checked", false) : $('#i_ficharmovilgeo').prop("checked", true);
                    response.d.JRedu == "N" ? $('#i_jredu').prop("checked", false) : $('#i_jredu').prop("checked", true);
                    response.d.Foma == "N" ? $('#i_foma').prop("checked", false) : $('#i_foma').prop("checked", true);
                    response.d.Director == "N" ? $('#i_director').prop("checked", false) : $('#i_director').prop("checked", true);

                    $('#i_mepo').val(response.d.MepoStr);

                    /* Incidencias */

                    $('#i_inc1 option').filter(function (i, e) { return $(e).val() == response.d.Inc1; }).prop('selected', 'selected');
                    $('#i_inc2 option').filter(function (i, e) { return $(e).val() == response.d.Inc2; }).prop('selected', 'selected');
                    $('#i_inc3 option').filter(function (i, e) { return $(e).val() == response.d.Inc3; }).prop('selected', 'selected');
                    $('#i_inc4 option').filter(function (i, e) { return $(e).val() == response.d.Inc4; }).prop('selected', 'selected');
                    $('#i_inc5 option').filter(function (i, e) { return $(e).val() == response.d.Inc5; }).prop('selected', 'selected');
                    $('#i_inc6 option').filter(function (i, e) { return $(e).val() == response.d.Inc6; }).prop('selected', 'selected');
                    $('#i_inc7 option').filter(function (i, e) { return $(e).val() == response.d.Inc7; }).prop('selected', 'selected');
                    $('#i_inc8 option').filter(function (i, e) { return $(e).val() == response.d.Inc8; }).prop('selected', 'selected');
                    $('#i_inc9 option').filter(function (i, e) { return $(e).val() == response.d.Inc9; }).prop('selected', 'selected');
                    $('#i_in10 option').filter(function (i, e) { return $(e).val() == response.d.In10; }).prop('selected', 'selected');

                    $('#i_in11 option').filter(function (i, e) { return $(e).val() == response.d.In11; }).prop('selected', 'selected');
                    $('#i_in12 option').filter(function (i, e) { return $(e).val() == response.d.In12; }).prop('selected', 'selected');
                    $('#i_in13 option').filter(function (i, e) { return $(e).val() == response.d.In13; }).prop('selected', 'selected');
                    $('#i_in14 option').filter(function (i, e) { return $(e).val() == response.d.In14; }).prop('selected', 'selected');
                    $('#i_in15 option').filter(function (i, e) { return $(e).val() == response.d.In15; }).prop('selected', 'selected');
                    $('#i_in16 option').filter(function (i, e) { return $(e).val() == response.d.In16; }).prop('selected', 'selected');
                    $('#i_in17 option').filter(function (i, e) { return $(e).val() == response.d.In17; }).prop('selected', 'selected');
                    $('#i_in18 option').filter(function (i, e) { return $(e).val() == response.d.In18; }).prop('selected', 'selected');
                    $('#i_in19 option').filter(function (i, e) { return $(e).val() == response.d.In19; }).prop('selected', 'selected');
                    $('#i_in20 option').filter(function (i, e) { return $(e).val() == response.d.In20; }).prop('selected', 'selected');

                    $('#i_in21 option').filter(function (i, e) { return $(e).val() == response.d.In21; }).prop('selected', 'selected');
                    $('#i_in22 option').filter(function (i, e) { return $(e).val() == response.d.In22; }).prop('selected', 'selected');
                    $('#i_in23 option').filter(function (i, e) { return $(e).val() == response.d.In23; }).prop('selected', 'selected');
                    $('#i_in24 option').filter(function (i, e) { return $(e).val() == response.d.In24; }).prop('selected', 'selected');
                    $('#i_in25 option').filter(function (i, e) { return $(e).val() == response.d.In25; }).prop('selected', 'selected');
                    $('#i_in26 option').filter(function (i, e) { return $(e).val() == response.d.In26; }).prop('selected', 'selected');

                    $('#i_val1').val(response.d.Val1);
                    $('#i_val2').val(response.d.Val2);
                    $('#i_val3').val(response.d.Val3);
                    $('#i_val4').val(response.d.Val4);
                    $('#i_val5').val(response.d.Val5);
                    $('#i_val6').val(response.d.Val6);
                    $('#i_val7').val(response.d.Val7);
                    $('#i_val8').val(response.d.Val8);
                    $('#i_val9').val(response.d.Val9);
                    $('#i_va10').val(response.d.Va10);
                    $('#i_va11').val(response.d.Va11);
                    $('#i_va12').val(response.d.Va12);
                    $('#i_va13').val(response.d.Va13);
                    $('#i_va14').val(response.d.Va14);
                    $('#i_va15').val(response.d.Va15);
                    $('#i_va16').val(response.d.Va16);
                    $('#i_va17').val(response.d.Va17);
                    $('#i_va18').val(response.d.Va18);
                    $('#i_va19').val(response.d.Va19);
                    $('#i_va20').val(response.d.Va20);
                    $('#i_va21').val(response.d.Va21);

                    $('#i_va22').val(response.d.Va22);
                    $('#i_va23').val(response.d.Va23);
                    $('#i_va24').val(response.d.Va24);
                    $('#i_va25').val(response.d.Va25);
                    $('#i_va26').val(response.d.Va26);

                    response.d.Baj1 == "N" ? $('#i_baj1').prop("checked", false) : $('#i_baj1').prop("checked", true);
                    response.d.Baj2 == "N" ? $('#i_baj2').prop("checked", false) : $('#i_baj2').prop("checked", true);
                    response.d.Baj3 == "N" ? $('#i_baj3').prop("checked", false) : $('#i_baj3').prop("checked", true);
                    response.d.Baj4 == "N" ? $('#i_baj4').prop("checked", false) : $('#i_baj4').prop("checked", true);
                    response.d.Baj5 == "N" ? $('#i_baj5').prop("checked", false) : $('#i_baj5').prop("checked", true);
                    response.d.Baj6 == "N" ? $('#i_baj6').prop("checked", false) : $('#i_baj6').prop("checked", true);
                    response.d.Baj7 == "N" ? $('#i_baj7').prop("checked", false) : $('#i_baj7').prop("checked", true);
                    response.d.Baj8 == "N" ? $('#i_baj8').prop("checked", false) : $('#i_baj8').prop("checked", true);
                    response.d.Baj9 == "N" ? $('#i_baj9').prop("checked", false) : $('#i_baj9').prop("checked", true);
                    response.d.Ba10 == "N" ? $('#i_ba10').prop("checked", false) : $('#i_ba10').prop("checked", true);
                    response.d.Ba11 == "N" ? $('#i_ba11').prop("checked", false) : $('#i_ba11').prop("checked", true);
                    response.d.Ba12 == "N" ? $('#i_ba12').prop("checked", false) : $('#i_ba12').prop("checked", true);
                    response.d.Ba13 == "N" ? $('#i_ba13').prop("checked", false) : $('#i_ba13').prop("checked", true);
                    response.d.Ba14 == "N" ? $('#i_ba14').prop("checked", false) : $('#i_ba14').prop("checked", true);
                    response.d.Ba15 == "N" ? $('#i_ba15').prop("checked", false) : $('#i_ba15').prop("checked", true);
                    response.d.Ba16 == "N" ? $('#i_ba16').prop("checked", false) : $('#i_ba16').prop("checked", true);
                    response.d.Ba17 == "N" ? $('#i_ba17').prop("checked", false) : $('#i_ba17').prop("checked", true);
                    response.d.Ba18 == "N" ? $('#i_ba18').prop("checked", false) : $('#i_ba18').prop("checked", true);
                    response.d.Ba19 == "N" ? $('#i_ba19').prop("checked", false) : $('#i_ba19').prop("checked", true);
                    response.d.Ba20 == "N" ? $('#i_ba20').prop("checked", false) : $('#i_ba20').prop("checked", true);
                    response.d.Ba21 == "N" ? $('#i_ba21').prop("checked", false) : $('#i_ba21').prop("checked", true);
                    response.d.Ba22 == "N" ? $('#i_ba22').prop("checked", false) : $('#i_ba22').prop("checked", true);
                    response.d.Ba23 == "N" ? $('#i_ba23').prop("checked", false) : $('#i_ba23').prop("checked", true);
                    response.d.Ba24 == "N" ? $('#i_ba24').prop("checked", false) : $('#i_ba24').prop("checked", true);
                    response.d.Ba25 == "N" ? $('#i_ba25').prop("checked", false) : $('#i_ba25').prop("checked", true);
                    response.d.Ba26 == "N" ? $('#i_ba26').prop("checked", false) : $('#i_ba26').prop("checked", true);

                    $('#i_per1 option').filter(function (i, e) { return $(e).val() == response.d.Per1; }).prop('selected', 'selected');
                    $('#i_fvai').val(response.d.FvaiStr);

                    /* Correcion */

                    response.d.Eraf == "N" ? $('#i_eraf').prop("checked", false) : $('#i_eraf').prop("checked", true);
                    response.d.Fcdi == "N" ? $('#i_fcdi').prop("checked", false) : $('#i_fcdi').prop("checked", true);

                    /* Tope/Saldo inicial */

                    $('#i_coi1 option').filter(function (i, e) { return $(e).val() == response.d.Coi1; }).prop('selected', 'selected');
                    $('#i_coi2 option').filter(function (i, e) { return $(e).val() == response.d.Coi2; }).prop('selected', 'selected');
                    $('#i_coi3 option').filter(function (i, e) { return $(e).val() == response.d.Coi3; }).prop('selected', 'selected');
                    $('#i_coi4 option').filter(function (i, e) { return $(e).val() == response.d.Coi4; }).prop('selected', 'selected');
                    $('#i_coi5 option').filter(function (i, e) { return $(e).val() == response.d.Coi5; }).prop('selected', 'selected');
                    $('#i_coi6 option').filter(function (i, e) { return $(e).val() == response.d.Coi6; }).prop('selected', 'selected');
                    $('#i_coi7 option').filter(function (i, e) { return $(e).val() == response.d.Coi7; }).prop('selected', 'selected');
                    $('#i_coi8 option').filter(function (i, e) { return $(e).val() == response.d.Coi8; }).prop('selected', 'selected');
                    $('#i_coi9 option').filter(function (i, e) { return $(e).val() == response.d.Coi9; }).prop('selected', 'selected');
                    $('#i_coi0 option').filter(function (i, e) { return $(e).val() == response.d.Coi0; }).prop('selected', 'selected');

                    $('#i_aci1').val(response.d.Aci1);
                    $('#i_aci2').val(response.d.Aci2);
                    $('#i_aci3').val(response.d.Aci3);
                    $('#i_aci4').val(response.d.Aci4);
                    $('#i_aci5').val(response.d.Aci5);
                    $('#i_aci6').val(response.d.Aci6);
                    $('#i_aci7').val(response.d.Aci7);
                    $('#i_aci8').val(response.d.Aci8);
                    $('#i_aci9').val(response.d.Aci9);
                    $('#i_aci0').val(response.d.Aci0);

                    /* M.Autom./Viajes */

                    $('#i_foho option').filter(function (i, e) { return $(e).val() == response.d.Foho; }).prop('selected', 'selected');
                    $('#i_fohm option').filter(function (i, e) { return $(e).val() == response.d.Fohm; }).prop('selected', 'selected');
                    $('#i_fohx option').filter(function (i, e) { return $(e).val() == response.d.Fohx; }).prop('selected', 'selected');
                    $('#i_fohj option').filter(function (i, e) { return $(e).val() == response.d.Fohj; }).prop('selected', 'selected');
                    $('#i_fohv option').filter(function (i, e) { return $(e).val() == response.d.Fohv; }).prop('selected', 'selected');
                    $('#i_fohs option').filter(function (i, e) { return $(e).val() == response.d.Fohs; }).prop('selected', 'selected');
                    $('#i_fohd option').filter(function (i, e) { return $(e).val() == response.d.Fohd; }).prop('selected', 'selected');

                    /* Acumulados */



                    /* Portal */
                    $('#i_login').val(response.d.Login);
                    $('#i_contrasena').val(response.d.Contrasena);

                    response.d.Pomo == "N" ? $('#i_pomo').prop("checked", false) : $('#i_pomo').prop("checked", true);
                    response.d.Pofi == "N" ? $('#i_pofi').prop("checked", false) : $('#i_pofi').prop("checked", true);
                    response.d.PuedeComunicar == "N" ? $('#i_PuedeComunicar').prop("checked", false) : $('#i_PuedeComunicar').prop("checked", true);
                    response.d.PuedeElegirResp == "N" ? $('#i_PuedeElegirResp').prop("checked", false) : $('#i_PuedeElegirResp').prop("checked", true);
                    response.d.Comoper == "N" ? $('#i_Comoper').prop("checked", false) : $('#i_Comoper').prop("checked", true);

                    $('#i_puesto').val(response.d.CodigoPuesto + " - " + response.d.Puesto);
                    $('#i_profesion').val(response.d.ProfesionLit);

                    $('#i_TratPortal').prop('checked', response.d.TratPortal == 'S' ? true : false);

                    //                    $('#i_imagen').css("background-image", "url('/images/core/t_usuario/0/"+response.d.Imagen+"')");

                    $("#i_imagen img").remove();

                    $('#i_imagen').append('<img src="/Carpetas/TrabFotos/' + instalacion_id + '/' + response.d.Imagen + '" style="width: 100%; max-width: 100%;">');

                    $('#selectImg option').filter(function (i, e) { return $(e).text() == response.d.Imagen; }).prop('selected', 'selected').change();

                    $('#divResultados, #divResultadosIncidencias').css("display", "none");

                    //$('#inci_fechad, #acum_fecha1').val("01/" + mesAct + "/" + anioAct);
                    $('#inci_fechad, #acum_fecha1, #geo_fecha1').val("01/01/" + anioAct);
                    $('#inci_fechah, #acum_fecha2, #geo_fecha2').val("31/12/" + anioAct);

                    if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' == '111') {
                        console.log("111");
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/Get_SaldosTrabajador",
                            data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldo option:selected').val() + "'}",
                            dataType: "json",
                            success: function (result) {
                                var _html = '';
                                $('#divSaldos tbody').html(_html);

                                for (var i = 0; i < result.d.length; i++) {
                                    _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                                    _html += '<td>' + result.d[i].NombreInci + '</td>';
                                    _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDias + '</td>';
                                    _html += '</tr>';
                                }

                                $('#divSaldos tbody').append(_html);
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante consulta saldos");
                            }
                        });
                    }

                    if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' == '136') {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/Get_SaldosTrabajadorZFPam",
                            data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldoPam option:selected').val() + "'}",
                            dataType: "json",
                            success: function (result) {
                                var _html = '';
                                $('#divSaldosPam tbody').html(_html);

                                for (var i = 0; i < result.d.length; i++) {
                                    _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                                    _html += '<td>' + result.d[i].NombreInci + '</td>';
                                    _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                                    _html += '<td>' + result.d[i].SaldoObligadoAlza + '</td>';
                                    _html += '<td>' + result.d[i].SaldoObligadoBaja + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDias + '</td>';
                                    _html += '</tr>';
                                }

                                $('#divSaldosPam tbody').append(_html);
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante consulta saldos");
                            }
                        });
                    }

                    

                    /* Otros */
                    response.d.Hoex == "S" ? $('#i_hoex').prop("checked", true) : $('#i_pomo').prop("checked", false);
                    response.d.Maob == 1 ? $('#i_maob').prop("checked", true) : $('#i_maob').prop("checked", false);
                    response.d.Mail == 1 ? $('#i_mail').prop("checked", true) : $('#i_mail').prop("checked", false);
                    response.d.Rele == "R" ? $('#i_rele').prop("checked", true) : $('#i_rele').prop("checked", false);
                    response.d.TryOut == "S" ? $('#i_tryout').prop("checked", true) : $('#i_tryout').prop("checked", false);


                    /* DOCUMENTOS */

                    $('#tablaAllDocs').DataTable().clear().draw();

                    $('#tablaAllDocs').DataTable({
                        columns: [
                            { data: "Identificador" },
                            { data: "Origen" },
                            { data: "Nombre" },
                            { data: "NombreFichero" },
                            { data: "FechaSubidaStr" },
                            { data: "RequiereFirma" },
                            { data: "FecFirmaStr" },
                            { data: "Consentimiento" },
                            { data: "AcuseRecibo" },
                            { data: "Dispositivo" }
                        ],
                        "order": [[0, "asc"]],
                        language: { url: "../../../js/inspiniaPlugins/dataTables/spanish.json" },
                        "sDom": 'l<"toolbar">frtip',
                        "info": true,
                        "bPaginate": false,
                        "bJQueryUI": true,
                        "bLengthChange": false,
                        scrollY: '35vh',
                        "bFilter": true,
                        "bSort": true,
                        "bDeferRender": true,
                        destroy: true,
                        "iDisplayLength": 20,
                        data: response.d.ListaDocumentos
                    });

                    $('#derecha').css("width", "74%");

                    cambiarImagen();
                    ocultarGrid();
                    $('#divBuscador').hide();
                    $('#divIconos').hide();
                    $('#imgCancelar').hide();

                },
                error: function () {
                    console.log("Error");
                }
            });
        }

        function ocultar_campos() {
            //Si no tiene la opcion Mostrar banco
            if ("<%=_mn.login_datos.instalacion_datos.MostrarBan %>" == "N") {
                $('#p_banco').hide();
            }
            //Si no tiene Portal
            if ("<%=_mn.login_datos.instalacion_datos.TieneRH %>" == "N") {
                //$('#enlacesPortal').remove();
                $('[id$=ppuesto]').hide();
            }
            //Si no tiene Nomina
            if ("<%=_mn.login_datos.instalacion_datos.TieneNO %>" == "N") {
                $('#divDatosNomina').hide();
            } else {
                $('#tabs-1 input, #tabs-1 select').prop('disabled', true);
                $('#selectImg, #i_email2').prop('disabled', false);
            }

            // Elgoibar mostrar pestaña TopeSaldo al gestor de la otra empresa
            $('.soloelgoibar').hide();
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '124') {
                if ('<%=_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA %>' == 'S') {
                    $('.soloelgoibar').show();
                }
                if ((<%=_mn.login_datos.PerfilGestionId%>) == (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>)) {
                    $('.soloelgoibar').show();
                }
            }
            else {
                if ('<%=_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA %>' == 'S') {
                    $('.soloelgoibar').show();
                }
                if ((<%=_mn.login_datos.PerfilGestionId%>) == (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>)) {
                    $('.soloelgoibar').show();
                }
            }

            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '139') {
                $('#divDatosNomina').hide();
            }

            //Si no tiene CP
            if ("<%=_mn.login_datos.instalacion_datos.TieneCP %>" == "N") {

                //$($("#tabs").find("li")[1]).hide();
                //$($("#tabs").find("li")[2]).hide();
                //$($("#tabs").find("li")[3]).hide();
                //$($("#tabs").find("li")[4]).hide();
                //$($("#tabs").find("li")[5]).hide();
                //$($("#tabs").find("li")[6]).hide();
                //$($("#tabs").find("li")[7]).hide();
                //$($("#tabs").find("li")[8]).hide();

                $("#t-cp").hide();
                $("#t-incig").hide();
                $("#t-corre").hide();
                $("#t-tope").hide();
                $("#t-viaje").hide();
                $("#t-marca").hide();
                $("#t-geo").hide();
                $("#t-inci").hide();

                $("#ppofi").hide();
            }

            //Si no es personal y si tiene CP
            if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) && (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "N") {
                //$($("#tabs").find("li")[1]).hide();
                //$($("#tabs").find("li")[2]).hide();
                //$($("#tabs").find("li")[3]).hide();
                //$($("#tabs").find("li")[4]).hide();
                //$($("#tabs").find("li")[5]).hide();

                //// Si no es Personal siempre se ocultan Marcajes e Incidencias
                //$($("#tabs").find("li")[6]).hide();
                //$($("#tabs").find("li")[7]).hide();
                //$($("#tabs").find("li")[8]).hide();

                $("#t-cp").hide();
                $("#t-incig").hide();
                $("#t-corre").hide();
                $("#t-tope").hide();
                $("#t-viaje").hide();
                $("#t-marca").hide();
                $("#t-geo").hide();
                $("#t-inci").hide();


                $("#ppofi").remove();
                $("#PuedeComunicar").remove();
                $('#PuedeElegirResp').remove();
                $('#Comoper').remove();
            }

            if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) && (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "S") {
                console.log("proaqui no");
                //$($("#tabs").find("li")[1]).show();
                //$($("#tabs").find("li")[2]).show();
                //$($("#tabs").find("li")[3]).show();
                //$($("#tabs").find("li")[4]).show();
                //$($("#tabs").find("li")[5]).show();
                //$($("#tabs").find("li")[6]).show();
                //$($("#tabs").find("li")[7]).show();
                //$($("#tabs").find("li")[8]).show();

                $("#t-cp").hide();
                $("#t-incig").hide();
                $("#t-corre").hide();
                $("#t-tope").hide();
                $("#t-viaje").hide();
                $("#t-marca").hide();
                $("#t-geo").hide();
                $("#t-inci").hide();
                $("#t-salresto").hide();

                $('.soloDirectivo').show();
                $('.IrizarOculta').show();
            }

            // Zahor
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '108') {
                if ('<%=_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA %>' == 'S') {
                    $('.soloDirectivo').show();
                    $('.ocultaportal').show();
                    $('.soloMaier').show();
                    $('.IrizarOculta').show();
                    $($("#tabs").find("li")[16]).hide(); /*Externos*/
                    $($("#tabs").find("li")[15]).hide(); /*Academicos*/
                    $($("#tabs").find("li")[13]).hide(); /*Otros -solo matrici-*/
                    $($("#tabs").find("li")[12]).hide(); /*Saldos ZFPam*/
                    $($("#tabs").find("li")[11]).hide(); /*Saldos ZFLezama*/
                }
            }

            // Ocultar a todos menos IrizarEM estas pestanas
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' != '137') {
                $($("#tabs").find("li")[16]).hide(); /*Externos*/
                $($("#tabs").find("li")[15]).hide(); /*Academicos*/
            }

            // Ocultar o no la pestana Incidencias a Usuarios
            $("#t-inci").show();
            if ('<%=_mn.login_datos.maestroempresasadmin.Find(x => x.Id == _mn.login_datos.empresa_actual).PestaInci %>' == 'N' && '<%=_mn.login_datos.PerfilGestionId%>' != '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>') {
                $("#t-inci").hide();
            }
            $("#t-salresto").show();
            console.log("tapano");
            if ('<%=_mn.login_datos.maestroempresasadmin.Find(x => x.Id == _mn.login_datos.empresa_actual).PestaSaldo %>' == 'N') {
                console.log("tapasi");
                $("#t-salresto").hide();
            }

        }

        function cambiarEmpre() {
            $('#divDialogoCambEmpr .ErrorExisten').hide();

            $('#divDialogoCambEmpr').dialog({
                modal: true,
                width: 320,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cambiar Empresa") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: $('[id$=LbConfirmar]').text(),
                    click: function () {
                        var seguir = true;

                        $('#divDialogoCambEmpr .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            var _codiEmple = $('.selected').children('td:nth-child(2)').html().trim();
                            var _codiEmpre = $('#selectCambioEmpresa').val();
                            $('#divDialogoCambEmpr .ErrorExisten').hide();

                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/ComprobarTrabOtraEmpresa",
                                data: "{Codigo: '" + _codiEmple + "', Empresa:'" + _codiEmpre + "'}",
                                dataType: "json",
                                success: function (response) {
                                    if (response.d == 1) {
                                        $.ajax({
                                            type: "POST",
                                            contentType: "application/json; charset=utf-8",
                                            url: "MaestroTrabajadores.aspx/CambiarEmpresa",
                                            data: "{EmpresaId: '" + _codiEmpre + "', TrabId:'" + ClaveActual + "'}",
                                            dataType: "json",
                                            success: function (response) {
                                                mostrarGrid();
                                                load_data();
                                                console.log("Empleado cambiado de empresa correctamente.");
                                                $('#divDialogoCambEmpr').dialog("close");
                                            }
                                        });
                                    } else {
                                        $('#divDialogoCambEmpr .ErrorExisten').show();
                                    }

                                }
                            });
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoCambEmpr").dialog('close'); }); }
            });
        }


        function EditarCodigo() {
            $('#divDialogoEditCodi input').val('');
            $('#divDialogoEditCodi .error').remove();
            $('#divDialogoEditCodi input').removeClass('errorBefore');

            $('#divDialogoEditCodi').dialog({
                modal: true,
                width: 320,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Editar Código") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: $('[id$=LbConfirmar]').text(),
                    click: function () {
                        var seguir = true;

                        if ($('#editarCodigo').val().length != 4) {
                            $('#editarCodigo').addClass('errorBefore');
                            seguir = false;
                        }

                        $('#divDialogoEditCodi .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/EditarCodigo",
                                data: "{Codigo: '" + $('#editarCodigo').val() + "', TrabId:'" + ClaveActual + "'}",
                                dataType: "json",
                                success: function (response) {
                                    mostrarGrid();
                                    load_data();
                                    $('#divDialogoEditCodi').dialog("close");
                                }
                            });
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoEditCodi").dialog('close'); }); }
            });
        }

        var duplicar = false;

        function duplicarDato() {
            $('#divDialogoDuplicar input').val('');
            $('#divDialogoDuplicar .error').remove();
            $('#divDialogoDuplicar input').removeClass('errorBefore');
            $('#divDialogoDuplicar select option:eq(0)').prop('selected', 'selected');

            $('#divDialogoDuplicar').dialog({
                modal: true,
                width: 320,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Duplicar Trabajador") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: $('[id$=LbConfirmar]').text(),
                    click: function () {
                        var seguir = true;

                        $('#divDialogoDuplicar input.recorre').each(function () {
                            if ($(this).val().length == 0) {
                                $(this).addClass('errorBefore');
                                seguir = false;
                            }
                        });

                        $('#divDialogoDuplicar .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            duplicar = true;
                            validarDato();
                            $(this).dialog("close");
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        duplicar = false;
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { duplicar = false; $("#divDialogoDuplicar").dialog('close'); }); }
            });
        }

        function completarDatos() {

            $('#divDialogoCompletar select option:eq(0)').prop('selected', 'selected');

            $('#divDialogoCompletar').dialog({
                modal: true,
                width: 400,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Completar Trabajador") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Completar") %>',
                    click: function () {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/CompletarDatosTrabajador",
                            data: "{" +
                                "TrabId       : '" + ClaveActual + "', " +
                                "TrabIdOrigen : '" + $('#completaTraba option:selected').val() + "' " +
                                "}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d != "") {
                                    $().toastmessage('showErrorToast', response.d);
                                } else {
                                    $('.selected').click();
                                    $("#divDialogoCompletar").dialog('close');
                                    $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Datos completados correctamente")%>');
                                }
                            },
                            error: function (result) {
                                console.log("Se ha producido un error al completar datos.");
                            }
                        });
                    }
                }, {
                        text: $('[id$=LbCancelar]').text(),
                        click: function () {
                            duplicar = false;
                            $(this).dialog("close");
                        }
                    }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { duplicar = false; $("#divDialogoCompletar").dialog('close'); }); }
            });
        }

        function ComprobarCodigoTrabajador() {
            $('#duplicaNombre').val('').prop('disabled', false).removeClass('errorBefore');
            $('#duplicaApe1').val('').prop('disabled', false).removeClass('errorBefore');
            $('#duplicaApe2').val('').prop('disabled', false).removeClass('errorBefore');
            //if ($('#' + inputExisteCod).val().length == 4) {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ComprobarCodigo",
                data: "{Codigo: '" + $('#' + inputExisteCod).val() + "', Identificador:'-1'}",
                dataType: "json",
                success: function (response) {
                    if (response.d == 1) {
                        $('#' + inputExisteCod).addClass('errorBefore');
                        $('#' + inputExisteCod).after("<span class='error existeCodigoTrab'>" + $('[id$=LbCodigoExiste]').text() + "</span>");
                    } else {
                        $('#' + inputExisteCod).removeClass('errorBefore');
                        $('#' + inputExisteCod).addClass('correcto');
                        setTimeout(function () {
                            $('#' + inputExisteCod).removeClass('correcto');
                        }, 500);
                        $('.existeCodigoTrab').remove();
                        if ('<%=_mn.login_datos.instalacion_datos.TieneNO %>' == 'S') {
                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/ComprobarCodigoEnNomina",
                                data: "{CodigoTrabajador:'" + $('#' + inputExisteCod).val() + "'}",
                                dataType: "json",
                                success: function (response) {
                                    if (response.d.Identificador != "-9999") {
                                        $('#duplicaNombre').val(response.d.Nombre).prop('disabled', true).removeClass('errorBefore');
                                        $('#duplicaApe1').val(response.d.Apellido1).prop('disabled', true).removeClass('errorBefore');
                                        $('#duplicaApe2').val(response.d.Apellido2).prop('disabled', true).removeClass('errorBefore');
                                    } else {
                                        $('#duplicaNombre').val('').prop('disabled', false).removeClass('errorBefore');
                                        $('#duplicaApe1').val('').prop('disabled', false).removeClass('errorBefore');
                                        $('#duplicaApe2').val('').prop('disabled', false).removeClass('errorBefore');
                                    }

                                },
                                error: function (result) {
                                    console.log("Se ha producido un error al comprobar trabajador en nómina.");
                                }
                            });
                        }
                    }
                }
            });
            //} else {
            //    $('#' + inputExisteCod).addClass('errorBefore');
            //}
        }

        var inputExisteCod;

        function iniciarEventos() {
            //let myMap;
            //var delay = (function () {
            //    var timer = 0;
            //    return function (callback, ms) {
            //        clearTimeout(timer);
            //        timer = setTimeout(callback, ms);
            //    };
            //})();
            $('#btnModalExcel').click(Get_Excel);
            /*$('#exportSaldosGen').click(Get_ExcelSaldosGenerico);*/
            $('#geo_fecha1').datepicker();
            $('#geo_fecha2').datepicker();
            cambiarContrasena();
            $('#tablaMaestra tbody').on('click', 'tr', click_tabla);
            $('[id$=ImgValidar]').click(validarDato);
            $('[id$=ImgBorrar]').click(borrarDato);
            $('#imgCancelar').click(mostrarGrid);
            $('[id$=ImgAnadir]').click(nuevoDato);
            $('#imgDuplicar').click(duplicarDato);
            $('#imgCompletar').click(completarDatos);
            $('#imgCambEmpr').click(cambiarEmpre);
            $('#imgBuscar').click(function () {
                $("#divBusqueda").dialog("open");
            });

            $('#btnCalendario').click(function () {
                window.open("/Asp/Modulos/CP/Calendario.aspx?Turno=" + $('#i_cale option:selected').val() + "&TurnoTrabId=" + $('.selected').children('td:nth-child(1)').html() + "&Anio=" + <%=DateTime.Today.Year%>, "targetWindow", "toolbar=no, location=no, status=no, menubar=no, scrollbars=yes, resizable=no, width=850, height=500");
            });
            document.getElementById('i_tipo').addEventListener('click', (event) => {
                event.target.value === "2" ? document.getElementById('geo_fecha2').classList.add('invisible') : document.getElementById('geo_fecha2').classList.remove('invisible');
            });
            $('#imgBuscarGeo').click(initMap);
            $('#i_codigo').keyup(comprobarCodigo);
            $('#selectImg').change(cambiarImagen);
            $('#imgBuscarAcum').click(listaAcumulados);
            $('#imgBuscarInci').click(listaIncidencias);
            $('#imgEditCodi').click(EditarCodigo);
            $('#enlaceDocu').click(listarDocu);
            $('#enlaceMand').click(listarMandos);
            $('#enlaceResp').click(listarResponsables);
            $('#tablaAllDocs').on('click', 'td', descargarDocumento);
            $('#enlaceCur').click(listarCursos, "");
            $('#enlaceCapa').click(listarCapacidades);
            $('#enlaceRies').click(listarRiesgos);

            $('#enlace1').click(function () {
                listarCursos(" and t_maestrocursosln.area_id <> 11 and t_maestrocursosln.area_id <> 4 "); /*Formacion (area_id <> 11 and area_id <> 4)*/
            });
            $('#enlace2').click(function () {
                listarCursos(" and t_maestrocursosln.area_id = 4 "); /*Autorizaciones area_id = 4*/
            });
            $('#enlace3').click(function () {
                listarCursos(" and t_maestrocursosln.area_id = 11 "); /*ITPR area_id = 11*/
            });
            $('#enlace4').click(function () {
                listarFormacionExterna(""); /*Formacion Externa*/
            });
            $('#enlace5').click(function () {
                listarHcoPuestos(""); /*Hco. Puestos*/
            });
            $('#enlace6').click(function () {
                listarSanciones(""); /*Sanciones*/
            });
            $('#enlace7').click(function () {
                listarMedico(""); /*Sanitario*/
            });



            $('#enlace8').click(listarCursos, "todos"); /*Ficha*/




            $('#enlaceViaje').click(function () {
                window.open('/Asp/Modulos/CP/TrabajadoresIncPermitidas.aspx?Trabajador=' + $('.selected').children('td:nth-child(2)').html());
            });
            $('#enlaceRotar').click(function () {
                window.open('/Asp/Modulos/CP/HorariosGrupos.aspx');
            });
            $('#enlaceSituaciones').click(function () {
                window.open('/Asp/Modulos/CP/TrabajadoresSituaciones.aspx?Trabajador=' + $('.selected').children('td:nth-child(2)').html());
            });
            $('#btnAdjuntarDoc').click(function () {
                open('/Asp/Modulos/SubidaDocAvisos.aspx?Tipo=Trab&Id=' + ClaveActual, '', 'top=150,left=350,width=650,height=450');
            });

            $('#exportSachs').click(function () {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ExcelSaldosZFSachs_Previo",
                    data: "{Anio:'" + $('#slc_aniosaldo').val() + "'}",
                    dataType: "json",
                    success: function (response) {
                        $('[id$=BtDescargarExcelTopes]').click();
                    },
                    error: function (result) {
                        console.log("Se ha producido un error al comprobar trabajador en nómina.");
                    }
                });
            });

            $('#exportSachsPam').click(function () {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ExcelSaldosZFSachsPam_Previo",
                    data: "{Anio:'" + $('#slc_aniosaldoPam').val() + "'}",
                    dataType: "json",
                    success: function (response) {
                        $('[id$=BtDescargarExcelTopesPam]').click();
                    },
                    error: function (result) {
                        console.log("Se ha producido un error al comprobar trabajador en nómina.");
                    }
                });
            });

            $('#exportSaldosGen').click(function (event) {
                event.preventDefault();
                Get_ExcelSaldosGenerico();
            });



            $('#i_dni').keyup(letraDni);
            $('#i_tipodni').change(letraDni);

            $('#i_provincia').change(loadDropPobl);

            $('#n_codi').blur(function (e) {
                //$('#btnCompruebaNuevoTrab').attr("disabled", true).addClass("ui-state-disabled");

                if (!isNaN($(this).val())) {

                    var _codTrab = pad($(this).val(), <%=_mn.login_datos.instalacion_datos.DigitosTrab%>);

                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "MaestroTrabajadores.aspx/ComprobarCodigo",
                        data: "{Codigo:'" + _codTrab + "', Identificador:'-1'}",
                        dataType: "json",
                        success: function (response) {
                            if (response.d == 0) {
                                $('#btnCompruebaNuevoTrab').attr("disabled", false).removeClass("ui-state-disabled");
                                if ('<%=_mn.login_datos.instalacion_datos.TieneNO %>' == 'S') {
                                    $.ajax({
                                        type: "POST",
                                        contentType: "application/json; charset=utf-8",
                                        url: "MaestroTrabajadores.aspx/ComprobarCodigoEnNomina",
                                        data: "{CodigoTrabajador:'" + _codTrab + "'}",
                                        dataType: "json",
                                        success: function (response) {
                                            if (response.d.Identificador != "-9999") {
                                                $('#n_nomb').val(response.d.Nombre).prop('disabled', true);
                                                $('#n_ape1').val(response.d.Apellido1).prop('disabled', true);
                                                $('#n_ape2').val(response.d.Apellido2).prop('disabled', true);
                                            } else {
                                                $('#n_nomb').val('').prop('disabled', false);
                                                $('#n_ape1').val('').prop('disabled', false);
                                                $('#n_ape2').val('').prop('disabled', false)
                                            }

                                            $('#btnCompruebaNuevoTrab').attr("disabled", false).removeClass("ui-state-disabled");
                                        },
                                        error: function (result) {
                                            console.log("Se ha producido un error al comprobar trabajador en nómina.");
                                        }
                                    });
                                }
                            } else {
                                $('#btnCompruebaNuevoTrab').attr("disabled", true).addClass("ui-state-disabled");
                                $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "El código de trabajador ya existe")%>');
                            }
                        },
                        error: function (result) {
                            console.log("Se ha producido un error al comprobar trabajador en CP.");
                        }
                    });
                }
            });

            $('#duplicaCodigo, #editarCodigo').keyup(function () {
                inputExisteCod = $(this).attr('id');
                if ('<%=_mn.login_datos.instalacion_datos.TieneNO %>' == 'S') {
                    ComprobarCodigoTrabajador();
                }
            });

            $('#selectCambioEmpresa').change(function () {
                $('#divDialogoCambEmpr .ErrorExisten').hide();
            });

            $('input').blur(hayError);
            $('.lupaTraba').click(lupaTrabaDH);
            $('.lupaSec').click(lupaSec);

            $('#tablaModalSec tbody').on('click', 'tr', function () {
                $('#' + idText).val($(this).children('td:nth-child(1)').html());
                $('#' + codText).val($(this).children('td:nth-child(2)').html());
                $('#' + nomText).val($(this).children('td:nth-child(3)').html());

                $('input').removeClass('errorBefore');
                $('#divModalLupaSec').dialog('close');

                $('#' + codText).addClass('correcto');
                $('#' + nomText).addClass('correcto');
                setTimeout(function () {
                    $('#' + codText).removeClass('correcto');
                    $('#' + nomText).removeClass('correcto');
                }, 500);
            });

            $('#tablaResultados').on('draw.dt', function () {
                var cont = 0;
                var datoAnterior = "";
                var table = $('#tablaResultados').DataTable();

                $('#tablaResultados tbody tr').each(function (index, value) {
                    $('.ui-tooltip').css("display", "none");
                    var row = $(this).closest('tr');

                    // Poner el tootltip a cada linea
                    var data = table.cell(this, 15).data();
                    if (data != undefined || data != null) {
                        $(this).closest('tr').prop('title', data);
                        $("#tablaResultados tr").tooltip({
                            content: function () { return $(this).attr('title'); },
                            track: true
                        });
                    }

                    // Si devuelve #99998 ocultamos celdas y centramos
                    var _id = $('#tablaResultados tr:nth-child(1) td:nth-child(1)').html();

                    if (_id == '#99998') {
                        $('#tablaResultados tr td:not(:nth-child(3))').css('display', 'none');
                        $('#tablaResultados tr td:nth-child(3)').prop('colspan', '15').css('text-align', 'center');
                    }

                    // Ocultar columna 'Otras'
                    var data = table.cell(this, 9).data();
                    if (data == '0') { row.children('td:nth-child(10)').html(''); }

                    // Ocultar columna 'Total'
                    var data = table.cell(this, 10).data();
                    if (data == '0') { row.children('td:nth-child(11)').html(''); }

                    // Ocultar columna 'Diferencias' y colorear segun positivo/negativo
                    var data = table.cell(this, 12).data();
                    if (data == '0') { row.children('td:nth-child(13)').html(''); }

                    if (data > 0) { row.children('td:nth-child(13)').css('color', 'green'); }
                    else { row.children('td:nth-child(13)').css('color', 'red'); }

                    // Si tiene incidencia, se printa en los horarios
                    var data = table.cell(this, 19).data();
                    if (data != '') {
                        row.children('td:nth-child(5)').css('display', 'none');
                        row.children('td:nth-child(6)').css('display', 'none');
                        row.children('td:nth-child(7)').css('display', 'none');
                        row.children('td:nth-child(4)').prop('colspan', '4').html(data);
                    }

                });
            });

            $('#tablaResultadosIncidencias').on('draw.dt', function () {
                var table = $('#tablaResultadosIncidencias').DataTable();

                $('#tablaResultadosIncidencias tbody td').each(function (index, value) {
                    var data = table.cell(this).data();
                    if (data == 0) { $(this).html(''); }
                });
            });

            $('#tablaModal tbody').on('click', 'tr', function () {
                $('#' + inputCodigo).val($(this).children('td:nth-child(2)').html());
                $('#' + inputCodigo + '2').val($(this).children('td:nth-child(3)').html());

                $('#' + inputCodigo + ',#' + inputCodigo + '2').removeClass('errorBefore');
                $('#divModalLupa').dialog('close');

                $('#' + inputCodigo + ',#' + inputCodigo + '2').addClass('correcto');
                setTimeout(function () {
                    $('#' + inputCodigo + ',#' + inputCodigo + '2').removeClass('correcto');
                }, 500);
            });

            $('#imgGeneraInci').click(function () {
                $('#divDialogoIncidencias').dialog("open");
            });

            $('#imgGeneraInciTS').click(function () {
                $('#divDialogoIncidenciasTS').dialog("open");
            });

            $("[id$=BtDescargarEXCEL]").click(function () {
                $('#divExport').dialog("close");
                $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Iniciando descarga")%>');
            });

            $('#imgExport').click(function () {
                $('#divExport').dialog({
                    modal: true,
                    resizable: false,
                    width: 180,
                    //title: 'PDF, EXCEL, WORD',
                    title: 'EXCEL',
                    show: {
                        effect: "Slide",
                        duration: 1000
                    },
                    hide: {
                        effect: "Slide",
                        duration: 1000
                    },
                    buttons: [{
                        text: $('[id$=LbCerrar]').text(),
                        click: function () {
                            $(this).dialog("close");
                        }
                    }],
                    open: function (event, ui) {
                        $(this).parent().appendTo("form");
                        $('.ui-widget-overlay').bind('click', function () {
                            $("#divExport").dialog("close");
                        });
                    }
                });
            });

            $('#divDialogoIncidencias').dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                width: 1050,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Asignar Incidencias") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: $('[id$=LbConfirmar]').text(),
                    click: function () {
                        var seguir = true;

                        $('#divDialogoIncidencias .valVacio').each(function () {
                            if ($(this).val().length == 0) {
                                $(this).addClass('errorBefore');
                                seguir = false;
                            }
                        });

                        $('#divDialogoIncidencias .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/AsignarIncidenciasFicha",
                                data: "{ " +
                                    "DesdeEmple: '" + $('[id$=i_desdeTraba]').val() + "', HastaEmple:'" + $('[id$=i_hastaTraba]').val() + "', " +
                                    "DesdeSecci: '" + $('#inputdesdeSecCod').val() + "', HastaSecci:'" + $('#inputhastaSecCod').val() + "', " +
                                    "Incid01:'" + $('#selectInci01 option:selected').val() + "', Valor01:'" + $('#valorInci01').val() + "', GenerarSiNoViene01:'" + ($('#checkAus01').is(':checked') ? "S" : "N") + "', RespetarActual01:'" + ($('#checkRes01').is(':checked') ? "S" : "N") + "', " +
                                    "Incid02:'" + $('#selectInci02 option:selected').val() + "', Valor02:'" + $('#valorInci02').val() + "', GenerarSiNoViene02:'" + ($('#checkAus02').is(':checked') ? "S" : "N") + "', RespetarActual02:'" + ($('#checkRes02').is(':checked') ? "S" : "N") + "', " +
                                    "Incid03:'" + $('#selectInci03 option:selected').val() + "', Valor03:'" + $('#valorInci03').val() + "', GenerarSiNoViene03:'" + ($('#checkAus03').is(':checked') ? "S" : "N") + "', RespetarActual03:'" + ($('#checkRes03').is(':checked') ? "S" : "N") + "', " +
                                    "Incid04:'" + $('#selectInci04 option:selected').val() + "', Valor04:'" + $('#valorInci04').val() + "', GenerarSiNoViene04:'" + ($('#checkAus04').is(':checked') ? "S" : "N") + "', RespetarActual04:'" + ($('#checkRes04').is(':checked') ? "S" : "N") + "', " +
                                    "Incid05:'" + $('#selectInci05 option:selected').val() + "', Valor05:'" + $('#valorInci05').val() + "', GenerarSiNoViene05:'" + ($('#checkAus05').is(':checked') ? "S" : "N") + "', RespetarActual05:'" + ($('#checkRes05').is(':checked') ? "S" : "N") + "', " +
                                    "Incid06:'" + $('#selectInci06 option:selected').val() + "', Valor06:'" + $('#valorInci06').val() + "', GenerarSiNoViene06:'" + ($('#checkAus06').is(':checked') ? "S" : "N") + "', RespetarActual06:'" + ($('#checkRes06').is(':checked') ? "S" : "N") + "', " +
                                    "Incid07:'" + $('#selectInci07 option:selected').val() + "', Valor07:'" + $('#valorInci07').val() + "', GenerarSiNoViene07:'" + ($('#checkAus07').is(':checked') ? "S" : "N") + "', RespetarActual07:'" + ($('#checkRes07').is(':checked') ? "S" : "N") + "', " +
                                    "Incid08:'" + $('#selectInci08 option:selected').val() + "', Valor08:'" + $('#valorInci08').val() + "', GenerarSiNoViene08:'" + ($('#checkAus08').is(':checked') ? "S" : "N") + "', RespetarActual08:'" + ($('#checkRes08').is(':checked') ? "S" : "N") + "', " +
                                    "Incid09:'" + $('#selectInci09 option:selected').val() + "', Valor09:'" + $('#valorInci09').val() + "', GenerarSiNoViene09:'" + ($('#checkAus09').is(':checked') ? "S" : "N") + "', RespetarActual09:'" + ($('#checkRes09').is(':checked') ? "S" : "N") + "', " +
                                    "Incid10:'" + $('#selectInci10 option:selected').val() + "', Valor10:'" + $('#valorInci10').val() + "', GenerarSiNoViene10:'" + ($('#checkAus10').is(':checked') ? "S" : "N") + "', RespetarActual10:'" + ($('#checkRes10').is(':checked') ? "S" : "N") + "', " +
                                    "Incid11:'" + $('#selectInci11 option:selected').val() + "', Valor11:'" + $('#valorInci11').val() + "', GenerarSiNoViene11:'" + ($('#checkAus11').is(':checked') ? "S" : "N") + "', RespetarActual11:'" + ($('#checkRes11').is(':checked') ? "S" : "N") + "', " +
                                    "Incid12:'" + $('#selectInci12 option:selected').val() + "', Valor12:'" + $('#valorInci12').val() + "', GenerarSiNoViene12:'" + ($('#checkAus12').is(':checked') ? "S" : "N") + "', RespetarActual12:'" + ($('#checkRes12').is(':checked') ? "S" : "N") + "', " +
                                    "Incid13:'" + $('#selectInci13 option:selected').val() + "', Valor13:'" + $('#valorInci13').val() + "', GenerarSiNoViene13:'" + ($('#checkAus13').is(':checked') ? "S" : "N") + "', RespetarActual13:'" + ($('#checkRes13').is(':checked') ? "S" : "N") + "', " +
                                    "Incid14:'" + $('#selectInci14 option:selected').val() + "', Valor14:'" + $('#valorInci14').val() + "', GenerarSiNoViene14:'" + ($('#checkAus14').is(':checked') ? "S" : "N") + "', RespetarActual14:'" + ($('#checkRes14').is(':checked') ? "S" : "N") + "', " +
                                    "Incid15:'" + $('#selectInci15 option:selected').val() + "', Valor15:'" + $('#valorInci15').val() + "', GenerarSiNoViene15:'" + ($('#checkAus15').is(':checked') ? "S" : "N") + "', RespetarActual15:'" + ($('#checkRes15').is(':checked') ? "S" : "N") + "', " +
                                    "Incid16:'" + $('#selectInci16 option:selected').val() + "', Valor16:'" + $('#valorInci16').val() + "', GenerarSiNoViene16:'" + ($('#checkAus16').is(':checked') ? "S" : "N") + "', RespetarActual16:'" + ($('#checkRes16').is(':checked') ? "S" : "N") + "', " +
                                    "Incid17:'" + $('#selectInci17 option:selected').val() + "', Valor17:'" + $('#valorInci17').val() + "', GenerarSiNoViene17:'" + ($('#checkAus17').is(':checked') ? "S" : "N") + "', RespetarActual17:'" + ($('#checkRes17').is(':checked') ? "S" : "N") + "', " +
                                    "Incid18:'" + $('#selectInci18 option:selected').val() + "', Valor18:'" + $('#valorInci18').val() + "', GenerarSiNoViene18:'" + ($('#checkAus18').is(':checked') ? "S" : "N") + "', RespetarActual18:'" + ($('#checkRes18').is(':checked') ? "S" : "N") + "', " +
                                    "Incid19:'" + $('#selectInci19 option:selected').val() + "', Valor19:'" + $('#valorInci19').val() + "', GenerarSiNoViene19:'" + ($('#checkAus19').is(':checked') ? "S" : "N") + "', RespetarActual19:'" + ($('#checkRes19').is(':checked') ? "S" : "N") + "', " +
                                    "Incid20:'" + $('#selectInci20 option:selected').val() + "', Valor20:'" + $('#valorInci20').val() + "', GenerarSiNoViene20:'" + ($('#checkAus20').is(':checked') ? "S" : "N") + "', RespetarActual20:'" + ($('#checkRes20').is(':checked') ? "S" : "N") + "' " +
                                    "}",
                                dataType: "json",
                                success: function (response) {
                                    if (response.d == 1) {
                                        $('#divDialogoIncidencias').dialog("close");
                                        $('.selected').click();
                                    }
                                },
                                error: function (response) {
                                    console.log("Error al asignar incidencias.")
                                }
                            });
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoIncidencias").dialog('close'); }); }
            });

            $('#divDialogoIncidenciasTS').dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                width: 580,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Asignar Incidencias Tope/Saldo") %>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [{
                    text: $('[id$=LbConfirmar]').text(),
                    click: function () {
                        var seguir = true;

                        $('#divDialogoIncidenciaTS.valVacio').each(function () {
                            if ($(this).val().length == 0) {
                                $(this).addClass('errorBefore');
                                seguir = false;
                            }
                        });

                        $('#divDialogoIncidenciasTS .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/AsignarIncidenciasTS",
                                data: "{ " +
                                    "ValorTS: '" + $('#valorTS').val() + "', " +
                                    "DesdeEmple: '" + $('#inDesdeTrabTS').val() + "', HastaEmple:'" + $('#inHastaTrabTS').val() + "', " +
                                    "DesdeSecci: '" + $('#inDesdeSeccTS').val() + "', HastaSecci:'" + $('#inHastaSeccTS').val() + "', " +
                                    "Incid01:'" + $('#selectInciTS01 option:selected').val() + "', RespetarActual01:'" + ($('#checkResTS01').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid02:'" + $('#selectInciTS02 option:selected').val() + "', RespetarActual02:'" + ($('#checkResTS02').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid03:'" + $('#selectInciTS03 option:selected').val() + "', RespetarActual03:'" + ($('#checkResTS03').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid04:'" + $('#selectInciTS04 option:selected').val() + "', RespetarActual04:'" + ($('#checkResTS04').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid05:'" + $('#selectInciTS05 option:selected').val() + "', RespetarActual05:'" + ($('#checkResTS05').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid06:'" + $('#selectInciTS06 option:selected').val() + "', RespetarActual06:'" + ($('#checkResTS06').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid07:'" + $('#selectInciTS07 option:selected').val() + "', RespetarActual07:'" + ($('#checkResTS07').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid08:'" + $('#selectInciTS08 option:selected').val() + "', RespetarActual08:'" + ($('#checkResTS08').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid09:'" + $('#selectInciTS09 option:selected').val() + "', RespetarActual09:'" + ($('#checkResTS09').is(':checked') ? 'S' : 'N') + "', " +
                                    "Incid10:'" + $('#selectInciTS10 option:selected').val() + "', RespetarActual10:'" + ($('#checkResTS10').is(':checked') ? 'S' : 'N') + "', " +
                                    "segun01Enero:'" + $('#inDesde01Ene').val() + "' " +
                                    "}",
                                dataType: "json",
                                success: function (response) {
                                    if (response.d == 1) {
                                        $('#divDialogoIncidenciasTS').dialog("close");
                                        $('.selected').click();
                                    }
                                },
                                error: function (response) {
                                    console.log("Error al asignar incidencias.")
                                }
                            });
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoIncidenciasTS").dialog('close'); }); }
            });

            if (('<%=_mn.login_datos.PerfilGestionId %>' == '<%= NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL %>') ||
                (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "S" ||
                (<%="'"+_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA+"'"%>) == "S" ||
                (<%="'"+_mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA+"'"%>) == "S" ||
                (<%="'"+_mn.login_datos.ES_DIRECTOR_DELGRUPO+"'"%>) == "S" ||
                ((<%="'"+_mn.login_datos.instalacion_datos.IdInstalacion+"'"%>) == "136" && (<%="'"+_mn.login_datos.TIENEPERSONASASUCARGO+"'"%>) == "S")) {
                $("#divBusqueda").dialog({
                    resizable: true,
                    modal: true,
                    title: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Búsqueda")%>",
                    buttons: [{
                        text: $('[id$=LbBusqueda]').text(),
                        id: 'idLupaBuscar',
                        click: function () {
                            mostrarGrid();
                            load_data();
                            $(this).dialog("close");
                        }
                    }, {
                        text: $('[id$=LbNo]').text(),
                        click: function () {

                            $(this).dialog("close");
                        }
                    }],
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divBusqueda").dialog('close'); }); }
                });
            }

            $('#divBusqueda input').keypress(function (e) {
                if (e.keyCode == 13) {
                    $('#idLupaBuscar').click();
                }
            });


            $('#slc_aniosaldo').change(function () {
                console.log("cambio año");
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/Get_SaldosTrabajador",
                    data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldo option:selected').val() + "'}",
                    dataType: "json",
                    success: function (result) {
                        var _html = '';
                        $('#divSaldos tbody').html(_html);

                        for (var i = 0; i < result.d.length; i++) {
                            _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                            _html += '<td>' + result.d[i].NombreInci + '</td>';
                            _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                            _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                            _html += '<td>' + result.d[i].SaldoDias + '</td>';
                            _html += '</tr>';
                        }

                        $('#divSaldos tbody').append(_html);
                    },
                    error: function (result) {
                        console.log("Se ha producido un error durante consulta saldos");
                    }
                });
            });

            $('#slc_aniosaldoPam').change(function () {
                console.log("cambio año");
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/Get_SaldosTrabajadorZFPam",
                    data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldoPam option:selected').val() + "'}",
                    dataType: "json",
                    success: function (result) {
                        var _html = '';
                        $('#divSaldosPam tbody').html(_html);

                        for (var i = 0; i < result.d.length; i++) {
                            _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                            _html += '<td>' + result.d[i].NombreInci + '</td>';
                            _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                            _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                            _html += '<td>' + result.d[i].SaldoObligadoAlza + '</td>';
                            _html += '<td>' + result.d[i].SaldoObligadoBaja + '</td>';
                            _html += '<td>' + result.d[i].SaldoDias + '</td>';
                            _html += '</tr>';
                        }

                        $('#divSaldosPam tbody').append(_html);
                    },
                    error: function (result) {
                        console.log("Se ha producido un error durante consulta saldos");
                    }
                });
            });

            


            $('#i_imagen').click(function () {
                // Solo Personal o GestorGrupos pueden subir fotos
                if ((<%=_mn.login_datos.PerfilGestionId%>) == (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) ||
                    (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "S" ||
                    (<%="'"+_mn.login_datos.instalacion_datos.UsuFoto+"'"%>) == "S") {
                    $('#f_Upload').val('');

                    $('#divDialogoSubir').dialog({
                        closeOnEscape: false,
                        resizable: false,
                        modal: true,
                        title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Subir foto") %>',
                        width: '450px',
                        open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogo").dialog("close"); }); },
                        buttons: [{
                            text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Subir") %>',
                            click: function () {
                                var _seguir = true;

                                var _file = $('#f_Upload').val();

                                var texto = "";

                                if (_file.length == 0) {
                                    _seguir = false;
                                    texto += "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Falta seleccionar fichero")%> <br /> ";
                                }

                                if (_seguir) {
                                    sendFile();
                                } else {
                                    $().toastmessage('showErrorToast', texto);
                                }
                            }
                        }, {
                                text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cerrar") %>',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }],
                        open: function (event, ui) {
                            $('.ui-widget-overlay').bind('click', function () {
                                $("#divDialogoSubir").dialog('close');
                            });
                        }
                    });
                }
            });

            /*aqui*/
            $('#tablaResultadosIncidencias tbody').on('click', 'td:not(:nth-child(1)):not(:nth-child(2))', function () {
                var table = $('#tablaResultadosIncidencias').DataTable();
                var elcodigo = $(this).closest('tr').children('td:nth-child(1)').html();
                var currentInciNombre = $(this).closest('tr').children('td:nth-child(1)').html();
                var codigoNombreTrab = $(this).closest('tr').children('td:nth-child(2)').html();
                var _anho = $('#inci_fechad').val().substring($('#inci_fechad').val().length - 4, $('#inci_fechad').val().length);
                var titulo = currentInciNombre + " - " + codigoNombreTrab;
                console.log("titulo", titulo);
                mes = table.cell(this).index().column - 1;
                console.log("mes", mes);

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ModalClickTraba",
                    data: "{eltrab:'" + ClaveActual + "', ano:'" + _anho + "', mes:'" + mes + "', inci:'" + elcodigo + "'}",
                    dataType: "json",
                    success: function (response) {
                        if (response.d.length > 0) {
                            var str = '[';
                            for (var i = 0; i < response.d.length; i++) {
                                str += '["' + response.d[i].NombreDia + '", "' +
                                    response.d[i].FechaStr + '", "' +
                                    parseFloat(response.d[i].Valor).toFixed(2) + '"],';
                            }
                            str = str.substr(0, str.length - 1) + "]";
                            var dato = $.parseJSON(str);
                        }

                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/ComprobarTopesInci",
                            data: "{CodInci:'" + elcodigo + "'}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d != null) {
                                    titulo = 'Acumulado: ' + response.d.Acumulado + ' - Tope:  ' + response.d.Inci_Tope + " | " + titulo;
                                }

                                $('#divDialogoTraba').dialog({
                                    resizable: false,
                                    modal: true,
                                    height: 490,
                                    width: 'auto',
                                    show: {
                                        effect: "Slide",
                                        duration: 1000
                                    },
                                    hide: {
                                        effect: "Slide",
                                        duration: 1000
                                    },
                                    title: titulo,
                                    buttons: [{
                                        text: $('[id$=LbCerrar]').text(),
                                        click: function () {
                                            $('#divDialogoTraba').dialog("close");
                                        }
                                    }],
                                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoTraba").dialog('close'); }); }
                                });

                                $('#tablaTraba').DataTable().clear().draw();

                                var tituloDT = "Historico incidencias";

                                $('#tablaTraba').DataTable({
                                    "sDom": '<"H"Tflr>t<"F"ip>',
                                    "tableTools": {
                                        "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                                        "aButtons": [
                                            {
                                                "sExtends": "copy",
                                                "sTitle": tituloDT,
                                                "mColumns": [0, 1, 2],
                                                "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-copy'); }
                                            },
                                            {
                                                "sExtends": "csv",
                                                "sTitle": tituloDT,
                                                "mColumns": [0, 1, 2],
                                                "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                            },
                                            {
                                                "sExtends": "xls",
                                                "sTitle": tituloDT,
                                                "mColumns": [0, 1, 2],
                                                "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                            },
                                            {
                                                "sExtends": "pdf",
                                                "sTitle": tituloDT,
                                                "mColumns": [0, 1, 2],
                                                "sPdfMessage": currentInciNombre + '\t' + codigoNombreTrab,
                                                "sPdfSize": "legal",
                                                "bHeader": true,
                                                "bFooter": false,
                                                "sCharSet": "utf8",
                                                "sPdfSize": "tabloid",
                                                "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); },
                                            }
                                        ]
                                    },
                                    "aaSorting": [[1, "asc"]],
                                    "language": currentLang,
                                    "columnDefs": [
                                        { "type": "numeric-comma", targets: 2 },
                                        { type: 'date-eu', targets: 1 },
                                        { "width": "40%", "targets": 1 },
                                        { "sClass": "alignRight", "aTargets": [2] }
                                    ],
                                    "bSortClasses": false,
                                    "bPaginate": false,
                                    "bLengthChange": false,
                                    "bFilter": true,
                                    "bSort": true,
                                    "bInfo": true,
                                    "bJQueryUI": true,
                                    "bDeferRender": true,
                                    "bAutoWidth": true,
                                    destroy: true,
                                    scrollY: '245px',
                                    "iDisplayLength": 20,
                                    data: dato
                                });
                            }
                        });

                    },
                    error: function (xhr, status, error) {

                    }
                });
            });
        }

        function letraDni() {
            var dni = $('#i_dni').val();
            var valordrop = $('#i_tipodni').val();

            if (dni.length == 9 || dni.length == 11) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ComprobarNif",
                    data: "{Codigo: '" + dni + "', valordrop: " + valordrop + " }",
                    dataType: "json",
                    success: function (response) {
                        if (response.d != "Letra correcta") {
                            $('#i_dni').addClass('errorBefore');
                            $('#i_dni').focus().after("<span class='error faltaCodigo'>" + response.d + "</span>")
                        }
                        else {
                            $('.faltaCodigo').remove();
                            $('#i_dni').removeClass('errorBefore');
                            $('#i_dni').addClass('correcto');
                            setTimeout(function () {
                                $('#i_dni').removeClass('correcto');
                            }, 750);
                        }
                    }
                });
            } else {
                $('#i_dni').addClass('errorBefore');
            }
            if (dni.length == 0) {
                $('.faltaCodigo').remove();
                $('#i_dni').removeClass('errorBefore');
            }
        }

        function lupaSec() {
            var $this = $(this);
            idText = $this.prev('input[type=text]').attr('id');
            inputNom = $this.prev('input[type=text]');
            nomText = inputNom.attr('id');
            inputCod = inputNom.prev('input[type=text]');
            codText = inputCod.attr('id');


            var table = $('#tablaModalSec').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/LupaSecciones",
                data: "{}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '", "' + response.d[i].Codigo + '", "' + response.d[i].Nombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaModalSec').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "10%", "targets": 0 }],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });

                    $('#divModalLupaSec').dialog('open');

                    $('#tablaModalSec').DataTable().columns.adjust().draw();
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }
            });

            $('#divModalLupaSec').dialog({
                autoOpen: false,
                modal: true,
                width: 500,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalLupaSec").dialog('close'); }); }

            });
        }

        function cambiarImagen() {
            var imagen = $('#selectImg option:selected').val();
            $('#i_imagen img').remove();
            $('#i_imagen').append('<img src="' + imagen + '" style="width: 100%; max-width: 100%;">');
        }

        function hayError() {
            var bien = true;
            var idfallo = $(this).closest('div[id*=tabs]').attr('id');

            $('div[id=' + idfallo + '] .errorBefore').each(function () {
                bien = false;
            });

            if (bien) {
                var idfallo = $(this).closest('div[id*=tabs]').attr('id');
                $("#tabs ul li a[href*=" + idfallo + "]").closest('li').removeClass('tabsError');
            }
        }

        function click_tabla() {
            ocultar_campos();
            reestablecerCampos();
            //var container = L.DomUtil.get('myMap');
            //if (container != null) {
            //    container._leaflet_id = null;
            //    container.remove();
            //}

            PermitirClick = true;
            //            $('#tabs ul li').removeClass('tabsError');
            $('.error').remove();
            $('input').removeClass('errorBefore');
            $('#i_codigo').prop('disabled', true);

            if ($('[id$=PermisoModificar]').text() == 'N') {
                $('[id$=ImgValidar]').hide();
            }

            var table = $('#tablaMaestra').DataTable();
            table.$('tr.selected').removeClass('selected');
            table.$('td.colorear').removeClass('colorear');
            $(this).children('td').addClass('colorear');
            $(this).addClass('selected');
            ClaveActual = $('td', this).eq(0).text();
            ClaveCodTrab = $('td', this).eq(1).text();


            $('#i_trabajadorNombre').val($('td', this).eq(2).text());

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/Get_TrabajadorCP",
                data: "{Identificador:'" + ClaveActual + "'}",
                dataType: 'JSON',
                success: function (response) {
                    $('#i_trabajador').val(response.d.Trabajador);
                    $('#i_codigo').val(response.d.Codigo);
                    $('#i_nomb').val(response.d.Nomb);
                    $('#selectIdiomas').val(response.d.IdiomaId);
                    ClaveATrab = response.d.Trab_id;
                    TieneHuella = response.d.TieneHuella;

                    //                    $('[id$=DrpEmpresa] option').filter(function(i, e) { return $(e).val() == response.d.Empresa; }).prop('selected', 'selected');
                    //console.log(response.d.Empresa);
                    /* Generales */

                    $('#i_nombre').val(response.d.Nombre);
                    trabajadorseleccionado = response.d.Apellido1 + " " + response.d.Apellido2 + ", " + response.d.Nombre;
                    $('#i_apellido1').val(response.d.Apellido1);
                    $('#i_apellido2').val(response.d.Apellido2);
                    $('#i_fechanaci').val(response.d.FechaNacimientoStr);
                    $('#i_nacionalidad').val(response.d.Nacionalidad);
                    $('#i_sexo option').filter(function (i, e) { return $(e).val() == response.d.Sexo; }).prop('selected', 'selected');
                    $('#i_tipodni option').filter(function (i, e) { return $(e).val() == response.d.TipoDni; }).prop('selected', 'selected');
                    $('#i_dni').val(response.d.Dni);
                    $('#i_clavedomicilio option').filter(function (i, e) { return $(e).val() == response.d.ClaveDomicilio; }).prop('selected', 'selected');
                    $('#i_domicilio').val(response.d.Domicilio);
                    $('#i_numero').val(response.d.Numero);
                    $('#i_piso').val(response.d.Piso);
                    $('#i_letra').val(response.d.Letra);
                    $('#i_mano').val(response.d.Mano);
                    $('#i_cpostal').val(response.d.CPostal);
                    $('#i_provincia option').filter(function (i, e) { return $(e).val() == response.d.Provincia; }).prop('selected', 'selected').change();

                    setTimeout(function () {
                        $('#i_poblacion option').filter(function (i, e) { return $(e).val() == response.d.Poblacion; }).prop('selected', 'selected');
                    }, 800);


                    $('#i_pais option').filter(function (i, e) { return $(e).val() == response.d.Pais; }).prop('selected', 'selected');
                    $('#i_telefono1').val(response.d.Telefono1);
                    $('#i_telefono2').val(response.d.Telefono2);
                    $('#i_telefonoempresa').val(response.d.Telfempr);
                    $('#i_telefonoemergencia').val(response.d.Telfemer);
                    response.d.Carnet == "N" ? $('#i_carnet').prop("checked", false) : $('#i_carnet').prop("checked", true);
                    response.d.Pasapo == "N" ? $('#i_pasapo').prop("checked", false) : $('#i_pasapo').prop("checked", true);
                    $('#i_fechacarnet').val(response.d.FechaCarnetStr);
                    $('#i_fechapasapo').val(response.d.FechaPasapoStr);

                    $('#i_email').val(response.d.Email);
                    $('#i_email2').val(response.d.Email2);
                    $('#i_pdfContrasena').val(response.d.PdfContrasena);
                    $('#ccprov').val(response.d.CCprov);
                    $('#cccuenta').val(response.d.CCCuenta);
                    $('#ccdigi').val(response.d.CCdigi);
                    $('#i_estadocivil option').filter(function (i, e) { return $(e).val() == response.d.EstCivil; }).prop('selected', 'selected');
                    $('#i_numhijos').val(response.d.HijosHac);
                    $('#i_irpf').val(response.d.TpRetencion.toFixed(2));
                    $('#i_irpf_solic').val(response.d.IrpfSolic.toFixed(2));
                    $('#contrato').val(response.d.CodyDescContrato);
                    $('#bancolit').val(response.d.BancoLit);
                    $('#grupotarlit').val(response.d.GrupoTarifaLit);
                    $('#categorialit').val(response.d.CategoriaLit);
                    $('#i_profesion').val(response.d.ProfesionLit);
                    $('#discalit').val(response.d.DiscaLit);

                    if ('<%=_mn.login_datos.instalacion_datos.TieneNO %>' == 'S') {

                        $.ajax({
                            type: 'POST',
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/ComprobarCodigoEnNomina",
                            data: "{CodigoTrabajador: '" + $('#i_codigo').val() + "'}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d.Identificador != "-9999") {
                                    $('#divGenerales input, #divGenerales select').attr('disabled', true);
                                    $('#i_email2, #selectImg').prop('disabled', false);
                                } else {
                                    $('#divGenerales input, #divGenerales select').attr('disabled', false);
                                }
                                $('#i_carnet, #i_fechacarnet, #i_pasapo, #i_fechapasapo, #i_telefonoempresa, #i_telefonoemergencia').prop('disabled', false);
                            },
                            error: function (response) {
                                console.log("error datos nomina");
                            }
                        });
                    }

                    /* C.P. */

                    $('#i_tarj').val(response.d.Tarj);
                    $('#i_tar2').val(response.d.Tar2);
                    $('#i_trat option').filter(function (i, e) { return $(e).val() == response.d.Trat; }).prop('selected', 'selected');
                    $('#i_ftde').val(response.d.FtdeStr);
                    $('#i_ftha').val(response.d.FthaStr);

                    $('#i_cale option').filter(function (i, e) { return $(e).val() == response.d.Cale; }).prop('selected', 'selected');
                    $('#i_inco option').filter(function (i, e) { return $(e).val() == response.d.Inco; }).prop('selected', 'selected');
                    $('#i_gruh option').filter(function (i, e) { return $(e).val() == response.d.Gruh; }).prop('selected', 'selected');
                    $('#i_tegr option').filter(function (i, e) { return $(e).val() == response.d.GrupoTermiPermitidos; }).prop('selected', 'selected');
                    $('#i_menu option').filter(function (i, e) { return $(e).val() == response.d.Menu_id; }).prop('selected', 'selected');
                    $('#i_menum option').filter(function (i, e) { return $(e).val() == response.d.MenuMovil_id; }).prop('selected', 'selected');

                    response.d.Soci == "N" ? $('#i_soci').prop("checked", false) : $('#i_soci').prop("checked", true);
                    response.d.FicharMovil == "N" ? $('#i_FicharMovil').prop("checked", false) : $('#i_FicharMovil').prop("checked", true);
                    response.d.AjustarPlan == "N" ? $('#i_AjustarPlan').prop("checked", false) : $('#i_AjustarPlan').prop("checked", true);
                    response.d.CompletarMarcajes == "N" ? $('#i_CompletarMarcajes').prop("checked", false) : $('#i_CompletarMarcajes').prop("checked", true);
                    response.d.PuedeComunicar == "N" ? $('#i_PuedeComunicar').prop("checked", false) : $('#i_PuedeComunicar').prop("checked", true);
                    response.d.PuedeElegirResp == "N" ? $('#i_PuedeElegirResp').prop("checked", false) : $('#i_PuedeElegirResp').prop("checked", true);
                    response.d.Comper == "N" ? $('#i_Comoepr').prop("checked", false) : $('#i_Comoper').prop("checked", true);

                    $('#i_TratPortal').prop('checked', response.d.TratPortal == 'S' ? true : false);

                    response.d.Pano == "N" ? $('#i_pano').prop("checked", false) : $('#i_pano').prop("checked", true);
                    response.d.Canarias == "N" ? $('#i_canarias').prop("checked", false) : $('#i_canarias').prop("checked", true);
                    response.d.Maut == "N" ? $('#i_maut').prop("checked", false) : $('#i_maut').prop("checked", true);
                    response.d.FicharMovilGeo == "N" ? $('#i_ficharmovilgeo').prop("checked", false) : $('#i_ficharmovilgeo').prop("checked", true);
                    response.d.JRedu == "N" ? $('#i_jredu').prop("checked", false) : $('#i_jredu').prop("checked", true);
                    response.d.Foma == "N" ? $('#i_foma').prop("checked", false) : $('#i_foma').prop("checked", true);
                    response.d.Director == "N" ? $('#i_director').prop("checked", false) : $('#i_director').prop("checked", true);

                    $('#i_mepo').val(response.d.MepoStr);

                    /* Incidencias */

                    $('#i_inc1 option').filter(function (i, e) { return $(e).val() == response.d.Inc1; }).prop('selected', 'selected');
                    $('#i_inc2 option').filter(function (i, e) { return $(e).val() == response.d.Inc2; }).prop('selected', 'selected');
                    $('#i_inc3 option').filter(function (i, e) { return $(e).val() == response.d.Inc3; }).prop('selected', 'selected');
                    $('#i_inc4 option').filter(function (i, e) { return $(e).val() == response.d.Inc4; }).prop('selected', 'selected');
                    $('#i_inc5 option').filter(function (i, e) { return $(e).val() == response.d.Inc5; }).prop('selected', 'selected');
                    $('#i_inc6 option').filter(function (i, e) { return $(e).val() == response.d.Inc6; }).prop('selected', 'selected');
                    $('#i_inc7 option').filter(function (i, e) { return $(e).val() == response.d.Inc7; }).prop('selected', 'selected');
                    $('#i_inc8 option').filter(function (i, e) { return $(e).val() == response.d.Inc8; }).prop('selected', 'selected');
                    $('#i_inc9 option').filter(function (i, e) { return $(e).val() == response.d.Inc9; }).prop('selected', 'selected');
                    $('#i_in10 option').filter(function (i, e) { return $(e).val() == response.d.In10; }).prop('selected', 'selected');

                    $('#i_in11 option').filter(function (i, e) { return $(e).val() == response.d.In11; }).prop('selected', 'selected');
                    $('#i_in12 option').filter(function (i, e) { return $(e).val() == response.d.In12; }).prop('selected', 'selected');
                    $('#i_in13 option').filter(function (i, e) { return $(e).val() == response.d.In13; }).prop('selected', 'selected');
                    $('#i_in14 option').filter(function (i, e) { return $(e).val() == response.d.In14; }).prop('selected', 'selected');
                    $('#i_in15 option').filter(function (i, e) { return $(e).val() == response.d.In15; }).prop('selected', 'selected');
                    $('#i_in16 option').filter(function (i, e) { return $(e).val() == response.d.In16; }).prop('selected', 'selected');
                    $('#i_in17 option').filter(function (i, e) { return $(e).val() == response.d.In17; }).prop('selected', 'selected');
                    $('#i_in18 option').filter(function (i, e) { return $(e).val() == response.d.In18; }).prop('selected', 'selected');
                    $('#i_in19 option').filter(function (i, e) { return $(e).val() == response.d.In19; }).prop('selected', 'selected');
                    $('#i_in20 option').filter(function (i, e) { return $(e).val() == response.d.In20; }).prop('selected', 'selected');

                    $('#i_in21 option').filter(function (i, e) { return $(e).val() == response.d.In21; }).prop('selected', 'selected');
                    $('#i_in22 option').filter(function (i, e) { return $(e).val() == response.d.In22; }).prop('selected', 'selected');
                    $('#i_in23 option').filter(function (i, e) { return $(e).val() == response.d.In23; }).prop('selected', 'selected');
                    $('#i_in24 option').filter(function (i, e) { return $(e).val() == response.d.In24; }).prop('selected', 'selected');
                    $('#i_in25 option').filter(function (i, e) { return $(e).val() == response.d.In25; }).prop('selected', 'selected');
                    $('#i_in26 option').filter(function (i, e) { return $(e).val() == response.d.In26; }).prop('selected', 'selected');

                    $('#i_val1').val(response.d.Val1);
                    $('#i_val2').val(response.d.Val2);
                    $('#i_val3').val(response.d.Val3);
                    $('#i_val4').val(response.d.Val4);
                    $('#i_val5').val(response.d.Val5);
                    $('#i_val6').val(response.d.Val6);
                    $('#i_val7').val(response.d.Val7);
                    $('#i_val8').val(response.d.Val8);
                    $('#i_val9').val(response.d.Val9);
                    $('#i_va10').val(response.d.Va10);
                    $('#i_va11').val(response.d.Va11);
                    $('#i_va12').val(response.d.Va12);
                    $('#i_va13').val(response.d.Va13);
                    $('#i_va14').val(response.d.Va14);
                    $('#i_va15').val(response.d.Va15);
                    $('#i_va16').val(response.d.Va16);
                    $('#i_va17').val(response.d.Va17);
                    $('#i_va18').val(response.d.Va18);
                    $('#i_va19').val(response.d.Va19);
                    $('#i_va20').val(response.d.Va20);
                    $('#i_va21').val(response.d.Va21);
                    $('#i_va22').val(response.d.Va22);
                    $('#i_va23').val(response.d.Va23);
                    $('#i_va24').val(response.d.Va24);
                    $('#i_va25').val(response.d.Va25);
                    $('#i_va26').val(response.d.Va26);

                    if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '116') {

                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/IncidenciasEnFecha",
                            data: "{ TrabId : '" + ClaveActual + "' }",
                            dataType: "json",
                            success: function (result) {

                                $('#i_in21').prop('disabled', (result.d.includes(response.d.In21)));
                                $('#i_in22').prop('disabled', (result.d.includes(response.d.In22)));
                                $('#i_in23').prop('disabled', (result.d.includes(response.d.In23)));
                                $('#i_in24').prop('disabled', (result.d.includes(response.d.In24)));
                                $('#i_in25').prop('disabled', (result.d.includes(response.d.In25)));
                                $('#i_in26').prop('disabled', (result.d.includes(response.d.In26)));

                                $('#i_va21').prop('disabled', (result.d.includes(response.d.In21)));
                                $('#i_va22').prop('disabled', (result.d.includes(response.d.In22)));
                                $('#i_va23').prop('disabled', (result.d.includes(response.d.In23)));
                                $('#i_va24').prop('disabled', (result.d.includes(response.d.In24)));
                                $('#i_va25').prop('disabled', (result.d.includes(response.d.In25)));
                                $('#i_va26').prop('disabled', (result.d.includes(response.d.In26)));

                                $('#i_ba21').prop('disabled', (result.d.includes(response.d.In21)));
                                $('#i_ba22').prop('disabled', (result.d.includes(response.d.In22)));
                                $('#i_ba23').prop('disabled', (result.d.includes(response.d.In23)));
                                $('#i_ba24').prop('disabled', (result.d.includes(response.d.In24)));
                                $('#i_ba25').prop('disabled', (result.d.includes(response.d.In25)));
                                $('#i_ba26').prop('disabled', (result.d.includes(response.d.In26)));
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante consulta saldos");
                            }
                        });
                    }


                    response.d.Baj1 == "N" ? $('#i_baj1').prop("checked", false) : $('#i_baj1').prop("checked", true);
                    response.d.Baj2 == "N" ? $('#i_baj2').prop("checked", false) : $('#i_baj2').prop("checked", true);
                    response.d.Baj3 == "N" ? $('#i_baj3').prop("checked", false) : $('#i_baj3').prop("checked", true);
                    response.d.Baj4 == "N" ? $('#i_baj4').prop("checked", false) : $('#i_baj4').prop("checked", true);
                    response.d.Baj5 == "N" ? $('#i_baj5').prop("checked", false) : $('#i_baj5').prop("checked", true);
                    response.d.Baj6 == "N" ? $('#i_baj6').prop("checked", false) : $('#i_baj6').prop("checked", true);
                    response.d.Baj7 == "N" ? $('#i_baj7').prop("checked", false) : $('#i_baj7').prop("checked", true);
                    response.d.Baj8 == "N" ? $('#i_baj8').prop("checked", false) : $('#i_baj8').prop("checked", true);
                    response.d.Baj9 == "N" ? $('#i_baj9').prop("checked", false) : $('#i_baj9').prop("checked", true);
                    response.d.Ba10 == "N" ? $('#i_ba10').prop("checked", false) : $('#i_ba10').prop("checked", true);
                    response.d.Ba11 == "N" ? $('#i_ba11').prop("checked", false) : $('#i_ba11').prop("checked", true);
                    response.d.Ba12 == "N" ? $('#i_ba12').prop("checked", false) : $('#i_ba12').prop("checked", true);
                    response.d.Ba13 == "N" ? $('#i_ba13').prop("checked", false) : $('#i_ba13').prop("checked", true);
                    response.d.Ba14 == "N" ? $('#i_ba14').prop("checked", false) : $('#i_ba14').prop("checked", true);
                    response.d.Ba15 == "N" ? $('#i_ba15').prop("checked", false) : $('#i_ba15').prop("checked", true);
                    response.d.Ba16 == "N" ? $('#i_ba16').prop("checked", false) : $('#i_ba16').prop("checked", true);
                    response.d.Ba17 == "N" ? $('#i_ba17').prop("checked", false) : $('#i_ba17').prop("checked", true);
                    response.d.Ba18 == "N" ? $('#i_ba18').prop("checked", false) : $('#i_ba18').prop("checked", true);
                    response.d.Ba19 == "N" ? $('#i_ba19').prop("checked", false) : $('#i_ba19').prop("checked", true);
                    response.d.Ba20 == "N" ? $('#i_ba20').prop("checked", false) : $('#i_ba20').prop("checked", true);

                    response.d.Ba21 == "N" ? $('#i_ba21').prop("checked", false) : $('#i_ba21').prop("checked", true);
                    response.d.Ba22 == "N" ? $('#i_ba22').prop("checked", false) : $('#i_ba22').prop("checked", true);
                    response.d.Ba23 == "N" ? $('#i_ba23').prop("checked", false) : $('#i_ba23').prop("checked", true);
                    response.d.Ba24 == "N" ? $('#i_ba24').prop("checked", false) : $('#i_ba24').prop("checked", true);
                    response.d.Ba25 == "N" ? $('#i_ba25').prop("checked", false) : $('#i_ba25').prop("checked", true);
                    response.d.Ba26 == "N" ? $('#i_ba26').prop("checked", false) : $('#i_ba26').prop("checked", true);

                    $('#i_per1 option').filter(function (i, e) { return $(e).val() == response.d.Per1; }).prop('selected', 'selected');
                    $('#i_fvai').val(response.d.FvaiStr);

                    /* Correcion */

                    response.d.Eraf == "N" ? $('#i_eraf').prop("checked", false) : $('#i_eraf').prop("checked", true);
                    response.d.Fcdi == "N" ? $('#i_fcdi').prop("checked", false) : $('#i_fcdi').prop("checked", true);

                    /* Tope/Saldo inicial */

                    $('#i_coi1 option').filter(function (i, e) { return $(e).val() == response.d.Coi1; }).prop('selected', 'selected');
                    $('#i_coi2 option').filter(function (i, e) { return $(e).val() == response.d.Coi2; }).prop('selected', 'selected');
                    $('#i_coi3 option').filter(function (i, e) { return $(e).val() == response.d.Coi3; }).prop('selected', 'selected');
                    $('#i_coi4 option').filter(function (i, e) { return $(e).val() == response.d.Coi4; }).prop('selected', 'selected');
                    $('#i_coi5 option').filter(function (i, e) { return $(e).val() == response.d.Coi5; }).prop('selected', 'selected');
                    $('#i_coi6 option').filter(function (i, e) { return $(e).val() == response.d.Coi6; }).prop('selected', 'selected');
                    $('#i_coi7 option').filter(function (i, e) { return $(e).val() == response.d.Coi7; }).prop('selected', 'selected');
                    $('#i_coi8 option').filter(function (i, e) { return $(e).val() == response.d.Coi8; }).prop('selected', 'selected');
                    $('#i_coi9 option').filter(function (i, e) { return $(e).val() == response.d.Coi9; }).prop('selected', 'selected');
                    $('#i_coi0 option').filter(function (i, e) { return $(e).val() == response.d.Coi0; }).prop('selected', 'selected');

                    $('#i_aci1').val(response.d.Aci1);
                    $('#i_aci2').val(response.d.Aci2);
                    $('#i_aci3').val(response.d.Aci3);
                    $('#i_aci4').val(response.d.Aci4);
                    $('#i_aci5').val(response.d.Aci5);
                    $('#i_aci6').val(response.d.Aci6);
                    $('#i_aci7').val(response.d.Aci7);
                    $('#i_aci8').val(response.d.Aci8);
                    $('#i_aci9').val(response.d.Aci9);
                    $('#i_aci0').val(response.d.Aci0);

                    /* M.Autom./Viajes */

                    $('#i_foho option').filter(function (i, e) { return $(e).val() == response.d.Foho; }).prop('selected', 'selected');
                    $('#i_fohm option').filter(function (i, e) { return $(e).val() == response.d.Fohm; }).prop('selected', 'selected');
                    $('#i_fohx option').filter(function (i, e) { return $(e).val() == response.d.Fohx; }).prop('selected', 'selected');
                    $('#i_fohj option').filter(function (i, e) { return $(e).val() == response.d.Fohj; }).prop('selected', 'selected');
                    $('#i_fohv option').filter(function (i, e) { return $(e).val() == response.d.Fohv; }).prop('selected', 'selected');
                    $('#i_fohs option').filter(function (i, e) { return $(e).val() == response.d.Fohs; }).prop('selected', 'selected');
                    $('#i_fohd option').filter(function (i, e) { return $(e).val() == response.d.Fohd; }).prop('selected', 'selected');

                    /* Clasificacion */
                    $('#i_secc option').filter(function (i, e) { return $(e).val() == response.d.Div1; }).prop('selected', 'selected');
                    $('#i_seab option').filter(function (i, e) { return $(e).val() == response.d.Div2; }).prop('selected', 'selected');
                    $('#i_sea2 option').filter(function (i, e) { return $(e).val() == response.d.Div3; }).prop('selected', 'selected');
                    $('#i_grup option').filter(function (i, e) { return $(e).val() == response.d.Div4; }).prop('selected', 'selected');
                    $('#i_unli option').filter(function (i, e) { return $(e).val() == response.d.Unli; }).prop('selected', 'selected');
                    $('#i_tit1 option').filter(function (i, e) { return $(e).val() == response.d.Titu1Id; }).prop('selected', 'selected');
                    $('#i_tit2 option').filter(function (i, e) { return $(e).val() == response.d.Titu2Id; }).prop('selected', 'selected');
                    $('#i_tit3 option').filter(function (i, e) { return $(e).val() == response.d.Titu3Id; }).prop('selected', 'selected');
                    $('#i_tit4 option').filter(function (i, e) { return $(e).val() == response.d.Titu4Id; }).prop('selected', 'selected');
                    $('#i_tia1').val(response.d.Titu1Ano);
                    $('#i_tia2').val(response.d.Titu2Ano);
                    $('#i_tia3').val(response.d.Titu3Ano);
                    $('#i_tia4').val(response.d.Titu4Ano);
                    $('#i_grt1 option').filter(function (i, e) { return $(e).val() == response.d.Grad1Id; }).prop('selected', 'selected');
                    $('#i_grt2 option').filter(function (i, e) { return $(e).val() == response.d.Grad2Id; }).prop('selected', 'selected');
                    $('#i_grt3 option').filter(function (i, e) { return $(e).val() == response.d.Grad3Id; }).prop('selected', 'selected');
                    $('#i_grt4 option').filter(function (i, e) { return $(e).val() == response.d.Grad4Id; }).prop('selected', 'selected');
                    $('#i_gra1').val(response.d.Grad1Ano);
                    $('#i_gra2').val(response.d.Grad2Ano);
                    $('#i_gra3').val(response.d.Grad3Ano);
                    $('#i_gra4').val(response.d.Grad4Ano);
                    $('#i_expt option').filter(function (i, e) { return $(e).val() == response.d.ExternoPuestoId; }).prop('selected', 'selected');
                    $('#i_exti option').filter(function (i, e) { return $(e).val() == response.d.ExternoTipo; }).prop('selected', 'selected');
                    $('#i_exfd').val(response.d.ExternoFechaDesdeStr);
                    $('#i_exfh').val(response.d.ExternoFechaHastaStr);
                    $('#i_exfb').val(response.d.ExternoFechaBajaStr);
                    $('#i_exco').val(response.d.ExternoCosteHora);

                    $('#i_dfhe').val(response.d.DfheStr);
                    $('#i_hfhe').val(response.d.HfheStr);
                    $('#i_nuhe').val(response.d.NuheStr);
                    $('#i_hhcu').val(response.d.HhcuStr);
                    $('#i_dicu').val(response.d.Dicu);

                    /* Portal */
                    $('#i_login').val(response.d.Login);
                    $('#i_contrasena').val(response.d.Contrasena);

                    response.d.Pomo == "N" ? $('#i_pomo').prop("checked", false) : $('#i_pomo').prop("checked", true);
                    response.d.Pofi == "N" ? $('#i_pofi').prop("checked", false) : $('#i_pofi').prop("checked", true);
                    response.d.PuedeComunicar == "N" ? $('#i_PuedeComunicar').prop("checked", false) : $('#i_PuedeComunicar').prop("checked", true);
                    response.d.PuedeElegirResp == "N" ? $('#i_PuedeElegirResp').prop("checked", false) : $('#i_PuedeElegirResp').prop("checked", true);
                    response.d.Comoper == "N" ? $('#i_Comoper').prop("checked", false) : $('#i_Comoper').prop("checked", true);

                    $('#i_TratPortal').prop('checked', response.d.TratPortal == 'S' ? true : false);

                    if (response.d.CodigoPuesto != "") {
                        $('#i_puesto').val(response.d.CodigoPuesto + " - " + response.d.Puesto);
                    } else {
                        $('#i_puesto').val(response.d.Puesto);
                    }
                    if (response.d.CodigoPuesto != "") {
                        $('#i_profesion').val(response.d.ProfesionLit);
                    } else {
                        $('#i_profesion').val(response.d.ProfesionLit);
                    }



                    //$('#i_imagen').css("background-image", "url('/images/core/t_usuario/0/"+response.d.Imagen+"')");

                    $("#i_imagen img").remove();
                    $('#i_imagen').append('<img src="/Carpetas/TrabFotos/' + instalacion_id + '/' + response.d.Imagen + '" style="width: 100%; max-width: 100%;">');
                    $('#selectImg option').filter(function (i, e) { return $(e).text() == response.d.Imagen; }).prop('selected', 'selected');


                    $('#divResultados, #divResultadosIncidencias').css("display", "none");

                    //$('#inci_fechad, #acum_fecha1').val("01/" + mesAct + "/" + anioAct);
                    $('#inci_fechad, #acum_fecha1').val("01/01/" + anioAct);
                    $('#inci_fechah, #acum_fecha2').val("31/12/" + anioAct);

                    if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' == '111') {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/Get_SaldosTrabajador",
                            data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldo option:selected').val() + "'}",
                            dataType: "json",
                            success: function (result) {
                                console.log("result_1 ", result.d);
                                var _html = '';
                                $('#divSaldos tbody').html(_html);

                                for (var i = 0; i < result.d.length; i++) {
                                    _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                                    _html += '<td>' + result.d[i].NombreInci + '</td>';
                                    _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDias + '</td>';
                                    _html += '</tr>';
                                }

                                $('#divSaldos tbody').append(_html);
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante consulta saldos");
                            }
                        });
                    }
                    if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion%>' == '136') {
                        console.log("otra2");
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/Get_SaldosTrabajadorZFPam",
                            data: "{ TrabId : '" + ClaveActual + "', Agno:'" + $('#slc_aniosaldoPam option:selected').val() + "'}",
                            dataType: "json",
                            success: function (result) {
                                var _html = '';
                                $('#divSaldosPam tbody').html(_html);

                                for (var i = 0; i < result.d.length; i++) {
                                    _html += result.d[i].bold ? '<tr style="font-weight: bold;">' : ' <tr>';
                                    _html += '<td>' + result.d[i].NombreInci + '</td>';
                                    _html += '<td>' + result.d[i].SaldoInicial + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDisfrutado + '</td>';
                                    _html += '<td>' + result.d[i].SaldoObligadoAlza + '</td>';
                                    _html += '<td>' + result.d[i].SaldoObligadoBaja + '</td>';
                                    _html += '<td>' + result.d[i].SaldoDias + '</td>';
                                    _html += '</tr>';
                                }

                                $('#divSaldosPam tbody').append(_html);
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante consulta saldos");
                            }
                        });
                    }
                    

                    /* Otros */
                    response.d.Hoex == "S" ? $('#i_hoex').prop("checked", true) : $('#i_pomo').prop("checked", false);
                    response.d.Maob == 1 ? $('#i_maob').prop("checked", true) : $('#i_maob').prop("checked", false);
                    response.d.Mail == 1 ? $('#i_mail').prop("checked", true) : $('#i_mail').prop("checked", false);
                    response.d.Rele == "R" ? $('#i_rele').prop("checked", true) : $('#i_rele').prop("checked", false);
                    response.d.TryOut == "S" ? $('#i_tryout').prop("checked", true) : $('#i_tryout').prop("checked", false);

                    /* DOCUMENTOS */

                    $('#tablaAllDocs').DataTable().clear().draw();

                    $('#tablaAllDocs').DataTable({
                        columns: [
                            { data: "Identificador" },
                            { data: "Origen" },
                            { data: "Nombre" },
                            { data: "NombreFichero" },
                            { data: "FechaSubidaStr" },
                            { data: "RequiereFirma" },
                            { data: "FecFirmaStr" },
                            { data: "Consentimiento" },
                            { data: "AcuseRecibo" },
                            { data: "Dispositivo" }
                        ],
                        "order": [[0, "asc"]],
                        language: { url: "../../../js/inspiniaPlugins/dataTables/spanish.json" },
                        "sDom": 'l<"toolbar">frtip',
                        "info": true,
                        "bPaginate": false,
                        "bJQueryUI": true,
                        "bLengthChange": false,
                        scrollY: '35vh',
                        "bFilter": true,
                        "bSort": true,
                        "bDeferRender": true,
                        destroy: true,
                        "iDisplayLength": 20,
                        data: response.d.ListaDocumentos
                    });

                    cambiarImagen();
                    ocultarGrid();
                },
                error: function () {
                    console.log("Error");
                }
            });
        }
        var d = new Date();
        var mesAct = d.getMonth() + 1;
        var anioAct = d.getFullYear();

        function listaAcumulados() {
            $('#divResultados').css("display", "block");

            var tabla = $('#tablaResultados').DataTable();
            tabla.clear().draw();

            var seguir = true;

            var fecha1 = "01/" + mesAct + "/" + anioAct;
            var fecha2 = "31/12/" + anioAct;

            if ($('#acum_fecha1').val().length > 0) {
                fecha1 = $('#acum_fecha1').val();
            }

            if ($('#acum_fecha2').val().length > 0) {
                fecha2 = $('#acum_fecha2').val();
            }

            $('#divAcumulados input .errorBefore').each(function () {
                seguir = false;
            });

            if (seguir) {

                var empresa = $('[id$=DrpEmpresa] option:selected').text();
                var hasta = empresa.indexOf(" - ");
                empresa = empresa.substr(0, hasta);

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ListadoHcoMarcaje",
                    data: "{TrabId:'" + ClaveActual + "', DesdeFecha:'" + fecha1 + "', HastaFecha:'" + fecha2 + "'}",
                    dataType: "json",
                    success: function (response) {

                        var total = response.d.length;
                        if (total > 0) {
                            var data = [];
                            var cont = 0;
                            var resumen = "";
                            var str = '[';
                            for (var i = 0; i < total; i++) {
                                if (response.d[i].Trabajador != null) {
                                    if (response.d[i].Trabajador.indexOf("#") == -1 || response.d[i].Trabajador == "#99998") {
                                        str += '["' + response.d[i].Trabajador + '", "' + // 0
                                            response.d[i].Nombre + '", "' + // 1
                                            response.d[i].Fecha + '", "' + // 2
                                            response.d[i].Ent1 + '", "' + // 3
                                            response.d[i].Sal1 + '", "' + // 4
                                            response.d[i].Ent2 + '", "' + // 5
                                            response.d[i].Sal2 + '", "' + // 6
                                            response.d[i].Ent3 + '", "' + // 7
                                            response.d[i].Sal3 + '", "' + // 8
                                            response.d[i].Otras + '", "' + // 9
                                            response.d[i].Total + '", "' + // 10
                                            response.d[i].Teoricas + '", "' + // 11
                                            response.d[i].Diferencia + '", "' + // 12
                                            response.d[i].Horario + '", "' + // 13
                                            response.d[i].Turno + '", "' + // 14

                                            response.d[i].TooltipIncidencias + '", "' + // 15
                                            response.d[i].Grupo1 + '", "' + // 16
                                            response.d[i].NombreGrupo1 + '", "' + // 17
                                            response.d[i].NombreTurno + '", "' + // 18
                                            response.d[i].NombreIncidenciaAusencia + '", "' + // 19
                                            response.d[i].NombreGrupo2 + '", "' + // 20
                                            response.d[i].NombreGrupo3 + '"],';   // 21
                                    }
                                } else {
                                    if (response.d[i].Trabajador == "#99999") {
                                        resumen = response.d[i].Nombre;
                                    } else {
                                        data[cont] = response.d[i].Nombre;
                                        cont++;
                                    }
                                }
                            };
                            str = str.substr(0, str.length - 1);
                            str += "]";
                            var dato = $.parseJSON(str);
                        }

                        var tabla = $('#tablaResultados').DataTable();

                        tabla.clear().draw();

                        // Si el total de lineas es menor que 360, damos la posibilidad de mostrar todos los registros
                        if (total < 360) {
                            var buscador1 = [10, 20, 30, -1];
                            var buscador2 = [10, 20, 30, "All"]
                        } else {
                            var buscador1 = [10, 20, 30];
                            var buscador2 = [10, 20, 30]
                        }

                        var tituloDT = "CP Trabajadores";

                        $('#tablaResultados').DataTable({
                            "columnDefs": [{ "type": "numeric-comma", targets: [3, 4, 5, 6, 7, 8, 9, 10, 11, 12] },
                            { type: 'date-eu', targets: 2 },
                            { "bVisible": false, "aTargets": [] },
                            { "sClass": "hide_me", "aTargets": [0, 1, 15, 16, 17, 18, 19, 20, 21] }
                            ],
                            "language": currentLang,
                            "bSortClasses": false,
                            "bPaginate": true,
                            "aLengthMenu": [buscador1, buscador2],
                            "bFilter": false,
                            "bSort": true,
                            "order": [[2, "asc"]],
                            "bInfo": false,
                            "bJQueryUI": true,
                            "bDeferRender": true,
                            "bAutoWidth": true,
                            "bDestroy": true,
                            scrollY: "300px",
                            "iDisplayLength": 15,
                            "fnInitComplete": function () {
                                var tabla = $('#tablaResultados').DataTable();

                                // Por defecto mostramos el resumen que ha traido #99999
                                if (resumen != "") {
                                    $('#divAcumulados #tablaResultados_wrapper > div:nth-child(3)').prepend('<div style="float: left; color: black;"><p id="p_resumen">' + resumen + '</p></div>');
                                }

                                // Compara lo seleccionado con el array 'data' para poner el resumen por seccion
                                var seccion = $('#secciones option:selected').text();
                                if (seccion == "") {
                                    $('#p_resumen').html(resumen);
                                } else {
                                    for (var i = 0; i < data.length; i++) {
                                        if (data[i].indexOf(seccion) > -1) {
                                            $('#p_resumen').html(data[i]);
                                            break;
                                        }
                                    }
                                }

                                setTimeout(function () {
                                    var tablaRes = $('#tablaResultados').DataTable();
                                    tablaRes.columns.adjust().draw();
                                }, 700);
                            },
                            data: dato
                        });

                    },
                    error: function (result) {
                        if (result.responseText.indexOf('System.OutOfMemoryException') > -1) {

                            $().toastmessage('showErrorToast', 'Error Out Of Memory Exception');
                        }
                        console.log("Se ha producido un error durante la carga del listado. Inténtelo de nuevo más tarde.");
                    }
                });
            }
        }

        function listaIncidencias() {
            $('#divResultadosIncidencias').css("display", "block");

            var tabla = $('#tablaResultadosIncidencias').DataTable();
            tabla.clear().draw();

            var seguir = true;

            var fecha1 = "01/01/" + anioAct;
            var fecha2 = "31/12/" + anioAct;

            if ($('#inci_fechad').val().length > 0) {
                fecha1 = $('#inci_fechad').val();
            }

            if ($('#inci_fechah').val().length > 0) {
                fecha2 = $('#inci_fechah').val();
            }

            var emple;

            if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) && (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "N") {
                emple =  <%=_mn.login_datos.Trab_id %>;
            } else {
                emple = $('.selected').children('td:nth-child(1)').html().trim();
            }

            $('#divResultadosIncidencias input .errorBefore').each(function () {
                seguir = false;
            });

            if (seguir) {

                var empresa = $('[id$=DrpEmpresa] option:selected').text();
                var hasta = empresa.indexOf(" - ");
                empresa = empresa.substr(0, hasta);

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ListadoHcoIncidencias",
                    data: "{ TrabId : '" + emple + "'," +
                        " DesdeF : '" + fecha1 + "'," +
                        " HastaF : '" + fecha2 + "' " +
                        "}",
                    dataType: "json",
                    success: function (response) {

                        if (response.d.length > 0) {
                            var str = '[';
                            for (var i = 0; i < response.d.length; i++) {
                                str += '["' + response.d[i].Inci_Id + '", "' +
                                    response.d[i].NombreInci + '", "' +
                                    parseFloat(response.d[i].Valor01).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor02).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor03).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor04).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor05).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor06).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor07).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor08).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor09).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor10).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor11).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].Valor12).toFixed(2) + '", "' +
                                    parseFloat(response.d[i].ValorTotal).toFixed(2) + '"],';
                            };
                            str = str.substr(0, str.length - 1) + "]";
                            var dato = $.parseJSON(str);
                        }

                        $('#tablaResultadosIncidencias').DataTable({
                            "aaSorting": [[0, "asc"]],
                            "language": currentLang,
                            "columnDefs": [{ "type": "numeric-comma", targets: [0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13] }, { "width": "20%", "targets": 1 }],
                            "bSortClasses": false,
                            "bPaginate": false,
                            "bLengthChange": false,
                            "bFilter": false,
                            "bSort": true,
                            "bInfo": true,
                            "bJQueryUI": true,
                            "bDeferRender": true,
                            "bAutoWidth": true,
                            destroy: true,
                            scrollY: "380px",
                            "iDisplayLength": 20,
                            data: dato
                        });
                    },
                    error: function (result) {
                        console.log("Se ha producido un error durante la carga del listado. Inténtelo de nuevo más tarde.");
                    }
                });
            }
        }

        function comprobarCodigo() {
            var cod = $(this).val();
            var digitos = <%=_mn.login_datos.instalacion_datos.DigitosTrab%>;
            if (!isNaN(cod) && cod.length == digitos) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroTrabajadores.aspx/ComprobarCodigo",
                    data: "{Codigo: '" + cod + "', Identificador: '" + ClaveActual + "'}",
                    dataType: "json",
                    success: function (response) {
                        if (response.d == 1) {
                            $('#i_codigo').addClass('errorBefore');
                            $('#i_codigo').after("<span class='error existeCodigo'>" + $('[id$=LbCodigoExiste]').text() + "</span>");
                        } else {
                            $('#i_codigo').removeClass('errorBefore');
                            $('#i_codigo').addClass('correcto');
                            $('.existeCodigo').remove();
                            setTimeout(function () {
                                $('#i_codigo').removeClass('correcto');


                                $('#divGenerales input').val('');
                                $('#divGenerales select option:eq(0)').prop('selected', 'selected');
                                $('#divGenerales input, #divGenerales select').attr('disabled', false);


                                if ('<%=_mn.login_datos.instalacion_datos.TieneNO %>' == 'S') {

                                    $.ajax({
                                        type: "POST",
                                        contentType: "application/json; charset=utf-8",
                                        url: "MaestroTrabajadores.aspx/ComprobarCodigoEnNomina",
                                        data: "{CodigoTrabajador: '" + cod + "'}",
                                        dataType: "json",
                                        success: function (response) {
                                            response = response.d;
                                            if (response.Identificador != "-9999") {
                                                $('#i_nombre').val(response.Nombre);
                                                $('#i_apellido1').val(response.Apellido1);
                                                $('#i_apellido2').val(response.Apellido2);
                                                $('#i_nacionalidad').val(response.Nacionalidad);
                                                //$('#').val(response.Sexo);
                                                $('#i_dni').val(response.Dni);
                                                $('#i_clavedomicilio option').filter(function (i, e) { return $(e).text().toUpperCase() == response.CalleId.toUpperCase(); }).prop('selected', 'selected');
                                                $('#i_pais option').filter(function (i, e) { return $(e).text().toUpperCase() == response.Pais.toUpperCase(); }).prop('selected', 'selected');
                                                $('#i_provincia option').filter(function (i, e) { return $(e).text().toUpperCase() == response.Provincia.toUpperCase(); }).prop('selected', 'selected');
                                                $('#i_domicilio').val(response.Domicilio);
                                                $('#i_numero').val(response.Numero);
                                                $('#i_letra').val(response.Letra);
                                                $('#i_piso').val(response.Piso);
                                                $('#i_mano').val(response.Mano);
                                                $('#i_cpostal').val(response.CPostal);
                                                $('#i_telefono1').val(response.Telf1);
                                                $('#i_telefono2').val(response.Telf2);
                                                $('#i_telefonoempresa').val(response.d.Telfempr);
                                                $('#i_telefonoemergencia').val(response.d.Telfemer);
                                                $('#i_email').val(response.Email);
                                                $('#i_email2').val(response.Email2);
                                                $('#i_pdfContrasena').val(response.PdfContrasena);

                                                $('#i_numhijos').val(response.HijosHacienda);
                                                $('#i_irpf').val(response.TpRetencion);
                                                $('#i_irpf_solic').val(response.IrpfSolic);

                                                $('#divGenerales input, #divGenerales select').attr('disabled', true);

                                                $('#i_email2, #selectImg').prop('disabled', false);
                                            }
                                        },
                                        error: function (response) {
                                            console.log("error datos nomina");
                                        }
                                    });
                                }
                            }, 750);
                        }
                    }
                });
            } else {
                $('#divGenerales input').val('');
                $('#divGenerales select option:eq(0)').prop('selected', 'selected');
                $('#divGenerales input, #divGenerales select').attr('disabled', false);
                $('.existeCodigo').remove();
                $('#i_codigo').addClass('errorBefore');
            }
        }

        function validarDato() {
            var R = {};

            R.Id = ClaveActual;

            R.Trabajador = $('#i_trabajador').val();
            R.Codigo = $('#i_codigo').val();
            R.Trab_id = ClaveATrab;

            R.Nomb = $('#i_nomb').val();
            R.Empresa = $('[id$=DrpEmpresa] option:selected').val();

            /* Generales */

            R.Nombre = $('#i_nombre').val();
            R.Apellido1 = $('#i_apellido1').val();
            R.Apellido2 = $('#i_apellido2').val();
            R.FechaNacimientoStr = $('#i_fechanaci').val();
            R.Nacionalidad = $('#i_nacionalidad').val();
            R.Sexo = $('#i_sexo option:selected').val();
            R.TipoDni = $('#i_tipodni option:selected').val();
            R.Dni = $('#i_dni').val();
            R.ClaveDomicilio = $('#i_clavedomicilio option:selected').val();
            R.Domicilio = $('#i_domicilio').val();
            R.Numero = $('#i_numero').val();
            R.Piso = $('#i_piso').val();
            R.Letra = $('#i_letra').val();
            R.Mano = $('#i_mano').val();
            R.CPostal = $('#i_cpostal').val();
            R.Provincia = $('#i_provincia option:selected').val();
            R.Poblacion = $('#i_poblacion option:selected').val();
            R.Pais = $('#i_pais option:selected').val();
            R.Telefono1 = $('#i_telefono1').val();
            R.Telefono2 = $('#i_telefono2').val();
            R.Telfempr = $('#i_telefonoempresa').val();
            R.Telfemer = $('#i_telefonoemergencia').val();
            R.FechaCarnetStr = $('#i_fechacarnet').val();
            R.FechaPasapoStr = $('#i_fechapasapo').val();
            R.Email = $('#i_email').val();
            R.Email2 = $('#i_email2').val();
            R.PdfContrasena = $('#i_pdfContrasena').val();

            R.CCprov = $('#ccprov').val();
            R.CCCuenta = $('#cccuenta').val();
            R.CCdigi = $('#ccdigi').val();
            R.EstCivil = $('#i_estadocivil option:selected').val();
            R.HijosHac = $('#i_numhijos').val();
            R.TpRetencion = $('#i_irpf').val();
            R.IrpfSolic = $('#i_irpf_solic').val();
            R.CodyDescContrato = $('#contrato').val();
            R.BancoLit = $('#bancolit').val();
            R.GrupoTarifaLit = $('#grupotarlit').val();
            R.CategoriaLit = $('#categorialit').val();
            R.DiscaLit = $('#discalit').val();
            R.ProfesionLit = $('#i_profesion').val();

            /* C.P. */

            R.Tarj = $('#i_tarj').val().trim();
            R.Tar2 = $('#i_tar2').val().trim();
            R.Trat = $('#i_trat option:selected').val();
            R.FtdeStr = $('#i_ftde').val();
            R.FthaStr = $('#i_ftha').val();



            R.Cale = $('#i_cale option:selected').val();
            R.Menu_id = $('#i_menu option:selected').val();
            R.MenuMovil_id = $('#i_menum option:selected').val();
            R.Inco = $('#i_inco option:selected').val();
            R.Gruh = $('#i_gruh option:selected').val();
            R.GrupoTermiPermitidos = $('#i_tegr option:selected').val();

            R.Soci = $('#i_soci').is(':checked') ? 'S' : 'N';
            R.Div1 = $('#i_secc option:selected').val();
            R.Div2 = $('#i_seab option:selected').val();
            R.Div3 = $('#i_sea2 option:selected').val();
            R.Div4 = $('#i_grup option:selected').val();
            R.Unli = $('#i_unli option:selected').val();
            R.Titu1Id = $('#i_tit1 option:selected').val();
            R.Titu2Id = $('#i_tit2 option:selected').val();
            R.Titu3Id = $('#i_tit3 option:selected').val();
            R.Titu4Id = $('#i_tit4 option:selected').val();
            R.Titu1Ano = $('#i_tia1').val();
            R.Titu2Ano = $('#i_tia2').val();
            R.Titu3Ano = $('#i_tia3').val();
            R.Titu4Ano = $('#i_tia4').val();
            R.Grad1Id = $('#i_grt1 option:selected').val();
            R.Grad2Id = $('#i_grt2 option:selected').val();
            R.Grad3Id = $('#i_grt3 option:selected').val();
            R.Grad4Id = $('#i_grt4 option:selected').val();
            R.Grad1Ano = $('#i_gra1').val();
            R.Grad2Ano = $('#i_gra2').val();
            R.Grad3Ano = $('#i_gra3').val();
            R.Grad4Ano = $('#i_gra4').val();

            R.ExternoPuestoId = $('#i_expt option:selected').val();
            R.ExternoTipo = $('#i_exti option:selected').val();
            R.ExternoFechaDesdeStr = $('#i_exfd').val();
            R.ExternoFechaHastaStr = $('#i_exfh').val();
            R.ExternoFechaBajaStr = $('#i_exfb').val();
            R.ExternoCosteHora = $('#i_exco').val();

            R.DfheStr = $('#i_dfhe').val();
            R.HfheStr = $('#i_hfhe').val();
            R.Nuhe = $('#i_nuhe').val();
            R.Hhcu = $('#i_hhcu').val();

            R.Dicu = $('#i_dicu').val();
            R.FicharMovil = $('#i_FicharMovil').is(":checked") ? 'S' : 'N';
            R.AjustarPlan = $('#i_AjustarPlan').is(":checked") ? 'S' : 'N';
            R.CompletarMarcajes = $('#i_CompletarMarcajes').is(":checked") ? 'S' : 'N';
            R.PuedeComunicar = $('#i_PuedeComunicar').is(":checked") ? 'S' : 'N';
            R.PuedeElegirResp = $('#i_PuedeElegirResp').is(":checked") ? 'S' : 'N';
            R.Comoper = $('#i_Comoper').is(":checked") ? 'S' : 'N';
            R.TratPortal = $('#i_TratPortal').is(':checked') ? 'S' : 'N';


            R.Pano = $('#i_pano').is(':checked') ? 'S' : 'N';
            R.Canarias = $('#i_canarias').is(':checked') ? 'S' : 'N';
            R.Maut = $('#i_maut').is(':checked') ? 'S' : 'N';
            R.FicharMovilGeo = $('#i_ficharmovilgeo').is(':checked') ? 'S' : 'N';
            R.JRedu = $('#i_jredu').is(':checked') ? 'S' : 'N';
            R.Foma = $('#i_foma').is(':checked') ? 'S' : 'N';
            R.Director = $('#i_director').is(':checked') ? 'S' : 'N';
            R.Mepo = $('#i_mepo').val();

            /* Incidencias */

            R.Inc1 = $('#i_inc1 option:selected').val();
            R.Inc2 = $('#i_inc2 option:selected').val();
            R.Inc3 = $('#i_inc3 option:selected').val();
            R.Inc4 = $('#i_inc4 option:selected').val();
            R.Inc5 = $('#i_inc5 option:selected').val();
            R.Inc6 = $('#i_inc6 option:selected').val();
            R.Inc7 = $('#i_inc7 option:selected').val();
            R.Inc8 = $('#i_inc8 option:selected').val();
            R.Inc9 = $('#i_inc9 option:selected').val();
            R.In10 = $('#i_in10 option:selected').val();

            R.In11 = $('#i_in11 option:selected').val();
            R.In12 = $('#i_in12 option:selected').val();
            R.In13 = $('#i_in13 option:selected').val();
            R.In14 = $('#i_in14 option:selected').val();
            R.In15 = $('#i_in15 option:selected').val();
            R.In16 = $('#i_in16 option:selected').val();
            R.In17 = $('#i_in17 option:selected').val();
            R.In18 = $('#i_in18 option:selected').val();
            R.In19 = $('#i_in19 option:selected').val();
            R.In20 = $('#i_in20 option:selected').val();

            R.In21 = $('#i_in21 option:selected').val();
            R.In22 = $('#i_in22 option:selected').val();
            R.In23 = $('#i_in23 option:selected').val();
            R.In24 = $('#i_in24 option:selected').val();
            R.In25 = $('#i_in25 option:selected').val();
            R.In26 = $('#i_in26 option:selected').val();

            R.Val1 = $('#i_val1').val();
            R.Val2 = $('#i_val2').val();
            R.Val3 = $('#i_val3').val();
            R.Val4 = $('#i_val4').val();
            R.Val5 = $('#i_val5').val();
            R.Val6 = $('#i_val6').val();
            R.Val7 = $('#i_val7').val();
            R.Val8 = $('#i_val8').val();
            R.Val9 = $('#i_val9').val();
            R.Va10 = $('#i_va10').val();
            R.Va11 = $('#i_va11').val();
            R.Va12 = $('#i_va12').val();
            R.Va13 = $('#i_va13').val();
            R.Va14 = $('#i_va14').val();
            R.Va15 = $('#i_va15').val();
            R.Va16 = $('#i_va16').val();
            R.Va17 = $('#i_va17').val();
            R.Va18 = $('#i_va18').val();
            R.Va19 = $('#i_va19').val();
            R.Va20 = $('#i_va20').val();
            R.Va21 = $('#i_va21').val();
            R.Va22 = $('#i_va22').val();
            R.Va23 = $('#i_va23').val();
            R.Va24 = $('#i_va24').val();
            R.Va25 = $('#i_va25').val();
            R.Va26 = $('#i_va26').val();

            R.Baj1 = $('#i_baj1').is(':checked') ? 'S' : 'N';
            R.Baj2 = $('#i_baj2').is(':checked') ? 'S' : 'N';
            R.Baj3 = $('#i_baj3').is(':checked') ? 'S' : 'N';
            R.Baj4 = $('#i_baj4').is(':checked') ? 'S' : 'N';
            R.Baj5 = $('#i_baj5').is(':checked') ? 'S' : 'N';
            R.Baj6 = $('#i_baj6').is(':checked') ? 'S' : 'N';
            R.Baj7 = $('#i_baj7').is(':checked') ? 'S' : 'N';
            R.Baj8 = $('#i_baj8').is(':checked') ? 'S' : 'N';
            R.Baj9 = $('#i_baj9').is(':checked') ? 'S' : 'N';
            R.Ba10 = $('#i_ba10').is(':checked') ? 'S' : 'N';
            R.Ba11 = $('#i_ba11').is(':checked') ? 'S' : 'N';
            R.Ba12 = $('#i_ba12').is(':checked') ? 'S' : 'N';
            R.Ba13 = $('#i_ba13').is(':checked') ? 'S' : 'N';
            R.Ba14 = $('#i_ba14').is(':checked') ? 'S' : 'N';
            R.Ba15 = $('#i_ba15').is(':checked') ? 'S' : 'N';
            R.Ba16 = $('#i_ba16').is(':checked') ? 'S' : 'N';
            R.Ba17 = $('#i_ba17').is(':checked') ? 'S' : 'N';
            R.Ba18 = $('#i_ba18').is(':checked') ? 'S' : 'N';
            R.Ba19 = $('#i_ba19').is(':checked') ? 'S' : 'N';
            R.Ba20 = $('#i_ba20').is(':checked') ? 'S' : 'N';
            R.Ba21 = $('#i_ba21').is(':checked') ? 'S' : 'N';
            R.Ba22 = $('#i_ba22').is(':checked') ? 'S' : 'N';
            R.Ba23 = $('#i_ba23').is(':checked') ? 'S' : 'N';
            R.Ba24 = $('#i_ba24').is(':checked') ? 'S' : 'N';
            R.Ba25 = $('#i_ba25').is(':checked') ? 'S' : 'N';
            R.Ba26 = $('#i_ba26').is(':checked') ? 'S' : 'N';

            R.Per1 = $('#i_per1 option:selected').val();
            R.FvaiStr = $('#i_fvai').val();

            /* Correcion */

            R.Eraf = $('#i_eraf').is(':checked') ? 'S' : 'N';
            R.Fcdi = $('#i_fcdi').is(':checked') ? 'S' : 'N';

            /* Tope/Saldo inicial */

            R.Coi1 = $('#i_coi1 option:selected').val();
            R.Coi2 = $('#i_coi2 option:selected').val();
            R.Coi3 = $('#i_coi3 option:selected').val();
            R.Coi4 = $('#i_coi4 option:selected').val();
            R.Coi5 = $('#i_coi5 option:selected').val();
            R.Coi6 = $('#i_coi6 option:selected').val();
            R.Coi7 = $('#i_coi7 option:selected').val();
            R.Coi8 = $('#i_coi8 option:selected').val();
            R.Coi9 = $('#i_coi9 option:selected').val();
            R.Coi0 = $('#i_coi0 option:selected').val();

            R.Aci1 = $('#i_aci1').val();
            R.Aci2 = $('#i_aci2').val();
            R.Aci3 = $('#i_aci3').val();
            R.Aci4 = $('#i_aci4').val();
            R.Aci5 = $('#i_aci5').val();
            R.Aci6 = $('#i_aci6').val();
            R.Aci7 = $('#i_aci7').val();
            R.Aci8 = $('#i_aci8').val();
            R.Aci9 = $('#i_aci9').val();
            R.Aci0 = $('#i_aci0').val();

            /* M.Autom./Viajes */

            R.Foho = $('#i_foho option:selected').val();
            R.Fohm = $('#i_fohm option:selected').val();
            R.Fohx = $('#i_fohx option:selected').val();
            R.Fohj = $('#i_fohj option:selected').val();
            R.Fohv = $('#i_fohv option:selected').val();
            R.Fohs = $('#i_fohs option:selected').val();
            R.Fohd = $('#i_fohd option:selected').val();

            /* Acumulados */



            /* Portal */
            R.Login = $('#i_login').val();
            R.Contrasena = $('#i_contrasena').val();
            R.Pomo = $('#i_pomo').is(':checked') ? 'S' : 'N';
            R.Pofi = $('#i_pofi').is(':checked') ? 'S' : 'N';
            R.Carnet = $('#i_carnet').is(':checked') ? 'S' : 'N';
            R.Pasapo = $('#i_pasapo').is(':checked') ? 'S' : 'N';
            R.PuedeComunicar = $('#i_PuedeComunicar').is(':checked') ? 'S' : 'N';
            R.PuedeElegirResp = $('#i_PuedeElegirResp').is(':checked') ? 'S' : 'N';
            R.Comoper = $('#i_Comoper').is(':checked') ? 'S' : 'N';
            R.TratPortal = $('#i_TratPortal').is(':checked') ? 'S' : 'N';

            R.Puesto = $('#i_puesto').val();
            R.Profesion = $('#i_profesion').val();

            /* Otros */
            R.Hoex = $('#i_hoex').is(':checked') ? "S" : "N";
            R.Maob = $('#i_maob').is(':checked') ? 1 : 0;
            R.Mail = $('#i_mail').is(':checked') ? 0 : 1;
            R.Rele = $('#i_rele').is(':checked') ? "R" : "N";
            R.TryOut = $('#i_tryout').is(':checked') ? "S" : "N";

            // Variables que faltan por proporcionar
            R.Vers = '0';
            R.Maut = '0';
            R.Des1 = '0';
            R.Des2 = '0';
            R.Des3 = '0';
            R.Des4 = '0';
            R.Des5 = '0';
            R.Des6 = '0';
            R.Des7 = '0';
            R.Des8 = '0';
            R.Des9 = '0';
            R.Des0 = '0';
            R.Tib1 = '0';
            R.Tib2 = '0';
            R.Tib3 = '0';
            R.Tib4 = '0';
            R.Tib5 = '0';
            R.Tib6 = '0';
            R.Tib7 = '0';
            R.Tib8 = '0';
            R.Tib9 = '0';
            R.Tib0 = '0';
            R.Ctr1 = '0';
            R.Ctr2 = '0';
            R.Ctr3 = '0';
            R.Ctr4 = '0';
            R.Ctr5 = '0';
            R.Ctr6 = '0';
            R.Ctr7 = '0';
            R.Ctr8 = '0';
            R.Ctr9 = '0';
            R.Ctr0 = '0';
            R.Imagen = "";
            R.Imagen = $('#selectImg option:selected').text();

            R.TieneHuella = TieneHuella;

            var validar = true;
            $('#tabs ul li').removeClass('tabsError');

            $('.valVacio').each(function () {
                var longitud = $(this).val().length;
                if (longitud == 0) {
                    $(this).addClass('errorBefore');
                }
            });

            console.log("validar antes ", validar);
            $('.errorBefore').each(function () {
                var idfallo = $(this).closest('div[id*=tabs]').attr('id');
                $("#tabs ul li a[href$=" + idfallo + "]").closest('li').addClass('tabsError');
                validar = false;
            });

            console.log("validar despues ", validar);
            console.log("PermitirClick ", PermitirClick);

            if (validar && PermitirClick) {
                PermitirClick = false;
                if (!duplicar) {

                    if (ClaveActual == -1) {

                        R.Codigo = $('#n_codi').val();
                        R.Nombre = $('#n_nomb').val();
                        R.Apellido1 = $('#n_ape1').val();
                        R.Apellido2 = $('#n_ape2').val();
                        R.TieneHuella = "N";
                        R.TratPortal = "S";

                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/Registro",
                            data: "{'R':" + JSON.stringify(R) + ", Tipo: 'CRE', Desde:'1'}",
                            dataType: "json",
                            success: function () {
                                ActualizarDesdeNomina();
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                            }
                        });
                    } else {

                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/ComprobarValidacion",
                            data: "{ 'R':" + JSON.stringify(R) + " }",
                            dataType: "json",
                            success: function (response) {
                                if (response.d == "") {

                                    $.ajax({
                                        type: "POST",
                                        contentType: "application/json; charset=utf-8",
                                        url: "MaestroTrabajadores.aspx/Registro",
                                        data: "{'R':" + JSON.stringify(R) + ", Tipo: 'MOD', Desde:'2'}",
                                        dataType: "json",
                                        success: function () {
                                            mostrarGrid();
                                            load_data();
                                        },
                                        error: function (result) {
                                            console.log("Se ha producido un error durante la modificación. Inténtelo de nuevo más tarde.");
                                        }
                                    });
                                } else {
                                    $().toastmessage('showErrorToast', response.d);
                                    PermitirClick = true;
                                }
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                            }
                        });
                    }
                } else {
                    duplicar = false;
                    R.Empresa = $('#duplicaEmpresa option:selected').val();
                    R.Codigo = $('#duplicaCodigo').val();
                    R.Nombre = $('#duplicaNombre').val();
                    R.Apellido1 = $('#duplicaApe1').val();
                    R.Apellido2 = $('#duplicaApe2').val();
                    R.TieneHuella = "N";

                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "MaestroTrabajadores.aspx/Registro",
                        data: "{'R':" + JSON.stringify(R) + ", Tipo: 'CRE', Desde:'3'}",
                        dataType: "json",
                        success: function () {
                            ActualizarDesdeNomina();
                        },
                        error: function (result) {
                            console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                        }
                    });
                }
            }
        }

        function ActualizarDesdeNomina() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ActualizarTrabajadores",
                data: "{}",
                dataType: "json",
                success: function () {
                    mostrarGrid();
                    load_data();
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                }
            });
        }

        function load_data() {
            $('#tablaMaestra').DataTable().clear().draw();

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/Get_Data",
                data: "{" +
                    " Codigo     : '" + $('[id$=inCod]').val() + "', " +
                    " Nombre     : '" + $('#inNom').val() + "', " +
                    " Tarjeta    : '" + $('#b_tarj').val() + "', " +
                    " Estatus    : '" + $('#b_esta option:selected').val() + "', " +
                    " Calenda    : '" + $('#b_cale option:selected').val() + "', " +
                    " Rotar      : '" + $('#b_rota option:selected').val() + "', " +
                    " Divisi1    : '" + $('#b_div1 option:selected').val() + "', " +
                    " Divisi2    : '" + $('#b_div2 option:selected').val() + "', " +
                    " Divisi3    : '" + $('#b_div3 option:selected').val() + "', " +
                    " Divisi4    : '" + $('#b_div4 option:selected').val() + "', " +
                    " Incid      : '" + $('#b_incid option:selected').val() + "', " +
                    " Incidencia : '" + $('#b_inci option:selected').val() + "', " +
                    " TratPortal : '" + $('#b_trat').is(':checked') + "', " +
                    " FechAct    : '" + $('#b_fact').val() + "' " +
                    "}",
                dataType: 'JSON',
                success: function (response) {
                    if (response.d.length == 1) clickar = true;

                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {

                            str += '["' + response.d[i].Id + '", "' +
                                response.d[i].Codigo + '", "' +
                                response.d[i].ApellidosYNombre + '", "' +
                                response.d[i].Trat + '", "' +
                                response.d[i].TratPortal + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    var altura = "480";
                    var primCol = "18%";

                    $('#tablaMaestra').DataTable({
                        "columnDefs": [
                            { "searchable": false, "targets": [0, 3, 4] },
                            { "type": "numeric-comma", targets: 1 },
                            { "width": primCol, "targets": 1 }
                        ],
                        "aaSorting": [[1, "asc"]],
                        "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                            $('#tablaMaestraCP thead').remove();

                            //SI EL TRABAJADOR ESTA DADO DE BAJA
                            if (aData[3] == "2" || aData[4] == "N") {
                                $('td', nRow).css('background-color', '#ffd8ce');
                            }
                            //SI EL TRABAJADOR ESTA SIN CP, SOLO PORTAL
                            if (aData[3] == "9") {
                                $('td', nRow).css('background-color', '#daeeff');
                            }
                        },
                        "language": currentLang,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "orderClasses": false,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: altura,
                        data: dato
                    });
                },
                error: function () {
                    console.log("Error");
                }
            });
        }

        function loadDrops() {

            $('.loadIncidencias').each(function () {
                var $this = $(this);
                <% foreach (NominaWeb.Incidencias _este in new NominaWeb.Incidencias().Get_ListaIncidencias(_mn, -1, -1))
        { %>
                $this.append($("<option />").val('<%=_este.Identificador%>').text('<%=_este.Incidencia%> - <%=_este.NombreIncidencia%>'));
                <%}%>
            });

            $('.loadFicha').each(function () {
                var $this = $(this);
                <% foreach (NominaWeb.Incidencias _este in new NominaWeb.Incidencias().Get_ListaIncidenciasFichaTrabajador(_mn, -1, -1))
        { %>
                $this.append($("<option />").val('<%=_este.Identificador%>').text('<%=_este.Incidencia%> - <%=_este.NombreIncidencia%>'));
                <%}%>
            });

            //$.ajax({
            //    type: 'POST',
            //    contentType: "application/json; charset=utf-8",
            //    url: "MaestroTrabajadores.aspx/RellenarDrops",
            //    data: "{}",
            //    dataType: 'JSON',
            //    success: function (response) {

            if ((<%=_mn.login_datos.PerfilGestionId%>) != (<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>) && (<%="'"+_mn.login_datos.ES_GESTOR_DELGRUPO+"'"%>) == "N" && (<%="'"+_mn.login_datos.ES_DIRECTOR_DEUNASOLAEMPRESA+"'"%>) == "N" && (<%="'"+_mn.login_datos.ES_DIRECTOR_DELGRUPO+"'"%>) == "N" && (<%="'"+_mn.login_datos.ES_GESTOR_DEUNASOLAEMPRESA+"'"%>) == "N") {
                $('[id$=BtDescargarExcelTopes]').hide();
                $('[id$=BtDescargarExcelTopesPam]').hide();
                datosTrabajador();
                $('#selectImg').attr('disabled', true);
            }
            //    },
            //    error: function () {
            //        console.log("Error al listar las incidencias");
            //    }
            //});
        }

        function loadDropPobl() {
            $('.loadPoblaciones option').remove();

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/Get_Poblaciones",
                data: "{ProvinciaId : '" + $('#i_provincia option:selected').val() + "'}",
                dataType: 'JSON',
                global: false,
                success: function (response) {

                    var $this = $('.loadPoblaciones');
                    $this.append('<option value="-1"></option>');
                    for (var i = 0; i < response.d.length; i++) {
                        $this.append("<option value='" + response.d[i].Identificador + "'>" + response.d[i].Nombre + "</option>");
                    }
                },
                error: function () {
                    console.log("Error al listar las poblaciones");
                }
            });
        }

        function borrarDato() {
            var tablaMaestra = $("#tablaMaestra").DataTable();

            $('#divDialogo').html($('[id$=LbEliminar]').text() + " " + $('#i_codigo').val() + "?");
            $("#divDialogo").dialog({
                resizable: false,
                modal: true,
                buttons: [{
                    text: $('[id$=LbSi]').text(),
                    click: function () {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/BorreRegistro",
                            data: "{Identificador:" + ClaveActual + "}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d == "") {
                                    var tabla = $('#tablaMaestra').DataTable();
                                    tabla.row('.selected').remove().draw();
                                    mostrarGrid();
                                    load_data();
                                } else {
                                    $().toastmessage('showErrorToast', response.d);
                                }
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante el borre. Inténtelo de nuevo más tarde.");
                            }
                        });
                        $(this).dialog("close");
                    }
                }, {
                    text: $('[id$=LbNo]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }]
            });
        }

        function mostrarGrid() {
            var table = $('#tablaMaestra').DataTable();
            table.search('').columns().search('').draw();
            $('#detalle').fadeOut(function () {
                $('[id$=ImgAnadir]').fadeIn();
                reestablecerCampos()

            });
            $('#tablaMaestra td').removeClass('colorear');
            $('#tablaMaestra tr').removeClass("selected");
            $('.esconder').fadeOut();
        }

        function nuevoDato() {
            PermitirClick = true;
            ClaveActual = -1;
            reestablecerCampos();

            $('#n_codi').val('').removeClass('errorBefore');
            $('#n_nomb').val('').removeClass('errorBefore');
            $('#n_ape1').val('').removeClass('errorBefore');
            $('#n_ape2').val('').removeClass('errorBefore');

            $('#divDialogoNuevoTrab').dialog({
                modal: true,
                width: 400,
                height: 270,
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Añadir trabajador")%>',
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                buttons: [
                    {
                        id: 'btnCompruebaNuevoTrab',
                        text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Añadir") %>',
                        click: function () {
                            var _seguir = true;

                            $('#divDialogoNuevoTrab .errorBefore').each(function () {
                                _seguir = false;
                            });

                            if (_seguir) {
                                validarDato();
                                $(this).dialog("close");
                            }

                        },
                    }, {
                        text: $('[id$=LbCerrar]').text(),
                        click: function () {
                            $(this).dialog("close");
                        }
                    }
                ],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoNuevoTrab").dialog('close'); }); }
            });
        }

        function ocultarGrid() {
            $('.esconder').show("fast");
            $('#detalle').fadeIn("slow");
            $('[id$=ImgAnadir]').hide()
        }

        function reestablecerCampos() {
            $('#map').html('');
            $('#i_provincia option:eq(0)').prop("selected", "selected");
            $('#i_poblacion option').remove();

            $('#tabs ul li').removeClass('tabsError');
            $('input').removeClass('errorBefore');

            $('#i_codigo').val('');
            $('#i_trabajadorNombre').val('');

            $('#i_trabajador').val('0');
            $('#i_nomb').val('');


            /* Generales */

            $('#i_nombre').val('');
            $('#i_apellido1').val('');
            $('#i_apellido2').val('');
            $('#i_fechanaci').val('');
            $('#i_nacionalidad').val('');
            $('#i_sexo option:eq(0)').prop('selected', 'selected');
            $('#i_tipodni option:eq(0)').prop("selected", "selected");
            $('#i_dni').val('');
            $('#i_clavedomicilio option:eq(0)').prop("selected", "selected");
            $('#i_domicilio').val('');
            $('#i_numero').val('');
            $('#i_piso').val('');
            $('#i_letra').val('');
            $('#i_mano').val('');
            $('#i_cpostal').val('');
            $('#i_pais option:eq(70)').prop("selected", "selected");
            $('#i_telefono1').val('');
            $('#i_telefono2').val('');
            $('#i_telefonoempresa').val('');
            $('#i_telefonoemergencia').val('');
            $('#i_fechacarnet').val('');
            $('#i_fechapasapo').val('');
            $('#i_email').val('');
            $('#i_email2').val('');
            $('#i_pdfContrasena').val('');
            $('#i_banco').val('');
            $('#ccprov').val('');
            $('#cccuenta').val('');
            $('#ccdigi').val('');
            $('#i_estadocivil option:eq(0)').prop("selected", "selected");
            $('#i_numhijos').val('0');
            $('#i_irpf').val('0');
            $('#i_irpf_solic').val('0');
            $('#contrato').val('');
            $('#bancolit').val('');
            $('#grupotarlit').val('');
            $('#categorialit').val('');
            $('#discalit').val('');
            $('#i_profesion').val('');

            /* C.P. */

            $('#i_tarj').val('');
            $('#i_tar2').val('');
            $('#i_trat option:eq(0)').prop("selected", "selected");
            $('#i_ftde').val('');
            $('#i_ftha').val('');

            $('#i_cale option:eq(0)').prop("selected", "selected");
            $('#i_menu option:eq(0)').prop("selected", "selected");
            $('#i_menum option:eq(0)').prop("selected", "selected");
            $('#i_inco option:eq(0)').prop("selected", "selected");
            $('#i_gruh option:eq(0)').prop("selected", "selected");
            $('#i_tegr option:eq(0)').prop("selected", "selected");
            $('#i_secc option:eq(0)').prop("selected", "selected");
            $('#i_seab option:eq(0)').prop("selected", "selected");
            $('#i_sea2 option:eq(0)').prop("selected", "selected");
            $('#i_grup option:eq(0)').prop("selected", "selected");
            $('#i_unli option:eq(0)').prop('selected', 'selected');
            $('#i_tit1 option:eq(0)').prop('selected', 'selected');
            $('#i_tit2 option:eq(0)').prop('selected', 'selected');
            $('#i_tit3 option:eq(0)').prop('selected', 'selected');
            $('#i_tit4 option:eq(0)').prop('selected', 'selected');
            $('#i_tia1').val('0');
            $('#i_tia2').val('0');
            $('#i_tia3').val('0');
            $('#i_tia4').val('0');
            $('#i_grt1 option:eq(0)').prop('selected', 'selected');
            $('#i_grt2 option:eq(0)').prop('selected', 'selected');
            $('#i_grt3 option:eq(0)').prop('selected', 'selected');
            $('#i_grt4 option:eq(0)').prop('selected', 'selected');
            $('#i_gra1').val('0');
            $('#i_gra2').val('0');
            $('#i_gra3').val('0');
            $('#i_gra4').val('0');
            $('#i_expt option:eq(0)').prop('selected', 'selected');
            $('#i_exti option:eq(0)').prop('selected', 'selected');
            $('#i_exfd').val('');
            $('#i_exfh').val('');
            $('#i_exfb').val('');
            $('#i_exco').val('0');

            $('#i_dfhe').val('');
            $('#i_hfhe').val('');
            $('#i_nuhe').val('');
            $('#i_hhcu').val('');
            $('#i_dicu').val('');

            $('#i_soci').prop("checked", false);
            $('#i_FicharMovil').prop("checked", false);
            $('#i_AjustarPlan').prop("checked", false);
            $('#i_CompletarMarcajes').prop("checked", false);
            $('#i_PuedeComunicar').prop("checked", false);
            $('#i_PuedeElegirResp').prop("checked", false);
            $('#i_Comoper').prop("checked", false);
            $('#i_TratPortal').prop("checked", false);
            $('#i_pano').prop("checked", false);
            $('#i_canarias').prop("checked", false);
            $('#i_maut').prop("checked", false);
            $('#i_ficharmovilgeo').prop("checked", false);
            $('#i_jredu').prop("checked", false);
            $('#i_foma').prop("checked", false);
            $('#i_director').prop("checked", false);
            $('#i_mepo').val('');

            /* Incidencias */

            $('#i_inc1 option:eq(0)').prop("selected", "selected");
            $('#i_inc2 option:eq(0)').prop("selected", "selected");
            $('#i_inc3 option:eq(0)').prop("selected", "selected");
            $('#i_inc4 option:eq(0)').prop("selected", "selected");
            $('#i_inc5 option:eq(0)').prop("selected", "selected");
            $('#i_inc6 option:eq(0)').prop("selected", "selected");
            $('#i_inc7 option:eq(0)').prop("selected", "selected");
            $('#i_inc8 option:eq(0)').prop("selected", "selected");
            $('#i_inc9 option:eq(0)').prop("selected", "selected");
            $('#i_in10 option:eq(0)').prop("selected", "selected");

            $('#i_in11 option:eq(0)').prop("selected", "selected");
            $('#i_in12 option:eq(0)').prop("selected", "selected");
            $('#i_in13 option:eq(0)').prop("selected", "selected");
            $('#i_in14 option:eq(0)').prop("selected", "selected");
            $('#i_in15 option:eq(0)').prop("selected", "selected");
            $('#i_in16 option:eq(0)').prop("selected", "selected");
            $('#i_in17 option:eq(0)').prop("selected", "selected");
            $('#i_in18 option:eq(0)').prop("selected", "selected");
            $('#i_in19 option:eq(0)').prop("selected", "selected");
            $('#i_in20 option:eq(0)').prop("selected", "selected");
            $('#i_in21 option:eq(0)').prop("selected", "selected");
            $('#i_in22 option:eq(0)').prop("selected", "selected");
            $('#i_in23 option:eq(0)').prop("selected", "selected");
            $('#i_in24 option:eq(0)').prop("selected", "selected");
            $('#i_in25 option:eq(0)').prop("selected", "selected");
            $('#i_in26 option:eq(0)').prop("selected", "selected");

            $('#i_val1').val('0');
            $('#i_val2').val('0');
            $('#i_val3').val('0');
            $('#i_val4').val('0');
            $('#i_val5').val('0');
            $('#i_val6').val('0');
            $('#i_val7').val('0');
            $('#i_val8').val('0');
            $('#i_val9').val('0');
            $('#i_va10').val('0');
            $('#i_va11').val('0');
            $('#i_va12').val('0');
            $('#i_va13').val('0');
            $('#i_va14').val('0');
            $('#i_va15').val('0');
            $('#i_va16').val('0');
            $('#i_va17').val('0');
            $('#i_va18').val('0');
            $('#i_va19').val('0');
            $('#i_va20').val('0');
            $('#i_va21').val('0');
            $('#i_va22').val('0');
            $('#i_va23').val('0');
            $('#i_va24').val('0');
            $('#i_va25').val('0');
            $('#i_va26').val('0');

            $('#i_baj1').prop("checked", false);
            $('#i_baj2').prop("checked", false);
            $('#i_baj3').prop("checked", false);
            $('#i_baj4').prop("checked", false);
            $('#i_baj5').prop("checked", false);
            $('#i_baj6').prop("checked", false);
            $('#i_baj7').prop("checked", false);
            $('#i_baj8').prop("checked", false);
            $('#i_baj9').prop("checked", false);
            $('#i_ba10').prop("checked", false);
            $('#i_ba11').prop("checked", false);
            $('#i_ba12').prop("checked", false);
            $('#i_ba13').prop("checked", false);
            $('#i_ba14').prop("checked", false);
            $('#i_ba15').prop("checked", false);
            $('#i_ba16').prop("checked", false);
            $('#i_ba17').prop("checked", false);
            $('#i_ba18').prop("checked", false);
            $('#i_ba19').prop("checked", false);
            $('#i_ba20').prop("checked", false);
            $('#i_ba21').prop("checked", false);
            $('#i_ba22').prop("checked", false);
            $('#i_ba23').prop("checked", false);
            $('#i_ba24').prop("checked", false);
            $('#i_ba25').prop("checked", false);
            $('#i_ba26').prop("checked", false);


            $('#i_per1 option:eq(0)').prop("selected", "selected");
            $('#i_fvai').val('');


            $('[id$=i_desdeTraba]').val('');
            $('[id$=i_hastaTraba]').val('');

            $('#inputdesdeSecId').val('');
            $('#inputhastaSecId').val('');
            $('#inputdesdeSecCod').val('');
            $('#inputhastaSecCod').val('');
            $('#inputdesdeSecNom').val('');
            $('#inputhastaSecNom').val('');

            /* Correcion */

            $('#i_eraf').prop("checked", false);

            $('#i_fcdi').prop("checked", false);


            /* Tope/Saldo inicial */

            $('#i_coi1 option:eq(0)').prop("selected", "selected");
            $('#i_coi2 option:eq(0)').prop("selected", "selected");
            $('#i_coi3 option:eq(0)').prop("selected", "selected");
            $('#i_coi4 option:eq(0)').prop("selected", "selected");
            $('#i_coi5 option:eq(0)').prop("selected", "selected");
            $('#i_coi6 option:eq(0)').prop("selected", "selected");
            $('#i_coi7 option:eq(0)').prop("selected", "selected");
            $('#i_coi8 option:eq(0)').prop("selected", "selected");
            $('#i_coi9 option:eq(0)').prop("selected", "selected");
            $('#i_coi0 option:eq(0)').prop("selected", "selected");

            $('#i_aci1').val('0');
            $('#i_aci2').val('0');
            $('#i_aci3').val('0');
            $('#i_aci4').val('0');
            $('#i_aci5').val('0');
            $('#i_aci6').val('0');
            $('#i_aci7').val('0');
            $('#i_aci8').val('0');
            $('#i_aci9').val('0');
            $('#i_aci0').val('0');

            /* M.Autom./Viajes */

            $('#i_foho option:eq(0)').prop("selected", "selected");
            $('#i_fohm option:eq(0)').prop("selected", "selected");
            $('#i_fohx option:eq(0)').prop("selected", "selected");
            $('#i_fohj option:eq(0)').prop("selected", "selected");
            $('#i_fohv option:eq(0)').prop("selected", "selected");
            $('#i_fohs option:eq(0)').prop("selected", "selected");
            $('#i_fohd option:eq(0)').prop("selected", "selected");

            /* Acumulados */



            /* Portal */
            $('#i_login').val('');
            $('#i_contrasena').val('');
            $('#i_pomo').prop("checked", false);
            $('#i_pofi').prop("checked", false);
            $('#i_carnet').prop("checked", false);
            $('#i_pasapo').prop("checked", false);
            $('#i_PuedeComunicar').prop("checked", false);
            $('#i_PuedeElegirResp').prop("checked", false);
            $('#i_Comoper').prop("checked", false);
            $('#i_TratPortal').prop("checked", false);
            $('#i_puesto').val('');
            $('#i_profesion').val('');

            /* Otros */
            $('#i_pomo').prop("checked", false);
            $('#i_maob').prop("checked", false);
            $('#i_mail').prop("checked", false);
            $('#i_rele').prop("checked", false);

        }

        function listarDocu() {
            var table = $('#tablaDocumentos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarDocu",
                data: "{Id:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Origen + '","'
                                + response.d[i].Nombre + '","'
                                + response.d[i].NombreFichero.replace('.encrypt', '') + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["","","", <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ningín documento disponible según la selección") %>]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaDocumentos').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 1 },],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });

            $('#divModalDocumentos').dialog({
                // autoOpen: false,
                modal: true,
                width: 500,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalDocumentos").dialog('close'); }); }
            });
        }

        function listarMandos() {
            var div1 = $('#i_secc').val();

            var table = $('#tablaMandos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarMandos",
                data: "{Id:'" + div1 + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Grupo + '","'
                                + response.d[i].Nombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["", <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ningún dato disponible según la selección") %>,""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaMandos').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "50%", "targets": 1 },],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                    $('#tablaMandos_wrapper .dataTables_scrollBody').css('height', 'auto');
                    $('#tablaMandos_wrapper .dataTables_scrollBody').css('min-height', '100px');
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalMandos').dialog({
                // autoOpen: false,
                modal: true,
                width: 700,
                height: 270,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalMandos").dialog('close'); }); }
            });
        }

        function listarResponsables() {

            var table = $('#tablaResponsables').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarResponsables",
                data: "{Id:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Resp_Id + '","'
                                + response.d[i].Nombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["", <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ningún dato disponible según la selección") %>]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaResponsables').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 1 },],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                    $('#tablaResponsables_wrapper .dataTables_scrollBody').css('height', 'auto');
                    $('#tablaResponsables_wrapper .dataTables_scrollBody').css('min-height', '100px');

                    $('#divModalResponsables').dialog({
                        autoOpen: true,
                        modal: true,
                        width: 450,
                        height: 270,
                        show: {
                            effect: "fade",
                            duration: 300
                        },
                        hide: {
                            effect: "fade",
                            duration: 300
                        },
                        title: trabajadorseleccionado,
                        open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalResponsables").dialog('close'); }); }
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }
            });
        }

        /*function abrirDocumento() {
            var DocumentoId = $(this).closest('tr').children('td:nth-child(1)').html();
    
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Asp/Modulos/Default.aspx/Download_Documento",
                data: "{DocumentoId:'" + DocumentoId + "'}",
                dataType: "json",
                success: function (response) {
                    window.open('/Save/Tmp/' + response.d, '_blank');
                },
                error: function (result) {
                    console.log("Se ha producido un error  al abrir el documento.");
                }
            });
        }*/

        function listarCursos(param) {
            var table = $('#tablaCursos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarCursos",
                data: "{Id:'" + ClaveActual + "', Param:'" + param + "'}",
                dataType: "json",
                success: function (response) {
                    console.log("listarcursos", response.d);
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].Area + '","'
                                + response.d[i].CodCurso + ' ' + response.d[i].Descripcion + '","'
                                + response.d[i].FechaInicio + '","'
                                + response.d[i].FechaFin + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["", "", "Sin datos","","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaCursos').DataTable({
                        "aaSorting": [[1, "asc"]],
                        /*"columnDefs": [{ "width": "20%", "targets": 2 }],*/
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "15%", "targets": [1] }, { "width": "40%", "targets": [2] }, { "width": "5%", "targets": [3] }, { "width": "5%", "targets": [4] }],
                        /*"columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],*/
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalCursos').dialog({
                // autoOpen: false,
                modal: true,
                width: 1000,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalCursos").dialog('close'); }); }
            });
        }

        function listarFormacionExterna(param) {
            var table = $('#tablaFormacionExterna').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarFormacionExterna",
                data: "{Id:'" + ClaveActual + "', Param:'" + param + "'}",
                dataType: "json",
                success: function (response) {
                    console.log("responseFE", response.d.length);
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].AreaGranomb + '","'
                                + response.d[i].NombreCapacidad + '","'
                                + response.d[i].FechaValorDeseableStr + '","'
                                + response.d[i].FechaHastaStr + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["", "", "Sin datos","","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaFormacionExterna').DataTable({
                        "aaSorting": [[0, "asc"]],
                        /*"columnDefs": [{ "width": "20%", "targets": 2 }],*/
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "3%", "targets": [1] }, { "width": "40%", "targets": [2] }, { "width": "5%", "targets": [3] }, { "width": "5%", "targets": [4] }],
                        /*"columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],*/
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalFormacionExterna').dialog({
                // autoOpen: false,
                modal: true,
                width: 1000,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalFormacionExterna").dialog('close'); }); }
            });
        }

        function listarHcoPuestos(param) {
            var table = $('#tablaHcoPuestos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarHcoPuestos",
                data: "{Id:'" + ClaveActual + "', Param:'" + param + "'}",
                dataType: "json",
                success: function (response) {
                    console.log("responseFE", response.d.length);
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].NombrePuesto + '","'
                                + response.d[i].Div1Nombre + '","'
                                + response.d[i].Desde + '","'
                                + response.d[i].Hasta + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["", "", "Sin datos","","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaHcoPuestos').DataTable({
                        "aaSorting": [[0, "asc"]],
                        /*"columnDefs": [{ "width": "20%", "targets": 2 }],*/
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "40%", "targets": [1] }, { "width": "40%", "targets": [2] }, { "width": "5%", "targets": [3] }, { "width": "5%", "targets": [4] }],
                        /*"columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],*/
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalHcoPuestos').dialog({
                // autoOpen: false,
                modal: true,
                width: 1000,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalHcoPuestos").dialog('close'); }); }
            });
        }

        function listarSanciones(param) {
            var table = $('#tablaSanciones').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarSanciones",
                data: "{Id:'" + ClaveActual + "', Param:'" + param + "'}",
                dataType: "json",
                success: function (response) {
                    console.log("responseFE", response.d.length);
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].MotivoNombre + '","'
                                + response.d[i].SancionNombre + '","'
                                + response.d[i].Observaciones + '","'
                                + response.d[i].FechaStr + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["", "", "Sin datos","","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaSanciones').DataTable({
                        "aaSorting": [[0, "asc"]],
                        /*"columnDefs": [{ "width": "20%", "targets": 2 }],*/
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "40%", "targets": [1] }, { "width": "40%", "targets": [2] }, { "width": "5%", "targets": [3] }, { "width": "5%", "targets": [4] }],
                        /*"columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],*/
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalSanciones').dialog({
                // autoOpen: false,
                modal: true,
                width: 1000,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalSanciones").dialog('close'); }); }
            });
        }

        function listarMedico(param) {
            var table = $('#tablaMedico').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarMedico",
                data: "{Id:'" + ClaveActual + "', Param:'" + param + "'}",
                dataType: "json",
                success: function (response) {
                    console.log("responseFE", response.d.length);
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].CodigoPuesto + "-" + response.d[i].NombrePuesto + '","'
                                + response.d[i].ResultadoNombre + '","'
                                + response.d[i].FechaReconoStr + '","'
                                + response.d[i].FechaCaducidadStr + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["", "", "Sin datos","","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaMedico').DataTable({
                        "aaSorting": [[0, "asc"]],
                        /*"columnDefs": [{ "width": "20%", "targets": 2 }],*/
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "50%", "targets": [1] }, { "width": "20%", "targets": [2] }, { "width": "5%", "targets": [3] }, { "width": "5%", "targets": [4] }],
                        /*"columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],*/
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalMedico').dialog({
                // autoOpen: false,
                modal: true,
                width: 1000,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalMedico").dialog('close'); }); }
            });
        }

        function listarCapacidades() {

            var table = $('#tablaCapacidades').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarCapacidades",
                data: "{Id:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            var valactual;

                            if (response.d[i].Vac == 1) {
                                valactual = response.d[i].Txt1 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 2) {
                                valactual = response.d[i].Txt2 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 3) {
                                valactual = response.d[i].Txt3 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 4) {
                                valactual = response.d[i].Txt4 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 5) {
                                valactual = response.d[i].Txt5 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 6) {
                                valactual = response.d[i].Txt6 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 7) {
                                valactual = response.d[i].Txt7 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 8) {
                                valactual = response.d[i].Txt8 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 9) {
                                valactual = response.d[i].Txt9 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 10) {
                                valactual = response.d[i].Txt10 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 11) {
                                valactual = response.d[i].Txt11 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 12) {
                                valactual = response.d[i].Txt12 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 13) {
                                valactual = response.d[i].Txt13 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 14) {
                                valactual = response.d[i].Txt14 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 15) {
                                valactual = response.d[i].Txt15 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 16) {
                                valactual = response.d[i].Txt16 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 17) {
                                valactual = response.d[i].Txt17 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 18) {
                                valactual = response.d[i].Txt18 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 19) {
                                valactual = response.d[i].Txt19 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 20) {
                                valactual = response.d[i].Txt20 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 21) {
                                valactual = response.d[i].Txt21 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 22) {
                                valactual = response.d[i].Txt22 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 23) {
                                valactual = response.d[i].Txt23 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 24) {
                                valactual = response.d[i].Txt24 + " (" + response.d[i].Vac + ")";
                            } else if (response.d[i].Vac == 25) {
                                valactual = response.d[i].Txt25 + " (" + response.d[i].Vac + ")";
                            }

                            var valmin;

                            if (response.d[i].Vmin == 1) {
                                valmin = response.d[i].Txt1 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 2) {
                                valmin = response.d[i].Txt2 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 3) {
                                valmin = response.d[i].Txt3 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 4) {
                                valmin = response.d[i].Txt4 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 5) {
                                valmin = response.d[i].Txt5 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 6) {
                                valmin = response.d[i].Txt6 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 7) {
                                valmin = response.d[i].Txt7 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 8) {
                                valmin = response.d[i].Txt8 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 9) {
                                valmin = response.d[i].Txt9 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 10) {
                                valmin = response.d[i].Txt10 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 11) {
                                valmin = response.d[i].Txt11 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 12) {
                                valmin = response.d[i].Txt12 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 13) {
                                valmin = response.d[i].Txt13 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 14) {
                                valmin = response.d[i].Txt14 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 15) {
                                valmin = response.d[i].Txt15;
                            } else if (response.d[i].Vmin == 16) {
                                valmin = response.d[i].Txt16 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 17) {
                                valmin = response.d[i].Txt17 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 18) {
                                valmin = response.d[i].Txt18 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 19) {
                                valmin = response.d[i].Txt19 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 20) {
                                valmin = response.d[i].Txt20 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 21) {
                                valmin = response.d[i].Txt21 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 22) {
                                valmin = response.d[i].Txt22 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 23) {
                                valmin = response.d[i].Txt23 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 24) {
                                valmin = response.d[i].Txt24 + " (" + response.d[i].Vmin + ")";
                            } else if (response.d[i].Vmin == 25) {
                                valmin = response.d[i].Txt25 + " (" + response.d[i].Vmin + ")";
                            }

                            valmin = 123;

                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Nombre + '","'
                                + response.d[i].NombreEscala + '","'
                                + valmin + '","'
                                + response.d[i].FechaV + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["", <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ningún dato disponible según la selección") %>,"","",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaCapacidades').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: [0] }, { "width": "20%", "targets": 2 }, { "width": "20%", "targets": 3 }, { "width": "20%", "targets": 4 }],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }

            });
            $('#divModalCapacidades').dialog({
                // autoOpen: false,
                modal: true,
                width: 800,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalCapacidades").dialog('close'); }); }

            });
        }

        function listarRiesgos() {
            var table = $('#tablaRiesgos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ListarRiesgos",
                data: "{Id:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            var txt;

                            if (response.d[i].Valor == 1) {
                                txt = response.d[i].Txt1 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 2) {
                                txt = response.d[i].Txt2 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 3) {
                                txt = response.d[i].Txt3 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 4) {
                                txt = response.d[i].Txt4 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 5) {
                                txt = response.d[i].Txt5 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 6) {
                                txt = response.d[i].Txt6 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 7) {
                                txt = response.d[i].Txt7 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 8) {
                                txt = response.d[i].Txt8 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 9) {
                                txt = response.d[i].Txt9 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 10) {
                                txt = response.d[i].Txt10 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 11) {
                                txt = response.d[i].Txt11 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 12) {
                                txt = response.d[i].Txt12 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 13) {
                                txt = response.d[i].Txt13 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 14) {
                                txt = response.d[i].Txt14 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 15) {
                                txt = response.d[i].Txt15 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 16) {
                                txt = response.d[i].Txt16 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 17) {
                                txt = response.d[i].Txt17 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 18) {
                                txt = response.d[i].Txt18 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 19) {
                                txt = response.d[i].Txt19 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 20) {
                                txt = response.d[i].Txt20 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 21) {
                                txt = response.d[i].Txt21 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 22) {
                                txt = response.d[i].Txt22 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 23) {
                                txt = response.d[i].Txt23 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 24) {
                                txt = response.d[i].Txt24 + " (" + response.d[i].Valor + ")";
                            } else if (response.d[i].Valor == 25) {
                                txt = response.d[i].Txt25 + " (" + response.d[i].Valor + ")";
                            }

                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Nombre + '","'
                                + txt + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["", <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Ningún dato disponible según la selección") %>, ""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaRiesgos').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "width": "25%", "targets": 2 }],
                        "language": currentLang,
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": true,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY: "400px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                }
            });

            var Puesto = $('#i_puesto').val();
            if (typeof Puesto !== 'undefined' && Puesto.length > 0) {
                trabajadorseleccionado += " | " + Puesto;
            }

            $('#divModalRiesgos').dialog({
                // autoOpen: false,
                modal: true,
                width: 500,
                height: 600,
                show: {
                    effect: "fade",
                    duration: 300
                },
                hide: {
                    effect: "fade",
                    duration: 300
                },
                title: trabajadorseleccionado,
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalRiesgos").dialog('close'); }); }

            });
        }

        function load_idiomas() {
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/Get_Idiomas",
                data: "{}",
                dataType: 'JSON',
                success: function (response) {
                    $('#selectIdiomas').find('option').remove();
                    for (var i = 0; i < response.d.length; i++) {
                        $('#selectIdiomas').append("<option value='" + response.d[i].Id + "'>" + response.d[i].Nombre + "</option>");
                    }

                    $('#selectIdiomas option').filter(function (i, e) { return $(e).val() == '<%=_mn.login_datos.Idioma_id %>'; }).prop('selected', 'selected');
                },
                error: function () {
                    console.log("Error al listar los idiomas");
                }
            });

        }

        function comprobarContrasena() {
            var contrasena_nueva = $("#contrasena_nueva").val();

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/ComprobarContrasena",
                data: "{Contrasena:'" + contrasena_nueva + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d == true) {
                        contrasenavalida = true;
                    } else {
                        contrasenavalida = false;
                    }
                },
                error: function () {
                    console.log("Se ha producido un error al comprobar los requisitos de la contraseña. Inténtelo de nuevo más tarde.");
                }
            });
        }

        function cambiarContrasena() {
            loadDrops();
            $('input[type=password]').val('');

            $('[id$=question]').click(function () {
                if ($("#inforequisitos").is(":hidden")) {
                    $("#inforequisitos").slideDown("slow");
                } else {
                    $("#inforequisitos").hide();
                }
            });

            $("#inforequisitos").click(function () {
                $("#inforequisitos").hide();
            });

            $('input[type=password]').click(function () {
                $('input').removeClass('clickado');
                $(this).addClass('clickado');
                $(this).removeClass('errorBefore');
            });

            $("#contrasena_nueva_2").blur(function () {
                $(".toast-item").remove();

                var contrasena_nueva = $("#contrasena_nueva").val();
                var contrasena_nueva_2 = $("#contrasena_nueva_2").val();

                if (contrasena_nueva_2 != "") {
                    if (contrasena_nueva != contrasena_nueva_2) {
                        $("#contrasena_nueva").addClass('errorBefore');
                        $("#contrasena_nueva_2").addClass('errorBefore');
                        $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "La contraseña no está bien repetida.")%>');
                    }
                    else {
                        $("#contrasena_nueva").removeClass('errorBefore');
                        $("#contrasena_nueva_2").removeClass('errorBefore');
                        comprobarContrasena();
                    }
                } else {
                    $("#contrasena_nueva").removeClass('errorBefore');
                    $("#contrasena_nueva_2").removeClass('errorBefore');
                }
            });

            $('[id$=btnEnviar]').click(function () {
                $(".toast-item").remove();

                var contrasena_inicial = $("#i_contrasena").val();
                var contrasena_nueva = $("#contrasena_nueva").val();
                var contrasena_nueva_2 = $("#contrasena_nueva_2").val();
                var idioma_nuevo = $("#selectIdiomas option:selected").val();
                if (contrasena_nueva.length == 0) { //si la nueva contrasena esta vacia, solo cambiamos el idioma
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "MaestroTrabajadores.aspx/EnviarPeticionSoloIdioma",
                        data: "{IdiomaNuevo:'" + idioma_nuevo + "', Trab_id:'" + ClaveActual + "'}",
                        dataType: "json",
                        success: function (response) {
                            $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Idioma actualizado correctamente. Debe cerrar sesión.")%>');
                            //datosTrabajador();
                        },
                        error: function (response) {
                            console.log("Se ha producido un error al actualizar el idioma. Inténtelo de nuevo más tarde.");
                        }
                    });
                } else { // si la nueva contrasena esta rellena
                    if (pass_segura) { //si tiene la opcion de Password Segura

                        if (contrasenavalida == true) {
                            $.ajax({ //se cumplen los requisitos
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "MaestroTrabajadores.aspx/EnviarPeticion",
                                data: "{ContrasenaNueva:'" + contrasena_nueva + "', IdiomaNuevo:'" + idioma_nuevo + "', Trab_id:'" + ClaveActual + "'}",
                                dataType: "json",
                                success: function (response) {
                                    $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Contraseña e idioma actualizados correctamente.")%>');
                                    //datosTrabajador();
                                },
                                error: function (response) {
                                    console.log("Se ha producido un error al actualizar la contraseña y el idioma. Inténtelo de nuevo más tarde.");
                                }
                            });
                        } else {// no se cumplen los requisitos
                            $("#contrasena_nueva").addClass('errorBefore');
                            $("#contrasena_nueva_2").addClass('errorBefore');
                            $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "La Contraseña no cumple los requisitos.")%>');
                        }
                    } else { //si no tiene la opcion de Password Segura
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/EnviarPeticion",
                            data: "{ContrasenaNueva:'" + contrasena_nueva + "',IdiomaNuevo:'" + idioma_nuevo + "', Trab_id:'" + ClaveActual + "'}",
                            dataType: "json",
                            success: function (response) {
                                $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Contraseña e idioma actualizados correctamente.")%>');
                                //datosTrabajador();
                            },
                            error: function (response) {
                                console.log("Se ha producido un error al actualizar la contraseña y el idioma. Inténtelo de nuevo más tarde.");
                            }
                        });
                    }
                }
            });

            $('[id$=btnAcceso]').click(function () {
                if (ClaveActual == -1) {
                    $().toastmessage('showErrorToast', 'No hay trabajador seleccionado');
                    return;
                }
                var url = '/Asp/Modulos/DefaultBerbaHR.aspx?US=' + ClaveActual;
                window.open(url, '_blank');
            });
        }

        function descargarDocumento() {
            var id = $(this).closest('tr').children('td:nth-child(1)').html();
            var tipo = $(this).closest('tr').children('td:nth-child(2)').html();
            var fichero = $(this).closest('tr').children('td:nth-child(4)').html();

            if (typeof id !== 'undefined') {
                <% 
        if (_mn.login_datos.PerfilGestionId == NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL || _mn.login_datos.ES_GESTOR_DELGRUPO == "S")
        {
                %>
                $('#divDialogoDocumento').html("¿Descargar o Eliminar documento?");
                $('#divDialogoDocumento').dialog({
                    closeOnEscape: false,
                    resizable: false,
                    modal: true,
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoDocumento").dialog("close"); }); },
                    buttons: [{
                        text: "Descargar",
                        click: function () {
                            abrirDocumento(id, fichero);
                            $('#divDialogoDocumento').dialog("close");
                        }
                    }, {
                            text: "Borrar",
                            class: 'borrarButtonClass',
                            click: function () {
                                $("#divDialogo").html('<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Confirmar borrado del fichero") %>');
                                $("#divDialogo").dialog({
                                    resizable: false,
                                    height: "auto",
                                    width: 400,
                                    modal: true,
                                    buttons: {
                                            "<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Borrar") %>": function () {
                                            borrarDocumento(id, fichero);
                                            $().toastmessage('showSuccessToast', 'Documento borrado.');
                                            $('#divDialogo').dialog("close");
                                            $('#divDialogoDocumento').dialog("close");
                                            $("#divModalDocumentos").dialog("close");
                                            $('.selected').click();
                                        },
                                            "<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cancelar") %>": function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                });
                                //borrarDocumento(id, fichero);
                                //$().toastmessage('showSuccessToast', 'Documento borrado.');
                                //$('#divDialogoDocumento').dialog("close");
                                //$('.selected').click();
                            }
                        }, {
                            text: "Enviar Email",
                            click: function () {
                                $("#divDialogo").html('<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Confirmar envío") %>');
                                $("#divDialogo").dialog({
                                    resizable: false,
                                    height: "auto",
                                    width: 400,
                                    modal: true,
                                    buttons: {
                                            "<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Enviar") %>": function () {
                                            enviaremailfirma(id, fichero);
                                            $('#divDialogo').dialog("close");
                                            $('#divDialogoDocumento').dialog("close");
                                            $("#divModalDocumentos").dialog("close");
                                            $('.selected').click();
                                        },
                                        "<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cancelar") %>": function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                });
                            }
                        }]
                });
                <%
        }
        else
        {
                %>
                abrirDocumento(id, fichero);
                <%
        }
                %>
            }
        }

        function enviaremailfirma(id, fichero) {
            console.log("sdsdsdsd");
            var DocumentoId = id;
            var Fitxero = fichero;
            $().toastmessage('showToast', {
                text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Enviando aviso")%>.',
                sticky: true,
                position: 'middle-center',
                type: 'success'
            });
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroTrabajadores.aspx/EnviarEmailFirma",
                data: "{" +
                    " DocumentoId   : '" + DocumentoId + "', Fichero : '" + Fitxero + "' " +
                    "}",
                dataType: "json",
                success: function (response) {
                    $('.toast-item').remove();
                    if (response.d != '') {
                        $().toastmessage('showToast', {
                            text: response.d,
                            sticky: true,
                            position: 'middle-center',
                            type: 'error'
                        });
                    } else {
                        $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Solicitud enviada.")%>');
                    }

                },
                error: function (result) {
                    console.log("Se ha producido un error  al abrir el documento.");
                }
            });
        }

        function sendFile() {
            var formData = new FormData();
            formData.append('file', $('#f_Upload')[0].files[0]);

            $.ajax({
                type: 'post',
                url: '/Asp/Modulos/SubidaTrabFotos.ashx?TrabId=' + ClaveActual,
                data: formData,
                success: function (status) {
                    if (status != 'error') {
                        $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Documento añadido correctamente")%>');

                        var ruta = '/Carpetas/TrabFotos/<%=_mn.login_datos.instalacion_datos.IdInstalacion %>/' + status;

                        $('#selectImg').append('<option value="' + ruta + '">' + status + '</option>');

                        var select = document.getElementById('selectImg');
                        select.selectedIndex = select.options.length - 1;

                        $('#i_imagen img').attr('src', '' + ruta)

                        $('#divDialogoSubir').dialog("close");
                    }
                },
                processData: false,
                contentType: false,
                error: function () {
                    alert("Whoops something went wrong!");
                }
            });
        }

        /* Geo */
        function initMap() {
            if ($('#i_tipo option:selected').val() == 2) {
                document.getElementById('divDatosTraking').classList.remove('hidden');
                document.getElementById('tituloRuta').innerText = "Ruta del " + document.getElementById('geo_fecha1').value;
                $('#contenedorMap').append('<div id="myMap" class="hidden" style="width: 100%; height: 400px; margin: 0 auto"></div>');
                $('#myMap').html('');
                $('#contenedorMap').append('<div id="snappedMap" style="width: 100%; height: 400px; margin: 0 auto"></div>');
                $('#snappedMap').html('');
                var isAccordion = $("#accordion").hasClass("ui-accordion");
                var isAccordion2 = $("#accordion2").hasClass("ui-accordion");
                if (isAccordion) $("#accordion").accordion("destroy");
                if (isAccordion2) $("#accordion2").accordion("destroy");
                document.getElementById('accordion').innerText = "";
                document.getElementById('accordion2').innerText = "";
                document.getElementById('spanTiempoRegistrado').innerText = "";
                document.getElementById('spanDistanciaTotal').innerText = "";
                document.getElementById('spanPausaJornada').innerText = "";


                //let points, tramos;
                //let tramos = [];
                //let allPoints = [];
                const colors = [
                    '#FF0000',
                    '#00FF00',
                    '#0000FF',
                    '#FFFF00',
                    '#00FFFF',
                    '#FF00FF',
                    '#000000',
                ];
                const markers = [
                    "https://maps.google.com/mapfiles/ms/icons/red-dot.png",
                    "https://maps.google.com/mapfiles/ms/icons/blue-dot.png",
                    "https://maps.google.com/mapfiles/ms/icons/purple-dot.png",
                    "https://maps.google.com/mapfiles/ms/icons/yellow-dot.png",
                    "https://maps.google.com/mapfiles/ms/icons/green-dot.png",
                ]

                //let labelIndex = 0;
                let a_cat = [], a_horas = [], a_calles = [], a_pausasRuta = [], pausaJornada = "";
                //let numTramos;
                let rawMap, snappedMap;
                let horaEntrada = "00:00";
                let horaSalida = "00:00";



                const getJSON = (response) => {
                    return response.json();
                }
                //const labels = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                const drawPoints = (tramos_) => {

                    let tramos = tramos_.d.filter(m => m.length > 1);
                    //console.log('tramos length', tramos.length);

                    if (tramos.length > 0) {
                        //rawMap = new google.maps.Map(document.getElementById('myMap'), {
                        //    center: { lat: 40.4165, lng: -3.70256 },
                        //    zoom: 10
                        //});
                        //console.log('tramos drawpoints', tramos);
                        //snappedMap = new google.maps.Map(document.getElementById('snappedMap'), {
                        //    center: { lat: 40.4165, lng: -3.70256 },
                        //    zoom: 10,
                        //    mapTypeId: 'satellite'
                        //});

                        //fit map bounds to the points
                        //let bounds = new google.maps.LatLngBounds();


                        //tramos.forEach((tramo, tramosindex) => {

                        //    let str = '[';
                        //    tramo.forEach((item, index) => {
                        //        str += '{"lat":' + item.Latitud.replace(",", ".") + ', "lng":' + item.Longitud.replace(",", ".") + ', "cat":' + item.NumRuta + '}';

                        //        if (index < tramo.length - 1) {
                        //            str += ',';
                        //        }

                        //    });
                        //    str += "]";

                        // puntos por tramo
                        //let points = JSON.parse(str);
                        //allPoints.push(points);


                        //Pinto las coordenadas directamente en el mapa. Sin pasarlo ni por la API Roads 
                        //for (let i = 0; i < points.length - 1; ++i) {
                        //    let path = new google.maps.Polyline({
                        //        path: [points[i], points[i + 1]],
                        //        strokeColor: colors[points[i].cat],
                        //        strokeWeight: 5
                        //    });
                        //    path.setMap(snappedMap);
                        //}
                        //Pinto las coordenadas directamente en el mapa. Sin pasarlo ni por la API Roads 
                        //for (let i = 0; i < points.length - 1; ++i) {
                        //    let path = new google.maps.Polyline({
                        //        path: [points[i], points[i + 1]],
                        //        strokeColor: colors[points[i].cat],
                        //        strokeWeight: 5
                        //    });
                        //    path.setMap(rawMap);
                        //}

                        //Añado marcadores en el mapa.
                        //var marker = new google.maps.Marker({
                        //    position: new google.maps.LatLng(points[0].lat, points[0].lng),
                        //    map: rawMap,
                        //    icon: markers[points[0].cat]
                        //});

                        //marker = new google.maps.Marker({
                        //    position: new google.maps.LatLng(points[points.length - 1].lat, points[points.length - 1].lng),
                        //    map: rawMap,
                        //    icon: markers[points[points.length - 1].cat]
                        //});


                        //});

                        //allPoints = [].concat.apply([], allPoints);
                        //allPoints.forEach(point => bounds.extend(point));

                        //rawMap.fitBounds(bounds);
                        //snappedMap.fitBounds(bounds);
                    }
                    else {
                        $('#contenedorMap').html('<p style="color:red;">No hay rutas en esta fecha para este trabajador</p>');
                    }



                    return tramos;
                };

                //API Roads. Le envio las coordenadas y google las transforma al punto en la carretera más cercano.
                const requestSnapToRoads = (tramos) => {
                    tramos = tramos.d.filter(m => m.length > 1);
                    console.log('tramos requestSnapToRoads', tramos);
                    //Variable global. Porque más abajo ya no se el numero de tramos que hay. Ylo necesito saber en la ultima función
                    //en la que se pinta el snappedrouds.
                    //numTramos = tramos.length;
                    //console.log('numTramos', numTramos);
                    let requests = [], _tramos = [], aux_horas = [], aux_calles = [];
                    tramos.forEach((tramo) => {

                        let str = '[';
                        tramo.forEach((item, index) => {
                            //str += '{"lat":' + item.Latitud.replace(",", ".") + ', "lng":' + item.Longitud.replace(",", ".") + ', "cat":' + item.NumRuta + ',"fecha":"' + item.FechaStr + ' ' + item.HoraStr + '"}';
                            str += '{"lat":' + item.Latitud.replace(",", ".") + ', "lng":' + item.Longitud.replace(",", ".") + ', "cat":' + item.NumRuta + ',"fecha":"' + item.FechaStr + ' ' + item.HoraStr + '","hora":"' + item.HoraStr + '", "calle":"' + item.Calle + '", "pausaruta":"' + item.PausaRuta + '","pausajornada":"' + item.PausaJornada + '"}';
                            if (index < tramo.length - 1) {
                                str += ',';
                            }
                        });
                        str += "]";


                        // will be used later for snapping to roads
                        _tramos.push(JSON.parse(str));
                    });
                    //console.log('_tramos', _tramos);
                    _tramos.forEach((points) => {
                        let auxcont = 0;
                        //console.log('points length', points.length);
                        for (let i = 0; i < points.length; i += 100) {
                            let params = new URLSearchParams();
                            params.append('interpolate', 'true');
                            //params.append('interpolate', 'false');
                            params.append('key', 'AIzaSyBFZtsZ-UJgUIfAiTIU3nlHAyOqm2-603M');
                            params.append('path', points
                                .slice(i, i + 100)
                                .map(point => {
                                    return `${point.lat},${point.lng}`;
                                })
                                .join('|'));


                            requests.push(fetch(`https://roads.googleapis.com/v1/snapToRoads?${params}`));
                            a_cat.push(points[0].cat);
                            if (auxcont == 0) {

                                aux_horas.push(points[0].hora);
                                aux_horas.push(points[points.length - 1].hora);

                                aux_calles.push(points[0].calle);
                                aux_calles.push(points[points.length - 1].calle);
                            }
                            auxcont++;
                        }
                        a_horas.push(aux_horas);
                        aux_horas = [];

                        a_calles.push(aux_calles);
                        aux_calles = [];
                        a_pausasRuta.push(points[0].pausaruta);

                    });
                    //console.log('a_horas',a_horas);
                    pausaJornada = _tramos[_tramos.length - 1][0].pausajornada;


                    return Promise.all(requests).then(responses => Promise.all(responses.map(getJSON)));

                };

                //Pinta los puntos obtenidos de API Roads en el mapa y conseguimos la distancia.
                const drawSnappedPoints = (snappedPoints_) => {
                    let _snappedPoints = [];
                    a_cat.forEach((cat, catindex) => {
                        _snappedPoints.push(snappedPoints_[catindex].snappedPoints);
                        _snappedPoints[catindex].forEach((item) => {
                            item['cat'] = cat;
                        });
                    });

                    let allSnappedPoints = [], cambiotramo = true;
                    for (let i = 0; i < _snappedPoints.length; i++) {
                        if (cambiotramo) {
                            _snappedPoints[i].forEach((puntosTramo) => {
                                allSnappedPoints.push(puntosTramo);
                            });
                        }
                        for (let j = i + 1; j < _snappedPoints.length; j++) {

                            if (_snappedPoints[i][0].cat == _snappedPoints[j][0].cat) {
                                _snappedPoints[j].forEach((puntosTramo) => {
                                    allSnappedPoints.push(puntosTramo);

                                });
                                j = _snappedPoints.length;
                                cambiotramo = false;
                            }
                            else {
                                cambiotramo = true;
                            }
                        }
                    }
                    var key = "cat";

                    var snappedPoints = [...allSnappedPoints.reduce((acc, o) =>
                        acc.set(o[key], (acc.get(o[key]) || []).concat(o)), new Map).values()];


                    console.log('allSnappedPoints', allSnappedPoints);
                    console.log('snappedPoints', snappedPoints);
                    console.log('a_horas', a_horas);
                    console.log('a_calles', a_calles);

                    //#region PINTAR MAPA
                    let path = [], str = "", distanciaSegmentos = [], pos1, pos2, distanciaSegmento, totalDistancia = 0;

                    snappedPoints.forEach((tramo, indextramo) => {
                        distanciaSegmento = 0;
                        console.log('tramo', tramo);
                        str = "[";
                        for (let index = 0; index < tramo.length; index++) {
                            str += '{';
                            str += '"cat":' + tramo[index].cat + ',';
                            str += '"lat":' + tramo[index].location.latitude + ',';
                            str += '"lng":' + tramo[index].location.longitude + '';
                            str += '}';

                            if (index < tramo.length - 1) {
                                str += ',';

                                pos1 = new google.maps.LatLng(tramo[index].location.latitude, tramo[index].location.longitude);
                                pos2 = new google.maps.LatLng(tramo[index + 1].location.latitude, tramo[index + 1].location.longitude);
                                distanciaSegmento += google.maps.geometry.spherical.computeDistanceBetween(pos1, pos2) / 1000;


                            }

                        }
                        str += ']';

                        totalDistancia += distanciaSegmento;
                        distanciaSegmentos.push(distanciaSegmento);
                        path.push(JSON.parse(str));

                    });
                    console.log('path', path);

                    //Pintar mapa, recorrido y marcadores.
                    let snappedMap = new google.maps.Map(document.getElementById('snappedMap'), {
                        center: { lat: path[0][0].lat, lng: path[0][0].lng },
                        zoom: 10,
                        mapTypeId: 'satellite'
                    });

                    let marker;
                    path.forEach((tramo, indextramo) => {
                        new google.maps.Polyline({
                            path: tramo,
                            strokeColor: colors[tramo[0].cat],
                            strokeOpacity: 0.8,
                            strokeWeight: 8
                        }).setMap(snappedMap);

                        marker = new google.maps.Marker({
                            position: new google.maps.LatLng(tramo[0].lat, tramo[0].lng),
                            map: snappedMap,
                            //label: labels[labelIndex++ % labels.length],
                            icon: markers[tramo[tramo.length - 1].cat],
                            title: a_horas[indextramo][0] + " - " + a_calles[indextramo][0]
                        });

                        marker = new google.maps.Marker({
                            position: new google.maps.LatLng(tramo[tramo.length - 1].lat, tramo[tramo.length - 1].lng),
                            map: snappedMap,
                            //label: labels[labelIndex++ % labels.length],
                            icon: markers[tramo[tramo.length - 1].cat],
                            title: a_horas[indextramo][1] + " - " + a_calles[indextramo][1]
                        });
                    });
                    //#endregion


                    let div = "", divSegmento = "";
                    if (snappedPoints.length == 1) {
                        div += '<h3 class="tituloSeccion">' + a_horas[0][0] + ' Entrada</h3>' +
                            '<div>' +
                            '<p>' +
                            '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[0][0] + '</span>' +
                            '</p>' +
                            '</div>';

                        div += '<h3 class="tituloSeccion">' + a_horas[0][1] + ' Salida</h3>' +
                            '<div>' +
                            '<p>' +
                            '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[0][1] + '</span>'
                        '</p>' +
                            '</div>';

                        divSegmento +=
                            '<h3 class="tituloSeccion">' + a_horas[0][0] + ' Segmento de ruta 1</h3>' +
                            '<div>' +
                            '<p>' +
                            '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[0][0] + '</span>' +
                            '</p>' +
                            '<p>' +
                            '<strong>Fin: </strong><span class="spanCoordenadas">' + a_calles[0][1] + '</span>' +
                            '</p>' +
                            //'<strong>Distancia: </strong><span>' + distanciaSegmento.toFixed(2).replace('.', ',') + ' Km</span>' +
                            '<strong>Distancia: </strong><span>' + distanciaSegmentos[0].toFixed(2).replace('.', ',') + ' Km</span>' +
                            '<p>' +
                            '<strong>Tiempo: </strong><span>' + DameDiferenciaEntreHoras(a_horas[0][1], a_horas[0][0]) + '</span>' +
                            '</p>' +
                            '<p>' +
                            '<strong>Pausa Ruta: </strong><span>' + (a_pausasRuta[0] == "" ? "00:00" : a_pausasRuta[0]) + '</span>' +
                            '</p>' +
                            '</div>';
                    }
                    else {
                        div += '<h3 class="tituloSeccion">' + a_horas[0][0] + ' Entrada</h3>' +
                            '<div>' +
                            '<p>' +
                            '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[0][0] + '</span>' +
                            '</p>' +
                            '</div>';
                        snappedPoints.forEach((tramo, indextramo) => {
                            console.log('distanciaSegmento', distanciaSegmento);
                            if (indextramo != 0) {
                                div += '<h3 class="tituloSeccion">' + a_horas[indextramo][0] + ' P. Control</h3>' +
                                    '<div>' +
                                    '<p>' +
                                    '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[indextramo][0] + '</span>' +
                                    '</p>' +
                                    '</div>';
                            }
                            divSegmento +=
                                '<h3 class="tituloSeccion">' + a_horas[indextramo][0] + ' Segmento de ruta ' + (indextramo + 1) + '</h3>' +
                                '<div>' +
                                '<p>' +
                                '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[indextramo][0] + '</span>' +
                                '</p>' +
                                '<p>' +
                                '<strong>Fin: </strong><span class="spanCoordenadas">' + a_calles[indextramo][1] + '</span>' +
                                '</p>' +
                                //'<strong>Distancia: </strong><span>' + distanciaSegmento.toFixed(2).replace('.', ',') + ' Km</span>' +
                                '<strong>Distancia: </strong><span>' + distanciaSegmentos[indextramo].toFixed(2).replace('.', ',') + ' Km</span>' +
                                '<p>' +
                                '<strong>Tiempo: </strong><span>' + DameDiferenciaEntreHoras(a_horas[indextramo][1], a_horas[indextramo][0]) + '</span>' +
                                '</p>' +
                                '<p>' +
                                '<strong>Pausa Ruta: </strong><span>' + (a_pausasRuta[indextramo] == "" ? "00:00" : a_pausasRuta[indextramo]) + '</span>' +
                                '</p>' +
                                '</div>';


                        });
                        div += '<h3 class="tituloSeccion">' + a_horas[a_horas.length - 1][1] + ' Salida</h3>' +
                            '<div>' +
                            '<p>' +
                            '<strong>Inicio: </strong><span class="spanCoordenadas">' + a_calles[a_calles.length - 1][1] + '</span>' +
                            '</p>' +
                            '</div>';
                    }



                    document.getElementById('accordion').innerHTML = div;
                    $("#accordion").accordion({
                        collapsible: true,
                        heightStyle: "content",
                    });

                    document.getElementById('accordion2').innerHTML = divSegmento;
                    $("#accordion2").accordion({
                        collapsible: true,
                        heightStyle: "content",
                    });

                    let spanTiempoRegistrado = document.getElementById('spanTiempoRegistrado');
                    let spanDistancia = document.getElementById('spanDistanciaTotal');
                    let spanPausaJornada = document.getElementById('spanPausaJornada');

                    spanTiempoRegistrado.innerText = DameDiferenciaEntreHoras(a_horas[a_horas.length - 1][1], a_horas[0][0]);
                    spanDistancia.innerText = totalDistancia.toFixed(2).replace('.', ',') + " Km";
                    spanPausaJornada.innerText = pausaJornada;
                };


                fetch('MaestroTrabajadores.aspx/GetTrakingGeolocalizados', {
                    method: 'POST',
                    body: "{TrabId:'" + ClaveActual + "', DesdeFecha:'" + $('#geo_fecha1').val() + "', HastaFecha:'" + $('#geo_fecha2').val() + "'}",
                    headers: {
                        'Content-type': 'application/json'
                    }

                })
                    .then(getJSON)
                    //.then(drawPoints)
                    .then(requestSnapToRoads)
                    .then(drawSnappedPoints)
                    .catch(console.log);



            }
           <%-- else {

                $('#contenedorMap').append('<div id="myMap" style="width: 100%; height: 2000px; margin: 0 auto"></div>');
                        $('#myMap').html('');
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroTrabajadores.aspx/GetMarcajesGeolocalizados",
                            data: "{TrabId:'" + ClaveActual + "', DesdeFecha:'" + $('#geo_fecha1').val() + "', HastaFecha:'" + $('#geo_fecha2').val() + "'}",
                            dataType: "json",
                            success: function (result) {

                                if (result.d.length == 0) {
                                    $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Marcajes no encontrados") %>');
                            } else {
                                var locations = [];
                                for (var i = 0; i < result.d.length; i++) {
                                    var _dato = result.d[i].split("|");
                                    var _location = ["<h2>" + _dato[0] + "</h2> <h4 style='text-align: center;'>" + _dato[1] + "</h4>", _dato[2], _dato[3], i];
                                    locations.push(_location);
                                }


                                //GENERAMOS EL MAPA

                                let latitud = locations[0][1];
                                let longitud = locations[0][2];
                                const tilesProvider = 'https://tile.openstreetmap.org/{z}/{x}/{y}.png';
                                myMap = new L.map('myMap').setView(new L.LatLng(latitud, longitud), 8);
                                L.tileLayer(tilesProvider, {
                                    maxZoom: 19
                                }).addTo(myMap);

                                var i;

                                for (i = 0; i < locations.length; i++) {

                                    latitud = locations[i][1];
                                    longitud = locations[i][2];
                                    let marker = L.marker([latitud, longitud]).bindTooltip(result.d[i].split("|")[0] + ' ' + result.d[i].split("|")[1]).addTo(myMap)



                                }



                            }


                        }
                    });
            }--%>


        }

        function DameDiferenciaEntreHoras(hora1, hora2) {
            hora1 = hora1.split(":");
            hora2 = hora2.split(":");
            let t1 = new Date();
            let t2 = new Date();

            t1.setHours(hora1[0], hora1[1]);
            t2.setHours(hora2[0], hora2[1]);

            //Aquí hago la resta
            t1.setHours(t1.getHours() - t2.getHours(), t1.getMinutes() - t2.getMinutes(), t1.getSeconds() - t2.getSeconds());

            //Imprimo el resultado
            let a = "La diferencia es de: " + (t1.getHours() ? t1.getHours() + (t1.getHours() > 1 ? " horas" : " hora") : "") + (t1.getMinutes() ? ", " + t1.getMinutes() + (t1.getMinutes() > 1 ? " minutos" : " minuto") : "") + (t1.getSeconds() ? (t1.getHours() || t1.getMinutes() ? " y " : "") + t1.getSeconds() + (t1.getSeconds() > 1 ? " segundos" : " segundo") : "");

            return t1.getHours().toString().padStart(2, "0") + ":" + t1.getMinutes().toString().padStart(2, "0") + ":" + t1.getSeconds().toString().padStart(2, "0");
        }

    </script>
</asp:Content>
