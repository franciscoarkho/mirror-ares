$(document).ready(function () {
    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="selCont"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $("#editcont").on("click", function (e) {
        nbrChecked = $('input[type="checkbox"][name="selCont"]:checked').length;
        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="selCont"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/ContactoObras/Edit/' + link);
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder_contacts').html('<div class="alert alert-warning">No se puede modificar más de un contacto de obra.</div>');
            event.preventDefault();
        }
        if (nbrChecked == 0) {
            $('#alert_placeholder_contacts').html('<div class="alert alert-warning">No hay contacto seleccionado.</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") == "/ContactoObras/Edit/") {
            e.preventDefault();
        }
    });

    $("#deletecont").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="selCont"]:checked').length;

        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="selCont"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/ContactoObras/Delete/' + link);
        }

        if (nbrChecked > 1) {
            var idLabSelected = "";
            $('input[type="checkbox"][name="selCont"]:checked').each(function () {
                idLabSelected += $(this).val() + "-";
            });
            dataToDelete = idLabSelected.slice(0, idLabSelected.length - 1);
            $(this).attr("href", '/ContactoObras/DeleteList?ls="' + dataToDelete + '"');
        }

        if (nbrChecked == 0) {
            $('#alert_placeholder_contacts').html('<div class="alert alert-warning">No hay contacto seleccionado</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") == "/ContactoObras/Delete/") {
            event.preventDefault();
        }
    });
});