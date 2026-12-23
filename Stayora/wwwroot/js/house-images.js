(() => {
    const list = document.querySelector('[data-image-list]');
    if (!list) return;

    const template = document.querySelector('[data-image-template]');
    const addButton = document.querySelector('[data-image-add]');
    const emptyText = document.querySelector('[data-image-empty]');
    const max = Number(list.dataset.max);

    const refresh = () => {
        emptyText.hidden = list.children.length > 0;
        addButton.disabled = list.children.length >= max;
    };

    const updatePreview = input => {
        const preview = input.closest('li').querySelector('[data-image-preview]');
        preview.parentElement.classList.remove('is-broken');
        if (input.value.trim().startsWith('https://')) preview.src = input.value.trim();
        else preview.removeAttribute('src');
    };

    addButton.addEventListener('click', () => {
        const row = template.content.firstElementChild.cloneNode(true);
        list.append(row);
        row.querySelector('[data-image-input]').focus();
        refresh();
    });

    list.addEventListener('click', event => {
        const button = event.target.closest('button');
        if (!button) return;

        const row = button.closest('li');
        if (button.matches('[data-image-remove]')) {
            const neighbour = row.nextElementSibling ?? row.previousElementSibling;
            row.remove();
            (neighbour?.querySelector('[data-image-input]') ?? addButton).focus();
        } else if (button.matches('[data-image-up]') && row.previousElementSibling) {
            row.previousElementSibling.before(row);
            button.focus();
        } else if (button.matches('[data-image-down]') && row.nextElementSibling) {
            row.nextElementSibling.after(row);
            button.focus();
        }
        refresh();
    });

    list.addEventListener('change', event => {
        if (event.target.matches('[data-image-input]')) updatePreview(event.target);
    });

    list.addEventListener('error', event => {
        if (event.target.matches('[data-image-preview]')) event.target.parentElement.classList.add('is-broken');
    }, true);

    refresh();
})();