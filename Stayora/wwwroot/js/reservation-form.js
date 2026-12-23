(() => {
    const form = document.querySelector('[data-reservation-form]');
    if (!form) return;

    const house = form.querySelector('[name="HouseId"]');
    const checkIn = form.querySelector('[name="CheckInDate"]');
    const checkOut = form.querySelector('[name="CheckOutDate"]');
    const capacityHint = form.querySelector('[data-capacity-hint]');
    const summary = form.querySelector('[data-reservation-summary]');

    const lang = document.documentElement.lang || 'tr';
    const currency = new Intl.NumberFormat(lang, { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 });
    const plural = new Intl.PluralRules(lang);
    const format = (template, ...values) => template.replace(/\{(\d)\}/g, (_, index) => values[index]);

    const toUtcDay = value => {
        if (!value) return NaN;
        const [year, month, day] = value.split('-').map(Number);
        return Date.UTC(year, month - 1, day);
    };

    const update = () => {
        const option = house.selectedOptions[0];
        const capacity = option?.dataset.capacity;
        capacityHint.hidden = !capacity;
        if (capacity) capacityHint.textContent = format(capacityHint.dataset.template, capacity);

        const price = Number(option?.dataset.price);
        const nights = Math.round((toUtcDay(checkOut.value) - toUtcDay(checkIn.value)) / 86400000);
        if (!price || !(nights > 0)) {
            summary.hidden = true;
            return;
        }

        const nightText = format(plural.select(nights) === 'one' ? summary.dataset.nightOne : summary.dataset.nightOther, nights);
        summary.textContent = format(summary.dataset.template, nightText, currency.format(price), currency.format(price * nights));
        summary.hidden = false;
    };

    [house, checkIn, checkOut].forEach(element => element.addEventListener('change', update));
    update();
})();