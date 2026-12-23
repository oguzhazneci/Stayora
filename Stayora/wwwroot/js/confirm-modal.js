(() => {
    const element = document.getElementById('confirmModal');
    if (!element) return;

    const modal = bootstrap.Modal.getOrCreateInstance(element);
    const accept = element.querySelector('[data-confirm-accept]');
    let pendingForm = null;

    document.addEventListener('click', event => {
        const trigger = event.target.closest('button[data-confirm]');
        if (!trigger) return;

        event.preventDefault();
        pendingForm = trigger.form;
        const label = trigger.textContent.trim();
        element.querySelector('[data-confirm-title]').textContent = label;
        element.querySelector('[data-confirm-message]').textContent = trigger.dataset.confirm;
        accept.textContent = label;
        modal.show();
    });

    accept.addEventListener('click', () => {
        accept.disabled = true;
        pendingForm?.submit();
    });
})();