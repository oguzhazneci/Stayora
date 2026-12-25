(() => {
    const element = document.getElementById('confirmModal');
    if (!element) return;

    const modal = bootstrap.Modal.getOrCreateInstance(element);
    const accept = element.querySelector('[data-confirm-accept]');
    let pendingForm = null;

    document.addEventListener('click', event => {
        const trigger = event.target.closest('button[data-confirm]');
        // An empty data-confirm means no question is needed; the form submits normally.
        if (!trigger || !trigger.dataset.confirm?.trim()) return;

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