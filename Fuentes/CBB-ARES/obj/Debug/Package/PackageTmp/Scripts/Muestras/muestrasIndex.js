$(document).ready(function () {
    var $body = $('body');

    //if browser does not provide a date picker by itself, we set the jquery-ui datepicker
    /*if (!Modernizr.inputtypes.date) {
        $('input[type=date]').datepicker({
            dateFormat: "yy-mm-dd",
            altFormat: "dd/mm/yy"
        });
    }*/

    makePagination('/Muestras/TableMuestra');

    $('#searchObra').on('click', function () {
        $body.addClass("loading");
        var numSearch = $('#numSearchObra').val();

        if (numSearch == "" || numSearch == null) {
            $body.removeClass("loading");
            return;
        }
        $.ajax({
            url: '/Muestras/SearchByObra',
            data: { codObra: numSearch },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#page').html(data);
                setTimeOutForTable();
                $body.removeClass("loading");
            }
        });
    });

    $("#numSearchObra").keypress(function (e) {
        if (e.which == 13) {
            $body.addClass("loading");
            var numSearch = $('#numSearchObra').val();
            if (numSearch == "" || numSearch == null) {
                $body.removeClass("loading");
                return;
            }
            $.ajax({
                url: '/Muestras/SearchByObra',
                data: { codObra: numSearch },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#page').html(data);
                    setTimeOutForTable();
                    $body.removeClass("loading");
                }
            });
        }
    });

    $('#searchMuestra').on('click', function () {
        $body.addClass("loading");
        var numSearch = $('#numSearchMuestra').val();
        if (numSearch == "" || numSearch == null) {
            $body.removeClass("loading");
            return;
        }

        $.ajax({
            url: '/Muestras/SearchByMuestra',
            data: { numMuestra: numSearch },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $body.removeClass("loading");
                $('#page').html(data);
            }
        });
    });

    $('#numSearchMuestra').keypress(function (e) {
        if (e.which == 13) {
            $body.addClass("loading");
            var numSearch = $('#numSearchMuestra').val();
            if (numSearch == "" || numSearch == null) {
                $body.removeClass("loading");
                return;
            }
            $.ajax({
                url: '/Muestras/SearchByMuestra',
                data: { numMuestra  : numSearch },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    setTimeOutForTable();
                    $('#page').html(data);
                    $body.removeClass("loading");
                }
            });
        }
    });

    $('#searchDate').on('click', function () {
        $body.addClass("loading");
        var from_date_string = $('#fromDate').val();
        var to_date_string = $('#toDate').val();

        var from_date = new Date(from_date_string);
        var to_date = new Date(to_date_string);

        var fromDateValid = (from_date instanceof Date && !isNaN(from_date.valueOf()))
        var toDateVaild = (to_date instanceof Date && !isNaN(to_date.valueOf()))

        var from_date_iso = "";
        if (fromDateValid) {
            from_date_iso = from_date.toISOString();
        }

        var to_date_iso = "";
        if (toDateVaild) {
            to_date_iso = to_date.toISOString();
        }

        $.ajax({
            url: '/Muestras/SearchByDate',
            data: {
                fromDateIso: from_date_iso,
                toDateIso: to_date_iso
            },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#page').html(data);
                setTimeOutForTable();
                $body.removeClass("loading");
            },
        });
    });

    $('.fichaMuestraLink').on('click', function () {
        $body.addClass("loading");
    });
    function alertFunc() {
        var resultado = window.confirm('Se ha superado el tiempo de espera, desea salir?');
        if (resultado === true) {
            $body.removeClass("loading");

        } else {
            window.alert('Continua');
        }
    }
    function setTimeOutForTable() {
        setTimeout(function () {
            //$('#tableCRUD').dataTable({
            //    "order": [[1, 'desc']],
            //    "searching": false,
            //    "iDisplayLength": 5,
            //    "info": false,
            //    "pagingType": "numbers",
            //    "bLengthChange": false,
            //    "ordering": false, 
            //    "columnDefs": [{
            //        "orderable": false, "targets": [0,1,2,3,4,5,6]
            //    }]
            //});
            //$('.btn-page').hide();

            alertFunc() }, 300000);
    }
});