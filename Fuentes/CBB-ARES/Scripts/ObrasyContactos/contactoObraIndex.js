$(document).ready(function () {
    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="sel"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $("#editcont").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/ContactoObras/Edit/' + link);
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No se puede modificar más de un contacto de obra.</div>');
            event.preventDefault();
        }
        if (nbrChecked == 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay contacto seleccionado.</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") == "/ContactoObras/Edit/") {
            event.preventDefault();
        }
    });

    $("#deletecont").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;

        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/ContactoObras/Delete/' + link);
        }

        if (nbrChecked > 1) {
            var idLabSelected = "";
            $('input[type="checkbox"][name="sel"]:checked').each(function () {
                idLabSelected += $(this).val() + "-";
            });
            dataToDelete = idLabSelected.slice(0, idLabSelected.length - 1);
            $(this).attr("href", '/ContactoObras/DeleteList?ls="' + dataToDelete + '"');
        }
       
        if (nbrChecked == 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay Contacto seleccionado</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") == "/ContactoObras/Delete/") {
            event.preventDefault();
        }
    });
});

$(document).ready(function () {
    $('#tableObra').dataTable({
        "order": [[1, 'desc']],
        "bLengthChange": false,
        "searching": false,
        "info": false,
        "ordering":false,
        "columnDefs": [{
            "orderable": false, "targets": 0
        }],
        "scrollX": true
    });
});