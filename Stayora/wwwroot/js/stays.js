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
})();