


    $('nav').css('width', $(document).width() + 'px');
    $('footer').css('width', $(document).width() + 'px');

    //// PARA QUE NO APAREZCA CUADRADITO DE RESPONSABLE SI NO TIENE
    for (var i = 0; i < $('p.responsable').length; i++) {
        if ($('p.responsable').eq(i).text().length == 0) {
            $('p.responsable').eq(i).hide();
        }
    }



    //PARA MENU STAFF
    if ($('ul.branches > li.staff')) {
        $("ul.branches > li.staff").clone().appendTo("ul.parastaff");
        $("ul.branches > li.staff").detach();
    }



    //HR VERTICAL
    var tophrv = $('ul.root li').offset().top + 100;
    $('hr.vertical').css('top', tophrv);
    var tope = $('ul.parastaff').height() + 65;
    $('hr.vertical').css('height', tope);

    //HR HORIZONTAL
    if ($('ul.branches').children().length > 0) {
        var ini = $('article.kid ul').eq(0).children('li').eq(0);
        $('hr.horizontal').css('left', ini.offset().left + 100 + $(document).scrollLeft());

        var ini = $('ul.branches >li').eq(0).offset();
        var fin = $('ul.branches > li:last-child').offset();

        var calculo_a = $('.content').width() - ini.left + 100;
        var calculo_b = $('.content').width() - fin.left + 100;

        $('hr.horizontal').css('width', calculo_a - calculo_b + 'px');
        $("hr.horizontal").css({ position: 'absolute', left: ini.left + 100 + 'px' });
    }


    //CONECTOR LINEA HR_VERTICAL_X
    for (var i = 0; i < $('ul.branches').children().length; i++) {
        var pix = $('ul.leaves').eq(i).height();
        if ($('ul.leaves').children().length > 0) {
            $('hr.vertical_x').eq(i).css('height', pix - 18 + 'px');    //18 son 16 de margen mas 2 de borde
            $('hr.vertical_x').show();
        }

    }

    //AJUSTAR HR VERTICAL PARA LOS HIJOS DE TERCER NIVEL
    var point = $('hr.vertical').offset().left + 16;
    if ($('ul.branches').children().length <= 1 && $('ul.parastaff').children().length == 0) {
        $('hr.vertical').css({ position: 'absolute', left: point + 'px' });
    }



    if ($('ul.leaves').children().length == 0) {
        $('hr.vertical_x').hide();
    }



    if ($('ul.branches').children().length == 0 && $('ul.parastaff').children().length == 0) {
        $('hr.vertical').hide(); $('hr.horizontal').hide();//esconde horizontal si nodo no tiene hijos }

    }

    //PARA CONTROLAR CONECTORES DE PARASTAFF
    if ($('ul.parastaff').children().length > 0 && $('ul.branches').children().length == 0) {
        $('article.kid').hide();
        $('hr.vertical_x').hide();
        $('hr.vertical').css('height', $('ul.parastaff').height() - 28)
    }

    //var x = $('ul.branches > li.normal');

    //for (var j = 0; j < $('ul.branches > li.normal').length; j++) {

    //    console.log($('ul.branches > li.normal ul').eq(j).html());


    //}


$('.content').css('opacity', '1');



//Imprimir PDF
$('#pdf').click(function (e) {

    e.preventDefault();

    //Se reposiciona para que imprima desde las coordenadas(0,0)
    $('html, body').scrollTop(0)
    $('html, body').scrollLeft(0)

    //Se copia el elemento a imprimir
    var elemento = $('.content').clone();

    //Se dimensiona el elemento
    elemento.css('width', $(document).width() + 'px');
    elemento.css('height', $(document).height() + 'px');

    //Se engancha el elemento nuevo en la caja invisible
    $('.cajaFalsa').css('width', $(document).width() + 'px');

    $('#cajaFalsa').append(elemento);

    //Transformaciones para adaptar el tamaño del canvas al pasar a PDF
    elemento[0].style.transform = elemento[0].style.webkitTransform = 'scale(1)'

    //Se crea el canvas pasandole el elemento	
    html2canvas($(elemento)[0], {
        windowWidth: elemento[0].width,
        scrollX: 0
        // width: elemento[0].width,
        // height: elemento[0].height
    }).then(function (canvas) {
        //Se convierte el elemento HTML a un string en base64			
        var imagen = canvas.toDataURL('image/png');

        //Se crea el objeto jsPDF diciendole que se quiere un A4
        var doc = new jsPDF('l', 'px', 'a4');

        //Tamaño del PDF
        var width = doc.internal.pageSize.width;
        var height = doc.internal.pageSize.height;

        //Se añade la imagen en las coordenadas 0, 0			
        doc.addImage(imagen, 'PNG', 0, 0, width, height);

        //Se descarga el PDF con el nombre indicado			
        doc.save('test.pdf');

        limpiar();

    });

});//click boton imprimir PDF


//Imprimir PNG
$('#png').click(function (e) {

    e.preventDefault();

    if ($('ul.branches').children().length > 0) //&& algo para qe no lo haga en las que no superan el width en las que no son la primera) 
    {
        var ini = $('article.kid ul').eq(0).children('li').eq(0);
        $('hr.horizontal').css('left', ini.offset().left + 100 + $(document).scrollLeft());

        var ini = $('ul.branches >li').eq(0).offset();
        var fin = $('ul.branches > li:last-child').offset();

        var calculo_a = $(document).width() - ini.left + 100;
        var calculo_b = $(document).width() - fin.left + 100;

        $('hr.horizontal').css('width', calculo_a - calculo_b + 'px');
        $("hr.horizontal").css({ position: 'absolute', left: ini.left + 347 + 'px' });
    }

    //Se reposiciona para que imprima desde las coordenadas(0,0)
    $('html, body').scrollTop(0)
    $('html, body').scrollLeft(0)

    //Se copia el elemento a imprimir
    var elemento = $('.content').clone();

    //Se dimensiona el elemento
    elemento.css('width', $(document).width() + 'px');
    elemento.css('height', $(document).height() + 'px');

    //Se engancha el elemento nuevo en la caja invisible
    $('.cajaFalsa').css('width', $(document).width() + 'px');
    $('#cajaFalsa').append(elemento);

    //Transformaciones para adaptar el tamaño del canvas al pasar a PDF
    elemento[0].style.transform = elemento[0].style.webkitTransform = 'scale(1)'

    //Se crea el canvas pasandole el elemento	
    html2canvas($(elemento)[0], {
        backgroundColor: null,
        windowWidth: elemento[0].width,
        scrollX: 0
        // width: elemento[0].width,
        // height: elemento[0].height
    }).then(function (canvas) {

        //Se convierte el elemento HTML a un string en base64			
        var imagen = canvas.toDataURL('image/png');

        //para abrir en una ventana nueva
        //window.open(imagen);

        canvas.toBlob(function (blob) {
            saveAs(blob, "fuu.png");
        });

        limpiar();
    });

});// click boton imprimir PNG


//window.addEventListener("resize", redimensionar);





window.onresize = function () {

    console.log('RESIZE');

    var el = document.documentElement.clientWidth;

    //   console.log(el);

    var w = window.innerWidth;
    console.log(w);

};



function limpiar() {
    $('#cajaFalsa').remove();
    recargar();
}

function recargar() {
    cajaFalsa = '<div id="cajaFalsa" style="position:absolute; width:900px;  z-index: -1; opacity: 0;"></div>';
    $(cajaFalsa).appendTo(document.body);
}
















//    if ($('ul.branches').children().length == 0 && $('ul.parastaff').children().length == 0) { $('hr.vertical').hide(); }

