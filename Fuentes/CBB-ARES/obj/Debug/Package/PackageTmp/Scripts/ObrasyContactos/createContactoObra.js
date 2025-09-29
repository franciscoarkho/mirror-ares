$(document).ready(function () {

    $('input#nombre').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="nombre"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="nombre"').html('');
        }
    });
    $('input#email').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="email"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="email"').html('');
        }
    });

    function checkFields() {
        var testFields = true;
        if ($('input#nombre').val() == '') {
            $('span[data-valmsg-for="nombre"').html('Este campo es requirido.');
            testFields = false;
        }
        if ($('input#email').val() == '') {
            $('span[data-valmsg-for="email"').html('Este campo es requirido.');
            testFields = false;
        }
        return testFields;
    }

    $("form").submit(function (e) {
        if (!checkFields()) {
            e.preventDefault(e);
        }
    });

});