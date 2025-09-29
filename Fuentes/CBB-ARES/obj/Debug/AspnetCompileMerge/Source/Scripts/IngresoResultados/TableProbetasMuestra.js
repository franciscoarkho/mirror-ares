
$(document).ready(function () {
    
    //------ Certificados
    if ($('#activateFile').is(':checked')) {
        $('.certifFile').css('display', 'block');
        $('.noFile').css('display', 'none');
    } else {
        $('.certifFile').css('display', 'none');
        $('.noFile').css('display', 'block');
    }

    $('#activateFile').change(function () {
        var ch = $(this).is(':checked')
        if (ch == true) {
            $('.certifFile').css('display', 'block');
            $('.noFile').css('display', 'none');
        } else {
            $('.certifFile').css('display', 'none');
            $('.noFile').css('display', 'block');
        }
    });


    $('#certifFile').change(function () {
        var input = $(this)[0];
        if (input.files && input.files[0]) {
            var name_file = input.files[0].name;
            var extension = name_file.substr((name_file.lastIndexOf('.') + 1));
            var id_elt = $(input).attr('id');
            if (extension.toLowerCase() != 'pdf') {
                resetFormInput($(input));
                $('span[data-valmsg-for="' + id_elt + '"]').html('El archivo debe tener un formato pdf.');
            } else {
                $('span[data-valmsg-for="' + id_elt + '"]').html('');
            }
        }
    });

    function resetFormInput(e) {
        e.wrap('<form>').closest('form').get(0).reset();
        e.unwrap();
    }


    //-- ----------
    //Date

    //if browser does not provide a date picker by itself, we set the jquery-ui datepicker
    if (!Modernizr.inputtypes.date) {
        $('input[type=date]').datepicker({
            dateFormat: "yy-mm-dd",
            altFormat: "dd/mm/yy"
        });
    }

    $('.fecha').change(function () {
        //update the edad field
        var new_date = $(this).val();
        var date_muestra = $('#dateMuestra').attr('value');

        var objNewDate = new Date(new_date);
        var objDateMuestra = new Date(date_muestra);

        var diff = new Date(objNewDate - objDateMuestra).getTime();
        var msToDays = 1000 * 60 * 60 * 24;
        var diff_days = diff / msToDays;
        if (diff_days < 0) {
            $(this).closest('td').next('td').html(0);
        } else {
            $(this).closest('td').next('td').html(diff_days);
        }

    });

    function checkFieldsInt() {
        
        Json.complete(function () {
            return valid;
        });
        return valid;
    }

    $("form").submit(function (e) {
        var valid = true;
        var inputFileCertif = $("#certifFile");
        if ($("#certifFile")[0].files.length = 0 && $('#activateFile').prop('checked')) {
            valid = false;
            $('span[data-valmsg-for="certifFile"]').html("agregue un archivo o desmarque 'subir certificado'")
        }
        $("input.int:text").each(function () {
            var currentName = $(this).attr('name');
            var campo = currentName.split(".");
            var value = $(this).val();
            var valueFloat = parseFloat(value);
            var minDensidad = $("#minDensidad").val();
            var maxDensidad = $("#maxDensidad").val();
            var minResistencia = $("#minResistencia").val();
            var maxResistencia = $("#maxResistencia").val();
            console.log(minDensidad);

            if (typeof valueFloat != 'number' || (isNaN(valueFloat) && value != "")) {
                valid = false;
                $('span[data-valmsg-for="' + currentName + '"').html('El valor debe ser numerico');
            } else if (campo[1] == "densidad" && (valueFloat < $("#minDensidad").val() || valueFloat > $("#maxDensidad").val())) {
                valid = false;
                $('span[data-valmsg-for="' + currentName + '"').html('El valor debe ser entre ' + $("#minDensidad").val() + ' y ' + $("#maxDensidad").val());
            } else if (campo[1] == "resistencia" && (valueFloat < $("#minResistencia").val() || valueFloat > $("#maxResistencia").val())) {
                valid = false;
                $('span[data-valmsg-for="' + currentName + '"').html('El valor debe ser entre ' + $("#minResistencia").val() + ' y ' + $("#maxResistencia").val());
            } else {
                $('span[data-valmsg-for="' + currentName + '"').html('');
            }
        });
        if (valid == false) {
            console.log("dsadd")
            e.preventDefault(e);
        }
    });
});

        
