$(document).ready(function () {
    $('form').submit(function (e) {
        var Desde = $('#Desde').val();
        var Hasta = $('#Hasta').val();
        if (!ValidarFecha(Desde, Hasta)) {
            e.preventDefault(e);
        }
    });
    function ValidarFecha(Desde, Hasta) {
        valid = false;
        $.ajax({
            url: '/Resultados/ValidarFechas',
            data: { Desde: Desde, Hasta: Hasta },
            method: 'get',
            async: false,
            dataType: 'html',
            success: function (data) {
                console.log(data)
                if (data === '""') {
                    $('span[data-valmsg-for="Desde"').html('');
                    valid = true;
                } else {
                    $('span[data-valmsg-for="Desde"').html(data);
                }
            }
        });
        return valid;
    }
});