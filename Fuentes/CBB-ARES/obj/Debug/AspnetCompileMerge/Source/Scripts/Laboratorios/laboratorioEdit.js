$(document).ready(function () {

    if ($('#iconoImg').attr('src') === '#') {
        $('#iconoImg').css('display', 'none');
    }

    if (($('input[type="checkbox"][id="certificado"]')).is(':checked')) {
        $('#btnCertifs').css('display', 'block');
    } else {
        $('#btnCertifs').css('display', 'none');
    }

    $('input[type="checkbox"][id="certificado"]').change(function () {
        if ($(this).is(':checked')) {
            $('#btnCertifs').css('display', 'block');
        } else {
            $('#btnCertifs').css('display', 'none');
        }
    });
    

    //mostrar imagen cuando el usuario sube una
    function readURL(input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $('#iconoImg').attr('src', e.target.result);
            };
            reader.readAsDataURL(input.files[0]);
        }
    }

    $("#iconoUpload").change(function () {
        $('#iconoImg').css('display', 'block');
        readURL(this);
    });


    //IV. Validate RUT   

    var Fn = {
        // Valida el rut con su cadena completa "XXXXXXXX-X"
        validaRut: function (rutCompleto) {
            rutCompleto = rutCompleto.replace("‐", "-");
            if (!/^[0-9]+[-|‐]{1}[0-9kK]{1}$/.test(rutCompleto))
                return false;
            var tmp = rutCompleto.split('-');
            var digv = tmp[1];
            var rut = tmp[0];
            if (digv === 'K') digv = 'k';
            return (Fn.dv(rut) == digv);
        },
        dv: function (T) {
            var M = 0, S = 1;
            for (; T; T = Math.floor(T / 10))
                S = (S + T % 10 * (9 - M++ % 6)) % 11;
            return S ? S - 1 : 'k';
        }
    }


    $('#rut').change(function () {
        var rut = $('#rut').val();
        if (rut == "") {
            $('span[data-valmsg-for="rut"]').html('El campo RUT es requirdo.');
        }

        if (Fn.validaRut(rut)) {
            $('span[data-valmsg-for="rut"]').html('');
        } else {
            $('span[data-valmsg-for="rut"]').html('El RUT entregado no es correcto.');
        }
    });

});