$(document).ready(function () {
    $body = $("body");

    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="sel"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $("#editLab").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/Laboratorios/Edit/' + link);
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No se puede modificar más de un laboratorio.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay laboratorio seleccionado.</div>');
            event.preventDefault();
        }
        if ($(this).attr("href") === "/Laboratorios/Edit/") {
            event.preventDefault();
        }
    });

    $("#deleteLab").on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;

        if (nbrChecked === 1) {
            checked = $('input[type="checkbox"][name="sel"]:checked');
            var link = $(checked).val();
            $(this).attr("href", '/Laboratorios/Delete/' + link);
        }

        if (nbrChecked > 1) {
            var idLabSelected = "";
            $('input[type="checkbox"][name="sel"]:checked').each(function () {
                idLabSelected += $(this).val() + "-";
            });
            dataToDelete = idLabSelected.slice(0, idLabSelected.length - 1);
            $(this).attr("href", '/Laboratorios/DeleteList?ls="' + dataToDelete +'"');
        }
        
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay laboratorio seleccionado.</div>');
            event.preventDefault();
        }

        if ($(this).attr("href") === "/Laboratorios/Delete/") {
            event.preventDefault();
        }
    });

    $('#genXLS').on('click', function () {
        $body.addClass("loading");
        $.ajax({
            url: '/Laboratorios/Excel',
            method: 'post',
            dataType: 'html'
        });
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

//Delay link to excel file to let time to server to generate it
$(function () {
    $('#genXLS').click(function () {
        var link = $(this).attr("href");
        return openFile(link);
    });

    function openFile(a) {
        redirect(a);
        return false;
    }

    function redirect(lnk) {
        setTimeout(function () {
            window.location.href = lnk;
            $body.removeClass("loading");
        }, 3000);
    }
});