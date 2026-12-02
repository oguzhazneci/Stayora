// Stayora yönetim paneli betikleri

// Silme onayı: modal açılırken, açan düğmenin data-* değerleri forma aktarılır
(function () {
    const modal = document.getElementById('deleteConfirmModal');
    if (!modal) {
        return; // Bu sayfada silme modal'ı yok
    }

    modal.addEventListener('show.bs.modal', function (event) {
        const trigger = event.relatedTarget;
        modal.querySelector('form').action = trigger.dataset.deleteUrl;
        // textContent: ad düz metin olarak yazılır, HTML olarak yorumlanmaz (XSS koruması)
        modal.querySelector('[data-delete-name]').textContent = trigger.dataset.deleteName;
    });
})();