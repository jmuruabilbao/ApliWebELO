<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master" CodeFile="CreaDato.aspx.cs" Inherits="Asp_CreaDato" %>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="Main">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnDescargarExcel" />
        </Triggers>
    </asp:UpdatePanel>

<style>

    /* ====== RESET SUAVE ====== */
body {
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    background: #f4f6f9;
    margin: 0;
}

/* ====== ESPACIADOR SUPERIOR ====== */
#divider {
    height: 60px;
}

/* ====== CONTENEDOR PRINCIPAL ====== */
#contenedorPrincipal {
    display: flex;
    justify-content: center;
    gap: 40px;
    align-items: flex-start;
}

/* ====== TARJETAS ====== */
#contenedorTablas,
#contenedorSelect,
#contenedorWhere,
#contenedorPersonalizado{
    background: white;
    padding: 20px;
    height: 450px;
    width: 350px;
    border-radius: 16px;
    box-shadow: 0 8px 20px rgba(0, 0, 0, 0.08);
    display: flex;
    flex-direction: column;
}

#contenedorSelect, #contenedorWhere, contenedorPersonalizado {
    display: flex;
    flex-direction: column;
}

/* ====== BOTÓN CARGAR ====== */
#btnCargar {
    background: #3b82f6;
    color: white;
    border: none;
    padding: 10px;
    border-radius: 10px;
    cursor: pointer;
    font-weight: 600;
    transition: 0.2s ease;
}

#btnCargar:hover {
    background: #2563eb;
}

/* ====== LISTADO TABLAS ====== */
#ddlTablas {
    margin-top: 15px;
    overflow-y: auto;
    flex-grow: 1;
    padding-right: 5px;
}

/* ====== ITEM TABLA ====== */
.itemTabla {
    margin-bottom: 10px;
    border-radius: 10px;
    overflow: hidden;
}

/* ====== TEXTO TABLA ====== */
.textoTabla {
    background: #e5e7eb;
    padding: 10px 12px;
    margin: 0;
    font-weight: 600;
    border-radius: 8px;
    transition: 0.2s ease;
}

.textoTabla:hover {
    background: #d1d5db;
    cursor: pointer;
}

/* ====== CAMPOS ====== */
.itemCampo {
    background: #f9fafb;
    padding: 8px 12px;
    font-size: 13px;
    border-left: 3px solid #3b82f6;
    transition: 0.2s ease;
}

.itemCampo:hover {
    background: #e0f2fe;
    cursor: pointer;
}

/* ====== TEXTAREA ====== */
#selectTextArea, #whereTextArea, #personTextArea {
    width: 100%;
    flex-grow: 1;
    resize: none;
    border-radius: 12px;
    border: 1px solid #d1d5db;
    padding: 12px;
    font-size: 14px;
    outline: none;
    transition: 0.2s ease;
    box-sizing: border-box;
}

#selectTextArea:focus, #whereTextArea:focus, #personTextArea:focus {
    border-color: #3b82f6;
    box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.2);
}

/* ====== BOTON LIMPIAR ====== */
#limpiarSelect, #limpiarWhere, #limpiarPerson {
    width: 70px;
    margin-top: 10px;
    background: #ef4444;
    color: white;
    border: none;
    padding: 8px;
    border-radius: 8px;
    cursor: pointer;
    font-weight: 600;
    transition: 0.2s ease;
    text-align: center;
}

#limpiarSelect:hover, #limpiarWhere:hover, #limpiarPerson:hover {
    background: #dc2626;
}

/* ====== SECCIÓN GENERAR ====== */
#generar {
    margin-top: 30px;
    text-align: center;
}

/* ====== CHECKBOX ====== */
#deleteCheckbox {
    margin-left: 10px;
    transform: scale(1.2);
}

/* ====== BOTÓN GENERAR ====== */
#generarSQL {
    margin-top: 10px;
    background: #10b981;
    color: white;
    border: none;
    padding: 10px 20px;
    border-radius: 10px;
    cursor: pointer;
    font-weight: 600;
    transition: 0.2s ease;
}

#generarSQL:hover {
    background: #059669;
}

/* ====== MENSAJE INFORMAR ====== */
#informar {
    margin-top: 10px;
    font-weight: 600;
}

/* ====== SWITCH ====== */
.switch { position: relative; display: inline-block; width: 50px; height: 26px; }
.switch input { opacity: 0; width: 0; height: 0; }
.slider { position: absolute; cursor: pointer; inset: 0; background: #3b82f6; border-radius: 26px; transition: .3s; }
.slider:before { content: ""; position: absolute; height: 20px; width: 20px; left: 3px; bottom: 3px; background: white; border-radius: 50%; transition: .3s; }
input:checked + .slider { background: #10b981; }
input:checked + .slider:before { transform: translateX(24px); }

</style>
 
    <div id="divider"></div>
    <div id="contenedorPrincipal">
        <div id="contenedorTablas">
            <button id="btnCargar">Cargar</button>
            <div id="ddlTablas"></div>
        </div>
        <div id="contenedorSelect">
            <p>Select</p>
            <textarea id="selectTextArea"></textarea>
            <button id="limpiarSelect">Limpiar</button>
        </div>
        <div id="contenedorWhere">
            <p>Where</p>
            <textarea id="whereTextArea"></textarea>
            <button id="limpiarWhere">Limpiar</button>
        </div>
        <div id="contenedorPersonalizado">
            <p>Personalizado</p>
            <textarea id="personTextArea"></textarea>
            <button id="limpiarPerson">Limpiar</button>
        </div>
    </div>
    <div id="generar">
        <input type="radio" name="separador" value="|" checked="checked" /> barra vertical <br/>
        <input type="radio" name="separador" value=";" /> punto y coma <br/>
        <input type="radio" name="separador" value="    " /> tabulador <br/>
        <button id="generarTXT">Generar TXT</button>

        <button id="generarExcel">Generar Excel</button>

        <div id="switchContainer" style="text-align:center; margin-top: 15px;">
            <label style="font-weight:600;">
                Escribir en: 
                <span id="labelSwitch" style="color: #3b82f6;">SELECT</span>
            </label>
            <label class="switch" style="margin-left: 10px; vertical-align: middle;">
                <input type="checkbox" id="toggleDestino">
                <span class="slider round"></span>
            </label>
        </div>

        <asp:Button ID="btnDescargarExcel"
            runat="server"
            Style="display:none;"
            OnClick="descargarExcel" />
        <asp:HiddenField ID="hdParametros" runat="server" />
        <p id="informar"></p>
    </div>

<script type="text/javascript">

    var tablaSelec = "";

    $('[id$=spinner]').css("text-align", "center");

    var spinner = Spinners.create('[id$=spinner]', {
        radius: 34,
        height: 21,
        width: 6.5,
        dashes: 70,
        opacity: 0.39,
        padding: 4,
        rotation: 100,
        color: '#000000'
    }).play();


    $(document).ready(function () {

        $("#btnCargar").click(function (e) {
            e.preventDefault();
            cargarTablas();
            $("#selectTextArea").val("");
        });

        $("#limpiarSelect").click(function (e) {
            e.preventDefault();
            $("#selectTextArea").val("");
        });

        $("#limpiarWhere").click(function (e) {
            e.preventDefault();
            $("#whereTextArea").val("");
        });

        $("#limpiarPerson").click(function (e) {
            e.preventDefault();
            $("#personTextArea").val("");
        });

        $("#toggleDestino").change(function () {
            if ($(this).is(":checked")) {
                $("#labelSwitch").text("WHERE").css("color", "#10b981");
            } else {
                $("#labelSwitch").text("SELECT").css("color", "#3b82f6");
            }
        });

        $("#generarExcel").click(function (e) {
            e.preventDefault();
            var person = $("#personTextArea").val();

            if (person == "") {
                if (tablaSelec == "") {
                    $("#informar").text("Selecciona un campo").css("color", "blue");
                } else {
                    $('[id$=backgroundElement], [id$=spinner]').show();
                    Get_Excel();
                }
            } else {
                $('[id$=backgroundElement], [id$=spinner]').show();
                Get_Excel();
            }

        });

        $("#generarTXT").click(function (e) {
            e.preventDefault();
            var separador = $("input[name='separador']:checked").val();
            var select = $("#selectTextArea").val();
            var where = $("#whereTextArea").val();
            var person = $("#personTextArea").val();

            if (person == "") {
                if (tablaSelec == "") {
                    $("#informar").text("Selecciona un campo").css("color", "blue");
                } else {
                    $('[id$=backgroundElement], [id$=spinner]').show();
                    selectSeleccionado(select, separador, where, person);
                }
            } else {
                $('[id$=backgroundElement], [id$=spinner]').show();
                selectSeleccionado(select, separador, where, person);
            }
            
        });

        $(document).on("click", ".textoTabla", function () {
            var texto = $(this);
            var contenedor = texto.parent();
            var nombreTabla = contenedor.data("value");
            var extendido = texto.attr("extendido") === "true";
            $("#selectTextArea").val("");
            tablaSelec = nombreTabla;

            if (extendido) {

                texto.attr("extendido", "false");
                contenedor.find(".itemCampo").remove(); // solo elimina campos

            } else {

                texto.attr("extendido", "true");
                cargarCamposPorTabla(contenedor, nombreTabla);

            }
        });

        $(document).on("click", ".itemCampo", function () {
            
            var texto = $(this).data("value");
            var campo = texto.split(".")[0];
            var tipo = texto.split(".")[1];
            var tablaActual = texto.split(".")[2];
            var escribirEnWhere = $("#toggleDestino").is(":checked");
            var targetArea = escribirEnWhere ? "#whereTextArea" : "#selectTextArea";

            if (!escribirEnWhere) {
                if (tablaSelec != "" && tablaSelec != tablaActual) {
                    $("#selectTextArea").val("");
                }
                var current = $(targetArea).val();
                if (current === "") {
                    $(targetArea).val(tablaSelec + "." + campo);
                } else {
                    $(targetArea).val(current + ", " + tablaSelec + "." + campo);
                }
            } else {
                var current = $(targetArea).val();
                if (current === "") {
                    $(targetArea).val(tablaSelec + "." + campo + " = '" + tipo + "'");
                } else {
                    $(targetArea).val(current + " AND " + tablaSelec + "." + campo + " = '" + tipo + "'");
                }
            }

            tablaSelec = tablaActual;
        });

    });

    function cargarTablas() {
        $.ajax({
            type: "POST",
            url: "CreaDato.aspx/loadTables",
            contentType: "application/json; charset=utf-8",
            data: "{}",
            dataType: "json",
            success: function (response) {

                var ddl = $("#ddlTablas");
                ddl.empty(); // limpia opciones anteriores

                if (response.d && response.d.length > 0) {
                    $.each(response.d, function (i, tabla) {
                        ddl.append(
                            $("<div></div>")
                                .addClass("itemTabla")
                                .attr("data-value", tabla)
                                .append(
                                    $("<p></p>")
                                        .addClass("textoTabla")
                                        .attr("extendido", false)
                                        .text(tabla)
                                )
                                
                        );
                    });
                }
            },
            error: function (err) {
                console.log("Error:", err);
            }
        });
    }

    function cargarCamposPorTabla(tablaSeleccionda, nombreTabla) {
        $.ajax({
            type: "POST",
            url: "CreaDato.aspx/loadCamposByTablas",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ nombreTabla: nombreTabla }),
            dataType: "json",
            success: function (response) {

                if (response.d && response.d.length > 0) {
                    $.each(response.d, function (i, campo) {
                        tablaSeleccionda.append(
                            $("<div></div>")
                                .addClass("itemCampo")
                                .attr("data-value", campo.split(".")[0] + "." + campo.split(".")[1] + "." + nombreTabla)
                                .attr("table", tablaSeleccionda)
                                .text(campo.split(".")[0] + " - (" + campo.split(".")[1] + ")")
                        
                        );
                    });
                }
            },
            error: function (err) {
                console.log("Error:", err);
                $("#informar").text("Ha habido un error").css("color", "red");
            }
        });
    }

    function selectSeleccionado(select, separador, where, person) {
        $.ajax({
            type: "POST",
            url: "CreaDato.aspx/selectSeleccionado",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ nombreTabla: tablaSelec, select: select, where: where, person: person }),
            dataType: "json",
            success: function (response) {
                // response.d contiene la lista de objetos
                var datos = response.d;
                var contenidoTXT = "";


                // recorrer todas las filas
                datos.forEach(function (fila) {
                    for (var columna in fila) {
                        var valor = fila[columna];
                        if (valor == null) {
                            contenidoTXT += "NULL" + separador;
                        }
                        else if (typeof valor === "number") {
                            contenidoTXT += valor + separador;
                        }
                        else {
                            if (valor.includes("Date(")) {
                                var tiempoMili = parseInt(valor.match(/\(([^)]+)\)/)[1]);
                                var fecha = new Date(tiempoMili);
                                contenidoTXT += fecha.toISOString() + separador;
                            }
                            else {
                                contenidoTXT += valor + separador;
                            }
                        }
                    }
                    contenidoTXT = contenidoTXT.slice(0, -1);
                    contenidoTXT += "\n"
                });
                generarTXT(contenidoTXT);
            },
            error: function (err) {
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Error al hacer la consulta con la base de datos.") %>');
                $('[id$=backgroundElement], [id$=spinner]').hide();
                console.log("Error:", err);
            }
        });
    }

    function generarTXT(contenido) {
        $.ajax({
            type: "POST",
            url: "CreaDato.aspx/generarComprimirTXT",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ contenido: contenido, nombreTabla: tablaSelec}),
            dataType: "json",
            success: function (response) {

                // Redirige al archivo generado
                window.location = response.d.replace("~", "");

                $("#informar").text("El SQL se genero correctamente").css("color", "green");
                $('[id$=backgroundElement], [id$=spinner]').hide();

                $().toastmessage('showToast', {
                    text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado.") %>',
                      sticky: false,
                      position: 'top-right',
                      type: 'success'
                  });
            },
            error: function (err) {
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Error al generar TXT.") %>');
                $('[id$=backgroundElement], [id$=spinner]').hide();
                console.log("Error:", err);
            }
        });
    }

    function Get_Excel() {
        var tabla = tablaSelec;
        var select = $("#selectTextArea").val();
        var where = $("#whereTextArea").val();
        var contenido = $("#personTextArea").val();

        var parametros = {
            tabla: tabla,
            select: select,
            where: where,
            contenido: contenido
        };

        document.getElementById('<%= hdParametros.ClientID %>').value =
        JSON.stringify(parametros);

        document.getElementById('<%= btnDescargarExcel.ClientID %>').click();
        $('[id$=backgroundElement], [id$=spinner]').hide();
    }
</script>
</asp:Content>