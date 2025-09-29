$(document).ready(function () {
    var $body = $('body');

    $('input[type = "checkbox"][name = "sel"]').on('click', function () {
        //loading modal
        $body.addClass("loading");

        $('input[type="checkbox"][name = "sel"]').each(function () {
            $(this).prop('checked', false);
        });
        $(this).prop('checked', true);
        var valObra = $(this).val();
        if (valObra == 0) {
            var codObra = $(this).closest('td').next('td').text();
            $.ajax({
                url: '/Obras/ShowContactsExt',
                data: { idObra: valObra, codObra: codObra },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#tableContactosObras').html(data);
                    $body.removeClass("loading");
                    $("html, body").animate({ scrollTop: $(document).height() }, "slow");
                }
            });
        } else {
            $.ajax({
                url: '/Obras/ShowContacts',
                data: { idObra: valObra },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#tableContactosObras').html(data);
                    $body.removeClass("loading");
                    $("html, body").animate({ scrollTop: $(document).height() }, "slow");
                }
            });
        }
    });
});