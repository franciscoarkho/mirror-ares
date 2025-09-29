$(document).ready(function () {
    $(document).ready(function () {
        $body = $("body");
        //if browser does not provide a date picker by itself, we set the jquery-ui datepicker
        //if (!Modernizr.inputtypes.date) {
        //    $('input[type=date]').datepicker({
        //        dateFormat: "yy-mm-dd",
        //        altFormat: "dd/mm/yy"
        //    });
        //}


        //set the field toFecha to the todays date
        var d = new Date();
        var month = d.getMonth() + 1;
        var day = d.getDate();
        var output = d.getFullYear() + '-' +
            (month < 10 ? '0' : '') + month + '-' +
            (day < 10 ? '0' : '') + day;
        $('#toFecha').attr('value', output);

        $('#initField').on('click', function () {
            $('#searchForm')[0].reset();
        });

        //validation date fields
        $('#fromFecha').change(function () {
            if ($(this).val() == '') {
                $('span[data-valmsg-for="fromFecha"').html('Este campo es requirido.');
            } else {
                $('span[data-valmsg-for="fromFecha"').html('');
            }
        });

        $('#toFecha').change(function () {
            if ($(this).val() == '') {
                $('span[data-valmsg-for="toFecha"').html('Este campo es requirido.');
            } else {
                $('span[data-valmsg-for="toFecha"').html('');
            }
        })
        //validaciones 

        $('#sendFields').on('click', function () {
            var datas = {
                centros: $('#centros').val(),
                grado: $('#grados').val(),
                tipoHormigon: $('#tipoHormigon').val(),
                tamanoMax: $('#tamanoMax').val(),
                nivelConfianza: $('#nivelConfianza').val(),
                cemento: $('#cemento').val(),
                conos: $('#conos').val(),
                colocacion: $('#colocacion').val(),
                edad: $('#edad').val(),
                numGuia: $('#numGuia').val(),
                obra: $('#obra').val(),
                fromFecha: $('#fromFecha').val(),
                toFecha: $('#toFecha').val(),
                fromFecha: $('#fromFecha').val(),
                hormigon: $('#hormigon').val(),
            };

            if ($('#fromFecha').val() == '' || $('#toFecha').val() == '') {
                if ($('#fromFecha').val() == '') {
                    $('span[data-valmsg-for="fromFecha"').html('Este campo es requirido.');
                }
                if ($('#toFecha').val() == '') {
                    $('span[data-valmsg-for="toFecha"').html('Este campo es requirido.');
                }
                
            } else {
                //loading modal petición 
                $body.addClass("loading");
                $.ajax({
                    type: "POST",
                    url: '/Reportes/ReporteTable',
                    data: datas,
                    dataType: 'html',
                    success: function (data) {
                        $('#tableResults').html(data);
                        $body.removeClass("loading");
                    },
                    error: function (request, error) {
                        console.log(error);
                        console.log(arguments);
                    }
                });
            }
        });

        $("form").submit(function (e) {
            if ($('#fromFecha').val() == '' || $('#toFecha').val() == '') {
                e.preventDefault(e);
                if ($('#fromFecha').val() == '') {
                    $('span[data-valmsg-for="fromFecha"').html('Este campo es requirido.');
                }
                if ($('#toFecha').val() == '') {
                    $('span[data-valmsg-for="toFecha"').html('Este campo es requirido.');
                }
            } else {
                $body.addClass("loading");
            }
        });
    });
});