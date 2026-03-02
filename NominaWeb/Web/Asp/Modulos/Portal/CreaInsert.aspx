<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master" CodeFile="CreaInsert.aspx.cs" Inherits="Asp_CreaInsert" %>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="Main">

<style>

    #divider {
        height: 100px;
    }

    #contenedorPrincipal{
        display: flex;
        justify-content: space-around;
    }

    #contenedorTablas, #contenedorInsert{
        padding: 10px;
        height: 425px;
        width: 300px;
        border: 1px solid black;
        border-radius: 10px;
    }

    #ddlTablas{
        margin: 10px;
        height: 400px;
        overflow-y: auto;
    }

    .itemTabla{
        background: lightgrey;
        border: 1px solid black;
        border-collapse: collapse;
        padding: 5px;
        display: block;
    }

    .textoTabla{
        padding: 10px;
        margin: 0 0 2px 0;
    }

    .textoTabla:hover{
        background: grey;
        cursor: pointer;
    }

    .itemCampo{
        background: #f0f0f0;
        border: 1px solid black;
        border-collapse: collapse;
        padding: 2px;
        display: block;
    }

    .itemCampo:hover{
        background: grey;
        cursor: pointer;
    }

    #whereTextArea{
        width: 100%;
        height: 100%;
        resize: none;
    }

    #generar {
        margin-left: 65%;
    }

</style>
 
    <div id="divider"></div>
    <div id="contenedorPrincipal">
        <div id="contenedorTablas">
            <button id="btnCargar">Cargar</button>
            <div id="ddlTablas"></div>
        </div>
        <div id="contenedorInsert">
            <textarea id="whereTextArea"></textarea>
        </div>
    </div>
    <div id="generar">
        <label for="deleteCheckbox">Incluir delete?</label>
        <input type="checkbox" id="deleteCheckbox" name="deleteCheckbox"/><br />
        <button id="generarSQL">Generar SQL</button>
        <p id="informar"></p>
    </div>

<script type="text/javascript">

    var tablaSelec = "";

    $(document).ready(function () {

        $("#btnCargar").click(function (e) {
            e.preventDefault();
            cargarTablas();
        });

        $("#generarSQL").click(function (e) {
            e.preventDefault();
            var contenido = $("#whereTextArea").val();

            if (tablaSelec == "") {
                $("#informar").text("Selecciona un campo").css("color", "blue");
            } else {
                whereSeleccionado(contenido);
            }
            
        });

        $(document).on("click", ".textoTabla", function () {
            var texto = $(this);
            var contenedor = texto.parent();
            var nombreTabla = contenedor.data("value");
            var extendido = texto.attr("extendido") === "true";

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

            if (tablaSelec != "" && tablaSelec != tablaActual) {
                $("#whereTextArea").val("");
            }

            var current = $("#whereTextArea").val(); // obtener valor actual
            if (current === "") {
                $("#whereTextArea").val(campo + " = '" + tipo + "'");
            } else {
                $("#whereTextArea").val(current + " AND " + campo + " = '" + tipo + "'");
            }

            tablaSelec = tablaActual;
        });

    });

    function cargarTablas() {
        $.ajax({
            type: "POST",
            url: "CreaInsert.aspx/loadTables",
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
            url: "CreaInsert.aspx/loadCamposByTablas",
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

    function whereSeleccionado(where) {
        $.ajax({
            type: "POST",
            url: "CreaInsert.aspx/whereSeleccionado",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ nombreTabla: tablaSelec, where: where }),
            dataType: "json",
            success: function (response) {
                // response.d contiene la lista de objetos
                var datos = response.d;
                var contenidoInsert = "";
                var deletear = $("#deleteCheckbox").is(":checked");

                console.log(datos);

                // recorrer todas las filas
                datos.forEach(function (fila) {
                    contenidoInsert += "INSERT INTO " + tablaSelec + " (";
                    for (var columna in fila) {
                        contenidoInsert += columna + ", ";
                    }
                    contenidoInsert = contenidoInsert.slice(0, -2);
                    contenidoInsert += ") VALUES ("
                    for (var columna in fila) {

                        var valor = fila[columna];

                        if (valor == null) {
                            contenidoInsert += "NULL, ";
                        }
                        else if (typeof valor === "number" || !isNaN(valor)) {
                            if (valor == "") {
                                contenidoInsert += "'', ";
                            } else {
                                contenidoInsert += valor + ", ";
                            }
                            
                        }
                        else {
                            contenidoInsert += "'" + valor + "', ";
                        }
                    }
                    contenidoInsert = contenidoInsert.slice(0, -2);
                    contenidoInsert += ");\n";
                });
                console.log("Contenido Insert:\n" + contenidoInsert);
                generarSQL(contenidoInsert, deletear);
            },
            error: function (err) {
                console.log("Error:", err);
            }
        });
    }

    function generarSQL(contenido, deletear) {
        $.ajax({
            type: "POST",
            url: "CreaInsert.aspx/generarComprimirSQL",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ contenido: contenido, nombreTabla: tablaSelec, delete: deletear }),
            dataType: "json",
            success: function (response) {
                $("#informar").text("El SQL se genero correctamente").css("color", "green");
            },
            error: function (err) {
                console.log("Error:", err);
            }
        });
    }
</script>
</asp:Content>