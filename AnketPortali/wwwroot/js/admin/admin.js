/* =========================================================
   Yönetim paneli ortak JavaScript
   ========================================================= */

// Tüm jQuery AJAX isteklerine anti-forgery token başlığını ekle
$.ajaxSetup({
    headers: {
        'RequestVerificationToken': $('#antiForgeryForm input[name="__RequestVerificationToken"]').val()
    }
});

// Sunucuya ulaşılamazsa ortak hata mesajı
$(document).ajaxError(function (_e, xhr) {
    if (xhr.status === 401 || xhr.status === 403) {
        showToast('Oturumunuzun süresi dolmuş olabilir. Lütfen tekrar giriş yapın.', 'danger');
    } else if (xhr.status !== 0) {
        showToast('Sunucu hatası oluştu (' + xhr.status + ').', 'danger');
    }
});

/** Sağ altta bildirim gösterir. type: success | danger | warning | info */
function showToast(message, type) {
    type = type || 'success';
    const icons = { success: 'bi-check-circle-fill', danger: 'bi-x-circle-fill', warning: 'bi-exclamation-triangle-fill', info: 'bi-info-circle-fill' };
    const $toast = $(`
        <div class="toast align-items-center text-bg-${type} border-0" role="alert">
            <div class="d-flex">
                <div class="toast-body"><i class="bi ${icons[type] || icons.info} me-2"></i></div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    $toast.find('.toast-body').append(document.createTextNode(message));
    $('#toastContainer').append($toast);
    const toast = new bootstrap.Toast($toast[0], { delay: 3500 });
    $toast.on('hidden.bs.toast', () => $toast.remove());
    toast.show();
}

/** Sunucudan dönen { success, message } cevabını bildirim olarak gösterir. */
function handleResult(res) {
    showToast(res.message, res.success ? 'success' : 'danger');
    return res.success;
}

/** HTML kaçışı (XSS önlemi) */
function escapeHtml(text) {
    return $('<div>').text(text == null ? '' : text).html();
}

// Mobil menü
$('#sidebarToggle').on('click', () => $('body').toggleClass('sidebar-open'));
$('#sidebarBackdrop').on('click', () => $('body').removeClass('sidebar-open'));
