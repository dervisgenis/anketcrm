/* =========================================================
   Kategori yönetimi – AJAX ile CRUD
   ========================================================= */
$(function () {
    const $page = $('#categoryPage');
    const urls = {
        list: $page.data('url-list'),
        get: $page.data('url-get'),
        save: $page.data('url-save'),
        remove: $page.data('url-delete')
    };
    const modal = new bootstrap.Modal('#categoryModal');
    let categories = [];

    // ---- Listeyi sunucudan çek ----
    function loadCategories() {
        $.getJSON(urls.list).done(function (data) {
            categories = data;
            render();
        });
    }

    // ---- Tabloyu çiz (arama filtresi uygulanır) ----
    function render() {
        const term = ($('#categorySearch').val() || '').toLocaleLowerCase('tr');
        const list = categories.filter(c => c.name.toLocaleLowerCase('tr').includes(term));
        $('#categoryCount').text(list.length);

        if (!list.length) {
            $('#categoryTableBody').html('<tr><td colspan="5" class="text-center text-secondary py-4">Kayıt bulunamadı.</td></tr>');
            return;
        }

        const rows = list.map(c => `
            <tr data-id="${c.id}">
                <td>
                    <div class="fw-semibold">${escapeHtml(c.name)}</div>
                    <div class="small text-secondary">${escapeHtml(c.description || '—')}</div>
                </td>
                <td class="text-center">${c.surveyCount}</td>
                <td>${c.isActive
                    ? '<span class="badge text-bg-success-soft">Aktif</span>'
                    : '<span class="badge text-bg-secondary-soft">Pasif</span>'}</td>
                <td>${c.createdAt}</td>
                <td class="text-end text-nowrap">
                    <button class="btn btn-sm btn-light js-edit" title="Düzenle"><i class="bi bi-pencil"></i></button>
                    <button class="btn btn-sm btn-light text-danger js-delete" title="Sil"><i class="bi bi-trash"></i></button>
                </td>
            </tr>`).join('');
        $('#categoryTableBody').html(rows);
    }

    function openModal(title, item) {
        $('#categoryModalTitle').text(title);
        $('#cId').val(item ? item.id : 0);
        $('#cName').val(item ? item.name : '').removeClass('is-invalid');
        $('#cDescription').val(item ? (item.description || '') : '');
        $('#cIsActive').prop('checked', item ? item.isActive : true);
        modal.show();
        setTimeout(() => $('#cName').trigger('focus'), 300);
    }

    // ---- Olaylar ----
    $('#categorySearch').on('input', render);

    $('#btnNewCategory').on('click', () => openModal('Yeni Kategori', null));

    $('#categoryTableBody').on('click', '.js-edit', function () {
        const id = $(this).closest('tr').data('id');
        $.getJSON(urls.get, { id: id }).done(function (res) {
            if (!res.success) return handleResult(res);
            openModal('Kategoriyi Düzenle', res.data);
        });
    });

    $('#categoryTableBody').on('click', '.js-delete', function () {
        const $row = $(this).closest('tr');
        const name = $row.find('.fw-semibold').text();
        if (!confirm(`"${name}" kategorisi silinsin mi?`)) return;

        $.post(urls.remove, { id: $row.data('id') }).done(function (res) {
            if (handleResult(res)) {
                $row.fadeOut(250, loadCategories);
            }
        });
    });

    $('#categoryForm').on('submit', function (e) {
        e.preventDefault();
        const name = $('#cName').val().trim();
        if (!name) {
            $('#cName').addClass('is-invalid');
            return;
        }

        const $btn = $('#btnSaveCategory').prop('disabled', true);
        $.post(urls.save, {
            Id: $('#cId').val(),
            Name: name,
            Description: $('#cDescription').val(),
            IsActive: $('#cIsActive').is(':checked')
        }).done(function (res) {
            if (handleResult(res)) {
                modal.hide();
                loadCategories();
            }
        }).always(() => $btn.prop('disabled', false));
    });

    loadCategories();
});
