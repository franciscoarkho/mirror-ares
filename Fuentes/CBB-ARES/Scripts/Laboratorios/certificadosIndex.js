$(document).ready(function () {
    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="sel"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $("#editCertif").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var idCertif = $(checked).val();
            var idLab = $('#idLab').attr("value");
            $(this).attr("href", '/Certificados/Edit?idLab=' + idLab + '&idCertif=' + idCertif);
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No se puede modificar más de un certificado.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay certificado seleccionado.</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") === "/Certificados/Edit/") {
            event.preventDefault();
        }
    });

    $("#deleteCertif").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        var idLab = $('#idLab').attr("value");

        if (nbrChecked === 1) {
            
            
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var idCertif = $(checked).val();
            var link = $(checked).val();
            $(this).attr("href", '/Certificados/Delete?idLab=' + idLab + '&idCertif=' + idCertif);
        }

        if (nbrChecked > 1) {
            var idCertifsSelected = "";
            $('input[type="checkbox"][name="sel"]:checked').each(function () {
                idCertifsSelected += $(this).val() + "-";
            });
            dataToDelete = idCertifsSelected.slice(0, idCertifsSelected.length - 1);
            $(this).attr("href", '/Certificados/DeleteList?ls="' + dataToDelete + '"');
        }

        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay certificado seleccionado.</div>');
            event.preventDefault();
        }

        if ($(this).attr("href") === "/Certificados/Delete/") {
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