// Kullanıcı ve admin arayüzlerinin ortak AJAX yardımcıları.
// Bu dosya hem _Layout hem _LayoutAdmin tarafından yüklenir, yani her sayfada çalışır.

// Anti-forgery token'ı header ile göndererek POST isteği atar.
// Sunucu ResultModel döndürür: { status: true/false, message: "...", data: ... }
function ajaxPost(url, data) {
    // 1) Layout'taki @Html.AntiForgeryToken() gizli input'undan token'ı oku
    var token = $('input[name="__RequestVerificationToken"]').val();

    // 2) Token'ı "RequestVerificationToken" header'ı ile birlikte POST isteği olarak gönder
    return $.ajax({
        url: url,
        type: 'POST',
        data: data,
        headers: { 'RequestVerificationToken': token }
    });
}

// Sağ altta Bootstrap toast bildirimi gösterir. success true ise yeşil, false ise kırmızı.
function showToast(message, success) {
    var color;
    if (success) {
        color = 'success';
    } else {
        color = 'danger';
    }

    var toast = $(
        '<div class="toast align-items-center text-white bg-' + color + ' border-0" role="alert" aria-live="assertive">' +
        '  <div class="d-flex">' +
        '    <div class="toast-body"></div>' +
        '    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>' +
        '  </div>' +
        '</div>');
    // Mesaj .text() ile eklenir, böylece içine HTML yazılamaz
    toast.find('.toast-body').text(message);

    $('#toastContainer').append(toast);
    new bootstrap.Toast(toast[0], { delay: 3000 }).show();

    // Toast kapanınca sayfadan sil
    toast.on('hidden.bs.toast', function () {
        toast.remove();
    });
}

// Tarayıcının confirm() penceresi yerine Bootstrap modalı ile onay sorar.
// Kullanıcı "Evet"e basarsa onYes fonksiyonu çalışır.
function askConfirm(message, onYes) {
    // 1) Modal sayfada yoksa bir kere oluştur
    var modal = $('#confirmModal');
    if (modal.length === 0) {
        modal = $(
            '<div class="modal fade" id="confirmModal" tabindex="-1" aria-hidden="true">' +
            '  <div class="modal-dialog modal-dialog-centered modal-sm">' +
            '    <div class="modal-content">' +
            '      <div class="modal-body text-center p-4">' +
            '        <i class="bi bi-exclamation-triangle text-warning fs-1 d-block mb-2"></i>' +
            '        <p class="confirm-text mb-0"></p>' +
            '      </div>' +
            '      <div class="modal-footer justify-content-center border-0 pt-0">' +
            '        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Vazgeç</button>' +
            '        <button type="button" class="btn btn-danger confirm-yes">Evet</button>' +
            '      </div>' +
            '    </div>' +
            '  </div>' +
            '</div>');
        $('body').append(modal);
    }

    // 2) Soruyu yaz; "Evet"e basılınca modalı kapat ve onYes'i çalıştır
    modal.find('.confirm-text').text(message);
    modal.find('.confirm-yes').off('click').on('click', function () {
        bootstrap.Modal.getOrCreateInstance(modal[0]).hide();
        onYes();
    });
    bootstrap.Modal.getOrCreateInstance(modal[0]).show();
}

// data-delete-url özelliği olan bütün "Sil" butonları: onay alır, AJAX ile siler, satırı tablodan kaldırır.
$(document).on('click', '[data-delete-url]', function () {
    var btn = $(this);

    // 1) Onay sorusu: butonda data-confirm varsa onu sor
    var confirmText = btn.data('confirm');
    if (!confirmText) {
        confirmText = 'Silmek istediğinize emin misiniz?';
    }

    askConfirm(confirmText, function () {
        // 2) Silme adresine AJAX POST at
        ajaxPost(btn.data('delete-url'))
            .done(function (res) {
                // 3) Sunucunun cevabını göster, başarılıysa satırı yavaşça kaldır
                showToast(res.message, res.status);
                if (res.status) {
                    btn.closest('tr').fadeOut(300, function () {
                        $(this).remove();
                    });
                }
            })
            .fail(function () {
                showToast('İşlem sırasında bir hata oluştu.', false);
            });
    });
});

// data-confirm özelliği olan formlar (örn. klasör silme): göndermeden önce onay sorar
$(document).on('submit', 'form[data-confirm]', function (e) {
    var form = this;
    // Onay verildiyse işaretlenir; ikinci gönderimde tekrar sorulmaz
    if ($(form).data('confirmed')) {
        return;
    }
    e.preventDefault();
    askConfirm($(form).data('confirm'), function () {
        $(form).data('confirmed', true);
        form.submit();
    });
});
