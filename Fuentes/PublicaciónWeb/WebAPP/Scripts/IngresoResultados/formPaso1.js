$(document).ready(function () {

    makePagination('/Resultados/TableMuestraIngresoResultado');
    var $body = $('body');

    $('#searchObra').on('click', function () {
        $body.addClass("loading");
        var numSearch = 0;
        if ($('#numSearch').val() != "") {
            numSearch = $('#numSearch').val();
        };
        
        console.log(numSearch)

        $.ajax({
            url: '/Resultados/SearchByObra',
            data: { codObra: numSearch },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#codigoObra').val(numSearch);
                $('#fechaInicio').val("");
                $('#fechaTermino').val("");
                $('#page').html(data);
                $body.removeClass("loading");
                $('#paginationBtns').find('button').each(function () {
                    $(this).remove();
                });
                var numero = $('#numeroDePagina').attr('value');
                console.log(numero);
                $('#numberOfPages').attr('value', numero);
                makePagination('/Resultados/TableMuestraIngresoResultado');
            }
        });
    });
    //----------------------------------------------------------------------
    $('#searchFromDate').on('click', function () {
        $body.addClass("loading");
        var dateFrom = $('#dateFrom').val();
        var dateTo = $('#dateTo').val();

        $.ajax({
            url: '/Resultados/BuscarPorFecha',
            data: { init: dateFrom, fin:dateTo },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#codigoObra').val('');
                $('#fechaInicio').val(dateFrom);
                $('#fechaTermino').val(dateTo);
                $('#page').html(data);
                $body.removeClass("loading");
                $('#paginationBtns').find('button').each(function () {
                    $(this).remove();
                });
                var numero = $('#numeroDePagina').attr('value');
                console.log(numero);
                $('#numberOfPages').attr('value', numero);
                makePagination('/Resultados/TableMuestraIngresoResultado');
            }
        });
    });
    ///-------------------------------------------------------------------
    $("#numSearch").keypress(function (e) {
        if (e.which == 13) {
            $body.addClass("loading");
            var numSearch = $('#numSearch').val();
            $.ajax({
                url: '/Resultados/SearchByObra',
                data: { codObra: numSearch },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#codigoObra').val(numSearch);
                    $('#fechaInicio').val("");
                    $('#fechaTermino').val("");
                    $('#page').html(data);
                    $body.removeClass("loading");
                    $('#paginationBtns').find('button').each(function () {
                        $(this).remove();
                    });
                    var numero = $('#numeroDePagina').attr('value');
                    console.log(numero);
                    $('#numberOfPages').attr('value', numero);
                    makePagination('/Resultados/TableMuestraIngresoResultado');
                }
            });
        }
    });



});