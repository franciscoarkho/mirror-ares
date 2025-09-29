$(document).ready(function () {
    $('#resultados').change(function () {
        var input = $(this)[0];
        if (input.files && input.files[0]) {
            var name_file = input.files[0].name;
            var extension = name_file.substr((name_file.lastIndexOf('.') + 1));
            if (extension != 'xlsx') {
                resetFormInput($(input));
                $('span[data-valmsg-for="resultados"]').html('El archivo debe tener un formato xlsx.');
            } else {
                $('span[data-valmsg-for="resultados"]').html('');
            }
        }
    });

    function resetFormInput(e) {
        e.wrap('<form>').closest('form').get(0).reset();
        e.unwrap();
    }
});