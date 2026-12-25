// Fills the empty English and Italian fields of an admin form from the Turkish text, using Gemini on the server.
(function () {
    document.querySelectorAll('[data-translate-url]').forEach(function (button) {
        const form = button.closest('form');
        const status = button.parentElement.querySelector('[data-translate-status]');
        if (!form) {
            return;
        }

        function show(message, isError) {
            status.textContent = message;
            status.classList.toggle('text-danger', !!isError);
        }

        function emptyPairs() {
            return Array.from(form.querySelectorAll('input[lang="tr"][id$="Tr"], textarea[lang="tr"][id$="Tr"]')).map(function (source) {
                const key = source.id.slice(0, -2);
                return { key: key, source: source, en: form.querySelector('#' + key + 'En'), it: form.querySelector('#' + key + 'It') };
            }).filter(function (pair) {
                return pair.en && pair.it && pair.source.value.trim() && (!pair.en.value.trim() || !pair.it.value.trim());
            });
        }

        // Only empty fields are written, so a translation the admin already corrected is never overwritten.
        function fill(field, value) {
            if (field.value.trim() || !value) {
                return 0;
            }
            field.value = value;
            field.dispatchEvent(new Event('input', { bubbles: true }));
            return 1;
        }

        button.addEventListener('click', async function () {
            const pairs = emptyPairs();
            if (pairs.length === 0) {
                show(button.dataset.msgNothing);
                return;
            }

            button.disabled = true;
            show(button.dataset.msgWorking);
            try {
                const response = await fetch(button.dataset.translateUrl, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': form.querySelector('input[name="__RequestVerificationToken"]').value },
                    body: JSON.stringify({ items: pairs.map(function (pair) { return { key: pair.key, text: pair.source.value, maxLength: Number(pair.en.dataset.valLengthMax) || null }; }) })
                });
                const result = await response.json().catch(function () { return {}; });
                if (!response.ok) {
                    show(result.message || button.dataset.msgError, true);
                    return;
                }

                let filled = 0;
                result.items.forEach(function (item) {
                    const pair = pairs.find(function (p) { return p.key === item.key; });
                    if (pair) {
                        filled += fill(pair.en, item.en) + fill(pair.it, item.it);
                    }
                });
                show(button.dataset.msgDone.replace('{0}', filled));
            } catch {
                show(button.dataset.msgError, true);
            } finally {
                button.disabled = false;
            }
        });
    });
})();
