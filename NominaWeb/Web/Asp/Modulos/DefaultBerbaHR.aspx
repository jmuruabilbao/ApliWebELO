<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DefaultBerbaHR.aspx.cs" Inherits="_DefaultBerbaHR" %>

<!DOCTYPE html>
<html>
<head>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link rel="shortcut icon" type="image/x-icon" href="/images/logos/<%= ConfigurationManager.AppSettings["DefaultFavicon"] %>" />

    <title>Berba HR</title>

    <link rel="stylesheet" href="../../css/maier/bootstrap.min.css" />

    <script type="text/javascript" src="../../../js/jquery-3.1.1.min.js"></script>
    <script type="text/javascript" src="../../js/maier/tether.min.js"></script>
    <script type="text/javascript" src="../../js/maier/bootstrap.min.js"></script>

    <%--<link rel="stylesheet" href="../../css/maier/material-components-web.min.css" />--%>

    <!--Toaster-->
    <link rel="stylesheet" href="../../../css/toastr.min.css" />
    <script type="text/javascript" src="../../../js/inspiniaPlugins/toastr/toastr.min.js"></script>


    <style>
        body {
            color: #3A3A3A;
        }

        :root {
            --mdc-theme-primary: <%= ConfigurationManager.AppSettings["DefaultColorTexto"] %>;
        }

        .LeftColumn {
            background-color: #F6FAFC;
            min-height: 100%; /* Fallback for browsers do NOT support vh unit */
            min-height: 100vh; /* These two lines are counted as one :-)     */
        }

        .RightColumn {
            /*background-color: #FCFDFD;*/
            background-color: #999999;
            background: url('/images/logos/<%= ConfigurationManager.AppSettings["DefaultDerecha"] %>');
            background-size: 100%;
            background-position: center;
            background-repeat: no-repeat;
            min-height: 100%; /* Fallback for browsers do NOT support vh unit */
            min-height: 100vh; /* These two lines are counted as one :-)     */
            /*padding-top: 7vh;*/
            color: #F6FAFC;
            text-align: center;
            padding: 0px !important;
            margin: 0px !important;
        }

            .RightColumn h1, .RightColumn h2 {
                font-weight: bold;
            }

        .btnYellow {
            background-color: #F9BB39;
            background-color: var(--mdc-theme-primary,#F9BB39);
            border-color: var(--mdc-theme-primary,#F9BB39);
            color: #F6FAFC;
        }

        .login {
            text-align: left;
            width: 70%;
            margin: 0 auto;
        }

        .LeftColumn {
            text-align: center;
        }

            .LeftColumn a {
                color: #3A3A3A !important;
            }

        .InvCode {
            border: 0;
            outline: 0;
            background: transparent;
            border-bottom: 1px solid var(--mdc-theme-primary,#F9BB39);
        }

        .derechos {
            color: #888888;
            font-size: 10px;
            font-style: italic;
        }

        .mdc-form-field {
            font-size: 1rem;
        }

        /*Cambios Maier*/
        .btnMaier {
            background-color: var(--mdc-theme-primary,#F9BB39);
            border-color: var(--mdc-theme-primary,#F9BB39);
            color: #F6FAFC;
            cursor: pointer;
        }

        #i_slctipo {
            padding: 10px 20px;
            background-color: #000000;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            appearance: none; /* quita el estilo por defecto del navegador */
            -webkit-appearance: none;
            -moz-appearance: none;
            text-align: center;
        }

        /* Opcional: si quieres que se vea bien en todos los navegadores */
        .select-style {
            position: relative;
            display: inline-block;
        }

            .select-style::after {
                content: "▼"; /* flecha personalizada */
                position: absolute;
                right: 15px;
                top: 50%;
                transform: translateY(-50%);
                pointer-events: none;
                color: white;
            }
    </style>
</head>

<body style="background-color: #fefefe;">

    <form id="form1" runat="server">
        <div class="container-fluid" style="height: 100vh !important;">
            <div class="row">
                <div class="col-lg-4 col-sm-12 LeftColumn ">
                    <%--<img src="/images/BerbaHR.svg" style="margin: 10vh 0;" />--%>
                    <h2 style="padding-top: 10vh; padding-bottom: 7vh; color: var(--mdc-theme-primary,#F9BB39); font-weight: bold; text-indent: 5%;"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "DEFAULT_LITERAL")%></h2>

                    <%--<img alt="Maier" src="../../images/logos/retortillo.png" class="img-fluid" style="padding-bottom:10vh; width:60%;"/>--%>
                    <asp:Panel ID="login" CssClass="login" runat="server" DefaultButton="btEntrarMain">

                        <% if (Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == "135" || Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == "129")
                            { %>
                        <img src='/images/logos/<%= ConfigurationManager.AppSettings["DefaultIzquierda"] %>' style="width: 100%; margin: 1vh 0;" />
                        <%}
                            else
                            { %>
                        <% if (Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == "124")
                            { %>
                                <img src='/images/logos/<%= ConfigurationManager.AppSettings["DefaultIzquierda"] %>' style="width: 40%; margin: 1vh 0; align-content:center; margin-left:180px; !important;"/>
                        <%}
                            else
                            { %>

                        <% if (Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DefaultIzquierda"].ToString()) == "-1")
                            { %>
                        <% }
                            else
                            { %>
                        <% if (Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["DefaultIzquierda"].ToString()) != "")
                            { %>
                        <img src='/images/logos/<%= ConfigurationManager.AppSettings["DefaultIzquierda"] %>' style="width: 100%; margin: 5vh 0;" />
                        <% }
                            else
                            { %>
                        <img src="/images/imginstalacion/Default.svg" style="margin: 10vh 0;" />
                        <%} %>
                        <%} %>
                        <%} %>
                        <%} %>


                        <%-- ANTIGUO LOGIN/PASSWORD CON MATERIAL DESIGN COMPONENTS QUE ERA LENTO COMO UN DEMONIO
                        <%if (_InstID != 141)
                            { %>
                        <div class="mdc-form-field" style="width: 100%">
                            <div class="mdc-textfield" data-mdc-auto-init="MDCTextfield" style="width: 100%;">
                                <asp:TextBox ID="TxLoginMain" runat="server" CssClass="mdc-textfield__input"></asp:TextBox>
                                <label for="firstname" class="mdc-textfield__label">
                                    <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Usuario")%>
                                </label>
                            </div>
                        </div>

                        <div class="mdc-form-field" style="width: 100%">
                            <div class="mdc-textfield" data-mdc-auto-init="MDCTextfield" style="width: 100%;">
                                <asp:TextBox ID="TxPassMain" runat="server" TextMode="Password" CssClass="mdc-textfield__input"></asp:TextBox>
                                <label for="firstname" class="mdc-textfield__label">
                                    <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Contraseña")%>
                                </label>

                            </div>
                        </div>
                        <%} %>--%>

                        <%-- MENU ACCESO MODIFICADO SIN MATERIAL DESIGN--%>
                        <%if (_InstID > 0)
                            { %>
                        <div style="margin-bottom: 15px; width: 100%;">
                            <label for="<%= TxLoginMain141.ClientID %>" style="display: block; margin-bottom: 5px; font-family: sans-serif;">
                                <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Usuario")%>
                            </label>
                            <asp:TextBox ID="TxLoginMain141" runat="server"
                                Style="display: block; width: 100%; padding: 8px; box-sizing: border-box; border: 1px solid #ccc; border-radius: 4px;">
                            </asp:TextBox>
                        </div>

                        <div style="margin-bottom: 15px; width: 100%;">
                            <label for="<%= TxPassMain141.ClientID %>" style="display: block; margin-bottom: 5px; font-family: sans-serif;">
                                <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Contraseña")%>
                            </label>
                            <asp:TextBox ID="TxPassMain141" runat="server" TextMode="Password"
                                Style="display: block; width: 100%; padding: 8px; box-sizing: border-box; border: 1px solid #ccc; border-radius: 4px;">
                            </asp:TextBox>
                        </div>
                        <%} %>

                        <div class="align-content-md-center">
                            <div class="col-sm-12 text-center m-1">
                                <a id="Reestablecer" href="#" class="d-block" style="color: var(--mdc-theme-primary,#F9BB39) !important"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer contraseña")%></a>
                            </div>
                        </div>

                        <asp:Button ID="BtEntrarMain" runat="server" Text="Log in" OnClick="BtEntrarMain_Click" CssClass="btn btn-block btnMaier" Style="margin: 40px auto; height: 50px; width: 40%; cursor: pointer;" />

                        <%--<div class="align-content-md-center" style="display: none">--%>
                        <div class="align-content-md-center">
                            <div class="col-sm-12 text-center m-1">
                                <select id="i_slctipo" runat="server">
                                </select>
                            </div>
                        </div>
                        <div style="width: 100%; font-weight: bold; font-size: 24px;">
                            <%=_Msg%>
                        </div>
                    </asp:Panel>

                    <%--<div class="row">
                        <div class="col-sm-12">
                            <a href="http://www.maier.es/es/" target="_blank">Contactar Maier</a>
                        </div>
                    </div>--%>

                    <%--  <div class="row">
                        <div class="col-sm-12">
                            <div class="mdc-form-field" style="width: 9em; margin: 40px auto;">
                                <div class="mdc-textfield" data-mdc-auto-init="MDCTextfield">
                                    <input id="firstname" type="text" class="mdc-textfield__input" placeholder="Código invitación">
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-8" style="margin: 0px auto;">
                            <p class="derechos">1987 -
                                <script>document.write(new Date().getFullYear())</script>
                                Todos los Derechos Reservados. Berba HR es una marca registrada. Privacidad &amp; Condiciones.</p>
                        </div>
                    </div>--%>
                </div>
                <div class="hidden-sm-down col-lg-8 RightColumn">
                    <%if (_InstID == 129)
                        { %>
                    <div class="enlaces" style="text-align: right; padding-right: 10px;">
                        <a href="?lan=EU">
                            <img src="/images/core/t_idioma/eu.png" alt="Euskera" width="18" height="12" /></a>
                        <a href="?lan=CA">
                            <img src="/images/core/t_idioma/ca.png" alt="Catalán" width="18" height="12" /></a>
                        <a href="?lan=ES">
                            <img src="/images/core/t_idioma/es.png" alt="Español" width="18" height="12" /></a>
                        <a href="/Asp/Modulos/Portal/Buzon.aspx">
                            <img src="/images/comments.png" alt="Español" width="18" height="12" /></a>
                    </div>
                    <%} %>
                    <%if (_InstID == 139)
                        { %>
                    <div class="enlaces" style="text-align: right; padding-right: 10px;">
                        <a href="?lan=EU">
                            <img src="/images/core/t_idioma/eu.png" alt="Euskera" width="18" height="12" /></a>
                        <a href="?lan=ES">
                            <img src="/images/core/t_idioma/es.png" alt="Español" width="18" height="12" /></a>
                    </div>
                    <%} %>
                    <div class="container-fluid p-0 <%--h-100--%>">
                        <%--<%if (_InstID == 133)
                            { %>
                                <video style="width: 100%; height: 100%" autoplay muted>
                                    <source src="../../images/Irizar.mp4" type="video/mp4">
                                    <source src="../../images/Irizar.ogg" type="video/ogg">
                                </video>
                        <%} %>--%>


                        <%--<div id="carouselExampleControls" class="carousel slide h-100" data-ride="carousel">
                            <div class="carousel-inner h-100" role="listbox">
                                <div class="carousel-item active h-100">
                                   -- <div class="d-flex align-items-center justify-content-center min-vh-100">--
                                    <div class="d-flex align-items-center justify-content-center ">
                                        <img class="img-fluid" src="../../images/logos/car-home1-2.jpg" alt="First slide" style="height:100vh;">
                                        <div class="carousel-caption d-none d-md-block">
                                            <h2 style="position: relative; top: -5rem; background-color: rgba(0,0,0,0.3); font-weight: bold; padding-top: 0.5em; padding-bottom: 0.5em;">El lugar donde los coches aprenden a sonreír
                                            </h2>
                                        </div>
                                    </div>
                                </div>
                                <div class="carousel-item h-100">
                                    <div class="d-flex align-items-center justify-content-center">
                                        <img class="img-fluid" src="../../images/logos/home2.jpg" alt="Second slide" style="height:100vh;">
                                        <div class="carousel-caption d-none d-md-block">
                                            <h2 style="position: relative; top: -5rem; background-color: rgba(0,0,0,0.3); font-weight: bold; padding-top: 0.5em; padding-bottom: 0.5em;">Líderes en componentes estéticos y funcionales
                                            </h2>
                                        </div>
                                    </div>
                                </div>
                                <div class="carousel-item h-100">
                                    <div class="d-flex align-items-center justify-content-center">
                                        <img class="img-fluid" src="../../images/logos/home-3.jpg" alt="Third slide" style="height:100vh;">
                                        <div class="carousel-caption d-none d-md-block">
                                            <h2 style="position: relative; top: -5rem; background-color: rgba(0,0,0,0.3); font-weight: bold; padding-top: 0.5em; padding-bottom: 0.5em;">Inyección de productos técnicos para la industria del automóvil
                                            </h2>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </div>
        </div>
        <%--<asp:Literal ID="litScript" runat="server"></asp:Literal>--%>
    </form>

    <div id="modalPass" class="modal fade">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header text-white text-center" style="padding: 10px !important; background-color: #003366; text-align: center !important;">
                    <h5 class="text-center" style="text-align: center !important;"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer contraseña")%></h5>
                </div>
                <div class="modal-body">
                    <div class="form-group row">
                        <label class="col-lg-12"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Usuario")%></label>
                        <br />
                        <div class="col-lg-12">
                            <input id="i_usuario" type="text" class="form-control" style="border: 1px solid #E5E6E7 !important;" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button class="btn btnMaier" id="btnReestablecer"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer")%></button>
                    <button class="btn btnMaier" id="btnCerrar"><%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cerrar")%></button>
                </div>
            </div>
        </div>
    </div>


    <%--<script src="https://unpkg.com/material-components-web@0.24.0/dist/material-components-web.min.js"></script>    --%>
    <%--<script src="../../../css/assets/js/material-components-web-24.0.min.js"> </script>--%>

    <script>
        //window.mdc.autoInit();

        $('#carouselExampleSlidesOnly').carousel({
            interval: 700
        });

        $(document).ready(function () {
            //CargarBBDDBerba();

            toastr.options = {
                "closeButton": false,
                "debug": false,
                "progressBar": true,
                "preventDuplicates": false,
                "positionClass": "toast-top-full-width",
                "onclick": null,
                "showDuration": "400",
                "hideDuration": "1000",
                "timeOut": "7000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }

            $('#i_usuario').keypress(function (e) {
                if (e.keyCode == 13) {
                    $('#btnReestablecer').click();
                }
            });

            $('#TxPassMain').keypress(function (e) {
                if (e.keyCode == 13) {
                    e.preventDefault();
                    $('#BtEntrarMain').click();
                }
            })

            $('#Reestablecer').click(function (e) {
                e.preventDefault();
                $('#modalPass').modal("show");
            });

            $('#btnCerrar').click(function (e) {
                $('#modalPass').modal("hide");
            });

            $('#modalPass').on('hidden.bs.modal', function (e) {
                $('#i_usuario').text("");
                $('#i_usuario').val("");
            });

            $('#btnReestablecer').click(function (e) {

                var _seguir = true;

                var User = $('#i_usuario').val();
                if (User.length == 0) {
                    _seguir = false;
                }

                if (_seguir) {

                    $('#btnReestablecer').prop('disabled', true);

                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "DefaultBerbaHR.aspx/ReestablecerPW",
                        data: "{Usuario:'" + $('#i_usuario').val() + "'}",
                        dataType: "json",
                        success: function (response) {

                            // $().toastmessage('removeToast', toastObject);

                            if (response.d.length != "") {
                                //$().toastmessage('showErrorToast', response.d);
                                toastr.error(response.d, '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Error") %>')
                            } else {
                                <%--$().toastmessage('showToast', {
                                    text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado. Revise su Email.") %>',
                                    sticky: false,
                                    position: 'top-right',
                                    type: 'success'
                                });--%>
                                toastr.success('<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Revise su email") %>', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado") %>')
                                $('#modalPass').modal("hide");
                            }

                            $('#btnReestablecer').prop('disabled', false);
                        },
                        error: function (e) {
                            //$().toastmessage('removeToast', toastObject);
                            $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Error durante el proceso") %>');
                            $('#btnReestablecer').prop('disabled', false);
                        }
                    });
                }

            });

            $('[id$=i_slctipo]').change(function () {
                var e3 = $('#i_slctipo option:selected').val();
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "DefaultBerbaHR.aspx/ActualizarConfiguracion",
                    data: "{Id:'" + e3 + "'}",
                    dataType: "json",
                    success: function (response) {
                    },
                    error: function (a) {
                        console.log("Se ha producido un error durante el calculo total. Inténtelo de nuevo más tarde.");
                    }
                });
            });


        <%--    $('[id$=ImgAtras]').hide();
         //   load_Eventos();

            if ($('[id$=loginCorrecto]').text() == "-999") {
                //$('#loginCP').click();
                $('#divAlert').fadeIn("slow");

                setTimeout(function () {
                    $('#divAlert').fadeOut("slow");
                }, 1500);
            }


            $(document).keyup(function (e) {
                if (e.keyCode == 13) {
                    //$('[id$=btDestino]').click();
                }
            });

            if ('<%= ConfigurationManager.AppSettings["DefaultImagen"] %>' != '') {
                $('body').attr('style', 'background-image:none !important');
                $('#imgLogo').prop('src', '<%= ConfigurationManager.AppSettings["DefaultImagen"] %>').show();
                $('html').css('background-color', '<%= ConfigurationManager.AppSettings["DefaultImagenColorFondo"] %>');
            }

            if ('<%= ConfigurationManager.AppSettings["DefaultSoloCP"] %>' == 'N') {
                $('.primeraLinea').removeClass('hidden');
            }--%>






                <%--$("#divDialogo").dialog({
                    resizable: false,
                    height: "auto",
                    width: 400,
                    modal: true,
                    title: 'Reestablecer contraseña',
                    buttons: [{
                        text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer") %>",
                        id: 'btnReestablecer',
                        click: function () {
                            var _seguir = true;

                            var User = $('#i_usuario').val();
                            if (User.length == 0) {
                                _seguir = false;
                            }

                            if (_seguir) {
                                $('#btnReestablecer').prop('disabled', true);

                                $.ajax({
                                    type: "POST",
                                    contentType: "application/json; charset=utf-8",
                                    url: "Default.aspx/ReestablecerPW",
                                    data: "{Usuario:'" + $('#i_usuario').val() + "'}",
                                    dataType: "json",
                                    success: function (response) {

                                        //$().toastmessage('removeToast', toastObject);

                                        if (response.d.length != "") {
                                            $().toastmessage('showErrorToast', response.d);
                                        } else {
                                            $().toastmessage('showToast', {
                                                text: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado. Revise su Email.") %>',
                                                sticky: false,
                                                position: 'top-right',
                                                type: 'success'
                                            });
                                            $('#divDialogo').dialog("close");
                                        }

                                        $('#btnReestablecer').prop('disabled', false);
                                    },
                                    error: function (e) {
                                        //$().toastmessage('removeToast', toastObject);
                                        $().toastmessage('showErrorToast', "Error durante el proceso");
                                        $('#btnReestablecer').prop('disabled', false);
                                    }
                                });
                            }
                        }
                    }, {
                            text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Cerrar") %>",
                            click: function () {
                                $(this).dialog("close");
                            }
                    }]
                });
            });--%>
        });

        console.log('<%=HttpContext.Current.Request.UserHostAddress%>');

        function CargarBBDDBerba() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "DefaultBerbaHR.aspx/CargaBerba",
                data: "{}",
                dataType: "json",
                success: function (response) {
                    $('#i_slctipo').append('<option value="-1">Elija</option>');
                    for (var i = 0; i < response.d.length; i++) {
                        $('#i_slctipo').append('<option value="' + response.d[i].Codigo + '">' + response.d[i].Nombre + '</option>');
                    }
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "DefaultBerbaHR.aspx/Posicion",
                        dataType: "json",
                        success: function (response) {
                            var valor = response.d; // el carácter devuelto desde el servidor
                            $('#i_slctipo').val(valor);
                        },
                        error: function () {
                            console.log("Error al obtener posición.");
                        }
                    });
                    $('#i_slctipo').show();
                },
                error: function () {
                    console.log("Error al cargar BBDD.");
                }
            });
        }

    </script>
</body>
</html>
