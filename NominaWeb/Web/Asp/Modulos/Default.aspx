<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/inc/Core.master"
    CodeFile="Default.aspx.cs" CodeFileBaseClass="CoreAspBase" Inherits="_Default" %>

<%@ MasterType VirtualPath="~/inc/Core.master" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainNoUpdate">
    <meta name="viewport" content="width=device-width, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no">
    <script type="text/javascript" src="/js/modernizr.custom.js"></script>
    <link rel="stylesheet" type="text/css" href="/css/component.css" />
    <script>
        $('.button-default').hide();

        function load_Eventos() {

            // Create two variables with names of months and days of the week in the array
            var monthNames = ["<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Enero")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Febrero")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Marzo")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Abril")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mayo")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Junio")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Julio")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Agosto")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Septiembre")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Octubre")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Noviembre")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Diciembre")%>"];
            var dayNames = ["<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Domingo")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Lunes")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Martes")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Miércoles")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Jueves")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Viernes")%>", "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sábado")%>"]

            //var monthNamesEus = ["Urtarilaren", "Otsailaren", "Martxoaren", "Apirilaren", "Maiatzaren", "Ekainaren", "Uztailaren", "Abustuaren", "Irailaren", "Urriaren", "Azaroaren", "Abenduaren"];
            //var dayNamesEus = ["Igandea", "Astelehena", "Asteartea", "Asteazkena", "Osteguan", "Ostirala", "Larunbata"]

            // Create an object newDate()
            var newDate = new Date();
            // Retrieve the current date from the Date object
            newDate.setDate(newDate.getDate());
            // At the output of the day, date, month and year

            var seconds = newDate.getSeconds();
            var minutes = newDate.getMinutes();
            var hours = newDate.getHours();
            $("#sec").html((seconds < 10 ? "0" : "") + seconds);
            $("#min").html((minutes < 10 ? "0" : "") + minutes);
            $("#hours").html((hours < 10 ? "0" : "") + hours);

            <% if (Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == 124) { %>
                  $('#Date').html(newDate.getFullYear() + "eko " + monthNames[newDate.getMonth()] + 'ren ' + newDate.getDate() + 'a ' + dayNames[newDate.getDay()]);
            <% } else { %>
                  $('#Date').html(dayNames[newDate.getDay()] + " " + newDate.getDate() + ' de ' + monthNames[newDate.getMonth()] + ' ' + newDate.getFullYear());
            <%} %>

            setInterval(function () {
                // Create an object newDate () and extract the second of the current time
                var seconds = new Date().getSeconds();
                // Add a leading zero to the value of seconds
                $("#sec").html((seconds < 10 ? "0" : "") + seconds);
            }, 1000);

            setInterval(function () {
                // Create an object newDate () and extract the minutes of the current time
                var minutes = new Date().getMinutes();
                // Add a leading zero to the minutes
                $("#min").html((minutes < 10 ? "0" : "") + minutes);
            }, 1000);

            setInterval(function () {
                // Create an object newDate () and extract the clock from the current time
                var hours = new Date().getHours();
                // Add a leading zero to the value of hours
                $("#hours").html((hours < 10 ? "0" : "") + hours);
            }, 1000);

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

            Tools.eraseCookie("MenuCP");
            Tools.eraseCookie("MenuPortal");

            $('[id$=spinner]').css("top", "none");
            $('[id$=spinner]').css("bottom", "85%!important");

            $('.LbCancelar').val($('[id$=LbCancelar]').text());

            $('.LbCancelar').click(function () {
                $('.login').fadeOut("fast");
            });

            //$('#loginNO').click(function () {
            //    $('.login').fadeIn("slow", function () {
            //        Destino = "NO";
            //        $('[id$=TxLoginMain]').focus();
            //    });
            //});

            $('[id$=btDestino]').click(function () {
                $('[id$=BtEntrarMain]').click();
            });

            $('#loginCP').click(function () {
                $('.login').fadeIn("slow", function () {
                    $('[id$=TxLoginMain]').focus();
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "Default.aspx/DefinirDestino",
                        data: "{Destino:'CP'}",
                        dataType: "json"
                    });
                });
            });

            $('#loginRH').click(function () {
                $('.login').fadeIn("slow", function () {
                    $('[id$=TxLoginMain]').focus();
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "Default.aspx/DefinirDestino",
                        data: "{Destino:'RH'}",
                        dataType: "json"
                    });
                });
            });

        }

    </script>

    <style>
        .login
        {
            background: black url("/images/menu/SLIGA_LogOut.png") no-repeat scroll -65px -28px;
            color: White;
            border-radius: 10px;
            border: 1px solid white;
            margin: 10px auto;
            padding: 20px 20px 10px;
            position: absolute;
            top: 24%;
            left: 35%;
            width: 410px;
            font-size: 16px;
            display: none;
        }
        .login p {
            margin: 0 0 8px;
            text-align: right;
        }
        input[type="text"], input[type="password"]
        {
            background: none repeat scroll 0 0 white;
            color: black;
            height: 34px;
            padding: 0 10px;
            display: inline-block;
            font-size: 15px;
        }
        .login input[type="text"], .login input[type="password"] {
            width: 184px;
            margin: 0;
        }
        .login p span:not(.lblAceptar) {
            display: inline-block;
            width: 100px;	
            text-align: left;
        }
        input[type="submit"], input[type="button"], .lblAceptar
        {
            background: black;
            border: 1px solid white;
            border-radius: 5px;
            color: White;
            padding: 0.4em 1em;
            font-size: 17px;
            cursor: pointer;
        }
        .logocabecera
        {
            float: right;	
        }
        
	    
	    .nav > ul > li {
            margin: 0 2.5em;
        }
        .nav a{
        	cursor: pointer;
        }
        .icon + span {
            margin-bottom: 0.4em;
        }
        
        .clock {
          width:auto;
        }

        #Date {
            font-size:36px;
            text-align:center;
        }

        .ulFecha {
            margin:0 auto;
            padding:0px;
            list-style:none;
            text-align:center;
        }

        .ulFecha li {
            display:inline;
            font-size:10em;
            text-align:center;
        }

        .tdEnlace{
            text-align: center;
        }
            .tdEnlace a{
                color: blue;
            }
            .tdEnlace a:hover{
                text-decoration: underline;
                color: blue;
            }

        @-webkit-keyframes mymove {
            0% {opacity:1.0; text-shadow:0 0 20px #00c6ff;}
            50% {opacity:0; text-shadow:none; }
            100% {opacity:1.0; text-shadow:0 0 20px #00c6ff; }    
        }

        @-moz-keyframes mymove {
            0% {opacity:1.0; text-shadow:0 0 20px #00c6ff;}
            50% {opacity:0; text-shadow:none; }
            100% {opacity:1.0; text-shadow:0 0 20px #00c6ff; }    
        }
    
        .nav li:nth-child(5n+1) > ul, .nav > ul > li:nth-child(5n+1){background-color: MediumVioletRed; box-shadow: 0 0 3px 1px MediumVioletRed;}
        .nav li:nth-child(5n+2) > ul, .nav > ul > li:nth-child(5n+2){background-color: CornflowerBlue;  box-shadow: 0 0 3px 1px CornflowerBlue;}
        .nav li:nth-child(5n+3) > ul, .nav > ul > li:nth-child(5n+3){background-color: Tomato;          box-shadow: 0 0 3px 1px Tomato;}
        #menu2 li:nth-child(1) > ul, #menu2 > ul > li:nth-child(1)  {background-color: MediumSeaGreen;  box-shadow: 0 0 3px 1px MediumSeaGreen;}

        #divAlert{
            display: none;
            bottom: 100px;
            position: fixed;
            list-style-type: none;
            left: 50%;
            padding: 20px;
            color: rgba(255, 255, 255, 0.85);
            background: rgba(0, 0, 0, 0.85) none repeat scroll 0% 0%;
            transform: translate(-50%, 0px);
            font-size: 20px;
            font-weight: bold;
        }
    </style>
    <%--<div id="cabecera">
        <span class="textocabecera">Portal empleado</span>
        <img src="../../images/empresa.png" class="logocabecera">
    </div>--%>
    <div class="clear">
    </div>
    <table style="margin: 0 auto;">
         <%--******* ******* ******* BORRAR SI SOLO TIENE CP ******* ******* ******* 
        <tr class="primeraLinea">
            <td>
		        <nav id="menu" class="nav" style="width: 100%;">					
			        <ul>
				        <li id="loginNO">
				            <a>
					            <span class="icon">
						            <i><img src="/images/menu/SLIGA_Noticias.png" /></i>
					            </span>
					            <span>Nómina</span>
					        </a>
				        </li>
				        <li>
				            
                            <a href="FicharDT.aspx">  
					            <span class="icon"> 
						            <i><img src="/images/menu/SLIGA_Tarjeta.png" /></i>
					            </span>
					            <span>Fichar</span>
					        </a>
				        </li>
				        <li id="loginRH">
				            <a>
					            <span class="icon">
						            <i><img src="/images/menu/SLIGA_Personales.png" /></i>
					            </span>
					            <span>Portal</span>
					        </a>
				        </li>
			        </ul>
		        </nav>
		    </td>
		</tr>
           ******* ******* *******  BORRAR SI SOLO TIENE CP ******* ******* *******  --%>
		<tr>
		    <td>
		        <nav id="menu2" class="nav" style="margin-top: 2em; display: inline-block; float: left;">
		            <ul>
				        <li id="loginCP">
				            <a>
					            <span class="icon">
						            <i><img src="/images/menu/SLIGA_Horas.png" /></i>
					            </span>
					            <span>
                                     <%--&nbsp;--%>
                                     <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Inicio")%>
                                     <%--<% if (Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == 119) { %>
                                         Hasiera
                                     <% } else { %>
                                         Inicio
                                     <%} %>--%>
					            </span>
					        </a>
				        </li>
			        </ul>
		        </nav>
		        <div class="clock" style="float: left; ">
                    <ul class="ulFecha">
                        <li id="hours"></li>
                        <li id="point">:</li>
                        <li id="min"></li>
                    </ul>
                    <div id="Date"></div>
                </div>
		    </td>
		</tr>
        <tr>
            <td class="tdEnlace">
                <a href="#" id="Reestablecer">
                   <%-- <% if (Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["InstId"].ToString()) == 119) { %>
                        Pasahitza berritu
                    <% } else { %>
                        <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer contraseña") %>
                    <%} %>--%>
                    <%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer contraseña") %>
                </a>
            </td>
        </tr>
	</table>
        <asp:Panel ID="login" CssClass="login" runat="server" DefaultButton="btEntrarMain" >
            <p> <asp:Label runat="server" Text="Usuario"    ></asp:Label> <asp:TextBox ID="TxLoginMain" runat="server" ></asp:TextBox> </p>
            <p> <asp:Label runat="server" Text="Contraseña" ></asp:Label> <asp:TextBox ID="TxPassMain"  runat="server" TextMode="Password" ></asp:TextBox> </p>
            <p class="submit">
                <asp:Label ID="btDestino" CssClass="lblAceptar" runat="server" Text="Aceptar" ></asp:Label>
                <asp:Button ID="BtEntrarMain" runat="server" Text="Aceptar" OnClick="BtEntrarMain_Click" style="display: none;" />
                <input type="button" class="LbCancelar" />
            </p>
        </asp:Panel>
    <asp:Label runat="server" ID="loginCorrecto" style="display: none;" Text="0"></asp:Label>

    <ul id="divAlert">
        <li>
            <asp:Label runat="server" Text="Login incorrecto"></asp:Label>
        </li>
    </ul>

    
        <!-- Proceso multihilo -->
        <div id="DivProcesando">
            <asp:Panel ID="Panel1" runat="server" style="position: absolute; padding: 6px 0 0 13px; width: 90%">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" >
                    <ContentTemplate>
                        <asp:MultiView ID="MvvProceso" runat="server" ActiveViewIndex="0">
                            <asp:View ID="vIniciar" runat="server">
                            </asp:View>
                            <asp:View ID="vProgreso" runat="server">
                                
                                <asp:Label ID="LbProcesoStatus" runat="server" Text="Conectando..."></asp:Label>
                                    
                                <asp:Timer ID="timUpdate" runat="server" Enabled="False" Interval="10" OnTick="TimerProceso" />
                            </asp:View>
                            <asp:View ID="vFinalizado" runat="server">
                                <asp:Label ID="LbProcesoFinalizado" runat="server" Text="Proceso finalizado" style="font-weight: bold;" ></asp:Label>
                                <input type="hidden" id="i_fin" value="0" />
                            </asp:View>
                        </asp:MultiView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
        </div>
        <!-- Fin multihilo -->

    <div id="divDialogo" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Login"></asp:Label>: 
            <input id="i_usuario" type="text" maxlength="50" style="width: 170px;" />
        </p>
    </div>

    <script>

        $(document).ready(function () {
            $('[id$=ImgAtras]').hide();
            load_Eventos();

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
            }

            $('.tdEnlace a').click(function () {

                $("#divDialogo").dialog({
                    resizable: false,
                    height: "auto",
                    width: 400,
                    modal: true,
                    title: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Reestablecer contraseña") %>",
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
                                        $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Error durante el proceso") %>');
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
            });
        });
    </script>
</asp:Content>
