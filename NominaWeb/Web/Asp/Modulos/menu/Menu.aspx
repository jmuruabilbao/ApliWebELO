<%@ Page Language="C#"
    AutoEventWireup="true"
    MasterPageFile="~/inc/Core.master"
    CodeFile="Menu.aspx.cs"
    CodeFileBaseClass="CoreAspBase"
    Inherits="_Menu" %>

<%@ MasterType VirtualPath="~/inc/Core.master" %>
<%@ Register Assembly="System.Web.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
    Namespace="System.Web.UI.WebControls" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainNoUpdate">
    <meta name="viewport" content="width=device-width, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no">
    <script type="text/javascript" src="/js/modernizr.custom.js"></script>
    <link rel="stylesheet" type="text/css" href="/css/component.css" />
    <link rel="stylesheet" href="/css/FicharMovil.css" type="text/css" />

    <style>
        #divDialogo p {
            margin: 0 0 10px 0;
        }

            #divDialogo p span, #divDialogoAnular span:first-child, #divDialogoActualizar span:first-child {
                display: inline-block;
                width: 120px;
            }

        #menu ul li {
            display: none;
        }

        #divDialogoBorre span {
            display: inline-block;
            width: 150px;
        }

        .loadEmples {
            width: 15px;
        }

        .MenuMovilFecha {
            color: white;
            text-align: center;
            font-size: 1.5em;
            font-family: Segoe UI, Arial, sans-serif;
            color: black;
            font-size: 1em;
        }

        .olFecha {
            margin: 0 auto;
            padding: 0px;
            list-style: none;
            text-align: center;
        }

            .olFecha li {
                display: inline !important;
                font-size: 4.7em;
                text-align: center;
            }

        input[type=text] {
            margin: 0;
        }

        #divDialogoAnular p {
            margin: 0 0 10px 0;
        }

        .lupaTraba {
            width: 20px;
        }

        #subMenu img {
            width: 15%;
            margin-top: 15px;
            margin-bottom: 15px;
            margin-left: 15px;
        }
        /* Extra small devices (phones, 600px and down) */
        @media only screen and (max-width: 600px) {
            #subMenu {
                text-align: center;
            }

                #subMenu img {
                    width: 30%;
                    /*margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 15px;*/
                }
        }
        /* Small devices (portrait tablets and large phones, 600px and up) */
        @media only screen and (min-width: 600px) {
            #subMenu img {
                /*width: 15%;*/
                /* margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 25px;*/
            }
        }
        /* Medium devices (landscape tablets, 768px and up) */
        @media only screen and (min-width: 768px) {
            #subMenu img {
                /*width: 15%;*/
                /*margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 75px;*/
            }
        }
        /* Large devices (laptops/desktops, 992px and up) */
        @media only screen and (min-width: 992px) {
            #subMenu img {
                /*width: 15%;*/
                /*margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 95px;*/
            }
        }
        /* Extra large devices (large laptops and desktops, 1200px and up) */
        @media only screen and (min-width: 1200px) {
            #subMenu img {
                /*width: 15%;*/
                /* margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 130px;*/
            }
        }

        @media only screen and (min-width: 2000px) {
            #subMenu img {
                /*width: 15%;*/
                /*margin-top: 15px;
                margin-bottom: 15px;
                margin-left: 440px;*/
            }
        }
    </style>


    <%if (_mn.login_datos.instalacion_datos.IdInstalacion == 112)
        { %>
    <style>
        .nav li:nth-child(1n+0) > ul, .nav > ul > li:nth-child(1n+0) {
            background: rgba(73,155,234,1);
            background: -moz-linear-gradient(top, rgba(73,155,234,1) 0%, rgba(73,155,234,1) 32%, rgba(42,78,135,1) 100%);
            background: -webkit-gradient(left top, left bottom, color-stop(0%, rgba(73,155,234,1)), color-stop(32%, rgba(73,155,234,1)), color-stop(100%, rgba(42,78,135,1)));
            background: -webkit-linear-gradient(top, rgba(73,155,234,1) 0%, rgba(73,155,234,1) 32%, rgba(42,78,135,1) 100%);
            background: -o-linear-gradient(top, rgba(73,155,234,1) 0%, rgba(73,155,234,1) 32%, rgba(42,78,135,1) 100%);
            background: -ms-linear-gradient(top, rgba(73,155,234,1) 0%, rgba(73,155,234,1) 32%, rgba(42,78,135,1) 100%);
            background: linear-gradient(to bottom, rgba(73,155,234,1) 0%, rgba(73,155,234,1) 32%, rgba(42,78,135,1) 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#499bea', endColorstr='#2a4e87', GradientType=0 );
            box-shadow: 0px 0px 3px 2px rgba(73,155,234,1);
        }

        .nav li:nth-child(2n+0) > ul, .nav > ul > li:nth-child(2n+0) {
            background: rgba(214,211,214,1);
            background: -moz-linear-gradient(top, rgba(214,211,214,1) 0%, rgba(117,117,117,1) 100%);
            background: -webkit-gradient(left top, left bottom, color-stop(0%, rgba(214,211,214,1)), color-stop(100%, rgba(117,117,117,1)));
            background: -webkit-linear-gradient(top, rgba(214,211,214,1) 0%, rgba(117,117,117,1) 100%);
            background: -o-linear-gradient(top, rgba(214,211,214,1) 0%, rgba(117,117,117,1) 100%);
            background: -ms-linear-gradient(top, rgba(214,211,214,1) 0%, rgba(117,117,117,1) 100%);
            background: linear-gradient(to bottom, rgba(214,211,214,1) 0%, rgba(117,117,117,1) 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#d6d3d6', endColorstr='#757575', GradientType=0 );
            box-shadow: 0px 0px 3px 2px rgba(214,211,214,1);
        }
    </style>
    <%}%>

    <div class="clear"></div>
    <asp:Panel runat="server" ID="PanelDrop" Visible="false">
        <select class="loadMenus" id="slc_menu">
            <% foreach (NominaWeb.Menus _este in new NominaWeb.Menus().ListaMenus(_mn, -1, -1, "N", ""))
                { %>
            <option value="<%=_este.Identificador %>"><%=_este.Nombre %></option>
            <%} %>
        </select>
    </asp:Panel>
    <div id="subMenu">
        <%--<img style="width:15%;margin-top:15px;margin-bottom:15px;margin-left:25px;" src="../../../images/logos/Irizar.svg"/>--%>
        <%--<img style="width:15%;margin-top:15px;margin-bottom:15px;margin-left:25px;" src="../../../images/logos/<%=_mn.login_datos.instalacion_datos.Logo%>"/>--%>

        <%
            string rutalogo = ConfigurationManager.AppSettings["DefaultImagenBarra"];
            string rutalogo2 = ConfigurationManager.AppSettings["DefaultImagenBarra2"];

            if ((_mn.login_datos.instalacion_datos.IdInstalacion == 132) && (!string.IsNullOrEmpty(rutalogo2)) && (_mn.login_datos.DatosLogin.Empresa == 10))
            { %>
        <img src="../../..<%= ConfigurationManager.AppSettings["DefaultImagenBarra2"] %>" />
        <% }
            else
            {
                if (!string.IsNullOrEmpty(rutalogo))
                {%>
        <img src="../../..<%= ConfigurationManager.AppSettings["DefaultImagenBarra"] %>" />
        <% }
            }
        %>
    </div>

    <nav id="menu" class="nav" style="position: relative; margin: auto; padding-top: 20px;">
        <ul>
            <li class="menu01"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu02"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu03"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu04"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu05"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu06"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu07"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu08"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu09"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
            <li class="menu10"><a><span class="icon"><i></i></span><span class="texto"></span></a></li>
        </ul>
    </nav>

    <div id="divDialogo" style="display: none;"></div>
    <div id="divDialogoCopiar" style="display: none;"></div>

    <div id="divDialogoRecu" style="display: none;">
        <asp:Label runat="server" Text="BBDD a recuperar"></asp:Label>
        <br />
        <select id="selectRecu" style="width: 250px;"></select>
    </div>

    <div id="divDialogoBorre" style="display: none;">
        <asp:Label runat="server" Text="Empresa"></asp:Label>
        <select id="selectEmpresas" class="loadEmpresas"></select>
        <p>
            <asp:Label runat="server" Text="Desde/Hasta Trabajador"></asp:Label>
            <asp:TextBox runat="server" ID="DesdeEmple" CssClass="valNum inputTrabCod"></asp:TextBox>
            <img src="/images/search.png" id="desdeTraba" class="lupaTraba" />
            <asp:TextBox runat="server" ID="HastaEmple" CssClass="valNum inputTrabCod"></asp:TextBox>
            <img src="/images/search.png" id="hastaTraba" class="lupaTraba" />
            <%--  <asp:TextBox runat="server" ID="LupaDesdeTrab" class="inputTrabCod" ></asp:TextBox>
            <asp:Image runat="server" CssClass="lupaTraba" ImageUrl="/images/search.png" id="img_lupa1"/>
            <asp:TextBox runat="server" ID="LupaHastaTrab" class="inputTrabCod"></asp:TextBox>
            <asp:Image runat="server" CssClass="lupaTraba" ImageUrl="/images/search.png" id="img_lupa2" />--%>
        </p>
        <asp:Label ID="Label8" runat="server" Text="Desde/Hasta fecha"></asp:Label>
        <input type="text" id="DesdeFecha" class="valFecha valVacio" style="width: 85px!important;" maxlength="10">
        / 
        <input type="text" id="HastaFecha" class="valFecha valVacio" style="width: 85px!important;" maxlength="10" />
    </div>

    <div id="divDialogoActualizar" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Empresa"></asp:Label>
            <select id="inputEmpresaActualizar" class="loadEmpresas"></select>
        </p>
        <p>
            <asp:Label runat="server" Text="Actualizar día"></asp:Label>
            <asp:Label runat="server" ID="inputActuali"> </asp:Label>
        </p>
        <p>
            <asp:Label runat="server" Text="D/H Empleado"></asp:Label>
            <input type="text" class="valNum inputTrabCod" id="inputEmpleActualizar" value="000000" />
            <img src="/images/search.png" class="loadEmples">
            <input type="text" class="valNum inputTrabCod" id="inputEmple1Actualizar" value="999999" />
            <img src="/images/search.png" class="loadEmples">
        </p>
    </div>

    <div id="divDialogoAnular" style="display: none;">
        <p>
            <asp:Label runat="server" Text="Empresa"> </asp:Label>
            <select id="inputEmpresaAnular" class="loadEmpresas" style="width: 390px;"></select>
        </p>
        <p>
            <asp:Label runat="server" Text="Fecha"> </asp:Label>
            <input type="text" id="inputFechaAnular" class="valFecha" maxlength="10" style="width: 83px;" />
        </p>
        <p>
            <asp:Label runat="server" Text="Fichero"> </asp:Label>
            <select id="selectFicheroAnular" style="width: 390px;"></select>
        </p>
        <p>
            <asp:Label runat="server" Text=""> </asp:Label>
                    </p>
    </div>

    <div style="display: none;">
        <asp:Label ID="NoFechaAct" runat="server" Text="No es la última fecha actualizada"></asp:Label>
        <asp:Label ID="NoFechaUlt" runat="server" Text="Fecha no actualizada"></asp:Label>
    </div>

    <script type="text/javascript">
        <%
        _mn = (NominaWeb.ManagerNomina)HttpContext.Current.Session["ManagerNomina"];
        %>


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



        loadMenus();
        $('.lupaTraba').click({ param1: true }, lupaTrabaDH);


        var N = true;
        if (Tools.readCookie("_AIGE_Menu")) {
            var codigosAnt = new Array(Tools.readCookie("_AIGE_Menu"));
            N = false;
        } else {
            var codigosAnt = ["<%=_mn.login_datos.MenuId%>"];
        }

        var ClaveActual = -1;
        var idText;
        var DTinput;
        var opt = {
            autoOpen: false,
            modal: true,
            width: 550,
            height: 650,
            open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divModalLupa").dialog(opt).dialog("close"); }); }
        };

        function loadMenus() {
            $('#slc_menu').change(function () {
                var MenuId = $('#slc_menu option:selected').val();
                OtroMenu(MenuId);
            });
        }

        function EstilosMovil() {
            <%--$('.textocabecera').text('<%=NombreYApellidos%>');--%>

            $('#menu').prepend('<ol class="olFecha MenuMovilFecha">' +
                '<li id="hours"></li>' +
                '<li id="point">:</li>' +
                '<li id="min"></li>' +
                '</ol>' +
                '<div id="Date" class="MenuMovilFecha" style="margin-bottom: 15px;" ></div>');

            // Create two variables with names of months and days of the week in the array
            var _ene = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Enero") %>';
            var _feb = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Febrero") %>';
            var _mar = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Marzo") %>';
            var _abr = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Abril") %>';
            var _may = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Mayo") %>';
            var _jun = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Junio") %>';
            var _jul = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Julio") %>';
            var _ago = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Agosto") %>';
            var _sep = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Septiembre") %>';
            var _oct = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Octubre") %>';
            var _nov = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Noviembre") %>';
            var _dic = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Diciembre") %>';

            _ene = _ene.charAt(0).toLowerCase() + _ene.slice(1);
            _feb = _feb.charAt(0).toLowerCase() + _feb.slice(1);
            _mar = _mar.charAt(0).toLowerCase() + _mar.slice(1);
            _abr = _abr.charAt(0).toLowerCase() + _abr.slice(1);
            _may = _may.charAt(0).toLowerCase() + _may.slice(1);
            _jun = _jun.charAt(0).toLowerCase() + _jun.slice(1);
            _jul = _jul.charAt(0).toLowerCase() + _jul.slice(1);
            _ago = _ago.charAt(0).toLowerCase() + _ago.slice(1);
            _sep = _sep.charAt(0).toLowerCase() + _sep.slice(1);
            _oct = _oct.charAt(0).toLowerCase() + _oct.slice(1);
            _nov = _nov.charAt(0).toLowerCase() + _nov.slice(1);
            _dic = _dic.charAt(0).toLowerCase() + _dic.slice(1);

            var _dom = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Domingo") %>';
            var _lun = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Lunes") %>';
            var _mar = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Martes") %>';
            var _mie = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Miércoles") %>';
            var _jue = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Jueves") %>';
            var _vie = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Viernes") %>';
            var _sab = '<%= NominaWeb.ManagerNomina._elM.Traduce(_mn, "Sábado") %>';

            _dom = _dom.charAt(0).toLowerCase() + _dom.slice(1);
            _lun = _lun.charAt(0).toLowerCase() + _lun.slice(1);
            _mar = _mar.charAt(0).toLowerCase() + _mar.slice(1);
            _mie = _mie.charAt(0).toLowerCase() + _mie.slice(1);
            _jue = _jue.charAt(0).toLowerCase() + _jue.slice(1);
            _vie = _vie.charAt(0).toLowerCase() + _vie.slice(1);
            _sab = _sab.charAt(0).toLowerCase() + _sab.slice(1);

            // Create two variables with names of months and days of the week in the array
            var monthNames = [_ene, _feb, _mar, _abr, _may, _jun, _jul, _ago, _sep, _oct, _nov, _dic];
            var dayNames = [_dom, _lun, _mar, _mie, _jue, _vie, _sab]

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

            $('#Date').html(dayNames[newDate.getDay()] + " " + newDate.getDate() + ' de ' + monthNames[newDate.getMonth()] + ' de ' + newDate.getFullYear());
            <% if (_mn.login_datos.Idioma_id == 3)
        { %>
            $('#Date').html(newDate.getFullYear() + 'ko ' + monthNames[newDate.getMonth()] + 'ren ' + newDate.getDate() + ', ' + dayNames[newDate.getDay()] + ".");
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

        }

        function OtroMenu(Num) {
            $('#slc_menu option').filter(function (i, e) { return $(e).val() == Num }).prop('selected', 'selected');

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/CargarMenu",
                data: "{MenuId:'" + Num + "'}",
                dataType: "json",
                success: function (response) {

                    if (response.d.Textoarriba == "#NOMBRETRAB#") {
                        <%if (_mn.login_datos.DatosLogin.Apellido1 != null)
        { %>
                        $('.textocabecera').text('<%=PrimeraLetraMayuscula(_mn.login_datos.DatosLogin.Apellido1.ToLower()) + " " + PrimeraLetraMayuscula(_mn.login_datos.DatosLogin.Apellido2.ToLower()) + ", " + PrimeraLetraMayuscula(_mn.login_datos.DatosLogin.Nombre.ToLower()) %>');
                        <%}%>
                    } else {
                        $('.textocabecera').text(response.d.Textoarriba);
                        document.title = "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Menu")%> " + response.d.Textoarriba; //+ " - Berba HR ";
                    }


                    if (response.d.Info == "-movil") EstilosMovil();

                    $('#menu span.texto').text("");
                    $('#menu a').unbind('click');
                    $('#menu a').prop('id', '');
                    $('#menu a').removeAttr('href').css('cursor', 'pointer');
                    $('#menu img').remove();
                    $('#menu li').hide();

                    if (response.d.L1b1texto != "") {
                        $('.menu01').show();
                        $('.menu01 span.texto').text(response.d.L1b1texto);
                        $('.menu01 .icon i').append('<img src="/images/menu/' + response.d.L1b1imagen + '" >')

                        //Aqui pondriamos la variable del response que hace referencia al color
                        //saracolor
                        if (response.d.colorM01 != undefined && response.d.colorM01 != '') {
                            $('.menu01').css('background-color', response.d.colorM01);
                            $('.menu01').css('box-shadow', '0 0 3px 1px ' + response.d.colorM01 + '');
                        }

                        if (response.d.L1b1param == "-1") {
                            $('.menu01 a').prop('href', response.d.Ruta01);
                        } else if (response.d.L1b1param.indexOf('--') > -1) {
                            $('.menu01 a').prop('id', response.d.L1b1param);
                        } else {
                            $('.menu01 a').bind('click', function () {
                                OtroMenu(response.d.L1b1param);
                            });
                        }
                    }

                    if (response.d.L1b2texto != "") {
                        $('.menu02').show();
                        $('.menu02 span.texto').text(response.d.L1b2texto);
                        $('.menu02 .icon i').append('<img src="/images/menu/' + response.d.L1b2imagen + '" >')
                        if (response.d.colorM02 != undefined && response.d.colorM02 != '') {
                            $('.menu02').css('background-color', response.d.colorM02);
                            $('.menu02').css('box-shadow', '0 0 3px 1px ' + response.d.colorM02 + '');
                        }
                        if (response.d.L1b2param == "-1") {
                            $('.menu02 a').prop('href', response.d.Ruta02);
                        } else if (response.d.L1b2param.indexOf("--") > -1) {
                            $('.menu02 a').prop('id', response.d.L1b2param);
                        } else {
                            $('.menu02 a').bind('click', function () {
                                OtroMenu(response.d.L1b2param);
                            });
                        }
                    }

                    if (response.d.L1b3texto != "") {
                        $('.menu03').show();
                        $('.menu03 span.texto').text(response.d.L1b3texto);
                        $('.menu03 .icon i').append('<img src="/images/menu/' + response.d.L1b3imagen + '" >')
                        if (response.d.colorM03 != undefined && response.d.colorM03 != '') {
                            $('.menu03').css('background-color', response.d.colorM03);
                            $('.menu03').css('box-shadow', '0 0 3px 1px ' + response.d.colorM03 + '');
                        }
                        if (response.d.L1b3param == "-1") {
                            $('.menu03 a').prop('href', response.d.Ruta03);
                        } else if (response.d.L1b3param.indexOf("--") > -1) {
                            $('.menu03 a').prop('id', response.d.L1b3param);
                        } else {
                            $('.menu03 a').bind('click', function () {
                                OtroMenu(response.d.L1b3param);
                            });
                        }
                    }

                    if (response.d.L1b4texto != "") {
                        $('.menu04').show();
                        $('.menu04 span.texto').text(response.d.L1b4texto);
                        $('.menu04 .icon i').append('<img src="/images/menu/' + response.d.L1b4imagen + '" >')
                        if (response.d.colorM04 != undefined && response.d.colorM04 != '') {
                            $('.menu04').css('background-color', response.d.colorM04);
                            $('.menu04').css('box-shadow', '0 0 3px 1px ' + response.d.colorM04 + '');
                        }
                        if (response.d.L1b4param == "-1") {
                            $('.menu04 a').prop('href', response.d.Ruta04);
                        } else if (response.d.L1b4param.indexOf("--") > -1) {
                            $('.menu04 a').prop('id', response.d.L1b4param);
                        } else {
                            $('.menu04 a').bind('click', function () {
                                OtroMenu(response.d.L1b4param);
                            });
                        }
                    }

                    if (response.d.L1b5texto != "") {
                        $('.menu05').show();
                        $('.menu05 span.texto').text(response.d.L1b5texto);
                        $('.menu05 .icon i').append('<img src="/images/menu/' + response.d.L1b5imagen + '" >')
                        if (response.d.colorM05 != undefined && response.d.colorM05 != '') {
                            $('.menu05').css('background-color', response.d.colorM05);
                            $('.menu05').css('box-shadow', '0 0 3px 1px ' + response.d.colorM05 + '');
                        }
                        if (response.d.L1b5param == "-1") {
                            $('.menu05 a').prop('href', response.d.Ruta05);
                        } else if (response.d.L1b5param.indexOf("--") > -1) {
                            $('.menu05 a').prop('id', response.d.L1b5param);
                        } else {
                            $('.menu05 a').bind('click', function () {
                                OtroMenu(response.d.L1b5param);
                            });
                        }
                    }

                    if (response.d.L2b1texto != "") {
                        $('.menu06').show();
                        $('.menu06 span.texto').text(response.d.L2b1texto);
                        $('.menu06 .icon i').append('<img src="/images/menu/' + response.d.L2b1imagen + '" >')
                        if (response.d.colorM06 != undefined && response.d.colorM06 != '') {
                            $('.menu06').css('background-color', response.d.colorM06);
                            $('.menu06').css('box-shadow', '0 0 3px 1px ' + response.d.colorM06 + '');
                        }
                        if (response.d.L2b1param == "-1") {
                            $('.menu06 a').prop('href', response.d.Ruta06);
                        } else if (response.d.L2b1param.indexOf("--") > -1) {
                            $('.menu06 a').prop('id', response.d.L2b1param);
                        } else {
                            $('.menu06 a').bind('click', function () {
                                OtroMenu(response.d.L2b1param);
                            });
                        }
                    }

                    if (response.d.L2b2texto != "") {
                        $('.menu07').show();
                        $('.menu07 span.texto').text(response.d.L2b2texto);
                        $('.menu07 .icon i').append('<img src="/images/menu/' + response.d.L2b2imagen + '" >')
                        if (response.d.colorM07 != undefined && response.d.colorM07 != '') {
                            $('.menu07').css('background-color', response.d.colorM07);
                            $('.menu07').css('box-shadow', '0 0 3px 1px ' + response.d.colorM07 + '');
                        }
                        if (response.d.L2b2param == "-1") {
                            $('.menu07 a').prop('href', response.d.Ruta07);
                        } else if (response.d.L2b2param.indexOf("--") > -1) {
                            $('.menu07 a').prop('id', response.d.L2b2param);
                        } else {
                            $('.menu07 a').bind('click', function () {
                                OtroMenu(response.d.L2b2param);
                            });
                        }
                    }

                    if (response.d.L2b3texto != "") {
                        $('.menu08').show();
                        $('.menu08 span.texto').text(response.d.L2b3texto);
                        $('.menu08 .icon i').append('<img src="/images/menu/' + response.d.L2b3imagen + '" >')
                        if (response.d.colorM08 != undefined && response.d.colorM08 != '') {
                            $('.menu08').css('background-color', response.d.colorM08);
                            $('.menu08').css('box-shadow', '0 0 3px 1px ' + response.d.colorM08 + '');
                        }
                        if (response.d.L2b3param == "-1") {
                            $('.menu08 a').prop('href', response.d.Ruta08);
                        } else if (response.d.L2b3param.indexOf("--") > -1) {
                            $('.menu08 a').prop('id', response.d.L2b3param);
                        } else {
                            $('.menu08 a').bind('click', function () {
                                OtroMenu(response.d.L2b3param);
                            });
                        }
                    }

                    if (response.d.L2b4texto != "") {
                        $('.menu09').show();
                        $('.menu09 span.texto').text(response.d.L2b4texto);
                        $('.menu09 .icon i').append('<img src="/images/menu/' + response.d.L2b4imagen + '" >')
                        if (response.d.colorM09 != '' && response.d.colorM09 != undefined) {
                            $('.menu09').css('background-color', response.d.colorM09);
                            $('.menu09').css('box-shadow', '0 0 3px 1px ' + response.d.colorM09 + '');
                        }
                        if (response.d.L2b4param == "-1") {
                            $('.menu09 a').prop('href', response.d.Ruta09);
                        } else if (response.d.L2b4param.indexOf("--") > -1) {
                            $('.menu09 a').prop('id', response.d.L2b4param);
                        } else {
                            $('.menu09 a').bind('click', function () {
                                OtroMenu(response.d.L2b4param);
                            });
                        }
                    }

                    if (response.d.L2b5texto != "") {
                        $('.menu10').show();
                        $('.menu10 span.texto').text(response.d.L2b5texto);
                        $('.menu10 .icon i').append('<img src="/images/menu/' + response.d.L2b5imagen + '" >')
                        if (response.d.colorM10 != '' && response.d.colorM10 != undefined) {
                            $('.menu10').css('background-color', response.d.colorM10);
                            $('.menu10').css('box-shadow', '0 0 3px 1px ' + response.d.colorM10 + '');
                        }
                        if (response.d.L2b5param == "-1") {
                            $('.menu10 a').prop('href', response.d.Ruta10);
                        } else if (response.d.L2b5param.indexOf("--") > -1) {
                            $('.menu10 a').prop('id', response.d.L2b5param);
                        } else {
                            $('.menu10 a').bind('click', function () {
                                OtroMenu(response.d.L2b5param);
                            });
                        }
                    }


                    if (N) {
                        codigosAnt.push(response.d.Identificador);
                    }

                    N = true;
                    codigosAnt.length == 1 ? $('[id$=ImgAtras]').hide() : $('[id$=ImgAtras]').show();

                    Tools.createCookie("_AIGE_Menu", codigosAnt, 0);

                    CargarEventos();
                },
                error: function (response) {
                    console.log("Error al cargar menu");
                }
            });
        }

        function CargarEventos() {
            // CP Menu - Maestros - Admin

            $('#--MenuCopi').click(function () {
                $('#divDialogoCopiar').html("<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "¿Copiar base de datos?") %> ");
                $('#divDialogoCopiar').dialog({
                    closeOnEscape: false,
                    resizable: false,
                    modal: true,
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoCopiar").dialog("close"); }); },
                    buttons: [{
                        text: $('[id$=LbConfirmar]').text(),
                        click: function () {
                            $().toastmessage('showNoticeToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Copiando base de datos")%>').delay(50000); // poner sticky EJEMPLO EN LINEA 847
                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "Menu.aspx/CopiaBD",
                                data: "{}",
                                dataType: "json",
                                success: function (result) {
                                    cargarLista();
                                    $('#divDialogoCopiar').html("<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "¿Descargar copia de la base de datos?")%> ");
                                    $('#divDialogoCopiar').dialog({
                                        closeOnEscape: false,
                                        resizable: false,
                                        modal: true,
                                        open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoCopiar").dialog("close"); }); },
                                        buttons: [{
                                            text: $('[id$=LbConfirmar]').text(),
                                            click: function () {
                                                $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso de copia terminado")%>');
                                                window.open("/save/tmp/" + result.d, "_blank");
                                                $(this).dialog("close");
                                            }
                                        }, {
                                                text: $('[id$=LbCancelar]').text(),
                                                click: function () {
                                                    $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso de copia terminado")%>');
                                                    $(this).dialog("close");
                                                }
                                            }]
                                    });
                                },
                                error: function (result) {
                                    $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Se ha producido un error durante la copia. Inténtelo de nuevo más tarde.")%>');
                                }
                            });

                            $(this).dialog("close");
                        }
                    }, {
                            text: $('[id$=LbCancelar]').text(),
                            click: function () {
                                $(this).dialog("close");
                            }
                        }]
                });
            });

            $('#--MenuRecu').click(function () {
                cargarLista();
                $('#divDialogoRecu').dialog({
                    closeOnEscape: false,
                    resizable: false,
                    modal: true,
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoRecu").dialog("close"); }); },
                    buttons: [{
                        text: $('[id$=LbConfirmar]').text(),
                        click: function () {
                            var _ruta = encodeURIComponent($('#selectRecu option:selected').val());

                            $.ajax({
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                url: "Menu.aspx/RestaurarBD",
                                data: "{Fichero:'" + _ruta + "'}",
                                dataType: "json",
                                success: function (result) {
                                    cargarLista();
                                    $().toastmessage('showSuccessToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso de recuperación terminado")%>');
                                },
                                error: function (result) {
                                    $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Se ha producido un error durante la recuperación. Inténtelo de nuevo más tarde.")%>');
                                }
                            });

                            $(this).dialog("close");
                        }
                    }, {
                            text: $('[id$=LbCancelar]').text(),
                            click: function () {
                                $(this).dialog("close");
                            }
                        }]
                });
            });

            $('#--MenuBorr').click(function () {

                $('#selectEmpresas option:eq(0)').prop('selected', 'selected');
                $('#DesdeEmple2, #HastaEmple2').text('');
                $('#divDialogoBorre input').val('').removeClass('errorBefore');

                $('#DesdeEmple').val('000000');
                $('#HastaEmple').val('999999');

                $('#divDialogoBorre').dialog({
                    closeOnEscape: false,
                    resizable: false,
                    modal: true,
                    width: 500,
                    title: '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Borre datos histórico") %>',
                    open: function (event, ui) { $('.ui-widget-overlay').bind('click', function () { $("#divDialogoBorre").dialog("close"); }); },
                    buttons: [{
                        text: $('[id$=LbConfirmar]').text(),
                        click: function () {
                            var validar = true;

                            $('.valVacio').each(function () {
                                if ($(this).val().length == 0) {
                                    $(this).addClass('errorBefore');
                                    validar = false;
                                } else {
                                    $(this).removeClass('errorBefore');
                                }
                            });

                            $('.errorBefore').each(function () {
                                validar = false;
                            });

                            if (validar) {
                                $.ajax({
                                    type: "POST",
                                    contentType: "application/json; charset=utf-8",
                                    url: "Menu.aspx/BorrarDatosHistorico",
                                    data: "{" +
                                        " Empresa       : '" + $('#selectEmpresas option:selected').val() + "', " +
                                        " DesdeEmpleado : '" + $('[id$=DesdeEmple]').val() + "', " +
                                        " HastaEmpleado : '" + $('[id$=HastaEmple]').val() + "', " +
                                        " DesdeF        : '" + $('#DesdeFecha').val() + "', " +
                                        " HastaF        : '" + $('#HastaFecha').val() + "'  " +
                                        "}",
                                    dataType: "json",
                                    beforeSend: function () {
                                        $("[id$=spinner]").hide(function () {
                                            $("[id$=spinner]").show();
                                        });
                                    },
                                    success: function (response) {
                                        $().toastmessage('showSuccessToast', "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Proceso terminado") %>");
                                        $("[id$=spinner]").hide();
                                        $('#divDialogoBorre').dialog("close");
                                    },
                                    error: function (result) {
                                        console.log("Se ha producido un error durante la copia  alta. Inténtelo de nuevo más tarde.");
                                        $("[id$=spinner]").hide();
                                    }
                                });
                            }
                        }
                    }, {
                            text: $('[id$=LbCancelar]').text(),
                            click: function () {
                                $(this).dialog("close");
                            }
                        }]
                });
            });

            $('#--MenuRemo').click(function () {
                window.open("/Carpetas/Controlremoto/Controlremoto.exe", "_blank");
            });

            // CP Menu - Actualizar

            $('#--MenuAnul').click(function () {
                $('#inputEmpresaAnular option:eq(0)').prop('selected', 'selected');
                $.ajax({
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    url: "Menu.aspx/Get_FechaAct",
                    data: "{Empresa:'" + $('#inputEmpresaAnular option:selected').val() + "'}",
                    dataType: 'JSON',
                    success: function (response) {
                        DTinput = new Date(response.d);

                        $('#inputFechaAnular').val(response.d);
                        $('#inputFechaAnular').removeClass('errorBefore');

                        cargarAnulaciones();
                    },
                    error: function () {
                        console.log("Error al listar las secciones");
                    }
                });

                $('#divDialogoAnular').dialog({
                    closeOnEscape: false,
                    resizable: false,
                    draggable: false,
                    modal: true,
                    title: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Anular actualización") %>",
                    width: 550,
                    buttons: [{
                        text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Anular")%>",
                        id: "_idBtnAnu",
                        click: function () {
                            var seguir = true;

                            $('#divDialogoAnular input').each(function () {
                                if ($(this).val().length == 0) {
                                    $(this).addClass('errorBefore');
                                    seguir = false;
                                } else {
                                    $(this).removeClass('errorBefore');
                                }
                            });

                            $('#divDialogoAnular input.errorBefore').each(function () {
                                seguir = false;
                            });

                            if (seguir) {
                                $('#_idBtnAnu, #_idBtnCer').hide();
                                AnularActualizacion();
                            }
                        }
                    }, {
                            text: $('[id$=LbCerrar]').text(),
                            id: "_idBtnCer",
                            click: function () {
                                $(this).dialog("close");
                            }
                        }],
                    open: function (event, ui) {
                        $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
                    }
                });
            });

            // Menu PORTAL - Horas - Calendario

            $('#--MiCale').click(function () {
                window.open("/Asp/Modulos/CP/Calendario.aspx?Turno=<%= new NominaWeb.TrabajadoresCP().Get_TrabajadorCP(_mn, _mn.login_datos.DatosLogin.Id).Cale %>&Anio=<%=DateTime.Now.Year.ToString() %>", "targetWindow", "toolbar=no, location=no, status=no, menubar=no, scrollbars=yes, resizable=no, width=850, height=500");
            });

            // ENLACES 

            $('[id$=link]').click(function () {
                var _cod = $(this).prop('id').substr(2, 2);

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "Menu.aspx/CargaEnlace",
                    data: "{Codigo:'" + _cod + "'}",
                    dataType: "json",
                    success: function (result) {
                        if (result.d != "") {
                            window.open(result.d, "_blank");
                        }
                    },
                    error: function (result) {
                        $().toastmessage('showErrorToast', '<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Se ha producido un error durante la recuperación. Inténtelo de nuevo más tarde.")%>');
                    }
                });
            });
        }

        function cargarEmpresas() {

            $('.loadEmpresas').each(function () {
                var $este = $(this);
                <%foreach (NominaWeb.EmpresasCP _este in new NominaWeb.EmpresasCP().ListaEmpresas(_mn))
        {%>
                $este.append("<option value='<%=_este.Id%>'><%=_este.Codigo%> - <%=_este.Nombre %></option>");
                <%}%> 
            });

        }

        function lupaTraba2() {
            idText = $(this).prev('input[type=text]').attr('id');

            var table = $('#tablaModal').DataTable();
            table.clear().draw();

            var _idEmpresa;
            if ($('#divDialogoActualizar').is(':visible')) {
                _idEmpresa = $('#inputEmpresaActualizar option:selected').val();
            } else if ($('#divDialogoBorre').is(':visible')) {
                _idEmpresa = $('#selectEmpresas option:selected').val();
            }


            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/LupaTrabajadores",
                data: "{IdEmpresa:'" + _idEmpresa + "'}",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        var str = '[';
                        for (var i = 0; i < response.d.length; i++) {
                            str += '["' + response.d[i].Trab_id + '", "' +
                                response.d[i].Codigo + '", "' +
                                response.d[i].ApellidosyNombre + '"],';
                        }
                        str = str.substr(0, str.length - 1) + "]";
                        var dato = $.parseJSON(str);
                    }

                    $('#tablaModal').DataTable({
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
                },
                error: function (result) {
                    console.log("Se ha producido un error durante el listado. " +
                        "Inténtelo de nuevo más tarde.");
                }
            });

            $('#divModalLupa').dialog(opt).dialog("open");
        }

        // CP Menu - Maestros - Admin

        function cargarLista() {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/ListaCopias",
                data: "{}",
                dataType: "json",
                success: function (result) {
                    $('#selectRecu option').remove();
                    for (var i = 0; i < result.d.length; i++) {
                        $('#selectRecu').append('<option value="' + result.d[i][1] + '">' + result.d[i][0] + '</option>');
                    }
                },
                error: function (result) {
                    console.log("Se ha producido un error durante la copia  alta. Inténtelo de nuevo más tarde.");
                }
            });
        }

        // CP Menu - Actualizar

        function AnularActualizacion() {
            var _ruta = encodeURIComponent($('#selectFicheroAnular option:selected').val());

            $('[id$=backgroundElement], [id$=spinner]').show();

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/AnularActualizacion",
                data: "{" +
                    " Empresa : '" + $('#inputEmpresaAnular option:selected').val() + "', " +
                    " Fecha   : '" + $('#inputFechaAnular').val() + "', " +
                    " Fichero : '" + _ruta + "' " +
                    "}",
                dataType: "json",
                success: function (response) {

                    switch (response.d) {
                        case 1:
                            $().toastmessage('showToast', {
                                text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actualización anulada.") %>",
                                sticky: true,
                                type: 'success'
                            });
                            break;
                        case 2:
                            $().toastmessage('showToast', {
                                text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actualización anulada. Datos cargados correctamente") %>",
                                sticky: true,
                                type: 'success'
                            });
                            break;
                        case 3:
                            $().toastmessage('showToast', {
                                text: "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Actualizacion anulada. Fichero no encontrado") %>",
                                sticky: true,
                                type: 'warning'
                            });
                            break;
                        default:
                            break;
                    }

                    $('[id$=backgroundElement], [id$=spinner]').hide();
                    $('#divDialogoAnular').dialog("close");
                },
                error: function (result) {
                    $('#_idBtnAnu, #_idBtnCer').show();
                    $().toastmessage('showErrorToast', "<%=NominaWeb.ManagerNomina._elM.Traduce(_mn, "Fallo durante la anulación") %>");
                    console.log("Se ha producido un error durante la anulación. Inténtelo de nuevo más tarde.");
                }
            });
        }

        function cargarFechaActualizar() {
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/Get_FechaAct",
                data: "{Empresa:'" + $('#inputEmpresaActualizar option:selected').val() + "'}",
                dataType: 'JSON',
                success: function (response) {
                    DTinput = new Date(response.d);

                    $('[id$=inputActuali]').text(response.d);
                },
                error: function () {
                    console.log("Error al listar las fechas");
                }
            });
        }

        function cargarFechaAnular() {
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/Get_FechaAct",
                data: "{Empresa:'" + $('#inputEmpresaAnular option:selected').val() + "'}",
                dataType: 'JSON',
                success: function (response) {
                    $('#inputFechaAnular').val(response.d);
                    $('#divDialogoAnular .error').remove();
                    $('#inputFechaAnular').removeClass('errorBefore');

                    cargarAnulaciones();
                },
                error: function () {
                    console.log("Error al listar las fechas");
                }
            });
        }

        function cargarAnulaciones() {
            $.ajax({
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                url: "Menu.aspx/Get_DistintasAnulaciones",
                data: "{Empresa:'" + $('#inputEmpresaAnular option:selected').val() + "'}",
                dataType: 'JSON',
                success: function (response) {
                    $('#selectFicheroAnular option').remove();
                    $('#selectFicheroAnular').append("<option value=''></option>");
                    for (var i = 0; i < response.d.length; i++) {
                        $('#selectFicheroAnular').append("<option value='" + response.d[i][1] + "'>" + response.d[i][0] + "</option>");
                    }
                },
                error: function () {
                    console.log("Error al listar las anulaciones");
                }
            });
        }

        function comprobarFechaAnular() {
            var seguir = true;

            if ($('#inputFechaAnular').hasClass('errorBefore')) {
                seguir = false;
            }

            if (seguir) {
                $.ajax({
                    type: 'POST',
                    contentType: "application/json; charset=utf-8",
                    url: "Menu.aspx/ComprobarFechaAnular",
                    data: "{Fecha:'" + $('#inputFechaAnular').val() + "', EmpresaId:'" + $('#inputEmpresaAnular option:selected').val() + "'}",
                    dataType: 'JSON',
                    success: function (response) {
                        $('.error').remove();

                        var DT2 = new Date($('#inputFechaAnular').val());

                        var time1 = DTinput.getTime();
                        var time2 = DT2.getTime();

                        if (time1 != time2) {
                            if (response.d) {
                                $('#inputFechaAnular').after('<span class="error">' + $('[id$=NoFechaAct]').text() + '</span>');
                            } else {
                                $('#inputFechaAnular').after('<span class="error">' + $('[id$=NoFechaUlt]').text() + '</span>');
                            }
                        }
                    },
                    error: function () {
                        console.log("Error al listar las secciones");
                    }
                });
            }
        }

        $(document).ready(function () {

            $(document).keyup(function (e) {
                if (e.keyCode == 27) {
                    if (!$('.ui-widget-overlay').is(':visible') && $('[id$=ImgAtras]').is(':visible')) {
                        $('[id$=ImgAtras]').click();
                    }
                }
            });

            $('[id$=ImgAtras]').click(function () {
                codigosAnt.pop();
                N = false;
                OtroMenu(codigosAnt[codigosAnt.length - 1]);
            });

            if (!Tools.readCookie("_AIGE_Menu")) {
                OtroMenu(codigosAnt[0]);
            } else {
                codigosAnt = codigosAnt[0].split(',');
                OtroMenu(codigosAnt[codigosAnt.length - 1]);
            }

            //cargarLista();
            cargarEmpresas();


            $('.loadEmples').click(lupaTraba2);

            $('.valEmple').keyup(function () {
                var dato = $(this).val();
                var id = $(this).attr('id');

                var _idEmpresa;
                if ($('#divDialogoActualizar').is(':visible')) {
                    _idEmpresa = $('#inputEmpresaActualizar option:selected').val();
                } else if ($('#divDialogoBorre').is(':visible')) {
                    _idEmpresa = $('#selectEmpresas option:selected').val();
                }

                if (!isNaN(dato)) {
                    $('#' + id).removeClass('errorBefore');
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "Menu.aspx/ComprobarTrabajador",
                        data: "{Codigo:'" + dato + "', IdEmpresa:'" + _idEmpresa + "'}",
                        dataType: "json",
                        success: function (response) {
                            if (response.d[0].Id == -999) {
                                $('#' + id + '2').text('');
                            } else {
                                $('#' + id).removeClass('errorBefore');
                                $('#' + id + '2').text(response.d[0].Nombre);

                                $('#' + id + ', #' + id + '2').addClass('correcto');
                                setTimeout(function () {
                                    $('#' + id + ', #' + id + '2').removeClass('correcto');
                                }, 500);
                            }
                        },
                        error: function (a) {
                            console.log("Se ha producido un error durante la comprobación del trabajador. " +
                                "Inténtelo de nuevo más tarde.");
                        }
                    });
                } else {
                    $('#' + id + '2').text('');
                    $('#' + id).addClass('errorBefore');
                }
            });

            $('#tablaModal tbody').on('click', 'tr', function () {

                $('#' + idText).val($(this).children('td:nth-child(2)').html());
                $('#' + idText + '2').text($(this).children('td:nth-child(3)').html());

                $('#' + idText).removeClass('errorBefore');
                $('#divModalLupa ').dialog('close');

                $('#' + idText + ', #' + idText + '2').addClass('correcto');
                setTimeout(function () {
                    $('#' + idText + ', #' + idText + '2').removeClass('correcto');
                }, 500);
            });

            $('#inputEmpresaActualizar').change(cargarFechaActualizar);
            $('#inputEmpresaAnular').change(cargarFechaAnular);
            $('#inputFechaAnular').blur(comprobarFechaAnular);
        });
    </script>


</asp:Content>

