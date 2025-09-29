var extensionInputFile = "";
var idInputFile = "";
var maxInputFile = 0;
var nameInputFile = "";
var inputFile = "";
$('input[type=file]').change(function () {
    inputFile = $(this)[0];
    if (inputFile.files && inputFile.files[0]) {
        nameInputFile = inputFile.files[0].name;
        extensionInputFile = nameInputFile.substr((nameInputFile.lastIndexOf('.') + 1));
        if (extensionInputFile == 'pdf') {
            maxInputFile = @System.Configuration.ConfigurationManager.AppSettings["MaxCertificado"] * 1024;
            if ($(this).get(0).files[0].size > maxInputFile) {
                idInputFile = $(this).attr('id')
                $('span[data-valmsg-for="' + idInputFile + '"]').html('El archivo debe tener un tamaño menor a ' + (maxInputFile / 1048576) + ' MB');
                $(this).val(null);
            }
        } else {
            maxInputFile = @System.Configuration.ConfigurationManager.AppSettings["MaxFoto"] * 1024;
            if ($(this).get(0).files[0].size > maxInputFile) {
                idInputFile = $(this).attr('id')
                $('span[data-valmsg-for="' + idInputFile + '"]').html('El archivo debe tener un tamaño menor a ' + (maxInputFile / 1048576) + ' MB');
                $(this).val(null);
            }
        }
    }
});