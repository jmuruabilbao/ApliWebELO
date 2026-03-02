<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master"
    CodeFile="PuestosRiesgos.aspx.cs" CodeFileBaseClass="CoreAspBase" Inherits="Asp_Puestoriesgos"
    EnableEventValidation="false" %>

<%--EnableEventValidation="false" --%>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<%@ Register Assembly="System.Web.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
    Namespace="System.Web.UI.WebControls" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="Main">
    <script type="text/javascript">

        function iniciar() {
            iniciarEventos();
            $('#divMedio, #divDerecha').css('opacity', '0');
            
            load_inicio();
        }

        var ClaveActual = -1;
        var ClaveIdentificador = -1;
        var Valoracion;
        var nomPuesto;
        //Funciones por cada evento
        function iniciarEventos() {
            $( '#tablaPuestos tbody'      ).on('click', 'td', rellenarTextbox);
            $( '#tablaOtrosPuestos tbody' ).on('click', 'td', rellenarTextbox);
            $( '#GRDisponibles tbody'     ).on('click', 'td', asignarRiesgo);
            $( '#GRAcargo tbody'          ).on('click', 'td', actualizarAsignado);
           
            reestablecerCampos();
        }


        function validarDato() {
            load_data();
            load_inicio();
            $('#divIconos').fadeOut();
            $('#imgCancelar').fadeIn();
        }

        function actualizarAsignado() {
            $('#GRAcargo tr').removeClass("seleccion");
            var id          = $(this).closest('tr').children('td:nth-child(1)').html();
            var idriesgo    = $(this).closest('tr').children('td:nth-child(2)').html();
            var nombre      = $(this).closest('tr').children('td:nth-child(3)').html();
            var valorMinimo = $(this).closest('tr').children('td:nth-child(4)').html();
            $(this).closest('tr').addClass("seleccion");

            var filaActulizar = $(this).closest('tr');
            var valorMaximo = 0;
            var dato1 = $('.selected').children('td:nth-child(2)').html();



            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "PuestosRiesgos.aspx/ObtenerValorMaximo",
                data: "{Idriesgo:'" + idriesgo + "'}",
                dataType: "json",
                success: function(result) {

                    valorMaximo = result.d;
                    
                    $('#divDialogo2').html("");
                    $('#divDialogo2').append("<input type='hidden' id='idriesgo' value=" + idriesgo + ">");

                    $('#divDialogo2').prepend("<span style='font-weight: bold;'>" + nombre + "</span></br>");
                    $('#divDialogo2').append("<p style='margin-top: 17px;'><label for='amount'>Valoración: </label><span id='amount' style='border:0; color:#f6931f; font-weight:bold;'></span></p><div class='slider'></div>"); 
                            $('.slider').slider({
                            range: "min",
                            min: 1,
                            max: valorMaximo,
                            value: valorMinimo,
                            slide: function(event, ui) {
                                $("#amount").text(ui.value);
                            }
                            });

                            $("#amount").text($(".slider").slider("value"));

                            if (valorMaximo == 10) { $(".slider").css("width", "98%"); }
                            else { $(".slider").css("width", "50%"); }
                } ,
                error: function(result) {
                    console.log("Se ha producido un error durante el borre de un registro. Inténtelo de nuevo más tarde.");
                }
            });
            
            $("#divDialogo2").dialog({
                resizable: false,
                width: 400,
                modal: true,
                title: nomPuesto,
                buttons: [{
					text: $('[id$=LbActualizar]').text(),
					click: function () {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "PuestosRiesgos.aspx/UpdateRegistro",
                            data: "{ValorMinimo:'" + $(".slider").slider("value") + "',Identificador:'" + id + "'}",
                            dataType: "json",
                            success: function() {
                                var GRAcargo = $('#GRAcargo').DataTable();
                                GRAcargo.row($('.seleccion')).data([id, idriesgo, nombre, $(".slider").slider("value")]).draw();
                                //load_inicio();
                                //load_data();

                                $('#divDialogo2').dialog('close');
                            },
                            error: function(result) {
                                console.log("Se ha producido un error durante el borre de un registro. Inténtelo de nuevo más tarde.");
                            }
                        });

                    }
                },{
					text: $('[id$=LbEliminar]').text(),
					click: function () {
                        borrarAsignado();
                    }
				}]
			});

            $('#divDialogo2').html("");
            $('#divIconos').fadeIn();
            $('#imgCancelar').fadeOut();
        }
        
        function borrarAsignado() {
            var id      = $('.seleccion').children('td:nth-child(1)').html();
            var nombre  = $('.seleccion').children('td:nth-child(3)').html();

            $('#divDialogo').html($('[id$=LbEliminar]').text() + " "+ "el riesgo '"  + nombre + "'?");
            $("#divDialogo").dialog({
                resizable: false,
                modal: true,
                buttons: [{
				    text: $('[id$=LbSi]').text(),
				    click : function(){
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "PuestosRiesgos.aspx/BorrarNuevo",
                            data: "{Id:'" + id + "'}",
                            dataType: "json",
                            success: function() {
                                $('#divDialogo' ).dialog("close");
                                $('#divDialogo2').dialog("close");
                                load_inicio();
                                load_data();
                            },
                            error: function(result) {
                                console.log("Se ha producido un error durante el borre de un registro. Inténtelo de nuevo más tarde.");
                            }
                        });
                        
                    }
				},{
				    text: $('[id$=LbNo]').text(),
					click: function () {
                        $(this).dialog("close");
                    }
				}]
			});



            $('#divIconos').fadeIn();
            $('#imgCancelar').fadeOut();
        }


        function load_data(){
            var GRAcargo   = $('#GRAcargo').DataTable();
            var GRDisponibles = $('#GRDisponibles').DataTable();
            var txtBuscar = new Array();
            var contador = 0;
            
            $('#tablaMandos tr').removeClass("selected");
            $('#tablaOtrosMandos tr').removeClass("selected");
            $(this).closest('tr').addClass("selected");
            
            
            var nombreMando = $('.selected').children('td:nth-child(2)').html();
            
            GRAcargo.clear().draw();
            
            var progressbar = $( "#progressbar" );
            progressbar.progressbar({
              value: false
            });
        
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "PuestosRiesgos.aspx/ListaDeAsignacion",
                data: "{Identificador:'" + ClaveActual + "'}",
                dataType: "json",
                beforeSend: function() {
                    $("#progressbar").hide(function(){  
                        $("#progressbar").show();
                    });
                },
                success: function(response) {
                    if(response.d.length > 0 ){
                        var str='[';
                        for (var i = 0; i < response.d.length; i++) {
                            str +=   '["' + response.d[i].Identificador + '", "' + 
                                            response.d[i].Nombre        + '"],';
                            txtBuscar[contador] = response.d[i].Nombre;
                            contador++;
                        };
                        str = str.substr(0, str.length -1);
                        str += "]";
                        var dato = $.parseJSON(str);
                    }
                    
                    $('#GRDisponibles').DataTable({
                        "sDom": '<"H"Tfr>t<"F"ip>',
                        "tableTools": { 
                            "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                            "aButtons": [
                                {
                                    "sExtends": "copy",
                                    "mColumns": [0, 1],
		                            "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-copy');}
                                },
                                {
                                    "sExtends": "csv",
                                    "mColumns": [0, 1],
		                            "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                },
                                {
                                    "sExtends": "xls",
                                    "mColumns": [0,1],
		                            "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                },
                                {
                                    "sExtends": "pdf",
                                    "mColumns": [1],
		                            "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                },
                                {
                                    "sExtends": "print",
                                    "mColumns": [0, 1],
		                            "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-print');}
                                }
                            ]
                        },
						"language": currentLang,
                        "aaSorting": [[ 1, "asc" ]],
                        "bSortClasses": false,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bSort": true,
                        "bInfo": false,
                        "bJQueryUI": true,
                        "bDeferRender": true,
                        "bAutoWidth": true,
                        destroy: true,
                        scrollY : "533px",
                        "iDisplayLength": 20,
                        "fnInitComplete": function() {
                            $("#GRDisponibles_filter input").focus();
                            $("#GRDisponibles_filter input").autocomplete({
                                source: txtBuscar,
                                select: function(event, ui) {
                                    $("#GRDisponibles_filter input").val(ui.item.value);
                                    
                                }
                            });
                        },
                        data : dato
                    });
                    
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "PuestosRiesgos.aspx/ListaRiesgosDePuesto",
                        data: "{Identificador:'" + ClaveActual + "'}",
                        dataType: "json",
                        success: function(response) {
                            cont = response.d.length;
                            if(response.d.length > 0 ){
                                contador = 0;
                                txtBuscar = new Array();
                                    
                                var str='[';
                                for (var i = 0; i < response.d.length; i++) {
                                    str +=   '["' + response.d[i].Identificador  + '", "' + 
                                                    response.d[i].Idriesgo       + '", "' +
                                                    response.d[i].Nombre         + '", "' +
                                                    response.d[i].ValorMinimo    + '"],';
                                    txtBuscar[contador] = response.d[i].Nombre;
                                    contador++;
                                };
                                str = str.substr(0, str.length -1);
                                str += "]";
                                var dato = $.parseJSON(str);
                            }
                            
                            $('#GRAcargo').DataTable({
                                "sDom": '<"H"Tfr>t<"F"ip>',
                                "tableTools": { 
                                    "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                                    "aButtons": [
                                        {
                                            "sExtends": "copy",
                                            "mColumns": [0, 1],
		                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-copy');}
                                        },
                                        {
                                            "sExtends": "csv",
                                            "mColumns": [0, 1],
		                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                        },
                                        {
                                            "sExtends": "xls",
                                            "mColumns": [0,1],
		                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                        },
                                        {
                                            "sExtends": "pdf",
                                            "mColumns": [1],
		                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                        },
                                        {
                                            "sExtends": "print",
                                            "mColumns": [0, 1],
		                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-print');}
                                        }
                                    ]
                                },
                                "language": currentLang,
                                "aaSorting": [[ 1, "asc" ]],
                                "columnDefs": [{ "title": $('[id$=Label2]').text() + " <br>" + nomPuesto, "targets": 1 }],
                                "bSortClasses": false,
                                "bPaginate": false,
                                "bLengthChange": false,
                                "bFilter": true,
                                "bSort": true,
                                "bInfo": false,
                                "bJQueryUI": true,
                                "bDeferRender": true,
                                "bAutoWidth": true,
                                destroy: true,
                                scrollY : "515px",
                                "iDisplayLength": 20,
                                "fnInitComplete": function() {
                                    $("#GRAcargo_filter input").focus();
                                    $("#GRAcargo_filter input").autocomplete({
                                        source: txtBuscar,
                                        select: function(event, ui) {
                                            $("#GRAcargo_filter input").val(ui.item.value);
                                            
                                        }
                                    });
                                },
                                data : dato
                            });
                            
                            $('#divDerecha, #divMedio').css("opacity", "1");
                            $('#divDetalles').fadeIn("fast", function(){
                                $('#textoBuscarAsignar').focus();
                            });
                            
                            
                            $("#progressbar").fadeOut("fast");
                        },
                        error: function(result) {
                            console.log("Se ha producido un error durante listar asignados. Inténtelo de nuevo más tarde.");
                        }
                    });
                },
                error: function(result) {
                    console.log("Se ha producido un error durante listar posibles asignaciones. Inténtelo de nuevo más tarde.");
                }
            });
        }


        //Click añadir nuevo
        function nuevoDato() {
            ClaveActual = -1;
            ocultarGrid();
            $('#divIconos').show("fast");
            $('#imgAnadir').hide();
            $('#imgBorrar').hide();
            $('#inputDetalle1').val($('#textoBuscar').val());
        }

        function ocultarGrid() {
            $('#divDetalles').removeClass('hidden'); //div donde estan los txt detalle
            $('#textoBuscar').attr('disabled', true); //desabilitar
            $('#divDetalles').show("fast");
            $('#imgCancelar').fadeIn();
            $('#cargoDe').fadeOut();
        }

        function mostrarGrid() {
            $('#tablaPuestos tr').removeClass("selected");
            $('#tablaOtrosPuestos tr').removeClass("selected");
            $('#divDetalles').hide("fast", function() {
                $('.error').remove();
                reestablecerCampos();
                $("#textoBuscar").focus();
            });
            $('#imgCancelar').fadeOut();
        }

        function rellenarTextbox() {
            $('#tablaPuestos tr').removeClass("selected");
            $('#tablaOtrosPuestos tr').removeClass("selected");
            $(this).closest('tr').addClass("selected");

            nomPuesto = $(".selected").children('td:nth-child(2)').html() + " - " + $(".selected").children('td:nth-child(3)').html();

            var nombre = $(this).closest('tr').children('td:nth-child(2)').html();
            ClaveActual = $(this).closest('tr').children('td:nth-child(1)').html();

            $('#textoBuscar').val(nombre);
            $('#textoBuscar').attr('disabled', true);

            $('#imgCancelar').fadeIn();
            $('#cargoDe').html('Riegos de: ' + nombre);
            $('#cargoDe').fadeIn();
            load_data();
        }

        function load_inicio(){
            var tablaPuestos      = $('#tablaPuestos').DataTable();
            var tablaOtrosPuestos = $('#tablaOtrosPuestos').DataTable();
            var txtBuscar = new Array();
            var contador = 0;
            
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "PuestosRiesgos.aspx/ListaInicio",
                    data: "{}",
                    dataType: "json",
                    success: function(response1) {
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "PuestosRiesgos.aspx/ListaOtros",
                            data: "{}",
                            dataType: "json",
                            success: function(response2) {
                                /***** Cargar Tabla PuestosConocimientos *****/
                                
                                if(response1.d.length > 0 ){
                                    var str='[';
                                    for (var i = 0; i < response1.d.length; i++) {
                                        str +=   '["' + response1.d[i].Identificador   + '", "' + 
                                                      response1.d[i].CodPuesto + '", "' +
                                                        response1.d[i].Nombre    + '"],';
                                        txtBuscar[contador] = response1.d[i].Nombre;
                                        contador++;
                                    };
                                    str = str.substr(0, str.length -1);
                                    str += "]";
                                    var dato = $.parseJSON(str);
                                }
                                
                                $('#tablaPuestos').DataTable({
                                    "sDom": '<"H"Tfr>t<"F"ip>',
                                    "tableTools": { 
                                        "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                                        "aButtons": [
                                            {
                                                "sExtends": "copy",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-copy');}
                                            },
                                            {
                                                "sExtends": "csv",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "xls",
                                                "mColumns": [0,1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "pdf",
                                                "mColumns": [1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "print",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-print');}
                                            }
                                        ]
                                    },
									"language": currentLang,
									"aaSorting": [[2, "asc"]],
									"columnDefs": [{ "type": "numeric-comma", targets: 1 }, { "width": "10%", "targets": 1 }],
                                    "bSortClasses": false,
                                    "bPaginate": false,
                                    "bLengthChange": false,
                                    "bFilter": true,
                                    "bSort": true,
                                    "bInfo": false,
                                    "bJQueryUI": true,
                                    "bDeferRender": true,
                                    "bAutoWidth": true,
                                    destroy: true,
	                                scrollY : "204px",
                                    "iDisplayLength": 20,
                                    "fnInitComplete": function() {
                                        $("#tablaPuestos_filter input").focus();
                                        $("#tablaPuestos_filter input").autocomplete({
                                            source: txtBuscar,
                                            select: function(event, ui) {
                                                $("#tablaPuestos_filter input").val(ui.item.value);
                                                
                                            }
                                        });
                                    },
                                    data : dato
                                });

                                
                            /***** Cargar Tabla NO PuestosConocimientos *****/
                                if(response2.d.length > 0 ){
                                    contador = 0;
                                    txtBuscar = new Array();
                                    
                                    var str='[';
                                    for (var i = 0; i < response2.d.length; i++) {
                                        str +=   '["' + response2.d[i].IdentificadorNot + '", "' + 
                                                        response2.d[i].CodPuestoNot + '", "' +
                                                        response2.d[i].NombreNot        + '"],';
                                        txtBuscar[contador] = response2.d[i].NombreNot;
                                        contador++;
                                    };
                                    str = str.substr(0, str.length -1);
                                    str += "]";
                                    var dato = $.parseJSON(str);
                                }
                                
                                $('#tablaOtrosPuestos').DataTable({
                                    "sDom": '<"H"Tfr>t<"F"ip>',
                                    "tableTools": { 
                                        "sSwfPath": "/swf/copy_csv_xls_pdf.swf",
                                        "aButtons": [
                                            {
                                                "sExtends": "copy",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-copy');}
                                            },
                                            {
                                                "sExtends": "csv",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "xls",
                                                "mColumns": [0,1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "pdf",
                                                "mColumns": [1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-document');}
                                            },
                                            {
                                                "sExtends": "print",
                                                "mColumns": [0, 1],
			                                    "fnInit":	function(node){formatTableToolsButton(node, 'ui-icon-print');}
                                            },
                                        ]
                                    },
									"language": currentLang,
									"aaSorting": [[2, "asc"]],
									"columnDefs": [{ "type": "numeric-comma", targets: 1 }, { "width": "10%", "targets": 1 }],
                                    "bSortClasses": false,
                                    "bPaginate": false,
                                    "bLengthChange": false,
                                    "bFilter": true,
                                    "bSort": true,
                                    "bInfo": false,
                                    "bJQueryUI": true,
                                    "bDeferRender": true,
                                    "bAutoWidth": true,
                                    destroy: true,
	                                scrollY : "200px",
                                    "iDisplayLength": 20,
                                    "fnInitComplete": function() {
                                        $("#tablaOtrosPuestos_filter input").focus();
                                        $("#tablaOtrosPuestos_filter input").autocomplete({
                                            source: txtBuscar,
                                            select: function(event, ui) {
                                                $("#tablaOtrosPuestos_filter input").val(ui.item.value);
                                                
                                            }
                                        });
                                    },
                                    data : dato
                                });
                            },
                            error: function(result) {
                                console.log("Se ha producido un error durante listar asignados. Inténtelo de nuevo más tarde.");
                            }
                        });
                    },
                    error: function(result) {
                        console.log("Se ha producido un error durante listar posibles asignaciones. Inténtelo de nuevo más tarde.");
                    }
                });
        }

        //Vacia de contenido los inputs y oculta todos los iconos menos el de añadir
        function reestablecerCampos() {
            $('#textoBuscar').val('');
            $('#textoBuscarAsignar').val('');
            $('#cargoDe').html('');
        }

        function asignarRiesgo() {
            $('#GRDisponibles tr').removeClass("seleccion");
            $('#GRAcargo tr').removeClass("seleccion");

            var nombre = $(this).closest('tr').children('td:nth-child(2)').html();
            var idriesgo = $(this).closest('tr').children('td:nth-child(1)').html();
            var idpuesto = $('.selected').children('td:nth-child(1)').html();
            var valorMinimo = $(this).closest('tr').children('td:nth-child(4)').html();
            $(this).closest('tr').addClass("seleccion");
            var filaActulizar = $(this).closest('tr');
            var valorMaximo = 0;
            var dato1 = $('.selected').children('td:nth-child(2)').html();
            var filaBorrar = $('.seleccion');

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "PuestosRiesgos.aspx/ObtenerValorMaximo",
                data: "{Idriesgo:'" + idriesgo + "'}",
                dataType: "json",
                success: function(result) {
                    valorMaximo = result.d;

                    $('#divDialogo2').prepend("<span style='font-weight:bold;'>" + nombre + "</span></br>");
                    $('#divDialogo2').append("<p style='margin-top: 17px;'><label for='amount'>Valoración: </label><span id='amount' style='border:0; color:#f6931f; font-weight:bold;'></span></p><div class='slider'></div>"); 
                            $('.slider').slider({
                            range: "min",
                            min: 1,
                            max: valorMaximo,
                            value: valorMinimo,
                            slide: function(event, ui) {
                                $("#amount").text(ui.value);
                            }
                        });
                        $("#amount").text($(".slider").slider("value"));

                        if (valorMaximo == 10) { $(".slider").css("width", "98%"); }
                        else { $(".slider").css("width", "50%"); }
                        
                },
                error: function(result) {
                    console.log("Se ha producido un error durante la asignacion de un registro. Inténtelo de nuevo más tarde.");
                }
            });
            
            $("#divDialogo2").dialog({
                resizable: false,
                width: 400,
                modal: true,
                title: nomPuesto,
                buttons: [{
				    text: $('[id$=LbAsignar]').text(),
				    click: function(){
                        $.ajax({
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            url: "PuestosRiesgos.aspx/InsertNuevo",
                            data: "{Idpuesto:'" + ClaveActual + "',Idriesgo:'" + idriesgo + "', ValorMinimo:'1'}",
                            dataType: "json",
                            success:
                            function() {
                                var nombre = $('.seleccion').children('td:nth-child(2)').html();
                                var id = $('.seleccion').children('td:nth-child(1)').html();
                                load_inicio();
                                load_data();
                            },
                            error: function(result) {
                                console.log("Se ha producido un error durante el borre de un registro. Inténtelo de nuevo más tarde.");
                            }
                        });
                        $(this).dialog("close");
                    }
                },{
				    text: $('[id$=LbNo]').text(),
				    click: function(){
                        $(this).dialog("close");
                    }
				}]
			});
            
            $('#divDialogo2').html("");
        }
        
        function rellenarEstrellas() {
            Valoracion = 0;
            
            for (var i = 0; i <10; i++) {
                $("#e" + i).attr('src', "../../../js/images/estrellaBlanca.png")
            };
            
            var id = $(this).attr('id');
            var num = id.substring(1, 3);
            var retorno = (parseInt(num))+ 1;
            for (var i = 0; i <= num; i++) {
                $("#e" + i).attr('src', "../../../js/images/estrellaNegra.png")
                Valoracion++;
            }
        }
        
        
        function formatTableToolsButton(node, icon) {
            $(node).removeClass('DTTT_button');
            $(node).button({icons: {primary: icon}});
            $('.DTTT_container').buttonset();
            /* Add this part if you're using a DataTable inside an hidden JUI tab. */
            $( ".ui-tabs" ).bind( "tabsshow", function(event, ui) {
	            $('.DTTT_container').buttonset();
            });
        }
        
    </script>

    <style>

        
        #cargoDe {
            display: inline-block;
            font-weight: bold;
            margin: 0 5em;
        }
        
        #divMedio td:nth-child(2), #divMedio th:nth-child(3) {
        	display: none;
        }
        
        .detalles {
             margin-left: 30px;
        }
        
        input[type="text"] {
            width: 345px;
        }
        
        #divIzquierda, #divMedio, #divDerecha{
        	width: 32%;
        	float: left;
        }
        
        div.DTTT_container{
        	opacity: 0;
        }
        
        div.DTTT_container{
          float: right;
          margin-bottom: .4em;
        }
        
        .dataTables_wrapper .dataTables_filter input {
            width: 145px;
        }
        .ui-button-text-icon-primary .ui-button-icon-primary, .ui-button-text-icons .ui-button-icon-primary, .ui-button-icons-only .ui-button-icon-primary {
            left: 0.2em;
        }
        .ui-button-text-icon-primary .ui-button-text, .ui-button-text-icons .ui-button-text {
            padding: 0.4em 1em 0.4em 1.5em;
        }
        .ui-widget {
            font-size: 0.9em;
        }
        .ui-buttonset {
            margin-right: 4px;
        }
        div.DTTT_container{
            transition: opacity .5s ease-in-out;
        }
        .ui-widget-header:hover div.DTTT_container{
            zoom: 1;
            filter: alpha(opacity=50);
            opacity: 1;
        }
        .slider{
        	/*width: 90%;*/
        	margin: 0 auto;
            float: left;
        }
        #amount {
            width: 25px;
            margin-left: 5px;
        }
        table td{
            cursor: pointer;
        }
    </style>
    
     <div id="divDialogo"></div> 
     <div id="divDialogo2"></div>
     
    <div style="display: none">
        <asp:Label ID="Label0" runat="server" Text="Puestos con riesgos"></asp:Label>
        <asp:Label ID="Label1" runat="server" Text="Puestos sin riesgos"></asp:Label>
        <asp:Label ID="Label2" runat="server" Text="Riesgos asignados a"></asp:Label>
        <asp:Label ID="Label3" runat="server" Text="Riesgos disponibles"></asp:Label>
        <asp:Label ID="Label4" runat="server" Text="Valor"              ></asp:Label>
    </div>
    
    <div id="divContenedor" style="padding-top: 20px;">
        <div id="progressbar" style="left: 32%; top: 20px; width: 35%;"></div>
        <div style="display: block; margin: 0 5%;">
            <div id="divIzquierda">
                <table id="tablaPuestos" class="display ocultarCelda">
                    <thead>
                        <tr>
                            <th>Id</th>
                            <th>Código</th>
                            <th class="Lb0"></th>
                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
                <div class="clear" style="margin-top: 7px;"></div>
                <table id="tablaOtrosPuestos" class="display ocultarCelda">
                    <thead>
                        <tr>
                            <th>Id</th>
                            <th>Código</th>
                            <th class="Lb1"></th>
                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
            </div>
            <div id="divMedio" style="margin: 0 1%;">
                <table id="GRAcargo" class="display ocultarCelda">
                    <thead>
                        <tr>
                            <th>Id</th>
                            <th>Id Conocimiento</th>
                            <th class="Lb2"></th>
                            <th class="Lb4"></th>
                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
            </div>
            <div id="divDerecha">
                <table id="GRDisponibles" class="display ocultarCelda">
                    <thead>
                        <tr>
                            <th>Id</th>
                            <th class="Lb3"></th>
                        </tr>
                    </thead>
                    <tbody>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(iniciar);
        $( '.Lb0' ).text( $('[id$=Label0]').text() );
        $( '.Lb1' ).text( $('[id$=Label1]').text() );
        $( '.Lb2' ).text( $('[id$=Label2]').text() );
        $( '.Lb3' ).text( $('[id$=Label3]').text() );
        $( '.Lb4' ).text( $('[id$=Label4]').text() );
    </script>

</asp:Content>
