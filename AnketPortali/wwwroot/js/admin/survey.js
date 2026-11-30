/* =========================================================
   Anket listesi – yayın durumu ve silme (AJAX)
   ========================================================= */
$(function () {
    const $page = $('#surveyPage');
    const urls = {
        toggle: $page.data('url-toggle'),
        remove: $page.data('url-delete')
    };

    // Yayın durumunu değiştir
    $page.on('change', '.js-toggle', function () {
        const $sw = $(this);
        const id = $sw.closest('tr').data('id');

        $.post(urls.toggle, { id: id })
            .done(function (res) {
                if (!handleResult(res)) $sw.prop('checked', !$sw.is(':checked'));
            })
            .fail(() => $sw.prop('checked', !$sw.is(':checked')));
    });

    // Anketi sil
    $page.on('click', '.js-delete', function () {
        const $row = $(this).closest('tr');
        const title = $row.find('.js-title').text();
        if (!confirm(`"${title}" anketi, tüm soruları ve yanıtlarıyla birlikte silinecek. Emin misiniz?`)) return;

        $.post(urls.remove, { id: $row.data('id') }).done(function (res) {
            if (handleResult(res)) $row.fadeOut(300, () => $row.remove());
        });
    });
});
