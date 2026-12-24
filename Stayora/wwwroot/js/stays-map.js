(() => {
    const element = document.getElementById('stayMap');
    const data = document.getElementById('stayMapData');
    if (!element || !data || !window.L) return;

    const stays = JSON.parse(data.textContent);
    const perNight = element.dataset.perNight;
    const withPopups = element.dataset.popup !== 'off';
    const osmLink = '<a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>';

    const map = L.map(element, { scrollWheelZoom: false });
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: element.dataset.attribution.replace('{0}', osmLink) }).addTo(map);

    const line = (tag, text) => {
        const node = document.createElement(tag);
        node.textContent = text;
        return node;
    };

    const popupContent = stay => {
        const root = document.createElement('div');
        root.className = 'sy-map-popup';
        if (stay.image) {
            const image = document.createElement('img');
            image.src = stay.image;
            image.alt = '';
            root.append(image);
        }
        root.append(line('strong', stay.title));
        if (stay.district) root.append(line('span', stay.district));
        root.append(line('span', `${stay.price} ${perNight}`));
        return root;
    };

    for (const stay of stays)
    {
        const label = line('span', stay.price);
        const icon = L.divIcon({ className: 'sy-map-pin', html: label, iconSize: [0, 0] });
        const marker = L.marker([stay.lat, stay.lng], { icon, title: stay.title, riseOnHover: true, keyboard: withPopups }).addTo(map);
        if (withPopups)
        {
            marker.bindPopup(popupContent(stay), { offset: [0, -30] });
            marker.on('popupopen', () => marker.getElement()?.classList.add('is-active'));
            marker.on('popupclose', () => marker.getElement()?.classList.remove('is-active'));
        }
    }

    const bounds = L.latLngBounds(stays.map(stay => [stay.lat, stay.lng]));
    if (stays.length === 1) map.setView(bounds.getCenter(), 15);
    else map.fitBounds(bounds, { padding: [40, 40], maxZoom: 15 });
})();