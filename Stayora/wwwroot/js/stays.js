(() => {
    document.addEventListener('change', event => {
        if (event.target.matches('[data-autosubmit]')) event.target.form?.requestSubmit();
    });

    // When check-in moves past check-out, suggest the next day as check-out.
    document.querySelectorAll('[data-checkin]').forEach(checkIn => {
        const checkOut = checkIn.form?.querySelector('[data-checkout]');
        if (!checkOut) return;

        checkIn.addEventListener('change', () => {
            if (!checkIn.value || (checkOut.value && checkOut.value > checkIn.value)) return;
            const [year, month, day] = checkIn.value.split('-').map(Number);
            checkOut.value = new Date(Date.UTC(year, month - 1, day + 1)).toISOString().slice(0, 10);
        });
    });

    // While Gemini answers, the button shows progress and cannot be pressed twice.
    document.addEventListener('submit', event => {
        const form = event.target;
        const button = form.matches('[data-busy-text]') ? form.querySelector('button[type="submit"]') : null;
        if (!button) return;
        button.dataset.idleText = button.textContent;
        button.textContent = form.dataset.busyText;
        button.disabled = true;
    });

    // A page restored with the back button would otherwise keep the button locked.
    window.addEventListener('pageshow', event => {
        if (!event.persisted) return;
        document.querySelectorAll('[data-busy-text] button[data-idle-text]').forEach(button => {
            button.textContent = button.dataset.idleText;
            button.disabled = false;
        });
    });
})();