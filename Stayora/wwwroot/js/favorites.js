(() => {
    const storageKey = 'stayora.favorites';
    const maxFavorites = 50;
    const idPattern = /^[a-f0-9]{24}$/;

    const read = () => {
        try {
            const value = JSON.parse(localStorage.getItem(storageKey) ?? '[]');
            return Array.isArray(value) ? value.filter(id => typeof id === 'string' && idPattern.test(id)) : [];
        } catch {
            return null;
        }
    };

    // Private browsing or blocked storage makes localStorage throw; the buttons then stay hidden.
    let favorites = read();
    if (favorites === null) return;

    const save = () => {
        try {
            localStorage.setItem(storageKey, JSON.stringify(favorites));
        } catch {
            // Saving failed (for example the storage is full); the page still reflects the change until it is reloaded.
        }
    };

    const list = document.querySelector('[data-favorite-list]');
    const empty = document.querySelector('[data-favorite-empty]');
    let loadFailed = false;

    const sync = () => {
        document.querySelectorAll('[data-favorite]').forEach(button => {
            button.hidden = false;
            button.setAttribute('aria-pressed', String(favorites.includes(button.dataset.favorite)));
        });
        document.querySelectorAll('[data-favorite-count]').forEach(badge => {
            badge.textContent = String(favorites.length);
            badge.hidden = favorites.length === 0;
        });
        if (list && empty) empty.hidden = loadFailed || list.querySelector('[data-favorite]') !== null;
    };

    document.addEventListener('click', event => {
        const button = event.target.closest('[data-favorite]');
        if (!button) return;

        const id = button.dataset.favorite;
        const removing = favorites.includes(id);
        favorites = removing ? favorites.filter(x => x !== id) : [id, ...favorites].slice(0, maxFavorites);
        save();

        // On the favorites page a removed stay leaves the list at once.
        if (removing && list?.contains(button)) button.closest('.sy-card-grid > *')?.remove();
        sync();
    });

    // Keeps several open tabs in step when one of them changes the list.
    window.addEventListener('storage', event => {
        if (event.key !== storageKey) return;
        favorites = read() ?? [];
        sync();
    });

    const load = async () => {
        if (favorites.length === 0) return;
        try {
            const response = await fetch(`${list.dataset.source}?ids=${favorites.join(',')}`, { headers: { Accept: 'text/html' } });
            if (!response.ok) throw new Error(String(response.status));
            list.innerHTML = await response.text();
        } catch {
            loadFailed = true;
            document.querySelector('[data-favorite-error]')?.removeAttribute('hidden');
        }
    };

    if (list) load().then(sync);
    else sync();
})();
