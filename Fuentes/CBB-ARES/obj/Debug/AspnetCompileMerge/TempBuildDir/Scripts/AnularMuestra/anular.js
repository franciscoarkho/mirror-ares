$(document).ready(function () {

    $('#boton').attr("disabled", true);
    $("#observacion").focus();
    $("#observacion").focusout(function () {

        if ($("#observacion").val().length < 1) {

            $('span[data-valmsg-for="observacion"]').html('El campo no debe estar vacio.');
            $("#observacion").focus();
        } else {
            $('span[data-valmsg-for="observacion"]').html('');

            $('#boton').attr("disabled", false);
        }
    });

    $('#boton').click(function () {
        if (($("#Anular").val().length < 1)) {
            $('span[data-valmsg-for="certif"]').html('El archivo no debe estar vacio.');
            $('#boton').attr("disabled", true);
        }
        if (($("#observacion").val().length < 1)) {
            $('span[data-valmsg-for="observacion"]').html('El campo no debe estar vacio.');
            $('#boton').attr("disabled", true);
        }
    });
    $('#Anular').change(function () {
        var input = $(this)[0];
        if (input.files && input.files[0]) {
            var name_file = input.files[0].name;
            var extension = name_file.substr((name_file.lastIndexOf('.') + 1));
            if (extension != 'pdf') {
                resetFormInput($(input));
                $('span[data-valmsg-for="certif"]').html('El archivo debe tener un formato pdf.');
            } else {
                $('span[data-valmsg-for="certif"]').html('');
                if ($("#observacion").val().length < 1) { $('#boton').attr("disabled", true); } else {
                    $('#boton').attr("disabled", false);
                }
            }
        }

        function resetFormInput(e) {
            e.wrap('<form>').closest('form').get(0).reset();
            e.unwrap();
        }
    });
});