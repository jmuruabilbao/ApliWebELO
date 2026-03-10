<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master" CodeFile="CreaInsert.aspx.cs" Inherits="Asp_CreaInsert" %>
<%@ MasterType VirtualPath="~/inc/Core.master" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="Main">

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
#contenedorInsert {
    background: white;
    padding: 20px;
    height: 450px;
    width: 350px;
    border-radius: 16px;
    box-shadow: 0 8px 20px rgba(0, 0, 0, 0.08);
    display: flex;
    flex-direction: column;
}

#contenedorInsert {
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
#whereTextArea {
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

#whereTextArea:focus {
    border-color: #3b82f6;
    box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.2);
}

/* ====== BOTON LIMPIAR ====== */
#limpiar {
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

#limpiar:hover {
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

</style>
 
    <div id="divider"></div>
    <div id="contenedorPrincipal">
        <div id="contenedorTablas">
            <button id="btnCargar">Cargar</button>
            <div id="ddlTablas"></div>
        </div>
        <div id="contenedorInsert">
            <textarea id="whereTextArea"></textarea>
            <button id="limpiar">Limpiar</button>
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
            $("#whereTextArea").val("");
        });

        $("#limpiar").click(function (e) {
            e.preventDefault();
            $("#whereTextArea").val("");
        });

        $("#generarSQL").click(function (e) {
            e.preventDefault();
            var contenido = $("#whereTextArea").val();

            if (tablaSelec == "") {
                $("#informar").text("Selecciona un campo").css("color", "blue");
            } else {
                $('[id$=backgroundElement], [id$=spinner]').show();
                whereSeleccionado(contenido);
            }
            
        });

        $(document).on("click", ".textoTabla", function () {
            var texto = $(this);
            var contenedor = texto.parent();
            var nombreTabla = contenedor.data("value");
            var extendido = texto.attr("extendido") === "true";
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

                contenidoInsert += "SET IDENTITY_INSERT " + tablaSelec + " ON\n";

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
                        else if (typeof valor === "number") {
                            contenidoInsert += valor + ", ";
                        }
                        else {
                            if (valor.includes("Date(")) {
                                var tiempoMili = parseInt(valor.match(/\(([^)]+)\)/)[1]);
                                var fecha = new Date(tiempoMili);
                                contenidoInsert += "CAST(N'" + fecha.toISOString() + "' AS DateTime), ";
                            } else {
                                contenidoInsert += "'" + valor + "', ";
                            }
                            
                        }
                    }
                    contenidoInsert = contenidoInsert.slice(0, -2);
                    contenidoInsert += ");\n";
                });
                contenidoInsert += "SET IDENTITY_INSERT " + tablaSelec + " OFF";
                generarSQL(contenidoInsert, deletear);
            },
            error: function (err) {
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No tienes permisos de acceso.") %>');
                $('[id$=backgroundElement], [id$=spinner]').hide();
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
                $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "No tienes permisos de acceso.") %>');
                $('[id$=backgroundElement], [id$=spinner]').hide();
                console.log("Error:", err);
            }
        });
    }
</script>
</asp:Content>