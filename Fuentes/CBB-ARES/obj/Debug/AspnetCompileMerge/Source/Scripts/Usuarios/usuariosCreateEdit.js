$(document).ready(function () {

    function isRolAres(intRol) {
        var values_lab = [0, 1, 2];
        var r = $.inArray(intRol, values_lab);
        return r == -1;
    }

    //hide centro field or lab field at the beginning
    var rolSelectedInit = $('#rol');
    var valRol = $(rolSelectedInit).children(':selected').val();
    var valRolint = parseInt(valRol);
    var value_jefe = 4;
    if (valRolint == value_jefe) {
        $('#rowLabUser').css('display', 'none');
        $('#rowCentroUser').css('display', 'block');
    } else {
        if (isRolAres(valRolint)) {
            $('#rowLabUser').css('display', 'none');
        } else {
            $('#rowLabUser').css('display', 'block');
            $('#rowCentroUser').css('display', 'none');
        }
    }

    $('input#usuario').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="usuario"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="usuario"').html('');
        }
    });
    $('input#clave').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="clave"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="clave"').html('');
        }
    });
    $('input#email').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="email"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="email"').html('');
        }
    });
    $('#idLaboratorio').change(function () {
        if ($(this).val() == '') {
            $('span[data-valmsg-for="laboratorio"').html('Este campo es requirido.');
        } else {
            $('span[data-valmsg-for="laboratorio"').html('');
        }
    });

    function checkFields() {
        var testFields = true;
        if ($('input#usuario').val() == '') {
            $('span[data-valmsg-for="usuario"').html('Este campo es requirido.');
            testFields = false;
        }
        if ($('input#clave').val() == '') {
            $('span[data-valmsg-for="clave"').html('Este campo es requirido.');
            testFields = false;
        }
        if ($('input#email').val() == '') {
            $('span[data-valmsg-for="email"').html('Este campo es requirido.');
            testFields = false;
        }
        
        var valRol = $($('#rol')).children(':selected').val();
        var valRolInt = parseInt(valRol);
        if (!isRolAres(valRolInt)) {
            //new user has lab rol; the field lab must not be empty
            var labInput = $('#idLaboratorio');
            if (labInput.val() == '') {
                $('span[data-valmsg-for="laboratorio"').html('Este campo es requirido.');
                testFields = false;
            }
        }
        return testFields;
    }

    $("form").submit(function (e) {
        if (!checkFields()) {
            e.preventDefault(e);
        }
    });

    //Show Laboratorio choice field only if the user has a rol from within a lab
    $('#rol').change(function () {
        var valRol = $(this).children(':selected').val();
        var valRolInt = parseInt(valRol);
        if (isRolAres(valRolInt)) {
            $('#rowLabUser').css('display', 'none');
            $('#idLaboratorio').val('');
        } else {
            $('#rowLabUser').css('display', 'block');
        }
    });

    //Show centro choice field only if the user has a jefePlanta rol
    $('#rol').change(function () {
        var valRol = $(this).children(':selected').val();
        var valRolInt = parseInt(valRol);
        var value_jefe = 4;
        if (valRolInt == value_jefe) {
            //show centro field
            $('#rowCentroUser').css('display', 'block');
            $('span[data-valmsg-for="laboratorio"').html('');
        } else {
            $('#rowCentroUser').css('display', 'none');
            $('span[data-valmsg-for="laboratorio"').html('');
        }
    });
});
