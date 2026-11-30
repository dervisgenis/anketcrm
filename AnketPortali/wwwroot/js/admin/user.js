/* =========================================================
   Kullanıcı yönetimi – durum, rol ve silme (AJAX)
   ========================================================= */
$(function () {
    const $page = $('#userPage');
    const urls = {
        toggle: $page.data('url-toggle'),
        role: $page.data('url-role'),
        remove: $page.data('url-delete')
    };

    // Aktif / pasif
    $page.on('change', '.js-toggle', function () {
        const $sw = $(this);
        $.post(urls.toggle, { id: $sw.closest('tr').data('id') })
            .done(res => { if (!handleResult(res)) $sw.prop('checked', !$sw.is(':checked')); })
            .fail(() => $sw.prop('checked', !$sw.is(':checked')));
    });

    // Rol değiştir
    $page.on('change', '.js-role', function () {
        const $sel = $(this);
        const previous = $sel.data('current');
        $.post(urls.role, { id: $sel.closest('tr').data('id'), role: $sel.val() })
            .done(res => {
                if (handleResult(res)) $sel.data('current', $sel.val());
                else $sel.val(previous);
            })
            .fail(() => $sel.val(previous));
    });

    // Sil
    $page.on('click', '.js-delete', function () {
        const $row = $(this).closest('tr');
        const name = $row.find('.js-name').text().trim();
        if (!confirm(`"${name}" kullanıcısı ve oluşturduğu tüm anketler silinecek. Emin misiniz?`)) return;

        $.post(urls.remove, { id: $row.data('id') }).done(res => {
            if (handleResult(res)) $row.fadeOut(300, () => $row.remove());
        });
    });
});
