// Kullanıcı ve admin arayüzlerinin ortak AJAX yardımcıları.
// Bu dosya hem _Layout hem _AdminLayout tarafından yüklenir, yani her sayfada çalışır.

// Anti-forgery token'ı header ile göndererek POST isteği atar.
// Dönüş: jQuery isteği (çağıran .done / .fail ile sonucu yakalar).
function ajaxPost(url, data) {
    // 1) Layout'taki @Html.AntiForgeryToken() gizli input'undan token'ı oku
    const token = $('input[name="__RequestVerificationToken"]').val();

    // 2) Token'ı "RequestVerificationToken" header'ı ile birlikte POST isteği olarak gönder
    return $.ajax({
        url: url,
        type: 'POST',
        data: data,
        headers: { 'RequestVerificationToken': token }
    });
}

// Sağ altta Bootstrap toast bildirimi gösterir.
// basarili true ise yeşil, false ise kırmızı kutu çıkar.
function bildir(mesaj, basarili = true) {
    // 1) Başarı durumuna göre renk sınıfını seç
    let renk;
    if (basarili) {
        renk = 'success';
    } else {
        renk = 'danger';
    }

    // 2) Toast'ın HTML'ini oluştur (mesaj metni sonra .text() ile güvenli şekilde eklenir)
    const toast = $(`
        <div class="toast align-items-center text-white bg-${renk} border-0" role="alert" aria-live="assertive">
            <div class="d-flex">
                <div class="toast-body"></div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    toast.find('.toast-body').text(mesaj);

    // 3) Layout'taki #bildirimler kutusuna ekle ve 3 saniyeliğine göster
    $('#bildirimler').append(toast);
    new bootstrap.Toast(toast[0], { delay: 3000 }).show();

    // 4) Toast kapanınca sayfadan tamamen sil (DOM şişmesin)
    toast.on('hidden.bs.toast', () => toast.remove());
}

// data-sil-url özelliği olan butonlar: onay alıp AJAX ile siler ve satırı tablodan kaldırır.
// Dosyalar, Çöp Kutusu ve admin sayfalarındaki tüm "Sil" butonları bu tek işleyiciyi kullanır.
$(document).on('click', '[data-sil-url]', function () {
    const btn = $(this);

    // 1) Onay sorusu: butonda data-onay varsa onu, yoksa varsayılan metni sor
    const onayMetni = btn.data('onay') || 'Silmek istediğinize emin misiniz?';
    if (!confirm(onayMetni)) {
        return; // kullanıcı "İptal" dedi, hiçbir şey yapma
    }

    // 2) Silme adresine AJAX POST at
    ajaxPost(btn.data('sil-url'))
        .done(res => {
            // 3) Sunucunun cevabını bildirim olarak göster
            bildir(res.mesaj, res.basarili);

            // 4) Silme başarılıysa butonun bulunduğu tablo satırını yavaşça gizleyip kaldır
            if (res.basarili) {
                btn.closest('tr').fadeOut(300, function () { $(this).remove(); });
            }
        })
        // İstek hiç ulaşmadı / sunucu hata verdi
        .fail(() => bildir('İşlem sırasında bir hata oluştu.', false));
});
