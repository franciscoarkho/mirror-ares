$(document).ready(function () {
    var $body = $('body');
    $('#tableCRUD').dataTable({
        "bPaginate": false,
        "bInfo": false,
        "searching": false,
        "order": [[1, 'desc']],
        "columnDefs": [{
            "orderable": false, "targets": 0
        }]
    });
    // al pulsar en el check  de la muestra activo le spinner y busco las probestas
    $('input[type = "checkbox"][name = "sel"]').on('click', function () {
        $body.addClass("loading");
        $('input[type="checkbox"][name = "sel"]').each(function () {
            $(this).prop('checked', false);
        });
        $(this).prop('checked', true);
        var valMuestra = $(this).val();
        $.ajax({
            url: '/Resultados/ShowResultados',//llego a show resultandos
            data: { idMuestra: valMuestra },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#TableProbetasMuestra').html(data);
                $body.removeClass("loading");
                $("html, body").animate({ scrollTop: $('#TableProbetasMuestra').offset().top }, "slow");
            }
        });
    });
});