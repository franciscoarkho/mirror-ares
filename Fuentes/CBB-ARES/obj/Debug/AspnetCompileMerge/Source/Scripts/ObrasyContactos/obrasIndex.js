$(document).ready(function () {
    makePagination('/Obras/TableObras');

    $('#searchObra').on('click', function () {
        var numSearch = $('#numSearch').val();
        $.ajax({
            url: '/Obras/SearchObra',
            data: { codObra: numSearch },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#page').html(data);
            }
        });
    });

    $("#numSearch").keypress(function (e) {
        if (e.which == 13) {
            var numSearch = $('#numSearch').val();
            $.ajax({
                url: '/Obras/SearchObra',
                data: { codObra: numSearch },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#page').html(data);
                }
            });
        }
    });
});