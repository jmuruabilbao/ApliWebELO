<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master"
    CodeFile="MaestroPuestos.aspx.cs" CodeFileBaseClass="CoreAspBase" Inherits="Asp_MaestroPuestos"
    EnableEventValidation="false" %>

<%--EnableEventValidation="false" --%>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<%@ Register Assembly="System.Web.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
    Namespace="System.Web.UI.WebControls" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="Main">

    <script type="text/javascript">

        function iniciar() {
            <%
        _mn = (NominaWeb.ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
            %>

            // Ocultar campo Puestos. Solo mostrar si es IrizarEM
            $('.soloIE').hide();
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '137') {
                $('.soloIE').show();
            }

            iniciarEventos();
            if ($('[id$=PermisoAcceso]').text() == 'N') {
                $('#divContenedor').remove();
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No tienes permisos de acceso.") %>');
            } else {
                load_Data();
            }

            // Ocultar enlaces a Capacidades y Riesgos para las dos Irizar
            if ('<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '137' || '<%=_mn.login_datos.instalacion_datos.IdInstalacion %>' == '133') {
                $('.ocultoparaIrizares').hide();
            }
        }

        var ClaveActual = -1;

        function iniciarEventos() {
            $('#imgRefrescar').click(load_Data);
            $('[id$=ImgValidar]').click(validarDato);
            $('[id$=ImgBorrar]').click(borrarDato);
            $('[id$=ImgAnadir]').click(nuevoDato);
            $('#imgCancelar').click(mostrarGrid);
            $('#tablaMaestra').on('click', 'td', rellenarTextbox);
            $('#tablaDocumentos').on('click', 'td', descargarDocumento);
            $('#tablaDocumentosVaca').on('click', 'td', descargarDocumento);
            $('[id$=ImgBuscar]').click(load_lupa);
            $('.lupaTrabas').click(lupaTrabaConNombre);
            $('#inputTrabCod').keyup(comprobarCodigo);
            $('#inputTrabCod').keyup(validarCampo);
            $('#i_publico option:eq(0)').prop('selected', 'selected');

            $('#divDialogoLupa').keyup(function (e) {
                if (e.keyCode == 13) {
                    $('#btnBuscar').click();
                }
            });

            $('#enlaceTraba').click(listarTrabajadoresPuestos);
            $('#enlaceRies').click(listarRiesgosPuestos);
            $('#enlaceCapa').click(listarCapacidadesPuestos);
            $('#enlaceForm').click(listarFormacionesPuestos);
            $('#enlaceDocu').click({ Origen: "PUES" }, listarDocumentos);
            $('#enlaceDocuVaca').click(listarDocumentosVacaPuestos);
            $('#enlaceVaca').click(mostrarVacantes);


            if ('<%=_mn.login_datos.PerfilGestionId %>' == '<%=NominaWeb.ManagerNomina.TIPOUSUARIO_PERSONAL %>') {
                $('#enlaceDocu').after('<a onclick="abrir();" class="a_adjuntar third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Asociar")%></a>');
                /*$('#enlaceDocu').after('<a onclick="abrirNotifi();" class="a_adjuntar third after">Avisos</a>');*/
            }

            $("[id$=BtDescargarEXCEL]").click(function () {
                $('#divExport').dialog("close");
                $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Iniciando descarga")%>');
            });

            load_CodigosGrado();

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


            reestablecerCampos();
        }

        function abrirNotifi() {
            open('/Asp/Modulos/EnviarMensaje.aspx?Tipo=Pues&Id=' + ClaveActual, '', 'top=150,left=350,width=650,height=450');
        }

        function abrir() {
            open('/Asp/Modulos/SubidaDocAvisos.aspx?Tipo=Pues&Id=' + ClaveActual, '', 'top=150,left=350,width=650,height=450');
        }


        function nuevoDato() {
            $('.enlacesDirectos').hide();
            $('#in_codigo').prop("disabled", false);
            $(".toast-item").remove();

            ClaveActual = -1;
            ocultarGrid();
            $('#divIconos').show("fast");
            $('[id$=ImgAnadir]').hide();
            $('[id$=ImgBorrar]').hide();
            $('[id$=ImgValidar]').show();
            $("input").removeClass("errorBefore");
        }

        function validarDato() {
            $(".toast-item").remove();

            var codigo = $('#in_codigo').val();
            var nombre = $('#inputDetalle0').val();
            var numero = $('#inputDetalle3').val();
            var observaciones = $('#inputDetalle4').val();

            var actualizar = true;

            $(".toast-item").remove();

            if (codigo.length == 0) {
                $('#in_codigo').addClass('errorBefore');
                actualizar = false;
            }
            if (nombre.length == 0) {
                $('#inputDetalle0').addClass('errorBefore');
                actualizar = false;
            }
            if (numero.length == 0) {
                $('#inputDetalle3').addClass('errorBefore');
                actualizar = false;
            }

            $('#divDetalles input.errorBefore').each(function () {
                actualizar = false;
            });

            if (actualizar) {
                recorrerFormulario();
            }
        }

        function recorrerFormulario() {
            var codigo = $('#in_codigo').val();
            var nombre = $('#inputDetalle0').val();
            var correcto = true;

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ComprobarCodigoPuesto",
                data: "{" +
                    " Codigo         : '" + codigo + "', " +
                    " Identificador  : '" + ClaveActual + "' " +
                    "}",
                dataType: "json",
                success: function (response) {
                    if (response.d == 1) {
                        $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "El código ya existe")%>');
                        correcto = false;
                    } else {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroPuestos.aspx/ComprobarNombre",
                            data: "{" +
                                " Nombre         : '" + nombre + "', " +
                                " Identificador  : '" + ClaveActual + "', " +
                                " TipoPuesto     : '" + $('#i_publico').val() + "' " +
                                "}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d == 1) {
                                    $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "El nombre ya existe.")%>');
                                    correcto = false;
                                }

                                if (correcto) {
                                    formCorrecto();
                                }
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                            }
                        });
                    }
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                }
            });
        }

        function formCorrecto() {
            var grado_Id = $('[id$=DropDownFo1] option:selected').val();
            if (ClaveActual == -1) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroPuestos.aspx/CrearRegistro",
                    data: "{ " +
                        " Codigo         : '" + $('#in_codigo').val() + "', " +
                        " Nombre         : '" + $('#inputDetalle0').val() + "', " +
                        " Desde          : '" + $('#inputDetalle1').val() + "', " +
                        " Hasta          : '" + $('#inputDetalle2').val() + "', " +
                        " Numero         : '" + $('#inputDetalle3').val() + "', " +
                        " Observaciones  : '" + $('#inputDetalle4').val() + "', " +
                        " TipoPuesto     : '" + $('#i_publico').val() + "', " +
                        " Grado_Id       : '-1' " +
                        "}",
                    dataType: "json",
                    success: load_Data,
                    error: function (result) {
                        console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                    }
                });
            } else {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "MaestroPuestos.aspx/UpdateRegistro",
                    data: "{" +
                        " Codigo        : '" + $('#in_codigo').val() + "', " +
                        " Nombre        : '" + $('#inputDetalle0').val() + "', " +
                        " Identificador : '" + ClaveActual + "', " +
                        " Desde         : '" + $('#inputDetalle1').val() + "', " +
                        " Hasta         : '" + $('#inputDetalle2').val() + "', " +
                        " Numero        : '" + $('#inputDetalle3').val() + "', " +
                        " Observaciones : '" + $('#inputDetalle4').val() + "', " +
                        " TipoPuesto    : '" + $('#i_publico').val() + "', " +
                        " Grado_Id      : '-1' " +
                        "}",
                    dataType: "json",
                    success: load_Data,
                    error: function (result) {
                        console.log("Se ha producido un error durante la actualización. Inténtelo de nuevo más tarde.");
                    }
                });
            }
        }

        function borrarDato() {
            $(".toast-item").remove();
            $('#divDialogo').html($('[id$=LbEliminar]').text() + " <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "puesto") %> " + $('.selected').children('td:nth-child(2)').html() + "?");
            $("#divDialogo").dialog({
                resizable: false,
                modal: true,
                buttons: [{
                    text: $('[id$=LbSi]').text(),
                    click: function () {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "MaestroPuestos.aspx/BorreRegistro",
                            data: "{" +
                                " Identificador : '" + ClaveActual + "' " +
                                "}",
                            dataType: "json",
                            success: function (response) {
                                if (response.d == "") {
                                    var tabla = $('#tablaMaestra').DataTable();
                                    tabla.row('.selected').remove().draw();
                                    mostrarGrid();
                                } else {
                                    $().toastmessage('showErrorToast', response.d);
                                }
                            },
                            error: function (result) {
                                console.log("Se ha producido un error durante el borre. " +
                                    "Inténtelo de nuevo más tarde.");
                            }
                        });
                        $(this).dialog("close");
                    }
                }, {
                    text: $('[id$=LbNo]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogo").dialog('close'); }); }
            });
        }


        function load_Data() {
            mostrarGrid();
            var table = $('#tablaMaestra').DataTable();
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/Get_Data",
                data: "{}",
                dataType: 'JSON',
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '", "' + response.d[i].Codigo + '", "' + response.d[i].Nombre + '", "' + response.d[i].CuantosTrab + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    $('#tablaMaestra').DataTable({
                        "sDom": '<"H"Tfr>t<"F"ip>',
                        "tableTools": {
                            "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                            "aButtons": [
                                {
                                    "sExtends": "copy",
                                    "mColumns": [1, 2],
                                    "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-copy'); }
                                },
                                {
                                    "sExtends": "csv",
                                    "mColumns": [1, 2],
                                    "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                },
                                {
                                    "sExtends": "xls",
                                    "mColumns": [1, 2],
                                    "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                },
                                {
                                    "sExtends": "pdf",
                                    "mColumns": [1, 2],
                                    "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                },
                                {
                                    "sExtends": "print",
                                    "mColumns": [1, 2],
                                    "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-print'); }
                                }
                            ]
                        },
                        "aaSorting": [1, 'asc'],
                        "language": currentLang,
                        "columnDefs": [{ "type": "numeric-comma", targets: [1, 3] }, { "width": "10%", "targets": [1, 3] }],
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
                        scrollY: "480px",
                        "iDisplayLength": 20,
                        data: dato
                    });
                },
                error: function () {
                    console.log("Error");
                }
            });
        }

        function puestodeltrabajador() {
            mostrarGrid();
            var table = $('#tablaMaestra').DataTable();
            /*var trabid = $('#inputTrabCod').val();*/
            var trabcod = 0;
            if ($('#inputTrabCod').val() != undefined && $('#inputTrabCod').val() != null && $('#inputTrabCod').val() > '') {
                trabcod = $('#inputTrabCod').val();
            }

            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/PuestoDelTrabajador",
                data: "{TrabCod:'" + trabcod + "', TipoPuesto: '" + $('#i_publicoL').val() + "'}",
                dataType: 'JSON',
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '", "' + response.d[i].Codigo + '", "' + response.d[i].Nombre + '", "' + response.d[i].CuantosTrab + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                        $('#tablaMaestra').DataTable({
                            "sDom": '<"H"Tfr>t<"F"ip>',
                            "tableTools": {
                                "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                                "aButtons": [
                                    {
                                        "sExtends": "copy",
                                        "mColumns": [1, 2],
                                        "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-copy'); }
                                    },
                                    {
                                        "sExtends": "csv",
                                        "mColumns": [1, 2],
                                        "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                    },
                                    {
                                        "sExtends": "xls",
                                        "mColumns": [1, 2],
                                        "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                    },
                                    {
                                        "sExtends": "pdf",
                                        "mColumns": [1, 2],
                                        "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-document'); }
                                    },
                                    {
                                        "sExtends": "print",
                                        "mColumns": [1, 2],
                                        "fnInit": function (node) { formatTableToolsButton(node, 'ui-icon-print'); }
                                    }
                                ]
                            },
                            "aaSorting": [1, 'asc'],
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
                            scrollY: "480px",
                            "iDisplayLength": 20,
                            data: dato
                        });
                    } else {
                        $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sin datos")%>');
                    }
                },
                error: function () {
                    console.log("Error aqui");
                }
            });
        }

        function ocultarGrid() {
            $('#divDetalles').removeClass('hidden'); //div donde estan los txt detalle
            $('#textoBuscar').attr('disabled', true); //desabilitar
            $('#divDetalles').show("fast");
            $('#imgCancelar').show();
        }

        function mostrarGrid() {
            $('#tablaMaestra tr').removeClass("selected");
            $('#divDetalles').hide("fast", function () {
                reestablecerCampos();
            });
            $('#imgCancelar').hide();
        }

        function mostrarVacantes() {
            if ($('#divVacantes').hasClass("oculto")) {
                $('#divVacantes').removeClass("oculto");
                $('#enlaceDocuVaca').removeClass("oculto");
            } else {
                $('#divVacantes').addClass("oculto");
                $('#enlaceDocuVaca').addClass("oculto");
            }
        }

        function rellenarTextbox() {
            $('.enlacesDirectos').show();
            $(".toast-item").remove();
            $("input").removeClass("errorBefore");
            $('#tablaMaestra tr').removeClass("selected");

            $('#textoBuscar').val($(this).closest('tr').children('td:nth-child(2)').html());

            if ($('[id$=PermisoModificar]').text() == 'N') {
                $('[id$=ImgValidar]').hide();
            }

            ClaveActual = $(this).closest('tr').children('td:nth-child(1)').html();

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/Get_Linea",
                data: "{" +
                    " Identificador : '" + ClaveActual + "' " +
                    "}",
                dataType: "json",
                success: function (response) {
                    $("#in_codigo").val(response.d.Codigo);
                    $("#inputDetalle0").val(response.d.Nombre);
                    $("#inputDetalle1").val(response.d.DesdeStr);
                    $("#inputDetalle2").val(response.d.HastaStr);
                    $("#inputDetalle3").val(response.d.Numero);
                    $("#inputDetalle4").val(response.d.Observaciones);
                    $('#i_publico option').filter(function (i, e) { return $(e).val() == response.d.TipoPuesto; }).prop('selected', 'selected');
                    $('[id$=DropDownFo1] option').filter(function (i, e) { return $(e).val() == response.d.Grado_Id; }).prop('selected', 'selected');

                    var longitud1 = $("#inputDetalle0").val().length;
                    if (longitud1 > 40) { $("#inputDetalle0").css({ "height": "50px", "width": "360px" }); }
                    else { $("#inputDetalle0").css({ "height": "17px", "width": "360px" }); }
                },
                error: function (result) {
                    console.log("Se ha producido un error  al cargar los datos.");
                }
            });

            $(this).closest('tr').addClass("selected");
            $('#in_codigo').prop("disabled", true);

            $('[id$=ImgAnadir]').hide()
            $('[id$=ImgBorrar]').show();
            $('#divIconos').show("fast");
            ocultarGrid();
        }

        function load_lupa() {
            $('#divDialogoLupa').dialog({
                resizable: false,
                modal: true,
                width: 400,
                buttons: [{
                    text: $('[id$=LbBuscar]').text(),
                    id: "btnBuscar",
                    click: function () {
                        var seguir = true;

                        $('#divDialogoLupa input.errorBefore').each(function () {
                            seguir = false;
                        });

                        if (seguir) {
                            $(this).dialog("close");
                            puestodeltrabajador();
                        }

                    }
                }, {
                    text: $('[id$=LbCerrar]').text(),
                    click: function () {
                        $(this).dialog("close");
                    }
                }],
                title: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Buscador") %>",
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoLupa").dialog('close'); }); }
            });
        }

        function listarTrabajadoresPuestos() {

            var table = $('#tablaTrabajadores').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ListarTrabajadoresPuestos",
                data: "{PuestoId:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Id + '","'
                                + response.d[i].CodEmpresa + '", "'
                                + response.d[i].Codigo + '", "'
                                + response.d[i].Nombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["__", "", "","Ningún dato disponible según la selección", "", "", "", ""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaTrabajadores').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: [1, 2] }, { "width": "10%", "targets": [1, 2] }],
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

            $('#divModalTrabajadores').dialog({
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
                title: $('.selected').children('td:nth-child(2)').html() + " - " + $('.selected').children('td:nth-child(3)').html(),
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalTrabajadores").dialog('close'); }); }
            });
        }

        function listarRiesgosPuestos() {

            var table = $('#tablaRiesgos').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ListarRiesgosPuestos",
                data: "{PuestoId:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Nombre + '","'
                                + response.d[i].ValorMinimo + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["__", "Ningún dato disponible según la selección",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaRiesgos').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "10%", "targets": [2] }],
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
                title: $('.selected').children('td:nth-child(2)').html() + " - " + $('.selected').children('td:nth-child(3)').html(),
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalRiesgos").dialog('close'); }); }

            });
        }

        function listarCapacidadesPuestos() {

            var table = $('#tablaCapacidades').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ListarCapacidadesPuestos",
                data: "{PuestoId:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            var area = "";
                            if (response.d[i].Area == 1) {
                                area = "Conocimiento";
                            } else if (response.d[i].Area == 2) {
                                area = "Aptitud";
                            } else if (response.d[i].Area == 3) {
                                area = "Resto";
                            }
                            str += '["' + response.d[i].Identificador + '","'
                                + area + '","'
                                + response.d[i].Nombre + '","'
                                + response.d[i].ValorMinimo + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["__", "", "Ningún dato disponible según la selección",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaCapacidades').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "25%", "targets": [1] }, { "width": "10%", "targets": [3] }],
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
                title: $('.selected').children('td:nth-child(2)').html() + " - " + $('.selected').children('td:nth-child(3)').html(),
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalCapacidades").dialog('close'); }); }

            });
        }

        function listarFormacionesPuestos() {

            var table = $('#tablaFormaciones').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ListarFormacionesPuestos",
                data: "{PuestoId:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Area + '","'
                                + response.d[i].NombreCurso + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    } else {
                        var str = '[["__", "", "Ningún dato disponible según la selección",""]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaFormaciones').DataTable({
                        "aaSorting": [[0, "asc"]],
                        "columnDefs": [{ "type": "numeric-comma", targets: 0 }, { "width": "25%", "targets": [1] }, { "width": "75%", "targets": [2] }],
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


            $('#divModalFormacion').dialog({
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
                title: $('.selected').children('td:nth-child(2)').html() + " - " + $('.selected').children('td:nth-child(3)').html(),
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalFormacion").dialog('close'); }); }

            });
        }

        function listarDocumentosVacaPuestos() {

            var table = $('#tablaDocumentosVaca').DataTable();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/ListarDocumentosVacaPuestos",
                data: "{PuestoId:'" + ClaveActual + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Identificador + '","'
                                + response.d[i].Nombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);

                    } else {
                        var str = '[["__", "Ningún documento disponible según la selección"]]';
                        var dato = $.parseJSON(str);
                    }

                    table.clear().draw();
                    $('#tablaDocumentosVaca').DataTable({
                        "aaSorting": [[0, "asc"]],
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

            $('#divModalDocumentosVaca').dialog({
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
                title: $('.selected').children('td:nth-child(2)').html() + " - " + $('.selected').children('td:nth-child(3)').html(),
                open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalDocumentosVaca").dialog('close'); }); }

            });
        }

        function reestablecerCampos() {
            $('#in_codigo').val('');
            $('#inputDetalle0').val('');
            $('#inputDetalle1').val('');
            $('#inputDetalle2').val('');
            $('#inputDetalle3').val('0');
            $('#inputDetalle4').val('');
            $('[id$=DropDownFo1] option:eq(0)').prop('selected', 'selected');

            $('#divIconos').hide("fast");
            $('[id$=ImgAnadir]').show();
        }

        function validarCampo() {
            if ($('#inputTrabCod').val() == "") {
                $('#inputTrabCod').removeClass('errorBefore');
            }
        }

        function load_CodigosGrado() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "MaestroPuestos.aspx/GetCodigosGrado",
                data: "{}",
                dataType: "json",
                success: function (response) {
                    $('#DropDownFo1 option').remove();
                    $('#DropDownFo1').append('<option value="-1"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Elija") %></option>');
                    for (var i = 0; i < response.d.length; i++) {
                        $('#DropDownFo1').append('<option value="' + response.d[i].Identificador + '">' + response.d[i].CodigoYNombre + '</option>');
                    }
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el alta. Inténtelo de nuevo más tarde.");
                }
            });
        }
    </script>

    <style>
        .divMantenimiento {
            width: 700px;
        }

        textarea {
            max-height: 100px;
            max-width: 600px;
            height: 17px;
            width: 360px;
            margin: 0px;
            min-width: 30px;
            font-family: Arial;
            font-size: inherit;
        }

        .p_vacante {
            font-size: 20px;
            font-weight: bold;
            padding-left: 15px;
            text-decoration: underline;
        }

        #divExport input[type=image] {
            height: 45px;
        }

        #divDetalles img {
            vertical-align: top;
        }

        #divDialogoLupa {
            padding: 1em;
        }

            #divDialogoLupa > p {
                margin: 0;
            }

            #divDialogoLupa span {
                display: inline-block;
                width: 100px;
            }

            #divDialogoLupa input {
                width: 80px;
            }

            #divDialogoLupa p:last-child input {
                width: 40px;
                margin: 0;
            }

            #divDialogoLupa img {
                width: 17px;
                cursor: pointer;
            }

        #divDetalles input {
            margin: 0;
        }

        #divDetalles p {
            margin: 0 0 8px 0;
        }

        /*#tablaMaestra td:nth-child(4), #tablaMaestra td:nth-child(2) {
            text-align: center;
        }*/
        #tablaMaestra td:nth-child(4) {
            text-align: center;
        }


        #tablaTrabajadores td:nth-child(2), #tablaTrabajadores td:nth-child(3) {
            text-align: center;
        }

        #tablaDocumentos td, #tablaDocumentosVaca td {
            cursor: pointer;
        }

        #tablaRiesgos td:last-child, #tablaCapacidades td:last-child {
            text-align: center;
        }

        .enlacesDirectos {
            margin-top: 1em;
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

        .oculto {
            display: none;
        }

        #divModalTrabajadores.modalLupa th:nth-child(4), #divModalTrabajadores.modalLupa td:nth-child(4) {
            display: table-cell;
        }
    </style>
    <div id="divExport" style="display: none;">
        <p style="text-align: center;">
            <asp:ImageButton ID="BtExcelSoloPuestos" runat="server" ImageUrl="~/images/core/Excel.png" OnClick="ListadoExcelSoloNombre" OnClientClick="MensajeEspera();" ToolTip="Excel sólo Puestos" />
            <asp:ImageButton ID="BtDescargarEXCEL" runat="server" ImageUrl="~/images/core/Excel.png" OnClick="ListadoPuestosEXCEL" ToolTip="Excel con Trabajadores" />
        </p>
    </div>

    <div id="divDialogoDocumento"></div>
    <div id="divDialogo"></div>
    <div id="divDialogoLupa" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Trabajador"></asp:Label>
            <input type="text" id="inputTrabCod" class="inputTrabCod valVacio" />
            <input type="text" id="inputTrabNom" style="width: 200px;" disabled="disabled" />
            <asp:Image runat="server" ImageUrl="/images/search.png" Style="width: 17px;" CssClass="lupaTrabas" />
        </p>

        <p style="clear: both;" class="soloIE">
            <asp:Label runat="server" Text="T.Puesto"></asp:Label>
            <select id="i_publicoL" style="width: 110px;">
                <option value="0">Todos</option>
                <option value="1">Nómina</option>
                <option value="2">RRHH</option>
                <option value="3">Evaluación Riesgos</option>
                <option value="4">Área Operativa</option>
                <option value="5">Sanitario</option>
                <option value="6">Proyectos</option>
            </select>
        </p>
    </div>
    <div id="divModalRiesgos" class="modalLupa">
        <table id="tablaRiesgos" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Riesgo</th>
                    <th>Valor Mínimo</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalCapacidades" class="modalLupa">
        <table id="tablaCapacidades" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Área</th>
                    <th>Capacidad</th>
                    <th>Valor Mínimo</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalFormacion" class="modalLupa">
        <table id="tablaFormaciones" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Área</th>
                    <th>Formación</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalTrabajadores" class="modalLupa">
        <table id="tablaTrabajadores" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Empresa</th>
                    <th>Código</th>
                    <th>Nombre</th>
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
                    <th>Documento</th>
                    <th>Nombre</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalDocumentosVaca" class="modalLupa">
        <table id="tablaDocumentosVaca" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Documento</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divModalBuscar" class="modalLupa">
        <table id="tablaBuscarTrabajadores" class="display">
            <thead>
                <tr>
                    <th>Identificador</th>
                    <th>Nombre</th>
                </tr>
            </thead>
            <tbody>
            </tbody>
        </table>
    </div>
    <div id="divContenedor" style="padding-top: 20px;">
        <div class="divMantenimiento">
            <table id="tablaMaestra" class="display ocultarCelda" style="float: left;">
                <thead>
                    <tr>
                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Identificador") %></th>
                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Código") %></th>
                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Nombre") %></th>
                        <th><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Trabajadores") %></th>
                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>
        <asp:Image runat="server" ID="ImgBuscar" ImageUrl="/images/search.png" Style="float: left;" />
        <div id="divBuscador">
            <img id="imgRefrescar" src="/images/refresh.png" title='<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reiniciar") %>' /><asp:Image runat="server" ID="ImgAnadir" ImageUrl="/images/Nuevo.png" />
        </div>
        <div id="divIconos" class="hidden" style="float: left;">
            <asp:Image runat="server" ID="ImgValidar" ImageUrl="/images/ticksi.png" /><asp:Image runat="server" ID="ImgBorrar" ImageUrl="/images/tickno.png" />
        </div>
        <div>
            <img id="imgCancelar" class="hidden" src="/images/anular.png">
            <img id="imgExport" src="/images/descargar.png" title="Export" style="float: right;" />
        </div>
        <%--    <div id="divIconos2" style="float: right;">
                <img id="imgExport" src="/images/descargar.png" title="Export" style="float: right;" />
                <img id="imgEditCodi" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Editar código") %>" class="esconder" src="/images/edit.png" style="display: none;" />
                <img id="imgDuplicar" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Duplicar trabajador") %>" class="esconder" src="/images/duplicar.png" style="display: none;" />
                <img id="imgCambEmpr" title="<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cambiar empresa") %>" class="esconder" src="/images/refresh.png" style="display: none;" />
            </div>--%>
        <br />
        <div id="divDetalles" class="detalles hidden">
            <p>
                <asp:Label runat="server" Text="Código"></asp:Label>
                <input type="text" id="in_codigo" class="valTexto" style="width: 70px;" />
            </p>
            <p>
                <asp:Label runat="server" Text="Nombre"></asp:Label>
                <textarea id="inputDetalle0" class="valTexto" /></textarea>
            </p>
            <p style="clear: both;" class="soloIE">
                <asp:Label runat="server" Text="T.Puesto"></asp:Label>
                <select id="i_publico" style="width: 110px;">
                    <option value="1">Nómina</option>
                    <option value="2">RRHH</option>
                    <option value="3">Evaluación Riesgos</option>
                    <option value="4">Área Operativa</option>
                    <option value="5">Sanitario</option>
                    <option value="6">Proyectos</option>
                </select>
            </p>
            <p class="soloIE">
                <asp:Label runat="server" Text="Nivel/Grado"></asp:Label>
                <select id="DropDownFo1" style="width: 1095px;"></select>
            </p>

            <div id="divVacantes" class="oculto">
                <p class="p_vacante"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Vacantes") %> </p>
                <p>
                    <asp:Label runat="server" Text="Fecha Inicio"></asp:Label>
                    <input type="text" id="inputDetalle1" class="valFecha" maxlength="10" style="width: 6em;" placeholder="dd/mm/aaaa" autocomplete="off" />
                </p>
                <p>
                    <asp:Label runat="server" Text="Fecha Fin"></asp:Label>
                    <input type="text" id="inputDetalle2" class="valFecha" maxlength="10" style="width: 6em;" placeholder="dd/mm/aaaa" autocomplete="off" />
                </p>
                <p>
                    <asp:Label runat="server" Text="Número"></asp:Label>
                    <input type="text" id="inputDetalle3" class="valNum" style="width: 30px;" />
                </p>
                <p>
                    <asp:Label runat="server" Text="Observaciones"></asp:Label>
                    <textarea id="inputDetalle4" style="height: 100px;" /></textarea>
                </p>
            </div>
            <div class="enlacesDirectos">
                <a id="enlaceTraba" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Trabajadores") %></a>
                <a id="enlaceCapa" class="third after ocultoparaIrizares"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Capacidades") %></a>
                <a id="enlaceRies" class="third after ocultoparaIrizares"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Riesgos") %></a>
                <a id="enlaceForm" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Formaciones") %></a>
                <a id="enlaceVaca" class="third after oculto"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Vacantes") %></a>
                <div class="clear"></div>
                <a id="enlaceDocu" class="third after"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Documentos") %></a>
                <a id="enlaceDocuVaca" class="third after oculto"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Documentos Vacantes") %></a>
            </div>
        </div>


        <div style="display: none;">
            <asp:Label runat="server" ID="PermisoAcceso"></asp:Label>
            <asp:Label runat="server" ID="PermisoModificar"></asp:Label>
        </div>
    </div>

    <script type="text/javascript">
        $(iniciar);
    </script>
</asp:Content>
