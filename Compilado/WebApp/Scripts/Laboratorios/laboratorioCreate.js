$(document).ready(function () {

    /*
    I. Users management
     _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
    */

    $('#user-add').css('display', 'none');

    $('#triggerUsuariosInterface').on("click", function () {
        $('#user-add').css('display', 'block');
    });
   
    //At the begenning the table is empty
    $('#tableUsersLab').hide();
    //Delete all empty data from the table
    $('tbody').children().find("td:nth-child(2):empty").parent().remove();

    //Hide all user forms
    $('.userAddClass').css('display', 'none');
    //Display 'add user' form
    var compt = 0;
    $('#createUserLab').on("click", function () {
        $('#alert_placeholder').html('');
        compt = $('#tableUsersLab tr').length;
        $('.userAddClass').css('display', 'none');
        $('#addUsuarioDialog_' + compt).css('display', 'block');
        $('.addUserBtn').css('display', 'block');
        $('.editUserBtn').css('display', 'none');
    });
    $('#select_all').change(function () {
        var checkboxes = $('input[type="checkbox"][name="sel"]');
        if ($(this).is(':checked')) {
            checkboxes.prop('checked', true);
        } else {
            checkboxes.prop('checked', false);
        }
    });

    $('.addUserBtn').on("click", function () {
        $('#tableUsersLab').show();
        $('#alert_placeholder').html('');
        var val = $(this).val();

        //usuario, mail, contraseña no deben ser vacillos. Si no es el caso, la funcion se para
        if ($('input#usuarios_' + val + '__usuario').val() == '') {
            $('span[data-valmsg-for="usuarios[' + val + '].usuario"').html('Este campo es requirido.');
            return;
        }
        if ($('input#usuarios_' + val + '__email').val() == '') {
            $('span[data-valmsg-for="usuarios[' + val + '].email"').html('Este campo es requirido.');
            return;
        }
        if ($('input#usuarios_' + val + '__clave').val() == '') {
            $('span[data-valmsg-for="usuarios[' + val + '].clave"').html('Este campo es requirido.');
            return;
        }

        $('#addUsuarioDialog_' + val).css('display', 'none');
        var name = $('input#usuarios_' + val + '__usuario').val();
        var mail = $('input#usuarios_' + val + '__email').val();
        var phone = $('input#usuarios_' + val + '__telefono').val();
        var rol = $('#usuarios_' + val + '__rol').find(":selected").text();
        var estado = $('input#usuarios_' + val + '__estado').is(':checked');

        var checkEstado = '';
        if (estado === true) {
            checkEstado = '<input checked="checked" class="check-box" disabled="disabled" type="checkbox">';
        } else if (estado === false) {
            checkEstado = '<input class="check-box" disabled="disabled" type="checkbox">';
        }

        $('#tableUsersLab tr:last').after('<tr><td><input name="sel" type="checkbox" value="' + val + '" /></td>' +
            '<td class="td_usuario">' + name + '</td>' +
            '<td class="td_email">' + mail + '</td>' +
            '<td class="td_telefono">' + phone + '</td>' +
            '<td class="td_rol">' + rol + '</td>' +
            '<td class="td_estado">' + checkEstado + '</td>' +
            '</tr>');
        //compt++;
    });

    $('#editUserLab').on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No se puede modificar más de un usuario.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay usuario seleccionado.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 1) {
            $('#alert_placeholder').html('');
            var checked = $('input[type="checkbox"][name="sel"]:checked');
            var row = $(checked).parent().parent();
            var number = $(checked).val();
            $('.userAddClass').css('display', 'none');
            $('#addUsuarioDialog_' + number).css('display', 'block');
            $('.addUserBtn').css('display', 'none');
            $('.editUserBtn').css('display', 'block');

            $('.editUserBtn').on("click", function () {
                $('#addUsuarioDialog_' + number).css('display', 'none');

                var name = $('input#usuarios_' + number + '__usuario').val();
                var mail = $('input#usuarios_' + number + '__email').val();
                var phone = $('input#usuarios_' + number + '__telefono').val();
                var rol = $('#usuarios_' + number + '__rol').find(":selected").text();
                var estado = $('input#usuarios_' + number + '__estado').is(':checked');

                var checkEstado = '';

                if (estado === true) {
                    checkEstado = '<input checked="checked" class="check-box" disabled="disabled" type="checkbox">';
                } else if (estado === false) {
                    checkEstado = '<input class="check-box" disabled="disabled" type="checkbox">';
                }

                var usuarioColumn = row.children('td:nth-child(2)');
                var correoColumn = row.children('td:nth-child(3)');
                var telefonoColumn = row.children('td:nth-child(4)');
                var rolColumn = row.children('td:nth-child(5)');
                var estadoColumn = row.children('td:nth-child(6)');

                $(usuarioColumn).html(name);
                $(correoColumn).html(mail);
                $(telefonoColumn).html(phone);
                $(rolColumn).html(rol);
                $(estadoColumn).html(checkEstado);
            });
        }
    });

    $('#deleteUserLab').on("click", function () {
        nbrChecked = $('input[type="checkbox"][name="sel"]:checked').length;
        if (nbrChecked === 0) {
            $('#alert_placeholder').html('<div class="alert alert-warning">No hay usuario seleccionado.</div>');
            event.preventDefault();
        }
        if (nbrChecked === 1) {
            $('#alert_placeholder').html('');
            var checked = $('input[type="checkbox"][name="sel"]:checked');
            var row = $(checked).parent().parent();
            var number = $(checked).val();
            //we first delete the value "usuario" in the form in order that the user cannot be saved in the database (we rely on validation created in the laboratorioController)
            $('input[id="usuarios_' + number + '__usuario"]').val("");
            $('input#usuarios_' + number + '__clave').val("");
            $('input#usuarios_' + number + '__email').val("");
            $('input#usuarios_' + number + '__telefono').val("");
            $('input#usuarios_' + number + '__direccionObra').val("");
            $('input#usuarios_' + number + '__cuidad').val("");
            $('input#usuarios_' + number + '__comuna').val("");
            //Then we delete the row in the table in display
            $(row).remove();
        }
        if (nbrChecked > 1) {
            $('#alert_placeholder').html('');
            var checks = $('input[type="checkbox"][name="sel"]:checked');
            checks.each(function () {
                var element = $(this);
                var row = $(this).parent().parent();
                var number = $(element).val();
                $('input[id="usuarios_' + number + '__usuario"]').val("");
                $('input#usuarios_' + number + '__email').val("");
                $('input#usuarios_' + number + '__telefono').val("");
                $(row).remove();
            });
        }
    });

    /*
    II. Certificados management
     _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _
    */


    //Hide all upload certifs forms
    $('.certificados').css('display', 'none');
    var numberOfCertifFields = $('.certificados').length;

    $('input#certificado').change(function () {
        if ($(this).is(':checked')) {
            $('#certificado_0').css('display', 'block');
        } else if ($(this).not(':checked')) {
            $('.certificados').css('display', 'none');
        }
    });

    $('.certifField').change(function () {
        var input = $(this)[0];
        if (input.files && input.files[0]) {
            var name_file = input.files[0].name;
            var extension = name_file.substr((name_file.lastIndexOf('.') + 1));
            var id_elt = $(input).attr('id');
            if (extension != 'pdf') {
                resetFormInput($(input));
                $('span[data-valmsg-for="' + id_elt + '"]').html('El archivo debe tener un formato pdf.');
            } else {
                $('span[data-valmsg-for="' + id_elt + '"]').html('');

                //display following input
                var compt = $(this).attr('id').split('_')[1];
                var incr = parseInt(compt) + 1;
                if ($(this).length > 0) {
                    $('#certificado_' + incr).css('display', 'block');
                }
            }
        }
    });

    function resetFormInput(e) {
        e.wrap('<form>').closest('form').get(0).reset();
        e.unwrap();
    }

    //III. Display icono

    $('#iconoImg').css('display', 'none');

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
        var input = $(this)[0];
        if (input.files && input.files[0]) {
            var name_file = input.files[0].name;
            var extension = name_file.substr((name_file.lastIndexOf('.') + 1));
            var id_elt = $(input).attr('id');
            if (extension != 'png' && extension != 'jpg' && extension != 'gif') {
                resetFormInput($(input));
                $('span[data-valmsg-for="' + id_elt + '"]').html('El logo debe tener formato de imagen.');
                $('#iconoImg').css('display', 'none');
            } else {
                $('span[data-valmsg-for="' + id_elt + '"]').html('');
                $('#iconoImg').css('display', 'block');
                readURL(this);
            }
        }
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

    //$('#contact_email').on('input', function () {
    //    var input = $(this);
    //    var re = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;
    //    var is_email = re.test(input.val());
    //    if (is_email) { input.removeClass("invalid").addClass("valid"); }
    //    else { input.removeClass("valid").addClass("invalid"); }
    //});


});
