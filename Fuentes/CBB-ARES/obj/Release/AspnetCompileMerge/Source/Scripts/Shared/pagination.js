function makePagination(urlActionController) {
    var $body = $('body');
    var numPages = $('#numberOfPages').attr('value');
    var currentPage = 1;
    if (numPages > 1) {
        $('#paginationBtns').append('<button type="button" id="previousPage" class="btn btn-default btn-page pageHelper">Anterior</button>');
        for (var i = 0; i < numPages; i++) {
            var r = i + 1;
            $('#paginationBtns').append('<button type="button" id="page' + r + '" class="btn btn-default btn-page actionPage" data-page="' + r + '">' + r + '</button>');
        }
        $('#paginationBtns').append('<button type="button" id="nextPage" class="btn btn-default btn-page pageHelper">Siguiente</button>');
        updatePages();
    }
    function updatePages() {
        if (numPages > 9) {
            $('.btn-page').hide();
            $('.pageHelper').show();

            for (var i = currentPage; i < currentPage + 3; i++) {
                $('#page' + i).show();
            }

            for (var j = currentPage; j > currentPage - 3; j--) {
                $('#page' + j).show();
            }

            $('#page' + 1).show();
            $('#page' + numPages).show();

            if (currentPage > 4) {
                $('<button type="button" class="btn btn-default btn-page tmp" style="cursor:default;">...</button>').insertAfter('#page' + 1);
            }

            if (currentPage < numPages - 3) {
                $('<button type="button" class="btn btn-default btn-page tmp" style="cursor:default;">...</button>').insertBefore('#page' + numPages);
            }
        }
        $('.actionPage').each(function () {
            $(this).css('background-color', 'white');
            $(this).css('color', 'black');
        });
        $('#page' + currentPage).css('background-color', '#428bca');
        $('#page' + currentPage).css('color', 'white');
    }

    $('#previousPage').on('click', function () {
        if (currentPage > 1) {
            $body.addClass("loading");
            currentPage = currentPage - 1;
            $.ajax({
                url: urlActionController,
                data: { number: currentPage },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#page').html(data);
                    $body.removeClass("loading");
                }
            });
        }
        updatePages();
    });

    $('#nextPage').on('click', function () {
        if (currentPage < numPages) {
            $body.addClass("loading");
            currentPage = currentPage + 1;
            $.ajax({
                url: urlActionController,
                data: { number: currentPage },
                method: 'get',
                dataType: 'html',
                success: function (data) {
                    $('#page').html(data);
                    $body.removeClass("loading");
                }
            });
        }
        updatePages();
    });

    $('.actionPage').on('click', function () {
        $body.addClass("loading");
        currentPage = $(this).data('page');
        updatePages();
        $.ajax({
            url: urlActionController,
            data: { number: currentPage },
            method: 'get',
            dataType: 'html',
            success: function (data) {
                $('#page').html(data);
                $body.removeClass("loading");
            }
        });
    });
}