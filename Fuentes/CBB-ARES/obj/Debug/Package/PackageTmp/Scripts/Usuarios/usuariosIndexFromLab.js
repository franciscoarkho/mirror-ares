$(document).ready(function () {
    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="sel"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $("#editUser").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var idUser = $(checked).val();
            var idLab = $('#idLab').attr("value");
            $(this).attr("href", '/Usuarios/EditFromLab?idLab=' + idLab + '&idUser=' + idUser);
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No se puede modificar más de un usuario.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay usuario seleccionado.</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") === "/Usuarios/Edit/") {
            event.preventDefault();
        }
    });

    $("#deleteUser").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;

        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/Usuarios/DeleteFromLab?id=' + link);
        }

        if (nbrChecked > 1) {
            var idUserSelected = "";
            $('input[type="checkbox"][name="sel"]:checked').each(function () {
                idUserSelected += $(this).val() + "-";
            });
            dataToDelete = idUserSelected.slice(0, idUserSelected.length - 1);
            $(this).attr("href", '/Usuarios/DeleteListFromLab?ls="' + dataToDelete + '"');
        }

        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay usuario seleccionado.</div>');
            event.preventDefault();
        }

        if ($(this).attr("href") === "/Usuarios/Delete/") {
            event.preventDefault();
        }
    });
});

$(document).ready(function () {
    $('#tableCRUD').dataTable({
        "order": [[1, 'desc']],
        "bLengthChange": false,
        "searching": false,
        "info": false,
        "ordering": false,
        "columnDefs": [{
            "orderable": false, "targets": [0, 1, 2, 3, 4, 5, 6]
        }],
        "scrollX": true
    });
});