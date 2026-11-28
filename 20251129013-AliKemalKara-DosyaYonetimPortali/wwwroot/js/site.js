// Kullanıcı ve admin arayüzlerinin ortak AJAX yardımcıları

// Anti-forgery token'ı header ile göndererek POST isteği atar
function ajaxPost(url, data) {
    return $.ajax({
        url: url,
        type: 'POST',
        data: data,
        headers: { 'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val() }
    });
}

// Sağ altta Bootstrap toast bildirimi gösterir
function bildir(mesaj, basarili = true) {
    const toast = $(`
        <div class="toast align-items-center text-white bg-${basarili ? 'success' : 'danger'} border-0" role="alert" aria-live="assertive">
            <div class="d-flex">
                <div class="toast-body"></div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    toast.find('.toast-body').text(mesaj);
    $('#bildirimler').append(toast);
    new bootstrap.Toast(toast[0], { delay: 3000 }).show();
    toast.on('hidden.bs.toast', () => toast.remove());
}

// data-sil-url özelliği olan butonlar: onay alıp AJAX ile siler ve satırı tablodan kaldırır
$(document).on('click', '[data-sil-url]', function () {
    const btn = $(this);
    if (!confirm(btn.data('onay') || 'Silmek istediğinize emin misiniz?')) return;
    ajaxPost(btn.data('sil-url'))
        .done(res => {
            bildir(res.mesaj, res.basarili);
            if (res.basarili) btn.closest('tr').fadeOut(300, function () { $(this).remove(); });
        })
        .fail(() => bildir('İşlem sırasında bir hata oluştu.', false));
});
