<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master"
    CodeFile="ListadoHcoGenerado.aspx.cs" CodeFileBaseClass="CoreAspBase" Inherits="Asp_ListadoHcoGenerado"
    EnableEventValidation="false" %>

<%--EnableEventValidation="false" --%>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<%@ Register Assembly="System.Web.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
    Namespace="System.Web.UI.WebControls" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainNoUpdate">

    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script src="../../../js/multiple-select.min.js"></script>

    <cc1:MaskedEditExtender ID="MaskedEditExtender3" runat="server" TargetControlID="TxBuscaDesde"
        Mask="99/99/9999" MaskType="Date" AutoComplete="true" MessageValidatorTip="true"
        ClearTextOnInvalid="true">
    </cc1:MaskedEditExtender>
    <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" TargetControlID="TxBuscaHasta"
        Mask="99/99/9999" MaskType="Date" AutoComplete="true" MessageValidatorTip="true"
        ClearTextOnInvalid="true">
    </cc1:MaskedEditExtender>
    <asp:Label ID="LbTrabajadores" runat="server" Text="Trabajadores" Style="display: none;"></asp:Label>
    <style>
        #divContenedor table {
            background-color: #ffffff;
        }

        #tablaModalConEmpresa td:nth-child(4), #tablaModalConEmpresa td:nth-child(1) {
            display: none;
        }

        th span {
            filter: progid:DXImageTransform.Microsoft.BasicImage(rotation=0.045); /* IE6,IE7 */
            -ms-filter: "progid:DXImageTransform.Microsoft.BasicImage(rotation=0.045)"; /* IE8 */
            -moz-transform: rotate(-45.0deg); /* FF3.5+ */
            -ms-transform: rotate(-45.0deg); /* IE9+ */
            -o-transform: rotate(-45.0deg); /* Opera 10.5 */
            -webkit-transform: rotate(-45.0deg); /* Safari 3.1+, Chrome */
            transform: rotate(-45.0deg); /* Standard */
            padding: 0;
            display: inline-block;
            text-align: center;
            white-space: nowrap;
            transform-origin: 50% 50%;
            font-size: 17px;
        }

        .divGrDatos {
            width: 97%;
            height: auto;
            overflow-x: auto;
        }

        .divContenedor table {
            border: none;
            border-collapse: separate;
        }

        .divContenedor tbody tr:first-child, .divContenedor tbody tr:first-child {
            background-color: #5c9ccc;
            height: 110px;
        }

            .divContenedor td, .divContenedor tbody tr:first-child th {
                padding: .5em 0;
                border: none;
            }

        .divContenedor td {
            border: 1px solid ActiveBorder;
        }

        .divContenedor td {
            padding: .3em .2em .3em 0;
        }

            .divContenedor td:nth-child(1), .divContenedor td:nth-child(2) {
                padding: 0.3em .5em;
            }

            .divContenedor td a {
                color: black;
            }

        .divGrDatos table tr:first-child th:first-child {
            /*  -moz-border-radius-bottomleft: 10px;
            -webkit-border-bottom-left-radius: 10px;
            border-bottom-left-radius: 10px;
             -moz-border-radius-topleft: 10px;
            -webkit-border-top-left-radius: 10px;
            border-top-left-radius: 10px;*/
            height: 85px;
        }

        .divGrDatos table tr:first-child th:last-child {
            /*            -moz-border-radius-bottomright: 10px;
            -webkit-border-bottom-right-radius: 10px;
            border-bottom-right-radius: 10px;
              -moz-border-radius-topright: 10px;
            -webkit-border-top-right-radius: 10px;
            border-top-right-radius: 10px;*/
        }


        .mesClickado {
            width: 80%;
            margin: 0 auto;
        }

        .selected, .selectedConcepto, .selectGrDatos {
            background-color: #b0bed9 !important;
        }

        #panelIzq, #panelDer {
            overflow: hidden;
        }

        #divFiltros {
            background-color: menu;
            border-radius: 4px;
            padding: 1em;
            box-shadow: 0 0 2px #313131;
            /*display: none;*/
        }

            #divFiltros select {
                width: 180px;
            }

            #divFiltros td {
                vertical-align: top;
            }

            #divFiltros img {
                width: 28px;
                cursor: pointer;
            }

        #divDialogo {
            display: none;
        }

            #divDialogo span:not(.ui-slider-handle) {
                display: inline-block;
                width: 130px;
            }

            #divDialogo p {
                margin: .4em 0;
            }

            #divDialogo select {
                width: 228px;
            }

        .divGrMesesTrab td {
            cursor: pointer;
        }

        .divGrMesesTrab table tr:first-child {
            height: 60px;
        }

        .imgLupaModal {
            width: 15px;
        }

        #imgExport, .imgLupaModal {
            cursor: pointer;
        }

        #divExport p:not(.noInline) span {
            display: inline-block;
            width: 157px;
        }

        #divExport input[type=text] {
            width: 50px;
        }

        #divExportAvanzado p:not(.noInline) span {
            display: inline-block;
            width: 160px;
        }

        #divSave span {
            display: inline-block;
            width: 70px;
        }

        .nombreColumna {
            width: 100px;
        }

        .nombreInciSelec {
            width: 220px;
        }


        #amount, #amountMeses {
            width: 80px;
            background-color: transparent;
        }

        .exportImages {
            text-align: center;
        }

            .exportImages input, .exportImages img {
                height: 45px;
                vertical-align: baseline;
                width: auto;
                cursor: pointer;
            }

        #divDialogo select {
            width: 228px;
        }

        .btnDisabled {
            color: grey !important;
            background: lightgrey !important;
            border-color: grey !important;
            cursor: default !important;
        }
    </style>
    <script>
        var ClaveActual = -1;
        var AnioDialogo = new Date().getFullYear();
        var DesdeMesDialogo = new Date().getMonth() + 1;
        var HastaMesDialogo = new Date().getMonth() + 1;
        var selectedTrab = [];




        $(document).ready(function () {

            $('#<%= TxBuscaDesde2.ClientID %>').val('01/01/2025');
            $('#<%= TxBuscaHasta2.ClientID %>').val('01/01/2025');

            $('[id$=BotonVolcarDatos]').button();

            if ($('[id$=GrDatos]').is(':visible') == false && $('[id$=LbError]').text() != "ValorInicial") {
                $('#imgExport').hide();
                $().toastmessage('showToast', {
                    text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No hay datos según la selección")%>',
                    stayTime: 1000,
                    sticky: false,
                    position: 'middle-center',
                    type: 'error',
                    close: function () { $('#divDialogo').dialog('open'); }
                });

            } else {
                $('#imgExport').show();
            }

            if (Tools.readCookie("_AIGE_VolcarDato") != "Nada") {
                if (Tools.readCookie("_AIGE_VolcarDato") == "S") {
                    //$('#divContenedor, #divFiltros').show();
                    $().toastmessage('showSuccessToast', "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado") %>");
                } else if (Tools.readCookie("_AIGE_VolcarDato") == "N") {
                    //$('#divContenedor, #divFiltros').hide();
                    $().toastmessage('showToast', {
                        text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No hay datos segín la selección")%>',
                        stayTime: 1000,
                        sticky: false,
                        position: 'middle-center',
                        type: 'error',
                        close: function () { $('#divDialogo').dialog('open'); }
                    });
                }
                Tools.createCookie("_AIGE_VolcarDato", "Nada", 0);
            }

            if (Tools.readCookie("_AIGE_VolcarTextoFichero") != null) {
                open('/Save/Tmp/' + Tools.readCookie("_AIGE_VolcarTextoFichero"), '', 'top=150,left=350,width=650,height=450');
                Tools.eraseCookie("_AIGE_VolcarTextoFichero");
            }

            <%
        string _s = "";
        try
        {
            _s = new NominaWeb.ParametrosGenericos().ListaMaestroParametrosGenericos(_mn, " and a_parametros.nombre = 'MESNATOCIERRE' ")[0].Valor;
        }
        catch { }
            %>
            var _defaultMeses = <%=_s != "C" ? "true" : "false" %>;


            $('.toggle').toggles({ type: 'select' });
            $('.toggleSeccion').toggles({ text: { on: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actuales") %>', off: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Hist&oacute;ricas") %>' }, type: 'select', on: true });
            $('.toggleMeses').toggles({ text: { on: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Naturales") %>', off: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "D&iacute;as Cierre") %>' }, type: 'select', on: _defaultMeses });
            $('.toggleCale').toggles({ text: { on: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actuales") %>', off: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Hist&oacute;ricas") %>' }, type: 'select', on: true });
            $('.togglePla').toggles({ text: { on: 'ON', off: 'OFF' }, type: 'select', on: true });

            var _esteAnio = new Date().getFullYear();
            var _esteMes = new Date().getMonth() + 1;
            var DesdeAnio;
            var HastaAnio;
            var $este = $(this);
            var empresaPorDefecto = '<%=_mn.login_datos.EmpresaPorDefecto%>';


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "ListadoHcoGenerado.aspx/Get_MinMaxAnos",
                data: "{}",
                dataType: "json",
                success: function (response) {
                    var resultado = response.d.split("|");
                    DesdeAnio = parseInt(resultado[0]);
                    HastaAnio = parseInt(resultado[1]);

                    $('.sliderAnos').slider({
                        range: "min",
                        min: DesdeAnio,
                        max: HastaAnio,
                        value: _esteAnio,
                        slide: function (event, ui) {
                            $("#amount").val(ui.value);
                            $('.valFecha').removeClass('errorBefore');
                        },
                        stop: function (event, ui) {
                            AnioDialogo = ui.value;
                            Get_Fechas();
                        }
                    });
                    $("#amount").val($(".sliderAnos").slider("value"));
                    AnioDialogo = $("#amount").val();

                    $.ajax({
                        type: "POST", contentType: "application/json; charset=utf-8",
                        url: "ListadoHcoGenerado.aspx/Get_Parametros", data: "{}",
                        dataType: "json", success: function (response) {

                            $('[id$=hcoGe01]     option').filter(function (i, e) { return $(e).val() == response.d.GeneCol1; }).prop('selected', 'selected');
                            $('[id$=hcoGe02]     option').filter(function (i, e) { return $(e).val() == response.d.GeneCol2; }).prop('selected', 'selected');
                            $('[id$=hcoGe03]     option').filter(function (i, e) { return $(e).val() == response.d.GeneCol3; }).prop('selected', 'selected');
                            $('[id$=hcoGe04]     option').filter(function (i, e) { return $(e).val() == response.d.GeneCol4; }).prop('selected', 'selected');
                            $('[id$=hcoGe05]     option').filter(function (i, e) { return $(e).val() == response.d.GeneCol5; }).prop('selected', 'selected');
                            $('[id$=hcoInciGe01] option').filter(function (i, e) { return $(e).val() == response.d.GeneInc1; }).prop('selected', 'selected');
                            $('[id$=hcoInciGe02] option').filter(function (i, e) { return $(e).val() == response.d.GeneInc2; }).prop('selected', 'selected');
                            $('[id$=hcoInciGe03] option').filter(function (i, e) { return $(e).val() == response.d.GeneInc3; }).prop('selected', 'selected');
                            $('[id$=hcoInciGe04] option').filter(function (i, e) { return $(e).val() == response.d.GeneInc4; }).prop('selected', 'selected');
                            $('[id$=hcoInciGe05] option').filter(function (i, e) { return $(e).val() == response.d.GeneInc5; }).prop('selected', 'selected');
                            Get_Fechas();

                            //if ($('[id$=PrimeraCarga]').text() == "999") {
                            load_listados();
                            //}
                        }
                    });
                },
                error: function (a) {
                    console.log("Se ha producido un error durante la busqueda de fechas. Inténtelo de nuevo más tarde.");
                }
            });

            $(".sliderMeses").slider({
                range: true,
                min: 1,
                max: 12,
                values: [_esteMes, _esteMes],
                slide: function (event, ui) {
                    $("#amountMeses").val(ui.values[0] + " - " + ui.values[1]);
                    $('.valFecha').removeClass('errorBefore');
                },
                stop: function (event, ui) {
                    DesdeMesDialogo = ui.values[0];
                    HastaMesDialogo = ui.values[1];
                    Get_Fechas();
                }
            });

            $("#amountMeses").val($(".sliderMeses").slider("values", 0) + " - " + $(".sliderMeses").slider("values", 1));


            if ($('[id$=divGrMe]').children().length > 0) {
                $('#divContenedor').addClass('mesClickado');

                $('#panelIzq').css("width", "30%");
                $('#panelIzq').css("float", "left");
                $('#panelDer').css("width", "69%");
                $('#panelIzq table, #panelDer table, .divGrDatos').css("width", "100%");
                $('.divGrDatos').css("overflow-x", "none");

                var num = parseInt($('[id$=LbSelected]').text());
                if (!isNaN(num)) {
                    num++;
                    $('[id$=GrDatos] tr:nth-child(' + (num + 1) + ')').addClass('selected');
                }

            } else {
                $('#divContenedor').removeClass('mesClickado');
            }

            $('#divContenedor table th').each(function () {
                var dato = $(this).html();
                $(this).empty();
                $(this).append('<span>' + dato + '</span>')
            });
            lupa();
            $('#selecEmpresas').change(lupa);
            //$('#inputTrabCod').keyup(comprobarCodigo);
            //$('#inputTrabCod').keyup(function () {
            //    if (!$(this).val()) { $(this).removeClass('errorBefore'); }
            //    if ($(this).val().length != 4) { $('#inputTrabId').val(''); }
            //});

            //$('.imgLupaModal').click(modal);
            //$('#imgLupa').click(lupaTrabaConEmpresa);
            //$('#ModalConEmpresa').change(lupaTrabaConEmpresa);

            $('[id$=Drp_FormatoM]').change(function () {
                if ($(this).val() != "T") {
                    $('[id$=Chk_AgruSecc]').prop('checked', false);
                    $('[id$=Chk_AgruSecc]').prop('disabled', true);
                } else {
                    $('[id$=Chk_AgruSecc]').prop('disabled', false);
                    $('[id$=Chk_AgruSecc]').prop('checked', true);
                }
            });

            $('#tablaMaestra tbody').on('click', 'tr', rellenarTextbox);

            var inputId;

            function load_listados() {
                $.ajax({
                    type: "POST", contentType: "application/json; charset=utf-8",
                    url: "ListadoHcoGenerado.aspx/Get_Empresas", data: "{}",
                    dataType: "json",
                    success: function (response) {
                        $('.loadEmpresas option').remove();
                        <%--$('#selecEmpresas').append('<option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Todas")%> </option>');--%>

                        if (('<%=_mn.login_datos.PerfilGestionId%>' == '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL%>')) {
                            $('#selecEmpresas').append('<option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Todas")%> </option>');
                        }

                        $('.loadEmpresas').each(function () {
                            for (var i = 0; i < response.d.length; i++) {
                                $('#selecEmpresas').append("<option value='" + response.d[i].Id + "'>" + response.d[i].Empresa + ' - ' + response.d[i].Nombre + "</option>");
                            }
                            $('#selecEmpresas').val(empresaPorDefecto).change();
                            /*$('#selecEmpresas option:eq(1)').prop('selected', true);*/
                        });
                        lupaTrabajadores();

                        $('#selecEmpresas').multipleSelect({
                            placeholder: "Selecciona empresas",
                            filter: true,
                            selectAll: false,
                            closeOnClick: false,
                            displayValues: true
                        });

                        //$('#ModalConEmpresa option').filter(function (i, e) { return $(e).val() == $('[id$=DrpEmpresa] option:selected').val(); }).prop('selected', 'selected');

                        $.ajax({
                            type: "POST", contentType: "application/json; charset=utf-8",
                            url: "ListadoHcoGenerado.aspx/Get_Incidencias", data: "{}",
                            dataType: "json",
                            success: function (response) {
                                $('.loadIncidencias').each(function () {
                                    for (var i = 0; i < response.d.length; i++) {
                                        $(this).append("<option value='" + response.d[i].Identificador + "'>" + response.d[i].Incidencia + ' - ' + response.d[i].NombreIncidencia + "</option>");
                                    }
                                });

                                $('.loadDrop30').each(function () {
                                    for (var i = 0; i <= 30; i++) {
                                        $(this).append('<option value="' + i + '">' + i + '</option>');
                                    }
                                });

                                $.ajax({
                                    type: "POST",
                                    contentType: "application/json; charset=utf-8",
                                    url: "ListadoHcoGenerado.aspx/Get_ListadosCab",
                                    data: "{}",
                                    dataType: "json",
                                    success: function (response) {
                                        $('.selectListados').each(function () {
                                            for (var i = 0; i < response.d.length; i++) {
                                                $(this).append('<option value="' + response.d[i].Id + '">' + response.d[i].Codi + ' - ' + response.d[i].Descr + '</option>');
                                            }
                                        });

                                        //$.ajax({
                                        //    type: "POST",
                                        //    contentType: "application/json; charset=utf-8",
                                        //    url: "/Asp/Modulos/Default.aspx/LupaTrabajadores",
                                        //    data: "{AltaOMod:-1}",
                                        //    dataType: "json",
                                        //    success: function (response) {
                                        //        if (response.d.length > 0) {
                                        //            var str = '[';
                                        //            for (var i = 0; i < response.d.length; i++) {
                                        //                str += '["' + response.d[i].Trab_id + '", "' + response.d[i].Codigo + '", "' + response.d[i].ApellidosyNombre + '"],';
                                        //            }
                                        //            str = str.substr(0, str.length - 1) + "]";
                                        //            var dato = $.parseJSON(str);
                                        //        }

                                        //        $('#tablaMTrabs').DataTable({
                                        //            "aaSorting": [[1, "asc"]],
                                        //            "columnDefs": [{ "type": "numeric-comma", targets: 1 }, { "width": "10%", "targets": 1 }],
                                        //            "language": currentLang,
                                        //            "bSortClasses": false,
                                        //            "bPaginate": false,
                                        //            "bLengthChange": false,
                                        //            "bFilter": true,
                                        //            "bSort": true,
                                        //            "bInfo": true,
                                        //            "bJQueryUI": true,
                                        //            "bDeferRender": true,
                                        //            "bAutoWidth": true,
                                        //            destroy: true,
                                        //            scrollY: "400px",
                                        //            "iDisplayLength": 20,
                                        //            data: dato
                                        //        });

                                        //        $('#tablaMTrabs tbody').on('click', 'tr', function () {
                                        //            var id = $(this).children('td:nth-child(1)').html().trim();
                                        //            var index = $.inArray(id, selected);

                                        //            if (index === -1) {
                                        //                selected.push(id);
                                        //            } else {
                                        //                selected.splice(index, 1);
                                        //            }

                                        //            $(this).toggleClass('selected');
                                        //        });
                                        //    }
                                        //});
                                    },
                                    error: function (a) {
                                        console.log("Se ha producido un error durante la busqueda de fechas. Inténtelo de nuevo más tarde.");
                                    }
                                });
                            }
                        });
                    }
                });
            }

            function rellenarTextbox() {
                $("#" + inputId).removeClass('errorBefore');
                $("#" + inputId).val($(this).children('td:nth-child(1)').html().trim());
                $('#' + inputId).addClass('correcto');
                setTimeout(function () {
                    $('#' + inputId).removeClass('correcto');
                }, 500);
                $('#divModal').dialog("close");
            }

            function modal() {
                inputId = $(this).prev('input[type=text]').attr('id');

                var table = $('#tablaModal').DataTable();

                var titulo = "";
                var sigue = true;
                var destino

                if ($('[id$=tipoSeccion] option:selected').val() == 1) {
                    destino = "ListaSecciones";
                } else {
                    //destino = "ListaSeccionesAlternativas";
                    destino = "ListaSecciones";
                }

                if (sigue) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "ListadoHcoGenerado.aspx/" + destino,
                        data: "{}",
                        dataType: "json",
                        success: function (response) {

                            if (response.d.length > 0) {
                                var str = '[';
                                for (var i = 0; i < response.d.length; i++) {
                                    str += '["' + response.d[i].Codigo + '", "' + response.d[i].Nombre + '"],';
                                }
                                str = str.substr(0, str.length - 1) + "]";
                                var dato = $.parseJSON(str);
                            }

                            table.clear().draw();
                            $('#tablaMaestra').DataTable({
                                "aaSorting": [[0, "asc"]],
                                "language": currentLang,
                                "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "20%", "targets": 0 }],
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
                                scrollY: "200px",
                                "iDisplayLength": 20,
                                data: dato
                            });
                        },
                        error: function (result) {
                            console.log("Se ha producido un error durante el listado. Inténtelo de nuevo más tarde.");
                        }
                    });
                }

                $('#divModal').dialog({
                    modal: true,
                    resizable: false,
                    width: 350,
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
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModal").dialog("close"); }); }
                });
            }

            function Get_Fechas() {
                if ($('.toggleMeses   div.active').html() == '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Naturales") %>') { tipoMes = "N" } else { tipoMes = "C" }

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "ListadoHcoGenerado.aspx/Get_Fechas",
                    data: "{TipoMes:'" + tipoMes + "', Anio:'" + AnioDialogo + "', DesdeMes:'" + DesdeMesDialogo + "', HastaMes:'" + HastaMesDialogo + "'}",
                    dataType: "json",
                    success: function (response) {
                        var resultado = response.d.split("|");
                        $('[id$=TxBuscaDesde2]').val(resultado[0]);
                        $('[id$=TxBuscaHasta2]').val(resultado[1]);

                        $('[id$=TxBuscaDesde2], [id$=TxBuscaHasta2]').removeClass('errorBefore');
                    },
                    error: function (a) {
                        console.log("Se ha producido un error durante la busqueda de fechas. Inténtelo de nuevo más tarde.");
                    }
                });
            }

            $('[id$=GrDatos] tr:not(:last-child) td').not(":nth-child(1)").not(":nth-child(2)").css("cursor", "pointer");
            $('[id$=GrDatos] tr:not(:last-child) td').not(":nth-child(1)").not(":nth-child(2)").on('click', function () {
                var CodSeccion = $(this).closest('tr').children('td:nth-child(1)').children('a').html()
                var Columna = $(this).index() - 1;

                var MultiArray2 = [];
                var newData2 = [['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic', 'Total']];
                var nombresInci2 = [];

                $(this).toggleClass('selectGrDatos');
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "ListadoHcoGenerado.aspx/Graf",
                    data: "{Codigo:'" + CodSeccion + "', Columna:'" + Columna + "'}",
                    dataType: "json",
                    success: function (response) {
                        $(this).toggleClass('selectedConcepto');

                        if (response.d.length > 0) {
                            $('#divGraficos2').css("display", "block");
                            for (var i = 0; i < response.d.length; i++) {
                                nombresInci2[i] = response.d[i].NombreInci;
                                var Ene = Math.round(parseFloat(response.d[i].Valor01));
                                var Feb = Math.round(parseFloat(response.d[i].Valor02));
                                var Mar = Math.round(parseFloat(response.d[i].Valor03));
                                var Abr = Math.round(parseFloat(response.d[i].Valor04));
                                var May = Math.round(parseFloat(response.d[i].Valor05));
                                var Jun = Math.round(parseFloat(response.d[i].Valor06));
                                var Jul = Math.round(parseFloat(response.d[i].Valor07));
                                var Ago = Math.round(parseFloat(response.d[i].Valor08));
                                var Sep = Math.round(parseFloat(response.d[i].Valor09));
                                var Oct = Math.round(parseFloat(response.d[i].Valor10));
                                var Nov = Math.round(parseFloat(response.d[i].Valor11));
                                var Dic = Math.round(parseFloat(response.d[i].Valor12));
                                var Tot = Math.round(parseFloat(response.d[i].ValorTotal));

                                if (isNaN(Ene)) { Ene = 0 }
                                if (isNaN(Feb)) { Feb = 0 }
                                if (isNaN(Mar)) { Mar = 0 }
                                if (isNaN(Abr)) { Abr = 0 }
                                if (isNaN(May)) { May = 0 }
                                if (isNaN(Jun)) { Jun = 0 }
                                if (isNaN(Jul)) { Jul = 0 }
                                if (isNaN(Ago)) { Ago = 0 }
                                if (isNaN(Sep)) { Sep = 0 }
                                if (isNaN(Oct)) { Oct = 0 }
                                if (isNaN(Nov)) { Nov = 0 }
                                if (isNaN(Dic)) { Dic = 0 }
                                if (isNaN(Tot)) { Tot = 0 }

                                newData2[i + 1] = [Ene, Feb, Mar, Abr, May, Jun, Jul, Ago, Sep, Oct, Nov, Dic, Tot];
                            }

                            for (var i = 0; i < 13; i++) {
                                MultiArray2[i] = [];
                                for (var j = 0; j < newData2.length; j++) {
                                    MultiArray2[i].push(newData2[j][i]);
                                }
                            }

                            //////////// Grafico por meses
                            var data = new google.visualization.DataTable();

                            data.addColumn('string', 'meses');
                            for (var i = 0; i < newData2.length - 1; i++) {
                                data.addColumn('number', nombresInci2[i]);
                            }
                            for (var i = 0; i < 12; i++) {
                                var rows = new Array();
                                for (var j = 0; j < newData2.length; j++) {
                                    rows.push(MultiArray2[i][j]);
                                }
                                data.addRow(rows);
                            }

                            var options = { titulo: 'asd' };
                            var chart = new google.visualization.AreaChart(document.getElementById('chart_div2'));

                            chart.draw(data, options);


                            //////////// Grafico por total anual
                            var data2 = new google.visualization.DataTable();

                            data2.addColumn('string', '');
                            var rows = new Array();
                            rows.push($('#amount').val());
                            for (var i = 0; i < newData2.length - 1; i++) {
                                data2.addColumn('number', nombresInci2[i]);
                                rows.push(newData2[i + 1][12]);
                            }
                            data2.addRow(rows);

                            var options2 = {
                                chart: {
                                    title: 'Total anual',
                                }
                            };

                            var chart2 = new google.charts.Bar(document.getElementById('columnchart_material2'));
                            chart2.draw(data2, options2);

                        } else {
                            $('#divGraficos2').fadeOut();
                        }
                    },
                    error: function (result) {
                        console.log("Se ha producido un error durante la comprobación del código. Inténtelo de nuevo más tarde.");
                    }
                });
            });

            $('[id$=GrMesesSecc] tbody').on('click', 'tr:not(:first-child)', drawChart);

            $('[id$=IBtOpciones]').click(filtros);

            var abrir;
            if ($('[id$=PrimeraCarga]').text() == "999") {
                abrir = true;
            } else {
                abrir = false;
            }

            var _desdecor = $('[id$=CodigoTrabaj]').text();
            if (_desdecor != "") {
                $('#inputTrabCod').val(_desdecor);
                $("#amountMeses").val("1 - 12");
                $(".sliderMeses").slider('values', 0, 1);
                $(".sliderMeses").slider('values', 1, 12);
                DesdeMesDialogo = 1;
                HastaMesDialogo = 12;
            }

            $('#divDialogo').dialog({
                modal: true,
                autoOpen: abrir,
                resizable: false,
                height: 'auto',
                width: 'auto',
                title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Informes Personalizados") %>',
                show: {
                    effect: "Slide",
                    duration: 1000
                },
                hide: {
                    effect: "Slide",
                    duration: 1000
                },
                buttons: [{
                    text: $('[id$=LbTrabajadores]').text(),
                    id: 'btnTrabajadores',
                    click: function () {
                        busquedaAvanzada();
                    }
                }, {
                    text: $('[id$=LbBuscar]').text(),
                    id: 'btnBuscar',
                    click: function () {
                        var seguir = true;

                        $('#divDialogo .valFecha').each(function () {
                            if ($(this).val().length == 0) {
                                $(this).addClass('errorBefore');
                                seguir = false;
                            }
                        });

                        $('#divDialogo .errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            buscar();
                        }
                    }
                }, {
                    text: $('[id$=LbCancelar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) {
                    $(this).parent().appendTo("form");
                    $('.ui-widget-overlay').bind('click', function () {
                        $("#divDialogo").dialog("close");
                    });
                }
            });

            $('#divDialogo').keyup(function (e) {
                if (e.keyCode == 13) {
                    $('#btnBuscar').click();
                }
            });



            $('#imgExport').click(function () {
                //$.ajax({
                //    type: "POST", contentType: "application/json; charset=utf-8",
                //    url: "ListadoHcoGenerado.aspx/ComprobarY", data: "{}",
                //    dataType: "json", success: function (response) {
                //        if (response.d > 0) {
                //            $('[id$=FormatoM] option:eq(0)').hide();
                //            $('[id$=FormatoM] option:eq(1)').prop('selected', 'selected');
                //        } else {
                //            $('[id$=FormatoM] option:eq(0)').show();
                //            $('[id$=FormatoM] option:eq(0)').prop('selected', 'selected');
                //        }

                $('#divExport').dialog({
                    modal: true,
                    resizable: false,
                    width: 370,
                    title: 'PDF, EXCEL',
                    show: {
                        effect: "Slide",
                        duration: 1000
                    },
                    hide: {
                        effect: "Slide",
                        duration: 1000
                    },
                    buttons: [{
                        text: $('[id$=LbAvanzada]').text(),
                        click: function () {
                            $('#divExportAvanzado').slideToggle(400);
                        }
                    }, {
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
                //    }
                //});

            });

            $('#imgSave').click(function () {
                $('[id$=selectTipoVolcado]').change();

                $('#divSave').dialog({
                    modal: true,
                    resizable: false,
                    width: 500,
                    title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Volcar acumulado, nomina, texto") %>',
                    show: {
                        effect: "Slide",
                        duration: 1000
                    },
                    hide: {
                        effect: "Slide",
                        duration: 1000
                    },
                    open: function (event, ui) {
                        $(this).parent().appendTo("form");
                        $('.ui-widget-overlay').bind('click', function () {
                            $("#divSave").dialog("close");
                        });
                    }
                });
            });

            $('[id$=selectTipoVolcado]').change(function () {
                var _dato = $(this).val();
                $('#divSave > div').hide();
                if (_dato == "1") {
                    $('#divTipo1').show();
                } else if (_dato == "2") {
                    $('.esconderP').show();
                    $('#divTipo2').show();
                } else if (_dato == "3") {
                    $('.esconderP').hide();
                    $('#divTipo2').show();
                }
            });

            var selected = [];

            function busquedaAvanzada() {
                $('#divTrabaVanzado').dialog({
                    autoOpen: false,
                    closeOnEscape: false,
                    resizable: false,
                    modal: true,
                    height: 'auto',
                    width: '400px',
                    show: {
                        effect: "Slide",
                        duration: 1000
                    },
                    hide: {
                        effect: "Slide",
                        duration: 1000
                    },
                    buttons: [{
                        text: $('[id$=LbConfirmar]').text(),
                        click: function () {
                            $('#divTrabaVanzado').dialog("close");
                        }
                    }]
                });
                $('#divTrabaVanzado').dialog('open');

                $('#tablaMTrabs').DataTable().columns.adjust().draw();
            }

            function filtros() {
                $('#divDialogo').dialog("open");
            }

            function buscar() {
                var tipoMes, tipoCale, HistoricoOActual, i_errores, soloActi, soloBaja, usarFecha, tipoplantilla;

                if ($('.toggleSeccion div.active').html() == "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actuales") %>") { HistoricoOActual = "A" } else { HistoricoOActual = "H" }
                if ($('.toggleMeses   div.active').html() == "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Naturales") %>") { tipoMes = "N" } else { tipoMes = "C" }
                if ($('.toggleCale    div.active').html() == "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actuales") %>") { tipoCale = "A" } else { tipoCale = "H" }
                if ($('#toggleErrores div.active').html() == "ON") { i_errores = "S"; } else { i_errores = "N"; }

                if ($('#toggleAct div.active').html() == "ON") { soloActi = true } else { soloActi = false }
                if ($('#toggleBaj div.active').html() == "ON") { soloBaja = true } else { soloBaja = false }
                if ($('#toggleFec div.active').html() == "ON") { usarFecha = true } else { usarFecha = false }
                if ($('#togglePla div.active').html() == "ON") { tipoplantilla = true } else { tipoplantilla = false }

                console.log("Sdsd", $('#selecEmpresas').val());

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "ListadoHcoGenerado.aspx/DefinirVariables",
                    data: "{ " +
                        "EmpresaId           :'" + $('#selecEmpresas').val() + "' " +
                        "}",
                    dataType: "json",
                    success: function (response) {
                        $('[id$=BuscaFiltros]').click();
                    },
                    error: function (a) {
                        console.log("Se ha producido un error durante la busqueda de fechas. Inténtelo de nuevo más tarde.");
                    }
                });
            }
        });

        google.load("visualization", "1", { packages: ["corechart"] });
        google.load("visualization", "1", { packages: ["bar"] });

        function drawChart() {
            $(this).toggleClass('selectedConcepto');
            var titulo = $('td', this).eq(0).text();
            var newData = [['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic', 'Total']];
            var nombresInci = [];

            $('.selectedConcepto').each(function (index, value) {
                nombresInci[index] = $('td', this).eq(0).text();
                var Ene = Math.round(parseFloat($('td', this).eq(1).text().replace('.', '')));
                var Feb = Math.round(parseFloat($('td', this).eq(2).text().replace('.', '')));
                var Mar = Math.round(parseFloat($('td', this).eq(3).text().replace('.', '')));
                var Abr = Math.round(parseFloat($('td', this).eq(4).text().replace('.', '')));
                var May = Math.round(parseFloat($('td', this).eq(5).text().replace('.', '')));
                var Jun = Math.round(parseFloat($('td', this).eq(6).text().replace('.', '')));
                var Jul = Math.round(parseFloat($('td', this).eq(7).text().replace('.', '')));
                var Ago = Math.round(parseFloat($('td', this).eq(8).text().replace('.', '')));
                var Sep = Math.round(parseFloat($('td', this).eq(9).text().replace('.', '')));
                var Oct = Math.round(parseFloat($('td', this).eq(10).text().replace('.', '')));
                var Nov = Math.round(parseFloat($('td', this).eq(11).text().replace('.', '')));
                var Dic = Math.round(parseFloat($('td', this).eq(12).text().replace('.', '')));
                var Tot = Math.round(parseFloat($('td', this).eq(13).text().replace('.', '')));

                if (isNaN(Ene)) { Ene = 0 }
                if (isNaN(Feb)) { Feb = 0 }
                if (isNaN(Mar)) { Mar = 0 }
                if (isNaN(Abr)) { Abr = 0 }
                if (isNaN(May)) { May = 0 }
                if (isNaN(Jun)) { Jun = 0 }
                if (isNaN(Jul)) { Jul = 0 }
                if (isNaN(Ago)) { Ago = 0 }
                if (isNaN(Sep)) { Sep = 0 }
                if (isNaN(Oct)) { Oct = 0 }
                if (isNaN(Nov)) { Nov = 0 }
                if (isNaN(Dic)) { Dic = 0 }
                if (isNaN(Tot)) { Tot = 0 }

                newData[index + 1] = [Ene, Feb, Mar, Abr, May, Jun, Jul, Ago, Sep, Oct, Nov, Dic, Tot];
            });

            if (newData.length > 1) {
                $('#divGraficos').fadeIn();
                var MultiArray = [];

                for (var i = 0; i < 13; i++) {
                    MultiArray[i] = [];
                    for (var j = 0; j < newData.length; j++) {
                        MultiArray[i].push(newData[j][i]);
                    }
                }

                //////////// Grafico por meses
                var data = new google.visualization.DataTable();

                data.addColumn('string', 'meses');
                for (var i = 0; i < newData.length - 1; i++) {
                    data.addColumn('number', nombresInci[i]);
                }
                for (var i = 0; i < 12; i++) {
                    var rows = new Array();
                    for (var j = 0; j < newData.length; j++) {
                        rows.push(MultiArray[i][j])
                    }
                    data.addRow(rows);
                }

                var options = { titulo: 'asd' };
                var chart = new google.visualization.AreaChart(document.getElementById('chart_div'));

                chart.draw(data, options);

            } else {
                $('#divGraficos').fadeOut();
            }
        }


        function MensajeEspera() {
            $().toastmessage('showToast', {
                text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Preparando descarga")%>',
                stayTime: 4000,
                sticky: false,
                position: 'middle-center',
                type: 'warning'
            });
        }

        function lupa() {
            $('#imgLupa').unbind("click");
            $('#inputTrabId').val("");
            $('#inputTrabCod').val("");
            $('#inputTrabNom').val("");
            if ($('#selecEmpresas option:selected').val() != "-1") {
                $('#inputTrabCod').prop('disabled', false);
                $('#btnTrabajadores').prop('disabled', false);
                $('#btnTrabajadores').removeClass('btnDisabled');
                $('#imgLupa').removeClass('lupaDisabled');
                $('#imgLupa').click(lupaTrabaConEmpresa);
                $('#inputTrabCod').keyup(comprobarCodigo);
                $('#inputTrabCod').keyup(function () {
                    if (!$(this).val()) { $(this).removeClass('errorBefore'); }
                });
                lupaTrabajadores();
            } else {
                $('#inputTrabCod').prop('disabled', true);
                $('#btnTrabajadores').prop('disabled', true);
                $('#btnTrabajadores').addClass('btnDisabled');
                $('#imgLupa').addClass('lupaDisabled');
            }
        }

        function lupaTrabaConEmpresa() {
            var $this = $(this);//lupa

            var inputNom = $this.prev('input[type=text]');//Input Nombre
            var nomId = inputNom.attr('id');//Id Nombre
            var inputCod = inputNom.prev('input[type=text]');//Input Codigo
            var codId = inputCod.attr('id');//Id Codigo

            var inputId = inputCod.prev('input[type=text]');//Input ID
            var idId = inputId.attr('id');//Id ID

            var table = $('#tablaModal').DataTable();

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "ListadoHcoGenerado.aspx/LupaTrabajadores",
                data: "{Empresa:'" + $('#selecEmpresas option:selected').val() + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Trab_id + '", "' + response.d[i].Codigo + '", "' + response.d[i].ApellidosyNombre + '", "' + response.d[i].Trat + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();

                    $('#tablaModal').DataTable({
                        "aaSorting": [[3, "asc"]],
                        "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                            //SI EL TRABAJADOR ESTA DADO DE BAJA
                            if (aData[3] == "2") {
                                $('td', nRow).css('background-color', '#ffd8ce');
                            }
                        },
                        "columnDefs": [{ "type": "numeric-comma", targets: 1 }, { "width": "10%", "targets": 1 }],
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

                    $('#divModalLupa').dialog('open');

                    $('#tablaModal').DataTable().columns.adjust().draw();
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. " +
                        "Inténtelo de nuevo más tarde.");
                }
            });

            $('#divModalLupa').dialog({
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
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalLupa").dialog('close'); }); }

            });


            $('#tablaModal tbody').on('click', 'tr', function () {

                $('#' + idId).val($(this).children('td:nth-child(1)').html());
                $('#' + codId).val($(this).children('td:nth-child(2)').html());
                $('#' + nomId).val($(this).children('td:nth-child(3)').html());

                $('input').removeClass('errorBefore');
                $('#divModalLupa ').dialog('close');

                $('#' + codId).addClass('correcto');
                $('#' + nomId).addClass('correcto');
                setTimeout(function () {
                    $('#' + codId).removeClass('correcto');
                    $('#' + nomId).removeClass('correcto');
                }, 500);
            });
        }

        function lupaTrabajadores() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "ListadoHcoGenerado.aspx/LupaTrabajadores",
                data: "{Empresa: '" + $('#selecEmpresas option:selected').val() + "'}",
                dataType: "json",
                success: function (response) {
                    //$('#divDialogo').dialog('open');
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Trab_id + '", "' + response.d[i].Codigo + '", "' + response.d[i].ApellidosyNombre + '", "' + response.d[i].Trat + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    $('#tablaMTrabs').DataTable({
                        "aaSorting": [[3, "asc"]],
                        "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                            //SI EL TRABAJADOR ESTA DADO DE BAJA
                            if (aData[3] == "2") {
                                $('td', nRow).css('background-color', '#ffd8ce');
                            }
                        },
                        "columnDefs": [{ "type": "numeric-comma", targets: 1 }, { "width": "10%", "targets": 1 }],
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

                    $('#tablaMTrabs tbody').on('click', 'tr', function () {
                        var id = $(this).children('td:nth-child(1)').html().trim();
                        var index = $.inArray(id, selectedTrab);

                        if (index === -1) {
                            selectedTrab.push(id);
                        } else {
                            selectedTrab.splice(index, 1);
                        }

                        $(this).toggleClass('selected');
                    });
                }
            });
        }

        function comprobarCodigo() {

            var dato = $(this).val();
            var empresa = $('#selecEmpresas').multipleSelect('getSelects');
            delay(function () {

                if (!isNaN(dato) && dato != "" && empresa != -1) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "ListadoHcoGenerado.aspx/ComprobarCodigo",
                        data: "{Codigo:'" + dato + "', Empresa: " + empresa + "}",
                        dataType: "json",
                        success: function (response) {
                            if (response.d[0].Id == -999) {
                                $('#inputTrabId').val('');
                                $('#inputTrabCod').addClass('errorBefore');
                                $('#inputTrabNom').val($('[id$=LbCodNoValido]').text());
                            } else {
                                $('#inputTrabCod').removeClass('errorBefore');
                                $('#inputTrabId').val(response.d[0].Id);
                                $('#inputTrabNom').val(response.d[0].Nombre);

                                $('#inputTrabCod, #inputTrabNom').addClass('correcto');
                                setTimeout(function () {
                                    $('#inputTrabCod, #inputTrabNom').removeClass('correcto');
                                }, 500);
                            }
                        },
                        error: function (a) {
                            console.log("Se ha producido un error durante la comprobación del trabajador. Inténtelo de nuevo más tarde.");
                        }
                    });
                } else if (dato == "") {
                    $('#inputTrabNom').val('');
                    $('#inputTrabId').val('');
                    $('#inputTrabCod').removeClass('errorBefore');
                } else {
                    $('#inputTrabNom').val('');
                    $('#inputTrabCod').addClass('errorBefore');
                }
                var ModalInputTraba = "";
            }, 500);
        }

    </script>
    <center>
        <asp:Panel ID="Panel2" runat="server" CssClass="div_detail" Style="padding: 20px;">
            <table id="divFiltros">
                <tr>
                    <td rowspan="2" style="vertical-align: middle;">
                        <asp:Image ID="IBtOpciones" runat="server" ImageUrl="~/images/search.png" AlternateText="Boton" /></td>
                    <td>
                        <asp:Label ID="Label7" runat="server" CssClass="TxSubtitulo" Text="Informe"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label8" runat="server" CssClass="TxSubtitulo" Text="Empresas"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label9" runat="server" CssClass="TxSubtitulo" Text="Grupo 1"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label15" runat="server" CssClass="TxSubtitulo" Text="Grupo 2"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label22" runat="server" CssClass="TxSubtitulo" Text="Grupo 3"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="Label122" runat="server" CssClass="TxSubtitulo" Text="Grupo 4"></asp:Label>
                    </td>
                    <td rowspan="2" style="vertical-align: middle;">
                        <img src="/images/descargar.png" id="imgExport" style="display: none;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:DropDownList ID="DrpListados" runat="server" OnSelectedIndexChanged="DrpListados_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </br>
                        <asp:Label ID="Label10" runat="server" CssClass="TxSubtitulo" Text="Año" Visible="false"></asp:Label>
                        </br>
                        <asp:DropDownList ID="DrpAnosArriba" runat="server" OnSelectedIndexChanged="DrpAnosArriba_SelectedIndexChanged" AutoPostBack="true" Visible="false"></asp:DropDownList>
                        <asp:Label ID="Label2" runat="server" Visible="false" CssClass="TxSubtitulo" Text="Vista por Grupos"></asp:Label>
                        <asp:CheckBox ID="ChkVistaSeccion" runat="server" Checked="true" Visible="false" />
                    </td>

                    <td>
                        <asp:DropDownList ID="DrpEmpresas" runat="server" OnSelectedIndexChanged="DrpEmpresas_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </br>
                        <asp:Label ID="Label12" runat="server" CssClass="TxSubtitulo" Text="Vista Grupos"></asp:Label>
                        </br>
                        <asp:DropDownList ID="DrpVistaGrupos" runat="server" OnSelectedIndexChanged="DrpVistaGrupos_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpGrup1" runat="server" OnSelectedIndexChanged="DrpGrup1_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>

                        </br>
                        <asp:Label ID="Label3" runat="server" CssClass="TxSubtitulo" Text="Trabajadores"></asp:Label>
                        </br>
                        <asp:DropDownList ID="DrpTrabajadoresArriba" runat="server" OnSelectedIndexChanged="DrpTrabajadoresArriba_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpGrup2" runat="server" OnSelectedIndexChanged="DrpGrup2_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpGrup3" runat="server" OnSelectedIndexChanged="DrpGrup3_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>

                        <asp:Label ID="Label20" runat="server" CssClass="TxSubtitulo" Text="Turnos" Visible="false"></asp:Label>
                        <asp:DropDownList ID="DrpTurnos" runat="server" Visible="false"></asp:DropDownList>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpGrup4" runat="server" OnSelectedIndexChanged="DrpGrup4_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        <div style="display: none">
                            <asp:Label ID="LbError" CssClass="field_error_ttotalext" runat="server" Text="ValorInicial" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </div>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="PnlMasOpciones" runat="server" Width="75%" CssClass="div_detail" Visible="false">
            <table id="Table2" runat="server">
                <tr>
                    <td>
                        <asp:Label ID="Label14" runat="server" CssClass="TxSubtitulo" Text="Año"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpAnos" runat="server" Width="80px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="TxSubtitulo" Text="Grupos"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpOrigenSeccion" runat="server" Width="80px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label4" runat="server" CssClass="TxSubtitulo" Text="Meses"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpTiposMes" runat="server" Width="80px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label11" runat="server" CssClass="TxSubtitulo" Text="D/H Mes"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpDesdeMes" runat="server" Width="50px"></asp:DropDownList>
                        <asp:DropDownList ID="DrpHastaMes" runat="server" Width="50px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" CssClass="TxSubtitulo" Text="Usar estas fechas"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="TxBuscaDesde" runat="server" Width="72px" />
                        <asp:TextBox ID="TxBuscaHasta" runat="server" Width="72px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label50" runat="server" CssClass="TxSubtitulo" Text="Sólo activos" />
                    </td>
                    <td>
                        <asp:CheckBox ID="ChkSoloAlta" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label51" runat="server" CssClass="TxSubtitulo" Text="Sólo bajas" />
                    </td>
                    <td>
                        <asp:CheckBox ID="ChkSoloBajas" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label16" runat="server" CssClass="TxSubtitulo" Text="Plantilla entera" />
                    </td>
                    <td>
                        <asp:CheckBox ID="ChkPlantilla" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="Label52" runat="server" CssClass="TxSubtitulo" Text="Aplicar 'Fecha Validez en Listados'" />
                    </td>
                    <td>
                        <asp:CheckBox ID="ChkControlFechas" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label6" runat="server" Text="Formato" Width="80px"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpFormato" runat="server" Width="180px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label13" runat="server" Text="Listado" Width="80px"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="DrpListado" runat="server" Width="180px" />
                    </td>
                </tr>
                <tr>
                    <td runat="server" colspan="2">
                        <asp:Button ID="BtAplicarFiltros" CssClass="bt_confirmacion" runat="server" Text="Aceptar" OnClick="BtAplicarFiltros_Click" />
                        <asp:Button ID="BtCancelarFiltros" CssClass="bt_confirmacion" runat="server" Text="Cancelar" OnClick="BtCancelarFiltros_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <div id="divContenedor">
            <div id="panelIzq">
                <p style="font-weight: 600" id="p_DesdeHastaFecha"><%=Pant_desdefecha %> - <%=Pant_hastafecha %></p>
                <asp:Panel ID="PnlRdoGrid" runat="server" CssClass="divGrDatos">
                    <asp:GridView ID="GrDatos" runat="server" AutoGenerateColumns="False"
                        HeaderStyle-BackColor="#5c9ccc" HeaderStyle-ForeColor="#ffffff"
                        OnRowDataBound="GrDatos_RowDataBound" OnRowCommand="GrDatos_RowCommand" DataKeyNames="codigotrab"
                        AlternatingRowStyle-BackColor="WhiteSmoke" Style="width: 95%;">
                        <Columns>
                            <asp:ButtonField DataTextField="codigotrab" HeaderText="Código" CommandName="AccesoMeses" ControlStyle-CssClass="grid_list_detail_lnk" />
                            <asp:ButtonField DataTextField="nombretrab" HeaderText="Nombre" Text="Totales" CommandName="AccesoMeses" ControlStyle-CssClass="grid_list_detail_lnk" />
                            <asp:BoundField DataField="Valor01" HeaderText="valor01" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor02" HeaderText="valor02" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor03" HeaderText="valor03" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor04" HeaderText="valor04" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor05" HeaderText="valor05" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor06" HeaderText="valor06" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor07" HeaderText="valor07" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor08" HeaderText="valor08" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor09" HeaderText="valor09" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor10" HeaderText="valor10" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor11" HeaderText="valor11" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor12" HeaderText="valor12" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor13" HeaderText="valor13" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor14" HeaderText="valor14" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor15" HeaderText="valor15" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor16" HeaderText="valor16" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor17" HeaderText="valor17" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor18" HeaderText="valor18" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor19" HeaderText="valor19" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor20" HeaderText="valor20" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor21" HeaderText="valor21" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor22" HeaderText="valor22" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor23" HeaderText="valor23" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor24" HeaderText="valor24" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor25" HeaderText="valor25" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor26" HeaderText="valor26" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor27" HeaderText="valor27" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor28" HeaderText="valor28" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor29" HeaderText="valor29" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="Valor30" HeaderText="valor30" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="panelDer">
                <asp:Panel ID="divGrMe" runat="server" CssClass="divGrMesesTrab">
                    <asp:GridView ID="GrMesesSecc" runat="server" AutoGenerateColumns="False" CssClass="grid_list"
                        HeaderStyle-BackColor="#5c9ccc" HeaderStyle-ForeColor="#ffffff" RowStyle-CssClass="grid_list_row"
                        AlternatingRowStyle-CssClass="grid_list_alternate_row" EmptyDataRowStyle-CssClass="grid_list_empty_row"
                        OnRowDataBound="GrMesesSecc_RowDataBound"
                        DataKeyNames="formula" AlternatingRowStyle-BackColor="WhiteSmoke" Style="float: left;">
                        <Columns>
                            <asp:BoundField DataField="formula" HeaderText="Concepto" ControlStyle-CssClass="grid_list_detail_lnk" />
                            <asp:BoundField DataField="ValorEne" HeaderText="Ene" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorFeb" HeaderText="Feb" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorMar" HeaderText="Mar" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorAbr" HeaderText="Abr" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorMay" HeaderText="May" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorJun" HeaderText="Jun" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorJul" HeaderText="Jul" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorAgo" HeaderText="Ago" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorSep" HeaderText="Sep" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorOct" HeaderText="Oct" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorNov" HeaderText="Nov" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorDic" HeaderText="Dic" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="ValorTotal" HeaderText="Total" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" ControlStyle-CssClass="grid_list_detail2_lnk" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
                <div style="clear: right;"></div>
                <asp:Label ID="LbDetalleMeses" runat="server" Text="" Font-Bold="true" Visible="false"></asp:Label>
                <asp:DropDownList ID="DrpTrabajadoresSeccion" runat="server" Width="300px" OnSelectedIndexChanged="DrpTrabajadoresSeccion_SelectedIndexChanged" Visible="false" AutoPostBack="true" Style="margin-top: 2em"></asp:DropDownList>
                <br>
                <asp:Label ID="LbDetalleMesesTrab" runat="server" Text="" Font-Bold="true" Visible="false"></asp:Label>

                <asp:GridView ID="GrMesesTrab" runat="server" AutoGenerateColumns="False" CssClass="grid_list"
                    HeaderStyle-BackColor="#5c9ccc" HeaderStyle-ForeColor="#ffffff" RowStyle-CssClass="grid_list_row"
                    AlternatingRowStyle-CssClass="grid_list_alternate_row" EmptyDataRowStyle-CssClass="grid_list_empty_row"
                    OnRowDataBound="GrMesesTrab_RowDataBound"
                    DataKeyNames="formula" AlternatingRowStyle-BackColor="WhiteSmoke" Style="float: left; margin-top: 1em;">
                    <Columns>
                        <asp:BoundField DataField="formula" HeaderText="Concepto" ControlStyle-CssClass="grid_list_detail_lnk" />
                        <asp:BoundField DataField="ValorEne" HeaderText="Ene" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorFeb" HeaderText="Feb" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorMar" HeaderText="Mar" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorAbr" HeaderText="Abr" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorMay" HeaderText="May" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorJun" HeaderText="Jun" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorJul" HeaderText="Jul" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorAgo" HeaderText="Ago" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorSep" HeaderText="Sep" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorOct" HeaderText="Oct" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorNov" HeaderText="Nov" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorDic" HeaderText="Dic" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="ValorTotal" HeaderText="Total" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N2}" ControlStyle-CssClass="grid_list_detail2_lnk" />
                    </Columns>
                </asp:GridView>

                <div class="clear"></div>

                <div id="divGraficos" style="display: none;">
                    <div id="chart_div" style="width: 1000px; height: 400px; float: left; margin-left: -5em;"></div>
                </div>
            </div>

            <div class="clear"></div>

            <div id="divGraficos2" style="display: none;">
                <div id="chart_div2" style="width: 880px; height: 400px; float: left; margin-left: -5em;"></div>

                <div id="columnchart_material2" style="width: 400px; height: 350px; float: left; margin-left: 2em;"></div>
            </div>
        </div>

        <%-- <asp:Panel ID="PnlGrafico" runat="server">
            <div>
                <asp:Table ID="Table3" runat="server">
                    <asp:TableRow VerticalAlign="Bottom" HorizontalAlign="Left">
                        <asp:TableCell> <asp:Label ID="LbTetxo" runat="server" Text="" Font-Bold="true" ></asp:Label> </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </div>
            <br />
            <div style="width: 70%">
                <center>
                    <asp:Table ID="Table1" runat="server">
                        <asp:TableRow>
                            <asp:TableCell> <asp:Label ID="Label18" runat="server" Text="Tipo de grafica"></asp:Label> </asp:TableCell>
                            <asp:TableCell> <asp:DropDownList ID="DrpTipoGrafica" runat="server" Width="100px" AutoPostBack="true" OnSelectedIndexChanged="DrpTipoGrafica_SelectedIndexChanged"> </asp:DropDownList> </asp:TableCell>
                            <asp:TableCell> <asp:Label ID="Label19" runat="server" Text="Dimensiones"></asp:Label> </asp:TableCell>
                            <asp:TableCell> <asp:DropDownList ID="DrpDimensiones" runat="server" Width="100px" AutoPostBack="true" OnSelectedIndexChanged="DrpDimensiones_SelectedIndexChanged"> </asp:DropDownList> </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </center>
            </div>
            </br>
            <!-- TITULO -->
            <asp:Panel ID="Panel3" runat="server" CssClass="">
                <table width="100%">
                    <tr>
                        <td width="50%">
                            <asp:Label ID="Label2a" runat="server" Text="Grafico Delegado 1" CssClass="TxTitulo"
                                Style="display: none; margin-left: 5px; border-bottom: 5px; margin: 0px;" />
                            <!-- Grafica -->
                            <center>
                                <div style="padding: 10px">
                                    <asp:Chart ID="ChtIncidencia1" runat="server" Width="700px"> <ChartAreas> <asp:ChartArea Name="ChartArea1"> </asp:ChartArea> </ChartAreas> </asp:Chart>
                                </div>
                            </center>
                        </td>
                        <td width="25%">
                            <asp:Label ID="Label21" runat="server" Text="Grafico Delegado 1" CssClass="TxTitulo"
                                Style="display: none; margin-left: 5px; border-bottom: 5px; margin: 0px;" />
                            <!-- Grafica -->
                            <center>
                                <div style="padding: 10px">
                                    <asp:Chart ID="ChtIncidenciaTotales" runat="server" Width="250px">
                                        <ChartAreas>
                                            <asp:ChartArea Name="ChartArea2">
                                            </asp:ChartArea>
                                        </ChartAreas>
                                    </asp:Chart>
                                </div>
                            </center>
                        </td>
                        <td width="25%">
                            <asp:Label ID="Label3" runat="server" Text="Grafico Delegado 2" CssClass="TxTitulo"
                                Style="display: none; margin-left: 5px; border-bottom: 5px; margin: 0px;" />
                            <!-- Grafica -->
                            <center>
                                <div style="padding: 10px">
                                    <asp:Chart ID="ChtAbsentismo" runat="server" Width="250px">
                                        <ChartAreas>
                                            <asp:ChartArea Name="ChartArea3">
                                            </asp:ChartArea>
                                        </ChartAreas>
                                    </asp:Chart>
                                </div>
                            </center>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </asp:Panel>--%>
        <asp:Label ID="LbSelected" runat="server" Text="" Style="display: none;"></asp:Label>
    </center>


    <div id="divExport" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Formato"></asp:Label>
            <asp:DropDownList runat="server" ID="Drp_FormatoM">
                <asp:ListItem Value="T"> Trabajador </asp:ListItem>
                <asp:ListItem Value="MT"> Mes - Trabajador  </asp:ListItem>
                <asp:ListItem Value="MG"> Mes - Grupo  </asp:ListItem>
            </asp:DropDownList>
        </p>
        <p>
            <asp:Label runat="server" Text="Juntar Grupos"></asp:Label>
            <asp:CheckBox runat="server" ID="Chk_AgruSecc" Checked="true" />
        </p>
        <p>
            <asp:Label runat="server" Text="Salto de página por Grupo"></asp:Label>
            <asp:CheckBox runat="server" ID="Chk_SaltSecc" />
        </p>
        <p>
            <asp:Label runat="server" Text="Sólo resúmen"></asp:Label>
            <asp:CheckBox runat="server" ID="Chk_SoloResu" />
        </p>

        <hr />

        <div id="divExportAvanzado" style="display: none;">
            <p>
                <asp:Label runat="server" Text="Tipo Grupo"> </asp:Label>
                <asp:DropDownList runat="server" ID="i_tipoSeccion">
                    <asp:ListItem Value="1">Grupo 1</asp:ListItem>
                    <asp:ListItem Value="2">Grupo 2</asp:ListItem>
                    <asp:ListItem Value="3">Grupo 3</asp:ListItem>
                    <asp:ListItem Value="4">Grupo 4</asp:ListItem>
                </asp:DropDownList>
            </p>

            <p>
                <asp:Label runat="server" Text="Desde-Hasta Grupo"> </asp:Label>
                <asp:TextBox runat="server" ID="i_seccion1" MaxLength="6" value="0"></asp:TextBox>
                <img src="/images/search.png" class="imgLupaModal" />

                <asp:TextBox runat="server" ID="i_seccion2" MaxLength="6" value="ZZZZZZ"></asp:TextBox>
                <img src="/images/search.png" class="imgLupaModal" />
            </p>

        </div>

        <p class="exportImages">
            <asp:ImageButton ID="BtDescargarPDF" runat="server" ImageUrl="~/images/core/acrobat.png" OnClick="Crystal_ListadoGeneradoPDF" OnClientClick="MensajeEspera();" />
            <asp:ImageButton ID="BtDescargarEXCEL" runat="server" ImageUrl="~/images/core/Excel.png" OnClick="Crystal_ListadoGeneradoEXCEL" OnClientClick="MensajeEspera();" />
            <img src="/images/save.png" id="imgSave" />
            <%--<asp:ImageButton ID="BtDescargarWORD" runat="server" ImageUrl="~/images/core/Winword.png" OnClick="Crystal_ListadoGeneradoWORD" />--%>
        </p>
    </div>

    <div id="divSave" style="display: none;">
        <p>
            <asp:DropDownList ID="selectTipoVolcado" runat="server" Style="width: 180px;">
                <asp:ListItem Value="3" Text="A texto"></asp:ListItem>
                <asp:ListItem Value="1" Text="A acumulados del trabajador"></asp:ListItem>
                <asp:ListItem Value="2" Text="A resultados de nómina"></asp:ListItem>
            </asp:DropDownList>
        </p>
        <div id="divTipo1">
            <p>
                <asp:Label runat="server" Text="Columna"></asp:Label>
                <asp:DropDownList runat="server" ID="tipo1Cols"></asp:DropDownList>
            </p>
            <p>
                <asp:Label runat="server" Text="Incidencia"></asp:Label>
                <asp:DropDownList runat="server" ID="tipo1Inci"></asp:DropDownList>
            </p>
        </div>
        <div id="divTipo2" style="display: none;">
            <div>
                <p class="esconderP">
                    <asp:Label runat="server" Text="Periodo"></asp:Label>
                    <asp:DropDownList runat="server" ID="tipo2IdPeriodos"></asp:DropDownList>
                </p>
                <p>
                    <asp:Label runat="server" Text="Columna"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoGe01" CssClass="nombreColumna"></asp:DropDownList>
                    <asp:Label runat="server" Text="Incidencia"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoInciGe01" CssClass="nombreInciSelec"></asp:DropDownList>
                </p>
                <p>
                    <asp:Label runat="server" Text="Columna"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoGe02" CssClass="nombreColumna"></asp:DropDownList>
                    <asp:Label runat="server" Text="Incidencia"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoInciGe02" CssClass="nombreInciSelec"></asp:DropDownList>
                </p>
                <p>
                    <asp:Label runat="server" Text="Columna"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoGe03" CssClass="nombreColumna"></asp:DropDownList>
                    <asp:Label runat="server" Text="Incidencia"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoInciGe03" CssClass="nombreInciSelec"></asp:DropDownList>
                </p>
                <p>
                    <asp:Label runat="server" Text="Columna"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoGe04" CssClass="nombreColumna"></asp:DropDownList>
                    <asp:Label runat="server" Text="Incidencia"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoInciGe04" CssClass="nombreInciSelec"></asp:DropDownList>
                </p>
                <p>
                    <asp:Label runat="server" Text="Columna"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoGe05" CssClass="nombreColumna"></asp:DropDownList>
                    <asp:Label runat="server" Text="Incidencia"></asp:Label>
                    <asp:DropDownList runat="server" ID="hcoInciGe05" CssClass="nombreInciSelec"></asp:DropDownList>
                </p>
            </div>
        </div>

        <asp:Button ID="BotonVolcarDatos" Style="float: right;" runat="server" OnClick="ProcesoVolcarDatos" Text="Empezar" />
    </div>

    <div id="divDialogo">
        <p style="margin: 0;">
            <asp:Label runat="server" CssClass="TxSubtitulo" Text="A&ntilde;o"></asp:Label>
            <input type='text' id='amount' readonly style='border: 0; color: #f6931f; font-weight: bold; margin: 0;'>
        </p>
        <div class='sliderAnos' style="width: 95%; margin: 0 auto;"></div>
        <br>
        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Grupos" Style="float: left;"></asp:Label>
        <div class="toggle-modern" style="float: left; margin-left: 1em; width: 80px;">
            <div class='toggleSeccion' style="width: 80px!important;"></div>
        </div>
        <br>
        <br>

        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Meses" Style="float: left;"></asp:Label>
        <div class="toggle-modern" style="float: left; margin-left: 1em; width: 80px;">
            <div class='toggleMeses' style="width: 80px!important;"></div>
        </div>
        <br>
        <br>

        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Calendarios" Style="float: left;"></asp:Label>
        <div class="toggle-modern" style="float: left; margin-left: 1em; width: 80px;">
            <div class="toggleCale" style="width: 80px!important;"></div>
        </div>

        <br />
        <br />

        <p style="margin: 0;">
            <asp:Label runat="server" CssClass="TxSubtitulo" Text="D/H Mes"></asp:Label>
            <input type='text' id='amountMeses' readonly style='border: 0; color: #f6931f; font-weight: bold; margin: 0;'>
        </p>
        <div class='sliderMeses' style="width: 95%; margin: 0 auto;"></div>
        <br>

        <p>
            <asp:Label runat="server" CssClass="TxSubtitulo" Text="Usar estas fechas"></asp:Label>
            <asp:TextBox ID="TxBuscaDesde2" runat="server" Width="80px" MaxLength="10" CssClass="valFecha" placeholder="dd/mm/aaaa" />
            <asp:TextBox ID="TxBuscaHasta2" runat="server" Width="80px" MaxLength="10" CssClass="valFecha" placeholder="dd/mm/aaaa" />
        </p>

        <p>
            <asp:Label runat="server" Text="Listado"></asp:Label>
            <select id="selectListado" class="selectListados"></select>
        </p>

        <p>
            <asp:Label runat="server" Text="Empresa"></asp:Label>
            <select id="selecEmpresas" runat="server" class="loadEmpresas" ClientIDMode="Static" multiple="true"></select>
        </p>

        <p>
            <asp:Label runat="server" CssClass="LbTrabajador"></asp:Label>
            <input id="inputTrabId" type="hidden" />
            <input type="text" id="inputTrabCod" class="inputTrabCod" />
            <input type="text" id="inputTrabNom" style="width: 180px;" disabled="disabled" />

            <img id="imgLupa" src="/images/search.png" style="width: 20px;" />
        </p>


        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Sólo activos" Style="float: left;" />
        <div id="toggleAct" class="toggle-modern" style="float: left; margin-left: 1em;">
            <div class="toggle"></div>
        </div>
        <br>
        <br>

        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Sólo bajas" Style="float: left;" />
        <div id="toggleBaj" class="toggle-modern" style="float: left; margin-left: 1em;">
            <div class="toggle"></div>
        </div>

        <br>
        <br>
        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Tipo Plantilla" Style="float: left;" />
        <div id="togglePla" class="toggle-modern" style="float: left; margin-left: 1em;">
            <div class="toggle"></div>
        </div>
        <br>
        <br>



        <asp:Label runat="server" CssClass="TxSubtitulo" Text="Aplicar 'Fecha Validez en Listados'" Style="float: left;" />
        <div id="toggleFec" class="toggle-modern" style="float: left; margin-left: 1em;">
            <div class="toggle"></div>
        </div>

        <asp:Button runat="server" ID="BuscaFiltros" OnClick="BuscarDespuesDeFiltro" Style="display: none;" />
    </div>


    <div id="divModal" class="modal" style="display: none;">
        <table id="tablaMaestra" class="display">
            <thead>
                <tr>
                    <th class="LbCodigo"></th>
                    <th class="LbNombre"></th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>


    <%--<div id="divModalLupaConEmpresa" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Empresa"></asp:Label>
            <select id="ModalConEmpresa" class="loadEmpresas"></select>
        </p>
        <table id="tablaModalConEmpresa" class="display">
            <thead>
                <tr>
                    <th style="display:none">Id</th>
                    <th class="LbCodigo"></th>
                    <th class="LbNombre"></th>
                    <th style="display:none" >Estatus</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>--%>

    <div id="divTrabaVanzado" style="display: none; clear: both;">
        <table id="tablaMTrabs" class="display ocultarCelda">
            <thead>
                <tr>
                    <th>Id</th>
                    <th class="LbCodigo"></th>
                    <th class="LbNombre"></th>
                    <th style="display: none">Estatus</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>

    <asp:Label ID="PrimeraCarga" runat="server" Text="999" Style="display: none;"></asp:Label>
    <asp:Label ID="CodigoTrabaj" runat="server" Text="" Style="display: none;"></asp:Label>
</asp:Content>
