$(document).ready(function () {
    $("#btnNuevo").click(function () {
        console.log('btnNuevo .. In');
         var numero = document.getElementById("guia_numeroGuia").value;
         var fecha = document.getElementById("guia_fecha").value;
         $('.resultado').remove();
         $("#cargaGuia").append($("<div>").attr("class", "loader")).append($("</div>"));
         $("#cargaGuia").load('/IngresoMuestra/Confirmacion/?numeroGuia=' + numero + '&fecha=' + fecha);
         //$("#cargaGuia").show();
     });



});

